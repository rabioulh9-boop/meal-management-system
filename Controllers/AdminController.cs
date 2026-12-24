using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;
using meal_management.Models;

namespace meal_management.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Admin> _passwordHasher =
            new PasswordHasher<Admin>();

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ============================
        // ADMIN LOGIN PAGE
        // ============================

        [HttpGet]
        public IActionResult Login()
        {
            // Already logged in as admin
            if (HttpContext.Session.GetInt32("AdminId") != null)
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return View();
        }

        // ============================
        // ADMIN LOGIN
        // ============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                SELECT
                    admin_id,
                    name,
                    username,
                    password
                FROM admins
                WHERE username = @Username
                AND is_active = 1
                LIMIT 1";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Username",
                model.Username
            );

            using MySqlDataReader reader =
                command.ExecuteReader();

            if (!reader.Read())
            {
                ModelState.AddModelError(
                    "",
                    "Invalid username or password."
                );

                return View(model);
            }

            Admin admin = new Admin
            {
                AdminId = Convert.ToInt32(reader["admin_id"]),
                Name = reader["name"].ToString() ?? "",
                Username = reader["username"].ToString() ?? ""
            };

            string storedPassword = reader["password"].ToString() ?? "";
            PasswordVerificationResult passwordResult =
                _passwordHasher.VerifyHashedPassword(
                    admin,
                    storedPassword,
                    model.Password
                );

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid username or password."
                );

                return View(model);
            }

            // ============================
            // ADMIN SESSION
            // ============================

            HttpContext.Session.SetInt32(
                "AdminId",
                Convert.ToInt32(reader["admin_id"])
            );

            HttpContext.Session.SetString(
                "AdminName",
                admin.Name
            );

            HttpContext.Session.SetString(
                "AdminUsername",
                admin.Username
            );

            return RedirectToAction("Dashboard", "Admin");
        }

        // ============================
        // ADMIN STUDENTS MANAGEMENT
        // ============================

        [HttpGet]
        public IActionResult Students(string status = "All", string search = "")
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            AdminStudentsViewModel model = new AdminStudentsViewModel
            {
                StatusFilter = string.IsNullOrWhiteSpace(status) ? "All" : status.Trim(),
                SearchQuery = string.IsNullOrWhiteSpace(search) ? "" : search.Trim()
            };

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT
                    student_id,
                    name,
                    email,
                    phone,
                    room_number,
                    wallet_balance,
                    is_active,
                    created_at
                FROM students
                WHERE (@Status = 'All' OR is_active = (@Status = 'Active'))
                AND (@SearchQuery = '' OR name LIKE @SearchPattern OR room_number LIKE @SearchPattern)
                ORDER BY is_active DESC, name";

            using MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Status", model.StatusFilter);
            command.Parameters.AddWithValue("@SearchQuery", model.SearchQuery);
            command.Parameters.AddWithValue("@SearchPattern", $"%{model.SearchQuery}%");

            using MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                model.Students.Add(new AdminStudentRowViewModel
                {
                    StudentId = Convert.ToInt32(reader["student_id"]),
                    Name = reader["name"].ToString() ?? "",
                    Email = reader["email"].ToString() ?? "",
                    Phone = reader["phone"].ToString() ?? "",
                    RoomNumber = reader["room_number"].ToString() ?? "",
                    WalletBalance = Convert.ToDecimal(reader["wallet_balance"]),
                    IsActive = Convert.ToBoolean(reader["is_active"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStudentActive(int studentId, bool activate)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            using MySqlCommand command = new MySqlCommand(@"
                UPDATE students SET is_active = @IsActive WHERE student_id = @StudentId", connection);
            command.Parameters.AddWithValue("@IsActive", activate);
            command.Parameters.AddWithValue("@StudentId", studentId);
            command.ExecuteNonQuery();

            TempData["SuccessMessage"] = activate
                ? "Student activated successfully."
                : "Student deactivated successfully.";

            return RedirectToAction("Students", "Admin");
        }

        [HttpGet]
        public IActionResult CreateStudent()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            return View(new AddEditStudentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateStudent(AddEditStudentViewModel model)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
                using MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();

                // Hash the password
                var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Student>();
                var student = new Student();
                string hashedPassword = hasher.HashPassword(student, model.Password);

                using MySqlCommand command = new MySqlCommand(@"
                    INSERT INTO students (name, email, phone, room_number, password, wallet_balance, is_active, created_at)
                    VALUES (@Name, @Email, @Phone, @RoomNumber, @Password, @WalletBalance, @IsActive, NOW())", connection);
                
                command.Parameters.AddWithValue("@Name", model.Name);
                command.Parameters.AddWithValue("@Email", model.Email);
                command.Parameters.AddWithValue("@Phone", model.Phone);
                command.Parameters.AddWithValue("@RoomNumber", model.RoomNumber);
                command.Parameters.AddWithValue("@Password", hashedPassword);
                command.Parameters.AddWithValue("@WalletBalance", model.WalletBalance);
                command.Parameters.AddWithValue("@IsActive", model.IsActive);

                command.ExecuteNonQuery();

                TempData["SuccessMessage"] = $"Student '{model.Name}' created successfully.";
                return RedirectToAction("Students", "Admin");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating student: {ex.Message}");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditStudent(AddEditStudentViewModel model)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            // Debug করার জন্য
            if (model.StudentId == null)
            {
                TempData["ErrorMessage"] = "Student ID is missing.";
                return RedirectToAction("Students", "Admin");
            }

            try
            {
                string connectionString =
                    _configuration.GetConnectionString("HostelMealDB")!;

                using MySqlConnection connection =
                    new MySqlConnection(connectionString);

                connection.Open();

                string query = @"
                    UPDATE students
                    SET
                        name = @Name,
                        email = @Email,
                        phone = @Phone,
                        room_number = @RoomNumber,
                        wallet_balance = @WalletBalance,
                        is_active = @IsActive";

                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    var hasher =
                        new Microsoft.AspNetCore.Identity.PasswordHasher<Student>();

                    var student = new Student();

                    string hashedPassword =
                        hasher.HashPassword(student, model.Password);

                    query += ", password = @Password";

                    query += " WHERE student_id = @StudentId";

                    using MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Name", model.Name);
                    command.Parameters.AddWithValue("@Email", model.Email);
                    command.Parameters.AddWithValue("@Phone", model.Phone);
                    command.Parameters.AddWithValue("@RoomNumber", model.RoomNumber);
                    command.Parameters.AddWithValue("@WalletBalance", model.WalletBalance);
                    command.Parameters.AddWithValue("@IsActive", model.IsActive);
                    command.Parameters.AddWithValue("@StudentId", model.StudentId.Value);
                    command.Parameters.AddWithValue("@Password", hashedPassword);

                    int rows = command.ExecuteNonQuery();

                    TempData["SuccessMessage"] =
                        $"Student '{model.Name}' updated successfully.";

                    return RedirectToAction("Students", "Admin");
                }
                else
                {
                    query += " WHERE student_id = @StudentId";

                    using MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Name", model.Name);
                    command.Parameters.AddWithValue("@Email", model.Email);
                    command.Parameters.AddWithValue("@Phone", model.Phone);
                    command.Parameters.AddWithValue("@RoomNumber", model.RoomNumber);
                    command.Parameters.AddWithValue("@WalletBalance", model.WalletBalance);
                    command.Parameters.AddWithValue("@IsActive", model.IsActive);
                    command.Parameters.AddWithValue("@StudentId", model.StudentId.Value);

                    int rows = command.ExecuteNonQuery();

                    TempData["SuccessMessage"] =
                        $"Student '{model.Name}' updated successfully.";

                    return RedirectToAction("Students", "Admin");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    "Update failed: " + ex.Message;

                return RedirectToAction("Students", "Admin");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteStudent(int studentId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            try
            {
                string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
                using MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();

                // Get student name before deleting
                using MySqlCommand getCommand = new MySqlCommand("SELECT name FROM students WHERE student_id = @StudentId", connection);
                getCommand.Parameters.AddWithValue("@StudentId", studentId);
                string studentName = getCommand.ExecuteScalar()?.ToString() ?? "Student";

                // Delete student
                using MySqlCommand deleteCommand = new MySqlCommand("DELETE FROM students WHERE student_id = @StudentId", connection);
                deleteCommand.Parameters.AddWithValue("@StudentId", studentId);
                deleteCommand.ExecuteNonQuery();

                TempData["SuccessMessage"] = $"Student '{studentName}' deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting student: {ex.Message}";
            }

            return RedirectToAction("Students", "Admin");
        }

        // ============================
        // ADMIN BOOKINGS
        // ============================

        [HttpGet]
        public IActionResult Bookings(string mealType = "All", DateTime? date = null)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            DateTime selectedDate = date?.Date ?? DateTime.Today;
            string selectedMealType = string.IsNullOrWhiteSpace(mealType)
                ? "All"
                : mealType.Trim();

            AdminBookingsViewModel model = new AdminBookingsViewModel
            {
                SelectedDate = selectedDate,
                SelectedMealType = selectedMealType
            };

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT
                    s.name,
                    s.room_number,
                    mr.meal_type,
                    mr.price,
                    mb.booked_at,
                    mb.status
                FROM meal_bookings mb
                INNER JOIN students s ON s.student_id = mb.student_id
                INNER JOIN meal_rates mr ON mr.meal_rate_id = mb.meal_rate_id
                WHERE DATE(mb.booking_date) = @BookingDate
                AND mb.status = 'Booked'
                AND (@MealType = 'All' OR LOWER(mr.meal_type) = LOWER(@MealType))
                ORDER BY mr.meal_type, s.room_number, s.name";

            using MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingDate", selectedDate);
            command.Parameters.AddWithValue("@MealType", selectedMealType);

            using MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                model.Bookings.Add(new AdminBookingRowViewModel
                {
                    StudentName = reader["name"].ToString() ?? "",
                    RoomNumber = reader["room_number"].ToString() ?? "",
                    MealType = reader["meal_type"].ToString() ?? "",
                    Price = Convert.ToDecimal(reader["price"]),
                    BookedAt = Convert.ToDateTime(reader["booked_at"]),
                    Status = reader["status"].ToString() ?? ""
                });
            }

            return View(model);
        }

        // ============================
        // ADMIN MEAL MANAGEMENT
        // ============================

        [HttpGet]
        public IActionResult Meals()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            AdminMealsViewModel model = new AdminMealsViewModel();

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT
                    meal_rate_id,
                    meal_type,
                    price,
                    description,
                    is_active,
                    created_at
                FROM meal_rates
                ORDER BY meal_type";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                model.Meals.Add(new AdminMealRowViewModel
                {
                    MealRateId = Convert.ToInt32(reader["meal_rate_id"]),
                    MealType = reader["meal_type"].ToString() ?? "",
                    Price = Convert.ToDecimal(reader["price"]),
                    Description = reader["description"].ToString() ?? "",
                    IsActive = Convert.ToBoolean(reader["is_active"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateMealDescription(int mealRateId, string description)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            using MySqlCommand command = new MySqlCommand(@"
                UPDATE meal_rates SET description = @Description WHERE meal_rate_id = @MealRateId", connection);
            command.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(description) ? "" : description.Trim());
            command.Parameters.AddWithValue("@MealRateId", mealRateId);
            command.ExecuteNonQuery();

            TempData["SuccessMessage"] = "Meal description updated successfully.";

            return RedirectToAction("Meals", "Admin");
        }

        // ============================
        // ADMIN WALLET MANAGEMENT
        // ============================

        [HttpGet]
        public IActionResult Wallet()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            EnsureRechargeRequestTable(connection);

            AdminWalletViewModel model = new();
            using MySqlCommand command = new MySqlCommand(@"
                SELECT r.request_id, r.student_id, s.name, s.room_number,
                       r.amount, r.bkash_number, r.transaction_id, r.status, r.created_at
                FROM wallet_recharge_requests r
                INNER JOIN students s ON s.student_id = r.student_id
                ORDER BY FIELD(r.status, 'Pending', 'Approved', 'Rejected'), r.created_at DESC", connection);
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    model.Requests.Add(new AdminRechargeRequestViewModel
                    {
                        RequestId = Convert.ToInt32(reader["request_id"]),
                        StudentId = Convert.ToInt32(reader["student_id"]),
                        StudentName = reader["name"].ToString() ?? "",
                        RoomNumber = reader["room_number"].ToString() ?? "",
                        Amount = Convert.ToDecimal(reader["amount"]),
                        BkashNumber = reader["bkash_number"].ToString() ?? "",
                        TransactionId = reader["transaction_id"].ToString() ?? "",
                        Status = reader["status"].ToString() ?? "",
                        CreatedAt = Convert.ToDateTime(reader["created_at"])
                    });
                }
            }

            using MySqlCommand studentCommand = new MySqlCommand(@"
                SELECT student_id, name, room_number
                FROM students WHERE is_active = 1 ORDER BY name", connection);
            using MySqlDataReader studentReader = studentCommand.ExecuteReader();
            while (studentReader.Read())
            {
                model.Students.Add(new AdminStudentOptionViewModel
                {
                    StudentId = Convert.ToInt32(studentReader["student_id"]),
                    Name = studentReader["name"].ToString() ?? "",
                    RoomNumber = studentReader["room_number"].ToString() ?? ""
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddBalance(int studentId, decimal amount, string description)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            if (amount <= 0)
            {
                TempData["WalletError"] = "Amount must be greater than zero.";
                return RedirectToAction("Wallet");
            }

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            using MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                using MySqlCommand update = new MySqlCommand(@"
                    UPDATE students SET wallet_balance = wallet_balance + @Amount
                    WHERE student_id = @StudentId AND is_active = 1", connection, transaction);
                update.Parameters.AddWithValue("@Amount", amount);
                update.Parameters.AddWithValue("@StudentId", studentId);
                if (update.ExecuteNonQuery() == 0)
                {
                    transaction.Rollback();
                    TempData["WalletError"] = "Student not found or inactive.";
                    return RedirectToAction("Wallet");
                }

                using MySqlCommand history = new MySqlCommand(@"
                    INSERT INTO wallet_transactions
                    (student_id, amount, transaction_type, description, transaction_date)
                    VALUES (@StudentId, @Amount, 'Admin Recharge', @Description, NOW())", connection, transaction);
                history.Parameters.AddWithValue("@StudentId", studentId);
                history.Parameters.AddWithValue("@Amount", amount);
                history.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(description) ? "Balance added by admin" : description.Trim());
                history.ExecuteNonQuery();

                transaction.Commit();
                TempData["WalletSuccess"] = "Balance added successfully.";
            }
            catch
            {
                transaction.Rollback();
                TempData["WalletError"] = "Balance could not be added.";
            }

            return RedirectToAction("Wallet");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReviewRecharge(int requestId, string decision)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            EnsureRechargeRequestTable(connection);
            using MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                int studentId;
                decimal amount;
                using (MySqlCommand request = new MySqlCommand(@"
                    SELECT student_id, amount FROM wallet_recharge_requests
                    WHERE request_id = @RequestId AND status = 'Pending' FOR UPDATE", connection, transaction))
                {
                    request.Parameters.AddWithValue("@RequestId", requestId);
                    using MySqlDataReader reader = request.ExecuteReader();
                    if (!reader.Read())
                    {
                        reader.Close();
                        transaction.Rollback();
                        TempData["WalletError"] = "Request is already reviewed or unavailable.";
                        return RedirectToAction("Wallet");
                    }
                    studentId = Convert.ToInt32(reader["student_id"]);
                    amount = Convert.ToDecimal(reader["amount"]);
                }

                bool approved = decision.Equals("approve", StringComparison.OrdinalIgnoreCase);
                if (approved)
                {
                    using MySqlCommand update = new MySqlCommand(@"
                        UPDATE students SET wallet_balance = wallet_balance + @Amount
                        WHERE student_id = @StudentId AND is_active = 1", connection, transaction);
                    update.Parameters.AddWithValue("@Amount", amount);
                    update.Parameters.AddWithValue("@StudentId", studentId);
                    update.ExecuteNonQuery();

                    using MySqlCommand history = new MySqlCommand(@"
                        INSERT INTO wallet_transactions
                        (student_id, amount, transaction_type, description, transaction_date)
                        VALUES (@StudentId, @Amount, 'Recharge', 'bKash recharge approved', NOW())", connection, transaction);
                    history.Parameters.AddWithValue("@StudentId", studentId);
                    history.Parameters.AddWithValue("@Amount", amount);
                    history.ExecuteNonQuery();
                }

                using MySqlCommand status = new MySqlCommand(@"
                    UPDATE wallet_recharge_requests SET status = @Status, reviewed_at = NOW()
                    WHERE request_id = @RequestId", connection, transaction);
                status.Parameters.AddWithValue("@Status", approved ? "Approved" : "Rejected");
                status.Parameters.AddWithValue("@RequestId", requestId);
                status.ExecuteNonQuery();
                transaction.Commit();
                TempData["WalletSuccess"] = approved ? "Recharge approved and balance added." : "Recharge request rejected.";
            }
            catch
            {
                transaction.Rollback();
                TempData["WalletError"] = "Recharge review failed.";
            }

            return RedirectToAction("Wallet");
        }

        private static void EnsureRechargeRequestTable(MySqlConnection connection)
        {
            using MySqlCommand command = new MySqlCommand(@"
                CREATE TABLE IF NOT EXISTS wallet_recharge_requests (
                    request_id INT AUTO_INCREMENT PRIMARY KEY,
                    student_id INT NOT NULL,
                    amount DECIMAL(12,2) NOT NULL,
                    bkash_number VARCHAR(30) NOT NULL,
                    transaction_id VARCHAR(100) NOT NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'Pending',
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    reviewed_at DATETIME NULL,
                    INDEX idx_recharge_student (student_id),
                    UNIQUE KEY uq_recharge_transaction (transaction_id)
                )", connection);
            command.ExecuteNonQuery();
        }

        // ============================
        // ADMIN NOTIFICATIONS
        // ============================

        [HttpGet]
        public IActionResult Notifications()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            AdminNotificationViewModel model = new AdminNotificationViewModel();
            LoadActiveStudents(model);
            LoadRecentNotifications(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendNotification(AdminNotificationViewModel model)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToAction("Login");
            }

            if (model.StudentId.HasValue && model.StudentId.Value <= 0)
            {
                model.StudentId = null;
            }

            if (!ModelState.IsValid)
            {
                LoadActiveStudents(model);
                LoadRecentNotifications(model);
                return View("Notifications", model);
            }

            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            if (model.StudentId.HasValue)
            {
                using MySqlCommand studentCommand = new MySqlCommand(@"
                    SELECT COUNT(*)
                    FROM students
                    WHERE student_id = @StudentId
                    AND is_active = 1", connection);

                studentCommand.Parameters.AddWithValue("@StudentId", model.StudentId.Value);

                if (Convert.ToInt32(studentCommand.ExecuteScalar()) == 0)
                {
                    ModelState.AddModelError("StudentId", "Selected student is not active.");
                    LoadActiveStudents(model);
                    LoadRecentNotifications(model);
                    return View("Notifications", model);
                }
            }

            const string query = @"
                INSERT INTO notifications
                (
                    student_id,
                    title,
                    message,
                    notification_type,
                    is_read,
                    created_at
                )
                VALUES
                (
                    @StudentId,
                    @Title,
                    @Message,
                    @NotificationType,
                    0,
                    NOW()
                )";

            using MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", model.StudentId.HasValue ? model.StudentId.Value : DBNull.Value);
            command.Parameters.AddWithValue("@Title", model.Title.Trim());
            command.Parameters.AddWithValue("@Message", model.Message.Trim());
            command.Parameters.AddWithValue("@NotificationType", "Announcement");
            command.ExecuteNonQuery();

            TempData["SuccessMessage"] = model.StudentId.HasValue
                ? "Notification sent to the selected student."
                : "Announcement sent to all active students.";

            return RedirectToAction("Notifications");
        }

        private void LoadRecentNotifications(AdminNotificationViewModel model)
        {
            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            const string query = @"
                SELECT
                    notification_id,
                    student_id,
                    title,
                    message,
                    notification_type,
                    is_read,
                    created_at
                FROM notifications
                WHERE student_id IS NULL
                  AND created_at >= DATE_SUB(NOW(), INTERVAL 30 DAY)
                ORDER BY created_at DESC
                LIMIT 12";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                model.RecentNotifications.Add(new NotificationViewModel
                {
                    NotificationId = Convert.ToInt32(reader["notification_id"]),
                    StudentId = reader["student_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["student_id"]),
                    Title = reader["title"].ToString() ?? "",
                    Message = reader["message"].ToString() ?? "",
                    NotificationType = reader["notification_type"].ToString() ?? "",
                    IsRead = Convert.ToBoolean(reader["is_read"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }
        }

        private void LoadActiveStudents(AdminNotificationViewModel model)
        {
            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            using MySqlCommand command = new MySqlCommand(@"
                SELECT student_id, name, room_number
                FROM students
                WHERE is_active = 1
                ORDER BY name", connection);

            using MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                model.Students.Add(new AdminStudentOptionViewModel
                {
                    StudentId = Convert.ToInt32(reader["student_id"]),
                    Name = reader["name"].ToString() ?? "",
                    RoomNumber = reader["room_number"].ToString() ?? ""
                });
            }
        }

        // ============================
        // ADMIN DASHBOARD
        // ============================

        [HttpGet]
        public IActionResult Dashboard()
        {
            int? adminId =
                HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToAction("Login");
            }

            AdminDashboardViewModel model = new AdminDashboardViewModel();
            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            using (MySqlCommand command = new MySqlCommand(@"
                SELECT
                    COUNT(*) AS active_students,
                    COALESCE(SUM(wallet_balance < 100), 0) AS low_balance_count,
                    COALESCE(SUM(GREATEST(100 - wallet_balance, 0)), 0) AS total_due
                FROM students
                WHERE is_active = 1", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    model.ActiveStudents = Convert.ToInt32(reader["active_students"]);
                    model.LowBalanceCount = Convert.ToInt32(reader["low_balance_count"]);
                    model.TotalDue = Convert.ToDecimal(reader["total_due"]);
                }
            }

            using (MySqlCommand command = new MySqlCommand(@"
                SELECT
                    (SELECT COUNT(*)
                     FROM meal_bookings
                     WHERE status = 'Booked'
                     AND booking_date = CURDATE()) AS today_meals,
                    (SELECT COALESCE(SUM(mr.price), 0)
                     FROM meal_bookings mb
                     INNER JOIN meal_rates mr ON mr.meal_rate_id = mb.meal_rate_id
                     WHERE mb.status = 'Booked'
                     AND YEAR(mb.booking_date) = YEAR(CURDATE())
                     AND MONTH(mb.booking_date) = MONTH(CURDATE())) AS monthly_revenue", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    model.TodayMeals = Convert.ToInt32(reader["today_meals"]);
                    model.MonthlyRevenue = Convert.ToDecimal(reader["monthly_revenue"]);
                }
            }

            using (MySqlCommand command = new MySqlCommand(@"
                SELECT
                    YEAR(mb.booking_date) AS revenue_year,
                    MONTH(mb.booking_date) AS revenue_month,
                    COALESCE(SUM(mr.price), 0) AS revenue
                FROM meal_bookings mb
                INNER JOIN meal_rates mr ON mr.meal_rate_id = mb.meal_rate_id
                WHERE mb.status = 'Booked'
                AND mb.booking_date >= DATE_FORMAT(
                    DATE_SUB(CURDATE(), INTERVAL 5 MONTH), '%Y-%m-01')
                GROUP BY YEAR(mb.booking_date), MONTH(mb.booking_date)
                ORDER BY revenue_year, revenue_month", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                Dictionary<string, decimal> revenues = new();

                while (reader.Read())
                {
                    string key = $"{reader["revenue_year"]}-{reader["revenue_month"]}";
                    revenues[key] = Convert.ToDecimal(reader["revenue"]);
                }

                DateTime firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                    .AddMonths(-5);

                for (int monthIndex = 0; monthIndex < 6; monthIndex++)
                {
                    DateTime month = firstMonth.AddMonths(monthIndex);
                    string key = $"{month.Year}-{month.Month}";
                    decimal revenue = revenues.GetValueOrDefault(key);

                    model.MonthlyRevenueData.Add(new MonthlyRevenueViewModel
                    {
                        Month = month.ToString("MMM"),
                        Revenue = revenue
                    });

                    model.SixMonthRevenue += revenue;
                }
            }

            using (MySqlCommand command = new MySqlCommand(@"
                SELECT
                    mr.meal_type,
                    COUNT(mb.booking_id) AS booked_count,
                    COALESCE(SUM(mr.price), 0) AS collected
                FROM meal_rates mr
                LEFT JOIN meal_bookings mb
                    ON mb.meal_rate_id = mr.meal_rate_id
                    AND mb.booking_date = CURDATE()
                    AND mb.status = 'Booked'
                WHERE mr.is_active = 1
                GROUP BY mr.meal_rate_id, mr.meal_type, mr.price
                ORDER BY mr.meal_rate_id", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string mealType = reader["meal_type"].ToString() ?? "";
                    model.TodaySessions.Add(new MealSessionViewModel
                    {
                        MealType = mealType,
                        Time = GetMealTime(mealType),
                        Icon = GetMealIcon(mealType),
                        BookedCount = Convert.ToInt32(reader["booked_count"]),
                        TotalStudents = model.ActiveStudents,
                        Collected = Convert.ToDecimal(reader["collected"])
                    });
                }
            }

            using (MySqlCommand command = new MySqlCommand(@"
                SELECT
                    s.name,
                    s.room_number,
                    mr.meal_type,
                    mr.price,
                    mb.booking_date,
                    mb.status
                FROM meal_bookings mb
                INNER JOIN students s ON s.student_id = mb.student_id
                INNER JOIN meal_rates mr ON mr.meal_rate_id = mb.meal_rate_id
                ORDER BY mb.booking_date DESC, mb.booked_at DESC
                LIMIT 6", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string name = reader["name"].ToString() ?? "";
                    model.RecentActivities.Add(new RecentMealActivityViewModel
                    {
                        Initials = GetInitials(name),
                        StudentName = name,
                        MealType = reader["meal_type"].ToString() ?? "",
                        RoomNumber = reader["room_number"].ToString() ?? "",
                        Amount = Convert.ToDecimal(reader["price"]),
                        BookingDate = Convert.ToDateTime(reader["booking_date"]),
                        Status = reader["status"].ToString() ?? ""
                    });
                }
            }

            using (MySqlCommand command = new MySqlCommand(@"
                SELECT name, room_number, wallet_balance
                FROM students
                WHERE is_active = 1
                AND wallet_balance < 100
                ORDER BY wallet_balance ASC
                LIMIT 5", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string name = reader["name"].ToString() ?? "";
                    model.LowBalanceAlerts.Add(new LowBalanceAlertViewModel
                    {
                        Initials = GetInitials(name),
                        StudentName = name,
                        RoomNumber = reader["room_number"].ToString() ?? "",
                        Balance = Convert.ToDecimal(reader["wallet_balance"])
                    });
                }
            }

            return View(model);
        }

        private static string GetMealTime(string mealType)
        {
            return mealType.ToLowerInvariant() switch
            {
                "breakfast" => "7–9 AM",
                "lunch" => "12:30–2:30 PM",
                "dinner" => "7–9 PM",
                _ => ""
            };
        }

        private static string GetMealIcon(string mealType)
        {
            return mealType.ToLowerInvariant() switch
            {
                "breakfast" => "🌅",
                "lunch" => "☀️",
                "dinner" => "🌙",
                _ => "🍽"
            };
        }

        private static string GetInitials(string name)
        {
            string[] parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "?",
                1 => parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant(),
                _ => $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant()
            };
        }


        // ============================
        // ADMIN LOGOUT
        // ============================

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminId");
            HttpContext.Session.Remove("AdminName");
            HttpContext.Session.Remove("AdminUsername");

            return RedirectToAction("Login");
        }
    }
}