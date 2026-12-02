using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.BeamPresentation2D;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

[RibbonCommandAttribute(Name = "BeamPresentation2D", Text = "Trinh Bay Dam 2D", Tooltip = "Trinh bay ban ve dam 2D, tag thep, ve net ngat, dim va tao mat cat", Panel = "Rebar", Order = 14)]
[Transaction(TransactionMode.Manual)]
public class BeamPresentation2DCommand : IExternalCommand
{
	private class Er5o7LZdsRn2K546K9cQ : ISelectionFilter
	{
		private static object TcuGubX4bwFN1hebujZW;

		public bool AllowElement(Element element_0)
		{
			if (element_0 == null || element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool M7CANxX4v9AOEp6KF5wo()
		{
			return TcuGubX4bwFN1hebujZW == null;
		}
	}

	private class JS5KV2ZdHmddJEGcb9qu
	{
		[CompilerGenerated]
		private FamilyInstance GDZZdUlRti3;

		[CompilerGenerated]
		private double MuDZdLYefER;

		[CompilerGenerated]
		private double qaQZdCGdCAb;

		[CompilerGenerated]
		private double TD0ZdivR3D5;

		[CompilerGenerated]
		private double EvaZdeRCnl4;

		[CompilerGenerated]
		private double SZIZdlkbk1E;

		internal static object g8X3jaX4GseLWq9slQrU;

		public FamilyInstance Beam
		{
			[CompilerGenerated]
			get
			{
				return GDZZdUlRti3;
			}
			[CompilerGenerated]
			set
			{
				GDZZdUlRti3 = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return MuDZdLYefER;
			}
			[CompilerGenerated]
			set
			{
				MuDZdLYefER = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return qaQZdCGdCAb;
			}
			[CompilerGenerated]
			set
			{
				qaQZdCGdCAb = value;
			}
		}

		public double CenterV
		{
			[CompilerGenerated]
			get
			{
				return TD0ZdivR3D5;
			}
			[CompilerGenerated]
			set
			{
				TD0ZdivR3D5 = value;
			}
		}

		public double W
		{
			[CompilerGenerated]
			get
			{
				return EvaZdeRCnl4;
			}
			[CompilerGenerated]
			set
			{
				EvaZdeRCnl4 = value;
			}
		}

		public double Score
		{
			[CompilerGenerated]
			get
			{
				return SZIZdlkbk1E;
			}
			[CompilerGenerated]
			set
			{
				SZIZdlkbk1E = value;
			}
		}

		internal static bool d5FAYbX4h2S6pwxZd2Gq()
		{
			return g8X3jaX4GseLWq9slQrU == null;
		}
	}

	private static object MyLCpDwZzrbf5sR87E7W;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		View activeView = document.ActiveView;
		try
		{
			if (!LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
				WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
				licenseWarningWindow.ShowDialog();
				if (licenseWarningWindow.OpenLicenseManagerRequested)
				{
					new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
				}
				return Result.Cancelled;
			}
			if (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Elevation || activeView.ViewType == ViewType.DraftingView || activeView.ViewType == ViewType.DrawingSheet)
			{
				List<FamilyInstance> list = new List<FamilyInstance>();
				ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
				if (elementIds != null && elementIds.Count > 0)
				{
					foreach (ElementId item in elementIds)
					{
						if (document.GetElement(item) is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320)
						{
							list.Add(familyInstance);
						}
					}
				}
				if (list.Count == 0)
				{
					double TWBZdMUXvGZ = 0.0032808398950131233;
					BoundingBoxXYZ cropBox = activeView.CropBox;
					Transform inverse = cropBox.Transform.Inverse;
					double y = cropBox.Min.Y;
					double y2 = cropBox.Max.Y;
					double num = (y + y2) / 2.0;
					List<FamilyInstance> list2 = new FilteredElementCollector(document, activeView.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
						.ToList();
					if (list2.Count == 0)
					{
						list2 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
							.ToList();
					}
					List<JS5KV2ZdHmddJEGcb9qu> list3 = new List<JS5KV2ZdHmddJEGcb9qu>();
					foreach (FamilyInstance item2 in list2)
					{
						if (!(item2.Location is LocationCurve locationCurve))
						{
							continue;
						}
						XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
						XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
						XYZ xYZ = inverse.OfPoint(endPoint);
						XYZ xYZ2 = inverse.OfPoint(endPoint2);
						double x = xYZ.X;
						double x2 = xYZ2.X;
						double num2 = Math.Min(x, x2);
						double num3 = Math.Max(x, x2);
						double num4 = num3 - num2;
						if (num4 < 500.0 * TWBZdMUXvGZ)
						{
							continue;
						}
						double num5 = (xYZ.Z + xYZ2.Z) / 2.0;
						double num6 = GetBeamWidth(item2) / 2.0 + 300.0 * TWBZdMUXvGZ;
						if (Math.Abs(num5) > num6)
						{
							continue;
						}
						double num7 = (xYZ.Y + xYZ2.Y) / 2.0;
						if (num7 < y - 800.0 * TWBZdMUXvGZ || num7 > y2 + 800.0 * TWBZdMUXvGZ)
						{
							continue;
						}
						int num8 = 0;
						RebarHostData rebarHostData = RebarHostData.GetRebarHostData(item2);
						if (rebarHostData != null)
						{
							IList<Rebar> rebarsInHost = rebarHostData.GetRebarsInHost();
							if (rebarsInHost != null)
							{
								num8 = rebarsInHost.Count;
							}
						}
						double score = (double)num8 * 100.0 + num4 - Math.Abs(num5) * 10.0 - Math.Abs(num7 - num) * 2.0;
						list3.Add(new JS5KV2ZdHmddJEGcb9qu
						{
							Beam = item2,
							MinU = num2,
							MaxU = num3,
							CenterV = num7,
							W = num5,
							Score = score
						});
					}
					if (list3.Count == 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder3 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(77, 1, stringBuilder2);
						handler.AppendLiteral("Quet duoc ");
						handler.AppendFormatted(list2.Count);
						handler.AppendLiteral(" dam trong document, nhung khong co dam nao dat yeu cau loc toa do.");
						stringBuilder3.AppendLine(ref handler);
						stringBuilder.AppendLine("Chi tiet cac dam da quet:");
						foreach (FamilyInstance item3 in list2.Take(10))
						{
							if (!(item3.Location is LocationCurve locationCurve2))
							{
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder4 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder2);
								handler.AppendLiteral("- Dam ID ");
								handler.AppendFormatted(item3.Id.bqynAg4Pog4());
								handler.AppendLiteral(" (");
								handler.AppendFormatted(item3.Name);
								handler.AppendLiteral("): LocationCurve null");
								stringBuilder4.AppendLine(ref handler);
								continue;
							}
							XYZ endPoint3 = locationCurve2.Curve.GetEndPoint(0);
							XYZ endPoint4 = locationCurve2.Curve.GetEndPoint(1);
							XYZ xYZ3 = inverse.OfPoint(endPoint3);
							XYZ xYZ4 = inverse.OfPoint(endPoint4);
							double x3 = xYZ3.X;
							double x4 = xYZ4.X;
							double num9 = Math.Min(x3, x4);
							double value = (Math.Max(x3, x4) - num9) / TWBZdMUXvGZ;
							double value2 = (xYZ3.Z + xYZ4.Z) / 2.0 / TWBZdMUXvGZ;
							double value3 = (xYZ3.Y + xYZ4.Y) / 2.0 / TWBZdMUXvGZ;
							double value4 = (y - 800.0 * TWBZdMUXvGZ) / TWBZdMUXvGZ;
							double value5 = (y2 + 800.0 * TWBZdMUXvGZ) / TWBZdMUXvGZ;
							double num10 = GetBeamWidth(item3) / 2.0 + 300.0 * TWBZdMUXvGZ;
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder5 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
							handler.AppendLiteral("- Dam ID ");
							handler.AppendFormatted(item3.Id.bqynAg4Pog4());
							handler.AppendLiteral(" (");
							handler.AppendFormatted(item3.Name);
							handler.AppendLiteral("):");
							stringBuilder5.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder6 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
							handler.AppendLiteral("  + Chieu dai: ");
							handler.AppendFormatted(value, "F1");
							handler.AppendLiteral(" mm (Yeu cau > 500)");
							stringBuilder6.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder7 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
							handler.AppendLiteral("  + Khoang cach w: ");
							handler.AppendFormatted(value2, "F1");
							handler.AppendLiteral(" mm (Yeu cau |w| <= ");
							handler.AppendFormatted(num10 / TWBZdMUXvGZ, "F1");
							handler.AppendLiteral(" mm)");
							stringBuilder7.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder8 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(46, 3, stringBuilder2);
							handler.AppendLiteral("  + Cao do centerV: ");
							handler.AppendFormatted(value3, "F1");
							handler.AppendLiteral(" mm (Mien cho phep: ");
							handler.AppendFormatted(value4, "F1");
							handler.AppendLiteral(" den ");
							handler.AppendFormatted(value5, "F1");
							handler.AppendLiteral(")");
							stringBuilder8.AppendLine(ref handler);
						}
						if (list2.Count > 10)
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder9 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
							handler.AppendLiteral("... va ");
							handler.AppendFormatted(list2.Count - 10);
							handler.AppendLiteral(" dam khac.");
							stringBuilder9.AppendLine(ref handler);
						}
						TaskDialog.Show("HT Structural - Debug", stringBuilder.ToString());
					}
					if (list3.Count > 0)
					{
						list3 = list3.OrderByDescending((JS5KV2ZdHmddJEGcb9qu jS5KV2ZdHmddJEGcb9qu2) => jS5KV2ZdHmddJEGcb9qu2.Score).ToList();
						JS5KV2ZdHmddJEGcb9qu jS5KV2ZdHmddJEGcb9qu = list3[0];
						List<JS5KV2ZdHmddJEGcb9qu> list4 = new List<JS5KV2ZdHmddJEGcb9qu> { jS5KV2ZdHmddJEGcb9qu };
						for (int num11 = 1; num11 < list3.Count; num11++)
						{
							JS5KV2ZdHmddJEGcb9qu c = list3[num11];
							double num12 = Math.Abs(c.W - jS5KV2ZdHmddJEGcb9qu.W);
							double num13 = Math.Abs(c.CenterV - jS5KV2ZdHmddJEGcb9qu.CenterV);
							bool flag = list4.Any((JS5KV2ZdHmddJEGcb9qu existing) => Math.Min(c.MaxU, existing.MaxU) - Math.Max(c.MinU, existing.MinU) > 300.0 * TWBZdMUXvGZ);
							if (!(num12 >= 100.0 * TWBZdMUXvGZ) && num13 < 300.0 * TWBZdMUXvGZ && !flag)
							{
								list4.Add(c);
							}
						}
						list = (from jS5KV2ZdHmddJEGcb9qu2 in list4
							orderby jS5KV2ZdHmddJEGcb9qu2.MinU
							select jS5KV2ZdHmddJEGcb9qu2.Beam).ToList();
					}
				}
				if (list.Count == 0)
				{
					bool flag2;
					if (!(flag2 = activeView.ViewType == ViewType.DrawingSheet))
					{
						foreach (ElementId item4 in elementIds)
						{
							Element element = document.GetElement(item4);
							if (element is View || element is Viewport)
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						TaskDialog.Show("HT Structural", "Khong tim thay chuoi dam hop le trong View hien hanh de tu dong trinh bay! Vui long chon dam truoc khi thuc hien.");
						return Result.Cancelled;
					}
				}
				BeamPresentation2DWindow beamPresentation2DWindow2 = new BeamPresentation2DWindow(application, list);
				WindowOwnerHelper.SetRevitOwner(beamPresentation2DWindow2, application);
				if (beamPresentation2DWindow2.ShowDialog() == true)
				{
					return Result.Succeeded;
				}
				return Result.Cancelled;
			}
			TaskDialog.Show("HT Structural", "Cong cu nay hoat dong tren View mat dung (Elevation), mat cat (Section), Drafting View hoac View Sheet!");
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	private static double GetBeamWidth(object beam)
	{
		FamilySymbol symbol = ((FamilyInstance)beam).Symbol;
		Parameter parameter = ((Element)symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
		if (parameter != null && parameter.HasValue)
		{
			return parameter.AsDouble();
		}
		string[] array = new string[5] { "b", "Width", "B", "Chieu rong", "Chiều rộng" };
		int num = 0;
		Parameter parameter2;
		while (true)
		{
			if (num < array.Length)
			{
				string name = array[num];
				parameter2 = symbol.LookupParameter(name);
				if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
				{
					break;
				}
				Parameter parameter3 = ((Element)beam).LookupParameter(name);
				if (parameter3 == null || !parameter3.HasValue || parameter3.StorageType != StorageType.Double)
				{
					num++;
					continue;
				}
				return parameter3.AsDouble();
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)beam).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
					double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
					return Math.Min(val, val2);
				}
			}
			catch
			{
			}
			return 0.9842519685039369;
		}
		return parameter2.AsDouble();
	}

	internal static bool rsXJuuwPVy1Gmt5Sphcg()
	{
		return MyLCpDwZzrbf5sR87E7W == null;
	}
}
