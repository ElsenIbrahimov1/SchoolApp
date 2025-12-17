
using Microsoft.Data.SqlClient;
using SchoolApp.Entities;
using System.Data;

string connectionString =
    "Server=localhost\\SQLEXPRESS;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;";

DbHelper db = new DbHelper(connectionString);

string insertStudent =
    "INSERT INTO Students (FullName, Age, ClassId) VALUES (@name, @age, @classId)";

SqlParameter[] insertParams =
{
    new SqlParameter("@name", "Nubar"),
    new SqlParameter("@age", 20),
    new SqlParameter("@classId", 1)
};

db.ExecuteNonQuery(insertStudent, insertParams);


string updateStudent =
    "UPDATE Students SET Age = @age WHERE StudentId = @id";

SqlParameter[] updateParams =
{
    new SqlParameter("@age", 21),
    new SqlParameter("@id", 1)
};

db.ExecuteNonQuery(updateStudent, updateParams);


string deleteStudent =
    "DELETE FROM Students WHERE StudentId = @id";

SqlParameter[] deleteParams =
{
    new SqlParameter("@id", 2)
};

db.ExecuteNonQuery(deleteStudent, deleteParams);


DataTable students =
    db.ExecuteQuery("SELECT * FROM Students");

foreach (DataRow row in students.Rows)
{
    Console.WriteLine($"{row["StudentId"]} {row["FullName"]} {row["Age"]}");
}


int count = Convert.ToInt32(
    db.ExecuteScalar("SELECT COUNT(*) FROM Students")
);

Console.WriteLine($"Student count: {count}");
