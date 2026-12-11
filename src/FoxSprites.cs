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
        Peek
    }

    public static class FoxSprites
    {
        private static readonly Dictionary<char, Color> Palette = new Dictionary<char, Color>
        {
            { 'O', Color.FromArgb(255, 229, 107, 36)  }, // Main fox orange
            { 'L', Color.FromArgb(255, 246, 148, 66)  }, // Highlight orange
            { 'D', Color.FromArgb(255, 179, 68, 22)   }, // Shadow burnt orange
            { 'W', Color.FromArgb(255, 255, 245, 228) }, // Cream white fur
            { 'S', Color.FromArgb(255, 226, 208, 182) }, // Cream shadow
            { 'K', Color.FromArgb(255, 38, 24, 18)    }, // Espresso dark outline / paws / nose
            { 'E', Color.FromArgb(255, 20, 12, 9)     }, // Eye dark
            { 'G', Color.FromArgb(255, 255, 255, 255) }, // Eye highlight
            { 'P', Color.FromArgb(255, 242, 152, 152) }, // Ear pink / blush
            { 'R', Color.FromArgb(255, 232, 58, 74)   }, // Heart / berry red
            { 'H', Color.FromArgb(255, 255, 130, 145) }, // Berry highlight
            { 'V', Color.FromArgb(255, 66, 178, 84)   }, // Leaf green
            { 'B', Color.FromArgb(255, 92, 188, 255)  }, // Butterfly sky blue
            { 'Y', Color.FromArgb(255, 252, 211, 77)  }, // Gold / music / butterfly accent
            { 'Z', Color.FromArgb(255, 172, 204, 255) }, // Sleep Zzz blue
            { 'C', Color.FromArgb(255, 224, 220, 212) }, // Dust puff
        };

        private static readonly Dictionary<string, Bitmap> Cache = new Dictionary<string, Bitmap>();

        // Facing RIGHT by default; left-facing is auto-mirrored with crisp pixels.
        private static readonly Dictionary<FoxAnim, string[]> RawFrames = new Dictionary<FoxAnim, string[]>
        {
            { FoxAnim.Idle1, new[] { 
                "........................",
                "........................",
                "..............K....K....",
                ".............KK...KK....",
                ".............KO..KOK....",
                ".............KPK.KPK....",
                "............KLLLLLLK....",
                "...........KLOOOOOOLK...",
                "..KKK.....KLOOEGOGEGK...",
                ".KWWWK....KLOOEEOOEEKK..",
                "KWWWWOK...KWWOOOOOOWWK..",
                "KWWOOOK..KWWWWWWWWWWKK..",
                ".KOOOODKKKLLOOOOOOOSK...",
                "..KOOOOOOKLOOOOOOOOK....",
                "...KDDDDDKLOOOOOOOWK....",
                "....KKKKKLOOOOOOOOWK....",
                "........KDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                "........KDOK...KDOK.....",
                "........KDOK...KDOK.....",
                "........KKK....KKK......",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Idle2, new[] { 
                "........................",
                "........................",
                "........................",
                "..............K....K....",
                ".............KK...KK....",
                ".............KO..KOK....",
                ".............KPK.KPK....",
                ".KKK........KLLLLLLK....",
                "KWWWK......KLOOOOOOLK...",
                "KWWWOK....KLOOEGOGEGK...",
                "KWWOOOK...KLOOEEOOEEKK..",
                ".KOOOODK..KWWOOOOOOWWK..",
                "..KOOOOOKKWWWWWWWWWWKK..",
                "...KDDDDKKLLOOOOOOOSK...",
                "....KKKKKKLOOOOOOOOK....",
                "........KLOOOOOOOOWK....",
                "........KDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                "........KDOK...KDOK.....",
                "........KDOK...KDOK.....",
                "........KKK....KKK......",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.IdleBlink, new[] { 
                "........................",
                "........................",
                "..............K....K....",
                ".............KK...KK....",
                ".............KO..KOK....",
                ".............KPK.KPK....",
                "............KLLLLLLK....",
                "...........KLOOOOOOLK...",
                "..KKK.....KLOOOOOOOOK...",
                ".KWWWK....KLOOKKOOKKKK..",
                "KWWWWOK...KWWOOOOOOWWK..",
                "KWWOOOK..KWWWWWWWWWWKK..",
                ".KOOOODKKKLLOOOOOOOSK...",
                "..KOOOOOOKLOOOOOOOOK....",
                "...KDDDDDKLOOOOOOOWK....",
                "....KKKKKLOOOOOOOOWK....",
                "........KDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                "........KDOK...KDOK.....",
                "........KDOK...KDOK.....",
                "........KKK....KKK......",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Walk1, new[] { 
                "........................",
                "........................",
                "...............K....K...",
                "..............KK...KK...",
                "..............KO..KOK...",
                "..............KPK.KPK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                ".KKK.......KLOOEGOGEGK..",
                "KWWWK......KLOOEEOOEEKK.",
                "KWWWOK.....KWWOOOOOOWWK.",
                "KWWOOOK...KWWWWWWWWWWKK.",
                ".KOOOODKKKLLOOOOOOOSK...",
                "..KOOOOOOKLOOOOOOOOK....",
                "...KDDDDDKLOOOOOOOWK....",
                "....KKKKKDOOOOOOODWK....",
                ".......KDOODDDDDWWK.....",
                "......KDOK......KDOK....",
                ".....KDOK........KDOK...",
                ".....KKK..........KKK...",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Walk2, new[] { 
                "........................",
                "...............K....K...",
                "..............KK...KK...",
                "..............KO..KOK...",
                "..............KPK.KPK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                "..KKK......KLOOEGOGEGK..",
                ".KWWWK.....KLOOEEOOEEKK.",
                "KWWWWOK....KWWOOOOOOWWK.",
                "KWWOOOK...KWWWWWWWWWWKK.",
                ".KOOOODKKKLLOOOOOOOSK...",
                "..KOOOOOOKLOOOOOOOOK....",
                "...KDDDDDKLOOOOOOOWK....",
                "....KKKKKDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                "........KDOK..KDOK......",
                "........KDOK..KDOK......",
                "........KKK...KKK.......",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Walk3, new[] { 
                "........................",
                "........................",
                "...............K....K...",
                "..............KK...KK...",
                "..............KO..KOK...",
                "..............KPK.KPK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                "...........KLOOEGOGEGK..",
                ".KKK.......KLOOEEOOEEKK.",
                "KWWWK......KWWOOOOOOWWK.",
                "KWWWOK....KWWWWWWWWWWKK.",
                "KWWOOOKKKKLLOOOOOOOSK...",
                ".KOOOOOOOKLOOOOOOOOK....",
                "..KDDDDDDKLOOOOOOOWK....",
                "....KKKKKDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                ".........KDOKKDOK.......",
                ".........KDOKKDOK.......",
                "..........KKKKKK........",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Walk4, new[] { 
                "........................",
                "...............K....K...",
                "..............KK...KK...",
                "..............KO..KOK...",
                "..............KPK.KPK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                ".KKK.......KLOOEGOGEGK..",
                "KWWWK......KLOOEEOOEEKK.",
                "KWWWOK.....KWWOOOOOOWWK.",
                "KWWOOOK...KWWWWWWWWWWKK.",
                ".KOOOODKKKLLOOOOOOOSK...",
                "..KOOOOOOKLOOOOOOOOK....",
                "...KDDDDDKLOOOOOOOWK....",
                "....KKKKKDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                ".......KDOK....KDOK.....",
                "......KDOK.....KDOK.....",
                "......KKK......KKK......",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Run1, new[] { 
                "........................",
                "........................",
                "........................",
                ".............KK...KK....",
                "............KOO..KOOK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                "...........KLOOEGOGEGK..",
                "KKK........KLOOEEOOEEKK.",
                "KWWKK......KWWOOOOOOWWK.",
                "KWWOOOKKKKWWWWWWWWWWKK..",
                ".KOOOOOOOKLLOOOOOOOSK...",
                "..KDDDDDDKLOOOOOOOOK....",
                "....KKKKKDOOOOOOODWK....",
                "......KKDOODDDDDWWKK....",
                ".....KDOK........KDOK...",
                "....KKK...........KKK...",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Run2, new[] { 
                "........................",
                "........................",
                ".............KK...KK....",
                "............KOO..KOOK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                "...........KLOOEGOGEGK..",
                "...........KLOOEEOOEEKK.",
                ".KKK.......KWWOOOOOOWWK.",
                "KWWWK.....KWWWWWWWWWWKK.",
                "KWWOOOKKKKLLOOOOOOOSK...",
                ".KOOOOOOOKLOOOOOOOOK....",
                "..KDDDDDDKLOOOOOOOWK....",
                "....KKKKKDOOOOOOODWK....",
                "........KDOODDDDDWWK....",
                "........KDOK...KDOK.....",
                ".........KKK...KKK......",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Sit1, new[] { 
                "........................",
                "........................",
                "...........K....K.......",
                "..........KK...KK.......",
                "..........KO..KOK.......",
                "..........KPK.KPK.......",
                ".........KLLLLLLK.......",
                "........KLOOOOOOLK......",
                "........KLOEGOGEGK......",
                "........KLOEEOOEEKK.....",
                "........KWWOOOOOOWWK....",
                "........KWWWWWWWWWWK....",
                "........KLLOOOOOOOSK....",
                ".......KLOOOOOOOWWK.....",
                "..KKK..KLOOOOOOOWWK.....",
                ".KWWWK.KDOOOOOOOWWK.....",
                "KWWWOK.KDOOOOOOOWWK.....",
                "KWWOOOKKDOOOOOOOWWK.....",
                ".KOOOOOKDOOODDDDWWK.....",
                "..KDDDDKDOKK...KWWK.....",
                "...KKKKKKKKK...KKKK.....",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Sit2, new[] { 
                "........................",
                "........................",
                "...........K....K.......",
                "..........KK...KK.......",
                "..........KO..KOK.......",
                "..........KPK.KPK.......",
                ".........KLLLLLLK.......",
                "........KLOOOOOOLK......",
                "........KLOEGOGEGK......",
                "........KLOEEOOEEKK.....",
                "........KWWOOOOOOWWK....",
                "........KWWWWWWWWWWK....",
                "........KLLOOOOOOOSK....",
                ".KKK...KLOOOOOOOWWK.....",
                "KWWWK..KLOOOOOOOWWK.....",
                "KWWWOK.KDOOOOOOOWWK.....",
                "KWWOOOKKDOOOOOOOWWK.....",
                ".KOOOOOKDOOOOOOOWWK.....",
                "..KDDDDKDOOODDDDWWK.....",
                "...KKKKKDOKK...KWWK.....",
                ".......KKKKK...KKKK.....",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Sleep1, new[] { 
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                ".......KKKKKKK..........",
                ".....KKLLLLLLOKK........",
                "....KLOOOOOOOOOKK..K....",
                "...KLOOOOOOOOOOOKKKK....",
                "..KDOOOOKKKKOOOOOOKK....",
                "..KDOOKWWWWWKOOOKKPK....",
                "..KDOKWWWWWWWKOOOOOK....",
                "..KDDKWWWWWWSKWWKKWK....",
                "...KKKOOOOOOOKWWWWWKK...",
                "....KKKKKKKKKKKKKKKK....",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Sleep2, new[] { 
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "......KKKKKKKK..........",
                "....KKLLLLLLLOOKK..K....",
                "...KLOOOOOOOOOOOKKKK....",
                "..KDOOOOKKKKOOOOOOKK....",
                "..KDOOKWWWWWKOOOKKPK....",
                "..KDOKWWWWWWWKOOOOOK....",
                "..KDDKWWWWWWSKWWKKWK....",
                "...KKKOOOOOOOKWWWWWKK...",
                "....KKKKKKKKKKKKKKKK....",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Jump, new[] { 
                "...............K....K...",
                "..............KK...KK...",
                "..............KO..KOK...",
                "..............KPK.KPK...",
                ".............KLLLLLLK...",
                "............KLOOOOOOLK..",
                "...........KLOOEGOGEGK..",
                "...........KLOOEEOOEEKK.",
                "...........KWWOOOOOOWWK.",
                "..........KWWWWWWWWWWKK.",
                ".........KLLOOOOOOOSK...",
                "..KKK...KLOOOOOOOOK.....",
                ".KWWWK.KLOOOOOOOWWK.....",
                "KWWWOKKDOOOOOOODWWK.....",
                "KWWOOOKDOODDDDDWKK......",
                ".KOOOOOKDOK....KDOK.....",
                "..KDDDDKKK......KKK.....",
                "...KKKK.................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Fall, new[] { 
                "........................",
                ".............K....K.....",
                "............KK...KK.....",
                "............KO..KOK.....",
                "............KPK.KPK.....",
                "...........KLLLLLLK.....",
                ".KKK......KLOOOOOOLK....",
                "KWWWK....KLOOEGOGEGK....",
                "KWWWOK...KLOOEEOOEEKK...",
                "KWWOOOK..KWWOOOOOOWWK...",
                ".KOOOODKKWWWWWWWWWWKK...",
                "..KOOOOOKLLOOOOOOOSK....",
                "...KDDDDKLOOOOOOOOK.....",
                "....KKKKKLOOOOOOOWK.....",
                "........KDOOOOOOODWK....",
                ".......KDOODDDDDWWK.....",
                "......KDOK.....KDOK.....",
                ".....KDOK.......KDOK....",
                ".....KKK.........KKK....",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Happy1, new[] { 
                "........................",
                "...........K....K.......",
                "..........KK...KK.......",
                "..........KO..KOK.......",
                "..........KPK.KPK.......",
                ".........KLLLLLLK.......",
                "........KLOOOOOOLK......",
                "........KLOKOKOKOK......",
                "........KLPOOOOOPKK.....",
                "........KWWOOOOOOWWK....",
                "........KWWWWWWWWWWK....",
                "........KLLOOOOOOOSK....",
                "..KKK..KLOOOOOOOWWK.....",
                ".KWWWK.KLOOOOOOOWWK.....",
                "KWWWOK.KDOOOOOOOWWK.....",
                "KWWOOOKKDOOOOOOOWWK.....",
                ".KOOOOOKDOOOOOOOWWK.....",
                "..KDDDDKDOOODDDDWWK.....",
                "...KKKKKDOKK...KWWK.....",
                ".......KKKKK...KKKK.....",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Happy2, new[] { 
                "...........K....K.......",
                "..........KK...KK.......",
                "..........KO..KOK.......",
                "..........KPK.KPK.......",
                ".........KLLLLLLK.......",
                "........KLOOOOOOLK......",
                "........KLOKOKOKOK......",
                "........KLPOOOOOPKK.....",
                "........KWWOOOOOOWWK....",
                "........KWWWWWWWWWWK....",
                "........KLLOOOOOOOSK....",
                ".KKK...KLOOOOOOOWWK.....",
                "KWWWK..KLOOOOOOOWWK.....",
                "KWWWOK.KDOOOOOOOWWK.....",
                "KWWOOOKKDOOOOOOOWWK.....",
                ".KOOOOOKDOOOOOOOWWK.....",
                "..KDDDDKDOOODDDDWWK.....",
                "...KKKKKDOKK...KWWK.....",
                ".......KKKKK...KKKK.....",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Eat1, new[] { 
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "..KKK...................",
                ".KWWWK........K...K.....",
                "KWWWWOK......KK..KK.....",
                "KWWOOOK......KO.KOK.....",
                ".KOOOODKKKK..KPKKPK.....",
                "..KOOOOOOOLKKLLLLLLK....",
                "...KDDDDDDOLKLOOOOOLK...",
                "....KKKKKLOOLKOEGOGEK...",
                "........KDOOLKOEEOOEKK..",
                "........KDOODKWWOOOWWK..",
                "........KDOODKWWWWWWKK..",
                "........KDOK..KDOK......",
                "........KDOK..KDOK......",
                "........KKK...KKK.......",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Eat2, new[] { 
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                ".KKK....................",
                "KWWWK................... ",
                "KWWWOK........K...K.....",
                "KWWOOOK......KK..KK.....",
                ".KOOOODKKKK..KO.KOK.....",
                "..KOOOOOOOLKKKPKKPK.....",
                "...KDDDDDDOLKLLLLLLK....",
                "....KKKKKLOOLKLOOOOLK...",
                "........KDOOLKOKOKOKK...",
                "........KDOODKWWOOWWK...",
                "........KDOODKWWWWWKK...",
                "........KDOK..KDOK......",
                "........KDOK..KDOK......",
                "........KKK...KKK.......",
                "........................",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Carried, new[] { 
                ".........K....K.........",
                "........KK...KK.........",
                "........KO..KOK.........",
                "........KPK.KPK.........",
                ".......KLLLLLLK.........",
                "......KLOOOOOOLK........",
                "......KLOEGOGEGK........",
                "......KLOEEOOEEKK.......",
                "......KWWOOOOOOWWK......",
                "......KWWWWWWWWWWK......",
                ".......KLLOOOOOSK.......",
                ".......KLOOOOOOOK.......",
                "......KDOOOOOOOOWK......",
                "......KDOOOOOOODWK......",
                "......KDOK....KDOK......",
                "......KDOK....KDOK......",
                ".......KKK....KKK.......",
                "........KOOOOOK.........",
                "........KWWOOOK.........",
                ".........KWWWK..........",
                "..........KKK...........",
                "........................",
                "........................",
                "........................" } },
            { FoxAnim.Peek, new[] { 
                "........................",
                "........................",
                "........................",
                "...K....K...............",
                "..KK...KK...............",
                "..KO..KOK...............",
                "..KPK.KPK...............",
                ".KLLLLLLK...............",
                "KLOOOOOOLK..............",
                "KLOOEGOGEGK.............",
                "KLOOEEOOEEKK............",
                "KWWOOOOOOWWK............",
                "KWWWWWWWWWWK............",
                "KLLOOOOOOOSK............",
                "KDOOOOOOOOK.............",
                "KDOOK..KDOK.............",
                ".KKK....KKK.............",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................" } }
        };

        // Mini prop sprites (8x8 / 9x9)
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
            Bitmap src = GetFox(FoxAnim.Idle1, true);
            Bitmap iconBmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(iconBmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                g.Clear(Color.Transparent);
                g.DrawImage(src, 0, 0, 32, 32);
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

