using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class SheetViewPlacement
{
	public int JiVT3QQGQI8;

	public string lfqT36P49bV = string.Empty;

	public bool lBET3rWG4Ne;

	public DrawingViewDef uJWT3XIls78 = new DrawingViewDef();

	public double SufT30BaJOO;

	public double ugcT32IDRCI;

	public double K = 1.0;

	public double XBKT3fr89jI;

	public double hwsT3ID7vAx;

	public double Width;

	public double Height;

	public Rect x5IT3yhYw7K;

	internal static object cp3PjHrMAjKpjq9IYii8;

	public Rect GeoRect
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			return new Rect(SufT30BaJOO, ugcT32IDRCI, Width * K, Height * K);
		}
	}

	public V2 w1iT3Gwhghr(double double_4, double double_5)
	{
		return new V2((double_4 - SufT30BaJOO) / K + XBKT3fr89jI, (double_5 - ugcT32IDRCI) / K + hwsT3ID7vAx);
	}

	public double OasT3heArv3(double double_4)
	{
		return SufT30BaJOO + (double_4 - XBKT3fr89jI) * K;
	}

	public double DOjT3wRFIQj(double double_4)
	{
		return ugcT32IDRCI + (double_4 - hwsT3ID7vAx) * K;
	}

	internal static bool JHaUYFrMFjbvZW6jydbx()
	{
		return cp3PjHrMAjKpjq9IYii8 == null;
	}
}
