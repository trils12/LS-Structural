using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public class JointPad
{
	private static object EXCH8D6LfCWZ5A1KiFqc;

	public double CenterX { get; set; }

	public double CenterY { get; set; }

	public double WidthX { get; set; }

	public double WidthY { get; set; }

	public List<StripCoordinate> Profile
	{
		get
		{
			double num = WidthX / 2.0;
			double num2 = WidthY / 2.0;
			return new List<StripCoordinate>
			{
				new StripCoordinate(CenterX - num, CenterY - num2),
				new StripCoordinate(CenterX + num, CenterY - num2),
				new StripCoordinate(CenterX + num, CenterY + num2),
				new StripCoordinate(CenterX - num, CenterY + num2)
			};
		}
	}

	internal static bool uPMngk6LItlloF7nloxf()
	{
		return EXCH8D6LfCWZ5A1KiFqc == null;
	}
}
