<<<<<<< HEAD
﻿
=======
﻿using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

>>>>>>> origin/main
namespace MVC_Client.Models
{
    public class BorrowCard
    {
<<<<<<< HEAD
        public int BorrowID { get; set; }   // 🔑 Primary key

        public int CardID { get; set; }
        public int BookID { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "Borrowed";

        public Card Card { get; set; } = null!;
        public Book Book { get; set; } = null!;
=======
        [Key]
        public int BorrowID { get; set; }   

        [ForeignKey("Card")]
        public int CardID { get; set; }

        [ForeignKey("BookCopy")]
        public int CopyID { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        // 🔹 Navigation Properties
        public Card Card { get; set; }
        public BookCopy BookCopy { get; set; }
>>>>>>> origin/main
    }
}
