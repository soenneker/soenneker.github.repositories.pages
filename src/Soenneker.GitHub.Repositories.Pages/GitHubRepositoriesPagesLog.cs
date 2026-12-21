using Microsoft.Extensions.Logging;
using System;

namespace Soenneker.GitHub.Repositories.Pages;

internal static class GitHubRepositoriesPagesLog
{
    internal static readonly Action<ILogger, string?, string?, Exception?> Get =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Getting GitHub Pages information for repo ({owner}/{repo})...");

    internal static readonly Action<ILogger, string?, string?, Exception?> NotConfigured =
        LoggerMessage.Define<string?, string?>(LogLevel.Debug, default, "GitHub Pages is not configured for {owner}/{repo}");

    internal static readonly Action<ILogger, string?, string?, Exception?> Create =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Creating GitHub Pages site for repo ({owner}/{repo})...");

    internal static readonly Action<ILogger, string?, string?, Exception?> Update =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Updating GitHub Pages site for repo ({owner}/{repo})...");

    internal static readonly Action<ILogger, string?, string?, Exception?> Delete =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Deleting GitHub Pages site for repo ({owner}/{repo})...");
}
