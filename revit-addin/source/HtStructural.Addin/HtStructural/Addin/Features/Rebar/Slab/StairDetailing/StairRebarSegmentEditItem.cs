using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairRebarSegmentEditItem : ObservableObject
{
	private double UZkHtiBUmBj;

	private bool PlWHteljK2j;

	[CompilerGenerated]
	private readonly int JgwHtlhcqCW;

	[CompilerGenerated]
	private readonly string WYiHtM14VA4;

	[CompilerGenerated]
	private readonly RebarSegmentEditKind Y4PHt9UOpdD;

	[CompilerGenerated]
	private readonly string zjoHtxGpZnv;

	[CompilerGenerated]
	private Action<StairRebarSegmentEditItem, double, double> hqOHtmshHBh;

	private double vDjHtjpOI3S;

	private bool TfnHtNmvZOr;

	[CompilerGenerated]
	private string WIMHtcMCvWV = "";

	[CompilerGenerated]
	private Action<StairRebarSegmentEditItem, double> CdnHtTpJgi1;

	private static object BKFa2TwccwROBbEqTlOK;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return JgwHtlhcqCW;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return WYiHtM14VA4;
		}
	}

	public RebarSegmentEditKind EditKind
	{
		[CompilerGenerated]
		get
		{
			return Y4PHt9UOpdD;
		}
	}

	public bool IsEditable => EditKind != RebarSegmentEditKind.None;

	public string EditHint
	{
		[CompilerGenerated]
		get
		{
			return zjoHtxGpZnv;
		}
	}

	public double LengthMm
	{
		get
		{
			return UZkHtiBUmBj;
		}
		set
		{
			if (Math.Abs(UZkHtiBUmBj - value) >= 0.01)
			{
				double uZkHtiBUmBj = UZkHtiBUmBj;
				UZkHtiBUmBj = value;
				OnPropertyChanged("LengthMm");
				if (!PlWHteljK2j)
				{
					LengthCommitted?.Invoke(this, uZkHtiBUmBj, value);
				}
			}
		}
	}

	public Action<StairRebarSegmentEditItem, double, double> LengthCommitted
	{
		[CompilerGenerated]
		get
		{
			return hqOHtmshHBh;
		}
		[CompilerGenerated]
		set
		{
			hqOHtmshHBh = value;
		}
	}

	public double OffsetMm
	{
		get
		{
			return vDjHtjpOI3S;
		}
		set
		{
			if (!double.IsNaN(value) && !double.IsInfinity(value) && Math.Abs(vDjHtjpOI3S - value) >= 0.01)
			{
				vDjHtjpOI3S = value;
				OnPropertyChanged("OffsetMm");
				if (!TfnHtNmvZOr)
				{
					OffsetCommitted?.Invoke(this, value);
				}
			}
		}
	}

	public string OffsetHint
	{
		[CompilerGenerated]
		get
		{
			return WIMHtcMCvWV;
		}
		[CompilerGenerated]
		set
		{
			WIMHtcMCvWV = value;
		}
	}

	public Action<StairRebarSegmentEditItem, double> OffsetCommitted
	{
		[CompilerGenerated]
		get
		{
			return CdnHtTpJgi1;
		}
		[CompilerGenerated]
		set
		{
			CdnHtTpJgi1 = value;
		}
	}

	public StairRebarSegmentEditItem(int int_1, string string_3, double double_2, RebarSegmentEditKind rebarSegmentEditKind_1, string string_4)
	{
		JgwHtlhcqCW = int_1;
		WYiHtM14VA4 = string_3;
		UZkHtiBUmBj = double_2;
		Y4PHt9UOpdD = rebarSegmentEditKind_1;
		zjoHtxGpZnv = string_4;
	}

	public void aWfHtLvtX2B(double double_2)
	{
		TfnHtNmvZOr = true;
		OffsetMm = double_2;
		TfnHtNmvZOr = false;
	}

	public void SgdHtCbnboa(double double_2)
	{
		PlWHteljK2j = true;
		LengthMm = double_2;
		PlWHteljK2j = false;
	}

	internal static bool S7jBnewcTxMuS7VkFQfa()
	{
		return BKFa2TwccwROBbEqTlOK == null;
	}
}
