using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class Order
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string Status { get; set; } = "New"; 
    public decimal TotalAmount { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; }
}