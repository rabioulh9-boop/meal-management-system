using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using meal_management.Models;
using Microsoft.AspNetCore.Identity;

namespace meal_management.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        private readonly PasswordHasher<Student> _passwordHasher =
            new PasswordHasher<Student>();

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId != null)
            {
                return RedirectToAction("Dashboard", "Student");
            }
            return View();
        }


        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(StudentRegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            string? connectionString =
                _configuration.GetConnectionString("HostelMealDB");


            if (string.IsNullOrEmpty(connectionString))
            {
                ModelState.AddModelError(
                    "",
                    "Database connection string not found."
                );

                return View(model);
            }


            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();


                    // Check whether email already exists
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM students
                        WHERE email = @Email";


                    using (MySqlCommand checkCommand =
                           new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue(
                            "@Email",
                            model.Email
                        );


                        int existingStudent =
                            Convert.ToInt32(
                                checkCommand.ExecuteScalar()
                            );


                        if (existingStudent > 0)
                        {
                            ModelState.AddModelError(
                                "Email",
                                "This email is already registered."
                            );

                            return View(model);
                        }
                    }
                    Student student = new Student
                    {
                        Name = model.Name,
                        Email = model.Email,
                        Phone = model.Phone,
                        RoomNumber = model.RoomNumber
                    };

                    string hashedPassword =
                        _passwordHasher.HashPassword(
                            student,
                            model.Password
                        );

                    // Insert student
                    string insertQuery = @"
                        INSERT INTO students
                        (
                            name,
                            email,
                            phone,
                            room_number,
                            password,
                            wallet_balance,
                            is_active
                        )
                        VALUES
                        (
                            @Name,
                            @Email,
                            @Phone,
                            @RoomNumber,
                            @Password,
                            0,
                            1
                        )";


                    using (MySqlCommand insertCommand =
                           new MySqlCommand(
                               insertQuery,
                               connection))
                    {
                        insertCommand.Parameters.AddWithValue(
                            "@Name",
                            model.Name
                        );

                        insertCommand.Parameters.AddWithValue(
                            "@Email",
                            model.Email
                        );

                        insertCommand.Parameters.AddWithValue(
                            "@Phone",
                            model.Phone
                        );

                        insertCommand.Parameters.AddWithValue(
                            "@RoomNumber",
                            model.RoomNumber
                        );

                        insertCommand.Parameters.AddWithValue(
                            "@Password",
                            hashedPassword
                        );


                        int rowsAffected =
                            insertCommand.ExecuteNonQuery();


                        if (rowsAffected > 0)
                        {
                            TempData["SuccessMessage"] =
                                "Registration successful! Please login.";

                            return RedirectToAction("Login");
                        }
                    }
                }
                catch (MySqlException)
                {
                    ModelState.AddModelError(
                        "",
                        "Database error occurred. Please try again."
                    );

                    return View(model);
                }
            }


            ModelState.AddModelError(
                "",
                "Registration failed."
            );

            return View(model);
        }


        // Temporary action.
        // Login will be implemented in the next step.
        [HttpGet]
        public IActionResult Login()
        {
            // Already logged in?
            int? studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId != null)
            {
                return RedirectToAction("Dashboard", "Student");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(StudentLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? connectionString =
                _configuration.GetConnectionString("HostelMealDB");

            if (string.IsNullOrEmpty(connectionString))
            {
                ModelState.AddModelError(
                    "",
                    "Database connection string not found."
                );

                return View(model);
            }


            using (MySqlConnection connection =
                new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();


                    string query = @"
                        SELECT
                            student_id,
                            name,
                            email,
                            phone,
                            room_number,
                            password,
                            wallet_balance,
                            is_active
                        FROM students
                        WHERE email = @Email
                        LIMIT 1";


                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Email",
                            model.Email
                        );


                        using (MySqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ModelState.AddModelError(
                                    "",
                                    "Invalid email or password."
                                );

                                return View(model);
                            }


                            bool isActive =
                                Convert.ToBoolean(
                                    reader["is_active"]
                                );


                            if (!isActive)
                            {
                                ModelState.AddModelError(
                                    "",
                                    "Your account is inactive."
                                );

                                return View(model);
                            }


                            string hashedPassword =
                                reader["password"].ToString()!;


                            Student student = new Student
                            {
                                StudentId =
                                    Convert.ToInt32(
                                        reader["student_id"]
                                    ),

                                Name =
                                    reader["name"].ToString()!,

                                Email =
                                    reader["email"].ToString()!,

                                Phone =
                                    reader["phone"].ToString()!,

                                RoomNumber =
                                    reader["room_number"].ToString()!,

                                WalletBalance =
                                    Convert.ToDecimal(
                                        reader["wallet_balance"]
                                    ),

                                IsActive = isActive
                            };


                            PasswordVerificationResult result =
                                _passwordHasher.VerifyHashedPassword(
                                    student,
                                    hashedPassword,
                                    model.Password
                                );


                            if (result ==
                                PasswordVerificationResult.Success ||
                                result ==
                                PasswordVerificationResult.SuccessRehashNeeded)
                            {
                                HttpContext.Session.SetInt32(
                                    "StudentId",
                                    student.StudentId
                                );

                                HttpContext.Session.SetString(
                                    "StudentName",
                                    student.Name
                                );

                                HttpContext.Session.SetString(
                                    "StudentEmail",
                                    student.Email
                                );

                                HttpContext.Session.SetString(
                                    "UserType",
                                    "Student"
                                );


                                return RedirectToAction(
                                    "Dashboard",
                                    "Student"
                                );
                            }


                            ModelState.AddModelError(
                                "",
                                "Invalid email or password."
                            );

                            return View(model);
                        }
                    }
                }
                catch (MySqlException)
                {
                    ModelState.AddModelError(
                        "",
                        "Database error occurred. Please try again."
                    );

                    return View(model);
                }
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Login",
                "Account"
            );
        }
    }
}