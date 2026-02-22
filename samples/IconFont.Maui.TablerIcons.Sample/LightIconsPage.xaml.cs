using IconFont.Maui.TablerIcons.Sample.ViewModels;

namespace IconFont.Maui.TablerIcons.Sample;

public partial class LightIconsPage : ContentPage
{
	public LightIconsPage()
	{
		InitializeComponent();
		BindingContext = new IconsViewModel("TablerIconsLight");
	}
}
