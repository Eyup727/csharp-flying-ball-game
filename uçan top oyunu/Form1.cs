namespace uçan_top_oyunu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int yerX = 6, yerY = 6, can = 3;

        private void CarpmaOlayı()
        {
            //label2 carpma
            if (ball.Top <= label2.Bottom)
                yerY = yerY * -1;
            //kontrole carpma olayı
            if (ball.Bottom >= kontrol.Top && ball.Left >= kontrol.Left && ball.Right <= kontrol.Right)
            {
                yerY = yerY * -1;
                TopHiziArtir(); // Topun hızını artır
            }

            //sag kenara carpma olayı
            else if (ball.Left >= label4.Left)
                yerX = yerX * -1;
            // sol kenara carpma olayı 
            else if (ball.Left <= label1.Right)
                yerX = yerX * -1;
        }

        private void TopHiziArtir()
        {
            // Topun hızını artırır
            yerX += yerX > 0 ? 2: -2;
            yerY += yerY > 0 ? 2: -2;
        }

        private void YanmaOlayı(object sender, EventArgs e)
        {
            if (ball.Top >= label4.Bottom)
            {
                if (can > 0)
                {
                    timer1.Stop();
                    can--;
                    RenkDegistir(); // Çöp adamın rengini değiştir
                    MessageBox.Show("Yandınız! Kalan Can => " + can.ToString());
                    Form1_Load(sender, e); ;
                }
                if (can == 0)
                {
                    timer1.Stop();
                    RenkDegistir(); // Çöp adam kırmızı olur
                    MessageBox.Show("Oyun Bitti", "", MessageBoxButtons.OK);
                }
            }
            label3.Text = can.ToString();
        }

        private void RenkDegistir()
        {
            // Çöp adamın rengi can değerine göre değişir
            if (can == 3 || can == 2)
                pictureBox1.BackColor = Color.Green; // Yeşil
            else if (can == 1)
                pictureBox1.BackColor = Color.Yellow; // Sarı
            else if (can == 0)
                pictureBox1.BackColor = Color.Red; // Kırmızı
        }

        private void topbasa()
        {
            ball.Location = new Point(384, 213);
        }
        private void kontrol_MouseMove(object sender, MouseEventArgs e)
        {
            int yeniX = kontrol.Left + e.X - (kontrol.Width / 2);
            kontrol.Left = Math.Clamp(yeniX, label1.Right, label4.Left - kontrol.Width);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            YanmaOlayı(sender, e);
            CarpmaOlayı();
            ball.Location = new Point(ball.Location.X + yerX, ball.Location.Y + yerY);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            topbasa();
            timer1.Enabled = true;
            RenkDegistir(); // Oyunu başlatırken çöp adamın rengini ayarla
        }

    }
}
