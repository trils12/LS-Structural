using System;

namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class StairManualAnnotation
{
	internal static object RjMKfsQJ5NpcEI1rKk7R;

	public string Id { get; set; } = Guid.NewGuid().ToString("N");

	public StairManualKind Kind { get; set; }

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public double Position { get; set; }

	public string Text { get; set; } = string.Empty;

	public string RefPartId { get; set; } = string.Empty;

	public string RefMark { get; set; } = string.Empty;

	internal static bool QyV8wpQJutwRVniyCqA9()
	{
		return RjMKfsQJ5NpcEI1rKk7R == null;
	}
}
