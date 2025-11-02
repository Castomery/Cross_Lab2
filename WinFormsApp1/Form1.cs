namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        MyButton myBtn;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            myBtn = new MyButton("Click me", new Rectangle(50, 50, 120, 40));
            myBtn.OnClick += () => MessageBox.Show("Натиснуто!");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            myBtn.Draw(e.Graphics);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            myBtn.HandleMouseMove(e.X, e.Y);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            myBtn.HandleMouseDown(e.X, e.Y);
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            myBtn.HandleMouseUp(e.X, e.Y);
            Invalidate();
        }
    }
}
