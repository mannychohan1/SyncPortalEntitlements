using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace SyncPortalEntitlements.Utils
{
    public sealed class ExecutionTimer : IDisposable
    {
        private readonly Stopwatch _stopwatch;

         public ExecutionTimer()
        {
            _stopwatch = Stopwatch.StartNew();
        }

        public long ElapsedMilliseconds => _stopwatch.ElapsedMilliseconds;

        public void Dispose()
        {
            _stopwatch.Stop();
        }
    }
}