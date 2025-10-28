using HangFireTesting.Jobs;
using Microsoft.AspNetCore.Mvc;
using Quartz;

namespace HangFireTesting.Controllers
{
    public class JobsController : Controller
    {
        private readonly ISchedulerFactory _schedulerFactory;

        public JobsController(ISchedulerFactory schedulerFactory)
        {
            _schedulerFactory = schedulerFactory;
        }

        [HttpPost]
        public async Task<IActionResult> TriggerManualJob(string message = "hello-from-controller")
        {
            var scheduler = await _schedulerFactory.GetScheduler();

            // JobKey must match the job identity we registered earlier.
            var jobKey = new JobKey("ManualJobExample");

            // Optional: if job wasn't added previously you can create it here:
            if (!await scheduler.CheckExists(jobKey))
            {
                var jobDetail = JobBuilder.Create<ManualJobExample>()
                    .WithIdentity(jobKey)
                    .UsingJobData("message", message)
                    .Build();

                await scheduler.AddJob(jobDetail, replace: true);
                // We could also create a trigger, but we will trigger it manually below.
            }

            // Trigger the job immediately, optionally passing JobDataMap
            var trigger = TriggerBuilder.Create()
                .ForJob(jobKey)
                .StartNow()
                .UsingJobData("message", message) // overrides or supplies data for this firing
                .Build();

            await scheduler.ScheduleJob(trigger); // schedules and fires the trigger immediately

            return Ok("Manual job triggered");
        }
    }
}
