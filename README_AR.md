# Smart City Traffic Simulator — Complete Project

## Tech stack
- C# / .NET 8
- OpenTK 4.8.2
- OpenGL 3.3 Core-compatible shaders
- Visual Studio Code

## Run
1. Extract the ZIP.
2. In VS Code, open the inner `SmartCityTrafficSimulator` folder (the one containing the `.csproj` file).
3. Open Terminal and run:

```powershell
dotnet restore
dotnet build
dotnet run
```

## Controls
- SPACE: pause/resume
- LEFT / RIGHT: decrease/increase simulation speed
- T: manually toggle traffic light
- N: day/night mode
- R: reset simulation
- ESC: exit

## Implemented scene
Buildings and windows, road and lane markings, pedestrian crossing, three moving cars, traffic light, trees, moving clouds, pedestrian, street lights, sun/moon, status panel.

## Graphics requirements covered
- Reusable primitives: triangles, rectangles, circles, ellipses, lines.
- Reusable drawing methods: Rect, Circle, Ellipse, Line, Triangle.
- Per-vertex RGB color attributes passed through vertex and fragment shaders.
- Model transformations: translation, rotation, scale-ready model matrix; orthographic projection.
- Delta-time based animation.
- More than three keyboard controls.
- Multiple scene objects, including cars, clouds and a pedestrian moving at different speeds.
- Classes for renderer, game, and vehicles.
- Bonus features: day/night mode, automatic and manual traffic-light control, collision avoidance indicator, adjustable simulation speed, simulation reset, live traffic statistics, and smart pedestrian crossing.

## Bonus features
- Live traffic statistics: vehicle count, total vehicles passed, average speed, and congestion percentage (window title and visual dashboard indicators).
- Smart pedestrian crossing: a pedestrian periodically crosses at the marked crosswalk and vehicles stop before the crossing.
- Day/night mode, automatic/manual traffic lights, collision warning, adjustable speed, and reset.

## Team of five — suggested split
1. Renderer, shaders, project setup.
2. Buildings, road, trees and city layout.
3. Cars and delta-time animation.
4. Traffic lights, collision handling and controls.
5. Testing, documentation, GitHub integration and final presentation.

Important: This is a complete runnable project baseline. Compare it with the instructor's exact handout before submission in case it specifies extra deliverables or exact implementation details. Each team member should understand the code and commit their own contribution to GitHub.
