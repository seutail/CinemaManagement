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
    public partial class UserSessionsForm : Form
    {
        private readonly DataBase dataBase = new DataBase();
        private readonly string userId;

        public UserSessionsForm(string id)
        {
            InitializeComponent();
            userId = id;
            SetupDataGridView();
            LoadSessions();
        }

        private void SetupDataGridView()
        {
            // Настраиваем DataGridView
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void LoadSessions()
        {
            try
            {
                dataBase.openConnection();
                string query = @"SELECT s.ID as SessionID, m.Title as MovieTitle, s.DateTime, s.Hall, s.Price 
                        FROM Sessions s 
                        INNER JOIN Movies m ON s.MovieID = m.ID 
                        ORDER BY s.DateTime";

                using (OleDbDataAdapter adapter = new OleDbDataAdapter(query, dataBase.getConnection()))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    // Настраиваем отображение столбцов после привязки данных
                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        switch (column.Name)
                        {
                            case "SessionID":
                                column.HeaderText = "ID сеанса";
                                break;
                            case "MovieTitle":
                                column.HeaderText = "Название фильма";
                                column.Width = 200;
                                break;
                            case "DateTime":
                                column.HeaderText = "Дата и время";
                                column.Width = 150;
                                break;
                            case "Hall":
                                column.HeaderText = "Зал";
                                column.Width = 80;
                                break;
                            case "Price":
                                column.HeaderText = "Цена";
                                column.Width = 100;
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сеансов: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                    object sessionIdValue = selectedRow.Cells["SessionID"]?.Value;

                    if (sessionIdValue == null || sessionIdValue == DBNull.Value)
                    {
                        MessageBox.Show("Не удалось получить ID сеанса. Пожалуйста, выберите сеанс из списка.");
                        return;
                    }

                    string sessionId = sessionIdValue.ToString();
                    BuyTicketForm buyForm = new BuyTicketForm(userId.ToString(), sessionId);
                    if (buyForm.ShowDialog() == DialogResult.OK)
                    {
                        MessageBox.Show("Билет успешно куплен!");
                        LoadSessions();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при покупке билета: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите сеанс из списка.");
            }
        }

        private void UserSessionsForm_Load(object sender, EventArgs e)
        {
            LoadSessions();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadSessions();
        }
    }
}
