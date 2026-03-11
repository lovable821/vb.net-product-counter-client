# Product Counter — Windows Desktop Client

A Windows Forms desktop application for image-based product detection and counting. This client connects to the [Product Counter API](../backend_python) backend to upload shelf images, run object detection, and display results with annotated visuals and per-SKU counts.

---

## Overview

The Product Counter Windows client provides a native desktop interface for the computer vision–powered Product Counter API. Users can upload images of retail shelves or product displays, submit them for detection, and view both the annotated output image and a detailed breakdown of detected objects by product class.

**Key capabilities:**

- **Image upload** — Select local images (JPG, PNG, BMP, GIF) for analysis
- **Async API integration** — Non-blocking HTTP requests to the detection backend
- **Visual results** — Side-by-side view of original and annotated images
- **Count table** — DataGridView listing each detected product class and its count
- **Zoom viewer** — Modal window with mouse-wheel zoom and drag-to-pan for detailed inspection
- **Theme support** — Dark and light modes with toggle

---

## Screenshot

| Original Image | Detected Result |
|---------------|-----------------|
| Upload area displays the selected image | Annotated image with bounding boxes and labels |

*The application displays original and processed images side by side, with detection counts in a table below.*

---

## Prerequisites

- **Windows** 7 or later
- **.NET Framework 4.7.2** or higher
- **Visual Studio 2017+** or **Visual Studio Build Tools** (for building from source)
- **Product Counter API** backend running at `http://localhost:5000`

---

## Project Structure

```
frontend_VB.NET/
├── WindowsApp8.sln           # Solution file
├── WindowsApp8/
│   ├── Form1.vb              # Main form logic and API integration
│   ├── Form1.Designer.vb     # UI layout and controls
│   ├── WindowsApp8.vbproj    # Project file
│   ├── App.config            # Application configuration
│   ├── packages.config       # NuGet package references
│   └── My Project/           # Application metadata
└── README.md
```

---

## Installation

### 1. Clone the repository

```bash
git clone <repository-url>
cd frontend_VB.NET
```

### 2. Restore NuGet packages

```bash
# Using Visual Studio
# Right-click solution → Restore NuGet Packages

# Or using .NET CLI
dotnet restore WindowsApp8.sln
```

Or open the solution in Visual Studio and build; the IDE will restore packages automatically.

### 3. Build the project

```bash
# Using MSBuild (Developer Command Prompt)
msbuild WindowsApp8.sln /p:Configuration=Release

# Or open WindowsApp8.sln in Visual Studio and build (F6)
```

### 4. Run the application

```bash
# From the project folder
.\WindowsApp8\bin\Release\WindowsApp8.exe

# Or run from Visual Studio (F5)
```

---

## Configuration

### API endpoint

The client sends detection requests to:

```
http://localhost:5000/api/detect
```

To use a different host or port, update the URL in `Form1.vb` (around line 104):

```vb
Dim response As HttpResponseMessage = Await httpClient.PostAsync("http://your-server:5000/api/detect", formData)
```

### Supported image formats

- JPG / JPEG  
- PNG  
- BMP  
- GIF  

---

## Usage

1. **Start the backend** — Ensure the Product Counter API is running at `http://localhost:5000`.
2. **Launch the client** — Run `WindowsApp8.exe` or start from Visual Studio.
3. **Upload an image** — Click **Upload** and select a shelf or product display image.
4. **Run detection** — Click **Detect** to send the image to the API.
5. **View results** — Inspect the annotated image and the count table.
6. **Zoom details** — Click the detected image to open the zoom viewer; use the mouse wheel to zoom and drag to pan.

---

## Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| Newtonsoft.Json | 13.0.3 | JSON parsing and serialization |
| System.Net.Http | 4.3.4 | HTTP client for API requests |
| System.IO | 4.3.0 | File handling |

---

## Features in Detail

### Theme toggle

- **Dark mode** — Default dark background with light text and icons.
- **Light mode** — Light background with dark text.
- Toggle via the sun/moon icon in the top-right corner.

### Zoom image viewer

- Click the processed image to open a modal zoom viewer.
- **Mouse wheel** — Zoom in/out (0.1× to 5×).
- **Click and drag** — Pan the image.
- Supports high-resolution images for detailed inspection.

### API response handling

The client expects a JSON response in this format:

```json
{
    "status": "success",
    "message": "Detection completed",
    "processing_time": 1.23,
    "total_objects": 15,
    "counts": {
        "DH LTS": 2,
        "KYO FF": 1,
        "LS MTH": 3
    },
    "images": {
        "processed": {
            "url": "/api/image/...",
            "base64": "<base64-encoded-image>"
        }
    }
}
```

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| "Error during detection" | Ensure the backend is running at `http://localhost:5000` |
| Connection refused | Check firewall settings and that the API is listening on port 5000 |
| Build fails | Restore NuGet packages and verify .NET Framework 4.7.2 is installed |
| Image not loading | Verify the backend returns `images.processed.base64` in the response |

---

## Related Projects

- [Product Counter API](../backend_python) — Flask backend with YOLOv8 object detection

---

## License

[Your License Here]

---

## Support

For support, please contact [Your Contact Information]
