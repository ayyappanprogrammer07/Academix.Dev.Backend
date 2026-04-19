using Academix.Admin.Application.interfaceservice;
using Academix.Admin.infrastructure.Dto;
using Academix.Admin.infrastructure.interfacerepo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Admin.Application.Services
{
    public class LoginService : loginInterface
    {
        private readonly loginrepoInterface _loginrepoInterface;

        public LoginService(loginrepoInterface loginrepoInterface)
        {
            _loginrepoInterface = loginrepoInterface;
        }

        public is_user_exist_op is_userExist(user_info user_info)
        {
            is_user_exist_op result = _loginrepoInterface.is_userExist(user_info);
            return result;
        }

    }
}
