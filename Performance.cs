using SDL3;

namespace Performance.FPS_Counter;

public class FPSCounter
{
    private ulong _lastTime = SDL.GetPerformanceCounter();
    private int _frameCount;
    private double _fps;

    public void UpdateFPS()
    {
        _frameCount++;
        var currentTime = SDL.GetPerformanceCounter();
        var elapsedTime = (currentTime - _lastTime) / (double)SDL.GetPerformanceFrequency();

        if(!(elapsedTime >= 0.1)) {return;}

        _fps = _frameCount / elapsedTime;
        _frameCount = 0;
        _lastTime = currentTime;

    }
    public double FPS => _fps;
}