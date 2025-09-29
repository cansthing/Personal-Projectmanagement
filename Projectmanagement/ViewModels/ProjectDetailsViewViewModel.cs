using Projectmanagement.Commands;
using Projectmanagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace Projectmanagement.ViewModels
{
    class ProjectDetailsViewViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private Project? project;
        public Project? Project
        {
            get { return project; }
            set { project = value;
                OnPropertyChanged();
            }
        }
        public ICommand NavigateBack => new RelayCommand(o =>
        {
            UserControl uc = new Views.ProjectsView(Project?.Category!);
            ObjectRepository.SetMainView.Send(uc);
        });

        public ProjectDetailsViewViewModel(Project? project)
        {
            Project = project;
        }
    }
}