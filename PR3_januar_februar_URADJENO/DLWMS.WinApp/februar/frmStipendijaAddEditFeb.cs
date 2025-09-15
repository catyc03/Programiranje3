using DLWMS.Data;
using DLWMS.Data.IB220292;
using DLWMS.Infrastructure;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLWMS.WinApp.februar
{
    public partial class frmStipendijaAddEditFeb : Form
    {
        private StudentiStipendijeIB220292 studentiStipendijeIB220292;
        private readonly DLWMSContext db = Shared2.DLWMSContext;
        public frmStipendijaAddEditFeb(StudentiStipendijeIB220292 studentiStipendijeIB220292)
        {
            InitializeComponent();
            this.studentiStipendijeIB220292 = studentiStipendijeIB220292;
        }

        private void frmStipendijaAddEditFeb_Load(object sender, EventArgs e)
        {
            cmbStudent.DataSource = db.Studenti.ToList();

            if (studentiStipendijeIB220292 != null)
            {
                cmbStudent.SelectedIndex = studentiStipendijeIB220292.StudentId - 1;
                cmbStudent.Enabled = false;
            }
            cmbGodina.SelectedIndex = 0;
            var godina = int.Parse(cmbGodina.Text);
            cmbStipendija.DataSource = db.StipendijeGodineIB220292.Include(x => x.Stipendija).Where(x => x.Godina == godina).ToList();
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (validacija())
            {
                var student = cmbStudent.SelectedItem as Student;
                var stipendija = cmbStipendija.SelectedItem as StipendijeGodineIB220292;
                if (studentiStipendijeIB220292 != null)
                {
                    studentiStipendijeIB220292.StipendijaGodina = stipendija;
                    db.StudentiStipendijeIB220292.Update(studentiStipendijeIB220292);
                    MessageBox.Show("UPDATE!");
                }
                else
                {
                    var nova = new StudentiStipendijeIB220292
                    {
                        Student = student,
                        StipendijaGodina = stipendija
                    };
                    db.StudentiStipendijeIB220292.Add(nova);
                    db.SaveChanges();
                    MessageBox.Show("Uspjesno dodano!");
                }
                db.SaveChanges();
                Close();
            }
        }

        private bool validacija()
        {
            var student = cmbStudent.SelectedItem as Student;
            var stipendija = cmbStipendija.SelectedItem as StipendijeGodineIB220292;
            var lista = db.StudentiStipendijeIB220292.Where(x => x.StudentId == student.Id && x.StipendijaGodinaId == stipendija.Id).ToList();

            if (lista.Count > 0)
            {
                MessageBox.Show($"{student} vec ima {stipendija} stipendiju za {stipendija.Godina} godinu!");

                return false;
            }
            return true;
        }

        private void cmbGodina_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var godina = int.Parse(cmbGodina.Text);
            cmbStipendija.DataSource = db.StipendijeGodineIB220292.Include(x => x.Stipendija).Where(x => x.Godina == godina).ToList();

        }
    }
}
