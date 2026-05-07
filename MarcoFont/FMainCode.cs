using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using PicExplorer;
using System.IO;

namespace MarcoFont
{
    partial class FMain : Form
    {
        

        private void InitializeComponent()
        {
            this.SizeX = new System.Windows.Forms.NumericUpDown();
            this.SizeY = new System.Windows.Forms.NumericUpDown();            
            this.panel1 = new System.Windows.Forms.Panel();
            this.pb1 = new System.Windows.Forms.PictureBox();
            this.preview = new System.Windows.Forms.PictureBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();            
            ((System.ComponentModel.ISupportInitialize)(this.SizeX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SizeY)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // SizeX
            // 
            this.SizeX.Location = new System.Drawing.Point(12, 12);
            this.SizeX.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.SizeX.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.SizeX.Name = "SizeX";
            this.SizeX.Size = new System.Drawing.Size(57, 21);
            this.SizeX.TabIndex = 0;
            this.SizeX.ThousandsSeparator = true;
            this.SizeX.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // SizeY
            // 
            this.SizeY.Location = new System.Drawing.Point(75, 12);
            this.SizeY.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.SizeY.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.SizeY.Name = "SizeY";
            this.SizeY.Size = new System.Drawing.Size(57, 21);
            this.SizeY.TabIndex = 1;
            this.SizeY.ThousandsSeparator = true;
            this.SizeY.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(271, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "X:0 Y:0";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.pb1);
            this.panel1.Location = new System.Drawing.Point(12, 39);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(811, 424);
            this.panel1.TabIndex = 3;
            // 
            // pb1
            // 
            this.pb1.Location = new System.Drawing.Point(0, 0);
            this.pb1.Margin = new System.Windows.Forms.Padding(0);
            this.pb1.Name = "pb1";
            this.pb1.Size = new System.Drawing.Size(32, 32);
            this.pb1.TabIndex = 0;
            this.pb1.TabStop = false;
            // 
            // preview
            // 
            this.preview.Location = new System.Drawing.Point(236, 3);
            this.preview.Margin = new System.Windows.Forms.Padding(0);
            this.preview.Name = "preview";
            this.preview.Size = new System.Drawing.Size(32, 32);
            this.preview.TabIndex = 4;
            this.preview.TabStop = false;
            // 
            // buttonSave
            // 
            this.buttonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSave.Location = new System.Drawing.Point(779, 2);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(44, 34);
            this.buttonSave.TabIndex = 5;
            this.buttonSave.Text = "&Save";
            this.buttonSave.UseVisualStyleBackColor = true;
            // 
            // buttonLoad
            // 
            this.buttonLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLoad.Location = new System.Drawing.Point(729, 2);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(44, 34);
            this.buttonLoad.TabIndex = 6;
            this.buttonLoad.Text = "&Load";
            this.buttonLoad.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(172, 10);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(57, 21);
            this.numericUpDown1.TabIndex = 7;
            this.numericUpDown1.ThousandsSeparator = true;
            this.numericUpDown1.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(139, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Tile:";
            // 
            // FMain
            // 
            this.ClientSize = new System.Drawing.Size(835, 475);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.buttonLoad);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.preview);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SizeY);
            this.Controls.Add(this.SizeX);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FMain";
            this.Text = "Map editor";
            ((System.ComponentModel.ISupportInitialize)(this.SizeX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SizeY)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private NumericUpDown SizeX;
        private NumericUpDown SizeY;
        private Label label1;
        private Panel panel1;
        private PictureBox pb1;
        private PictureBox preview;
        private Button buttonSave;
        private Button buttonLoad;
        private NumericUpDown numericUpDown1;
        private Label label2;
    }
}
