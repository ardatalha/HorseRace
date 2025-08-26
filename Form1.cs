namespace atyarisi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Yeniden baþla butonu ekle ve yarýþý yeniden baþlat
        //Turlarý saydýr
        //Gerçek gif resimleri bul
        int birinciatsolauzaklik, ikinciatsolauzaklik, ucuncuatsolauzaklik;
        Random rastgele = new Random();
        private void Form1_Load(object sender, EventArgs e)
        {
            birinciatsolauzaklik = pictureBox1.Left;
            ikinciatsolauzaklik = pictureBox2.Left;
            ucuncuatsolauzaklik = pictureBox3.Left;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            label6.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            pictureBox1.Left = birinciatsolauzaklik;
            pictureBox2.Left = ikinciatsolauzaklik;
            pictureBox3.Left = ucuncuatsolauzaklik;
            label7.Text = "0";
            label6.Text = "";

        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            int sure = Convert.ToInt32(label7.Text);//Süreyi milisaniye olarak tutuyor 10 milisaniye = 1 saniye
            sure++;
            label7.Text = sure.ToString();

            int birinciatingenisligi = pictureBox1.Width;
            int ikinciatingenisligi = pictureBox2.Width;
            int ucuncuatingenisligi = pictureBox3.Width;

            int bitisuzaklýgý = label5.Left;

            pictureBox1.Left = pictureBox1.Left + rastgele.Next(5, 20);
            pictureBox2.Left = pictureBox2.Left + rastgele.Next(5, 20);
            pictureBox3.Left = pictureBox3.Left + rastgele.Next(5, 20);

            if (pictureBox1.Left > pictureBox2.Left + 5 && pictureBox1.Left > pictureBox3.Left + 5)
            {
                label6.Text = "1 numaralý at yarýþý önde götürüyor.";
            }
            if (pictureBox2.Left > pictureBox1.Left + 5 && pictureBox2.Left > pictureBox3.Left + 5)
            {
                label6.Text = "2 numaralý at iyi bir atakla yarýþda öne geçti.";
            }
            if (pictureBox3.Left > pictureBox1.Left + 5 && pictureBox3.Left > pictureBox2.Left + 5)
            {
                label6.Text = "3 numaralý at liderliði ele geçirdi.";
            }

            //            if(pictureBox1.Left && pictureBox2.Left && pictureBox3.Left)


            if (birinciatingenisligi + pictureBox1.Left >= bitisuzaklýgý)
            {
                timer1.Enabled = false;
                label6.Text = "1 numaralý at yarýþý kazandý!!!";
                MessageBox.Show("Yarýþ Tamamlandý.");
            }
            if (ikinciatingenisligi + pictureBox2.Left >= bitisuzaklýgý)
            {
                timer1.Enabled = false;
                label6.Text = "2 numaralý at yarýþý kazandý!!!";
                MessageBox.Show("Yarýþ Tamamlandý.");
            }
            if (ucuncuatingenisligi + pictureBox3.Left >= bitisuzaklýgý)
            {
                timer1.Enabled = false;
                label6.Text = "3 numaralý at yarýþý kazandý!!!";
                MessageBox.Show("Yarýþ Tamamlandý.");
            }
        }

        
    }
}
