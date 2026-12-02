namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class CheckResult
{
	private static object MxgSUE6nLTreMhsQYX79;

	public string Label { get; set; }

	public string Formula { get; set; }

	public string Substituted { get; set; }

	public double Value { get; set; }

	public double Limit { get; set; }

	public string Operator { get; set; }

	public string Unit { get; set; }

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
		set
		{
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
		set
		{
		}
	}

	internal static bool mnTaXD6nCFDDHtTZO27v()
	{
		return MxgSUE6nLTreMhsQYX79 == null;
	}
}
