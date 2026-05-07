using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PicExplorer;
using System.IO;
using System.Linq;

// MFont - aka MarcoFont - is a tool to convert sprite sheets into text-based source code, for use in Intellivision game development.
// -----------
// It can also be used for other purposes, such as creating maps in MapEditor, or just to extract palette data from an image.
// It is not a general-purpose image converter, and it is not intended to be used with photos or complex images.
// It is designed to work with simple sprite sheets that use a limited color palette and have clear grid lines.
namespace MarcoFont
{
	
	public partial class FMain : Form    {
        public MainImage myImage;
        public FPalette FPaletteForm;

        public FMain()  {	
			myImage = new MainImage();
			InitializeComponent();
        }

        private void GetMyZoom(int iForceZoom) {            
            lZoom.Text = trackBar1.Value.ToString();
            if (myImage.SourceImage == null) return;
            //zoom...
            int iNewZoom = 100;
            if (iForceZoom != 0) iNewZoom = iForceZoom; else iNewZoom = trackBar1.Value;
            pbX.Image = BMP.MScaler.ScaleByPercent(myImage.SourceImage, iNewZoom, System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor);            
        }
		
        private Color GetMyPixel() {
            //mouse coord
            Point mymouse = new Point(); mymouse = pbX.PointToClient(Cursor.Position);                        

            //cast bitmap to access drawing commands
            Bitmap bm = (Bitmap)pbX.Image;

            try {
                return (bm.GetPixel(mymouse.X, mymouse.Y));            
            }
            catch {
                return Color.Black;
            }
            
        }

        private void BZoom_Click(object sender, EventArgs e)
        {
            GetMyZoom(0);
        }

   
        private void PbX_MouseClick(object sender, MouseEventArgs e)
        {
            //select new color...   (PointToScreen = Global coord) 
            if (pbX.Image == null)
            {
                System.Media.SystemSounds.Beep.Play();
                return;
            }

            switch (e.Button)
            {
                case MouseButtons.Left:                    
                    bOutline.BackColor = GetMyPixel();
                    if (!bOutline.Visible) bOutline.Visible=true;
                        break;

                case MouseButtons.Right:
                    bBackground.BackColor = GetMyPixel();
                    break;
            }
        }

        private void TrackBar1_ValueChanged(object sender, EventArgs e)
        {
            GetMyZoom(0);
        }
        private void TrackBar1_Scroll(object sender, EventArgs e)
        {
            //
        }

        // Load label file. Format is {0} for sprite number, and can be used in label text. Example:
        // #line number: text{0}:
        private bool labelfile_load(List<string> labels, List<int> linenumbers, List<int> spritenumber)
        {
            string format = tLabelFile.Text;
            string filename = textBox1.Text.Trim(); //{0}.txt
            if (filename.Length == 0) return false;
            //
            string fileonly = Path.GetFileNameWithoutExtension(filename) + ".txt";
            string newfilename = Path.GetDirectoryName(filename) + string.Format(filename,fileonly);
            if (File.Exists(newfilename) == false) return false;
            //load file
            string[] lines=File.ReadAllLines(newfilename);
            // #line number: text{0}:
            // @sprite number: text{0}:
            int v,spr,lin;
            foreach (string s in lines)
            {
                labels.Add(format);
                int l = s.IndexOf(':');
                lin = -1; spr = -1;

                if (l != -1)
                {
                    v = int.Parse(s.Substring(2, l - 2));
                    if (s.Substring(0, 1) == "#") lin = v;
                    if (s.Substring(0, 1) == "@") spr = v;
                }
                linenumbers.Add(lin);
                spritenumber.Add(spr);
            }
            return true;
        }

        /* -----------------------------
            C language sprite data:
            const U16 drawings[] = {        
                SBITMAP("#..##..#",
                SBITMAP("#..##..#"),
                ...
            }
        ---------------------------
            IntyBasic sprite data:
                BITMAP ".....#.."
                ...
        ---------------------------
        */

