# Client UserControler publishing helpers

## Purpose

The UserControler folder contains the Publish helper used by WASM pages. It provides browser history-backed state navigation, progress overlays, success/error notifications, and modal display helpers.

The static class is in the Monsajem_Incs.UserControler namespace.

## Push a page state

PushState runs the supplied action safely, adds it to the internal state history, and registers a browser pop-state handler. Back navigates to the previous browser history entry; when the history callback fires, the previous registered action is replayed.

    using Monsajem_Incs.UserControler;
    using System.Threading.Tasks;

    await Publish.PushState(async () =>
    {
        // Render or load the next view state.
        await LoadCustomerPage();
    });

    await Publish.Back();

Use PushState when a view transition should participate in browser Back navigation. The internal States list is static process/browser state; call Replay only when at least one state has been registered.

## Show notifications

    Publish.ShowSuccessMessage("Changes saved");
    Publish.ShowDangerMessage("Could not save changes");

The notification helper invokes the jQuery notify plugin through js.JsEval. The host page must load the expected notification library and CSS before these methods are used.

## Show a loading overlay

The helper expects elements with IDs Loading and LoaderMessage in the page resources:

    Publish.ShowAction("Saving changes...");
    try
    {
        await SaveChanges();
    }
    finally
    {
        Publish.HideAction();
    }

ShowAction fills the overlay to the viewport and updates LoaderMessage. HideAction collapses it.

## Show a modal

    Publish.ShowModal(settingsElement, () =>
    {
        // Cleanup when the modal is removed by browser history.
    });

The modal HTML comes from the embedded Base.Partials.Modal resource. The close button triggers browser Back; the registered history callback invokes OnBack and removes the modal.

## Other helper

AddThousandSprator(string) returns HTML markup with thousands separators for a numeric-looking string. Its output is intended to be inserted as HTML; do not pass untrusted text through it without validation/encoding.

## Requirements and cautions

- Initialize the DOM bridge with js.Start before using Publish.
- Ensure Loading and LoaderMessage exist before using ShowAction/HideAction.
- Load the jQuery notify plugin before calling ShowSuccessMessage or ShowDangerMessage.
- The helper stores history actions in a static array; it is not a general router or durable browser history store.
- Treat any string converted to HTML or JavaScript as untrusted until encoded and validated.
