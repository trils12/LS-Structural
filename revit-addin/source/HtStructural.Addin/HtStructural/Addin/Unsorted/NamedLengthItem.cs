using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public class NamedLengthItem
{
	[CompilerGenerated]
	private readonly string UYLmxVox87A;

	[CompilerGenerated]
	private readonly ElementId O99mxnOs5me;

	[CompilerGenerated]
	private readonly double RYhmxs0WTcY;

	internal static object siWPXR6Rz7NWWwPTFgjG;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return UYLmxVox87A;
		}
	}

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return O99mxnOs5me;
		}
	}

	public double ValueMm
	{
		[CompilerGenerated]
		get
		{
			return RYhmxs0WTcY;
		}
	}

	public NamedLengthItem(string string_1, ElementId elementId_1, double double_1)
	{
		UYLmxVox87A = string_1;
		O99mxnOs5me = elementId_1;
		RYhmxs0WTcY = double_1;
	}

	public override string ToString()
	{
		return $"{Name} ({Math.Round(ValueMm, 1)} mm)";
	}

	internal static bool exx2DQ6JVnj7KilVwuq0()
	{
		return siWPXR6Rz7NWWwPTFgjG == null;
	}
}
