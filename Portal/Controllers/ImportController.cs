using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Portal.Controllers;

/// <summary>Import endpoints (demo; intentionally vulnerable).</summary>
[ApiController]
[Route("import")]
public class ImportController : ControllerBase
{
    private static readonly HttpClient Http = new();

    // JSON from the client may name any .NET type to create.
    [HttpPost("settings")]
    public IActionResult Settings([FromBody] string json)
    {
        var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
        var value = JsonConvert.DeserializeObject(json, settings);
        return Ok(value?.GetType().Name);
    }

    // The server fetches any URL the caller supplies.
    [HttpGet("remote")]
    public async Task<IActionResult> Remote(string url)
    {
        var body = await Http.GetStringAsync(url);
        return Ok(body.Length);
    }

    // A regular expression is built from request input.
    [HttpGet("match")]
    public IActionResult Match(string pattern, string text)
    {
        return Ok(Regex.IsMatch(text, pattern));
    }

    // Card numbers are "protected" with DES and fingerprinted with MD5.
    public static byte[] Protect(string cardNumber)
    {
        using var des = DES.Create();
        using var encryptor = des.CreateEncryptor();
        var data = Encoding.UTF8.GetBytes(cardNumber);
        return encryptor.TransformFinalBlock(data, 0, data.Length);
    }

    public static byte[] Fingerprint(string cardNumber) => MD5.HashData(Encoding.UTF8.GetBytes(cardNumber));
}
