using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;

namespace Example.Project.BenchMark.Tests
{
    public class CustomConfig : ManualConfig
    {
        public CustomConfig()
        {
            AddJob(Job.Default
                .WithWarmupCount(1)               
                .WithIterationCount(3)          
                .WithLaunchCount(1));            
        }
    }
}