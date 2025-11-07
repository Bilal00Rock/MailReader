using System;
using System.IO;
using System.Windows.Forms;
using MailReader.Models;
using Newtonsoft.Json;

namespace MailReader.Units
{
    public static class ConfigManager
    {
        private const string ConfigFileName = "mail.config.json";

        public static MailConfig LoadConfig()
        {
            string sourcePath = Path.Combine(Application.StartupPath, @"..\..\Resources\", ConfigFileName);
            string destPath = Path.Combine(Application.StartupPath, ConfigFileName);

            try
            {
                // Only copy from Resources if the config file does NOT already exist
                if (!File.Exists(destPath))
                {
                    // Copy config from Resources to output folder if available
                    if (File.Exists(sourcePath))
                    {
                        File.Copy(sourcePath, destPath, true);
                    }
                    else if (!File.Exists(destPath))
                    {
                        MessageBox.Show("No configuration file found! Please create or save a config first.",
                            "Missing Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return new MailConfig();
                    }
                }
                string json = File.ReadAllText(destPath);
                var config = JsonConvert.DeserializeObject<MailConfig>(json);

                // Initialize nested configs if null
                if (config.Imap == null) config.Imap = new ImapConfig();
                if (config.Pop3 == null) config.Pop3 = new Pop3Config();
                if (config.OutlookGraph == null) config.OutlookGraph = new OutlookGraphConfig();

                return config;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading configuration:\n{ex.Message}",
                    "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new MailConfig();
            }
        }

        public static void SaveConfig(MailConfig config)
        {
            try
            {
                string destPath = Path.Combine(Application.StartupPath, ConfigFileName);

                // Ensure directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(destPath));

                string json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(destPath, json);

                MessageBox.Show("Configuration saved successfully!",
                    "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving configuration:\n{ex.Message}",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
