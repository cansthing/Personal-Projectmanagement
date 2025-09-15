using Projectmanagement.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Projectmanagement.Exchange
{
    public class SetMainView : IObjectSender<UserControl>
    {
        public void Clear()
        {
            ObjectRepository.UcDispatcher.Send(new MainView() as UserControl);
        }

        public void Send(UserControl rObject)
        {
            ObjectRepository.UcDispatcher.Send(rObject);
        }

    }
}
