using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ViskarBim.Testing
{
    public class JenkinsFailureNotifier
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string N8nTriageUrl = "http://localhost:5678/webhook-test/cicd-triage";

        public static async Task ReportTestFailureAsync(string jobName, string commitHash, string testName, string stackTrace)
        {
            var payload = new
            {
                job = jobName,
                status = "FAILED",
                commit = commitHash,
                failedTest = testName,
                stackTrace = stackTrace,
                timestamp = DateTime.UtcNow.ToString("o")
            };

            string json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(N8nTriageUrl, content);
            response.EnsureSuccessStatusCode();
        }
    }
}