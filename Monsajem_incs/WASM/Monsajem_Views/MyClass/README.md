# Page and Menu primitives

This folder contains the Page and Menu classes used by the Monsajem Views layer.

## Page lifecycle

Page is an abstract browser page with:
- Address: unique route name.
- MainElement: the root div populated for the current page.
- Ready(): asynchronous page initialization.
- Show(): navigates to the page and updates the browser route.

Register pages with Page.SubmitPage(mainElement, pages...) after the browser DOM and navigation host are ready.

    public sealed class HomePage : Monsajem_Incs.Views.Page
    {
        public override string Address => "Home";

        protected override Task Ready()
        {
            MainElement.TextContent = "Welcome";
            return Task.CompletedTask;
        }
    }

    Page.SubmitPage(appElement, new HomePage());
    await new HomePage().Show();

If two pages use the same Address, routing can select the wrong page. Keep addresses unique and stable.

## Page.HaveData

HaveData adds URL parameter support:
- Show(params string[] values) escapes and appends values to the current page address.
- Show<T>(value) serializes a value and stores it in Base64 form in the URL.
- GetDataStringParameters() reads the escaped string parameters.
- GetData<T>() decodes and deserializes a value.

Do not place secrets or large data objects in URLs. URLs may appear in browser history, logs, and referrer data. Validate all incoming values. The Show(int) overload is recursive in the current implementation; use the generic or string overload instead.

## Menu.Show

Menu.Show(element, onBack) creates the shared modal resource, appends the provided element to its body, and registers browser history handling:

    using Monsajem_Incs.Views;
    using WebAssembly.Browser.MonsajemDomHelpers;

    Menu.Show(settingsElement, () =>
    {
        // Release temporary UI state when the modal is closed.
    });

The callback runs when the close/history handler removes the modal. This is a browser UI helper and requires the initialized DOM bridge.
