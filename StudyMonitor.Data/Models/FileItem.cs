using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyMonitor.Data.Models
{
    public class FileItem
    {
        public Guid Id { get; set; }
        [ForeignKey("FolderId")]
        public Folder Folder { get;set; }
        public Guid FolderId { get;set; }
        public string? Name { get; set; } = string.Empty;
        public string? Type { get; set; } = string.Empty;
        public string? Size { get; set; } = string.Empty;
        public bool? IsCompleted { get; set; } = false;
        public string? StudyTime { get; set; } = "00:00:00";

    }
}
