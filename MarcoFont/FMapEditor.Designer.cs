using System.Diagnostics;

namespace MarcoFont
{
    partial class FMapEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FMapEditor));
            this.label1 = new System.Windows.Forms.Label();
            this.GUISizeX = new System.Windows.Forms.NumericUpDown();
            this.GUISizeY = new System.Windows.Forms.NumericUpDown();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
            this.ButtonSet1stTile = new System.Windows.Forms.Button();
            this.LabelSet1stTile = new System.Windows.Forms.Label();
            this.LabelInfo = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.buttonRedo = new System.Windows.Forms.Button();
            this.buttonUndo = new System.Windows.Forms.Button();
            this.Pb = new System.Windows.Forms.PictureBox();
            this.ClearScreen = new System.Windows.Forms.Button();
            this.ButtonExport = new System.Windows.Forms.Button();
            this.ButtonRight = new System.Windows.Forms.Button();
            this.ButtonLeft = new System.Windows.Forms.Button();
            this.ButtonDown = new System.Windows.Forms.Button();
            this.ButtonUp = new System.Windows.Forms.Button();
            this.ButtonSelBottom = new System.Windows.Forms.Button();
            this.ButtonSelTop = new System.Windows.Forms.Button();
            this.ButtonRedraw = new System.Windows.Forms.Button();
            this.ButtonLoad = new System.Windows.Forms.Button();
            this.ButtonSave = new System.Windows.Forms.Button();
            this.CheckBoxLasso = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.GUISizeX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GUISizeY)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Map:";
            // 
            // GUISizeX
            // 
            this.GUISizeX.Location = new System.Drawing.Point(47, 6);
            this.GUISizeX.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.GUISizeX.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.GUISizeX.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.GUISizeX.Name = "GUISizeX";
            this.GUISizeX.Size = new System.Drawing.Size(37, 23);
            this.GUISizeX.TabIndex = 1;
            this.GUISizeX.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.GUISizeX.ValueChanged += new System.EventHandler(this.GUISizeX_ValueChanged);
            // 
            // GUISizeY
            // 
            this.GUISizeY.Location = new System.Drawing.Point(92, 6);
            this.GUISizeY.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.GUISizeY.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.GUISizeY.Name = "GUISizeY";
            this.GUISizeY.Size = new System.Drawing.Size(40, 23);
            this.GUISizeY.TabIndex = 2;
            this.GUISizeY.UseWaitCursor = true;
            this.GUISizeY.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.GUISizeY.ValueChanged += new System.EventHandler(this.GUISizeY_ValueChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // ButtonSet1stTile
            // 
            this.ButtonSet1stTile.Location = new System.Drawing.Point(191, 7);
            this.ButtonSet1stTile.Name = "ButtonSet1stTile";
            this.ButtonSet1stTile.Size = new System.Drawing.Size(35, 23);
            this.ButtonSet1stTile.TabIndex = 16;
            this.ButtonSet1stTile.Text = "set";
            this.ButtonSet1stTile.UseVisualStyleBackColor = true;
            this.ButtonSet1stTile.Click += new System.EventHandler(this.ButtonSet1stTile_Click);
            // 
            // LabelSet1stTile
            // 
            this.LabelSet1stTile.AutoSize = true;
            this.LabelSet1stTile.Location = new System.Drawing.Point(140, 11);
            this.LabelSet1stTile.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelSet1stTile.Name = "LabelSet1stTile";
            this.LabelSet1stTile.Size = new System.Drawing.Size(44, 15);
            this.LabelSet1stTile.TabIndex = 17;
            this.LabelSet1stTile.Text = "1st: 00";
            // 
            // LabelInfo
            // 
            this.LabelInfo.Location = new System.Drawing.Point(385, 10);
            this.LabelInfo.Name = "LabelInfo";
            this.LabelInfo.Size = new System.Drawing.Size(70, 14);
            this.LabelInfo.TabIndex = 19;
            this.LabelInfo.Text = "X:0 Y:0";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoScroll = true;
            this.panel1.AutoScrollMinSize = new System.Drawing.Size(8192, 8192);
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.Pb);
            this.panel1.Location = new System.Drawing.Point(12, 36);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(823, 546);
            this.panel1.TabIndex = 20;
            // 
            // buttonRedo
            // 
            this.buttonRedo.Image = ((System.Drawing.Image)(resources.GetObject("buttonRedo.Image")));
            this.buttonRedo.Location = new System.Drawing.Point(615, 7);
            this.buttonRedo.Name = "buttonRedo";
            this.buttonRedo.Size = new System.Drawing.Size(32, 23);
            this.buttonRedo.TabIndex = 23;
            this.toolTip1.SetToolTip(this.buttonRedo, "Redo");
            this.buttonRedo.UseVisualStyleBackColor = true;
            this.buttonRedo.Click += new System.EventHandler(this.buttonRedo_Click);
            // 
            // buttonUndo
            // 
            this.buttonUndo.Image = ((System.Drawing.Image)(resources.GetObject("buttonUndo.Image")));
            this.buttonUndo.Location = new System.Drawing.Point(584, 7);
            this.buttonUndo.Name = "buttonUndo";
            this.buttonUndo.Size = new System.Drawing.Size(32, 23);
            this.buttonUndo.TabIndex = 22;
            this.buttonUndo.UseVisualStyleBackColor = true;
            this.buttonUndo.Click += new System.EventHandler(this.buttonUndo_Click);
            // 
            // Pb
            // 
            this.Pb.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Pb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Pb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Pb.Location = new System.Drawing.Point(3, 3);
            this.Pb.Name = "Pb";
            this.Pb.Size = new System.Drawing.Size(8186, 8186);
            this.Pb.TabIndex = 6;
            this.Pb.TabStop = false;
            this.Pb.Paint += new System.Windows.Forms.PaintEventHandler(this.Pb_Paint);
            this.Pb.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Pb_MouseDown);
            this.Pb.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Pb_MouseMove);
            this.Pb.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Pb_MouseUp);
            // 
            // ClearScreen
            // 
            this.ClearScreen.Image = ((System.Drawing.Image)(resources.GetObject("ClearScreen.Image")));
            this.ClearScreen.Location = new System.Drawing.Point(657, 6);
            this.ClearScreen.Name = "ClearScreen";
            this.ClearScreen.Size = new System.Drawing.Size(32, 24);
            this.ClearScreen.TabIndex = 18;
            this.toolTip1.SetToolTip(this.ClearScreen, "Erase/Clear all...");
            this.ClearScreen.UseVisualStyleBackColor = true;
            this.ClearScreen.Click += new System.EventHandler(this.ClearScreen_Click);
            // 
            // ButtonExport
            // 
            this.ButtonExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ButtonExport.Image = ((System.Drawing.Image)(resources.GetObject("ButtonExport.Image")));
            this.ButtonExport.Location = new System.Drawing.Point(733, 6);
            this.ButtonExport.Name = "ButtonExport";
            this.ButtonExport.Size = new System.Drawing.Size(32, 24);
            this.ButtonExport.TabIndex = 15;
            this.toolTip1.SetToolTip(this.ButtonExport, "Export...");
            this.ButtonExport.UseVisualStyleBackColor = true;
            this.ButtonExport.Click += new System.EventHandler(this.ButtonExport_Click);
            // 
            // ButtonRight
            // 
            this.ButtonRight.Image = global::MarcoFont.Properties.IconImages.Gui_right1_16x16_4;
            this.ButtonRight.Location = new System.Drawing.Point(357, 6);
            this.ButtonRight.Name = "ButtonRight";
            this.ButtonRight.Size = new System.Drawing.Size(22, 24);
            this.ButtonRight.TabIndex = 14;
            this.ButtonRight.UseVisualStyleBackColor = true;
            this.ButtonRight.Click += new System.EventHandler(this.ButtonRight_Click);
            // 
            // ButtonLeft
            // 
            this.ButtonLeft.Image = global::MarcoFont.Properties.IconImages.Gui_left1_16x16_4;
            this.ButtonLeft.Location = new System.Drawing.Point(335, 6);
            this.ButtonLeft.Name = "ButtonLeft";
            this.ButtonLeft.Size = new System.Drawing.Size(22, 24);
            this.ButtonLeft.TabIndex = 13;
            this.ButtonLeft.UseVisualStyleBackColor = true;
            this.ButtonLeft.Click += new System.EventHandler(this.ButtonLeft_Click);
            // 
            // ButtonDown
            // 
            this.ButtonDown.Image = global::MarcoFont.Properties.IconImages.Gui_down1_16x16_4;
            this.ButtonDown.Location = new System.Drawing.Point(317, 6);
            this.ButtonDown.Name = "ButtonDown";
            this.ButtonDown.Size = new System.Drawing.Size(18, 24);
            this.ButtonDown.TabIndex = 12;
            this.ButtonDown.UseVisualStyleBackColor = true;
            this.ButtonDown.Click += new System.EventHandler(this.ButtonDown_Click);
            // 
            // ButtonUp
            // 
            this.ButtonUp.Image = ((System.Drawing.Image)(resources.GetObject("ButtonUp.Image")));
            this.ButtonUp.Location = new System.Drawing.Point(299, 6);
            this.ButtonUp.Name = "ButtonUp";
            this.ButtonUp.Size = new System.Drawing.Size(18, 24);
            this.ButtonUp.TabIndex = 11;
            this.ButtonUp.UseVisualStyleBackColor = true;
            this.ButtonUp.Click += new System.EventHandler(this.ButtonUp_Click);
            // 
            // ButtonSelBottom
            // 
            this.ButtonSelBottom.Image = ((System.Drawing.Image)(resources.GetObject("ButtonSelBottom.Image")));
            this.ButtonSelBottom.Location = new System.Drawing.Point(264, 6);
            this.ButtonSelBottom.Name = "ButtonSelBottom";
            this.ButtonSelBottom.Size = new System.Drawing.Size(30, 24);
            this.ButtonSelBottom.TabIndex = 10;
            this.ButtonSelBottom.UseVisualStyleBackColor = true;
            this.ButtonSelBottom.Click += new System.EventHandler(this.ButtonSelBottom_Click);
            // 
            // ButtonSelTop
            // 
            this.ButtonSelTop.Image = ((System.Drawing.Image)(resources.GetObject("ButtonSelTop.Image")));
            this.ButtonSelTop.Location = new System.Drawing.Point(232, 6);
            this.ButtonSelTop.Name = "ButtonSelTop";
            this.ButtonSelTop.Size = new System.Drawing.Size(33, 24);
            this.ButtonSelTop.TabIndex = 9;
            this.ButtonSelTop.UseVisualStyleBackColor = true;
            this.ButtonSelTop.Click += new System.EventHandler(this.ButtonSelTop_Click);
            // 
            // ButtonRedraw
            // 
            this.ButtonRedraw.Image = ((System.Drawing.Image)(resources.GetObject("ButtonRedraw.Image")));
            this.ButtonRedraw.Location = new System.Drawing.Point(695, 6);
            this.ButtonRedraw.Name = "ButtonRedraw";
            this.ButtonRedraw.Size = new System.Drawing.Size(32, 24);
            this.ButtonRedraw.TabIndex = 8;
            this.ButtonRedraw.UseVisualStyleBackColor = true;
            this.ButtonRedraw.Click += new System.EventHandler(this.ButtonRedraw_Click);
            // 
            // ButtonLoad
            // 
            this.ButtonLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ButtonLoad.Image = global::MarcoFont.Properties.IconImages.OpenFold2_16x16_4;
            this.ButtonLoad.Location = new System.Drawing.Point(770, 6);
            this.ButtonLoad.Name = "ButtonLoad";
            this.ButtonLoad.Size = new System.Drawing.Size(32, 24);
            this.ButtonLoad.TabIndex = 6;
            this.toolTip1.SetToolTip(this.ButtonLoad, "Open...");
            this.ButtonLoad.UseVisualStyleBackColor = true;
            this.ButtonLoad.Click += new System.EventHandler(this.ButtonLoad_Click);
            // 
            // ButtonSave
            // 
            this.ButtonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ButtonSave.Image = global::MarcoFont.Properties.IconImages.disk_16x16_4;
            this.ButtonSave.Location = new System.Drawing.Point(808, 6);
            this.ButtonSave.Name = "ButtonSave";
            this.ButtonSave.Size = new System.Drawing.Size(32, 24);
            this.ButtonSave.TabIndex = 5;
            this.toolTip1.SetToolTip(this.ButtonSave, "Save");
            this.ButtonSave.UseVisualStyleBackColor = true;
            this.ButtonSave.Click += new System.EventHandler(this.ButtonSave_Click);
            // 
            // CheckBoxLasso
            // 
            this.CheckBoxLasso.Appearance = System.Windows.Forms.Appearance.Button;
            this.CheckBoxLasso.AutoSize = true;
            this.CheckBoxLasso.Image = ((System.Drawing.Image)(resources.GetObject("CheckBoxLasso.Image")));
            this.CheckBoxLasso.Location = new System.Drawing.Point(461, 7);
            this.CheckBoxLasso.Name = "CheckBoxLasso";
            this.CheckBoxLasso.Size = new System.Drawing.Size(22, 22);
            this.CheckBoxLasso.TabIndex = 24;
            this.CheckBoxLasso.UseVisualStyleBackColor = true;
            this.CheckBoxLasso.CheckedChanged += new System.EventHandler(this.CheckBoxLasso_CheckedChanged);
            // 
            // FMapEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 594);
            this.Controls.Add(this.CheckBoxLasso);
            this.Controls.Add(this.buttonRedo);
            this.Controls.Add(this.buttonUndo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.LabelInfo);
            this.Controls.Add(this.ClearScreen);
            this.Controls.Add(this.LabelSet1stTile);
            this.Controls.Add(this.ButtonSet1stTile);
            this.Controls.Add(this.ButtonExport);
            this.Controls.Add(this.ButtonRight);
            this.Controls.Add(this.ButtonLeft);
            this.Controls.Add(this.ButtonDown);
            this.Controls.Add(this.ButtonUp);
            this.Controls.Add(this.ButtonSelBottom);
            this.Controls.Add(this.ButtonSelTop);
            this.Controls.Add(this.ButtonRedraw);
            this.Controls.Add(this.ButtonLoad);
            this.Controls.Add(this.ButtonSave);
            this.Controls.Add(this.GUISizeY);
            this.Controls.Add(this.GUISizeX);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FMapEditor";
            this.Text = "Map Editor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FMapEditor_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.GUISizeX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GUISizeY)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown GUISizeX;
        private System.Windows.Forms.NumericUpDown GUISizeY;
        private System.Windows.Forms.Button ButtonSave;
        private System.Windows.Forms.Button ButtonLoad;
        private System.Windows.Forms.Button ButtonRedraw;
        private System.Windows.Forms.Button ButtonSelTop;
        private System.Windows.Forms.Button ButtonSelBottom;
        private System.Windows.Forms.Button ButtonUp;
        private System.Windows.Forms.Button ButtonDown;
        private System.Windows.Forms.Button ButtonLeft;
        private System.Windows.Forms.Button ButtonRight;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button ButtonExport;
        private System.Windows.Forms.SaveFileDialog saveFileDialog2;
        private System.Windows.Forms.Button ButtonSet1stTile;
        private System.Windows.Forms.Label LabelSet1stTile;
        private System.Windows.Forms.Button ClearScreen;
        private System.Windows.Forms.Label LabelInfo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox Pb;
        private System.Windows.Forms.Button buttonUndo;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button buttonRedo;
        private System.Windows.Forms.CheckBox CheckBoxLasso;
    }
}