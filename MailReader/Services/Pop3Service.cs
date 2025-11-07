using MailKit.Net.Pop3;
using MailKit.Security;
using MailReader.Models;
using MailReader.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailReader.Services
{
    public class Pop3Service : IMailService
    {
        private readonly MailConfig _config;

        public Pop3Service(MailConfig config)
        {
            _config = config;
        }

        public async Task<List<MailModel>> FetchLatestEmailsAsync()
        {
            var emails = new List<MailModel>();

            using (var client = new Pop3Client())
            {
                try
                {
                    client.SslProtocols = System.Security.Authentication.SslProtocols.Tls;
                    await client.ConnectAsync(_config.Pop3.Host, _config.Pop3.Port, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(_config.Pop3.Username, _config.Pop3.Password);

                    int messageCount = client.Count;
                    int startIndex = Math.Max(0, messageCount - _config.FetchLimit);

                    for (int i = messageCount - 1; i >= startIndex; i--)
                    {
                        var message = await client.GetMessageAsync(i);

                        emails.Add(new MailModel
                        {
                            From = message.From.ToString(),
                            Subject = message.Subject,
                            ReceivedDate = message.Date.LocalDateTime,
                            BodyText = message.TextBody,
                            BodyHtml = message.HtmlBody
                        });
                    }

                    await client.DisconnectAsync(true);
                }
                catch (Exception ex)
                {
                    throw new Exception($"POP3 connection failed: {ex.Message}");
                }
            }

            return emails;
        }
    }
}
