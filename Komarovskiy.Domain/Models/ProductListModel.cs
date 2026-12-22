using System;
using System.Collections.Generic;
using System.Text;

namespace Komarovskiy.Domain.Models
{
    public class ProductListModel<T>
    {
        public List<T> Items { get; set; } = new();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
    }
}

