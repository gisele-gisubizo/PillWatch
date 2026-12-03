using System;
using System.Collections.Generic;
using MySqlConnector;
using PillWatch.Data;

namespace PillWatch.Models
{
    public class MedicineRepository
    {
        // READ: Retrieve all medicines
        public List<Medicine> GetAllMedicines()
        {
            List<Medicine> medicines = new List<Medicine>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM medicines ORDER BY expiry_date ASC";

                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Medicine medicine = new Medicine
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Name = reader["name"].ToString() ?? "",
                            Category = reader["category"].ToString() ?? "",
                            Quantity = Convert.ToInt32(reader["quantity"]),
                            ExpiryDate = Convert.ToDateTime(reader["expiry_date"]),
                            StorageLocation = reader["storage_location"].ToString() ?? "",
                            Notes = reader["notes"].ToString() ?? "",
                            CreatedAt = Convert.ToDateTime(reader["created_at"])
                        };

                        medicines.Add(medicine);
                    }
                }
            }

            return medicines;
        }

        // CREATE: Add a new medicine
        public bool AddMedicine(Medicine medicine)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO medicines
                    (name, category, quantity, expiry_date,
                    storage_location, notes)
                    VALUES
                    (@name, @category, @quantity, @expiry_date,
                    @storage_location, @notes)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", medicine.Name);
                    command.Parameters.AddWithValue("@category", medicine.Category);
                    command.Parameters.AddWithValue("@quantity", medicine.Quantity);
                    command.Parameters.AddWithValue("@expiry_date", medicine.ExpiryDate.Date);
                    command.Parameters.AddWithValue("@storage_location", medicine.StorageLocation);
                    command.Parameters.AddWithValue("@notes", medicine.Notes);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // UPDATE: Modify an existing medicine
        public bool UpdateMedicine(Medicine medicine)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"UPDATE medicines SET
                    name = @name,
                    category = @category,
                    quantity = @quantity,
                    expiry_date = @expiry_date,
                    storage_location = @storage_location,
                    notes = @notes
                    WHERE id = @id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", medicine.Id);
                    command.Parameters.AddWithValue("@name", medicine.Name);
                    command.Parameters.AddWithValue("@category", medicine.Category);
                    command.Parameters.AddWithValue("@quantity", medicine.Quantity);
                    command.Parameters.AddWithValue("@expiry_date", medicine.ExpiryDate.Date);
                    command.Parameters.AddWithValue("@storage_location", medicine.StorageLocation);
                    command.Parameters.AddWithValue("@notes", medicine.Notes);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // DELETE: Remove an existing medicine
        public bool DeleteMedicine(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM medicines WHERE id = @id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}