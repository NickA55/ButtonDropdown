using System.Collections.ObjectModel;

namespace MauiApp3;

public partial class MainPage : ContentPage
{
	public ObservableCollection<DropdownItem> ServiceTypes { get; set; }
	public MainPage()
	{
		InitializeComponent();

		ServiceTypes = new ObservableCollection<DropdownItem>
		{
			new DropdownItem { Text = "All Service Types" },
			new DropdownItem { Text = "Northwest Campus (Main)", IsSelected = true },
			new DropdownItem { Text = "Downtown Campus" },
			new DropdownItem { Text = "East Campus (Satellite)" },
			new DropdownItem { Text = "South Campus" },
			new DropdownItem { Text = "West Campus" }
		};

		BindingContext = this;
	}

	private void OnServiceTypeChanged(object sender, DropdownItem selectedItem)
	{
		System.Diagnostics.Debug.WriteLine($"You selected... {selectedItem.Text}");
	}
}
