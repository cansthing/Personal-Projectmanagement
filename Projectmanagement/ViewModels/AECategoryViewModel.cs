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
    public class AECategoryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private Category category = new();
        public Category Category
        {
            get { return category; }
            set { category = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCategory => new RelayCommand(o =>
        {
            using (var db = new AppDbContext())
            {
                if (Category.Id == 0)
                {
                    db.Categories.Add(Category);
                }
                else
                {
                    var categoryInDb = db.Categories.Find(Category.Id);
                    if (categoryInDb != null)
                    {
                        categoryInDb.Name = Category.Name;
                        categoryInDb.Description = Category.Description;
                    }
                }
                db.SaveChanges();
            }
        });
        public ICommand Escape => new RelayCommand(o =>
        {
            Category = new Category();
        });
    }
}
