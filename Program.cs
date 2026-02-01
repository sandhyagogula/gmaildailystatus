using System;
using System.Net;
using System.Net.Mail;

class Program
{
    static void Main()
    {
        try
        {
            // Sender & Receiver
            string fromEmail = "sandhyagogula17@gmail.com";
            string toEmail = "perumolla.harikrishna017@gmail.com";

            // Create Mail Message
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = "Daily Status Report";
            mail.Body = @"
                Hello Sir/Madam,

                Today's Work Status:
                - Completed module A

                - Fixed bug in login

                - Working on email feature

                Regards,
                Sandhya
                ";

            // SMTP Configuration
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(
                "sandhyagogula17@gmail.com",
                "whqmdrtvlrwjwszf"
            );
            smtp.EnableSsl = true;

            // Send Email
            smtp.Send(mail);

            Console.WriteLine("Email sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
