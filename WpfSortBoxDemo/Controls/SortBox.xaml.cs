using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace WpfSortBoxDemo.Controls
{
    public partial class SortBox : UserControl
    {
        private Window? _ownerWindow;
        private INotifyCollectionChanged? _notifyCollectionChanged;

        public SortBox()
        {
            InitializeComponent();

            if (ItemsSource == null)
            {
                ItemsSource = new ObservableCollection<SortOption>
                {
                    new SortOption
                    {
                        Type = SortType.Latest,
                        Text = "최신순",
                        IconGeometry = SortIconGeometries.ArrowDown,
                        UseAccentWhenSelected = true
                    },
                    new SortOption
                    {
                        Type = SortType.Popular,
                        Text = "인기순",
                        IconGeometry = SortIconGeometries.Star,
                        UseAccentWhenSelected = false
                    },
                    new SortOption
                    {
                        Type = SortType.Recommended,
                        Text = "추천순",
                        IconGeometry = SortIconGeometries.Check,
                        UseAccentWhenSelected = false
                    }
                };
            }

            Loaded += SortBox_Loaded;
            Unloaded += SortBox_Unloaded;
            PreviewKeyDown += SortBox_PreviewKeyDown;
        }

        public static readonly DependencyProperty BoxWidthProperty =
            DependencyProperty.Register(
                nameof(BoxWidth),
                typeof(double),
                typeof(SortBox),
                new PropertyMetadata(160d));

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(
                nameof(IsExpanded),
                typeof(bool),
                typeof(SortBox),
                new PropertyMetadata(false, OnIsExpandedChanged));

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(
                nameof(ItemsSource),
                typeof(IEnumerable),
                typeof(SortBox),
                new PropertyMetadata(null, OnItemsSourceChanged));

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(
                nameof(SelectedItem),
                typeof(SortOption),
                typeof(SortBox),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnSelectedItemChanged));

        public static readonly DependencyProperty SelectedSortProperty =
            DependencyProperty.Register(
                nameof(SelectedSort),
                typeof(SortType),
                typeof(SortBox),
                new FrameworkPropertyMetadata(
                    SortType.Latest,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnSelectedSortChanged));

        public static readonly DependencyProperty HeaderTextProperty =
            DependencyProperty.Register(
                nameof(HeaderText),
                typeof(string),
                typeof(SortBox),
                new PropertyMetadata("최신순"));

        public static readonly DependencyProperty HeaderIconGeometryProperty =
            DependencyProperty.Register(
                nameof(HeaderIconGeometry),
                typeof(Geometry),
                typeof(SortBox),
                new PropertyMetadata(null));

        public static readonly RoutedEvent SelectedSortChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(SelectedSortChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(SortBox));

        public event RoutedEventHandler SelectedSortChanged
        {
            add => AddHandler(SelectedSortChangedEvent, value);
            remove => RemoveHandler(SelectedSortChangedEvent, value);
        }

        public double BoxWidth
        {
            get => (double)GetValue(BoxWidthProperty);
            set => SetValue(BoxWidthProperty, value);
        }

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, value);
        }

        public IEnumerable ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public SortOption? SelectedItem
        {
            get => (SortOption?)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        public SortType SelectedSort
        {
            get => (SortType)GetValue(SelectedSortProperty);
            set => SetValue(SelectedSortProperty, value);
        }

        public string HeaderText
        {
            get => (string)GetValue(HeaderTextProperty);
            private set => SetValue(HeaderTextProperty, value);
        }

        public Geometry? HeaderIconGeometry
        {
            get => (Geometry?)GetValue(HeaderIconGeometryProperty);
            private set => SetValue(HeaderIconGeometryProperty, value);
        }

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not SortBox control)
                return;

            control.DetachCollectionChanged();
            control.AttachCollectionChanged(e.NewValue);
            control.SyncSelectionFromCurrentState();
        }

        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not SortBox control)
                return;

            if (e.NewValue is SortOption option)
            {
                if (!Equals(control.SelectedSort, option.Type))
                {
                    control.SetCurrentValue(SelectedSortProperty, option.Type);
                    return;
                }

                control.ApplyHeaderFromOption(option);
                control.RaiseEvent(new RoutedEventArgs(SelectedSortChangedEvent));
            }
            else
            {
                control.SyncSelectionFromCurrentState();
            }
        }

        private static void OnSelectedSortChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not SortBox control)
                return;

            control.SyncSelectionFromCurrentState();
        }

        private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not SortBox control)
                return;

            control.PlayExpandAnimation((bool)e.NewValue);
        }

        private void SortBox_Loaded(object sender, RoutedEventArgs e)
        {
            _ownerWindow = Window.GetWindow(this);
            if (_ownerWindow != null)
                _ownerWindow.PreviewMouseDown += OwnerWindow_PreviewMouseDown;

            SyncSelectionFromCurrentState();
        }

        private void SortBox_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_ownerWindow != null)
                _ownerWindow.PreviewMouseDown -= OwnerWindow_PreviewMouseDown;

            DetachCollectionChanged();
        }

        private void AttachCollectionChanged(object? source)
        {
            _notifyCollectionChanged = source as INotifyCollectionChanged;
            if (_notifyCollectionChanged != null)
                _notifyCollectionChanged.CollectionChanged += ItemsSource_CollectionChanged;
        }

        private void DetachCollectionChanged()
        {
            if (_notifyCollectionChanged != null)
                _notifyCollectionChanged.CollectionChanged -= ItemsSource_CollectionChanged;

            _notifyCollectionChanged = null;
        }

        private void ItemsSource_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            SyncSelectionFromCurrentState();
        }

        private void SyncSelectionFromCurrentState()
        {
            var options = GetOptions();
            if (options.Count == 0)
            {
                SelectedItem = null;
                HeaderText = string.Empty;
                HeaderIconGeometry = null;
                return;
            }

            if (SelectedItem != null && options.Contains(SelectedItem))
            {
                if (!Equals(SelectedSort, SelectedItem.Type))
                {
                    SetCurrentValue(SelectedSortProperty, SelectedItem.Type);
                    return;
                }

                ApplyHeaderFromOption(SelectedItem);
                UpdateListBoxSelection(SelectedItem);
                RaiseEvent(new RoutedEventArgs(SelectedSortChangedEvent));
                return;
            }

            var matched = options.FirstOrDefault(x => x.Type == SelectedSort) ?? options.First();
            if (!Equals(SelectedItem, matched))
            {
                SetCurrentValue(SelectedItemProperty, matched);
                return;
            }

            ApplyHeaderFromOption(matched);
            UpdateListBoxSelection(matched);
            RaiseEvent(new RoutedEventArgs(SelectedSortChangedEvent));
        }

        private void ApplyHeaderFromOption(SortOption option)
        {
            HeaderText = option.Text;
            HeaderIconGeometry = option.IconGeometry;
        }

        private void UpdateListBoxSelection(SortOption option)
        {
            if (OptionsListBox != null && !Equals(OptionsListBox.SelectedItem, option))
                OptionsListBox.SelectedItem = option;
        }

        private System.Collections.Generic.List<SortOption> GetOptions()
        {
            return ItemsSource?.OfType<SortOption>().ToList()
                   ?? new System.Collections.Generic.List<SortOption>();
        }

        private void HeaderButton_Click(object sender, RoutedEventArgs e)
        {
            Focus();
            IsExpanded = !IsExpanded;

            if (IsExpanded && SelectedItem != null)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    OptionsListBox.SelectedItem = SelectedItem;
                    if (OptionsListBox.ItemContainerGenerator.ContainerFromItem(SelectedItem) is ListBoxItem item)
                    {
                        item.Focus();
                    }
                }), System.Windows.Threading.DispatcherPriority.Background);
            }
        }

        private void OptionButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is SortOption option)
            {
                SetCurrentValue(SelectedItemProperty, option);
                SetCurrentValue(SelectedSortProperty, option.Type);
                IsExpanded = false;
                Focus();
            }
        }

        private void OwnerWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!IsExpanded)
                return;

            var source = e.OriginalSource as DependencyObject;
            if (source == null || !IsDescendantOfThisControl(source))
                IsExpanded = false;
        }

        private bool IsDescendantOfThisControl(DependencyObject current)
        {
            while (current != null)
            {
                if (ReferenceEquals(current, this))
                    return true;

                current = VisualTreeHelper.GetParent(current);
            }

            return false;
        }

        private void SortBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && IsExpanded)
            {
                IsExpanded = false;
                e.Handled = true;
                return;
            }

            if ((e.Key == Key.Enter || e.Key == Key.Space) && !IsExpanded)
            {
                IsExpanded = true;
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Down && !IsExpanded)
            {
                IsExpanded = true;
                e.Handled = true;
                return;
            }

            if (!IsExpanded)
                return;

            var options = GetOptions();
            if (options.Count == 0)
                return;

            int currentIndex = SelectedItem == null ? -1 : options.IndexOf(SelectedItem);

            if (e.Key == Key.Down)
            {
                int nextIndex = currentIndex < options.Count - 1 ? currentIndex + 1 : options.Count - 1;
                SelectByIndex(options, nextIndex);
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                int prevIndex = currentIndex > 0 ? currentIndex - 1 : 0;
                SelectByIndex(options, prevIndex);
                e.Handled = true;
            }
            else if (e.Key == Key.Enter)
            {
                IsExpanded = false;
                e.Handled = true;
            }
        }

        private void SelectByIndex(System.Collections.Generic.IReadOnlyList<SortOption> options, int index)
        {
            if (index < 0 || index >= options.Count)
                return;

            var option = options[index];
            SetCurrentValue(SelectedItemProperty, option);
            SetCurrentValue(SelectedSortProperty, option.Type);

            Dispatcher.BeginInvoke(new Action(() =>
            {
                OptionsListBox.SelectedItem = option;
                OptionsListBox.ScrollIntoView(option);

                if (OptionsListBox.ItemContainerGenerator.ContainerFromItem(option) is ListBoxItem item)
                    item.Focus();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void PlayExpandAnimation(bool expand)
        {
            if (OptionsContainer.RenderTransform is not ScaleTransform scaleTransform)
                return;

            var duration = TimeSpan.FromMilliseconds(180);

            if (expand)
            {
                OptionsContainer.Visibility = Visibility.Visible;

                var scaleAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = duration,
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                };

                var opacityAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = duration
                };

                scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
                OptionsContainer.BeginAnimation(OpacityProperty, opacityAnimation);
            }
            else
            {
                var scaleAnimation = new DoubleAnimation
                {
                    From = scaleTransform.ScaleY,
                    To = 0,
                    Duration = duration,
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
                };

                var opacityAnimation = new DoubleAnimation
                {
                    From = OptionsContainer.Opacity,
                    To = 0,
                    Duration = duration
                };

                scaleAnimation.Completed += (_, _) =>
                {
                    OptionsContainer.Visibility = Visibility.Collapsed;
                };

                scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
                OptionsContainer.BeginAnimation(OpacityProperty, opacityAnimation);
            }
        }
    }
}
