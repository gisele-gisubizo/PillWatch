namespace PillWatch.Views
{
    partial class MedicineForm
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
            lblTitle = new Label();
            lblName = new Label();
            lblCategory = new Label();
            lblQuantity = new Label();
            lblExpiryDate = new Label();
            lblLocation = new Label();
            lblNotes = new Label();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            nudQuantity = new NumericUpDown();
            dtpExpiryDate = new DateTimePicker();
            txtStorageLocation = new TextBox();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkGreen;
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(284, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Medicine";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 85);
            lblName.Name = "lblName";
            lblName.Size = new Size(149, 28);
            lblName.TabIndex = 1;
            lblName.Text = "Medicine Name";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(30, 150);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(92, 28);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(30, 215);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(88, 28);
            lblQuantity.TabIndex = 3;
            lblQuantity.Text = "Quantity";
            // 
            // lblExpiryDate
            // 
            lblExpiryDate.AutoSize = true;
            lblExpiryDate.Location = new Point(30, 280);
            lblExpiryDate.Name = "lblExpiryDate";
            lblExpiryDate.Size = new Size(111, 28);
            lblExpiryDate.TabIndex = 4;
            lblExpiryDate.Text = "Expiry Date";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(30, 345);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(160, 28);
            lblLocation.TabIndex = 5;
            lblLocation.Text = "Storage Location";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(30, 410);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(64, 28);
            lblNotes.TabIndex = 6;
            lblNotes.Text = "Notes";
            // 
            // txtName
            // 
            txtName.Location = new Point(30, 114);
            txtName.Name = "txtName";
            txtName.Size = new Size(500, 34);
            txtName.TabIndex = 7;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Tablets", "", "Capsules", "", "Syrup", "", "Cream", "", "Ointment", "", "Drops", "", "Powder", "", "Spray", "", "Other" });
            cmbCategory.Location = new Point(30, 181);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(500, 36);
            cmbCategory.TabIndex = 8;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(30, 246);
            nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(500, 34);
            nudQuantity.TabIndex = 9;
            nudQuantity.ThousandsSeparator = true;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpExpiryDate
            // 
            dtpExpiryDate.Format = DateTimePickerFormat.Custom;
            dtpExpiryDate.Location = new Point(30, 311);
            dtpExpiryDate.Name = "dtpExpiryDate";
            dtpExpiryDate.Size = new Size(500, 34);
            dtpExpiryDate.TabIndex = 10;
            // 
            // txtStorageLocation
            // 
            txtStorageLocation.Location = new Point(29, 373);
            txtStorageLocation.MaxLength = 150;
            txtStorageLocation.Name = "txtStorageLocation";
            txtStorageLocation.PlaceholderText = "e.g. Medicine cabinet";
            txtStorageLocation.Size = new Size(500, 34);
            txtStorageLocation.TabIndex = 11;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(30, 441);
            txtNotes.MaxLength = 2000;
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Optional inventory notes...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(500, 70);
            txtNotes.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(350, 530);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(180, 40);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Medicine";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gainsboro;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(220, 530);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // MedicineForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(636, 665);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(txtStorageLocation);
            Controls.Add(dtpExpiryDate);
            Controls.Add(nudQuantity);
            Controls.Add(cmbCategory);
            Controls.Add(txtName);
            Controls.Add(lblNotes);
            Controls.Add(lblLocation);
            Controls.Add(lblExpiryDate);
            Controls.Add(lblQuantity);
            Controls.Add(lblCategory);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MedicineForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "PillWatch - Add Medicine";
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private Label lblCategory;
        private Label lblQuantity;
        private Label lblExpiryDate;
        private Label lblLocation;
        private Label lblNotes;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private NumericUpDown nudQuantity;
        private DateTimePicker dtpExpiryDate;
        private TextBox txtStorageLocation;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
    }
}