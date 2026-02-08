using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class MyTicketsForm : Form
    {
        private readonly DataBase dataBase = new DataBase();
        private readonly string userId;

        public MyTicketsForm(string id)
        {
            InitializeComponent();
            userId = id;
            SetupDataGridView();
            LoadTickets();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void LoadTickets()
        {
            try
            {
                dataBase.openConnection();
                string query = @"SELECT t.ID, m.Title AS MovieTitle, s.DateTime, s.Hall, t.SeatNumber, t.Status 
                               FROM ((Tickets t
                               INNER JOIN Sessions s ON t.SessionID = s.ID)
                               INNER JOIN Movies m ON s.MovieID = m.ID)
                               WHERE t.UserID = ?";

                using (OleDbCommand cmd = new OleDbCommand(query, dataBase.getConnection()))
                {
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(userId);

                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;

                        // Настраиваем отображение столбцов
                        if (dataGridView1.Columns.Count > 0)
                        {
                            dataGridView1.Columns["ID"].HeaderText = "Номер билета";
                            dataGridView1.Columns["MovieTitle"].HeaderText = "Название фильма";
                            dataGridView1.Columns["DateTime"].HeaderText = "Дата и время";
                            dataGridView1.Columns["Hall"].HeaderText = "Зал";
                            dataGridView1.Columns["SeatNumber"].HeaderText = "Место";
                            dataGridView1.Columns["Status"].HeaderText = "Статус";

                            // Настраиваем ширину столбцов
                            dataGridView1.Columns["MovieTitle"].Width = 200;
                            dataGridView1.Columns["DateTime"].Width = 150;
                            dataGridView1.Columns["Hall"].Width = 80;
                            dataGridView1.Columns["SeatNumber"].Width = 80;
                            dataGridView1.Columns["Status"].Width = 100;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки билетов: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //LoadTickets();
        }
    }
}

