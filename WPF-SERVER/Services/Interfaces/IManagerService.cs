using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_SERVER.Services.Interfaces
{
    public interface IManagerService
    {
            string ProcessRequest(string body);
        }
    }
