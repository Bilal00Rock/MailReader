using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MailReader.Models;
using MailReader.Units;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MailReader.Services
{
    public class ImapService : IMailService
    {
        private readonly MailConfig _config;
        private ImapClient _client;
        private CancellationTokenSource _cancelSource;

        // Lock object to prevent multi-thread conflicts on _client
        private readonly object _lock = new object();

        // Event fired when new mail arrives
        public event EventHandler NewMailArrived;

        public ImapService(MailConfig config)
        {
            _config = config;
        }

        public async Task<List<MailModel>> FetchLatestEmailsAsync()
        {
            var emails = new List<MailModel>();

            using (var client = new ImapClient())
            {
                try
                {
                    client.SslProtocols = System.Security.Authentication.SslProtocols.Tls;
                    await client.ConnectAsync(_config.Imap.Host, _config.Imap.Port, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(_config.Imap.Username, _config.Imap.Password);

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    var uids = await inbox.SearchAsync(SearchQuery.All);
                    if (uids.Count == 0)
                        return emails;

                    var latestUids = uids.Skip(Math.Max(0, uids.Count - _config.FetchLimit)).ToList();
                    var summaries = await inbox.FetchAsync(
                        latestUids,
                        MessageSummaryItems.Envelope | MessageSummaryItems.Flags | MessageSummaryItems.InternalDate
                    );

                    foreach (var summary in summaries.Reverse())
                    {
                        var message = await inbox.GetMessageAsync(summary.UniqueId);
                        bool isSeen = summary.Flags.HasValue &&
                                      summary.Flags.Value.HasFlag(MessageFlags.Seen);

                        emails.Add(new MailModel
                        {
                            From = message.From?.ToString() ?? "(unknown sender)",
                            Subject = message.Subject ?? "(no subject)",
                            ReceivedDate = message.Date.LocalDateTime,
                            IsRead = isSeen,
                            BodyText = message.TextBody,
                            BodyHtml = message.HtmlBody
                        });
                    }

                    await client.DisconnectAsync(true);
                }
                catch (Exception ex)
                {
                    throw new Exception($"IMAP connection failed: {ex.Message}");
                }
            }

            return emails;
        }

        public async Task StartListeningAsync()
        {
            _cancelSource = new CancellationTokenSource();
            _client = new ImapClient();

            try
            {
                _client.SslProtocols = System.Security.Authentication.SslProtocols.Tls;
                await _client.ConnectAsync(_config.Imap.Host, _config.Imap.Port, SecureSocketOptions.SslOnConnect);
                await _client.AuthenticateAsync(_config.Imap.Username, _config.Imap.Password);

                var inbox = _client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                inbox.CountChanged += (s, e) =>
                {
                    NewMailArrived?.Invoke(this, EventArgs.Empty);
                };

                while (!_cancelSource.Token.IsCancellationRequested)
                {
                    try
                    {
                        await _client.IdleAsync(_cancelSource.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        // expected on stop
                    }
                    catch
                    {
                        await Task.Delay(2000);
                        await ReconnectAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"IMAP IDLE failed: {ex.Message}");
            }
        }

        public async Task StopListeningAsync()
        {
            try
            {
                if (_cancelSource == null)
                    return;

                _cancelSource.Cancel();
                await Task.Delay(500); // give time for IDLE to stop

                lock (_lock)
                {
                    if (_client != null)
                    {
                        if (_client.IsConnected)
                            _client.Disconnect(true);

                        _client.Dispose();
                        _client = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error  stopping IMAP listener :\n{ex.Message}",
                    " Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ReconnectAsync()
        {
            try
            {
                if (_client == null)
                    _client = new ImapClient();

                if (!_client.IsConnected)
                    await _client.ConnectAsync(_config.Imap.Host, _config.Imap.Port, SecureSocketOptions.SslOnConnect);

                if (!_client.IsAuthenticated)
                    await _client.AuthenticateAsync(_config.Imap.Username, _config.Imap.Password);
            }
            catch
            {
                // silently retry later
            }
        }
    }
}
