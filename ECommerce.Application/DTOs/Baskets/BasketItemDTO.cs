using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.DTOs.Baskets
{
    public class BasketItemDTO
    {
        [Required(ErrorMessage = "product Id is required")]
        //[Range(1, int.MaxValue, ErrorMessage = "product Id must be greater than 0")]
        public int Id { get; set; }


        [Required(ErrorMessage = "product Name is required")]
        public string ProductName { get; set; } = default!;


        public string PictureUrl { get; set; } = default!;


        [Range(1, double.MaxValue)]
        public decimal Price { get; set; }


        [Range(1, 50)]
        public int Quantity { get; set; }

    }
}
