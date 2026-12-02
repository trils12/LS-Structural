using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

public class DrawingVisualHost : FrameworkElement
{
	private readonly VisualCollection ttJjEXeatD1;

	[CompilerGenerated]
	private readonly DrawingVisual RVfjE0j8oIv;

	internal static object nFqK1O6ur1avlZFxsttw;

	public DrawingVisual Visual
	{
		[CompilerGenerated]
		get
		{
			return RVfjE0j8oIv;
		}
	}

	protected override int VisualChildrenCount => ttJjEXeatD1.Count;

	public DrawingVisualHost()
	{
		RVfjE0j8oIv = new DrawingVisual();
		ttJjEXeatD1 = new VisualCollection(this) { Visual };
	}

	protected override Visual GetVisualChild(int index)
	{
		return ttJjEXeatD1[index];
	}

	internal static bool ByA06y6uXv8sx4CGn07c()
	{
		return nFqK1O6ur1avlZFxsttw == null;
	}
}
