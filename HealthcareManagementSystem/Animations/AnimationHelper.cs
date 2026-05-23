using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using System.Windows;

namespace HealthcareManagementSystem.Animations
{
    public static class AnimationHelper
    {
        public static void FadeIn(UIElement element, double duration = 0.5)
        {
            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(duration)
            };
            element.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public static void FadeOut(UIElement element, double duration = 0.5)
        {
            var animation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromSeconds(duration)
            };
            element.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public static void SlideIn(UIElement element, double from, double to, double duration = 0.5)
        {
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(duration)
            };
            element.RenderTransform = new System.Windows.Media.TranslateTransform();
            element.RenderTransform.BeginAnimation(
                System.Windows.Media.TranslateTransform.YProperty, animation);
        }
    }
}

