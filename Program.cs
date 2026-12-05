using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace SmartCityTrafficSimulator;

internal static class Program
{
    private static void Main()
    {
        var gameSettings = GameWindowSettings.Default;
        var nativeSettings = new NativeWindowSettings
        {
            ClientSize = new Vector2i(1280, 720),
            Title = "Smart City Traffic Simulator",
            APIVersion = new Version(3, 3)
        };

        using var game = new SmartCityGame(gameSettings, nativeSettings);
        game.Run();
    }
}

public readonly record struct Rgb(float R, float G, float B);

public sealed class Vehicle
{
    public float X;
    public readonly float Y;
    public readonly float BaseSpeed;
    public float Speed;
    public readonly Rgb Color;
    public readonly int Lane;

    public Vehicle(float x, float y, float speed, Rgb color, int lane)
    {
        X = x; Y = y; BaseSpeed = speed; Speed = speed; Color = color; Lane = lane;
    }
}

/// <summary>Reusable 2D primitive renderer using per-vertex colors and GLSL shaders.</summary>
public sealed class ShapeRenderer : IDisposable
{
    private readonly int _program, _vao, _vbo, _modelLoc, _projectionLoc;
    private readonly Matrix4 _projection =
        Matrix4.CreateOrthographicOffCenter(-16f, 16f, -9f, 9f, -1f, 1f);

    private const string Vs = """
        #version 330 core
        layout(location=0) in vec2 aPosition;
        layout(location=1) in vec3 aColor;
        uniform mat4 uModel;
        uniform mat4 uProjection;
        out vec3 color;
        void main()
        {
            gl_Position = uProjection * uModel * vec4(aPosition, 0.0, 1.0);
            color = aColor;
        }
        """;

    private const string Fs = """
        #version 330 core
        in vec3 color;
        out vec4 FragColor;
        void main() { FragColor = vec4(color, 1.0); }
        """;

