using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public sealed class MirroredLinkExportScope : IDisposable
{
	private sealed class Y9eVGtPbRwutc7hUUyQA : IFailuresPreprocessor
	{
		[CompilerGenerated]
		private readonly List<string> catPbJ0rbh9 = new List<string>();

		private static object YQCll20PVtGO3STes579;

		public List<string> Messages
		{
			[CompilerGenerated]
			get
			{
				return catPbJ0rbh9;
			}
		}

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				Messages.Add(failureMessage.GetDescriptionText());
			}
			if (Messages.Count > 0)
			{
				return FailureProcessingResult.ProceedWithRollBack;
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool eloSNk0PnyZLtLanr2dL()
		{
			return YQCll20PVtGO3STes579 == null;
		}
	}

	private readonly Document dbRLXD6mGZ0;

	private readonly IfcExportResult sb5LXb2i3b4;

	private readonly string juxLXvvPmVH;

	private readonly Dictionary<string, string> TErLXBdxM59 = new Dictionary<string, string>();

	private readonly Dictionary<string, ElementId> ANYLXGM1X0g = new Dictionary<string, ElementId>();

	internal static object d9vosnw8DshuhuKXOR8Y;

	public MirroredLinkExportScope(Document document_1, IfcExportResult ifcExportResult_1, string string_1)
	{
		dbRLXD6mGZ0 = document_1;
		sb5LXb2i3b4 = ifcExportResult_1;
		juxLXvvPmVH = string_1;
	}

	public static bool IsMirrored(Instance link)
	{
		using Transform transform = link.GetTransform();
		return transform.HasReflection;
	}

	public void o4ELX3e8BDD(IList<RevitLinkInstance> ilist_0)
	{
		foreach (RevitLinkInstance item in ilist_0.Where(IsMirrored))
		{
			Document linkDocument = item.GetLinkDocument();
			if (linkDocument != null)
			{
				if (TErLXBdxM59.ContainsKey(linkDocument.PathName))
				{
					continue;
				}
				if (linkDocument.IsModified || string.IsNullOrEmpty(linkDocument.PathName) || !File.Exists(linkDocument.PathName))
				{
					throw new InvalidOperationException("Link mirror cần file RVT local đã lưu, đồng bộ với link đang tải: " + item.Name);
				}
				try
				{
					using BasicFileInfo basicFileInfo = BasicFileInfo.Extract(linkDocument.PathName);
					using DocumentVersion documentVersion = basicFileInfo.GetDocumentVersion();
					using DocumentVersion documentVersion2 = Document.GetDocumentVersion(linkDocument);
					if (documentVersion.VersionGUID != documentVersion2.VersionGUID)
					{
						sb5LXb2i3b4.Warnings.Add("File trên đĩa khác phiên bản link đang tải (" + item.Name + "); đang xuất theo file lưu gần nhất trên đĩa.");
					}
				}
				catch
				{
				}
				string text = Path.Combine(juxLXvvPmVH, "Mirror_" + Guid.NewGuid().ToString("N") + ".rvt");
				File.Copy(linkDocument.PathName, text, overwrite: false);
				Document document = null;
				try
				{
					using (ModelPath modelPath = ModelPathUtils.ConvertUserVisiblePathToModelPath(text))
					{
						using OpenOptions openOptions = new OpenOptions();
						if (linkDocument.IsWorkshared)
						{
							openOptions.DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets;
						}
						document = dbRLXD6mGZ0.Application.OpenDocumentFile(modelPath, openOptions);
					}
					r3bLXRxfrC7(document);
					using (SaveAsOptions saveAsOptions = new SaveAsOptions
					{
						OverwriteExistingFile = true
					})
					{
						if (document.IsWorkshared)
						{
							using WorksharingSaveAsOptions worksharingOptions = new WorksharingSaveAsOptions
							{
								SaveAsCentral = true
							};
							saveAsOptions.SetWorksharingOptions(worksharingOptions);
						}
						document.SaveAs(text, saveAsOptions);
					}
					TErLXBdxM59.Add(linkDocument.PathName, text);
				}
				finally
				{
					if (document != null && document.IsValidObject && !document.Close(saveModified: false))
					{
						throw new InvalidOperationException("Không đóng được RVT mirror tạm: " + text);
					}
				}
				continue;
			}
			throw new InvalidOperationException("Link mirror chưa tải: " + item.Name);
		}
	}

	public List<RevitLinkInstance> BQLLXZqZbbU(IList<RevitLinkInstance> ilist_0)
	{
		List<RevitLinkInstance> list = new List<RevitLinkInstance>();
		foreach (RevitLinkInstance item in ilist_0)
		{
			if (IsMirrored(item))
			{
				string text = TErLXBdxM59[item.GetLinkDocument().PathName];
				long originalInstanceId = item.Id.bqynAg4Pog4();
				using Transform transform = item.GetTransform();
				using Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisY, XYZ.Zero);
				using Transform right = Transform.CreateReflection(plane);
				using Transform transform_ = transform.Multiply(right);
				if (!ANYLXGM1X0g.TryGetValue(text, out var value))
				{
					using (ModelPath path = ModelPathUtils.ConvertUserVisiblePathToModelPath(text))
					{
						using RevitLinkOptions options = new RevitLinkOptions(relative: false);
						using LinkLoadResult linkLoadResult = RevitLinkType.Create(dbRLXD6mGZ0, path, options);
						value = linkLoadResult.ElementId;
					}
					ANYLXGM1X0g.Add(text, value);
				}
				if (item.Pinned)
				{
					item.Pinned = false;
				}
				ElementId elementId = item.ChangeTypeId(value);
				RevitLinkInstance revitLinkInstance = ((!(elementId != ElementId.InvalidElementId)) ? item : (dbRLXD6mGZ0.GetElement(elementId) as RevitLinkInstance));
				if (revitLinkInstance != null)
				{
					using (Plane plane2 = Plane.CreateByNormalAndOrigin(transform.BasisY, transform.Origin))
					{
						ElementTransformUtils.MirrorElements(dbRLXD6mGZ0, new ElementId[1] { revitLinkInstance.Id }, plane2, mirrorCopies: false);
					}
					dbRLXD6mGZ0.Regenerate();
					using (Transform transform2 = revitLinkInstance.GetTransform())
					{
						if (transform2.HasReflection || Math.Abs(transform2.Determinant - 1.0) > 1E-08 || !vsHLXPCiMLe(transform_, transform2))
						{
							throw new InvalidOperationException("Placement sau mirror không khớp T*M; dừng xuất để tránh đảo hình: " + originalInstanceId);
						}
						if (!IfcTransformMath.hMsLXMWPgT6(IfcCoordinateConverter.IIqLX4IYKjk(transform), IfcCoordinateConverter.IIqLX4IYKjk(transform2)))
						{
							throw new InvalidOperationException("Các điểm kiểm tra sau bù mirror không giữ vị trí ban đầu: " + originalInstanceId);
						}
						sb5LXb2i3b4.MirrorAudits.Add(new LinkPlacementRecord
						{
							OriginalInstanceId = originalInstanceId,
							ExportInstanceId = revitLinkInstance.Id.bqynAg4Pog4(),
							Strategy = "Geometry M; placement T*M; rollback host",
							Original = IfcCoordinateConverter.IIqLX4IYKjk(transform),
							ExportPlacement = IfcCoordinateConverter.IIqLX4IYKjk(transform2)
						});
					}
					list.Add(revitLinkInstance);
					continue;
				}
				throw new InvalidOperationException("Không đổi được loại link mirror.");
			}
			list.Add(item);
		}
		return list;
	}

	private static bool vsHLXPCiMLe(Transform transform_0, Transform transform_1)
	{
		if (transform_0.Origin.DistanceTo(transform_1.Origin) >= 1E-06 || !(transform_0.BasisX.DistanceTo(transform_1.BasisX) < 1E-09) || !(transform_0.BasisY.DistanceTo(transform_1.BasisY) < 1E-09))
		{
			return false;
		}
		return transform_0.BasisZ.DistanceTo(transform_1.BasisZ) < 1E-09;
	}

	private void r3bLXRxfrC7(Document document_1)
	{
		Dictionary<ElementId, Tuple<XYZ, XYZ>> dictionary = new Dictionary<ElementId, Tuple<XYZ, XYZ>>();
		Dictionary<ElementId, Element> dictionary2 = new Dictionary<ElementId, Element>();
		using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_1).WhereElementIsNotElementType().WhereElementIsViewIndependent())
		{
			foreach (Element item in filteredElementCollector)
			{
				Category category = item.Category;
				if (category != null && category.CategoryType == CategoryType.Model && !(item is RevitLinkInstance))
				{
					Tuple<XYZ, XYZ> tuple = k0hLXJ2I83R(item);
					if (tuple != null)
					{
						dictionary2.Add(item.Id, item);
						dictionary.Add(item.Id, tuple);
					}
				}
			}
		}
		if (dictionary2.Count != 0)
		{
			List<ElementId> list = new List<ElementId>();
			foreach (Element value in dictionary2.Values)
			{
				if ((!(value.GroupId != ElementId.InvalidElementId) || !dictionary2.ContainsKey(value.GroupId)) && (!(value is FamilyInstance { Host: not null } familyInstance) || !dictionary2.ContainsKey(familyInstance.Host.Id)))
				{
					if (!ElementTransformUtils.CanMirrorElement(document_1, value.Id))
					{
						throw new InvalidOperationException("Không thể mirror đầy đủ model; cấu kiện không hỗ trợ: " + value.Id.bqynAg4Pog4() + " / " + value.Name);
					}
					list.Add(value.Id);
				}
			}
			using (Transaction transaction = new Transaction(document_1, "HT IFC Mirror Copy"))
			{
				using Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisY, XYZ.Zero);
				if (transaction.Start() != TransactionStatus.Started)
				{
					throw new InvalidOperationException("Không mở được transaction mirror.");
				}
				Y9eVGtPbRwutc7hUUyQA y9eVGtPbRwutc7hUUyQA = new Y9eVGtPbRwutc7hUUyQA();
				transaction.SetFailureHandlingOptions(transaction.GetFailureHandlingOptions().SetClearAfterRollback(bFlag: true).SetFailuresPreprocessor(y9eVGtPbRwutc7hUUyQA));
				foreach (Element value2 in dictionary2.Values)
				{
					if (value2.Pinned)
					{
						value2.Pinned = false;
					}
				}
				if (!ElementTransformUtils.CanMirrorElements(document_1, list))
				{
					throw new InvalidOperationException("Không thể mirror cả nhóm cấu kiện. Không xuất bản mirror một phần.");
				}
				ElementTransformUtils.MirrorElements(document_1, list, plane, mirrorCopies: false);
				document_1.Regenerate();
				double num = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
				foreach (KeyValuePair<ElementId, Tuple<XYZ, XYZ>> item2 in dictionary)
				{
					Tuple<XYZ, XYZ> tuple2 = k0hLXJ2I83R(document_1.GetElement(item2.Key));
					XYZ xYZ = new XYZ(item2.Value.Item1.X, 0.0 - item2.Value.Item2.Y, item2.Value.Item1.Z);
					XYZ xYZ2 = new XYZ(item2.Value.Item2.X, 0.0 - item2.Value.Item1.Y, item2.Value.Item2.Z);
					if (tuple2 == null || xYZ.DistanceTo(tuple2.Item1) > num || xYZ2.DistanceTo(tuple2.Item2) > num)
					{
						sb5LXb2i3b4.Warnings.Add("Cảnh báo lệch bounding box khi mirror cấu kiện ID " + item2.Key.bqynAg4Pog4() + " trong " + document_1.Title);
					}
				}
				if (transaction.Commit() != TransactionStatus.Committed)
				{
					throw new InvalidOperationException("Mirror bị rollback: " + string.Join("; ", y9eVGtPbRwutc7hUUyQA.Messages));
				}
			}
			sb5LXb2i3b4.Warnings.Add(document_1.Title + ": đã kiểm tra bounding box mirror của " + dictionary.Count + " đối tượng; vẫn cần QC IFC.");
			return;
		}
		throw new InvalidOperationException("Không có hình học để mirror: " + document_1.Title);
	}

	private static Tuple<XYZ, XYZ> k0hLXJ2I83R(Element element_0)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return null;
		}
		using BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			using (Transform transform = boundingBoxXYZ.Transform)
			{
				double[] array = new double[3]
				{
					double.PositiveInfinity,
					double.PositiveInfinity,
					double.PositiveInfinity
				};
				double[] array2 = new double[3]
				{
					double.NegativeInfinity,
					double.NegativeInfinity,
					double.NegativeInfinity
				};
				for (int i = 0; i < 8; i++)
				{
					XYZ xYZ = transform.OfPoint(new XYZ(((i & 1) != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, ((i & 2) != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, ((i & 4) != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z));
					double[] array3 = new double[3] { xYZ.X, xYZ.Y, xYZ.Z };
					for (int j = 0; j < 3; j++)
					{
						array[j] = Math.Min(array[j], array3[j]);
						array2[j] = Math.Max(array2[j], array3[j]);
					}
				}
				return Tuple.Create(new XYZ(array[0], array[1], array[2]), new XYZ(array2[0], array2[1], array2[2]));
			}
		}
		return null;
	}

	public void Dispose()
	{
	}

	internal static bool zAkQsHw8b8Z5a2UgLZ00()
	{
		return d9vosnw8DshuhuKXOR8Y == null;
	}
}
