using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.Reflection.Emit;
using static MarcoFont.FMapEditor;


namespace MarcoFont
{    
    public partial class FMapEditor : Form
    {
        public const int MaxMapSizeX = 256;
        public const int MaxMapSizeY = 256;
        public const string AppName = "MFont - Map Editor";     
        private bool Modified = false;

        private List<UI> Undo = new List<UI>();
        private int UndoCount = 0;

        public MapDataV2 Map = new MapDataV2();
        public Bitmap b;
        public MouseButtons MouseButtonHeld = MouseButtons.None;


        public FMapEditor()
        {
            InitializeComponent();
            ReInit();
        }

        public void ReInit()
        {
            # region ImageDrawSize attempt
            //int NewSize = 32;
            //InitializeComponent();
            //do
            //{
            //    string isize = Interaction.InputBox("Image draw size?\nMust be >15", "Map Editor", "32");
            //    try
            //    {
            //        int.Parse(isize);
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.Message,AppName);
            //        NewSize = 0;
            //    }
            //    if (NewSize<16)
            //    {
            //        MessageBox.Show("Invalid image draw size.",AppName);
            //    }
            //} while (NewSize < 16);
            //DrawSize = NewSize;
            # endregion
            ReinitGraphics();
            Redraw();
        }

        [Serializable]
        public class Selection
        {
            public int x, y, x1, y1, lastx, lasty;
            public Selection()
            {   //initialize to "wrong" inverted maximums
                Init();
            }
            public void Init()
            {
                x = int.MaxValue; y = int.MaxValue;
                x1 = -1; y1 = -1;
            }
            public void Set(int nx, int ny)
            { 
                if (nx<x) x=nx; if (ny<y) y=ny;     // x,y minimum
                if (nx>x1) x1=nx; if (ny>y1) y1=ny; // x1,y1 maximum
            }
        }

        [Serializable]
        public class MapDataV2
        {
            public const int Version = 2;
            public int BlockSize = 32;
            public int SizeX = 256, SizeY = 256;
            public int MaxX, MaxY;
            //
            public int[,] GridData;
            public int StartTile = 0;
            //
            public MI.Colors[,] ColorData;
            public MI.Colors[,] BackgroundData;            
            //
            public string FileName = "Noname00.map.xml";
            public Selection ImageArea = new Selection();       //Image area (main screen)
            public Selection Current = new Selection();         //current drawing max(left,top,bottom,right)
            
        }        
       
