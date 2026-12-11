using StudentManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs.Orders;

public class CreateOrderDto
{
    [Required]
    [MaxLength(500)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required]
    public PaymentMethod PaymentMethod { get; set; }
}