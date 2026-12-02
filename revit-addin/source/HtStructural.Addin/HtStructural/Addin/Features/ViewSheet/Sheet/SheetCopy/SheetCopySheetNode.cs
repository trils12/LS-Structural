using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class SheetCopySheetNode : SheetCopyTreeNode
{
	[CompilerGenerated]
	private readonly ViewSheet m1xqYPJj4h;

	[CompilerGenerated]
	private readonly string fN9qdDHyfs;

	internal static object X4cWrwhO13KLkVEyitG8;

	public ViewSheet Sheet
	{
		[CompilerGenerated]
		get
		{
			return m1xqYPJj4h;
		}
	}

	public string Number
	{
		[CompilerGenerated]
		get
		{
			return fN9qdDHyfs;
		}
	}

	public SheetCopySheetNode(ViewSheet viewSheet_1, SheetCopyTreeNode sheetCopyTreeNode_0)
		: base(viewSheet_1.SheetNumber + " - " + viewSheet_1.Name, sheetCopyTreeNode_0)
	{
		m1xqYPJj4h = viewSheet_1;
		fN9qdDHyfs = viewSheet_1.SheetNumber;
	}

	public override IEnumerable<SheetCopySheetNode> oX5hBWNsIdh()
	{
		if (IsChecked == true)
		{
			yield return this;
		}
	}

	internal static bool tMTZFXhO7kB6IntpPMEF()
	{
		return X4cWrwhO13KLkVEyitG8 == null;
	}
}
