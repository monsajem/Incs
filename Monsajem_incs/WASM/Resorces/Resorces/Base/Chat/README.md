# Chat UI templates

This folder contains three HTML templates used to compose the browser chat interface:

- ChatBox.html: the chat container, message area, text input, and send button.
- SendMessage.html: markup for a message authored by the local user.
- ReciveMessage.html: markup for a message received from another participant.

## Use the chat container

After generating Monsajem.cs, create the ChatBox resource and append its main element:

    var chat = new Monsajem_Incs.Resources.Base.Chat.ChatBox_html();
    parentElement.AppendChild(chat.Main);

The template includes the DOM IDs ChatMessages, SendMessage, and SendButton. Use those IDs or the generated fields to wire message rendering and send behavior.

## Responsibilities not provided by the template

The HTML only defines layout and element IDs. The application must implement message transport, user identity, message validation, append/scroll behavior, and server-side authorization.

Encode message text before inserting it as HTML. Do not display remote message content as trusted markup.
