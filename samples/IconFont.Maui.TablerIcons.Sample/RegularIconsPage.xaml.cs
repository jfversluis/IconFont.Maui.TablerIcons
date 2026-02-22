using IconFont.Maui.TablerIcons.Sample.ViewModels;

namespace IconFont.Maui.TablerIcons.Sample;

public partial class RegularIconsPage : ContentPage
{
	public RegularIconsPage()
	{
		InitializeComponent();
		BindingContext = new IconsViewModel("TablerIconsRegular");
	}
}
