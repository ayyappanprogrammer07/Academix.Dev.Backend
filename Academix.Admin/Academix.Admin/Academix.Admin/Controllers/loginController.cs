using Academix.Admin.Application.interfaceservice;
using Academix.Admin.infrastructure.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Academix.Admin.Controllers
{
    [Route("academix/[controller]")]
    [ApiController]
    public class loginController : ControllerBase
    {
        public readonly loginInterface logininterface;
        public loginController(loginInterface _logininterface)
        {
            logininterface = _logininterface;
        }

        [HttpPost]
        public is_user_exist_op is_userExist(user_info user_info)
        {
            is_user_exist_op isuserexist = logininterface.is_userExist(user_info);
            return isuserexist;
        }
    }
}
