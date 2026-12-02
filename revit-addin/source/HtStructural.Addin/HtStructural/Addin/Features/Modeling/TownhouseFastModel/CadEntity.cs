using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CadEntity
{
	[CompilerGenerated]
	private readonly string AcLlp64YmOa;

	[CompilerGenerated]
	private readonly CadEntityType vZ8lprCxrV8;

	[CompilerGenerated]
	private readonly string FptlpXENNc7;

	[CompilerGenerated]
	private readonly byte faElp0OkKp1;

	[CompilerGenerated]
	private readonly byte EyMlp2Ad2bY;

	[CompilerGenerated]
	private readonly byte J2glpf66rPB;

	[CompilerGenerated]
	private readonly int vqblpI0nE7g;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> SOUlpyZAKK4;

	[CompilerGenerated]
	private readonly bool T6QlpSbZ6Ps;

	[CompilerGenerated]
	private readonly string? NGxlpWLCUVa;

	[CompilerGenerated]
	private readonly double HVKlp8koxJV;

	[CompilerGenerated]
	private readonly double g0olp5g9Nui;

	[CompilerGenerated]
	private DraftPoint dZHlpuCdTGP;

	[CompilerGenerated]
	private double gT1lp1QHj41;

	[CompilerGenerated]
	private double xkSlp7ICacH;

	[CompilerGenerated]
	private double YZNlpOVH7V4;

	[CompilerGenerated]
	private double eGUlpqyfJAh;

	[CompilerGenerated]
	private double YL3lpgtbG6R;

	[CompilerGenerated]
	private double AnclpaXFCUx;

	[CompilerGenerated]
	private double QS9lpKvnXDQ;

	[CompilerGenerated]
	private double rdIlpE9J9mq;

	[CompilerGenerated]
	private bool P5Slp4DX33J;

	private static object abNs75QIX2JGDDe61oC1;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return AcLlp64YmOa;
		}
	}

	public CadEntityType EntityType
	{
		[CompilerGenerated]
		get
		{
			return vZ8lprCxrV8;
		}
	}

	public string LayerName
	{
		[CompilerGenerated]
		get
		{
			return FptlpXENNc7;
		}
	}

	public byte R
	{
		[CompilerGenerated]
		get
		{
			return faElp0OkKp1;
		}
	}

	public byte G
	{
		[CompilerGenerated]
		get
		{
			return EyMlp2Ad2bY;
		}
	}

	public byte B
	{
		[CompilerGenerated]
		get
		{
			return J2glpf66rPB;
		}
	}

	public int AciColor
	{
		[CompilerGenerated]
		get
		{
			return vqblpI0nE7g;
		}
	}

	public IReadOnlyList<DraftPoint> Points
	{
		[CompilerGenerated]
		get
		{
			return SOUlpyZAKK4;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return T6QlpSbZ6Ps;
		}
	}

	public string? TextContent
	{
		[CompilerGenerated]
		get
		{
			return NGxlpWLCUVa;
		}
	}

	public double TextHeight
	{
		[CompilerGenerated]
		get
		{
			return HVKlp8koxJV;
		}
	}

	public double RotationDeg
	{
		[CompilerGenerated]
		get
		{
			return g0olp5g9Nui;
		}
	}

	public DraftPoint Center
	{
		[CompilerGenerated]
		get
		{
			return dZHlpuCdTGP;
		}
		[CompilerGenerated]
		private set
		{
			dZHlpuCdTGP = value;
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return gT1lp1QHj41;
		}
		[CompilerGenerated]
		private set
		{
			gT1lp1QHj41 = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return xkSlp7ICacH;
		}
		[CompilerGenerated]
		private set
		{
			xkSlp7ICacH = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return YZNlpOVH7V4;
		}
		[CompilerGenerated]
		private set
		{
			YZNlpOVH7V4 = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return eGUlpqyfJAh;
		}
		[CompilerGenerated]
		private set
		{
			eGUlpqyfJAh = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return YL3lpgtbG6R;
		}
		[CompilerGenerated]
		private set
		{
			YL3lpgtbG6R = value;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return AnclpaXFCUx;
		}
		[CompilerGenerated]
		private set
		{
			AnclpaXFCUx = value;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return QS9lpKvnXDQ;
		}
		[CompilerGenerated]
		private set
		{
			QS9lpKvnXDQ = value;
		}
	}

	public double AreaMm2
	{
		[CompilerGenerated]
		get
		{
			return rdIlpE9J9mq;
		}
		[CompilerGenerated]
		private set
		{
			rdIlpE9J9mq = value;
		}
	}

	public bool IsRectangle
	{
		[CompilerGenerated]
		get
		{
			return P5Slp4DX33J;
		}
		[CompilerGenerated]
		private set
		{
			P5Slp4DX33J = value;
		}
	}

	public Color Color => Color.FromRgb(R, G, B);

	public string SummaryText
	{
		get
		{
			if (EntityType != CadEntityType.Text && EntityType != CadEntityType.MText)
			{
				if (!IsRectangle)
				{
					if (EntityType != CadEntityType.Line)
					{
						if (!IsClosed)
						{
							return $"{EntityType}: {Points.Count} điểm (L={LengthMm:F0} mm)";
						}
						return $"Polyline kín: {Points.Count} đỉnh (S={AreaMm2 / 1000000.0:F2} m²)";
					}
					return $"Line: L={LengthMm:F0} mm";
				}
				return $"Chữ nhật: {WidthMm:F0} × {DepthMm:F0} mm (S={AreaMm2 / 1000000.0:F3} m²)";
			}
			return $"Text: \"{TextContent}\" (h={TextHeight:F0})";
		}
	}

	public CadEntity(string string_2, CadEntityType cadEntityType_1, string string_3, byte byte_3, byte byte_4, byte byte_5, int int_1, IReadOnlyList<DraftPoint> ireadOnlyList_1, bool bool_2 = false, string? textContent = null, double double_10 = 0.0, double double_11 = 0.0)
	{
		AcLlp64YmOa = string_2;
		vZ8lprCxrV8 = cadEntityType_1;
		FptlpXENNc7 = string_3 ?? "0";
		faElp0OkKp1 = byte_3;
		EyMlp2Ad2bY = byte_4;
		J2glpf66rPB = byte_5;
		vqblpI0nE7g = int_1;
		SOUlpyZAKK4 = ireadOnlyList_1 ?? Array.Empty<DraftPoint>();
		T6QlpSbZ6Ps = bool_2;
		NGxlpWLCUVa = textContent;
		HVKlp8koxJV = double_10;
		g0olp5g9Nui = double_11;
		CtslpQ2Xj0k();
	}

	public CadEntity gPXlpwogmAo(double double_10, double double_11, double double_12, double double_13)
	{
		if (Math.Abs(double_10 - 1.0) >= 1E-06 || !(Math.Abs(double_11) < 1E-06) || !(Math.Abs(double_12) < 1E-06) || !(Math.Abs(double_13) < 1E-06))
		{
			double num = double_13 * Math.PI / 180.0;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			List<DraftPoint> list = new List<DraftPoint>(Points.Count);
			for (int i = 0; i < Points.Count; i++)
			{
				double num4 = Points[i].X * double_10;
				double num5 = Points[i].Y * double_10;
				if (!(Math.Abs(double_13) <= 1E-06))
				{
					double num6 = num4 * num2 - num5 * num3;
					double num7 = num4 * num3 + num5 * num2;
					num4 = num6;
					num5 = num7;
				}
				list.Add(new DraftPoint(num4 + double_11, num5 + double_12));
			}
			return new CadEntity(Id, EntityType, LayerName, R, G, B, AciColor, list, IsClosed, TextContent, TextHeight * double_10, RotationDeg + double_13);
		}
		return this;
	}

	private void CtslpQ2Xj0k()
	{
		if (Points.Count == 0)
		{
			return;
		}
		MinX = Points.Min((DraftPoint p) => p.X);
		MaxX = Points.Max((DraftPoint p) => p.X);
		MinY = Points.Min((DraftPoint p) => p.Y);
		MaxY = Points.Max((DraftPoint p) => p.Y);
		WidthMm = MaxX - MinX;
		DepthMm = MaxY - MinY;
		Center = new DraftPoint((MinX + MaxX) / 2.0, (MinY + MaxY) / 2.0);
		double num = 0.0;
		for (int num2 = 0; num2 < Points.Count - 1; num2++)
		{
			num += Points[num2].ED3lgIV0hQa(Points[num2 + 1]);
		}
		if (IsClosed && Points.Count > 2)
		{
			num += Points[Points.Count - 1].ED3lgIV0hQa(Points[0]);
		}
		LengthMm = num;
		if (!IsClosed || Points.Count < 3)
		{
			return;
		}
		double num3 = 0.0;
		for (int num4 = 0; num4 < Points.Count; num4++)
		{
			DraftPoint draftPoint2 = Points[num4];
			DraftPoint draftPoint3 = Points[(num4 + 1) % Points.Count];
			num3 += draftPoint2.X * draftPoint3.Y - draftPoint3.X * draftPoint2.Y;
		}
		AreaMm2 = Math.Abs(num3) / 2.0;
		if (Points.Count == 4 || (Points.Count == 5 && !(Points[0].ED3lgIV0hQa(Points[4]) >= 1.0)))
		{
			double num5 = WidthMm * DepthMm;
			if (num5 > 100.0 && Math.Abs(AreaMm2 - num5) / num5 < 0.05)
			{
				IsRectangle = true;
			}
		}
	}

	internal static bool ueUPsWQI0VMPQA2eYVoP()
	{
		return abNs75QIX2JGDDe61oC1 == null;
	}
}
