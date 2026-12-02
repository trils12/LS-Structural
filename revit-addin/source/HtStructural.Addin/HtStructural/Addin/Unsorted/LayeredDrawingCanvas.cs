using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public class LayeredDrawingCanvas : FrameworkElement
{
	private readonly VisualCollection LmXjHKqma4w;

	[CompilerGenerated]
	private readonly DrawingVisual QlijHE87jqM;

	[CompilerGenerated]
	private readonly DrawingVisual J2XjH4vh0Zs;

	private static object GoJGdZ6XiGdWsHeIo9nE;

	public DrawingVisual StaticLayer
	{
		[CompilerGenerated]
		get
		{
			return QlijHE87jqM;
		}
	}

	public DrawingVisual DynamicLayer
	{
		[CompilerGenerated]
		get
		{
			return J2XjH4vh0Zs;
		}
	}

	protected override int VisualChildrenCount => LmXjHKqma4w.Count;

	public LayeredDrawingCanvas()
	{
		LmXjHKqma4w = new VisualCollection(this);
		QlijHE87jqM = new DrawingVisual();
		J2XjH4vh0Zs = new DrawingVisual();
		LmXjHKqma4w.Add(StaticLayer);
		LmXjHKqma4w.Add(DynamicLayer);
	}

	protected override Visual GetVisualChild(int index)
	{
		if (index < 0 || index >= LmXjHKqma4w.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return LmXjHKqma4w[index];
	}

	public void QwnjHqhg1Bk(Action<DrawingContext> action_0)
	{
		if (action_0 != null)
		{
			using (DrawingContext obj = StaticLayer.RenderOpen())
			{
				action_0(obj);
			}
		}
	}

	public void V7qjHgKOgrm(Action<DrawingContext> action_0)
	{
		if (action_0 != null)
		{
			using (DrawingContext obj = DynamicLayer.RenderOpen())
			{
				action_0(obj);
			}
		}
	}

	public void dbGjHaBmYSU()
	{
		using (DynamicLayer.RenderOpen())
		{
		}
	}

	internal static bool kUYkmK6Xeaq4Z497L7Cb()
	{
		return GoJGdZ6XiGdWsHeIo9nE == null;
	}
}
