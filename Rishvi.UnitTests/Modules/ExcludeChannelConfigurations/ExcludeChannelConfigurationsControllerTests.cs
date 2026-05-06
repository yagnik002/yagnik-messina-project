using Rishvi.Modules.ExcludeChannelConfigurations.Api;
using Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;
using Rishvi.Modules.ExcludeChannelConfigurations.Services;

namespace Rishvi.UnitTests.Modules.ExcludeChannelConfigurations;

public class ExcludeChannelConfigurationsControllerTests : BaseControllerTests
{
        private readonly ExcludeChannelConfigurationsController _controller;
        private readonly Mock<IExcludeChannelConfigMasterService> _mockExcludeChannelConfigMasterService;
        
        public ExcludeChannelConfigurationsControllerTests()
        {
            _mockExcludeChannelConfigMasterService = new Mock<IExcludeChannelConfigMasterService>();
            _controller = new ExcludeChannelConfigurationsController(_mockExcludeChannelConfigMasterService.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = _httpContext
                }
            };
        }
        
    
        #region Get
        [Fact]
        public async Task GivenGet_WhenValidData_ThenReturnsSuccessResponse()
        {
            // Arrange
            var excludeChannel = new List<ExcludeChannelConfigMasterListDto>()
            {
                new ExcludeChannelConfigMasterListDto()
                {
                    Id = Guid.NewGuid(),
                    ChannelName = "Test"
                }
            };

            var expectedResponse = new Result { Success = true, Message = "Success", Data = excludeChannel };

            _mockExcludeChannelConfigMasterService
                .Setup(s => s.GetAllExcludeChannelsAsync())
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetAllExcludeChannelsAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Result>(okResult.Value);
            Assert.NotNull(response);
            Assert.Equal(expectedResponse.Success, response.Success);
            Assert.Equal(((expectedResponse.Data as List<ExcludeChannelConfigMasterListDto>)!).Count, ((response.Data as List<ExcludeChannelConfigMasterListDto>)!).Count);
        }
        #endregion Get
        
        #region Post (Create)

        [Fact]
        public async Task GivenPost_WhenValidDto_ThenReturnsSuccess()
        {
            // Arrange
            var dto = new ExcludeChannelConfigMasterCreateDto
            {
                ExcludeChannelConfigMasterId = Guid.NewGuid(),
                excludeChannelsConfigDto = new List<ExcludeChannelConfigListDto>
                {
                    new ExcludeChannelConfigListDto
                    {
                        ExcludeCharacter = "A",
                        IsActive = true
                    },
                    new ExcludeChannelConfigListDto
                    {
                        ExcludeCharacter = "B",
                        IsActive = false
                    }
                }
            };

            var expectedResult = new Result
            {
                Success = true,
                Message = "Created"
            };
            
            _mockExcludeChannelConfigMasterService
                .Setup(s => s.AddUpdateExcludeChannels(dto))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.AddUpdateExcludeChannels(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Result>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal("Created", response.Message);
        }

        #endregion Post (Create)
        
        #region GetById
        [Fact]
        public async Task GivenGetById_WhenExcludeChannelConfigExists_ThenReturnsSuccessResponse()
        {
            // Arrange
            var excludeChannelId = Guid.NewGuid();
            var excludeChannel = new ExcludeChannelConfigListDto 
            { 
                ExcludeCharacter = "Test", 
                IsActive = true 
            };

            var expectedResponse = new Result 
            { 
                Success = true, 
                Message = "Success", 
                Data = new List<ExcludeChannelConfigsListDto> 
                {
                    new ExcludeChannelConfigsListDto
                    {
                        ExcludeCharacter = "Test",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                }
            };
            
            _mockExcludeChannelConfigMasterService
                .Setup(s => s.GetExcludeChannelConfigByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetExcludeChannelConfigByIdAsync(excludeChannelId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Result>(okResult.Value);
            Assert.NotNull(response);
            Assert.Equal(expectedResponse.Success, response.Success);
            Assert.Equal(expectedResponse.Message, response.Message);
            
            var responseData = Assert.IsType<List<ExcludeChannelConfigsListDto>>(response.Data);
            Assert.Single(responseData);
            Assert.Equal("Test", responseData[0].ExcludeCharacter);
            Assert.True(responseData[0].IsActive);
        }
        #endregion GetById
    
}
