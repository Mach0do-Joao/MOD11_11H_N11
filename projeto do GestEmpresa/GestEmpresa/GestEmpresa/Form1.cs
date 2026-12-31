using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestEmpresa
{
    public partial class frm_JanelaPrincipal : Form
    {
        public frm_JanelaPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgv_Empregados.Columns.Clear();
            dgv_Empregados.AutoGenerateColumns = false;

            dgv_Empregados.AllowUserToAddRows = false;
            dgv_Empregados.AllowUserToDeleteRows = false;
            dgv_Empregados.ReadOnly = true;
            dgv_Empregados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_Empregados.MultiSelect = false;
            dgv_Empregados.RowHeadersVisible = false;

            dgv_Empregados.Columns.Add("ID", "ID");
            dgv_Empregados.Columns.Add("Nome", "Nome");
            dgv_Empregados.Columns.Add("Localidade", "Localidade");

            DataGridViewTextBoxColumn colCargo = new DataGridViewTextBoxColumn();
            colCargo.Name = "Cargo";
            colCargo.HeaderText = "Cargo";
            colCargo.DefaultCellStyle.Font = new Font(dgv_Empregados.Font, FontStyle.Italic);
            dgv_Empregados.Columns.Add(colCargo);

            dgv_Empregados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Opcional: dados de teste para verificar o visual
            dgv_Empregados.Rows.Add("1", "Carlos Almeida", "Viseu", "Programador");
        }

        private void AtualizarLista()
        {
            dgv_Empregados.Rows.Clear();

            foreach (Empregado emp in empregados)
            {
                dgv_Empregados.Rows.Add(emp.Id, emp.Nome, emp.Localidade, emp.Cargo);
            }
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (dgv_Empregados.CurrentRow == null)
            {
                MessageBox.Show("Selecione um empregado primeiro.", "GestEmpresa");
                return;
            }

            int linha = dgv_Empregados.CurrentRow.Index;
            Empregado emp = empregados[linha];

            DialogResult resposta = MessageBox.Show(
                "Remover o " + emp.Cargo + " " + emp.Nome + "?",
                "GestEmpresa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                empregados.RemoveAt(linha);
                AtualizarLista();
            }
        }
    }
}