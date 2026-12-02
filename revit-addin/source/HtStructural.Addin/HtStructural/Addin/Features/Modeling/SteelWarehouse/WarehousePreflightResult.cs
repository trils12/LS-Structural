using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class WarehousePreflightResult
{
	[CompilerGenerated]
	private readonly IReadOnlyList<string> lZ0Mg7C3lrx;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> SFZMgO5kfVt;

	[CompilerGenerated]
	private readonly int VHNMgqGJEUe;

	[CompilerGenerated]
	private readonly int gZrMgguP26S;

	[CompilerGenerated]
	private readonly int WXAMgaJreJ8;

	[CompilerGenerated]
	private readonly int spxMgKCtUAd;

	private static object Qi3M4TQKi1bPOSU6x280;

	public IReadOnlyList<string> Errors
	{
		[CompilerGenerated]
		get
		{
			return lZ0Mg7C3lrx;
		}
	}

	public IReadOnlyList<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return SFZMgO5kfVt;
		}
	}

	public int PlannedCreate
	{
		[CompilerGenerated]
		get
		{
			return VHNMgqGJEUe;
		}
	}

	public int PlannedUpdate
	{
		[CompilerGenerated]
		get
		{
			return gZrMgguP26S;
		}
	}

	public int PlannedDelete
	{
		[CompilerGenerated]
		get
		{
			return WXAMgaJreJ8;
		}
	}

	public int PlannedSkip
	{
		[CompilerGenerated]
		get
		{
			return spxMgKCtUAd;
		}
	}

	public bool CanCommit => Errors.Count == 0;

	public string Summary
	{
		get
		{
			if (CanCommit)
			{
				return $"Preflight đạt · dự kiến tạo {PlannedCreate}, cập nhật {PlannedUpdate}, xóa managed {PlannedDelete}, giữ nguyên {PlannedSkip}" + ((Warnings.Count > 0) ? (" · " + Warnings.Count + " cảnh báo") : string.Empty);
			}
			return "Preflight lỗi · " + Errors.Count + " mục";
		}
	}

	public WarehousePreflightResult(IEnumerable<string> ienumerable_0, IEnumerable<string> ienumerable_1, int int_4 = 0, int int_5 = 0, int int_6 = 0, int int_7 = 0)
	{
		lZ0Mg7C3lrx = new ReadOnlyCollection<string>((ienumerable_0 ?? throw new ArgumentNullException("errors")).ToList());
		SFZMgO5kfVt = new ReadOnlyCollection<string>((ienumerable_1 ?? throw new ArgumentNullException("warnings")).ToList());
		VHNMgqGJEUe = int_4;
		gZrMgguP26S = int_5;
		WXAMgaJreJ8 = int_6;
		spxMgKCtUAd = int_7;
	}

	internal static bool SoJQjIQKe0gUZIVCKck9()
	{
		return Qi3M4TQKi1bPOSU6x280 == null;
	}
}
