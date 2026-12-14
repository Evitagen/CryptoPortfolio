using System;

namespace Crypto.API.Helpers
{
    // Reconstructed 2026-12-13 for the Linux rebuild.
    // DB values come from environment variables (systemd EnvironmentFile);
    // the fallbacks are safe localhost dev defaults with no real secrets.
    public static class API_KEY_COINMCAP
    {
        private static string Env(string name, string fallback) =>
            Environment.GetEnvironmentVariable(name) ?? fallback;

        // CoinMarketCap pro API (optional; app primarily uses CoinGecko)
        public static string API_KEY        => Env("CMC_API_KEY", "");
        public static string API_KEY_TEST   => Env("CMC_API_KEY_TEST", "");
        public static string SANDBOX_API_KEY => Env("CMC_SANDBOX_API_KEY", "");

        // Production DB (from env)
        public static string serverName => Env("DBServer", "127.0.0.1");
        public static string port       => Env("DBPort", "1433");
        public static string user       => Env("DBUser", "uc");
        public static string password   => Env("DBPassword", "");
        public static string database   => Env("Database", "Cryfolio");

        // Dev DB (same target on the server; dev variants kept for code compat)
        public static string serverNameDev => Env("DBServer", "127.0.0.1");
        public static string portDev       => Env("DBPort", "1433");
        public static string userDev       => Env("DBUser", "uc");
        public static string passwordDev   => Env("DBPassword", "");
        public static string databaseDev   => Env("Database", "Cryfolio");
    }
}
