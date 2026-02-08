using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;


namespace CinemaManagement
{
    public partial class Registration : Form
    {
        DataBase dataBase = new DataBase();
        public Registration()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            try
            {
                dataBase.openConnection();

                // Проверяем, нет ли такого логина
                using (OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM Users WHERE [Login] = ?", dataBase.getConnection()))
                {
                    cmd.Parameters.AddWithValue("@Login", textBox1.Text);
                    if ((int)cmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Этот логин уже занят!");
                        return;
                    }
                }

                // Добавляем нового пользователя
                using (OleDbCommand cmd = new OleDbCommand(
                    "INSERT INTO Users ([Login], [Password], [Name], [Phone], [Email]) " +
                    "VALUES (?, ?, ?, ?, ?)", dataBase.getConnection()))
                {
                    // Важно: порядок параметров должен соответствовать порядку полей в SQL-запросе
                    cmd.Parameters.AddWithValue("@Login", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Password", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Name", textBox3.Text);
                    cmd.Parameters.AddWithValue("@Phone", textBox4.Text);
                    cmd.Parameters.AddWithValue("@Email", textBox5.Text);

                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Регистрация успешна!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка регистрации!");
                    }
                }
            }
            catch (OleDbException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dataBase.closeConnection();
            }
        }
    }
}
    

