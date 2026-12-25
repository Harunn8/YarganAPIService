using Refit;
using SatopsApplication.HttpClients.Settings;
using SatopsApplication.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SatopsApplication.HttpClients.Clients.Base
{
    public interface ISpaceTrackHttpClient
    {
      

        [Get("/whoamiurl")]
        Task<WhoAmIResponseModel> WhoAmI();

        [Post("/loginurl")]
        Task LoginAsync(string username, string password);
    }
}
