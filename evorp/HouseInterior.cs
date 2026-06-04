using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;

namespace evorp
{
    class HouseInterior : Script
    {
        public string ipl { get; set; }
        public Vector3 position { get; set; }

        public HouseInterior()
        {

        }

        public HouseInterior(string ipl, Vector3 position)
        {
            this.ipl = ipl;
            this.position = position;
        }

        public static List<HouseInterior> Interior_Liste = new List<HouseInterior>
        {
            new HouseInterior("apa_v_mp_h_01_a", new Vector3(-774.17786, 330.86694, 207.62102))
        };

        public static Vector3 GetHouseAusgang(string ipl)
        {
            Vector3 position = new Vector3();
            foreach(HouseInterior iplsModel in Interior_Liste)
            {
                if(iplsModel.ipl == ipl)
                {
                    position = iplsModel.position;
                    break;
                }
            }
            return position;
        }           
    }
}
