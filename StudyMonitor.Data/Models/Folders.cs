using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyMonitor.Data.Models
{
    public class Folders
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }
        public string? Path { get; set; }
        public List<FileItem> Files { get; set; } = new List<FileItem>();
        public List<Videos> Videos { get; set; } = new List<Videos>();
    }
}
