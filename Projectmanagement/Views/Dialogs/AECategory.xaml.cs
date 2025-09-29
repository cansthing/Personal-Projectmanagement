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
    /// Interaction logic for AECategory.xaml
    /// </summary>
    public partial class AECategory : ContentDialog
    {
        public AECategory(Category? category = null)
        {
            if(category != null)
                DataContext = new AECategoryViewModel() { Category = category };
            else
                DataContext = new AECategoryViewModel();

            base.Title = (DataContext as AECategoryViewModel)!.Category.Id == 0 ? "Kategorie erstellen" : "Kategorie bearbeiten";

            InitializeComponent();
        }
    }
}
