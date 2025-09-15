using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectmanagement.Exchange
{
    public interface IObjectSender<in T>
    {
        void Send(T rObject);
        void Clear();
    }
}
