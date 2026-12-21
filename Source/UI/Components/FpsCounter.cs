using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Content.Components;

partial class FpsCounter
{
    private FramesPerSecondCounter _fps = null!;

    partial void CustomInitialize()
    {
        _fps = new FramesPerSecondCounter();
    }

    public void Update(GameTime gameTime)
    {
        _fps.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        _fps.Draw(gameTime);
        FpsText.Text = _fps.FramesPerSecond.ToString();
    }
}
