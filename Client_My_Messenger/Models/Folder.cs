using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client_My_Messenger.Models
{
    public class Folder
    {
        public string Name { get; set; } = string.Empty;
        public List<int> ChatIds { get; set; } = new List<int>();
    }
}
