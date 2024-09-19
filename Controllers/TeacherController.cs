using Backend.Models;
using Backend.Repositories;
using Backend.Repositories.Teacher;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherStudentRepository<TeacherModel> _teacherStudent;
        public TeacherController() { }

    }
}
