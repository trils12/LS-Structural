using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

public static class BeamViewNameParser
{
	private static readonly Regex CDyLlIVLUfA;

	private static readonly Regex GDSLlykLfgt;

	private static readonly Regex TxCLlS65r4n;

	private static readonly string[] GsNLlWKH0Px;

	private static object B4vWkUw282Lu3tkYmbR4;

	public static void PNaLlhu44Nw(string string_1, out string string_2, out string string_3, out string string_4, out bool bool_0)
	{
		string_2 = string.Empty;
		string_3 = string.Empty;
		string_4 = string.Empty;
		bool_0 = false;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		string text = string_1.Trim();
		Match match = CDyLlIVLUfA.Match(text);
		if (match.Success)
		{
			bool_0 = true;
			string_4 = match.Value;
			text = text.Substring(0, match.Index).Trim();
		}
		bool flag = false;
		Match match2 = GDSLlykLfgt.Match(text);
		if (!match2.Success)
		{
			Match match3 = TxCLlS65r4n.Match(text);
			if (match3.Success)
			{
				flag = true;
				string_2 = text.Substring(0, match3.Length);
				text = text.Substring(match3.Length).Trim(' ', '-', '_');
			}
		}
		else
		{
			flag = true;
			string text2 = text.Substring(0, match2.Index).Trim(' ', '-', '_');
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2;
			}
		}
		string input = Regex.Replace(text, "[\\s_\\-]+MCD$", "", RegexOptions.IgnoreCase);
		input = Regex.Replace(input, "^(MCD|MCN)[\\s_\\-]+", "", RegexOptions.IgnoreCase);
		string[] gsNLlWKH0Px = GsNLlWKH0Px;
		foreach (string text3 in gsNLlWKH0Px)
		{
			if (input.StartsWith(text3, StringComparison.OrdinalIgnoreCase) && (input.Length == text3.Length || !char.IsLetterOrDigit(input[text3.Length]) || text3.EndsWith("_") || text3.EndsWith(" ")))
			{
				string_2 = input.Substring(0, text3.Length);
				input = input.Substring(text3.Length).Trim(' ', '-', '_');
				break;
			}
		}
		string_3 = input.Trim(' ', '-', '_');
		if (string.IsNullOrEmpty(string_2) && !bool_0 && !flag)
		{
			string_2 = ((text.Length <= string_3.Length) ? string.Empty : text.Substring(0, text.Length - string_3.Length));
		}
	}

	public static string F2VLlw7aXIC(object object_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = ((string)(object_1 ?? "")).Normalize(NormalizationForm.FormD);
		foreach (char c in text)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				stringBuilder.Append((c != 'đ' && c != 'Đ') ? char.ToUpperInvariant(c) : 'D');
			}
		}
		return stringBuilder.ToString();
	}

	public static ElementCategoryType KF7LlQT5PT5(object object_1)
	{
		string input = F2VLlw7aXIC(object_1);
		bool flag = Regex.IsMatch(input, "\\b(DAM\\s+MONG|GIANG\\s+MONG|DA\\s+KIENG)\\b|(?<![A-Z0-9])(GM|DM|DK)[-_ ]?\\d");
		string input2 = Regex.Replace(input, "\\b(DAM\\s+MONG|GIANG\\s+MONG|DA\\s+KIENG)\\b", " ");
		bool flag2 = Regex.IsMatch(input, "\\b(COT|COLUMN)\\b|(?<![A-Z0-9])C[-_ ]?\\d");
		bool flag3 = Regex.IsMatch(input2, "\\b(MONG|DAI|COC|FOUNDATION|FOOTING|PILECAP)\\b|(?<![A-Z0-9])(M|F|PC)[-_ ]?\\d");
		bool flag4 = !flag && Regex.IsMatch(input, "\\b(DAM|BEAM)\\b|(?<![A-Z0-9])(D|B)[-_ ]?\\d");
		if ((flag ? 1 : 0) + (flag2 ? 1 : 0) + (flag3 ? 1 : 0) + (flag4 ? 1 : 0) == 1)
		{
			if (flag)
			{
				return ElementCategoryType.FoundationBeam;
			}
			if (!flag2)
			{
				if (!flag3)
				{
					return ElementCategoryType.Beam;
				}
				return ElementCategoryType.Foundation;
			}
			return ElementCategoryType.Column;
		}
		return ElementCategoryType.Other;
	}

	public static BeamViewRole IpeLl6ckTEj(object object_1)
	{
		string input = F2VLlw7aXIC(object_1);
		if (Regex.IsMatch(input, "(?<![A-Z0-9])(MCN|MC|SEC|MAT\\s+CAT)(?=\\d|\\W|_|$)"))
		{
			return BeamViewRole.Mcn;
		}
		if (Regex.IsMatch(input, "(?<![A-Z0-9])(MCD|CHI\\s+TIET)(?=\\d|\\W|_|$)"))
		{
			return BeamViewRole.Mcd;
		}
		return BeamViewRole.Other;
	}

	public static bool q70LlrBdRLk(ElementCategoryType elementCategoryType_0, ElementCategoryType elementCategoryType_1)
	{
		if (elementCategoryType_0 == elementCategoryType_1)
		{
			return true;
		}
		if (elementCategoryType_0 != ElementCategoryType.Beam && elementCategoryType_0 != ElementCategoryType.FoundationBeam)
		{
			return false;
		}
		if (elementCategoryType_1 == ElementCategoryType.Beam)
		{
			return true;
		}
		return elementCategoryType_1 == ElementCategoryType.FoundationBeam;
	}

	public static BeamViewCandidate wpLLlXINlWe(IList<BeamViewCandidate> ilist_0, string string_1, object object_1, object object_2, out string string_2)
	{
		ElementCategoryType DxUPRCvhnZ1 = KF7LlQT5PT5(object_1);
		ElementCategoryType d7EPReqJFI5 = KF7LlQT5PT5(object_2);
		BeamViewRole GyLPRiltM3d = IpeLl6ckTEj(object_1);
		var list = (from c in ilist_0
			select new
			{
				Candidate = c,
				Exact = (c.IntersectsCut && c.Centrality >= 0.5 && !string.IsNullOrWhiteSpace(string_1) && string.Equals(c.Mark, string_1, StringComparison.OrdinalIgnoreCase)),
				Score = (double)(((!string.IsNullOrWhiteSpace(string_1) && string.Equals(c.Mark, string_1, StringComparison.OrdinalIgnoreCase)) ? ((c.IntersectsCut && !(c.Centrality < 0.5)) ? 120 : 10) : 0) + ((DxUPRCvhnZ1 != ElementCategoryType.Other && q70LlrBdRLk(DxUPRCvhnZ1, c.Category)) ? 45 : 0)) + 35.0 * c.Centrality + (double)(c.IntersectsCut ? 25 : 0) + (double)((GyLPRiltM3d != BeamViewRole.Other && c.Role == GyLPRiltM3d) ? 10 : 0) + (double)((d7EPReqJFI5 != ElementCategoryType.Other && q70LlrBdRLk(d7EPReqJFI5, c.Category)) ? 3 : 0)
			} into x
			orderby x.Score descending, x.Candidate.Id
			select x).ToList();
		string_2 = "Cần kiểm tra: không tìm thấy cấu kiện trong vùng crop.";
		if (list.Count != 0)
		{
			var anon = list[0];
			BeamViewCandidate huIPRl4q41s = anon.Candidate;
			if (DxUPRCvhnZ1 == ElementCategoryType.Other || q70LlrBdRLk(DxUPRCvhnZ1, huIPRl4q41s.Category))
			{
				if (!string.IsNullOrWhiteSpace(huIPRl4q41s.Mark))
				{
					var anon2 = list.Skip(1).FirstOrDefault(x => x.Candidate.Category != huIPRl4q41s.Category || !string.Equals(x.Candidate.Mark, huIPRl4q41s.Mark, StringComparison.OrdinalIgnoreCase));
					if (anon2 == null || !(anon.Score - anon2.Score < 15.0))
					{
						if (anon.Exact || (huIPRl4q41s.IntersectsCut && !(huIPRl4q41s.Centrality < 0.5) && (DxUPRCvhnZ1 != ElementCategoryType.Other || !(huIPRl4q41s.Centrality < 0.8))))
						{
							string_2 = ((!anon.Exact) ? "Phù hợp loại cấu kiện, tâm crop và mặt cắt" : "Khớp Mark trong tên view") + " · ID " + huIPRl4q41s.Id + " · Mark " + huIPRl4q41s.Mark;
							return huIPRl4q41s;
						}
						string_2 = "Cần kiểm tra: chưa đủ căn cứ xác định cấu kiện chính.";
						return null;
					}
					string_2 = "Cần kiểm tra: nhiều cấu kiện có mức phù hợp gần nhau.";
					return null;
				}
				string_2 = "Cần kiểm tra: cấu kiện chính chưa có Mark.";
				return null;
			}
			string_2 = "Cần kiểm tra: tên view và loại cấu kiện không thống nhất.";
			return null;
		}
		return null;
	}

	public static string CategoryName(ElementCategoryType category)
	{
		return category switch
		{
			ElementCategoryType.Foundation => "MÓNG", 
			ElementCategoryType.Beam => "DẦM", 
			ElementCategoryType.FoundationBeam => "DẦM MÓNG", 
			ElementCategoryType.Column => "CỘT", 
			_ => "CẤU KIỆN", 
		};
	}

	public static BeamViewRole zdILl0CIZOv(double double_0)
	{
		double num = Math.Abs(double_0);
		if (!(num <= 0.85))
		{
			return BeamViewRole.Mcn;
		}
		if (num < 0.25)
		{
			return BeamViewRole.Mcd;
		}
		return BeamViewRole.Other;
	}

	public static string p1oLl2ahjiI(string string_1, ElementCategoryType elementCategoryType_0, object object_1, string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			string_1 = "CHI TIẾT {Category} {Mark}";
		}
		return string_1.Replace("{Category}", CategoryName(elementCategoryType_0)).Replace("{Mark}", (string?)(object_1 ?? "")) + string_2;
	}

	public static string XZBLlfb669k(object object_1, string string_1, string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_1) || string.IsNullOrWhiteSpace(string_2))
		{
			return (string)object_1;
		}
		string pattern = "(?<![\\p{L}\\p{N}])" + Regex.Escape(string_1) + "(?![\\p{L}\\p{N}])";
		return Regex.Replace((string)(object_1 ?? ""), pattern, (Match m) => string_2, RegexOptions.IgnoreCase);
	}

	static BeamViewNameParser()
	{
		CDyLlIVLUfA = new Regex("[\\s\\-_]*(?<segment>(-\\s*ĐOẠN\\s*\\d+(-\\d+)?|-\\s*DOAN\\s*\\d+(-\\d+)?|-\\s*Part\\s*\\d+|_Đ\\d+|_D\\d+|\\(Đoạn\\s*\\d+\\)|\\(Doan\\s*\\d+\\)))$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		GDSLlykLfgt = new Regex("(?<sep>[\\s\\-_]+)(?<mcn>(MCN[_\\s]*\\d+|MC\\s*:\\s*\\d+([-\\s]\\d+)?|MC[_\\s]*\\d+([-\\s]\\d+)?|SEC[_\\s]*\\d+|MẶT CẮT[_\\s]*\\d+|MAT CAT[_\\s]*\\d+))(?<extra>[\\s\\-_]*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		TxCLlS65r4n = new Regex("^(?<mcn>(MCN[_\\s]*\\d+|MC\\s*:\\s*\\d+([-\\s]\\d+)?|MC[_\\s]*\\d+([-\\s]\\d+)?|SEC[_\\s]*\\d+|MẶT CẮT[_\\s]*\\d+|MAT CAT[_\\s]*\\d+))(?<sep>[\\s\\-_]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		GsNLlWKH0Px = new string[35]
		{
			"CHI TIẾT DẦM MÓNG", "CHI TIET DAM MONG", "CHI TIẾT ĐÀI CỌC", "CHI TIET DAI COC", "CHI TIẾT DẦM", "CHI TIET DAM", "CHI TIẾT CỘT", "CHI TIET COT", "CHI TIẾT MÓNG", "CHI TIET MONG",
			"MẶT BẰNG MÓNG", "MAT BANG MONG", "MCD CỘT", "MCD COT", "MCN CỘT", "MCN COT", "CHI TIẾT", "CHI TIET", "DẦM MÓNG", "DAM MONG",
			"ĐÀI CỌC", "DAI COC", "DẦM", "DAM", "CỘT", "COT", "MÓNG", "MONG", "COLUMN", "FOUNDATION",
			"BEAM", "MCD_", "MCD -", "MCD ", "MCD"
		};
	}

	internal static bool t0esN8w251hpMjp7hdOs()
	{
		return B4vWkUw282Lu3tkYmbR4 == null;
	}
}
