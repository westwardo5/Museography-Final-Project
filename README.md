# A Lost Clock: A Digital Twin of the Astronomical Clock of Strasbourg

An interactive 3D virtual museum exhibit prototype developed using **Unity, C#, and Blender**.

Created as an individual project for ARTH 219: Museography at Clark University, the experience attempts to reconstruct the going train of Strasbourg Cathedral's lost Renaissance astronomical clock.

The project combines 3D modeling, mechanical animation, and interactive programming to help visitors explore the clock's mechanisms and their historical significance.

## Project Demonstration

### Video Walkthrough

[Watch the Demonstration](https://youtu.be/cIGUqL80GbQ)

### Download the Exhibit

[Download Windows Build](https://github.com/westwardo5/Museography-Final-Project/releases/download/v1.0/Museography.Final.Project.zip)

Download and extract the ZIP file, then launch the application.

### Screenshot

![Astronomical Clock Exhibit](Screenshots/clock-overview.png.png)

## Technologies Used

- **Unity:** Interactive 3D environment, animation integration, and user interface
- **C#:** Camera controls, input handling, interactive hotspots, and information panels
- **Cinemachine:** Camera navigation and movement
- **Unity Input System:** Mouse and keyboard input handling
- **Unity Physics:** Raycasting for detecting interactions with 3D objects
- **Blender:** 3D modeling and mechanical animation
- **FBX:** Exporting models and baked animations into Unity

## Features and Technical Implementation

### 3D Modeling and Mechanical Animation

Reconstructed the clock's going train in Blender using historical descriptions and diagrams as references.

The development process involved:

1. Modeling the individual gears and mechanical components.
2. Establishing rotational relationships between gears using Blender drivers.
3. Baking the animations and exporting the models as FBX files.
4. Importing the animated mechanism into Unity.

An initial approach explored creating gears and simulating their movement using Unity's physics system. Blender-based animation was ultimately selected to provide greater control over the mechanical movement.

Users can toggle the clockwork animation using the spacebar.

### Camera Navigation

Implemented interactive camera navigation using Cinemachine, Unity's Input System, and a custom C# controller.

The system supports:

- Orbiting around the reconstructed mechanism.
- Mouse-controlled panning using camera-relative movement vectors.
- Zooming to examine individual components.
- Repositioning the camera pivot when specific gears are selected.

Camera functionality combines custom C# scripts with Cinemachine components configured in the Unity Editor.

**Relevant script:** `CameraController.cs`

### Interactive Hotspot and Information System

Developed an interaction system connecting the 3D mechanism to contextual information panels.

The implementation uses:

- **Physics raycasting** to detect mouse clicks on designated hotspot objects.
- **Layer masks** to restrict interaction detection to hotspots.
- **Coordinate transformations** to position UI markers relative to their corresponding 3D objects.
- **Dynamic UI visibility** to hide markers positioned behind the camera.
- **Panel management** to display information associated with selected components.

When a hotspot is selected, the corresponding information panel opens and the camera pivot moves to a predefined position associated with that component.

The Escape key closes the active panel.

**Relevant scripts:**
- `Hotspot.cs`
- `HotspotFollowUI.cs`
- `ControlPages.cs`

### Interface and Animation Controls

Implemented keyboard input handling and UI controls using C# and Unity's Animator.

The system includes:

- Toggling mechanical animation through an Animator parameter.
- Activating and deactivating information panels.
- Aligning certain canvas elements with the camera's orientation.
- Displaying introductory pages containing historical information and diagrams.

Additional interface behavior and animation transitions were configured through Unity's Inspector and Animator.

**Relevant scripts:**
- `ControlPages.cs`
- `CanvasControl.cs`

## Project Structure

- `Assets/`: Unity scenes, scripts, models, animations, and interface assets
- `Packages/`: Unity package configuration
- `ProjectSettings/`: Unity project configuration
- `BlenderSource/`: Original Blender project files
- `screenshots/`: Images documenting the exhibit and development process

## Project Scope and Limitations

This project is a prototype rather than a complete or historically verified reconstruction of the astronomical clock.

The model focuses specifically on the going train of the Renaissance mechanism, using available historical descriptions and diagrams as references.

The original completed build functions as intended. A minor difference in camera input behavior has been observed in a copied version of the Unity source project.

## Academic and Museum Context

**Course:** ARTH 219: Museography  
**Institution:** Clark University  
**Date:** Spring 2026  
**Project Type:** Individual academic project

The project was designed as a prototype for a virtual museum exhibit that could potentially be presented through interactive kiosks or online.

Its purpose was to make historical mechanical technology more accessible through interactive visualization, serving both general visitors and individuals interested in historical clockwork.

The project was not deployed at Strasbourg Cathedral.

## References

### Historical Research

Oestmann, Günther. *The Astronomical Clock of Strasbourg Cathedral: Function and Significance*. Brill, 2020.

Federation of the Swiss Watch Industry FH. *Dictionary of Horology*, 2023.

### Technical Resources

- Unity Documentation
- Blender Documentation

## Author

Adam Smulovics  
Clark University
