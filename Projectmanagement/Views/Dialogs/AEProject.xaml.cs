using ModernWpf;
using ModernWpf.Controls;
using Projectmanagement.Models;
using Projectmanagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Projectmanagement.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for AEProject.xaml
    /// </summary>
    public partial class AEProject : ContentDialog
    {
        public AEProject(Project project)
        {
            DataContext = new AEProjectViewModel(project);
            SetDialogTitle();
            InitializeComponent();
        }
        public AEProject(Category category)
        {
            DataContext = new AEProjectViewModel(category);
            SetDialogTitle();
            InitializeComponent();
        }

        void SetDialogTitle()
        {
            base.Title = (DataContext as AEProjectViewModel)!.Project.Id == 0 ? "Projekt erstellen" : "Projekt bearbeiten";
        }

        private void AutoSuggestBox_DragEnter(object sender, DragEventArgs e)
        {
            AEProjectViewModel dataContext = (AEProjectViewModel)DataContext;
            dataContext.AddTagCommand.Execute(null);
        }
    }
}
