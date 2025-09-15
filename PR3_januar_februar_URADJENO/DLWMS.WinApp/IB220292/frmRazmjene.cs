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

namespace DLWMS.WinApp.IB220292
{
    public partial class frmRazmjene : Form
    {
        private Student student;
        private readonly DLWMSContext db = Shared.DLWMSContext;
        List<RazmjeneIB220292> razmjene = new List<RazmjeneIB220292>();
        public frmRazmjene(Student student)
        {
            InitializeComponent();
            dgvPodaci.AutoGenerateColumns = false;
            this.student = student;
        }

        private void frmRazmjene_Load(object sender, EventArgs e)
        {
            this.Text = $"Razmjene studenata: {student}";
            cmbDrzava.DataSource = db.Drzave.ToList();
            cmbUni.DataSource = db.UniverzitetiIB220292.ToList();
            var drzava = cmbDrzava.SelectedItem as Drzava;
            cmbUniverzitet.DataSource = db.UniverzitetiIB220292.Where(x => x.Drzava == drzava).ToList();
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            razmjene = db.RazmjeneIB220292.Where(x => x.StudentId == student.Id).ToList();
            dgvPodaci.DataSource = razmjene;
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            var datumOd = dtpPocetak.Value;
            var datumDo = dtpKraj.Value;
            var uni = cmbUniverzitet.SelectedItem as UniverzitetiIB220292;

            if (validacija())
            {
                var nova = new RazmjeneIB220292
                {
                    StudentId = student.Id,
                    UniverzitetId = uni.Id,
                    Pocetak = dtpPocetak.Value,
                    Kraj = dtpKraj.Value,
                    ECTS = int.Parse(tbBrojKredita.Text),
                    Okoncana = datumDo < DateTime.Now ? true : false
                };
                db.RazmjeneIB220292.Add(nova);
                db.SaveChanges();
                UcitajPodatke();
            }
        }

        private bool validacija()
        {
            var datumOd = dtpPocetak.Value;
            var datumDo = dtpKraj.Value;
            try
            {
                int.Parse(tbBrojKredita.Text);
            }
            catch (Exception)
            {

                MessageBox.Show("Unesite broj kredita!");
            }
            if (datumDo < datumOd)
            {
                MessageBox.Show("Datum nije validan!"); return false;
            }
            bool lista = db.RazmjeneIB220292.Any(x => x.StudentId == student.Id && x.Pocetak <= datumDo && datumOd == x.Kraj);
            if (lista)
            {
                MessageBox.Show("Student je vec na razmjeni u odabranom periodu!");
                return false;
            }
            return true;
        }

        private void dgvPodaci_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var uni = cmbUniverzitet.SelectedItem as UniverzitetiIB220292;
            var drzava = cmbDrzava.SelectedItem as Drzava;
            if (e.ColumnIndex == 5)
            {
                var rez = MessageBox.Show($"Da li ste sigurni da zelite obrisati podatke o razmjeni {Environment.NewLine}{student} na {Environment.NewLine}{uni} ({drzava})", "Upit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rez == DialogResult.Yes)
                {
                    db.RazmjeneIB220292.Remove(razmjene[e.RowIndex]);
                    db.SaveChanges();
                    UcitajPodatke();
                }
                else { return; }
            }
        }

        private void btnGenerisi_Click(object sender, EventArgs e)
        {
            var uni = cmbUni.SelectedItem as UniverzitetiIB220292;
            var ects = int.Parse(tbECTS.Text);
            var brRazmjena=int.Parse(tbBrojRazmjena.Text);
            Thread t = new Thread(() => GenerisiRazmjene(uni, ects, brRazmjena));
            t.Start();
        }

        private void GenerisiRazmjene(UniverzitetiIB220292? uni, int ects, int brRazmjena)
        {
            var datum = new DateTime(2025, 1, 1);
            for (int i = 0; i < brRazmjena; i++)
            {
                Thread.Sleep(300);
                var nova = new RazmjeneIB220292
                {
                    StudentId=student.Id,
                    UniverzitetId = uni.Id,
                    Pocetak = datum,
                    Kraj=datum.AddDays(30+i+1),
                    ECTS = ects,
                    Okoncana=datum.AddDays(30+i+1)<DateTime.Now ? true : false
                };
                db.RazmjeneIB220292.Add(nova);
                db.SaveChanges();
                Action ac = () =>
                {
                    tbInfo.Text += $"{i}. razmjena za {student} na {uni} u {uni.Drzava} ({datum.ToString("dd.MM.yyyy")}-{datum.AddDays(30 + i + 1).ToString("dd.MM.yyyy")}) {Environment.NewLine}";
                    tbInfo.ScrollBars = ScrollBars.Vertical;
                    tbInfo.ScrollToCaret();
                };
                BeginInvoke(ac);
                BeginInvoke(UcitajPodatke);
            }
            MessageBox.Show("Generisanje razmjena zavrseno!");
        }
    }
}
