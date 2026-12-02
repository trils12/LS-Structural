using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.TagMultiRebar;

public partial class TagMultiRebarWindow : BaseWindow, IComponentConnector
{
	private bool fIV8M7Uax7;

	internal static object EwCmkwh7hZ9Knw3jt2y8;

	public TagMultiRebarWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new TagMultiRebarViewModel(uidocument_0, this);
	}


	internal static bool nLE4Hth7w7Ji6U670JNv()
	{
		return EwCmkwh7hZ9Knw3jt2y8 == null;
	}
}
