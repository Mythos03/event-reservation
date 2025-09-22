using BenchmarkDotNet.Running;

namespace EventReservation.Benchmark;

class Program
{
    static void Main(string[] args)
    {
        BenchmarkRunner.Run<OrderServiceBenchmarks>();
    }
}