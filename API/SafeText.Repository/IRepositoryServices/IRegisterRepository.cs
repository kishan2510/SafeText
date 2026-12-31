using SafeText.DTO.DTO;
using SafeText.DTO.ReturnType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeText.Repository.IRepositoryServices
{
    public interface IRegisterRepository
    {
        Task<ReturnMessage> RegisterAsync(RegisterDTO registerDTO);
    }
}
