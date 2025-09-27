using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyMonitor.Data.Models
{
    public class StudyDay
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public bool Studied { get; set; } = false;
        public int Streak { get; set; } = 0;
    }
}
