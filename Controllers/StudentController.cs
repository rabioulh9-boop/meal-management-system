using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using meal_management.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace meal_management.Controllers
{
    public class StudentController : Controller
    {
        private readonly IConfiguration _configuration;

        public StudentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ============================
        // STUDENT DASHBOARD
        // ============================

        [HttpGet]
        public IActionResult Dashboard()
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            StudentDashboardViewModel model =
                new StudentDashboardViewModel();

            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();
            EnsureRechargeRequestTable(connection);


            // =====================================================
            // STUDENT INFORMATION
            // =====================================================

            string studentQuery = @"
                SELECT
                    name,
                    room_number,
                    wallet_balance
                FROM students
                WHERE student_id = @StudentId
                AND is_active = 1
                LIMIT 1";

            using (MySqlCommand command =
                new MySqlCommand(studentQuery, connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                using MySqlDataReader reader =
                    command.ExecuteReader();

                if (!reader.Read())
                {
                    return RedirectToAction(
                        "Login",
                        "Account"
                    );
                }

                model.StudentName =
                    reader["name"].ToString() ?? "";

                model.RoomNumber =
                    reader["room_number"].ToString() ?? "";

                model.WalletBalance =
                    Convert.ToDecimal(
                        reader["wallet_balance"]
                    );
            }


            // =====================================================
            // MEALS THIS MONTH
            // =====================================================

            string monthQuery = @"
                SELECT COUNT(*)
                FROM meal_bookings
                WHERE student_id = @StudentId
                AND status = 'Booked'
                AND YEAR(booking_date) = YEAR(CURDATE())
                AND MONTH(booking_date) = MONTH(CURDATE())";

            using (MySqlCommand command =
                new MySqlCommand(monthQuery, connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                model.MealsThisMonth =
                    Convert.ToInt32(
                        command.ExecuteScalar()
                    );
            }


            // =====================================================
            // TOTAL SPENT THIS MONTH
            // =====================================================

            string spentQuery = @"
                SELECT COALESCE(SUM(mr.price), 0)
                FROM meal_bookings mb
                INNER JOIN meal_rates mr
                    ON mr.meal_rate_id = mb.meal_rate_id
                WHERE mb.student_id = @StudentId
                AND mb.status = 'Booked'
                AND YEAR(mb.booking_date) = YEAR(CURDATE())
                AND MONTH(mb.booking_date) = MONTH(CURDATE())";

            using (MySqlCommand command =
                new MySqlCommand(spentQuery, connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                model.TotalSpent =
                    Convert.ToDecimal(
                        command.ExecuteScalar()
                    );
            }


            // =====================================================
            // TODAY'S BOOKED COUNT
            // =====================================================

            string todayBookedQuery = @"
                SELECT COUNT(*)
                FROM meal_bookings
                WHERE student_id = @StudentId
                AND booking_date = CURDATE()
                AND status = 'Booked'";

            using (MySqlCommand command =
                new MySqlCommand(
                    todayBookedQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                model.TodayBooked =
                    Convert.ToInt32(
                        command.ExecuteScalar()
                    );
            }


            // =====================================================
            // TODAY'S MEALS
            // =====================================================

            string todayMealsQuery = @"
                SELECT
                    mr.meal_rate_id,
                    mr.meal_type,
                    mr.price,
                    mb.status
                FROM meal_rates mr

                LEFT JOIN meal_bookings mb
                    ON mb.meal_rate_id = mr.meal_rate_id
                    AND mb.student_id = @StudentId
                    AND DATE(mb.booking_date) = CURDATE()

                WHERE mr.is_active = 1

                ORDER BY mr.meal_rate_id";

            using (MySqlCommand command =
                new MySqlCommand(
                    todayMealsQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                using MySqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    string mealType =
                        reader["meal_type"]
                            .ToString() ?? "";

                    TodayMealViewModel meal =
                        new TodayMealViewModel
                        {
                            MealRateId =
                                Convert.ToInt32(
                                    reader["meal_rate_id"]
                                ),

                            MealType =
                                mealType,

                            Price =
                                Convert.ToDecimal(
                                    reader["price"]
                                ),

                            IsBooked =
                                reader["status"] != DBNull.Value &&
                                reader["status"]
                                    .ToString()!
                                    .Equals(
                                        "Booked",
                                        StringComparison.OrdinalIgnoreCase
                                    )
                        };


                    // Meal time + icon

                    if (mealType.Equals(
                            "Breakfast",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        meal.Time = "7:00 – 9:00 AM";
                        meal.Icon = "🌅";
                    }
                    else if (mealType.Equals(
                                "Lunch",
                                StringComparison.OrdinalIgnoreCase))
                    {
                        meal.Time = "12:30 – 2:30 PM";
                        meal.Icon = "☀️";
                    }
                    else if (mealType.Equals(
                                "Dinner",
                                StringComparison.OrdinalIgnoreCase))
                    {
                        meal.Time = "7:00 – 9:00 PM";
                        meal.Icon = "🌙";
                    }

                    model.TodayMeals.Add(meal);
                }
            }


            // =====================================================
            // RECENT TRANSACTIONS
            // =====================================================

            string transactionQuery = @"
                SELECT
                    amount,
                    transaction_type,
                    description,
                    transaction_date
                FROM wallet_transactions
                WHERE student_id = @StudentId
                ORDER BY transaction_date DESC
                LIMIT 5";

            using (MySqlCommand command =
                new MySqlCommand(
                    transactionQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                using MySqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    string description =
                        reader["description"] == DBNull.Value
                            ? ""
                            : reader["description"]
                                .ToString()!;

                    RecentTransactionViewModel transaction =
                        new RecentTransactionViewModel
                        {
                            Amount =
                                Convert.ToDecimal(
                                    reader["amount"]
                                ),

                            Date =
                                Convert.ToDateTime(
                                    reader["transaction_date"]
                                )
                        };


                    if (description.Contains(
                            "Breakfast",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        transaction.MealType =
                            "Breakfast";
                    }
                    else if (description.Contains(
                                "Lunch",
                                StringComparison.OrdinalIgnoreCase))
                    {
                        transaction.MealType =
                            "Lunch";
                    }
                    else if (description.Contains(
                                "Dinner",
                                StringComparison.OrdinalIgnoreCase))
                    {
                        transaction.MealType =
                            "Dinner";
                    }
                    else
                    {
                        transaction.MealType =
                            description;
                    }

                    model.RecentTransactions.Add(
                        transaction
                    );
                }
            }


            // =====================================================
            // SEND MODEL TO VIEW
            // =====================================================

            return View(model);
        }


        // ============================
        // MEAL BOOKING PAGE
        // ============================

        [HttpGet]
        public IActionResult MealBooking(DateTime? date)
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }


            DateTime selectedDate =
                date?.Date ?? DateTime.Today;


            string? connectionString =
                _configuration.GetConnectionString(
                    "HostelMealDB"
                );


            if (string.IsNullOrEmpty(connectionString))
            {
                return Content(
                    "Database connection string not found."
                );
            }


            MealBookingViewModel model =
                new MealBookingViewModel
                {
                    SelectedDate = selectedDate
                };


            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();


            // ==================================
            // GET STUDENT WALLET BALANCE
            // ==================================

            string walletQuery = @"
                SELECT wallet_balance
                FROM students
                WHERE student_id = @StudentId
                LIMIT 1";


            using (MySqlCommand walletCommand =
                   new MySqlCommand(
                       walletQuery,
                       connection))
            {
                walletCommand.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );


                object? walletResult =
                    walletCommand.ExecuteScalar();


                if (walletResult != null &&
                    walletResult != DBNull.Value)
                {
                    model.WalletBalance =
                        Convert.ToDecimal(walletResult);
                }
            }


            // ==================================
            // GET MEAL RATES
            // + CHECK BOOKING
            // ==================================

            string mealQuery = @"
                SELECT
                    mr.meal_rate_id,
                    mr.meal_type,
                    mr.price,
                    mr.is_active,
                    mr.description,
                    mb.status

                FROM meal_rates mr

                LEFT JOIN meal_bookings mb
                    ON mb.meal_rate_id = mr.meal_rate_id
                    AND mb.student_id = @StudentId
                    AND DATE(mb.booking_date) = @BookingDate

                WHERE mr.is_active = 1

                ORDER BY mr.meal_rate_id";


            using (MySqlCommand mealCommand =
                   new MySqlCommand(
                       mealQuery,
                       connection))
            {
                mealCommand.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                mealCommand.Parameters.AddWithValue(
                    "@BookingDate",
                    selectedDate
                );


                using MySqlDataReader reader =
                    mealCommand.ExecuteReader();


                while (reader.Read())
                {
                    string mealType =
                        reader["meal_type"]
                            .ToString()!
                            .ToLower();


                    MealBookingItemViewModel meal =
                        new MealBookingItemViewModel
                        {
                            MealRateId =
                                Convert.ToInt32(
                                    reader["meal_rate_id"]
                                ),

                            MealType =
                                reader["meal_type"]
                                    .ToString()!,

                            Price =
                                Convert.ToDecimal(
                                    reader["price"]
                                ),

                            IsActive =
                                Convert.ToBoolean(
                                    reader["is_active"]
                                ),

                            Status =
                                reader["status"] ==
                                DBNull.Value
                                    ? ""
                                    : reader["status"]
                                        .ToString()!,
                            
                            Description =
                                reader["description"] == DBNull.Value
                                    ? ""
                                    : reader["description"].ToString()!,
                        };


                    meal.IsBooked =
                        meal.Status.ToLower() == "booked";
                    
                    model.Meals.Add(meal);
                }
            }


            // ==================================
            // RECENT BOOKINGS
            // ==================================

            string recentQuery = @"
                SELECT
                    mr.meal_type,
                    mr.price,
                    mb.booking_date,
                    mb.booked_at,
                    mb.cancelled_at,
                    mb.status

                FROM meal_bookings mb

                INNER JOIN meal_rates mr
                    ON mb.meal_rate_id =
                       mr.meal_rate_id

                WHERE mb.student_id = @StudentId

                ORDER BY mb.booking_date DESC,
                         mb.booked_at DESC

                LIMIT 10";


            using (MySqlCommand recentCommand =
                   new MySqlCommand(
                       recentQuery,
                       connection))
            {
                recentCommand.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );


                using MySqlDataReader reader =
                    recentCommand.ExecuteReader();


                while (reader.Read())
                {
                    model.RecentBookings.Add(
                        new RecentBookingViewModel
                        {
                            MealType =
                                reader["meal_type"]
                                    .ToString()!,

                            Price =
                                Convert.ToDecimal(
                                    reader["price"]
                                ),

                            BookingDate =
                                Convert.ToDateTime(
                                    reader["booking_date"]
                                ),

                            BookedAt =
                                reader["booked_at"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        reader["booked_at"]
                                    ),

                            CancelledAt =
                                reader["cancelled_at"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        reader["cancelled_at"]
                                    ),

                            Status =
                                reader["status"]
                                    .ToString()!
                        }
                    );
                }
            }


            return View(model);
        }

        [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult BookMeal(int mealRateId, DateTime bookingDate)
            {
                int? studentId =
                    HttpContext.Session.GetInt32("StudentId");

                if (studentId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                string? connectionString =
                    _configuration.GetConnectionString("HostelMealDB");

                if (string.IsNullOrEmpty(connectionString))
                {
                    return Content("Database connection string not found.");
                }

                using MySqlConnection connection =
                    new MySqlConnection(connectionString);

                connection.Open();

                using MySqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    // 1. Get meal price
                    string mealQuery = @"
                        SELECT
                            price,
                            meal_type
                        FROM meal_rates
                        WHERE meal_rate_id = @MealRateId
                        AND is_active = 1
                        LIMIT 1";

                    decimal mealPrice;
                    string mealType;

                    using (MySqlCommand mealCommand =
                        new MySqlCommand(
                            mealQuery,
                            connection,
                            transaction))
                    {
                        mealCommand.Parameters.AddWithValue(
                            "@MealRateId",
                            mealRateId
                        );

                        using MySqlDataReader reader =
                            mealCommand.ExecuteReader();

                        if (!reader.Read())
                        {
                            reader.Close();
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "Meal is not available.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }

                        mealPrice =
                            Convert.ToDecimal(
                                reader["price"]
                            );

                        mealType =
                            reader["meal_type"]
                                .ToString() ?? "";

                        reader.Close();
                    }

                    // ==========================================
                    // BOOKING TIME VALIDATION
                    // ==========================================

                    if (bookingDate.Date < DateTime.Today)
                    {
                        transaction.Rollback();

                        TempData["ErrorMessage"] =
                            "You cannot book a meal for a past date.";

                        return RedirectToAction(
                            "MealBooking",
                            new { date = bookingDate }
                        );
                    }


                    // Only apply time restriction for today's meal
                    if (bookingDate.Date == DateTime.Today)
                    {
                        TimeSpan now =
                            DateTime.Now.TimeOfDay;

                        // Breakfast
                        if (mealType.Equals(
                                "Breakfast",
                                StringComparison.OrdinalIgnoreCase)
                                && now >= new TimeSpan(12, 0, 0))
                        {
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "Breakfast booking is closed. " +
                                "Breakfast can only be booked before 12:00 PM.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }


                        // Lunch
                        if (mealType.Equals(
                                "Lunch",
                                StringComparison.OrdinalIgnoreCase)
                                && now >= new TimeSpan(10, 0, 0))
                        {
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "Lunch booking is closed. " +
                                "Lunch can only be booked before 10:00 AM.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }


                        // Dinner
                        if (mealType.Equals(
                                "Dinner",
                                StringComparison.OrdinalIgnoreCase)
                                && now >= new TimeSpan(18, 0, 0))
                        {
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "Dinner booking is closed. " +
                                "Dinner can only be booked before 6:00 PM.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }
                    }

                    using (MySqlCommand mealCommand =
                        new MySqlCommand(mealQuery, connection, transaction))
                    {
                        mealCommand.Parameters.AddWithValue(
                            "@MealRateId",
                            mealRateId
                        );

                        object? result = mealCommand.ExecuteScalar();

                        if (result == null)
                        {
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "Meal is not available.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }

                        mealPrice = Convert.ToDecimal(result);
                    }


                    // 2. Check duplicate booking
                    string duplicateQuery = @"
                        SELECT COUNT(*)
                        FROM meal_bookings
                        WHERE student_id = @StudentId
                        AND meal_rate_id = @MealRateId
                        AND DATE(booking_date) = @BookingDate
                        AND status = 'booked'";

                    using (MySqlCommand duplicateCommand =
                        new MySqlCommand(
                            duplicateQuery,
                            connection,
                            transaction))
                    {
                        duplicateCommand.Parameters.AddWithValue(
                            "@StudentId",
                            studentId.Value
                        );

                        duplicateCommand.Parameters.AddWithValue(
                            "@MealRateId",
                            mealRateId
                        );

                        duplicateCommand.Parameters.AddWithValue(
                            "@BookingDate",
                            bookingDate.Date
                        );

                        int existingBooking =
                            Convert.ToInt32(
                                duplicateCommand.ExecuteScalar()
                            );

                        if (existingBooking > 0)
                        {
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "This meal is already booked.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }
                    }


                    // 3. Check wallet balance
                    string walletQuery = @"
                        SELECT wallet_balance
                        FROM students
                        WHERE student_id = @StudentId
                        AND is_active = 1
                        FOR UPDATE";

                    decimal walletBalance;

                    using (MySqlCommand walletCommand =
                        new MySqlCommand(
                            walletQuery,
                            connection,
                            transaction))
                    {
                        walletCommand.Parameters.AddWithValue(
                            "@StudentId",
                            studentId.Value
                        );

                        object? result =
                            walletCommand.ExecuteScalar();

                        if (result == null)
                        {
                            transaction.Rollback();

                            TempData["ErrorMessage"] =
                                "Student account not found.";

                            return RedirectToAction(
                                "MealBooking",
                                new { date = bookingDate }
                            );
                        }

                        walletBalance =
                            Convert.ToDecimal(result);
                    }


                    // 4. Insufficient balance
                    if (walletBalance < mealPrice)
                    {
                        transaction.Rollback();

                        TempData["ErrorMessage"] =
                            "Insufficient wallet balance.";

                        return RedirectToAction(
                            "MealBooking",
                            new { date = bookingDate }
                        );
                    }


                    // 5. Deduct wallet balance
                    string updateWalletQuery = @"
                        UPDATE students
                        SET wallet_balance =
                            wallet_balance - @Price
                        WHERE student_id = @StudentId";

                    using (MySqlCommand walletUpdateCommand =
                        new MySqlCommand(
                            updateWalletQuery,
                            connection,
                            transaction))
                    {
                        walletUpdateCommand.Parameters.AddWithValue(
                            "@Price",
                            mealPrice
                        );

                        walletUpdateCommand.Parameters.AddWithValue(
                            "@StudentId",
                            studentId.Value
                        );

                        walletUpdateCommand.ExecuteNonQuery();
                    }


                    // 6. Create booking
                    string bookingQuery = @"
                        INSERT INTO meal_bookings
                        (
                            student_id,
                            meal_rate_id,
                            booking_date,
                            status,
                            booked_at
                        )
                        VALUES
                        (
                            @StudentId,
                            @MealRateId,
                            @BookingDate,
                            'booked',
                            NOW()
                        )";

                    using (MySqlCommand bookingCommand =
                        new MySqlCommand(
                            bookingQuery,
                            connection,
                            transaction))
                    {
                        bookingCommand.Parameters.AddWithValue(
                            "@StudentId",
                            studentId.Value
                        );

                        bookingCommand.Parameters.AddWithValue(
                            "@MealRateId",
                            mealRateId
                        );

                        bookingCommand.Parameters.AddWithValue(
                            "@BookingDate",
                            bookingDate.Date
                        );

                        bookingCommand.ExecuteNonQuery();
                    }

                    string notificationQuery = @"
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
                            'Booking Confirmed',
                            @Message,
                            'BookingConfirmation',
                            0,
                            NOW()
                        )";

                    using (MySqlCommand notificationCommand =
                        new MySqlCommand(
                            notificationQuery,
                            connection,
                            transaction))
                    {
                        notificationCommand.Parameters.AddWithValue(
                            "@StudentId",
                            studentId.Value);

                        notificationCommand.Parameters.AddWithValue(
                            "@Message",
                            $"Your {mealType} booking for {bookingDate:yyyy-MM-dd} is confirmed.");

                        notificationCommand.ExecuteNonQuery();
                    }


                    // 7. Everything successful
                    transaction.Commit();

                    TempData["SuccessMessage"] =
                        "Meal booked successfully.";

                    return RedirectToAction(
                        "MealBooking",
                        new { date = bookingDate }
                    );
                }
                catch
                {
                    transaction.Rollback();

                    TempData["ErrorMessage"] =
                        "Booking failed. Please try again.";

                    return RedirectToAction(
                        "MealBooking",
                        new { date = bookingDate }
                    );
                }
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult CancelBooking(
                int mealRateId,
                DateTime bookingDate)
            {
                int? studentId =
                    HttpContext.Session.GetInt32("StudentId");

                if (studentId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                string? connectionString =
                    _configuration.GetConnectionString("HostelMealDB");

                using MySqlConnection connection =
                    new MySqlConnection(connectionString);

                connection.Open();

                // First find the booking
                string query = @"
                    SELECT
                        mb.booking_id,
                        mb.status,
                        mr.meal_type,
                        mr.price
                    FROM meal_bookings mb
                    INNER JOIN meal_rates mr
                        ON mr.meal_rate_id = mb.meal_rate_id
                    WHERE mb.student_id = @StudentId
                    AND mb.meal_rate_id = @MealRateId
                    AND DATE(mb.booking_date) = @BookingDate
                    AND mb.status = 'Booked'
                    LIMIT 1";

                int bookingId;
                string mealType;
                decimal price;

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@StudentId",
                        studentId.Value);

                    command.Parameters.AddWithValue(
                        "@MealRateId",
                        mealRateId);

                    command.Parameters.AddWithValue(
                        "@BookingDate",
                        bookingDate.Date);

                    using MySqlDataReader reader =
                        command.ExecuteReader();

                    if (!reader.Read())
                    {
                        TempData["ErrorMessage"] =
                            "Booking not found.";

                        return RedirectToAction(
                            "MealBooking",
                            new { date = bookingDate });
                    }

                    bookingId =
                        Convert.ToInt32(reader["booking_id"]);

                    mealType =
                        reader["meal_type"].ToString() ?? "";

                    price =
                        Convert.ToDecimal(reader["price"]);
                }


                // Cancellation time
                TimeSpan now =
                    DateTime.Now.TimeOfDay;

                if (bookingDate.Date != DateTime.Today)
                {
                    TempData["ErrorMessage"] =
                        "Only today's meal can be cancelled.";

                    return RedirectToAction(
                        "MealBooking",
                        new { date = bookingDate });
                }


                // Breakfast cannot be cancelled
                if (mealType.Equals(
                        "Breakfast",
                        StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] =
                         "Breakfast cannot be cancelled. " +
                        "Breakfast bookings are final once confirmed.";

                    return RedirectToAction(
                        "MealBooking",
                        new { date = bookingDate });
                }


                // Lunch before 11 AM
                if (mealType.Equals(
                        "Lunch",
                        StringComparison.OrdinalIgnoreCase)
                    && now >= new TimeSpan(11, 0, 0))
                {
                    TempData["ErrorMessage"] =
                        "Lunch cancellation is closed. " +
                        "Lunch can only be cancelled before 11:00 AM.";

                    return RedirectToAction(
                        "MealBooking",
                        new { date = bookingDate });
                }


                // Dinner before 6 PM
                if (mealType.Equals(
                        "Dinner",
                        StringComparison.OrdinalIgnoreCase)
                    && now >= new TimeSpan(18, 0, 0))
                {
                    TempData["ErrorMessage"] =
                        "Dinner cancellation is closed. " +
                        "Dinner can only be cancelled before 6:00 PM.";

                    return RedirectToAction(
                        "MealBooking",
                        new { date = bookingDate });
                }


                // Cancel booking
                string cancelQuery = @"
                    UPDATE meal_bookings
                    SET
                        status = 'cancelled',
                        cancelled_at = NOW()
                    WHERE booking_id = @BookingId
                    AND student_id = @StudentId
                    AND status = 'Booked'";

                using (MySqlCommand cancelCommand =
                    new MySqlCommand(
                        cancelQuery,
                        connection))
                {
                    cancelCommand.Parameters.AddWithValue(
                        "@BookingId",
                        bookingId);

                    cancelCommand.Parameters.AddWithValue(
                        "@StudentId",
                        studentId.Value);

                    cancelCommand.ExecuteNonQuery();
                }


                // Refund wallet
                string refundQuery = @"
                    UPDATE students
                    SET wallet_balance =
                        wallet_balance + @Price
                    WHERE student_id = @StudentId";

                using (MySqlCommand refundCommand =
                    new MySqlCommand(
                        refundQuery,
                        connection))
                {
                    refundCommand.Parameters.AddWithValue(
                        "@Price",
                        price);

                    refundCommand.Parameters.AddWithValue(
                        "@StudentId",
                        studentId.Value);

                    refundCommand.ExecuteNonQuery();
                }


                string refundTransactionQuery = @"
                    INSERT INTO wallet_transactions
                    (
                        student_id,
                        amount,
                        transaction_type,
                        description,
                        transaction_date
                    )
                    VALUES
                    (
                        @StudentId,
                        @Amount,
                        'Meal Refund',
                        @Description,
                        NOW()
                    )";

                using (MySqlCommand refundTransactionCommand =
                    new MySqlCommand(
                        refundTransactionQuery,
                        connection))
                {
                    refundTransactionCommand.Parameters.AddWithValue(
                        "@StudentId",
                        studentId.Value);

                    refundTransactionCommand.Parameters.AddWithValue(
                        "@Amount",
                        price);

                    refundTransactionCommand.Parameters.AddWithValue(
                        "@Description",
                        $"{mealType} cancelled amount");

                    refundTransactionCommand.ExecuteNonQuery();
                }

                string notificationQuery = @"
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
                        'Meal Cancelled',
                        @Message,
                        'MealRefund',
                        0,
                        NOW()
                    )";

                using (MySqlCommand notificationCommand =
                    new MySqlCommand(
                        notificationQuery,
                        connection))
                {
                    notificationCommand.Parameters.AddWithValue(
                        "@StudentId",
                        studentId.Value);

                    notificationCommand.Parameters.AddWithValue(
                        "@Message",
                        $"Your {mealType} booking was cancelled and ৳{price:N0} was refunded to your wallet.");

                    notificationCommand.ExecuteNonQuery();
                }


                TempData["SuccessMessage"] =
                    $"{mealType} cancelled successfully. " +
                    $"৳{price:N0} refunded.";

                return RedirectToAction(
                    "MealBooking",
                    new { date = bookingDate });
            }

        [HttpGet]
        public IActionResult Notifications()
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<NotificationViewModel> notifications =
                new List<NotificationViewModel>();

            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            const string cleanupQuery = @"
                DELETE FROM notifications
                WHERE student_id = @StudentId
                AND created_at < DATE_SUB(NOW(), INTERVAL 30 DAY)";

            using (MySqlCommand cleanupCommand =
                new MySqlCommand(cleanupQuery, connection))
            {
                cleanupCommand.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value);

                cleanupCommand.ExecuteNonQuery();
            }

            string query = @"
                SELECT
                    notification_id,
                    student_id,
                    title,
                    message,
                    notification_type,
                    is_read,
                    created_at
                FROM notifications
                     WHERE (student_id = @StudentId
                        OR (student_id IS NULL AND notification_type = 'Announcement'))
                     AND created_at >= DATE_SUB(NOW(), INTERVAL 30 DAY)
                ORDER BY created_at DESC";

            using (MySqlCommand command =
                new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value);

                using MySqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    notifications.Add(
                        new NotificationViewModel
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

            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkNotificationRead(int notificationId)
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                UPDATE notifications
                SET is_read = 1
                WHERE notification_id = @NotificationId
                AND (student_id = @StudentId
                     OR (student_id IS NULL AND notification_type = 'Announcement'))";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@NotificationId",
                notificationId);

            command.Parameters.AddWithValue(
                "@StudentId",
                studentId.Value);

            command.ExecuteNonQuery();

            return RedirectToAction("Notifications");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteNotification(int notificationId)
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            string connectionString =
                _configuration.GetConnectionString("HostelMealDB")!;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                DELETE FROM notifications
                WHERE notification_id = @NotificationId
                AND student_id = @StudentId";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@NotificationId",
                notificationId);

            command.Parameters.AddWithValue(
                "@StudentId",
                studentId.Value);

            command.ExecuteNonQuery();

            return RedirectToAction("Notifications");
        }

        // ============================
        // STUDENT WALLET PAGE
        // ============================
        
        [HttpGet]
        public IActionResult Wallet()
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            WalletViewModel model = new WalletViewModel();

            string? connectionString =
                _configuration.GetConnectionString("HostelMealDB");

            if (string.IsNullOrEmpty(connectionString))
            {
                return Content("Database connection string not found.");
            }

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();


            // =====================================================
            // STUDENT INFORMATION + CURRENT BALANCE
            // =====================================================

            string studentQuery = @"
                SELECT
                    name,
                    room_number,
                    wallet_balance
                FROM students
                WHERE student_id = @StudentId
                AND is_active = 1
                LIMIT 1";

            using (MySqlCommand command =
                new MySqlCommand(studentQuery, connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                using MySqlDataReader reader =
                    command.ExecuteReader();

                if (!reader.Read())
                {
                    return RedirectToAction(
                        "Login",
                        "Account"
                    );
                }

                model.StudentName =
                    reader["name"].ToString() ?? "";

                model.RoomNumber =
                    reader["room_number"].ToString() ?? "";

                model.Balance =
                    Convert.ToDecimal(
                        reader["wallet_balance"]
                    );
            }


            // =====================================================
            // TOTAL RECHARGED
            // =====================================================

            string rechargeQuery = @"
                SELECT COALESCE(
                    SUM(
                        CASE
                            WHEN amount > 0
                            THEN amount
                            ELSE 0
                        END
                    ),
                    0
                )
                FROM wallet_transactions
                WHERE student_id = @StudentId";

            rechargeQuery += @"
                AND LOWER(COALESCE(transaction_type, '')) <> 'meal refund'";

            using (MySqlCommand command =
                new MySqlCommand(
                    rechargeQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                model.TotalRecharged =
                    Convert.ToDecimal(
                        command.ExecuteScalar()
                    );
            }


            // =====================================================
            // TOTAL SPENT
            // =====================================================

            string spentQuery = @"
                SELECT COALESCE(
                    SUM(mr.price),
                    0
                )
                FROM meal_bookings mb
                INNER JOIN meal_rates mr
                    ON mr.meal_rate_id = mb.meal_rate_id
                WHERE mb.student_id = @StudentId
                AND mb.status = 'Booked'";

            using (MySqlCommand command =
                new MySqlCommand(
                    spentQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                model.TotalSpent =
                    Convert.ToDecimal(
                        command.ExecuteScalar()
                    );
            }


            // =====================================================
            // TRANSACTION COUNT
            // =====================================================

            string countQuery = @"
                SELECT COUNT(*)
                FROM wallet_transactions
                WHERE student_id = @StudentId";

            using (MySqlCommand command =
                new MySqlCommand(
                    countQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                model.TransactionCount =
                    Convert.ToInt32(
                        command.ExecuteScalar()
                    );
            }


            // =====================================================
            // TRANSACTION HISTORY
            // =====================================================

            string transactionQuery = @"
                SELECT
                    amount,
                    transaction_type,
                    description,
                    transaction_date
                FROM wallet_transactions
                WHERE student_id = @StudentId
                ORDER BY transaction_date ASC";

            using (MySqlCommand command =
                new MySqlCommand(
                    transactionQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                using MySqlDataReader reader =
                    command.ExecuteReader();

                decimal runningBalance = 0;

                while (reader.Read())
                {
                    decimal amount =
                        Convert.ToDecimal(
                            reader["amount"]
                        );

                    string transactionType =
                        reader["transaction_type"] == DBNull.Value
                            ? ""
                            : reader["transaction_type"]
                                .ToString() ?? "";

                    string description =
                        reader["description"] == DBNull.Value
                            ? ""
                            : reader["description"]
                                .ToString() ?? "";

                    bool isCredit =
                        amount > 0;

                    runningBalance += amount;

                    model.Transactions.Add(
                        new WalletTransactionViewModel
                        {
                            Amount = amount,

                            TransactionType =
                                transactionType,

                            Description =
                                description,

                            Date =
                                Convert.ToDateTime(
                                    reader["transaction_date"]
                                ),

                            BalanceAfter =
                                runningBalance,

                            IsCredit =
                                isCredit
                        }
                    );
                }
            }


            // Latest transaction first
            model.Transactions =
                model.Transactions
                    .OrderByDescending(x => x.Date)
                    .ToList();

            string rechargeRequestsQuery = @"
                SELECT request_id, amount, bkash_number, transaction_id, status, created_at
                FROM wallet_recharge_requests
                WHERE student_id = @StudentId
                ORDER BY created_at DESC
                LIMIT 10";

            using (MySqlCommand command = new MySqlCommand(rechargeRequestsQuery, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId.Value);
                using MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    model.RechargeRequests.Add(new WalletRechargeRequestViewModel
                    {
                        RequestId = Convert.ToInt32(reader["request_id"]),
                        Amount = Convert.ToDecimal(reader["amount"]),
                        BkashNumber = reader["bkash_number"].ToString() ?? "",
                        TransactionId = reader["transaction_id"].ToString() ?? "",
                        CreatedAt = Convert.ToDateTime(reader["created_at"]),
                        Status = reader["status"].ToString() ?? ""
                    });
                }
            }


            // =====================================================
            // RECENT MEAL BOOKING HISTORY
            // =====================================================

            string bookingHistoryQuery = @"
                SELECT
                    mr.meal_type,
                    mr.price,
                    mb.booking_date,
                    mb.booked_at,
                    mb.cancelled_at,
                    mb.status

                FROM meal_bookings mb

                INNER JOIN meal_rates mr
                    ON mb.meal_rate_id =
                    mr.meal_rate_id

                WHERE mb.student_id = @StudentId

                ORDER BY
                    mb.booking_date DESC,
                    mb.booked_at DESC

                LIMIT 10";

            using (MySqlCommand command =
                new MySqlCommand(
                    bookingHistoryQuery,
                    connection))
            {
                command.Parameters.AddWithValue(
                    "@StudentId",
                    studentId.Value
                );

                using MySqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    model.RecentBookings.Add(
                        new RecentBookingViewModel
                        {
                            MealType =
                                reader["meal_type"]
                                    .ToString() ?? "",

                            Price =
                                Convert.ToDecimal(
                                    reader["price"]
                                ),

                            BookingDate =
                                Convert.ToDateTime(
                                    reader["booking_date"]
                                ),

                            BookedAt =
                                reader["booked_at"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        reader["booked_at"]
                                    ),

                            CancelledAt =
                                reader["cancelled_at"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(
                                        reader["cancelled_at"]
                                    ),

                            Status =
                                reader["status"]
                                    .ToString() ?? ""
                        }
                    );
                }
            }


            return View(model);
        }

        // ============================
        // STUDENT RECHARGE SUBMISSION
        // ============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitRecharge(WalletRechargeRequestViewModel model)
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                TempData["WalletError"] = "Please enter a valid amount, bKash number, and transaction ID.";
                return RedirectToAction("Wallet");
            }

            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            EnsureRechargeRequestTable(connection);

            using MySqlCommand duplicateCommand = new MySqlCommand(@"
                SELECT COUNT(*) FROM wallet_recharge_requests
                WHERE transaction_id = @TransactionId", connection);
            duplicateCommand.Parameters.AddWithValue("@TransactionId", model.TransactionId.Trim());

            if (Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0)
            {
                TempData["WalletError"] = "This transaction ID has already been submitted.";
                return RedirectToAction("Wallet");
            }

            using MySqlCommand command = new MySqlCommand(@"
                INSERT INTO wallet_recharge_requests
                (student_id, amount, bkash_number, transaction_id, status, created_at)
                VALUES (@StudentId, @Amount, @BkashNumber, @TransactionId, 'Pending', NOW())", connection);
            command.Parameters.AddWithValue("@StudentId", studentId.Value);
            command.Parameters.AddWithValue("@Amount", model.Amount);
            command.Parameters.AddWithValue("@BkashNumber", model.BkashNumber.Trim());
            command.Parameters.AddWithValue("@TransactionId", model.TransactionId.Trim());
            command.ExecuteNonQuery();

            using MySqlCommand notificationCommand = new MySqlCommand(@"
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
                    NULL,
                    @Title,
                    @Message,
                    'RechargeRequest',
                    0,
                    NOW()
                )", connection);
            notificationCommand.Parameters.AddWithValue("@Title", "New recharge request");
            notificationCommand.Parameters.AddWithValue(
                "@Message",
                $"A new bKash recharge request has been submitted for ৳{model.Amount:N2} (TrxID: {model.TransactionId.Trim()}).");
            notificationCommand.ExecuteNonQuery();

            TempData["WalletSuccess"] = "Recharge request submitted. Please wait for admin approval.";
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
        // STUDENT REPORT PAGE
        // ============================
        [HttpGet]
        public IActionResult Report()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(LoadReport(studentId.Value));
        }

        [HttpGet]
        public IActionResult DownloadReportPdf()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            StudentReportViewModel report = LoadReport(studentId.Value);

            byte[] pdf = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Margin(35);
                    page.DefaultTextStyle(style => style.FontSize(10));

                    page.Header()
                        .Text("Student Meal Report")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    page.Content().Column(column =>
                    {
                        column.Spacing(12);

                        column.Item().Text(
                            $"Student: {report.StudentName}    Room: {report.RoomNumber}");

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"Wallet balance: ৳{report.WalletBalance:N2}");
                            row.RelativeItem().Text($"Total spent: ৳{report.TotalSpent:N2}");
                            row.RelativeItem().Text($"Recharged: ৳{report.TotalRecharged:N2}");
                        });

                        column.Item().Text("Meal booking history").FontSize(14).Bold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Text("Meal").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Text("Date").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Text("Rate").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Text("Status").Bold();
                            });

                            foreach (RecentBookingViewModel booking in report.Bookings)
                            {
                                table.Cell().Text(booking.MealType);
                                table.Cell().Text(booking.BookingDate.ToString("yyyy-MM-dd"));
                                table.Cell().Text($"৳{booking.Price:N2}");
                                table.Cell().Text(booking.Status);
                            }
                        });

                        column.Item().Text("Wallet transactions").FontSize(14).Bold();

                        foreach (WalletTransactionViewModel transaction in report.Transactions)
                        {
                            string label = string.IsNullOrWhiteSpace(transaction.Description)
                                ? transaction.TransactionType
                                : transaction.Description;

                            column.Item().Text(
                                $"{transaction.Date:yyyy-MM-dd HH:mm}  {label}  {transaction.Amount:+৳0.00;-৳0.00;৳0.00}");
                        }
                    });

                    page.Footer().AlignCenter().Text("Generated from Hostel Meal Management");
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", "student-meal-report.pdf");
        }

        private StudentReportViewModel LoadReport(int studentId)
        {
            string connectionString = _configuration.GetConnectionString("HostelMealDB")!;
            StudentReportViewModel model = new();

            using MySqlConnection connection = new(connectionString);
            connection.Open();

            string studentQuery = @"
                SELECT name, room_number, wallet_balance
                FROM students
                WHERE student_id = @StudentId AND is_active = 1
                LIMIT 1";

            using (MySqlCommand command = new(studentQuery, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                using MySqlDataReader reader = command.ExecuteReader();

                if (!reader.Read())
                {
                    return model;
                }

                model.StudentName = reader["name"].ToString() ?? "";
                model.RoomNumber = reader["room_number"].ToString() ?? "";
                model.WalletBalance = Convert.ToDecimal(reader["wallet_balance"]);
            }

            string totalSpentQuery = @"
                SELECT COALESCE(SUM(mr.price), 0)
                FROM meal_bookings mb
                INNER JOIN meal_rates mr ON mr.meal_rate_id = mb.meal_rate_id
                WHERE mb.student_id = @StudentId AND LOWER(mb.status) = 'booked'";

            using (MySqlCommand command = new(totalSpentQuery, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                model.TotalSpent = Convert.ToDecimal(command.ExecuteScalar());
            }

            string totalRechargedQuery = @"
                SELECT COALESCE(SUM(CASE WHEN amount > 0 THEN amount ELSE 0 END), 0)
                FROM wallet_transactions
                WHERE student_id = @StudentId
                AND LOWER(COALESCE(transaction_type, '')) <> 'meal refund'";

            using (MySqlCommand command = new(totalRechargedQuery, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                model.TotalRecharged = Convert.ToDecimal(command.ExecuteScalar());
            }

            string bookingQuery = @"
                SELECT mr.meal_type, mr.price, mb.booking_date, mb.booked_at,
                       mb.cancelled_at, mb.status
                FROM meal_bookings mb
                INNER JOIN meal_rates mr ON mr.meal_rate_id = mb.meal_rate_id
                WHERE mb.student_id = @StudentId
                ORDER BY mb.booking_date DESC, mb.booked_at DESC";

            using (MySqlCommand command = new(bookingQuery, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                using MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    model.Bookings.Add(new RecentBookingViewModel
                    {
                        MealType = reader["meal_type"].ToString() ?? "",
                        Price = Convert.ToDecimal(reader["price"]),
                        BookingDate = Convert.ToDateTime(reader["booking_date"]),
                        BookedAt = reader["booked_at"] == DBNull.Value ? null : Convert.ToDateTime(reader["booked_at"]),
                        CancelledAt = reader["cancelled_at"] == DBNull.Value ? null : Convert.ToDateTime(reader["cancelled_at"]),
                        Status = reader["status"].ToString() ?? ""
                    });
                }
            }

            string transactionQuery = @"
                SELECT amount, transaction_type, description, transaction_date
                FROM wallet_transactions
                WHERE student_id = @StudentId
                ORDER BY transaction_date DESC";

            using (MySqlCommand command = new(transactionQuery, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                using MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    model.Transactions.Add(new WalletTransactionViewModel
                    {
                        Amount = Convert.ToDecimal(reader["amount"]),
                        TransactionType = reader["transaction_type"] == DBNull.Value ? "" : reader["transaction_type"].ToString() ?? "",
                        Description = reader["description"] == DBNull.Value ? "" : reader["description"].ToString() ?? "",
                        Date = Convert.ToDateTime(reader["transaction_date"]),
                        IsCredit = Convert.ToDecimal(reader["amount"]) > 0
                    });
                }
            }

            return model;
        }
    }
}