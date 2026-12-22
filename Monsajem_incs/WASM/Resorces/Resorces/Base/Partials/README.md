# Reusable partial templates

This folder contains small UI fragments that can be composed into pages or modal content. The current main resource is Modal.html, which defines a full-screen overlay with a content area, header, and close control.

## Use the modal resource

The high-level Publish.ShowModal helper already loads this template and connects its close button to browser history:

    using Monsajem_Incs.UserControler;

    Publish.ShowModal(settingsElement, () =>
    {
        // Optional cleanup after the modal closes.
    });

The template defines IDs myModal, Btn_Close, head, and body. When changing these IDs, update the helper that loads and wires the modal.

## Add another partial

Create the HTML file in this directory (or a child folder), run the Monsajem.tt generator, then use its generated wrapper class from Monsajem_Incs.Resources.Base.Partials.

Partial templates provide markup only. Event handlers, validation, data access, and authorization remain the responsibility of the consuming page.
