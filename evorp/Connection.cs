using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace evorp
{
    class Connection : Script
    {
        [RemoteEvent("authOnRegister")]
        private void OnRegister(Player player, string login, string email, string password)
        {
            if (mysql.IsAccountExist(login))
            {
                NAPI.ClientEvent.TriggerClientEvent(player, "showTextError", "Этот логин уже занят");
            }
            if (mysql.IsMailDataDuplicate(email))
            {
                NAPI.ClientEvent.TriggerClientEvent(player, "showTextError", "Эта почта уже занята");
                return;
            }
            if(mysql.IsSocClubIdDataDuplicate(NAPI.Player.GetPlayerSocialClubId(player)))
            {
                NAPI.ClientEvent.TriggerClientEvent(player, "showTextError", "На этот SocialClub уже зарегистрирован аккаунт");
                return;
            }

            float xPos = (float)-1042.3002;
            float yPos = (float)-2744.6082;
            float zPos = (float)21.359415;

            player.Position = new Vector3(xPos, yPos, zPos);
            Accounts account = new Accounts(login, player);
            account.Register(login, email, password);
            NAPI.ClientEvent.TriggerClientEvent(player, "closeLoginWindow");
            NAPI.ClientEvent.TriggerClientEvent(player, "PlayerFreeze", false);
        }

        [RemoteEvent("authOnLogin")]
        private void OnLogin(Player player, string login, string password)
        {
            if (!mysql.IsAccountExist(login))
            {
                NAPI.ClientEvent.TriggerClientEvent(player, "showTextError", "Такого аккаунта не существует");
                return;
            }
            if(!mysql.IsValidPassword(login, password))
            {
                NAPI.ClientEvent.TriggerClientEvent(player, "showTextError", "Не верный пароль");
                return;
            }

            float xPos = (float)298.7916;
            float yPos = (float)-584.78723;
            float zPos = (float)43.26083;

            float xRot = 0;
            float yRot = 0;
            float zRot = (float)73.7057;

            player.Position = new Vector3(xPos, yPos, zPos);
            player.Rotation = new Vector3(xRot, yRot, zRot);

            Accounts account = new Accounts(login, player);
            account.Login(player, false);
            NAPI.ClientEvent.TriggerClientEvent(player, "closeLoginWindow");
            NAPI.ClientEvent.TriggerClientEvent(player, "PlayerFreeze", false);

            //NAPI.ClientEvent.TriggerClientEvent(player, "showLogin", account._name);

            if (account.characterOne == 1)
            {
                NAPI.ClientEvent.TriggerClientEvent(player, "showFirstPerson");
            }
            else
            {
                return;
            }
        }

        [RemoteEvent("onCreateCharacter")]

        private void createCharacter(Player player)
        {
            player.Dimension = 0;
            NAPI.ClientEvent.TriggerClientEvent(player, "closeCharacterWindow");
        }
    }
}
