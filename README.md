# IoT College Assignment

This repository serves as the final assignment for the **Systems Design & Development** course of **University of Sunderland**.

Requirements:
- Create, Read, Update, and Delete devices (CRUD)
- Terminal interface
- Persistent storage with JSON and CSV
- Sorting
- Proper usage of design patterns, data structures, and clean code
- Frequent git commits

## Architecture

The architecture of this application is separated into two distinct sections, the terminal and the services. The terminal user interface used a **Singleton** class to handle the navigation with a **Stack** based navigation system. Examples of such a system can be found in [.NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/pages/navigationpage?view=net-maui-10.0#perform-modeless-navigation), or other frameworks that offer a GUI.

The services are much simpler, more relying on proper **Dependency Injection** with interfaces to abstract the internal implementations from the classes that invoke the wanted functionality. Lastly, there is also the **Facade** pattern inside the **IPersistentStorage** implementation, as well as a **Singleton** to initialise those abstracted objects more easily, called **DIFactory**.

## UML Diagrams

<img width="1746" height="758" alt="image" src="https://github.com/user-attachments/assets/c5c00f8a-7411-4404-932c-66f4cf8ff8b4" />

## Challenges

The biggest challenge was the navigation for sure. Terminal user interfaces are easy to implement, sure, but they do leave a lot of abstractions that are taken for granted in even the least technologically advanced GUI libraries. Examples of such features are:
- Resizing components based on window size automatically
- Easy to implement colour to controls
- Easier to implement custom functionality in input, such as only accepting letters
- etc.

Besides the really handy features GUI libraries offer, the also offer a navigation system, something the terminal does not have. As such, halfway through the project, I redesigned the terminal navigation system to what is now used. That is the **Singleton** class mentioned earlier to handle the navigation stack, with custom events to transfer data in terms of a terminal page closing, as well as support for multiple windows closing at the same time. The mentality of this is that a window can create a temporary sub-window that, if needed, can close itself and the parent window at once.

## Possible Improvements

Possible improvements to the codebase include a hierarchy for the local devices to have children, as real computer networks do have sub-networks, so it is possible for a device to have other devices linked to it as child devices. Another improvement that can be done is use of [EFCore](https://learn.microsoft.com/en-us/ef/core/) for proper persistent storage.
