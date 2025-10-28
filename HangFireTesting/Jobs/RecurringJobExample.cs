using Quartz;

namespace HangFireTesting.Jobs
{
    public class RecurringJobExample : IJob
    {
        private readonly ILogger<RecurringJobExample> _logger;
        public RecurringJobExample(ILogger<RecurringJobExample> logger) => _logger = logger;

        public Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("RecurringJobExample fired at {time}", DateTime.UtcNow);
            return Task.CompletedTask;
        }
    }
}
