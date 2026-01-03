using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConnectSQL.Models;

namespace ConnectSQL.Repository
{
    internal interface IStudentService
    {
        public void AddStudent(Student student);
        public void DeleteStudent(int id);
        public void UpdateStudent(Student student);
        public List<Models.Student> GetAllStudents();

    }
}
