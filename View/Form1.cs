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

namespace TugasCRUD.View
{
    public partial class Form1 : Form
    {
        AkademikController ak = new AkademikController();
        public Form1()
        {
            InitializeComponent();

        }
        //void LoadData()
        //{
        //    dataGridView1.DataSource = ak.GetMahasiswa();
        //}

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ak.GetMahasiswa();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            int gridWidth = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible)
                             + dataGridView1.RowHeadersWidth + 10;

            dataGridView1.Width = gridWidth;
            this.ClientSize = new Size(gridWidth + 5, this.ClientSize.Height);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_create_Click(object sender, EventArgs e)
        {
            new CreateMahasiswa().ShowDialog();
            
            Form1_Load(sender, e);
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string nim = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                string nama = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string fakultas = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                string prodi = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                string alamat = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                string nohp = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();

                UpdateMahasiswa updateForm = new UpdateMahasiswa(
                    nim, nama, fakultas, prodi, alamat, nohp
                );
                updateForm.ShowDialog();
                Form1_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Pilih data dulu!");
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string nim = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                ak.Delete(nim);
                Form1_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Pilih data dulu!");
            }
        }
    }
}
