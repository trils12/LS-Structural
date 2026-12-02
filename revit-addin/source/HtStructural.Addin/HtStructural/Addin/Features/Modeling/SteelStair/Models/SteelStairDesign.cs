using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class SteelStairDesign
{
	internal static object swSUwrQRolPFFNRKtk5b;

	public string DesignId { get; set; } = Guid.NewGuid().ToString("N");

	public string Name { get; set; } = "Cầu thang thép ngoài nhà";

	public List<SteelStairLevel> Levels { get; set; } = new List<SteelStairLevel>();

	public double StairWidthMm { get; set; } = 1200.0;

	public double FlightGapMm { get; set; } = 100.0;

	public double FlightRunMm { get; set; } = 3000.0;

	public double LandingDepthMm { get; set; } = 1200.0;

	public double PreferredRiserMm { get; set; } = 165.0;

	public double TreadPlateThicknessMm { get; set; } = 4.5;

	public double LandingPlateThicknessMm { get; set; } = 6.0;

	public double TreadGapMm { get; set; } = 5.0;

	public double StringerInsetMm { get; set; } = 50.0;

	public SteelStairConstructionSettings Construction { get; set; } = new SteelStairConstructionSettings();

	public SteelStairDrawingSettings Drawing { get; set; } = new SteelStairDrawingSettings();

	public List<StairViewEdit> ViewEdits { get; set; } = new List<StairViewEdit>();

	public SteelStairPlacementInfo Placement { get; set; } = new SteelStairPlacementInfo();

	public SteelStairRevitModelMode RevitModelMode { get; set; }

	public DateTime? SavedAtUtc { get; set; }

	public bool StartOnLeft { get; set; } = true;

	public bool CreateColumns { get; set; } = true;

	public bool CreateTreadsAndLandings { get; set; } = true;

	public bool CreateRailing { get; set; } = true;

	public double RailingHeightMm { get; set; } = 1200.0;

	public double RailingPostSpacingMm { get; set; } = 1100.0;

	public double RailingBarSizeMm { get; set; } = 40.0;

	public ProfileDefinition RailingPostProfile { get; set; }

	public ProfileDefinition HandrailProfile { get; set; }

	public ProfileDefinition TreadProfile { get; set; }

	public double RailingPostProfileRotationDeg { get; set; }

	public double HandrailProfileRotationDeg { get; set; }

	public double TreadProfileRotationDeg { get; set; }

	public bool MirrorRailingPostProfile { get; set; }

	public bool MirrorHandrailProfile { get; set; }

	public bool MirrorTreadProfile { get; set; }

	public SteelStairProfileReference ColumnProfile { get; set; } = new SteelStairProfileReference();

	public SteelStairProfileReference LandingBeamProfile { get; set; } = new SteelStairProfileReference();

	public SteelStairProfileReference StringerProfile { get; set; } = new SteelStairProfileReference();

	public string Validate()
	{
		if (Levels == null || Levels.Count < 2)
		{
			return "Cần chọn ít nhất hai Level để tạo cầu thang.";
		}
		List<SteelStairLevel> list = Levels.OrderBy((SteelStairLevel level) => level.ElevationMm).ToList();
		for (int num = 0; num + 1 < list.Count; num++)
		{
			double num2 = list[num + 1].ElevationMm - list[num].ElevationMm;
			if (num2 < 1200.0)
			{
				return $"Khoảng cao độ từ {list[num].Name} đến {list[num + 1].Name} quá nhỏ ({num2:N0} mm).";
			}
		}
		if (StairWidthMm >= 600.0)
		{
			if (!(FlightGapMm < 0.0))
			{
				if (FlightRunMm >= 1200.0)
				{
					if (LandingDepthMm >= 600.0)
					{
						if (!(PreferredRiserMm >= 100.0) || PreferredRiserMm > 220.0)
						{
							return "Cổ bậc mục tiêu phải nằm trong khoảng 100–220 mm.";
						}
						if (!(StringerInsetMm >= 0.0) || !(StringerInsetMm * 2.0 < StairWidthMm))
						{
							return "Khoảng lùi xương thang không hợp lệ.";
						}
						double num3 = StairWidthMm - 2.0 * StringerInsetMm - Math.Max(0.0, StringerProfile.SectionWidthMm);
						if (StringerProfile.SectionWidthMm <= 0.0 || !(num3 <= 0.0))
						{
							if (!(TreadPlateThicknessMm > 0.0) || !(LandingPlateThicknessMm > 0.0))
							{
								return "Chiều dày tấm bậc và tấm chiếu nghỉ phải lớn hơn 0.";
							}
							if (!CreateRailing || (RailingHeightMm >= 600.0 && !(RailingPostSpacingMm < 300.0) && (RailingPostProfile != null || HandrailProfile != null || !(RailingBarSizeMm < 10.0))))
							{
								if (RailingPostProfile == null || (RailingPostProfile.CurveLoops != null && RailingPostProfile.CurveLoops.Count != 0))
								{
									if (HandrailProfile != null && (HandrailProfile.CurveLoops == null || HandrailProfile.CurveLoops.Count == 0))
									{
										return "Profile tay vịn chưa có đường bao kín.";
									}
									if (TreadProfile != null && (TreadProfile.CurveLoops == null || TreadProfile.CurveLoops.Count == 0))
									{
										return "Profile bậc thang chưa có đường bao kín.";
									}
									if (!CreateColumns || ColumnProfile.IsValid)
									{
										if (!LandingBeamProfile.IsValid)
										{
											return "Chưa chọn tiết diện dầm chiếu nghỉ.";
										}
										if (StringerProfile.IsValid)
										{
											return string.Empty;
										}
										return "Chưa chọn tiết diện xương thang.";
									}
									return "Chưa chọn tiết diện cột.";
								}
								return "Profile trụ lan can chưa có đường bao kín.";
							}
							return "Thông số lan can không hợp lệ.";
						}
						return "Bề rộng thông thủy giữa hai xương thang phải lớn hơn 0.";
					}
					return "Chiều sâu chiếu nghỉ phải từ 600 mm trở lên.";
				}
				return "Chiều dài chiếu bằng của vế thang phải từ 1200 mm trở lên.";
			}
			return "Khe giữa hai vế thang không được âm.";
		}
		return "Bề rộng thang phải từ 600 mm trở lên.";
	}

	internal static bool vUgpFEQRk6T1XvMChyQA()
	{
		return swSUwrQRolPFFNRKtk5b == null;
	}
}
