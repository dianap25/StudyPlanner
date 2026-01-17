using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Globalization;


namespace IPS.Services;


public record OAuthToken(string Token, string Secret);

public record UsosUserDto(
    string Id,
    string FirstName,
    string LastName,
    string Email
);


public class UsosService
{
    private readonly IConfiguration _config;
    private readonly HttpClient _http;

    private string UsosBase => _config["Usos:BaseUrl"]!;
    private string ConsumerKey => _config["Usos:ConsumerKey"]!;
    private string ConsumerSecret => _config["Usos:ConsumerSecret"]!;
    private string CallbackUrl => _config["Usos:CallbackUrl"]!;

    public UsosService(IConfiguration config, HttpClient http)
    {
        _config = config;
        _http = http;
    }

    private string BuildOAuthHeader(
        string? token,
        string? tokenSecret,
        string url,
        string method = "POST",
        string? callback = null,
        string? verifier = null,
        SortedDictionary<string,string>? extraParams = null
        )
    {
        var p = new SortedDictionary<string, string>
        {
            ["oauth_consumer_key"] = ConsumerKey,
            ["oauth_nonce"] = Guid.NewGuid().ToString("N"),
            ["oauth_signature_method"] = "HMAC-SHA1",
            ["oauth_timestamp"] =     DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
            ["oauth_version"] = "1.0"
        };

        if (token != null) p["oauth_token"] = token;
        if (callback != null) p["oauth_callback"] = callback;
        if (verifier != null) p["oauth_verifier"] = verifier;

        var allParams = new SortedDictionary<string, string>(p);
        if (extraParams != null)
            foreach (var kv in extraParams)
                allParams[kv.Key] = kv.Value;

        var signature = ComputeSignature(allParams, tokenSecret, url, method);
        p["oauth_signature"] = signature;
        

        return "OAuth " + string.Join(", ",
            p.Select(kv => $"{kv.Key}=\"{Uri.EscapeDataString(kv.Value)}\""));
    }

    private string ComputeSignature(
        SortedDictionary<string, string> parameters,
        string? tokenSecret, string url, string method = "POST")
    {
        var paramString = string.Join("&",
            parameters.Select(kv =>
                $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));

        var baseString =
            method + "&" +
            Uri.EscapeDataString(url) +
            "&" +
            Uri.EscapeDataString(paramString);

        var key = $"{ConsumerSecret}&{tokenSecret ?? ""}";
        #pragma warning disable CA5350
        using var hmac = new HMACSHA1(Encoding.ASCII.GetBytes(key));
        #pragma warning restore CA5350
        return Convert.ToBase64String(
            hmac.ComputeHash(Encoding.ASCII.GetBytes(baseString))
        );
    }



    public async Task<OAuthToken> GetRequestTokenAsync()
    {
        var url = $"{UsosBase}/services/oauth/request_token";
        var header = BuildOAuthHeader(
            token: null,
            tokenSecret: null,
            callback: CallbackUrl,
            url: url
        );

        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Headers.Add("Authorization", header);



        var res = await _http.SendAsync(req);
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadAsStringAsync();
        var qs = QueryHelpers.ParseQuery(body);

        return new OAuthToken(
            qs["oauth_token"]!,
            qs["oauth_token_secret"]!
        );
    }

    public async Task<OAuthToken> GetAccessTokenAsync(string oauthToken, string oauthVerifier, string requestTokenSecret)

    {
        var url = $"{UsosBase}/services/oauth/access_token";
        var header = BuildOAuthHeader(
            token: oauthToken,
            tokenSecret: requestTokenSecret,
            verifier: oauthVerifier,
            url: url
        );

        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Headers.Add("Authorization", header);


        var res = await _http.SendAsync(req);
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadAsStringAsync();
        var qs = QueryHelpers.ParseQuery(body);

        return new OAuthToken(
            qs["oauth_token"]!,
            qs["oauth_token_secret"]!
        );
    }

    public async Task<UsosUserDto> GetUserAsync(OAuthToken access)
    {   
        if (access!=null)
        {
            var url = $"{UsosBase}/services/users/user";
            var queryParams = new SortedDictionary<string, string>
            {
                ["fields"] = "id|first_name|last_name|email"
            };
            var header = BuildOAuthHeader(
                token: access.Token,
                tokenSecret: access.Secret,
                url: url,
                extraParams: queryParams,
                method: "GET"
            );
            var queryString = string.Join("&", queryParams.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
            using var req = new HttpRequestMessage(HttpMethod.Get, $"{url}?{queryString}");
            req.Headers.Add("Authorization", header);
            
            Console.WriteLine(header);
            

            var res = await _http.SendAsync(req);
            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var u = doc.RootElement;

            return new UsosUserDto(
                u.GetProperty("id").GetString()!,
                u.GetProperty("first_name").GetString()!,
                u.GetProperty("last_name").GetString()!,
                u.GetProperty("email").GetString()!
            );
        }
        return new UsosUserDto("0", "", "", "");
    }


}