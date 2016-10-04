using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace ProgressBar
{
    public partial class ProgressControl : UserControl
    {
        public ProgressControl()
        {
            InitializeComponent();
        }
        protected Color barcolor = SystemColors.Highlight;

        public override Color ForeColor
        {
            get
            {
                return barcolor;
            }
            set
            {
                barcolor = value;
                this.Invalidate();
            }
        }
        protected float percent = 0.0f;
        public float Value
        {
            get
            {
                return percent;
            }
            set
            {
                // constrain value to between
                // 0 and 100
                if (value < 0) value = 0;
                if (value > 100) value = 100;
                percent = value;
                this.Invalidate();
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Brush b = new SolidBrush(Color.Red);

            // calculate width of progress bar filler in pixels
            int width = (int)(((percent / 100) * this.Width));

            // draw the progress bar
            e.Graphics.FillRectangle(b, 0, 0, width, this.Height);

            b.Dispose();
        }
    }
}
