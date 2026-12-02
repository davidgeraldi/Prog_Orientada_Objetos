using System;
using System.Drawing;
using System.Windows.Forms;

namespace me_namora
{
    public partial class Form1 : Form
    {
        private const int BoundaryPadding = 20;
        private const int MouseSafetyMargin = 60;
        private readonly Random _random;

        public Form1()
        {
            InitializeComponent();
            _random = new Random();
        }

        private void buttonYes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Eu sabia! Agora você é oficialmente o amor da minha vida!", "Eu te amo!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonNo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("impossível...", "Resposta", MessageBoxButtons.OK, MessageBoxIcon.Question);
        }

        private void buttonNo_MouseEnter(object sender, EventArgs e)
        {
            RepositionNoButton();
        }

        private void buttonNo_MouseMove(object sender, MouseEventArgs e)
        {
            RepositionNoButton();
        }

        private void RepositionNoButton()
        {
            int maxX = ClientSize.Width - buttonNo.Width - BoundaryPadding;
            int maxY = ClientSize.Height - buttonNo.Height - BoundaryPadding;

            if (maxX <= BoundaryPadding || maxY <= BoundaryPadding)
            {
                return;
            }

            Point mousePos = PointToClient(Cursor.Position);
            Rectangle mouseAvoidZone = new Rectangle(
                mousePos.X - MouseSafetyMargin,
                mousePos.Y - MouseSafetyMargin,
                MouseSafetyMargin * 2,
                MouseSafetyMargin * 2
            );

            int newX = buttonNo.Location.X;
            int newY = buttonNo.Location.Y;
            int attempts = 0;

            while (attempts < 30)
            {
                int candidateX = _random.Next(BoundaryPadding, maxX);
                int candidateY = _random.Next(BoundaryPadding, maxY);
                Rectangle candidateRect = new Rectangle(candidateX, candidateY, buttonNo.Width, buttonNo.Height);

                bool overlapsMouse = candidateRect.IntersectsWith(mouseAvoidZone);
                bool overlapsYes = candidateRect.IntersectsWith(buttonYes.Bounds);
                bool overlapsTitle = candidateRect.IntersectsWith(labelTitle.Bounds);

                if (!overlapsMouse && !overlapsYes && !overlapsTitle)
                {
                    newX = candidateX;
                    newY = candidateY;
                    break;
                }

                attempts++;
            }

            if (attempts >= 30)
            {
                newX = (mousePos.X < ClientSize.Width / 2) ? maxX : BoundaryPadding;
                newY = (mousePos.Y < ClientSize.Height / 2) ? maxY : BoundaryPadding;
            }

            buttonNo.Location = new Point(newX, newY);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
