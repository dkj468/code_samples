using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Core
{
    public class AppException
    {
        public int StatusCode {get; set;}
        public string ErrorMessage {get; set;}
        public string Detail {get; set;}

        
    }
}