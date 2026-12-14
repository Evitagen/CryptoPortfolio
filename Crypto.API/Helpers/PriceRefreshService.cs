using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Crypto.API.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Crypto.API.Helpers
{
    // Replaces the old System.Timers.Timer implementation, which used an
    // async void event handler and assigned the (possibly null) result
    // straight back to the shared coin list: a single failed CoinGecko call
    // nullled the state and every later tick then did nothing forever.
    public class PriceRefreshService : BackgroundService
    {
        public static CoinList Current { get; private set; }
        private static List<string> _coinsInDb = new List<string>();
        private static readonly SemaphoreSlim Gate = new SemaphoreSlim(1, 1);
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);
        private readonly ILogger<PriceRefreshService> _log;

        public PriceRefreshService(ILogger<PriceRefreshService> log)
        {
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            _log.LogInformation("price refresh service started, interval {Interval}", Interval);
            using var timer = new PeriodicTimer(Interval);
            do
            {
                try
                {
                    await TickAsync().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    // A failed tick must never stop the loop.
                    _log.LogError(ex, "price refresh tick failed; retrying next interval");
                }
            }
            while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false));
        }

        // Called by the controller to make sure data exists even before the first tick.
        public static async Task<CoinList> EnsureLoadedAsync(IEnumerable<string> coinsInDb)
        {
            if (Current == null)
            {
                _coinsInDb = new List<string>(coinsInDb);
                await TickAsync().ConfigureAwait(false);
            }
            return Current;
        }

        private static async Task TickAsync()
        {
            if (!await Gate.WaitAsync(0).ConfigureAwait(false))
                return; // a previous refresh is still running; skip this tick
            try
            {
                var list = Current ?? new CoinList();
                if (list._CoinsInDB == null)
                    list._CoinsInDB = _coinsInDb;

                var fresh = await list.getCoinPrices_APIAsync().ConfigureAwait(false);
                if (fresh != null)
                    Current = fresh;   // failure keeps the last good state
            }
            finally
            {
                Gate.Release();
            }
        }
    }
}
