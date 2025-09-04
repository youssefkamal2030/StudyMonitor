using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyMonitor.Data.Models
{
    public class Folders
    {
        public string Id { get; set; }

        public string? Name { get; set; }
        public string? Path { get; set; }
        public List<Files> Files { get; set; } = new List<Files>();
        public List<Videos> Videos { get; set; } = new List<Videos>();
    }
}
