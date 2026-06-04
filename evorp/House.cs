using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace evorp
{
    class House : Script
    {
        public static List<House> houseListe = new List<House>();
        public int id { get; set; }
        public string ipl { get; set; }
        public Vector3 position { get; set; }
        public int price { get; set; }
        public string owner { get; set; }
        public bool closed { get; set; }
        public bool status { get; set; }
        public TextLabel houseLabel { get; set; }
        public Marker houseMarker { get; set; }
        public Blip houseBlip { get; set; }

        public static House holeHouseMitId(int id)
        {
            House house = null;
            foreach(House haus in houseListe)
            {
                if(house.id == id)
                {
                    house = haus;
                    break;
                }
            }
            return house;
        }

        public static House holeHouseInReichweite(Player player, float distance = 1.5f)
        {
            House house = null;
            foreach(House haus in houseListe)
            {
                if(haus != null && player.Position.DistanceTo(haus.position) < distance)
                {
                    house = haus;
                }
            }
            return house;
        }
        public static bool HatSpielerSchluessel(Player player, House house)
        {
            return player.Name == house.owner;
        }
    }
}
