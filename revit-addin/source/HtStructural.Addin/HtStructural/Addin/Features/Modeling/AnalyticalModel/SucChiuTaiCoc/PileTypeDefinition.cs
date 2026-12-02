using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public class PileTypeDefinition : PileObservableBase
{
	private string LBq9avto3d7 = "P1";

	private string SoC9aBSCAOU = "C35x35";

	private bool REP9aGm7A8P = true;

	private string has9ahqnCbM = "CocDongEp";

	private string mND9awk0c7j = "Vuong";

	private double RX69aQgisM0 = 350.0;

	private double iKo9a6g4IA6 = 14.0;

	private string EIB9arCBHRB = "B25";

	private string RRJ9aXTyCbJ = "CB400-V";

	private int wZk9a0jRw2V = 4;

	private int ViZ9a27DBNH = 20;

	private double E009af3OM2F = 510000.0;

	private static object YMGFv56sQJf3idhInP7W;

	public string Id
	{
		get
		{
			return LBq9avto3d7;
		}
		set
		{
			Jg19gEEACcY(ref LBq9avto3d7, value, "Id");
		}
	}

	public string Name
	{
		get
		{
			return SoC9aBSCAOU;
		}
		set
		{
			Jg19gEEACcY(ref SoC9aBSCAOU, value, "Name");
		}
	}

	public bool Checked
	{
		get
		{
			return REP9aGm7A8P;
		}
		set
		{
			Jg19gEEACcY(ref REP9aGm7A8P, value, "Checked");
		}
	}

	public bool IsSelected
	{
		get
		{
			return Checked;
		}
		set
		{
			Checked = value;
		}
	}

	public string Type
	{
		get
		{
			return has9ahqnCbM;
		}
		set
		{
			Jg19gEEACcY(ref has9ahqnCbM, value, "Type");
		}
	}

	public string Shape
	{
		get
		{
			return mND9awk0c7j;
		}
		set
		{
			if (Jg19gEEACcY(ref mND9awk0c7j, value, "Shape"))
			{
				OnPropertyChanged("ShapeDisplay");
			}
		}
	}

	public double D
	{
		get
		{
			return RX69aQgisM0;
		}
		set
		{
			if (Jg19gEEACcY(ref RX69aQgisM0, value, "D"))
			{
				OnPropertyChanged("ShapeDisplay");
			}
		}
	}

	public double L
	{
		get
		{
			return iKo9a6g4IA6;
		}
		set
		{
			Jg19gEEACcY(ref iKo9a6g4IA6, value, "L");
		}
	}

	public string Conc
	{
		get
		{
			return EIB9arCBHRB;
		}
		set
		{
			Jg19gEEACcY(ref EIB9arCBHRB, value, "Conc");
		}
	}

	public string SteelGrade
	{
		get
		{
			return RRJ9aXTyCbJ;
		}
		set
		{
			Jg19gEEACcY(ref RRJ9aXTyCbJ, value, "SteelGrade");
		}
	}

	public int RebarCount
	{
		get
		{
			return wZk9a0jRw2V;
		}
		set
		{
			if (Jg19gEEACcY(ref wZk9a0jRw2V, value, "RebarCount"))
			{
				OnPropertyChanged("AsCm2");
				OnPropertyChanged("RebarDisplay");
			}
		}
	}

	public int RebarDia
	{
		get
		{
			return ViZ9a27DBNH;
		}
		set
		{
			if (Jg19gEEACcY(ref ViZ9a27DBNH, value, "RebarDia"))
			{
				OnPropertyChanged("AsCm2");
				OnPropertyChanged("RebarDisplay");
			}
		}
	}

	public double UnitPrice
	{
		get
		{
			return E009af3OM2F;
		}
		set
		{
			if (Jg19gEEACcY(ref E009af3OM2F, value, "UnitPrice"))
			{
				OnPropertyChanged("PriceDisplay");
			}
		}
	}

	public double AsCm2 => Math.Round((double)RebarCount * Math.PI * Math.Pow((double)RebarDia / 10.0, 2.0) / 4.0, 1);

	public string ShapeDisplay
	{
		get
		{
			if (Shape == "Vuong")
			{
				return $"{D}x{D}";
			}
			return $"D{D}";
		}
	}

	public string RebarDisplay => $"{RebarCount}D{RebarDia}";

	public string PriceDisplay => $"{UnitPrice / 1000.0:N0}k/m";

	public PileTypeDefinition YAi9ab9MOHy()
	{
		return new PileTypeDefinition
		{
			Id = "P" + DateTime.Now.Ticks,
			Name = Name + " (Copy)",
			Checked = Checked,
			Type = Type,
			Shape = Shape,
			D = D,
			L = L,
			Conc = Conc,
			SteelGrade = SteelGrade,
			RebarCount = RebarCount,
			RebarDia = RebarDia,
			UnitPrice = UnitPrice
		};
	}

	internal static bool JjUi276s65wlnW1KIjwJ()
	{
		return YMGFv56sQJf3idhInP7W == null;
	}
}
