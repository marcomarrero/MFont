using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MarcoFont
{
    public static class Reggie
    {
        static private RegistryKey rk;
        static private RegistryKey RegistryKeyOpenNow(string subKey)
        {
            rk = null;
            try  //for some idiotic reason it can be null even if key exists...
            {
                rk = Registry.CurrentUser.OpenSubKey(subKey, true);
                if (rk == null) rk = Registry.CurrentUser.CreateSubKey(subKey, RegistryKeyPermissionCheck.Default);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Registry create error: ", ex.ToString());
            }
            return rk;
        }
        static public string RegistryReadSoftwareKey(string key, string defaultvalue)
        {
            rk = RegistryKeyOpenNow(@"Software\" + Application.ProductName);
            string stmp = rk.GetValue(key, defaultvalue).ToString();
            rk.Close();
            return stmp;
        }
        static public bool RegistryWrite(string key, string value)
        {
            rk = RegistryKeyOpenNow(@"Software\" + Application.ProductName);
            try
            {
                rk.SetValue(key, value); return true;
            }
            catch
            {
                return false;
            }
        }//
    }


    [Serializable]
    public static class MI
    {
        public static class Palette
        {
            public static int Blocks = 0;           //Total
            public static int LastBlock = 0;        //counter
            public static List<PictureBox> BlockList = new List<PictureBox>();

            public static int SelectedBlockFG = 0;  //drawing
            public static int SelectedBlockBK = 0;  //erase

            public static PictureBox PBox = null;
            public static PictureBox PBox2 = null;

            public static Colors ColorForeground = Colors.CS_WHITE;
            public static Colors ColorBackground = Colors.CS_BLACK;
        }
        public static class Config
        {
            public static int ZoomBlockSize = 16;
            public static int GUISizeX = 20;
            public static int GUISizeY = 12;
        }

        [Serializable]
        public enum Colors
        {
            CS_BLACK = 0000,
            CS_BLUE = 0001,
            CS_RED = 0002,
            CS_TAN = 0003,
            CS_DARKGREEN = 0004,
            CS_GREEN = 0005,
            CS_YELLOW = 0006,
            CS_WHITE = 0007,
            //seq colors
            C_GREY = 0008,
            C_CYAN = 0009,
            C_ORANGE = 0010,
            C_BROWN = 0011,
            C_PINK = 0012,
            C_LIGHTBLUE = 0013,
            C_YELLOWGREEN = 0014,
            C_PURPLE = 0015,
            //BK COLORS
            CS_GREY = 0x1000,
            CS_CYAN = 0x1001,
            CS_ORANGE = 0x1002,
            CS_BROWN = 0x1003,
            CS_PINK = 0x1004,
            CS_LIGHTBLUE = 0x1005,
            CS_YELLOWGREEN = 0x1006,
            CS_PURPLE = 0x1007,
            CS_CARD_DATA_MASK = 0x07F8,     //' Mask to get the background card's data.
            CS_ADVANCE = 0x2000,		    //' Advance the colour stack by one position.            
        }

        //Intellivision palette to RGB
        public static Dictionary<UInt32, Colors> Pal2Color = new Dictionary<UInt32, Colors> {
            { 0xFF000000,  Colors.CS_BLACK },   { 0xFF3f48cc,  Colors.CS_BLUE },    { 0xFFff3d10,  Colors.CS_RED },     { 0xFFc9cfab,  Colors.CS_TAN },
            { 0xFF386b3f,  Colors.CS_DARKGREEN},{ 0xFF00a756,  Colors.CS_GREEN },   { 0xFFfaea50,  Colors.CS_YELLOW },  { 0xFFfffcff,  Colors.CS_WHITE },
            { 0xFFbdacc8,  Colors.CS_GREY },    { 0xFF24b8ff,  Colors.CS_CYAN },    { 0xFFffb41f,  Colors.CS_ORANGE },  { 0xFF546e00,  Colors.CS_BROWN },
            { 0xFFff4e57, Colors.CS_PINK },     { 0xFFa496ff,  Colors.CS_LIGHTBLUE},{0xFF75cc80, Colors.CS_YELLOWGREEN},{ 0xFFb51a58,  Colors.CS_PURPLE}
        };

        public static Dictionary<Colors, UInt32> Color2Pal = new Dictionary<Colors, UInt32> {
            { Colors.CS_BLACK, 0xFF000000 },    { Colors.CS_BLUE, 0xFF3f48cc },     { Colors.CS_RED, 0xFFff3d10 },      { Colors.CS_TAN, 0xFFc9cfab }
            ,{ Colors.CS_DARKGREEN, 0xFF386b3f },{ Colors.CS_GREEN, 0xFF00a756 },    { Colors.CS_YELLOW, 0xFFfaea50 },   { Colors.CS_WHITE, 0xFFfffcff }
            //C_ sequential
            ,{ Colors.C_GREY, 0xFFbdacc8 }, {Colors.C_CYAN, 0xFF24b8ff },    {Colors.C_ORANGE, 0xFFffb41f },   { Colors.C_BROWN, 0xFF546e00 }
            ,{ Colors.C_PINK, 0xFFff4e57 }, {Colors.C_LIGHTBLUE, 0xFFa496ff }, {Colors.C_YELLOWGREEN, 0xFF75cc80},{ Colors.C_PURPLE, 0xFFb51a58 }
            //FG_
            ,{ Colors.CS_GREY, 0xFFbdacc8 }, {Colors.CS_CYAN, 0xFF24b8ff },     {Colors.CS_ORANGE, 0xFFffb41f },   { Colors.CS_BROWN, 0xFF546e00 }
            ,{ Colors.CS_PINK, 0xFFff4e57 }, {Colors.CS_LIGHTBLUE, 0xFFa496ff },{Colors.CS_YELLOWGREEN, 0xFF75cc80},{ Colors.CS_PURPLE, 0xFFb51a58 }
        };

        public static Dictionary<uint, Colors> Int2Color = new Dictionary<uint, Colors>
        {
            { 0, Colors.CS_BLACK },     {1, Colors.CS_BLUE },   { 2, Colors.CS_RED },       { 3, Colors.CS_TAN },
            { 4, Colors.CS_DARKGREEN},  {5, Colors.CS_GREEN },  { 6, Colors.CS_YELLOW},     { 7, Colors.CS_WHITE },
            { 8, Colors.CS_GREY },      {9, Colors.CS_CYAN },   {10, Colors.CS_ORANGE },    {11, Colors.CS_BROWN },
            { 12,Colors.CS_PINK },      {13,Colors.CS_LIGHTBLUE},{14,Colors.CS_YELLOWGREEN},{15, Colors.CS_PURPLE }
        };
        //Intellivision palette to sequential int color (unlike Intellivision colors from 8 to 15 whose values ARENT 8 to 15)
        public static Dictionary<UInt32, uint> Pal2int = new Dictionary<UInt32, uint> {
                { 0xFF000000, 0 },  {0x00000000, 0 }, { 0xFF3f48cc, 1 },  { 0xFFff3d10, 2 },  { 0xFFc9cfab, 3 },
                { 0xFF386b3f, 4 },  { 0xFF00a756, 5 },  { 0xFFfaea50, 6 },  { 0xFFfffcff, 7 }, { 0xFFffffff, 7 },{ 0x00Fffffff, 7 },
                { 0xFFbdacc8, 8 },  { 0xFF24b8ff, 9 },  { 0xFFffb41f, 10},  { 0xFF546e00, 11},
                { 0xFFff4e57, 12},  { 0xFFa496ff, 13},  { 0xFF75cc80, 14},  { 0xFFb51a58, 15}
        };
        public static Dictionary<int, UInt32> int2Pal = new Dictionary<int, UInt32> {
                { 0,0xFF000000}, { 1,0xFF3f48cc}, { 2,0xFFff3d10}, { 3,0xFFc9cfab},
                { 4,0xFF386b3f}, { 5,0xFF00a756}, { 6,0xFFfaea50}, { 7,0xFFfffcff},
                { 8,0xFFbdacc8}, { 9,0xFF24b8ff}, {10, 0xFFffb41f},{11,0xFF546e00},                 // sequential colors 8 to 15
                {12,0xFFff4e57}, {13,0xFFa496ff}, {14,0xFF75cc80}, {15,0xFFb51a58},
                {0x1000,0xFFbdacc8}, {0x1001,0xFF24b8ff}, {0x1002,0xFFffb41f}, {0x1003,0xFF546e00}, //FG_ Inty colors 8 to 15
                {0x1004,0xFFff4e57}, {0x1005,0xFFa496ff}, {0x1006,0xFF75cc80}, {0x1007,0xFFb51a58},

        };
    }

    public static class BMP
    {               
        //[DllImport("gdi32")]
        //public static extern uint GetPixel(IntPtr hDC, int XPos, int YPos);

        public static PictureBox Recolor(int grid_value, MI.Colors fg, MI.Colors bk)
        {
            PictureBox pb = MI.Palette.BlockList[grid_value];

            // Inty color number --> ARGB color
            Color fg_color, bk_color;
            fg_color = Color.FromArgb((int)MI.Color2Pal[fg]);
            bk_color = Color.FromArgb((int)MI.Color2Pal[bk]);
            Color pencolor;

            //clone image, anyway it's gonna be erased
            Bitmap bmp_source = new Bitmap(pb.Image);
            Bitmap bmp_dest = new Bitmap(pb.Image);
            for (int y = 0; y < pb.Image.Height; y++)
            {
                for (int x = 0; x < pb.Image.Width; x++)
                {
                    Color c = bmp_source.GetPixel(x, y);
                    if ((c.R + c.G + c.B) == 0) pencolor = bk_color; else pencolor = fg_color;
                    bmp_dest.SetPixel(x, y, pencolor);
                    //g.DrawRectangle(pencolor, new Rectangle(x, y, 1, 1));
                }
            }
            PictureBox pb_new = new PictureBox();
            pb_new.Image = bmp_dest;
            pb_new.Size = pb.Size;
            pb_new.Tag = pb.Tag;
            return pb_new;
        }

        //Extension class copy bitmap
        public static void CopyRegionIntoImage(this Bitmap srcBitmap, Rectangle srcRegion, ref Bitmap destBitmap, Rectangle destRegion)
        {
            using (Graphics grD = Graphics.FromImage(destBitmap))
            {
                grD.DrawImage(srcBitmap, destRegion, srcRegion, GraphicsUnit.Pixel);
            }
        }

        public class MScaler
        {
            public enum Dimensions { Width, Height }
            public enum AnchorPosition { Top, Center, Bottom, Left, Right }

            //grPhoto.InterpolationMode = InterpolationMode.HighQualityBicubic;
            //Joel Neubeck
            public static Image ScaleByPercent(Image imgPhoto, int Percent, InterpolationMode pInterpolationMode)
            {
                if (imgPhoto == null) return null;

                float nPercent = ((float)Percent / 100);

                int sourceWidth = imgPhoto.Width;
                int sourceHeight = imgPhoto.Height;
                int sourceX = 0, sourceY = 0, destX = 0, destY = 0;
                int destWidth = (int)(sourceWidth * nPercent);
                int destHeight = (int)(sourceHeight * nPercent);

                Bitmap bmPhoto = new Bitmap(destWidth, destHeight, PixelFormat.Format24bppRgb);
                bmPhoto.SetResolution(imgPhoto.HorizontalResolution, imgPhoto.VerticalResolution);

                Graphics grPhoto = Graphics.FromImage(bmPhoto);
                grPhoto.InterpolationMode = pInterpolationMode;

                grPhoto.DrawImage(imgPhoto,
                    new Rectangle(destX, destY, destWidth, destHeight),
                    new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
                    GraphicsUnit.Pixel);

                grPhoto.Dispose();
                return bmPhoto;
            }

            public static Image ScaleByFixedSize(Image imgPhoto, int Width, int Height, InterpolationMode pInterpolationMode)
            {
                int sourceWidth = imgPhoto.Width, sourceHeight = imgPhoto.Height;
                int sourceX = 0, sourceY = 0, destX = 0, destY = 0;

                float nPercent = 0, nPercentW = 0, nPercentH = 0;

                nPercentW = ((float)Width / (float)sourceWidth);
                nPercentH = ((float)Height / (float)sourceHeight);
                if (nPercentH < nPercentW)
                {
                    nPercent = nPercentH;
                    destX = System.Convert.ToInt16((Width - (sourceWidth * nPercent)) / 2);
                }
                else
                {
                    nPercent = nPercentW;
                    destY = System.Convert.ToInt16((Height - (sourceHeight * nPercent)) / 2);
                }

                int destWidth = (int)(sourceWidth * nPercent);
                int destHeight = (int)(sourceHeight * nPercent);

                Bitmap bmPhoto = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);
                bmPhoto.SetResolution(imgPhoto.HorizontalResolution, imgPhoto.VerticalResolution);

                Graphics grPhoto = Graphics.FromImage(bmPhoto);
                grPhoto.Clear(Color.Red);
                grPhoto.InterpolationMode = pInterpolationMode;

                grPhoto.DrawImage(imgPhoto,
                    new Rectangle(destX, destY, destWidth, destHeight),
                    new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
                    GraphicsUnit.Pixel);

                grPhoto.Dispose();
                return bmPhoto;
            }

            static Image Crop(Image imgPhoto, int Width, int Height, AnchorPosition Anchor, InterpolationMode pInterpolationMode)
            {
                int sourceWidth = imgPhoto.Width, sourceHeight = imgPhoto.Height;
                int sourceX = 0, sourceY = 0, destX = 0, destY = 0;
                float nPercent = 0, nPercentW = 0, nPercentH = 0;

                nPercentW = ((float)Width / (float)sourceWidth);
                nPercentH = ((float)Height / (float)sourceHeight);

                if (nPercentH < nPercentW)
                {
                    nPercent = nPercentW;
                    switch (Anchor)
                    {
                        case AnchorPosition.Top:
                            destY = 0;
                            break;
                        case AnchorPosition.Bottom:
                            destY = (int)
                                (Height - (sourceHeight * nPercent));
                            break;
                        default:
                            destY = (int)
                                ((Height - (sourceHeight * nPercent)) / 2);
                            break;
                    }
                }
                else
                {
                    nPercent = nPercentH;
                    switch (Anchor)
                    {
                        case AnchorPosition.Left:
                            destX = 0;
                            break;
                        case AnchorPosition.Right:
                            destX = (int)
                              (Width - (sourceWidth * nPercent));
                            break;
                        default:
                            destX = (int)
                              ((Width - (sourceWidth * nPercent)) / 2);
                            break;
                    }
                }

                int destWidth = (int)(sourceWidth * nPercent);
                int destHeight = (int)(sourceHeight * nPercent);

                Bitmap bmPhoto = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);
                bmPhoto.SetResolution(imgPhoto.HorizontalResolution, imgPhoto.VerticalResolution);

                Graphics grPhoto = Graphics.FromImage(bmPhoto);
                grPhoto.InterpolationMode = pInterpolationMode;

                grPhoto.DrawImage(imgPhoto,
                    new Rectangle(destX, destY, destWidth, destHeight),
                    new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
                    GraphicsUnit.Pixel);

                grPhoto.Dispose();
                return bmPhoto;
            }

        }
    }

    public static class BitTool 
    {
        static public UInt32 BitReverse32(UInt32 x)
        {
            x = (((x & 0xaaaaaaaa) >> 1) | ((x & 0x55555555) << 1));
            x = (((x & 0xcccccccc) >> 2) | ((x & 0x33333333) << 2));
            x = (((x & 0xf0f0f0f0) >> 4) | ((x & 0x0f0f0f0f) << 4));
            x = (((x & 0xff00ff00) >> 8) | ((x & 0x00ff00ff) << 8));
            return ((x >> 16) | (x << 16));
        }

        // Functions to rotate n by 16 bits
        static public UInt16 Right_shift(byte n, byte shift_amount)
        {            
            ///In n>>d, first d bits are 0. To put last 3 bits of at first, 
            // do bitwise or of n>>d with n <<(INT_BITS - d) 
            return (UInt16)((n >> shift_amount) | (n << (16 - shift_amount)));
        }
        static public UInt16 Left_shift(byte n, byte shift_amount)
        {
            return (UInt16)((n << shift_amount) | (n >> (16 - shift_amount)));
        }
        // Functions to rotate n by 32 bits
        static public UInt32 Right_shift(UInt16 n, UInt16 shift_amount)
        {            
            return (UInt32)((n >> shift_amount) | (n << (32 - shift_amount)));
        }        
        static public UInt32 Left_shift(UInt16 n, UInt16 shift_amount)
        {
            return (UInt32)((n << shift_amount) | (n >> (32 - shift_amount)));
        }
    }
    // ---------------------------------
}


