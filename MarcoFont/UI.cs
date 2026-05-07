using System;
using System.Drawing;
using System.Windows.Forms;

namespace MarcoFont
{
    internal class UI
    {
        public bool active = false;
        public Point from = new Point(0, 0);    //xDestOrigin,yDestOrigin
        public Point to = new Point(0, 0);      //xUndoMax,y2
        public Rectangle rect = new Rectangle(0, 0, 0, 0); //same
        public Brush brush = new SolidBrush(Color.FromArgb(128, 70, 140, 220));
        public PictureBox pictureBox = new PictureBox();    // image preview
        //        
        public int x1 = 0, y1 = 0;      //
        public int MaxColumns = 1, MaxRows = 1;
        //
        private int[,] GridUndo;
        private MI.Colors[,] ColorUndo;
        private MI.Colors[,] BackgroundUndo;

        // Create new grid data with GRID coordinates

        private void Data_Alloc(int MaxColumns, int MaxRows)
        {
            if (GridUndo == null) GridUndo = new int[MaxColumns, MaxRows];
            if (ColorUndo == null) ColorUndo = new MI.Colors[MaxColumns, MaxRows];
            if (BackgroundUndo == null) BackgroundUndo = new MI.Colors[MaxColumns, MaxRows];
        }

        public void Data_Init(int[,] GridSource, MI.Colors[,] ColorSource, MI.Colors[,] BackgroundSource)
        {   //clone from Source to Undo
            int MaxColumns = GridSource.GetLength(0); this.MaxColumns = MaxColumns;
            int MaxRows = GridSource.GetLength(1); this.MaxRows = MaxRows;
            // allocate
            Data_Alloc(MaxColumns, MaxRows);
            //copy data
            int CopySize = MaxColumns * MaxRows;
            Array.Copy(GridSource, GridUndo, CopySize);
            Array.Copy(ColorSource, ColorUndo, CopySize);
            Array.Copy(BackgroundSource, BackgroundUndo, CopySize);
        }

        public void Data_Undo(int[,] GridSource, MI.Colors[,] ColorSource, MI.Colors[,] BackgroundSource)
        {
            int MaxColumns = GridSource.GetLength(0); this.MaxColumns = MaxColumns;
            int MaxRows = GridSource.GetLength(1); this.MaxRows = MaxRows;
            // allocate
            Data_Alloc(MaxColumns, MaxRows);
            //copy data
            int CopySize = MaxColumns * MaxRows;
            Array.Copy(GridUndo,GridSource, CopySize);
            Array.Copy(ColorUndo,ColorSource, CopySize);
            Array.Copy(BackgroundUndo, BackgroundSource, CopySize);
        }

        public void CopyPasteData(int xDestOrigin, int yDestOrigin, 
                            int[,] DestGrid, MI.Colors[,] DestFGdata, MI.Colors[,] DestBKdata, 
                            bool PasteBK=true, int BKvalue = 0)
        {
            //paste data
            int xUndo, yUndo, xDest, yDest;
            bool PasteIt = false;             //default, if PasteBK is false
            //
            int xUndoMax = GridUndo.GetLength(0); //GetUpperBound
            int yUndoMax = GridUndo.GetLength(1);
            Data_Alloc(xUndoMax, yUndoMax);

            //---------------------------            
            yDest = yDestOrigin;    //xDest = xDestOrigin;
            yUndo = 0;              //xUndo = 0;
            //----------------------------
            do            
            {
                xUndo = 0;
                xDest = xDestOrigin;
                do
                {
                    if (PasteBK) PasteIt = (DestGrid[xDest, yDest] == BKvalue);
                    if (PasteIt)
                    {
                        DestGrid[xDest, yDest] = GridUndo[xUndo, yUndo];
                        DestFGdata[xDest, yDest] = ColorUndo[xUndo, yUndo];
                        DestBKdata[xDest, yDest] = BackgroundUndo[xUndo, yUndo];
                    }
                } while (++xUndo <= xUndoMax);
            } while (++yUndo<= yUndoMax);
        }
        private void NewColorsArray(MI.Colors[,] ColorArray, int MaxColumns, int MaxRows)
        {
            ColorArray = new MI.Colors[MaxColumns+1, MaxRows+1];
        }
        private void NewMapArray(int[,] DataArray, int MaxColumns, int MaxRows)
        {
            DataArray = new int[MaxColumns+1, MaxRows+1];
        }
                
    }

}
