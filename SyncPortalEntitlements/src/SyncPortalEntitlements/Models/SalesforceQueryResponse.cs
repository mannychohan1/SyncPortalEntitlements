using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SyncPortalEntitlements.Models
{
    public sealed class SalesforceQueryResponse<T>
    {
        public int totalSize { get; set; }
        public bool done { get; set; }
        public List<T> records { get; set; } = new();
    }
}