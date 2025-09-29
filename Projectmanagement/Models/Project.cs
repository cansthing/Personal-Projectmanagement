using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Projectmanagement.Models
{
    public class Project
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();

        public ICommand OpenProjectCommand => new Commands.RelayCommand(o =>
        {
            System.Windows.MessageBox.Show($"Opening project: {Name}", "Info", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            ObjectRepository.SetMainView.Send(new Views.ProjectDetailsView(this));
        });
    }
}
