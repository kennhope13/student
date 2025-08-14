using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;

namespace StudentManagement.Controlers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, FullName = "Nguyen Thi A", DateOfBirth = new DateTime(2000,5,1), Email = "ex@gmail.com", Phone = "0123849712"},
            new Student { Id = 2, FullName = "Pham Van B", DateOfBirth=new DateTime(2003,7,3), Email = "b@gmail.com", Phone = "087612341" }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(students);
        }
        [HttpGet("{id}")]
        public IActionResult GetByid(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if(student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public IActionResult create(Student student)
        {
            student.Id = students.Max(s => s.Id)+1;
            students.Add(student);
            return CreatedAtAction(nameof(GetByid), new { id = student.Id }, student);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student updateStudent)
        {
            var student = students.FirstOrDefault(s=>s.Id == id);
            if(student == null) return NotFound();
            
            student.FullName = updateStudent.FullName;
            student.DateOfBirth = updateStudent.DateOfBirth;
            student.Email = updateStudent.Email;
            student.Phone = updateStudent.Phone;
            Console.WriteLine(student);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s=>s.Id == id);
            if(student == null) return NotFound();
            students.Remove(student);
            Console.WriteLine("Xoa thanh công");
            return NoContent();
            
        }
    }
}
