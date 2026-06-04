using GTANetworkAPI;
using System.Collections.Generic;

namespace evorp
{
    class Utils
    {
        public static List<Player> players = new List<Player> { };
        public static void SendRadiusMessage(string message, int radius, Player player)
        {
            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
                if (Accounts.IsPlayerLoggedIn(p) && IsInRangeOfPoint(p.Position, player.Position, radius))
                {
                    NAPI.Chat.SendChatMessageToPlayer(p, message);
                }
            }
        }

        public static void SendAdminMessage(string message, int adminlevel, Player player)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
                Accounts paccount = p.GetData<Accounts>(Accounts._accountKey);
                if (Accounts.IsPlayerLoggedIn(p) && paccount.IsPlayerHasAdminLevel(adminlevel))
                {
                    string newmessage = "!{FF4500}[A] " + player.Name + " [" + player.Id + "]: " + message;
                    NAPI.Chat.SendChatMessageToPlayer(p, newmessage);
                }
            }
        }

        public static bool IsInRangeOfPoint(Vector3 playerPos, Vector3 target, float range)
        {
            var direct = new Vector3(target.X - playerPos.X, target.Y - playerPos.Y, target.Z - playerPos.Z);
            var len = direct.X * direct.X + direct.Y * direct.Y + direct.Z * direct.Z;
            return range * range > len;
        }

        public static int GetPlayerID(string name)
        {
            int counter = 0;
            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
                if (p.Handle.ToString() == name || p.Name.ToLower().Contains(name.ToLower()))
                {
                    return counter;
                }
                counter++;
            }
            return 0;
        }

        public static Player GetPlayerObject(int id)
        {
            foreach (Player player in players)
            {
                if (player.Value == id) return player;
            }
            return null;
        }

        public static void SendAdminAction(string action, int adminlevel, Player player)
        {
            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
                Accounts paccounts = p.GetData<Accounts>(Accounts._accountKey);
                if (Accounts.IsPlayerLoggedIn(p) && paccounts.IsPlayerHasAdminLevel(adminlevel))
                {
                    NAPI.Chat.SendChatMessageToPlayer(p, "!{FF4500}[A] " + player.Name + " [" + player.Id + "] " + action);
                }
            }
        }
    }
}
