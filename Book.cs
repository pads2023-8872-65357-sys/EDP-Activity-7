using System;

namespace bookrent.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public string ISBN { get; set; } = "";
        public decimal RentalPrice { get; set; } = 50m;
        public int Quantity { get; set; }
        public bool Available { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.Today;
        public string RackNo { get; set; } = "";
        public int TotalCopies { get; set; }
        public int Borrowed { get; set; }
        public int AvailableCopies { get; set; }
        public int DamagedLost { get; set; }
    }

    public class Borrower
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public DateTime DateRegistered { get; set; } = DateTime.Today;
        public decimal TotalFines { get; set; }
        public int TotalRentals { get; set; }
    }

    public class RentalRecord
    {
        public int Id { get; set; }
        public int RentalId { get => Id; set => Id = value; }
        public int BorrowerId { get; set; }
        public int MemberId { get => BorrowerId; set => BorrowerId = value; }
        public string BorrowerName { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public int BookId { get; set; }
        public string BookTitle { get; set; } = "";
        public string ISBN { get; set; } = "";
        public DateTime RentDate { get; set; } = DateTime.Today;
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
        public DateTime? ReturnedDate { get; set; }
        public string Status { get; set; } = "Rented";
        public decimal RentalAmount { get; set; }
        public decimal Fine { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentType { get; set; } = "Cash";
        public decimal Amount { get => RentalAmount; set => RentalAmount = value; }
    }

    public class MemberRecord
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime RegistrationDate { get; set; } = DateTime.Today;
        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    public class BookRecord
    {
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public int PublicationYear { get; set; }
        public int AvailableCopies { get; set; }
        public bool Available => AvailableCopies > 0;
    }
}
