using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace Benchmarks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

            //Console.WriteLine("Hello, World!");
            BenchmarkRunner.Run<BenchmarkConditions>();
        }
    }
}
