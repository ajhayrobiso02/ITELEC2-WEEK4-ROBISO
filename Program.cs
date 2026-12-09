
using Microsoft.Data.SqlClient;
using System.Data;

string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=Week4Db;Integrated Security=True;TrustServerCertificate=True;";

bool running = true;

while (running)
{
    Console.Clear();

    Console.WriteLine("==================================");
    Console.WriteLine("     STUDENT MANAGEMENT SYSTEM");
    Console.WriteLine("==================================");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Update Student");
    Console.WriteLine("4. Delete Student");
    Console.WriteLine("5. Exit");
    Console.WriteLine("==================================");
    Console.Write("Enter your choice: ");

    string choice = Console.ReadLine() ?? "";

    Console.WriteLine();

    switch (choice)
    {
        case "1":
            AddStudent(connectionString);
            break;

        case "2":
            ViewStudents(connectionString);
            break;

        case "3":
            UpdateStudent(connectionString);
            break;

        case "4":
            DeleteStudent(connectionString);
            break;

        case "5":
            running = false;
            Console.WriteLine("Thank you for using the system!");
            break;

        default:
            Console.WriteLine("Invalid choice. Please select 1 to 5.");
            break;
    }

    if (running)
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
    }
}

static string ReadRequiredText(string prompt, int maxLength)
{
    while (true)
    {
        Console.Write(prompt);
        string value = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(value))
        {
            Console.WriteLine("Input cannot be empty. Try again.");
        }
        else if (value.Trim().Length > maxLength)
        {
            Console.WriteLine($"Input cannot exceed {maxLength} characters.");
        }
        else
        {
            return value.Trim();
        }
    }
}

static int ReadYearLevel()
{
    while (true)
    {
        Console.Write("Enter Year Level (1-4): ");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int yearLevel))
        {
            Console.WriteLine("Invalid input. Enter a number.");
        }
        else if (yearLevel < 1 || yearLevel > 4)
        {
            Console.WriteLine("Year Level must be between 1 and 4.");
        }
        else
        {
            return yearLevel;
        }
    }
}

static int ReadStudentId()
{
    while (true)
    {
        Console.Write("Enter Student ID: ");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int studentId) || studentId <= 0)
        {
            Console.WriteLine("Invalid Student ID. Enter a positive number.");
        }
        else
        {
            return studentId;
        }
    }
}

static void AddStudent(string connectionString)
{
    Console.WriteLine("===== ADD STUDENT =====");

    string fullName = ReadRequiredText("Enter Full Name: ", 100);
    string course = ReadRequiredText("Enter Course: ", 20);
    int yearLevel = ReadYearLevel();

    try
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = @"INSERT INTO Students
                             (FullName, Course, YearLevel)
                             VALUES (@FullName, @Course, @YearLevel)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
                command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;

                command.ExecuteNonQuery();
                Console.WriteLine("Student record added successfully!");
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Unable to add student.");
    }
}

static void ViewStudents(string connectionString)
{
    Console.WriteLine("===== STUDENT RECORDS =====");

    try
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "SELECT StudentId, FullName, Course, YearLevel FROM Students";

            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (!reader.HasRows)
                {
                    Console.WriteLine("No student records found.");
                }

                while (reader.Read())
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("Student ID: " + reader["StudentId"]);
                    Console.WriteLine("Full Name: " + reader["FullName"]);
                    Console.WriteLine("Course: " + reader["Course"]);
                    Console.WriteLine("Year Level: " + reader["YearLevel"]);
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Unable to retrieve records.");
    }
}

static void UpdateStudent(string connectionString)
{
    Console.WriteLine("===== UPDATE STUDENT =====");

    int studentId = ReadStudentId();
    string fullName = ReadRequiredText("Enter New Full Name: ", 100);
    string course = ReadRequiredText("Enter New Course: ", 20);
    int yearLevel = ReadYearLevel();

    try
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = @"UPDATE Students
                             SET FullName = @FullName,
                                 Course = @Course,
                                 YearLevel = @YearLevel
                             WHERE StudentId = @StudentId";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
                command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;
                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Console.WriteLine("Student record updated successfully!");
                }
                else
                {
                    Console.WriteLine("Student ID not found.");
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Unable to update student.");
    }
}

static void DeleteStudent(string connectionString)
{
    Console.WriteLine("===== DELETE STUDENT =====");

    int studentId = ReadStudentId();

    try
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "DELETE FROM Students WHERE StudentId = @StudentId";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Console.WriteLine("Student record deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Student ID not found.");
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Unable to delete student.");
    }
}
