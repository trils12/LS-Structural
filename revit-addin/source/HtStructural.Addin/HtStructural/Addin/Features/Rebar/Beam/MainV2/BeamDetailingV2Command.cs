using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "BeamDetailingV2", Text = "Vẽ Thép Dầm V2", Tooltip = "Bố trí thép dầm chi tiết (Dọc/Đai/Giá) với giao diện trực quan", Panel = "Rebar", Order = 13)]
public class BeamDetailingV2Command : IExternalCommand
{
	private class lJF4OSZzaW7YTTbRJ6U7
	{
		[CompilerGenerated]
		private double ayrZzKiFLYU;

		[CompilerGenerated]
		private XYZ LfOZzExYQVG;

		[CompilerGenerated]
		private double ofFZz4VbGD3;

		[CompilerGenerated]
		private double iiFZzo7pShD;

		[CompilerGenerated]
		private double gsrZzkNafve;

		[CompilerGenerated]
		private double s0JZzAuU6xS;

		[CompilerGenerated]
		private bool UO6ZzFSdeIJ;

		[CompilerGenerated]
		private Element i17ZzY2XloH;

		private static object HlY4XhXYKw4sdgbFJylP;

		public double CenterParam
		{
			[CompilerGenerated]
			get
			{
				return ayrZzKiFLYU;
			}
			[CompilerGenerated]
			set
			{
				ayrZzKiFLYU = value;
			}
		}

		public XYZ CenterPoint
		{
			[CompilerGenerated]
			get
			{
				return LfOZzExYQVG;
			}
			[CompilerGenerated]
			set
			{
				LfOZzExYQVG = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return ofFZz4VbGD3;
			}
			[CompilerGenerated]
			set
			{
				ofFZz4VbGD3 = value;
			}
		}

		public double SectionWidth
		{
			[CompilerGenerated]
			get
			{
				return iiFZzo7pShD;
			}
			[CompilerGenerated]
			set
			{
				iiFZzo7pShD = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return gsrZzkNafve;
			}
			[CompilerGenerated]
			set
			{
				gsrZzkNafve = value;
			}
		}

		public double SectionHeight
		{
			[CompilerGenerated]
			get
			{
				return s0JZzAuU6xS;
			}
			[CompilerGenerated]
			set
			{
				s0JZzAuU6xS = value;
			}
		}

