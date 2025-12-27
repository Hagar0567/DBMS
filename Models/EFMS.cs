using Microsoft.Data.SqlClient;
using System.Data;
using System.Transactions;

namespace dashProject.Models
{
    public class EFMS
    {
        private readonly string ConnectionString =
            "Server=SQL6032.site4now.net,1433;" +
            "Database=db_ac28c5_m0hamedibrahim;" +
            "User Id=db_ac28c5_m0hamedibrahim_admin;" +
            "Password=MO-01091707714;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";
        
        public SqlConnection con { get; set; }
        
        public EFMS()
        {
            con = new SqlConnection(ConnectionString);
        }

        public DataRow ValidateUser(string email, string password)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Employee WHERE email = @Email AND password = @Password";
            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public DataTable ReadTable(string Table)
        {
            DataTable dt = new DataTable();
            string Q = $"SELECT * FROM {Table}";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(Q, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        
        public DataTable SearchEmployeeBySSN(string ssn)
        {
            DataTable dt = new DataTable();
            if (string.IsNullOrWhiteSpace(ssn))
            {
                return dt;
            }

            string query = "SELECT * FROM Employee WHERE ssn = @Ssn";
            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public int GetEmployeeCount()
        {
            int count = 0;
            string query = "SELECT COUNT(*) FROM Employee";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                count = (int)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return count;
        }

        public bool AddEmployee(string ssn, string fname, string minit, string lname, 
                               string email, string phoneNumber, string role, 
                               int? deptId, string superSsn, string password)
        {
            string query = @"INSERT INTO Employee (ssn, Fname, Minit, Lname, email, phone_number, role, dept_id, super_ssn, password) 
                           VALUES (@Ssn, @Fname, @Minit, @Lname, @Email, @PhoneNumber, @Role, @DeptId, @SuperSsn, @Password)";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.Parameters.AddWithValue("@Fname", (object)fname ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Minit", (object)minit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Lname", (object)lname ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", (object)role ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeptId", (object)deptId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SuperSsn", (object)superSsn ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Password", (object)password ?? DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public DataRow GetEmployeeBySSN(string ssn)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Employee WHERE ssn = @Ssn";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public bool UpdateEmployee(string ssn, string fname, string minit, string lname,
                                  string email, string phoneNumber, string role,
                                  int? deptId, string superSsn)
        {
            string query = @"UPDATE Employee 
                           SET Fname = @Fname, 
                               Minit = @Minit, 
                               Lname = @Lname, 
                               email = @Email, 
                               phone_number = @PhoneNumber, 
                               role = @Role, 
                               dept_id = @DeptId, 
                               super_ssn = @SuperSsn 
                           WHERE ssn = @Ssn";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.Parameters.AddWithValue("@Fname", (object)fname ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Minit", (object)minit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Lname", (object)lname ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", (object)role ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeptId", (object)deptId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SuperSsn", (object)superSsn ?? DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public void DeleteEmployee(string ssn)
        {
            SqlTransaction? transaction = null;
            try
            {
                con.Open();
                transaction = con.BeginTransaction();
                
                string clearSuper = "UPDATE Employee SET Super_ssn = NULL WHERE Super_ssn = @Ssn";
                using (SqlCommand cmd = new SqlCommand(clearSuper, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.ExecuteNonQuery();
                }

                string clearManager = "UPDATE Department SET Mgr_ssn = NULL WHERE Mgr_ssn = @Ssn";
                using (SqlCommand cmd = new SqlCommand(clearManager, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.ExecuteNonQuery();
                }

                string deleteWorksOn = "DELETE FROM Works_On WHERE emp_ssn = @Ssn";
                using (SqlCommand cmd = new SqlCommand(deleteWorksOn, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.ExecuteNonQuery();
                }

                string deleteSubmissions = "DELETE FROM Submission WHERE emp_ssn = @Ssn";
                using (SqlCommand cmd = new SqlCommand(deleteSubmissions, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.ExecuteNonQuery();
                }

                string deleteAssigns = "DELETE FROM Assigns WHERE e_ssn = @Ssn";
                using (SqlCommand cmd = new SqlCommand(deleteAssigns, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.ExecuteNonQuery();
                }

                string deleteEmp = "DELETE FROM Employee WHERE Ssn = @Ssn";
                using (SqlCommand cmd = new SqlCommand(deleteEmp, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                con.Close();
            }
        }

        public DataTable GetAllEmployeesForDropdown()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ssn, Fname, Lname FROM Employee ORDER BY Fname, Lname";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }


        public DataTable SearchDepartmentById(int deptId)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Department WHERE dept_id = @DeptId";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable SearchDepartmentBySpecialization(string specialization)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Department WHERE specialization LIKE @Specialization";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Specialization", "%" + specialization + "%");
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public bool AddDepartment(string specialization, string description, string mgrSsn)
        {
            int newDeptId;
            SqlTransaction transaction = null;

            try
            {
                con.Open();
                transaction = con.BeginTransaction(System.Data.IsolationLevel.Serializable);

                // 1. Generate new ID
                string getNewId = "SELECT ISNULL(MAX(dept_id), 0) + 1 FROM Department WITH (UPDLOCK, HOLDLOCK)";
                using (SqlCommand cmd = new SqlCommand(getNewId, con, transaction))
                {
                    newDeptId = (int)cmd.ExecuteScalar();
                }

                // 2. Insert with new ID
                string query = @"INSERT INTO Department (dept_id, specialization, description, mgr_ssn) 
                               VALUES (@DeptId, @Specialization, @Description, @MgrSsn)";

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@DeptId", newDeptId);
                    cmd.Parameters.AddWithValue("@Specialization", (object)specialization ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MgrSsn", string.IsNullOrWhiteSpace(mgrSsn) ? DBNull.Value : (object)mgrSsn);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public DataRow GetDepartmentById(int deptId)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Department WHERE dept_id = @DeptId";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public bool UpdateDepartment(int deptId, string specialization, string description, string mgrSsn)
        {
            string query = @"UPDATE Department 
                           SET specialization = @Specialization, 
                               description = @Description, 
                               mgr_ssn = @MgrSsn 
                           WHERE dept_id = @DeptId";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    cmd.Parameters.AddWithValue("@Specialization", (object)specialization ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MgrSsn", string.IsNullOrWhiteSpace(mgrSsn) ? DBNull.Value : (object)mgrSsn);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public void DeleteDepartment(int deptId)
        {
            SqlTransaction? transaction = null;
            try
            {
                con.Open();
                transaction = con.BeginTransaction();

                string clearEmployees = "UPDATE Employee SET dept_id = NULL WHERE dept_id = @DeptId";
                using (SqlCommand cmd = new SqlCommand(clearEmployees, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    cmd.ExecuteNonQuery();
                }

                string deleteAssigns = "DELETE FROM Assigns WHERE dept_id = @DeptId";
                using (SqlCommand cmd = new SqlCommand(deleteAssigns, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    cmd.ExecuteNonQuery();
                }

                string deleteDocuments = "DELETE FROM Documents WHERE dept_id = @DeptId";
                using (SqlCommand cmd = new SqlCommand(deleteDocuments, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    cmd.ExecuteNonQuery();
                }

                string updateProjects = "UPDATE Project SET dept_id = NULL WHERE dept_id = @DeptId";
                using (SqlCommand cmd = new SqlCommand(updateProjects, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    cmd.ExecuteNonQuery();
                }

                string deleteDept = "DELETE FROM Department WHERE dept_id = @DeptId";
                using (SqlCommand cmd = new SqlCommand(deleteDept, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@DeptId", deptId);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                con.Close();
            }
        }

        public DataTable GetAllDepartmentsForDropdown()
        {
            DataTable dt = new DataTable();
            string query = "SELECT dept_id, specialization FROM Department ORDER BY specialization";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }


        public DataTable ReadTwoTables(string table1, string table2, string joinColumn)
        {
            DataTable dt = new DataTable();
            string Q = $@"
                SELECT t1.*, t2.*
                FROM {table1} t1
                INNER JOIN {table2} t2
                    ON t1.{joinColumn} = t2.{joinColumn}
            ";

            try
            {
                con.Open();
                using SqlCommand cmd = new SqlCommand(Q, con);
                dt.Load(cmd.ExecuteReader());
            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        public int AddDocument(string title, string content, int deptId, string empSsn, byte[] fileContent, string originalFileName, string contentType)
        {
            int newDocId;

            SqlTransaction transaction = null;

            try
            {
                con.Open();
                transaction = con.BeginTransaction(System.Data.IsolationLevel.Serializable);

                // 1️⃣ Generate new doc_id safely
                string getNewId = @"
            SELECT ISNULL(MAX(doc_id), 0) + 1 
            FROM Documents WITH (UPDLOCK, HOLDLOCK);
        ";

                using (SqlCommand idCmd = new SqlCommand(getNewId, con, transaction))
                {
                    newDocId = (int)idCmd.ExecuteScalar();
                }

                // 2️⃣ Insert into Documents with BLOB
                string insertDoc = @"
            INSERT INTO Documents (doc_id, title, content, dept_id, file_content, original_file_name, file_type)
            VALUES (@doc_id, @title, @content, @dept_id, @fileContent, @originalFileName, @contentType);
        ";

                using (SqlCommand cmd = new SqlCommand(insertDoc, con, transaction))
                {
                    cmd.Parameters.Add("@doc_id", SqlDbType.Int).Value = newDocId;
                    cmd.Parameters.Add("@title", SqlDbType.NVarChar).Value = title;
                    cmd.Parameters.Add("@content", SqlDbType.NVarChar).Value = content;
                    cmd.Parameters.Add("@dept_id", SqlDbType.Int).Value = deptId;
                    
                    // Handle NULL file content
                    SqlParameter paramFile = new SqlParameter("@fileContent", SqlDbType.VarBinary);
                    paramFile.Value = fileContent ?? (object)DBNull.Value;
                    if (fileContent != null) paramFile.Size = -1; // MAX
                    cmd.Parameters.Add(paramFile);

                    cmd.Parameters.Add("@originalFileName", SqlDbType.NVarChar).Value = (object)originalFileName ?? DBNull.Value;
                    cmd.Parameters.Add("@contentType", SqlDbType.NVarChar).Value = (object)contentType ?? DBNull.Value;
                    
                    cmd.ExecuteNonQuery();
                }

                // 3️⃣ Insert into Submission
                string insertSubmission = @"
            INSERT INTO Submission (doc_id, emp_ssn, submission_date)
            VALUES (@doc_id, @emp_ssn, GETDATE());
        ";

                using (SqlCommand cmd = new SqlCommand(insertSubmission, con, transaction))
                {
                    cmd.Parameters.Add("@doc_id", SqlDbType.Int).Value = newDocId;
                    cmd.Parameters.Add("@emp_ssn", SqlDbType.VarChar).Value = empSsn;
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                con.Close();
            }

            return newDocId;
        }


        // --- Get Document Attachment ---
        public (byte[] Content, string FileName, string ContentType) GetDocumentAttachment(int docId)
        {
            byte[] content = null;
            string fileName = "download";
            string contentType = "application/octet-stream";

            string query = "SELECT file_content, original_file_name, file_type FROM Documents WHERE doc_id = @id";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", docId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["file_content"] != DBNull.Value)
                                content = (byte[])reader["file_content"];
                            
                            if (reader["original_file_name"] != DBNull.Value)
                                fileName = reader["original_file_name"].ToString();

                            if (reader["file_type"] != DBNull.Value)
                                contentType = reader["file_type"].ToString();
                        }
                    }
                }
            }
            finally
            {
                con.Close();
            }

            return (content, fileName, contentType);
        }
        public DataTable SearchDocuments(string keyword)
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT d.doc_id, d.title, d.content, d.dept_id,
               s.emp_ssn, s.submission_date
        FROM Documents d
        LEFT JOIN Submission s ON d.doc_id = s.doc_id
        WHERE d.doc_id LIKE @kw OR d.title LIKE @kw
    ";

            try
            {
                con.Open();
                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        // Delete Document by doc_id // 
        public void DeleteDocument(int docId)
        {
            SqlTransaction? tx = null;

            try
            {
                con.Open();
                tx = con.BeginTransaction();

                using (var cmd = new SqlCommand(
                    "DELETE FROM Submission WHERE doc_id = @id", con, tx))
                {
                    cmd.Parameters.AddWithValue("@id", docId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand(
                    "DELETE FROM Documents WHERE doc_id = @id", con, tx))
                {
                    cmd.Parameters.AddWithValue("@id", docId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx?.Rollback();
                throw;
            }
            finally
            {
                con.Close();
            }
        }

        // Update Document by doc_id //
        public void UpdateDocument(int docId, string title, string content, int deptId)
        {
            try
            {
                con.Open();

                using var cmd = new SqlCommand(@"
            UPDATE Documents
            SET title = @title,
                content = @content,
                dept_id = @dept
            WHERE doc_id = @id", con);

                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@content", content ?? "");
                cmd.Parameters.AddWithValue("@dept", deptId);
                cmd.Parameters.AddWithValue("@id", docId);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                con.Close();
            }
        }

        // --- Get all departments ---
        public DataTable GetAllDepartments()
        {
            DataTable dt = new DataTable();
            string query = "SELECT dept_id, specialization FROM Department ORDER BY specialization";

            try
            {
                con.Open();
                using SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        // --- Get all employees ---
        public DataTable GetAllEmployees()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ssn, Fname + ' ' + Lname AS EmployeeName FROM Employee ORDER BY Fname, Lname";

            try
            {
                con.Open();
                using SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }


		/* ----------------- For Client -------------------*/

		public DataRow GetClientBySSN(string ssn)
		{
			DataTable dt = new DataTable();
			string query = "SELECT * FROM Client WHERE ssn = @Ssn";
			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					dt.Load(cmd.ExecuteReader());
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return dt.Rows.Count > 0 ? dt.Rows[0] : null;
		}

		public bool UpdateClient(string ssn, string name, string address, string email, string phoneNumber)
		{
			string query = @"
        UPDATE Client
        SET name = @Name,
            address = @Address,
            email = @Email,
            phone_number = @PhoneNumber
        WHERE ssn = @Ssn";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					cmd.Parameters.AddWithValue("@Name", (object)name ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);

					return cmd.ExecuteNonQuery() > 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
			finally
			{
				con.Close();
			}
		}
		public DataTable GetAllClients()
		{
			DataTable dt = new DataTable();
			string query = "SELECT ssn, name, email, phone_number, address FROM Client ORDER BY name";
			try
			{
				con.Open();
				using SqlCommand cmd = new SqlCommand(query, con);
				dt.Load(cmd.ExecuteReader());
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return dt;
		}

		public DataTable SearchClient(string searchTerm)
		{
			DataTable dt = new DataTable();
			string query = @"
        SELECT ssn, name, email, phone_number, address 
        FROM Client 
        WHERE ssn LIKE @term OR name LIKE @term OR email LIKE @term
        ORDER BY name";
			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@term", "%" + searchTerm + "%");
					dt.Load(cmd.ExecuteReader());
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return dt;
		}

		public void DeleteClient(string ssn)
		{
			try
			{
				con.Open();
				string query = "DELETE FROM Client WHERE ssn = @Ssn";
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					cmd.ExecuteNonQuery();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
		}

		public bool AddClient(string ssn, string name, string address, string email, string phoneNumber)
		{
			string query = @"
        INSERT INTO Client (ssn, name, address, email, phone_number)
        VALUES (@Ssn, @Name, @Address, @Email, @PhoneNumber)";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					cmd.Parameters.AddWithValue("@Name", (object)name ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);

					return cmd.ExecuteNonQuery() > 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
			finally
			{
				con.Close();
			}
		}
		// ----------------------------------For Dashboard---------------------

		public int GetTotalClients()
		{
			int count = 0;
			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Client", con))
				{
					count = (int)cmd.ExecuteScalar();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return count;
		}

		public int GetTotalEmployees()
		{
			return GetEmployeeCount(); // You already have this method
		}

		public int GetOpenCases()
		{
			int count = 0;
			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [Case] WHERE status = 'Open'", con))
				{
					count = (int)cmd.ExecuteScalar();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return count;
		}

		public int GetPendingServices()
		{
			// Example: Count assignments with status 'Pending' (adjust to your table/column)
			int count = 0;
			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Assigns WHERE status = 'Pending'", con))
				{
					count = (int)cmd.ExecuteScalar();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return count;
		}

		public int GetUnreadEmails()
		{
			int count = 0;
			try
			{
				con.Open();
				// Assuming you have a column 'IsRead' in E_Case_Source or Has_Emails
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM E_Case_Source WHERE IsRead = 0", con))
				{
					count = (int)cmd.ExecuteScalar();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return count;
		}

		public int GetOfficeRequestsCount()
		{
			int count = 0;
			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Office_Requests", con))
				{
					count = (int)cmd.ExecuteScalar();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return count;
		}

		public DataTable GetRecentActivities(int top = 5)
		{
			DataTable dt = new DataTable();
			string query = @"
       
        SELECT TOP @top 
            GETDATE() - DATEADD(minute, -ROW_NUMBER() OVER (ORDER BY (SELECT NULL)), GETDATE()) AS TimeAgo,
            'Updated client profile' AS Activity,
            'Admin User' AS User
        FROM Client
        UNION ALL
        SELECT TOP @top 
            GETDATE() - DATEADD(minute, -ROW_NUMBER() OVER (ORDER BY (SELECT NULL)), GETDATE()),
            'Assigned new task',
            'Manager'
        FROM Assigns
        
        ORDER BY TimeAgo DESC";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@top", top);
					dt.Load(cmd.ExecuteReader());
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				con.Close();
			}
			return dt;
		}


		// -------------------------- Office Requests --------------------------
		public bool AddOfficeRequest(string clientId, string subject, string body)
		{
			string query = @"
        INSERT INTO Office_Requests (client_id, date, subject, body)
        VALUES (@ClientId, GETDATE(), @Subject, @Body)";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@ClientId", clientId);
					cmd.Parameters.AddWithValue("@Subject", subject);
					cmd.Parameters.AddWithValue("@Body", body);
					return cmd.ExecuteNonQuery() > 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
			finally
			{
				con.Close();
			}
		}
		// -----------------------Settings-------------------
		public bool UpdateEmployeeProfile(string ssn, string name, string email, string phoneNumber)
		{
			string query = @"
        UPDATE Employee
        SET Fname = @Fname, 
            Lname = @Lname,
            email = @Email,
            phone_number = @PhoneNumber
        WHERE ssn = @Ssn";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					cmd.Parameters.AddWithValue("@Fname", name.Split(' ')[0]); 
					cmd.Parameters.AddWithValue("@Lname", name.Split(' ').Length > 1 ? name.Split(' ')[1] : ""); // Last name
					cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);
					return cmd.ExecuteNonQuery() > 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
			finally
			{
				con.Close();
			}
		}



		public bool UpdateEmployeePassword(string ssn, string newPassword)
		{
			string query = "UPDATE Employee SET password = @Password WHERE ssn = @Ssn";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					cmd.Parameters.AddWithValue("@Password", newPassword);
					return cmd.ExecuteNonQuery() > 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
			finally
			{
				con.Close();
			}
		}





		public bool UpdateNotificationPreferences(string ssn, bool emailAlerts, bool systemAlerts)
		{
			string query = @"
        UPDATE Employee
        SET email_alerts = @EmailAlerts,
            system_alerts = @SystemAlerts
        WHERE ssn = @Ssn";

			try
			{
				con.Open();
				using (SqlCommand cmd = new SqlCommand(query, con))
				{
					cmd.Parameters.AddWithValue("@Ssn", ssn);
					cmd.Parameters.AddWithValue("@EmailAlerts", emailAlerts);
					cmd.Parameters.AddWithValue("@SystemAlerts", systemAlerts);
					return cmd.ExecuteNonQuery() > 0;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
			finally
			{
				con.Close();
			}
		}

        // ----------------- REPORTING & CHARTS (With Date Filters) ----------------- //

        private (DateTime, DateTime) GetDateRange(DateTime? start, DateTime? end)
        {
            // Default: Last 30 days if no date selected
            DateTime s = start ?? DateTime.Today.AddDays(-30);
            DateTime e = end ?? DateTime.Today.AddDays(1); // Add 1 day to include today fully
            return (s, e);
        }
        public DataTable GetTaskStatusStats(DateTime? start, DateTime? end)
        {
            var (s, e) = GetDateRange(start, end);
            string query = @"
        SELECT status, COUNT(*) as Count 
        FROM Assigns 
        WHERE assignment_date >= @start AND assignment_date < @end
        GROUP BY status";

            return ExecuteDateQuery(query, s, e);
        }
        public DataTable GetTasksPerDept(DateTime? start, DateTime? end)
        {
            var (s, e) = GetDateRange(start, end);
            string query = @"
        SELECT d.specialization, COUNT(a.task_id) as Count
        FROM Department d
        LEFT JOIN Assigns a ON d.dept_id = a.dept_id 
             AND a.assignment_date >= @start AND a.assignment_date < @end
        GROUP BY d.specialization";

            return ExecuteDateQuery(query, s, e);
        }
        public DataTable GetRequestTimeline(DateTime? start, DateTime? end)
        {
            var (s, e) = GetDateRange(start, end);
            // Returns data grouped by Day for the Line Chart
            string query = @"
        SELECT 
            FORMAT(DateVal, 'yyyy-MM-dd') as DateLabel,
            SUM(EmailCount) as Emails,
            SUM(OfficeCount) as OfficeRequests
        FROM (
            SELECT date as DateVal, 1 as EmailCount, 0 as OfficeCount FROM E_Case_Source
            WHERE date >= @start AND date < @end
            UNION ALL
            SELECT date as DateVal, 0 as EmailCount, 1 as OfficeCount FROM Office_Requests
            WHERE date >= @start AND date < @end
        ) as Combined
        GROUP BY FORMAT(DateVal, 'yyyy-MM-dd')
        ORDER BY DateLabel";

            return ExecuteDateQuery(query, s, e);
        }
        public DataTable GetEmailBreakdown(DateTime? start, DateTime? end)
        {
            var (s, e) = GetDateRange(start, end);
            string query = @"
        SELECT 
            SUM(CASE WHEN f.ref IS NOT NULL THEN 1 ELSE 0 END) as Spam,
            SUM(CASE WHEN f.task_id IS NOT NULL THEN 1 ELSE 0 END) as Assigned,
            SUM(CASE WHEN e.is_read = 0 AND f.ref IS NULL THEN 1 ELSE 0 END) as NotRead
        FROM E_Case_Source e
        LEFT JOIN Filter f ON e.email_id = f.email_id
        WHERE e.date >= @start AND e.date < @end";

            return ExecuteDateQuery(query, s, e);
        }
        private DataTable ExecuteDateQuery(string query, DateTime start, DateTime end)
        {
            DataTable dt = new DataTable();
            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { con.Close(); }
            return dt;
        }
        public DataTable GetTasks()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM vw_All_Assigned_Tasks";

            using SqlCommand cmd = new SqlCommand(query, con);

            try
            {
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);

            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        ////////////////////////////////////////////////////////////////////////////

        public DataTable SearchTasks(string keyword)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT *
                FROM vw_All_Assigned_Tasks
                WHERE CAST(task_id AS NVARCHAR) LIKE @key
                   OR description LIKE @key
                   OR assigning_department_name LIKE @key
                   OR task_status LIKE @key";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

            try
            {
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);

            }
            finally
            {
                con.Close();
            }

            return dt;
        }


        public void AddTask(
            string description,
            int deptId,
            string empSSN,
            DateTime assignmentDate,
            DateTime deadline)
        {
            SqlTransaction transaction = null;

            try
            {
                con.Open();
                transaction = con.BeginTransaction(System.Data.IsolationLevel.Serializable);

                // 1. Generate new ID
                int newTaskId;
                string getNewId = "SELECT ISNULL(MAX(task_id), 0) + 1 FROM Task WITH (UPDLOCK, HOLDLOCK)";
                using (SqlCommand cmd = new SqlCommand(getNewId, con, transaction))
                {
                    newTaskId = (int)cmd.ExecuteScalar();
                }

                // 2. Insert Task
                string queryTask = "INSERT INTO Task (task_id, description) VALUES (@task_id, @desc)";
                using (SqlCommand cmd = new SqlCommand(queryTask, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@task_id", newTaskId);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.ExecuteNonQuery();
                }

                // 3. Insert Assignment
                string queryAssign = @"INSERT INTO Assigns (dept_id, task_id, e_ssn, assignment_date, deadline, status)
                                     VALUES (@dept_id, @task_id, @emp_ssn, @assign_date, @deadline, 'Pending')";
                
                using (SqlCommand cmd = new SqlCommand(queryAssign, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@dept_id", deptId);
                    cmd.Parameters.AddWithValue("@task_id", newTaskId);
                    cmd.Parameters.AddWithValue("@emp_ssn", empSSN);
                    cmd.Parameters.AddWithValue("@assign_date", assignmentDate);
                    cmd.Parameters.AddWithValue("@deadline", deadline);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine(ex);
            }
            finally
            {
                con.Close();
            }
        }


        public void DeleteTask(int taskId)
        {
            string query = @"
                DELETE FROM Assigns WHERE task_id = @id;
                DELETE FROM Task WHERE task_id = @id;
            ";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", taskId);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);

            }
            finally
            {
                con.Close();
            }
        }


        public DataTable GetDepartments()
        {
            DataTable dt = new DataTable();
            string query = "SELECT dept_id, specialization FROM Department";

            using SqlCommand cmd = new SqlCommand(query, con);

            try
            {
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);

            }
            finally
            {
                con.Close();
            }

            return dt;
        }


        public DataTable GetEmployeesByDepartment(int deptId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT ssn, CONCAT(Fname, ' ', Lname) AS full_name
                FROM Employee
                WHERE dept_id = @dept";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@dept", deptId);

            try
            {
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);

            }
            finally
            {
                con.Close();
            }

            return dt;
        }
        public DataRow GetTaskById(int taskId)
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT t.task_id, t.description, a.dept_id, a.e_ssn,
               a.assignment_date, a.deadline
        FROM Task t
        JOIN Assigns a ON t.task_id = a.task_id
        WHERE t.task_id = @id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", taskId);

            con.Open();
            dt.Load(cmd.ExecuteReader());
            con.Close();
            if (dt.Rows.Count == 0)
                return null;
            return dt.Rows[0];
        }

        public void UpdateTask(int taskId, string desc, int deptId, string empSSN,
                               DateTime assignDate, DateTime deadline)
        {
            string query = @"
        UPDATE Task
        SET description = @desc
        WHERE task_id = @id;

        UPDATE Assigns
        SET dept_id = @dept,
            e_ssn = @emp,
            assignment_date = @assign,
            deadline = @deadline
        WHERE task_id = @id;
    ";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", taskId);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@dept", deptId);
            cmd.Parameters.AddWithValue("@emp", empSSN);
            cmd.Parameters.AddWithValue("@assign", assignDate);
            cmd.Parameters.AddWithValue("@deadline", deadline);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public DataTable GetEmails()
        {
            DataTable dt = new DataTable();
            string query = "SELECT email_id, sender_email, subject, body, date, ISNULL(status,'Unread') AS status FROM E_Case_Source ORDER BY date DESC";

            if (con.State == ConnectionState.Open)
                con.Close();

            using SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            dt.Load(cmd.ExecuteReader());
            con.Close();

            return dt;
        }

        public DataRow GetEmailById(int emailId)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM E_Case_Source WHERE email_id = @id";

            if (con.State == ConnectionState.Open)
                con.Close();

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", emailId);

            con.Open();
            dt.Load(cmd.ExecuteReader());
            con.Close();

            if (dt.Rows.Count == 0)
                return null;

            return dt.Rows[0];
        }

        public void AttachEmailToTask(int taskId, string emailBody)
        {
            string query = @"
        UPDATE Task
        SET description = description + CHAR(10) + CHAR(10)
            + '--- Attached Email ---' + CHAR(10)
            + @emailBody
        WHERE task_id = @taskId";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@taskId", taskId);
            cmd.Parameters.AddWithValue("@emailBody", emailBody);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataRow TryGetTaskById(int id)
        {
            DataTable dt = new DataTable();

            string q = @"
        SELECT t.task_id, t.description, a.dept_id, a.e_ssn,
               a.assignment_date, a.deadline
        FROM Task t
        JOIN Assigns a ON t.task_id = a.task_id
        WHERE t.task_id = @id";

            using SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            dt.Load(cmd.ExecuteReader());
            con.Close();
            if (dt.Rows.Count == 0)
                return null;
            return dt.Rows[0];
        }
        public int GenerateNewTaskId()
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(task_id),0)+1 FROM Task", con);
            con.Open();
            int id = (int)cmd.ExecuteScalar();
            con.Close();
            return id;
        }
        public void MarkEmailAsRead(int emailId)
        {
            if (con.State == ConnectionState.Open)
                con.Close();

            string query = "UPDATE E_Case_Source SET status = 'Read' WHERE email_id = @id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", emailId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void MarkEmailAsUnread(int emailId)
        {
            if (con.State == ConnectionState.Open)
                con.Close();

            string query = "UPDATE E_Case_Source SET status = 'Unread' WHERE email_id = @id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", emailId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public bool AddIncomingEmail(string senderEmail, string subject, string body, string recipientEmail)
        {
            string query = @"
        INSERT INTO E_Case_Source (sender_email, subject, body, date, status, is_read, recipient_email)
        VALUES (@sender, @subject, @body, GETDATE(), 'Unread', 0, @recipient)";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@sender", senderEmail ?? "Unknown");
                    cmd.Parameters.AddWithValue("@subject", subject ?? "(No Subject)");
                    cmd.Parameters.AddWithValue("@body", body ?? "");
                    cmd.Parameters.AddWithValue("@recipient", recipientEmail ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding incoming email: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool EmailAlreadyExists(string messageId)
        {
            if (string.IsNullOrWhiteSpace(messageId))
                return false;

            string query = "SELECT COUNT(*) FROM E_Case_Source WHERE subject LIKE @messageId";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@messageId", $"%{messageId}%");
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email existence: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public DataTable GetEmployeesWithEmail()
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT ssn, 
               email, 
               email_password,
               email_provider,
               Fname, 
               Lname, 
               Fname + ' ' + Lname AS FullName,
               ISNULL(enable_email_sync, 1) AS enable_email_sync
        FROM Employee 
        WHERE email IS NOT NULL 
          AND email != '' 
          AND email LIKE '%@%'
          AND email_password IS NOT NULL
          AND email_password != ''
          AND ISNULL(enable_email_sync, 1) = 1
        ORDER BY Fname, Lname";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employees with email: {ex.Message}");
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public bool UpdateEmployeeProfileWithEmail(string ssn, string name, string email, string phoneNumber,
                                          string emailPassword, string emailProvider, bool enableEmailSync)
        {
            string query = @"
        UPDATE Employee
        SET Fname = @Fname, 
            Lname = @Lname,
            email = @Email,
            phone_number = @PhoneNumber,
            email_password = @EmailPassword,
            email_provider = @EmailProvider,
            enable_email_sync = @EnableEmailSync
        WHERE ssn = @Ssn";

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ssn", ssn);
                    cmd.Parameters.AddWithValue("@Fname", name.Split(' ')[0]);
                    cmd.Parameters.AddWithValue("@Lname", name.Split(' ').Length > 1 ? name.Split(' ')[1] : "");
                    cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@EmailPassword", (object)emailPassword ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@EmailProvider", (object)emailProvider ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@EnableEmailSync", enableEmailSync);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                con.Close();
            }
        }
    }
}