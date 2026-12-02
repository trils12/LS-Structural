using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class ColumnDisplayThemeSettings
{
	private static object OqkIRt6J22Wa0eje8n2Z;

	public ColumnCanvasThemeMode Mode { get; set; }

	public ColumnThemeColorSet DarkSet { get; set; } = ColumnThemeColorSet.CreateDarkDefault();

	public ColumnThemeColorSet WhiteSet { get; set; } = ColumnThemeColorSet.CreateWhiteDefault();

	public bool ForceWhiteOnExport { get; set; } = true;

	public int ExportDpi { get; set; } = 240;

	public ColumnThemeColorSet GetActiveSet()
	{
		EnsureInitialized();
		if (Mode == ColumnCanvasThemeMode.White)
		{
			return WhiteSet;
		}
		return DarkSet;
	}

	public ColumnThemeColorSet GetExportSet()
	{
		EnsureInitialized();
		if (ForceWhiteOnExport)
		{
			return WhiteSet;
		}
		return GetActiveSet();
	}

	public void EnsureInitialized()
	{
		if (DarkSet != null)
		{
			DarkSet.EnsureDefaults(isWhite: false);
		}
		else
		{
			DarkSet = ColumnThemeColorSet.CreateDarkDefault();
		}
		if (WhiteSet != null)
		{
			WhiteSet.EnsureDefaults(isWhite: true);
		}
		else
		{
			WhiteSet = ColumnThemeColorSet.CreateWhiteDefault();
		}
		if (ExportDpi != 192 && ExportDpi != 240 && ExportDpi != 300)
		{
			ExportDpi = 240;
		}
	}

	public ColumnDisplayThemeSettings Clone()
	{
		EnsureInitialized();
		return new ColumnDisplayThemeSettings
		{
			Mode = Mode,
			DarkSet = DarkSet.Clone(),
			WhiteSet = WhiteSet.Clone(),
			ForceWhiteOnExport = ForceWhiteOnExport,
			ExportDpi = ExportDpi
		};
	}

	public static List<ThemeColorDefinition> GetColorItemDescriptors()
	{
		return new List<ThemeColorDefinition>
		{
			new ThemeColorDefinition
			{
				Category = "Nền Canvas & Lưới trục",
				PropertyName = "CanvasBackgroundHex",
				DisplayName = "Nền khung vẽ Canvas"
			},
			new ThemeColorDefinition
			{
				Category = "Nền Canvas & Lưới trục",
				PropertyName = "GridLineHex",
				DisplayName = "Đường lưới trục & cao độ tầng"
			},
			new ThemeColorDefinition
			{
				Category = "Nền Canvas & Lưới trục",
				PropertyName = "GridBubbleFillHex",
				DisplayName = "Nền bóng lưới (Grid Bubble)"
			},
			new ThemeColorDefinition
			{
				Category = "Nền Canvas & Lưới trục",
				PropertyName = "GridBubbleBorderHex",
				DisplayName = "Viền bóng lưới"
			},
			new ThemeColorDefinition
			{
				Category = "Nền Canvas & Lưới trục",
				PropertyName = "GridBubbleTextHex",
				DisplayName = "Chữ tên trục & cao độ tầng"
			},
			new ThemeColorDefinition
			{
				Category = "Cấu kiện Cột, Tầng & Dầm",
				PropertyName = "ColumnPassFillHex",
				DisplayName = "Nền cột đạt (FS >= 1.0)"
			},
			new ThemeColorDefinition
			{
				Category = "Cấu kiện Cột, Tầng & Dầm",
				PropertyName = "ColumnPassStrokeHex",
				DisplayName = "Viền cột đạt"
			},
			new ThemeColorDefinition
			{
				Category = "Cấu kiện Cột, Tầng & Dầm",
				PropertyName = "ColumnFailFillHex",
				DisplayName = "Nền cột không đạt (FS < 1.0)"
			},
			new ThemeColorDefinition
			{
				Category = "Cấu kiện Cột, Tầng & Dầm",
				PropertyName = "ColumnFailStrokeHex",
				DisplayName = "Viền cột không đạt"
			},
			new ThemeColorDefinition
			{
				Category = "Cấu kiện Cột, Tầng & Dầm",
				PropertyName = "ColumnSelectedStrokeHex",
				DisplayName = "Viền nổi bật cột đang chọn"
			},
			new ThemeColorDefinition
			{
				Category = "Cấu kiện Cột, Tầng & Dầm",
				PropertyName = "BeamLevelStrokeHex",
				DisplayName = "Nét dầm & sàn trên mặt đứng"
			},
			new ThemeColorDefinition
			{
				Category = "Cốt thép, Đai & Mặt cắt",
				PropertyName = "StirrupStrokeHex",
				DisplayName = "Thép đai bao & đai nhánh"
			},
			new ThemeColorDefinition
			{
				Category = "Cốt thép, Đai & Mặt cắt",
				PropertyName = "MainRebarFillHex",
				DisplayName = "Thanh thép dọc giữa cạnh"
			},
			new ThemeColorDefinition
			{
				Category = "Cốt thép, Đai & Mặt cắt",
				PropertyName = "CornerRebarFillHex",
				DisplayName = "Thanh thép dọc góc"
			},
			new ThemeColorDefinition
			{
				Category = "Cốt thép, Đai & Mặt cắt",
				PropertyName = "DimensionLineHex",
				DisplayName = "Đường kích thước (Dim) & nét phụ"
			},
			new ThemeColorDefinition
			{
				Category = "Cốt thép, Đai & Mặt cắt",
				PropertyName = "SectionConcreteStrokeHex",
				DisplayName = "Biên bê tông mặt cắt"
			},
			new ThemeColorDefinition
			{
				Category = "Nhãn & Tag Thông số",
				PropertyName = "LabelBoxBackgroundHex",
				DisplayName = "Nền khung nhãn thông số cột"
			},
			new ThemeColorDefinition
			{
				Category = "Nhãn & Tag Thông số",
				PropertyName = "LabelBoxBorderHex",
				DisplayName = "Viền khung nhãn"
			},
			new ThemeColorDefinition
			{
				Category = "Nhãn & Tag Thông số",
				PropertyName = "LabelPrimaryTextHex",
				DisplayName = "Chữ tên nhóm / tên cột"
			},
			new ThemeColorDefinition
			{
				Category = "Nhãn & Tag Thông số",
				PropertyName = "LabelDimensionTextHex",
				DisplayName = "Chữ kích thước tiết diện & FS"
			},
			new ThemeColorDefinition
			{
				Category = "Nhãn & Tag Thông số",
				PropertyName = "LabelRebarTextHex",
				DisplayName = "Chữ hàm lượng & thanh thép"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartAxesHex",
				DisplayName = "Trục tọa độ biểu đồ"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartGridHex",
				DisplayName = "Lưới chia vạch biểu đồ"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartCurveDesignHex",
				DisplayName = "Đường khả năng tính toán"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartCurveNominalHex",
				DisplayName = "Đường khả năng danh định"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartCurveFsThresholdHex",
				DisplayName = "Đường giới hạn FS ngưỡng"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartNeutralAxisHex",
				DisplayName = "Đường trục trung hòa (PNA)"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartDemandPassHex",
				DisplayName = "Điểm nội lực đạt"
			},
			new ThemeColorDefinition
			{
				Category = "Biểu đồ Tương tác & Nội lực",
				PropertyName = "ChartDemandFailHex",
				DisplayName = "Điểm nội lực không đạt"
			}
		};
	}

	internal static bool MnQDhd6JfDj4x9W6u8kE()
	{
		return OqkIRt6J22Wa0eje8n2Z == null;
	}
}
