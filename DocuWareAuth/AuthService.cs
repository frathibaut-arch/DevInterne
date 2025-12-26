using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace DocuWareAuth
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> AuthenticateAsync(string authorityUrl, string clientId, string clientSecret, string username, string password)
        {
            // Usually DocuWare Identity Server token endpoint is at /DocuWare/Identity/server/connect/token
            // Adjust the URL if necessary based on your specific DocuWare setup (Cloud vs On-Premise)

            // Allow flexibility if the user provides the full token URL or just the base URL
            string tokenUrl = authorityUrl;
            if (!tokenUrl.EndsWith("/connect/token"))
            {
                tokenUrl = tokenUrl.TrimEnd('/') + "/DocuWare/Identity/server/connect/token";
            }

            var requestBody = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("client_secret", clientSecret),
                new KeyValuePair<string, string>("username", username),
                new KeyValuePair<string, string>("password", password),
                new KeyValuePair<string, string>("scope", "docuware.platform")
            });

            try
            {
                var response = await _httpClient.PostAsync(tokenUrl, requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Authentication failed. Status Code: {response.StatusCode}. Response: {errorContent}");
                }

                var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
                return tokenResponse?.AccessToken;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during authentication: {ex.Message}");
                throw;
            }
        }
    }
}
