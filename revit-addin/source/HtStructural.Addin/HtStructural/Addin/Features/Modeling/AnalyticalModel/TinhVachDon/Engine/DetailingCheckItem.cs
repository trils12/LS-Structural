using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class DetailingCheckItem
{
	[CompilerGenerated]
	private string qehNeRUmiMq;

	[CompilerGenerated]
	private double wAYNeJRfndO;

	[CompilerGenerated]
	private double irUNeDh0Mno;

	[CompilerGenerated]
	private string g47NebQJYwC;

	[CompilerGenerated]
	private bool KpXNev6GxEs;

	[CompilerGenerated]
	private string B79NeBWBuYA = "min";

	[CompilerGenerated]
	private string JGsNeGphGi3 = "";

	internal static object mcx4hf6gU6QJvfUB53T5;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return qehNeRUmiMq;
		}
		[CompilerGenerated]
		set
		{
			qehNeRUmiMq = value;
		}
	}

	public double Value
	{
		[CompilerGenerated]
		get
		{
			return wAYNeJRfndO;
		}
		[CompilerGenerated]
		set
		{
			wAYNeJRfndO = value;
		}
	}

	public double Limit
	{
		[CompilerGenerated]
		get
		{
			return irUNeDh0Mno;
		}
		[CompilerGenerated]
		set
		{
			irUNeDh0Mno = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return g47NebQJYwC;
		}
		[CompilerGenerated]
		set
		{
			g47NebQJYwC = value;
		}
	}

	public bool Ok
	{
		[CompilerGenerated]
		get
		{
			return KpXNev6GxEs;
		}
		[CompilerGenerated]
		set
		{
			KpXNev6GxEs = value;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return B79NeBWBuYA;
		}
		[CompilerGenerated]
		set
		{
			B79NeBWBuYA = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return JGsNeGphGi3;
		}
		[CompilerGenerated]
		set
		{
			JGsNeGphGi3 = value;
		}
	}

	public string Status
	{
		get
		{
			if (!Ok)
			{
				return "Không đạt";
			}
			return "Đạt";
		}
	}

	internal static bool W8JCkC6gLuv3ZrhTWYj6()
	{
		return mcx4hf6gU6QJvfUB53T5 == null;
	}
}
