
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public class PileSoilLayer : PileObservableBase
{
	private string H869gYJ0aK0 = "Lớp đất";

	private double Ysw9gd8Ztuv = 4.0;

	private int HwS9gpQ1hXf = 10;

	private double mnY9gt2LS87 = 0.3;

	private bool xnM9gzbD85t = true;

	private string eyL9aVgt9xA = "#2D3748";

	private static object TJDFp56sRWueBxxXA8jl;

	public string Name
	{
		get
		{
			return H869gYJ0aK0;
		}
		set
		{
			Jg19gEEACcY(ref H869gYJ0aK0, value, "Name");
		}
	}

	public double Thickness
	{
		get
		{
			return Ysw9gd8Ztuv;
		}
		set
		{
			Jg19gEEACcY(ref Ysw9gd8Ztuv, value, "Thickness");
		}
	}

	public int SPT
	{
		get
		{
			return HwS9gpQ1hXf;
		}
		set
		{
			Jg19gEEACcY(ref HwS9gpQ1hXf, value, "SPT");
		}
	}

	public double IL
	{
		get
		{
			return mnY9gt2LS87;
		}
		set
		{
			Jg19gEEACcY(ref mnY9gt2LS87, value, "IL");
		}
	}

	public bool IsCohesive
	{
		get
		{
			return xnM9gzbD85t;
		}
		set
		{
			Jg19gEEACcY(ref xnM9gzbD85t, value, "IsCohesive");
		}
	}

	public string ColorHex
	{
		get
		{
			return eyL9aVgt9xA;
		}
		set
		{
			Jg19gEEACcY(ref eyL9aVgt9xA, value, "ColorHex");
		}
	}

	public PileSoilLayer Msh9gFhEbAP()
	{
		return new PileSoilLayer
		{
			Name = Name,
			Thickness = Thickness,
			SPT = SPT,
			IL = IL,
			IsCohesive = IsCohesive,
			ColorHex = ColorHex
		};
	}

	internal static bool EWMPk76sJ2FGDGxTjrOV()
	{
		return TJDFp56sRWueBxxXA8jl == null;
	}
}
