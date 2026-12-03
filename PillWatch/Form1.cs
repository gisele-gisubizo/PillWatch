using PillWatch.Models;
using PillWatch.Views;
using PillWatch.Controllers;
using PillWatch.Data;
namespace PillWatch
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void LoadMedicines()
        {
            try
            {
                MedicineController controller =
                    new MedicineController();

                dgvMedicines.DataSource =
                    controller.SearchMedicines(txtSearch.Text);

                dgvMedicines.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load medicines: " + ex.Message,
                    "PillWatch Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    MessageBox.Show(
                        "Database connected successfully!",
                        "PillWatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Connection failed: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgvMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoadMedicines_Click(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                using (MedicineForm medicineForm = new MedicineForm())
                {
                    if (medicineForm.ShowDialog(this) == DialogResult.OK)
                    {
                        MedicineController controller = new MedicineController();

                        LoadMedicines();
                    }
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

        private void btnEditMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMedicines.SelectedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Please select a medicine to edit.",
                        "PillWatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                Medicine? selectedMedicine =
                    dgvMedicines.SelectedRows[0].DataBoundItem as Medicine;

                if (selectedMedicine == null)
                {
                    MessageBox.Show("Unable to retrieve the selected medicine.");
                    return;
                }

                using (MedicineForm medicineForm =
                    new MedicineForm(selectedMedicine))
                {
                    if (medicineForm.ShowDialog(this) == DialogResult.OK)
                    {
                        MedicineController controller =
                            new MedicineController();

                        LoadMedicines();
                    }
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

        private void btnDeleteMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                // Check whether a medicine is selected
                if (dgvMedicines.SelectedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Please select a medicine to remove.",
                        "PillWatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Retrieve the selected medicine
                Medicine? selectedMedicine =
                    dgvMedicines.SelectedRows[0].DataBoundItem as Medicine;

                if (selectedMedicine == null)
                {
                    MessageBox.Show(
                        "Unable to retrieve the selected medicine."
                    );

                    return;
                }

                // Ask for confirmation
                DialogResult confirmation = MessageBox.Show(
                    $"Are you sure you want to remove {selectedMedicine.Name} " +
                    "from the household inventory?\n\n" +
                    "This action cannot be undone.",
                    "Confirm Removal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2
                );

                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                // Delete the selected medicine
                MedicineController controller = new MedicineController();

                bool deleted = controller.DeleteMedicine(selectedMedicine.Id);

                if (deleted)
                {
                    MessageBox.Show(
                        "Medicine removed successfully!",
                        "PillWatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Refresh the medicine list
                    LoadMedicines();
                }
                else
                {
                    MessageBox.Show(
                        "The medicine could not be removed.",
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

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }
    }
}
