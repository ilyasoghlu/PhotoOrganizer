# Development Journal

## Day 1

### Project Initialization

* Created a new WPF (.NET 8) application.
* Initialized the project in Visual Studio.
* Decided to use the MVVM architecture.
* Created the initial project folder structure.

### Folder Structure

```text
Assets/
Commands/
Core/
Helpers/
Interfaces/
Models/
Resources/
Services/
ViewModels/
Views/
```

### Architecture Decisions

* Use WPF for the desktop UI.
* Follow the MVVM pattern.
* Avoid third-party MVVM frameworks during the learning phase.
* Build core MVVM components manually.
* Keep the application modular and scalable.

### Performance Goals

* Support very large photo collections (100,000+ files).
* Avoid loading all files into memory.
* Process files sequentially (streaming approach).
* Provide accurate progress reporting.
* Design the application for future AI integration.

### Future Modules

* Folder Scanner
* EXIF Reader
* File Organizer
* Copy Service
* Move Service
* Progress Tracking
* Duplicate Detection
* AI Comparison
* Thumbnail Generator

### Next Step

* Move the main window into the `Views` folder.
* Create the first ViewModel.
* Build the MVVM foundation.
