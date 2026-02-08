using System;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class UserMenu : Form
    {
        private string userId;

        public UserMenu(string id)
        {
            InitializeComponent();
            userId = id;
            this.IsMdiContainer = true;
        }

        private void CloseAllChildForms()
        {
            foreach (Form childForm in this.MdiChildren)
            {
                childForm.Close();
            }
        }

        private void просмотрСеансовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
            Form sessionsForm = new UserSessionsForm(userId);
            sessionsForm.MdiParent = this;
            sessionsForm.WindowState = FormWindowState.Maximized;
            sessionsForm.Show();
        }

        private void моиБилетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
            Form myTicketsForm = new MyTicketsForm(userId);
            myTicketsForm.MdiParent = this;
            myTicketsForm.WindowState = FormWindowState.Maximized;
            myTicketsForm.Show();
        }

        private void профильToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form profileForm = new ProfileForm(userId);
            profileForm.ShowDialog();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
