using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectmanagement.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;

        public ICollection<Project> Projects { get; set; }
    }
}
