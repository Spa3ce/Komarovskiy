using System;
using System.Collections.Generic;
using System.Text;

using Komarovskiy.Domain.Entities;

namespace Komarovskiy.Domain.Models
{
    public class CartItem
    {
        public Dish Item { get; set; } = default!;
        public int Qty { get; set; }
    }
}
