using SafeText.Dapper;
using SafeText.DTO.DTO;
using SafeText.Repository.IRepositoryServices;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SafeText.DTO.ReturnType;
using Microsoft.AspNetCore.Mvc;

namespace SafeText.Repository.RepositoryServices
{
    public class LoginRepository : ILoginRepository
    {
        private readonly IDapperService _dapperService;
        public LoginRepository(IDapperService dapperService)
        {
            _dapperService = dapperService ?? throw new ArgumentNullException(nameof(dapperService));
        }
        public async Task<ReturnMessage> LoginAsync(LoginDTO loginDTO)
        {
            if (loginDTO == null)
            {
                throw new ArgumentNullException(nameof(loginDTO));
            }

            // Serialize input as JSON
            var jsonData = JsonConvert.SerializeObject(new
            {
                UserDetails = new
                {
                    UserName = loginDTO.Username,
                    PassWord = loginDTO.Password
                }
            });

            try
            {
                // Call the stored procedure with parameters
                var jsonResult = await _dapperService.QueryFirstOrDefaultAsync<string>(
                    "UspSafeTextOperation",
                    new { Option = "Login", JsonData = jsonData }
                );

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
                                // Return the successful response
            }
            catch (Exception ex)
            {
                // Handle and log exceptions (logging omitted here for brevity)
                return new ReturnMessage
                {
                    ErrorCode = "-1",
                    Errormsg = $"An error occurred during login: {ex.Message}"
                };
            }
        }
    }
}
