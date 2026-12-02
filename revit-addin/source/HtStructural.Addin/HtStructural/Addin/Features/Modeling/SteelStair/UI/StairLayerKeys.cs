using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairLayerKeys
{
	public const string Column = "P:Column";

	public const string Beam = "P:Beam";

	public const string Stringer = "P:Stringer";

	public const string Landing = "P:Landing";

	public const string Bolt = "P:Bolt";

	public const string Concrete = "P:Concrete";

	public const string Tag = "A:Tag";

	public const string Dim = "A:Dim";

	public const string Level = "A:Level";

	public const string Axis = "A:Axis";

	public const string Arrow = "A:Arrow";

	public const string Note = "A:Note";

	public const string Manual = "A:Manual";

	public const string Title = "A:Title";

	public static readonly IReadOnlyList<(string id, string label, bool part)> All;

	internal static object jZYRDxQZQYg8lyOme5bu;

	public static string mTXe7JidQxv(StairPartRole stairPartRole_0)
	{
		switch (stairPartRole_0)
		{
		case StairPartRole.RailingPost:
		case StairPartRole.Handrail:
		case StairPartRole.PostBasePlate:
		case StairPartRole.RailingInfill:
		case StairPartRole.ToePlate:
			return "P:Railing";
		case StairPartRole.Column:
			return "P:Column";
		case StairPartRole.EdgeBeam:
		case StairPartRole.OuterBeam:
		case StairPartRole.InnerBeam:
		case StairPartRole.MidBeam:
			return "P:Beam";
		case StairPartRole.Stringer:
			return "P:Stringer";
		case StairPartRole.Tread:
		case StairPartRole.TreadCleat:
		case StairPartRole.TreadFill:
			return "P:Tread";
		case StairPartRole.LandingPlate:
			return "P:Landing";
		case StairPartRole.Brace:
		case StairPartRole.BraceGusset:
			return "P:Brace";
		case StairPartRole.Bolt:
		case StairPartRole.AnchorBolt:
		case StairPartRole.ChemAnchor:
			return "P:Bolt";
		default:
			return "P:Plate";
		}
	}

	public static string mXWe7DJABo8(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!string_0.StartsWith("M|", StringComparison.Ordinal))
			{
				if (string_0.StartsWith("TAG|", StringComparison.Ordinal))
				{
					return "A:Tag";
				}
				if (string_0.StartsWith("DIM|", StringComparison.Ordinal))
				{
					return "A:Dim";
				}
				if (string_0.StartsWith("LK|", StringComparison.Ordinal))
				{
					return "A:Joint";
				}
				if (!string_0.StartsWith("LV|", StringComparison.Ordinal))
				{
					if (string_0.StartsWith("AX|", StringComparison.Ordinal))
					{
						return "A:Axis";
					}
					if (string_0.StartsWith("SM|", StringComparison.Ordinal))
					{
						return "A:SectionMark";
					}
					if (!string_0.StartsWith("STEP|", StringComparison.Ordinal))
					{
						if (!string_0.StartsWith("WALL|", StringComparison.Ordinal))
						{
							if (string_0.StartsWith("TXT|", StringComparison.Ordinal))
							{
								return "A:Note";
							}
							if (!string_0.StartsWith("TITLE", StringComparison.Ordinal))
							{
								return null;
							}
							return "A:Title";
						}
						return "P:Concrete";
					}
					return "A:StepNumber";
				}
				return "A:Level";
			}
			return "A:Manual";
		}
		return null;
	}

	static StairLayerKeys()
	{
		All = new List<(string, string, bool)>
		{
			("P:Column", "Cột", true),
			("P:Beam", "Dầm chiếu nghỉ / dầm khung", true),
			("P:Stringer", "Xương thang", true),
			("P:Tread", "Bậc thang + ke đỡ bậc", true),
			("P:Landing", "Tấm chiếu nghỉ", true),
			("P:Railing", "Lan can (trụ, tay vịn, thanh, tấm chắn)", true),
			("P:Brace", "Giằng chéo + bản mã giằng", true),
			("P:Plate", "Bản mã / ke / gối / bản đế", true),
			("P:Bolt", "Bu lông", true),
			("P:Concrete", "Tường / sàn BTCT", true),
			("P:Hidden", "Nét khuất", true),
			("A:Tag", "Tag cấu kiện tự động", false),
			("A:Dim", "Kích thước tự động", false),
			("A:Joint", "Ký hiệu liên kết LK", false),
			("A:Level", "Cao độ", false),
			("A:Axis", "Trục định vị", false),
			("A:SectionMark", "Ký hiệu mặt cắt", false),
			("A:StepNumber", "Số bậc", false),
			("A:Arrow", "Mũi tên lên", false),
			("A:Note", "Ghi chú chung", false),
			("A:Manual", "Chú thích thêm tay", false),
			("A:Title", "Tên hình chiếu", false)
		};
	}

	internal static bool g2xqPDQZ6oFPobxgXcSQ()
	{
		return jZYRDxQZQYg8lyOme5bu == null;
	}
}
