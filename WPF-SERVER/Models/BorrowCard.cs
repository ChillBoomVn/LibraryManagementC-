using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WPF_SERVER.Models;

public class BorrowCard
{
    [Key]
    public int BorrowID { get; set; }

    public int CardID { get; set; }

    public int BookID { get; set; }

    public int? CopyID { get; set; }

    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    [MaxLength(50)]
    public string Status { get; set; }

    // Navigation Properties
    [ForeignKey("CardID")]
    public Card Card { get; set; }

    [ForeignKey("BookID")]
    public Book Book { get; set; }

    [ForeignKey("CopyID")]
    public BookCopy BookCopy { get; set; }
}
