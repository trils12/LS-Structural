using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class FramePresetOption
{
	[CompilerGenerated]
	private readonly FramePresetType QS8M2Nkc6Qm;

	[CompilerGenerated]
	private readonly string HGkM2c6afmu;

	[CompilerGenerated]
	private readonly string D5tM2TjTPs6;

	internal static object k5SCX3QukgDqHfjSOxxB;

	public FramePresetType Value
	{
		[CompilerGenerated]
		get
		{
			return QS8M2Nkc6Qm;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return HGkM2c6afmu;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return D5tM2TjTPs6;
		}
	}

	public string DisplayName => Code + " · " + Name;

	public FramePresetOption(FramePresetType framePresetType_1, string string_2, string string_3)
	{
		QS8M2Nkc6Qm = framePresetType_1;
		HGkM2c6afmu = string_2;
		D5tM2TjTPs6 = string_3;
	}

	internal static bool pPqok2QuAfO1oLv417wr()
	{
		return k5SCX3QukgDqHfjSOxxB == null;
	}
}
