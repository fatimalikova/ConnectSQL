using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConnectSQL.Models;
using Microsoft.Data.SqlClient;

namespace ConnectSQL.Repository
{
    internal class StudentService : IStudentService
    {
        private readonly string _connectionString = "Data Source= SUN08\\MAIN;Initial Catalog = School;Integrated Security = True;Trusted_Connection = True;TrustServerCertificate = True";
        public SqlConnection CreateDatabase()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        public void AddStudent(Student student)
        {
            using var connection = CreateDatabase();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Student (Id,Name, Description, Age) VALUES (@Id,@name, @description, @age)";
            command.Parameters.AddWithValue("@id", student.Id);
            command.Parameters.AddWithValue("@name", student.Name);
            command.Parameters.AddWithValue("@description", student.Description);
            command.Parameters.AddWithValue("@age", student.Age);
            command.ExecuteNonQuery();

        }

        public void DeleteStudent(int id)
        {
            using var connection = CreateDatabase();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Student WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public List<Student> GetAllStudents()
        {
            using var connection = CreateDatabase();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Description, Age FROM Student";
            var reader = command.ExecuteReader();
            var students = new List<Student>();
            while (reader.Read())
            {
                var student = new Student
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2),
                    Age = reader.GetInt32(3)
                };
                students.Add(student);
            }
            return students;

        }

        public void UpdateStudent(Student student)
        {
            using var connection = CreateDatabase();
            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Student SET Name = @name, Description = @description, Age = @age WHERE Id = @id";
            command.Parameters.AddWithValue("@id", student.Id);
            command.Parameters.AddWithValue("@name", student.Name);
            command.Parameters.AddWithValue("@description", student.Description);
            command.Parameters.AddWithValue("@age", student.Age);
            command.ExecuteNonQuery();
        }
    }
}
