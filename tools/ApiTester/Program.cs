using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

Console.WriteLine("ApiTester starting...");
var baseUrl = "http://localhost:5136";
using var client = new HttpClient();

async Task<HttpResponseMessage> PostJson(string url, object body)
{
    var json = JsonSerializer.Serialize(body);
    var content = new StringContent(json, Encoding.UTF8, "application/json");
    return await client.PostAsync(url, content);
}

// Register
var registerBody = new { FirstName = "Auto", LastName = "Tester", UserName = "autotestcli", Email = "autotestcli@example.com", Password = "Password123!" };
var regResp = await PostJson(baseUrl + "/api/Auth/register", registerBody);
Console.WriteLine($"Register: {(int)regResp.StatusCode} {regResp.ReasonPhrase}");
var regText = await regResp.Content.ReadAsStringAsync();
Console.WriteLine(regText);

// Login
var loginBody = new { email = "autotestcli@example.com", password = "Password123!" };
var loginResp = await PostJson(baseUrl + "/api/Auth/login", loginBody);
Console.WriteLine($"Login: {(int)loginResp.StatusCode} {loginResp.ReasonPhrase}");
var loginText = await loginResp.Content.ReadAsStringAsync();
Console.WriteLine(loginText);

if (loginResp.IsSuccessStatusCode)
{
    var doc = JsonDocument.Parse(loginText);
    var token = doc.RootElement.GetProperty("token").GetString();
    Console.WriteLine($"Token: {token?.Substring(0,20)}...");

    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    var bookResp = await client.GetAsync(baseUrl + "/api/Book");
    Console.WriteLine($"GET /api/Book with token: {(int)bookResp.StatusCode}");
    var bookText = await bookResp.Content.ReadAsStringAsync();
    Console.WriteLine(bookText);

    // without token
    client.DefaultRequestHeaders.Authorization = null;
    var bookNo = await client.GetAsync(baseUrl + "/api/Book");
    Console.WriteLine($"GET /api/Book without token: {(int)bookNo.StatusCode}");
}

Console.WriteLine("Done");
