using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InternManagementSystem.Services
{
    /// <summary>
    /// Thin wrapper around the Azure OpenAI Chat Completions endpoint.
    /// Credentials are read from the .env file via EnvConfig.
    /// </summary>
    public static class AzureOpenAIService
    {
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        /// <summary>
        /// Sends a multi-turn conversation to Azure OpenAI and returns the assistant reply.
        /// </summary>
        /// <param name="userMessage">The latest user message.</param>
        /// <param name="systemPrompt">The system role context.</param>
        /// <param name="history">Previous turns: list of (role, content) where role is "user" or "assistant".</param>
        public static string Ask(string userMessage, string systemPrompt,
                                  List<(string role, string content)> history = null)
        {
            try
            {
                return Task.Run(() => AskAsync(userMessage, systemPrompt, history))
                           .GetAwaiter().GetResult();
            }
            catch (AggregateException ae)
            {
                return "⚠  AI service error: " + ae.InnerException?.Message;
            }
            catch (Exception ex)
            {
                return "⚠  AI service error: " + ex.Message;
            }
        }

        private static async Task<string> AskAsync(string userMessage, string systemPrompt,
                                                     List<(string role, string content)> history)
        {
            if (!EnvConfig.IsConfigured)
                return "⚠  Azure OpenAI is not configured. Check your .env file.";

            // Build messages array
            var messages = new List<object>
            {
                new { role = "system", content = systemPrompt }
            };

            if (history != null)
                foreach (var (r, c) in history)
                    messages.Add(new { role = r, content = c });

            messages.Add(new { role = "user", content = userMessage });

            var payload = new
            {
                messages,
                max_tokens  = 1000,
                temperature = 0.7
            };

            string json = JsonConvert.SerializeObject(payload);
            string url  = $"{EnvConfig.Endpoint.TrimEnd('/')}/openai/deployments/" +
                          $"{EnvConfig.DeploymentName}/chat/completions?api-version={EnvConfig.ApiVersion}";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("api-key", EnvConfig.ApiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var response = await _http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        return $"⚠  Azure API error {(int)response.StatusCode}: {body}";

                    var jObj    = JObject.Parse(body);
                    string text = jObj["choices"]?[0]?["message"]?["content"]?.ToString() ?? "";
                    return text.Trim();
                }
            }
        }
    }
}
