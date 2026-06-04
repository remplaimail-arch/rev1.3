using System;
using GTANetworkAPI;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace evorp
{
    class ACommands : Script
    {
        [Command("veh", "~y~/veh [id тс] [цвет 1] [цвет 2] [закрыть/открыть, true/false]", Alias = "vehicle")]

        private void cmd_veh(Player player, string vehname, int color1 = 106, int color2 = 106, bool locked = false)
        {
            try
            {
                uint vhash = NAPI.Util.GetHashKey(vehname);
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Helper) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if (player == null || !Accounts.IsPlayerLoggedIn(player))
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }
                if (vhash < 0)
                {
                    player.SendChatMessage("~r~Неверная модель тс");
                    return;
                }
                Vehicle veh = NAPI.Vehicle.CreateVehicle(vhash, player.Position, player.Heading, color1, color2);
                veh.NumberPlate = "Mirror";
                veh.Locked = locked;
                veh.EngineStatus = true;
                player.SetIntoVehicle(veh, (int)VehicleSeat.Driver);
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }

        [Command("kick", "~y~/kick [id игрока] [причина]", GreedyArg = true)]
        private void cmd_kick(Player player, string argstring)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Helper) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                string[] kickArgs = argstring.Split(' ', 2);
                int id = Int32.Parse(kickArgs[0]);

                if (String.IsNullOrEmpty(kickArgs[1]))
                {
                    player.SendNotification("~y~/kick [id игрока] [причина]");
                    return;
                }

                if (!Int32.TryParse(kickArgs[0], out id))
                {
                    player.SendNotification("~y~/kick [id игрока] [причина]");
                    return;
                }

                Player target = Utils.GetPlayerObject(id);

                if (target == null)
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }

                string kickMsg = $"~r~{player.Name} [{player.Id}] Кикнул игрока {target.Name} [{target.Id}] : Причина {kickArgs[1]}";
                NAPI.Chat.SendChatMessageToAll(kickMsg);

                target.Kick();
                NAPI.Util.ConsoleOutput(kickMsg);
            }
            catch { }
        }
        
        [Command("tp", "~y~/tp [X] [Y] [Z]")]

        private void cmd_tp(Player player, float xPos, float yPos, float zPos)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Helper) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if(player == null || !Accounts.IsPlayerLoggedIn(player))
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }

                player.Position = new GTANetworkAPI.Vector3(xPos, yPos, zPos);
                player.SendNotification("~g~Вы телепортировались");
            }
            catch { }
        }

        [Command("freeze", "~y~/freeze [ник игрока] [true/false]")]

        private void cmd_freezeplayer(Player player, Player target, bool freezestatus)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if (player == null || !Accounts.IsPlayerLoggedIn(player))
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }
                NAPI.ClientEvent.TriggerClientEvent(target, "PlayerFreeze", freezestatus);
            }

            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        
        [Command("settime", "~y~/settime [кол-во часов] [кол-во минут] [кол-во секунд]")]
        public void cmd_settime(Player player, byte hour, byte minutes = 0, byte seconds = 0)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if (player == null || !Accounts.IsPlayerLoggedIn(player))
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }
                if (hour > 24 || minutes > 60 || seconds > 60)
                {
                    player.SendNotification("~r~Не правильное время суток");
                    return;
                }
                NAPI.World.SetTime(hour, minutes, seconds);
                Utils.SendAdminMessage("изменил время на " + hour + " часов " + minutes + " минут " + seconds + " секунд" , 1 , player);
            }
            catch { }
        }

        [Command("weapon", "~y~/weapon [id игрока] [id оружия] [количество патрон]")]
        public void cmd_weapon(Player player, int id, WeaponHash WeaponHash, int ammo)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                Player target = Utils.GetPlayerObject(id);
                if (target == null || !Accounts.IsPlayerLoggedIn(target))
                {
                    player.SendNotification("~r~Такого игрока не существует");
                    return;
                }
                if (ammo < 1 || ammo > 5000)
                {
                    player.SendNotification("~r~Максимальное количество патрон 5000");
                    return;
                }
                NAPI.Player.GivePlayerWeapon(target, WeaponHash, ammo);
                Utils.SendAdminMessage("Выдал игроку " + target.Name + " [" + target.Id + "] оружие " + WeaponHash + " | " + ammo + " патрон", 1, player);
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        [Command("weather", "~y~/weather [id погоды]")]
        private void cmd_weather(Player player, byte id)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if (player == null || !Accounts.IsPlayerLoggedIn(player))
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }
                string Env_lastWeather = "";
                switch (id)
                {
                    case 0 : Env_lastWeather = "EXTRASUNNY";
                        break;
                    case 1: Env_lastWeather = "CLEAR";
                        break;
                    case 2 : Env_lastWeather = "CLOUDS";
                        break;
                    case 3 : Env_lastWeather = "SMOG";
                        break;
                    case 4 : Env_lastWeather = "FOGGY";
                        break;
                    case 5 : Env_lastWeather = "OVERCAST";
                        break;
                    case 6 : Env_lastWeather = "RAIN";
                        break;
                    case 7 : Env_lastWeather = "THUNDER";
                        break;
                    case 8 : Env_lastWeather = "CLEARING";
                        break;
                    case 9 : Env_lastWeather = "NEUTRAL";
                        break;
                    case 10 : Env_lastWeather = "SNOW";
                        break;
                    case 11 : Env_lastWeather = "BLIZZARD";
                        break;
                    case 12 : Env_lastWeather = "SNOWLIGHT";
                        break;
                    case 13 : Env_lastWeather = "HALLOWEEN";
                        break;
                    default : Env_lastWeather = "XMAS";
                        break;
                }
                NAPI.World.SetWeather(Env_lastWeather);
            }
            catch
            { }
        }

        [Command("skin")]
        public void ChangeSkinCommand(Player player, PedHash model)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
            NAPI.Player.SetPlayerSkin(player, model);
        }

        [Command("cl", "~y~/cl [ID] [Model] [Texture]")]
        public void cmd_cl(Player player, int slot, int drawable, int texture)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
            {
                player.SendNotification("~r~У вас нет прав");
                return;
            }
            if (player == null || !Accounts.IsPlayerLoggedIn(player))
            {
                player.SendNotification("~r~Игрок не подключен");
                return;
            }
            player.SetClothes(slot, drawable, texture);
        }

        [Command("save", "~y~/save [координаты позиции]", GreedyArg = true)]
        private void cmd_save(Player player, string place = "")
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if (player == null || !Accounts.IsPlayerLoggedIn(player))
                {
                    player.SendNotification("~r~Игрок не подключен");
                    return;
                }
                string status = (player.IsInVehicle) ? "In car: " : "On foot: ";
                GTANetworkAPI.Vector3 position = (player.IsInVehicle) ? NAPI.Player.GetPlayerVehicle(player).Position : player.Position;
                GTANetworkAPI.Vector3 rotation = (player.IsInVehicle) ? NAPI.Player.GetPlayerVehicle(player).Rotation : player.Rotation;

                string message = $"{status} {position.X.ToString(new CultureInfo("en-US")):N3}, " +
                    $"{position.Y.ToString(new CultureInfo("en-US")):N3}, " +
                    $"{position.Z.ToString(new CultureInfo("en-US")):N3}, " +
                    $"{rotation.X.ToString(new CultureInfo("en-US")):N3}, " +
                    $"{rotation.Y.ToString(new CultureInfo("en-US")):N3}, " +
                    $"{rotation.Z.ToString(new CultureInfo("en-US")):N3}, " +
                    $"  // {place}";
                player.SendChatMessage(message);

                using (StreamWriter file = new StreamWriter("./serverdata/savedposition.txt", true))
                {
                    file.WriteLine(message);
                }
            }
            catch { }
        }
        [Command("ar", "~y~/ar [id игрока]")]
        public void GiveArromor(Player player, int id)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts. AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                Player target = Utils.GetPlayerObject(id);
                NAPI.Player.SetPlayerArmor(target, 100);
                Utils.SendAdminMessage("Выдал игроку " + target.Name + " [" + target.Id + "] броню ", 1, player);
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        [Command("repair", "~y~/repair ")]
        public void cmd_repair(Player player)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if(player.IsInVehicle)
                {
                    player.Vehicle.Repair();
                    int vid = player.Vehicle.Id;
                    Utils.SendAdminMessage("Починил авто c id [" +  vid + "]" , 1, player);
                }
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        [Command("del", "~y~/repair ")]
        public void cmd_del(Player player)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                if(player.IsInVehicle)
                {
                    player.Vehicle.Delete();
                }
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        [Command("dim", "~y~/dim [id цели] [измерение]")]
        public void cmd_dim(Player player, int id,  int dimension)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }

                Player target = Utils.GetPlayerObject(id);
                target.Dimension = (uint)dimension;
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        
        [Command("time")]
        public void cmd_time(Player player)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                int day = DateTime.Now.Day;
                int hour = DateTime.Now.Hour;
                int minute = DateTime.Now.Minute;

                player.SendNotification(hour.ToString() + ":" + minute.ToString());
                player.SendNotification(day.ToString());
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }

        [Command("createhouse", "~y~/createhouse создаёт дом")]
        public void cmd_createhouse(Player player, int price, int ipl)
        {
            try
            {
                Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
                if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin))
                {
                    player.SendNotification("~r~У вас нет прав");
                    return;
                }
                House house = House.holeHouseInReichweite(player);
                if(house != null)
                {
                    player.SendChatMessage("~r~Здесь уже есть дом");
                    return;
                }
                string houseLabel = string.Empty;
                house = new House();
                house.ipl = HouseInterior.Interior_Liste[ipl].ipl;
                house.position = player.Position;
                house.price = price;
                house.owner = "nobody";
                house.status = false;
                house.closed = false;

                Task.Factory.StartNew(() =>
                {
                    NAPI.Task.Run(() =>
                    {
                        house.id = mysql.ErstelleHouse(house);
                        house.houseLabel = NAPI.TextLabel.CreateTextLabel($"Этот дом стоит {price}$ готов к продаже, /buyhouse чтоб купить", new Vector3(house.position.X, house.position.Y, house.position.Z + 0.8), 5.0f, 0.75f, 4, new Color(255, 255, 255));
                        if(house.status == false)
                        {
                            house.houseMarker = NAPI.Marker.CreateMarker(1, new Vector3(house.position.X, house.position.Y, house.position.Z-1.1), house.position, new Vector3(), 1.0f, new Color(38, 230, 0), false);
                            house.houseBlip = NAPI.Blip.CreateBlip(40, house.position, 1.0f, 2);
                        }
                        else
                        {
                            house.houseMarker = NAPI.Marker.CreateMarker(1, new Vector3(house.position.X, house.position.Y, house.position.Z - 1.1), house.position, new Vector3(), 1.0f, new Color(255, 255, 255), false);
                            house.houseBlip = NAPI.Blip.CreateBlip(40, house.position, 1.0f, 1);
                        }
                        NAPI.Blip.SetBlipName(house.houseBlip, "Дом: " + house.id);
                        NAPI.Blip.SetBlipShortRange(house.houseBlip, true);

                        House.houseListe.Add(house);

                        player.SendChatMessage("~g~ Дом создан");
                    });
                });
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }

        [Command("enter", "~y~/enter войти в дом")]
        public void cmd_enter(Player player)
        {
            foreach(House house in House.houseListe)
            {
                if(player.Position.DistanceTo(house.position) <= 2.5f)
                {
                    if(!House.HatSpielerSchluessel(player, house) && house.closed)
                    {
                        player.SendNotification("~r~ Дом закрыт");
                        return;
                    }
                    else
                    {
                        NAPI.World.RequestIpl(house.ipl);
                        player.Position = HouseInterior.GetHouseAusgang(house.ipl);
                        player.SetData("House_ID", house.id);
                        player.SendNotification("~g~ Вы вошли в дом");
                    }
                }
            }
        }

        [Command("exit", "~y~/exit покинуть дом")]
        public void cmd_exit(Player player)
        {
            foreach (House house in House.houseListe)
            {
                if (player.Position.DistanceTo(HouseInterior.GetHouseAusgang(house.ipl)) <= 2.5f)
                {
                    if (!House.HatSpielerSchluessel(player, house) && house.closed)
                    {
                        player.SendNotification("~r~ Дом закрыт");
                    }
                    else
                    {
                        player.Position = house.position;
                        NAPI.World.RemoveIpl(house.ipl);
                        player.SetData("House_ID", house.id);
                        player.SendNotification("~g~ Вы вышли из дома");
                    }
                }
            }
        }
        [Command("lock", "~y~/lock закрыть дом")]
        public void cmd_lock(Player player)
        {
            if (!Accounts.IsPlayerLoggedIn(player)) return;
            House house = null;
            house = House.holeHouseInReichweite(player);
            if(house !=null)
            {
                house = House.holeHouseInReichweite(player);
            }
            else
            {
                house = House.holeHouseMitId(player.GetData<int>("House-ID"));
            }
            if(house != null)
            {
                if(House.HatSpielerSchluessel(player, house))
                {
                    if(house.closed == false)
                    {
                        house.closed = true;
                        player.SendNotification("~r~ Дом закрыт");
                    }
                    else
                    {
                        house.closed = false;
                        player.SendNotification("~g~ Дом открыт");
                    }
                }
            }
            else
            {
                player.SendNotification("~r~Имущество слишком далеко");
            }
        }

        [Command("buyhouse", "~y~/buyhouse купить дом")]
        public void cmd_buyhouse(Player player)
        {
            if (!Accounts.IsPlayerLoggedIn(player)) return;
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            House house = House.holeHouseInReichweite(player);
            if(house == null || house.owner != "nobody")
            {
                player.SendNotification("~r~Дом слишком далеко или уже куплен");
                return;
            }
            if(accounts._cash < house.price)
            {
                player.SendNotification("~r~Недостаточно денег");
                return;
            }
            accounts._cash -= house.price;
            house.status = true;
            house.owner = player.Name;

            NAPI.Entity.DeleteEntity(house.houseMarker);
            NAPI.Entity.DeleteEntity(house.houseBlip);
            NAPI.Entity.DeleteEntity(house.houseLabel);

            house.houseLabel = NAPI.TextLabel.CreateTextLabel($"Дом пренадлежит {house.owner}, используйте /enter чтоб войти", new Vector3(house.position.X, house.position.Y, house.position.Z + 0.8), 5.0f, 0.75f, 4, new Color(255, 255, 255));
            if (house.status == false)
            {
                house.houseMarker = NAPI.Marker.CreateMarker(1, new Vector3(house.position.X, house.position.Y, house.position.Z - 1.1), house.position, new Vector3(), 1.0f, new Color(38, 230, 0), false);
                house.houseBlip = NAPI.Blip.CreateBlip(40, house.position, 1.0f, 2);
            }
            else
            {
                house.houseMarker = NAPI.Marker.CreateMarker(1, new Vector3(house.position.X, house.position.Y, house.position.Z - 1.1), house.position, new Vector3(), 1.0f, new Color(255, 255, 255), false);
                house.houseBlip = NAPI.Blip.CreateBlip(40, house.position, 1.0f, 1);
            }
            NAPI.Blip.SetBlipName(house.houseBlip, "Дом: " + house.id);
            NAPI.Blip.SetBlipShortRange(house.houseBlip, true);

            player.SendNotification("~g~ Дом куплен");

            Task.Factory.StartNew(() =>
            {
                mysql.HouseSpeichern(house);
            });
        }

        [Command("sellhouse", "~y~/sellhouse продать дом")]
        public void cmd_sellhouse(Player player)
        {
            if (!Accounts.IsPlayerLoggedIn(player)) return;
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            House house = House.holeHouseInReichweite(player);
            if (house == null)
            {
                player.SendNotification("~r~Дом слишком далеко");
                return;
            }
            if(house.owner != player.Name)
            {
                player.SendNotification("~r~Это не ваше имущество");
                return;
            }
            if (accounts._cash < house.price)
            {
                player.SendNotification("~r~Недостаточно денег");
                return;
            }
            accounts._cash += house.price/2;
            house.status = false;
            house.owner = "nobody";

            NAPI.Entity.DeleteEntity(house.houseMarker);
            NAPI.Entity.DeleteEntity(house.houseBlip);
            NAPI.Entity.DeleteEntity(house.houseLabel);

            house.id = mysql.ErstelleHouse(house);
            house.houseLabel = NAPI.TextLabel.CreateTextLabel($"Этот дом стоит {house.price}$ готов к продаже, /buyhouse чтоб купить", new Vector3(house.position.X, house.position.Y, house.position.Z + 0.8), 5.0f, 0.75f, 4, new Color(255, 255, 255));
            if (house.status == false)
            {
                house.houseMarker = NAPI.Marker.CreateMarker(1, new Vector3(house.position.X, house.position.Y, house.position.Z - 1.1), house.position, new Vector3(), 1.0f, new Color(38, 230, 0), false);
                house.houseBlip = NAPI.Blip.CreateBlip(40, house.position, 1.0f, 2);
            }
            else
            {
                house.houseMarker = NAPI.Marker.CreateMarker(1, new Vector3(house.position.X, house.position.Y, house.position.Z - 1.1), house.position, new Vector3(), 1.0f, new Color(255, 255, 255), false);
                house.houseBlip = NAPI.Blip.CreateBlip(40, house.position, 1.0f, 1);
            }
            NAPI.Blip.SetBlipName(house.houseBlip, "Дом: " + house.id);
            NAPI.Blip.SetBlipShortRange(house.houseBlip, true);

            player.SendChatMessage("~g~ Дом продан");

            Task.Factory.StartNew(() =>
            {
                mysql.HouseSpeichern(house);
            });
        }
        [Command("sethead")]
        public void cmd_face(Player player, byte father, byte mother, float similarityFace)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin)) return;
            if (!Accounts.IsPlayerLoggedIn(player)) return;

            HeadBlend heahblend = new HeadBlend();
            heahblend.ShapeFirst = mother;
            heahblend.ShapeSecond = father;
            heahblend.ShapeThird = 0;
            heahblend.SkinFirst = 0;
            heahblend.SkinSecond = 0;
            heahblend.SkinThird = 0;
            heahblend.ShapeMix = similarityFace;
            heahblend.SkinMix = 0;
            heahblend.ThirdMix = 0;
            NAPI.Player.SetPlayerHeadBlend(player, heahblend);
        }
        [Command("sex")]
        public void cmd_sex(Player player)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin)) return;
            if (player.Model == 0x705E61F2)
            {
                NAPI.Player.SetPlayerSkin(player, 0x9C9EFFD8);
            }
            else if (player.Model == 0x9C9EFFD8)
            {
                NAPI.Player.SetPlayerSkin(player, 0x705E61F2);
            }
            else
            {
                NAPI.Player.SetPlayerSkin(player, 0x705E61F2);
            }
        }

        public enum AnimationFlags
        {
            Loop = 1 << 0,
            StopOnLastFrame = 1 << 1,
            OnlyAnimateUpperBody = 1 << 4,
            AllowPlayerControl = 1 << 5,
            Cancellable = 1 << 7
        }

        [Command("anim_play")]
        public void cmd_anim_play(Player player, string animDict, string animName)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin)) return;


        NAPI.Player.PlayPlayerAnimation(player, (int)(AnimationFlags.Loop | AnimationFlags.AllowPlayerControl), animDict, animName, 8f);
        }
        [Command("anim_stop")]
        public void cmd_anim_stop(Player player)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin)) return;


            NAPI.Player.StopPlayerAnimation(player);
        }
        [Command("acc_info")]
        public void cmd_acc_info(Player player)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin)) return;

            NAPI.Chat.SendChatMessageToPlayer(player, $"{accounts._name} {accounts._id} {accounts._cash} {accounts._adminlevel} {accounts.Payday}");
        }
        /*
        [Command("save_base")]
        public void cmd_save_base(Player player)
        {
            Accounts accounts = player.GetData<Accounts>(Accounts._accountKey);
            if (!accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Moder) || !accounts.IsPlayerHasAdminLevel((int)Accounts.AdminsRanks.Admin)) return;

            if (accounts != null && Accounts.IsPlayerLoggedIn(player))
            {
                mysql.SaveAccount(accounts);
            }
        }*/
    }
}
