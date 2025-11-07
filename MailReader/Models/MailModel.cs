using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailReader.Models
{
    public class MailModel
    {
        public string From { get; set; }
        public string Subject { get; set; }
        public DateTime ReceivedDate { get; set; }
        public bool IsRead { get; set; }
        public string BodyText { get; set; }
        public string BodyHtml { get; set; }
    }
}
