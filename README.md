# Smart City Traffic Simulator

## 1. Project Overview
Smart City Traffic Simulator is a 2D traffic simulation project developed using C#, .NET 8, OpenTK, and OpenGL.

The project represents a simplified smart city environment in which vehicles move along roads while interacting with traffic signals and pedestrian crossing conditions. It demonstrates fundamental Computer Graphics concepts, animation, object movement, and basic traffic management logic.

## 2. Project Objectives
- Build a 2D city environment using computer graphics.
- Draw and animate multiple vehicles.
- Simulate traffic signal behavior.
- Demonstrate pedestrian crossing behavior.
- Apply basic vehicle-following and collision-avoidance logic.
- Display traffic statistics through a visual dashboard.

## 3. Technologies Used
- Programming Language: C#
- Framework: .NET 8
- Graphics Library: OpenTK 4.8.2
- Graphics API: OpenGL 3.3
- Shaders: GLSL
- Development Environment: Visual Studio Code

## 4. Main Features

### City Environment
- 2D city background.
- Buildings and windows.
- Roads and lane markings.
- Trees, clouds, and streetlights.
- Day and night visual modes.

### Vehicle Simulation
- Multiple moving vehicles.
- Different vehicle colors and speeds.
- Continuous vehicle movement.
- Speed adjustment using keyboard controls.

### Traffic Signal
- Automatic traffic signal switching.
- Manual traffic signal control.
- Vehicles stop in the designated stopping region when the signal is red.

### Pedestrian Crossing
- Animated pedestrian.
- Repeated waiting and crossing cycle.
- Vehicles in the designated crossing region stop while the pedestrian is crossing.

### Basic Collision Avoidance
- Vehicles in the same lane maintain a following distance.
- A vehicle reduces its speed when it gets too close to the vehicle ahead.
- A warning indicator is activated when the distance becomes very small.

### Traffic Dashboard
- Displays vehicle indicators.
- Shows average speed and congestion visually.
- Shows pedestrian crossing status.
- Displays traffic statistics in the application window title, including passed vehicles, average speed, and congestion information.

## 5. Computer Graphics Concepts
The project demonstrates:
- 2D geometric primitives such as rectangles, circles, ellipses, lines, and triangles.
- RGB color representation.
- Vertex and Fragment Shaders.
- Orthographic projection.
- Model transformations using matrices.
- Delta Time-based animation.
- Rendering multiple objects in a 2D scene.

## 6. Keyboard Controls

| Key | Function |
|---|---|
| Space | Pause / Resume simulation |
| N | Switch between Day and Night |
| T | Manually toggle traffic signal |
| Right Arrow | Increase vehicle speed |
| Left Arrow | Decrease vehicle speed |
| R | Reset traffic simulation |
| Esc | Exit application |

## 7. How to Run the Project

### Requirements
- .NET 8 SDK
- Visual Studio Code
- OpenGL 3.3 compatible graphics support

### Steps
1. Clone or download this repository.
2. Open the project folder in Visual Studio Code.
3. Open the terminal inside the project directory.
4. Restore dependencies:

```bash
dotnet restore
```

5. Build the project:

```bash
dotnet build
```

6. Run the application:

```bash
dotnet run
```

## 8. Project Structure

```text
Smart-City-Traffic-Simulator/
│
├── SmartCityTrafficSimulator/
│   ├── SmartCityTrafficSimulator.csproj
│   └── Program.cs
│
├── README.md
├── README_AR.md
└── .gitignore
```

The current implementation keeps the main application classes and rendering logic in Program.cs.

## 9. Team Members

| Name | Role |
|---|---|
| Basmala Eid Abdelwahab | Team Leader – Project Setup and Graphics Engine |
| Amal Mohamed Mostafa | City Environment and Background |
| Menna Zaki Mahmoud | Vehicles and Vehicle Animation |
| Mariam Moner Ishak | Traffic Control and Pedestrian System |
| Nardeen Atef Zaghloul | Dashboard, Testing, and Documentation |

## 10. Important Notes
- The traffic signal uses timed switching with manual control.
- The vehicle-following behavior is a simplified collision-avoidance model based on distance between vehicles in the same lane.
- The dashboard combines visual indicators with statistics displayed in the application window title.
- This project is an educational 2D simulation and does not represent a complete real-world traffic control system.

## 11. Project Status
The project includes the city scene, vehicle animation, traffic signal controls, pedestrian crossing, basic collision avoidance, day/night mode, and traffic dashboard.

---

**Developed as a Computer Graphics Team Project.**
