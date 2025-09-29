using Projectmanagement.Commands;
using Projectmanagement.Data;
using Projectmanagement.Models;
using Projectmanagement.Views.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Projectmanagement.ViewModels
{
    public class MainViewViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string? searchText;
        public string? SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        public ObservableCollection<Category> Categories { get; } = new();
        private List<Category> AllCategories { get; } = new();


        public ICommand LoadCategoriesCommand => new RelayCommand(o => LoadCategories());
        public ICommand AddCategoryDialogCommand => new RelayCommand(async o =>
        {
            var dialog = new AECategory();
            await dialog.ShowAsync();
            LoadCategories();
        });
        public ICommand EditCategoryDialogCommand => new RelayCommand(async o =>
        {
            if (o is Category category)
            {
                var dialog = new AECategory(category);
                await dialog.ShowAsync();
                LoadCategories();
            }
        });
        public ICommand DeleteCategoryCommand => new RelayCommand(async o =>
        {
            using (var context = new AppDbContext())
            {
                if (o is Category category)
                {
                    context.Categories.Remove(category);
                    await context.SaveChangesAsync();
                }
            }
        });


        public MainViewViewModel()
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            using (var context = new AppDbContext())
            {
                var categoriesFromDb = context.Categories.ToList();
                AllCategories.Clear();
                AllCategories.AddRange(categoriesFromDb);
                ApplyFilter();
            }
        }
        private void ApplyFilter()
        {
            Categories.Clear();

            IEnumerable<Category> filtered = AllCategories;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(c =>
                    (!string.IsNullOrEmpty(c.Name) && c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.FileExtension) && c.FileExtension.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                );
            }

            foreach (var item in filtered)
                Categories.Add(item);
        }

    }
}