using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;
using MySql.Data.MySqlClient;

namespace evorp
{
    class mysql
    {
        private static MySqlConnection _connection;
        private String _host { get; set; }
        private String _user { get; set; }
        private String _pass { get; set; }
        private String _base { get; set; }

        private mysql()
        {
            this._host = "localhost"; //название хоста
            this._user = "root"; //логин аккаунта в phpMyAdmin
            this._pass = "root"; //пароль аккаунта в phpMyAdmin
            this._base = "ragemp_base"; //название базы данных
        }

        public static void InitConnection()
        {
            mysql sql = new mysql();
            String SQLconnection = $"SERVER={sql._host}; DATABASE={sql._base}; UID={sql._user}; PASSWORD={sql._pass}";
            _connection = new MySqlConnection(SQLconnection);


            try
            {
                _connection.Open();
                NAPI.Util.ConsoleOutput("Успешное подключение к серверу MYSQL!");
            }
            catch (Exception ex)
            {
                NAPI.Util.ConsoleOutput("Не успешное подключение к серверу MYSQL!");
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
                NAPI.Task.Run(() =>
                    {
                        Environment.Exit(0);
                    }, delayTime: 5000);
            }
        }
        public static bool IsAccountExist(string name)
        {
            MySqlCommand command = _connection.CreateCommand();

            command.CommandText = "SELECT * FROM accounts WHERE name=@name LIMIT 1";
            command.Parameters.AddWithValue("@name", name);

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                if(reader.HasRows)
                {
                    return true;
                }
                return false;
            }
        }

        public static void NewAccountRegister(Accounts accounts, string login, string email, string password, ulong socid)
        {
            string saltPw = BCrypt.HashPassword(password, BCrypt.GenerateSalt());


            try
            {
                MySqlCommand command = _connection.CreateCommand();

                command.CommandText = "INSERT INTO accounts (pass, name, cash, email, socid, payday) VALUES (@pass, @name, @cash, @email, @socid, @payday)";
                command.Parameters.AddWithValue("@pass", saltPw);
                command.Parameters.AddWithValue("@name", login);
                command.Parameters.AddWithValue("@cash", accounts._cash);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@socid", socid);
                command.Parameters.AddWithValue("@payday", accounts.Payday);

                command.ExecuteNonQuery();

                accounts._id = (int)command.LastInsertedId;
            }
            catch(Exception ex)
            {
                NAPI.Util.ConsoleOutput("Исключение: " + ex);
            }
        }
        public static void LoadAccount(Accounts accounts)
        {
            MySqlCommand command = _connection.CreateCommand();

            command.CommandText = "SELECT * FROM accounts WHERE name=@name LIMIT 1 ";
            command.Parameters.AddWithValue("@name", accounts._name);

            using(MySqlDataReader reader = command.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    reader.Read();
                    accounts._id = reader.GetInt32("id");
                    accounts._cash = reader.GetInt32("cash");
                    accounts._adminlevel = reader.GetInt32("adminlevel");
                    accounts.characterOne = reader.GetInt32("characterOne");
                    accounts.characterTwo = reader.GetInt32("characterTwo");
                    accounts.characterThree = reader.GetInt32("characterThree");
                    accounts.Payday = reader.GetInt16("payday");
                }
            }

