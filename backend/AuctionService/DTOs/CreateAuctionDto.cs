using System.ComponentModel.DataAnnotations;

namespace AuctionService.DTOs;

public class CreateAuctionDto
{
    [Required]
    public string Make { get; set; } = "";
    [Required]
    public required string Model { get; set; } = "";
    public int Year { get; set; }
    [Required]
    public required string Color { get; set; } = "";
    public int Mileage { get; set; }
    [Required]
    public required string ImageUrl { get; set; }
    [Required]
    public required string Description { get; set; }
    public int? ReservePrice { get; set; }
    public DateTime AuctionEnd { get; set; }
}
