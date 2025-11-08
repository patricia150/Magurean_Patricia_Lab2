using System.Collections.Generic;
using Magurean_Patricia_Lab2.Models;

namespace Magurean_Patricia_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
