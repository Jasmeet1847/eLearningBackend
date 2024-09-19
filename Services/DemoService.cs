using Backend.Repositories;
using MailKit.Security;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
namespace Backend.Services
{
    public class DemoService : IDemoService
    {
        public async Task<bool> SendEmailAsync(EmailRecipients emailRecipients)
        {
            using (var message = new MimeMessage())
            {
                message.From.Add(new MailboxAddress("jasmeet", "jasmeetbalyan007@gmail.com"));
                message.To.Add(new MailboxAddress("test", emailRecipients.StudentEmail));
                message.Subject = "Welcome to PoleStar!";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = @"
                <html>
                <head>
                    <style>
                        body {
                            font-family: Arial, sans-serif;
                            background-color: #f4f4f4;
                            margin: 0;
                            padding: 0;
                        }
                        .email-container {
                            background-color: #ffffff;
                            padding: 20px;
                            margin: 20px auto;
                            border-radius: 10px;
                            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
                            max-width: 600px;
                        }
                        .header {
                            background-color: #007bff;
                            color: #ffffff;
                            padding: 10px;
                            border-radius: 10px 10px 0 0;
                            text-align: center;
                        }
                        .content {
                            padding: 20px;
                            color: #333333;
                            line-height: 1.6;
                        }
                        .content h2 {
                            color: #007bff;
                            font-size: 24px;
                        }
                        .content p {
                            margin-bottom: 20px;
                        }
                        .footer {
                            text-align: center;
                            padding: 10px;
                            background-color: #f4f4f4;
                            border-radius: 0 0 10px 10px;
                            color: #777777;
                        }
                        .footer a {
                            color: #007bff;
                            text-decoration: none;
                        }
                    </style>
                </head>
                <body>
                    <div class='email-container'>
                        <div class='header'>
                            <h1>Welcome to PoleStar!</h1>
                        </div>
                        <div class='content'>
                            <h2>Hello, " + emailRecipients.StudentEmail + @"</h2>
                            <p>We are excited for your demo.</p>
                            <p>If you have any questions or need assistance, don't hesitate to reach out to our support team.</p>
                        </div>
                        <div class='footer'>
                            <p>&copy; 2024 PoleStar. All rights reserved.</p>
                            <p><a href='https://www.polestar.com'>Visit our website</a></p>
                        </div>
                    </div>
                </body>
                </html>"
                };
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    try
                    {
                        await client.ConnectAsync("smtp.sendgrid.net", 587, SecureSocketOptions.StartTls);
                        await client.AuthenticateAsync("apikey", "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");

                        Console.WriteLine("Sending email");
                        await client.SendAsync(message);
                        Console.WriteLine("Email sent");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        return false;
                    }
                    finally
                    {
                        await client.DisconnectAsync(true);
                    }
                }
            }
        }

    }
}
