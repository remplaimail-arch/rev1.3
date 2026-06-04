using System;
using GTANetworkAPI;
using System.Threading;
using System.Threading.Tasks;

namespace evorp
{
    class Events : Script
    {
        private ColShape welcomColShape;
        [ServerEvent(Event.ResourceStart)]
        public void OnResourceStarted()
        {
            NAPI.Server.SetGlobalServerChat(false);
            mysql.InitConnection();
            //Houses
            House.houseListe = mysql.LadeAllHouses();
            NAPI.World.SetWeather(Weather.CLEAR);
            NAPI.TextLabel.CreateTextLabel("~y~Welcome Привет", new GTANetworkAPI.Vector3(-1041.6296, -2734.923, 20.1693 + 1), 10.0f, 0.5f, 4, new Color(255, 255, 255));
            NAPI.Marker.CreateMarker(MarkerType.VerticalCylinder, new GTANetworkAPI.Vector3(-1041.6296, -2734.923, 20.1693 - 1), new GTANetworkAPI.Vector3(0, 0, 0), new GTANetworkAPI.Vector3(0, 0, 0), 1.0f, new Color(0, 0, 255));
            Blip welcomeBlip = NAPI.Blip.CreateBlip(280, new GTANetworkAPI.Vector3(-1041.6296, -2734.923, 20.1693), 1.0f, 54);
            NAPI.Blip.SetBlipShortRange(welcomeBlip, true);
            NAPI.Blip.SetBlipScale(welcomeBlip, 0.8f);
            NAPI.Blip.SetBlipName(welcomeBlip, "NPC");
            welcomColShape = NAPI.ColShape.CreateCylinderColShape(new GTANetworkAPI.Vector3(-1041.6296, -2734.923, 20.1693 - 0.5), 1.0f, 1.0f);
            NAPI.World.RemoveIpl("rc12b_fixed");
            NAPI.World.RemoveIpl("rc12b_destroyed");
            NAPI.World.RemoveIpl("rc12b_default");
            NAPI.World.RemoveIpl("rc12b_hospitalinterior_lod");
            NAPI.World.RemoveIpl("rc12b_hospitalinterior");
            NAPI.World.RemoveIpl("hei_sm_27_critical");
            NAPI.World.RemoveIpl("hei_sm_rd_long");
            NAPI.World.RemoveIpl("hei_sm_rd_critical");
            NAPI.World.RemoveIpl("hei_sm_27_strm");

            Timer paydayTimer = new Timer(OnPaydayTimer, null, 6000, 6000);

            Timer timeTimer = new Timer(OnHourEnd, null, 500, 500);
            
            //Timer accSaveTimer = new Timer(accSave, null, 100, 100);
        }

        public static void OnPaydayTimer(object state)
        {
            Task.Factory.StartNew(() =>
            {
                NAPI.Task.Run(() =>
                { 
                    foreach(Player player in NAPI.Pools.GetAllPlayers())
                    {
                        //PayDay
                        Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                        if(accounts != null && Accounts.IsPlayerLoggedIn(player))
                        {
                            accounts.Payday--;
                            if(accounts.Payday <= 0)
                            {
                                accounts.Payday = 60;
                                player.SendNotification("Пособие по безработице ~g~500$");
                                accounts._cash += 500;
                                mysql.SaveAccount(accounts);
                            }
                        }
                    }
                });
            });
        }
        /*
        public static void accSave(object state)
        {
            Task.Factory.StartNew(() =>
            {
                NAPI.Task.Run(() =>
                {
                    foreach (Player player in NAPI.Pools.GetAllPlayers())
                    {
                        //PayDay
                        Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                        if (accounts != null && Accounts.IsPlayerLoggedIn(player))
                        {
                            mysql.SaveAccount(accounts);
                        }
                        else
                        {
                            player.SendChatMessage("Ошибка в чём то");
                        }
                    }
                });
            });
        }*/

