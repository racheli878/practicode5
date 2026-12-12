using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service
{
    public interface IGitHubService
    {
        Task<List<RepoInfo>> GetPortfolio();
        Task<List<RepoInfo>> SearchRepositories(string? name, string? language, string? user);

        Task<DateTimeOffset?> GetLastActivity();
    }
}

