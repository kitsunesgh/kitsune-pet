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
        PeekDown
    }

    public static class FoxSprites
    {
        // Rich, cohesive GBA/indie-game fox palette (graceful warm rust + cream + charcoal stockings)
        private static readonly Dictionary<char, Color> Palette = new Dictionary<char, Color>
        {
            { 'O', Color.FromArgb(255, 228, 92, 32)   }, // Main vibrant fox vermilion-orange
            { 'L', Color.FromArgb(255, 248, 142, 64)  }, // Sunlit apricot highlight
            { 'D', Color.FromArgb(255, 168, 54, 18)   }, // Deep rust shadow
            { 'W', Color.FromArgb(255, 255, 247, 235) }, // Warm ivory white (muzzle/chest/tail tip)
            { 'S', Color.FromArgb(255, 218, 202, 184) }, // Soft cream shadow
            { 'K', Color.FromArgb(255, 31, 22, 26)    }, // Charcoal-plum outline / stockings / nose
            { 'N', Color.FromArgb(255, 58, 44, 48)    }, // Soft dark sock highlight
            { 'E', Color.FromArgb(255, 20, 14, 18)    }, // Eye pupil
            { 'A', Color.FromArgb(255, 246, 190, 62)  }, // Warm amber-gold iris glint
            { 'G', Color.FromArgb(255, 255, 255, 255) }, // Crisp white shine
            { 'P', Color.FromArgb(255, 244, 166, 166) }, // Soft inner ear / blush
            { 'R', Color.FromArgb(255, 232, 62, 76)   }, // Heart / berry red
            { 'H', Color.FromArgb(255, 255, 142, 152) }, // Berry highlight
            { 'V', Color.FromArgb(255, 72, 186, 94)   }, // Leaf / code green
            { 'B', Color.FromArgb(255, 86, 184, 255)  }, // Butterfly / glasses cyan
            { 'Y', Color.FromArgb(255, 252, 211, 77)  }, // Gold music / star / sparkle
            { 'Z', Color.FromArgb(255, 176, 206, 255) }, // Sleep Zzz
            { 'C', Color.FromArgb(255, 220, 216, 210) }, // Dust puff
            { 'M', Color.FromArgb(255, 92, 102, 122)  }, // Headphone band / steel
        };

        private static readonly Dictionary<string, Bitmap> Cache = new Dictionary<string, Bitmap>();

        // 32x24 sleek, graceful, agile fox silhouette (facing RIGHT; mirrored cleanly for LEFT)
        private static readonly Dictionary<FoxAnim, string[]> RawFrames = new Dictionary<FoxAnim, string[]>
        {
            { FoxAnim.Idle1, new[] {
                "................................",
                "...................K.....K......",
                "..................KK....KK......",
                "..................KPK..KOK......",
                "..................KPK..KPK......",
                ".................KLLKKKKLLK.....",
                "................KLLOOOOOOLLK....",
                "...............KLOOOOGEOOOGEK...",
                "..KKKK........KLOOOOOEAOOOEAKK..",
                ".KWWWWKK......KLOOOOOOOOOWWWWKK.",
                "KWWWWWWOK.....KLLWWWWWWWWWWWKK..",
                "KWWWOOOODK...KLLLOOOOOOOOSSK....",
                ".KOOOOOOODKKKLLOOOOOOOOOOWK.....",
                "..KOOOOOOOOLOOOOOOOOOOOOOWWK....",
                "...KDDDDDDKOOOOOOOOOOOOOOWWK....",
                ".....KKKKK.KDOOOOOOOOOODWWK.....",
                "...........KDOOODDDDDDDWWK......",
                "...........KDK.KDK...KDK.KDK....",
                "...........KNK.KNK...KNK.KNK....",
                "...........KKK.KKK...KKK.KKK....",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Idle2, new[] {
                "................................",
                "................................",
                "...................K.....K......",
                "..................KK....KK......",
                "..................KPK..KOK......",
                "..................KPK..KPK......",
                ".KKKK............KLLKKKKLLK.....",
                "KWWWWKK.........KLLOOOOOOLLK....",
                "KWWWWWOK.......KLOOOOGEOOOGEK...",
                "KWWWOOODK.....KLOOOOOEAOOOEAKK..",
                ".KOOOOOODK....KLOOOOOOOOOWWWWKK.",
                "..KOOOOOODKK.KLLWWWWWWWWWWWKK...",
                "...KDDDDDDKKKLLLOOOOOOOOSSK.....",
                ".....KKKKKKLLOOOOOOOOOOOOWK.....",
                "...........KOOOOOOOOOOOOOWWK....",
                "...........KDOOOOOOOOOODWWK.....",
                "...........KDOOODDDDDDDWWK......",
                "...........KDK.KDK...KDK.KDK....",
                "...........KNK.KNK...KNK.KNK....",
                "...........KKK.KKK...KKK.KKK....",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.IdleBlink, new[] {
                "................................",
                "...................K.....K......",
                "..................KK....KK......",
                "..................KPK..KOK......",
                "..................KPK..KPK......",
                ".................KLLKKKKLLK.....",
                "................KLLOOOOOOLLK....",
                "...............KLOOOOOOOOOOOK...",
                "..KKKK........KLOOOKKKOOKKKK....",
                ".KWWWWKK......KLOOOOOOOOOWWWWKK.",
                "KWWWWWWOK.....KLLWWWWWWWWWWWKK..",
                "KWWWOOOODK...KLLLOOOOOOOOSSK....",
                ".KOOOOOOODKKKLLOOOOOOOOOOWK.....",
                "..KOOOOOOOOLOOOOOOOOOOOOOWWK....",
                "...KDDDDDDKOOOOOOOOOOOOOOWWK....",
                ".....KKKKK.KDOOOOOOOOOODWWK.....",
                "...........KDOOODDDDDDDWWK......",
                "...........KDK.KDK...KDK.KDK....",
                "...........KNK.KNK...KNK.KNK....",
                "...........KKK.KKK...KKK.KKK....",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Walk1, new[] {
                "................................",
                "....................K.....K.....",
                "...................KK....KK.....",
                "...................KPK..KOK.....",
                "...................KPK..KPK.....",
                "..................KLLKKKKLLK....",
                ".................KLLOOOOOOLLK...",
                ".KKKK...........KLOOOOGEOOOGEK..",
                "KWWWWKK........KLOOOOOEAOOOEAKK.",
                "KWWWWWOK.......KLOOOOOOOOOWWWWKK",
                "KWWWOOODK.....KLLWWWWWWWWWWWKK..",
                ".KOOOOOODKKKKLLLOOOOOOOOSSK.....",
                "..KOOOOOOOOLOOOOOOOOOOOOOWK.....",
                "...KDDDDDDKOOOOOOOOOOOOOOWWK....",
                ".....KKKKK.KDOOOOOOOOOODWWK.....",
                "..........KDOOODDDDDDDWWK.......",
                ".........KDK...KDK.....KDK......",
                "........KNK.....KNK.....KNK.....",
                "........KKK.....KKK......KKK....",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Walk2, new[] {
                "................................",
                "................................",
                "....................K.....K.....",
                "...................KK....KK.....",
                "...................KPK..KOK.....",
                "...................KPK..KPK.....",
                "..................KLLKKKKLLK....",
                "..KKKK...........KLLOOOOOOLLK...",
                ".KWWWWKK........KLOOOOGEOOOGEK..",
                "KWWWWWWOK......KLOOOOOEAOOOEAKK.",
                "KWWWOOOODK.....KLOOOOOOOOOWWWWKK",
                ".KOOOOOOODKKKKLLWWWWWWWWWWWKK...",
                "..KOOOOOOOOLKLLLOOOOOOOOSSK.....",
                "...KDDDDDDKLOOOOOOOOOOOOOWK.....",
                ".....KKKKK.KDOOOOOOOOOODWWK.....",
                "...........KDOOODDDDDDDWWK......",
                "...........KDK..KDK...KDK.......",
                "...........KNK..KNK...KNK.......",
                "...........KKK..KKK...KKK.......",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Walk3, new[] {
                "................................",
                "....................K.....K.....",
                "...................KK....KK.....",
                "...................KPK..KOK.....",
                "...................KPK..KPK.....",
                "..................KLLKKKKLLK....",
                ".................KLLOOOOOOLLK...",
                "................KLOOOOGEOOOGEK..",
                ".KKKK..........KLOOOOOEAOOOEAKK.",
                "KWWWWKK........KLOOOOOOOOOWWWWKK",
                "KWWWWWOK......KLLWWWWWWWWWWWKK..",
                "KWWWOOODKKKKKLLLOOOOOOOOSSK.....",
                ".KOOOOOOOOLOOOOOOOOOOOOOOWK.....",
                "..KDDDDDDDKOOOOOOOOOOOOOOWWK....",
                ".....KKKKK.KDOOOOOOOOOODWWK.....",
                "...........KDOOODDDDDDDWWK......",
                "............KDK.KDK..KDK........",
                ".............KNKKNK.KNK.........",
                ".............KKKKKK.KKK.........",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Walk4, new[] {
                "................................",
                "................................",
                "....................K.....K.....",
                "...................KK....KK.....",
                "...................KPK..KOK.....",
                "...................KPK..KPK.....",
                "..................KLLKKKKLLK....",
                ".KKKK............KLLOOOOOOLLK...",
                "KWWWWKK.........KLOOOOGEOOOGEK..",
                "KWWWWWOK.......KLOOOOOEAOOOEAKK.",
                "KWWWOOODK......KLOOOOOOOOOWWWWKK",
                ".KOOOOOODKKKK.KLLWWWWWWWWWWWKK..",
                "..KOOOOOOOOLKKLLLOOOOOOOOSSK....",
                "...KDDDDDDKLOOOOOOOOOOOOOWK.....",
                ".....KKKKK.KDOOOOOOOOOODWWK.....",
                "...........KDOOODDDDDDDWWK......",
                "..........KDK....KDK..KDK.......",
                ".........KNK.....KNK...KNK......",
                ".........KKK.....KKK...KKK......",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Run1, new[] {
                "................................",
                "................................",
                "................................",
                "..................KK...KK.......",
                ".................KOOK.KOOK......",
                "..................KLLKKLLK......",
                ".................KLLOOOOOLLK....",
                "................KLOOOGEOOGEK....",
                "KKKK...........KLOOOOEAOOEAKK...",
                "KWWWKK.........KLOOOOOOOOWWWWKK.",
                "KWWWOOOKKKKKKKKLLWWWWWWWWWWWKK..",
                ".KOOOOOOOOOOOOLOOOOOOOOOOSSK....",
                "..KDDDDDDDDDDKOOOOOOOOOOOWK.....",
                ".....KKKKKKKK.KDOOOOOOODWWK.....",
                ".............KDOODDDDDWWKK......",
                "...........KKDK........KDK......",
                "..........KNK...........KNK.....",
                ".........KKK.............KKK....",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Run2, new[] {
                "................................",
                "................................",
                "..................KK...KK.......",
                ".................KOOK.KOOK......",
                "..................KLLKKLLK......",
                ".................KLLOOOOOLLK....",
                "................KLOOOGEOOGEK....",
                ".KKKK..........KLOOOOEAOOEAKK...",
                "KWWWWKK........KLOOOOOOOOWWWWKK.",
                "KWWWWWOKKKKKKKKLLWWWWWWWWWWWKK..",
                ".KOOOOOOOOOOOOLOOOOOOOOOOSSK....",
                "..KDDDDDDDDDDKOOOOOOOOOOOWK.....",
                ".....KKKKKKKK.KDOOOOOOODWWK.....",
                ".............KDOODDDDDWWK.......",
                ".............KDK.....KDK........",
                "..............KNK...KNK.........",
                "..............KKK...KKK.........",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Sit1, new[] {
                "................................",
                "................K.....K.........",
                "...............KK....KK.........",
                "...............KPK..KOK.........",
                "...............KPK..KPK.........",
                "..............KLLKKKKLLK........",
                ".............KLLOOOOOOLLK.......",
                "............KLOOOOGEOOOGEK......",
                "............KLOOOOEAOOOEAKK.....",
                "............KLOOOOOOOOWWWWKK....",
                "............KLLWWWWWWWWWWKK.....",
                "............KLLLOOOOOOOSSK......",
                "...........KLLOOOOOOOOOOWK......",
                "...KKKK...KLOOOOOOOOOOOOWWK.....",
                "..KWWWWKK.KLOOOOOOOOOOOOWWK.....",
                ".KWWWWWWOKKDOOOOOOOOOOOOWK......",
                ".KWWWOOODKKDOOOOOOODDDDWWK......",
                "..KOOOOOODKKDOOOODDDDDKNK.......",
                "...KDDDDDDKKDK..KDK...KNK.......",
                ".....KKKKKKKK...KKK...KKK.......",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Sit2, new[] {
                "................................",
                "................K.....K.........",
                "...............KK....KK.........",
                "...............KPK..KOK.........",
                "...............KPK..KPK.........",
                "..............KLLKKKKLLK........",
                ".............KLLOOOOOOLLK.......",
                "............KLOOOOGEOOOGEK......",
                "............KLOOOOEAOOOEAKK.....",
                "............KLOOOOOOOOWWWWKK....",
                "............KLLWWWWWWWWWWKK.....",
                "............KLLLOOOOOOOSSK......",
                "..KKKK.....KLLOOOOOOOOOOWK......",
                ".KWWWWKK..KLOOOOOOOOOOOOWWK.....",
                "KWWWWWWOK.KLOOOOOOOOOOOOWWK.....",
                "KWWWOOODK.KDOOOOOOOOOOOOWK......",
                ".KOOOOOODKKDOOOOOOODDDDWWK......",
                "..KDDDDDDKKKDOOOODDDDDKNK.......",
                "....KKKKKK.KDK..KDK...KNK.......",
                "...........KKK..KKK...KKK.......",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Sleep1, new[] {
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                ".........KKKKKKKKKK.............",
                ".......KKLLLLLLLLLLKK....K......",
                "......KLLOOOOOOOOOOOLK..KK......",
                ".....KLOOOOOOOOOOOOOOKKKPK......",
                "....KDOOOOKKKKKKKOOOOOOOKK......",
                "....KDOOKWWWWWWWWWKOOKOOOK......",
                "....KDDKWWWWWWWWWWSKWWKKWK......",
                "....KDDKOOOOOOOOOOOKWWWWWWKK....",
                ".....KKKKKKKKKKKKKKKKKKKKKK.....",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Sleep2, new[] {
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "........KKKKKKKKKKK.............",
                "......KKLLLLLLLLLLLOOK..KK......",
                ".....KLOOOOOOOOOOOOOOKKKPK......",
                "....KDOOOOKKKKKKKOOOOOOOKK......",
                "....KDOOKWWWWWWWWWKOOKOOOK......",
                "....KDDKWWWWWWWWWWSKWWKKWK......",
                "....KDDKOOOOOOOOOOOKWWWWWWKK....",
                ".....KKKKKKKKKKKKKKKKKKKKKK.....",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Jump, new[] {
                "....................K.....K.....",
                "...................KK....KK.....",
                "...................KPK..KOK.....",
                "...................KPK..KPK.....",
                "..................KLLKKKKLLK....",
                ".................KLLOOOOOOLLK...",
                "................KLOOOOGEOOOGEK..",
                "................KLOOOOEAOOOEAKK.",
                "...............KLOOOOOOOOOWWWWKK",
                "...............KLLWWWWWWWWWWWKK.",
                "..............KLLLOOOOOOOSSK....",
                "...KKKK......KLLOOOOOOOOOWK.....",
                "..KWWWWKK...KLOOOOOOOOOOWWK.....",
                ".KWWWWWWOK.KDOOOOOOOOOODWWK.....",
                ".KWWWOOODKKDOOODDDDDDDWWKK......",
                "..KOOOOOODKDK.......KDK.........",
                "...KDDDDDDKNK........KNK........",
                ".....KKKKKKKK.........KKK.......",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Fall, new[] {
                "................................",
                "..................K.....K.......",
                ".................KK....KK.......",
                ".................KPK..KOK.......",
                ".................KPK..KPK.......",
                ".KKKK...........KLLKKKKLLK......",
                "KWWWWKK........KLLOOOOOOLLK.....",
                "KWWWWWOK......KLOOOOGEOOOGEK....",
                "KWWWOOODK.....KLOOOOEAOOOEAKK...",
                ".KOOOOOODK....KLOOOOOOOOOWWWWKK.",
                "..KOOOOOODKK.KLLWWWWWWWWWWWKK...",
                "...KDDDDDDKKKLLLOOOOOOOOSSK.....",
                ".....KKKKKKLLOOOOOOOOOOOOWK.....",
                "..........KDOOOOOOOOOOODWWK.....",
                ".........KDOOODDDDDDDDWWK.......",
                "........KDK...........KDK.......",
                ".......KNK.............KNK......",
                ".......KKK.............KKK......",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Happy1, new[] {
                "................................",
                "................K.....K.........",
                "...............KK....KK.........",
                "...............KPK..KOK.........",
                "...............KPK..KPK.........",
                "..............KLLKKKKLLK........",
                ".............KLLOOOOOOLLK.......",
                "............KLOOOKOKOKOKK.......",
                "............KLOPOOOOOOPKKK......",
                "............KLOOOOOOOOWWWWKK....",
                "............KLLWWWWWWWWWWKK.....",
                "............KLLLOOOOOOOSSK......",
                "...........KLLOOOOOOOOOOWK......",
                "...KKKK...KLOOOOOOOOOOOOWWK.....",
                "..KWWWWKK.KLOOOOOOOOOOOOWWK.....",
                ".KWWWWWWOKKDOOOOOOOOOOOOWK......",
                ".KWWWOOODKKDOOOOOOODDDDWWK......",
                "..KOOOOOODKKDOOOODDDDDKNK.......",
                "...KDDDDDDKKDK..KDK...KNK.......",
                ".....KKKKKKKK...KKK...KKK.......",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Happy2, new[] {
                "................K.....K.........",
                "...............KK....KK.........",
                "...............KPK..KOK.........",
                "...............KPK..KPK.........",
                "..............KLLKKKKLLK........",
                ".............KLLOOOOOOLLK.......",
                "............KLOOOKOKOKOKK.......",
                "............KLOPOOOOOOPKKK......",
                "............KLOOOOOOOOWWWWKK....",
                "............KLLWWWWWWWWWWKK.....",
                "............KLLLOOOOOOOSSK......",
                "..KKKK.....KLLOOOOOOOOOOWK......",
                ".KWWWWKK..KLOOOOOOOOOOOOWWK.....",
                "KWWWWWWOK.KLOOOOOOOOOOOOWWK.....",
                "KWWWOOODK.KDOOOOOOOOOOOOWK......",
                ".KOOOOOODKKDOOOOOOODDDDWWK......",
                "..KDDDDDDKKKDOOOODDDDDKNK.......",
                "....KKKKKK.KDK..KDK...KNK.......",
                "...........KKK..KKK...KKK.......",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Eat1, new[] {
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "..KKKK..........................",
                ".KWWWWKK............K....K......",
                "KWWWWWWOK..........KK...KK......",
                "KWWWOOOODK.........KPK.KOK......",
                ".KOOOOOOODKKKKKK...KPK.KPK......",
                "..KOOOOOOOOOOOOLKKKLLKKKLLK.....",
                "...KDDDDDDDDDDOLKLLOOOOOOLLK....",
                ".....KKKKKKKKOOLKLOOOGEOOGEK....",
                "...........KDOOLKLOOOEAOOEAKK...",
                "...........KDOODKWWOOOOOOWWWKK..",
                "...........KDOODKWWWWWWWWWWKK...",
                "...........KDK.KDK..KDK.........",
                "...........KNK.KNK..KNK.........",
                "...........KKK.KKK..KKK.........",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Eat2, new[] {
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                ".KKKK...........................",
                "KWWWWKK.........................",
                "KWWWWWOK............K....K......",
                "KWWWOOODK..........KK...KK......",
                ".KOOOOOODKKKKKK....KPK.KOK......",
                "..KOOOOOOOOOOOLKKKKPK..KPK......",
                "...KDDDDDDDDDOLKKLLKKKKLLK......",
                ".....KKKKKKKKOOLKLLOOOOOLLK.....",
                "...........KDOOLKLOOKOKOKKK.....",
                "...........KDOODKWWOOOOOWWWKK...",
                "...........KDOODKWWWWWWWWWKK....",
                "...........KDK.KDK..KDK.........",
                "...........KNK.KNK..KNK.........",
                "...........KKK.KKK..KKK.........",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.Carried, new[] {
                "............K.....K.............",
                "...........KK....KK.............",
                "...........KPK..KOK.............",
                "...........KPK..KPK.............",
                "..........KLLKKKKLLK............",
                ".........KLLOOOOOOLLK...........",
                "........KLOOOOGEOOOGEK..........",
                "........KLOOOOEAOOOEAKK.........",
                "........KLOOOOOOOOWWWWKK........",
                "........KLLWWWWWWWWWWKK.........",
                ".........KLLLOOOOOOOSSK.........",
                ".........KLLOOOOOOOOOWK.........",
                ".........KDOOOOOOOOOOWK.........",
                "........KKDOOOOOOOOODWK.........",
                "......KKOOKDOOODDDDDWK..........",
                ".....KWWOOOKDK....KDK...........",
                ".....KWWWWKKNK....KNK...........",
                "......KKKK.KKK....KKK...........",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.PeekSide, new[] {
                "................................",
                "................................",
                "....K.....K.....................",
                "...KK....KK.....................",
                "...KPK..KOK.....................",
                "...KPK..KPK.....................",
                "..KLLKKKKLLK....................",
                ".KLLOOOOOOLLK...................",
                "KLOOOOGEOOOGEK..................",
                "KLOOOOEAOOOEAKK.................",
                "KLOOOOOOOOOWWWWKK...............",
                "KLLWWWWWWWWWWWKK................",
                "KLLLOOOOOOOOSSK.................",
                "KDOOOOOOOOOOOK..................",
                "KDK......KDK....................",
                "KNK......KNK....................",
                "KKK......KKK....................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................"
            } },
            { FoxAnim.PeekDown, new[] {
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                "................................",
                ".........K...........K..........",
                "........KK..........KK..........",
                "........KPK........KPK..........",
                "........KPK........KPK..........",
                ".......KLLKKKKKKKKKKLLK.........",
                "......KLLOOOOOOOOOOOOLLK........",
                ".....KLOOOOGEOOOOGEOOOOLK.......",
                ".....KLOOOOEAOOOOEAOOOOLK.......",
                ".....KWWOOOOOOOKOOOOOOWWK.......",
                "......KWWWWWWWWKWWWWWWWK........",
                "......KKK..KKKKKKKK..KKK........",
                "......KNK............KNK........",
                "......KKK............KKK........",
                "................................",
                "................................",
                "................................"
            } }
        };

        // Mini props (8x8 / 10x8)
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

        public static Bitmap GetProp(string name, string[] rows)
        {
            string key = "PROP_" + name;
            Bitmap bmp;
            if (Cache.TryGetValue(key, out bmp)) return bmp;
            bmp = RenderMatrix(rows, false);
            Cache[key] = bmp;
            return bmp;
        }

        public static Icon CreateTrayIcon()
        {
            Bitmap src = GetFox(FoxAnim.Sit1, true);
            Bitmap iconBmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(iconBmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                g.Clear(Color.Transparent);
                g.DrawImage(src, 0, 4, 32, 24);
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
