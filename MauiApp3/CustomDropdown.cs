using System.Collections.ObjectModel;

namespace MauiApp3;

public class CustomDropdown : ContentView
{
	private Frame _containerFrame;
	private Grid _mainGrid;
	private Label _selectedLabel;
	private Image _directionArrow;
	private Frame _dropdownFrame;
	private CollectionView _itemsCollectionView;
	private bool _isExpanded = false;

	public static readonly BindableProperty ItemsSourceProperty =
		BindableProperty.Create(nameof(ItemsSource), typeof(ObservableCollection<DropdownItem>), typeof(CustomDropdown), null, propertyChanged: OnItemsSourceChanged);

	public static readonly BindableProperty SelectedItemProperty =
		BindableProperty.Create(nameof(SelectedItem), typeof(DropdownItem), typeof(CustomDropdown), null, propertyChanged: OnSelectedItemChanged);

	public ObservableCollection<DropdownItem> ItemsSource
	{
		get => (ObservableCollection<DropdownItem>)GetValue(ItemsSourceProperty);
		set => SetValue(ItemsSourceProperty, value);
	}

	public DropdownItem SelectedItem
	{
		get => (DropdownItem)GetValue(SelectedItemProperty);
		set => SetValue(SelectedItemProperty, value);
	}

	public event EventHandler<DropdownItem> SelectionChanged;

	public CustomDropdown()
	{
		DrawUI();
	}

	private void DrawUI()
	{
		_mainGrid = new Grid
		{
			RowDefinitions =
				{
					new RowDefinition { Height = GridLength.Auto },
					new RowDefinition { Height = GridLength.Auto }
				}
		};

		_containerFrame = new Frame
		{
			BackgroundColor = Color.FromArgb("#4F6FED"),
			CornerRadius = 25,
			Padding = new Thickness(20, 12),
			HasShadow = false,
			HeightRequest = 50,
			WidthRequest = 250,
			HorizontalOptions = LayoutOptions.Start
		};

		var buttonGrid = new Grid
		{
			ColumnDefinitions =
				{
					new ColumnDefinition { Width = GridLength.Star },
					new ColumnDefinition { Width = GridLength.Auto }
				}
		};

		_selectedLabel = new Label
		{
			Text = "Select Service Type",
			TextColor = Colors.White,
			FontSize = 16,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.Start
		};

		_directionArrow = new Image
		{
			Source = CreateChevronImageSource(),
			WidthRequest = 20,
			HeightRequest = 20,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End
		};

		buttonGrid.Add(_selectedLabel, 0, 0);
		buttonGrid.Add(_directionArrow, 1, 0);
		_containerFrame.Content = buttonGrid;

		var tapGesture = new TapGestureRecognizer();
		tapGesture.Tapped += OnDropdownTapped;
		_containerFrame.GestureRecognizers.Add(tapGesture);

		_dropdownFrame = new Frame
		{
			BackgroundColor = Colors.White,
			CornerRadius = 15,
			Padding = new Thickness(0),
			HasShadow = true,
			IsVisible = false,
			Margin = new Thickness(0, 5, 0, 0)
		};

		var dropdownContent = new VerticalStackLayout
		{
			Spacing = 0
		};

		var searchEntry = new Entry
		{
			Placeholder = "Search",
			PlaceholderColor = Color.FromArgb("#999999"),
			BackgroundColor = Color.FromArgb("#F5F5F5"),
			Margin = new Thickness(10, 10, 10, 5),
			HeightRequest = 40
		};
		searchEntry.TextChanged += OnSearchTextChanged;
		dropdownContent.Add(searchEntry);

		_itemsCollectionView = new CollectionView
		{
			SelectionMode = SelectionMode.Single,
			HeightRequest = 300,
			ItemTemplate = new DataTemplate(() =>
			{
				var grid = new Grid
				{
					Padding = new Thickness(15, 12),
					ColumnDefinitions =
						{
							new ColumnDefinition { Width = GridLength.Star },
							new ColumnDefinition { Width = GridLength.Auto }
						},
					BackgroundColor = Colors.Transparent
				};

				// iOS hack to make tappable
				grid.InputTransparent = false;

				var label = new Label
				{
					FontSize = 16,
					TextColor = Colors.Black,
					VerticalOptions = LayoutOptions.Center,
					InputTransparent = true // More iOS...
				};
				label.SetBinding(Label.TextProperty, nameof(DropdownItem.Text));

				var checkImage = new Image
				{
					Source = "checkmark.png",
					WidthRequest = 20,
					HeightRequest = 20,
					VerticalOptions = LayoutOptions.Center,
					IsVisible = false,
					InputTransparent = true 
				};
				checkImage.SetBinding(Image.IsVisibleProperty, nameof(DropdownItem.IsSelected));

				grid.Add(label, 0, 0);
				grid.Add(checkImage, 1, 0);

				return grid;
			})
		};
		_itemsCollectionView.SelectionChanged += OnItemSelected;

		dropdownContent.Add(_itemsCollectionView);
		_dropdownFrame.Content = dropdownContent;

		_mainGrid.Add(_containerFrame, 0, 0);
		_mainGrid.Add(_dropdownFrame, 0, 1);

		Content = _mainGrid;
	}

	private ImageSource CreateChevronImageSource()
	{
		// Removed custom image from prior code, using something generic for this
		return ImageSource.FromUri(new Uri("https://img.icons8.com/ios-filled/50/ffffff/expand-arrow.png"));
	}

	private void OnDropdownTapped(object sender, EventArgs e)
	{
		_isExpanded = !_isExpanded;
		_dropdownFrame.IsVisible = _isExpanded;

		_directionArrow.RotateTo(_isExpanded ? 180 : 0, 200, Easing.CubicInOut);
	}

	private void OnItemSelected(object sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.FirstOrDefault() is DropdownItem selectedItem)
		{
			foreach (var item in ItemsSource)
				item.IsSelected = item == selectedItem;

			SelectedItem = selectedItem;
			_selectedLabel.Text = selectedItem.Text;

			_isExpanded = false;
			_dropdownFrame.IsVisible = false;
			_directionArrow.RotateTo(0, 200, Easing.CubicInOut);

			SelectionChanged?.Invoke(this, selectedItem);
		}
	}

	private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
	{
		// The original code hit an endpoint...

		if (ItemsSource == null) 
			return;

		var searchText = e.NewTextValue?.ToLower() ?? string.Empty;

		if (string.IsNullOrWhiteSpace(searchText))
		{
			_itemsCollectionView.ItemsSource = ItemsSource;
		}
		else
		{
			var filtered = ItemsSource.Where(item => item.Text.ToLower().Contains(searchText)).ToList();
			_itemsCollectionView.ItemsSource = filtered;
		}
	}

	private static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		var control = (CustomDropdown)bindable;
		control._itemsCollectionView.ItemsSource = newValue as ObservableCollection<DropdownItem>;
	}

	private static void OnSelectedItemChanged(BindableObject bindable, object oldValue, object newValue)
	{
		var control = (CustomDropdown)bindable;

		if (newValue is DropdownItem item)
			control._selectedLabel.Text = item.Text;
	}
}