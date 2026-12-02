using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class WarehouseCommitResult
{
	[CompilerGenerated]
	private readonly bool y4CMgoQlaCj;

	[CompilerGenerated]
	private readonly int WhqMgk7bU9p;

	[CompilerGenerated]
	private readonly int zcRMgAaYJXn;

	[CompilerGenerated]
	private readonly int NqUMgFKBPRj;

	[CompilerGenerated]
	private readonly int yDtMgYEOD14;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> bjsMgdgLCXo;

	[CompilerGenerated]
	private readonly string? VlMMgplhna1;

	private static object YKM5RnQKMnmp4Ycqlc9U;

	public bool Succeeded
	{
		[CompilerGenerated]
		get
		{
			return y4CMgoQlaCj;
		}
	}

	public int Created
	{
		[CompilerGenerated]
		get
		{
			return WhqMgk7bU9p;
		}
	}

	public int Updated
	{
		[CompilerGenerated]
		get
		{
			return zcRMgAaYJXn;
		}
	}

	public int Deleted
	{
		[CompilerGenerated]
		get
		{
			return NqUMgFKBPRj;
		}
	}

	public int Skipped
	{
		[CompilerGenerated]
		get
		{
			return yDtMgYEOD14;
		}
	}

	public IReadOnlyList<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return bjsMgdgLCXo;
		}
	}

	public string? Error
	{
		[CompilerGenerated]
		get
		{
			return VlMMgplhna1;
		}
	}

	public string Summary
	{
		get
		{
			if (Succeeded)
			{
				return $"Revit: tạo {Created}, cập nhật {Updated}, xóa managed {Deleted}, giữ nguyên {Skipped}" + ((Warnings.Count <= 0) ? string.Empty : $" · {Warnings.Count} cảnh báo");
			}
			return "Không thể dựng Revit: " + (Error ?? "Lỗi không xác định");
		}
	}

	public WarehouseCommitResult(bool bool_1, int int_4, int int_5, int int_6, int int_7, IEnumerable<string> ienumerable_0, string? error)
	{
		y4CMgoQlaCj = bool_1;
		WhqMgk7bU9p = int_4;
		zcRMgAaYJXn = int_5;
		NqUMgFKBPRj = int_6;
		yDtMgYEOD14 = int_7;
		bjsMgdgLCXo = new ReadOnlyCollection<string>((ienumerable_0 ?? Array.Empty<string>()).ToList());
		VlMMgplhna1 = error;
	}

	internal static bool LJvRkGQK9VVr7w7TthFE()
	{
		return YKM5RnQKMnmp4Ycqlc9U == null;
	}
}
