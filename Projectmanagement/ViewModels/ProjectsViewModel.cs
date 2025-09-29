using Microsoft.EntityFrameworkCore;
using Projectmanagement.Commands;
using Projectmanagement.Data;
using Projectmanagement.Models;
using Projectmanagement.Views.Dialogs;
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
    public class ProjectsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private Category? category;
        public Category? Category
        {
            get { return category; }
            set { category = value;
                OnPropertyChanged();
            }
        }

        public ICommand NavigateBack => new RelayCommand(o =>
        {
            ObjectRepository.SetMainView.Clear();
        });
        public ICommand CreateProjectCommand => new RelayCommand(async o =>
        {
            var dialog = new AEProject(Category!);
            await dialog.ShowAsync();
            LoadProjects();
        });
        public ProjectsViewModel(Category category)
        {
            Category = category;
            LoadProjects();
        }

        private void LoadProjects()
        {
            using (var context = new AppDbContext())
            {
                var catgoriesFromDb = context.Categories
                    .Include(c=> c.Projects)
                    .ThenInclude(p=> p.Tags)
                    .ToList();
                Category = catgoriesFromDb.Where(c=> c.Id == Category!.Id).First();                
            }
        }

    }
}
