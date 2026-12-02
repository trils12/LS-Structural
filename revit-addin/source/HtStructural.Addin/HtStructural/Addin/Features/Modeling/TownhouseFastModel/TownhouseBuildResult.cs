using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseBuildResult
{
	[CompilerGenerated]
	private int qs4l7buY43r;

	[CompilerGenerated]
	private int nFWl7vB2mVq;

	[CompilerGenerated]
	private int AqMl7BrrjUs;

	[CompilerGenerated]
	private int GWRl7GqOs5o;

	[CompilerGenerated]
	private int tbnl7h9tp6t;

	[CompilerGenerated]
	private readonly List<string> qlol7wdkk22 = new List<string>();

	internal static object Lq3TeoQrvonfOtI6uLCn;

	public int Created
	{
		[CompilerGenerated]
		get
		{
			return qs4l7buY43r;
		}
		[CompilerGenerated]
		internal set
		{
			qs4l7buY43r = value;
		}
	}

	public int Updated
	{
		[CompilerGenerated]
		get
		{
			return nFWl7vB2mVq;
		}
		[CompilerGenerated]
		internal set
		{
			nFWl7vB2mVq = value;
		}
	}

	public int Skipped
	{
		[CompilerGenerated]
		get
		{
			return AqMl7BrrjUs;
		}
		[CompilerGenerated]
		internal set
		{
			AqMl7BrrjUs = value;
		}
	}

	public int Joined
	{
		[CompilerGenerated]
		get
		{
			return GWRl7GqOs5o;
		}
		[CompilerGenerated]
		internal set
		{
			GWRl7GqOs5o = value;
		}
	}

	public int Switched
	{
		[CompilerGenerated]
		get
		{
			return tbnl7h9tp6t;
		}
		[CompilerGenerated]
		internal set
		{
			tbnl7h9tp6t = value;
		}
	}

	public List<string> Messages
	{
		[CompilerGenerated]
		get
		{
			return qlol7wdkk22;
		}
	}

	public string Summary
	{
		get
		{
			if (Joined <= 0 && Switched <= 0)
			{
				return $"Tạo {Created}, cập nhật {Updated}, bỏ qua {Skipped}.";
			}
			return $"Tạo {Created}, cập nhật {Updated}, bỏ qua {Skipped}. Tự động Join {Joined} & chuẩn hóa {Switched} ưu tiên hình học.";
		}
	}

	internal static bool AJxVvgQrBovAJISlGrJn()
	{
		return Lq3TeoQrvonfOtI6uLCn == null;
	}
}
