namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class SlabCheckResult
{
	private static object qDYl2CQp0ED6b8ntrUW7;

	public EtabsForceResult StripData { get; set; }

	public double DeflectionShort { get; set; }

	public double DeflectionLong { get; set; }

	public double DeflectionLimit { get; set; }

	public double DeflectionRatio
	{
		get
		{
			if (!(DeflectionLimit <= 0.0))
			{
				return DeflectionLong / DeflectionLimit;
			}
			return 0.0;
		}
	}

	public double SigmaS { get; set; }

	public double CrackWidth { get; set; }

	public double CrackWidthLong { get; set; }

	public double CrackLimit { get; set; }

	public double CrackLimitLong { get; set; }

	public double CrackRatio
	{
		get
		{
			if (!(CrackLimit <= 0.0))
			{
				return CrackWidth / CrackLimit;
			}
			return 0.0;
		}
	}

	public bool IsOk
	{
		get
		{
			if ((DeflectionLimit >= 0.0 && !(DeflectionLong <= DeflectionLimit)) || CrackWidth > CrackLimit)
			{
				return false;
			}
			if (CrackLimitLong <= 0.0)
			{
				return true;
			}
			return CrackWidthLong <= CrackLimitLong;
		}
	}

	public string Conclusion { get; set; } = "KHÔNG ĐẠT";

	internal static bool gT6u4TQp2rcDeOEGugHK()
	{
		return qDYl2CQp0ED6b8ntrUW7 == null;
	}
}
