using System;
using System.Windows;
using System.Windows.Controls;

namespace Project.Helpers
{
    public static class WebBrowserHelper
    {
        public static readonly DependencyProperty BindableSourceProperty =
            DependencyProperty.RegisterAttached("BindableSource", typeof(Uri), typeof(WebBrowserHelper), new UIPropertyMetadata(null, OnBindableSourceChanged));

        public static Uri GetBindableSource(DependencyObject obj)
        {
            return (Uri)obj.GetValue(BindableSourceProperty);
        }

        public static void SetBindableSource(DependencyObject obj, Uri value)
        {
            obj.SetValue(BindableSourceProperty, value);
        }

        private static void OnBindableSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WebBrowser browser && e.NewValue is Uri uri)
            {
                browser.Source = uri;
            }
        }
    }
}
