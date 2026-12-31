using Microsoft.Xna.Framework;
using System;

namespace Content.Components;

partial class FpsCounter
{
    private int _frameCount;
    private double _elapsedTime;
    public double UpdateInterval { get; set; } = 0.25; // Update interval in seconds
    public int FramesPerSecond { get; private set; }

    partial void CustomInitialize()
    {

    }

    public void Update(GameTime gameTime)
    {
        _elapsedTime += gameTime.ElapsedGameTime.TotalSeconds;

        if (_elapsedTime >= UpdateInterval)
        {
            FramesPerSecond = (int)Math.Round(_frameCount / _elapsedTime);
            _frameCount = 0;
            _elapsedTime -= UpdateInterval; // Preserves leftover fractional time
        }
    }

    public void Draw(GameTime gameTime)
    {
        _frameCount++;
        FpsText.Text = FramesPerSecond.ToString();
    }
}
