using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

public class RebarNumberConflictException : Exception
{
	[CompilerGenerated]
	private readonly string dSHeLZSdr2A;

	[CompilerGenerated]
	private readonly List<int> KiEeLPSIReX;

	[CompilerGenerated]
	private readonly List<ElementId> xhNeLR0f3F0;

	public string PartitionName
	{
		[CompilerGenerated]
		get
		{
			return dSHeLZSdr2A;
		}
	}

	public List<int> ConflictingNumbers
	{
		[CompilerGenerated]
		get
		{
			return KiEeLPSIReX;
		}
	}

	public List<ElementId> ConflictingElementIds
	{
		[CompilerGenerated]
		get
		{
			return xhNeLR0f3F0;
		}
	}

	public RebarNumberConflictException(string string_1, List<int> list_2, List<ElementId> list_3, string string_2)
		: base(string_2)
	{
		dSHeLZSdr2A = string_1;
		KiEeLPSIReX = list_2;
		xhNeLR0f3F0 = list_3;
	}
}
