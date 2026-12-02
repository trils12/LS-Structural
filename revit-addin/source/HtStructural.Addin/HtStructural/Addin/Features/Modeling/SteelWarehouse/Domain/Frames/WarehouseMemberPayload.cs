using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WarehouseMemberPayload
{
	[CompilerGenerated]
	private readonly string XROMqp7rhZ6;

	[CompilerGenerated]
	private readonly string i6wMqtykDbw;

	[CompilerGenerated]
	private readonly string Ov2MqzO7KdZ;

	[CompilerGenerated]
	private readonly string kjbMgVSeqxC;

	[CompilerGenerated]
	private readonly FrameMemberRole OdZMgn0Fa39;

	[CompilerGenerated]
	private readonly WeldedSectionDefinition FPfMgs0HT1o;

	[CompilerGenerated]
	private readonly FramePoint3 rI7MgH5bxQU;

	[CompilerGenerated]
	private readonly FramePoint3 Ml0MgUtqGSc;

	[CompilerGenerated]
	private readonly SectionAnchor WEeMgLROxYY;

	[CompilerGenerated]
	private readonly double jRTMgCjwnCU;

	[CompilerGenerated]
	private readonly bool Y9iMgic8kXL;

	[CompilerGenerated]
	private readonly double RqIMgeFiD5s;

	[CompilerGenerated]
	private readonly double Y8NMgltMeC6;

	[CompilerGenerated]
	private readonly double mnpMgMLH3KO;

	[CompilerGenerated]
	private readonly string YclMg9wvduE;

	private static object SjC8oIQa7FO9d3GWUuFR;

	public string ElementKey
	{
		[CompilerGenerated]
		get
		{
			return XROMqp7rhZ6;
		}
	}

	public string FrameKey
	{
		[CompilerGenerated]
		get
		{
			return i6wMqtykDbw;
		}
	}

	public string MemberId
	{
		[CompilerGenerated]
		get
		{
			return Ov2MqzO7KdZ;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return kjbMgVSeqxC;
		}
	}

	public FrameMemberRole Role
	{
		[CompilerGenerated]
		get
		{
			return OdZMgn0Fa39;
		}
	}

	public WeldedSectionDefinition Section
	{
		[CompilerGenerated]
		get
		{
			return FPfMgs0HT1o;
		}
	}

	public FramePoint3 Start
	{
		[CompilerGenerated]
		get
		{
			return rI7MgH5bxQU;
		}
	}

	public FramePoint3 End
	{
		[CompilerGenerated]
		get
		{
			return Ml0MgUtqGSc;
		}
	}

	public SectionAnchor Anchor
	{
		[CompilerGenerated]
		get
		{
			return WEeMgLROxYY;
		}
	}

	public double RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return jRTMgCjwnCU;
		}
	}

	public bool MirrorSection
	{
		[CompilerGenerated]
		get
		{
			return Y9iMgic8kXL;
		}
	}

	public double NetWeightKg
	{
		[CompilerGenerated]
		get
		{
			return RqIMgeFiD5s;
		}
	}

	public double WasteWeightKg
	{
		[CompilerGenerated]
		get
		{
			return Y8NMgltMeC6;
		}
	}

	public double PaintAreaM2
	{
		[CompilerGenerated]
		get
		{
			return mnpMgMLH3KO;
		}
	}

	public string Signature
	{
		[CompilerGenerated]
		get
		{
			return YclMg9wvduE;
		}
	}

	public WarehouseMemberPayload(string string_5, string string_6, string string_7, string string_8, FrameMemberRole frameMemberRole_1, WeldedSectionDefinition weldedSectionDefinition_1, FramePoint3 framePoint3_2, FramePoint3 framePoint3_3, SectionAnchor sectionAnchor_1, double double_4, bool bool_1)
	{
		XROMqp7rhZ6 = zvSMqdcMY0B(string_5, "elementKey");
		i6wMqtykDbw = zvSMqdcMY0B(string_6, "frameKey");
		Ov2MqzO7KdZ = zvSMqdcMY0B(string_7, "memberId");
		kjbMgVSeqxC = zvSMqdcMY0B(string_8, "mark");
		OdZMgn0Fa39 = frameMemberRole_1;
		FPfMgs0HT1o = weldedSectionDefinition_1 ?? throw new ArgumentNullException("section");
		rI7MgH5bxQU = framePoint3_2;
		Ml0MgUtqGSc = framePoint3_3;
		WEeMgLROxYY = sectionAnchor_1;
		jRTMgCjwnCU = double_4;
		Y9iMgic8kXL = bool_1;
		SectionQuantity sectionQuantity2 = SectionQuantityCalculator.Calculate(weldedSectionDefinition_1, framePoint3_2.NFBMucYA1gb(framePoint3_3), includeEndFaces: true);
		RqIMgeFiD5s = sectionQuantity2.WeightKg;
		Y8NMgltMeC6 = sectionQuantity2.WeightKg * 0.03;
		mnpMgMLH3KO = sectionQuantity2.PaintAreaM2;
		YclMg9wvduE = c3lMqFr8oHW();
	}

	private string c3lMqFr8oHW()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((int)Role).Append('|').Append(Mark)
			.Append('|')
			.Append(Point(Start))
			.Append('|')
			.Append(Point(End))
			.Append('|')
			.Append((int)Anchor)
			.Append('|')
			.Append(Number(RotationDegrees))
			.Append('|')
			.Append(MirrorSection ? '1' : '0')
			.Append('|')
			.Append(Section.Name)
			.Append('|')
			.Append(Section.MaterialName)
			.Append('|')
			.Append((int)Section.Shape)
			.Append('|')
			.Append(PPUMqYfNuc4(Section.Start))
			.Append('|')
			.Append(PPUMqYfNuc4(Section.End))
			.Append('|')
			.Append(Number(Section.WebThicknessMm))
			.Append('|')
			.Append(Number(Section.TopFlangeThicknessMm))
			.Append('|')
			.Append(Number(Section.BottomFlangeThicknessMm));
		return stringBuilder.ToString();
	}

	private static string Point(FramePoint3 point)
	{
		return Number(point.X) + "," + Number(point.Y) + "," + Number(point.Z);
	}

	private static string PPUMqYfNuc4(SectionEndDimensions sectionEndDimensions_0)
	{
		return Number(sectionEndDimensions_0.DepthMm) + "," + Number(sectionEndDimensions_0.TopFlangeWidthMm) + "," + Number(sectionEndDimensions_0.BottomFlangeWidthMm);
	}

	private static string Number(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static string zvSMqdcMY0B(string string_5, string string_6)
	{
		if (string.IsNullOrWhiteSpace(string_5))
		{
			throw new ArgumentException("Gia tri khong duoc rong.", string_6);
		}
		return string_5.Trim();
	}

	internal static bool CEQP6OQaOdyZTiVsWvt6()
	{
		return SjC8oIQa7FO9d3GWUuFR == null;
	}
}
