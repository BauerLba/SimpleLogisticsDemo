using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;

namespace SimpleLogisticsDemo.Pages;

public partial class Home : ComponentBase
{
    [Inject] public IConfiguration Configuration { get; set; } = default!;

    public string Title { get; private set; } = "Simple Logistics Demo";
    public string Subtitle { get; private set; } = "Clean Architecture — .NET 8, Minimal API & Blazor WASM";
    public string ApiSwaggerUrl { get; private set; } = "https://localhost:5171/swagger";

    protected override void OnInitialized()
    {
        var apiBase = Configuration["ApiBaseUrl"];
        if (!string.IsNullOrWhiteSpace(apiBase))
        {
            if (!apiBase.EndsWith("/")) apiBase += "/";
            ApiSwaggerUrl = $"{apiBase}swagger";
        }
    }
}
