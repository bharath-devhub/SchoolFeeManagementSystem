using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace SchoolFeeManagementSystem.Methods
{
    public class OTPMethods
    {

        public SchoolFeeMngSysEntities _db;
        public OTPMethods()
        {
            _db = new SchoolFeeMngSysEntities();
        }
        public string GenerateOtp()
        {
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                byte[] data = new byte[4];
                rng.GetBytes(data);
                int value = BitConverter.ToInt32(data, 0) & 0x7FFFFFFF;

                return (value % 1000000).ToString("D6"); // Always 6 digits
            }
        }
        public bool IsValidEmail(string email)
        {
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
                return mail.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public async Task SaveOtp(string email, string otp, string purpose)
        {
            var otpEntry = new EmailOtpVerification
            {
                Email = email,
                Otp = otp,
                Purpose = purpose,  // Registration / ForgotPassword / Login
                Expiry = DateTime.Now.AddMinutes(5),
                IsUsed = false,
                CreatedOn = DateTime.Now
            };

            _db.EmailOtpVerifications.Add(otpEntry);
            await _db.SaveChangesAsync();
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var host = ConfigurationManager.AppSettings["EmailHost"];
            var port = int.Parse(ConfigurationManager.AppSettings["EmailPort"]);
            var username = ConfigurationManager.AppSettings["EmailUser"];
            var password = ConfigurationManager.AppSettings["EmailPassword"];
            var from = ConfigurationManager.AppSettings["EmailFrom"];

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var smtp = new SmtpClient(host, port))
            {
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(username, password);

                var mail = new MailMessage
                {
                    From = new MailAddress(from, "School Fee Management System"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mail.To.Add(toEmail);

                var sendTask = smtp.SendMailAsync(mail);
                var timeout = Task.Delay(TimeSpan.FromSeconds(5));

                var completed = await Task.WhenAny(sendTask, timeout).ConfigureAwait(false);

                if (completed == timeout)
                    throw new TimeoutException("Email sending timed out.");

                await smtp.SendMailAsync(mail).ConfigureAwait(false);
 
            }
        }

    }
}