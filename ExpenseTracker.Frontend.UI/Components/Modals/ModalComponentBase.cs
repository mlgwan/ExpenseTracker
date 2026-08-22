namespace ExpenseTracker.Frontend.UI.Components.Modals
{
    using Microsoft.AspNetCore.Components;

    public abstract class ModalComponentBase : ComponentBase
    {
        [Parameter]
        public bool Visible { get; set; }

        [Parameter]
        public bool Saving { get; set; }

        [Parameter]
        public string Title { get; set; } = string.Empty;

        [Parameter]
        public string SubmitLabel { get; set; } = "Save";

        [Parameter]
        public EventCallback OnCancel { get; set; }

        protected string TitleId { get; } = $"modal_{Guid.NewGuid():N}";

        private bool _initializedForSession;

        protected override void OnParametersSet()
        {
            if (Visible && !_initializedForSession)
            {
                Initialize();
                _initializedForSession = true;
            }

            if (!Visible)
            {
                _initializedForSession = false;
            }
        }

        protected virtual void Initialize()
        {
        }

        protected Task CancelAsync()
            => OnCancel.InvokeAsync();
    }
}
