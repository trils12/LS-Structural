using System;
using System.IO;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcFileValidator
{
	internal static object C2sDWMw8q1uB32gu3Wvq;

	public static void tZwL0jl6mjf(string string_0, IfcExportRequest ifcExportRequest_0)
	{
		if (File.Exists(string_0))
		{
			FileInfo fileInfo = new FileInfo(string_0);
			if (!ifcExportRequest_0.ReplaceExisting || fileInfo.Length != ifcExportRequest_0.ExistingLength || fileInfo.LastWriteTimeUtc.Ticks != ifcExportRequest_0.ExistingWriteTicks)
			{
				throw new IOException("File đích đã tồn tại hoặc thay đổi. Hãy xác nhận lại trước khi ghi đè.");
			}
			using (File.Open(string_0, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
			{
				return;
			}
		}
		if (ifcExportRequest_0.ReplaceExisting)
		{
			throw new IOException("File đích đã thay đổi sau khi xác nhận. Hãy chọn lại đường dẫn.");
		}
	}

	public static void sYpL0NCtM86(string string_0, IfcExportResult ifcExportResult_0)
	{
		FileInfo fileInfo = new FileInfo(string_0);
		if (!fileInfo.Exists || fileInfo.Length == 0L)
		{
			throw new IOException("Exporter không tạo được file IFC có dữ liệu.");
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		ifcExportResult_0.ProjectCount = 0;
		ifcExportResult_0.BuildingCount = 0;
		ifcExportResult_0.SiteCount = 0;
		ifcExportResult_0.BuildingStoreyCount = 0;
		ifcExportResult_0.ProductCount = 0;
		ifcExportResult_0.HasMapConversion = false;
		ifcExportResult_0.HasProjectedCrs = false;
		Regex regex = new Regex("^\\s*#\\d+\\s*=\\s*IFCPROJECT\\s*\\(", RegexOptions.IgnoreCase);
		Regex regex2 = new Regex("^\\s*#\\d+\\s*=\\s*IFCSITE\\s*\\(", RegexOptions.IgnoreCase);
		Regex regex3 = new Regex("^\\s*#\\d+\\s*=\\s*IFCBUILDING\\s*\\(", RegexOptions.IgnoreCase);
		Regex regex4 = new Regex("^\\s*#\\d+\\s*=\\s*IFCBUILDINGSTOREY\\s*\\(", RegexOptions.IgnoreCase);
		Regex regex5 = new Regex("^\\s*#\\d+\\s*=\\s*IFCMAPCONVERSION\\s*\\(", RegexOptions.IgnoreCase);
		Regex regex6 = new Regex("^\\s*#\\d+\\s*=\\s*IFCPROJECTEDCRS\\s*\\(", RegexOptions.IgnoreCase);
		Regex regex7 = new Regex("^\\s*#\\d+\\s*=\\s*IFC(WALL|COLUMN|BEAM|SLAB|FOOTING|REINFORCINGBAR|BUILDINGELEMENTPROXY|MEMBER|PLATE|ROOF|STAIR|DOOR|WINDOW|FLOWSEGMENT|FLOWFITTING|FLOWTERMINAL|FURNISHINGELEMENT)\\w*\\s*\\(", RegexOptions.IgnoreCase);
		foreach (string item in File.ReadLines(string_0))
		{
			if (item.Trim() == "ISO-10303-21;")
			{
				flag = true;
			}
			if (item.Trim() == "END-ISO-10303-21;")
			{
				flag2 = true;
			}
			if (item.TrimStart().StartsWith("FILE_SCHEMA", StringComparison.OrdinalIgnoreCase))
			{
				string text = ((ifcExportResult_0.Settings.Schema == "IFC2x3CV2") ? "IFC2X3" : "IFC4");
				flag3 = item.IndexOf("'" + text + "'", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			if (regex.IsMatch(item))
			{
				ifcExportResult_0.ProjectCount++;
			}
			if (regex2.IsMatch(item))
			{
				ifcExportResult_0.SiteCount++;
			}
			if (regex3.IsMatch(item))
			{
				ifcExportResult_0.BuildingCount++;
			}
			if (regex4.IsMatch(item))
			{
				ifcExportResult_0.BuildingStoreyCount++;
			}
			if (regex5.IsMatch(item))
			{
				ifcExportResult_0.HasMapConversion = true;
			}
			if (regex6.IsMatch(item))
			{
				ifcExportResult_0.HasProjectedCrs = true;
			}
			if (regex7.IsMatch(item))
			{
				ifcExportResult_0.ProductCount++;
			}
		}
		if (!flag || !flag2 || !flag3 || ifcExportResult_0.ProjectCount != 1)
		{
			throw new IOException("File IFC thiếu header/footer, sai schema hoặc không có đúng một IfcProject. Giữ file tạm để kiểm tra.");
		}
		if ((!string.IsNullOrWhiteSpace(ifcExportResult_0.Settings.CrsName) || !string.IsNullOrWhiteSpace(ifcExportResult_0.Settings.EpsgCode)) && ifcExportResult_0.Settings.Schema != "IFC2x3CV2" && (!ifcExportResult_0.HasMapConversion || !ifcExportResult_0.HasProjectedCrs))
		{
			ifcExportResult_0.Warnings.Add("File IFC không chứa đủ IfcMapConversion hoặc IfcProjectedCRS dù có cấu hình CRS. Hãy kiểm tra lại phiên bản IFC exporter.");
		}
		ifcExportResult_0.FileBytes = fileInfo.Length;
	}

	internal static bool NoDAntw8gPgTs9cw7MGR()
	{
		return C2sDWMw8q1uB32gu3Wvq == null;
	}
}
