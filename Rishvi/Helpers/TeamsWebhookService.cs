namespace Rishvi.Helpers
{
    public class TeamsWebhookService
    {
        private readonly HttpClient _httpClient;
        private readonly string _webhookUrl;

        public TeamsWebhookService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _webhookUrl = "https://defaultc3975143b6aa49f5b2c407a21480f1.5c.environment.api.powerplatform.com:443/powerautomate/automations/direct/workflows/5e9e2f9b6726494f87852e6d34bdbed3/triggers/manual/paths/invoke/?api-version=1&tenantId=tId&environmentName=Default-c3975143-b6aa-49f5-b2c4-07a21480f15c&sp=%2Ftriggers%2Fmanual%2Frun&sv=1.0&sig=SZR5cMLhvm_X9ajrpqiBjuJafTcuwe01vBvJGUKISMY";
        }

        public async Task SendAisteticApiErrorAsync(string aiId, string errorMessage, string baseUrl, string apiurl)
        {
            try
            {
                var timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
                var payload = new
                {
                    attachments = new[]
                    {
                    new
                    {
                        contentType = "application/vnd.microsoft.card.adaptive",
                        content = new
                        {
                            type = "AdaptiveCard",
                            version = "1.0",
                            body = new object[]
                            {
                                new {
                                    type = "TextBlock",
                                    text = "🚨 Aistetic API Failed Alert",
                                    weight = "Bolder",
                                    size = "Large",
                                    color = "Attention"
                                },
                                new {
                                    type = "TextBlock",
                                    text = $"API Failed for AI ID: **{aiId}**",
                                    wrap = true
                                },new {
                                    type = "TextBlock",
                                    text = $"API Url: **{baseUrl}{apiurl}**",
                                    wrap = true
                                },
                                new {
                                    type = "TextBlock",
                                    text = $"API called at: **{timestamp}**",
                                    wrap = true
                                },
                                new {
                                    type = "TextBlock",
                                    text = "Error Message:",
                                    weight = "Bolder",
                                    wrap = true
                                },
                                new {
                                    type = "TextBlock",
                                    text = errorMessage,
                                    wrap = true,
                                    color = "Warning"
                                }
                            }
                        }
                    }
                }
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_webhookUrl, content);
                response.EnsureSuccessStatusCode();
            }
            catch 
            {
                //ignore error generated while sending to team
            }
        }
    }
}
