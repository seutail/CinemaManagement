using System;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class AdminMenu : Form
    {
        public AdminMenu()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void CloseAllChildForms()
        {
            foreach (Form childForm in this.MdiChildren)
            {
                childForm.Close();
            }
        }

        private void управлениеФильмамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
            MoviesForm list = new MoviesForm();
            list.MdiParent = this;
            list.WindowState = FormWindowState.Maximized;
            list.Show();
        }

        private void управлениеСеансамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
            Form userSessionsForm = new UserSessionsForm("admin");
            userSessionsForm.MdiParent = this;
            userSessionsForm.WindowState = FormWindowState.Maximized;
            userSessionsForm.Show();
        }

        private void просмотрОтчетовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
            ReportsForm list = new ReportsForm();
            list.MdiParent = this;
            list.WindowState = FormWindowState.Maximized;
            list.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
