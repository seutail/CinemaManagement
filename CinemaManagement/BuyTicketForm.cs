using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class BuyTicketForm : Form
    {
        private readonly string userId;  // Храним как строку
        private readonly string sessionId;  // Храним как строку
        private readonly DataBase dataBase = new DataBase();
        private readonly Button[,] seatButtons = new Button[5, 5]; // 5 рядов по 5 мест

        public BuyTicketForm(string userId, string sessionId)
        {
            InitializeComponent();
            this.userId = userId;
            this.sessionId = sessionId;

            // Проверка входных параметров
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(sessionId))
            {
                MessageBox.Show("Ошибка: неверные параметры сеанса");
                this.Close();
                return;
            }

            LoadSessionInfo();
            CreateSeatMap();
            LoadBookedSeats();
        }

        private void LoadSessionInfo()
        {
            try
            {
                dataBase.openConnection();
                string query = @"SELECT m.Title, s.DateTime, s.Hall, s.Price 
                               FROM Sessions s 
                               INNER JOIN Movies m ON s.MovieID = m.ID 
                               WHERE s.ID = ?";

                using (OleDbCommand cmd = new OleDbCommand(query, dataBase.getConnection()))
                {
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(sessionId);
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            label1.Text = $"Фильм: {reader["Title"]}";
                            label2.Text = $"Время: {Convert.ToDateTime(reader["DateTime"]):dd.MM.yyyy HH:mm}";
                            label3.Text = $"Зал: {reader["Hall"]}";
                            label4.Text = $"Цена: {reader["Price"]} руб.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки информации о сеансе: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void CreateSeatMap()
        {
            const int buttonWidth = 50;
            const int buttonHeight = 50;
            const int spacing = 10;
            const int startX = 30;
            const int startY = 180;

            // Создаем кнопки для мест
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Button seatButton = new Button
                    {
                        Width = buttonWidth,
                        Height = buttonHeight,
                        Location = new Point(startX + col * (buttonWidth + spacing),
                                           startY + row * (buttonHeight + spacing)),
                        Text = $"{row + 1}-{col + 1}",
                        BackColor = Color.LightGreen
                    };

                    seatButton.Click += Seat_Click;
                    seatButtons[row, col] = seatButton;
                    this.Controls.Add(seatButton);
                }
            }
        }

        private void LoadBookedSeats()
        {
            try
            {
                dataBase.openConnection();
                string query = "SELECT SeatNumber FROM Tickets WHERE SessionID = ?";

                using (OleDbCommand cmd = new OleDbCommand(query, dataBase.getConnection()))
                {
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(sessionId);
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string seatNumber = reader["SeatNumber"].ToString();
                            MarkSeatAsBooked(seatNumber);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки занятых мест: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void MarkSeatAsBooked(string seatNumber)
        {
            foreach (Button seat in seatButtons)
            {
                if (seat.Text == seatNumber)
                {
                    seat.BackColor = Color.LightCoral;
                    seat.Enabled = false;
                    return;
                }
            }
        }

        private void Seat_Click(object sender, EventArgs e)
        {
            var selectedSeat = (Button)sender;

            if (MessageBox.Show($"Вы действительно хотите купить билет на место {selectedSeat.Text}?",
                              "Подтверждение покупки",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                BuyTicket(selectedSeat.Text);
            }
        }

        private void BuyTicket(string seatNumber)
        {
            try
            {
                dataBase.openConnection();

                // Проверяем, не занято ли место
                string checkQuery = "SELECT COUNT(*) FROM Tickets WHERE SessionID = ? AND SeatNumber = ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, dataBase.getConnection()))
                {
                    checkCmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(sessionId);
                    checkCmd.Parameters.Add("?", OleDbType.VarChar).Value = seatNumber;

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Это место уже занято!");
                        return;
                    }
                }

                // Покупаем билет
                string insertQuery = @"INSERT INTO Tickets 
                                    (SessionID, UserID, SeatNumber, Status, PurchaseDate)
                                    VALUES (?, ?, ?, ?, ?)";

                using (OleDbCommand insertCmd = new OleDbCommand(insertQuery, dataBase.getConnection()))
                {
                    insertCmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(sessionId);
                    insertCmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(userId);
                    insertCmd.Parameters.Add("?", OleDbType.VarChar).Value = seatNumber;
                    insertCmd.Parameters.Add("?", OleDbType.VarChar).Value = "Куплен";
                    insertCmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;

                    int rowsAffected = insertCmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Билет на место {seatNumber} успешно куплен!",
                                      "Успех",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при покупке билета:\n{ex.Message}\n\n" +
                              "Проверьте соединение с базой данных и правильность введенных данных.",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            finally
            {
                dataBase.closeConnection();
            }
        }
    }
}
        
    