		public bool IsBeam
		{
			[CompilerGenerated]
			get
			{
				return UO6ZzFSdeIJ;
			}
			[CompilerGenerated]
			set
			{
				UO6ZzFSdeIJ = value;
			}
		}

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return i17ZzY2XloH;
			}
			[CompilerGenerated]
			set
			{
				i17ZzY2XloH = value;
			}
		}

		internal static bool JolTl6XYEnUBiLM3dtXh()
		{
			return HlY4XhXYKw4sdgbFJylP == null;
		}
	}

	private class yQvuNhZzdKZvJg8bHGYY
	{
		[CompilerGenerated]
		private FamilyInstance TeQZzppw0Pv;

		[CompilerGenerated]
		private XYZ eUHZztrnB4M;

		[CompilerGenerated]
		private XYZ PUAZzzeScJj;

		[CompilerGenerated]
		private double F0SPVV8jYFi;

		[CompilerGenerated]
		private double nOBPVnb8lVj;

		[CompilerGenerated]
		private string Vg3PVsP7XmZ;

		[CompilerGenerated]
		private XYZ HvpPVHIqsJI;

		[CompilerGenerated]
		private bool p33PVUYf1Mi;

		private static object tiL6M4XYoVfRICkrTJ7L;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return TeQZzppw0Pv;
			}
			[CompilerGenerated]
			set
			{
				TeQZzppw0Pv = value;
			}
		}

		public XYZ StartPoint
		{
			[CompilerGenerated]
			get
			{
				return eUHZztrnB4M;
			}
			[CompilerGenerated]
			set
			{
				eUHZztrnB4M = value;
			}
		}

		public XYZ EndPoint
		{
			[CompilerGenerated]
			get
			{
				return PUAZzzeScJj;
			}
			[CompilerGenerated]
			set
			{
				PUAZzzeScJj = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return F0SPVV8jYFi;
			}
			[CompilerGenerated]
			set
			{
				F0SPVV8jYFi = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return nOBPVnb8lVj;
			}
			[CompilerGenerated]
			set
			{
				nOBPVnb8lVj = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return Vg3PVsP7XmZ;
			}
			[CompilerGenerated]
			set
			{
				Vg3PVsP7XmZ = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return HvpPVHIqsJI;
			}
			[CompilerGenerated]
			set
			{
				HvpPVHIqsJI = value;
			}
		}

		public bool Processed
		{
			[CompilerGenerated]
			get
			{
				return p33PVUYf1Mi;
			}
			[CompilerGenerated]
			set
			{
				p33PVUYf1Mi = value;
			}
		}

		internal static bool Ol8FymXYkxyX32GrAWj1()
		{
			return tiL6M4XYoVfRICkrTJ7L == null;
		}
	}

	private class eI7BJbPVLE6KvVb0tYbW : ISelectionFilter
	{
		private static object KJ3PwaXYFOepZmPWKTlK;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool Y9CjlGXYYUiI8mM0RDhY()
		{
			return KJ3PwaXYFOepZmPWKTlK == null;
		}
	}

	private class jWE0HEPVCTkPgxPI4aLj : ISelectionFilter
	{
		internal static object mwQcQLXYpxgVUSx9uAUs;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category != null)
			{
				int num = element_0.Category.Id.bqynAg4Pog4();
				if (num == -2001330 || num == -2000100 || num == -2000011)
				{
					return true;
				}
				return num == -2001320;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool brO9wCXYt9fl11J6AZ01()
		{
			return mwQcQLXYpxgVUSx9uAUs == null;
		}
	}

	internal static object kQN5c4wbb8SAli8STH6l;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document p6oPVeIDdTm = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				TaskDialogResult taskDialogResult = new TaskDialog("HT Structural")
				{
					Title = "Chế độ quét gối đỡ dầm",
					MainInstruction = "Chỉ quét các đối tượng trên View đang mở?",
					MainContent = "Bạn có muốn chỉ tìm kiếm cột, dầm, vách đỡ đang hiển thị trên View hiện hành không?\n\n- Chọn [Yes] nếu bạn đã tạm ẩn dầm xiên/dầm chéo để tránh lỗi nhận diện.\n- Chọn [No] để quét gối đỡ trên toàn bộ dự án (Mặc định).",
					CommonButtons = (TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No | TaskDialogCommonButtons.Cancel),
					DefaultButton = TaskDialogResult.No
				}.Show();
				if (taskDialogResult != TaskDialogResult.Cancel)
				{
					bool bool_ = taskDialogResult == TaskDialogResult.Yes;
					IList<Reference> source;
					try
					{
						source = activeUIDocument.Selection.PickObjects(ObjectType.Element, new eI7BJbPVLE6KvVb0tYbW(), "Chọn các Dầm cần vẽ thép (có thể chọn nhiều vị trí)");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
					List<FamilyInstance> list = (from r in source
						select p6oPVeIDdTm.GetElement(r) as FamilyInstance into x
						where x != null
						select x).ToList();
					if (list.Count == 0)
					{
						return Result.Failed;
					}
					List<List<FamilyInstance>> list2 = GroupConnectedBeams(p6oPVeIDdTm, list);
					if (list2.Count != 0)
					{
						BeamDetailingModelV2 beamDetailingModelV22 = new BeamDetailingModelV2();
						int num = 0;
						foreach (List<FamilyInstance> item in list2)
						{
							if (item.Count == 0 || !(item[0].Location is LocationCurve { Curve: Line curve }))
							{
								continue;
							}
							XYZ k5nPV9mPX4Q = curve.Direction;
							XYZ HxlPVM2nVjw = curve.GetEndPoint(0);
							List<FamilyInstance> list3 = item.OrderBy((FamilyInstance b) => ((b.Location as LocationCurve).Curve.GetEndPoint(0) - HxlPVM2nVjw).DotProduct(k5nPV9mPX4Q)).ToList();
							GMmUve8gNw6(p6oPVeIDdTm, list3, bool_, out var list_, out var _);
							BeamDetailingModelV2 beamDetailingModelV23 = DDSUvxLaby0(p6oPVeIDdTm, list3, list_);
							if (beamDetailingModelV23 != null && beamDetailingModelV23.Spans.Count != 0)
							{
								FamilyInstance familyInstance = list3.FirstOrDefault();
								string levelName = GetLevelName(familyInstance);
								BeamGroupModelV2 beamGroupModelV2 = new BeamGroupModelV2
								{
									Index = num,
									Name = CreateGroupName(list3),
									Direction = DetermineGroupDirection(list3),
									BeamWidth = beamDetailingModelV23.BeamWidth,
									BeamHeight = beamDetailingModelV23.BeamHeight,
									Cover = beamDetailingModelV23.Cover,
									LevelName = levelName,
									Spans = beamDetailingModelV23.Spans,
									SupportLabels = beamDetailingModelV23.SupportLabels,
									RebarSets = beamDetailingModelV23.RebarSets,
									StructuralStirrupList = beamDetailingModelV23.StructuralStirrupList,
									SecondaryBeams = beamDetailingModelV23.SecondaryBeams,
									HostElement = familyInstance,
									BeamElementIds = list3.Select((FamilyInstance b) => b.Id).ToList()
								};
								beamGroupModelV2.hPAnob1k5ne();
								beamDetailingModelV22.BeamGroups.Add(beamGroupModelV2);
								num++;
							}
						}
						if (beamDetailingModelV22.BeamGroups.Count > 0)
						{
							BeamNaturalStringComparer tqmPVm6SP3a = new BeamNaturalStringComparer();
							List<BeamGroupModelV2> list4 = (from g in beamDetailingModelV22.BeamGroups
								group g by g.LevelName ?? "Unknown").SelectMany((IGrouping<string, BeamGroupModelV2> grp) => grp.OrderBy((BeamGroupModelV2 g) => g.Name, tqmPVm6SP3a)).ToList();
							beamDetailingModelV22.BeamGroups.Clear();
							for (int num2 = 0; num2 < list4.Count; num2++)
							{
								BeamGroupModelV2 beamGroupModelV22 = list4[num2];
								beamGroupModelV22.Index = num2;
								beamDetailingModelV22.BeamGroups.Add(beamGroupModelV22);
							}
						}
						if (beamDetailingModelV22.BeamGroups.Count == 0)
						{
							TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAnalyzeBeamSpan);
							return Result.Failed;
						}
						BeamGroupModelV2 beamGroupModelV23 = beamDetailingModelV22.BeamGroups[0];
						beamDetailingModelV22.Spans = beamGroupModelV23.Spans;
						beamDetailingModelV22.BeamWidth = beamGroupModelV23.BeamWidth;
						beamDetailingModelV22.BeamHeight = beamGroupModelV23.BeamHeight;
						beamDetailingModelV22.Cover = beamGroupModelV23.Cover;
						beamDetailingModelV22.SupportLabels = beamGroupModelV23.SupportLabels;
						beamDetailingModelV22.RebarSets = beamGroupModelV23.RebarSets;
						beamDetailingModelV22.StructuralStirrupList = beamGroupModelV23.StructuralStirrupList;
						beamDetailingModelV22.SecondaryBeams = beamGroupModelV23.SecondaryBeams;
						beamDetailingModelV22.HostElement = beamGroupModelV23.HostElement;
						beamDetailingModelV22.HostMark = beamGroupModelV23.Name;
						BeamDetailingViewModelV2 dataContext = new BeamDetailingViewModelV2(activeUIDocument, p6oPVeIDdTm, beamDetailingModelV22);
						BeamDetailingWindow beamDetailingWindow2 = new BeamDetailingWindow
						{
							DataContext = dataContext
						};
						WindowOwnerHelper.SetRevitOwner(beamDetailingWindow2, application);
						activeUIDocument.Selection.SetElementIds(new List<ElementId>());
						beamDetailingWindow2.Show();
						return Result.Succeeded;
					}
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAnalyzeBeamGroup);
					return Result.Failed;
				}
				return Result.Cancelled;
			}
			LicenseWarningWindow licenseWarningWindow = new LicenseWarningWindow(string_1);
			WindowOwnerHelper.SetRevitOwner(licenseWarningWindow, application);
			licenseWarningWindow.ShowDialog();
			if (licenseWarningWindow.OpenLicenseManagerRequested)
			{
				new LicenseManagerCommand().Execute(externalCommandData_0, ref string_0, elementSet_0);
			}
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	public void GMmUve8gNw6(Document document_0, List<FamilyInstance> list_0, bool bool_0, out List<Element> list_1, out List<SecondaryBeamInfo> list_2)
	{
		list_1 = new List<Element>();
		list_2 = new List<SecondaryBeamInfo>();
		List<ElementId> bLSPVP9fAwe = list_0.Select((FamilyInstance b) => b.Id).ToList();
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (FamilyInstance item3 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item3).get_BoundingBox((View)null);
			if (boundingBoxXYZ2 != null)
			{
				if (boundingBoxXYZ != null)
				{
					boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), Math.Min(boundingBoxXYZ.Min.Z, boundingBoxXYZ2.Min.Z));
					boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), Math.Max(boundingBoxXYZ.Max.Z, boundingBoxXYZ2.Max.Z));
				}
				else
				{
					boundingBoxXYZ = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ2.Min,
						Max = boundingBoxXYZ2.Max
					};
				}
			}
		}
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double num = 1.0;
		double num2 = 2.0;
		double z = boundingBoxXYZ.Min.Z;
		double z2 = boundingBoxXYZ.Max.Z;
		Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, boundingBoxXYZ.Min.Z - num2), new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, boundingBoxXYZ.Max.Z + num2));
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns,
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_StructuralFraming
		});
		FilteredElementCollector filteredElementCollector = ((bool_0 && document_0.ActiveView != null) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id) : new FilteredElementCollector(document_0));
		List<Element> list = (from x in filteredElementCollector.WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(filter)
			where !bLSPVP9fAwe.Contains(x.Id)
			select x).ToList();
		List<Element> list2 = new List<Element>();
		foreach (Element item4 in list)
		{
			if (item4 is FamilyInstance || item4 is Wall)
			{
				list2.Add(item4);
			}
		}
		if (!(list_0[0].Location is LocationCurve { Curve: Line curve }))
		{
			return;
		}
		XYZ endPoint = curve.GetEndPoint(0);
		XYZ endPoint2 = curve.GetEndPoint(1);
		XYZ xYZ = new XYZ(endPoint.X, endPoint.Y, 0.0);
		XYZ xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, 0.0);
		Line geometryObject_ = Line.CreateBound(xYZ, xYZ2);
		XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
		XYZ xYZ4 = xYZ;
		List<Tuple<Element, double>> list3 = new List<Tuple<Element, double>>();
		foreach (Element item5 in list2)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = item5.get_BoundingBox((View)null);
			if (boundingBoxXYZ3 == null)
			{
				continue;
			}
			double num3 = 0.5;
			if (boundingBoxXYZ3.Min.Z >= z2 + num3 || !(boundingBoxXYZ3.Max.Z > z - num3))
			{
				continue;
			}
			XYZ xYZ5 = XYZ.Zero;
			if (!(item5.Location is LocationPoint locationPoint))
			{
				if (!(item5.Location is LocationCurve locationCurve2))
				{
					XYZ xYZ6 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
					xYZ5 = new XYZ(xYZ6.X, xYZ6.Y, 0.0);
				}
				else
				{
					XYZ endPoint3 = locationCurve2.Curve.GetEndPoint(0);
					XYZ endPoint4 = locationCurve2.Curve.GetEndPoint(1);
					XYZ xYZ7 = new XYZ(endPoint3.X, endPoint3.Y, 0.0);
					XYZ xYZ8 = new XYZ(endPoint4.X, endPoint4.Y, 0.0);
					Line line = Line.CreateBound(xYZ7, xYZ8);
					bool flag = false;
					List<XYZ> list4 = geometryObject_.nHrnp71Eh1Q(line);
					if (list4 != null && list4.Count > 0)
					{
						xYZ5 = list4[0];
						flag = true;
					}
					if (!flag)
					{
						XYZ point = (xYZ + xYZ2) / 2.0;
						IntersectionResult intersectionResult = line.Project(point);
						xYZ5 = ((intersectionResult != null) ? intersectionResult.XYZPoint : ((xYZ7 + xYZ8) / 2.0));
					}
				}
			}
			else
			{
				xYZ5 = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, 0.0);
			}
			double item = (xYZ5 - xYZ4).DotProduct(xYZ3);
			double num4 = (xYZ5 - xYZ4).DotProduct(xYZ3);
			double num5 = (xYZ4 + xYZ3 * num4).DistanceTo(xYZ5);
			bool flag2 = false;
			if (item5.Category.Id.bqynAg4Pog4() != -2001320)
			{
				double num6 = 2.0;
				if (num5 < num6)
				{
					flag2 = true;
				}
			}
			else if (item5.Location is LocationCurve { Curve: Line { Direction: var direction } })
			{
				if (!(Math.Abs(new XYZ(direction.X, direction.Y, 0.0).Normalize().DotProduct(xYZ3)) > 0.866))
				{
					flag2 = true;
				}
				else if (num5 < 1.0)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				list3.Add(new Tuple<Element, double>(item5, item));
			}
		}
		double num7 = 1.0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		List<Tuple<Element, double>> list5 = list3.OrderBy((Tuple<Element, double> x) => x.Item2).ToList();
		double num8 = double.MaxValue;
		double num9 = double.MinValue;
		foreach (FamilyInstance item6 in list_0)
		{
			if (item6.Location is LocationCurve { Curve: Line curve3 })
			{
				XYZ xYZ9 = new XYZ(curve3.GetEndPoint(0).X, curve3.GetEndPoint(0).Y, 0.0);
				XYZ xYZ10 = new XYZ(curve3.GetEndPoint(1).X, curve3.GetEndPoint(1).Y, 0.0);
				double val = (xYZ9 - xYZ4).DotProduct(xYZ3);
				double val2 = (xYZ10 - xYZ4).DotProduct(xYZ3);
				num8 = Math.Min(num8, Math.Min(val, val2));
				num9 = Math.Max(num9, Math.Max(val, val2));
			}
		}
		if (list_0.Count > 0)
		{
			list_0.Max((FamilyInstance b) => GetBeamHeight(b));
		}
		for (int num10 = 0; num10 < list5.Count; num10++)
		{
			if (hashSet.Contains(list5[num10].Item1.Id))
			{
				continue;
			}
			List<Tuple<Element, double>> list6 = new List<Tuple<Element, double>>();
			list6.Add(list5[num10]);
			hashSet.Add(list5[num10].Item1.Id);
			for (int num11 = num10 + 1; num11 < list5.Count && !(Math.Abs(list5[num11].Item2 - list5[num10].Item2) >= num7); num11++)
			{
				list6.Add(list5[num11]);
				hashSet.Add(list5[num11].Item1.Id);
			}
			double num12 = list6.Average((Tuple<Element, double> x) => x.Item2);
			bool flag3 = num12 < num8 + 1.0;
			bool flag4 = num12 > num9 - 1.0;
			Tuple<Element, double> tuple = null;
			if (!(flag3 | flag4))
			{
				tuple = list6.OrderBy((Tuple<Element, double> x) =>
				{
					Element item2 = x.Item1;
					if (item2.Category != null)
					{
						switch (item2.Category.Id.bqynAg4Pog4())
						{
						case -2001330:
						case -2000100:
							return 1;
						case -2000011:
							return 0;
						}
					}
					return 2;
				}).ThenByDescending((Tuple<Element, double> x) => GetBeamHeight(x.Item1)).FirstOrDefault();
			}
			else
			{
				Tuple<Element, double> tuple2 = (from x in list6.Where((Tuple<Element, double> x) =>
					{
						Element item2 = x.Item1;
						if (item2.Category == null)
						{
							return false;
						}
						int num13 = item2.Category.Id.bqynAg4Pog4();
						return num13 == -2001330 || num13 == -2000100 || num13 == -2000011;
					})
					orderby (x.Item1.Category.Id.bqynAg4Pog4() != -2000011) ? 1 : 0
					select x).FirstOrDefault();
				if (tuple2 == null)
				{
					List<Tuple<Element, double>> source = list6.OrderBy((Tuple<Element, double> x) => x.Item2).ToList();
					tuple = ((!flag3) ? source.First() : source.Last());
				}
				else
				{
					tuple = tuple2;
				}
			}
			if (tuple != null)
			{
				list_1.Add(tuple.Item1);
			}
			num10 += list6.Count - 1;
		}
	}

	private double GetBeamHeight(Element e)
	{
		if (e.Category != null && e.Category.Id.bqynAg4Pog4() == -2000011)
		{
			if (e is Wall { Location: LocationCurve location })
			{
				return location.Curve.Length.swCnd3aqcXu();
			}
			Parameter parameter = e.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH) ?? e.LookupParameter("Length") ?? e.LookupParameter("h") ?? e.LookupParameter("H");
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble().swCnd3aqcXu();
			}
			BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
				double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
				return Math.Max(val, val2);
			}
		}
		Category category = e.Category;
		if (category == null || category.Id.bqynAg4Pog4() != -2001330)
		{
			Category category2 = e.Category;
			if (category2 == null || category2.Id.bqynAg4Pog4() != -2000100)
			{
				Category category3 = e.Category;
				if (category3 == null || category3.Id.bqynAg4Pog4() != -2000011)
				{
					string[] array = new string[6] { "h", "H", "Depth", "Height", "Chiều cao", "h Chiều cao" };
					string[] array2 = array;
					foreach (string name in array2)
					{
						Parameter parameter2 = e.LookupParameter(name);
						if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
						{
							double num = parameter2.AsDouble().swCnd3aqcXu();
							if (num > 1.0)
							{
								return num;
							}
						}
					}
					if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
					{
						array2 = array;
						foreach (string name2 in array2)
						{
							Parameter parameter3 = elementType.LookupParameter(name2);
							if (parameter3 != null && parameter3.StorageType == StorageType.Double && parameter3.HasValue)
							{
								double num2 = parameter3.AsDouble().swCnd3aqcXu();
								if (num2 > 1.0)
								{
									return num2;
								}
							}
						}
					}
					BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						double num3 = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z).swCnd3aqcXu();
						if (num3 > 1.0)
						{
							return num3;
						}
					}
					return 0.0;
				}
			}
		}
		return 0.0;
	}

	private double GetBeamWidth(Element e)
	{
		if (e.Category != null && e.Category.Id.bqynAg4Pog4() == -2000011)
		{
			if (e is Wall wall)
			{
				return wall.Width.swCnd3aqcXu();
			}
			Parameter parameter = e.LookupParameter("Width") ?? e.LookupParameter("Thickness") ?? e.LookupParameter("b") ?? e.LookupParameter("B");
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble().swCnd3aqcXu();
			}
			BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
				double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
				return Math.Min(val, val2);
			}
		}
		string[] array = new string[6] { "b", "B", "Width", "Breadth", "Bề rộng", "b Bề rộng" };
		string[] array2 = array;
		foreach (string name in array2)
		{
			Parameter parameter2 = e.LookupParameter(name);
			if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
			{
				double num = parameter2.AsDouble().swCnd3aqcXu();
				if (num > 1.0)
				{
					return num;
				}
			}
		}
		if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
		{
			array2 = array;
			foreach (string name2 in array2)
			{
				Parameter parameter3 = elementType.LookupParameter(name2);
				if (parameter3 != null && parameter3.StorageType == StorageType.Double && parameter3.HasValue)
				{
					double num2 = parameter3.AsDouble().swCnd3aqcXu();
					if (num2 > 1.0)
					{
						return num2;
					}
				}
			}
		}
		BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)null);
		if (boundingBoxXYZ2 != null)
		{
			double val3 = (boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X).swCnd3aqcXu();
			double val4 = (boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y).swCnd3aqcXu();
			return Math.Min(val3, val4);
		}
		return 0.0;
	}

	private (double, double) ggdUvlQacjS(Element element_0, XYZ xyz_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		if (!(element_0 is Wall wall))
		{
			Parameter parameter = element_0.LookupParameter("Width") ?? element_0.LookupParameter("Thickness") ?? element_0.LookupParameter("b") ?? element_0.LookupParameter("B");
			if (parameter != null && parameter.HasValue)
			{
				num = parameter.AsDouble().swCnd3aqcXu();
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH) ?? element_0.LookupParameter("Length") ?? element_0.LookupParameter("h") ?? element_0.LookupParameter("H");
			if (parameter2 != null && parameter2.HasValue)
			{
				num2 = parameter2.AsDouble().swCnd3aqcXu();
			}
			if (!(num > 0.0) || num2 <= 0.0)
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
					if (!xYZ.IsZeroLength())
					{
						xYZ = xYZ.Normalize();
					}
					XYZ source = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
					List<XYZ> list = new List<XYZ>
					{
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
					};
					double num3 = double.MaxValue;
					double num4 = double.MinValue;
					double num5 = double.MaxValue;
					double num6 = double.MinValue;
					foreach (XYZ item in list)
					{
						XYZ xYZ2 = new XYZ(item.X, item.Y, 0.0);
						double num7 = xYZ2.DotProduct(xYZ);
						double num8 = xYZ2.DotProduct(source);
						if (!(num7 >= num3))
						{
							num3 = num7;
						}
						if (!(num7 <= num4))
						{
							num4 = num7;
						}
						if (!(num8 >= num5))
						{
							num5 = num8;
						}
						if (num8 > num6)
						{
							num6 = num8;
						}
					}
					double val = (num4 - num3).swCnd3aqcXu();
					double val2 = (num6 - num5).swCnd3aqcXu();
					num = Math.Min(val, val2);
					num2 = Math.Max(val, val2);
				}
			}
		}
		else
		{
			num = wall.Width.swCnd3aqcXu();
			if (!(wall.Location is LocationCurve locationCurve))
			{
				Parameter parameter3 = ((Element)wall).get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
				if (parameter3 != null && parameter3.HasValue)
				{
					num2 = parameter3.AsDouble().swCnd3aqcXu();
				}
			}
			else
			{
				num2 = locationCurve.Curve.Length.swCnd3aqcXu();
			}
		}
		if (!(num > 0.0))
		{
			num = 400.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 2000.0;
		}
		XYZ basisX = XYZ.BasisX;
		if (!(element_0.Location is LocationCurve locationCurve2) || !(locationCurve2.Curve != null))
		{
			BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null)
			{
				basisX = new XYZ(0.0 - xyz_0.Y, xyz_0.X, 0.0).Normalize();
			}
			else
			{
				double num9 = boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X;
				double num10 = boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y;
				basisX = ((!(num9 <= num10)) ? XYZ.BasisX : XYZ.BasisY);
			}
		}
		else
		{
			XYZ endPoint = locationCurve2.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve2.Curve.GetEndPoint(1);
			basisX = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
			if (!basisX.IsZeroLength())
			{
				basisX = basisX.Normalize();
			}
		}
		XYZ xYZ3 = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		if (!xYZ3.IsZeroLength())
		{
			xYZ3 = xYZ3.Normalize();
		}
		if (Math.Abs(basisX.DotProduct(xYZ3)) <= 0.707)
		{
			return (num, num2);
		}
		return (num2, num);
	}

	private bool XsoUvMeRKn4(Element element_0)
	{
		if (element_0.Location is LocationCurve { Curve: Line curve } && Math.Abs(curve.GetEndPoint(0).Z - curve.GetEndPoint(1).Z) > 0.01)
		{
			return true;
		}
		double num = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.AsDouble() ?? 0.0;
		double num2 = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.AsDouble() ?? 0.0;
		if (Math.Abs(num - num2) <= 0.01)
		{
			return false;
		}
		return true;
	}

	private bool LIHUv9yWWds(Element element_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element_1.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null || boundingBoxXYZ2 == null)
		{
			return false;
		}
		double num = 0.5;
		bool num2 = !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X + num) && boundingBoxXYZ.Max.X >= boundingBoxXYZ2.Min.X - num;
		bool flag = !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y + num) && boundingBoxXYZ.Max.Y >= boundingBoxXYZ2.Min.Y - num;
		bool flag2 = !(boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z + num) && boundingBoxXYZ.Max.Z >= boundingBoxXYZ2.Min.Z - num;
		return num2 & flag & flag2;
	}

	public BeamDetailingModelV2 DDSUvxLaby0(Document document_0, List<FamilyInstance> list_0, List<Element> list_1)
	{
		Line vrBPV02FkpY;
		XYZ mK3PV22vYc9;
		XYZ endPoint;
		double num;
		double num5;
		BeamDetailingModelV2 beamDetailingModelV22;
		object obj;
		if (list_0.Count != 0)
		{
			FamilyInstance familyInstance = list_0.First();
			Curve curve = (familyInstance.Location as LocationCurve)?.Curve;
			vrBPV02FkpY = curve as Line;
			if ((object)vrBPV02FkpY != null)
			{
				mK3PV22vYc9 = vrBPV02FkpY.Direction;
				if (!(mK3PV22vYc9.X >= -0.001) || (Math.Abs(mK3PV22vYc9.X) < 0.001 && mK3PV22vYc9.Y < -0.001))
				{
					mK3PV22vYc9 = -mK3PV22vYc9;
				}
				endPoint = vrBPV02FkpY.GetEndPoint(0);
				num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (FamilyInstance item in list_0)
				{
					Curve curve2 = (item.Location as LocationCurve).Curve;
					double num3 = (curve2.GetEndPoint(0) - endPoint).DotProduct(mK3PV22vYc9);
					double num4 = (curve2.GetEndPoint(1) - endPoint).DotProduct(mK3PV22vYc9);
					if (!(num3 >= num))
					{
						num = num3;
					}
					if (!(num3 <= num2))
					{
						num2 = num3;
					}
					if (!(num4 >= num))
					{
						num = num4;
					}
					if (num4 > num2)
					{
						num2 = num4;
					}
				}
				endPoint += mK3PV22vYc9 * num;
				num5 = num2 - num;
				beamDetailingModelV22 = new BeamDetailingModelV2
				{
					HostElement = familyInstance
				};
				Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_018b;
					}
				}
				else
				{
					obj = null;
				}
				obj = "Chain";
				goto IL_018b;
			}
			return null;
		}
		return null;
		IL_018b:
		beamDetailingModelV22.HostMark = (string)obj;
		beamDetailingModelV22.BeamWidth = 0.0;
		beamDetailingModelV22.BeamHeight = 0.0;
		beamDetailingModelV22.Spans = new List<BeamSpanModelV2>();
		BeamDetailingModelV2 beamDetailingModelV23 = beamDetailingModelV22;
		List<lJF4OSZzaW7YTTbRJ6U7> list = new List<lJF4OSZzaW7YTTbRJ6U7>();
		XYZ xYZ = new XYZ(mK3PV22vYc9.X, mK3PV22vYc9.Y, 0.0);
		double length = xYZ.GetLength();
		XYZ xYZ2 = xYZ.Normalize();
		XYZ xYZ3 = new XYZ(endPoint.X, endPoint.Y, 0.0);
		double VXrPVQDMLet = list_0.Max((FamilyInstance b) => GetBeamHeight(b));
		double pyJPV6m4YD7 = list_0.Max((FamilyInstance b) => GetBeamWidth(b));
		List<(double, double, double, double)> RpHPVwBTUrY = new List<(double, double, double, double)>();
		foreach (FamilyInstance item2 in list_0)
		{
			Curve curve3 = (item2.Location as LocationCurve).Curve;
			double val = (curve3.GetEndPoint(0) - endPoint).DotProduct(mK3PV22vYc9);
			double val2 = (curve3.GetEndPoint(1) - endPoint).DotProduct(mK3PV22vYc9);
			double beamHeight = GetBeamHeight(item2);
			double beamWidth = GetBeamWidth(item2);
			RpHPVwBTUrY.Add((Math.Min(val, val2), Math.Max(val, val2), beamHeight, beamWidth));
		}
		Func<double, (double, double)> func = (double paramFeet) =>
		{
			(double, double, double, double) tuple3 = RpHPVwBTUrY.FirstOrDefault(((double Start, double End, double Height, double Width) s) => !(paramFeet < s.Start - 0.1) && paramFeet <= s.End + 0.1);
			(double, double, double, double) tuple4 = tuple3;
			if (tuple4.Item1 != 0.0 || tuple4.Item2 != 0.0 || tuple4.Item3 != 0.0 || tuple4.Item4 != 0.0)
			{
				return (tuple3.Item3, tuple3.Item4);
			}
			if (RpHPVwBTUrY.Count <= 0)
			{
				return (VXrPVQDMLet, pyJPV6m4YD7);
			}
			(double, double, double, double) tuple5 = RpHPVwBTUrY.OrderBy(((double Start, double End, double Height, double Width) s) => Math.Min(Math.Abs(s.Start - paramFeet), Math.Abs(s.End - paramFeet))).First();
			return (tuple5.Item3, tuple5.Item4);
		};
		List<lJF4OSZzaW7YTTbRJ6U7> KHRPVrk0jh5 = new List<lJF4OSZzaW7YTTbRJ6U7>();
		foreach (Element item3 in list_1)
		{
			BoundingBoxXYZ boundingBoxXYZ = item3.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num6 = double.MaxValue;
			double num7 = double.MinValue;
			foreach (XYZ item4 in niLUvmlCAIA(boundingBoxXYZ))
			{
				double num8 = (new XYZ(item4.X, item4.Y, 0.0) - xYZ3).DotProduct(xYZ2);
				double num9 = ((length <= 0.001) ? num8 : (num8 / length));
				if (!(num9 >= num6))
				{
					num6 = num9;
				}
				if (num9 > num7)
				{
					num7 = num9;
				}
			}
			double num10 = (num6 + num7) / 2.0;
			double num11;
			double num12;
			if (item3.Category == null || item3.Category.Id.bqynAg4Pog4() != -2000011)
			{
				num11 = GetBeamWidth(item3);
				num12 = GetBeamHeight(item3);
			}
			else
			{
				(num11, num12) = ggdUvlQacjS(item3, mK3PV22vYc9);
			}
			double num13;
			if (item3.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (item3.Category == null || item3.Category.Id.bqynAg4Pog4() != -2000011)
				{
					num13 = (num7 - num6).swCnd3aqcXu();
					if (!(num13 <= 4000.0))
					{
						num13 = 4000.0;
					}
					if (num13 > 0.0)
					{
						num11 = num13;
					}
				}
				else
				{
					num13 = num11;
				}
			}
			else
			{
				double num14 = 1.0;
				if (item3.Location is LocationCurve { Curve: Line curve4 })
				{
					XYZ source = new XYZ(curve4.Direction.X, curve4.Direction.Y, 0.0).Normalize();
					double num15 = Math.Abs(xYZ2.DotProduct(source));
					num14 = Math.Sqrt(1.0 - num15 * num15);
				}
				if (num14 < 0.3)
				{
					continue;
				}
				double num16 = ((num14 <= 0.05) ? num11 : (num11 / num14));
				num13 = ((length <= 0.001) ? num16 : (num16 / length));
			}
			if (num11 < 1.0)
			{
				num11 = num13;
			}
			double num17 = 0.1;
			if (num7 > -0.1 && num6 < num5 + num17)
			{
				double height = 0.0;
				bool flag = false;
				if (item3.Category.Id.bqynAg4Pog4() == -2001320)
				{
					height = num12;
					flag = true;
				}
				double width = ((!flag) ? num13 : num11);
				KHRPVrk0jh5.Add(new lJF4OSZzaW7YTTbRJ6U7
				{
					CenterParam = num10,
					CenterPoint = endPoint + mK3PV22vYc9 * num10,
					Width = width,
					SectionWidth = num11,
					Height = height,
					SectionHeight = num12,
					IsBeam = flag,
					Element = item3
				});
			}
		}
		KHRPVrk0jh5 = KHRPVrk0jh5.OrderBy((lJF4OSZzaW7YTTbRJ6U7 x) => x.CenterParam).ToList();
		double num18 = 0.0;
		lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U8 = null;
		foreach (lJF4OSZzaW7YTTbRJ6U7 item5 in KHRPVrk0jh5)
		{
			bool flag2 = false;
			if (item5.IsBeam && (!(item5.SectionHeight >= VXrPVQDMLet - 1.0) || item5.SectionWidth < pyJPV6m4YD7 - 1.0))
			{
				flag2 = true;
			}
			if (!flag2)
			{
				lJF4OSZzaW7YTTbRJ6U8 = item5;
				break;
			}
		}
		double TLxPVXW6JyE = 0.9842519685039369;
		if (lJF4OSZzaW7YTTbRJ6U8 != null)
		{
			double num19 = Math.Max(TLxPVXW6JyE, (lJF4OSZzaW7YTTbRJ6U8.Width / 2.0 + 150.0) / 304.8);
			if (Math.Abs(lJF4OSZzaW7YTTbRJ6U8.CenterParam) <= num19)
			{
				num18 = lJF4OSZzaW7YTTbRJ6U8.CenterParam;
			}
		}
		foreach (lJF4OSZzaW7YTTbRJ6U7 item6 in KHRPVrk0jh5)
		{
			bool flag3 = false;
			if (item6.IsBeam)
			{
				var (num20, num21) = func(item6.CenterParam);
				if (!(item6.SectionHeight >= num20 - 1.0) || item6.SectionWidth < num21 - 1.0)
				{
					flag3 = true;
				}
				if (!(item6.CenterParam >= 1.5) || item6.CenterParam > num5 - 1.5)
				{
					flag3 = false;
				}
			}
			if (!flag3)
			{
				list.Add(item6);
				continue;
			}
			FamilyInstance familyInstance2 = item6.Element as FamilyInstance;
			object obj2;
			object obj3;
			if (familyInstance2 != null)
			{
				obj2 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (obj2 != null)
				{
					obj3 = ((Parameter)obj2).AsString();
					if (obj3 != null)
					{
						goto IL_0874;
					}
					goto IL_08c9;
				}
			}
			else
			{
				obj2 = null;
			}
			obj3 = null;
			goto IL_08c9;
			IL_08c9:
			obj3 = "";
			goto IL_0874;
			IL_0874:
			string mark = (string)obj3;
			beamDetailingModelV23.SecondaryBeams.Add(new SecondaryBeamInfo
			{
				Element = familyInstance2,
				CenterParam = item6.CenterParam - num18,
				Width = item6.Width,
				Height = item6.SectionHeight,
				Mark = mark
			});
		}
		list = list.OrderBy((lJF4OSZzaW7YTTbRJ6U7 x) => x.CenterParam).ToList();
		if (list.Count > 1)
		{
			List<lJF4OSZzaW7YTTbRJ6U7> list2 = new List<lJF4OSZzaW7YTTbRJ6U7>();
			list2.Add(list[0]);
			for (int num22 = 1; num22 < list.Count; num22++)
			{
				lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U9 = list2.Last();
				lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U10 = list[num22];
				double num23 = (lJF4OSZzaW7YTTbRJ6U10.CenterParam - lJF4OSZzaW7YTTbRJ6U9.CenterParam) * 304.8;
				double num24 = lJF4OSZzaW7YTTbRJ6U9.Width / 2.0;
				double num25 = lJF4OSZzaW7YTTbRJ6U10.Width / 2.0;
				if (!(num23 >= 200.0) || !(num23 >= num24 + num25))
				{
					bool flag4 = !lJF4OSZzaW7YTTbRJ6U9.IsBeam;
					bool flag5;
					if (!(flag5 = !lJF4OSZzaW7YTTbRJ6U10.IsBeam) || flag4)
					{
						if (flag5 == flag4 && lJF4OSZzaW7YTTbRJ6U10.Width > lJF4OSZzaW7YTTbRJ6U9.Width)
						{
							list2[list2.Count - 1] = lJF4OSZzaW7YTTbRJ6U10;
						}
					}
					else
					{
						list2[list2.Count - 1] = lJF4OSZzaW7YTTbRJ6U10;
					}
				}
				else
				{
					list2.Add(lJF4OSZzaW7YTTbRJ6U10);
				}
			}
			list = list2;
		}
		List<lJF4OSZzaW7YTTbRJ6U7> list3 = new List<lJF4OSZzaW7YTTbRJ6U7>();
		Func<double, lJF4OSZzaW7YTTbRJ6U7> func2 = (double paramFeet) => KHRPVrk0jh5.FirstOrDefault((lJF4OSZzaW7YTTbRJ6U7 c) => c.IsBeam && Math.Abs(c.CenterParam - paramFeet) < Math.Max(TLxPVXW6JyE, (c.Width / 2.0 + 150.0) / 304.8));
		bool flag6 = true;
		if (list.Count > 0)
		{
			lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U11 = list[0];
			double num26 = Math.Abs(lJF4OSZzaW7YTTbRJ6U11.CenterParam);
			double num27 = Math.Max(TLxPVXW6JyE, (lJF4OSZzaW7YTTbRJ6U11.Width / 2.0 + 150.0) / 304.8);
			if (num26 <= num27)
			{
				flag6 = false;
			}
		}
		if (flag6)
		{
			lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U12 = func2(0.0);
			if (lJF4OSZzaW7YTTbRJ6U12 == null)
			{
				list3.Add(new lJF4OSZzaW7YTTbRJ6U7
				{
					CenterParam = 0.0,
					CenterPoint = endPoint,
					Width = 0.0,
					Height = 0.0,
					IsBeam = false
				});
			}
			else
			{
				list3.Add(new lJF4OSZzaW7YTTbRJ6U7
				{
					CenterParam = 0.0,
					CenterPoint = endPoint,
					Width = lJF4OSZzaW7YTTbRJ6U12.SectionWidth,
					Height = lJF4OSZzaW7YTTbRJ6U12.SectionHeight,
					SectionWidth = lJF4OSZzaW7YTTbRJ6U12.SectionWidth,
					SectionHeight = lJF4OSZzaW7YTTbRJ6U12.SectionHeight,
					IsBeam = true,
					Element = lJF4OSZzaW7YTTbRJ6U12.Element
				});
			}
		}
		list3.AddRange(list);
		bool flag7 = true;
		if (list.Count > 0)
		{
			lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U13 = list.Last();
			double num28 = Math.Abs(lJF4OSZzaW7YTTbRJ6U13.CenterParam - num5);
			double num29 = Math.Max(TLxPVXW6JyE, (lJF4OSZzaW7YTTbRJ6U13.Width / 2.0 + 150.0) / 304.8);
			if (num28 <= num29)
			{
				flag7 = false;
			}
		}
		if (flag7)
		{
			lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U14 = func2(num5);
			if (lJF4OSZzaW7YTTbRJ6U14 == null)
			{
				list3.Add(new lJF4OSZzaW7YTTbRJ6U7
				{
					CenterParam = num5,
					CenterPoint = endPoint + mK3PV22vYc9 * num5,
					Width = 0.0,
					Height = 0.0,
					IsBeam = false
				});
			}
			else
			{
				list3.Add(new lJF4OSZzaW7YTTbRJ6U7
				{
					CenterParam = num5,
					CenterPoint = endPoint + mK3PV22vYc9 * num5,
					Width = lJF4OSZzaW7YTTbRJ6U14.SectionWidth,
					Height = lJF4OSZzaW7YTTbRJ6U14.SectionHeight,
					SectionWidth = lJF4OSZzaW7YTTbRJ6U14.SectionWidth,
					SectionHeight = lJF4OSZzaW7YTTbRJ6U14.SectionHeight,
					IsBeam = true,
					Element = lJF4OSZzaW7YTTbRJ6U14.Element
				});
			}
		}
		list3 = list3.OrderBy((lJF4OSZzaW7YTTbRJ6U7 n) => n.CenterParam).ToList();
		int num30 = 0;
		for (int num31 = 0; num31 < list3.Count - 1; num31++)
		{
			lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U15 = list3[num31];
			lJF4OSZzaW7YTTbRJ6U7 lJF4OSZzaW7YTTbRJ6U16 = list3[num31 + 1];
			double num32 = (lJF4OSZzaW7YTTbRJ6U16.CenterParam - lJF4OSZzaW7YTTbRJ6U15.CenterParam) * 304.8;
			if (!(num32 >= 50.0))
			{
				continue;
			}
			BeamSpanModelV2 beamSpanModelV22 = new BeamSpanModelV2
			{
				Index = num30,
				StartPoint = lJF4OSZzaW7YTTbRJ6U15.CenterPoint,
				EndPoint = lJF4OSZzaW7YTTbRJ6U16.CenterPoint,
				Length = num32,
				LeftSupportWidth = lJF4OSZzaW7YTTbRJ6U15.Width,
				RightSupportWidth = lJF4OSZzaW7YTTbRJ6U16.Width,
				LeftSupportHeight = lJF4OSZzaW7YTTbRJ6U15.Height,
				RightSupportHeight = lJF4OSZzaW7YTTbRJ6U16.Height,
				LeftSupportSectionWidth = lJF4OSZzaW7YTTbRJ6U15.SectionWidth,
				RightSupportSectionWidth = lJF4OSZzaW7YTTbRJ6U16.SectionWidth,
				LeftSupportSectionHeight = lJF4OSZzaW7YTTbRJ6U15.SectionHeight,
				RightSupportSectionHeight = lJF4OSZzaW7YTTbRJ6U16.SectionHeight
			};
			double num33 = lJF4OSZzaW7YTTbRJ6U15.CenterParam + num;
			double num34 = lJF4OSZzaW7YTTbRJ6U16.CenterParam + num;
			List<FamilyInstance> list4 = new List<FamilyInstance>();
			foreach (FamilyInstance item7 in list_0)
			{
				Curve curve5 = (item7.Location as LocationCurve).Curve;
				double val3 = (curve5.GetEndPoint(0) - vrBPV02FkpY.GetEndPoint(0)).DotProduct(mK3PV22vYc9);
				double val4 = (curve5.GetEndPoint(1) - vrBPV02FkpY.GetEndPoint(0)).DotProduct(mK3PV22vYc9);
				double val5 = Math.Min(val3, val4);
				double val6 = Math.Max(val3, val4);
				double val7 = num33 + lJF4OSZzaW7YTTbRJ6U15.Width / 304.8 / 2.0;
				double val8 = num34 - lJF4OSZzaW7YTTbRJ6U16.Width / 304.8 / 2.0;
				if (Math.Max(0.0, Math.Min(val6, val8) - Math.Max(val5, val7)) > 0.1)
				{
					list4.Add(item7);
				}
			}
			list4 = list4.OrderBy((FamilyInstance b) =>
			{
				Curve curve9 = (b.Location as LocationCurve).Curve;
				return Math.Min((curve9.GetEndPoint(0) - vrBPV02FkpY.GetEndPoint(0)).DotProduct(mK3PV22vYc9), (curve9.GetEndPoint(1) - vrBPV02FkpY.GetEndPoint(0)).DotProduct(mK3PV22vYc9));
			}).ToList();
			if (list4.Count <= 0)
			{
				goto IL_102b;
			}
			beamSpanModelV22.BeamElement = list4[0];
			beamSpanModelV22.Width = GetBeamWidth(beamSpanModelV22.BeamElement);
			beamSpanModelV22.Height = GetBeamHeight(beamSpanModelV22.BeamElement);
			Parameter parameter2 = beamSpanModelV22.BeamElement.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj4;
			if (parameter2 != null)
			{
				obj4 = parameter2.AsString();
				if (obj4 != null)
				{
					goto IL_10eb;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "";
			goto IL_10eb;
			IL_102b:
			if (beamSpanModelV22.Height == 0.0)
			{
				beamSpanModelV22.Height = 400.0;
			}
			if (beamSpanModelV22.Width == 0.0)
			{
				beamSpanModelV22.Width = 220.0;
			}
			beamDetailingModelV23.Spans.Add(beamSpanModelV22);
			num30++;
			continue;
			IL_10eb:
			beamSpanModelV22.Mark = (string)obj4;
			if (list4.Count > 1)
			{
				beamSpanModelV22.AdditionalBeamElements = new List<Element>();
				beamSpanModelV22.VirtualSupports = new List<BeamSectionChangePointV2>();
				double widthBefore = beamSpanModelV22.Width;
				double heightBefore = beamSpanModelV22.Height;
				for (int num35 = 1; num35 < list4.Count; num35++)
				{
					FamilyInstance familyInstance3 = list4[num35 - 1];
					FamilyInstance familyInstance4 = list4[num35];
					beamSpanModelV22.AdditionalBeamElements.Add(familyInstance4);
					double beamWidth2 = GetBeamWidth(familyInstance4);
					double beamHeight2 = GetBeamHeight(familyInstance4);
					Curve curve6 = (familyInstance3.Location as LocationCurve).Curve;
					double num36 = Math.Max((curve6.GetEndPoint(0) - vrBPV02FkpY.GetEndPoint(0)).DotProduct(mK3PV22vYc9), (curve6.GetEndPoint(1) - vrBPV02FkpY.GetEndPoint(0)).DotProduct(mK3PV22vYc9));
					double distanceFromStart = (num36 - num33) * 304.8;
					XYZ xYZ4 = vrBPV02FkpY.GetEndPoint(0) + mK3PV22vYc9 * num36;
					if (familyInstance3.Location is LocationCurve { Curve: Line curve7 })
					{
						IntersectionResult intersectionResult = Line.CreateUnbound(curve7.Origin, curve7.Direction).Project(xYZ4);
						if (intersectionResult != null)
						{
							xYZ4 = intersectionResult.XYZPoint;
						}
					}
					beamSpanModelV22.VirtualSupports.Add(new BeamSectionChangePointV2
					{
						DistanceFromStart = distanceFromStart,
						Position = xYZ4,
						WidthBefore = widthBefore,
						HeightBefore = heightBefore,
						WidthAfter = beamWidth2,
						HeightAfter = beamHeight2,
						SupportWidth = 0.0
					});
					widthBefore = beamWidth2;
					heightBefore = beamHeight2;
				}
			}
			if (beamSpanModelV22.BeamElement.Location is LocationCurve { Curve: Line curve8 })
			{
				Line line = Line.CreateUnbound(curve8.Origin, curve8.Direction);
				IntersectionResult intersectionResult2 = line.Project(beamSpanModelV22.StartPoint);
				IntersectionResult intersectionResult3 = line.Project(beamSpanModelV22.EndPoint);
				if (intersectionResult2 != null)
				{
					beamSpanModelV22.StartPoint = intersectionResult2.XYZPoint;
				}
				if (intersectionResult3 != null)
				{
					beamSpanModelV22.EndPoint = intersectionResult3.XYZPoint;
				}
				beamSpanModelV22.Length = beamSpanModelV22.StartPoint.DistanceTo(beamSpanModelV22.EndPoint) * 304.8;
			}
			goto IL_102b;
		}
		if (beamDetailingModelV23.Spans.Count > 0)
		{
			beamDetailingModelV23.BeamHeight = beamDetailingModelV23.Spans[0].Height;
			beamDetailingModelV23.BeamWidth = beamDetailingModelV23.Spans[0].Width;
		}
		for (int num37 = 0; num37 < list3.Count; num37++)
		{
			beamDetailingModelV23.SupportLabels.Add((num37 + 1).ToString());
		}
		return beamDetailingModelV23;
	}

	private List<XYZ> niLUvmlCAIA(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		return new List<XYZ>
		{
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z)
		};
	}

	private List<List<FamilyInstance>> GroupConnectedBeams(Document doc, List<FamilyInstance> allBeams)
	{
		if (allBeams.Count != 0)
		{
			List<yQvuNhZzdKZvJg8bHGYY> list = new List<yQvuNhZzdKZvJg8bHGYY>();
			foreach (FamilyInstance allBeam in allBeams)
			{
				if (!(allBeam.Location is LocationCurve { Curve: Line curve }))
				{
					continue;
				}
				yQvuNhZzdKZvJg8bHGYY yQvuNhZzdKZvJg8bHGYY2 = new yQvuNhZzdKZvJg8bHGYY
				{
					Instance = allBeam,
					StartPoint = curve.GetEndPoint(0),
					EndPoint = curve.GetEndPoint(1),
					Width = GetBeamWidth(allBeam),
					Height = GetBeamHeight(allBeam)
				};
				Parameter parameter = ((Element)allBeam).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_00aa;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_00aa;
				IL_00aa:
				yQvuNhZzdKZvJg8bHGYY2.Mark = (string)obj;
				yQvuNhZzdKZvJg8bHGYY2.Direction = curve.Direction;
				yQvuNhZzdKZvJg8bHGYY2.Processed = false;
				list.Add(yQvuNhZzdKZvJg8bHGYY2);
			}
			List<List<FamilyInstance>> list2 = new List<List<FamilyInstance>>();
			{
				foreach (yQvuNhZzdKZvJg8bHGYY item in list)
				{
					if (item.Processed)
					{
						continue;
					}
					List<yQvuNhZzdKZvJg8bHGYY> list3 = new List<yQvuNhZzdKZvJg8bHGYY> { item };
					item.Processed = true;
					bool flag = true;
					while (flag)
					{
						flag = false;
						foreach (yQvuNhZzdKZvJg8bHGYY item2 in list)
						{
							if (item2.Processed || Math.Abs(item2.Direction.DotProduct(item.Direction)) < 0.95 || Math.Abs(item2.Width - item.Width) > 10.0)
							{
								continue;
							}
							double num = 0.08202099737532809;
							XYZ xYZ = new XYZ(item.Direction.X, item.Direction.Y, 0.0).Normalize();
							XYZ xYZ2 = new XYZ(item.StartPoint.X, item.StartPoint.Y, 0.0);
							XYZ xYZ3 = new XYZ(item2.StartPoint.X, item2.StartPoint.Y, 0.0);
							double num2 = (xYZ3 - xYZ2).DotProduct(xYZ);
							XYZ source = xYZ2 + xYZ * num2;
							if (xYZ3.DistanceTo(source) > num)
							{
								continue;
							}
							foreach (yQvuNhZzdKZvJg8bHGYY item3 in list3)
							{
								double length = (item2.StartPoint - item3.EndPoint).GetLength();
								double length2 = (item2.EndPoint - item3.StartPoint).GetLength();
								double length3 = (item2.StartPoint - item3.StartPoint).GetLength();
								double length4 = (item2.EndPoint - item3.EndPoint).GetLength();
								if (!(Math.Abs(item2.StartPoint.Z - item3.StartPoint.Z) >= 3.5) && (!(length >= 9.84251968503937) || length2 < 9.84251968503937 || length3 < 9.84251968503937 || length4 < 9.84251968503937))
								{
									list3.Add(item2);
									item2.Processed = true;
									flag = true;
									break;
								}
							}
						}
					}
					if (list3.Count > 1)
					{
						XYZ fyOPVcfdko8 = list3[0].Direction;
						XYZ KQIPVN0GHbA = list3[0].StartPoint;
						list3 = list3.OrderBy((yQvuNhZzdKZvJg8bHGYY b) => (b.StartPoint - KQIPVN0GHbA).DotProduct(fyOPVcfdko8)).ToList();
					}
					list2.Add(list3.Select((yQvuNhZzdKZvJg8bHGYY b) => b.Instance).ToList());
				}
				return list2;
			}
		}
		return new List<List<FamilyInstance>>();
	}

	private string CreateGroupName(List<FamilyInstance> beamChain)
	{
		List<string> list = (from b in beamChain
			select ((Element)b).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString() into m
			where !string.IsNullOrEmpty(m)
			select m).Distinct().ToList();
		if (list.Count != 0)
		{
			return string.Join(", ", list);
		}
		return $"Group {beamChain.Count} beams";
	}

	private string DetermineGroupDirection(List<FamilyInstance> beamChain)
	{
		if (beamChain.Count != 0)
		{
			if (!(beamChain[0].Location is LocationCurve { Curve: Line { Direction: var direction } }))
			{
				return "Other";
			}
			double num = Math.Abs(direction.X);
			double num2 = Math.Abs(direction.Y);
			if (num <= 0.9)
			{
				if (num2 <= 0.9)
				{
					return "Other";
				}
				return "Y";
			}
			return "X";
		}
		return "Other";
	}

	private string GetLevelName(Element element)
	{
		if (element == null)
		{
			return "Unknown";
		}
		if (!(element.LevelId != ElementId.InvalidElementId) || !(element.Document.GetElement(element.LevelId) is Level level))
		{
			BuiltInParameter[] array = new BuiltInParameter[4]
			{
				BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
				BuiltInParameter.SCHEDULE_LEVEL_PARAM,
				BuiltInParameter.INSTANCE_SCHEDULE_ONLY_LEVEL_PARAM,
				BuiltInParameter.FAMILY_BASE_LEVEL_PARAM
			};
			foreach (BuiltInParameter parameterId in array)
			{
				Parameter parameter = element.get_Parameter(parameterId);
				if (parameter == null || parameter.StorageType != StorageType.ElementId || !(parameter.AsElementId() != ElementId.InvalidElementId))
				{
					if (parameter != null && (parameter.StorageType == StorageType.String || parameter.StorageType == StorageType.Integer))
					{
						string text = parameter.AsValueString();
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
					}
				}
				else if (element.Document.GetElement(parameter.AsElementId()) is Level level2)
				{
					return level2.Name;
				}
			}
			return "Unknown";
		}
		return level.Name;
	}

	internal static bool y1Fv0vwbv2dDqSNnqBG6()
	{
		return kQN5c4wbb8SAli8STH6l == null;
	}
}
