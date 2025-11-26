using Application.DataAccess;
using System;
using System.Windows.Forms;


namespace Application.Forms
{
    public class FormCategories : Form
    {
        private CategoryRepository repo = new CategoryRepository();
        private int selectedId = 0;
        private DataGridView dgvCategories;
        private TextBox txtCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

        public FormCategories()
        {
            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            // Create controls
            dgvCategories = new DataGridView();
            txtCategory = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            // Setup form
            this.Text = "Categories";
            this.Size = new System.Drawing.Size(500, 300);

            // Setup DataGridView
            dgvCategories.Location = new System.Drawing.Point(12, 12);
            dgvCategories.Size = new System.Drawing.Size(460, 200);
            dgvCategories.CellClick += DgvCategories_CellClick;

            // Setup TextBox
            txtCategory.Location = new System.Drawing.Point(12, 230);
            txtCategory.Size = new System.Drawing.Size(200, 20);

            // Setup Buttons
            btnAdd.Location = new System.Drawing.Point(220, 228);
            btnAdd.Size = new System.Drawing.Size(75, 23);
            btnAdd.Text = "Add";
            btnAdd.Click += BtnAdd_Click;

            btnUpdate.Location = new System.Drawing.Point(301, 228);
            btnUpdate.Size = new System.Drawing.Size(75, 23);
            btnUpdate.Text = "Update";
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete.Location = new System.Drawing.Point(382, 228);
            btnDelete.Size = new System.Drawing.Size(75, 23);
            btnDelete.Text = "Delete";
            btnDelete.Click += BtnDelete_Click;

            // Add controls to form
            this.Controls.Add(dgvCategories);
            this.Controls.Add(txtCategory);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
        }

        private void LoadData()
        {
            dgvCategories.DataSource = repo.GetAll();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCategory.Text))
            {
                repo.Add(txtCategory.Text);
                LoadData();
                txtCategory.Clear();
            }
        }

        private void DgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCategories.Rows[e.RowIndex].Cells[0].Value != null)
            {
                selectedId = Convert.ToInt32(dgvCategories.Rows[e.RowIndex].Cells[0].Value);
                if (dgvCategories.Rows[e.RowIndex].Cells[1].Value != null)
                {
                    txtCategory.Text = dgvCategories.Rows[e.RowIndex].Cells[1].Value.ToString() ?? "";
                }
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId > 0 && !string.IsNullOrEmpty(txtCategory.Text))
            {
                repo.Update(selectedId, txtCategory.Text);
                LoadData();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId > 0)
            {
                repo.Delete(selectedId);
                LoadData();
                txtCategory.Clear();
            }
        }
    }
}