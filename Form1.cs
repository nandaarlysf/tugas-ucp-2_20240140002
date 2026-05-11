using MySql.Data.MySqlClient; // Library MySQL
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace tugas_ucp_20240140002
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            private void TampilData()
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand("sp_TampilSemuaHidrasi", koneksi);
                cmd.CommandType = CommandType.StoredProcedure; 
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDataHidrasi.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
            private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtVolume.Text)) return;

                MySqlCommand cmd = new MySqlCommand("sp_SimpanHidrasi", koneksi);
                cmd.CommandType = CommandType.StoredProcedure;

                // Nama parameter harus sama dengan yang ada di SQL (p_tgl, p_vol, p_ket)
                cmd.Parameters.AddWithValue("p_tgl", dtpTanggal.Value);
                cmd.Parameters.AddWithValue("p_vol", Convert.ToInt32(txtVolume.Text));
                cmd.Parameters.AddWithValue("p_ket", txtKeterangan.Text);

                koneksi.Open();
                cmd.ExecuteNonQuery();
                koneksi.Close();

                MessageBox.Show("Data disimpan via SP!");
                BersihkanInput();
                TampilData();
            }
            catch (Exception ex) { /* handle error */ }
        }
        private void btnCari_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand("sp_CariHidrasiByTanggal", koneksi);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_tgl", dtpCariTanggal.Value.ToString("yyyy-MM-dd"));

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDataHidrasi.DataSource = dt;
            }
            catch (Exception ex) { /* handle error */ }
        }
        private void btnHitungTotal_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand("sp_HitungTotalHidrasi", koneksi);
                cmd.CommandType = CommandType.StoredProcedure;

                koneksi.Open();
                object hasil = cmd.ExecuteScalar();
                koneksi.Close();

                lblTotalVolume.Text = "Total: " + (hasil != DBNull.Value ? hasil.ToString() : "0") + " ml";
            }
            catch (Exception ex) { /* handle error */ }
        }
    }
    }
}
