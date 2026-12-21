using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;

namespace Soenneker.GitHub.Repositories.Pages.Tests;

public sealed class RequestTests
{
    [Test]
    public async Task Page_lookup_preserves_the_repository_path(CancellationToken cancellationToken)
    {
        using var client = new LocalGitHubClient(request => request.RequestUri!.AbsolutePath == "/repos/owner/repo/pages"
            ? "{}"
            : throw new InvalidOperationException("Unexpected page endpoint."));
        var util = new GitHubRepositoriesPagesUtil(NullLogger<GitHubRepositoriesPagesUtil>.Instance, client);
        if (await util.Get("owner", "repo", cancellationToken) is null || client.Calls != 1)
            throw new InvalidOperationException("Expected one page lookup.");
    }
}
