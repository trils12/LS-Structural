using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussNodeData
{
	[CompilerGenerated]
	private int MmilZZ1xpUI;

	[CompilerGenerated]
	private double PpWlZPXuxOE;

	[CompilerGenerated]
	private double hyslZRqkBWQ;

	[CompilerGenerated]
	private double GdslZJZk9V0;

	[CompilerGenerated]
	private bool tKalZDK7q2N;

	[CompilerGenerated]
	private string if7lZbJCMFI;

	[CompilerGenerated]
	private TrussNodeRole JOqlZvifYj1 = TrussNodeRole.Custom;

	[CompilerGenerated]
	private int srMlZBcyuwt = -1;

	private static object gdEU2nQGesTt1pbP2k23;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return MmilZZ1xpUI;
		}
		[CompilerGenerated]
		set
		{
			MmilZZ1xpUI = value;
		}
	}

	public double X
	{
		[CompilerGenerated]
		get
		{
			return PpWlZPXuxOE;
		}
		[CompilerGenerated]
		set
		{
			PpWlZPXuxOE = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return hyslZRqkBWQ;
		}
		[CompilerGenerated]
		set
		{
			hyslZRqkBWQ = value;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		get
		{
			return GdslZJZk9V0;
		}
		[CompilerGenerated]
		set
		{
			GdslZJZk9V0 = value;
		}
	}

	public bool IsSupport
	{
		[CompilerGenerated]
		get
		{
			return tKalZDK7q2N;
		}
		[CompilerGenerated]
		set
		{
			tKalZDK7q2N = value;
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return if7lZbJCMFI;
		}
		[CompilerGenerated]
		set
		{
			if7lZbJCMFI = value;
		}
	}

	public TrussNodeRole Role
	{
		[CompilerGenerated]
		get
		{
			return JOqlZvifYj1;
		}
		[CompilerGenerated]
		set
		{
			JOqlZvifYj1 = value;
		}
	}

	public int ChordIndex
	{
		[CompilerGenerated]
		get
		{
			return srMlZBcyuwt;
		}
		[CompilerGenerated]
		set
		{
			srMlZBcyuwt = value;
		}
	}

	public TrussNodeData()
	{
	}

	public TrussNodeData(int int_2, double double_3, double double_4, double double_5 = 0.0)
	{
		Id = int_2;
		X = double_3;
		Y = double_4;
		Z = double_5;
	}

	public override string ToString()
	{
		return $"J{Id} ({X:F0}, {Y:F0})";
	}

	internal static bool zOdIBRQGl3KSO8KRI9Wx()
	{
		return gdEU2nQGesTt1pbP2k23 == null;
	}
}
