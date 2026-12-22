using System;
using System.Collections.Generic;
using System.Text;

namespace Komarovskiy.UI.TempModels
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NormalizedName { get; set; } = string.Empty;
    }
}