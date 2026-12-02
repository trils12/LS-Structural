using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

public class BeamCutResult
{
	[CompilerGenerated]
	private int ohOlwNYS4Yi;

	[CompilerGenerated]
	private int mGBlwccXsAt;

	[CompilerGenerated]
	private readonly List<ElementId> se7lwTKdhLA = new List<ElementId>();

	[CompilerGenerated]
	private readonly List<ElementId> iBflw3GJBcr = new List<ElementId>();

	[CompilerGenerated]
	private readonly List<string> LIplwZXOf1R = new List<string>();

	internal static object zhtRG3QQ8pQ3Y3opTewq;

	public int TotalBeamsProcessed
	{
		[CompilerGenerated]
		get
		{
			return ohOlwNYS4Yi;
		}
		[CompilerGenerated]
		set
		{
			ohOlwNYS4Yi = value;
		}
	}

	public int SuccessCount
	{
		[CompilerGenerated]
		get
		{
			return mGBlwccXsAt;
		}
		[CompilerGenerated]
		set
		{
			mGBlwccXsAt = value;
		}
	}

	public List<ElementId> CreatedVoidIds
	{
		[CompilerGenerated]
		get
		{
			return se7lwTKdhLA;
		}
	}

	public List<ElementId> CreatedOpeningIds
	{
		[CompilerGenerated]
		get
		{
			return iBflw3GJBcr;
		}
	}

	public List<string> Errors
	{
		[CompilerGenerated]
		get
		{
			return LIplwZXOf1R;
		}
	}

	internal static bool VgQYaLQQ5QCjJYXjDeCs()
	{
		return zhtRG3QQ8pQ3Y3opTewq == null;
	}
}
