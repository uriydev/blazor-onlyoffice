using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorApp2.Components.Pages;

public partial class OnlyOfficeViewer : IAsyncDisposable
{
    private IJSObjectReference? _onlyOfficeModule;
    private bool _initialized;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await InitializeEditor();
        }
    }

    private async Task InitializeEditor()
    {
        try
        {
            // Проверяем, загружен ли OnlyOffice API
            var isApiLoaded = await JSRuntime.InvokeAsync<bool>("onlyOfficeInterop.isApiLoaded");

            if (!isApiLoaded)
            {
                Console.WriteLine("OnlyOffice API is not loaded yet. Waiting...");
                await Task.Delay(500);
                await InitializeEditor();
                return;
            }

            // Генерируем ключ, если не указан
            var documentKey = string.IsNullOrEmpty(Key) 
                ? $"{FileType}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}" 
                : Key;

            // Инициализируем редактор
            _initialized = await JSRuntime.InvokeAsync<bool>(
                "onlyOfficeInterop.init",
                ElementId,
                FileType,
                documentKey,
                Title,
                Url,
                DocumentType,
                Mode
            );

            if (!_initialized)
            {
                Console.WriteLine("Failed to initialize OnlyOffice editor");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing OnlyOffice: {ex.Message}");
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_initialized)
            {
                await JSRuntime.InvokeVoidAsync("onlyOfficeInterop.dispose");
            }

            if (_onlyOfficeModule is not null)
            {
                await _onlyOfficeModule.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // Circuit disconnected, ignore
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error disposing OnlyOffice: {ex.Message}");
        }
    }
}
