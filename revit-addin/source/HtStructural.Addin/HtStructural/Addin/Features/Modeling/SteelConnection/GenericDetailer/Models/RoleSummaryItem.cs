using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class RoleSummaryItem
{
	[CompilerGenerated]
	private readonly string oVEMPWAnOZB;

	[CompilerGenerated]
	private readonly int sgUMP8n2oPi;

	[CompilerGenerated]
	private readonly double JUaMP5wYNC9;

	[CompilerGenerated]
	private readonly Brush qhJMPuMsyeR;

	internal static object rcR3KSQW7TmZyLg1rLQY;

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return oVEMPWAnOZB;
		}
	}

	public string DisplayName => PartRoleDisplay.Display(Role);

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return sgUMP8n2oPi;
		}
	}

	public double WeightKg
	{
		[CompilerGenerated]
		get
		{
			return JUaMP5wYNC9;
		}
	}

	public Brush Brush
	{
		[CompilerGenerated]
		get
		{
			return qhJMPuMsyeR;
		}
	}

	public string CountText => Count.ToString(CultureInfo.InvariantCulture);

	public string WeightText
	{
		get
		{
			if (!(WeightKg < 1000.0))
			{
				return (WeightKg / 1000.0).ToString("0.00", CultureInfo.InvariantCulture) + " t";
			}
			return WeightKg.ToString("0", CultureInfo.InvariantCulture) + " kg";
		}
	}

	public RoleSummaryItem(string string_1, int int_1, double double_1)
	{
		oVEMPWAnOZB = string_1;
		sgUMP8n2oPi = int_1;
		JUaMP5wYNC9 = double_1;
		SolidColorBrush solidColorBrush = new SolidColorBrush(HtSteelViewport3D.f66MbUKDRqN(string_1));
		((Freezable)solidColorBrush).Freeze();
		qhJMPuMsyeR = solidColorBrush;
	}

	internal static bool MsndDAQWOCx8L89RlODg()
	{
		return rcR3KSQW7TmZyLg1rLQY == null;
	}
}
