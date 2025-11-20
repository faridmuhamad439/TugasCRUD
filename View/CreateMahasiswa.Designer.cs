namespace TugasCRUD.View
{
    partial class CreateMahasiswa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_nim = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmb_fakultas = new System.Windows.Forms.ComboBox();
            this.cmb_prodi = new System.Windows.Forms.ComboBox();
            this.txt_nama = new System.Windows.Forms.TextBox();
            this.rtb_alamat = new System.Windows.Forms.RichTextBox();
            this.txt_nohp = new System.Windows.Forms.TextBox();
            this.btn_batal_create = new System.Windows.Forms.Button();
            this.btn_simpan_create = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(482, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(685, 76);
            this.label1.TabIndex = 0;
            this.label1.Text = "TAMBAH MAHASISWA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(399, 151);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 39);
            this.label2.TabIndex = 1;
            this.label2.Text = "NIM : ";
            // 
            // txt_nim
            // 
            this.txt_nim.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txt_nim.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_nim.Location = new System.Drawing.Point(548, 152);
            this.txt_nim.Name = "txt_nim";
            this.txt_nim.Size = new System.Drawing.Size(635, 38);
            this.txt_nim.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(377, 699);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 39);
            this.label3.TabIndex = 3;
            this.label3.Text = "NO HP :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(348, 528);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(158, 39);
            this.label4.TabIndex = 4;
            this.label4.Text = "ALAMAT :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(377, 420);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 39);
            this.label5.TabIndex = 5;
            this.label5.Text = "PRODI :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(324, 321);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(182, 39);
            this.label6.TabIndex = 6;
            this.label6.Text = "FAKULTAS :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(375, 239);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(128, 39);
            this.label7.TabIndex = 7;
            this.label7.Text = "NAMA :";
            // 
            // cmb_fakultas
            // 
            this.cmb_fakultas.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.cmb_fakultas.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cmb_fakultas.FormattingEnabled = true;
            this.cmb_fakultas.Location = new System.Drawing.Point(548, 321);
            this.cmb_fakultas.Name = "cmb_fakultas";
            this.cmb_fakultas.Size = new System.Drawing.Size(635, 39);
            this.cmb_fakultas.TabIndex = 8;
            this.cmb_fakultas.SelectedIndexChanged += new System.EventHandler(this.cmb_fakultas_SelectedIndexChanged);
            // 
            // cmb_prodi
            // 
            this.cmb_prodi.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.cmb_prodi.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cmb_prodi.FormattingEnabled = true;
            this.cmb_prodi.Location = new System.Drawing.Point(548, 420);
            this.cmb_prodi.Name = "cmb_prodi";
            this.cmb_prodi.Size = new System.Drawing.Size(635, 39);
            this.cmb_prodi.TabIndex = 9;
            // 
            // txt_nama
            // 
            this.txt_nama.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txt_nama.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_nama.Location = new System.Drawing.Point(548, 240);
            this.txt_nama.Name = "txt_nama";
            this.txt_nama.Size = new System.Drawing.Size(635, 38);
            this.txt_nama.TabIndex = 10;
            // 
            // rtb_alamat
            // 
            this.rtb_alamat.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.rtb_alamat.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.rtb_alamat.Location = new System.Drawing.Point(548, 528);
            this.rtb_alamat.Name = "rtb_alamat";
            this.rtb_alamat.Size = new System.Drawing.Size(635, 136);
            this.rtb_alamat.TabIndex = 11;
            this.rtb_alamat.Text = "";
            // 
            // txt_nohp
            // 
            this.txt_nohp.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txt_nohp.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_nohp.Location = new System.Drawing.Point(548, 699);
            this.txt_nohp.Name = "txt_nohp";
            this.txt_nohp.Size = new System.Drawing.Size(635, 38);
            this.txt_nohp.TabIndex = 12;
            // 
            // btn_batal_create
            // 
            this.btn_batal_create.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btn_batal_create.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_batal_create.Location = new System.Drawing.Point(581, 768);
            this.btn_batal_create.Name = "btn_batal_create";
            this.btn_batal_create.Size = new System.Drawing.Size(245, 62);
            this.btn_batal_create.TabIndex = 29;
            this.btn_batal_create.Text = "BATAL";
            this.btn_batal_create.UseVisualStyleBackColor = false;
            this.btn_batal_create.Click += new System.EventHandler(this.btn_batal_create_Click);
            // 
            // btn_simpan_create
            // 
            this.btn_simpan_create.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btn_simpan_create.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_simpan_create.Location = new System.Drawing.Point(862, 768);
            this.btn_simpan_create.Name = "btn_simpan_create";
            this.btn_simpan_create.Size = new System.Drawing.Size(245, 62);
            this.btn_simpan_create.TabIndex = 28;
            this.btn_simpan_create.Text = "SIMPAN";
            this.btn_simpan_create.UseVisualStyleBackColor = false;
            this.btn_simpan_create.Click += new System.EventHandler(this.btn_simpan_create_Click);
            // 
            // CreateMahasiswa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1657, 906);
            this.Controls.Add(this.btn_batal_create);
            this.Controls.Add(this.btn_simpan_create);
            this.Controls.Add(this.txt_nohp);
            this.Controls.Add(this.rtb_alamat);
            this.Controls.Add(this.txt_nama);
            this.Controls.Add(this.cmb_prodi);
            this.Controls.Add(this.cmb_fakultas);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_nim);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "CreateMahasiswa";
            this.Text = "CreateMahasiswa";
            this.Load += new System.EventHandler(this.CreateMahasiswa_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_nim;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_fakultas;
        private System.Windows.Forms.ComboBox cmb_prodi;
        private System.Windows.Forms.TextBox txt_nama;
        private System.Windows.Forms.RichTextBox rtb_alamat;
        private System.Windows.Forms.TextBox txt_nohp;
        private System.Windows.Forms.Button btn_batal_create;
        private System.Windows.Forms.Button btn_simpan_create;
    }
}