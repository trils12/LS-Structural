using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public partial class AlignStructuralElementsWindow : BaseWindow, IComponentConnector
{
	private bool WtiFQNGWff;

	private static object tyvni6hgiObZhxV3ZB8m;

	public AlignStructuralElementsWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		DataContext = new AlignStructuralElementsViewModel(uiapplication_0, this);
	}


	internal static bool QPYsq9hgeBdMp1C9N2QL()
	{
		return tyvni6hgiObZhxV3ZB8m == null;
	}
}
