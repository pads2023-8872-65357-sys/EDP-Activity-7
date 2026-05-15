using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using bookrent.Models;

namespace bookrent
{
    public static class DataStore
    {
        public static List<Book> Books { get; private set; } = new();
        public static List<RentalRecord> Rentals { get; private set; } = new();
        public static List<MemberRecord> Members { get; private set; } = new();

        static DataStore()
        {
            try { Reload(); } catch { }
        }

        public static void Reload()
        {
            EnsureBookColumns();
            Books = GetBooks();
            Members = GetMembers();
            Rentals = GetRentals();
        }

        private static void EnsureBookColumns()
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            string[] sqls =
            {
                "ALTER TABLE books ADD COLUMN IF NOT EXISTS isbn VARCHAR(50) NULL",
                "ALTER TABLE books ADD COLUMN IF NOT EXISTS rack_no VARCHAR(50) NULL",
                "ALTER TABLE books ADD COLUMN IF NOT EXISTS rental_price DECIMAL(10,2) NOT NULL DEFAULT 50.00",
                "ALTER TABLE books ADD COLUMN IF NOT EXISTS total_copies INT NOT NULL DEFAULT 1",
                "ALTER TABLE books ADD COLUMN IF NOT EXISTS damaged_lost INT NOT NULL DEFAULT 0",
                "ALTER TABLE books ADD COLUMN IF NOT EXISTS date_added DATE NULL"
            };
            foreach (var sql in sqls)
            {
                try { using var cmd = new MySqlCommand(sql, conn); cmd.ExecuteNonQuery(); } catch { }
            }
        }

