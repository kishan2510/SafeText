using SafeText.DTO.DTO;
using SafeText.DTO.ReturnType;
using SafeText.Repository.RepositoryServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeText.Repository.IRepositoryServices
{
    public interface INotesaddRepository
    {
        Task<ReturnMessage> NotesaddAsync(AddNotesDTO addNotesDTO);
        Task<ReturnMessage> NotesDeleteAsync(int NotesId);
        Task<ReturnMessage> NotesShowAsync(string username);
        Task<ReturnMessage> NotesUpdateAsync(UpdateNotesDTO updateNotesDTO);

    }
}
