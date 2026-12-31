namespace GestEmpresa
{
    partial class Frm_NovoEmpregado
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
            this.lblCargo = new System.Windows.Forms.Label();
            this.lbl_Id = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lbl_Email = new System.Windows.Forms.Label();
            this.lbl_Telefone = new System.Windows.Forms.Label();
            this.cmbCargo = new System.Windows.Forms.ComboBox();
            this.txt_Id = new System.Windows.Forms.TextBox();
            this.chk_Editar = new System.Windows.Forms.CheckBox();
            this.txt_Nome = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txt_Telefone = new System.Windows.Forms.TextBox();
            this.lbl_DataNascimento = new System.Windows.Forms.Label();
            this.dtp_DataNascimento = new System.Windows.Forms.DateTimePicker();
            this.grpMorada = new System.Windows.Forms.GroupBox();
            this.txt_Rua = new System.Windows.Forms.TextBox();
            this.txt_CodigoPostal = new System.Windows.Forms.TextBox();
            this.txt_Localidade = new System.Windows.Forms.TextBox();
            this.btn_Cancelar = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.grpMorada.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCargo
            // 
            this.lblCargo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCargo.Location = new System.Drawing.Point(7, 31);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.Size = new System.Drawing.Size(100, 23);
            this.lblCargo.TabIndex = 0;
            this.lblCargo.Text = "Cargo";
            this.lblCargo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Id
            // 
            this.lbl_Id.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Id.Location = new System.Drawing.Point(269, 27);
            this.lbl_Id.Name = "lbl_Id";
            this.lbl_Id.Size = new System.Drawing.Size(100, 31);
            this.lbl_Id.TabIndex = 1;
            this.lbl_Id.Text = "ID";
            this.lbl_Id.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNome
            // 
            this.lblNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Location = new System.Drawing.Point(19, 85);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(74, 23);
            this.lblNome.TabIndex = 2;
            this.lblNome.Text = "Nome";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Email
            // 
            this.lbl_Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Email.Location = new System.Drawing.Point(6, 128);
            this.lbl_Email.Name = "lbl_Email";
            this.lbl_Email.Size = new System.Drawing.Size(97, 31);
            this.lbl_Email.TabIndex = 3;
            this.lbl_Email.Text = "Email";
            this.lbl_Email.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Telefone
            // 
            this.lbl_Telefone.CausesValidation = false;
            this.lbl_Telefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Telefone.Location = new System.Drawing.Point(348, 136);
            this.lbl_Telefone.Name = "lbl_Telefone";
            this.lbl_Telefone.Size = new System.Drawing.Size(100, 23);
            this.lbl_Telefone.TabIndex = 4;
            this.lbl_Telefone.Text = "Telefone";
            this.lbl_Telefone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Telefone.Click += new System.EventHandler(this.lbl_Telefone_Click);
            // 
            // cmbCargo
            // 
            this.cmbCargo.FormattingEnabled = true;
            this.cmbCargo.Location = new System.Drawing.Point(117, 32);
            this.cmbCargo.Name = "cmbCargo";
            this.cmbCargo.Size = new System.Drawing.Size(121, 21);
            this.cmbCargo.TabIndex = 5;
            this.cmbCargo.Text = "cmbCargo";
            // 
            // txt_Id
            // 
            this.txt_Id.Location = new System.Drawing.Point(351, 32);
            this.txt_Id.Name = "txt_Id";
            this.txt_Id.Size = new System.Drawing.Size(65, 20);
            this.txt_Id.TabIndex = 6;
            this.txt_Id.Text = "txtId";
            // 
            // chk_Editar
            // 
            this.chk_Editar.AutoSize = true;
            this.chk_Editar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_Editar.Location = new System.Drawing.Point(461, 34);
            this.chk_Editar.Name = "chk_Editar";
            this.chk_Editar.Size = new System.Drawing.Size(59, 17);
            this.chk_Editar.TabIndex = 7;
            this.chk_Editar.Text = "Editar";
            this.chk_Editar.UseVisualStyleBackColor = true;
            // 
            // txt_Nome
            // 
            this.txt_Nome.Location = new System.Drawing.Point(109, 87);
            this.txt_Nome.Name = "txt_Nome";
            this.txt_Nome.Size = new System.Drawing.Size(430, 20);
            this.txt_Nome.TabIndex = 8;
            this.txt_Nome.Text = "txtNome";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(106, 135);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(255, 20);
            this.textBox1.TabIndex = 9;
            // 
            // txt_Telefone
            // 
            this.txt_Telefone.Location = new System.Drawing.Point(439, 135);
            this.txt_Telefone.Name = "txt_Telefone";
            this.txt_Telefone.Size = new System.Drawing.Size(100, 20);
            this.txt_Telefone.TabIndex = 10;
            this.txt_Telefone.Text = "txtTelefone";
            // 
            // lbl_DataNascimento
            // 
            this.lbl_DataNascimento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DataNascimento.Location = new System.Drawing.Point(265, 186);
            this.lbl_DataNascimento.Name = "lbl_DataNascimento";
            this.lbl_DataNascimento.Size = new System.Drawing.Size(128, 23);
            this.lbl_DataNascimento.TabIndex = 11;
            this.lbl_DataNascimento.Text = "Data Nascimento";
            this.lbl_DataNascimento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtp_DataNascimento
            // 
            this.dtp_DataNascimento.Location = new System.Drawing.Point(398, 189);
            this.dtp_DataNascimento.Name = "dtp_DataNascimento";
            this.dtp_DataNascimento.Size = new System.Drawing.Size(145, 20);
            this.dtp_DataNascimento.TabIndex = 12;
            // 
            // grpMorada
            // 
            this.grpMorada.Controls.Add(this.txt_Localidade);
            this.grpMorada.Controls.Add(this.txt_CodigoPostal);
            this.grpMorada.Controls.Add(this.txt_Rua);
            this.grpMorada.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMorada.Location = new System.Drawing.Point(74, 225);
            this.grpMorada.Name = "grpMorada";
            this.grpMorada.Size = new System.Drawing.Size(470, 99);
            this.grpMorada.TabIndex = 13;
            this.grpMorada.TabStop = false;
            this.grpMorada.Text = "Morada";
            // 
            // txt_Rua
            // 
            this.txt_Rua.Location = new System.Drawing.Point(7, 20);
            this.txt_Rua.Name = "txt_Rua";
            this.txt_Rua.Size = new System.Drawing.Size(457, 20);
            this.txt_Rua.TabIndex = 0;
            this.txt_Rua.Text = "txtRua";
            // 
            // txt_CodigoPostal
            // 
            this.txt_CodigoPostal.Location = new System.Drawing.Point(7, 56);
            this.txt_CodigoPostal.Name = "txt_CodigoPostal";
            this.txt_CodigoPostal.Size = new System.Drawing.Size(212, 20);
            this.txt_CodigoPostal.TabIndex = 1;
            this.txt_CodigoPostal.Text = "txtCodigoPostal";
            // 
            // txt_Localidade
            // 
            this.txt_Localidade.Location = new System.Drawing.Point(277, 56);
            this.txt_Localidade.Name = "txt_Localidade";
            this.txt_Localidade.Size = new System.Drawing.Size(149, 20);
            this.txt_Localidade.TabIndex = 2;
            this.txt_Localidade.Text = "txtLocalidade";
            // 
            // btn_Cancelar
            // 
            this.btn_Cancelar.Location = new System.Drawing.Point(310, 357);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Size = new System.Drawing.Size(94, 37);
            this.btn_Cancelar.TabIndex = 14;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(426, 357);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(94, 37);
            this.btnOk.TabIndex = 15;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // Frm_NovoEmpregado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 433);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.grpMorada);
            this.Controls.Add(this.dtp_DataNascimento);
            this.Controls.Add(this.lbl_DataNascimento);
            this.Controls.Add(this.txt_Telefone);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txt_Nome);
            this.Controls.Add(this.chk_Editar);
            this.Controls.Add(this.txt_Id);
            this.Controls.Add(this.cmbCargo);
            this.Controls.Add(this.lbl_Telefone);
            this.Controls.Add(this.lbl_Email);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lbl_Id);
            this.Controls.Add(this.lblCargo);
            this.Name = "Frm_NovoEmpregado";
            this.Text = "Novo Empregado";
            this.grpMorada.ResumeLayout(false);
            this.grpMorada.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Label lbl_Id;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lbl_Email;
        private System.Windows.Forms.Label lbl_Telefone;
        private System.Windows.Forms.ComboBox cmbCargo;
        private System.Windows.Forms.TextBox txt_Id;
        private System.Windows.Forms.CheckBox chk_Editar;
        private System.Windows.Forms.TextBox txt_Nome;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txt_Telefone;
        private System.Windows.Forms.Label lbl_DataNascimento;
        private System.Windows.Forms.DateTimePicker dtp_DataNascimento;
        private System.Windows.Forms.GroupBox grpMorada;
        private System.Windows.Forms.TextBox txt_Localidade;
        private System.Windows.Forms.TextBox txt_CodigoPostal;
        private System.Windows.Forms.TextBox txt_Rua;
        private System.Windows.Forms.Button btn_Cancelar;
        private System.Windows.Forms.Button btnOk;
    }
}