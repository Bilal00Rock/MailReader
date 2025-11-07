# 📧 MailReader — Modern .NET WinForms Email Client

A lightweight **C# .NET Framework (4.6.2)** desktop application for reading emails via **IMAP**, **POP3**, or **Microsoft Outlook Graph API**.  
Designed with a clean, responsive UI, and built with **MailKit**, **MimeKit**, and **Microsoft Graph SDK**.

---

## 🚀 Features

- ✅ **Multi-Provider Support**
  - **IMAP** (Gmail, Yahoo, Outlook, etc.)
  - **POP3**
  - **Outlook Graph API** (**not Testable***)

- 📬 **Real-Time Updates** using IMAP IDLE  
  (automatically fetches new emails as they arrive)

- 🔁 **Manual & Auto Refresh** of mailbox

- 🧩 **Configurable Provider Settings**
  - Saved in a `mail.config.json` file
  - Editable via built-in Config Form

- 💅 **Modern UI**
  - Custom-styled DataGridView
  - Responsive column layout
  - Hover effects & color themes

- 🔐 **Secure Authentication**
  - TLS/SSL for IMAP and POP3

---

## 🏗️ Project Structure
```
MailReader/
│
├── Models/
│ ├── MailModel.cs  
│ └── MailConfig.cs
│
├── Services/
│ ├── ImapService.cs
│ ├── Pop3Service.cs
│ ├── OutlookGraphService.cs
│ ├── MailReaderService.cs
│
├── Units/
│ └── ConfigManager.cs
│
├── Views/
│ ├── MailDetailForm.cs
│ └── ConfigForm.cs
│
├── Resources/
│ └── mail.config.json
│
├── App.config
├── MainForm.cs
├── Program.cs
└── README.md
```

## ⚙️ Configuration

The app loads settings from `mail.config.json`, located in the **Resources** folder.

### Example Configuration

```json
{
  "Provider": "Imap",
  "Imap": {
    "Host": "imap.Example.com",
    "Port": 993,
    "Username": "your@email.com",
    "Password": "your-Password"
  },
  "Pop3": {
    "Host": "pop.Example.com",
    "Port": 995,
    "Username": "your@email.com",
    "Password": "your-Password"
  },
  "OutlookGraph": {
    "ClientId": "ClientId-key",
    "TenantId": "TenantId-key",
    "ClientSecret": "ClientSecret-key"
  },
  "FetchLimit": 20,
  "RefreshInterval": 2
}
```
## How It Works
### 📨 1. Load Configuration

When the app starts, it reads mail.config.json using ConfigManager.

### 📥 2. Fetch Emails

- Depending on the selected provider:

- ImapService → uses MailKit.ImapClient

- Pop3Service → uses MailKit.Pop3Client

- OutlookGraphService → uses GraphServiceClient (Azure registration required) (**not Testable***)

### 🔔 3. IMAP IDLE Listening

When using IMAP, the app stays connected and receives push Desktop notifications for new emails.
When a new message arrives, the DataGridView refreshes automatically.

### 🧹 4. Clean Shutdown

When you close the form:

The IMAP listener gracefully disconnects (StopListeningAsync)

Resources are properly disposed to prevent background thread conflicts

| Component          | Description                                                             |
| ------------------ | ----------------------------------------------------------------------- |
| **MainForm**       | Displays email list with columns (From, Subject, Received, Read)        |
| **MailDetailForm** | Opens on double-click to show full message body                         |
| **ConfigForm**     | Lets you choose provider (IMAP, POP3, Outlook) and save new credentials |
| **Status Label**   | Shows current connection, refresh, or error messages                    |
| **Timer**          | Auto-refreshes inbox based on config interval                           |
| **Refresh Button**          | refreshes inbox based on user click                           |
______

| Library                                                     | Purpose                                 |
| ----------------------------------------------------------- | --------------------------------------- |
| [MailKit](https://github.com/jstedfast/MailKit)             | IMAP & POP3 email handling              |
| [MimeKit](https://github.com/jstedfast/MimeKit)             | MIME message parsing                    |
| [Newtonsoft.Json](https://www.newtonsoft.com/json)          | Config serialization                    |
| [Microsoft.Graph](https://learn.microsoft.com/en-us/graph/) | (Optional) Microsoft Outlook API access |
| [.NET Framework 4.6.2](https://dotnet.microsoft.com/)       | Application target runtime              |

## 🔑 Outlook Graph Setup (Optional)

If you plan to use Outlook Graph API:

Register your app in Azure Active Directory (https://portal.azure.com
)

Note down:

- **Client ID**

- **Tenant ID**

- **Client Secret**

Enter them in the Config Form or mail.config.json file.

#### ⚠️ Outlook Graph integration is optional and currently requires Azure app registration and is not fully tested.


## 🖥️ Usage

```Run the app in Visual Studio.```

```Go to Settings → Config Form.```

```Choose your email provider and enter credentials.```

```Click Save.```

```Main window loads and starts fetching emails.```

```Double-click any email to open the full content.```
## 🧑‍💻 Author

Developed by: Bilal Sepahi

Tech Stack: C#, WinForms, MailKit, Newtonsoft.Json, .NetFramework

## 📄 License

This project is open-source and available for personal and educational use.
All third-party libraries retain their respective licenses.



## 🧩 Troubleshooting

### Gmail Login Failed (IMAP/POP3)
- Ensure **IMAP** is enabled in your Gmail settings.
- Use an **App Password** if 2-Factor Authentication is turned on.
- Check: https://myaccount.google.com/apppasswords

### Certificate or SSL Errors
- Make sure the PC’s date/time is correct.
- Try connecting with `SecureSocketOptions.Auto` if your provider uses STARTTLS.

### POP3 Returns 0 Messages
- Enable “Allow POP for all mail” in your provider’s settings.
- Some providers only allow POP access to unread emails.

## 📨 “MailReader — A minimal, modern way to explore your inbox.”