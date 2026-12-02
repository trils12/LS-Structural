using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public partial class TCVNDataBaseWindow : BaseWindow, IComponentConnector
{
	private bool NeHmdd5ADvs;

	internal static object kXNllA66BNCoQLEyokQ9;

	public ICommand CloseCommand => new LoadCombinationRelayCommand((object object_2) =>
	{
		Close();
	});

	public TCVNDataBaseWindow()
	{
		InitializeComponent();
		DataContext = this;
	}


	[CompilerGenerated]
	private void gwsmdYJLrxN(object object_2)
	{
		Close();
	}

	internal static bool zGpW8Q66GVO1bBQnoZIo()
	{
		return kXNllA66BNCoQLEyokQ9 == null;
	}
}
