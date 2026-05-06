using RestSharp;

using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.Users.Models;

namespace Rishvi.Modules.Users.Services;

/// <summary>
/// Service for handling user related operations
/// </summary>
public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<User> _userRepository;
    private readonly ISystemLogService _systemLogService;
    private readonly LinnworkAppCredentialSettings _linnworkAppCredentialSettings;

    public UserService(IRepository<User> userRepository,
        ISystemLogService systemLogService,
        IUnitOfWork unitOfWork,
        IOptions<LinnworkAppCredentialSettings> linnworkAppCredentialSettings)
    {
        _userRepository = userRepository;
        _systemLogService = systemLogService;
        _unitOfWork = unitOfWork;
        _linnworkAppCredentialSettings = linnworkAppCredentialSettings.Value;
    }

    /// <summary>
    /// Install App User
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public InstallResponse InstallAppUser(string token)
    {
        var result = new Result();

        LinnworkAuthFilterDto filter = new LinnworkAuthFilterDto()
        {
            ApplicationId = _linnworkAppCredentialSettings.ApplicationId,
            ApplicationSecret = _linnworkAppCredentialSettings.ApplicationSecret,
            Token = token
        };

        try
        {
            var client = new RestClient("https://api.linnworks.net/api/Auth/AuthorizeByApplication");

            var systemLog = new SystemLog()
            {
                ModuleName = "InstallAppUser",
                RequestHeader = "",
                RequestJson = System.Text.Json.JsonSerializer.Serialize(filter),
                ResponseJson = null,
                Status = "StartInstallApp",
                IsError = false
            };

            _systemLogService.Create(systemLog);

            RestRequest request = new RestRequest();

            request.Method = Method.Post;
            var filterJson = JsonConvert.SerializeObject(filter);

            request.AddParameter("application/json", filterJson, ParameterType.RequestBody);

            RestResponse response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var linnworkAuthDto = JsonConvert.DeserializeObject<LinnworkAuthDto>(response.Content);

                var user = _userRepository.Get().FirstOrDefault(f => f.LinnworksId == linnworkAuthDto.Id);
                if (user != null)
                {
                    //Update code
                    user.LinnworksApplicationToken = Guid.Parse(token);
                    user.LinnworksUserToken = linnworkAuthDto.Token;
                    user.LinnworksServerUrl = linnworkAuthDto.Server;
                    user.UpdatedAt = DateTime.UtcNow;

                    _userRepository.Update(user);
                    _unitOfWork.Commit();

                    result.SetSuccess("Result found successfully.");
                    result.Data = user;
                }
                else
                {
                    //Insert Code
                    User userEntity = new User();
                    try
                    {
                        var splitFullName = linnworkAuthDto.FullName.Split(" ");
                        if (splitFullName.Length >= 1)
                        {
                            userEntity.Firstname = splitFullName[0];
                            if (splitFullName.Length >= 2)
                            {
                                userEntity.Lastname = splitFullName[1];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(ex.Message);
                    }

                    userEntity.EmailAddress = linnworkAuthDto.Email;
                    userEntity.Username = linnworkAuthDto.UserName;
                    userEntity.Company = linnworkAuthDto.Company;
                    userEntity.IsDeleted = false;
                    userEntity.IsActive = true;
                    userEntity.LinnworksId = linnworkAuthDto.Id;
                    userEntity.LinnworksApplicationToken = Guid.Parse(token);
                    userEntity.LinnworksUserToken = linnworkAuthDto.Token;
                    userEntity.LinnworksServerUrl = linnworkAuthDto.Server;
                    userEntity.CreatedAt = DateTime.UtcNow;

                    _userRepository.Add(userEntity);
                    _unitOfWork.Commit();

                    result.SetSuccess("Result found successfully.");
                    result.Data = userEntity;
                }
            }
            else
            {
                var systemLogError = new SystemLog()
                {
                    ModuleName = "InstallAppUser",
                    RequestHeader = "",
                    RequestJson = System.Text.Json.JsonSerializer.Serialize(filter),
                    ResponseJson = response.Content,
                    Status = "FailedResponseInstallApp",
                    IsError = true
                };

                _systemLogService.Create(systemLogError);

                if (!string.IsNullOrEmpty(response.Content))
                    result.SetError(JsonConvert.DeserializeObject<RestResponseContent>(response.Content).Message);
                else
                    result.SetError("Internal server error!");
                return new InstallResponse()
                {
                    success = false
                };
            }

            return new InstallResponse()
            {
                success = true
            };
        }
        catch (Exception ex)
        {
            var systemLogError = new SystemLog()
            {
                ModuleName = "InstallAppUser",
                RequestHeader = "",
                RequestJson = System.Text.Json.JsonSerializer.Serialize(filter),
                Status = "FailedInstallApp",
                Message = ex.Message,
                IsError = true
            };

            _systemLogService.Create(systemLogError);

            return new InstallResponse()
            {
                success = false
            };
        }
    }
}

/// <summary>
/// Install Response
/// </summary>
public class InstallResponse
{
    public bool success { get; set; }
}
