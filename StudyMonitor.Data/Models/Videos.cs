using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyMonitor.Data.Models
{
    public class Videos
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public bool IsCompleted { get; set; } = false;
        public string Time { get; set; } = "00:00:00";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
