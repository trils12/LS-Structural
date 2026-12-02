using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class BoltGripInfo
{
	[CompilerGenerated]
	private string aM7TJkay1ax = string.Empty;

	[CompilerGenerated]
	private int dYpTJANq7qK;

	[CompilerGenerated]
	private double vISTJFYkJcj;

	[CompilerGenerated]
	private double jrXTJYWLwiu;

	[CompilerGenerated]
	private double UogTJdSwAGL;

	[CompilerGenerated]
	private bool IibTJpKnpkW;

	private static object omuPIGrx513hE09qLZ5b;

	public string GroupId
	{
		[CompilerGenerated]
		get
		{
			return aM7TJkay1ax;
		}
		[CompilerGenerated]
		set
		{
			aM7TJkay1ax = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return dYpTJANq7qK;
		}
		[CompilerGenerated]
		set
		{
			dYpTJANq7qK = value;
		}
	}

	public double GripStart
	{
		[CompilerGenerated]
		get
		{
			return vISTJFYkJcj;
		}
		[CompilerGenerated]
		set
		{
			vISTJFYkJcj = value;
		}
	}

	public double GripEnd
	{
		[CompilerGenerated]
		get
		{
			return jrXTJYWLwiu;
		}
		[CompilerGenerated]
		set
		{
			jrXTJYWLwiu = value;
		}
	}

	public double Grip => GripEnd - GripStart;

	public double SuggestedLength
	{
		[CompilerGenerated]
		get
		{
			return UogTJdSwAGL;
		}
		[CompilerGenerated]
		set
		{
			UogTJdSwAGL = value;
		}
	}

	public bool GripFound
	{
		[CompilerGenerated]
		get
		{
			return IibTJpKnpkW;
		}
		[CompilerGenerated]
		set
		{
			IibTJpKnpkW = value;
		}
	}

	internal static bool gI8DtIrxuq7hD91W1Vy0()
	{
		return omuPIGrx513hE09qLZ5b == null;
	}
}
