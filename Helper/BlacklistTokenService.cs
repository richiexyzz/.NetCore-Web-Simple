using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebNetCore.Helper
{
    public class BlacklistTokenService : IBlacklistTokenService
    {
        private static readonly List<string> _blacklistedTokens = new List<string>();

        public void AddTokenToBlacklist(string token)
        {
            _blacklistedTokens.Add(token);
        }

        public bool IsTokenBlacklisted(string token)
        {
            return _blacklistedTokens.Contains(token);
        }
    }
}
