using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Portal.Controllers;

/// <summary>Account endpoints (demo; intentionally vulnerable).</summary>
[ApiController]
[Route("accounts")]
public class AccountsController : ControllerBase
{
    private const string DocumentsDir = "/srv/documents";

    // Query text is built from request input.
    [HttpGet("search")]
    public IActionResult Search(string owner)
    {
        using var connection = new SqlConnection(Environment.GetEnvironmentVariable("PORTAL_DB"));
        using var command = new SqlCommand("SELECT Id, Name FROM Accounts WHERE Owner = '" + owner + "'", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        return Ok(reader.HasRows);
    }

    // The requested name is joined to the documents directory without a containment check.
    [HttpGet("documents")]
    public IActionResult Document(string name)
    {
        return Content(System.IO.File.ReadAllText(Path.Combine(DocumentsDir, name)));
    }

    // A shell command is built from request input.
    [HttpPost("archive")]
    public IActionResult Archive(string period)
    {
        var process = Process.Start("/bin/sh", "-c \"tar -czf /tmp/archive.tgz /srv/accounts/" + period + "\"");
        process.WaitForExit();
        return Ok(process.ExitCode);
    }

    // After sign-in the user is sent wherever `returnUrl` points.
    [HttpGet("signed-in")]
    public IActionResult SignedIn(string returnUrl)
    {
        return Redirect(returnUrl);
    }

    // Greeting echoes the name into HTML without encoding.
    [HttpGet("hello")]
    public IActionResult Hello(string name)
    {
        return Content("<h1>Hello " + name + "</h1>", "text/html");
    }
}
