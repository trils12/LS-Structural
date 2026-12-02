using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ColumnRebarConfigRow : ObservableObject
{
	[CompilerGenerated]
	private ColumnConfigRepository.MainRebarConfig mC5eiEITg3h;

	[CompilerGenerated]
	private ColumnConfigRepository.StirrupConfig T86ei4qsDDH;

	private string fQseiox4QTv;

	private int sfXeikresgj;

	private string l4IeiA4m4Kt;

	private int wdkeiFT9CJB;

	private int FVWeiYXk0gN;

	private double HRseid7ieQn;

	private double nj9eipL8je3;

	private double UEueitJZlKr;

	private string U65eizcJN8y;

	private static object trd1T7QMYscWPCiTJao6;

	public ColumnConfigRepository.MainRebarConfig SourceMainRebar
	{
		[CompilerGenerated]
		get
		{
			return mC5eiEITg3h;
		}
		[CompilerGenerated]
		set
		{
			mC5eiEITg3h = value;
		}
	}

	public ColumnConfigRepository.StirrupConfig SourceStirrup
	{
		[CompilerGenerated]
		get
		{
			return T86ei4qsDDH;
		}
		[CompilerGenerated]
		set
		{
			T86ei4qsDDH = value;
		}
	}

	public string Type
	{
		get
		{
			return fQseiox4QTv;
		}
		set
		{
			fQseiox4QTv = value;
			OnPropertyChanged("Type");
		}
	}

	public int StoryIndex
	{
		get
		{
			return sfXeikresgj;
		}
		set
		{
			sfXeikresgj = value;
			OnPropertyChanged("StoryIndex");
			if (SourceMainRebar != null)
			{
				SourceMainRebar.StoryIndex = value;
			}
			if (SourceStirrup != null)
			{
				SourceStirrup.StoryIndex = value;
			}
		}
	}

	public string Diameter
	{
		get
		{
			return l4IeiA4m4Kt;
		}
		set
		{
			l4IeiA4m4Kt = value;
			OnPropertyChanged("Diameter");
			if (SourceMainRebar != null)
			{
				SourceMainRebar.Diameter = value;
			}
			if (SourceStirrup != null)
			{
				SourceStirrup.Diameter = value;
			}
		}
	}

	public int QuantityB
	{
		get
		{
			return wdkeiFT9CJB;
		}
		set
		{
			wdkeiFT9CJB = value;
			OnPropertyChanged("QuantityB");
			OnPropertyChanged("TotalQuantity");
			if (SourceMainRebar != null)
			{
				SourceMainRebar.QuantityB = value;
			}
		}
	}

	public int QuantityH
	{
		get
		{
			return FVWeiYXk0gN;
		}
		set
		{
			FVWeiYXk0gN = value;
			OnPropertyChanged("QuantityH");
			OnPropertyChanged("TotalQuantity");
			if (SourceMainRebar != null)
			{
				SourceMainRebar.QuantityH = value;
			}
		}
	}

	public int TotalQuantity => wdkeiFT9CJB * 2 + Math.Max(0, (FVWeiYXk0gN - 2) * 2);

	public double SpacingSupport
	{
		get
		{
			return HRseid7ieQn;
		}
		set
		{
			HRseid7ieQn = value;
			OnPropertyChanged("SpacingSupport");
			if (SourceStirrup != null)
			{
				SourceStirrup.SpacingSupport = value;
			}
		}
	}

	public double SpacingCenter
	{
		get
		{
			return nj9eipL8je3;
		}
		set
		{
			nj9eipL8je3 = value;
			OnPropertyChanged("SpacingCenter");
			if (SourceStirrup != null)
			{
				SourceStirrup.SpacingCenter = value;
			}
		}
	}

	public double LapLength
	{
		get
		{
			return UEueitJZlKr;
		}
		set
		{
			UEueitJZlKr = value;
			OnPropertyChanged("LapLength");
			if (SourceMainRebar != null)
			{
				SourceMainRebar.LapLength = value;
			}
		}
	}

	public string Note
	{
		get
		{
			return U65eizcJN8y;
		}
		set
		{
			U65eizcJN8y = value;
			OnPropertyChanged("Note");
		}
	}

	internal static bool LEr6qfQMdg2T0WITyk6Y()
	{
		return trd1T7QMYscWPCiTJao6 == null;
	}
}
