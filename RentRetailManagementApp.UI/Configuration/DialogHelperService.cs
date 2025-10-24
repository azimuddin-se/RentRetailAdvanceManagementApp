using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;
using RentRetailManagementApp.UI.Components.Layout;


namespace RentRetailManagementApp.UI.Configuration
{
    public static class CustomDialogHelper
    {
        private static IDialogService? _dialogService;

        public static void Init(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        public static async Task ShowError(string message) => await Show("Error", message);
        public static async Task ShowSuccess(string message) => await Show("Success", message);
        public static async Task ShowInfo(string message) => await Show("Info", message);
        public static async Task ShowWarning(string message) => await Show("Warning", message);

        private static async Task Show(string title, string message)
        {
            if (_dialogService is null)
                throw new InvalidOperationException("DialogHelper not initialized. Inject IDialogService and call DialogHelper.Init() at runtime.");

            var parameters = new DialogParameters
            {
                ["Title"] = title,
                ["Message"] = message
            };

            var options = new DialogOptions
            {
                CloseOnEscapeKey = true,
                MaxWidth = MaxWidth.ExtraSmall,
                FullWidth = true,
                NoHeader = true
            };

            await _dialogService.Show<CustomMessageBox>(string.Empty, parameters, options).Result;
        }
    }

}
