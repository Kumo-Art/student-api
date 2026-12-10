using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using student_api.Models;

namespace student_api.Services
{
    public interface IStudentServices
    {
        Task<List<Student>> GetAllAsync();

        Task<Student> CreateAsync(Student student);
    }
}