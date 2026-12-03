using PillWatch.Models;
using PillWatch.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PillWatch.Views
{
    public partial class MedicineForm : Form
    {
        private readonly MedicineController controller = new MedicineController();
        private bool isEditMode = false;
        private int medicineId = 0;
        public MedicineForm()
        {
            InitializeComponent();
        }
        public MedicineForm(Medicine medicine) : this()
        {
            isEditMode = true;
            medicineId = medicine.Id;

            this.Text = "PillWatch - Edit Medicine";

            lblTitle.Text = "Edit Medicine";
            btnSave.Text = "Save Changes";

            txtName.Text = medicine.Name;
            cmbCategory.Text = medicine.Category;
            nudQuantity.Value = medicine.Quantity;
            dtpExpiryDate.Value = medicine.ExpiryDate;
            txtStorageLocation.Text = medicine.StorageLocation;
            txtNotes.Text = medicine.Notes;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Medicine medicine = new Medicine
                {
                    Id = medicineId,
                    Name = txtName.Text.Trim(),
                    Category = cmbCategory.Text,
                    Quantity = (int)nudQuantity.Value,
                    ExpiryDate = dtpExpiryDate.Value.Date,
                    StorageLocation = txtStorageLocation.Text.Trim(),
                    Notes = txtNotes.Text.Trim()
                };

                bool saved;

                if (isEditMode)
                {
                    saved = controller.UpdateMedicine(medicine);
                }
                else
                {
                    saved = controller.AddMedicine(medicine);
                }

                if (saved)
                {
                    string message = isEditMode
                        ? "Medicine updated successfully!"
                        : "Medicine added successfully!";

                    MessageBox.Show(
                        message,
                        "PillWatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "The medicine could not be saved.",
                        "PillWatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "PillWatch Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