        public static void OnHourEnd(object state)
        {
            Task.Factory.StartNew(() =>
            {
                NAPI.Task.Run(() =>
                {
                    foreach (Player player in NAPI.Pools.GetAllPlayers())
                    {
                        //Time
                        
                        int day = DateTime.Now.Day;
                        int month = DateTime.Now.Month;
                        int hour = DateTime.Now.Hour;
                        int minute = DateTime.Now.Minute;
                        int second = DateTime.Now.Second;

                        NAPI.World.SetTime(hour, minute, second);
                        if(hour == 1 && minute ==  0 && second == 0|| hour == 2 && minute == 0 && second == 0 || hour == 3 && minute == 0 && second == 0 || hour == 4 && minute == 0 && second == 0 || hour == 5 && minute == 0 && second == 0 || hour == 6 && minute == 0 && second == 0 || hour == 7 && minute == 0 && second == 0 || hour == 8 && minute == 0 && second == 0 || hour == 9 && minute == 0 && second == 0 || hour == 10 && minute == 0 && second == 0 || hour == 11 && minute == 0 && second == 0 || hour == 12 && minute == 0 && second == 0 || hour == 13 && minute == 0 && second == 0 || hour == 14 && minute == 0 && second == 0 || hour == 15 && minute == 0 && second == 0 || hour == 16 && minute == 0 && second == 0 || hour == 17 && minute == 0 && second == 0 || hour == 18 && minute == 0 && second == 0 || hour == 19 && minute == 0 && second == 0 || hour == 20 && minute == 0 && second == 0 || hour == 21 && minute == 0 && second == 0 || hour == 22 && minute == 0 && second == 0 || hour == 23 && minute == 0 && second == 0 || hour == 24 && minute == 0 && second == 0 || hour == 0 && minute == 0 && second == 0)
                        {
                            if (month == 1)
                            {
                                if (day < 10)
                                {
                                    if(minute < 10)player.SendChatMessage($"Данное время 0{day} января {hour}:0{minute}");
                                    if(minute > 10)player.SendChatMessage($"Данное время 0{day} января {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} января {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} января {hour}:{minute}");
                                }
                            }
                            if (month == 2)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} февраля {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} февраля {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} февраля {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} февраля {hour}:{minute}");
                                }
                            }
                            if (month == 3)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} марта {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} марта {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} марта {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} марта {hour}:{minute}");
                                }
                            }
                            if (month == 4)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} апреля {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} апреля {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} апреля {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} апреля {hour}:{minute}");
                                }
                            }
                            if (month == 5)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} мая {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} мая {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} мая {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} мая {hour}:{minute}");
                                }
                            }
                            if (month == 6)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} июня {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} июня {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} июня {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} июня {hour}:{minute}");
                                }
                            }
                            if (month == 7)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} июля {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} июля {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} июля {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} июля {hour}:{minute}");
                                }
                            }
                            if (month == 8)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} августа {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} августа {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} августа {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} августа {hour}:{minute}");
                                }
                            }
                            if (month == 9)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} сентября {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} сентября {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} сентября {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} сентября {hour}:{minute}");
                                }
                            }
                            if (month == 10)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} октября {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} октября {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} октября {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} октября {hour}:{minute}");
                                }
                            }
                            if (month == 11)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} ноября {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} ноября {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} ноября {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} ноября {hour}:{minute}");
                                }
                            }
                            if (month == 12)
                            {
                                if (day < 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время 0{day} декабря {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время 0{day} декабря {hour}:{minute}");
                                }
                                if (day >= 10)
                                {
                                    if (minute < 10) player.SendChatMessage($"Данное время {day} декабря {hour}:0{minute}");
                                    if (minute > 10) player.SendChatMessage($"Данное время {day} декабря {hour}:{minute}");
                                }
                            }
                        }
                        else
                        {
                            return;
                        }
                    }
                });
            });
        }

        [ServerEvent(Event.PlayerConnected)]
        private void OnPlayerConnected(Player player)
        {
            NAPI.Server.SetDefaultSpawnLocation(new Vector3(298.7916f, -584.78723f, 43.26083f));
            if (Utils.players.Contains(player)) Utils.players.Remove(player);
            Utils.players.Add(player);
            player.SendChatMessage("Приятной игры на ~m~MirrorRP");
            NAPI.ClientEvent.TriggerClientEvent(player, "showLoginWindow");
            NAPI.ClientEvent.TriggerClientEvent(player, "PlayerFreeze", true);
            player.Position = new Vector3(-1712.5217, -1364.166, -20);
            player.Dimension = 1;
        }

        [ServerEvent(Event.PlayerSpawn)]
        private void OnPlayerSpawn(Player player)
        {
            player.Health = 100;
            player.Armor = 0;
        }

        [ServerEvent(Event.ChatMessage)]
        private void OnPlayerChat(Player player, string message)
        {
            //чат для админов
            if(message.StartsWith('@'))
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Helper))
                {
                    Utils.SendAdminMessage(message, (int)Accounts.AdminsRanks.Helper, player);
                    return;
                }
                else if (accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder))
                {
                    Utils.SendAdminMessage(message, (int)Accounts.AdminsRanks.Helper, player);
                    return;
                }
                else if (accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    Utils.SendAdminMessage(message, (int)Accounts.AdminsRanks.Helper, player);
                    return;
                }
            }
            //чат для игроков
            string newmessage = player.Name + " [" + Utils.GetPlayerID(player.Name) + "]: !{FFFFFF}" + message;
            Utils.SendRadiusMessage(newmessage, 20, player);
        }

        [ServerEvent(Event.PlayerEnterColshape)]

        private void OnPlayerEnterColshape(ColShape colshape, Player player)
        {
            if(colshape == welcomColShape)
            {
                player.SendChatMessage("Welcome Comrad");
            }
        }

        public void SaveAcc(Player player)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            mysql.SaveAccount(accounts);
            //mysql.SavePosition(character, accounts);
        }   
    }
}
