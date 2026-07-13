using System.Diagnostics;
using SDL3;
using static SDL3.SDL;
using Performance.FPS_Counter;
internal class Program
{
    //Window Size
    private static int windowWidth = 600;
    private static int windowHeight = 600;

    [STAThread]
    private static void Main(string[] args)
    {
        //Handling Errors
        if(!SDL.Init(InitFlags.Video))
        {
            LogError(LogCategory.Error, $"SDL could not initialize: {SDL.GetError} ");
            return;
        }
        if(!SDL.CreateWindowAndRenderer("PING PONG", windowWidth, windowHeight, 0, out nint window, out nint renderer))
        {
            LogError(LogCategory.Error, $"SDL could not initialize window or render: {SDL.GetError}");
            return;
        }
        RenderLoopRun(renderer);

        DestroyWindow(window);
        DestroyRenderer(renderer);
        SDL.Quit();
        

    }
    //Main Loop method
    public static void RenderLoopRun(nint renderer)
    {
        var loop = true;

        FRect player = new FRect
            {
                X = 300,
                Y = 500,
                H = 20,
                W = 50
            };
        var startCounter = SDL.GetPerformanceCounter();
        var frequency = SDL.GetPerformanceFrequency();
        var fpsCounter = new FPSCounter();

        while(loop)
        {
            const float speed = 5000f;
            Stopwatch stopwatch = Stopwatch.StartNew();
            double previousTime = stopwatch.Elapsed.TotalSeconds;
            while(SDL.PollEvent(out var e))
            {
                if((SDL.EventType)e.Type == SDL.EventType.Quit)
                {
                    loop = false;
                }
            }
            double currentTime = stopwatch.Elapsed.TotalSeconds;
            float deltaTime = (float)(currentTime-previousTime);
            previousTime = currentTime;

            var currentCounter = SDL.GetPerformanceCounter();
            var elapsed = (currentCounter - startCounter) / (double)frequency;
            fpsCounter.UpdateFPS();
            Update(ref player, speed, deltaTime);
            Render(renderer, player);
        }
    }
    //Render function
    public static void Render(nint renderer,SDL.FRect shape)
    {

        SetRenderDrawColor(renderer, 255, 255, 200, 255);
        RenderClear(renderer);

        SetRenderDrawColor(renderer, 255, 0, 0, 255);
        RenderFillRect(renderer, shape);

        RenderPresent(renderer);
    }

    public static void Update(ref FRect player, float speed, float DeltaTime)
    {
       var keyboard = GetKeyboardState(out _);

       if(keyboard[(int)Scancode.A])
        {
            player.X -= speed*DeltaTime;
        }
        if(keyboard[(int)Scancode.D])
        {
            player.X += speed*DeltaTime;
        }

        player.X = Math.Clamp(player.X, 0, windowWidth-player.W);
    }
}