using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

public class AnalyticalFrameData : AnalyticalElementData
{
	[CompilerGenerated]
	private string Lbj9xnfqr89;

	[CompilerGenerated]
	private double q4x9xs2SjI6;

	[CompilerGenerated]
	private double CnJ9xHG8mtq;

	[CompilerGenerated]
	private double BuR9xUcQ6fk;

	[CompilerGenerated]
	private double oVJ9xLIe8p9;

	[CompilerGenerated]
	private double Ppo9xCI2bnW;

	[CompilerGenerated]
	private double myJ9xiRMlJb;

	[CompilerGenerated]
	private double zuT9xeIcZ7N;

	[CompilerGenerated]
	private double TPs9xl5h15V;

	[CompilerGenerated]
	private double AGF9xMNoe3u;

	[CompilerGenerated]
	private string q6y9x9pTbYh;

	internal static object xkWE1GQFaa8ccIbP6TjT;

	public string FrameType
	{
		[CompilerGenerated]
		get
		{
			return Lbj9xnfqr89;
		}
		[CompilerGenerated]
		set
		{
			Lbj9xnfqr89 = value;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return q4x9xs2SjI6;
		}
		[CompilerGenerated]
		set
		{
			q4x9xs2SjI6 = value;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return CnJ9xHG8mtq;
		}
		[CompilerGenerated]
		set
		{
			CnJ9xHG8mtq = value;
		}
	}

	public double Z1
	{
		[CompilerGenerated]
		get
		{
			return BuR9xUcQ6fk;
		}
		[CompilerGenerated]
		set
		{
			BuR9xUcQ6fk = value;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return oVJ9xLIe8p9;
		}
		[CompilerGenerated]
		set
		{
			oVJ9xLIe8p9 = value;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return Ppo9xCI2bnW;
		}
		[CompilerGenerated]
		set
		{
			Ppo9xCI2bnW = value;
		}
	}

	public double Z2
	{
		[CompilerGenerated]
		get
		{
			return myJ9xiRMlJb;
		}
		[CompilerGenerated]
		set
		{
			myJ9xiRMlJb = value;
		}
	}

	public double Rotation
	{
		[CompilerGenerated]
		get
		{
			return zuT9xeIcZ7N;
		}
		[CompilerGenerated]
		set
		{
			zuT9xeIcZ7N = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return TPs9xl5h15V;
		}
		[CompilerGenerated]
		set
		{
			TPs9xl5h15V = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return AGF9xMNoe3u;
		}
		[CompilerGenerated]
		set
		{
			AGF9xMNoe3u = value;
		}
	}

	public string SectionShape
	{
		[CompilerGenerated]
		get
		{
			return q6y9x9pTbYh;
		}
		[CompilerGenerated]
		set
		{
			q6y9x9pTbYh = value;
		}
	}

	public string LengthDisplay => $"{Math.Round(Length, 2)} m";

	public double Length
	{
		get
		{
			double num = X2 - X1;
			double num2 = Y2 - Y1;
			double num3 = Z2 - Z1;
			return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		}
	}

	internal static bool nivrswQFK7IVaZJEABsQ()
	{
		return xkWE1GQFaa8ccIbP6TjT == null;
	}
}
