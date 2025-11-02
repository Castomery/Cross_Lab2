using System;
using System.Drawing;

namespace WinFormsApp1
{
    internal class MyButton
    {
        public Rectangle Bounds;
        public string Text;
        public bool Hovered = false;
        public bool Pressed = false;

        public event Action? OnClick;

        public MyButton(string text, Rectangle rect)
        {
            Text = text;
            Bounds = rect;
        }

        public void Draw(Graphics g)
        {
            Color fill = Pressed ? Color.Gray : Hovered ? Color.Silver : Color.LightGray;
            using (Brush b = new SolidBrush(fill))
                g.FillRectangle(b, Bounds);

            using (Pen p = new Pen(Color.Black, 2))
                g.DrawRectangle(p, Bounds);

            SizeF textSize = g.MeasureString(Text, SystemFonts.DefaultFont);
            g.DrawString(Text, SystemFonts.DefaultFont, Brushes.Black,
                Bounds.X + (Bounds.Width - textSize.Width) / 2,
                Bounds.Y + (Bounds.Height - textSize.Height) / 2);
        }

        public void HandleMouseMove(int x, int y)
        {
            Hovered = Bounds.Contains(x, y);
        }

        public void HandleMouseDown(int x, int y)
        {
            if (Bounds.Contains(x, y))
                Pressed = true;
        }

        public void HandleMouseUp(int x, int y)
        {
            if (Pressed && Bounds.Contains(x, y))
                OnClick?.Invoke();

            Pressed = false;
        }
    }
}
