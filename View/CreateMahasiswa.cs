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
    public partial class CreateMahasiswa : Form
    {
        AkademikController ak = new AkademikController();

        Dictionary<string, string[]> prodiList = new Dictionary<string, string[]>()
        {
            {"Fakultas Teknik", new[]{"Teknik Industri","Teknik Informatika"}},
            {"Fakultas Ekonomi", new[]{"Manajemen","Akuntansi"}},
            {"Fakultas Kedokteran", new[]{"Kedokteran Umum","Keperawatan"}}
        };

        public CreateMahasiswa()
        {
            InitializeComponent();
            cmb_fakultas.Items.AddRange(prodiList.Keys.ToArray());
        }

        private void CreateMahasiswa_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cmb_fakultas_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmb_prodi.Items.Clear();
            cmb_prodi.Items.AddRange(prodiList[cmb_fakultas.Text]);
        }

        private void btn_simpan_create_Click(object sender, EventArgs e)
        {
            ak.Create(
               txt_nim.Text, txt_nama.Text,
               cmb_fakultas.Text, cmb_prodi.Text,
               rtb_alamat.Text, txt_nohp.Text
           );

            this.Close();
        }

        private void btn_batal_create_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
