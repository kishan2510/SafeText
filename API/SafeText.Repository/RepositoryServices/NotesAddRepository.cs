using AutoMapper;
using SafeText.Dapper;
using SafeText.DTO.DTO;
using SafeText.Data.Model;
using SafeText.DTO.ReturnType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SafeText.Repository.IRepositoryServices;

namespace SafeText.Repository.RepositoryServices
{
    public class NotesAddRepository : INotesaddRepository
    {
        private readonly IMapper _mapper;
        private readonly IDapperService _dapperService;
        public NotesAddRepository(IMapper mapper, IDapperService dapperService)
        {
            _mapper = mapper;
            _dapperService = dapperService;
        }

        public async Task<ReturnMessage> NotesaddAsync(AddNotesDTO addNotesDTO)
        {
            try
            {
                if (addNotesDTO == null)
                {
                    throw new ArgumentNullException(nameof(addNotesDTO));
                }
                var userauth = _mapper.Map<AddNotes>(addNotesDTO);

                var JsonData = new
                {
                    UserName = addNotesDTO.UserName,
                    NotesName = addNotesDTO.NotesName,
                    Notes = addNotesDTO.Notes,
                    Date=addNotesDTO.Date,
                };

                string jsonString = JsonConvert.SerializeObject(JsonData);

                var parameters = new
                {
                    Option = "AddNotes",
                    JsonData = jsonString
                };

                var result = await _dapperService.QueryFirstOrDefaultAsync<ReturnMessage>("UspSafeTextOperation", parameters);

                return result;

            }
            catch (Exception ex)
            {
                return new ReturnMessage
                {
                    ErrorCode = "-1",
                    Errormsg = $"An error occurred during login: {ex.Message}"
                };
            }
        }

        public async Task<ReturnMessage> NotesDeleteAsync(int Notesid)
        {
            try
            {
                if (Notesid<0)
                {
                    throw new Exception("Invalid id "+Notesid);
                }

                var JsonData = new
                {
                    Notesid = Notesid,
                };
                
                string jsonString = JsonConvert.SerializeObject(JsonData);

                var parameters = new
                {
                    Option = "DeleteNotes",
                    JsonData = jsonString
                };

                var result = await _dapperService.QueryFirstOrDefaultAsync<ReturnMessage>("UspSafeTextOperation", parameters);

                return result;

            }
            catch (Exception ex)
            {
                return new ReturnMessage
                {
                    ErrorCode = "-1",
                    Errormsg = $"An error occurred during Deleting Notes: {ex.Message}"
                };
            }
        }

        public async Task<ReturnMessage> NotesShowAsync(string username)
        {
            try
            {
                var JsonData = new
                {
                    UserName = username
                };

                string jsonString = JsonConvert.SerializeObject(JsonData);

                var parameters = new
                {
                    Option = "ShowNotes",
                    JsonData = jsonString
                };

                var result = await _dapperService.QueryFirstOrDefaultAsync<ReturnMessage>("UspSafeTextOperation", parameters);

                return result;

            }
            catch (Exception ex)
            {
                return new ReturnMessage
                {
                    ErrorCode = "-1",
                    Errormsg = $"An error occurred during Getting Notes: {ex.Message}"
                };
            }
        }
        
        public async Task<ReturnMessage> NotesUpdateAsync(UpdateNotesDTO updateNotesDTO)
        {
            try
            {
                if (updateNotesDTO == null)
                {
                    throw new ArgumentNullException(nameof(updateNotesDTO));
                }
                var updatenotes = _mapper.Map<UpdateNotes>(updateNotesDTO);

                string jsonString = JsonConvert.SerializeObject(updatenotes);

                var parameters = new
                {
                    Option = "UpdateNotes",
                    JsonData = jsonString
                };

                var result = await _dapperService.QueryFirstOrDefaultAsync<ReturnMessage>("UspSafeTextOperation", parameters);

                return result;

            }
            catch (Exception ex)
            {
                return new ReturnMessage
                {
                    ErrorCode = "-1",
                    Errormsg = $"An error occurred during update notes: {ex.Message}"
                };
            }
        }



    }
}
