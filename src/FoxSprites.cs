using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace KitsunePet
{
    public enum FoxAnim
    {
        Idle1,
        Idle2,
        IdleBlink,
        Walk1,
        Walk2,
        Walk3,
        Walk4,
        Run1,
        Run2,
        Sit1,
        Sit2,
        Sleep1,
        Sleep2,
        Jump,
        Fall,
        Happy1,
        Happy2,
        Eat1,
        Eat2,
        Carried,
        PeekSide,
        PeekDown,
        Dizzy1,
        Dizzy2,
        Startled,
        Stretch,
        Sneeze1,
        Sneeze2
    }

    public static class FoxSprites
    {
        public const int FrameW = 36;
        public const int FrameH = 28;

        // Soft, warm cozy indie-game fox palette (plush rounded contours, warm cocoa outlines — never harsh/cat-spiky)
        private static readonly Dictionary<char, Color> Palette = new Dictionary<char, Color>
        {
            { 'O', Color.FromArgb(255, 232, 114, 52)  }, // Soft warm fox orange
            { 'L', Color.FromArgb(255, 248, 158, 92)  }, // Plush sunlit peach-orange highlight
            { 'D', Color.FromArgb(255, 186, 78, 34)   }, // Warm russet fur shadow
            { 'W', Color.FromArgb(255, 255, 248, 236) }, // Soft cream white (fluffy muzzle/chest/tail tip)
            { 'S', Color.FromArgb(255, 230, 214, 196) }, // Gentle warm cream shadow
            { 'K', Color.FromArgb(255, 74, 44, 34)    }, // Warm espresso-brown soft outline
            { 'N', Color.FromArgb(255, 102, 66, 54)   }, // Soft dark cocoa stockings / ear-tips / button nose
            { 'E', Color.FromArgb(255, 42, 26, 24)    }, // Soft expressive dark eye
            { 'G', Color.FromArgb(255, 255, 255, 255) }, // Crisp eye highlight
            { 'P', Color.FromArgb(255, 246, 178, 170) }, // Soft rosy inner ear / blush
            { 'R', Color.FromArgb(255, 214, 46, 58)   }, // Santa hat / heart crimson red
            { 'H', Color.FromArgb(255, 242, 92, 102)  }, // Santa hat bright highlight
            { 'Q', Color.FromArgb(255, 156, 24, 38)   }, // Santa hat deep red shade
            { 'V', Color.FromArgb(255, 78, 192, 104)  }, // Leaf / code green
            { 'B', Color.FromArgb(255, 92, 190, 255)  }, // Butterfly / sweat drop / headphone cyan
            { 'Y', Color.FromArgb(255, 252, 214, 82)  }, // Dizzy star / music note / sparkle gold
            { 'Z', Color.FromArgb(255, 182, 212, 255) }, // Sleep Zzz
            { 'C', Color.FromArgb(255, 236, 230, 224) }, // Soft dust / sneeze puff
            { 'M', Color.FromArgb(255, 98, 110, 132)  }, // Headphone band steel
        };

        private static readonly Dictionary<string, Bitmap> Cache = new Dictionary<string, Bitmap>();

        // 36x28 soft, plush, unmistakably FOX silhouette (rounded dark-tipped fox ears, longer rounded fox snout, HUGE cloud-like bushy tail!)
        // Facing RIGHT by default; cleanly mirrored for LEFT.
        private static readonly Dictionary<FoxAnim, string[]> RawFrames = new Dictionary<FoxAnim, string[]>
        {
            { FoxAnim.Idle1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..................KKK...KKK.........",
                ".................KNNNK.KNNNK........",
                ".................KNWPK.KNPPK........",
                ".................KOWWKKKOPOK........",
                "................KLLOOOOOOLLKK.......",
                "...............KLLOOOOOOOOOLLK......",
                "...KKKKKK.....KLOOOGEOOOOOOGEKK.....",
                "..KWWWWWWKK...KLOOOEEOOOOOOEEOKK....",
                ".KWWWWWWWWSK..KLOOOOOOOOWWWWWWWKK...",
                ".KWWWWWWOOODK.KLLOOOWWWWWWWWWWWNNK..",
                ".KWWOOOOOOODKKKLLOOOOOWWWWWWWSSKK...",
                "..KOOOOOOOOOOOLOOOOOOOOOOOWWWKK.....",
                "...KOOOOOOOOOOLOOOOOOOOOOOWWWK......",
                "....KDDDDDDDDKOOOOOOOOOOOOWWK.......",
                "......KKKKKKK.KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                "..............KDK.KDK..KDK.KDK......",
                "..............KNK.KNK..KNK.KNK......",
                "..............KKK.KKK..KKK.KKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Idle2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..................KKK...KKK.........",
                ".................KNNNK.KNNNK........",
                ".................KNWPK.KNPPK........",
                "..KKKKKK.........KOWWKKKOPOK........",
                ".KWWWWWWKK......KLLOOOOOOLLKK.......",
                "KWWWWWWWWSK....KLLOOOOOOOOOLLK......",
                "KWWWWWWOOODK..KLOOOGEOOOOOOGEKK.....",
                "KWWOOOOOOODK..KLOOOEEOOOOOOEEOKK....",
                ".KOOOOOOOOODK.KLOOOOOOOOWWWWWWWKK...",
                "..KOOOOOOOOODKKLLOOOWWWWWWWWWWWNNK..",
                "...KDDDDDDDDKKKLLOOOOOWWWWWWWSSKK...",
                ".....KKKKKKKKLLOOOOOOOOOOOWWWK......",
                "..............KOOOOOOOOOOOWWK.......",
                "..............KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                "..............KDK.KDK..KDK.KDK......",
                "..............KNK.KNK..KNK.KNK......",
                "..............KKK.KKK..KKK.KKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.IdleBlink, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..................KKK...KKK.........",
                ".................KNNNK.KNNNK........",
                ".................KNWPK.KNPPK........",
                ".................KOWWKKKOPOK........",
                "................KLLOOOOOOLLKK.......",
                "...............KLLOOOOOOOOOLLK......",
                "...KKKKKK.....KLOOOOOOOOOOOOOKK.....",
                "..KWWWWWWKK...KLOOOKKKOOOOKKKOKK....",
                ".KWWWWWWWWSK..KLOOOOOOOOWWWWWWWKK...",
                ".KWWWWWWOOODK.KLLOOOWWWWWWWWWWWNNK..",
                ".KWWOOOOOOODKKKLLOOOOOWWWWWWWSSKK...",
                "..KOOOOOOOOOOOLOOOOOOOOOOOWWWKK.....",
                "...KOOOOOOOOOOLOOOOOOOOOOOWWWK......",
                "....KDDDDDDDDKOOOOOOOOOOOOWWK.......",
                "......KKKKKKK.KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                "..............KDK.KDK..KDK.KDK......",
                "..............KNK.KNK..KNK.KNK......",
                "..............KKK.KKK..KKK.KKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Walk1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................KKK...KKK........",
                "..................KNNNK.KNNNK.......",
                "..................KNWPK.KNPPK.......",
                "..................KOWWKKKOPOK.......",
                ".................KLLOOOOOOLLKK......",
                "..KKKKKK........KLLOOOOOOOOOLLK.....",
                ".KWWWWWWKK.....KLOOOGEOOOOOOGEKK....",
                "KWWWWWWWWSK....KLOOOEEOOOOOOEEOKK...",
                "KWWWWWWOOODK...KLOOOOOOOOWWWWWWWKK..",
                "KWWOOOOOOODK..KLLOOOWWWWWWWWWWWNNK..",
                ".KOOOOOOOOODKKKLLOOOOOWWWWWWWSSKK...",
                "..KOOOOOOOOOOOLOOOOOOOOOOOWWWKK.....",
                "...KDDDDDDDDKKOOOOOOOOOOOOWWK.......",
                ".....KKKKKKKK.KDOOOOOOOODWWK........",
                ".............KDOODDDDDDWWK..........",
                "............KDK...KDK....KDK........",
                "...........KNK.....KNK....KNK.......",
                "...........KKK.....KKK.....KKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Walk2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................KKK...KKK........",
                "..................KNNNK.KNNNK.......",
                "..................KNWPK.KNPPK.......",
                "..................KOWWKKKOPOK.......",
                "...KKKKKK........KLLOOOOOOLLKK......",
                "..KWWWWWWKK.....KLLOOOOOOOOOLLK.....",
                ".KWWWWWWWWSK...KLOOOGEOOOOOOGEKK....",
                ".KWWWWWWOOODK..KLOOOEEOOOOOOEEOKK...",
                ".KWWOOOOOOODK..KLOOOOOOOOWWWWWWWKK..",
                "..KOOOOOOOOODKKLLOOOWWWWWWWWWWWNNK..",
                "...KOOOOOOOOOOLOOOOOOOWWWWWWWSSKK...",
                "....KDDDDDDDDKOOOOOOOOOOOOWWWK......",
                "......KKKKKKK.KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                "..............KDK..KDK..KDK.........",
                "..............KNK..KNK..KNK.........",
                "..............KKK..KKK..KKK.........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Walk3, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................KKK...KKK........",
                "..................KNNNK.KNNNK.......",
                "..................KNWPK.KNPPK.......",
                "..................KOWWKKKOPOK.......",
                ".................KLLOOOOOOLLKK......",
                "................KLLOOOOOOOOOLLK.....",
                "..KKKKKK.......KLOOOGEOOOOOOGEKK....",
                ".KWWWWWWKK.....KLOOOEEOOOOOOEEOKK...",
                "KWWWWWWWWSK....KLOOOOOOOOWWWWWWWKK..",
                "KWWWWWWOOODK..KLLOOOWWWWWWWWWWWNNK..",
                "KWWOOOOOOODKKKKLLOOOOOWWWWWWWSSKK...",
                ".KOOOOOOOOOOOOLOOOOOOOOOOOWWWKK.....",
                "..KDDDDDDDDDDKOOOOOOOOOOOOWWK.......",
                ".....KKKKKKKK.KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                "...............KDK.KDK..KDK.........",
                "................KNKKNK.KNK..........",
                "................KKKKKK.KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Walk4, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................KKK...KKK........",
                "..................KNNNK.KNNNK.......",
                "..................KNWPK.KNPPK.......",
                "..................KOWWKKKOPOK.......",
                "..KKKKKK.........KLLOOOOOOLLKK......",
                ".KWWWWWWKK......KLLOOOOOOOOOLLK.....",
                "KWWWWWWWWSK....KLOOOGEOOOOOOGEKK....",
                "KWWWWWWOOODK...KLOOOEEOOOOOOEEOKK...",
                "KWWOOOOOOODK...KLOOOOOOOOWWWWWWWKK..",
                ".KOOOOOOOOODKKKLLOOOWWWWWWWWWWWNNK..",
                "..KOOOOOOOOOOOLOOOOOOOWWWWWWWSSKK...",
                "...KDDDDDDDDKKOOOOOOOOOOOOWWWK......",
                ".....KKKKKKKK.KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                ".............KDK...KDK..KDK.........",
                "............KNK....KNK...KNK........",
                "............KKK....KKK...KKK........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Run1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................KKK..KKK.........",
                "..................KNNNKKNNNK........",
                "..................KOWWKKOPOK........",
                ".................KLLOOOOOOLLKK......",
                ".KKKKKK.........KLLOOOOOOOOOLLK.....",
                "KWWWWWWKK......KLOOOGEOOOOOOGEKK....",
                "KWWWWWWWSK.....KLOOOEEOOOOOOEEOKK...",
                "KWWWOOOOODKKKKKKLOOOOOOOOWWWWWWWKK..",
                ".KOOOOOOOOOOOOOLOOOWWWWWWWWWWWWNNK..",
                "..KOOOOOOOOOOOOOOOWWWWWWWWWWWSSKK...",
                "...KDDDDDDDDDDKOOOOOOOOOOOWWWK......",
                ".....KKKKKKKKKKDOOOOOOOODWWKK.......",
                "..............KDOODDDDDWWKK.........",
                "............KKDK........KDK.........",
                "...........KNK...........KNK........",
                "..........KKK.............KKK.......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Run2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................KKK..KKK.........",
                "..................KNNNKKNNNK........",
                "..................KOWWKKOPOK........",
                ".................KLLOOOOOOLLKK......",
                "..KKKKKK........KLLOOOOOOOOOLLK.....",
                ".KWWWWWWKK.....KLOOOGEOOOOOOGEKK....",
                "KWWWWWWWWSK....KLOOOEEOOOOOOEEOKK...",
                "KWWWOOOOODKKKKKKLOOOOOOOOWWWWWWWKK..",
                ".KOOOOOOOOOOOOOLOOOWWWWWWWWWWWWNNK..",
                "..KOOOOOOOOOOOOOOOWWWWWWWWWWWSSKK...",
                "...KDDDDDDDDDDKOOOOOOOOOOOWWWK......",
                ".....KKKKKKKKKKDOOOOOOOODWWK........",
                "..............KDOODDDDDWWK..........",
                "...............KDK....KDK...........",
                "................KNK..KNK............",
                "................KKK..KKK............",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Sit1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...............KKK...KKK............",
                "..............KNNNK.KNNNK...........",
                "..............KNWPK.KNPPK...........",
                "..............KOWWKKKOPOK...........",
                ".............KLLOOOOOOLLKK..........",
                "............KLLOOOOOOOOOLLK.........",
                "...........KLOOOGEOOOOOOGEKK........",
                "...........KLOOOEEOOOOOOEEOKK.......",
                "...........KLOOOOOOOOWWWWWWWKK......",
                "...........KLLOOOWWWWWWWWWWWNNK.....",
                "............KLLOOOOOWWWWWWWSSK......",
                "...KKKKKK..KLLOOOOOOOOOOWWWK........",
                "..KWWWWWWKKLOOOOOOOOOOOOWWWK........",
                ".KWWWWWWWWSKDOOOOOOOOOOOWWWK........",
                ".KWWWWWWOOOKDOOOOOOOOOOOWWK.........",
                ".KWWOOOOOOOKKDOOOOOODDDDWWK.........",
                "..KOOOOOOOOOKKDOOODDDDDKNK..........",
                "...KDDDDDDDDKKDK..KDK..KNK..........",
                ".....KKKKKKKKKK...KKK..KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Sit2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...............KKK...KKK............",
                "..............KNNNK.KNNNK...........",
                "..............KNWPK.KNPPK...........",
                "..............KOWWKKKOPOK...........",
                ".............KLLOOOOOOLLKK..........",
                "............KLLOOOOOOOOOLLK.........",
                "...........KLOOOGEOOOOOOGEKK........",
                "...........KLOOOEEOOOOOOEEOKK.......",
                "...........KLOOOOOOOOWWWWWWWKK......",
                "...........KLLOOOWWWWWWWWWWWNNK.....",
                "..KKKKKK....KLLOOOOOWWWWWWWSSK......",
                ".KWWWWWWKK.KLLOOOOOOOOOOWWWK........",
                "KWWWWWWWWSKKLOOOOOOOOOOOWWWK........",
                "KWWWWWWOOODKDOOOOOOOOOOOWWWK........",
                "KWWOOOOOOODKDOOOOOOOOOOOWWK.........",
                ".KOOOOOOOOOKKDOOOOOODDDDWWK.........",
                "..KDDDDDDDDKKKDOOODDDDDKNK..........",
                "....KKKKKKKK.KDK..KDK..KNK..........",
                ".............KKK..KKK..KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Sleep1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                ".........KKKKKKKKKKKK...............",
                ".......KKLLLLLLLLLLLLKK....KKK......",
                "......KLLOOOOOOOOOOOOOLK..KNNNK.....",
                ".....KLOOOOOOOOOOOOOOOOKKKNPOPK.....",
                "....KDOOOOKKKKKKKOOOOOOOOOOOLLK.....",
                "....KDOOKWWWWWWWWWKOOKOOOOOOOKKK....",
                "....KDDKWWWWWWWWWWSKWWKKWKKWWWNNK...",
                "....KDDKOOOOOOOOOOOKWWWWWWWWSSKK....",
                ".....KKKKKKKKKKKKKKKKKKKKKKKKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Sleep2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "........KKKKKKKKKKKKK...............",
                "......KKLLLLLLLLLLLLLOOK..KNNNK.....",
                ".....KLOOOOOOOOOOOOOOOOKKKNPOPK.....",
                "....KDOOOOKKKKKKKOOOOOOOOOOOLLK.....",
                "....KDOOKWWWWWWWWWKOOKOOOOOOOKKK....",
                "....KDDKWWWWWWWWWWSKWWKKWKKWWWNNK...",
                "....KDDKOOOOOOOOOOOKWWWWWWWWSSKK....",
                ".....KKKKKKKKKKKKKKKKKKKKKKKKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Jump, new[] {
                "....................................",
                "....................................",
                "...................KKK...KKK........",
                "..................KNNNK.KNNNK.......",
                "..................KNWPK.KNPPK.......",
                "..................KOWWKKKOPOK.......",
                ".................KLLOOOOOOLLKK......",
                "................KLLOOOOOOOOOLLK.....",
                "...............KLOOOGEOOOOOOGEKK....",
                "...............KLOOOEEOOOOOOEEOKK...",
                "...............KLOOOOOOOOWWWWWWWKK..",
                "...............KLLOOOWWWWWWWWWWWNNK.",
                "..............KLLOOOOOWWWWWWWSSKK...",
                "....KKKKKK...KLLOOOOOOOOOOWWWK......",
                "...KWWWWWWKKKLOOOOOOOOOOOOWWK.......",
                "..KWWWWWWWWSKDOOOOOOOOOODWWK........",
                "..KWWWWWWOOOKDOODDDDDDDDWWKK........",
                "..KWWOOOOOOOKDK........KDK..........",
                "...KOOOOOOOOOKNK........KNK.........",
                "....KDDDDDDDDKKKK........KKK........",
                "......KKKKKKKK......................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Fall, new[] {
                "....................................",
                "....................................",
                "....................................",
                "..................KKK...KKK.........",
                ".................KNNNK.KNNNK........",
                ".................KNWPK.KNPPK........",
                ".................KOWWKKKOPOK........",
                "..KKKKKK........KLLOOOOOOLLKK.......",
                ".KWWWWWWKK.....KLLOOOOOOOOOLLK......",
                "KWWWWWWWWSK...KLOOOGEOOOOOOGEKK.....",
                "KWWWWWWOOODK..KLOOOEEOOOOOOEEOKK....",
                "KWWOOOOOOODK..KLOOOOOOOOWWWWWWWKK...",
                ".KOOOOOOOOODKKKLLOOOWWWWWWWWWWWNNK..",
                "..KOOOOOOOOODKKLLOOOOOWWWWWWWSSKK...",
                "...KDDDDDDDDKKLLOOOOOOOOOOWWWK......",
                ".....KKKKKKKKKDOOOOOOOOOODWWK.......",
                "............KDOODDDDDDDDWWK.........",
                "...........KDK...........KDK........",
                "..........KNK.............KNK.......",
                "..........KKK.............KKK.......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Happy1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...............KKK...KKK............",
                "..............KNNNK.KNNNK...........",
                "..............KNWPK.KNPPK...........",
                "..............KOWWKKKOPOK...........",
                ".............KLLOOOOOOLLKK..........",
                "............KLLOOOOOOOOOLLK.........",
                "...........KLOOOKKKOOOOKKKK.........",
                "...........KLOPOOOOOOOPOOOOOK.......",
                "...........KLOOOOOOOOWWWWWWWKK......",
                "...........KLLOOOWWWWWWWWWWWNNK.....",
                "............KLLOOOOOWWWWWWWSSK......",
                "...KKKKKK..KLLOOOOOOOOOOWWWK........",
                "..KWWWWWWKKLOOOOOOOOOOOOWWWK........",
                ".KWWWWWWWWSKDOOOOOOOOOOOWWWK........",
                ".KWWWWWWOOOKDOOOOOOOOOOOWWK.........",
                ".KWWOOOOOOOKKDOOOOOODDDDWWK.........",
                "..KOOOOOOOOOKKDOOODDDDDKNK..........",
                "...KDDDDDDDDKKDK..KDK..KNK..........",
                ".....KKKKKKKKKK...KKK..KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Happy2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "...............KKK...KKK............",
                "..............KNNNK.KNNNK...........",
                "..............KNWPK.KNPPK...........",
                "..............KOWWKKKOPOK...........",
                ".............KLLOOOOOOLLKK..........",
                "............KLLOOOOOOOOOLLK.........",
                "...........KLOOOKKKOOOOKKKK.........",
                "...........KLOPOOOOOOOPOOOOOK.......",
                "...........KLOOOOOOOOWWWWWWWKK......",
                "...........KLLOOOWWWWWWWWWWWNNK.....",
                "..KKKKKK....KLLOOOOOWWWWWWWSSK......",
                ".KWWWWWWKK.KLLOOOOOOOOOOWWWK........",
                "KWWWWWWWWSKKLOOOOOOOOOOOWWWK........",
                "KWWWWWWOOODKDOOOOOOOOOOOWWWK........",
                "KWWOOOOOOODKDOOOOOOOOOOOWWK.........",
                ".KOOOOOOOOOKKDOOOOOODDDDWWK.........",
                "..KDDDDDDDDKKKDOOODDDDDKNK..........",
                "....KKKKKKKK.KDK..KDK..KNK..........",
                ".............KKK..KKK..KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Eat1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...KKKKKK...........................",
                "..KWWWWWWKK............KKK..KKK.....",
                ".KWWWWWWWWSK..........KNNNKKNNNK....",
                ".KWWWWWWOOODK.........KNWPKKNPPK....",
                ".KWWOOOOOOODKKKKKKKK..KOWWKKOPOK....",
                "..KOOOOOOOOOOOOOOOOLKKLLOOOOOOLLKK..",
                "...KDDDDDDDDDDDDDDOLKLLOOOOOOOOOLLK.",
                ".....KKKKKKKKKKKOOOLKLOOOGEOOOOGEKK.",
                "..............KDOOOLKLOOOEEOOOOEEOKK",
                "..............KDOOODKLOOOOOOWWWWWWWK",
                "..............KDOOODKLLOOOWWWWWWWWNN",
                "..............KDK.KDK..KDKWWWWWWSSK.",
                "..............KNK.KNK..KNKKKKKKKK...",
                "..............KKK.KKK..KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Eat2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..KKKKKK............................",
                ".KWWWWWWKK..........................",
                "KWWWWWWWWSK............KKK..KKK.....",
                "KWWWWWWOOODK..........KNNNKKNNNK....",
                "KWWOOOOOOODKKKKKKKK...KNWPKKNPPK....",
                ".KOOOOOOOOOOOOOOOOLKK.KOWWKKOPOK....",
                "..KDDDDDDDDDDDDDDOLKKLLOOOOOOLLKK...",
                ".....KKKKKKKKKKKOOOLKLLOOOOOOOOLLK..",
                "..............KDOOOLKLOOOKKKOOKKKK..",
                "..............KDOOODKLOOOOOOWWWWWWK.",
                "..............KDOOODKLLOOOWWWWWWWNN.",
                "..............KDK.KDK..KDKWWWWWSSK..",
                "..............KNK.KNK..KNKKKKKKKK...",
                "..............KKK.KKK..KKK..........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Carried, new[] {
                "....................................",
                "....................................",
                ".............KKK...KKK..............",
                "............KNNNK.KNNNK.............",
                "............KNWPK.KNPPK.............",
                "............KOWWKKKOPOK.............",
                "...........KLLOOOOOOLLKK............",
                "..........KLLOOOOOOOOOLLK...........",
                ".........KLOOOGEOOOOOOGEKK..........",
                ".........KLOOOEEOOOOOOEEOKK.........",
                ".........KLOOOOOOOOWWWWWWWKK........",
                ".........KLLOOOWWWWWWWWWWWNNK.......",
                "..........KLLOOOOOWWWWWWWSSK........",
                "..........KLLOOOOOOOOOOWWWK.........",
                "..........KDOOOOOOOOOOOWWK..........",
                "........KKKDOOOOOOOOOODWWK..........",
                "......KKOOOKDOOODDDDDDWWK...........",
                ".....KWWOOOOKDK.....KDK.............",
                ".....KWWWWWWKNK.....KNK.............",
                ".....KWWWWWKKK......KKK.............",
                "......KKKKKK........................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.PeekSide, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...KKK...KKK........................",
                "..KNNNK.KNNNK.......................",
                "..KNWPK.KNPPK.......................",
                "..KOWWKKKOPOK.......................",
                ".KLLOOOOOOLLKK......................",
                "KLLOOOOOOOOOLLK.....................",
                "KLOOOGEOOOOOOGEKK...................",
                "KLOOOEEOOOOOOEEOKK..................",
                "KLOOOOOOOOWWWWWWWKK.................",
                "KLLOOOWWWWWWWWWWWNNK................",
                "KLLOOOOOWWWWWWWSSKK.................",
                "KDOOOOOOOOOOOWWWK...................",
                "KDK.......KDK.......................",
                "KNK.......KNK.......................",
                "KKK.......KKK.......................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.PeekDown, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                ".........KKK...........KKK..........",
                "........KNNNK.........KNNNK.........",
                "........KNWPK.........KPWNK.........",
                "........KOWWKKKKKKKKKKKWOK..........",
                ".......KLLOOOOOOOOOOOOOOLLK.........",
                "......KLLOOOOOOOOOOOOOOOOLLK........",
                ".....KLOOOOGEOOOOOOOOGEOOOOLK.......",
                ".....KLOOOOEEOOOOOOOOEEOOOOLK.......",
                ".....KLLOOOOOOOWWWWWOOOOOOLLK.......",
                "......KWWWWWWWWWWNNWWWWWWWWK........",
                "......KKK..KKKKKKWWKKKK..KKK........",
                "......KNK.....KKKKKKKK...KNK........",
                "......KKK................KKK........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Dizzy1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..............KKK.....KKK...........",
                ".............KNNNK...KNNNK..........",
                ".............KOWPKKKKNPWOK..........",
                ".............KLLOOOOOOLLKK..........",
                "............KLLOOOOOOOOOLLK.........",
                "...KKKKKK..KLOOOKOKOOOKOKOKK........",
                "..KWWWWWWKKKLOOOOKOOOOOKOOOKK.......",
                ".KWWWWWWWWSKLOOOKOKOOOKOKWWWWWKK....",
                ".KWWWWWWOOOKLLOOOWWWWWWWWWWWWNNK....",
                ".KWWOOOOOOOKLLOOOOOOWWWWWWWSSKK.....",
                "..KOOOOOOOOOKDOOOOOOOOOOOWWWK.......",
                "...KDDDDDDDDKDOOODDDDDDDDWWK........",
                ".....KKKKKKKKKKK.......KKKKK........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Dizzy2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..............KKK.....KKK...........",
                ".............KNNNK...KNNNK..........",
                ".............KOWPKKKKNPWOK..........",
                "............KLLOOOOOOOOLLKK.........",
                "..KKKKKK...KLLOOOOOOOOOOLLK.........",
                ".KWWWWWWKK.KLOOOOKOOOOOKOOOKK.......",
                "KWWWWWWWWSKKLOOOKOKOOOKOKOOOKK......",
                "KWWWWWWOOODKLOOOOKOOOOOKWWWWWWKK....",
                "KWWOOOOOOODKLLOOOWWWWWWWWWWWWNNK....",
                ".KOOOOOOOOOKLLOOOOOOWWWWWWWSSKK.....",
                "..KDDDDDDDDKDOOODDDDDDDDWWWK........",
                "....KKKKKKKKKKKK.......KKKKK........",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Startled, new[] {
                "....................................",
                "....................................",
                "..................KKK...KKK.........",
                ".................KNNNK.KNNNK........",
                ".................KNWPK.KNPPK........",
                ".................KNWPK.KNPPK........",
                ".................KOWWKKKOPOK........",
                "................KLLOOOOOOLLKK.......",
                "...............KLLOOOOOOOOOLLK......",
                "..KKKKKK......KLOOGGGOOOOOGGGKK.....",
                ".KWWWWWWKK....KLOOGEGOOOOOGEGOKK....",
                "KWWWWWWWWSK...KLOOGGGOOOWWWWWWWKK...",
                "KWWWWWWOOODK..KLLOOOWWWWWWWWWWWNNK..",
                "KWWOOOOOOODK...KLLOOOOOWWWWWWWSSKK..",
                ".KOOOOOOOOODKKKLLOOOOOOOOOOWWWK.....",
                "..KDDDDDDDDKKLLOOOOOOOOOOOWWWK......",
                "....KKKKKKKKKDOOOOOOOOOOODWWK.......",
                "............KDOODDDDDDDDWWK.........",
                "...........KDK...........KDK........",
                "..........KNK.............KNK.......",
                "..........KKK.............KKK.......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Stretch, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..KKKKKK............................",
                ".KWWWWWWKK..........................",
                "KWWWWWWWWSK.........................",
                "KWWWWWWOOODK........................",
                "KWWOOOOOOODKK.......................",
                ".KOOOOOOOOOODKK........KKK...KKK....",
                "..KOOOOOOOOOOOLKK.....KNNNK.KNNNK...",
                "...KDDDDDDDDDDOLKK....KNWPK.KNPPK...",
                ".....KKKKKKKKOOLKKK...KOWWKKKOPOK...",
                "............KDOOOLKKKKLLOOOOOOLLKK..",
                "............KDOOOOLKKLLOOOOOOOOOLLK.",
                "............KDOOOOLLKLOOOKKKOOKKKOK.",
                "............KDK.KDOODKLOOOOOOWWWWWKK",
                "............KNK..KDOODKLLOOOWWWWWNNK",
                "............KKK...KKKKKKKWWWWWWSSKK.",
                ".......................KNK..KNK.....",
                ".......................KKK..KKK.....",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Sneeze1, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                ".................KKK...KKK..........",
                "................KNNNK.KNNNK.........",
                "................KNWPK.KNPPK.........",
                "................KOWWKKKOPOK.........",
                "...............KLLOOOOOOLLKK........",
                "...KKKKKK.....KLLOOOOOOOOOLLK.......",
                "..KWWWWWWKK...KLOOOKOKOOOKOKKK......",
                ".KWWWWWWWWSK..KLOOOOKOOOOOKOOOK.....",
                ".KWWWWWWOOODK.KLOOOOOOOOWWWWWWWKK...",
                ".KWWOOOOOOODKKKLLOOOWWWWWWWWWWWNNK..",
                "..KOOOOOOOOOOOLOOOOOOOOOWWWWWSSKK...",
                "...KDDDDDDDDKKOOOOOOOOOOOOWWWK......",
                ".....KKKKKKKK.KDOOOOOOOODWWK........",
                "..............KDOODDDDDDWWK.........",
                "..............KDK.KDK..KDK.KDK......",
                "..............KNK.KNK..KNK.KNK......",
                "..............KKK.KKK..KKK.KKK......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } },
            { FoxAnim.Sneeze2, new[] {
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "..KKKKKK............................",
                ".KWWWWWWKK..........................",
                "KWWWWWWWWSK.........................",
                "KWWWWWWOOODK........................",
                "KWWOOOOOOODK.......KKK...KKK........",
                ".KOOOOOOOOODK.....KNNNK.KNNNK.......",
                "..KOOOOOOOOODK....KNWPK.KNPPK.......",
                "...KDDDDDDDDDKK...KOWWKKKOPOK.......",
                ".....KKKKKKKKLLKKKLLOOOOOOLLKK......",
                "............KLLOOOOOOOOOOOOOLLK.....",
                "............KLOOOOOOKKKOOOKKKOKK....",
                "............KDOOOOOOOOWWWWWWWWWKK...",
                "............KDOOOOOOOWWWWWWWWWWNNK..",
                "............KDOODDDDDDWWWWWWWSSKK...",
                "...........KDK....KDK....KDK........",
                "..........KNK......KNK....KNK.......",
                "..........KKK......KKK....KKK.......",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "....................................",
                "...................................."
            } }
        };

        // Cozy pixel Santa Hat (13x9, classic drooping tip + dangling fluffy white pom-pom on left; mirrored for LEFT!)
        public static readonly string[] SantaHatOverlay =
        {
            ".....KKKK....",
            "...KKRRHRKK..",
            "..KRRHHHHRRK.",
            ".KRHHRRRRRQRK",
            "KWWKRQRRRRQQK",
            "KWSK.KWWWWWWK",
            ".KK.KWWWWWWWK",
            "....KSSSSSSSK",
            ".....KKKKKKK."
        };

        // Mini props (8x8 / 12x8)
        public static readonly string[] HeartSprite =
        {
            ".RR..RR.",
            "RHRRRHRR",
            "RRRRRRRR",
            "RRRRRRRR",
            ".RRRRRR.",
            "..RRRR..",
            "...RR...",
            "........"
        };

        public static readonly string[] BerrySprite =
        {
            "...VV...",
            "..VVVV..",
            ".KRRRRK.",
            "KRHRRRRK",
            "KRRRRHRK",
            ".KRRRRK.",
            "..KRRK..",
            "...KK..."
        };

        public static readonly string[] Butterfly1 =
        {
            "K......K",
            "KBK..KBK",
            "KBYKKYBK",
            ".KBYBYK.",
            "..KKKK..",
            ".KBBKBBK",
            ".KK..KK.",
            "........"
        };

        public static readonly string[] Butterfly2 =
        {
            "........",
            "..K..K..",
            ".KBKKBK.",
            ".KBYBYK.",
            "..KKKK..",
            "..KBBK..",
            "..K..K..",
            "........"
        };

        public static readonly string[] MusicNoteSprite =
        {
            "...YYYYY",
            "...Y...Y",
            "...Y...Y",
            "...Y...Y",
            ".YYY.YYY",
            "YYYYYYYY",
            ".YY...YY",
            "........"
        };

        public static readonly string[] CodeTagSprite =
        {
            "..V..V..",
            ".V..V.V.",
            "V..V...V",
            ".V.V..V.",
            "..V..V..",
            "........",
            "........",
            "........"
        };

        public static readonly string[] ChatBubbleSprite =
        {
            ".KKKKKK.",
            "KWWWWWWK",
            "KWKWKWKK",
            "KWWWWWWK",
            ".KKKWWK.",
            "..KKWK..",
            "..KK....",
            "........"
        };

        public static readonly string[] GameSparkSprite =
        {
            "...YY...",
            "...YY...",
            ".YYYYYY.",
            "YYYYYYYY",
            ".YYYYYY.",
            "...YY...",
            "...YY...",
            "........"
        };

        public static readonly string[] DizzyStarSprite =
        {
            "...YY...",
            "..YYYY..",
            "YYYGGYYY",
            ".YYYYYY.",
            "..YYYY..",
            ".YY..YY.",
            "........",
            "........"
        };

        public static readonly string[] SweatDropSprite =
        {
            "...KK...",
            "..KBBK..",
            ".KBGGBK.",
            ".KBBBBK.",
            ".KBBBBK.",
            "..KBBK..",
            "...KK...",
            "........"
        };

        public static readonly string[] HeadphonesOverlay =
        {
            "...KKKKKK...",
            "..KMMMMMMK..",
            ".KM......MK.",
            "KBM......MBK",
            "KBM......MBK",
            "KKM......MKK",
            "............",
            "............"
        };

        public static readonly string[] SleepZSprite =
        {
            "ZZZZZ...",
            "...Z....",
            "..Z.....",
            ".Z......",
            "ZZZZZ...",
            "........",
            "........",
            "........"
        };

        public static readonly string[] ExclaimSprite =
        {
            "...YY...",
            "...YY...",
            "...YY...",
            "...YY...",
            "...YY...",
            "........",
            "...YY...",
            "...YY..."
        };

        public static readonly string[] DustSprite =
        {
            "..CCC...",
            ".CCCCC..",
            "CCCCCCC.",
            ".CCCCC..",
            "..CCC...",
            "........",
            "........",
            "........"
        };

        // Exact Santa Hat anchor (in 36x28 sprite-pixel coords, top-left of 13x9 SantaHatOverlay when facing RIGHT)
        // Positioned jauntily between the fox ears so both rounded fox ears peek out cutely!
        public static Point GetHatAnchor(FoxAnim anim, bool facingRight)
        {
            int ax, ay;
            switch (anim)
            {
                case FoxAnim.Idle1:
                case FoxAnim.IdleBlink:
                    ax = 15; ay = 0; break;
                case FoxAnim.Idle2:
                    ax = 15; ay = 1; break;
                case FoxAnim.Walk1:
                case FoxAnim.Walk3:
                    ax = 16; ay = 0; break;
                case FoxAnim.Walk2:
                case FoxAnim.Walk4:
                    ax = 16; ay = 1; break;
                case FoxAnim.Run1:
                    ax = 16; ay = 2; break;
                case FoxAnim.Run2:
                    ax = 16; ay = 1; break;
                case FoxAnim.Sit1:
                case FoxAnim.Sit2:
                case FoxAnim.Happy1:
                    ax = 12; ay = 0; break;
                case FoxAnim.Happy2:
                    ax = 12; ay = -1; break;
                case FoxAnim.Sleep1:
                    ax = 19; ay = 10; break;
                case FoxAnim.Sleep2:
                    ax = 19; ay = 11; break;
                case FoxAnim.Jump:
                    ax = 16; ay = -2; break;
                case FoxAnim.Fall:
                    ax = 15; ay = -1; break;
                case FoxAnim.Eat1:
                    ax = 19; ay = 5; break;
                case FoxAnim.Eat2:
                    ax = 19; ay = 6; break;
                case FoxAnim.Carried:
                    ax = 10; ay = -2; break;
                case FoxAnim.PeekSide:
                    ax = 0; ay = 1; break;
                case FoxAnim.PeekDown:
                    ax = 10; ay = 5; break;
                case FoxAnim.Dizzy1:
                    ax = 12; ay = 5; break;
                case FoxAnim.Dizzy2:
                    ax = 12; ay = 6; break;
                case FoxAnim.Startled:
                    ax = 15; ay = -2; break;
                case FoxAnim.Stretch:
                    ax = 19; ay = 6; break;
                case FoxAnim.Sneeze1:
                    ax = 14; ay = 1; break;
                case FoxAnim.Sneeze2:
                    ax = 16; ay = 4; break;
                default:
                    ax = 15; ay = 0; break;
            }
            if (!facingRight)
            {
                ax = FrameW - ax - 13;
            }
            return new Point(ax, ay);
        }

        public static Bitmap GetFox(FoxAnim anim, bool facingRight)
        {
            string key = anim + "_" + (facingRight ? "R" : "L");
            Bitmap bmp;
            if (Cache.TryGetValue(key, out bmp)) return bmp;

            string[] rows = RawFrames[anim];
            bmp = RenderMatrix(rows, !facingRight);
            Cache[key] = bmp;
            return bmp;
        }

        public static Bitmap GetProp(string name, string[] rows, bool flipX = false)
        {
            string key = "PROP_" + name + (flipX ? "_L" : "_R");
            Bitmap bmp;
            if (Cache.TryGetValue(key, out bmp)) return bmp;
            bmp = RenderMatrix(rows, flipX);
            Cache[key] = bmp;
            return bmp;
        }

        public static Icon CreateTrayIcon()
        {
            Bitmap src = GetFox(FoxAnim.Sit1, true);
            Bitmap hat = GetProp("santa_tray", SantaHatOverlay, false);
            Bitmap iconBmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(iconBmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                g.Clear(Color.Transparent);
                g.DrawImage(src, -2, 4, 36, 28);
                Point ha = GetHatAnchor(FoxAnim.Sit1, true);
                g.DrawImage(hat, -2 + ha.X, 4 + ha.Y, hat.Width, hat.Height);
            }
            IntPtr hIcon = iconBmp.GetHicon();
            Icon ico = (Icon)Icon.FromHandle(hIcon).Clone();
            iconBmp.Dispose();
            return ico;
        }

        private static Bitmap RenderMatrix(string[] rows, bool flipX)
        {
            int h = rows.Length;
            int w = rows[0].TrimEnd().Length;
            if (w < 8) w = 8;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            for (int y = 0; y < h; y++)
            {
                string row = rows[y];
                for (int x = 0; x < w && x < row.Length; x++)
                {
                    char c = row[x];
                    Color col;
                    if (Palette.TryGetValue(c, out col))
                    {
                        int px = flipX ? (w - 1 - x) : x;
                        bmp.SetPixel(px, y, col);
                    }
                }
            }
            return bmp;
        }
    }
}
