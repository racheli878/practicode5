using Microsoft.Extensions.Options;
using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubOptions _options;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _options = options.Value;
            _client = new GitHubClient(new ProductHeaderValue("CVSite"))
            {
                Credentials = new Credentials(_options.Token)
            };
        }
        public async Task<List<RepoInfo>> GetPortfolio()
        {
            var repos = await _client.Repository.GetAllForUser(_options.UserName);
            var result = new List<RepoInfo>();

            foreach (var repo in repos)
            {
                var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);
                var pullRequests = await _client.PullRequest.GetAllForRepository(
                    repo.Owner.Login, repo.Name,
                    new PullRequestRequest { State = ItemStateFilter.All });

                result.Add(new RepoInfo
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = repo.PushedAt,
                    Stars = repo.StargazersCount,
                    PullRequests = pullRequests.Count,
                    HomepageUrl = repo.Homepage
                });
            }

            return result;
        }

        public async Task<List<RepoInfo>> SearchRepositories(string? name, string? language, string? user)
        {
            var request = new SearchRepositoriesRequest(name ?? "");

            if (!string.IsNullOrEmpty(language) && Enum.TryParse<Language>(language, true, out var lang))
                request.Language = lang;

            if (!string.IsNullOrEmpty(user))
                request.User = user;

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(repo => new RepoInfo
            {
                Name = repo.Name,
                Stars = repo.StargazersCount,
                LastCommit = repo.PushedAt,
                HomepageUrl = repo.Homepage
            }).ToList();
        }

        public async Task<DateTimeOffset?> GetLastActivity()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _options.UserName,
                new ApiOptions { PageSize = 1, PageCount = 1 });

            return events.FirstOrDefault()?.CreatedAt;
        }
    }
}
