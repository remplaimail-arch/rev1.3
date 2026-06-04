using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace evorp
{
    class PCommands : Script
    {
        [Command("me", GreedyArg = true)]
        private void cmd_me(Player player, string action)
        {
            try
            {
                if (!Accounts.IsPlayerLoggedIn(player)) return;
                if (action.Length > 0)
                {
                    Utils.SendRadiusMessage("!{FFB6C1}" + player.Name + " " + action, 10, player);
                }
            }
            catch { }
        }

        [Command("do", GreedyArg = true)]
        private void cmd_do(Player player, string action)
        {
            try
            {
                if (!Accounts.IsPlayerLoggedIn(player)) return;
                if (action.Length > 0)
                {
                    Utils.SendRadiusMessage("!{4682B4}" + action + " (" + player.Name + ")", 10, player);
                }
            }
            catch { }
        }

        [Command("b", GreedyArg = true)]
        private void cmd_b(Player player, string action)
        {
            try
            {
                if (!Accounts.IsPlayerLoggedIn(player)) return;
                if (action.Length > 0)
                {
                    Utils.SendRadiusMessage("!{FFFFFF}" + player.Name + " [" + Utils.GetPlayerID(player.Name) + "]: !{FFFFFF}" + "((" + action + "))", 10, player);
                }
            }
            catch { }
        }
    }
}
