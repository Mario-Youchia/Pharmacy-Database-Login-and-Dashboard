using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms.VisualStyles;
using System;

namespace DateTimePickerWithBackColor
{
    class Date_Time_Picker : DateTimePicker
    {
        private Color backColor = Color.White;
        private Brush fontColor = Brushes.Gray;

        public Date_Time_Picker() => SetStyle(ControlStyles.UserPaint, true);

        [Browsable(false)]
        public override Color BackColor { get { return backColor; } set { backColor = value; } }

        [Browsable(false)]
        public Brush FontColor { get { return fontColor; } set { fontColor = value; } }

        protected override void OnPaint(PaintEventArgs e)
        {
            CreateGraphics().FillRectangle(new SolidBrush(BackColor), 0, 0, ClientRectangle.Width, ClientRectangle.Height);
            CreateGraphics().DrawString(Text, Font, FontColor, 0, 2);
            ComboBoxRenderer.DrawDropDownButton(CreateGraphics(), new Rectangle(ClientRectangle.Width - 35, 0, 35, ClientRectangle.Height),
                ComboBoxState.Normal);
        }
        protected override void OnValueChanged(EventArgs eventargs)
        {
            FontColor = Brushes.Black;
        }
    }
}