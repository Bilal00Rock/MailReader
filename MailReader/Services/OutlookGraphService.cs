using MailReader.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Graph;
using Azure.Identity;

namespace MailReader.Services
{
    public class OutlookGraphService : IMailService
    {
        private readonly MailConfig _config;

        public OutlookGraphService(MailConfig config)
        {
            _config = config;
        }

        // ATTENTION: Not fully testable until Azure AD App registration is complete.
        public async Task<List<MailModel>> FetchLatestEmailsAsync()
        {
            var emails = new List<MailModel>();

            var graphClient = GetGraphServiceClient();

            
            var messages = await graphClient.Me.Messages
                .GetAsync(request =>
                {
                    request.QueryParameters.Top = _config.FetchLimit > 0 ? _config.FetchLimit : 20;
                    request.QueryParameters.Select = new[] { "subject", "from", "receivedDateTime", "body" };
                });

            if (messages?.Value == null)
                return emails;

            foreach (var message in messages.Value)
            {
                emails.Add(new MailModel
                {
                    From = message.From?.EmailAddress?.Address ?? "(unknown sender)",
                    Subject = message.Subject ?? "(no subject)",
                    ReceivedDate = message.ReceivedDateTime?.DateTime ?? DateTime.Now,
                    BodyText = message.Body?.Content,
                    BodyHtml = message.Body?.Content
                });
            }

            return emails;
        }

        
        private GraphServiceClient GetGraphServiceClient()
        {
            var clientSecretCredential = new ClientSecretCredential(
                tenantId: _config.OutlookGraph.TenantId,
                clientId: _config.OutlookGraph.ClientId,
                clientSecret: _config.OutlookGraph.ClientSecret
            );

            string[] scopes = new[] { "https://graph.microsoft.com/.default" };

            var graphClient = new GraphServiceClient(clientSecretCredential, scopes);
            return graphClient;
        }
    }
}
