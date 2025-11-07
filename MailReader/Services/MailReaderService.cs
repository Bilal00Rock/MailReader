using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MailReader.Models;
using MailReader.Units;

namespace MailReader.Services
{
    public class MailReaderService
    {
        private readonly MailConfig _config;
        private readonly IMailService _service;

        public MailReaderService(MailConfig config)
        {
            _config = config;

            switch (_config.Provider?.ToUpper())
            {
                case "IMAP":
                    _service = new ImapService(config);
                    break;

                case "POP3":
                    _service = new Pop3Service(config);
                    break;

                case "OUTLOOKGRAPH":
                case "GRAPH":
                case "OUTLOOK":
                    _service = new OutlookGraphService(config);
                    break;

                default:
                    throw new Exception($"Unknown mail provider: {_config.Provider}");
            }
        }

        public async Task<List<MailModel>> FetchLatestEmailsAsync()
        {
            if (_service == null)
                throw new InvalidOperationException("Mail service not initialized.");

            return await _service.FetchLatestEmailsAsync();
        }
    }
}
