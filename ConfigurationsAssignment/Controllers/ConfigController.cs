using ConfigurationsAssignment.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ConfigurationsAssignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        IConfiguration _config;
        MySettings _settings;

        public ConfigController(IConfiguration config,IOptions<MySettings> options)
        {
            _config = config;
            _settings = options.Value;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var manual = new {
                 AppName =_config["MySettings:ApplicationName"],
             Version = _config["MySettings:Version"],
             MaxCount = int.Parse(_config["MySettings:MaxItems"]) };

            var options = new
            {
                AppName = _settings.ApplicationName,
                Version = _settings.Version,
                MaxCount = _settings.MaxItems
            };
        
            return Ok(new { manual,options});
        }
    }
}
