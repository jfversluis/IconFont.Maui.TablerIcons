using IconFont.Maui.TablerIcons.Sample.ViewModels;

namespace IconFont.Maui.TablerIcons.Sample;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new IconsViewModel();
	}
}
