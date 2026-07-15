using System.Diagnostics;
using SDL3;
using static SDL3.SDL;
using Performance.FPS_Counter;
using static Rendering.Rendering;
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

        //Runing Program
        RenderLoopRun(renderer, window);

        //Safely Destroying renderer and window - Quiting program
        DestroyWindow(window);
        DestroyRenderer(renderer);
        SDL.Quit();
    }
}