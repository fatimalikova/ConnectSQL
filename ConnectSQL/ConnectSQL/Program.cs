using ConnectSQL.Models;
using ConnectSQL.Repository;

namespace ConnectSQL
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            Student student1 = new Student
            {
                Id = 1,
                Name = "Jane Smith",
                Description = "An updated student",
                Age = 22
            };
            Student student2 = new Student
            {
                Id = 2,
                Name = "Alice Johnson",
                Description = "Another sample student",
                Age = 19
            };
            Student student3 = new Student
            {
                Id = 3,
                Name = "Bob Brown",
                Description = "Yet another sample student",
                Age = 21
            };




            IStudentService studentService = new StudentService();
            
        


            studentService.UpdateStudent(new Student
            {
                Id = 2,
                Name = "Alice Johnson",
                Description = "Updated description",
                Age = 20
            });

            studentService.AddStudent(new Student
            {
                    Id = 5,
                    Name = "Charlie Davis",
                    Description = "Newly added student",
                    Age = 23
            }
            );

            studentService.UpdateStudent(new Student
            {
                Id = 5,
                Name = "Bob Brown",
                Description = "Updated description for Bob",
                Age = 22
            });

            var students = studentService.GetAllStudents();

            foreach (var stud in students)
            {
                Console.WriteLine($"Id: {stud.Id}, Name: {stud.Name}, Description: {stud.Description}, Age: {stud.Age}");
            }
        }
    }
}
