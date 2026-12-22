# Browser DOM enumerations

This folder contains enum types used by the typed browser DOM wrappers. Examples include InputElementType, Direction, VisibilityState, DropEffect, EffectAllowed, InsertPosition, LineCap, LineJoin, TextAlign, TextBaseline, and ScrollRestoration.

## How to use them

Use the enum corresponding to the DOM property or method you are setting rather than passing an arbitrary string where the wrapper supports a typed enum.

For example, the input type is represented by InputElementType and canvas drawing options use LineCap, LineJoin, TextAlign, and TextBaseline. The exact property signatures are declared on the related DOM wrapper classes.

## Notes

- These values mirror browser API constants; support and behavior depend on the target browser.
- Use the enum values expected by the specific DOM member; do not assume all browsers support every legacy enum value.
- The types wrap browser constants and do not provide additional validation for the state of the DOM object.
