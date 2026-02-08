using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class ReportsForm : Form
    {
        private readonly DataBase dataBase = new DataBase();

        public ReportsForm()
        {
            InitializeComponent();
            LoadSessions();
            
            // Добавляем обработчик события выбора строки
            dataGridView1.SelectionChanged += dataGridViewSessions_SelectionChanged;
            
            // Настраиваем заголовки
            label1.Text = "Общее количество билетов:";
            label2.Text = "Общая сумма:";
            label3.Text = "Свободных мест:";
            label4.Text = "Занятых мест:";
        }

        private void LoadSessions()
        {
            try
            {
                dataBase.openConnection();
                string query = @"SELECT s.ID, m.Title, s.DateTime, s.Hall, s.Price 
                                FROM Sessions s 
                                INNER JOIN Movies m ON s.MovieID = m.ID 
                                ORDER BY s.DateTime";

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, dataBase.getConnection());
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;
                
                // Настраиваем отображение столбцов
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["ID"].HeaderText = "ID сеанса";
                    dataGridView1.Columns["Title"].HeaderText = "Название фильма";
                    dataGridView1.Columns["DateTime"].HeaderText = "Дата и время";
                    dataGridView1.Columns["Hall"].HeaderText = "Зал";
                    dataGridView1.Columns["Price"].HeaderText = "Цена";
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

        private void dataGridViewSessions_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && dataGridView1.SelectedRows[0].Cells["ID"].Value != null)
            {
                string sessionId = dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString();
                LoadTickets(sessionId);
                UpdateSessionStats(sessionId);
            }
        }

        private void LoadTickets(string sessionId)
        {
            try
            {
                dataBase.openConnection();
                string query = @"SELECT t.SeatNumber, u.Name as CustomerName, t.PurchaseDate, t.Status
                               FROM Tickets t 
                               INNER JOIN Users u ON t.UserID = u.ID 
                               WHERE t.SessionID = ?";

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, dataBase.getConnection());
                adapter.SelectCommand.Parameters.AddWithValue("@SessionID", sessionId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView2.DataSource = dt;

                // Настраиваем отображение столбцов
                if (dataGridView2.Columns.Count > 0)
                {
                    dataGridView2.Columns["SeatNumber"].HeaderText = "Место";
                    dataGridView2.Columns["CustomerName"].HeaderText = "Покупатель";
                    dataGridView2.Columns["PurchaseDate"].HeaderText = "Дата покупки";
                    dataGridView2.Columns["Status"].HeaderText = "Статус";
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

        private void UpdateSessionStats(string sessionId)
        {
            try
            {
                dataBase.openConnection();
                
                // Получаем цену билета для сеанса
                decimal ticketPrice = 0;
                string priceQuery = "SELECT Price FROM Sessions WHERE ID = ?";
                using (OleDbCommand priceCmd = new OleDbCommand(priceQuery, dataBase.getConnection()))
                {
                    priceCmd.Parameters.AddWithValue("@SessionID", sessionId);
                    object result = priceCmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        ticketPrice = Convert.ToDecimal(result);
                    }
                }

                // Получаем количество проданных билетов
                string statsQuery = "SELECT COUNT(*) FROM Tickets WHERE SessionID = ?";
                using (OleDbCommand statsCmd = new OleDbCommand(statsQuery, dataBase.getConnection()))
                {
                    statsCmd.Parameters.AddWithValue("@SessionID", sessionId);
                    int soldTickets = (int)statsCmd.ExecuteScalar();
                    
                    // Обновляем статистику
                    const int totalSeats = 25; // 5x5 мест в зале
                    int freeSeats = totalSeats - soldTickets;
                    decimal totalAmount = soldTickets * ticketPrice;

                    label1.Text = $"Общее количество билетов: {soldTickets}";
                    label2.Text = $"Общая сумма: {totalAmount} руб.";
                    label3.Text = $"Свободных мест: {freeSeats}";
                    label4.Text = $"Занятых мест: {soldTickets}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статистики: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //LoadSessions();
        }

        // Эти методы можно удалить, так как мы используем SelectionChanged
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}


    


