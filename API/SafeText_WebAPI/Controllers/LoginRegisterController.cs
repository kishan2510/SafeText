using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeText.DTO.DTO;
using SafeText.Repository.IRepositoryServices;
using SafeText.Repository.RepositoryServices;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace SafeText_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginRegisterController : ControllerBase
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IRegisterRepository _registerRepository;
        private readonly INotesaddRepository _notesaddRepository;
        private readonly IConfiguration _configuration;
        public LoginRegisterController(ILoginRepository loginRepository, IRegisterRepository registerRepository, INotesaddRepository notesaddRepository)
        {
            _loginRepository = loginRepository;
            _registerRepository = registerRepository;
            _notesaddRepository = notesaddRepository;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (loginDTO == null || string.IsNullOrEmpty(loginDTO.Username) || string.IsNullOrEmpty(loginDTO.Password))
            {
                return BadRequest(new { ErrorMessage = "Invalid login details.", ErrorCode = "400" });
            }

            var result = await _loginRepository.LoginAsync(loginDTO);

            return Ok(result);

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            if (registerDTO == null || string.IsNullOrEmpty(registerDTO.Name) || string.IsNullOrEmpty(registerDTO.UserName) || string.IsNullOrEmpty(registerDTO.PassWord))
            {
                return BadRequest(new { ErrorMessage = "Invalid registration details.", ErrorCode = "400" });
            }

            try
            {
                var result = await _registerRepository.RegisterAsync(registerDTO);

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log exception if logging is configured
                return StatusCode(500, new { ErrorMessage = ex.Message, ErrorCode = "-1" });
            }
        }

        [HttpPost("AddNotes")]
        public async Task<IActionResult> AddNotes([FromBody] AddNotesDTO addNotesDTO)
        {
            try
            {
                var result = await _notesaddRepository.NotesaddAsync(addNotesDTO);

                return Ok(new { Message = result.Errormsg, errorCode = result.ErrorCode, AddedNoteId = result.Addednotesid });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { ErrorMessage = "An internal error occurred.", ErrorCode = "500", AdditionalInfo = ex.Message });

            }
        }

        [HttpGet("DeleteNotes")]
        public async Task<IActionResult> DeleteNotes(int id)
        {
            try
            {
                var result = await _notesaddRepository.NotesDeleteAsync(id);

                return Ok(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { ErrorMessage = "An internal error occurred.", ErrorCode = "500", AdditionalInfo = ex.Message });

            }
        }

        [HttpGet("ShowNotes")]
        public async Task<IActionResult> ShowNotes(string username)
        {
            try
            {
                if (string.IsNullOrEmpty(username))
                {
                    throw new ArgumentNullException(username);
                }

                var result = await _notesaddRepository.NotesShowAsync(username);

                return Ok(new { Message = result.Errormsg, errorCode = result.ErrorCode , JsonData=result.JsonData});


            }
            catch (Exception ex)
            {

                return StatusCode(500, new { ErrorMessage = "An internal error occurred.", ErrorCode = "500", AdditionalInfo = ex.Message });
            }
        }

        [HttpPost("UpdateNotes")]

        public async Task<IActionResult> UpdateNotes([FromBody] UpdateNotesDTO updateNotesDTO)
        {
            try
            {
                var result = await _notesaddRepository.NotesUpdateAsync(updateNotesDTO);

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log exception if logging is configured
                return StatusCode(500, new { ErrorMessage = ex.Message, ErrorCode = "-1" });
            }
        }






    }
}
