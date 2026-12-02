using System;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabDrawingCanvas : FrameworkElement, IDisposable
{
	private readonly VisualCollection nods0RiIivH;

	private DrawingVisual p7xs0JOZiYb;

	private bool HIis0D5xPvH;

	private static object kebNOIwMuNSNAwNe0AK0;

	protected override int VisualChildrenCount => nods0RiIivH.Count;

	public SlabDrawingCanvas()
	{
		nods0RiIivH = new VisualCollection(this);
		p7xs0JOZiYb = new DrawingVisual();
		nods0RiIivH.Add(p7xs0JOZiYb);
	}

	public void Redraw(Action<DrawingContext> drawAction)
	{
		if (HIis0D5xPvH || p7xs0JOZiYb == null)
		{
			return;
		}
		using DrawingContext obj = p7xs0JOZiYb.RenderOpen();
		drawAction?.Invoke(obj);
	}

	public void Clear()
	{
		if (HIis0D5xPvH || p7xs0JOZiYb == null)
		{
			return;
		}
		using (p7xs0JOZiYb.RenderOpen())
		{
		}
	}

	public void Dispose()
	{
		if (!HIis0D5xPvH)
		{
			nods0RiIivH.Clear();
			p7xs0JOZiYb = null;
			HIis0D5xPvH = true;
		}
	}

	protected override Visual GetVisualChild(int index)
	{
		if (index < 0 || index >= nods0RiIivH.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		return nods0RiIivH[index];
	}

	internal static bool FK4dMBwM1MS1yKQVpUCQ()
	{
		return kebNOIwMuNSNAwNe0AK0 == null;
	}
}
