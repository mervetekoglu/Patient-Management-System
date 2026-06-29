using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace VPHOMEWORK
{
    public partial class FrmBoard : Form
    {
        private int currentUserId;
        private string currentUsername;
        public FrmBoard(int userId, string username)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUsername = username;
        }

        private void btnMovies_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Sql.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Title, Genre, ReleaseYear, WatchStatus, PersonalRating, Comment FROM Movies WHERE UserID = @userId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvMovies.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading movies: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Sql.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT TOP 1 Title, Genre FROM Movies WHERE UserID = @userId AND WatchStatus = 'To Watch' ORDER BY NEWID()";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string suggestion = "We recommend you watch: " + reader["Title"].ToString() + "\nGenre: " + reader["Genre"].ToString();
                                MessageBox.Show(suggestion, "Movie Suggestion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("You have no movies in your 'To Watch' list! Add some movies first.", "No Movies Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error getting suggestion: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmBoard_Load(object sender, EventArgs e)
        {
        
            lblWelcome.Text = "Welcome back, " + currentUsername + "!";
        
    }

        private void btnTvShows_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Sql.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Title, Genre, WatchStatus FROM TVShows WHERE UserID = @userId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvMovies.DataSource = dt; 
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading TV Shows: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Sql.GetConnection())
                {
                    conn.Open();

                    string currentStatus = chkWatched.Checked ? "Watched" : "To Watch";
                    decimal rating = nudRating.Value;
                    string query = "INSERT INTO Movies (UserID, Title, Genre, WatchStatus, PersonalRating, ReleaseYear, Comment) VALUES (@userId, @title, @genre, @status, @rating, @releaseYear, @comment)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                        cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                        cmd.Parameters.AddWithValue("@genre", cmbGenre.Text);
                        cmd.Parameters.AddWithValue("@status", currentStatus);
                        cmd.Parameters.AddWithValue("@rating", rating);
                        cmd.Parameters.AddWithValue("@releaseYear", dtpDate.Value.Year);
                        cmd.Parameters.AddWithValue("@comment", txtComment.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Movie added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnMovies_Click(sender, e);

                txtTitle.Clear();
                cmbGenre.SelectedIndex = -1;
                chkWatched.Checked = false;
                nudRating.Value = 0;
                dtpDate.Value = DateTime.Now;
                textbox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding movie: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTvAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Sql.GetConnection())
                {
                    conn.Open();

                    string currentStatus = chkWatched.Checked ? "Watched" : "To Watch";
                    decimal rating = nudRating.Value;
                    string query = "INSERT INTO TVShows (UserID, Title, Genre, WatchStatus, PersonalRating, ReleaseYear, Comment) VALUES (@userId, @title, @genre, @status, @rating, @releaseYear, @comment)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                        cmd.Parameters.AddWithValue("@title", txtTitle.Text);
                        cmd.Parameters.AddWithValue("@genre", cmbGenre.Text);
                        cmd.Parameters.AddWithValue("@status", currentStatus);
                        cmd.Parameters.AddWithValue("@rating", rating);
                        cmd.Parameters.AddWithValue("@releaseYear", dtpDate.Value.Year);
                        cmd.Parameters.AddWithValue("@comment", txtComment.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("TV Show added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnTvShows_Click(sender, e);

                txtTitle.Clear();
                cmbGenre.SelectedIndex = -1;
                chkWatched.Checked = false;
                nudRating.Value = 0;
                dtpDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding TV show: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
        }

        private void chkWatched_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
