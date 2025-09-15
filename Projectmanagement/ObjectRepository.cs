using Projectmanagement.Exchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectmanagement
{
    public static class ObjectRepository
    {
        public static ElementDispatcher UcDispatcher { get; } = new ElementDispatcher();
        public static SetMainView SetMainView { get; } = new SetMainView();
    }
}
