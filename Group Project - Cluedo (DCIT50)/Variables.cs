using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group_Project___Cluedo__DCIT50_
{
    internal class Variables
    {
        public static Random rnd = new Random();
        //Character Selection
        public static Image[] CharacterImage = new Image[]{
                Assets.SP_Green,
                Assets.SP_Plum,
                Assets.SP_Scarlet,
                Assets.SP_White,
                Assets.SP_Peacock,
                Assets.SP_Mustard
            };
        public static String[] CharacterName = new String[]{
                "Green",
                "Plum",
                "Scarlet",
                "White",
                "Peacock",
                "Mustard"
            };

        //Evidence
        public static Image[] EvidenceImage = new Image[]{
                Assets.SP_Green,
                Assets.SP_Plum,
                Assets.SP_Scarlet,
                Assets.SP_White,
                Assets.SP_Peacock,
                Assets.SP_Mustard,
                Assets.W_Pistol,
                Assets.W_Knife,
                Assets.W_Rope,
                Assets.W_Candlestick,
                Assets.L_Living_Room,
                Assets.L_Dining_Room,
                Assets.L_Kitchen,
                Assets.L_Spa,
                Assets.L_Hall
            };
        public static String[] Evidence = new String[]{
                "Green",
                "Plum",
                "Scarlet",
                "White",
                "Peacock",
                "Mustard",
                "Pistol",
                "Knife",
                "Rope",
                "Candlestick",
                "Living Room",
                "Dining Room",
                "Kitchen",
                "Spa",
                "Hall"
            };

        //Main Evidence
        public static int RndMainEvidenceSuspect = rnd.Next(0, 6);
        public static int RndMainEvidenceWeapon = rnd.Next(6, 10);
        public static int RndMainEvidenceLocation = rnd.Next(10, 15);


        //Shuffle Remaining Evidence
        public static int[] RemainingEvidence =
                            Enumerable.Range(0, Evidence.Length)
                            .Where(x => x != RndMainEvidenceSuspect &&
                                    x != RndMainEvidenceWeapon &&
                                    x != RndMainEvidenceLocation)
                            .OrderBy(x => rnd.Next())
                            .ToArray();

        //Player Evidence
        public static int[] RndPlayerEvidence = RemainingEvidence.Take(3).ToArray();
        public static int RndPlayerEvidence1 = RndPlayerEvidence[0];
        public static int RndPlayerEvidence2 = RndPlayerEvidence[1];
        public static int RndPlayerEvidence3 = RndPlayerEvidence[2];

        //Bot1 Evidence
        public static int[] RndBot1Evidence = RemainingEvidence.Skip(3).Take(3).ToArray();
        public static int RndBot1Evidence1 = RndBot1Evidence[0];
        public static int RndBot1Evidence2 = RndBot1Evidence[1];
        public static int RndBot1Evidence3 = RndBot1Evidence[2];

        //Bot2 Evidence
        public static int[] RndBot2Evidence = RemainingEvidence.Skip(6).Take(3).ToArray();
        public static int RndBot2Evidence1 = RndBot2Evidence[0];
        public static int RndBot2Evidence2 = RndBot2Evidence[1];
        public static int RndBot2Evidence3 = RndBot2Evidence[2];

        //Bot3 Evidence
        public static int[] RndBot3Evidence = RemainingEvidence.Skip(9).Take(3).ToArray();
        public static int RndBot3Evidence1 = RndBot3Evidence[0];
        public static int RndBot3Evidence2 = RndBot3Evidence[1];
        public static int RndBot3Evidence3 = RndBot3Evidence[2];

        //All Evidence Text
        //Main Evidence Text
        public static String MainEvidenceSuspect = Evidence[RndMainEvidenceSuspect];
        public static String MainEvidenceWeapon = Evidence[RndMainEvidenceWeapon];
        public static String MainEvidenceLocation = Evidence[RndMainEvidenceLocation];

        //Player Evidence Text
        public static String PlayerEvidence1 = Evidence[RndPlayerEvidence[0]];
        public static String PlayerEvidence2 = Evidence[RndPlayerEvidence[1]];
        public static String PlayerEvidence3 = Evidence[RndPlayerEvidence[2]];

        //Bot1 Evidence Text
        public static String Bot1Evidence1 = Evidence[RndBot1Evidence[0]];
        public static String Bot1Evidence2 = Evidence[RndBot1Evidence[1]];
        public static String Bot1Evidence3 = Evidence[RndBot1Evidence[2]];

        //Bot2 Evidence Text
        public static String Bot2Evidence1 = Evidence[RndBot2Evidence[0]];
        public static String Bot2Evidence2 = Evidence[RndBot2Evidence[1]];
        public static String Bot2Evidence3 = Evidence[RndBot2Evidence[2]];

        //Bot3 Evidence Text
        public static String Bot3Evidence1 = Evidence[RndBot3Evidence[0]];
        public static String Bot3Evidence2 = Evidence[RndBot3Evidence[1]];
        public static String Bot3Evidence3 = Evidence[RndBot3Evidence[2]];

    }
}
