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
    public partial class MoviesForm : Form
    {
        DataBase dataBase = new DataBase();
        public MoviesForm()
        {
            InitializeComponent();
            LoadMovies();
        }
        private void LoadMovies()
        {
            try
            {
                dataBase.openConnection();
                string query = "SELECT * FROM Movies";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, dataBase.getConnection());
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt; // Автоматически создаст столбцы
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form addMovieForm = new AddEditMovieForm();
            if (addMovieForm.ShowDialog() == DialogResult.OK)
            {
                LoadMovies();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                //string id = dataGridView1.SelectedRows[0].Cells["Column1"].Value.ToString();
                string id = dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString();
                Form editMovieForm = new AddEditMovieForm(id);
                if (editMovieForm.ShowDialog() == DialogResult.OK)
                {
                    LoadMovies();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить фильм?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string id = dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString();

                    dataBase.openConnection();
                    OleDbCommand cmd = new OleDbCommand("DELETE FROM Movies WHERE ID = ?", dataBase.getConnection());
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                    dataBase.closeConnection();

                    LoadMovies();
                }
            }
        }
    }
}

