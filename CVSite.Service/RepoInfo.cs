using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service
{
    public class RepoInfo
    {
        public string Name { get; set; } = "";
        public List<string> Languages { get; set; } = new();
        public DateTimeOffset? LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public string? HomepageUrl { get; set; }

    }
}
