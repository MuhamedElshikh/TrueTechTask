using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
    {
    public class CartItems
        {
        public CartItems() { }
        public CartItems(Guid productid, Guid branchId, string pictureUrl, decimal price, int quantity)
            {
            PictureUrl = pictureUrl;
            Price = price;
            Quantity = quantity;
            ProductId = productid;
            BranchId = branchId;
            }

        public Guid ProductId { get; set; }
        public Guid BranchId { get; set; }
        public string Name { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        }
    }
