using IconFont.Maui.TablerIcons.Sample.ViewModels;

namespace IconFont.Maui.TablerIcons.Sample;

public partial class ThinIconsPage : ContentPage
{
	public ThinIconsPage()
	{
		InitializeComponent();
		BindingContext = new IconsViewModel("TablerIconsThin");
	}
}
