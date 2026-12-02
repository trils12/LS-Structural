using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcQualityControlRunner
{
	internal static object n9eaurw8Krie6M6kljKC;

	public static void hFPL03jaPUI(IfcExportResult ifcExportResult_0)
	{
		try
		{
			string qcPythonPath = ifcExportResult_0.Settings.QcPythonPath;
			if (string.IsNullOrWhiteSpace(qcPythonPath) || !Path.IsPathRooted(qcPythonPath) || !File.Exists(qcPythonPath))
			{
				throw new FileNotFoundException("Chọn python.exe của môi trường đã cài ifcopenshell==0.8.5.");
			}
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs", "IFC");
			Directory.CreateDirectory(text);
			string text2 = Guid.NewGuid().ToString("N");
			string text3 = Path.Combine(text, "ifc_qc_" + text2 + ".py");
			string text4 = Path.Combine(text, "QC_" + text2 + ".json");
			using (Stream stream = typeof(IfcQualityControlRunner).Assembly.GetManifestResourceStream("HtStructural.IfcQc.py"))
			{
				using FileStream destination = File.Create(text3);
				if (stream == null)
				{
					throw new InvalidOperationException("Thiếu script QC trong add-in.");
				}
				stream.CopyTo(destination);
			}
			try
			{
				Process process = new Process();
				process.StartInfo = new ProcessStartInfo
				{
					FileName = qcPythonPath,
					Arguments = jWGL0ZsBUNR(text3) + " " + jWGL0ZsBUNR(ifcExportResult_0.OutputPath) + " " + jWGL0ZsBUNR(text4),
					UseShellExecute = false,
					CreateNoWindow = true,
					WorkingDirectory = text
				};
				using Process process2 = process;
				process2.Start();
				if (!process2.WaitForExit(300000))
				{
					process2.Kill();
					process2.WaitForExit(5000);
					throw new TimeoutException("QC quá 5 phút; chưa xác nhận được hình học.");
				}
				if (!File.Exists(text4))
				{
					throw new InvalidOperationException("Python không tạo báo cáo QC; kiểm tra môi trường IfcOpenShell.");
				}
				JObject jObject = JObject.Parse(File.ReadAllText(text4, Encoding.UTF8));
				ifcExportResult_0.QualityControlJson = jObject.ToString(Formatting.Indented);
				ifcExportResult_0.QualityControlStatus = (string?)jObject["status"];
				ifcExportResult_0.QualityControlPath = text4;
				if (process2.ExitCode != 0 || ifcExportResult_0.QualityControlStatus != "checked")
				{
					ifcExportResult_0.Warnings.Add("QC chưa đạt hoặc có cảnh báo: " + text4);
				}
			}
			finally
			{
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
			}
		}
		catch (Exception ex)
		{
			ifcExportResult_0.QualityControlStatus = "failed";
			ifcExportResult_0.QualityControlJson = new JObject
			{
				["status"] = "failed",
				["error"] = ex.Message
			}.ToString(Formatting.Indented);
			ifcExportResult_0.Warnings.Add("Chưa hoàn thành QC: " + ex.Message);
		}
		if (!string.IsNullOrEmpty(ifcExportResult_0.ReportPath))
		{
			try
			{
				File.WriteAllText(ifcExportResult_0.ReportPath, JsonConvert.SerializeObject(ifcExportResult_0, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch (Exception ex2)
			{
				ifcExportResult_0.Warnings.Add("Không cập nhật được báo cáo export: " + ex2.Message);
			}
		}
	}

	private static string jWGL0ZsBUNR(string string_0)
	{
		if (string_0.IndexOf('"') >= 0 || string_0.IndexOf('\r') >= 0 || string_0.IndexOf('\n') >= 0)
		{
			throw new ArgumentException("Đường dẫn không hợp lệ.");
		}
		return "\"" + string_0 + "\"";
	}

	internal static bool ccpFQgw8ED82vOv84mMe()
	{
		return n9eaurw8Krie6M6kljKC == null;
	}
}
