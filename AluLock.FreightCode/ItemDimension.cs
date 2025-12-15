using Promentum.AI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AluLock.FreightCode
{
    internal class ItemDimension
    {
        public string Item { get; set; }
        public double Quantity { get; set; }
        public string Dimensions { get; set; }
        public double Weight { get; set; }
    }
}
