namespace AuctionService.DTOs;

public class AuctionDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int ReservePrice { get; set; } = 0;
    public required string Seller { get; set; }
    public string? Winner { get; set; }
    public int? SoldAmount { get; set; }
    public int? CurrentHighBid { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime AuctionEnd { get; set; }
    public required string Status { get; set; }
    public required string Make { get; set; }
    public required string Model { get; set; }
    public required string Color { get; set; }
    public required string Description { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }
    public required string ImageUrl { get; set; }
}
