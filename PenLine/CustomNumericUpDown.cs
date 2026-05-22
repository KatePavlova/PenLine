using System;
using System.Windows.Forms;

namespace PenLine
{
    public class CustomNumericUpDown : NumericUpDown
    {

        public CustomNumericUpDown()
        {
            InterceptArrowKeys = false;
        }


        protected override void OnMouseWheel(MouseEventArgs e)
        {
            
        }

        
    }
}