        private (bool, string, string) ProgrammingLangage()
        {
            bool C = (cLanguage.Text != "IntyBasic");   // Language
            string rem = C ? "// " : "' ";              // C or Basic comments
            string hex = C ? "0x" : "$";                // C or Basic hex prefix
            return (C, rem, hex);
        }

        // Process image and convert to text-based source code, and also create palette entries in MapEditor form.
        // This is the main function of the program.
        private void BProcess_Click(object sender, EventArgs e)
        {
            //const int COLOR_TRANSPARENT = -16777216;            
            if (myImage.SourceImage == null)    //no pic
            {
                MessageBox.Show("No image!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Cursor = Cursors.WaitCursor;
            bProcess.Enabled = false;

            //==bits=== pick chars used to indicate on/off=======
            string bitOn, bitOff;
            if (checkInvert.Checked == false)
            {
                bitOn = textON.Text;     //#
                bitOff = textOFF.Text;   //.
            } else //inverted. values will be very wrong, lol.
            {
                bitOn = textOFF.Text;   //.
                bitOff = textON.Text;   //#
            }

            //allows me to draw
            GetMyZoom(100);
            Bitmap bmSource = (Bitmap)myImage.SourceImage;
                        
            // Source code language
            (bool C, string rem, string hex) = ProgrammingLangage();
            
            // Source code starts with comments            
            var GeneratedSource = new List<string>();       // Main Source code
            StringBuilder Code = new StringBuilder(4096);   // block of code
            //
            Code.Length = 0;            
            Code.AppendLine($"{rem}---- Source: " + textBox1.Text);
            Code.AppendLine($"{rem}" + DateTime.Now.ToString("D"));
            if (checkSpacing.Checked) Code.AppendLine(rem);

            // C language start
            if (C) Code.AppendLine("const U16 sprites[] = {\n");                
            GeneratedSource.Add(Code.ToString());

            //Coordinates...
            tCoord m = new tCoord(); 
            tCoord mSource = new tCoord();
            
            tResult.Clear();

            //values            
            UInt64 bit;
            string bitset;
            //---
            int total = 0;
            int.TryParse(textSpriteStart.Text, out int total2);     //Label
            int.TryParse(textSprite.Text, out int everytotal);      //Label for every # sprites

            //Label. If it doesn't contain {, add {0}
            string LabelText = textLabel.Text;
            if (LabelText != "")
            {
                if (LabelText.Contains("{") == false) LabelText += "{0}";
                
            }
            //Blank lines?
            string BlankLine; if (checkSpacing.Checked) BlankLine = Environment.NewLine; else BlankLine = "";
            
            //----------------------------------------
            int xsize = 0; int ysize = 0;
            
            //Get grid boundary. Use GUI colors if user picked them
            int? outlineARGB = null;    if (bOutline.Visible) outlineARGB = bOutline.BackColor.ToArgb();    //outline/grid color
            int? backARGB = null;       if (bBackground.Visible) backARGB = bBackground.BackColor.ToArgb(); //back color            
            mSource.GetGridBoundary(bmSource,outlineARGB, backARGB);
            int colorARGB;      //color picked 
            int sizeX1, sizeY1, sizeX2, sizeY2;
            //Rectangle SmallRect = new Rectangle(0, 0, 16, 16);

            //x1=starting left position   //y1=starting top position
            m.x1 = mSource.x; m.y1 = mSource.y;


            // ========= bitmap loop =================================
            do
            {
                Code.Clear();   // Clear code block!
                //Add  "Sprite" label if necessary...
                if (everytotal > 0)
                {
                    if (LabelText.Length > 0)
                    {
                        if ((total2 % everytotal) == 0)
                        {
                            Code.AppendLine(String.Format(LabelText, total2));    //Sprite0:, etc.
                        }
                    }
                }

                //reset y variables
                m.y = m.y1;                
                sizeX1 = m.x1; sizeY1 = m.y1;  //memorize ORIGIN x,y
                ysize = 0;
                do //======== y loop ====================
                {                    
                    if (!C)
                    { // IntyBasic requires "BITMAP" at every line of code
                        Code.Append("BITMAP \"");                        
                    } else {
                        if (ysize == 0)
                        {
                            Code.Append("SBITMAP(\"");  //only once per sprite, not every line
                        } else {
                            Code.Append("\t\"");    // other lines
                        }
                    }

                    //reset x values
                    m.x = m.x1;
                    Stack<string> bitvalues = new Stack<string>(256);
                    bit = 1;                    
                    xsize = 0;
                    do //x
                    {
                        colorARGB = bmSource.GetPixel(m.x, m.y).ToArgb();

                        if (colorARGB == outlineARGB)
                        {
                            break;   //found grid/outline? exit!!
                        }
                        else if ((colorARGB == backARGB))   // || (colorARGB == COLOR_TRANSPARENT)
                        {
                            bitvalues.Push("0");    //push blank bit
                            bitset = bitOff;        //background character                            
                        }
                        else
                        {
                            bitvalues.Push("1");    //push bit
                            bitset = bitOn;         //character                                 
                        }                                                
                        Code.Append(bitset);    // append char to result
                        //next x
                        xsize++;
                        m.x++;
                        bit >>= 1;
                    } while (true);
                    
                    //Got entire X/line... end line
                    string bitstring = string.Join("",bitvalues.ToList());
                    UInt64 bits = Convert.ToUInt64(bitstring, 2);
                    string hexbits = string.Format("{0:X}", bits);

                    //update things for y position
                    m.y++; ysize++;
                    if (m.y >= mSource.y1) break;        //y>bitmap
                    colorARGB = bmSource.GetPixel(m.x1, m.y).ToArgb();  //get pixel of next y

                    // now I can close string, add comment with hex value
                    if (C)
                    {   // C language
                        if (colorARGB != mSource.OutlineColorARGB)
                        {  // haven't reached end, regular one
                            Code.AppendLine($"\",\t{rem}0x" + hexbits);
                        } else
                        {  // last one for this sprite, I need to close ) SBITMAP
                            Code.AppendLine($"\"),\t{rem}0x" + hexbits);
                        }                        
                    }
                    else
                    {   // Intybasic
                        Code.AppendLine("\"\t'$" + hexbits);
                    }
                } while (colorARGB != mSource.OutlineColorARGB);        //y ---- loop until Y bottom grid found


                #region MapEditorStuff region
                //============================================================================================
                // Create palette entry
                //--------------------------------------------------------------------------------------------
                sizeX2 = m.x; sizeY2 = m.y;  //Memorize end coords
                int myWidth = sizeX2 - sizeX1;
                int myHeight = sizeY2 - sizeY1;
                //create new Palette square
                PictureBox p = FPaletteForm.AddNewPictureBox();
                //copy image...//Bitmap b = new Bitmap(myWidth, myHeight);//bmSource.CopyRegionIntoImage(new Rectangle(sizeX1,sizeY1,(sizeX2),(sizeY2)), ref b, SmallRect );
                if (myWidth==0)
                {
                    if (total == 0)
                    {
                        MessageBox.Show($"WARNING: Sprite #{everytotal} width is zero.\nIt probably doesn't have a border, or, has a double-line border!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    myWidth = 1; // just try...
                }

                int Zoom = 1;
                Bitmap b = new Bitmap(myWidth * Zoom , myHeight * Zoom);
                using (Graphics g = Graphics.FromImage(b))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
                    g.DrawImage(bmSource, new Rectangle(0, 0, myWidth * Zoom, myHeight * Zoom),
                        new Rectangle(sizeX1, sizeY1, myWidth, myHeight), GraphicsUnit.Pixel);
                }
                p.Image = b;    //copy Bitmap back to PictureBox
                #endregion

                //End of sprite ----- add comment on top about sprite number
                if (checkSpacing.Checked) GeneratedSource.Add("");
                if (checkComment.Checked) 
                {
                    GeneratedSource.Add($"{rem}===Sprite:{total} == Chr:{total + 256}===== [{xsize} x {ysize}]");
                    GeneratedSource.Add(Environment.NewLine);
                }
                
                //add BITMAP data info
                GeneratedSource.Add(Code.ToString());
                
                //----------------------------------------------------------------------------------------------
                total++; 
                total2++;                
                m.x1 = m.x + 1;

                //if it's at rightmost...
                if (m.x1 > mSource.x1)
                {
                    m.x1 = mSource.x;   //restart X (go down, leftmost again)
                    m.y1 = ++m.y;       //go below grid.
                    if (m.y1 > mSource.y1) break;  //exit if out of grid/bounds
                }
            } while (true);

            //done reading all chars...
            if (C) {
                // last line can't have , --- remove it
                string lastLine = GeneratedSource[GeneratedSource.Count - 1];
                int lastComma = lastLine.LastIndexOf(',');
                GeneratedSource[GeneratedSource.Count - 1] = lastLine.Substring(0, lastComma) + lastLine.Substring(lastComma + 1);
                GeneratedSource.Add("};");
            }
            GetMyZoom(0);
            this.Cursor = Cursors.Default;
            FPaletteForm.SetInitialDrawShape(); //set default selection
            ButtonMapEditor.Enabled = true;

            //show result on-screen and also Msgbox
            string sTotalNow = $"{rem} ===== {total}: {BlankLine} sprites =====";
            GeneratedSource.Add(sTotalNow);
            tResult.Text = string.Join(Environment.NewLine, GeneratedSource.ToArray());
            MessageBox.Show("Done." + Environment.NewLine + Environment.NewLine + sTotalNow, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Open image
        private void BOpen_Click_1(object sender, EventArgs e)
        {
            string sDirectory = String.Concat(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
            string initialFolder = Reggie.RegistryReadSoftwareKey("DefaultPath", sDirectory);
            openFileDialog1.InitialDirectory = initialFolder;
            //I'll avoid .JPG to set a good example, no one should save sprite/font files in .JPG format.
            openFileDialog1.Filter = "Image Files(*.bmp;*.png;*.gif)|*.bmp;*.png;*.gif|All files (*.*)|*.*";             
            openFileDialog1.Title = "Select a Graphics file";
            openFileDialog1.FileName = "";
            openFileDialog1.Multiselect = false;
            bool Loaded = false;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    textBox1.Text = openFileDialog1.FileName;
                    //load picture using temp object, drop it, so it doesn't lock the source file
                    using (PictureBox pbX2 = new PictureBox() ) {
                        pbX2.Load(openFileDialog1.FileName);
                        pbX.Image = (Image)pbX2.Image.Clone();
                    }                    
                    myImage.SourceImage = (Image)pbX.Image.Clone();
                    Loaded = true;
                }
                catch (Exception xc)
                {
                    MessageBox.Show(@"Error opening/reading file.\n"+xc.Message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    //recolor bitmap, zoom other
                    pbX.Image = BMP.MScaler.ScaleByPercent(myImage.SourceImage, 100, System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor);
                    GetMyZoom(0);
                }
                //remember last path...                    
                if (!Reggie.RegistryWrite("DefaultPath", System.IO.Path.GetDirectoryName(openFileDialog1.FileName)))
                {
                    MessageBox.Show("Cannot write settings to registry!", Application.ProductName,MessageBoxButtons.OK,MessageBoxIcon.Error);
                };
            }

            //Loaded? Then get boundary, get default colors.
            if (Loaded)
            {
                bOpen.Enabled = false;
                tCoord mSource = new tCoord();
                Bitmap bm = (Bitmap)pbX.Image;
                mSource.GetGridBoundary(bm, null, null);
                bOutline.BackColor = Color.FromArgb(mSource.OutlineColorARGB);
                bBackground.BackColor = bm.GetPixel(1, 1); //assume 1st pixel is background                
            }
        }

        private void BSave_Click(object sender, EventArgs e)
        {
            ButtonSaveAs_Click(sender, e);
        }

        private void ButtonSelectAll_Click(object sender, EventArgs e)
        {
            tResult.SelectAll();
            try
            {
                tResult.Focus(); //to show user that everything is selected...
            }
            catch
            {
                //don't know if needed in .NET forms, but VB6 failed often doing Focus.
            }
        }

        private void ButtonCopy_Click(object sender, EventArgs e)
        {
            tResult.Copy();
            try
            {
                tResult.Focus(); //feedback
            }
            catch
            { //               
            }
        }

        private void ButtonSaveAs_Click(object sender, EventArgs e)
        {
            string sDirectory = String.Concat(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));            
            saveFileDialog1.InitialDirectory = Reggie.RegistryReadSoftwareKey("DefaultSavePath", sDirectory);

            saveFileDialog1.Filter = "Text Files(*.txt;*.bas)|*.txt;*.bas|All files (*.*)|*.*";
            saveFileDialog1.Title = "Save Text";
            saveFileDialog1.FileName = "";
            saveFileDialog1.AddExtension = true;
            saveFileDialog1.CheckFileExists = false;
            saveFileDialog1.CheckPathExists = true;
            saveFileDialog1.AutoUpgradeEnabled = true;
            saveFileDialog1.ValidateNames = true;
            saveFileDialog1.OverwritePrompt = true;
            saveFileDialog1.CreatePrompt = false;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog1.FileName, tResult.Text);
                    MessageBox.Show("File saved!", Application.ProductName, MessageBoxButtons.OK);
                }
                catch (Exception xc)
                {
                    MessageBox.Show(@"Error writing file!\" + xc.Message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //remember last path...                    
                if (!Reggie.RegistryWrite("DefaultSavePath", System.IO.Path.GetDirectoryName(saveFileDialog1.FileName)))
                {
                    MessageBox.Show("Cannot write settings to registry!",Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                };
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            //click
        }

        private void FMain_Load(object sender, EventArgs e)
        {
            FPaletteForm = new FPalette
            {
                Visible = true
            };
        }

        private List<FMapEditor> Maps = new List<FMapEditor>(); //just in case I need to recall one easily
        private void ButtonMapEditor_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            int.TryParse(textZoom.Text, out MI.Config.ZoomBlockSize);
            FMapEditor f = new FMapEditor();
            f.Visible= true;
            Maps.Add(f);
            //f.Show();
            this.Cursor = Cursors.Default;
        }

        // Colored Square is 80x48 in 8 colors.
        // This is a special function to convert the image into Intellivision's colored square mode.
        // It is not intended to be used with regular sprites, and it is not intended to be used with C language source code.
        // It is designed to work with a plain image, with the correct palette.
        private void ButtonColored_Click(object sender, EventArgs e)
        {
            if (myImage.SourceImage == null)
            {
                MessageBox.Show("No image!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show(
                "The image must be 80x48, and use the Intellivision palette. The result will be data for the Intellivision colored square mode.\nDo you want to proceed?",
                    Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.Cancel)
                        return;

            //allows me to use drawing stuff
            GetMyZoom(100);
            (bool C, string rem, string hex) = ProgrammingLangage();

            //Bitmap bmView = (Bitmap)pbX.Image;
            Bitmap bmSource = (Bitmap)myImage.SourceImage;

            List<uint> data = new List<uint>();   //Result data list (integer values)

            //Intellivision palette
            //Dictionary<uint, uint> pixPal = new Dictionary<uint, uint> {
            //    { 0xFF000000, 0 }, { 0xFF3f48cc, 1 }, { 0xFFff3d10, 2 }, { 0xFFc9cfab, 3 }, { 0xFF386b3f, 4 }, { 0xFF00a756, 5 }, { 0xFFfaea50, 6 }, { 0xFFfffcff, 7 },
            //    { 0xFFbdacc8, 8 }, { 0xFF24b8ff, 9 }, { 0xFFffb41f,10 }, { 0xFF546e00,11 }, { 0xFFff4e57,12 }, { 0xFFa496ff, 13}, { 0xFF75cc80, 14}, { 0xFFb51a58, 15}  };
            // I'm now using Pal2int( )
            
            uint bits;
            // BACKGROUND CARDS:  Colored Squares Mode.
            // 4 pixels per 16-bit value, 2 bits per pixel, and the 3rd bit of the 4th pixel is used as a flag to indicate if the card is "colored" or not.
            //-----------------------------------------------------------------------
            //  13   12   11 | 10    9 |  8    7    6 |  5    4    3 |  2    1    0
            //+----+----+----+----+----+----+----+----+----+----+----+----+----+----+
            //|Pix.3|1 |0 | Pix. 3  | Pix. 2 color | Pix. 1 color | Pix. 0 color |
            //|bit 2|  |  | bit 0-1 | (0 - 7)      | (0 - 7)      | (0 - 7)      |
            //.-----.-----.-+----+----+----+----+----+----+----+----+----+----+-----
            //|Pix 0|Pix 1|
            //|Pix 2|Pix 3|
            //`-----`-----`
            // I won't error if image isn't 80x48, in case image needs to be larger or smaller.
            for (int y = 0; y < bmSource.Height ; y = y + 2)
            {
                for (int x = 0; x < bmSource.Width; x = x + 2)
                {
                    //-------2109876543210
                    bits = 0b01000000000000;   //bit_12=1, bit_11=0

                    //pixels, palette color
                    uint pix0 = (uint)bmSource.GetPixel((x + 0), (y + 0)).ToArgb(); uint pal0 = MI.Pal2int[pix0];
                    uint pix1 = (uint)bmSource.GetPixel((x + 1), (y + 0)).ToArgb(); uint pal1 = MI.Pal2int[pix1];
                    uint pix2 = (uint)bmSource.GetPixel((x + 0), (y + 1)).ToArgb(); uint pal2 = MI.Pal2int[pix2];
                    uint pix3 = (uint)bmSource.GetPixel((x + 1), (y + 1)).ToArgb(); uint pal3 = MI.Pal2int[pix3];

                    if ((pal0 > 7) && (pal1 > 7) && (pal2 > 7) && (pal3 > 7))   //solid 4-block color. set as solid foreground + background color
                    {
                        bits = pal0 + (8 * 95); //foreground color (0-15) + solid block char
                    }
                    else
                    {
                        //--Pix 0 bits----
                        bits = bits + pal0;     //pix 0, bits 0,1,2
                        //--Pix 1 bits----                    
                        pal1 = pal1 << 3;       //move bits 0,1,2 left
                        bits = bits + pal1;     //bits 3,4,5
                        //--Pix 2 bits-----
                        pal2 = pal2 << 6;       //move bits 0,1,2 left
                        bits = bits + pal2;     //bits 6,7,8
                        //--Pix 3-----//...I need to shift bit 2...
                        uint pal3a = (pal3 & 4) << 2;   // bit 2, drag to left
                        pal3 = (pal3 & 3) | pal3a;      // mask bit 2, add shift bit (make hole of 2)                    
                        //bits... 10011
                        pal3 = pal3 << 9;     //bits 13,-,-,10,9
                        bits = bits + pal3;  //bits 9,10,11 ---- got it!
                    }
                    //---done---add bits---------
                    data.Add(bits);
                }
            }

            //===== convert to text ===============            
            StringBuilder dataline = new StringBuilder();
            dataline.AppendLine($"{rem}---HEX------\n");
            if (!C)
                dataline.Append("DATA ");
            else
                dataline.AppendLine("const U16 coloredpixel[] = {");
            
            //hex version
            foreach (uint i in data)
            {
                dataline.Append($"{hex}{i:x},");
            }
            if (C) dataline.Append("};");
            
            //-------------------------------------------------
            dataline.AppendLine("");
            dataline.AppendLine("");
            dataline.Append("{rem}---DEC------\n");
            if (!C)
                dataline.Append("DATA ");
            else
                dataline.AppendLine("const U16 coloredpixel[] = {");
            // decimal version
            foreach (uint idx in data)
            {
                dataline.Append($"{idx},");
            }
            dataline.Append("\n");
            if (C) dataline.Append("};");

            tResult.Text=dataline.ToString();
        }


        private void label4_Click(object sender, EventArgs e)
        {
            //
        }

        private void cLanguage_TextUpdate(object sender, EventArgs e)
        {
            //
        }

        private void cLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cLanguage.Text == "IntyBasic")
            {
                textLabel.Text = "Sprite{0}:";
            }
            else
            {
                textLabel.Text = "";
            }
        }
    }
}
