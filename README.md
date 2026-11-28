# sutura-demo-portal-dotnet

**Intentionally vulnerable demo application. Do not deploy. Contains no real secrets.**

A small C# / ASP.NET Core customer portal used to demonstrate TCS Sutura, an AI-assisted
vulnerability remediation console. GitHub code scanning (CodeQL) and Dependabot report the
weaknesses below; fixes arrive as pull requests for human review.

Deliberate weaknesses: string-built SQL, unchecked file paths, shell commands from input,
open redirect, reflected HTML, unsafe JSON type handling, server-side requests to
caller-supplied URLs, regular expressions from input, DES and MD5, and outdated NuGet
packages. There is no exploit code. All data is fictional.
