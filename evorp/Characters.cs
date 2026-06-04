using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace evorp
{
    class Characters
    {
        public const string charactersKey = "Characters_Data";
        public int id, socclub, adminlvl, lvl, exp, health, licenses, money, bank, bank_num, organization, accid;
        public string firstname, lastname, xyz;
        public float xPos;
        public float yPos;
        public float zPos;

        private Player _player;

        public Characters()
        {
            lvl = 0;
            exp = 0;
            money = 2000;
            bank = 0;
        }

        public Characters(string firstname, string lastname)
        {
            lvl = 0;
            exp = 0;
            money = 2000;
            bank = 0;
            this.firstname = firstname;
            this.lastname = lastname;
        }
    }
}
