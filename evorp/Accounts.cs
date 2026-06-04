using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace evorp
{
    class Accounts
    {
        public enum AdminsRanks {Player, Helper, Moder, Admin};

        public const string _accountKey = "Player_Data";
        public int _id, _adminlevel;
        public string _name;
        public long _cash;
        public int characterOne, characterTwo, characterThree;
        public Player _player;
        public int Payday;

        public Accounts()
        {
            this._name = "";
            this._cash = 0;
            this._adminlevel = 0;
            this.characterOne = -1;
            this.characterTwo = -1;
            this.characterThree = -1;
            this.Payday = 1;
    }
        public Accounts(string name, Player player, long cash = 0)
        {
            this._name = name;
            this._player = player;
            this._cash = cash;
            this._adminlevel = 0;
            this.characterOne = -1;
            this.characterTwo = -1;
            this.characterThree = -1;
        }

        public static bool IsPlayerLoggedIn(Player player)
        {
            if (player != null) return player.HasData(_accountKey);
            return false;
        }

        public bool IsPlayerHasAdminLevel(int adminlevel)
        {
            return this._adminlevel >= adminlevel;
        }

        public void Register(string login, string email, string password)
        {
            mysql.NewAccountRegister(this, login, email, password, NAPI.Player.GetPlayerSocialClubId(_player));
            Login(_player, true);
        }

        public void Login(Player player, bool isFirstLogin)
        {
            mysql.LoadAccount(this);
            if (isFirstLogin)
            {
                player.SendChatMessage("Регистрация прошла успешно!");
            }
            else
            {
                player.SendChatMessage("Авторизация прошла успешно!");
            }
            player.SetData(Accounts._accountKey, this);
        }
    }
}
