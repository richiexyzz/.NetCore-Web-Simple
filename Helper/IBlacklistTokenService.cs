using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebNetCore.Helper
{
    public interface IBlacklistTokenService
    {
        void AddTokenToBlacklist(string token);
        bool IsTokenBlacklisted(string token);
    }
}
