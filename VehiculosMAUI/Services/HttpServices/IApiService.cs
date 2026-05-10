using System;
using System.Collections.Generic;
using System.Text;

namespace VehiculosMAUI.Services.HttpServices
{
    public interface IApiService
    {
            Task<T> GetAsync<T>(string endpoint);
            Task<T> GetByIdAsync<T>(string endpoint, int id);
            Task<T> PostAsync<T>(string endpoint, object data);
            Task<T> PutAsync<T>(string endpoint, int id, object data);
            // Overload: PUT that sends the body to the endpoint (no id in route)
            Task<T> PutAsync<T>(string endpoint, object data);
            Task<bool> DeleteAsync(string endpoint, int id);
            // Overload: DELETE that sends a body with the request
            Task<bool> DeleteAsync(string endpoint, object data);
    }
}
