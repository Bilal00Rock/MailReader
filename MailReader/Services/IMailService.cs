using MailReader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailReader.Services
{
    public interface IMailService
    {
        Task<List<MailModel>> FetchLatestEmailsAsync();
    }
}
