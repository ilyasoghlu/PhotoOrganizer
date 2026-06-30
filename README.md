# Photo Organizer

## Overview

Photo Organizer is a Windows desktop application built with **C#**, **WPF**, and the **MVVM** architectural pattern.

The primary goal of this project is to organize very large photo collections efficiently while keeping memory usage low. The application is designed to process **100,000+ image files** without loading the entire collection into RAM.

Future versions will also include duplicate detection, AI-powered image comparison, thumbnail generation, and advanced media management features.

---

## Main Features

### Phase 1

* Scan folders recursively
* Read image metadata (EXIF)
* Organize photos by Year and Month
* Copy or Move files
* Real-time progress reporting
* Memory-efficient file processing

### Phase 2

* Thumbnail generation
* Image preview
* File information panel

### Phase 3

* Duplicate detection using file hashes
* Duplicate management

### Phase 4

* AI-powered duplicate image comparison
* Similarity scoring

### Future Features

* Favorites
* Tags
* Search and filtering
* SQLite database
* Undo / Redo
* Settings
* Dark / Light theme
* Video support

---

## Technologies

* C#
* .NET 8 (LTS)
* WPF
* MVVM Architecture

---

## Project Structure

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

---

## Project Goals

* Learn professional WPF development.
* Build a scalable desktop application.
* Follow clean architecture principles.
* Keep memory usage as low as possible.
* Design for future AI integration.
* Create a production-quality GitHub portfolio project.
