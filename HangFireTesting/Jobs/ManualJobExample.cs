using Quartz;

namespace HangFireTesting.Jobs
{
    public class ManualJobExample : IJob
    {
        private readonly ILogger<ManualJobExample> _logger;
        public ManualJobExample(ILogger<ManualJobExample> logger) => _logger = logger;

        public Task Execute(IJobExecutionContext context)
        {
            var data = context.MergedJobDataMap.GetString("message") ?? "no message";
            _logger.LogInformation("ManualJobExample fired at {time} with message: {msg}", DateTime.UtcNow, data);
            return Task.CompletedTask;
        }
    }
}
