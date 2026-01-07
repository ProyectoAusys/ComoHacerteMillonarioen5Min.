using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using SkiaSharp.Skottie;

using SkiaAnimation = SkiaSharp.Skottie.Animation;

namespace PROYECTOBURRITOS.Controls
{
    public class SkiaLottieView : SKCanvasView
    {
        private SkiaAnimation _animation;
        private double _progressSeconds;

        public static readonly BindableProperty SourceProperty =
            BindableProperty.Create(
                nameof(Source),
                typeof(string),
                typeof(SkiaLottieView),
                default(string),
                propertyChanged: OnSourceChanged);

        public string Source
        {
            get => (string)GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }

        public SkiaLottieView()
        {
            Device.StartTimer(TimeSpan.FromMilliseconds(16), () =>
            {
                _progressSeconds += 0.016; // ~60 FPS
                InvalidateSurface();
                return true;
            });
        }

        protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
        {
            base.OnPaintSurface(e);

            if (_animation == null)
                return;

            var canvas = e.Surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            var bounds = new SKRect(0, 0, e.Info.Width, e.Info.Height);

            float duration = (float)_animation.Duration.TotalSeconds;
            if (duration <= 0)
                return;

            float currentTime = (float)(_progressSeconds % duration);

            _animation.SeekFrameTime(currentTime);
            _animation.Render(canvas, bounds);
        }


        private static async void OnSourceChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var view = (SkiaLottieView)bindable;

            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("loading.json");
                using var managed = new SKManagedStream(stream);

                view._animation = SkiaAnimation.Create(managed);
                view._progressSeconds = 0;
                view.InvalidateSurface();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR LOADING JSON: " + ex.Message);
            }
        }

    }
}
