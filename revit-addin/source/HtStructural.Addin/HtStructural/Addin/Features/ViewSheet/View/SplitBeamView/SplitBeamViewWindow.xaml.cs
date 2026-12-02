using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.ViewSheet.View;

namespace HtStructural.Addin.Features.ViewSheet.View.SplitBeamView;

using View = Autodesk.Revit.DB.View;

public partial class SplitBeamViewWindow : BaseWindow, IComponentConnector
{
	private bool lb1LLu23KpK;

	private static object HPUXiGwX7FCFDLXoUeyW;

	public SplitBeamViewWindow(Document document_0, View view_0)
	{
		InitializeComponent();
		DataContext = new SplitBeamViewViewModel(document_0, view_0)
		{
			CloseAction = () =>
			{
				Close();
			}
		};
	}


	[CompilerGenerated]
	private void ISyLL5x2JTe()
	{
		Close();
	}

	internal static bool Apvgl7wXOKpPnenLNKis()
	{
		return HPUXiGwX7FCFDLXoUeyW == null;
	}
}
