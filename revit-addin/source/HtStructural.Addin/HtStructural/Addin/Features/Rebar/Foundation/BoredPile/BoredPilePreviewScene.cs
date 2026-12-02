using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPilePreviewScene
{
	private double WI3COEWnFIF = 1.0;

	[CompilerGenerated]
	private double lTtCO493Y2E = 900.0;

	[CompilerGenerated]
	private double Qs6COoX5cwr = 720.0;

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPilePreviewLine> CMfCOk97TGY = new ObservableCollection<BoredPilePreviewLine>();

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPilePreviewRect> ftGCOA0onRl = new ObservableCollection<BoredPilePreviewRect>();

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPilePreviewEllipse> x55COF93jC2 = new ObservableCollection<BoredPilePreviewEllipse>();

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPilePreviewText> ma8COY10aiV = new ObservableCollection<BoredPilePreviewText>();

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPileHitRegion> RpdCOddfoyv = new ObservableCollection<BoredPileHitRegion>();

	private static object QwAntiwdnD8petpGgVwQ;

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return lTtCO493Y2E;
		}
		[CompilerGenerated]
		set
		{
			lTtCO493Y2E = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return Qs6COoX5cwr;
		}
		[CompilerGenerated]
		set
		{
			Qs6COoX5cwr = value;
		}
	}

	public ObservableCollection<BoredPilePreviewLine> Lines
	{
		[CompilerGenerated]
		get
		{
			return CMfCOk97TGY;
		}
	}

	public ObservableCollection<BoredPilePreviewRect> Rectangles
	{
		[CompilerGenerated]
		get
		{
			return ftGCOA0onRl;
		}
	}

	public ObservableCollection<BoredPilePreviewEllipse> Ellipses
	{
		[CompilerGenerated]
		get
		{
			return x55COF93jC2;
		}
	}

	public ObservableCollection<BoredPilePreviewText> Texts
	{
		[CompilerGenerated]
		get
		{
			return ma8COY10aiV;
		}
	}

	public ObservableCollection<BoredPileHitRegion> HitRegions
	{
		[CompilerGenerated]
		get
		{
			return RpdCOddfoyv;
		}
	}

	public void YvWCOgIkSlq(string string_0)
	{
		bool flag = !string.IsNullOrEmpty(string_0);
		foreach (BoredPilePreviewLine line in Lines)
		{
			bool flag2 = (line.IsSelected = flag && line.GroupKey == string_0);
			if (!flag)
			{
				line.Opacity = 1.0;
			}
			else if (flag2)
			{
				line.Opacity = 1.0;
			}
			else if (line.Category == "MainBar" || line.Category == "ShopBar" || line.Category == "Spiral" || line.Category == "Ring" || line.Category == "Splice")
			{
				line.Opacity = 0.2;
			}
			else
			{
				line.Opacity = 0.55;
			}
		}
		foreach (BoredPilePreviewRect rectangle in Rectangles)
		{
			bool flag4 = (rectangle.IsSelected = flag && rectangle.GroupKey == string_0);
			BoredPilePreviewRect boredPilePreviewRect = rectangle;
			double opacity;
			if (!flag | flag4)
			{
				opacity = 1.0;
			}
			else
			{
				opacity = ((!(rectangle.Category == "Spiral")) ? 0.55 : 0.2);
			}
			boredPilePreviewRect.Opacity = opacity;
		}
		foreach (BoredPilePreviewEllipse ellipsis in Ellipses)
		{
			bool flag6 = (ellipsis.IsSelected = flag && ellipsis.GroupKey == string_0);
			if (flag)
			{
				if (flag6)
				{
					ellipsis.Opacity = 1.0;
				}
				else if (!(ellipsis.Category == "MainBar") && !(ellipsis.Category == "Spiral") && !(ellipsis.Category == "Ring") && !(ellipsis.Category == "Tube"))
				{
					ellipsis.Opacity = 0.55;
				}
				else
				{
					ellipsis.Opacity = 0.22;
				}
			}
			else
			{
				ellipsis.Opacity = 1.0;
			}
		}
		foreach (BoredPilePreviewText text in Texts)
		{
			bool flag8 = (text.IsSelected = flag && text.GroupKey == string_0);
			text.Opacity = ((!(!flag | flag8) && !(text.Category == "Structure")) ? 0.35 : 1.0);
		}
		rx5COaAgndF(WI3COEWnFIF);
	}

	public void rx5COaAgndF(double double_3)
	{
		WI3COEWnFIF = ((double_3 > 0.001) ? double_3 : 1.0);
		foreach (BoredPilePreviewLine line in Lines)
		{
			if (line.Category == "Dimension" || line.Category == "Structure" || line.Category == "Legend")
			{
				line.Thickness = line.BaseThickness;
			}
			else
			{
				line.Thickness = line.BaseThickness + ((!line.IsSelected) ? 0.0 : 0.8);
			}
		}
		foreach (BoredPilePreviewRect rectangle in Rectangles)
		{
			rectangle.Thickness = rectangle.BaseThickness;
		}
		foreach (BoredPilePreviewEllipse ellipsis in Ellipses)
		{
			if (!(ellipsis.Category == "Structure"))
			{
				ellipsis.Thickness = ellipsis.BaseThickness + ((!ellipsis.IsSelected) ? 0.0 : 0.8);
			}
			else
			{
				ellipsis.Thickness = ellipsis.BaseThickness;
			}
		}
		foreach (BoredPilePreviewText text in Texts)
		{
			text.FontSize = text.BaseFontSize;
		}
	}

	public string vVDCOKbCESH(double double_3, double double_4, double double_5, double double_6)
	{
		double num = ((double_6 > 0.001) ? double_6 : 1.0);
		double tolerance = double_5 / num;
		for (int num2 = HitRegions.Count - 1; num2 >= 0; num2--)
		{
			if (HitRegions[num2].Contains(double_3, double_4, tolerance))
			{
				return HitRegions[num2].GroupKey;
			}
		}
		return "";
	}

	internal static bool dLFRsOwdsw2BH1XZKX35()
	{
		return QwAntiwdnD8petpGgVwQ == null;
	}
}
