using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Bắt buộc đăng nhập
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    // DTO nhận dữ liệu từ FE
    public class OrderCreateDto
    {
        public List<OrderDetailDto> Details { get; set; }
    }
    public class OrderDetailDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    [HttpPost]
    [Authorize(Roles = "User")] // Chỉ khách hàng (User) mới được đặt
    public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto orderDto)
    {
        // Lấy ID user đang đăng nhập từ Token
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            var order = new Order
            {
                UserId = userId,
                CreatedDate = DateTime.Now,
                Status = "New",
                OrderDetails = new List<OrderDetail>()
            };

            decimal totalAmount = 0;

            foreach (var item in orderDto.Details)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                // Validate Backend: Check tồn tại và số lượng
                if (product == null) throw new Exception($"Sản phẩm ID {item.ProductId} không tồn tại");
                if (product.Stock < item.Quantity) throw new Exception($"Sản phẩm {product.Name} không đủ hàng");

                // Trừ kho
                product.Stock -= item.Quantity;

                var detail = new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price // Lấy giá từ DB, không tin tưởng FE
                };
                
                totalAmount += detail.UnitPrice * detail.Quantity;
                order.OrderDetails.Add(detail);
            }

            order.TotalAmount = totalAmount;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            
            await transaction.CommitAsync();
            return Ok(new { Message = "Đặt hàng thành công", OrderId = order.Id });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return BadRequest(ex.Message);
        }
    }
}