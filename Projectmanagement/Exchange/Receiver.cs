using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectmanagement.Exchange
{
    public class Receiver
    {
        public object? ReceiverObject { get; set; }
        public Type? ReceivingType { get; set; }
        public Type? ReturningType { get; set; }
    }
}
