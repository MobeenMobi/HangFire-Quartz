using Hangfire;
using HangFireTesting.Jobs;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

// ✅ Hangfire configuration
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// ✅ MVC Controllers
builder.Services.AddControllersWithViews();

// ✅ Quartz configuration
builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();

    // Recurring Job (Quartz - automatic)
    var recurringJobKey = new JobKey("RecurringJobExample");
    q.AddJob<RecurringJobExample>(opts => opts.WithIdentity(recurringJobKey));

    q.AddTrigger(opts => opts
        .ForJob(recurringJobKey)
        .WithIdentity("RecurringJobTrigger")
        .WithSimpleSchedule(x => x.WithIntervalInMinutes(1).RepeatForever())
        .StartNow());

    // ✅ Manual job - durable (Trigger from Controller, not from Program.cs)
    q.AddJob<ManualJobExample>(opts => opts
        .WithIdentity("ManualJobExample")
        .StoreDurably()); // ✅ Only register ONCE, no trigger here
});

// ✅ Start Quartz Scheduler
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

// ✅ Hangfire dashboard
app.UseHangfireDashboard("/hangfire");

// ✅ Hangfire recurring jobs
RecurringJob.AddOrUpdate("job1", () => Console.WriteLine("Daily Report"), Cron.Daily);
RecurringJob.AddOrUpdate("job2", () => Console.WriteLine("Run Every Minute"), Cron.Minutely);
RecurringJob.AddOrUpdate("job3", () => Console.WriteLine("Run Every Hour"), Cron.Hourly);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
