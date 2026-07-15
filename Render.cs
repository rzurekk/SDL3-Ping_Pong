using SDL3;
using static SDL3.SDL;
using Performance.FPS_Counter;
using System.Diagnostics;

namespace Rendering;

public static class Rendering
{
    //Main Loop method
    public static void RenderLoopRun(nint renderer, nint window)
    {
        var loop = true;
        var playerTouched = false;

        //Randomizing ball movement
        Random rnd = new Random();
        int directionIndex = rnd.Next(1, 10);

        FRect player = new FRect
        {
            X = 300,
            Y = 500,
            H = 20,
            W = 100
        };

        FRect ball = new FRect
        {
            X = 280,
            Y = 280,
            H = 20,
            W = 20
        };

        var startCounter = SDL.GetPerformanceCounter();
        var frequency = SDL.GetPerformanceFrequency();
        var fpsCounter = new FPSCounter();

        while(loop)
        {
            const float speed = 5000f;
            const float ballSpeed = 3000f;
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
            Update(ref player, speed, deltaTime, window);
            MoveBall(ref ball, ref player, ref playerTouched, ballSpeed, directionIndex,deltaTime, window);

            SetRenderDrawColor(renderer, 255, 255, 200, 255); //Background colour 
            RenderClear(renderer);

            SetRenderDrawColor(renderer, 255, 0, 0, 255);
            RenderFillRect(renderer, player);

            SetRenderDrawColor(renderer, 0, 255, 0, 255);
            RenderFillRect(renderer, ball);

            RenderPresent(renderer);
        }
    }

    public static void Update(ref FRect player, float speed, float DeltaTime, nint window)
    {
        GetWindowSize(window, out int winW, out int winH);
        var keyboard = GetKeyboardState(out _);

        if(keyboard[(int)Scancode.A])
        {
            player.X -= speed*DeltaTime;
        }
        if(keyboard[(int)Scancode.D])
        {
            player.X += speed*DeltaTime;
        }

        player.X = Math.Clamp(player.X, 0, winH-player.W);
    }

    public static void MoveBall (ref FRect ball, ref FRect player, ref bool playerTouched, float ballSpeed, int directionIndex, float DeltaTime, nint window)
    {
        GetWindowSize(window, out int winW, out int winH);

        if(!playerTouched)
        {
                //Start Moving ball
            if(directionIndex % 2 == 0)
            {
                ball.X -= ballSpeed*DeltaTime/2;
            }
            else
            {
                ball.X += ballSpeed*DeltaTime/2;
            }
            ball.Y += ballSpeed*DeltaTime;
            //If ball touch the player
            if(ball.Y == player.Y && ball.X >= player.X && ball.X <= (player.X+player.W))
            {
                playerTouched = !playerTouched;
            }

            ball.Y = Math.Clamp(ball.Y, 0, winH-ball.H);
            ball.X = Math.Clamp(ball.X, 0, winW-ball.W);
        }
    }

}