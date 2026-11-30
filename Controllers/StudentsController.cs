using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentManagementWebApp.Models;

namespace StudentManagementWebApp.Controllers
{
    [Route("[controller]")]
    public class StudentsController : Controller
    {
        private static List<Student> students = new List<Models.Student>
        {
            new Models.Student { Id = 1, Name = "John Doe", Address = "123 Main St" },
            new Models.Student { Id = 2, Name = "Jane Smith", Address = "456 Elm St" },
            new Models.Student { Id = 3, Name = "Michael Johnson", Address = "789 Oak St" }
        };
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View(students);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("Create")]
        public IActionResult Create(Student student)
        {
           student.Id = students.Count + 1; // Assign a new Id based on the current count
            students.Add(student);
            return RedirectToAction("Index");
        }

        [HttpGet("Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}