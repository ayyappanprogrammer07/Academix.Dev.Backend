using Academix.Admin.infrastructure.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Admin.infrastructure.interfacerepo
{
    public interface loginrepoInterface
    {
        public is_user_exist_op is_userExist(user_info user_info);

    }
}
