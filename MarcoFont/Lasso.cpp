using System.Drawing;

namespace MarcoFont
{
	public class Lasso
	{
		public bool active = false;
		public Point from = new Point(0, 0);
		public Point to = new Point(0, 0);
		public Rectangle rect = new Rectangle(0, 0, 0, 0);
		public Brush brush = new SolidBrush(Color.FromArgb(128, 70, 140, 220));
	}
}