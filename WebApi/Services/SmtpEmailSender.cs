using Application.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace WebAPI.Services;

public class SmtpEmailSender(IConfiguration config) : IEmailSender
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var host = Required("Smtp:Host");
        var port = int.Parse(Required("Smtp:Port"));
        var username = Required("Smtp:Username");
        var password = Required("Smtp:Password");
        var from = Required("Smtp:From");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect);
        await client.AuthenticateAsync(username, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    private string Required(string key)
    {
        var value = config[key];
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Configure {key}.");
        return value;
    }
}