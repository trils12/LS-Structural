using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WarehouseGridLine
{
	[CompilerGenerated]
	private readonly string xTkMgjx1MGv;

	[CompilerGenerated]
	private readonly string DjTMgNpXY09;

	[CompilerGenerated]
	private readonly FramePoint3 jRrMgca2hHY;

	[CompilerGenerated]
	private readonly FramePoint3 OxwMgTU7ZoA;

	internal static object R559OjQagMN9RPoggRBg;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return xTkMgjx1MGv;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return DjTMgNpXY09;
		}
	}

	public FramePoint3 Start
	{
		[CompilerGenerated]
		get
		{
			return jRrMgca2hHY;
		}
	}

	public FramePoint3 End
	{
		[CompilerGenerated]
		get
		{
			return OxwMgTU7ZoA;
		}
	}

	public WarehouseGridLine(string string_2, string string_3, FramePoint3 framePoint3_2, FramePoint3 framePoint3_3)
	{
		xTkMgjx1MGv = string_2;
		DjTMgNpXY09 = string_3;
		jRrMgca2hHY = framePoint3_2;
		OxwMgTU7ZoA = framePoint3_3;
	}

	internal static bool j0xZ9cQaaYJBiUHdZoma()
	{
		return R559OjQagMN9RPoggRBg == null;
	}
}
