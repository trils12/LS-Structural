using System;
using System.Diagnostics;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcModelInspector
{
	internal static object A6MaAQw8rGAdvMy9fJ9V;

	public static IfcInspectionSnapshot m7cLXFqlBpU(Document document_0, double double_0 = 10.0, double double_1 = 0.01)
	{
		if (document_0 == null || !document_0.IsValidObject || document_0.IsFamilyDocument)
		{
			throw new InvalidOperationException("Hãy mở một project Revit để kiểm tra IFC.");
		}
		if (double.IsNaN(double_0) || double.IsInfinity(double_0) || double_0 <= 0.0 || double.IsNaN(double_1) || double.IsInfinity(double_1) || !(double_1 > 0.0) || !(double_1 <= 180.0))
		{
			throw new ArgumentException("Dung sai vị trí phải > 0; dung sai góc phải > 0 và ≤ 180°, các giá trị phải hữu hạn.");
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		IfcInspectionSnapshot ifcInspectionSnapshot2 = new IfcInspectionSnapshot
		{
			Host = document_0.Title,
			HostPath = document_0.PathName,
			RevitVersion = document_0.Application.VersionNumber + " / " + document_0.Application.VersionBuild
		};
		try
		{
			ifcInspectionSnapshot2.Coordinates = IfcCoordinateConverter.uVGLXoNDcD0(document_0);
		}
		catch (Exception ex)
		{
			ifcInspectionSnapshot2.Issues.Add(IfcTransformMath.Issue(ifcInspectionSnapshot2.Host, "CO001", "Lỗi", ex.Message));
		}
		if (document_0.ActiveView != null)
		{
			ifcInspectionSnapshot2.ActiveViewId = document_0.ActiveView.Id.bqynAg4Pog4();
			ifcInspectionSnapshot2.ActiveViewName = document_0.ActiveView.Name;
			ifcInspectionSnapshot2.ActiveViewType = document_0.ActiveView.ViewType.ToString();
		}
		ifcInspectionSnapshot2.Issues.Add(IfcTransformMath.Issue(ifcInspectionSnapshot2.Host, "CV007", "Thông tin", "Inspector chưa xác nhận CRS/EPSG. Tọa độ Shared không tự xác định mã VN2000."));
		double double_2 = Math.Max(0.0001, double_0 / 1000.0);
		double double_3 = Math.Max(1E-05, double_1);
		using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfClass(typeof(RevitLinkInstance)))
		{
			foreach (RevitLinkInstance item in filteredElementCollector)
			{
				IfcLinkItem ifcLinkItem2 = new IfcLinkItem
				{
					InstanceId = item.Id.bqynAg4Pog4(),
					Name = item.Name
				};
				ifcInspectionSnapshot2.Links.Add(ifcLinkItem2);
				try
				{
					LRiLXYEttjU(document_0, item, ifcLinkItem2, ifcInspectionSnapshot2.Coordinates, double_2, double_3);
				}
				catch (Exception ex2)
				{
					ifcLinkItem2.Issues.Add(IfcTransformMath.Issue(ifcLinkItem2.Name, "LK001", "Lỗi", ex2.Message));
				}
			}
		}
		stopwatch.Stop();
		ifcInspectionSnapshot2.DurationSeconds = stopwatch.Elapsed.TotalSeconds;
		return ifcInspectionSnapshot2;
	}

	private static void LRiLXYEttjU(Document document_0, object object_1, IfcLinkItem ifcLinkItem_0, IfcCoordinateInfo ifcCoordinateInfo_0, double double_0, double double_1)
	{
		if (!(document_0.GetElement(((Element)object_1).GetTypeId()) is RevitLinkType revitLinkType))
		{
			throw new InvalidOperationException("Không đọc được Revit Link Type.");
		}
		ifcLinkItem_0.TypeName = revitLinkType.Name;
		ifcLinkItem_0.IsNested = revitLinkType.IsNestedLink;
		ifcLinkItem_0.Attachment = revitLinkType.AttachmentType.ToString();
		using (Transform transform_ = ((Instance)object_1).GetTransform())
		{
			ifcLinkItem_0.Transform = IfcCoordinateConverter.IIqLX4IYKjk(transform_);
		}
		using (Transform transform_2 = ((Instance)object_1).GetTotalTransform())
		{
			ifcLinkItem_0.TotalTransform = IfcCoordinateConverter.IIqLX4IYKjk(transform_2);
		}
		ifcLinkItem_0.Issues.AddRange(IfcTransformMath.F4cLXNBXJ6H(ifcLinkItem_0.Name, ifcLinkItem_0.Transform));
		string siteName = "";
		int num = ((Element)object_1).Name.IndexOf(": location ", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			siteName = ((Element)object_1).Name.Substring(num + ": location ".Length).Trim();
		}
		ifcLinkItem_0.SiteName = siteName;
		if (ifcLinkItem_0.IsNotShared)
		{
			ifcLinkItem_0.Issues.Add(IfcTransformMath.Issue(ifcLinkItem_0.Name, "CV008", "Cảnh báo", "Tên instance không xác nhận Shared Site. Không đổi hệ tọa độ chỉ dựa vào tên; kiểm tra placement và các điểm khống chế."));
		}
		try
		{
			using ExternalFileReference externalFileReference = revitLinkType.GetExternalFileReference();
			using ModelPath path = externalFileReference.GetAbsolutePath();
			ifcLinkItem_0.Path = ModelPathUtils.ConvertModelPathToUserVisiblePath(path);
		}
		catch (Exception ex)
		{
			ifcLinkItem_0.Issues.Add(IfcTransformMath.Issue(ifcLinkItem_0.Name, "LK002", "Cảnh báo", "Không đọc được đường dẫn tham chiếu (có thể là cloud): " + ex.Message));
		}
		bool flag = RevitLinkType.IsLoaded(document_0, revitLinkType.Id);
		Document linkDocument = ((RevitLinkInstance)object_1).GetLinkDocument();
		ifcLinkItem_0.LoadStatus = (flag ? "Đã tải" : "Chưa tải");
		if (!flag || linkDocument == null)
		{
			ifcLinkItem_0.Issues.Add(IfcTransformMath.Issue(ifcLinkItem_0.Name, (!flag) ? "CV001" : "CV002", "Lỗi", (!flag) ? "Link chưa tải; cần tải hoặc bỏ chọn trước khi xuất." : "Không truy cập được document của link."));
			return;
		}
		if (string.IsNullOrWhiteSpace(ifcLinkItem_0.Path))
		{
			ifcLinkItem_0.Path = linkDocument.PathName;
		}
		ifcLinkItem_0.Coordinates = IfcCoordinateConverter.uVGLXoNDcD0(linkDocument);
		using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(linkDocument).OfClass(typeof(RevitLinkInstance)))
		{
			ifcLinkItem_0.NestedInstanceCount = filteredElementCollector.GetElementCount();
		}
		if (ifcLinkItem_0.IsNested || ifcLinkItem_0.NestedInstanceCount > 0)
		{
			ifcLinkItem_0.Issues.Add(IfcTransformMath.Issue(ifcLinkItem_0.Name, "LK003", "Cảnh báo", "Có link lồng. Số link con đọc trong document: " + ifcLinkItem_0.NestedInstanceCount + ". Cần kiểm tra Attachment/Overlay và phạm vi xuất ở bước export."));
		}
		if (ifcCoordinateInfo_0 != null)
		{
			IfcTransformData internalToShared = ifcCoordinateInfo_0.InternalToShared;
			IfcTransformData internalToShared2 = ifcLinkItem_0.Coordinates.InternalToShared;
			IfcVector3 a = IfcTransformMath.Apply(internalToShared, ifcLinkItem_0.Transform.Origin);
			ifcLinkItem_0.SharedOriginDifferenceMetres = IfcTransformMath.Distance(a, internalToShared2.Origin);
			ifcLinkItem_0.SharedRotationDifferenceDegrees = IfcTransformMath.zE0LX9WcjCT(internalToShared.RotationDegrees + ifcLinkItem_0.Transform.RotationDegrees, internalToShared2.RotationDegrees);
			bool flag2 = ifcLinkItem_0.SharedOriginDifferenceMetres <= double_0 && ifcLinkItem_0.SharedRotationDifferenceDegrees <= double_1;
			ifcLinkItem_0.SharedStatus = ((!flag2) ? "Lệch active location" : "Khớp active location");
			if (!flag2)
			{
				ifcLinkItem_0.Issues.Add(IfcTransformMath.Issue(ifcLinkItem_0.Name, "CV005", "Cảnh báo", "Khác Project Location đang hoạt động của link. Có thể dùng Shared Site khác hoặc placement chủ ý; không tự kết luận đặt link sai."));
			}
			if (ifcLinkItem_0.Issues.Exists((IfcInspectionIssue x) => x.Code == "TR002" || x.Code == "TR003" || x.Code == "TR004"))
			{
				ifcLinkItem_0.SharedStatus = "Cần kiểm tra 3D";
			}
		}
	}

	internal static bool Il8pyTw8XC5ZAOUvdPG1()
	{
		return A6MaAQw8rGAdvMy9fJ9V == null;
	}
}
