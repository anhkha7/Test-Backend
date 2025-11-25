using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
public class OrderDetail
{
    [Key]
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    [JsonIgnore] // Tránh vòng lặp khi serialize JSON
    [ForeignKey("OrderId")]
    public Order Order { get; set; }
    
    [ForeignKey("ProductId")]
    public Product Product { get; set; }
}