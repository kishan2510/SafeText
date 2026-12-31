using SafeText.Data.Model;
using SafeText.DTO.DTO;
using SafeText.DTO.ReturnType;
using SafeText.Repository.IRepositoryServices;
using SafeText.Dapper;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace SafeText.Repository.RepositoryServices
{
    public class RegisterRepository : IRegisterRepository
    {
        private readonly IMapper _mapper;
        private readonly IDapperService _dapperService;

        public RegisterRepository(IMapper mapper, IDapperService dapperService)
        {
            _mapper = mapper;
            _dapperService = dapperService;
        }

        public async Task<ReturnMessage> RegisterAsync(RegisterDTO registerDTO)
        {
            try
            {
                if (registerDTO == null)
                {
                    throw new ArgumentNullException(nameof(registerDTO));
                }

                // Map DTO to UserAuth model
                var userAuth = _mapper.Map<UserAuth>(registerDTO);

               

                // Prepare JSON data to pass to the stored procedure
                var jsonData = new
                {
                    Name = userAuth.Name,
                    UserName = userAuth.UserName,
                    Password = userAuth.PassWord
                };

                // Serialize jsonData object directly into JSON string
                string jsonString = JsonConvert.SerializeObject(new { UserDetails = jsonData });

                // Pass the serialized string to the stored procedure
                var parameters = new
                {
                    Option = "Register",
                    JsonData = jsonString
                };

                // Call the stored procedure using ExecuteAsync
                var jsonResult = await _dapperService.QueryFirstOrDefaultAsync<string>("UspSafeTextOperation", parameters);

                if (string.IsNullOrWhiteSpace(jsonResult))
                {
                    return new ReturnMessage
                    {
                        ErrorCode = "-1",
                        Errormsg = "No response from stored procedure."
                    };
                }
                var response = JsonConvert.DeserializeObject<ReturnMessage>(jsonResult);


                if (response == null)
                {
                    return new ReturnMessage
                    {
                        ErrorCode = "-1",
                        Errormsg = "Failed to parse procedure response."
                    };
                }

                return response;
            }
            catch (Exception ex)
            {
                return new ReturnMessage { Errormsg = ex.Message, ErrorCode = "3" };
            }
        }


    }
}
