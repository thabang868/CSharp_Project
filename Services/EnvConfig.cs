using System;
using System.Collections.Generic;
using System.IO;

namespace InternManagementSystem.Services
{
    /// <summary>
    /// Reads key=value pairs from a .env file in the application directory.
    /// Credentials are kept out of source control and App.config.
    /// </summary>
    public static class EnvConfig
    {
        private static Dictionary<string, string> _cache;

        private static Dictionary<string, string> Load()
        {
            if (_cache != null) return _cache;

            _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Search: exe directory → up to 3 parent directories
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string envPath = null;
            for (int i = 0; i < 4; i++)
            {
                string candidate = Path.Combine(dir, ".env");
                if (File.Exists(candidate)) { envPath = candidate; break; }
                string parent = Path.GetDirectoryName(dir);
                if (parent == null || parent == dir) break;
                dir = parent;
            }

            if (envPath == null) return _cache;

            foreach (string raw in File.ReadAllLines(envPath))
            {
                string line = raw.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq < 1) continue;
                string key   = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();
                _cache[key] = value;
            }
            return _cache;
        }

        public static string Get(string key, string defaultValue = "")
        {
            string val;
            return Load().TryGetValue(key, out val) ? val : defaultValue;
        }

        // ── Convenience properties ─────────────────────────────────────────────
        public static string ApiKey         => Get("AZURE_OPENAI_API_KEY");
        public static string Endpoint       => Get("AZURE_OPENAI_ENDPOINT");
        public static string DeploymentName => Get("AZURE_DEPLOYMENT_NAME", "gpt-4o-mini");
        public static string ApiVersion     => Get("AZURE_OPENAI_API_VERSION", "2024-12-01-preview");

        public static bool IsConfigured =>
            !string.IsNullOrWhiteSpace(ApiKey) &&
            !string.IsNullOrWhiteSpace(Endpoint);
    }
}
