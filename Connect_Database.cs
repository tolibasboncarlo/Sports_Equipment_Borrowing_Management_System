using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sports_Equipment_Borrowing_Management_System
{
    public class Connect_Database
    {
        public static MySqlConnection GetConnection()
        {
            string sql = "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            MySqlConnection conn = new MySqlConnection(sql);

            try
            {
                conn.Open();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("MySQL Connecttion:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return conn;
        }

        public static void getMaxID()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("Select Max(Borrower_Id) as maxID from borrowers", conn);
                    object result = cmd.ExecuteScalar();

                    Instantiate.recordChecker.MaxID = result != DBNull.Value ? Convert.ToInt32(result) + 1 : 2024001;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "General Error:\n" + ex.ToString(),
                    "Error"
                );
            }
        }
       

        public static void getMaxIDEquipments()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("Select Max(equipment_Id) as maxID from equipments", conn);
                    object result = cmd.ExecuteScalar();

                    Instantiate.recordChecker.MaxID = result != DBNull.Value ? Convert.ToInt32(result) + 1 : 101;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "General Error:\n" + ex.ToString(),
                    "Error"
                );
            }
        }
        public static void saveUpdateDeleteData(string query, Dictionary<string, object> parameters)
        {
            MySqlConnection conn = null;
            bool success = false;

            try
            {
                conn = GetConnection();

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        if (param.Key != "@command")
                        {
                            cmd.Parameters.AddWithValue(
                                param.Key,
                                param.Value ?? DBNull.Value
                            );
                        }
                    }

                    success = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                string key = "@command";

                if (parameters.ContainsKey(key))
                {
                    object value = parameters[key];
                    //displayInsertUpdateDelete(value);
                }

                // Close the connection
                conn.Close();
            }
        }

        public static Borrowers_Class searchAndGetPersonalInfo(string query, Dictionary<string, object> parameters)
        {
            Borrowers_Class borrowersClass= null;
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    try
                    {
                        // Add parameters to the command
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value);
                        }

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Ensure only one row is retrieved
                            {
                                // Create a new PersonalInfo object and populate its properties
                                borrowersClass = new Borrowers_Class
                                {
                                    Borrower_Id = Convert.ToInt32(reader["Borrower_Id"]),
                                    Student_Id = reader["Student_Id"].ToString(),
                                    FirstName = reader["First_Name"].ToString(),
                                    MiddleName = reader["Middle_Name"].ToString(),
                                    LastName = reader["Last_Name"].ToString(),
                                    Course = reader["Course"].ToString(),
                                    Year_Level = reader["Year_Level"].ToString(),
                                    Contact_No = reader["Contact_No"].ToString(),
                                };
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error !! \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }   
                    finally
                    {
                        // Close the connection
                        conn.Close();
                    }
                }
            }
            return borrowersClass;
        }
        public static Equipment_Class searchAndGetEquipmentInfo(string query, Dictionary<string, object> parameters)
        {
            Equipment_Class equipmentClass = null;
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    try
                    {
                        // Add parameters to the command
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value);
                        }

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Ensure only one row is retrieved
                            {
                                // Create a new PersonalInfo object and populate its properties
                                equipmentClass = new Equipment_Class
                                {
                                    equipment_id = Convert.ToInt32(reader["equipment_id"]),
                                    equipment_name = reader["Equipment_Name"].ToString(),
                                    category = reader["Category"].ToString(),
                                    total_quantity = Convert.ToInt32(reader["Total_Quantity"]),
                                    available_quantity = Convert.ToInt32(reader["Available_Quantity"])
                                };
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error !! \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        // Close the connection
                        conn.Close();
                    }
                }
            }
            return equipmentClass;
        }
        public static void displayData(DataGridView dataGridView)
        {
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM borrowers", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView.DataSource = dt;

                    //string query = "SELECT Id, Student_Id, CONCAT(First_Name, ' ', IFNULL(Middle_Name, ''), ' ', Last_Name) AS 'Full Name', Course_Year, Contact_No FROM borrowers;";

                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error !! \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    // Handle any other exceptions
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    // Close the connection
                    conn.Close();
                }
            }
        }
        public static void displayDataEquipments(DataGridView dataGridView)
        {
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM equipments", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView.DataSource = dt;

                    //string query = "SELECT Id, Student_Id, CONCAT(First_Name, ' ', IFNULL(Middle_Name, ''), ' ', Last_Name) AS 'Full Name', Course_Year, Contact_No FROM borrowers;";

                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error !! \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    // Handle any other exceptions
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    // Close the connection
                    conn.Close();
                }
            }
        }



        public static void displayInsertUpdateDelete(object value)
        {
            if (value is string command)
            {
                string message = null;

                if (command.Equals("insert",
                    StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Inserted!";
                }
                else if (command.Equals("update",
                    StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Updated!";
                }
                else if (command.Equals("delete",
                    StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Deleted!";
                }

                if (message != null)
                {
                    MessageBox.Show(
                        message,
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }
    }


}
