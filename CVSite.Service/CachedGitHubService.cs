using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private const string PortfolioKey = "portfolio";

        private const string ActivityKey = "lastActivity";

        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;

        public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<List<RepoInfo>> GetPortfolio()
        {
            var lastActivity = await _inner.GetLastActivity();

            if (_cache.TryGetValue(PortfolioKey, out List<RepoInfo>? cached) && cached != null
                && _cache.TryGetValue(ActivityKey, out DateTimeOffset? cachedActivity)
                && cachedActivity == lastActivity)
            {
                return cached;
            }

            var portfolio = await _inner.GetPortfolio();
            _cache.Set(PortfolioKey, portfolio);
            _cache.Set<DateTimeOffset?>(ActivityKey, lastActivity);
            return portfolio;
        }

        public Task<List<RepoInfo>> SearchRepositories(string? name, string? language, string? user)
        {
            return _inner.SearchRepositories(name, language, user);
        }

        public Task<DateTimeOffset?> GetLastActivity() => _inner.GetLastActivity();
    }
}
