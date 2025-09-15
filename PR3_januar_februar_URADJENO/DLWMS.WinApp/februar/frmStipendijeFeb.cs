using DLWMS.Data;
using DLWMS.Data.IB220292;
using DLWMS.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLWMS.WinApp.februar
{
    public partial class frmStipendijeFeb : Form
    {
        List<StipendijeGodineIB220292> stipendijeGodine = new List<StipendijeGodineIB220292>();
        private readonly DLWMSContext db = Shared2.DLWMSContext;
        public frmStipendijeFeb()
        {
            InitializeComponent();
            dgvPodaci.AutoGenerateColumns = false;
        }

        private void frmStipendijeFeb_Load(object sender, EventArgs e)
        {
            cmbGodina.SelectedIndex = 0;
            cmbStipendija.DataSource = db.StipendijeIB220292.ToList();
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            stipendijeGodine = db.StipendijeGodineIB220292.ToList();
            dgvPodaci.DataSource = stipendijeGodine;

            foreach (DataGridViewRow row in dgvPodaci.Rows)
            {
                {
                    int godina = Convert.ToInt32(row.Cells["Godina"].Value);
                    decimal iznos = Convert.ToDecimal(row.Cells["Iznos"].Value);
                    int mjeseci = (godina == DateTime.Now.Year) ? DateTime.Now.Month : 12;
                    row.Cells["Ukupno"].Value = iznos * mjeseci;
                    row.Cells["Aktivna"].Value = true;
                }
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            var stipendija = cmbStipendija.SelectedItem as StipendijeIB220292;
            if (validacija())
            {
                var nova = new StipendijeGodineIB220292
                {
                    Godina = int.Parse(cmbGodina.Text),
                    Iznos = int.Parse(tbIznos.Text),
                    Stipendija = stipendija
                };
                db.StipendijeGodineIB220292.Add(nova);
                db.SaveChanges();
                UcitajPodatke();
            }
        }

        private bool validacija()
        {
            int godina = int.Parse(cmbGodina.Text);
            var stipendija = cmbStipendija.SelectedItem as StipendijeIB220292;
            var lista = db.StipendijeGodineIB220292.Where(x => x.Godina == godina && x.StipendijaId == stipendija.Id).ToList();
            try
            {
                int km = int.Parse(tbIznos.Text);
            }
            catch (Exception)
            {

                MessageBox.Show("Unesite iznos kredita!");
                return false;
            }
            if (lista.Count > 0)
            {
                MessageBox.Show("Stipendija za izabranu godinu već postoji!");
            }
            return true;
        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {
            if (dgvPodaci.SelectedRows.Count == 0)
            {
                MessageBox.Show("Odaberite stipendiju iz liste!","Greska", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var odabraniRed=dgvPodaci.SelectedRows[0];
            var stipGodina=(StipendijeGodineIB220292)odabraniRed.DataBoundItem;
            var studenti= db.Studenti.ToList();
            Thread t = new Thread(() => GenerisiStipendije(studenti, stipGodina));
            t.Start();
        }

        private void GenerisiStipendije(List<Student> studenti, StipendijeGodineIB220292 stipGodina)
        {
            for (int i = 0; i < studenti.Count; i++)
            {
                Thread.Sleep(300);
                var student = studenti[i];
                if (!postojiStipenidja(student, stipGodina))
                {
                    var nova = new StudentiStipendijeIB220292
                    {
                        StudentId = student.Id,
                        StipendijaGodinaId = stipGodina.Id,
                    };
                    Action ac = () =>{
                        tbInfo.Text += $"{i+1}. {stipGodina.Stipendija.Naziv} u iznosu od {stipGodina.Iznos} dodata {student}{Environment.NewLine}";
                        tbInfo.ScrollToCaret();
                        tbInfo.ScrollBars = ScrollBars.Vertical;
                    };
                    BeginInvoke(ac);
                    BeginInvoke(UcitajPodatke);
                    db.SaveChanges();
                }
            }
            MessageBox.Show("Generisanje stipendija završeno!", "Obavijest", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private bool postojiStipenidja(Student student, StipendijeGodineIB220292 stipGodina)
        {
           var lista=db.StudentiStipendijeIB220292.Where(x => x.StudentId == student.Id && x.StipendijaGodinaId == stipGodina.Id).ToList();
            if(lista.Count > 0)
            {
                return true;
            }
            return false;
        }
    }
}
