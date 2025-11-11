using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Drawing.Printing;
using MySql.Data.MySqlClient;

namespace PerpustakaanApp
{
    public partial class Form1 : Form
    {
        string connStr = "server=localhost;user=root;password=;database=perpustakaan;";
        MySqlConnection conn;
        string selectedId = null;

        PrintDocument printDoc = new PrintDocument();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new MySqlConnection(connStr);
            TampilData();
            picCover.SizeMode = PictureBoxSizeMode.Zoom;
            picCover.Width = 180;
            picCover.Height = 270;
        }

        private void TampilData()
        {
            try
            {
                string sql = "SELECT id_buku, judul, penulis, penerbit, tahun, genre FROM buku";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tampil data: " + ex.Message);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        Image tmp = Image.FromStream(fs);
                        picCover.Image = new Bitmap(tmp);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal load gambar: " + ex.Message);
                }
            }
        }

        private byte[] ImageToByteArray(Image img)
        {
            if (img == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private Image ByteArrayToImage(byte[] arr)
        {
            if (arr == null) return null;
            using (MemoryStream ms = new MemoryStream(arr))
            {
                return Image.FromStream(ms);
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!ValidasiInput()) return;

            try
            {
                string sql = "INSERT INTO buku (judul, penulis, penerbit, tahun, genre, cover) VALUES (@judul,@penulis,@penerbit,@tahun,@genre,@cover)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text);
                    cmd.Parameters.AddWithValue("@penulis", txtPenulis.Text);
                    cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text);
                    cmd.Parameters.AddWithValue("@tahun", txtTahun.Text);
                    cmd.Parameters.AddWithValue("@genre", txtGenre.Text);

                    if (picCover.Image == null)
                        cmd.Parameters.AddWithValue("@cover", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@cover", ImageToByteArray(new Bitmap(picCover.Image)));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Data berhasil ditambah");
                ClearInput();
                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tambah data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Pilih data dulu");
                return;
            }
            if (!ValidasiInput()) return;

            try
            {
                string sql = "UPDATE buku SET judul=@judul, penulis=@penulis, penerbit=@penerbit, tahun=@tahun, genre=@genre, cover=@cover WHERE id_buku=@id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text);
                    cmd.Parameters.AddWithValue("@penulis", txtPenulis.Text);
                    cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text);
                    cmd.Parameters.AddWithValue("@tahun", txtTahun.Text);
                    cmd.Parameters.AddWithValue("@genre", txtGenre.Text);

                    if (picCover.Image == null)
                        cmd.Parameters.AddWithValue("@cover", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@cover", ImageToByteArray(new Bitmap(picCover.Image)));

                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Data berhasil diubah");
                ClearInput();
                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal ubah data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Pilih data dulu");
                return;
            }

            try
            {
                string sql = "DELETE FROM buku WHERE id_buku=@id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Data berhasil dihapus");
                ClearInput();
                TampilData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal hapus data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedId = row.Cells["id_buku"].Value.ToString();
                txtJudul.Text = row.Cells["judul"].Value.ToString();
                txtPenulis.Text = row.Cells["penulis"].Value.ToString();
                txtPenerbit.Text = row.Cells["penerbit"].Value.ToString();
                txtTahun.Text = row.Cells["tahun"].Value.ToString();
                txtGenre.Text = row.Cells["genre"].Value.ToString();

                try
                {
                    string sql = "SELECT cover FROM buku WHERE id_buku=@id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        conn.Close();

                        if (result != DBNull.Value && result != null)
                            picCover.Image = ByteArrayToImage((byte[])result);
                        else
                            picCover.Image = null;
                    }
                }
                catch
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        private void ClearInput()
        {
            txtJudul.Clear();
            txtPenulis.Clear();
            txtPenerbit.Clear();
            txtTahun.Clear();
            txtGenre.Clear();
            picCover.Image = null;
            selectedId = null;
        }

        private bool ValidasiInput()
        {
            if (string.IsNullOrWhiteSpace(txtJudul.Text))
            {
                MessageBox.Show("Judul wajib diisi"); return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtPenulis.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Penulis hanya boleh huruf"); return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtPenerbit.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Penerbit hanya boleh huruf"); return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTahun.Text, @"^\d+$"))
            {
                MessageBox.Show("Tahun hanya boleh angka"); return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtGenre.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Genre hanya boleh huruf"); return false;
            }
            return true;
        }

        // ==== CETAK HANYA SATU BUKU YANG DIPILIH ====
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Pilih buku dulu dari DataGrid");
                return;
            }

            printDoc.PrintPage -= PrintDoc_PrintPage_Single;
            printDoc.PrintPage += PrintDoc_PrintPage_Single;

            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = printDoc;
            ppd.WindowState = FormWindowState.Maximized;
            ppd.ShowDialog();
        }

        private void PrintDoc_PrintPage_Single(object sender, PrintPageEventArgs e)
        {
            string sql = "SELECT * FROM buku WHERE id_buku=@id";
            DataTable dt = new DataTable();
            using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", selectedId);
                da.Fill(dt);
            }

            if (dt.Rows.Count == 0)
            {
                e.HasMorePages = false;
                return;
            }

            DataRow row = dt.Rows[0];
            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            Font fTitle = new Font("Segoe UI", 20, FontStyle.Bold);
            Font f = new Font("Segoe UI", 12);

            e.Graphics.DrawString("KARTU DATA BUKU", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Black, x, y - 30);
            e.Graphics.DrawString(row["judul"].ToString(), fTitle, Brushes.Black, x, y);
            y += 60;

            e.Graphics.DrawString("Penulis : " + row["penulis"], f, Brushes.Black, x, y); y += 25;
            e.Graphics.DrawString("Penerbit: " + row["penerbit"], f, Brushes.Black, x, y); y += 25;
            e.Graphics.DrawString("Tahun   : " + row["tahun"], f, Brushes.Black, x, y); y += 25;
            e.Graphics.DrawString("Genre   : " + row["genre"], f, Brushes.Black, x, y); y += 40;

            if (row["cover"] != DBNull.Value)
            {
                byte[] imgBytes = (byte[])row["cover"];
                using (MemoryStream ms = new MemoryStream(imgBytes))
                using (Image cover = Image.FromStream(ms))
                {
                    e.Graphics.DrawImage(cover, x + 250, e.MarginBounds.Top, 300, 450);
                }
            }
            else
            {
                e.Graphics.DrawRectangle(Pens.Gray, x + 250, e.MarginBounds.Top, 300, 450);
                e.Graphics.DrawString("No Cover", f, Brushes.Gray, x + 350, e.MarginBounds.Top + 200);
            }

            e.Graphics.DrawString(DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                new Font("Segoe UI", 8), Brushes.Gray, x, e.MarginBounds.Bottom + 5);

            e.HasMorePages = false;
        }
    }
}
