using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SyncPortalEntitlements.Services.Secrets
{
    public interface ISecretProvider<TSecret>
    {
         Task<TSecret> GetAsync(string secretName, CancellationToken ct = default);
    }
}