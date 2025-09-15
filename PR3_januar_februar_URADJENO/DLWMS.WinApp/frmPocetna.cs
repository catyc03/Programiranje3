using DLWMS.Infrastructure;
using DLWMS.WinApp.februar;
using DLWMS.WinApp.IB220292;
using DLWMS.WinApp.Izvjestaji;

namespace DLWMS.WinApp
{
    public partial class frmPocetna : Form
    {
        DLWMSContext db = new DLWMSContext();
        public frmPocetna()
        {
            InitializeComponent();
        }

        private void frmPocetna_Load(object sender, EventArgs e)
        {
            lblKonekcijaInfo.Text = $"Broj studenata u bazi -> {db.Studenti.Count()}";
        }

        private void btnIzvjestaj_Click(object sender, EventArgs e)
        {
            new frmIzvjestaji().Show();
        }

        private void btnJanuar_Click(object sender, EventArgs e)
        {
            new frmPretraga().ShowDialog();
        }

        private void btnFebruar_Click(object sender, EventArgs e)
        {
            new frmPretragaFeb().ShowDialog();
        }
    }
}
