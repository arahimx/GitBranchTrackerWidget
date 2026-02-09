using System.Windows;

namespace GitBranchTrackerWidget
{
    public static class WindowDraggableBehavior
    {
        public static readonly DependencyProperty IsDraggableProperty =
            DependencyProperty.RegisterAttached(
                "IsDraggable",
                typeof(bool),
                typeof(WindowDraggableBehavior),
                new PropertyMetadata(false, OnIsDraggableChanged));

        public static void SetIsDraggable(UIElement element, bool value) => element.SetValue(IsDraggableProperty, value);
        public static bool GetIsDraggable(UIElement element) => (bool)element.GetValue(IsDraggableProperty);

        private static void OnIsDraggableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                if ((bool)e.NewValue)
                {
                    element.MouseLeftButtonDown += (s, ev) =>
                    {
                        Window window = Window.GetWindow(element);
                        window?.DragMove();
                    };
                }
            }
        }
    }
}
