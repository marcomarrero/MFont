using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MarcoFont
{
    public partial class FPalette : Form
    {
        //colorARGB = bmSource.GetPixel(m.x1, m.y).ToArgb();

        public FPalette()
        {
            InitializeComponent();
        }

        private void FPalette_Load(object sender, EventArgs e)
        {
            MI.Palette.PBox = pbPaint;
            MI.Palette.PBox2 = pbErase;
        }

        public void SetInitialDrawShape()
        {            
            pbPaint.Image = pb0.Image;  //default draw and erase...
            pbErase.Image = pb0.Image;
        }

        /// <summary>
        /// Adds a PictureBoxes onto a grid, wraps every 16 blocks.
        /// Uses prior PictureBox as reference control. Also adds a Tag and Click event
        /// </summary>
        /// <returns></returns>
        public PictureBox AddNewPictureBox()
        {
            MI.Palette.Blocks++;
            MI.Palette.LastBlock++;
            
            //Determine where the box will be located
            if (MI.Palette.Blocks == 1)   //1st one always exist, just return it
            {
                MI.Palette.BlockList.Add(pb0);
                pb0.SizeMode = PictureBoxSizeMode.Zoom;
                return pb0;
            }

            PictureBox p = MI.Palette.BlockList[MI.Palette.BlockList.Count-1];
            int x, y, width, height;
            //it it wrapped, go below...
            if (MI.Palette.LastBlock >16)
            {
                MI.Palette.LastBlock = 1;
                x = pb0.Left;
                y = p.Top + p.Height + 1;                
            } else
            {
                x = p.Left + p.Width + 2;
                y = p.Top;
            }
            width = p.Width;
            height = p.Height;

            PictureBox Pic = new PictureBox
            {
                Left = x,
                Top = y,
                Width = width,
                Height = height,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = true,
                Tag = MI.Palette.Blocks - 1,                
            };
            //Pic.Click += pb0_Click;
            Pic.MouseClick += PB0_MouseClick;
            
            panel1.Controls.Add(Pic);
            MI.Palette.BlockList.Add(Pic);
            return Pic;
        }

        /// <summary>
        /// Clicked a GRAM shape, copy, reoclor and paste into pbPaint or pbErase controls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PB0_MouseClick(object sender, MouseEventArgs e)
        {
            PictureBox pbSource = (PictureBox)sender;
            int pb_cardvalue;
            try
            {
                pb_cardvalue = (int)pbSource.Tag;
            } catch { 
                pb_cardvalue = 0;
            }
            
            if (e.Button == MouseButtons.Left )
            {                
                MI.Palette.SelectedBlockFG = pb_cardvalue;
                RecolorSelection(true, false);
                lbTile.Text = pb_cardvalue.ToString();

            } else if (e.Button == MouseButtons.Right)
            {
                MI.Palette.SelectedBlockBK = pb_cardvalue;
                RecolorSelection(false, true);               
                lbTile2.Text = pb_cardvalue.ToString();
            }
        }

        // Recolors selected FG/BK with selected palette
        private void RecolorSelection(bool ModFG, bool ModBK )
        {
            var fg = MI.Palette.ColorForeground;
            var bg = MI.Palette.ColorBackground;
            if (ModFG )
            {
                PictureBox pbRecolor = BMP.Recolor(MI.Palette.SelectedBlockFG, fg, bg);
                pbPaint.Image = pbRecolor.Image;
            }
            if (ModBK)
            {
                PictureBox pbRecolor = BMP.Recolor(MI.Palette.SelectedBlockBK, fg, bg);
                pbErase.Image = pbRecolor.Image;
            }
        }

        /// <summary>
        /// Clicked a palette color, copy PictureBox correspoding box to PbFore or PbBack objects 
        /// </summary>
        private void PBPalette15_MouseClick(object sender, MouseEventArgs e)
        {
            PictureBox p = (PictureBox)sender;

            //numeric value is rightmost 2 chars
            bool ReColorify = false;
            string ValueText = p.Name.Substring(p.Name.Length - 2, 2);
            int.TryParse(ValueText, out int Value);
            if (e.Button == MouseButtons.Left)
            {
                //--Foreground-----picturebox image.... pbBack,pbFore. Only colors 1 to 7
                if (Value < 8)
                {
                    pbFore.Image = p.Image;
                    MI.Palette.ColorForeground = (MI.Colors)Value;
                    ReColorify = true;
                }
                else //invalid foreground color, ignore
                {
                    FPopUp hint = new FPopUp("Only colors 0-7 can be used as foreground.");
                }    
            } 
            else if (e.Button == MouseButtons.Right)
            {
                //---Background----
                pbBack.Image = p.Image;                
                MI.Palette.ColorBackground = (MI.Colors)Value;
                ReColorify = true;
            }

            //recolor?
            if (ReColorify)
            {
                RecolorSelection(true, true);
            }
        }

    }
}
