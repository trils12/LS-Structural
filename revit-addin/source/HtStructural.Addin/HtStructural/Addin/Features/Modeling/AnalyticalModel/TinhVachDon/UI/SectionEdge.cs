
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public sealed class SectionEdge
{
	public Vec2 A;

	public Vec2 B;

	internal static object dZdXfk6qXIhe7t9APAsU;

	public double Length => (B - A).Length;

	public Vec2 Unit => (B - A) * (1.0 / Length);

	public Vec2 Normal => new Vec2(0.0 - Unit.Y, Unit.X);

	internal static bool ROKvaR6q0mQWpR5B1lmP()
	{
		return dZdXfk6qXIhe7t9APAsU == null;
	}
}