            Characters c = new Characters();
            LoadCharacterInfo(accounts, c);
        }
        public static void SaveAccount(Accounts accounts)
        {
            MySqlCommand command = _connection.CreateCommand();

            command.CommandText = "UPDATE accounts SET cash = @cash, payday = @payday";
            command.CommandText += " WHERE id = @id";

            command.Parameters.AddWithValue("@cash", accounts._cash);
            command.Parameters.AddWithValue("@payday", accounts.Payday);
            command.Parameters.AddWithValue("@id", accounts._id);

            command.ExecuteNonQuery();
        }
        public static bool IsValidPassword(string name, string inputPw)
        {
            string temppass = " ";
            MySqlCommand command = _connection.CreateCommand();
            command.CommandText = "SELECT pass FROM accounts WHERE name=@name LIMIT 1";
            command.Parameters.AddWithValue("@name", name);

            using(MySqlDataReader reader = command.ExecuteReader())
            {
                if(reader.HasRows)
                {
                    reader.Read();
                    temppass = reader.GetString("pass");
                }
            }
            if (BCrypt.CheckPassword(inputPw, temppass)) return true;
            return false;
        }
        public static bool IsMailDataDuplicate(string email)
        {

            MySqlCommand command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM accounts WHERE email=@email LIMIT 1";
            command.Parameters.AddWithValue("@email", email);

            using(MySqlDataReader reader = command.ExecuteReader())
            {
                if(reader.HasRows)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool IsSocClubIdDataDuplicate(ulong socid)
        {
            MySqlCommand command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM accounts WHERE socid=@socid LIMIT 1";
            command.Parameters.AddWithValue("@socid", socid);

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    return true;
                }
            }
            return false;
        }
        public static void LoadCharacterInfo(Accounts accounts, Characters character)
        {
            MySqlCommand command = _connection.CreateCommand();

            command.CommandText = "SELECT * FROM characters WHERE accid=@accid LIMIT 1 ";
            command.Parameters.AddWithValue("@accid", accounts._id);

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    reader.Read();
                    character.firstname = reader.GetString("firstname");
                    character.lastname = reader.GetString("lastname");
                    character.xyz = reader.GetString("xyz");
                    character.lvl = reader.GetInt32("lvl");
                    character.exp = reader.GetInt32("exp");
                    character.money = reader.GetInt32("money");
                    character.bank = reader.GetInt32("bank");
                    character.socclub = reader.GetByte("socclub");
                }
                else
                {
                    return;
                }
            }
        }/*
        public static void SavePosition(Characters character, Accounts accounts)
        {
            MySqlCommand command = _connection.CreateCommand();

            command.CommandText = "UPDATE characters SET (xPos=@xPos, yPos=@yPos, zPos=@zPos)  WHERE id=@id";
            command.Parameters.AddWithValue("@xPos", character.xPos);
            command.Parameters.AddWithValue("@yPos", character.yPos);
            command.Parameters.AddWithValue("@zPos", character.zPos);
            command.Parameters.AddWithValue("@id", accounts._id);
        }*/

        //House system
        public static int ErstelleHouse(House house)
        {
            int houseID = 0;
            try
            {
                MySqlCommand command = _connection.CreateCommand();

                command.CommandText = "INSERT INTO house (ipl, posX, posY, posZ, price, closed) VALUES (@ipl, @posX, @posY, @posZ, @price, @closed)";
                command.Parameters.AddWithValue("@ipl", house.ipl);
                command.Parameters.AddWithValue("@posX", house.position.X);
                command.Parameters.AddWithValue("@posY", house.position.Y);
                command.Parameters.AddWithValue("@posZ", house.position.Z);
                command.Parameters.AddWithValue("@price", house.price);
                command.Parameters.AddWithValue("@closed", house.closed);

                command.ExecuteNonQuery();
                houseID = (int)command.LastInsertedId;
            }
            catch(Exception e)
            {
                NAPI.Util.ConsoleOutput("[ErstelleHouse]:" + e.ToString());
            }
            return houseID;
        }

        public static void HouseSpeichern(House house)
        {
            try
            {
                MySqlCommand command = _connection.CreateCommand();

                command.CommandText = "UPDATE house SET ipl = @ipl, posX = @posX, posY = @posY, posZ = @posZ, owner = @owner, status = @status, closed = @closed";
                command.CommandText += " WHERE id = @id";

                command.Parameters.AddWithValue("@ipl", house.ipl);
                command.Parameters.AddWithValue("@posX", house.position.X);
                command.Parameters.AddWithValue("@posY", house.position.Y);
                command.Parameters.AddWithValue("@posZ", house.position.Z);
                command.Parameters.AddWithValue("@owner", house.owner);
                command.Parameters.AddWithValue("@status", house.status);
                command.Parameters.AddWithValue("@price", house.price);
                command.Parameters.AddWithValue("@closed", house.closed);
                command.Parameters.AddWithValue("@id", house.id);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                NAPI.Util.ConsoleOutput("[ErstelleHouse]:" + e.ToString());
            }
        }

        public static List<House> LadeAllHouses()
        {
            List<House> houseListeTemp = new List<House>();

            MySqlCommand command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM house";

            using(MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    House house = new House();

                    float posX = reader.GetFloat("posX");
                    float posY = reader.GetFloat("posY");
                    float posZ = reader.GetFloat("posZ");

                    house.id = reader.GetInt32("id");
                    house.ipl = reader.GetString("ipl");
                    house.position = new Vector3(posX, posY, posZ);
                    house.price = reader.GetInt16("price");
                    house.owner = reader.GetString("owner");
                    house.status = reader.GetBoolean("status");
                    house.closed = reader.GetBoolean("closed");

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

                    houseListeTemp.Add(house);
                }
            }

            return houseListeTemp;
        }
    }
}
