using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConvenienceStore.Domain.Entities;

[Table("PRODUCT_REVIEWS")]
public class ProductReview
{
    [Key]
    [Column("REVIEW_ID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ReviewId { get; set; }

    [Column("PRODUCT_ID")]
    public int ProductId { get; set; }

    [Column("USER_ID")]
    public int UserId { get; set; }

    [Column("USER_NAME")]
    [MaxLength(100)]
    public string UserName { get; set; } = "";

    [Column("RATING")]
    public int Rating { get; set; } // 1-5

    [Column("COMMENT")]
    [MaxLength(500)]
    public string Comment { get; set; } = "";

    [Column("CREATED_AT")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
