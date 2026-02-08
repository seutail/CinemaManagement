using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class ProfileForm : Form
    {
        private readonly DataBase dataBase = new DataBase();
        private readonly string userId;

        public ProfileForm(string id)
        {
            InitializeComponent();
            userId = id;
            LoadProfile();
        }

        private void LoadProfile()
        {
            try
            {
                dataBase.openConnection();

                string query = "SELECT * FROM Users WHERE ID = ?";
                using (OleDbCommand cmd = new OleDbCommand(query, dataBase.getConnection()))
                {
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(userId);
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            textBox1.Text = reader["Login"].ToString();
                            textBox2.Text = reader["Password"].ToString();
                            textBox3.Text = reader["Name"].ToString();
                            textBox4.Text = reader["Phone"].ToString();
                            textBox5.Text = reader["Email"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки профиля: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || 
                string.IsNullOrWhiteSpace(textBox2.Text) || 
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Логин, Пароль, Имя)!");
                return;
            }

            try
            {
                dataBase.openConnection();

                // Проверяем, не занят ли логин другим пользователем
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Login = ? AND ID <> ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, dataBase.getConnection()))
                {
                    checkCmd.Parameters.Add("?", OleDbType.VarChar).Value = textBox1.Text;
                    checkCmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(userId);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Этот логин уже занят другим пользователем!");
                        return;
                    }
                }

                // Обновляем данные пользователя
                string updateQuery = "UPDATE Users SET [Login] = ?, [Password] = ?, [Name] = ?, [Phone] = ?, [Email] = ? WHERE [ID] = ?";

                using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, dataBase.getConnection()))
                {
                    updateCmd.Parameters.Add("?", OleDbType.VarChar).Value = textBox1.Text;
                    updateCmd.Parameters.Add("?", OleDbType.VarChar).Value = textBox2.Text;
                    updateCmd.Parameters.Add("?", OleDbType.VarChar).Value = textBox3.Text;
                    updateCmd.Parameters.Add("?", OleDbType.VarChar).Value = textBox4.Text;
                    updateCmd.Parameters.Add("?", OleDbType.VarChar).Value = textBox5.Text;
                    updateCmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(userId);

                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Профиль успешно обновлен!");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обновить профиль. Попробуйте еще раз.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении профиля: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }
    }
}
        
    

