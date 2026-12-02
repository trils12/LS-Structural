using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPileCageSegment : ObservableObject
{
	[CompilerGenerated]
	private int fgKCOzQKX27;

	[CompilerGenerated]
	private string GYfCqVAVdmQ = "";

	[CompilerGenerated]
	private string cWeCqnsInUs = "";

	[CompilerGenerated]
	private double aGYCqsyP1cl;

	[CompilerGenerated]
	private double KgtCqHQNasy;

	[CompilerGenerated]
	private double UERCqUmkfoa;

	[CompilerGenerated]
	private double b4mCqLwvvEO;

	internal static object vIFFNVwdmZCynMbsJgHA;

	public int Number
	{
		[CompilerGenerated]
		get
		{
			return fgKCOzQKX27;
		}
		[CompilerGenerated]
		set
		{
			fgKCOzQKX27 = value;
		}
	}

	public string LayerId
	{
		[CompilerGenerated]
		get
		{
			return GYfCqVAVdmQ;
		}
		[CompilerGenerated]
		set
		{
			GYfCqVAVdmQ = value;
		}
	}

	public string LayerName
	{
		[CompilerGenerated]
		get
		{
			return cWeCqnsInUs;
		}
		[CompilerGenerated]
		set
		{
			cWeCqnsInUs = value;
		}
	}

	public double StartMm
	{
		[CompilerGenerated]
		get
		{
			return aGYCqsyP1cl;
		}
		[CompilerGenerated]
		set
		{
			aGYCqsyP1cl = value;
		}
	}

	public double EndMm
	{
		[CompilerGenerated]
		get
		{
			return KgtCqHQNasy;
		}
		[CompilerGenerated]
		set
		{
			KgtCqHQNasy = value;
		}
	}

	public double LapStartMm
	{
		[CompilerGenerated]
		get
		{
			return UERCqUmkfoa;
		}
		[CompilerGenerated]
		set
		{
			UERCqUmkfoa = value;
		}
	}

	public double LapEndMm
	{
		[CompilerGenerated]
		get
		{
			return b4mCqLwvvEO;
		}
		[CompilerGenerated]
		set
		{
			b4mCqLwvvEO = value;
		}
	}

	public double LengthMm => Math.Max(0.0, EndMm - StartMm);

	public string Name => $"Lồng {Number}";

	public string JointMode
	{
		get
		{
			if (Number <= 1)
			{
				return "Đầu lồng";
			}
			return "Đồng cao độ";
		}
	}

	internal static bool CGS9AwwdjCYTFiDQ4L3i()
	{
		return vIFFNVwdmZCynMbsJgHA == null;
	}
}
