using Projectmanagement.Commands;
using Projectmanagement.ViewModels;
using Projectmanagement.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Projectmanagement.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [NotMapped]
        public ImageSource FileIcon => Helper.FileIcon.GetImageSourceByExtension(fileExtension ?? ".txt")!;
        
        private string? fileExtension = ".txt";
        public string? FileExtension
        {
            get { return fileExtension; }
            set { fileExtension = value; }
        }

        public ICollection<Project> Projects { get; set; } = new List<Project>();

        public ICommand OpenCategoryCommand => new RelayCommand(o =>
        {
            UserControl uc = new ProjectsView(this);
            ObjectRepository.SetMainView.Send(uc);
        });
        public ICommand DeleteCommand => new RelayCommand(o =>
        {
            MessageBox.Show("This function is not yet implmented. Install a newer version of this app or ask your administrator.","Error", MessageBoxButton.OK, MessageBoxImage.Information);
        });
    }
}
