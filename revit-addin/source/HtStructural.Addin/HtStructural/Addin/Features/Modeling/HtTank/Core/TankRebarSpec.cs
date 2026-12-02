namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class TankRebarSpec
{
	internal static object kC0pJEQThBnijgFcyRiv;

	public int Dia { get; set; }

	public double Spacing { get; set; }

	public double SpacingY { get; set; }

	public int Count { get; set; }

	public bool IsEnabled
	{
		get
		{
			if (Dia <= 0)
			{
				return false;
			}
			return Spacing > 0.0;
		}
	}

	public TankRebarSpec()
	{
	}

	public TankRebarSpec(int dia, double spacing, double spacingY = 0.0, int count = 0)
	{
		Dia = dia;
		Spacing = spacing;
		SpacingY = spacingY;
		Count = count;
	}

	internal static bool OE6lvZQTwvH9foa688uS()
	{
		return kC0pJEQThBnijgFcyRiv == null;
	}
}
