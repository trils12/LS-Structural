using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public sealed class SquarePilePreviewScene : ObservableObject
{
	[CompilerGenerated]
	private double j7ciqt8MkJY = 800.0;

	[CompilerGenerated]
	private double oGtiqzCjX4K = 900.0;

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePilePreviewLine> KMVigVQHUfI = new ObservableCollection<SquarePilePreviewLine>();

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePilePreviewRect> GN4ignuwTf1 = new ObservableCollection<SquarePilePreviewRect>();

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePilePreviewEllipse> fZrigsGFae4 = new ObservableCollection<SquarePilePreviewEllipse>();

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePilePreviewPolygon> tXfigHwuumE = new ObservableCollection<SquarePilePreviewPolygon>();

	[CompilerGenerated]
	private readonly ObservableCollection<SquarePilePreviewText> hEjigUMH8Hq = new ObservableCollection<SquarePilePreviewText>();

	[CompilerGenerated]
	private readonly List<SquarePileHitRegion> aeZigLBkjvZ = new List<SquarePileHitRegion>();

	internal static object SmwbR0QLiSmpRd87UCBo;

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return j7ciqt8MkJY;
		}
		[CompilerGenerated]
		set
		{
			j7ciqt8MkJY = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return oGtiqzCjX4K;
		}
		[CompilerGenerated]
		set
		{
			oGtiqzCjX4K = value;
		}
	}

	public ObservableCollection<SquarePilePreviewLine> Lines
	{
		[CompilerGenerated]
		get
		{
			return KMVigVQHUfI;
		}
	}

	public ObservableCollection<SquarePilePreviewRect> Rectangles
	{
		[CompilerGenerated]
		get
		{
			return GN4ignuwTf1;
		}
	}

	public ObservableCollection<SquarePilePreviewEllipse> Ellipses
	{
		[CompilerGenerated]
		get
		{
			return fZrigsGFae4;
		}
	}

	public ObservableCollection<SquarePilePreviewPolygon> Polygons
	{
		[CompilerGenerated]
		get
		{
			return tXfigHwuumE;
		}
	}

	public ObservableCollection<SquarePilePreviewText> Texts
	{
		[CompilerGenerated]
		get
		{
			return hEjigUMH8Hq;
		}
	}

	public List<SquarePileHitRegion> HitRegions
	{
		[CompilerGenerated]
		get
		{
			return aeZigLBkjvZ;
		}
	}

	public void YpQiqpAidAC(string string_0)
	{
		bool flag = !string.IsNullOrWhiteSpace(string_0) && string_0 != "ALL";
		foreach (SquarePilePreviewLine line in Lines)
		{
			if (!(line.Category == "Dimension"))
			{
				bool flag2 = !flag || string.Equals(line.GroupKey, string_0, StringComparison.OrdinalIgnoreCase);
				line.Opacity = (flag2 ? 1.0 : 0.2);
				line.Thickness = ((flag2 & flag) ? (line.BaseThickness + 1.5) : line.BaseThickness);
			}
			else
			{
				line.Opacity = 1.0;
				line.Thickness = line.BaseThickness;
			}
		}
		foreach (SquarePilePreviewRect rectangle in Rectangles)
		{
			bool flag3 = !flag || string.Equals(rectangle.GroupKey, string_0, StringComparison.OrdinalIgnoreCase);
			rectangle.Opacity = ((!flag3) ? 0.2 : 1.0);
			rectangle.Thickness = ((!(flag3 & flag)) ? rectangle.BaseThickness : (rectangle.BaseThickness + 1.5));
		}
		foreach (SquarePilePreviewEllipse ellipsis in Ellipses)
		{
			bool flag4 = !flag || string.Equals(ellipsis.GroupKey, string_0, StringComparison.OrdinalIgnoreCase);
			ellipsis.Opacity = (flag4 ? 1.0 : 0.2);
		}
		foreach (SquarePilePreviewPolygon polygon in Polygons)
		{
			bool flag5 = !flag || string.Equals(polygon.GroupKey, string_0, StringComparison.OrdinalIgnoreCase);
			polygon.Opacity = ((!flag5) ? 0.2 : 1.0);
			polygon.Thickness = ((flag5 & flag) ? (polygon.BaseThickness + 1.5) : polygon.BaseThickness);
		}
		foreach (SquarePilePreviewText text in Texts)
		{
			if (!(text.Category == "Dimension"))
			{
				bool flag6 = !flag || string.Equals(text.GroupKey, string_0, StringComparison.OrdinalIgnoreCase);
				text.Opacity = ((!flag6) ? 0.25 : 1.0);
			}
			else
			{
				text.Opacity = 1.0;
			}
		}
	}

	internal static bool yoeq8LQLeYTAuM6rEYh4()
	{
		return SmwbR0QLiSmpRd87UCBo == null;
	}
}
