using IconFont.Maui.TablerIcons.Sample.ViewModels;

namespace IconFont.Maui.TablerIcons.Sample;

public partial class FilledIconsPage : ContentPage
{
	public FilledIconsPage()
	{
		InitializeComponent();
		BindingContext = new IconsViewModel("TablerIconsFilled");
	}
}
