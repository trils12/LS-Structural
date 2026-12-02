using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

[XmlType("RobotPadCheckResult")]
public class RobotPadCheckResult
{
	[CompilerGenerated]
	private string Wx29I6IxWP6;

	[CompilerGenerated]
	private string ent9IrstuPk;

	[CompilerGenerated]
	private string Ypr9IXFMPnm;

	[CompilerGenerated]
	private double oMb9I0WxLDg;

	[CompilerGenerated]
	private double LZm9I2XQ11e;

	[CompilerGenerated]
	private string DPe9If0KA1K;

	[CompilerGenerated]
	private string vAe9IIZgFjk;

	private static object TKpChcQzGmHaDe2eJXt2;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return Wx29I6IxWP6;
		}
		[CompilerGenerated]
		set
		{
			Wx29I6IxWP6 = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return ent9IrstuPk;
		}
		[CompilerGenerated]
		set
		{
			ent9IrstuPk = value;
		}
	}

	public string Substituted
	{
		[CompilerGenerated]
		get
		{
			return Ypr9IXFMPnm;
		}
		[CompilerGenerated]
		set
		{
			Ypr9IXFMPnm = value;
		}
	}

	public double Value
	{
		[CompilerGenerated]
		get
		{
			return oMb9I0WxLDg;
		}
		[CompilerGenerated]
		set
		{
			oMb9I0WxLDg = value;
		}
	}

	public double Limit
	{
		[CompilerGenerated]
		get
		{
			return LZm9I2XQ11e;
		}
		[CompilerGenerated]
		set
		{
			LZm9I2XQ11e = value;
		}
	}

	public string Operator
	{
		[CompilerGenerated]
		get
		{
			return DPe9If0KA1K;
		}
		[CompilerGenerated]
		set
		{
			DPe9If0KA1K = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return vAe9IIZgFjk;
		}
		[CompilerGenerated]
		set
		{
			vAe9IIZgFjk = value;
		}
	}

	public bool Pass
	{
		get
		{
			if (Operator == "<=" || Operator == "≤" || Operator == "≤")
			{
				return Value <= Limit;
			}
			if (Operator == ">=" || Operator == "≥" || Operator == "≥")
			{
				return Value >= Limit;
			}
			return false;
		}
	}

	public double Ratio
	{
		get
		{
			if (Limit != 0.0)
			{
				return Value / Limit;
			}
			return double.NaN;
		}
	}

	internal static bool gnoFDyQzhN9yixBIDLU5()
	{
		return TKpChcQzGmHaDe2eJXt2 == null;
	}
}
