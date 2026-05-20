using System.ComponentModel.DataAnnotations.Schema;

namespace YumBlazor.Data;

public class ShoppingCart
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int ProductId { get; set; }
    public int Count { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; }
}