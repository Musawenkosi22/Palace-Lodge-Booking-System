using System;
using SendGrid;
using SendGrid.Helpers.Mail;

public static class EmailHelper
{
    private static readonly string ApiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");
    private const string SenderEmail = "mthokozisimakhubu07@gmail.com";
    private const string SenderName = "Palace Lodge System";

    public static void SendResetCode(string toEmail, string staffName, string token)
    {
        if (string.IsNullOrEmpty(ApiKey))
        {
            throw new Exception("SendGrid API key not found. Set the SENDGRID_API_KEY environment variable.");
        }

        var client = new SendGridClient(ApiKey);
        var from = new EmailAddress(SenderEmail, SenderName);
        var to = new EmailAddress(toEmail);
        var subject = "Palace Lodge – Your Password Reset Code";
        var plainText =
            $"Dear {staffName},\n\n" +
            $"Your password reset code is: {token}\n\n" +
            $"This code expires in 30 minutes.\n\n" +
            $"If you did not request this, please ignore this email.\n\n" +
            $"Palace Lodge Staff System";
        var htmlBody = $@"
        <div style='font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto; padding: 20px;'>
            <div style='background-color: #2c2c2c; padding: 28px 20px; text-align: center; border-radius: 8px 8px 0 0;'>
                <h1 style='color: #4caf50; margin: 0; font-size: 26px; letter-spacing: 2px;'>PALACE LODGE</h1>
                <p style='color: #a5a5a5; margin: 6px 0 0; font-size: 13px; letter-spacing: 1px;'>VARSITY DRIVE, WESTVILLE</p>
            </div>
            <div style='background-color: #f9f9f9; padding: 30px; border: 1px solid #ddd; border-radius: 0 0 8px 8px;'>
                <p style='font-size: 16px; color: #333;'>Dear <strong>{staffName}</strong>,</p>
                <p style='font-size: 15px; color: #333;'>Your password reset code is:</p>
                <div style='background-color: #2c2c2c; color: #4caf50; font-size: 34px; font-weight: bold;
                            letter-spacing: 10px; text-align: center; padding: 22px; border-radius: 8px;
                            margin: 20px 0; border: 2px solid #4caf50;'>
                    {token}
                </div>
                <p style='font-size: 14px; color: #666;'>This code expires in <strong>30 minutes</strong>.</p>
                <p style='font-size: 14px; color: #666;'>If you did not request this, please ignore this email.</p>
                <hr style='border: none; border-top: 1px solid #ddd; margin: 20px 0;'/>
                <div style='text-align: center;'>
                    <p style='font-size: 12px; color: #999; margin: 0;'>Palace Lodge Staff System</p>
                    <p style='font-size: 12px; color: #4caf50; margin: 4px 0 0;'>146 Varsity Drive, Westville — KwaZulu-Natal, South Africa</p>
                </div>
            </div>
        </div>";
        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainText, htmlBody);
        msg.AddHeader("X-Priority", "1");
        msg.ReplyTo = new EmailAddress(SenderEmail, SenderName);

        var response = client.SendEmailAsync(msg).GetAwaiter().GetResult();
        if ((int)response.StatusCode >= 400)
        {
            string details = response.Body.ReadAsStringAsync().GetAwaiter().GetResult();
            throw new Exception($"Status: {response.StatusCode}\nDetails: {details}");
        }
    }
}