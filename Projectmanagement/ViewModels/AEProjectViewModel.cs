using Projectmanagement.Commands;
using Projectmanagement.Data;
using Projectmanagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Projectmanagement.ViewModels
{
    public class AEProjectViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private Project project = new();
        public Project Project
        {
            get { return project; }
            set
            {
                project = value;
                OnPropertyChanged();
            }
        }
        public AEProjectViewModel(Project project)
        {
            Project = project;
        }
        public AEProjectViewModel(Category? category)
        {
            Project.Category = category;
        }


        public ICommand SaveProject => new RelayCommand(o =>
        {
            using (var db = new AppDbContext())
            {
                if (Project.Id == 0)
                {
                    db.Projects.Add(Project);
                    db.SaveChanges();
                }
                else
                {
                    var categoryInDb = db.Categories.Find(Project.Id);
                    if (categoryInDb != null)
                    {
                        categoryInDb.Name = Project.Name;
                        categoryInDb.Description = Project.Description;
                    }
                    db.SaveChanges();

                }
            }
        });
        public ICommand Escape => new RelayCommand(o =>
        {
            Project = new Project();
        });
    }
}
