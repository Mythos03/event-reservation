import http from 'k6/http';
import { check, sleep, group } from 'k6';
import { vu } from 'k6/execution';

// Simulates 25 concurrent users for a duration of 5 minutes.
export const options = {
  vus: 25,
  duration: '5m',
  teardownTimeout: '2m',
  thresholds: {
    // 95% of requests must complete below 1.5 seconds.
    'http_req_duration': ['p(95)<1500'],
    // The overall failure rate must be less than 1%.
    'http_req_failed': ['rate<0.01'],
    // The checkout step (the most critical one) should be even faster.
    'http_req_duration{group:::3. Create Order from Basket}': ['p(95)<800'],
  },
};

const API_BASE_URL = 'http://localhost:5130';

export function setup() {
  console.log(`--- Setting up test data: Creating a new Event with ${options.vus} seats ---`);

  // Calculate a date 2 months from now
  const eventDate = new Date();
  eventDate.setMonth(eventDate.getMonth() + 2);

  const eventPayload = JSON.stringify({
    name: `K6 Load Test Event - ${new Date().toISOString()}`,
    description: 'An event created specifically for this k6 load test.',
    eventDate: eventDate.toISOString(),
    seatsToCreate: options.vus,
  });

  const params = { headers: { 'Content-Type': 'application/json' } };
  const res = http.post(`${API_BASE_URL}/api/Event`, eventPayload, params);

  check(res, { 'setup: event created successfully': (r) => r.status === 201 });

  const eventData = res.json();
  console.log(`Setup complete. Test will use Event ID: ${eventData.id}`);

  return { eventId: eventData.id };
}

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

    if (vu.idInTest === 1 && vu.iterationInScenario === 0) {
        console.log('DEBUG: First seat object received from API:', JSON.stringify(eventDetails.seats[0]));
    }

    const mySeat = eventDetails.seats.find(s => (s.seatNumber || s.SeatNumber) === vu.idInTest);


    if (!mySeat) {
        console.error(`VU ${vu.idInTest} could not find its dedicated seat with SeatNumber ${vu.idInTest}. Check API response or setup logic.`);
        return;
    }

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
      check(orderRes, { 'POST create order status is 201': (r) => r.status === 201 });
    });
  }

  sleep(2);
}

export function teardown(data) {
  console.log(`--- Tearing down test data: Deleting Event ID: ${data.eventId} ---`);

  const res = http.del(`${API_BASE_URL}/api/Event/${data.eventId}`);
  check(res, { 'teardown: event deleted successfully': (r) => r.status === 204 });

  console.log('Teardown complete.');
}

