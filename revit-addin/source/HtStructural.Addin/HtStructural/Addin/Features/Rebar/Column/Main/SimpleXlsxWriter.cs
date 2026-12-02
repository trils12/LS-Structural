using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public static class SimpleXlsxWriter
{
	public sealed class Sheet
	{
		[CompilerGenerated]
		private string QEXGBHPjnG0 = "Sheet";

		[CompilerGenerated]
		private readonly List<string> EXAGBUpW2w0 = new List<string>();

		[CompilerGenerated]
		private readonly List<object?[]> rdnGBLpwc2C = new List<object[]>();

		private static object Pxuj1wIEU2yiKv2RwDV7;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return QEXGBHPjnG0;
			}
			[CompilerGenerated]
			set
			{
				QEXGBHPjnG0 = value;
			}
		}

		public List<string> Headers
		{
			[CompilerGenerated]
			get
			{
				return EXAGBUpW2w0;
			}
		}

		public List<object?[]> Rows
		{
			[CompilerGenerated]
			get
			{
				return rdnGBLpwc2C;
			}
		}

		internal static bool MFiDQVIELfghy7XI9lAt()
		{
			return Pxuj1wIEU2yiKv2RwDV7 == null;
		}
	}

	internal static object LAcOTO6Y4r95hkAL9cqS;

	public static Sheet JtZN7A1dGAj(string string_0, IEnumerable ienumerable_0, IDictionary<string, string>? headerMap = null)
	{
		Sheet sheet = new Sheet
		{
			Name = string_0
		};
		List<object> list = ienumerable_0.Cast<object>().ToList();
		if (list.Count != 0)
		{
			List<PropertyInfo> list2 = (from p in list[0].GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
				where p.CanRead && p.GetIndexParameters().Length == 0 && VSHN7F7rxX2(p.PropertyType) && !p.Name.EndsWith("Display", StringComparison.Ordinal)
				select p).ToList();
			foreach (PropertyInfo item in list2)
			{
				sheet.Headers.Add((headerMap != null && headerMap.TryGetValue(item.Name, out var value)) ? value : item.Name);
			}
			{
				foreach (object item2 in list)
				{
					object[] array = new object[list2.Count];
					for (int num = 0; num < list2.Count; num++)
					{
						try
						{
							array[num] = list2[num].GetValue(item2);
						}
						catch
						{
							array[num] = null;
						}
					}
					sheet.Rows.Add(array);
				}
				return sheet;
			}
		}
		return sheet;
	}

	private static bool VSHN7F7rxX2(Type type_0)
	{
		type_0 = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type_0.IsPrimitive || type_0.IsEnum || type_0 == typeof(string) || type_0 == typeof(decimal))
		{
			return true;
		}
		return type_0 == typeof(DateTime);
	}

	public static void Jg6N7YCPCjG(string string_0, IEnumerable<Sheet> ienumerable_0)
	{
		List<Sheet> list = ienumerable_0.Where((Sheet sheet) => sheet.Headers.Count > 0).ToList();
		if (list.Count != 0)
		{
			if (File.Exists(string_0))
			{
				File.Delete(string_0);
			}
			using Package package = Package.Open(string_0, FileMode.Create, FileAccess.ReadWrite);
			Uri uri = new Uri("/xl/workbook.xml", UriKind.Relative);
			PackagePart packagePart = package.CreatePart(uri, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml", CompressionOption.Normal);
			package.CreateRelationship(uri, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "rId1");
			HashSet<string> hashSet_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			stringBuilder.Append("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets>");
			for (int num = 0; num < list.Count; num++)
			{
				int value = num + 1;
				Uri partUri = new Uri($"/xl/worksheets/sheet{value}.xml", UriKind.Relative);
				PackagePart packagePart_ = package.CreatePart(partUri, "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml", CompressionOption.Normal);
				PackageRelationship packageRelationship = packagePart.CreateRelationship(new Uri($"worksheets/sheet{value}.xml", UriKind.Relative), TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet", "rId" + value);
				RU3N7t9T2lR(packagePart_, mu1N7doFbkg(list[num]));
				string s = BjdN7zxQCQm(list[num].Name, hashSet_);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(35, 3, stringBuilder2);
				handler.AppendLiteral("<sheet name=\"");
				handler.AppendFormatted(Esc(s));
				handler.AppendLiteral("\" sheetId=\"");
				handler.AppendFormatted(value);
				handler.AppendLiteral("\" r:id=\"");
				handler.AppendFormatted(packageRelationship.Id);
				handler.AppendLiteral("\"/>");
				stringBuilder2.Append(ref handler);
			}
			stringBuilder.Append("</sheets></workbook>");
			RU3N7t9T2lR(packagePart, stringBuilder.ToString());
			return;
		}
		throw new InvalidOperationException("Không có bảng dữ liệu nào để xuất.");
	}

	private static string mu1N7doFbkg(Sheet sheet_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
		stringBuilder.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
		stringBuilder.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
		stringBuilder.Append("<sheetData>");
		xkcN7p8vYSG(stringBuilder, 1, sheet_0.Headers.Cast<object>().ToArray());
		for (int i = 0; i < sheet_0.Rows.Count; i++)
		{
			xkcN7p8vYSG(stringBuilder, i + 2, sheet_0.Rows[i]);
		}
		stringBuilder.Append("</sheetData>");
		if (sheet_0.Rows.Count > 0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 2, stringBuilder2);
			handler.AppendLiteral("<autoFilter ref=\"A1:");
			handler.AppendFormatted(Col(sheet_0.Headers.Count - 1));
			handler.AppendFormatted(sheet_0.Rows.Count + 1);
			handler.AppendLiteral("\"/>");
			stringBuilder2.Append(ref handler);
		}
		stringBuilder.Append("</worksheet>");
		return stringBuilder.ToString();
	}

	private static void xkcN7p8vYSG(StringBuilder stringBuilder_0, int int_0, object?[] cells)
	{
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder);
		handler.AppendLiteral("<row r=\"");
		handler.AppendFormatted(int_0);
		handler.AppendLiteral("\">");
		stringBuilder2.Append(ref handler);
		for (int i = 0; i < cells.Length; i++)
		{
			object obj = cells[i];
			if (obj == null)
			{
				continue;
			}
			string value = Col(i) + int_0;
			object obj2 = obj;
			if (!(obj2 is double num))
			{
				if (obj2 is float num2)
				{
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder3 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder);
					handler.AppendLiteral("<c r=\"");
					handler.AppendFormatted(value);
					handler.AppendLiteral("\"><v>");
					handler.AppendFormatted(num2.ToString("R", CultureInfo.InvariantCulture));
					handler.AppendLiteral("</v></c>");
					stringBuilder3.Append(ref handler);
				}
				else if (obj2 is decimal num3)
				{
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder4 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder);
					handler.AppendLiteral("<c r=\"");
					handler.AppendFormatted(value);
					handler.AppendLiteral("\"><v>");
					handler.AppendFormatted(num3.ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</v></c>");
					stringBuilder4.Append(ref handler);
				}
				else if (obj2 is int || obj2 is long || obj2 is short || obj2 is byte || obj2 is uint || obj2 is ulong || obj2 is ushort || obj2 is sbyte)
				{
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder5 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder);
					handler.AppendLiteral("<c r=\"");
					handler.AppendFormatted(value);
					handler.AppendLiteral("\"><v>");
					handler.AppendFormatted(Convert.ToString(obj, CultureInfo.InvariantCulture));
					handler.AppendLiteral("</v></c>");
					stringBuilder5.Append(ref handler);
				}
				else if (!(obj2 is bool value2))
				{
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder6 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(63, 2, stringBuilder);
					handler.AppendLiteral("<c r=\"");
					handler.AppendFormatted(value);
					handler.AppendLiteral("\" t=\"inlineStr\"><is><t xml:space=\"preserve\">");
					handler.AppendFormatted(Esc(Convert.ToString(obj, CultureInfo.InvariantCulture) ?? string.Empty));
					handler.AppendLiteral("</t></is></c>");
					stringBuilder6.Append(ref handler);
				}
				else
				{
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder7 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder);
					handler.AppendLiteral("<c r=\"");
					handler.AppendFormatted(value);
					handler.AppendLiteral("\" t=\"b\"><v>");
					handler.AppendFormatted(value2 ? 1 : 0);
					handler.AppendLiteral("</v></c>");
					stringBuilder7.Append(ref handler);
				}
			}
			else if (!double.IsNaN(num) && !double.IsInfinity(num))
			{
				double num4 = num;
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder8 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder);
				handler.AppendLiteral("<c r=\"");
				handler.AppendFormatted(value);
				handler.AppendLiteral("\"><v>");
				handler.AppendFormatted(num4.ToString("R", CultureInfo.InvariantCulture));
				handler.AppendLiteral("</v></c>");
				stringBuilder8.Append(ref handler);
			}
		}
		stringBuilder_0.Append("</row>");
	}

	private static void RU3N7t9T2lR(PackagePart packagePart_0, string string_0)
	{
		using Stream stream = packagePart_0.GetStream(FileMode.Create, FileAccess.Write);
		using StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		streamWriter.Write(string_0);
	}

	private static string Col(int index)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int num = index + 1; num > 0; num = (num - 1) / 26)
		{
			int num2 = (num - 1) % 26;
			stringBuilder.Insert(0, (char)(65 + num2));
		}
		return stringBuilder.ToString();
	}

	private static string BjdN7zxQCQm(object object_1, HashSet<string> hashSet_0)
	{
		string text = new string(((IEnumerable<char>)(object_1 ?? "Sheet")).Where((char ch) => "[]:*?/\\".IndexOf(ch) < 0).ToArray()).Trim();
		if (text.Length == 0)
		{
			text = "Sheet";
		}
		if (text.Length > 31)
		{
			text = text.Substring(0, 31);
		}
		string text2 = text;
		int num = 2;
		while (!hashSet_0.Add(text2))
		{
			string text3 = " (" + num++ + ")";
			text2 = ((text.Length + text3.Length <= 31) ? text : text.Substring(0, 31 - text3.Length)) + text3;
		}
		return text2;
	}

	private static string Esc(object s)
	{
		return SecurityElement.Escape(new string(((IEnumerable<char>)s).Where((char ch) => ch == '\t' || ch == '\n' || ch == '\r' || ch >= ' ').ToArray())) ?? string.Empty;
	}

	internal static bool qs4Seh6YosIZ4il6CkTA()
	{
		return LAcOTO6Y4r95hkAL9cqS == null;
	}
}
