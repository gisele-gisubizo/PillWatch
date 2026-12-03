using System.Linq;
using System;
using System.Collections.Generic;
using PillWatch.Models;

namespace PillWatch.Controllers
{
    public class MedicineController
    {
        private readonly MedicineRepository repository;

        public MedicineController()
        {
            repository = new MedicineRepository();
        }

        // READ: Retrieve all medicines
        public List<Medicine> GetAllMedicines()
        {
            return repository.GetAllMedicines();
        }
        public List<Medicine> SearchMedicines(string keyword)
        {
            List<Medicine> medicines = repository.GetAllMedicines();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return medicines;
            }

            keyword = keyword.Trim();

            return medicines.Where(m =>
                m.Name.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase
                )
            ).ToList();
        }

        // CREATE: Add a medicine
        public bool AddMedicine(Medicine medicine)
        {
            ValidateMedicine(medicine);

            return repository.AddMedicine(medicine);
        }

        // UPDATE: Edit a medicine
        public bool UpdateMedicine(Medicine medicine)
        {
            if (medicine.Id <= 0)
            {
                throw new Exception("Invalid medicine ID.");
            }

            ValidateMedicine(medicine);

            return repository.UpdateMedicine(medicine);
        }

        // DELETE: Remove a medicine
        public bool DeleteMedicine(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Invalid medicine ID.");
            }

            return repository.DeleteMedicine(id);
        }

        // Shared validation method
        private void ValidateMedicine(Medicine medicine)
        {
            if (string.IsNullOrWhiteSpace(medicine.Name))
            {
                throw new Exception("Please enter the medicine name.");
            }

            if (string.IsNullOrWhiteSpace(medicine.Category))
            {
                throw new Exception("Please select a category.");
            }

            if (medicine.Quantity <= 0)
            {
                throw new Exception("Quantity must be greater than zero.");
            }

            if (medicine.Name.Length > 150)
            {
                throw new Exception("Medicine name is too long.");
            }

            if (medicine.Category.Length > 100)
            {
                throw new Exception("Category is too long.");
            }

            if (medicine.StorageLocation.Length > 150)
            {
                throw new Exception("Storage location is too long.");
            }
        }
    }
}