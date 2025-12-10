using Promentum.AI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AluLock.FreightCode
{
    internal class FreightCodeMatch : ProbabilityBased
    {
        public string Reason { get; set; }
        public string FreightCode { get; set; }
    }
}
