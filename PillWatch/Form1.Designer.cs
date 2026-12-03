namespace PillWatch
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnTestConnection = new Button();
            dgvMedicines = new DataGridView();
            btnLoadMedicines = new Button();
            btnAddMedicine = new Button();
            btnEditMedicine = new Button();
            btnDeleteMedicine = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnClearSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            SuspendLayout();
            // 
            // btnTestConnection
            // 
            btnTestConnection.Location = new Point(54, 36);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(238, 40);
            btnTestConnection.TabIndex = 0;
            btnTestConnection.Text = "Test Database Connection";
            btnTestConnection.UseVisualStyleBackColor = true;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // dgvMedicines
            // 
            dgvMedicines.AllowUserToAddRows = false;
            dgvMedicines.AllowUserToDeleteRows = false;
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicines.Location = new Point(54, 150);
            dgvMedicines.MultiSelect = false;
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.ReadOnly = true;
            dgvMedicines.RowHeadersWidth = 62;
            dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicines.Size = new Size(935, 362);
            dgvMedicines.TabIndex = 1;
            dgvMedicines.CellContentClick += dgvMedicines_CellContentClick;
            // 
            // btnLoadMedicines
            // 
            btnLoadMedicines.BackColor = Color.Gainsboro;
            btnLoadMedicines.Cursor = Cursors.Hand;
            btnLoadMedicines.ForeColor = Color.Black;
            btnLoadMedicines.Location = new Point(298, 36);
            btnLoadMedicines.Name = "btnLoadMedicines";
            btnLoadMedicines.Size = new Size(150, 40);
            btnLoadMedicines.TabIndex = 2;
            btnLoadMedicines.Text = "Refresh";
            btnLoadMedicines.UseVisualStyleBackColor = false;
            btnLoadMedicines.Click += btnLoadMedicines_Click;
            // 
            // btnAddMedicine
            // 
            btnAddMedicine.BackColor = Color.SeaGreen;
            btnAddMedicine.Cursor = Cursors.Hand;
            btnAddMedicine.FlatStyle = FlatStyle.Flat;
            btnAddMedicine.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddMedicine.ForeColor = Color.White;
            btnAddMedicine.Location = new Point(454, 36);
            btnAddMedicine.Name = "btnAddMedicine";
            btnAddMedicine.Size = new Size(170, 40);
            btnAddMedicine.TabIndex = 3;
            btnAddMedicine.Text = "Add Medicine";
            btnAddMedicine.UseVisualStyleBackColor = false;
            btnAddMedicine.Click += btnAddMedicine_Click;
            // 
            // btnEditMedicine
            // 
            btnEditMedicine.BackColor = Color.SteelBlue;
            btnEditMedicine.Cursor = Cursors.Hand;
            btnEditMedicine.FlatStyle = FlatStyle.Flat;
            btnEditMedicine.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditMedicine.ForeColor = Color.White;
            btnEditMedicine.Location = new Point(630, 36);
            btnEditMedicine.Name = "btnEditMedicine";
            btnEditMedicine.Size = new Size(152, 40);
            btnEditMedicine.TabIndex = 4;
            btnEditMedicine.Text = "Edit Medicine";
            btnEditMedicine.UseVisualStyleBackColor = false;
            btnEditMedicine.Click += btnEditMedicine_Click;
            // 
            // btnDeleteMedicine
            // 
            btnDeleteMedicine.BackColor = Color.Firebrick;
            btnDeleteMedicine.Cursor = Cursors.Hand;
            btnDeleteMedicine.FlatStyle = FlatStyle.Flat;
            btnDeleteMedicine.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteMedicine.ForeColor = Color.White;
            btnDeleteMedicine.Location = new Point(788, 36);
            btnDeleteMedicine.Name = "btnDeleteMedicine";
            btnDeleteMedicine.Size = new Size(201, 40);
            btnDeleteMedicine.TabIndex = 5;
            btnDeleteMedicine.Text = "Remove Medicine";
            btnDeleteMedicine.UseVisualStyleBackColor = false;
            btnDeleteMedicine.Click += btnDeleteMedicine_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(54, 103);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(173, 28);
            lblSearch.TabIndex = 6;
            lblSearch.Text = "Search Medicine:";
            lblSearch.Click += label1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(243, 100);
            txtSearch.MaxLength = 150;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Enter medicine name...";
            txtSearch.Size = new Size(300, 34);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnClearSearch
            // 
            btnClearSearch.BackColor = Color.Gainsboro;
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Location = new Point(570, 101);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(90, 30);
            btnClearSearch.TabIndex = 8;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1022, 538);
            Controls.Add(btnClearSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDeleteMedicine);
            Controls.Add(btnEditMedicine);
            Controls.Add(btnAddMedicine);
            Controls.Add(btnLoadMedicines);
            Controls.Add(dgvMedicines);
            Controls.Add(btnTestConnection);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTestConnection;
        private DataGridView dgvMedicines;
        private Button btnLoadMedicines;
        private Button btnAddMedicine;
        private Button btnEditMedicine;
        private Button btnDeleteMedicine;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnClearSearch;
    }
}
