using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace WebAPI.Jobs;

public class ReminderEmailJob : IJob
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<ReminderEmailJob> _logger;

    public ReminderEmailJob(
        ApplicationDbContext dbContext,
        IEmailSender emailSender,
        ILogger<ReminderEmailJob> logger)
    {
        _dbContext = dbContext;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        var subject = context.MergedJobDataMap.GetString("Subject") ?? "Ёдраскунӣ";
        var message = context.MergedJobDataMap.GetString("Message") ?? "";

        _logger.LogInformation("Reminder job started at {Time}", DateTime.UtcNow);

        var emails = await _dbContext.Users
            .Where(u => u.Email != null)
            .Select(u => u.Email!)
            .ToListAsync(cancellationToken);

        foreach (var email in emails)
        {
            try
            {
                await _emailSender.SendEmailAsync(email, subject, message);
                _logger.LogInformation("Reminder sent to {Recipient}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reminder was not sent to {Recipient}", email);
            }
        }
    }
}