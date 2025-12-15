using Promentum.AI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AluLock.FreightCode
{
    internal class RequisitionMatch : ProbabilityBased
    {
        public string Requisition { get; set; }
        public string Reason { get; set; }
    }
}
