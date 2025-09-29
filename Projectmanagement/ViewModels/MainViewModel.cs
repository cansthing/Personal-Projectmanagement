using Projectmanagement.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Collections.ObjectModel;
using Projectmanagement.Models;
using Projectmanagement.Data;
using System.Windows.Input;
using Projectmanagement.Commands;
using System.Security.RightsManagement;
using Projectmanagement.Views.Dialogs;
using Projectmanagement.Exchange;

namespace Projectmanagement.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged, IObjectReceiver<UserControl>
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private UserControl? userControl;
        public UserControl? UserControl
        {
            get { return userControl; }
            set { userControl = value;
                OnPropertyChanged();
            }
        }
        public void Receive(UserControl userControl)
        {
            UserControl = userControl;
        }
        public MainViewModel()
        {
            UserControl = new MainView();
            ObjectRepository.UcDispatcher.RegisterReceiver<UserControl>(this);
        }
    }
}