using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;

public partial class CreatMcnDamWindow : BaseWindow, IComponentConnector
{
	private bool KtfU5th8SWn;

	internal static object Qhtkx6wh0PZr0RTYfLev;

	private CreatMcnDamViewModel ViewModel => DataContext as CreatMcnDamViewModel;

	public CreatMcnDamWindow(CreatMcnDamViewModel creatMcnDamViewModel_0)
	{
		InitializeComponent();
		DataContext = creatMcnDamViewModel_0;
		creatMcnDamViewModel_0.CloseAction = () =>
		{
			Close();
		};
		Closed += tiJU5dBY8Ta;
	}

	private void tiJU5dBY8Ta(object sender, EventArgs e)
	{
		if (ViewModel != null)
		{
			ViewModel.uhwU5xkyu0X(null);
		}
	}


	[CompilerGenerated]
	private void BpGU5pssjSr()
	{
		Close();
	}

	internal static bool m3RC1Ewh265gw7mUV9K5()
	{
		return Qhtkx6wh0PZr0RTYfLev == null;
	}
}
