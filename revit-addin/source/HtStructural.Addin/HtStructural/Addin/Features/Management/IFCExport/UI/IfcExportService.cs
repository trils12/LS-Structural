using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcExportService
{
	internal static object Gs7m1ww88psVmQk43k9L;

	public static IfcExportResult Export(Document document, IfcExportRequest request)
	{
		IfcExportResult ifcExportResult2 = new IfcExportResult
		{
			Settings = request
		};
		Stopwatch stopwatch = Stopwatch.StartNew();
		string text = null;
		try
		{
			if (document.IsFamilyDocument)
			{
				throw new InvalidOperationException("Chỉ hỗ trợ xuất IFC từ tài liệu Project (.rvt), không hỗ trợ Family (.rfa).");
			}
			if (document.IsReadOnly || document.IsModifiable)
			{
				throw new InvalidOperationException("Revit đang có thao tác chỉnh sửa chưa hoàn tất. Vui lòng đóng các lệnh đang chạy trước khi xuất IFC.");
			}
			if (request == null || string.IsNullOrWhiteSpace(request.OutputPath) || !Path.IsPathRooted(request.OutputPath))
			{
				throw new ArgumentException("Hãy chọn đường dẫn IFC đầy đủ.");
			}
			string fullPath = Path.GetFullPath(request.OutputPath);
			if (!string.Equals(Path.GetExtension(fullPath), ".ifc", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException("Định dạng đầu ra phải là .ifc.");
			}
			string directoryName = Path.GetDirectoryName(fullPath);
			if (!Directory.Exists(directoryName))
			{
				throw new DirectoryNotFoundException("Thư mục xuất không tồn tại: " + directoryName);
			}
			IfcFileValidator.tZwL0jl6mjf(fullPath, request);
			if (request.VisibleElementsOfCurrentView && (!(document.GetElement(ElementIdCompat.pgWnAK5KghJ(request.ActiveViewId)) is View { IsTemplate: false } view) || document.ActiveView.Id != view.Id))
			{
				throw new InvalidOperationException("View hiện hành đã thay đổi; quét lại trước khi xuất theo view.");
			}
			ifcExportResult2.Inspection = IfcModelInspector.m7cLXFqlBpU(document, request.PositionToleranceMm, request.AngleToleranceDeg);
			IfcExporterAdapter ifcExporterAdapter2 = new IfcExporterAdapter(document);
			ifcExportResult2.Exporter = ifcExporterAdapter2.Description;
			HashSet<long> hashSet = new HashSet<long>(request.SelectedInstanceIds);
			IfcInspectionSnapshot inspection = ifcExportResult2.Inspection;
			foreach (IfcLinkItem link in inspection.Links)
			{
				link.IsSelected = hashSet.Contains(link.InstanceId);
			}
			List<string> list = (from x in inspection.Issues
				where x.Severity == "Lỗi" && x.Code != null && x.Code.StartsWith("CO")
				select x.Message).ToList();
			List<RevitLinkInstance> list2 = new List<RevitLinkInstance>();
			foreach (long GZnPbGldNmJ in hashSet.OrderBy((long x) => x))
			{
				IfcLinkItem ifcLinkItem2 = inspection.Links.FirstOrDefault((IfcLinkItem x) => x.InstanceId == GZnPbGldNmJ);
				if (ifcLinkItem2 == null)
				{
					list.Add("Link đã chọn không còn trong model: " + GZnPbGldNmJ);
				}
				else if (document.GetElement(ElementIdCompat.pgWnAK5KghJ(GZnPbGldNmJ)) is RevitLinkInstance revitLinkInstance && revitLinkInstance.GetLinkDocument() != null)
				{
					if (ifcLinkItem2.IsNested || ifcLinkItem2.NestedInstanceCount > 0)
					{
						ifcExportResult2.Warnings.Add(ifcLinkItem2.Name + ": có link lồng (chứa " + ifcLinkItem2.NestedInstanceCount + " link con). Đang xuất hình học chính của link; hãy kiểm tra lại cấu kiện con trong IFC.");
					}
					using (Transform transform = revitLinkInstance.GetTransform())
					{
						if (transform.HasReflection || transform.Determinant < -1E-06)
						{
							ifcExportResult2.Warnings.Add(ifcLinkItem2.Name + ": link mirror se duoc xuat va hop nhat toa do tu dong trong file IFC tong.");
						}
						if (!transform.IsConformal || !(Math.Abs(Math.Abs(transform.Determinant) - 1.0) <= 1E-06))
						{
							list.Add(ifcLinkItem2.Name + ": transform scale hoặc không trực chuẩn không được hỗ trợ.");
						}
					}
					list2.Add(revitLinkInstance);
				}
				else
				{
					list.Add(ifcLinkItem2.Name + ": link đã chọn chưa tải; cần tải hoặc bỏ chọn trước khi xuất.");
				}
			}
			ifcExportResult2.Warnings.AddRange(from x in inspection.Issues
				where x.Severity != "Lỗi"
				select x.Message);
			ifcExportResult2.Warnings.AddRange(from x in inspection.Links.Where((IfcLinkItem x) => x.IsSelected).SelectMany((IfcLinkItem x) => x.Issues)
				where x.Severity == "Cảnh báo"
				select x.Model + ": " + x.Message);
			if (list.Count > 0)
			{
				throw new InvalidOperationException(string.Join(Environment.NewLine, list));
			}
			if (request.Schema == "IFC2x3CV2" && (!string.IsNullOrWhiteSpace(request.CrsName) || !string.IsNullOrWhiteSpace(request.EpsgCode)))
			{
				ifcExportResult2.Warnings.Add("IFC2x3 không có IfcMapConversion/IfcProjectedCRS như IFC4; cần kiểm tra georeference bằng viewer.");
			}
			ifcExportResult2.Warnings.Add("Kiểm tra file cơ bản không xác nhận vị trí hình học hoặc số cấu kiện từng link; cần đối chiếu IFC trong viewer.");
			text = Path.Combine(directoryName, "HT_IFC_Staging_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(text);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullPath);
			string text2 = Path.Combine(text, fileNameWithoutExtension + ".ifc");
			if (list2.Count == 0)
			{
				using Transaction transaction = new Transaction(document, "HT IFC Export Host");
				if (transaction.Start() != TransactionStatus.Started)
				{
					throw new InvalidOperationException("Không mở được transaction export.");
				}
				IfcFailureCollector ifcFailureCollector2 = new IfcFailureCollector();
				transaction.SetFailureHandlingOptions(transaction.GetFailureHandlingOptions().SetClearAfterRollback(bFlag: true).SetFailuresPreprocessor(ifcFailureCollector2));
				try
				{
					using IFCExportOptions options = ifcExporterAdapter2.i4QL0n2P5wj(request);
					if (!document.Export(text, fileNameWithoutExtension, options))
					{
						throw new InvalidOperationException("Revit trả về xuất IFC không thành công.");
					}
				}
				finally
				{
					if (transaction.GetStatus() == TransactionStatus.Started)
					{
						transaction.RollBack();
					}
					ifcExportResult2.Warnings.AddRange(ifcFailureCollector2.Messages);
				}
			}
			else
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				int num = 0;
				foreach (IGrouping<string, RevitLinkInstance> item in from x in list2
					group x by x.GetLinkDocument()?.PathName into g
					where !string.IsNullOrEmpty(g.Key)
					select g)
				{
					num++;
					Document linkDocument = item.First().GetLinkDocument();
					string text3 = $"HT_LinkTemplate_{num}";
					string value = Path.Combine(text, text3 + ".ifc");
					string key = item.Key;
					if (!File.Exists(key))
					{
						throw new FileNotFoundException("Không tìm thấy file RVT của link: " + key);
					}
					Document document2 = null;
					try
					{
						using (ModelPath modelPath = ModelPathUtils.ConvertUserVisiblePathToModelPath(key))
						{
							using OpenOptions openOptions = new OpenOptions();
							if (linkDocument.IsWorkshared)
							{
								openOptions.DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets;
							}
							document2 = document.Application.OpenDocumentFile(modelPath, openOptions);
						}
						if (document2 == null)
						{
							throw new InvalidOperationException("Không thể đọc file template link: " + key);
						}
						using Transaction transaction2 = new Transaction(document2, "HT IFC Export Template");
						IfcFailureCollector ifcFailureCollector3 = new IfcFailureCollector();
						transaction2.SetFailureHandlingOptions(transaction2.GetFailureHandlingOptions().SetClearAfterRollback(bFlag: true).SetFailuresPreprocessor(ifcFailureCollector3));
						if (transaction2.Start() != TransactionStatus.Started)
						{
							throw new InvalidOperationException("Không mở được transaction cho template link: " + document2.Title);
						}
						try
						{
							using IFCExportOptions options2 = ifcExporterAdapter2.UTML0sI5nfR(request);
							if (!document2.Export(text, text3, options2))
							{
								throw new InvalidOperationException("Không thể xuất IFC cho linked model: " + document2.Title);
							}
						}
						finally
						{
							if (transaction2.GetStatus() == TransactionStatus.Started)
							{
								transaction2.RollBack();
							}
							ifcExportResult2.Warnings.AddRange(ifcFailureCollector3.Messages);
						}
					}
					finally
					{
						if (document2 != null && document2.IsValidObject)
						{
							try
							{
								document2.Close(saveModified: false);
							}
							catch
							{
							}
						}
					}
					dictionary[item.Key] = value;
				}
				string text4 = fileNameWithoutExtension + "_Host";
				string hostIfcPath = Path.Combine(text, text4 + ".ifc");
				using (Transaction transaction3 = new Transaction(document, "HT IFC Export Host"))
				{
					if (transaction3.Start() != TransactionStatus.Started)
					{
						throw new InvalidOperationException("Không mở được transaction export.");
					}
					IfcFailureCollector ifcFailureCollector4 = new IfcFailureCollector();
					transaction3.SetFailureHandlingOptions(transaction3.GetFailureHandlingOptions().SetClearAfterRollback(bFlag: true).SetFailuresPreprocessor(ifcFailureCollector4));
					try
					{
						using IFCExportOptions options3 = ifcExporterAdapter2.i4QL0n2P5wj(request);
						if (!document.Export(text, text4, options3))
						{
							throw new InvalidOperationException("Revit trả về xuất IFC Host không thành công.");
						}
					}
					finally
					{
						if (transaction3.GetStatus() == TransactionStatus.Started)
						{
							transaction3.RollBack();
						}
						ifcExportResult2.Warnings.AddRange(ifcFailureCollector4.Messages);
					}
				}
				IfcStepWriter.Merge(hostIfcPath, list2, dictionary, text2, request, ifcExportResult2);
			}
			IfcFileValidator.sYpL0NCtM86(text2, ifcExportResult2);
			IfcFileValidator.tZwL0jl6mjf(fullPath, request);
			if (File.Exists(fullPath))
			{
				File.Replace(text2, fullPath, null);
			}
			else
			{
				File.Move(text2, fullPath);
			}
			ifcExportResult2.OutputPath = fullPath;
			ifcExportResult2.Success = true;
			if (ifcExportResult2.MirrorAudits.Count > 0)
			{
				ifcExportResult2.Warnings.Add("Bản RVT mirror và dữ liệu kiểm tra giữ tại: " + text);
			}
			try
			{
				if (Directory.Exists(text) && !Directory.EnumerateFileSystemEntries(text).Any())
				{
					Directory.Delete(text);
				}
			}
			catch (Exception)
			{
				ifcExportResult2.Warnings.Add("Thư mục tạm còn tại: " + text);
			}
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("[IFC] Loi khi xuat IFC", ex2);
			ifcExportResult2.Error = ex2.GetBaseException().Message;
			if (text != null && Directory.Exists(text))
			{
				ifcExportResult2.RecoveryPath = text;
			}
		}
		finally
		{
			stopwatch.Stop();
			ifcExportResult2.DurationSeconds = stopwatch.Elapsed.TotalSeconds;
			lujL0ew7EnG(ifcExportResult2);
		}
		return ifcExportResult2;
	}

	private static void lujL0ew7EnG(IfcExportResult ifcExportResult_0)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs", "IFC");
			Directory.CreateDirectory(text);
			ifcExportResult_0.ReportPath = Path.Combine(text, "Export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "_" + Guid.NewGuid().ToString("N") + ".json");
			File.WriteAllText(ifcExportResult_0.ReportPath, JsonConvert.SerializeObject(ifcExportResult_0, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			LogHelper.Initialize();
			LogHelper.Log($"[IFC] Export Success={ifcExportResult_0.Success}; Output={ifcExportResult_0.OutputPath}; Report={ifcExportResult_0.ReportPath}; Seconds={ifcExportResult_0.DurationSeconds:F3}; Error={ifcExportResult_0.Error}");
			LogHelper.fNHndsZyglE();
		}
		catch (Exception ex)
		{
			ifcExportResult_0.ReportPath = "";
			ifcExportResult_0.Warnings.Add("Không ghi được báo cáo: " + ex.Message);
		}
	}

	internal static bool iCYSBdw85s9HV9jHKrmc()
	{
		return Gs7m1ww88psVmQk43k9L == null;
	}
}
