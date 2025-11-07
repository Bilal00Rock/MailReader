using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailReader.Models
{
    public class MailConfig
    {
        public string Provider { get; set; }
        public ImapConfig Imap { get; set; }
        public Pop3Config Pop3 { get; set; }
        public OutlookGraphConfig OutlookGraph { get; set; }
        public int FetchLimit { get; set; } = 20;
        public int RefreshInterval { get; set; } = 2;
    }

    public class ImapConfig
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class Pop3Config
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

    }

    public class OutlookGraphConfig
    {
        public string ClientId { get; set; }
        public string TenantId { get; set; }
        public string ClientSecret { get; set; }
    }
}
