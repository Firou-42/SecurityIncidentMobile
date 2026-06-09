using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityIncidentMobile.Models
{
    public class Comment
    {
        public string Text { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Timestamp { get; set; } = DateTime.Now.ToString();
    }
}
