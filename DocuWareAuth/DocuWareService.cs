using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text;

namespace DocuWareAuth
{
    public class DocuWareService
    {
        private readonly HttpClient _httpClient;
        private readonly string _accessToken;

        public DocuWareService(string accessToken)
        {
            _httpClient = new HttpClient();
            _accessToken = accessToken;
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<string> CreateDataRecordAsync(string baseUrl, string cabinetId, List<DocumentField> fields)
        {
            var createUrl = $"{baseUrl.TrimEnd('/')}/DocuWare/Platform/FileCabinets/{cabinetId}/Documents";

            var payload = new
            {
                Fields = fields
            };

            // Serialize with options to ensure correct casing if needed, though usually PascalCase or specific names are required.
            // DocuWare often respects the exact property names provided.
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(createUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to create data record: {response.StatusCode} - {error}");
            }

            // Read the response to get the ID of the created document
            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);
            if (doc.RootElement.TryGetProperty("Id", out var idElement))
            {
                return idElement.ToString();
            }

            return "Created (ID not found in response)";
        }
    }

    // Helper classes for the JSON structure
    public class DocumentField
    {
        public string FieldName { get; set; }
        public object Item { get; set; }
        public string ItemElementName { get; set; }
    }

    public class TableData
    {
        public List<TableRow> Row { get; set; } = new List<TableRow>();
    }

    public class TableRow
    {
        public List<DocumentField> Column { get; set; } = new List<DocumentField>();
    }
}
