using koin.application.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace koin.infrastructure.koin
{
    public class ApiKoinService : IApiKoinService
    {
        private readonly HttpClient _httpClient;

        public ApiKoinService(HttpClient httpClient)    
        {
            _httpClient = httpClient;
        }
    }
}
