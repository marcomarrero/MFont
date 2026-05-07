using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarcoFont
{
    public partial class FPopUp : Form
    {
        public int timerCounter;
        public FPopUp(string msg = "invalid value", int timerseconds = 5, int x = 0, int y = 0)
        {
            InitializeComponent();
            timerCounter = timerseconds;
            info.Text = msg;
            if (x == 0 && y == 0)
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(Cursor.Position.X + 32, Cursor.Position.Y + 32);
            }
            else
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(x, y);
            }
            this.Show();
        }

        private void FPopUp_Load(object sender, EventArgs e)
        {
            //
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            timerCounter--;
            if (timerCounter == 0)
            {
                this.Close();
            }
        }
    }
}
