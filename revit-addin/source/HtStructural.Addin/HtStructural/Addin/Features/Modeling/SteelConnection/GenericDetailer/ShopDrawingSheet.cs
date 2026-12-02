using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public sealed class ShopDrawingSheet
{
	[CompilerGenerated]
	private int m6gMHArY2Hg;

	[CompilerGenerated]
	private string EYgMHF1RXx0 = string.Empty;

	[CompilerGenerated]
	private string FE4MHYlxIL1 = string.Empty;

	[CompilerGenerated]
	private string GdxMHdwGv4d = string.Empty;

	[CompilerGenerated]
	private string QK3MHp1vIxu = "G";

	[CompilerGenerated]
	private string XgCMHtTW9gi = "GA";

	[CompilerGenerated]
	private int LqGMHzM1PS5 = 1;

	[CompilerGenerated]
	private string DpyMUVx28vL = "1:100";

	[CompilerGenerated]
	private bool ixQMUnvYLGa;

	[CompilerGenerated]
	private List<string> J9BMUsQCTGY = new List<string>();

	[CompilerGenerated]
	private DrawingSheetPage Cp4MUHYE6Gp = new DrawingSheetPage();

	internal static object vqaX9eQWxkg2lDSw69tr;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return m6gMHArY2Hg;
		}
		[CompilerGenerated]
		set
		{
			m6gMHArY2Hg = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return EYgMHF1RXx0;
		}
		[CompilerGenerated]
		set
		{
			EYgMHF1RXx0 = value;
		}
	}

	public string SheetTitle
	{
		[CompilerGenerated]
		get
		{
			return FE4MHYlxIL1;
		}
		[CompilerGenerated]
		set
		{
			FE4MHYlxIL1 = value;
		}
	}

	public string ViewName
	{
		[CompilerGenerated]
		get
		{
			return GdxMHdwGv4d;
		}
		[CompilerGenerated]
		set
		{
			GdxMHdwGv4d = value;
		}
	}

	public string DrawingCategory
	{
		[CompilerGenerated]
		get
		{
			return QK3MHp1vIxu;
		}
		[CompilerGenerated]
		set
		{
			QK3MHp1vIxu = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return XgCMHtTW9gi;
		}
		[CompilerGenerated]
		set
		{
			XgCMHtTW9gi = value;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return LqGMHzM1PS5;
		}
		[CompilerGenerated]
		set
		{
			LqGMHzM1PS5 = value;
		}
	}

	public string ScaleText
	{
		[CompilerGenerated]
		get
		{
			return DpyMUVx28vL;
		}
		[CompilerGenerated]
		set
		{
			DpyMUVx28vL = value;
		}
	}

	public bool IsFrozen
	{
		[CompilerGenerated]
		get
		{
			return ixQMUnvYLGa;
		}
		[CompilerGenerated]
		set
		{
			ixQMUnvYLGa = value;
		}
	}

	public string StatusLabel
	{
		get
		{
			if (IsFrozen)
			{
				return "FROZEN";
			}
			return "READY";
		}
	}

	public string CategoryBadge => "[" + ((!string.IsNullOrWhiteSpace(DrawingCategory)) ? DrawingCategory : "G") + "]";

	public List<string> RelatedPartIds
	{
		[CompilerGenerated]
		get
		{
			return J9BMUsQCTGY;
		}
		[CompilerGenerated]
		set
		{
			J9BMUsQCTGY = value;
		}
	}

	public DrawingSheetPage Page
	{
		[CompilerGenerated]
		get
		{
			return Cp4MUHYE6Gp;
		}
		[CompilerGenerated]
		set
		{
			Cp4MUHYE6Gp = value;
		}
	}

	public string DisplayLabel => CategoryBadge + " " + SheetNumber + " · " + nB4MHk0cGoy(SheetTitle) + (IsFrozen ? " [KHOA]" : string.Empty);

	public override string ToString()
	{
		return DisplayLabel;
	}

	private static string nB4MHk0cGoy(string string_6)
	{
		if (!string.IsNullOrWhiteSpace(string_6))
		{
			string text = string_6.Trim();
			if (text.StartsWith("MẶT BẰNG CHÂN CỘT", StringComparison.OrdinalIgnoreCase))
			{
				return "MB Chân cột & Bu lông neo";
			}
			if (!text.StartsWith("MẶT BẰNG KẾT CẤU KHUNG", StringComparison.OrdinalIgnoreCase))
			{
				if (text.StartsWith("MẶT BẰNG BỐ TRÍ XÀ GỒ", StringComparison.OrdinalIgnoreCase))
				{
					return "MB Bố trí xà gồ mái & Ty giằng";
				}
				if (text.StartsWith("MẶT ĐỨNG KHUNG", StringComparison.OrdinalIgnoreCase))
				{
					return "MĐ Khung ngang điển hình";
				}
				if (text.StartsWith("MẶT ĐỨNG DỌC NHÀ", StringComparison.OrdinalIgnoreCase))
				{
					return "MĐ Dọc nhà trục A & Hệ giằng";
				}
				if (!text.StartsWith("CHI TIẾT A", StringComparison.OrdinalIgnoreCase))
				{
					if (!text.StartsWith("CHI TIẾT B", StringComparison.OrdinalIgnoreCase))
					{
						if (text.StartsWith("CHI TIẾT C", StringComparison.OrdinalIgnoreCase))
						{
							return "Chi tiết C: Mối nối kèo K1 - K2";
						}
						if (text.StartsWith("CHI TIẾT D", StringComparison.OrdinalIgnoreCase))
						{
							return "Chi tiết D: Đỉnh kèo 2 mái";
						}
						if (!text.StartsWith("BẢN VẼ CHẾ TẠO TỔ HỢP", StringComparison.OrdinalIgnoreCase))
						{
							if (!text.StartsWith("BẢN VẼ TÁCH PHÔI", StringComparison.OrdinalIgnoreCase))
							{
								if (text.StartsWith("BẢNG TỔNG HỢP", StringComparison.OrdinalIgnoreCase))
								{
									return "Bảng tổng hợp khối lượng";
								}
								if (text.Length <= 34)
								{
									return text;
								}
								return text.Substring(0, 34);
							}
							return "Tách phôi Bản mã & Sườn";
						}
						string text2 = text.Substring("BẢN VẼ CHẾ TẠO TỔ HỢP".Length).Trim();
						int num = text2.IndexOf('(');
						if (num > 0)
						{
							text2 = text2.Substring(0, num).Trim();
						}
						return "Tổ hợp " + text2;
					}
					return "Chi tiết B: Nách khung Cột - Kèo";
				}
				return "Chi tiết A: Chân cột & Bu lông neo";
			}
			return "MB Kết cấu khung & Giằng";
		}
		return string.Empty;
	}

	internal static bool B61j1rQWmXfrOcgV4Yu0()
	{
		return vqaX9eQWxkg2lDSw69tr == null;
	}
}
