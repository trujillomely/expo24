using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXPOTEC_DISEÑO_FINAL
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            hideSubMenu();
        }
        private void hideSubMenu()
        {
            panelHistorialSubMenu.Visible = false;
            panelConsultorioSubMenu.Visible = false;
            panelFarmaciaSubMenu.Visible = false;
            panelHospitalSubMenu.Visible = false;
            panelToolsSubMenu.Visible = false;
        }
        private void showSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hideSubMenu();
                subMenu.Visible = true;
            }
            else
                subMenu.Visible = false;
        }

        private void btnhistorial_Click(object sender, EventArgs e)
        {
            showSubMenu(panelHistorialSubMenu);
        }

        private void btnconsultorio_Click(object sender, EventArgs e)
        {
            showSubMenu(panelConsultorioSubMenu);
        }

        private void btnfarmacia_Click(object sender, EventArgs e)
        {
            showSubMenu(panelFarmaciaSubMenu);
        }

        private void btnhospital_Click(object sender, EventArgs e)
        {
            showSubMenu(panelHospitalSubMenu);
        }

        private void btntools_Click(object sender, EventArgs e)
        {
            showSubMenu(panelToolsSubMenu);
        }
        private Form activeForm = null;
        private void openChildFormInPanel(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelChildForm.Controls.Add(childForm);
            panelChildForm.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
    }
}
