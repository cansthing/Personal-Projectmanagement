using Projectmanagement.Commands;
using Projectmanagement.Data;
using Projectmanagement.Models;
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
    public class AEProjectViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private Project? project = new();
        public Project? Project
        {
            get { return project; }
            set
            {
                project = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Tag>? tags;
        public ObservableCollection<Tag>? Tags
        {
            get 
            { 
                LoadTags();
                return tags; 
            }
            set 
            { 
                tags = value;
                OnPropertyChanged();
            }
        }
        
        private string newTag;
        public string NewTag
        {
            get { return newTag; }
            set { newTag = value;
                OnPropertyChanged();
            }
        }


        public AEProjectViewModel(Project project)
        {
            Project = project;
        }
        public AEProjectViewModel(Category? category)
        {
            Project = new Project
            {
                CategoryId = category!.Id
            };

        }


        public ICommand SaveProject => new RelayCommand(o =>
        {
            Project!.Tags = Tags!;
            using (var db = new AppDbContext())
            {
                if (Project.Id == 0)
                {
                    db.Projects.Add(Project);
                    db.SaveChanges();
                }
                else
                {
                    var projectInDb = db.Projects.Find(Project.Id);
                    if (projectInDb != null)
                    {
                        projectInDb.Name = Project.Name;
                        projectInDb.Description = Project.Description;
                        db.SaveChanges();
                    }
                }

            }
        });
        public ICommand Escape => new RelayCommand(o =>
        {
            Project = new Project();
        });

        public ICommand AddTagCommand => new RelayCommand(o => 
        {
            var found = Tags!.Where(t => t.Text == (o.ToString()??NewTag)).ToList();
            if (found.Any())
            {
                var tag = found.First();
                Tags!.Add(tag);
            }
            else
            {
                Tags!.Add(new Tag() { Text = NewTag });
            }
            SaveProject.Execute(null);
        });
        void LoadTags()
        {
            using (var db = new AppDbContext())
            {
                var tags = db.Tags.ToList();
                Tags = new ObservableCollection<Tag>(tags);
            }
        }
    }
}