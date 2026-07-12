using DotaInviteAbuse.Services;
using SteamKit2;

namespace DotaInviteAbuse
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("DotaInviteAbuse - Steam Bot v1.0");
            Console.WriteLine("================================");
            Console.WriteLine();

            // Create DotaClient instance
            var dotaClient = new DotaClient();

            // Setup event handlers
            dotaClient.LogUpdated += (msg) => Console.WriteLine(msg);
            dotaClient.LoggedIn += OnLoggedIn;
            dotaClient.DotaLoaded += OnDotaLoaded;
            dotaClient.Disconnected += OnDisconnected;

            // Connect to Steam
            Console.Write("Enter Steam username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = ReadPassword();

            Console.Write("Enter auth code (or press Enter to skip): ");
            string authCode = Console.ReadLine();

            Console.Write("Enter guard code (or press Enter to skip): ");
            string guardCode = Console.ReadLine();

            Console.WriteLine("\nConnecting to Steam...");
            dotaClient.Connect(username, password, authCode, guardCode);

            // Keep the application running
            Console.WriteLine("\nPress Ctrl+C to exit...");
            await Task.Delay(Timeout.Infinite);
        }

        private static void OnLoggedIn(SteamUser.LoggedOnCallback callback)
        {
            Console.WriteLine($"\n[LOGIN] Result: {callback.Result}");
            if (callback.Result == EResult.OK)
            {
                Console.WriteLine("[LOGIN] Successfully logged in to Steam!");
            }
        }

        private static void OnDotaLoaded()
        {
            Console.WriteLine("[DOTA] Dota 2 client loaded and ready!");
        }

        private static void OnDisconnected(SteamClient.DisconnectedCallback callback)
        {
            Console.WriteLine("[DISCONNECT] Disconnected from Steam");
        }

        private static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return password;
        }
    }
}
