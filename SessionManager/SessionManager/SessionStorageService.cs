using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using SessionManager.ISessionManager;

namespace SessionManager.SessionManager
{
    public class SessionStorageService : ISessionStorageService
    {
        private readonly IJSRuntime _js;

        public SessionStorageService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SetItemAsync<T>(string key, T value)
        {
            await _js.InvokeVoidAsync("sessionStorage.setItem", key, JsonSerializer.Serialize(value));
        }

        public async Task<T> GetItemAsync<T>(string key)
        {
            var json = await _js.InvokeAsync<string>("sessionStorage.getItem", key);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json);
        }

        public async Task RemoveItemAsync(string key)
        {
            await _js.InvokeVoidAsync("sessionStorage.removeItem", key);
        }

        public async Task ClearAsync()
        {
            await _js.InvokeVoidAsync("sessionStorage.clear");
        }
    }
}
