using Gum.GueDeriving;
using Microsoft.Xna.Framework;
using System;

namespace Content.Components.TitleScreen;

partial class TitleText
{
    private const float _waveTime = 2.0f;
    private const float _waveAmplitude = 5f;
    private TextRuntime[] _textArray;

    partial void CustomInitialize()
    {
        _textArray = new[] { TitleText1, TitleText2, TitleText3, TitleText4, TitleText5, TitleText6, TitleText7, TitleText8 };
    }

    public void Update(GameTime gameTime)
    {
        float time = (float)gameTime.TotalGameTime.TotalSeconds;
        for (int i = 0; i < _textArray.Length; i++)
        {
            var text = _textArray[i];
            text.Y = (float)(_waveAmplitude * Math.Sin(
                    (gameTime.TotalGameTime.TotalSeconds + i * 0.2) * Math.PI * 2 / _waveTime));
        }
    }
}
