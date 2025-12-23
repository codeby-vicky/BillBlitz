using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization; // Requires System.Web.Extensions Reference
using BillBlitz.Models;
using System.Collections.Generic;

namespace BillBlitz.Services
{
    public class AiService
    {
        private static readonly HttpClient _client = new HttpClient();
        private const string OllamaUrl = "http://localhost:11434/api/generate";

        public async Task<GeneratedInvoiceData> GenerateBillFromText(string userPrompt)
        {
            try
            {
                // Strict System Prompt to force JSON output
                var systemPrompt = "You are a billing assistant. Extract invoice details from the user text. " +
                                   "Return ONLY valid JSON with no extra text. " +
                                   "Format: { \"CustomerName\": \"string\", \"CustomerPhone\": \"string\", " +
                                   "\"Items\": [ { \"ItemName\": \"string\", \"Quantity\": int, \"Rate\": double } ] }. " +
                                   "If phone or name is missing, use 'Unknown'.";

                var payload = new
                {
                    model = "llama3",
                    prompt = $"{systemPrompt}\n\nUser Input: {userPrompt}\n\nJSON:",
                    stream = false
                };

                var serializer = new JavaScriptSerializer();
                var jsonPayload = serializer.Serialize(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync(OllamaUrl, content);
                var responseString = await response.Content.ReadAsStringAsync();

                // Parse Ollama Response
                var dict = serializer.Deserialize<Dictionary<string, object>>(responseString);
                if (dict.ContainsKey("response"))
                {
                    string aiResponse = dict["response"].ToString();
                    return serializer.Deserialize<GeneratedInvoiceData>(aiResponse);
                }
            }
            catch (Exception)
            {
                // Fallback or Error Handling
            }
            return null;
        }
    }
}