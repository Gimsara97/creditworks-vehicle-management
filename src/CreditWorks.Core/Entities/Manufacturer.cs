using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.Entities
{
    public class Manufacturer
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