        private void ReinitGraphics()
        {
            Map.ImageArea.x = 0; Map.ImageArea.y = 0; 
            Map.ImageArea.x1 = Map.SizeX - 1; Map.ImageArea.y1 = Map.SizeY - 1;
            //
            Map.BlockSize = MI.Config.ZoomBlockSize;
            Map.MaxX = MaxMapSizeX * Map.BlockSize;
            Map.MaxY = MaxMapSizeY * Map.BlockSize;
            //selection
            Map.Current.Init();
            //shapes
            NewIntArray(ref Map.GridData, MaxMapSizeX - 1, MaxMapSizeY - 1);     //256 element

            //colors
            NewColorsArray(ref Map.ColorData, MaxMapSizeX - 1, MaxMapSizeX - 1);
            NewColorsArray(ref Map.BackgroundData, MaxMapSizeX - 1, MaxMapSizeX - 1);
            Map.SizeX = (int)GUISizeX.Value; 
            Map.SizeY = (int)GUISizeY.Value;
            //giant bitmap, the size of blocksize * MaxMapSizeX/Y
            b = new Bitmap(Map.MaxX, Map.MaxY, System.Drawing.Imaging.PixelFormat.Format16bppRgb555);
            Pb.Image = b;

            //colorize to black/white, up to 256x256
            for (int y = 0; y < MaxMapSizeY; y++)
            {
                for (int x = 0; x < MaxMapSizeX; x++)
                {
                    Map.ColorData[x,y] = MI.Colors.CS_WHITE;
                    Map.BackgroundData[x, y] = MI.Colors.CS_BLACK;
                }
            }

            //UNDO: if 1st undo, add empty screen, else add new blank one
            if (UndoCount==0)
            {
                Undo_New(0);
            }
            else
            {
                Undo_New();
            }
            
        }
        private void NewColorsArray(ref MI.Colors[,] Arr, int Columns, int Rows)
        {
            Arr = new MI.Colors[Columns+1,Rows+1];
        }
        private void NewIntArray(ref int[,] Arr, int MaxColumns, int MaxRows)
        {
            Arr = new int[MaxColumns - 1, MaxRows - 1];
        }
        private void RedrawX()
        {
            try
            {
                Invoke(new Action(() => { Redraw(); }));
            } catch(Exception ex)
            {
                MessageBox.Show(ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void RedrawGrid(Graphics g)
        {
            //(Re)draw grid
            for (int x = 0; x < Map.MaxX; x += Map.BlockSize)
            {
                g.DrawLine(new Pen(Color.Gray), new Point(x, 0), new Point(x, Map.MaxY - 1));
            }
            for (int y = 0; y < Map.MaxY; y += Map.BlockSize)
            {
                g.DrawLine(new Pen(Color.Gray), new Point(0, y), new Point(Map.MaxX - 1, y));
            }
        }
        private void Redraw()
        {            
            //redraw grid and background color...
            using (Graphics g = Graphics.FromImage(Pb.Image))
            {
                g.Clear(Color.Black);
                RedrawGrid(g);

                #region Hilite-commented out
                ////hilite usable grid
                //for (int y = (int)Map.SizeY; y >= 0; y--)
                //{
                //    for (int x = (int)Map.SizeX; x >= 0; x--)
                //    {
                //        int xBlock = x * Map.BlockSize;
                //        int yBlock = y * Map.BlockSize;
                //        g.DrawRectangle(new Pen(Color.Yellow), new Rectangle(xBlock, yBlock, xBlock + Map.BlockSize, yBlock + Map.BlockSize));
                //    }
                //}
                #endregion

                ////now, redraw artwork
                PictureBox pbx;
                for (int y = Map.SizeY - 1; y >= 0; y--)
                {
                    for (int x = Map.SizeX - 1; x >= 0; x--)
                    {
                        int grid_value = Map.GridData[x, y];
                        pbx = MI.Palette.BlockList[grid_value];

                        int xBlock = x * Map.BlockSize, yBlock = y * Map.BlockSize;

                        //grid
                        Rectangle GridSet = new Rectangle(xBlock, yBlock, Map.BlockSize, Map.BlockSize);  //repaint grid
                        g.DrawRectangle(new Pen(Color.Blue), GridSet);

                        //copy picturebox, 1st i need coordinates
                        Rectangle Src = new Rectangle(0, 0, pbx.Image.Width, pbx.Image.Height);
                        Rectangle Dest = new Rectangle(xBlock + 1, yBlock + 1, Map.BlockSize - 2, Map.BlockSize - 2); //draw tile

                        MI.Colors fg = Map.ColorData[x, y];       // color palette info
                        MI.Colors bg = Map.BackgroundData[x, y];  // background palette info
                        var pb2 = BMP.Recolor(grid_value, fg, bg);     // recolor shape
                        g.DrawImage(pb2.Image, Dest, Src, GraphicsUnit.Pixel);  //paint
                        //g.DrawImage(MTools.Palette.PBox2.Image, Dest, Src, GraphicsUnit.Pixel);
                    }
                }
                //draw selected area
                for (int y = Map.ImageArea.y; y <= Map.ImageArea.y1; y++)
                {
                    for (int x = Map.ImageArea.x; x <= Map.ImageArea.x1; x++)
                    {
                        int xBlock = x * Map.BlockSize, yBlock = y * Map.BlockSize;

                        Rectangle GridSet = new Rectangle(xBlock, yBlock, Map.BlockSize, Map.BlockSize);  //repaint grid
                        g.DrawRectangle(new Pen(Color.Yellow), GridSet);
                    }
                }
            }//using            
            Pb.Refresh();
        }

        #region GUI buttons
        private void ButtonRedraw_Click(object sender, EventArgs e)
        {
            Redraw();
        }
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            //clear
            MessageBox.Show("No Clear yet...", AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ButtonErase_Click(object sender, EventArgs e)
        {
            //eraser shape + color
            MessageBox.Show("No Eraser yet...", AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ButtonLoad_Click(object sender, EventArgs e)
        {
            //load 
            string sDirectory = String.Concat(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
            openFileDialog1.InitialDirectory = Reggie.RegistryReadSoftwareKey("DefaultPath", sDirectory);            
            openFileDialog1.Filter = "Data Files(*.txt;*.bin;*.dat)|*.txt;*.bin;*.dat|All files (*.*)|*.*";
            openFileDialog1.Title = "Select Map to load...";
            openFileDialog1.FileName = Map.FileName;
            openFileDialog1.Multiselect = false;            
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Map.FileName = openFileDialog1.FileName;

                #region XML serializer doesn't work
                //XmlSerializer xs = new XmlSerializer(typeof(MapDataV2));
                //using (var sr = new StreamReader(Map.FileName))
                //{
                //    Map = (MapDataV2)xs.Deserialize(sr);
                //}
                #endregion

                BinaryFormatter bf = new BinaryFormatter();
                try
                {
                    FileStream fs = new FileStream(Map.FileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
                    using (fs)
                    {
                        Map = (MapDataV2)bf.Deserialize(fs);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Loading/de-serializing data!\n" + ex.ToString());
                }

                Redraw();
                Text = "Map Editor - " + openFileDialog1.FileName;
                MessageBox.Show("OK",AppName);                
            }
            Modified = false;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            string sDirectory = String.Concat(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
            saveFileDialog1.InitialDirectory = Reggie.RegistryReadSoftwareKey("DefaultPath", sDirectory);
            saveFileDialog1.Filter = "MFont Map File(*.xml)|*.xml|All files (*.*)|*.*";
            saveFileDialog1.Title = "Save Map to...";
            saveFileDialog1.FileName = Map.FileName;            
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Map.FileName = saveFileDialog1.FileName;
                #region C# can't XMLserialize two-dimensional arrays
                //XmlSerializer xs = new XmlSerializer(typeof(MapDataV2));
                //TextWriter tw = new StreamWriter(Map.FileName);
                //xs.Serialize(tw, Map);
                //tw.Close();
                #endregion

                BinaryFormatter bf = new BinaryFormatter();                
                try
                {
                    FileStream fs = new FileStream(Map.FileName, FileMode.Create, FileAccess.Write, FileShare.None);
                    using (fs)
                    {
                        bf.Serialize(fs, Map);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Saving/serializing data!\n" + ex.ToString() );
                }
                
                MessageBox.Show("OK",AppName);
            }            
            //save
            Text = "Map Editor - " + Map.FileName;            
            Redraw();
            Modified = false;
        }

        private void Pb_MouseClick(object sender, MouseEventArgs e)
        {
            //
        }
        #endregion

        //====================================
        // DRAW 
        //====================================
        private void Pb_Paint(object sender, PaintEventArgs e)
        {
            //paint
        }
        private void Pb_MouseUp(object sender, MouseEventArgs e)
        {  //for some reason THIS IS FIRING ON FIRST MOUSE DOWN!?!?!??!?

            MouseButtonHeld = MouseButtons.None;    //released! create new Undo            
            Undo_New();
        }
        private void Pb_MouseDown(object sender, MouseEventArgs e)
        {
            DrawNow(e);
        }

        private void Pb_MouseMove(object sender, MouseEventArgs e)
        {
            DrawNow(e);
        }

        private void CheckBoxLasso_CheckedChanged(object sender, EventArgs e)
        {
            //
        }


        // ==========================================================================================================
        //   / / /| / /\  /\
        //  / / / // / / / /
        //  \/ / |/ /_/ /_/
        //

        #region Undoing
        private void Undo_New(int moveto = 1)
        {
            UI NewUndo = new UI();            
            NewUndo.Data_Init(Map.GridData, Map.ColorData, Map.BackgroundData);
            UndoCount += moveto;        //1 ahead
            Undo.Add(NewUndo);            
        }

        private void Undo_Undo(int moveto = -1)
        {
            int NewUndoCount = UndoCount + moveto;
            if ((NewUndoCount < 0) || (NewUndoCount==Undo.Count)) return;
            Undo[NewUndoCount].Data_Undo(Map.GridData, Map.ColorData, Map.BackgroundData);
            UndoCount = NewUndoCount;
            Redraw();
        }
        private void buttonUndo_Click(object sender, EventArgs e)
        {
            Undo_Undo(-1);
        }
        private void buttonRedo_Click(object sender, EventArgs e)
        {
            if ((UndoCount>=0) && (UndoCount < Undo.Count))
            Undo_Undo(1); //redo
        }
        #endregion

        /// DRAW NOW

        private void DrawNow(MouseEventArgs e)
        {
            //convert mouse pixel coordinate to block coordinate
            int xGrid = (e.Location.X / Map.BlockSize), xMap = xGrid * Map.BlockSize;
            int yGrid = (e.Location.Y / Map.BlockSize), yMap = yGrid * Map.BlockSize;
            if ((xGrid < 0) || (yGrid < 0)) return;
            Map.Current.Set(xGrid,yGrid); // remember current map coordinates
            Modified = true;

            //update coordinates
            LabelInfo.Text = String.Format("X:{0:X2} Y:{1:X2}", xGrid,yGrid);
        
            using (Graphics g = Graphics.FromImage(Pb.Image))
            {
                MouseButtonHeld = e.Button;         //Held!
                //g.DrawLine(new Pen(Color.Azure), new Point(xMap+1, yMap+1), new Point(xMap + BlockSize - 1, yMap + BlockSize - 1));
                Rectangle Dest = new Rectangle(xMap + 1, yMap + 1, Map.BlockSize - 2, Map.BlockSize - 2);
                Rectangle Src;

                //---
                if (e.Button == MouseButtons.Left)
                {
                    Src = new Rectangle(0, 0, MI.Palette.PBox.Image.Width, MI.Palette.PBox.Image.Height);                    
                    Map.GridData[xGrid, yGrid] = MI.Palette.SelectedBlockFG; //map foreground value
                    g.DrawImage(MI.Palette.PBox.Image, Dest, Src, GraphicsUnit.Pixel);
                }
                else if (e.Button == MouseButtons.Right)
                {
                    Src = new Rectangle(0, 0, MI.Palette.PBox.Image.Width, MI.Palette.PBox2.Image.Height);                    
                    Map.GridData[xGrid, yGrid] = MI.Palette.SelectedBlockBK; //map background value
                    g.DrawImage(MI.Palette.PBox2.Image, Dest, Src, GraphicsUnit.Pixel);                    
                } 
                else
                {
                    return;
                }
            }
            Pb.Refresh();

            //map colors
            Map.ColorData[xGrid, yGrid] = MI.Palette.ColorForeground;
            Map.BackgroundData[xGrid, yGrid] = MI.Palette.ColorBackground;

            //remember last click for selection
            Map.ImageArea.lastx = xGrid; 
            Map.ImageArea.lasty = xGrid;
        }

        private void FMapEditor_Load(object sender, EventArgs e)
        {
            Pb.SizeMode = PictureBoxSizeMode.AutoSize;
            //DrawGrid();
        }

        //=================================================================
        // Selections
        //-----------------------------------------------------------------
        private void ButtonSelTop_Click(object sender, EventArgs e)
        {
            Map.ImageArea.x = Map.ImageArea.lastx; Map.ImageArea.y = Map.ImageArea.lasty;
            SelFixCoords();
        }
        private void ButtonSelBottom_Click(object sender, EventArgs e)
        {
            Map.ImageArea.x1 = Map.ImageArea.lastx; Map.ImageArea.y1 = Map.ImageArea.lasty;
            SelFixCoords();
        }
        private void SelFixCoords()
        {
            int tmp;
            if (Map.ImageArea.x < Map.ImageArea.x1) { tmp = Map.ImageArea.x; Map.ImageArea.x = Map.ImageArea.x1; Map.ImageArea.x1 = tmp; }
            if (Map.ImageArea.y < Map.ImageArea.y1) { tmp = Map.ImageArea.y; Map.ImageArea.y = Map.ImageArea.y1; Map.ImageArea.y1 = tmp; }
        }

        #region Scrolling code
        private void ScrollLeft()
        {
            if (Map.ImageArea.x == Map.ImageArea.x1)
            {
                MessageBox.Show("Please select an area.",AppName);
                return;    //nothing to scroll!
            }
            Modified = true;
            for (int y = Map.ImageArea.y; y <= Map.ImageArea.y1; y++)
            {
                for (int x = Map.ImageArea.x + 1; x < Map.ImageArea.x1; x++) //don't include first+last
                {
                    Map.GridData[x, y] = Map.GridData[x + 1, y];
                    Map.ColorData[x, y] = Map.ColorData[x + 1, y];
                    Map.BackgroundData[x, y] = Map.BackgroundData[x + 1, y];
                }
            }
            //wrap... Swap values using a tuple
            for (int y = Map.ImageArea.y; y <= Map.ImageArea.y1; y++)
            {
                (Map.GridData[Map.ImageArea.x, y], Map.GridData[Map.ImageArea.x1, y]) = (Map.GridData[Map.ImageArea.x1,y], Map.GridData[Map.ImageArea.x, y]);
                (Map.ColorData[Map.ImageArea.x, y], Map.ColorData[Map.ImageArea.x1, y]) = (Map.ColorData[Map.ImageArea.x1, y], Map.ColorData[Map.ImageArea.x, y]);
                (Map.BackgroundData[Map.ImageArea.x, y], Map.BackgroundData[Map.ImageArea.x1, y]) = (Map.BackgroundData[Map.ImageArea.x1, y], Map.BackgroundData[Map.ImageArea.x, y]);
            }
        }

        private void ScrollRight()
        {
            if (Map.ImageArea.x == Map.ImageArea.x1)
            {
                MessageBox.Show("Please select an area.",AppName);
                return;    //nothing to scroll!
            }
            Modified = true;
            for (int y = Map.ImageArea.y; y <= Map.ImageArea.y1; y++)
            {
                for (int x = Map.ImageArea.x1 + 1; x > Map.ImageArea.x; x--)
                {
                    Map.GridData[x,y] = Map.GridData[x - 1, y];
                    Map.ColorData[x, y] = Map.ColorData[x - 1, y];
                    Map.BackgroundData[x, y] = Map.BackgroundData[x - 1, y];
                }
            }
            //wrap...  Swap values using a tuple
            for (int y = Map.ImageArea.y; y <= Map.ImageArea.y1; y++)
            {
                (Map.GridData[Map.ImageArea.x1, y], Map.GridData[Map.ImageArea.x, y]) = (Map.GridData[Map.ImageArea.x, y], Map.GridData[Map.ImageArea.x1, y]);
                (Map.ColorData[Map.ImageArea.x1, y], Map.ColorData[Map.ImageArea.x, y]) = (Map.ColorData[Map.ImageArea.x, y], Map.ColorData[Map.ImageArea.x1, y]);
                (Map.BackgroundData[Map.ImageArea.x1, y], Map.BackgroundData[Map.ImageArea.x, y]) = (Map.BackgroundData[Map.ImageArea.x, y], Map.BackgroundData[Map.ImageArea.x1, y]);
            }
        }
        private void ScrollUp()
        {
            if (Map.ImageArea.y == Map.ImageArea.y1)
            {
                MessageBox.Show("Please select an area.",AppName);
                return;    //nothing to scroll!
            }
            Modified = true;
            for (int x = Map.ImageArea.x; x <= Map.ImageArea.x1; x++)
            {
                for (int y = Map.ImageArea.y; y < Map.ImageArea.y1; y++)
                {
                    Map.GridData[x, y] = Map.GridData[x, y + 1];
                    Map.ColorData[x, y] = Map.ColorData[x, y + 1];
                    Map.BackgroundData[x, y] = Map.BackgroundData[x, y + 1];
                }
            }

            //wrap...  Swap values using a tuple
            for (int x = Map.ImageArea.x; x <= Map.ImageArea.x1; x++)
            {
                (Map.GridData[x, Map.ImageArea.y], Map.GridData[x, Map.ImageArea.y1]) = (Map.GridData[x, Map.ImageArea.y1], Map.GridData[x, Map.ImageArea.y]);
                (Map.ColorData[x, Map.ImageArea.y], Map.ColorData[x, Map.ImageArea.y1]) = (Map.ColorData[x, Map.ImageArea.y1], Map.ColorData[x, Map.ImageArea.y]);
                (Map.BackgroundData[x, Map.ImageArea.y], Map.BackgroundData[x, Map.ImageArea.y1]) = (Map.BackgroundData[x, Map.ImageArea.y1], Map.BackgroundData[x, Map.ImageArea.y]);
            }
        }
        private void ScrollDown()
        {
            if (Map.ImageArea.y == Map.ImageArea.y1)
            {
                MessageBox.Show("Please select an area.",AppName);
                return;    //nothing to scroll!
            }
            Modified = true;
            for (int x = Map.ImageArea.x; x <= Map.ImageArea.x1; x++)
            {
                for (int y = Map.ImageArea.y1; y > Map.ImageArea.y; y--)
                {
                    Map.GridData[x, y] = Map.GridData[x, y - 1];
                    Map.ColorData[x, y] = Map.ColorData[x, y - 1];
                    Map.BackgroundData[x, y] = Map.BackgroundData[x, y - 1];
                }
            }
            //wrap...  Swap values using a tuple
            for (int x = Map.ImageArea.x; x <= Map.ImageArea.x1; x++)
            {
                (Map.GridData[x, Map.ImageArea.y1], Map.GridData[x, Map.ImageArea.y]) = (Map.GridData[x, Map.ImageArea.y], Map.GridData[x, Map.ImageArea.y1]);
                (Map.ColorData[x, Map.ImageArea.y1], Map.ColorData[x, Map.ImageArea.y]) = (Map.ColorData[x, Map.ImageArea.y], Map.ColorData[x, Map.ImageArea.y1]);
                (Map.BackgroundData[x, Map.ImageArea.y1], Map.BackgroundData[x, Map.ImageArea.y]) = (Map.BackgroundData[x, Map.ImageArea.y], Map.BackgroundData[x, Map.ImageArea.y1]);
            }
        }

        #region Scroll Up, Down, Left, Right
        private void ButtonUp_Click(object sender, EventArgs e)
        {
            ScrollUp(); 
            RedrawX();
        }
        private void ButtonDown_Click(object sender, EventArgs e)
        {
            ScrollDown(); 
            RedrawX();
        }
        private void ButtonLeft_Click(object sender, EventArgs e)
        {
            ScrollLeft(); 
            RedrawX();
        }
        private void ButtonRight_Click(object sender, EventArgs e)
        {
            ScrollRight(); 
            RedrawX();
        }
        private void GUISizeX_ValueChanged(object sender, EventArgs e)
        {
            Map.SizeX = (int)GUISizeX.Value;
            Redraw();
        }
        private void GUISizeY_ValueChanged(object sender, EventArgs e)
        {
            Map.SizeY = (int)GUISizeY.Value;
            Redraw();
        }
        #endregion

        #endregion
        
        private void ButtonExport_Click(object sender, EventArgs e)
        {   //TODO: get image folder, not "my Pictures"...           
            string sDirectory = String.Concat(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
            saveFileDialog2.InitialDirectory = Reggie.RegistryReadSoftwareKey("DefaultPath", sDirectory);
            saveFileDialog2.Filter = "Text File (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog2.Title = "Export Map as IntyBasic code...";
            saveFileDialog2.FileName = Map.FileName + ".txt";            
            if (saveFileDialog2.ShowDialog() == DialogResult.OK)
            {
                string ExportedTo = Path.GetFileName(saveFileDialog2.FileName);
                //
                TextWriter tw = new StreamWriter(saveFileDialog2.FileName);
                tw.WriteLine("'---- MAP --- " + saveFileDialog2.FileName);
                tw.WriteLine("'CONST SizeX=" + Map.SizeX.ToString() + ":CONST SizeY=" + Map.SizeY.ToString());
                tw.WriteLine("'");
                StringBuilder sb = new StringBuilder(255);
                
                sb.Append("'---- "); // comment with x data
                for (int x = 0; x < Map.SizeX; x++)
                    sb.Append("    " + x.ToString() );
                tw.WriteLine(sb);

                // combine card + bk + bg
                for (int y = 0; y < Map.SizeY; y++)
                {
                    String comma = ", ";
                    sb.Clear();
                    sb.Append("DATA ");
                    
                    for (int x = 0; x < Map.SizeX; x++)
                    {
                        int fg = ((int)Map.ColorData[x, y] & 7);   //foreground colors, 1 to 7
                        int card = (Map.GridData[x, y] * 8);
                        
                        //bg is tricky, has 1 bit in middle of it... 
                        string s= Convert.ToString((byte)Map.BackgroundData[x, y],2); //01234567
                        string s1 = new string('0', 8 - s.Length) + s;
                        string s2 = s1.Substring(4, 2) + "1" + s1.Substring(6, 2);  //45 + 1 + 67
                        int bg = (Convert.ToInt32(s2, 2))*512;

                        //comma
                        if (x == (Map.SizeX - 1)) comma = "";
                        
                        //value
                        sb.Append(string.Format("${0:X04}{1}", fg + card + bg, comma));
                    }
                    sb.Append(" ' " + y.ToString());
                    tw.WriteLine(sb);
                }                    

                tw.WriteLine("'===================end======" + ExportedTo + "=====" );
                tw.Close();                
                MessageBox.Show("OK, exported to " + ExportedTo, AppName);
            }
        }

        private string DataWriter<T>(ref TextWriter tw, ref T[,] ArrayData, int MaxX, int MaxY )
        {
            T Val1, Val2;
            uint Val3;
            int Counter1 = 0;
            StringBuilder ErrorList = new StringBuilder();
            ErrorList.Clear();

            for (int y = 0; y <= MaxY; y++)
            {
                //TODO:BUGGY!
                tw.Write("DATA ");
                for (int x = 0; x < MaxX;)  //<-- no x++ here!
                {
                    Val1 = ArrayData[x++, y];
                    Val2 = ArrayData[x++, y];
                    // 16-bit DATA
                    Val3 = (uint)(object)Val1 + ((uint)(object)Val2 * 256);
                    tw.Write(string.Format("${0:X4}", Val3));
                    if (x <= MaxX) tw.Write(",");
                    Counter1 += 2;
                }
                tw.WriteLine("\t' " + Counter1.ToString());                
            }
            return (ErrorList.ToString());
        }

        private void ButtonSet1stTile_Click(object sender, EventArgs e)
        {
            Map.StartTile = MI.Palette.SelectedBlockFG;   //Tile 0 at export
            LabelSet1stTile.Text = String.Format("Sel:{0:X}", Map.StartTile);
        }

        private void ButtonSize_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No Size yet...", AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClearScreen_Click(object sender, EventArgs e)
        {
            if (Modified)
            {
                if (MessageBox.Show("Clear all data?", AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No) return;
                if (MessageBox.Show("Are you really sure?", AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No) return;
            }

            for (int x = Map.ImageArea.x; x <= Map.ImageArea.x1; x++)
            {
                for (int y = Map.ImageArea.y; y <= Map.ImageArea.y; y++)
                {
                    Map.GridData[x, y] = Map.StartTile;
                    Map.ColorData[x, y] = MI.Palette.ColorForeground;
                    Map.BackgroundData[x, y] = MI.Palette.ColorBackground;
                }
            }
            Modified = false;
        }

        private void FMapEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Modified)
            {
                e.Cancel = (MessageBox.Show("Map was modified!\nReally Close?", AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No);
            }            
        }
                
    }
}
