using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasCRUD.Controller;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TugasCRUD.View
{
    public partial class UpdateMahasiswa : Form
    {
        AkademikController ak = new AkademikController();

        Dictionary<string, string[]> prodiList = new Dictionary<string, string[]>()
        {
            {"Fakultas Teknik", new[]{"Teknik Industri","Teknik Informatika"}},
            {"Fakultas Ekonomi", new[]{"Manajemen","Akuntansi"}},
            {"Fakultas Kedokteran", new[]{"Kedokteran Umum","Keperawatan"}}
        };

        string oldNIM;
        public UpdateMahasiswa(string nim, string nama, string fakultas, string prodi, string alamat, string nohp)
        {
            InitializeComponent();

            oldNIM = nim;
            txt_nim_update.Text = nim;
            txt_nama_update.Text = nama;
            rtb_alamat_update.Text = alamat;
            txt_nohp_update.Text = nohp;

            cmb_fakultas_update.Items.AddRange(prodiList.Keys.ToArray());
            cmb_fakultas_update.Text = fakultas;

            cmb_prodi_update.Items.AddRange(prodiList[fakultas]);
            cmb_prodi_update.Text = prodi;
        }

        private void UpdateMahasiswa_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_fakultas_update_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmb_prodi_update.Items.Clear();
            cmb_prodi_update.Items.AddRange(prodiList[cmb_fakultas_update.Text]);
        }

        private void btn_simpan_update_Click(object sender, EventArgs e)
        {
            ak.Update(
                txt_nim_update.Text, txt_nama_update.Text,
                cmb_fakultas_update.Text, cmb_prodi_update.Text,
                rtb_alamat_update.Text, txt_nohp_update.Text
            );

            this.Close();
        }
    }
}
