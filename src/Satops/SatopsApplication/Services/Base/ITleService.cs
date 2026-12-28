using SatopsApplication.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace SatopsApplication.Services.Base
{
    public interface ITleService
    {
        Task<TleResponse> GetAllTle();
    }
}
