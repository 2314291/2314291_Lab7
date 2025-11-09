using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Framework.Models
{
    public class FoodModels
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Unit { get; set; }
        public string CategoryName { get; set; }
        public double Price { get; set; }
        public string Notes { get; set; }
    }
}
