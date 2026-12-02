using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class RebarTypeManagerResult
{
	[CompilerGenerated]
	private int rbeeMS6Odk2;

	[CompilerGenerated]
	private int exueMWIHHPn;

	[CompilerGenerated]
	private int nCoeM8ukcvL;

	[CompilerGenerated]
	private int q16eM5l2nGy;

	[CompilerGenerated]
	private int noUeMu0brUp;

	[CompilerGenerated]
	private int C7leM1DPndm;

	[CompilerGenerated]
	private int M4DeM7TX1Sq;

	[CompilerGenerated]
	private int itmeMO5QlOg;

	[CompilerGenerated]
	private int pmueMqVpKjV;

	[CompilerGenerated]
	private bool VL6eMgtQ6UX = true;

	[CompilerGenerated]
	private string jo7eMaVyS1J = string.Empty;

	[CompilerGenerated]
	private readonly List<string> u68eMKbQyZO = new List<string>();

	internal static object GqqyiiQ9WEx7t1WDx9jG;

	public int BarTypesCreated
	{
		[CompilerGenerated]
		get
		{
			return rbeeMS6Odk2;
		}
		[CompilerGenerated]
		set
		{
			rbeeMS6Odk2 = value;
		}
	}

	public int BarTypesUpdated
	{
		[CompilerGenerated]
		get
		{
			return exueMWIHHPn;
		}
		[CompilerGenerated]
		set
		{
			exueMWIHHPn = value;
		}
	}

	public int BarTypesSkipped
	{
		[CompilerGenerated]
		get
		{
			return nCoeM8ukcvL;
		}
		[CompilerGenerated]
		set
		{
			nCoeM8ukcvL = value;
		}
	}

	public int BarTypesPurged
	{
		[CompilerGenerated]
		get
		{
			return q16eM5l2nGy;
		}
		[CompilerGenerated]
		set
		{
			q16eM5l2nGy = value;
		}
	}

	public int HookTypesCreated
	{
		[CompilerGenerated]
		get
		{
			return noUeMu0brUp;
		}
		[CompilerGenerated]
		set
		{
			noUeMu0brUp = value;
		}
	}

	public int HookTypesUpdated
	{
		[CompilerGenerated]
		get
		{
			return C7leM1DPndm;
		}
		[CompilerGenerated]
		set
		{
			C7leM1DPndm = value;
		}
	}

	public int HookTypesSkipped
	{
		[CompilerGenerated]
		get
		{
			return M4DeM7TX1Sq;
		}
		[CompilerGenerated]
		set
		{
			M4DeM7TX1Sq = value;
		}
	}

	public int HookTypesPurged
	{
		[CompilerGenerated]
		get
		{
			return itmeMO5QlOg;
		}
		[CompilerGenerated]
		set
		{
			itmeMO5QlOg = value;
		}
	}

	public int RebarsRemapped
	{
		[CompilerGenerated]
		get
		{
			return pmueMqVpKjV;
		}
		[CompilerGenerated]
		set
		{
			pmueMqVpKjV = value;
		}
	}

	public bool IsSuccess
	{
		[CompilerGenerated]
		get
		{
			return VL6eMgtQ6UX;
		}
		[CompilerGenerated]
		set
		{
			VL6eMgtQ6UX = value;
		}
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return jo7eMaVyS1J;
		}
		[CompilerGenerated]
		set
		{
			jo7eMaVyS1J = value;
		}
	}

	public List<string> Logs
	{
		[CompilerGenerated]
		get
		{
			return u68eMKbQyZO;
		}
	}

	public string BXheMybTUvZ()
	{
		List<string> list = new List<string>();
		if (BarTypesCreated > 0)
		{
			list.Add($"Đã tạo {BarTypesCreated} Type đường kính mới");
		}
		if (BarTypesUpdated > 0)
		{
			list.Add($"Đã cập nhật {BarTypesUpdated} Type đường kính");
		}
		if (BarTypesSkipped > 0)
		{
			list.Add($"Đã bỏ qua {BarTypesSkipped} Type đường kính");
		}
		if (BarTypesPurged > 0)
		{
			list.Add($"Đã dọn dẹp {BarTypesPurged} Type đường kính rác");
		}
		if (HookTypesCreated > 0)
		{
			list.Add($"Đã tạo {HookTypesCreated} Hook mới");
		}
		if (HookTypesUpdated > 0)
		{
			list.Add($"Đã cập nhật {HookTypesUpdated} Hook");
		}
		if (HookTypesSkipped > 0)
		{
			list.Add($"Đã bỏ qua {HookTypesSkipped} Hook");
		}
		if (HookTypesPurged > 0)
		{
			list.Add($"Đã dọn dẹp {HookTypesPurged} Hook rác");
		}
		if (RebarsRemapped > 0)
		{
			list.Add($"Đã remap {RebarsRemapped} thanh thép trong mô hình");
		}
		if (list.Count == 0)
		{
			return "Không có thay đổi nào được thực hiện.";
		}
		return string.Join("\n", list);
	}

	internal static bool vSqcCHQ981n9Vg5Olc7I()
	{
		return GqqyiiQ9WEx7t1WDx9jG == null;
	}
}
