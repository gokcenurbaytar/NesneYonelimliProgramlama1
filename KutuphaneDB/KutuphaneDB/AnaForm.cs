using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneDB
{
    public partial class AnaForm : Form
    {
        private Button btnKitap;
        private Button btnUye;
        private Button btnOdunc;
        private Button btnRapor;

        public AnaForm()
        {
            InitializeComponent();
            TasarimiOlustur();
        }

        private void TasarimiOlustur()
        {
            this.Text = "Kütüphane Otomasyonu - Ana Menü";
            this.Size = new Size(400, 340);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            btnKitap = new Button { Text = "Kitap İşlemleri", Location = new Point(90, 35), Size = new Size(200, 45) };
            btnUye = new Button { Text = "Üye İşlemleri", Location = new Point(90, 95), Size = new Size(200, 45) };
            btnOdunc = new Button { Text = "Ödünç İşlemleri", Location = new Point(90, 155), Size = new Size(200, 45) };
            btnRapor = new Button { Text = "Raporlar", Location = new Point(90, 215), Size = new Size(200, 45) };

            btnKitap.Click += btnKitap_Click;
            btnUye.Click += btnUye_Click;
            btnOdunc.Click += btnOdunc_Click;
            btnRapor.Click += btnRapor_Click;

            this.Controls.AddRange(new Control[] { btnKitap, btnUye, btnOdunc, btnRapor });
        }

        private void btnKitap_Click(object sender, EventArgs e)
        {
            new KitapForm().ShowDialog();
        }

        private void btnUye_Click(object sender, EventArgs e)
        {
            new UyeForm().ShowDialog();
        }

        private void btnOdunc_Click(object sender, EventArgs e)
        {
            new OduncForm().ShowDialog();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            new RaporForm().ShowDialog();
        }
    }
}