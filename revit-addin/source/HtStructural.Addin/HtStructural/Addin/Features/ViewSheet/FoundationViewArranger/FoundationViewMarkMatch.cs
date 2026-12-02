using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

internal sealed class FoundationViewMarkMatch
{
	[CompilerGenerated]
	private ElementId pybUABvQUhd;

	[CompilerGenerated]
	private bool rQpUAGLasoB;

	[CompilerGenerated]
	private readonly HashSet<string> YscUAhAUywQ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static object giMNwrwQkOGBqXODg1mB;

	public ElementId ViewId
	{
		[CompilerGenerated]
		get
		{
			return pybUABvQUhd;
		}
		[CompilerGenerated]
		set
		{
			pybUABvQUhd = value;
		}
	}

	public bool IsSectionLike
	{
		[CompilerGenerated]
		get
		{
			return rQpUAGLasoB;
		}
		[CompilerGenerated]
		set
		{
			rQpUAGLasoB = value;
		}
	}

	public HashSet<string> MatchingMarks
	{
		[CompilerGenerated]
		get
		{
			return YscUAhAUywQ;
		}
	}

	internal static bool hnggbYwQAUt3QsN6A7wF()
	{
		return giMNwrwQkOGBqXODg1mB == null;
	}
}
