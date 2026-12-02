using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Management.TagDesigner.Models;

namespace HtStructural.Addin.Features.Management.TagDesigner;

public abstract class TagGeometryItem
{
	[CompilerGenerated]
	private string NM8LbO0TTZE = Guid.NewGuid().ToString("N");

	[CompilerGenerated]
	private TagGeometryType V9vLbqDmVga;

	[CompilerGenerated]
	private bool eFWLbg1pF7T;

	[CompilerGenerated]
	private double HvBLbaTNoxf = 1.0;

	internal static object K3Mdy6wSVVjeSuBquWTG;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return NM8LbO0TTZE;
		}
		[CompilerGenerated]
		set
		{
			NM8LbO0TTZE = value;
		}
	}

	public TagGeometryType GeometryType
	{
		[CompilerGenerated]
		get
		{
			return V9vLbqDmVga;
		}
		[CompilerGenerated]
		protected set
		{
			V9vLbqDmVga = value;
		}
	}

	public bool IsSelected
	{
		[CompilerGenerated]
		get
		{
			return eFWLbg1pF7T;
		}
		[CompilerGenerated]
		set
		{
			eFWLbg1pF7T = value;
		}
	}

	public double LineWeight
	{
		[CompilerGenerated]
		get
		{
			return HvBLbaTNoxf;
		}
		[CompilerGenerated]
		set
		{
			HvBLbaTNoxf = value;
		}
	}

	internal static bool B33xq7wSnuTbkFbl7VA2()
	{
		return K3Mdy6wSVVjeSuBquWTG == null;
	}
}
