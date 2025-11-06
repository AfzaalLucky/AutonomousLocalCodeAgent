using Microsoft.JSInterop;

namespace BackupUI.Models
{
    public class CustomPrismService
    {
        private readonly IJSRuntime _js;

        public CustomPrismService(IJSRuntime js) => _js = js;

        public ValueTask HighlightAll() => _js.InvokeVoidAsync("Prism.highlightAll");
    }
}
