using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeText.DTO.DTO
{
    public class AddNotesDTO
    {
        public string UserName { get; set; }

        public string NotesName { get; set; }

        public string Notes { get; set; }
        public DateTime Date { get; set; }
    }
}
