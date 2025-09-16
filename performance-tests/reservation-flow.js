import http from 'k6/http';
import { check, sleep, group } from 'k6';
import { vu } from 'k6/execution'; // Import the vu module to get the virtual user's ID

// --- TEST CONFIGURATION ---
// Simulates 25 concurrent users for a duration of 5 minutes.
export const options = {
  vus: 25,
  duration: '5m',
  teardownTimeout: '2m', // Give teardown plenty of time to run
  thresholds: {
    // 95% of requests must complete below 1.5 seconds.
    'http_req_duration': ['p(95)<1500'],
    // The overall failure rate must be less than 1%.
    'http_req_failed': ['rate<0.01'],
    // The checkout step (the most critical one) should be even faster.
    'http_req_duration{group:::3. Create Order from Basket}': ['p(95)<800'],
  },
};

const API_BASE_URL = 'http://localhost:5130'; // Your base URL and port

// ===================================================================================
//  1. SETUP: This function now creates one seat for each virtual user.
// ===================================================================================
export function setup() {
  // --- MODIFIED: Log message updated for clarity ---
  console.log(`--- Setting up test data: Creating a new Event with ${options.vus} seats ---`);

  // Calculate a date 2 months from now
  const eventDate = new Date();
  eventDate.setMonth(eventDate.getMonth() + 2);

  const eventPayload = JSON.stringify({
    name: `K6 Load Test Event - ${new Date().toISOString()}`,
    description: 'An event created specifically for this k6 load test.',
    eventDate: eventDate.toISOString(),
    // --- MODIFIED: Create exactly one seat per virtual user ---
    seatsToCreate: options.vus,
  });

  const params = { headers: { 'Content-Type': 'application/json' } };
  const res = http.post(`${API_BASE_URL}/api/Event`, eventPayload, params);

  check(res, { 'setup: event created successfully': (r) => r.status === 201 });

  const eventData = res.json();
  console.log(`✅ Setup complete. Test will use Event ID: ${eventData.id}`);

  return { eventId: eventData.id };
}

// ===================================================================================
//  2. VIRTUAL USER SCRIPT: Each VU now reserves its own dedicated seat.
// ===================================================================================
export default function (data) {
  group('1. Browse and View Event', function () {
    const allEventsRes = http.get(`${API_BASE_URL}/api/Event`);
    check(allEventsRes, { 'GET all events status is 200': (r) => r.status === 200 });
    sleep(1);

    const eventDetailsRes = http.get(`${API_BASE_URL}/api/Event/${data.eventId}`);
    check(eventDetailsRes, { 'GET event details status is 200': (r) => r.status === 200 });
  });

  let basketId;
  group('2. Add Seat to Basket', function () {
    const eventDetailsRes = http.get(`${API_BASE_URL}/api/Event/${data.eventId}`);

    if (eventDetailsRes.status !== 200 || !eventDetailsRes.json() || !eventDetailsRes.json().seats) {
      console.log('Could not retrieve event details or seats.');
      return;
    }
    const eventDetails = eventDetailsRes.json();

    // --- ✅ ADDED: DEBUG LOG ---
    // The first user on its first iteration will print the first seat object.
    // This allows you to inspect the exact structure and property names in the JSON.
    if (vu.idInTest === 1 && vu.iterationInScenario === 0) {
        console.log('DEBUG: First seat object received from API:', JSON.stringify(eventDetails.seats[0]));
    }

    // --- ✅ SOLUTION: MAKE THE LOOKUP MORE ROBUST ---
    // This now checks for 'seatNumber' (camelCase) or 'SeatNumber' (PascalCase).
    const mySeat = eventDetails.seats.find(s => (s.seatNumber || s.SeatNumber) === vu.idInTest);


    if (!mySeat) {
        console.error(`VU ${vu.idInTest} could not find its dedicated seat with SeatNumber ${vu.idInTest}. Check API response or setup logic.`);
        return;
    }

    // Step 4: Create a new basket with the chosen seat
    const basketPayload = JSON.stringify({ seatIds: [mySeat.id] });
    const params = { headers: { 'Content-Type': 'application/json' } };
    const basketRes = http.post(`${API_BASE_URL}/api/Basket`, basketPayload, params);

    check(basketRes, { 'POST new basket status is 201': (r) => r.status === 201 });
    if (basketRes.status === 201) {
      basketId = basketRes.json().id;
    }
  });

  if (basketId) {
    group('3. Create Order from Basket', function () {
      const orderRes = http.post(`${API_BASE_URL}/api/Order/create-from-basket/${basketId}`);

      // --- MODIFIED: Stricter check for success ---
      // Since each VU has its own seat, we expect every transaction to succeed.
      // A 409 Conflict would now be an unexpected error.
      check(orderRes, { 'POST create order status is 201': (r) => r.status === 201 });
    });
  }

  sleep(2);
}

// ===================================================================================
//  3. TEARDOWN: This function remains the same.
// ===================================================================================
export function teardown(data) {
  console.log(`--- Tearing down test data: Deleting Event ID: ${data.eventId} ---`);

  const res = http.del(`${API_BASE_URL}/api/Event/${data.eventId}`);
  check(res, { 'teardown: event deleted successfully': (r) => r.status === 204 });

  console.log('✅ Teardown complete.');
}

