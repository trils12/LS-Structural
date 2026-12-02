using System;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class ManualDim
{
	private static object q2rfxRr9Pj3y0xKXL59b;

	public string Id { get; set; } = Guid.NewGuid().ToString("N");

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public bool Horizontal { get; set; } = true;

	public bool Aligned { get; set; }

	public double Pos { get; set; }

	public string Text { get; set; } = string.Empty;

	internal static bool ulWwjBr9RBZyQlaiStbR()
	{
		return q2rfxRr9Pj3y0xKXL59b == null;
	}
}
