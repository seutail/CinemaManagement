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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CinemaManagement
{
    public partial class AddEditMovieForm : Form
    {
        DataBase dataBase = new DataBase();
        private string movieId;

        public AddEditMovieForm()
        {
            InitializeComponent();
        }
        public AddEditMovieForm(string id = null)
        {
            InitializeComponent();
            movieId = id;

            if (id != null)
            {
                LoadMovieData();
            }
        }

        private void LoadMovieData()
        {
            dataBase.openConnection();

            OleDbCommand cmd = new OleDbCommand("SELECT * FROM Movies WHERE ID = ?", dataBase.getConnection());
            cmd.Parameters.AddWithValue("@ID", movieId);
            OleDbDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                textBox1.Text = reader["Title"].ToString();
                textBox2.Text = reader["Genre"].ToString();
                numericUpDown1.Value = decimal.Parse(reader["Duration"].ToString());
                textBox3.Text = reader["Description"].ToString();
                textBox4.Text = reader["AgeRating"].ToString();
            }

            reader.Close();
            dataBase.closeConnection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Введите название фильма!");
                return;
            }

            dataBase.openConnection();

            if (movieId == null)
            {
                // Добавление нового фильма
                OleDbCommand cmd = new OleDbCommand("INSERT INTO Movies (Title, Genre, Duration, Description, AgeRating) VALUES (?, ?, ?, ?, ?)", dataBase.getConnection());
                cmd.Parameters.AddWithValue("@Title", textBox1.Text);
                cmd.Parameters.AddWithValue("@Genre", textBox2.Text);
                cmd.Parameters.AddWithValue("@Duration", numericUpDown1.Value);
                cmd.Parameters.AddWithValue("@Description", textBox3.Text);
                cmd.Parameters.AddWithValue("@AgeRating", textBox4.Text);
                cmd.ExecuteNonQuery();
            }
            else
            {
                // Обновление существующего фильма
                OleDbCommand cmd = new OleDbCommand("UPDATE Movies SET Title = ?, Genre = ?, Duration = ?, Description = ?, AgeRating = ? WHERE ID = ?", dataBase.getConnection());
                cmd.Parameters.AddWithValue("@Title", textBox1.Text);
                cmd.Parameters.AddWithValue("@Genre", textBox2.Text);
                cmd.Parameters.AddWithValue("@Duration", numericUpDown1.Value);
                cmd.Parameters.AddWithValue("@Description", textBox3.Text);
                cmd.Parameters.AddWithValue("@AgeRating", textBox4.Text);
                cmd.Parameters.AddWithValue("@ID", movieId);
                cmd.ExecuteNonQuery();
            }

            dataBase.closeConnection();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Close();
        }
    }
}
