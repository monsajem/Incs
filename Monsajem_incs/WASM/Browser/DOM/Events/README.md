# Browser DOM event wrappers

## Purpose

The Events folder contains typed wrappers for browser event objects, including Event, MouseEvent, KeyboardEvent, PointerEvent, DragEvent, ClipboardEvent, FocusEvent, UIEvent, and WheelEvent.

These classes expose browser event properties and methods through DOMObject/JS interop. They are not .NET event-loop replacements; the browser creates the event and the C# callback receives its wrapper.

## Event object capabilities

The base Event wrapper exposes common members:

- Type, Target, CurrentTarget, TimeStamp, Bubbles, Cancelable, and DefaultPrevented.
- PreventDefault() to cancel the browser's default action when the event is cancelable.
- StopPropagation() to stop bubbling to parent elements.
- StopImmediatePropagation() to prevent later listeners on the same target from running.
- CancelBubble for the legacy propagation flag.

## Handle an element event

Use the event subscription API on the relevant HTMLElement wrapper. For example, a button's OnClick event is usually sufficient when the application only needs to react to a click:

    using WebAssembly.Browser.MonsajemDomHelpers;

    var button = js.Document.GetElementById<HTMLButtonElement>("save");
    button.OnClick += (sender, args) =>
    {
        // Handle the click.
    };

For lower-level event properties, use the corresponding typed event wrapper supplied by the DOM event handler.

## Prevent default behavior

When working with an event callback whose argument is a wrapped Event, call PreventDefault only when the browser action should be canceled:

    void HandleSubmit(Event eventArgs)
    {
        if (eventArgs.Cancelable)
            eventArgs.PreventDefault();
    }

## Notes

- Event wrappers represent browser objects and require the initialized JavaScript bridge.
- PreventDefault has an effect only when the event is cancelable and the browser has not already completed its default action.
- Do not retain event wrappers after the event callback unless the underlying browser object remains valid.
- Validate values from keyboard, mouse, clipboard, and form events before using them in application logic.
