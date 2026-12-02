using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class StairViewSetResult
{
	[CompilerGenerated]
	private ElementId NCNcdypXtXF = ElementId.InvalidElementId;

	[CompilerGenerated]
	private readonly List<ElementId> hAgcdSdkjSL = new List<ElementId>();

	[CompilerGenerated]
	private int CJkcdWr86ZO;

	[CompilerGenerated]
	private int a0kcd8XAJ3y;

	internal static object PytyGKrLPy2X2gbcCI6G;

	public ElementId PlanViewId
	{
		[CompilerGenerated]
		get
		{
			return NCNcdypXtXF;
		}
		[CompilerGenerated]
		set
		{
			NCNcdypXtXF = value;
		}
	}

	public List<ElementId> SectionViewIds
	{
		[CompilerGenerated]
		get
		{
			return hAgcdSdkjSL;
		}
	}

	public int StepNumberCount
	{
		[CompilerGenerated]
		get
		{
			return CJkcdWr86ZO;
		}
		[CompilerGenerated]
		set
		{
			CJkcdWr86ZO = value;
		}
	}

	public int PathSegmentCount
	{
		[CompilerGenerated]
		get
		{
			return a0kcd8XAJ3y;
		}
		[CompilerGenerated]
		set
		{
			a0kcd8XAJ3y = value;
		}
	}

	internal static bool t35RSNrLRSd0rXHXCIKU()
	{
		return PytyGKrLPy2X2gbcCI6G == null;
	}
}
