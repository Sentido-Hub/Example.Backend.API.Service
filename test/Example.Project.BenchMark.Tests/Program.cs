using Example.Project.BenchMark.Tests;
using BenchmarkDotNet.Running;

class Program
{
    static void Main()
    {
        var switcher = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly);
        switcher.Run();
    }
}