    public ShapeRenderer()
    {
        int vs = Compile(ShaderType.VertexShader, Vs);
        int fs = Compile(ShaderType.FragmentShader, Fs);
        _program = GL.CreateProgram();
        GL.AttachShader(_program, vs);
        GL.AttachShader(_program, fs);
        GL.LinkProgram(_program);
        GL.GetProgram(_program, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0) throw new InvalidOperationException(GL.GetProgramInfoLog(_program));
        GL.DetachShader(_program, vs); GL.DetachShader(_program, fs);
        GL.DeleteShader(vs); GL.DeleteShader(fs);

        _modelLoc = GL.GetUniformLocation(_program, "uModel");
        _projectionLoc = GL.GetUniformLocation(_program, "uProjection");
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        int stride = 5 * sizeof(float);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, (IntPtr)0);
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, (IntPtr)(2 * sizeof(float)));
        GL.BindVertexArray(0);
    }

    private static int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0)
        {
            string log = GL.GetShaderInfoLog(shader);
            GL.DeleteShader(shader);
            throw new InvalidOperationException($"{type} shader error: {log}");
        }
        return shader;
    }

    private static float[] Pack(IReadOnlyList<Vector2> points, Rgb color)
    {
        float[] data = new float[points.Count * 5];
        for (int i = 0; i < points.Count; i++)
        {
            int k = i * 5;
            data[k] = points[i].X; data[k + 1] = points[i].Y;
            data[k + 2] = color.R; data[k + 3] = color.G; data[k + 4] = color.B;
        }
        return data;
    }

    private void Draw(float[] data, PrimitiveType primitive, Matrix4 model)
    {
        GL.UseProgram(_program);
        GL.UniformMatrix4(_modelLoc, false, ref model);
        Matrix4 projection = _projection;
        GL.UniformMatrix4(_projectionLoc, false, ref projection);
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, (IntPtr)(data.Length * sizeof(float)),
            data, BufferUsageHint.DynamicDraw);
        GL.DrawArrays(primitive, 0, data.Length / 5);
        GL.BindVertexArray(0);
    }

    public void Rect(float x, float y, float w, float h, Rgb c, float angle = 0f)
    {
        var p = new Vector2[] {
            new(-.5f,-.5f), new(.5f,-.5f), new(.5f,.5f),
            new(-.5f,-.5f), new(.5f,.5f), new(-.5f,.5f)
        };
        Matrix4 model = Matrix4.CreateScale(w, h, 1f)
            * Matrix4.CreateRotationZ(angle)
            * Matrix4.CreateTranslation(x, y, 0);
        Draw(Pack(p, c), PrimitiveType.Triangles, model);
    }

    public void Circle(float x, float y, float r, Rgb c, int segments = 32)
    {
        var p = new List<Vector2> { Vector2.Zero };
        for (int i = 0; i <= segments; i++)
        {
            float a = MathHelper.TwoPi * i / segments;
            p.Add(new Vector2(MathF.Cos(a) * r, MathF.Sin(a) * r));
        }
        Draw(Pack(p, c), PrimitiveType.TriangleFan, Matrix4.CreateTranslation(x, y, 0));
    }

    public void Ellipse(float x, float y, float rx, float ry, Rgb c, int segments = 36)
    {
        var p = new List<Vector2> { Vector2.Zero };
        for (int i = 0; i <= segments; i++)
        {
            float a = MathHelper.TwoPi * i / segments;
            p.Add(new Vector2(MathF.Cos(a) * rx, MathF.Sin(a) * ry));
        }
        Draw(Pack(p, c), PrimitiveType.TriangleFan, Matrix4.CreateTranslation(x, y, 0));
    }

    public void Line(float x1, float y1, float x2, float y2, Rgb c, float width = 2f)
    {
        Draw(Pack(new[] { new Vector2(x1, y1), new Vector2(x2, y2) }, c),
            PrimitiveType.Lines, Matrix4.Identity);
        GL.LineWidth(width);
        GL.LineWidth(1f);
    }

    public void Triangle(float x, float y, float w, float h, Rgb c)
    {
        var p = new[] { new Vector2(0,h/2), new Vector2(-w/2,-h/2), new Vector2(w/2,-h/2) };
        Draw(Pack(p, c), PrimitiveType.Triangles, Matrix4.CreateTranslation(x, y, 0));
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteProgram(_program);
    }
}

public sealed class SmartCityGame : GameWindow
{
    private ShapeRenderer? g;
    private readonly List<Vehicle> cars = new();
    private bool paused, night, green = true, collision, pedestrianCrossing;
    private float signalTimer, cloudTime, walkerY = -3.55f, speedFactor = 1f;
    private float pedestrianCycle, averageSpeed, congestionLevel;
    private int totalPassed;

    private static readonly Rgb Road = new(.15f,.18f,.22f);
    private static readonly Rgb Lane = new(.95f,.83f,.55f);

    public SmartCityGame(GameWindowSettings gs, NativeWindowSettings ns) : base(gs, ns) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        g = new ShapeRenderer();
        GL.Viewport(0, 0, Size.X, Size.Y);
        cars.Add(new Vehicle(-12f,-5.05f,3.4f,new Rgb(.12f,.58f,.82f),0));
        cars.Add(new Vehicle(-5.8f,-6.25f,2.8f,new Rgb(.91f,.42f,.31f),1));
        cars.Add(new Vehicle(.4f,-5.05f,3.1f,new Rgb(.26f,.68f,.49f),0));
        Console.WriteLine($"OpenGL {GL.GetString(StringName.Version)}");
        Console.WriteLine("SPACE pause | LEFT/RIGHT speed | T traffic light | N day/night | R reset | ESC exit");
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        if (KeyboardState.IsKeyPressed(Keys.Escape)) { Close(); return; }
        if (KeyboardState.IsKeyPressed(Keys.Space)) paused = !paused;
        if (KeyboardState.IsKeyPressed(Keys.N)) night = !night;
        if (KeyboardState.IsKeyPressed(Keys.T)) green = !green;
        if (KeyboardState.IsKeyPressed(Keys.R)) Reset();
        if (KeyboardState.IsKeyPressed(Keys.Right)) speedFactor = MathF.Min(3f, speedFactor + .25f);
        if (KeyboardState.IsKeyPressed(Keys.Left)) speedFactor = MathF.Max(.25f, speedFactor - .25f);
        if (paused) return;

