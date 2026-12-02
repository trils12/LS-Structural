using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.IO.Packaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public static class AiFileAttachmentHelper
{
	private sealed class iMueNbPGLGPMeehiSTRb
	{
		public int niwPGC5V7r4 = 1;

		public readonly Dictionary<int, string> vTFPGiFjW4G = new Dictionary<int, string>();

		private static object x0lmBD0DEmEpA1fNFcbW;

		internal static bool VmShEV0D4VH1YgRFmTE3()
		{
			return x0lmBD0DEmEpA1fNFcbW == null;
		}
	}

	public sealed class zeYF65PGeDPmIWEEP3qK
	{
		[CompilerGenerated]
		private bool X2lPGlw5ixF;

		[CompilerGenerated]
		private string q3gPGMWN6iu = string.Empty;

		[CompilerGenerated]
		private int DgvPG9ZgIfe;

		[CompilerGenerated]
		private int aYIPGxfkaT2;

		[CompilerGenerated]
		private int h5ePGmWHvSX;

		[CompilerGenerated]
		private int I2qPGjiUETN;

		[CompilerGenerated]
		private int AQePGN9EmOm = 1;

		[CompilerGenerated]
		private int XrLPGcYqhwd = 1;

		[CompilerGenerated]
		private double[]? ojNPGTXuprG;

		[CompilerGenerated]
		private string SIAPG3SaxpW = string.Empty;

		[CompilerGenerated]
		private string sO8PGZrOg1N = string.Empty;

		internal static object jx4u470DkuNCTkKxTh9c;

		public bool Success
		{
			[CompilerGenerated]
			get
			{
				return X2lPGlw5ixF;
			}
			[CompilerGenerated]
			set
			{
				X2lPGlw5ixF = value;
			}
		}

		public string ImageBase64
		{
			[CompilerGenerated]
			get
			{
				return q3gPGMWN6iu;
			}
			[CompilerGenerated]
			set
			{
				q3gPGMWN6iu = value;
			}
		}

		public int WidthPx
		{
			[CompilerGenerated]
			get
			{
				return DgvPG9ZgIfe;
			}
			[CompilerGenerated]
			set
			{
				DgvPG9ZgIfe = value;
			}
		}

		public int HeightPx
		{
			[CompilerGenerated]
			get
			{
				return aYIPGxfkaT2;
			}
			[CompilerGenerated]
			set
			{
				aYIPGxfkaT2 = value;
			}
		}

		public int SourceWidthPx
		{
			[CompilerGenerated]
			get
			{
				return h5ePGmWHvSX;
			}
			[CompilerGenerated]
			set
			{
				h5ePGmWHvSX = value;
			}
		}

		public int SourceHeightPx
		{
			[CompilerGenerated]
			get
			{
				return I2qPGjiUETN;
			}
			[CompilerGenerated]
			set
			{
				I2qPGjiUETN = value;
			}
		}

		public int PageNumber
		{
			[CompilerGenerated]
			get
			{
				return AQePGN9EmOm;
			}
			[CompilerGenerated]
			set
			{
				AQePGN9EmOm = value;
			}
		}

		public int TotalPages
		{
			[CompilerGenerated]
			get
			{
				return XrLPGcYqhwd;
			}
			[CompilerGenerated]
			set
			{
				XrLPGcYqhwd = value;
			}
		}

		public double[]? CropNormBox
		{
			[CompilerGenerated]
			get
			{
				return ojNPGTXuprG;
			}
			[CompilerGenerated]
			set
			{
				ojNPGTXuprG = value;
			}
		}

		public string SourceKind
		{
			[CompilerGenerated]
			get
			{
				return SIAPG3SaxpW;
			}
			[CompilerGenerated]
			set
			{
				SIAPG3SaxpW = value;
			}
		}

		public string ErrorMessage
		{
			[CompilerGenerated]
			get
			{
				return sO8PGZrOg1N;
			}
			[CompilerGenerated]
			set
			{
				sO8PGZrOg1N = value;
			}
		}

		internal static bool SO2Nkr0DAAwUHLvVoikh()
		{
			return jx4u470DkuNCTkKxTh9c == null;
		}
	}

	private static readonly Dictionary<string, string> gqZLqP6Af1g;

	private static readonly HashSet<string> LWmLqRVTlEk;

	private static readonly Dictionary<char, string> waQLqJLaJ0b;

	private static object hn6cX7w1pcIVSo7J9EPN;

	public static bool GtcLOSdpnpv(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		string text = string_0.Trim().ToLowerInvariant();
		switch (text)
		{
		case ".png":
		case ".jpg":
		case ".jpeg":
		case ".bmp":
		case ".webp":
			return true;
		default:
			return text == ".gif";
		}
	}

	public static string DNvLOWnbVOI(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim();
			if (!text.Contains(".") && text.Length <= 8)
			{
				text = "." + text;
			}
			return GFiLO8lT77b("file" + (text.StartsWith(".") ? text : Path.GetExtension(text)));
		}
		return "FILE";
	}

	public static string GFiLO8lT77b(string string_0)
	{
		string text = (Path.GetExtension(string_0) ?? string.Empty).Trim().ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length == 4)
			{
				switch (text[2])
				{
				case '2':
					if (text == ".e2k" || text == ".s2k")
					{
						return "ETABS";
					}
					break;
				case 'w':
					if (!(text == ".dwg"))
					{
						break;
					}
					goto IL_0085;
				case 's':
					if (text == ".csv")
					{
						return "CSV";
					}
					break;
				case 'd':
					if (text == ".pdf")
					{
						return "PDF";
					}
					break;
				case 'l':
					goto IL_0112;
				case 'x':
					if (!(text == ".dxf"))
					{
						break;
					}
					goto IL_0085;
				case 'o':
					goto IL_019a;
				case 'p':
					goto IL_01b2;
				case 'n':
					goto IL_01f3;
				case 't':
					goto IL_0219;
					IL_0085:
					return "CAD";
				}
			}
			else if (length == 5)
			{
				switch (text[2])
				{
				case 't':
					goto IL_00fa;
				case 's':
					if (text == ".json")
					{
						return "JSON";
					}
					break;
				case 'l':
					goto IL_01ca;
				case 'o':
					goto IL_01e0;
				case 'p':
					goto IL_0206;
				}
			}
		}
		goto IL_0065;
		IL_0219:
		if (!(text == ".htm"))
		{
			goto IL_0065;
		}
		goto IL_010b;
		IL_00fa:
		if (!(text == ".html"))
		{
			goto IL_0065;
		}
		goto IL_010b;
		IL_0123:
		return "EXCEL";
		IL_01e0:
		if (!(text == ".docx"))
		{
			goto IL_0065;
		}
		goto IL_01ab;
		IL_01c3:
		return "IMAGE";
		IL_0206:
		if (!(text == ".jpeg"))
		{
			goto IL_0065;
		}
		goto IL_01c3;
		IL_01ab:
		return "WORD";
		IL_01ca:
		if (!(text == ".xlsx"))
		{
			goto IL_0065;
		}
		goto IL_0123;
		IL_0065:
		if (string.IsNullOrEmpty(text))
		{
			return "FILE";
		}
		return text.TrimStart('.').ToUpperInvariant();
		IL_0112:
		if (!(text == ".xls"))
		{
			goto IL_0065;
		}
		goto IL_0123;
		IL_01f3:
		if (!(text == ".png"))
		{
			goto IL_0065;
		}
		goto IL_01c3;
		IL_019a:
		if (!(text == ".doc"))
		{
			goto IL_0065;
		}
		goto IL_01ab;
		IL_01b2:
		if (!(text == ".jpg"))
		{
			goto IL_0065;
		}
		goto IL_01c3;
		IL_010b:
		return "HTML";
	}

	public static AiFileExtractResult sJkLO5vB8jH(string string_0)
	{
		AiFileExtractResult aiFileExtractResult2 = new AiFileExtractResult
		{
			FilePath = (string_0 ?? string.Empty),
			FileName = Path.GetFileName(string_0 ?? string.Empty),
			FileTypeBadge = GFiLO8lT77b(string_0 ?? string.Empty)
		};
		if (string.IsNullOrWhiteSpace(string_0) || !File.Exists(string_0))
		{
			aiFileExtractResult2.ErrorMessage = "Tep khong ton tai tren o dia.";
			return aiFileExtractResult2;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(string_0);
			aiFileExtractResult2.FileSizeBytes = fileInfo.Length;
			if (fileInfo.Length <= 26214400L)
			{
				string text;
				switch ((fileInfo.Extension ?? string.Empty).ToLowerInvariant())
				{
				case ".xls":
					text = M0dLq3sdph2(string_0, "Excel .xls");
					break;
				case ".pdf":
				{
					text = WCnLOoB7Hdl(string_0);
					aiFileExtractResult2.RenderedPageImagesBase64 = sm5LOKRwHfR(string_0);
					string text2 = (text ?? string.Empty).Trim();
					if (text2.Length < 40 && aiFileExtractResult2.RenderedPageImagesBase64.Count > 0)
					{
						int count = aiFileExtractResult2.RenderedPageImagesBase64.Count;
						string text3 = $"[Ban ve PDF: {fileInfo.Name} ({count} trang da duoc chuyen thanh anh Vision dinh kem). Hay quan sat truc tiep cac hinh anh trang ban ve PDF dinh kem de doc mat cat, kich thuoc, ky hieu thep va bang thong ke.]";
						text = (string.IsNullOrEmpty(text2) ? text3 : (text3 + "\n" + text2));
					}
					else if (text2.Length < 20 && aiFileExtractResult2.RenderedPageImagesBase64.Count == 0)
					{
						string text4 = $"[Tep PDF: {fileInfo.Name} ({yemLOuo6umc(fileInfo.Length)}) - Tep PDF chua ban ve vector/anh scan hoac font ma hoa CID. Hay su dung tinh nang 'Chup mot vung man hinh (Snip Region)' neu ban muon AI doc truc tiep hinh anh ban ve PDF.]";
						text = (string.IsNullOrEmpty(text2) ? text4 : (text4 + "\n" + text2));
					}
					break;
				}
				case ".xlsx":
					text = CSQLOOf9Qsa(string_0);
					break;
				case ".doc":
					text = M0dLq3sdph2(string_0, "Word .doc");
					break;
				case ".docx":
					text = pc3LOgPCjBV(string_0);
					break;
				default:
					text = RMjLO74LVZS(string_0);
					break;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (text.Length > 32000)
					{
						text = text.Substring(0, 32000) + $"\n... [Da cat bot do tep dai hon {32000} ky tu]";
					}
				}
				else
				{
					text = $"[Tep dinh kem: {fileInfo.Name} ({aiFileExtractResult2.FileTypeBadge}, {yemLOuo6umc(fileInfo.Length)}) - Khong trich xuat duoc van ban dang chu. Day co the la tep ban ve scan hoac nhi phan.]";
				}
				aiFileExtractResult2.ExtractedContent = text;
				aiFileExtractResult2.Success = true;
				return aiFileExtractResult2;
			}
			aiFileExtractResult2.ErrorMessage = "Tep vuot qua gioi han 25MB. Vui long chon tep nho hon.";
			return aiFileExtractResult2;
		}
		catch (Exception ex)
		{
			aiFileExtractResult2.ErrorMessage = "Khong the doc tep: " + ex.Message;
			return aiFileExtractResult2;
		}
	}

	public static string yemLOuo6umc(long long_0)
	{
		if (long_0 >= 1024L)
		{
			if (long_0 < 1048576L)
			{
				return $"{(double)long_0 / 1024.0:F1} KB";
			}
			return $"{(double)long_0 / 1048576.0:F2} MB";
		}
		return $"{long_0} B";
	}

	private static string mxdLO13KEFi(string string_0)
	{
		string text = Path.Combine(Path.GetTempPath(), "HtAi_Attach_" + Guid.NewGuid().ToString("N") + Path.GetExtension(string_0));
		using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using FileStream destination = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None);
		fileStream.CopyTo(destination);
		return text;
	}

	private static string RMjLO74LVZS(string string_0)
	{
		using FileStream stream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
		char[] array = new char[33024];
		int length = streamReader.ReadBlock(array, 0, array.Length);
		return new string(array, 0, length);
	}

	private static string CSQLOOf9Qsa(string string_0)
	{
		string path = mxdLO13KEFi(string_0);
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (Package package = Package.Open(path, FileMode.Open, FileAccess.Read))
			{
				List<string> list = new List<string>();
				Uri partUri = new Uri("/xl/sharedStrings.xml", UriKind.Relative);
				if (package.PartExists(partUri))
				{
					using Stream stream = package.GetPart(partUri).GetStream(FileMode.Open, FileAccess.Read);
					XDocument xDocument = XDocument.Load(stream);
					XNamespace xNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
					foreach (XElement item in xDocument.Descendants(xNamespace + "si"))
					{
						IEnumerable<string> enumerable = from t in item.Descendants(xNamespace + "t")
							select t.Value;
						list.Add(string.Concat(enumerable));
					}
				}
				List<string> list2 = new List<string>();
				Uri partUri2 = new Uri("/xl/workbook.xml", UriKind.Relative);
				if (package.PartExists(partUri2))
				{
					using Stream stream2 = package.GetPart(partUri2).GetStream(FileMode.Open, FileAccess.Read);
					XDocument xDocument2 = XDocument.Load(stream2);
					XNamespace xNamespace2 = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
					foreach (XElement item2 in xDocument2.Descendants(xNamespace2 + "sheet"))
					{
						string text = item2.Attribute("name")?.Value;
						if (!string.IsNullOrEmpty(text))
						{
							list2.Add(text);
						}
					}
				}
				List<PackagePart> list3 = (from p in package.GetParts()
					where p.Uri.OriginalString.StartsWith("/xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase) && p.Uri.OriginalString.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)
					select p).OrderBy((PackagePart p) => p.Uri.OriginalString, StringComparer.OrdinalIgnoreCase).ToList();
				for (int num = 0; num < list3.Count; num++)
				{
					PackagePart packagePart = list3[num];
					string value = ((num >= list2.Count) ? $"Sheet{num + 1}" : list2[num]);
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
					handler.AppendLiteral("### Bảng Excel - Sheet: ");
					handler.AppendFormatted(value);
					stringBuilder2.AppendLine(ref handler);
					using (Stream stream3 = packagePart.GetStream(FileMode.Open, FileAccess.Read))
					{
						XDocument xDocument3 = XDocument.Load(stream3);
						XNamespace xNamespace3 = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
						List<XElement> list4 = xDocument3.Descendants(xNamespace3 + "row").ToList();
						int num2 = 0;
						foreach (XElement item3 in list4)
						{
							List<string> list5 = new List<string>();
							bool flag = false;
							foreach (XElement item4 in item3.Elements(xNamespace3 + "c"))
							{
								int num3 = QMuLOq6ugem(item4.Attribute("r")?.Value);
								while (list5.Count < num3)
								{
									list5.Add(string.Empty);
								}
								string text2 = item4.Attribute("t")?.Value;
								string text3 = string.Empty;
								object obj;
								if (text2 == "s")
								{
									if (int.TryParse(item4.Element(xNamespace3 + "v")?.Value, out var result) && result >= 0 && result < list.Count)
									{
										text3 = list[result];
									}
								}
								else
								{
									if (!(text2 == "inlineStr"))
									{
										XElement? xElement = item4.Element(xNamespace3 + "v");
										if (xElement != null)
										{
											obj = xElement.Value;
											if (obj != null)
											{
												goto IL_01e4;
											}
										}
										else
										{
											obj = null;
										}
										obj = string.Empty;
										goto IL_01e4;
									}
									text3 = string.Concat(from x in item4.Descendants(xNamespace3 + "t")
										select x.Value);
								}
								goto IL_01fe;
								IL_01e4:
								text3 = (string)obj;
								if (double.TryParse(text3, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
								{
									text3 = ((!(Math.Abs(result2 - Math.Round(result2)) < 1E-06)) ? Math.Round(result2, 4).ToString(CultureInfo.InvariantCulture) : Math.Round(result2).ToString(CultureInfo.InvariantCulture));
								}
								goto IL_01fe;
								IL_01fe:
								text3 = text3.Replace("\r", " ").Replace("\n", " ").Trim();
								if (!string.IsNullOrEmpty(text3))
								{
									flag = true;
								}
								list5.Add(text3);
							}
							if (flag)
							{
								while (list5.Count > 0 && string.IsNullOrEmpty(list5[list5.Count - 1]))
								{
									list5.RemoveAt(list5.Count - 1);
								}
								stringBuilder.AppendLine("| " + string.Join(" | ", list5) + " |");
								num2++;
								if (num2 >= 250 || stringBuilder.Length >= 32000)
								{
									break;
								}
							}
						}
					}
					stringBuilder.AppendLine();
					if (stringBuilder.Length >= 32000)
					{
						break;
					}
				}
			}
			return stringBuilder.ToString().Trim();
		}
		finally
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
		}
	}

	private static int QMuLOq6ugem(string? string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 0;
		}
		int num = 0;
		foreach (char c in string_0)
		{
			if (c < 'A' || c > 'Z')
			{
				if (c < 'a' || c > 'z')
				{
					break;
				}
				num = num * 26 + (c - 97 + 1);
			}
			else
			{
				num = num * 26 + (c - 65 + 1);
			}
		}
		return Math.Max(0, num - 1);
	}

	private static string pc3LOgPCjBV(string string_0)
	{
		string path = mxdLO13KEFi(string_0);
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (Package package = Package.Open(path, FileMode.Open, FileAccess.Read))
			{
				Uri partUri = new Uri("/word/document.xml", UriKind.Relative);
				if (!package.PartExists(partUri))
				{
					return string.Empty;
				}
				using Stream stream = package.GetPart(partUri).GetStream(FileMode.Open, FileAccess.Read);
				XDocument xDocument = XDocument.Load(stream);
				XNamespace m6nPGJ0W62H = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
				XElement xElement = xDocument.Root?.Element(m6nPGJ0W62H + "body");
				if (xElement == null)
				{
					return string.Empty;
				}
				foreach (XElement item in xElement.Elements())
				{
					if (item.Name == m6nPGJ0W62H + "p")
					{
						string value = string.Concat(from t in item.Descendants(m6nPGJ0W62H + "t")
							select t.Value).Trim();
						if (!string.IsNullOrEmpty(value))
						{
							stringBuilder.AppendLine(value);
						}
					}
					else if (item.Name == m6nPGJ0W62H + "tbl")
					{
						stringBuilder.AppendLine();
						foreach (XElement item2 in item.Elements(m6nPGJ0W62H + "tr"))
						{
							List<string> list = (from tc in item2.Elements(m6nPGJ0W62H + "tc")
								select string.Join(" ", from p in tc.Elements(m6nPGJ0W62H + "p")
									select string.Concat(from t in p.Descendants(m6nPGJ0W62H + "t")
										select t.Value).Trim() into s
									where !string.IsNullOrEmpty(s)
									select s)).ToList();
							if (list.Any((string c) => !string.IsNullOrEmpty(c)))
							{
								stringBuilder.AppendLine("| " + string.Join(" | ", list) + " |");
							}
						}
						stringBuilder.AppendLine();
					}
					if (stringBuilder.Length >= 32000)
					{
						break;
					}
				}
			}
			return stringBuilder.ToString().Trim();
		}
		finally
		{
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
		}
	}

	private static Dictionary<string, string> kyELOaL3yhJ()
	{
		return new Dictionary<string, string>(StringComparer.Ordinal)
		{
			{ "AÙ", "Á" },
			{ "aù", "á" },
			{ "AØ", "À" },
			{ "aø", "à" },
			{ "AÛ", "Ả" },
			{ "aû", "ả" },
			{ "AÕ", "Ã" },
			{ "aõ", "ã" },
			{ "AÏ", "Ạ" },
			{ "aï", "ạ" },
			{ "EÙ", "É" },
			{ "eù", "é" },
			{ "EØ", "È" },
			{ "eø", "è" },
			{ "EÛ", "Ẻ" },
			{ "eû", "ẻ" },
			{ "EÕ", "Ẽ" },
			{ "eõ", "ẽ" },
			{ "EÏ", "Ẹ" },
			{ "eï", "ẹ" },
			{ "OÙ", "Ó" },
			{ "où", "ó" },
			{ "OØ", "Ò" },
			{ "oø", "ò" },
			{ "OÛ", "Ỏ" },
			{ "oû", "ỏ" },
			{ "OÕ", "Õ" },
			{ "oõ", "õ" },
			{ "OÏ", "Ọ" },
			{ "oï", "ọ" },
			{ "UÙ", "Ú" },
			{ "uù", "ú" },
			{ "UØ", "Ù" },
			{ "uø", "ù" },
			{ "UÛ", "Ủ" },
			{ "uû", "ủ" },
			{ "UÕ", "Ũ" },
			{ "uõ", "ũ" },
			{ "UÏ", "Ụ" },
			{ "uï", "ụ" },
			{ "YÙ", "Ý" },
			{ "yù", "ý" },
			{ "YØ", "Ỳ" },
			{ "yø", "ỳ" },
			{ "YÛ", "Ỷ" },
			{ "yû", "ỷ" },
			{ "YÕ", "Ỹ" },
			{ "yõ", "ỹ" },
			{ "YÏ", "Ỵ" },
			{ "yï", "ỵ" },
			{ "ÔÙ", "Ớ" },
			{ "ôù", "ớ" },
			{ "ÔØ", "Ờ" },
			{ "ôø", "ờ" },
			{ "ÔÛ", "Ở" },
			{ "ôû", "ở" },
			{ "ÔÕ", "Ỡ" },
			{ "ôõ", "ỡ" },
			{ "ÔÏ", "Ợ" },
			{ "ôï", "ợ" },
			{ "ÖÙ", "Ứ" },
			{ "öù", "ứ" },
			{ "ÖØ", "Ừ" },
			{ "öø", "ừ" },
			{ "ÖÛ", "Ử" },
			{ "öû", "ử" },
			{ "ÖÕ", "Ữ" },
			{ "öõ", "ữ" },
			{ "ÖÏ", "Ự" },
			{ "öï", "ự" },
			{ "AÂ", "Â" },
			{ "aâ", "â" },
			{ "AÁ", "Ấ" },
			{ "aá", "ấ" },
			{ "AÀ", "Ầ" },
			{ "aà", "ầ" },
			{ "AÅ", "Ẩ" },
			{ "aå", "ẩ" },
			{ "AÃ", "Ẫ" },
			{ "aã", "ẫ" },
			{ "AÄ", "Ậ" },
			{ "aä", "ậ" },
			{ "EÂ", "Ê" },
			{ "eâ", "ê" },
			{ "EÁ", "Ế" },
			{ "eá", "ế" },
			{ "EÀ", "Ề" },
			{ "eà", "ề" },
			{ "EÅ", "Ể" },
			{ "eå", "ể" },
			{ "EÃ", "Ễ" },
			{ "eã", "ễ" },
			{ "EÄ", "Ệ" },
			{ "eä", "ệ" },
			{ "OÂ", "Ô" },
			{ "oâ", "ô" },
			{ "OÁ", "Ố" },
			{ "oá", "ố" },
			{ "OÀ", "Ồ" },
			{ "oà", "ồ" },
			{ "OÅ", "Ổ" },
			{ "oå", "ổ" },
			{ "OÃ", "Ỗ" },
			{ "oã", "ỗ" },
			{ "OÄ", "Ộ" },
			{ "oä", "ộ" },
			{ "AÊ", "Ă" },
			{ "aê", "ă" },
			{ "AÉ", "Ắ" },
			{ "aé", "ắ" },
			{ "AÈ", "Ằ" },
			{ "aè", "ằ" },
			{ "AÚ", "Ẳ" },
			{ "aú", "ẳ" },
			{ "AÜ", "Ẵ" },
			{ "aü", "ẵ" },
			{ "AË", "Ặ" },
			{ "aë", "ặ" }
		};
	}

	public static List<string> sm5LOKRwHfR(string string_0, int int_0 = 6, int int_1 = 2400)
	{
		List<string> list = new List<string>();
		List<byte[]> list2 = EndLO40AHxm(string_0, 0, int_0, int_1, out var _);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(Convert.ToBase64String(list2[i]));
		}
		return list;
	}

	public static zeYF65PGeDPmIWEEP3qK mKMLOEFy1Du(string string_0, int int_0 = 1, double[]? cropNormBox = null, int int_1 = 2600)
	{
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		zeYF65PGeDPmIWEEP3qK zeYF65PGeDPmIWEEP3qK2 = new zeYF65PGeDPmIWEEP3qK
		{
			PageNumber = Math.Max(1, int_0),
			CropNormBox = cropNormBox
		};
		if (string.IsNullOrWhiteSpace(string_0) || !File.Exists(string_0))
		{
			zeYF65PGeDPmIWEEP3qK2.ErrorMessage = "Tep khong ton tai tren o dia.";
			return zeYF65PGeDPmIWEEP3qK2;
		}
		int num = Math.Max(400, Math.Min(4200, int_1));
		bool flag = cropNormBox != null && cropNormBox.Length >= 4;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 1.0;
		double num5 = 1.0;
		if (flag)
		{
			num2 = Math.Max(0.0, Math.Min(1.0, cropNormBox[0]));
			num3 = Math.Max(0.0, Math.Min(1.0, cropNormBox[1]));
			num4 = Math.Max(0.0, Math.Min(1.0, cropNormBox[2]));
			num5 = Math.Max(0.0, Math.Min(1.0, cropNormBox[3]));
			if (!(num4 >= num2))
			{
				double num6 = num2;
				num2 = num4;
				num4 = num6;
			}
			if (!(num5 >= num3))
			{
				double num7 = num3;
				num3 = num5;
				num5 = num7;
			}
			if (!(num4 - num2 >= 0.005) || !(num5 - num3 >= 0.005))
			{
				zeYF65PGeDPmIWEEP3qK2.ErrorMessage = "Vung crop khong hop le (chieu rong hoac cao qua nho, can [x1, y1, x2, y2] trong [0..1]).";
				return zeYF65PGeDPmIWEEP3qK2;
			}
			zeYF65PGeDPmIWEEP3qK2.CropNormBox = new double[4] { num2, num3, num4, num5 };
		}
		try
		{
			string text = (Path.GetExtension(string_0) ?? string.Empty).Trim().ToLowerInvariant();
			byte[] array = null;
			if (text == ".pdf")
			{
				zeYF65PGeDPmIWEEP3qK2.SourceKind = "pdf";
				int int_2 = num;
				if (flag)
				{
					double num8 = Math.Max(0.25, Math.Max(num4 - num2, num5 - num3));
					int_2 = Math.Max(num, Math.Min(4200, (int)Math.Round((double)num / num8)));
				}
				List<byte[]> list = EndLO40AHxm(string_0, Math.Max(0, zeYF65PGeDPmIWEEP3qK2.PageNumber - 1), 1, int_2, out var int_3);
				zeYF65PGeDPmIWEEP3qK2.TotalPages = Math.Max(1, int_3);
				if (list.Count == 0)
				{
					zeYF65PGeDPmIWEEP3qK2.ErrorMessage = $"Khong render duoc trang {zeYF65PGeDPmIWEEP3qK2.PageNumber} cua PDF (tong so trang: {int_3}).";
					return zeYF65PGeDPmIWEEP3qK2;
				}
				array = list[0];
			}
			else
			{
				zeYF65PGeDPmIWEEP3qK2.SourceKind = "image";
				zeYF65PGeDPmIWEEP3qK2.TotalPages = 1;
				zeYF65PGeDPmIWEEP3qK2.PageNumber = 1;
				using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using MemoryStream memoryStream = new MemoryStream();
				fileStream.CopyTo(memoryStream);
				array = memoryStream.ToArray();
			}
			if (array == null || array.Length < 16)
			{
				zeYF65PGeDPmIWEEP3qK2.ErrorMessage = "Du lieu anh nguon rong hoac bi hong.";
				return zeYF65PGeDPmIWEEP3qK2;
			}
			BitmapImage bitmapImage;
			using (MemoryStream streamSource = new MemoryStream(array))
			{
				bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = streamSource;
				bitmapImage.EndInit();
				((Freezable)bitmapImage).Freeze();
			}
			int pixelWidth = bitmapImage.PixelWidth;
			int pixelHeight = bitmapImage.PixelHeight;
			zeYF65PGeDPmIWEEP3qK2.SourceWidthPx = pixelWidth;
			zeYF65PGeDPmIWEEP3qK2.SourceHeightPx = pixelHeight;
			if (pixelWidth <= 0 || pixelHeight <= 0)
			{
				zeYF65PGeDPmIWEEP3qK2.ErrorMessage = "Kich thuoc pixel anh nguon khong hop le.";
				return zeYF65PGeDPmIWEEP3qK2;
			}
			BitmapSource bitmapSource = bitmapImage;
			if (flag)
			{
				int num9 = Math.Max(0, Math.Min(pixelWidth - 1, (int)Math.Floor(num2 * (double)pixelWidth)));
				int num10 = Math.Max(0, Math.Min(pixelHeight - 1, (int)Math.Floor(num3 * (double)pixelHeight)));
				int num11 = Math.Max(num9 + 1, Math.Min(pixelWidth, (int)Math.Ceiling(num4 * (double)pixelWidth)));
				int num12 = Math.Max(num10 + 1, Math.Min(pixelHeight, (int)Math.Ceiling(num5 * (double)pixelHeight)));
				int num13 = Math.Max(1, num11 - num9);
				int num14 = Math.Max(1, num12 - num10);
				CroppedBitmap croppedBitmap = new CroppedBitmap(bitmapSource, new Int32Rect(num9, num10, num13, num14));
				((Freezable)croppedBitmap).Freeze();
				bitmapSource = croppedBitmap;
			}
			int num15 = Math.Max(bitmapSource.PixelWidth, bitmapSource.PixelHeight);
			if (num15 > num && num15 > 0)
			{
				double num16 = (double)num / (double)num15;
				TransformedBitmap transformedBitmap = new TransformedBitmap(bitmapSource, new ScaleTransform(num16, num16));
				((Freezable)transformedBitmap).Freeze();
				bitmapSource = transformedBitmap;
			}
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource));
			using MemoryStream memoryStream2 = new MemoryStream();
			pngBitmapEncoder.Save(memoryStream2);
			byte[] array2 = memoryStream2.ToArray();
			zeYF65PGeDPmIWEEP3qK2.ImageBase64 = Convert.ToBase64String(array2);
			zeYF65PGeDPmIWEEP3qK2.WidthPx = bitmapSource.PixelWidth;
			zeYF65PGeDPmIWEEP3qK2.HeightPx = bitmapSource.PixelHeight;
			zeYF65PGeDPmIWEEP3qK2.Success = array2.Length != 0 && !string.IsNullOrEmpty(zeYF65PGeDPmIWEEP3qK2.ImageBase64);
			if (!zeYF65PGeDPmIWEEP3qK2.Success)
			{
				zeYF65PGeDPmIWEEP3qK2.ErrorMessage = "Khong ma hoa duoc anh PNG dau ra.";
			}
		}
		catch (Exception ex)
		{
			zeYF65PGeDPmIWEEP3qK2.ErrorMessage = "Loi xu ly anh/PDF do phan giai cao: " + ex.Message;
		}
		return zeYF65PGeDPmIWEEP3qK2;
	}

	private static List<byte[]> EndLO40AHxm(string string_0, int int_0, int int_1, int int_2, out int int_3)
	{
		int_3 = 0;
		List<byte[]> list = new List<byte[]>();
		if (string.IsNullOrWhiteSpace(string_0) || !File.Exists(string_0))
		{
			return list;
		}
		int value = Math.Max(0, int_0);
		int num = Math.Max(1, Math.Min(12, int_1));
		int num2 = Math.Max(400, Math.Min(4200, int_2));
		string text = Path.Combine(Path.GetTempPath(), "HtAi_PdfRender_" + Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, "input.pdf");
			using (FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using FileStream destination = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.None);
				fileStream.CopyTo(destination);
			}
			string text3 = Path.Combine(text, "render_pdf.ps1");
			File.WriteAllText(text3, "param(\r\n    [string]$PdfPath,\r\n    [string]$OutDir,\r\n    [int]$StartPage = 0,\r\n    [int]$MaxPages = 6,\r\n    [int]$MaxLongEdgePx = 2400\r\n)\r\n$ErrorActionPreference = 'Stop'\r\nAdd-Type -AssemblyName System.Runtime.WindowsRuntime\r\n\r\n$asTaskGeneric = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {\r\n    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1'\r\n})[0]\r\n\r\n$asTaskAction = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {\r\n    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction'\r\n})[0]\r\n\r\nfunction Await-Op($WinRtTask, $ResultType) {\r\n    $netTask = $asTaskGeneric.MakeGenericMethod($ResultType).Invoke($null, @($WinRtTask))\r\n    $netTask.Wait(-1) | Out-Null\r\n    return $netTask.Result\r\n}\r\n\r\nfunction Await-Action($WinRtAction) {\r\n    $netTask = $asTaskAction.Invoke($null, @($WinRtAction))\r\n    $netTask.Wait(-1) | Out-Null\r\n}\r\n\r\n$null = [Windows.Storage.StorageFile, Windows.Storage, ContentType=WindowsRuntime]\r\n$null = [Windows.Data.Pdf.PdfDocument, Windows.Data.Pdf, ContentType=WindowsRuntime]\r\n$null = [Windows.Data.Pdf.PdfPageRenderOptions, Windows.Data.Pdf, ContentType=WindowsRuntime]\r\n$null = [Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType=WindowsRuntime]\r\n$null = [Windows.Storage.Streams.DataReader, Windows.Storage.Streams, ContentType=WindowsRuntime]\r\ntry { $null = [Windows.UI.Color, Windows.UI, ContentType=WindowsRuntime] } catch {}\r\n\r\n$file = Await-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync($PdfPath)) ([Windows.Storage.StorageFile])\r\n$pdfDoc = Await-Op ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($file)) ([Windows.Data.Pdf.PdfDocument])\r\n\r\n$totalPages = [int]$pdfDoc.PageCount\r\nWrite-Output ('TOTAL_PAGES=' + $totalPages)\r\n$safeStart = [Math]::Max(0, $StartPage)\r\n$endPage = [Math]::Min($totalPages, $safeStart + $MaxPages)\r\n\r\nfor ($i = $safeStart; $i -lt $endPage; $i++) {\r\n    $page = $pdfDoc.GetPage([uint32]$i)\r\n    try {\r\n        $w = [double]$page.Size.Width\r\n        $h = [double]$page.Size.Height\r\n        $longEdge = [Math]::Max($w, $h)\r\n        $scale = 1.0\r\n        if ($longEdge -gt 1.0) {\r\n            $scale = [double]$MaxLongEdgePx / $longEdge\r\n        }\r\n        $dstW = [uint32][Math]::Max(64, [Math]::Round($w * $scale))\r\n        $dstH = [uint32][Math]::Max(64, [Math]::Round($h * $scale))\r\n\r\n        $opts = New-Object Windows.Data.Pdf.PdfPageRenderOptions\r\n        $opts.DestinationWidth = $dstW\r\n        $opts.DestinationHeight = $dstH\r\n        try {\r\n            $bg = New-Object Windows.UI.Color\r\n            $bg.A = 255; $bg.R = 255; $bg.G = 255; $bg.B = 255\r\n            $opts.BackgroundColor = $bg\r\n        } catch {}\r\n\r\n        $memStream = New-Object Windows.Storage.Streams.InMemoryRandomAccessStream\r\n        try {\r\n            Await-Action ($page.RenderToStreamAsync($memStream, $opts))\r\n            $size = [uint32]$memStream.Size\r\n            $memStream.Seek(0)\r\n            $reader = New-Object Windows.Storage.Streams.DataReader($memStream)\r\n            $null = Await-Op ($reader.LoadAsync($size)) ([uint32])\r\n            $bytes = New-Object byte[] $size\r\n            $reader.ReadBytes($bytes)\r\n            $reader.DetachStream() | Out-Null\r\n            $reader.Dispose()\r\n\r\n            $outFile = Join-Path $OutDir ('page_{0}.png' -f ($i - $safeStart))\r\n            [System.IO.File]::WriteAllBytes($outFile, $bytes)\r\n        }\r\n        finally {\r\n            $memStream.Dispose()\r\n        }\r\n    }\r\n    finally {\r\n        $page.Dispose()\r\n    }\r\n}\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string text4 = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell\\v1.0\\powershell.exe");
			string fileName = ((!File.Exists(text4)) ? "powershell.exe" : text4);
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = fileName,
				Arguments = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{text3}\" -PdfPath \"{text2}\" -OutDir \"{text}\" -StartPage {value} -MaxPages {num} -MaxLongEdgePx {num2}",
				CreateNoWindow = true,
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			int uG4PGBr6YHX = 0;
			using (Process process = new Process
			{
				StartInfo = startInfo
			})
			{
				process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
				{
					if (!string.IsNullOrWhiteSpace(e.Data) && e.Data.StartsWith("TOTAL_PAGES=", StringComparison.OrdinalIgnoreCase) && int.TryParse(e.Data.Substring("TOTAL_PAGES=".Length).Trim(), out var result) && result > 0)
					{
						uG4PGBr6YHX = result;
					}
				};
				process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
				{
				};
				process.Start();
				process.BeginOutputReadLine();
				process.BeginErrorReadLine();
				int milliseconds = ((num2 <= 2500) ? 18000 : 25000);
				if (!process.WaitForExit(milliseconds))
				{
					try
					{
						process.Kill();
					}
					catch
					{
					}
				}
			}
			int_3 = uG4PGBr6YHX;
			for (int num3 = 0; num3 < num; num3++)
			{
				string path = Path.Combine(text, $"page_{num3}.png");
				if (File.Exists(path))
				{
					byte[] array = File.ReadAllBytes(path);
					if (array.Length > 64)
					{
						list.Add(array);
					}
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private static string WCnLOoB7Hdl(string string_0)
	{
		byte[] array;
		using (FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			int num = (int)Math.Min(fileStream.Length, 26214400L);
			array = new byte[num];
			int i;
			int num2;
			for (i = 0; i < num; i += num2)
			{
				num2 = fileStream.Read(array, i, num - i);
				if (num2 <= 0)
				{
					break;
				}
			}
			if (i < num)
			{
				Array.Resize(ref array, i);
			}
		}
		Encoding encoding = Encoding.GetEncoding(28591);
		string text = encoding.GetString(array);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<int, byte[]> dictionary2 = new Dictionary<int, byte[]>();
		Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
		foreach (Match item in Regex.Matches(text, "(\\d+)\\s+(\\d+)\\s+obj\\b"))
		{
			if (!int.TryParse(item.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				continue;
			}
			int num3 = item.Index + item.Length;
			int num4 = text.IndexOf("endobj", num3, StringComparison.Ordinal);
			if (num4 < 0)
			{
				num4 = Math.Min(text.Length, num3 + 65536);
			}
			int num5 = VkSLOklgoAY(text, num3, num4);
			if (num5 < 0)
			{
				dictionary[result] = text.Substring(num3, num4 - num3);
				continue;
			}
			string text2 = (dictionary[result] = text.Substring(num3, num5 - num3));
			if (text2.IndexOf("/Subtype/Image", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("/Subtype /Image", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("/Subtype/Type1C", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("/Subtype /Type1C", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("/Length1", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			int num6 = num5 + 6;
			if (num6 < array.Length && array[num6] == 13)
			{
				num6++;
			}
			if (num6 < array.Length && array[num6] == 10)
			{
				num6++;
			}
			int num7 = text.IndexOf("endstream", num6, StringComparison.Ordinal);
			if (num7 <= num6)
			{
				continue;
			}
			int num8 = num7 - num6;
			if (num8 > 0 && num8 <= 8388608)
			{
				byte[] array2 = JpLLOAnERc6(array, num6, num8, text2);
				if (array2 != null && array2.Length != 0)
				{
					dictionary2[result] = array2;
					dictionary3[result] = encoding.GetString(array2);
				}
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, string> item2 in dictionary)
		{
			if (Regex.IsMatch(item2.Value, "/Type\\s*/ObjStm\\b") && dictionary3.ContainsKey(item2.Key))
			{
				list.Add(item2.Key);
			}
		}
		foreach (int item3 in list)
		{
			string input = dictionary[item3];
			string text4 = dictionary3[item3];
			Match match2 = Regex.Match(input, "/N\\s+(\\d+)");
			Match match3 = Regex.Match(input, "/First\\s+(\\d+)");
			if (!match2.Success || !match3.Success || !int.TryParse(match2.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) || !int.TryParse(match3.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3) || result3 <= 0 || result3 >= text4.Length || result2 <= 0)
			{
				continue;
			}
			MatchCollection matchCollection = Regex.Matches(text4.Substring(0, result3), "\\d+");
			List<KeyValuePair<int, int>> list2 = new List<KeyValuePair<int, int>>();
			for (int j = 0; j + 1 < matchCollection.Count; j += 2)
			{
				if (list2.Count >= result2)
				{
					break;
				}
				if (int.TryParse(matchCollection[j].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4) && int.TryParse(matchCollection[j + 1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result5))
				{
					list2.Add(new KeyValuePair<int, int>(result4, result5));
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				int num9 = result3 + list2[k].Value;
				int num10 = ((k + 1 >= list2.Count) ? text4.Length : (result3 + list2[k + 1].Value));
				if (num9 >= result3 && num9 < num10 && num10 <= text4.Length)
				{
					int key = list2[k].Key;
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = text4.Substring(num9, num10 - num9);
					}
				}
			}
		}
		Dictionary<int, iMueNbPGLGPMeehiSTRb> dictionary4 = new Dictionary<int, iMueNbPGLGPMeehiSTRb>();
		iMueNbPGLGPMeehiSTRb iMueNbPGLGPMeehiSTRb2 = new iMueNbPGLGPMeehiSTRb();
		foreach (KeyValuePair<int, string> item4 in dictionary3)
		{
			if (item4.Value.IndexOf("beginbfchar", StringComparison.Ordinal) < 0 && item4.Value.IndexOf("beginbfrange", StringComparison.Ordinal) < 0)
			{
				continue;
			}
			iMueNbPGLGPMeehiSTRb iMueNbPGLGPMeehiSTRb3 = KZeLOdvWhfl(item4.Value);
			if (iMueNbPGLGPMeehiSTRb3.vTFPGiFjW4G.Count <= 0)
			{
				continue;
			}
			dictionary4[item4.Key] = iMueNbPGLGPMeehiSTRb3;
			if (iMueNbPGLGPMeehiSTRb3.niwPGC5V7r4 == 2)
			{
				iMueNbPGLGPMeehiSTRb2.niwPGC5V7r4 = 2;
			}
			foreach (KeyValuePair<int, string> item5 in iMueNbPGLGPMeehiSTRb3.vTFPGiFjW4G)
			{
				if (!iMueNbPGLGPMeehiSTRb2.vTFPGiFjW4G.ContainsKey(item5.Key))
				{
					iMueNbPGLGPMeehiSTRb2.vTFPGiFjW4G[item5.Key] = item5.Value;
				}
			}
		}
		Dictionary<int, iMueNbPGLGPMeehiSTRb> dictionary5 = new Dictionary<int, iMueNbPGLGPMeehiSTRb>();
		foreach (KeyValuePair<int, string> item6 in dictionary)
		{
			Match match4 = Regex.Match(item6.Value, "/ToUnicode\\s+(\\d+)\\s+\\d+\\s+R");
			if (match4.Success && int.TryParse(match4.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result6) && dictionary4.TryGetValue(result6, out var value))
			{
				dictionary5[item6.Key] = value;
			}
		}
		Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary6 = new Dictionary<string, iMueNbPGLGPMeehiSTRb>(StringComparer.Ordinal);
		foreach (KeyValuePair<int, string> item7 in dictionary)
		{
			foreach (Match item8 in Regex.Matches(item7.Value, "/([A-Za-z0-9_.+-]+)\\s+(\\d+)\\s+\\d+\\s+R"))
			{
				if (int.TryParse(item8.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result7) && dictionary5.TryGetValue(result7, out var value2) && !dictionary6.ContainsKey(item8.Groups[1].Value))
				{
					dictionary6[item8.Groups[1].Value] = value2;
				}
			}
		}
		List<int> list3 = TV4LOt8ac1J(dictionary);
		StringBuilder stringBuilder = new StringBuilder();
		if (list3.Count > 0)
		{
			int num11 = 0;
			foreach (int item9 in list3)
			{
				num11++;
				if (!dictionary.TryGetValue(item9, out var value3) || string.IsNullOrEmpty(value3))
				{
					continue;
				}
				string string_1 = I7oLqVWnjCO(value3, dictionary);
				Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_ = MsGLqswDkfx(string_1, dictionary, dictionary5);
				Dictionary<string, int> dictionary_2 = yCVLqHXMSpd(string_1, dictionary);
				List<int> list4 = uJbLqUNqTpr(value3, dictionary);
				if (list4.Count == 0)
				{
					continue;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (int item10 in list4)
				{
					if (dictionary3.TryGetValue(item10, out var value4) && !string.IsNullOrEmpty(value4))
					{
						if (stringBuilder2.Length > 0)
						{
							stringBuilder2.Append('\n');
						}
						stringBuilder2.Append(value4);
					}
				}
				if (stringBuilder2.Length == 0)
				{
					continue;
				}
				List<string> list5 = new List<string>();
				HashSet<int> hashSet_ = new HashSet<int>();
				bfALqLsOudG(stringBuilder2.ToString(), dictionary_, dictionary6, iMueNbPGLGPMeehiSTRb2, dictionary_2, dictionary, dictionary3, dictionary5, hashSet_, list5);
				if (list5.Count > 0)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.AppendLine();
					}
					StringBuilder stringBuilder3 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder3);
					handler.AppendLiteral("=== Trang ");
					handler.AppendFormatted(num11);
					handler.AppendLiteral(" ===");
					stringBuilder3.AppendLine(ref handler);
					foreach (string item11 in list5)
					{
						stringBuilder.AppendLine(item11);
						if (stringBuilder.Length >= 32000)
						{
							break;
						}
					}
				}
				if (stringBuilder.Length >= 32000)
				{
					break;
				}
			}
		}
		if (stringBuilder.Length == 0)
		{
			List<string> list6 = new List<string>();
			Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_3 = new Dictionary<string, iMueNbPGLGPMeehiSTRb>(StringComparer.Ordinal);
			Dictionary<string, int> dictionary_4 = new Dictionary<string, int>(StringComparer.Ordinal);
			HashSet<int> hashSet_2 = new HashSet<int>();
			foreach (KeyValuePair<int, string> item12 in dictionary3.OrderBy((KeyValuePair<int, string> keyValuePair) => keyValuePair.Key))
			{
				if (!dictionary4.ContainsKey(item12.Key) && item12.Value.IndexOf("BT", StringComparison.Ordinal) >= 0)
				{
					bfALqLsOudG(item12.Value, dictionary_3, dictionary6, iMueNbPGLGPMeehiSTRb2, dictionary_4, dictionary, dictionary3, dictionary5, hashSet_2, list6);
					if (list6.Count > 400)
					{
						break;
					}
				}
			}
			foreach (string item13 in list6)
			{
				stringBuilder.AppendLine(item13);
				if (stringBuilder.Length >= 32000)
				{
					break;
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static int VkSLOklgoAY(string string_0, int int_0, int int_1)
	{
		int num = int_0;
		while (num < int_1)
		{
			int num2 = string_0.IndexOf("stream", num, StringComparison.Ordinal);
			if (num2 < 0 || num2 >= int_1)
			{
				return -1;
			}
			bool num3 = num2 >= 3 && string_0[num2 - 3] == 'e' && string_0[num2 - 2] == 'n' && string_0[num2 - 1] == 'd';
			char c = ((num2 + 6 < string_0.Length) ? string_0[num2 + 6] : '\0');
			bool flag = c == '\r' || c == '\n' || c == ' ';
			if (!num3 & flag)
			{
				return num2;
			}
			num = num2 + 6;
		}
		return -1;
	}

	private static byte[]? JpLLOAnERc6(Array array_0, int int_0, int int_1, string string_0)
	{
		if (int_1 > 0 && int_0 >= 0 && int_0 + int_1 <= array_0.Length)
		{
			int num = int_1;
			while (num > 2 && (((byte[])array_0)[int_0 + num - 1] == 10 || ((byte[])array_0)[int_0 + num - 1] == 13))
			{
				num--;
			}
			if (string_0.IndexOf("FlateDecode", StringComparison.OrdinalIgnoreCase) < 0 && !Regex.IsMatch(string_0, "/Filter\\s*/Fl\\b"))
			{
				if (string_0.IndexOf("/Filter", StringComparison.OrdinalIgnoreCase) < 0)
				{
					int num2 = Math.Min(num, 524288);
					byte[] array = new byte[num2];
					Buffer.BlockCopy(array_0, int_0, array, 0, num2);
					return array;
				}
				return null;
			}
			byte[] array2 = XQHLOFJnB4P((byte[])array_0, int_0, num) ?? ((num != int_1) ? XQHLOFJnB4P((byte[])array_0, int_0, int_1) : null);
			if (array2 == null || array2.Length == 0)
			{
				return null;
			}
			Match match = Regex.Match(string_0, "/Predictor\\s+(\\d+)");
			if (match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 10)
			{
				int result2 = 1;
				int result3 = 1;
				int result4 = 8;
				Match match2 = Regex.Match(string_0, "/Columns\\s+(\\d+)");
				if (match2.Success)
				{
					int.TryParse(match2.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2);
				}
				Match match3 = Regex.Match(string_0, "/Colors\\s+(\\d+)");
				if (match3.Success)
				{
					int.TryParse(match3.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result3);
				}
				Match match4 = Regex.Match(string_0, "/BitsPerComponent\\s+(\\d+)");
				if (match4.Success)
				{
					int.TryParse(match4.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result4);
				}
				return PTGLOYa1Aa6(array2, Math.Max(1, result2), Math.Max(1, result3), Math.Max(1, result4));
			}
			return array2;
		}
		return null;
	}

	private static byte[]? XQHLOFJnB4P(byte[] byte_0, int int_0, int int_1)
	{
		if (int_1 > 2)
		{
			int[] array = (((byte_0[int_0] & 0xF) != 8 || ((byte_0[int_0] << 8) + byte_0[int_0 + 1]) % 31 != 0) ? new int[2] { 0, 2 } : new int[2] { 2, 0 });
			foreach (int num in array)
			{
				if (int_1 <= num)
				{
					continue;
				}
				try
				{
					using MemoryStream stream = new MemoryStream(byte_0, int_0 + num, int_1 - num);
					using DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress);
					using MemoryStream memoryStream = new MemoryStream();
					byte[] array2 = new byte[8192];
					int count;
					while ((count = deflateStream.Read(array2, 0, array2.Length)) > 0)
					{
						memoryStream.Write(array2, 0, count);
						if (memoryStream.Length > 4194304L)
						{
							break;
						}
					}
					if (memoryStream.Length > 0L)
					{
						return memoryStream.ToArray();
					}
				}
				catch
				{
				}
			}
			return null;
		}
		return null;
	}

	private static byte[] PTGLOYa1Aa6(Array array_0, int int_0, int int_1, int int_2)
	{
		int num = Math.Max(1, (int_1 * int_2 + 7) / 8);
		int num2 = Math.Max(1, (int_0 * int_1 * int_2 + 7) / 8);
		int num3 = num2 + 1;
		if (array_0.Length >= num3)
		{
			int num4 = array_0.Length / num3;
			byte[] array = new byte[num4 * num2];
			byte[] array2 = new byte[num2];
			byte[] array3 = new byte[num2];
			for (int i = 0; i < num4; i++)
			{
				int num5 = i * num3;
				byte b = ((byte[])array_0)[num5];
				Buffer.BlockCopy(array_0, num5 + 1, array3, 0, num2);
				for (int j = 0; j < num2; j++)
				{
					int num6 = ((j >= num) ? array3[j - num] : 0);
					int num7 = array2[j];
					int num8 = ((j >= num) ? array2[j - num] : 0);
					switch (b)
					{
					case 3:
						array3[j] = (byte)(array3[j] + (num6 + num7 >> 1));
						break;
					case 4:
					{
						int num9 = num6 + num7 - num8;
						int num10 = Math.Abs(num9 - num6);
						int num11 = Math.Abs(num9 - num7);
						int num12 = Math.Abs(num9 - num8);
						int num13;
						if (num10 <= num11 && num10 <= num12)
						{
							num13 = num6;
						}
						else
						{
							num13 = ((num11 <= num12) ? num7 : num8);
						}
						array3[j] = (byte)(array3[j] + num13);
						break;
					}
					case 2:
						array3[j] = (byte)(array3[j] + num7);
						break;
					case 1:
						array3[j] = (byte)(array3[j] + num6);
						break;
					}
				}
				Buffer.BlockCopy(array3, 0, array, i * num2, num2);
				Buffer.BlockCopy(array3, 0, array2, 0, num2);
			}
			return array;
		}
		return (byte[])array_0;
	}

	private static iMueNbPGLGPMeehiSTRb KZeLOdvWhfl(string string_0)
	{
		iMueNbPGLGPMeehiSTRb iMueNbPGLGPMeehiSTRb2 = new iMueNbPGLGPMeehiSTRb();
		foreach (Match item in Regex.Matches(string_0, "begincodespacerange([\\s\\S]*?)endcodespacerange"))
		{
			if (Regex.IsMatch(item.Groups[1].Value, "<[0-9A-Fa-f]{4}>"))
			{
				iMueNbPGLGPMeehiSTRb2.niwPGC5V7r4 = 2;
			}
		}
		foreach (Match item2 in Regex.Matches(string_0, "beginbfchar([\\s\\S]*?)endbfchar"))
		{
			foreach (Match item3 in Regex.Matches(item2.Groups[1].Value, "<([0-9A-Fa-f]+)>\\s*<([0-9A-Fa-f]+)>"))
			{
				string value = item3.Groups[1].Value;
				string value2 = item3.Groups[2].Value;
				if (value.Length > 2)
				{
					iMueNbPGLGPMeehiSTRb2.niwPGC5V7r4 = 2;
				}
				if (int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
				{
					string value3 = WKjLOpm9cXl(value2);
					if (!string.IsNullOrEmpty(value3))
					{
						iMueNbPGLGPMeehiSTRb2.vTFPGiFjW4G[result] = value3;
					}
				}
			}
		}
		foreach (Match item4 in Regex.Matches(string_0, "beginbfrange([\\s\\S]*?)endbfrange"))
		{
			string value4 = item4.Groups[1].Value;
			foreach (Match item5 in Regex.Matches(value4, "<([0-9A-Fa-f]+)>\\s*<([0-9A-Fa-f]+)>\\s*\\[([\\s\\S]*?)\\]"))
			{
				string value5 = item5.Groups[1].Value;
				string value6 = item5.Groups[2].Value;
				if (value5.Length > 2)
				{
					iMueNbPGLGPMeehiSTRb2.niwPGC5V7r4 = 2;
				}
				if (!int.TryParse(value5, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2) || !int.TryParse(value6, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result3))
				{
					continue;
				}
				MatchCollection matchCollection = Regex.Matches(item5.Groups[3].Value, "<([0-9A-Fa-f]+)>");
				for (int i = 0; i < matchCollection.Count && result2 + i <= result3; i++)
				{
					string value7 = WKjLOpm9cXl(matchCollection[i].Groups[1].Value);
					if (!string.IsNullOrEmpty(value7))
					{
						iMueNbPGLGPMeehiSTRb2.vTFPGiFjW4G[result2 + i] = value7;
					}
				}
			}
			foreach (Match item6 in Regex.Matches(Regex.Replace(value4, "<[0-9A-Fa-f]+>\\s*<[0-9A-Fa-f]+>\\s*\\[[\\s\\S]*?\\]", " "), "<([0-9A-Fa-f]+)>\\s*<([0-9A-Fa-f]+)>\\s*<([0-9A-Fa-f]+)>"))
			{
				string value8 = item6.Groups[1].Value;
				string value9 = item6.Groups[2].Value;
				string value10 = item6.Groups[3].Value;
				if (value8.Length > 2)
				{
					iMueNbPGLGPMeehiSTRb2.niwPGC5V7r4 = 2;
				}
				if (!int.TryParse(value8, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result4) || !int.TryParse(value9, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result5))
				{
					continue;
				}
				int num = Math.Min(result5, result4 + 2048);
				if (value10.Length <= 4 && int.TryParse(value10, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result6))
				{
					for (int j = result4; j <= num; j++)
					{
						int num2 = result6 + (j - result4);
						if (num2 > 0 && num2 <= 1114111 && (num2 < 55296 || num2 > 57343))
						{
							iMueNbPGLGPMeehiSTRb2.vTFPGiFjW4G[j] = char.ConvertFromUtf32(num2);
						}
					}
					continue;
				}
				string text = WKjLOpm9cXl(value10);
				if (!string.IsNullOrEmpty(text))
				{
					char c = text[text.Length - 1];
					string text2 = text.Substring(0, text.Length - 1);
					for (int k = result4; k <= num; k++)
					{
						iMueNbPGLGPMeehiSTRb2.vTFPGiFjW4G[k] = text2 + (char)(c + (k - result4));
					}
				}
			}
		}
		return iMueNbPGLGPMeehiSTRb2;
	}

	private static string WKjLOpm9cXl(string string_0)
	{
		string text = Regex.Replace(string_0 ?? string.Empty, "\\s+", "");
		if (text.Length == 0)
		{
			return string.Empty;
		}
		if (text.Length % 2 != 0)
		{
			text = "0" + text;
		}
		byte[] array = new byte[text.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
		}
		if (array.Length != 1)
		{
			if (array.Length % 2 != 0)
			{
				return Encoding.UTF8.GetString(array).TrimEnd('\0');
			}
			return Encoding.BigEndianUnicode.GetString(array).TrimEnd('\0');
		}
		char c = (char)array[0];
		return c.ToString();
	}

	private static List<int> TV4LOt8ac1J(Dictionary<int, string> dictionary_2)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet_ = new HashSet<int>();
		int num = -1;
		foreach (KeyValuePair<int, string> item in dictionary_2)
		{
			if (Regex.IsMatch(item.Value, "/Type\\s*/Catalog\\b"))
			{
				Match match = Regex.Match(item.Value, "/Pages\\s+(\\d+)\\s+\\d+\\s+R");
				if (match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					num = result;
					break;
				}
			}
		}
		if (num > 0)
		{
			QnhLOz8pe06(num, dictionary_2, hashSet_, hashSet, list);
		}
		foreach (int item2 in dictionary_2.Keys.OrderBy((int k) => k))
		{
			if (!hashSet.Contains(item2) && Regex.IsMatch(dictionary_2[item2], "/Type\\s*/Page(?![A-Za-z])"))
			{
				hashSet.Add(item2);
				list.Add(item2);
			}
		}
		return list;
	}

	private static void QnhLOz8pe06(int int_0, Dictionary<int, string> dictionary_2, HashSet<int> hashSet_1, HashSet<int> hashSet_2, List<int> list_0)
	{
		if (!hashSet_1.Add(int_0) || !dictionary_2.TryGetValue(int_0, out var value) || string.IsNullOrEmpty(value))
		{
			return;
		}
		if (!Regex.IsMatch(value, "/Type\\s*/Page(?![A-Za-z])"))
		{
			Match match = Regex.Match(value, "/Kids\\s*\\[([\\s\\S]*?)\\]");
			if (!match.Success)
			{
				return;
			}
			{
				foreach (Match item in Regex.Matches(match.Groups[1].Value, "(\\d+)\\s+\\d+\\s+R"))
				{
					if (int.TryParse(item.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						QnhLOz8pe06(result, dictionary_2, hashSet_1, hashSet_2, list_0);
					}
				}
				return;
			}
		}
		if (hashSet_2.Add(int_0))
		{
			list_0.Add(int_0);
		}
	}

	private static string I7oLqVWnjCO(string string_0, Dictionary<int, string> dictionary_2)
	{
		string text = string_0;
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		string text2;
		while (true)
		{
			if (num < 6 && !string.IsNullOrEmpty(text))
			{
				Match match = Regex.Match(text, "/Resources\\s+(\\d+)\\s+\\d+\\s+R");
				if (match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && dictionary_2.TryGetValue(result, out var value))
				{
					return value;
				}
				text2 = HfsLqnSuXLM(text, "/Resources");
				if (!string.IsNullOrEmpty(text2))
				{
					break;
				}
				Match match2 = Regex.Match(text, "/Parent\\s+(\\d+)\\s+\\d+\\s+R");
				if (match2.Success && int.TryParse(match2.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && hashSet.Add(result2) && dictionary_2.TryGetValue(result2, out var value2))
				{
					text = value2;
					num++;
					continue;
				}
			}
			return string.Empty;
		}
		return text2;
	}

	private static string? HfsLqnSuXLM(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			int num = string_0.IndexOf(string_1, StringComparison.Ordinal);
			if (num >= 0)
			{
				int num2 = string_0.IndexOf("<<", num + string_1.Length, StringComparison.Ordinal);
				if (num2 >= 0)
				{
					int num3 = num + string_1.Length;
					while (true)
					{
						if (num3 < num2)
						{
							if (!char.IsWhiteSpace(string_0[num3]))
							{
								break;
							}
							num3++;
							continue;
						}
						int num4 = 0;
						int num5 = num2;
						while (true)
						{
							if (num5 + 1 >= string_0.Length)
							{
								return null;
							}
							if (string_0[num5] != '<' || string_0[num5 + 1] != '<')
							{
								if (string_0[num5] == '>' && string_0[num5 + 1] == '>')
								{
									num4--;
									num5++;
									if (num4 == 0)
									{
										break;
									}
								}
							}
							else
							{
								num4++;
								num5++;
							}
							num5++;
						}
						return string_0.Substring(num2 + 2, num5 - num2 - 3);
					}
					return null;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static Dictionary<string, iMueNbPGLGPMeehiSTRb> MsGLqswDkfx(string string_0, Dictionary<int, string> dictionary_2, Dictionary<int, iMueNbPGLGPMeehiSTRb> dictionary_3)
	{
		Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary = new Dictionary<string, iMueNbPGLGPMeehiSTRb>(StringComparer.Ordinal);
		if (!string.IsNullOrEmpty(string_0))
		{
			string empty = string.Empty;
			Match match = Regex.Match(string_0, "/Font\\s+(\\d+)\\s+\\d+\\s+R");
			empty = ((match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && dictionary_2.TryGetValue(result, out var value)) ? value : (HfsLqnSuXLM(string_0, "/Font") ?? string.Empty));
			if (!string.IsNullOrEmpty(empty))
			{
				foreach (Match item in Regex.Matches(empty, "/([A-Za-z0-9_.+-]+)\\s+(\\d+)\\s+\\d+\\s+R"))
				{
					string value2 = item.Groups[1].Value;
					if (int.TryParse(item.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && dictionary_3.TryGetValue(result2, out var value3))
					{
						dictionary[value2] = value3;
					}
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	private static Dictionary<string, int> yCVLqHXMSpd(string string_0, Dictionary<int, string> dictionary_2)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		if (!string.IsNullOrEmpty(string_0))
		{
			string empty = string.Empty;
			Match match = Regex.Match(string_0, "/XObject\\s+(\\d+)\\s+\\d+\\s+R");
			empty = ((match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && dictionary_2.TryGetValue(result, out var value)) ? value : (HfsLqnSuXLM(string_0, "/XObject") ?? string.Empty));
			if (!string.IsNullOrEmpty(empty))
			{
				foreach (Match item in Regex.Matches(empty, "/([A-Za-z0-9_.+-]+)\\s+(\\d+)\\s+\\d+\\s+R"))
				{
					if (int.TryParse(item.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
					{
						dictionary[item.Groups[1].Value] = result2;
					}
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	private static List<int> uJbLqUNqTpr(string string_0, Dictionary<int, string> dictionary_2)
	{
		List<int> list = new List<int>();
		Match match = Regex.Match(string_0, "/Contents\\s*\\[([\\s\\S]*?)\\]");
		if (!match.Success)
		{
			Match match2 = Regex.Match(string_0, "/Contents\\s+(\\d+)\\s+\\d+\\s+R");
			if (match2.Success && int.TryParse(match2.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				if (!dictionary_2.TryGetValue(result, out var value) || !value.TrimStart().StartsWith("[", StringComparison.Ordinal))
				{
					list.Add(result);
				}
				else
				{
					foreach (Match item in Regex.Matches(value, "(\\d+)\\s+\\d+\\s+R"))
					{
						if (int.TryParse(item.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
						{
							list.Add(result2);
						}
					}
				}
			}
			return list;
		}
		foreach (Match item2 in Regex.Matches(match.Groups[1].Value, "(\\d+)\\s+\\d+\\s+R"))
		{
			if (int.TryParse(item2.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3))
			{
				list.Add(result3);
			}
		}
		return list;
	}

	private static void bfALqLsOudG(string string_0, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_2, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_3, object object_1, Dictionary<string, int> dictionary_4, Dictionary<int, string> dictionary_5, Dictionary<int, string> dictionary_6, Dictionary<int, iMueNbPGLGPMeehiSTRb> dictionary_7, HashSet<int> hashSet_1, List<string> list_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		string fontName = null;
		double double_ = 4.0;
		int num = 0;
		while (true)
		{
			if (num >= string_0.Length || list_0.Count >= 1500)
			{
				return;
			}
			int num2 = q15LqevZwfx(string_0, "BT", num);
			if (num2 < 0)
			{
				break;
			}
			if (num2 > num)
			{
				UG3LqCRb4pJ(string_0, num, num2, ref fontName, ref double_);
				gPPLqitStKT(string_0, num, num2, dictionary_4, dictionary_3, object_1, dictionary_5, dictionary_6, dictionary_7, hashSet_1, list_0);
			}
			int int_ = num2 + 2;
			int num3 = q15LqevZwfx(string_0, "ET", int_);
			if (num3 < 0)
			{
				num3 = string_0.Length;
			}
			AM5Lqx0kdWg(string_0, int_, num3, ref fontName, ref double_, dictionary_2, dictionary_3, object_1, list_0);
			num = num3 + 2;
		}
		gPPLqitStKT(string_0, num, string_0.Length, dictionary_4, dictionary_3, object_1, dictionary_5, dictionary_6, dictionary_7, hashSet_1, list_0);
	}

	private static void UG3LqCRb4pJ(string string_0, int int_0, int int_1, ref string? fontName, ref double double_0)
	{
		foreach (Match item in Regex.Matches(string_0.Substring(int_0, int_1 - int_0), "/([A-Za-z0-9_.+-]+)\\s+([-+]?\\d*\\.?\\d+)\\s+Tf\\b"))
		{
			fontName = item.Groups[1].Value;
			if (double.TryParse(item.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				double_0 = Math.Max(0.5, Math.Abs(result));
			}
		}
	}

	private static void gPPLqitStKT(string string_0, int int_0, int int_1, Dictionary<string, int> dictionary_2, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_3, object object_1, Dictionary<int, string> dictionary_4, Dictionary<int, string> dictionary_5, Dictionary<int, iMueNbPGLGPMeehiSTRb> dictionary_6, HashSet<int> hashSet_1, List<string> list_0)
	{
		if (dictionary_2.Count == 0 || int_1 <= int_0)
		{
			return;
		}
		string text = string_0.Substring(int_0, int_1 - int_0);
		if (text.IndexOf("Do", StringComparison.Ordinal) < 0)
		{
			return;
		}
		foreach (Match item in Regex.Matches(text, "/([A-Za-z0-9_.+-]+)\\s+Do\\b"))
		{
			string value = item.Groups[1].Value;
			if (dictionary_2.TryGetValue(value, out var value2) && hashSet_1.Add(value2) && dictionary_4.TryGetValue(value2, out var value3) && value3.IndexOf("/Form", StringComparison.OrdinalIgnoreCase) >= 0 && dictionary_5.TryGetValue(value2, out var value4) && !string.IsNullOrEmpty(value4))
			{
				string string_1 = I7oLqVWnjCO(value3, dictionary_4);
				Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_7 = MsGLqswDkfx(string_1, dictionary_4, dictionary_6);
				Dictionary<string, int> dictionary_8 = yCVLqHXMSpd(string_1, dictionary_4);
				bfALqLsOudG(value4, dictionary_7, dictionary_3, object_1, dictionary_8, dictionary_4, dictionary_5, dictionary_6, hashSet_1, list_0);
			}
		}
	}

	private static int q15LqevZwfx(string string_0, string string_1, int int_0)
	{
		int num = int_0;
		int length = string_1.Length;
		int num2;
		while (true)
		{
			if (num <= string_0.Length - length)
			{
				num2 = string_0.IndexOf(string_1, num, StringComparison.Ordinal);
				if (num2 < 0)
				{
					return -1;
				}
				if ((num2 == 0 || qIILqlx4FZb(string_0[num2 - 1])) & (num2 + length >= string_0.Length || qIILqlx4FZb(string_0[num2 + length])))
				{
					break;
				}
				num = num2 + 1;
				continue;
			}
			return -1;
		}
		return num2;
	}

	private static bool qIILqlx4FZb(char char_0)
	{
		if (char_0 <= ' ' || char_0 == '(' || char_0 == ')' || char_0 == '<' || char_0 == '>' || char_0 == '[' || char_0 == ']' || char_0 == '/')
		{
			return true;
		}
		return char_0 == '%';
	}

	private static iMueNbPGLGPMeehiSTRb? G0sLqM6s3hM(string? fontName, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_2, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_3, object object_1)
	{
		if (!string.IsNullOrEmpty(fontName))
		{
			if (dictionary_2.TryGetValue(fontName, out var value))
			{
				return value;
			}
			if (dictionary_3.TryGetValue(fontName, out var value2))
			{
				return value2;
			}
		}
		if (((iMueNbPGLGPMeehiSTRb)object_1).vTFPGiFjW4G.Count > 0)
		{
			return (iMueNbPGLGPMeehiSTRb?)object_1;
		}
		return null;
	}

	private static void GqOLq9yHK38(StringBuilder stringBuilder_0, List<string> list_0)
	{
		if (stringBuilder_0.Length == 0)
		{
			return;
		}
		string text = Regex.Replace(stringBuilder_0.ToString(), "\\s+", " ").Trim();
		stringBuilder_0.Clear();
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = USJLqTBb1yP(text);
			if (!string.IsNullOrEmpty(text2))
			{
				list_0.Add(text2);
			}
		}
	}

	private static void AM5Lqx0kdWg(string string_0, int int_0, int int_1, ref string? curFont, ref double double_0, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_2, Dictionary<string, iMueNbPGLGPMeehiSTRb> dictionary_3, object object_1, List<string> list_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<double> list = new List<double>(8);
		string text = null;
		byte[] array = null;
		double? num = null;
		bool flag = false;
		int i = int_0;
		while (i < int_1)
		{
			char c = string_0[i];
			if (c > ' ')
			{
				if (c != '%')
				{
					if (c != '/')
					{
						if (c != '(')
						{
							if (c != '<')
							{
								if (c != '>')
								{
									if (c != '[')
									{
										if ((c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.')
										{
											int num2 = i;
											double item = BnyLqN8Hu4y(string_0, ref i, int_1);
											if (i > num2)
											{
												if (list.Count >= 8)
												{
													list.RemoveAt(0);
												}
												list.Add(item);
												continue;
											}
										}
										int num3 = i;
										if (c == '\'' || c == '"')
										{
											i++;
										}
										else
										{
											for (; i < int_1 && !qIILqlx4FZb(string_0[i]); i++)
											{
											}
										}
										string text2 = string_0.Substring(num3, i - num3);
										if (text2 != null)
										{
											int length = text2.Length;
											if (length == 1)
											{
												char c2 = text2[0];
												if (c2 == '"' || c2 == '\'')
												{
													GqOLq9yHK38(stringBuilder, list_0);
													if (array != null)
													{
														iMueNbPGLGPMeehiSTRb cmap = G0sLqM6s3hM(curFont, dictionary_2, dictionary_3, object_1);
														stringBuilder.Append(RWqLqcsLoBN(array, cmap));
														array = null;
													}
												}
											}
											else if (length == 2)
											{
												char c2 = text2[1];
												if ((uint)c2 > 100u)
												{
													if (c2 == 'f')
													{
														if (text2 == "Tf")
														{
															if (!string.IsNullOrEmpty(text))
															{
																curFont = text;
															}
															if (list.Count >= 1)
															{
																double_0 = Math.Max(0.5, Math.Abs(list[list.Count - 1]));
															}
														}
													}
													else if (c2 == 'j')
													{
														if (text2 == "Tj" && array != null)
														{
															iMueNbPGLGPMeehiSTRb cmap2 = G0sLqM6s3hM(curFont, dictionary_2, dictionary_3, object_1);
															stringBuilder.Append(RWqLqcsLoBN(array, cmap2));
															array = null;
														}
													}
													else if (c2 == 'm' && text2 == "Tm" && list.Count >= 6)
													{
														double value = list[list.Count - 6];
														double value2 = list[list.Count - 5];
														double num4 = list[list.Count - 2];
														double num5 = list[list.Count - 1];
														bool flag2;
														double num6 = ((!(flag2 = Math.Abs(value2) > Math.Abs(value) * 1.5)) ? num5 : num4);
														if (!num.HasValue || flag2 != flag || !(Math.Abs(num6 - num.Value) <= double_0 * 0.45))
														{
															GqOLq9yHK38(stringBuilder, list_0);
														}
														else if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != ' ')
														{
															stringBuilder.Append(' ');
														}
														num = num6;
														flag = flag2;
													}
												}
												else if (c2 == '*')
												{
													if (text2 == "T*")
													{
														GqOLq9yHK38(stringBuilder, list_0);
													}
												}
												else
												{
													if (c2 == 'D')
													{
														if (!(text2 == "TD"))
														{
															goto IL_00d3;
														}
													}
													else if (c2 != 'd' || !(text2 == "Td"))
													{
														goto IL_00d3;
													}
													if (list.Count >= 2)
													{
														double num7 = list[list.Count - 1];
														if (Math.Abs(num7) > double_0 * 0.6)
														{
															GqOLq9yHK38(stringBuilder, list_0);
															if (num.HasValue)
															{
																num = num.Value + num7;
															}
														}
													}
												}
											}
										}
										goto IL_00d3;
									}
									i++;
									iMueNbPGLGPMeehiSTRb cmap3 = G0sLqM6s3hM(curFont, dictionary_2, dictionary_3, object_1);
									while (i < int_1)
									{
										char c3 = string_0[i];
										if (c3 > ' ')
										{
											if (c3 == ']')
											{
												i++;
												break;
											}
											switch (c3)
											{
											case '+':
											case '-':
											case '.':
											case '0':
											case '1':
											case '2':
											case '3':
											case '4':
											case '5':
											case '6':
											case '7':
											case '8':
											case '9':
												if (BnyLqN8Hu4y(string_0, ref i, int_1) < -180.0 && stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != ' ')
												{
													stringBuilder.Append(' ');
												}
												break;
											case '(':
											{
												byte[] byte_2 = XUvLqmKsxM4(string_0, ref i, int_1);
												stringBuilder.Append(RWqLqcsLoBN(byte_2, cmap3));
												break;
											}
											case '<':
											{
												byte[] byte_ = FmnLqjavvKN(string_0, ref i, int_1);
												stringBuilder.Append(RWqLqcsLoBN(byte_, cmap3));
												break;
											}
											default:
												i++;
												break;
											}
										}
										else
										{
											i++;
										}
									}
									for (; i < int_1 && string_0[i] <= ' '; i++)
									{
									}
									if (i + 1 < int_1 && string_0[i] == 'T' && string_0[i + 1] == 'J')
									{
										i += 2;
									}
									list.Clear();
									array = null;
									continue;
								}
								i++;
								continue;
							}
							if (i + 1 >= int_1 || string_0[i + 1] != '<')
							{
								array = FmnLqjavvKN(string_0, ref i, int_1);
							}
							else
							{
								i += 2;
							}
							continue;
						}
						array = XUvLqmKsxM4(string_0, ref i, int_1);
						continue;
					}
					i++;
					int num8 = i;
					for (; i < int_1 && !qIILqlx4FZb(string_0[i]); i++)
					{
					}
					text = string_0.Substring(num8, i - num8);
					continue;
				}
				for (; i < int_1 && string_0[i] != '\r' && string_0[i] != '\n'; i++)
				{
				}
				continue;
			}
			i++;
			continue;
			IL_00d3:
			list.Clear();
		}
		GqOLq9yHK38(stringBuilder, list_0);
	}

	private static byte[] XUvLqmKsxM4(string string_0, ref int int_0, int int_1)
	{
		List<byte> list = new List<byte>(32);
		int num = 0;
		if (int_0 < int_1 && string_0[int_0] == '(')
		{
			num = 1;
			int_0++;
		}
		while (int_0 < int_1 && num > 0)
		{
			char c = string_0[int_0++];
			if (c != '\\' || int_0 >= int_1)
			{
				switch (c)
				{
				default:
					list.Add((byte)(c & 0xFF));
					break;
				case ')':
					num--;
					if (num > 0)
					{
						list.Add(41);
					}
					break;
				case '(':
					num++;
					list.Add(40);
					break;
				}
				continue;
			}
			char c2 = string_0[int_0++];
			switch (c2)
			{
			case '\n':
				continue;
			case '\r':
				if (int_0 < int_1 && string_0[int_0] == '\n')
				{
					int_0++;
				}
				continue;
			case 'n':
				list.Add(10);
				continue;
			case 't':
				list.Add(9);
				continue;
			case 'b':
				list.Add(8);
				continue;
			case 'f':
				list.Add(12);
				continue;
			case 'r':
				list.Add(13);
				continue;
			case ')':
				list.Add(41);
				continue;
			case '\\':
				list.Add(92);
				continue;
			case '(':
				list.Add(40);
				continue;
			}
			if (c2 < '0' || c2 > '7')
			{
				list.Add((byte)(c2 & 0xFF));
				continue;
			}
			int num2 = c2 - 48;
			if (int_0 < int_1 && string_0[int_0] >= '0' && string_0[int_0] <= '7')
			{
				num2 = num2 * 8 + (string_0[int_0++] - 48);
			}
			if (int_0 < int_1 && string_0[int_0] >= '0' && string_0[int_0] <= '7')
			{
				num2 = num2 * 8 + (string_0[int_0++] - 48);
			}
			list.Add((byte)(num2 & 0xFF));
		}
		return list.ToArray();
	}

	private static byte[] FmnLqjavvKN(string string_0, ref int int_0, int int_1)
	{
		if (int_0 < int_1 && string_0[int_0] == '<')
		{
			int_0++;
		}
		StringBuilder stringBuilder = new StringBuilder(16);
		while (int_0 < int_1)
		{
			char c = string_0[int_0++];
			if (c == '>')
			{
				break;
			}
			if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f'))
			{
				stringBuilder.Append(c);
			}
		}
		if (stringBuilder.Length != 0)
		{
			if (stringBuilder.Length % 2 != 0)
			{
				stringBuilder.Append('0');
			}
			string text = stringBuilder.ToString();
			byte[] array = new byte[text.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
			}
			return array;
		}
		return new byte[0];
	}

	private static double BnyLqN8Hu4y(string string_0, ref int int_0, int int_1)
	{
		int num = int_0;
		if (int_0 < int_1 && (string_0[int_0] == '-' || string_0[int_0] == '+'))
		{
			int_0++;
		}
		bool flag = false;
		while (int_0 < int_1)
		{
			char c = string_0[int_0];
			if (c < '0' || c > '9')
			{
				if (c != '.' || flag)
				{
					break;
				}
				flag = true;
				int_0++;
			}
			else
			{
				int_0++;
			}
		}
		if (!double.TryParse(string_0.Substring(num, int_0 - num), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		return result;
	}

	private static string RWqLqcsLoBN(byte[] byte_0, iMueNbPGLGPMeehiSTRb? cmap)
	{
		if (byte_0 == null || byte_0.Length == 0)
		{
			return string.Empty;
		}
		if (cmap != null && cmap.vTFPGiFjW4G.Count != 0)
		{
			StringBuilder stringBuilder = new StringBuilder(byte_0.Length);
			if (cmap.niwPGC5V7r4 != 2 || byte_0.Length % 2 != 0)
			{
				foreach (int num in byte_0)
				{
					if (!cmap.vTFPGiFjW4G.TryGetValue(num, out var value))
					{
						if (num >= 32 && num <= 126)
						{
							stringBuilder.Append((char)num);
						}
					}
					else
					{
						stringBuilder.Append(value);
					}
				}
			}
			else
			{
				for (int j = 0; j < byte_0.Length; j += 2)
				{
					int num2 = (byte_0[j] << 8) | byte_0[j + 1];
					if (cmap.vTFPGiFjW4G.TryGetValue(num2, out var value2))
					{
						stringBuilder.Append(value2);
					}
					else if (num2 >= 32 && num2 <= 126)
					{
						stringBuilder.Append((char)num2);
					}
				}
			}
			return stringBuilder.ToString();
		}
		if (byte_0.Length < 2 || byte_0[0] != 254 || byte_0[1] != byte.MaxValue)
		{
			return Encoding.GetEncoding(28591).GetString(byte_0);
		}
		return Encoding.BigEndianUnicode.GetString(byte_0, 2, byte_0.Length - 2);
	}

	private static string USJLqTBb1yP(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		bool flag = false;
		for (int i = 0; i + 1 < string_0.Length; i++)
		{
			string text = string_0.Substring(i, 2);
			if (gqZLqP6Af1g.ContainsKey(text) && !LWmLqRVTlEk.Contains(text) && (text[1] != 'Ø' || i + 2 >= string_0.Length || !char.IsDigit(string_0[i + 2])))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			foreach (char c in string_0)
			{
				if (c == 'Ñ' || c == 'ñ' || c == 'Ö' || c == 'ö' || c == 'Î' || c == 'î')
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return string_0;
		}
		bool flag2 = false;
		foreach (int num in string_0)
		{
			if (num >= 256 && num <= 7935)
			{
				flag2 = true;
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder(string_0.Length);
		int num2 = 0;
		while (num2 < string_0.Length)
		{
			if (num2 + 1 < string_0.Length)
			{
				string text2 = string_0.Substring(num2, 2);
				if ((text2[1] != 'Ø' || num2 + 2 >= string_0.Length || !char.IsDigit(string_0[num2 + 2])) && gqZLqP6Af1g.TryGetValue(text2, out var value) && !(LWmLqRVTlEk.Contains(text2) & flag2))
				{
					stringBuilder.Append(value);
					num2 += 2;
					continue;
				}
			}
			char c2 = string_0[num2];
			if (waQLqJLaJ0b.TryGetValue(c2, out var value2))
			{
				stringBuilder.Append(value2);
			}
			else if (c2 != 'Ô' || flag2)
			{
				if (c2 != 'ô' || flag2)
				{
					if (c2 != 'Ó' || flag2)
					{
						if (c2 != 'ó' || flag2)
						{
							stringBuilder.Append(c2);
						}
						else
						{
							stringBuilder.Append('ĩ');
						}
					}
					else
					{
						stringBuilder.Append('Ĩ');
					}
				}
				else
				{
					stringBuilder.Append('ơ');
				}
			}
			else
			{
				stringBuilder.Append('Ơ');
			}
			num2++;
		}
		return stringBuilder.ToString();
	}

	private static string M0dLq3sdph2(string string_0, string string_1)
	{
		byte[] array;
		using (FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			int num = (int)Math.Min(fileStream.Length, 4194304L);
			array = new byte[num];
			int num2 = fileStream.Read(array, 0, num);
			if (num2 < num)
			{
				Array.Resize(ref array, num2);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(33, 2, stringBuilder2);
		handler.AppendLiteral("### Noi dung trich xuat tu tep ");
		handler.AppendFormatted(string_1);
		handler.AppendLiteral(": ");
		handler.AppendFormatted(Path.GetFileName(string_0));
		stringBuilder2.AppendLine(ref handler);
		foreach (Match item in Regex.Matches(Encoding.Unicode.GetString(array), "[\\p{L}\\p{N}\\p{P}\\p{Zs}]{5,}"))
		{
			string text = item.Value.Trim();
			if (E4lLqZVcrgL(text))
			{
				stringBuilder.AppendLine(text);
				if (stringBuilder.Length >= 32000)
				{
					break;
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static bool E4lLqZVcrgL(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0) && string_0.Length >= 5)
		{
			if (string_0.IndexOf("Root Entry", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("SummaryInformation", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("Workbook", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return false;
			}
			int num = 0;
			foreach (char c in string_0)
			{
				if (char.IsLetterOrDigit(c) || c == ' ')
				{
					num++;
				}
			}
			return (double)num / (double)string_0.Length > 0.75;
		}
		return false;
	}

	static AiFileAttachmentHelper()
	{
		gqZLqP6Af1g = kyELOaL3yhJ();
		LWmLqRVTlEk = new HashSet<string>(StringComparer.Ordinal) { "OÀ", "oà", "OÁ", "oá", "OÃ", "oã" };
		waQLqJLaJ0b = new Dictionary<char, string>
		{
			{ 'Ñ', "Đ" },
			{ 'ñ', "đ" },
			{ 'Ö', "Ư" },
			{ 'ö', "ư" },
			{ 'Î', "Ỉ" },
			{ 'î', "ỉ" },
			{ 'Ò', "Ị" },
			{ 'ò', "ị" }
		};
	}

	internal static bool HHKTyZw1tgFDAsAiDStv()
	{
		return hn6cX7w1pcIVSo7J9EPN == null;
	}
}
