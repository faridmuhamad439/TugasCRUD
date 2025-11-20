using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;
using TugasCRUD.Model;

namespace TugasCRUD.Controller
{
    internal class AkademikController : Connection
    {
        // =================== READ ====================
        public DataTable GetMahasiswa()
        {
            DataTable dt = new DataTable();
            try
            {
                string query = "SELECT * FROM mahasiswa";
                da = new MySqlDataAdapter(query, GetConn());
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tampil data: " + ex.Message);
            }
            return dt;
        }

        // =================== CREATE ====================
        public void Create(string nim, string nama, string fakultas, string prodi, string alamat, string nohp)
        {
            try
            {
                string query = @"INSERT INTO mahasiswa 
                                (nim, nama, fakultas, prodi, alamat, no_hp)
                                VALUES (@nim, @nama, @fakultas, @prodi, @alamat, @nohp)";

                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@nim", nim);
                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@fakultas", fakultas);
                cmd.Parameters.AddWithValue("@prodi", prodi);
                cmd.Parameters.AddWithValue("@alamat", alamat);
                cmd.Parameters.AddWithValue("@nohp", nohp);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil ditambahkan!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tambah data gagal: " + ex.Message);
            }
        }

        // =================== UPDATE ====================
        public void Update(string nim, string nama, string fakultas, string prodi, string alamat, string nohp)
        {
            try
            {
                string query = @"UPDATE mahasiswa SET
                                nama=@nama, fakultas=@fakultas, prodi=@prodi,
                                alamat=@alamat, no_hp=@nohp
                                WHERE nim=@nim";

                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@nim", nim);
                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@fakultas", fakultas);
                cmd.Parameters.AddWithValue("@prodi", prodi);
                cmd.Parameters.AddWithValue("@alamat", alamat);
                cmd.Parameters.AddWithValue("@nohp", nohp);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil diupdate!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update data gagal: " + ex.Message);
            }
        }

        // =================== DELETE ====================
        public void Delete(string nim)
        {
            try
            {
                string query = "DELETE FROM mahasiswa WHERE nim=@nim";
                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@nim", nim);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Data berhasil dihapus!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hapus data gagal: " + ex.Message);
            }
        }

    }
}