        private static List<Book> GetBooks()
        {
            var list = new List<Book>();
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql = @"
                SELECT b.book_id, b.title, COALESCE(a.author_name,'') AS author_name, COALESCE(b.genre,'') AS genre,
                       COALESCE(b.available_copies,0) AS available_copies,
                       COALESCE(b.isbn, CONCAT('ISBN-', LPAD(b.book_id,4,'0'))) AS isbn,
                       COALESCE(b.rack_no, CONCAT('R-', LPAD(b.book_id,3,'0'))) AS rack_no,
                       COALESCE(b.rental_price,50.00) AS rental_price,
                       COALESCE(b.total_copies, COALESCE(b.available_copies,0) +
                           (SELECT COUNT(*) FROM rentals r WHERE r.book_id=b.book_id AND r.status='Rented')) AS total_copies,
                       COALESCE(b.damaged_lost,0) AS damaged_lost,
                       COALESCE(b.date_added, CURDATE()) AS date_added,
                       (SELECT COUNT(*) FROM rentals r WHERE r.book_id=b.book_id AND r.status='Rented') AS borrowed
                FROM books b
                LEFT JOIN authors a ON a.author_id=b.author_id
                ORDER BY b.book_id";
            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int avail = Convert.ToInt32(r["available_copies"]);
                int borrowed = Convert.ToInt32(r["borrowed"]);
                int total = Convert.ToInt32(r["total_copies"]);
                int damaged = Convert.ToInt32(r["damaged_lost"]);
                if (total <= 0) total = avail + borrowed + damaged;
                list.Add(new Book
                {
                    Id = r.GetInt32("book_id"),
                    ISBN = r["isbn"].ToString() ?? "",
                    Title = r["title"].ToString() ?? "",
                    Author = r["author_name"].ToString() ?? "",
                    Genre = r["genre"].ToString() ?? "",
                    RackNo = r["rack_no"].ToString() ?? "",
                    RentalPrice = Convert.ToDecimal(r["rental_price"]),
                    TotalCopies = total,
                    Borrowed = borrowed,
                    AvailableCopies = avail,
                    DamagedLost = damaged,
                    Quantity = total,
                    Available = avail > 0,
                    DateAdded = Convert.ToDateTime(r["date_added"])
                });
            }
            return list;
        }

        private static List<MemberRecord> GetMembers()
        {
            var list = new List<MemberRecord>();
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd = new MySqlCommand("SELECT * FROM members ORDER BY member_id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MemberRecord
                {
                    MemberId = r.GetInt32("member_id"),
                    FirstName = r.IsDBNull(r.GetOrdinal("first_name")) ? "" : r.GetString("first_name"),
                    LastName = r.IsDBNull(r.GetOrdinal("last_name")) ? "" : r.GetString("last_name"),
                    Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
                    Phone = r.IsDBNull(r.GetOrdinal("phone")) ? "" : r.GetString("phone"),
                    RegistrationDate = r.IsDBNull(r.GetOrdinal("registration_date")) ? DateTime.Today : r.GetDateTime("registration_date")
                });
            }
            return list;
        }

        private static List<RentalRecord> GetRentals()
        {
            var list = new List<RentalRecord>();
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql = @"
                SELECT r.rental_id, r.member_id, r.book_id, r.rental_date, r.due_date, r.return_date, r.status,
                       CONCAT(COALESCE(m.first_name,''),' ',COALESCE(m.last_name,'')) AS borrower_name,
                       COALESCE(m.phone,'') AS phone, COALESCE(m.email,'') AS email,
                       COALESCE(b.title,'') AS book_title, COALESCE(b.isbn, CONCAT('ISBN-', LPAD(b.book_id,4,'0'))) AS isbn,
                       COALESCE(p.amount,0) AS amount, COALESCE(p.payment_type,'Cash') AS payment_type
                FROM rentals r
                LEFT JOIN members m ON m.member_id = r.member_id
                LEFT JOIN books b ON b.book_id = r.book_id
                LEFT JOIN payments p ON p.rental_id = r.rental_id
                ORDER BY r.rental_id ASC";
            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                DateTime due = r.IsDBNull(r.GetOrdinal("due_date")) ? DateTime.Today : r.GetDateTime("due_date");
                DateTime? ret = r.IsDBNull(r.GetOrdinal("return_date")) ? null : r.GetDateTime("return_date");
                string status = r.IsDBNull(r.GetOrdinal("status")) ? "Rented" : r.GetString("status");
                decimal amount = Convert.ToDecimal(r["amount"]);
                decimal fine = CalculateFine(due, ret, status);
                list.Add(new RentalRecord
                {
                    Id = r.GetInt32("rental_id"),
                    BorrowerId = r.GetInt32("member_id"),
                    BookId = r.GetInt32("book_id"),
                    BorrowerName = (r["borrower_name"].ToString() ?? "").Trim(),
                    ContactNumber = r["phone"].ToString() ?? "",
                    Email = r["email"].ToString() ?? "",
                    BookTitle = r["book_title"].ToString() ?? "",
                    ISBN = r["isbn"].ToString() ?? "",
                    RentDate = r.IsDBNull(r.GetOrdinal("rental_date")) ? DateTime.Today : r.GetDateTime("rental_date"),
                    DueDate = due,
                    ReturnedDate = ret,
                    Status = status,
                    RentalAmount = amount,
                    Fine = fine,
                    TotalAmount = amount + fine,
                    PaymentType = r["payment_type"].ToString() ?? "Cash"
                });
            }
            return list;
        }

        public static decimal CalculateFine(DateTime dueDate, DateTime? returnedDate, string status)
        {
            // Fine is only charged after the book is actually returned.
            // This prevents old unpaid/unreturned sample rows from showing huge fines like ₱4,580.
            if (!returnedDate.HasValue) return 0m;

            int daysLate = (returnedDate.Value.Date - dueDate.Date).Days;
            if (daysLate <= 0) return 0m;

            const decimal finePerDay = 10m;
            const decimal maxFine = 500m;
            return Math.Min(daysLate * finePerDay, maxFine);
        }

        public static int GetOrCreateAuthor(string authorName)
        {
            authorName = string.IsNullOrWhiteSpace(authorName) ? "Unknown Author" : authorName.Trim();
            using var conn = DatabaseConnection.Instance.GetConnection();
            using (var find = new MySqlCommand("SELECT author_id FROM authors WHERE author_name=@name LIMIT 1", conn))
            {
                find.Parameters.AddWithValue("@name", authorName);
                var id = find.ExecuteScalar();
                if (id != null) return Convert.ToInt32(id);
            }
            using var add = new MySqlCommand("INSERT INTO authors(author_name) VALUES(@name)", conn);
            add.Parameters.AddWithValue("@name", authorName);
            add.ExecuteNonQuery();
            return (int)add.LastInsertedId;
        }

        public static int AddMember(string fullName, string phone, string email = "")
        {
            fullName = fullName.Trim();
            string first = fullName;
            string last = "";
            int space = fullName.LastIndexOf(' ');
            if (space > 0) { first = fullName[..space]; last = fullName[(space + 1)..]; }
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd = new MySqlCommand("INSERT INTO members(first_name,last_name,email,phone,registration_date) VALUES(@f,@l,@e,@p,@d)", conn);
            cmd.Parameters.AddWithValue("@f", first);
            cmd.Parameters.AddWithValue("@l", last);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", phone);
            cmd.Parameters.AddWithValue("@d", DateTime.Today);
            cmd.ExecuteNonQuery();
            Reload();
            return (int)cmd.LastInsertedId;
        }

        public static void AddBook(Book b)
        {
            EnsureBookColumns();
            int authorId = GetOrCreateAuthor(b.Author);
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql = @"INSERT INTO books(title, author_id, genre, available_copies, isbn, rack_no, rental_price, total_copies, damaged_lost, date_added)
                                 VALUES(@t,@a,@g,@available,@isbn,@rack,@price,@total,@damaged,@date)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@t", b.Title);
            cmd.Parameters.AddWithValue("@a", authorId);
            cmd.Parameters.AddWithValue("@g", b.Genre);
            cmd.Parameters.AddWithValue("@available", Math.Max(0, b.AvailableCopies));
            cmd.Parameters.AddWithValue("@isbn", b.ISBN);
            cmd.Parameters.AddWithValue("@rack", b.RackNo);
            cmd.Parameters.AddWithValue("@price", b.RentalPrice);
            cmd.Parameters.AddWithValue("@total", Math.Max(0, b.TotalCopies));
            cmd.Parameters.AddWithValue("@damaged", Math.Max(0, b.DamagedLost));
            cmd.Parameters.AddWithValue("@date", b.DateAdded.Date);
            cmd.ExecuteNonQuery();
            Reload();
        }

        public static void UpdateBook(Book b)
        {
            EnsureBookColumns();
            int authorId = GetOrCreateAuthor(b.Author);
            using var conn = DatabaseConnection.Instance.GetConnection();
            const string sql = @"UPDATE books SET title=@t, author_id=@a, genre=@g, available_copies=@available,
                                 isbn=@isbn, rack_no=@rack, rental_price=@price, total_copies=@total, damaged_lost=@damaged
                                 WHERE book_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", b.Id);
            cmd.Parameters.AddWithValue("@t", b.Title);
            cmd.Parameters.AddWithValue("@a", authorId);
            cmd.Parameters.AddWithValue("@g", b.Genre);
            cmd.Parameters.AddWithValue("@available", Math.Max(0, b.AvailableCopies));
            cmd.Parameters.AddWithValue("@isbn", b.ISBN);
            cmd.Parameters.AddWithValue("@rack", b.RackNo);
            cmd.Parameters.AddWithValue("@price", b.RentalPrice);
            cmd.Parameters.AddWithValue("@total", Math.Max(0, b.TotalCopies));
            cmd.Parameters.AddWithValue("@damaged", Math.Max(0, b.DamagedLost));
            cmd.ExecuteNonQuery();
            Reload();
        }

        public static void DeleteBook(int id)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var cmd = new MySqlCommand("DELETE FROM books WHERE book_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            Reload();
        }

        public static void AddRental(int memberId, int bookId, DateTime rentDate, DateTime dueDate, decimal amount, string paymentType)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                using var check = new MySqlCommand("SELECT available_copies FROM books WHERE book_id=@bid FOR UPDATE", conn, tx);
                check.Parameters.AddWithValue("@bid", bookId);
                int available = Convert.ToInt32(check.ExecuteScalar() ?? 0);
                if (available <= 0) throw new Exception("This book has no available copies.");

                using var rent = new MySqlCommand(@"INSERT INTO rentals(member_id, book_id, rental_date, due_date, return_date, status)
                    VALUES(@mid,@bid,@rd,@dd,NULL,'Rented')", conn, tx);
                rent.Parameters.AddWithValue("@mid", memberId);
                rent.Parameters.AddWithValue("@bid", bookId);
                rent.Parameters.AddWithValue("@rd", rentDate.Date);
                rent.Parameters.AddWithValue("@dd", dueDate.Date);
                rent.ExecuteNonQuery();
                int rentalId = (int)rent.LastInsertedId;

                using var pay = new MySqlCommand("INSERT INTO payments(rental_id, amount, payment_date, payment_type) VALUES(@rid,@amt,@pd,@pt)", conn, tx);
                pay.Parameters.AddWithValue("@rid", rentalId);
                pay.Parameters.AddWithValue("@amt", amount);
                pay.Parameters.AddWithValue("@pd", DateTime.Today);
                pay.Parameters.AddWithValue("@pt", paymentType);
                pay.ExecuteNonQuery();

                using var upd = new MySqlCommand("UPDATE books SET available_copies = GREATEST(available_copies - 1, 0) WHERE book_id=@bid", conn, tx);
                upd.Parameters.AddWithValue("@bid", bookId);
                upd.ExecuteNonQuery();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
            Reload();
        }

        public static void UpdateRental(RentalRecord r)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                string oldStatus;
                int oldBookId;
                using (var old = new MySqlCommand("SELECT book_id,status FROM rentals WHERE rental_id=@id FOR UPDATE", conn, tx))
                {
                    old.Parameters.AddWithValue("@id", r.Id);
                    using var rd = old.ExecuteReader();
                    if (!rd.Read()) throw new Exception("Rental record not found.");
                    oldBookId = rd.GetInt32("book_id");
                    oldStatus = rd.GetString("status");
                }

                if (oldStatus != "Returned" && r.Status == "Returned")
                {
                    using var inc = new MySqlCommand("UPDATE books SET available_copies = available_copies + 1 WHERE book_id=@bid", conn, tx);
                    inc.Parameters.AddWithValue("@bid", oldBookId);
                    inc.ExecuteNonQuery();
                }
                else if (oldStatus == "Returned" && r.Status != "Returned")
                {
                    using var dec = new MySqlCommand("UPDATE books SET available_copies = GREATEST(available_copies - 1,0) WHERE book_id=@bid", conn, tx);
                    dec.Parameters.AddWithValue("@bid", oldBookId);
                    dec.ExecuteNonQuery();
                }

                using var upd = new MySqlCommand(@"UPDATE rentals SET rental_date=@rd, due_date=@dd, return_date=@ret, status=@st WHERE rental_id=@id", conn, tx);
                upd.Parameters.AddWithValue("@id", r.Id);
                upd.Parameters.AddWithValue("@rd", r.RentDate.Date);
                upd.Parameters.AddWithValue("@dd", r.DueDate.Date);
                upd.Parameters.AddWithValue("@ret", r.ReturnedDate.HasValue ? r.ReturnedDate.Value.Date : (object)DBNull.Value);
                upd.Parameters.AddWithValue("@st", r.Status);
                upd.ExecuteNonQuery();

                using (var pay = new MySqlCommand("UPDATE payments SET amount=@amt, payment_date=@pd, payment_type=@pt WHERE rental_id=@rid", conn, tx))
                {
                    pay.Parameters.AddWithValue("@rid", r.Id);
                    pay.Parameters.AddWithValue("@amt", r.RentalAmount);
                    pay.Parameters.AddWithValue("@pd", DateTime.Today);
                    pay.Parameters.AddWithValue("@pt", r.PaymentType);
                    int changed = pay.ExecuteNonQuery();
                    if (changed == 0)
                    {
                        using var addPay = new MySqlCommand("INSERT INTO payments(rental_id, amount, payment_date, payment_type) VALUES(@rid,@amt,@pd,@pt)", conn, tx);
                        addPay.Parameters.AddWithValue("@rid", r.Id);
                        addPay.Parameters.AddWithValue("@amt", r.RentalAmount);
                        addPay.Parameters.AddWithValue("@pd", DateTime.Today);
                        addPay.Parameters.AddWithValue("@pt", r.PaymentType);
                        addPay.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
            Reload();
        }

        public static void DeleteRental(int rentalId)
        {
            using var conn = DatabaseConnection.Instance.GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                string status = ""; int bookId = 0;
                using (var get = new MySqlCommand("SELECT book_id,status FROM rentals WHERE rental_id=@id FOR UPDATE", conn, tx))
                {
                    get.Parameters.AddWithValue("@id", rentalId);
                    using var r = get.ExecuteReader();
                    if (r.Read()) { bookId = r.GetInt32("book_id"); status = r.GetString("status"); }
                }
                using (var delP = new MySqlCommand("DELETE FROM payments WHERE rental_id=@id", conn, tx))
                { delP.Parameters.AddWithValue("@id", rentalId); delP.ExecuteNonQuery(); }
                using (var delR = new MySqlCommand("DELETE FROM rentals WHERE rental_id=@id", conn, tx))
                { delR.Parameters.AddWithValue("@id", rentalId); delR.ExecuteNonQuery(); }
                if (bookId > 0 && status != "Returned")
                {
                    using var inc = new MySqlCommand("UPDATE books SET available_copies=available_copies+1 WHERE book_id=@bid", conn, tx);
                    inc.Parameters.AddWithValue("@bid", bookId); inc.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
            Reload();
        }
    }
}