        float dt = (float)e.Time;
        cloudTime += dt * .35f;
        // A pedestrian periodically crosses at the marked crosswalk.
        pedestrianCycle += dt;
        pedestrianCrossing = pedestrianCycle >= 8f && pedestrianCycle < 12f;
        if (pedestrianCycle >= 12f) pedestrianCycle = 0f;
        walkerY = pedestrianCrossing
            ? -3.55f - ((pedestrianCycle - 8f) / 4f) * 3.8f
            : -3.55f;

        signalTimer += dt;
        if (signalTimer >= 7f) { signalTimer = 0; green = !green; }
        UpdateTraffic(dt);
    }

    private void UpdateTraffic(float dt)
    {
        collision = false;
        float speedSum = 0f;
        int movingCars = 0;
        foreach (var car in cars) car.Speed = car.BaseSpeed * speedFactor;

        // Basic same-lane collision avoidance and following distance.
        for (int i = 0; i < cars.Count; i++)
        for (int j = 0; j < cars.Count; j++)
        {
            if (i == j || cars[i].Lane != cars[j].Lane) continue;
            float gap = cars[j].X - cars[i].X;
            if (gap > 0 && gap < 2.7f)
            {
                cars[i].Speed = MathF.Min(cars[i].Speed, cars[j].Speed);
                if (gap < 1.45f) collision = true;
            }
        }

        foreach (var car in cars)
        {
            // Stop before the crossing while a pedestrian is on the road.
            if (pedestrianCrossing && car.X >= 3.2f && car.X < 6.0f)
                car.Speed = 0f;
            // Respect the traffic signal at the intersection.
            if (!green && car.X > 4f && car.X < 7f) car.Speed = 0f;

            car.X += car.Speed * dt;
            if (car.Speed > 0f) { speedSum += car.Speed; movingCars++; }
            if (car.X > 18f) { car.X = -18f; totalPassed++; }
        }

        averageSpeed = movingCars > 0 ? speedSum / movingCars : 0f;
        int stoppedCars = cars.Count(c => c.Speed <= 0.001f);
        congestionLevel = cars.Count > 0 ? (float)stoppedCars / cars.Count : 0f;
        Title = $"Smart City Traffic Simulator | Cars: {cars.Count} | Passed: {totalPassed} | Avg speed: {averageSpeed:0.0} | Congestion: {congestionLevel * 100:0}%";
    }

    private void Reset()
    {
        cars[0].X = -12f; cars[1].X = -5.8f; cars[2].X = .4f;
        speedFactor = 1f; green = true; signalTimer = 0; paused = false;
        totalPassed = 0; pedestrianCycle = 0f; pedestrianCrossing = false;
        walkerY = -3.55f;
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        if (g is null) return;
        if (night) GL.ClearColor(.035f, .075f, .15f, 1f);
        else GL.ClearColor(.58f, .78f, .91f, 1f);
        GL.Clear(ClearBufferMask.ColorBufferBit);
        DrawSky(); DrawBuildings(); DrawTrees(); DrawRoad(); DrawSignal();
        DrawCars(); DrawWalker(); DrawStreetLights(); DrawStatus(); DrawTrafficDashboard();
        SwapBuffers();
    }

    private void DrawSky()
    {
        if (night)
        {
            g!.Circle(-12,7,1f,new Rgb(.91f,.93f,.84f));
            for (int i=0;i<18;i++)
                g.Circle(-14.5f+(i*1.73f)%29f,4.5f+(i*2.17f)%4f,.045f,new Rgb(1f,.95f,.72f),10);
        }
        else g!.Circle(-12,7,1.15f,new Rgb(1f,.82f,.39f));

        Cloud(-7+(cloudTime%27f),6.1f);
        Cloud(3+(cloudTime*.7f%29f),7.1f);
        Cloud(12+(cloudTime*.5f%31f),5.8f);
    }

    private void Cloud(float x,float y)
    {
        Rgb c = night ? new Rgb(.31f,.40f,.52f) : new Rgb(.94f,.97f,.98f);
        g!.Ellipse(x,y,1.05f,.35f,c);
        g.Circle(x-.48f,y+.15f,.34f,c);
        g.Circle(x+.02f,y+.30f,.43f,c);
        g.Circle(x+.52f,y+.12f,.31f,c);
    }

    private void DrawBuildings()
    {
        float[] xs={-13.5f,-9f,-4.6f,0f,4.6f,9.2f,13.6f};
        float[] ws={3.4f,3.5f,3.2f,3.5f,3.4f,3.2f,3.4f};
        float[] hs={5f,6.2f,4.6f,6.8f,5.4f,6.3f,4.9f};
        Rgb[] colors={new(.30f,.47f,.57f),new(.40f,.56f,.63f),new(.27f,.39f,.52f),
            new(.48f,.58f,.61f),new(.34f,.50f,.60f),new(.43f,.52f,.59f)};
        for(int i=0;i<xs.Length;i++)
        {
            float y=-1f+hs[i]/2f;
            g!.Rect(xs[i],y,ws[i],hs[i],colors[i%colors.Length]);
            g.Rect(xs[i],y+hs[i]/2f-.12f,ws[i]+.12f,.22f,new Rgb(.20f,.34f,.43f));
            int cols=Math.Max(2,(int)(ws[i]/.72f)), rows=Math.Max(2,(int)(hs[i]/.9f));
            for(int r=0;r<rows;r++) for(int c=0;c<cols;c++)
            {
                float wx=xs[i]-ws[i]/2f+.42f+c*.68f, wy=-1f+.55f+r*.78f;
                Rgb win=night ? ((r+c)%3==0 ? new Rgb(1f,.83f,.43f) : new Rgb(.20f,.34f,.43f))
                    : new Rgb(.72f,.85f,.88f);
                g.Rect(wx,wy,.27f,.36f,win);
            }
        }
        g!.Rect(0,-3.15f,32,.45f,night?new Rgb(.08f,.23f,.19f):new Rgb(.30f,.61f,.39f));
    }

    private void DrawTrees()
    {
        for(int i=0;i<8;i++)
        {
            float x=-14+i*4f;
            g!.Rect(x,-2.65f,.18f,.8f,new Rgb(.38f,.25f,.16f));
            Rgb leaf=night?new Rgb(.08f,.31f,.27f):new Rgb(.17f,.48f,.31f);
            g.Circle(x,-2.05f,.62f,leaf); g.Circle(x-.35f,-2.2f,.42f,leaf); g.Circle(x+.34f,-2.2f,.42f,leaf);
        }
    }

    private void DrawRoad()
    {
        g!.Rect(0,-5.65f,32,3f,Road);
        g.Rect(0,-4.08f,32,.18f,new Rgb(.70f,.72f,.73f));
        g.Rect(0,-7.22f,32,.18f,new Rgb(.70f,.72f,.73f));
        for(int i=0;i<12;i++) g.Rect(-15+i*2.8f,-5.65f,1.45f,.07f,Lane);
        for(int i=0;i<6;i++) g.Rect(6+i*.38f,-5.65f,.18f,2.25f,new Rgb(.88f,.90f,.89f));
    }

    private void DrawSignal()
    {
        g!.Rect(8.1f,-3.2f,.18f,2.1f,new Rgb(.28f,.31f,.34f));
        g.Rect(8.1f,-2.05f,.75f,1.45f,new Rgb(.12f,.15f,.18f));
        g.Circle(8.1f,-1.55f,.20f,green?new Rgb(.24f,.30f,.27f):new Rgb(.91f,.22f,.19f));
        g.Circle(8.1f,-2.05f,.20f,new Rgb(.92f,.70f,.20f));
        g.Circle(8.1f,-2.55f,.20f,green?new Rgb(.18f,.83f,.48f):new Rgb(.20f,.31f,.25f));
    }

    private void DrawCars()
    {
        foreach(var car in cars)
        {
            g!.Rect(car.X,car.Y,1.75f,.58f,car.Color);
            g.Rect(car.X-.1f,car.Y+.31f,.92f,.38f,new Rgb(.66f,.83f,.88f));
            g.Circle(car.X-.52f,car.Y-.30f,.19f,new Rgb(.10f,.12f,.15f));
            g.Circle(car.X+.52f,car.Y-.30f,.19f,new Rgb(.10f,.12f,.15f));
            g.Circle(car.X-.52f,car.Y-.30f,.08f,new Rgb(.65f,.70f,.72f));
            g.Circle(car.X+.52f,car.Y-.30f,.08f,new Rgb(.65f,.70f,.72f));
        }
    }

    private void DrawWalker()
    {
        const float x = 7.1f;
        g!.Circle(x,walkerY,.18f,new Rgb(.88f,.67f,.50f));
        g.Rect(x,walkerY-.33f,.22f,.48f,new Rgb(.44f,.36f,.72f));
        g.Line(x-.18f,walkerY-.47f,x-.30f,walkerY-.65f,new Rgb(.12f,.15f,.18f));
        g.Line(x+.18f,walkerY-.47f,x+.30f,walkerY-.65f,new Rgb(.12f,.15f,.18f));
    }

    private void DrawStreetLights()
    {
        for(int i=0;i<5;i++)
        {
            float x=-12+i*6f;
            g!.Rect(x,-3f,.10f,1.25f,new Rgb(.27f,.31f,.34f));
            g.Ellipse(x,-2.35f,.35f,.12f,night?new Rgb(1f,.82f,.42f):new Rgb(.92f,.94f,.84f));
        }
    }

    private void DrawStatus()
    {
        g!.Rect(-11.9f,8f,7.2f,.75f,night?new Rgb(.10f,.16f,.25f):new Rgb(.88f,.94f,.95f));
        g.Circle(-15f,8f,.16f,paused?new Rgb(.94f,.68f,.24f):new Rgb(.20f,.72f,.48f));
        int bars=(int)MathF.Round(speedFactor*3f);
        for(int i=0;i<9;i++)
            g.Rect(-13.9f+i*.42f,8f,.27f,.25f,i<bars?new Rgb(.20f,.68f,.54f):new Rgb(.45f,.53f,.58f));
        if(collision) g.Circle(14.8f,8f,.22f,new Rgb(.94f,.20f,.16f));
    }

    /// <summary>Compact live dashboard; numeric statistics are also shown in the window title.</summary>
    private void DrawTrafficDashboard()
    {
        // Panel background and three live indicators: vehicle count, average speed, congestion.
        g!.Rect(10.9f,7.35f,9.2f,2.15f,night ? new Rgb(.10f,.16f,.25f) : new Rgb(.88f,.93f,.95f));

        // Vehicle-count indicator (one small car marker per vehicle).
        for (int i = 0; i < cars.Count; i++)
            g.Rect(7.25f + i * .55f,8.0f,.38f,.18f,cars[i].Color);

        // Average-speed bar, normalized to the maximum simulation speed.
        float speedRatio = MathHelper.Clamp(averageSpeed / 9f, 0f, 1f);
        g.Rect(10.9f,7.35f,5.8f * speedRatio,.16f,new Rgb(.20f,.65f,.48f));

        // Congestion bar grows as more vehicles are stopped.
        g.Rect(10.9f,6.95f,5.8f * MathHelper.Clamp(congestionLevel,0f,1f),.16f,
            congestionLevel > .5f ? new Rgb(.90f,.25f,.18f) : new Rgb(.91f,.68f,.22f));

        // Pedestrian-crossing status indicator.
        g.Circle(14.8f,7.85f,.16f,pedestrianCrossing ? new Rgb(.20f,.82f,.48f) : new Rgb(.45f,.52f,.56f));
    }

    protected override void OnUnload()
    {
        g?.Dispose();
        base.OnUnload();
    }
}
