using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CadUnderlayData : INotifyPropertyChanged
{
	private readonly List<CadEntity> VtQltcSyRai;

	private List<CadEntity> IDGltTOcvIj;

	private double? g7klt3LNK82;

	private double? aPwltZ23pMr;

	private double? mxYltPV90xZ;

	private double? IHjltRQUY8c;

	private double xOsltJNBImA;

	private double HPFltDTeRvn;

	private double Xfqltbg4UD3;

	private double hYultvveo8R = 1.0;

	[CompilerGenerated]
	private readonly string hwAltB7J75Y;

	[CompilerGenerated]
	private double[]? gbPltGTQjlM;

	[CompilerGenerated]
	private double[]? ec2lthetCe5;

	[CompilerGenerated]
	private double[]? hAxltwGVpod;

	[CompilerGenerated]
	private readonly IReadOnlyList<TownhouseFastModelCadLayerItem> qHMltQ6pgJK;

	[CompilerGenerated]
	private double Qyhlt6M6OKN;

	[CompilerGenerated]
	private double ybZltr6RjoA;

	[CompilerGenerated]
	private double a9TltX9vdef;

	[CompilerGenerated]
	private double Dgxlt0sixlM;

	private static object HfItIbQISQFm215FTX0B;

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return hwAltB7J75Y;
		}
	}

	public double[]? BasePoint
	{
		[CompilerGenerated]
		get
		{
			return gbPltGTQjlM;
		}
		[CompilerGenerated]
		private set
		{
			gbPltGTQjlM = value;
		}
	}

	public double[]? ScopeP1
	{
		[CompilerGenerated]
		get
		{
			return ec2lthetCe5;
		}
		[CompilerGenerated]
		private set
		{
			ec2lthetCe5 = value;
		}
	}

	public double[]? ScopeP2
	{
		[CompilerGenerated]
		get
		{
			return hAxltwGVpod;
		}
		[CompilerGenerated]
		private set
		{
			hAxltwGVpod = value;
		}
	}

	public IReadOnlyList<CadEntity> MasterEntities => VtQltcSyRai;

	public IReadOnlyList<CadEntity> Entities => IDGltTOcvIj;

	public IReadOnlyList<TownhouseFastModelCadLayerItem> Layers
	{
		[CompilerGenerated]
		get
		{
			return qHMltQ6pgJK;
		}
	}

	public double? ScopeMinX => g7klt3LNK82;

	public double? ScopeMaxX => aPwltZ23pMr;

	public double? ScopeMinY => mxYltPV90xZ;

	public double? ScopeMaxY => IHjltRQUY8c;

	public bool HasScopeCrop
	{
		get
		{
			if (!g7klt3LNK82.HasValue || !aPwltZ23pMr.HasValue || !mxYltPV90xZ.HasValue)
			{
				return false;
			}
			return IHjltRQUY8c.HasValue;
		}
	}

	public double? WorldScopeMinX
	{
		get
		{
			if (HasScopeCrop)
			{
				return g7klt3LNK82.Value * hYultvveo8R + xOsltJNBImA;
			}
			return null;
		}
	}

	public double? WorldScopeMaxX
	{
		get
		{
			if (HasScopeCrop)
			{
				return aPwltZ23pMr.Value * hYultvveo8R + xOsltJNBImA;
			}
			return null;
		}
	}

	public double? WorldScopeMinY
	{
		get
		{
			if (HasScopeCrop)
			{
				return mxYltPV90xZ.Value * hYultvveo8R + HPFltDTeRvn;
			}
			return null;
		}
	}

	public double? WorldScopeMaxY
	{
		get
		{
			if (HasScopeCrop)
			{
				return IHjltRQUY8c.Value * hYultvveo8R + HPFltDTeRvn;
			}
			return null;
		}
	}

	public double OffsetX
	{
		get
		{
			return xOsltJNBImA;
		}
		set
		{
			if (Math.Abs(xOsltJNBImA - value) > 0.001)
			{
				xOsltJNBImA = value;
				UEWltm8gDfs();
				CC8ltjYAiJD("OffsetX");
				CC8ltjYAiJD("StatusSummary");
			}
		}
	}

	public double OffsetY
	{
		get
		{
			return HPFltDTeRvn;
		}
		set
		{
			if (Math.Abs(HPFltDTeRvn - value) > 0.001)
			{
				HPFltDTeRvn = value;
				UEWltm8gDfs();
				CC8ltjYAiJD("OffsetY");
				CC8ltjYAiJD("StatusSummary");
			}
		}
	}

	public double RotationDeg
	{
		get
		{
			return Xfqltbg4UD3;
		}
		set
		{
			if (Math.Abs(Xfqltbg4UD3 - value) > 0.001)
			{
				Xfqltbg4UD3 = value;
				UEWltm8gDfs();
				CC8ltjYAiJD("RotationDeg");
				CC8ltjYAiJD("StatusSummary");
			}
		}
	}

	public double UnitScale
	{
		get
		{
			return hYultvveo8R;
		}
		set
		{
			if (Math.Abs(hYultvveo8R - value) > 0.0001)
			{
				hYultvveo8R = ((value <= 0.0) ? 1.0 : value);
				UEWltm8gDfs();
				CC8ltjYAiJD("UnitScale");
				CC8ltjYAiJD("StatusSummary");
			}
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return Qyhlt6M6OKN;
		}
		[CompilerGenerated]
		private set
		{
			Qyhlt6M6OKN = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return ybZltr6RjoA;
		}
		[CompilerGenerated]
		private set
		{
			ybZltr6RjoA = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return a9TltX9vdef;
		}
		[CompilerGenerated]
		private set
		{
			a9TltX9vdef = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return Dgxlt0sixlM;
		}
		[CompilerGenerated]
		private set
		{
			Dgxlt0sixlM = value;
		}
	}

	public bool HasContent => IDGltTOcvIj.Count > 0;

	public int TotalCount => IDGltTOcvIj.Count;

	public int MasterTotalCount => VtQltcSyRai.Count;

	public double MasterMinX
	{
		get
		{
			if (VtQltcSyRai.Count > 0)
			{
				return VtQltcSyRai.Min((CadEntity e) => e.MinX) * hYultvveo8R;
			}
			return 0.0;
		}
	}

	public double MasterMaxX
	{
		get
		{
			if (VtQltcSyRai.Count > 0)
			{
				return VtQltcSyRai.Max((CadEntity e) => e.MaxX) * hYultvveo8R;
			}
			return 0.0;
		}
	}

	public double MasterMinY
	{
		get
		{
			if (VtQltcSyRai.Count > 0)
			{
				return VtQltcSyRai.Min((CadEntity e) => e.MinY) * hYultvveo8R;
			}
			return 0.0;
		}
	}

	public double MasterMaxY
	{
		get
		{
			if (VtQltcSyRai.Count > 0)
			{
				return VtQltcSyRai.Max((CadEntity e) => e.MaxY) * hYultvveo8R;
			}
			return 0.0;
		}
	}

	public string StatusSummary
	{
		get
		{
			List<string> list = new List<string>();
			if (!HasScopeCrop)
			{
				list.Add("Toàn bộ file");
			}
			else
			{
				double num = (aPwltZ23pMr.Value - g7klt3LNK82.Value) * hYultvveo8R;
				double num2 = (IHjltRQUY8c.Value - mxYltPV90xZ.Value) * hYultvveo8R;
				list.Add($"Đã khoanh vùng ({num / 1000.0:F1}×{num2 / 1000.0:F1}m)");
			}
			if (!(Math.Abs(OffsetX) <= 0.1) || Math.Abs(OffsetY) > 0.1)
			{
				list.Add($"Mốc (ΔX={OffsetX:F0}, ΔY={OffsetY:F0}mm)");
			}
			if (!(Math.Abs(RotationDeg) <= 0.1))
			{
				list.Add($"Xoay {RotationDeg:F0}°");
			}
			if (Math.Abs(UnitScale - 1.0) > 0.001)
			{
				list.Add($"Tỷ lệ {UnitScale:0.###}x");
			}
			return string.Join(" · ", list);
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public CadUnderlayData(string string_1, double[]? basePoint, double[]? scopeP1, double[]? scopeP2, IReadOnlyList<CadEntity> ireadOnlyList_1, IReadOnlyList<TownhouseFastModelCadLayerItem> ireadOnlyList_2)
	{
		hwAltB7J75Y = string_1;
		BasePoint = basePoint;
		ScopeP1 = scopeP1;
		ScopeP2 = scopeP2;
		object obj;
		if (ireadOnlyList_1 != null)
		{
			obj = ireadOnlyList_1.ToList();
			if (obj != null)
			{
				goto IL_0041;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<CadEntity>();
		goto IL_0041;
		IL_0041:
		VtQltcSyRai = (List<CadEntity>)obj;
		IDGltTOcvIj = new List<CadEntity>(VtQltcSyRai);
		qHMltQ6pgJK = ireadOnlyList_2 ?? Array.Empty<TownhouseFastModelCadLayerItem>();
		if (scopeP1 != null && scopeP2 != null && scopeP1.Length >= 2 && scopeP2.Length >= 2)
		{
			g7klt3LNK82 = Math.Min(scopeP1[0], scopeP2[0]);
			aPwltZ23pMr = Math.Max(scopeP1[0], scopeP2[0]);
			mxYltPV90xZ = Math.Min(scopeP1[1], scopeP2[1]);
			IHjltRQUY8c = Math.Max(scopeP1[1], scopeP2[1]);
		}
		UEWltm8gDfs();
	}

	public IReadOnlyList<CadEntity> NeJltiuXwZ2()
	{
		if (VtQltcSyRai.Count != 0)
		{
			return VtQltcSyRai.Select((CadEntity cadEntity_0) => cadEntity_0.gPXlpwogmAo(hYultvveo8R, 0.0, 0.0, 0.0)).ToList();
		}
		return Array.Empty<CadEntity>();
	}

	public void AqLltejePas(double double_11, double double_12, double double_13, double double_14)
	{
		double num = Math.Min(double_11, double_12);
		double num2 = Math.Max(double_11, double_12);
		double num3 = Math.Min(double_13, double_14);
		double num4 = Math.Max(double_13, double_14);
		num -= xOsltJNBImA;
		num2 -= xOsltJNBImA;
		num3 -= HPFltDTeRvn;
		num4 -= HPFltDTeRvn;
		if (hYultvveo8R > 0.0001)
		{
			num /= hYultvveo8R;
			num2 /= hYultvveo8R;
			num3 /= hYultvveo8R;
			num4 /= hYultvveo8R;
		}
		g7klt3LNK82 = Math.Min(num, num2);
		aPwltZ23pMr = Math.Max(num, num2);
		mxYltPV90xZ = Math.Min(num3, num4);
		IHjltRQUY8c = Math.Max(num3, num4);
		ScopeP1 = new double[2] { g7klt3LNK82.Value, mxYltPV90xZ.Value };
		ScopeP2 = new double[2] { aPwltZ23pMr.Value, IHjltRQUY8c.Value };
		UEWltm8gDfs();
		CC8ltjYAiJD("HasScopeCrop");
		CC8ltjYAiJD("ScopeMinX");
		CC8ltjYAiJD("ScopeMaxX");
		CC8ltjYAiJD("ScopeMinY");
		CC8ltjYAiJD("ScopeMaxY");
		CC8ltjYAiJD("WorldScopeMinX");
		CC8ltjYAiJD("WorldScopeMaxX");
		CC8ltjYAiJD("WorldScopeMinY");
		CC8ltjYAiJD("WorldScopeMaxY");
		CC8ltjYAiJD("StatusSummary");
		CC8ltjYAiJD("TotalCount");
	}

	public void Qi6ltlAoCQi()
	{
		g7klt3LNK82 = null;
		aPwltZ23pMr = null;
		mxYltPV90xZ = null;
		IHjltRQUY8c = null;
		ScopeP1 = null;
		ScopeP2 = null;
		UEWltm8gDfs();
		CC8ltjYAiJD("HasScopeCrop");
		CC8ltjYAiJD("ScopeMinX");
		CC8ltjYAiJD("ScopeMaxX");
		CC8ltjYAiJD("ScopeMinY");
		CC8ltjYAiJD("ScopeMaxY");
		CC8ltjYAiJD("WorldScopeMinX");
		CC8ltjYAiJD("WorldScopeMaxX");
		CC8ltjYAiJD("WorldScopeMinY");
		CC8ltjYAiJD("WorldScopeMaxY");
		CC8ltjYAiJD("StatusSummary");
		CC8ltjYAiJD("TotalCount");
	}

	public void FY4ltMGeJdp(DraftPoint draftPoint_0, DraftPoint draftPoint_1)
	{
		OffsetX += draftPoint_1.X - draftPoint_0.X;
		OffsetY += draftPoint_1.Y - draftPoint_0.Y;
		BasePoint = new double[2] { draftPoint_0.X, draftPoint_0.Y };
	}

	public void O2Rlt91CCqc()
	{
		xOsltJNBImA = 0.0;
		HPFltDTeRvn = 0.0;
		Xfqltbg4UD3 = 0.0;
		BasePoint = null;
		UEWltm8gDfs();
		CC8ltjYAiJD("OffsetX");
		CC8ltjYAiJD("OffsetY");
		CC8ltjYAiJD("RotationDeg");
		CC8ltjYAiJD("StatusSummary");
	}

	public CadUnderlayData FRWltxxRiIP(string string_1)
	{
		CadUnderlayData cadUnderlayData2 = new CadUnderlayData(string_1, null, null, null, VtQltcSyRai, Layers);
		cadUnderlayData2.hYultvveo8R = hYultvveo8R;
		cadUnderlayData2.UEWltm8gDfs();
		return cadUnderlayData2;
	}

	private void UEWltm8gDfs()
	{
		if (VtQltcSyRai.Count == 0)
		{
			IDGltTOcvIj = new List<CadEntity>();
			return;
		}
		bool hasScopeCrop = HasScopeCrop;
		double num = g7klt3LNK82 ?? double.MinValue;
		double num2 = aPwltZ23pMr ?? double.MaxValue;
		double num3 = mxYltPV90xZ ?? double.MinValue;
		double num4 = IHjltRQUY8c ?? double.MaxValue;
		List<CadEntity> list = new List<CadEntity>(VtQltcSyRai.Count);
		foreach (CadEntity item in VtQltcSyRai)
		{
			if (!hasScopeCrop || (!(item.MaxX < num) && !(item.MinX > num2) && !(item.MaxY < num3) && !(item.MinY > num4)))
			{
				list.Add(item.gPXlpwogmAo(hYultvveo8R, xOsltJNBImA, HPFltDTeRvn, Xfqltbg4UD3));
			}
		}
		IDGltTOcvIj = list;
		if (IDGltTOcvIj.Count <= 0)
		{
			MinX = 0.0;
			MaxX = 0.0;
			MinY = 0.0;
			MaxY = 0.0;
			return;
		}
		MinX = IDGltTOcvIj.Min((CadEntity e) => e.MinX);
		MaxX = IDGltTOcvIj.Max((CadEntity e) => e.MaxX);
		MinY = IDGltTOcvIj.Min((CadEntity e) => e.MinY);
		MaxY = IDGltTOcvIj.Max((CadEntity e) => e.MaxY);
	}

	private void CC8ltjYAiJD([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private CadEntity MitltNg7clx(CadEntity cadEntity_0)
	{
		return cadEntity_0.gPXlpwogmAo(hYultvveo8R, 0.0, 0.0, 0.0);
	}

	internal static bool rZKIj7QIWCF3e5vxa8JA()
	{
		return HfItIbQISQFm215FTX0B == null;
	}
}
