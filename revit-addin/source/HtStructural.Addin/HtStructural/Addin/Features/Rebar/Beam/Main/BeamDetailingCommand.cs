using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;
using Wall = Autodesk.Revit.DB.Wall;

[RibbonCommandAttribute(Name = "BeamDetailing", Text = "Vẽ Thép Dầm", Tooltip = "Bố trí thép dầm chi tiết (Dọc/Đai/Giá) với giao diện trực quan", Panel = "Rebar", Order = 13)]
[Transaction(TransactionMode.Manual)]
public class BeamDetailingCommand : IExternalCommand
{
	private class njHhXBZFvxd9Vt0ok9bZ
	{
		[CompilerGenerated]
		private double cNgZFBIQr7B;

		[CompilerGenerated]
		private XYZ RjEZFG9ps87;

		[CompilerGenerated]
		private double lA4ZFhWBZbh;

		[CompilerGenerated]
		private double v4BZFwVD2ro;

		[CompilerGenerated]
		private double M1ZZFQVCZkT;

		[CompilerGenerated]
		private double ghvZF6neYek;

		[CompilerGenerated]
		private bool VN6ZFrujdlP;

		[CompilerGenerated]
		private Element beuZFXRxgIZ;

		[CompilerGenerated]
		private BeamDetailSupportType b4KZF0A9ZHe;

		[CompilerGenerated]
		private double V7OZF2HwwIN;

		[CompilerGenerated]
		private double TxTZFfKlKk9;

		internal static object IJ9rYvXEBEC8oSjRbNvB;

		public double CenterParam
		{
			[CompilerGenerated]
			get
			{
				return cNgZFBIQr7B;
			}
			[CompilerGenerated]
			set
			{
				cNgZFBIQr7B = value;
			}
		}

		public XYZ CenterPoint
		{
			[CompilerGenerated]
			get
			{
				return RjEZFG9ps87;
			}
			[CompilerGenerated]
			set
			{
				RjEZFG9ps87 = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return lA4ZFhWBZbh;
			}
			[CompilerGenerated]
			set
			{
				lA4ZFhWBZbh = value;
			}
		}

		public double SectionWidth
		{
			[CompilerGenerated]
			get
			{
				return v4BZFwVD2ro;
			}
			[CompilerGenerated]
			set
			{
				v4BZFwVD2ro = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return M1ZZFQVCZkT;
			}
			[CompilerGenerated]
			set
			{
				M1ZZFQVCZkT = value;
			}
		}

		public double SectionHeight
		{
			[CompilerGenerated]
			get
			{
				return ghvZF6neYek;
			}
			[CompilerGenerated]
			set
			{
				ghvZF6neYek = value;
			}
		}

		public bool IsBeam
		{
			[CompilerGenerated]
			get
			{
				return VN6ZFrujdlP;
			}
			[CompilerGenerated]
			set
			{
				VN6ZFrujdlP = value;
			}
		}

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return beuZFXRxgIZ;
			}
			[CompilerGenerated]
			set
			{
				beuZFXRxgIZ = value;
			}
		}

		public BeamDetailSupportType SupportType
		{
			[CompilerGenerated]
			get
			{
				return b4KZF0A9ZHe;
			}
			[CompilerGenerated]
			set
			{
				b4KZF0A9ZHe = value;
			}
		}

		public double TopColumnWidth
		{
			[CompilerGenerated]
			get
			{
				return V7OZF2HwwIN;
			}
			[CompilerGenerated]
			set
			{
				V7OZF2HwwIN = value;
			}
		}

		public double TopColumnOffset
		{
			[CompilerGenerated]
			get
			{
				return TxTZFfKlKk9;
			}
			[CompilerGenerated]
			set
			{
				TxTZFfKlKk9 = value;
			}
		}

		internal static bool hgdGFfXEGddQrVKn3PJB()
		{
			return IJ9rYvXEBEC8oSjRbNvB == null;
		}
	}

	private class qi9a3HZFI0UGL6AyjIGh
	{
		[CompilerGenerated]
		private FamilyInstance Ox3ZFy1KgtX;

		[CompilerGenerated]
		private XYZ EQPZFSFqiSF;

		[CompilerGenerated]
		private XYZ nLvZFWi22R5;

		[CompilerGenerated]
		private double kypZF8YbCeJ;

		[CompilerGenerated]
		private double hf5ZF5u35xN;

		[CompilerGenerated]
		private string ztPZFuIAkm7;

		[CompilerGenerated]
		private XYZ o1sZF1U2YXW;

		[CompilerGenerated]
		private bool heKZF7cmH6d;

		private static object LfSK1yXEw55kWesg7p7Z;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return Ox3ZFy1KgtX;
			}
			[CompilerGenerated]
			set
			{
				Ox3ZFy1KgtX = value;
			}
		}

		public XYZ StartPoint
		{
			[CompilerGenerated]
			get
			{
				return EQPZFSFqiSF;
			}
			[CompilerGenerated]
			set
			{
				EQPZFSFqiSF = value;
			}
		}

		public XYZ EndPoint
		{
			[CompilerGenerated]
			get
			{
				return nLvZFWi22R5;
			}
			[CompilerGenerated]
			set
			{
				nLvZFWi22R5 = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return kypZF8YbCeJ;
			}
			[CompilerGenerated]
			set
			{
				kypZF8YbCeJ = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return hf5ZF5u35xN;
			}
			[CompilerGenerated]
			set
			{
				hf5ZF5u35xN = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return ztPZFuIAkm7;
			}
			[CompilerGenerated]
			set
			{
				ztPZFuIAkm7 = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return o1sZF1U2YXW;
			}
			[CompilerGenerated]
			set
			{
				o1sZF1U2YXW = value;
			}
		}

		public bool Processed
		{
			[CompilerGenerated]
			get
			{
				return heKZF7cmH6d;
			}
			[CompilerGenerated]
			set
			{
				heKZF7cmH6d = value;
			}
		}

		internal static bool xfNAsLXEQOG85k6N4UHD()
		{
			return LfSK1yXEw55kWesg7p7Z == null;
		}
	}

	private class nCP92aZFOqZY6vugJseX : ISelectionFilter
	{
		private static object cS2IaJXEr2lNU0DMnIcm;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is Group))
			{
				if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001320)
				{
					return false;
				}
				return !T3VUZbbsgom(element_0);
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool UQGAEAXEXV9WKcqFxnEK()
		{
			return cS2IaJXEr2lNU0DMnIcm == null;
		}
	}

	private class eEdlfQZFqAO5PNj2Qjbx : ISelectionFilter
	{
		internal static object VGTvuHXE2Ch1iTnbIMhM;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null || T3VUZbbsgom(element_0))
			{
				return false;
			}
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001330 || num == -2000100 || num == -2000011)
			{
				return true;
			}
			return num == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool o6RUYkXEfldr2vQ7GCRD()
		{
			return VGTvuHXE2Ch1iTnbIMhM == null;
		}
	}

	private readonly Dictionary<long, BoundingBoxXYZ> tYGUZQqEcaq = new Dictionary<long, BoundingBoxXYZ>();

	private readonly Dictionary<long, bool> qlcUZ6HfQpr = new Dictionary<long, bool>();

	private List<Opening> QCEUZrOdKE1;

	private readonly Dictionary<long, List<XYZ>> TaSUZXpmcQp = new Dictionary<long, List<XYZ>>();

	private List<FamilyInstance> vrhUZ0A6EeZ;

	private readonly Dictionary<long, List<XYZ>> WcaUZ2ts7QH = new Dictionary<long, List<XYZ>>();

	private static object hQC7PFwZdYDRnis93m2F;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document hkWZYwdwkl5 = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				List<FamilyInstance> list = BeamChainGroupingHelper.caBsUc2UoZu(hkWZYwdwkl5, activeUIDocument.Selection.GetElementIds());
				int num;
				if (list.Count <= 0)
				{
					num = 0;
				}
				else
				{
					Application current = Application.Current;
					num = ((current != null && current.Windows.OfType<Window>().Any((Window w) => w != null && w.IsVisible && (w.Title ?? "").IndexOf("RevitTestRunner", StringComparison.OrdinalIgnoreCase) >= 0)) ? 1 : 0);
				}
				SupportScanOptionsWindow supportScanOptionsWindow = new SupportScanOptionsWindow();
				WindowOwnerHelper.SetRevitOwner(supportScanOptionsWindow, application);
				bool? flag = ((num == 0) ? supportScanOptionsWindow.ShowDialog() : new bool?(true));
				if (num == 0 && (flag != true || !supportScanOptionsWindow.IsConfirmed))
				{
					return Result.Cancelled;
				}
				SupportScanOptions options = supportScanOptionsWindow.Options;
				bool onlyActiveView = options.OnlyActiveView;
				IList<Reference> source;
				try
				{
					IList<Reference> list3;
					if (list.Count > 0)
					{
						IList<Reference> list2 = list.Select((FamilyInstance b) => new Reference(b)).ToList();
						list3 = list2;
					}
					else
					{
						list3 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new nCP92aZFOqZY6vugJseX(), "Chọn các Dầm cần vẽ thép (có thể chọn nhiều vị trí)");
					}
					source = list3;
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				List<FamilyInstance> list4 = BeamChainGroupingHelper.caBsUc2UoZu(hkWZYwdwkl5, from r in source
					where r != null
					select r.ElementId);
				if (list4.Count != 0)
				{
					Stopwatch A52ZYX1ONuo = Stopwatch.StartNew();
					List<List<FamilyInstance>> list5 = GroupConnectedBeams(hkWZYwdwkl5, list4);
					List<List<BeamChainGroupingHelper.TXPEIX3UQL4cYVHfYAUw>> list6 = BeamChainGroupingHelper.x98sUJhKUlw(hkWZYwdwkl5, list4, GetBeamWidth, GetBeamHeight);
					if (list5.Count != 0 || list6.Count != 0)
					{
						BeamDetailingModel beamDetailingModel = new BeamDetailingModel();
						int num2 = 0;
						foreach (List<FamilyInstance> item in list5)
						{
							if (item.Count == 0 || !(item[0].Location is LocationCurve { Curve: Line curve }))
							{
								continue;
							}
							XYZ DscZY1XUDDT = curve.Direction;
							XYZ n1pZYuZxu0b = curve.GetEndPoint(0);
							List<FamilyInstance> list7 = item.OrderBy((FamilyInstance b) => ((b.Location as LocationCurve).Curve.GetEndPoint(0) - n1pZYuZxu0b).DotProduct(DscZY1XUDDT)).ToList();
							IGSUZ9Kih4d(hkWZYwdwkl5, list7, onlyActiveView, out var list_, out var _, options);
							BeamDetailingModel beamDetailingModel2 = tBoUZRJQmcf(hkWZYwdwkl5, list7, list_);
							if (beamDetailingModel2 != null && beamDetailingModel2.Spans.Count != 0)
							{
								FamilyInstance familyInstance = list7.FirstOrDefault();
								string levelName = GetLevelName(familyInstance);
								BeamGroupModel beamGroupModel = new BeamGroupModel
								{
									Index = num2,
									Name = CreateGroupName(list7),
									Direction = DetermineGroupDirection(list7),
									BeamWidth = beamDetailingModel2.BeamWidth,
									BeamHeight = beamDetailingModel2.BeamHeight,
									Cover = beamDetailingModel2.Cover,
									LevelName = levelName,
									Spans = beamDetailingModel2.Spans,
									SupportLabels = beamDetailingModel2.SupportLabels,
									RebarSets = beamDetailingModel2.RebarSets,
									StructuralStirrupList = beamDetailingModel2.StructuralStirrupList,
									SecondaryBeams = beamDetailingModel2.SecondaryBeams,
									HostElement = familyInstance,
									BeamElementIds = list7.Select((FamilyInstance b) => b.Id).ToList()
								};
								beamGroupModel.puenbgQ8S64();
								beamDetailingModel.BeamGroups.Add(beamGroupModel);
								num2++;
							}
						}
						foreach (List<BeamChainGroupingHelper.TXPEIX3UQL4cYVHfYAUw> item2 in list6)
						{
							BeamGroupModel beamGroupModel2 = BeamChainGroupingHelper.mWasUw7Fcpo(hkWZYwdwkl5, item2, onlyActiveView, options, num2, GetBeamWidth, GetBeamHeight, GetLevelName);
							if (beamGroupModel2 != null && beamGroupModel2.Spans.Count != 0)
							{
								beamDetailingModel.BeamGroups.Add(beamGroupModel2);
								num2++;
							}
						}
						if (beamDetailingModel.BeamGroups.Count > 0)
						{
							BeamNaturalStringComparer A6yZYOVXyZV = new BeamNaturalStringComparer();
							List<BeamGroupModel> list8 = (from g in beamDetailingModel.BeamGroups
								group g by g.LevelName ?? "Unknown").SelectMany((IGrouping<string, BeamGroupModel> grp) => grp.OrderBy((BeamGroupModel g) => g.Name, A6yZYOVXyZV)).ToList();
							beamDetailingModel.BeamGroups.Clear();
							for (int num3 = 0; num3 < list8.Count; num3++)
							{
								BeamGroupModel beamGroupModel3 = list8[num3];
								beamGroupModel3.Index = num3;
								beamDetailingModel.BeamGroups.Add(beamGroupModel3);
							}
						}
						if (beamDetailingModel.BeamGroups.Count != 0)
						{
							BeamGroupModel beamGroupModel4 = beamDetailingModel.BeamGroups[0];
							beamDetailingModel.Spans = beamGroupModel4.Spans;
							beamDetailingModel.BeamWidth = beamGroupModel4.BeamWidth;
							beamDetailingModel.BeamHeight = beamGroupModel4.BeamHeight;
							beamDetailingModel.Cover = beamGroupModel4.Cover;
							beamDetailingModel.SupportLabels = beamGroupModel4.SupportLabels;
							beamDetailingModel.RebarSets = beamGroupModel4.RebarSets;
							beamDetailingModel.StructuralStirrupList = beamGroupModel4.StructuralStirrupList;
							beamDetailingModel.SecondaryBeams = beamGroupModel4.SecondaryBeams;
							beamDetailingModel.HostElement = beamGroupModel4.HostElement;
							beamDetailingModel.HostMark = beamGroupModel4.Name;
							long AI4ZYIlO7jm = A52ZYX1ONuo.ElapsedMilliseconds;
							BeamDetailingViewModel zyoZY0tjZn3 = new BeamDetailingViewModel(activeUIDocument, hkWZYwdwkl5, beamDetailingModel);
							long rlSZYyJEPjY = A52ZYX1ONuo.ElapsedMilliseconds;
							BeamDetailingWindow ubvZYWDRQa7 = new BeamDetailingWindow();
							long x3UZYStT1KG = A52ZYX1ONuo.ElapsedMilliseconds;
							int RDrZY2Hq2vw = list4.Count;
							int NhoZYf4cZTX = beamDetailingModel.BeamGroups.Count;
							ubvZYWDRQa7.ContentRendered += (object? sender, EventArgs e) =>
							{
								long elapsedMilliseconds = A52ZYX1ONuo.ElapsedMilliseconds;
								zyoZY0tjZn3.vVEsAU9YuSf("ContentRendered (hien thi xong)");
								BaseWindow.Tn1lopAXmh = null;
								BeamDetailingViewModel.KUusACYYbeJ($"===== {DateTime.Now:yyyy-MM-dd HH:mm:ss} | {RDrZY2Hq2vw} dam, {NhoZYf4cZTX} nhom =====\r\n  Quet goi + phan tich hinh hoc : {AI4ZYIlO7jm} ms\r\n  Khoi tao ViewModel            : {rlSZYyJEPjY - AI4ZYIlO7jm} ms\r\n" + zyoZY0tjZn3.PerfTrace + $"  Tao Window (XAML)             : {x3UZYStT1KG - rlSZYyJEPjY} ms\r\n" + $"  Show -> ve xong lan dau       : {elapsedMilliseconds - x3UZYStT1KG} ms\r\n" + $"  TONG (tu luc chon dam xong)   : {elapsedMilliseconds} ms\r\n");
							};
							ubvZYWDRQa7.DataContext = zyoZY0tjZn3;
							WindowOwnerHelper.SetRevitOwner(ubvZYWDRQa7, application);
							activeUIDocument.Selection.SetElementIds(new List<ElementId>());
							EventHandler Xm0ZY8eKp3o = null;
							Xm0ZY8eKp3o = (object? sender, EventArgs e) =>
							{
								ubvZYWDRQa7.LayoutUpdated -= Xm0ZY8eKp3o;
								zyoZY0tjZn3.vVEsAU9YuSf("Layout lan dau xong");
							};
							ubvZYWDRQa7.LayoutUpdated += Xm0ZY8eKp3o;
							BaseWindow.Tn1lopAXmh = zyoZY0tjZn3.vVEsAU9YuSf;
							zyoZY0tjZn3.vVEsAU9YuSf("Goi window.Show()");
							ubvZYWDRQa7.Show();
							zyoZY0tjZn3.vVEsAU9YuSf("window.Show() tra ve");
							((DispatcherObject)ubvZYWDRQa7).Dispatcher.BeginInvoke((DispatcherPriority)10, (Delegate)(Action)(() =>
							{
								zyoZY0tjZn3.vVEsAU9YuSf("Revit tra quyen UI (sau Execute)");
							}));
							return Result.Succeeded;
						}
						TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAnalyzeBeamSpan);
						return Result.Failed;
					}
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAnalyzeBeamGroup);
					return Result.Failed;
				}
				return Result.Failed;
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

	public void IGSUZ9Kih4d(Document document_0, List<FamilyInstance> list_2, bool bool_0, out List<Element> list_3, out List<SecondaryBeamInfo> list_4, SupportScanOptions supportScanOptions_0 = null)
	{
		list_3 = new List<Element>();
		list_4 = new List<SecondaryBeamInfo>();
		if (supportScanOptions_0 == null)
		{
			supportScanOptions_0 = SupportScanOptionsWindow.ScnsG0y4uj3();
		}
		List<ElementId> jjuZYo0oAg2 = list_2.Select((FamilyInstance b) => b.Id).ToList();
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (FamilyInstance item2 in list_2)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox((View)null);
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
		double num2 = ((!supportScanOptions_0.IncludeFoundations) ? 1.5 : 2.0);
		double num3 = 2.0;
		double z = boundingBoxXYZ.Min.Z;
		double z2 = boundingBoxXYZ.Max.Z;
		Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, boundingBoxXYZ.Min.Z - num2), new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, boundingBoxXYZ.Max.Z + num3));
		List<BuiltInCategory> list = new List<BuiltInCategory>();
		if (supportScanOptions_0.IncludeColumns)
		{
			list.Add(BuiltInCategory.OST_StructuralColumns);
			list.Add(BuiltInCategory.OST_Columns);
		}
		if (supportScanOptions_0.IncludeWalls)
		{
			list.Add(BuiltInCategory.OST_Walls);
		}
		if (supportScanOptions_0.IncludeBeams)
		{
			list.Add(BuiltInCategory.OST_StructuralFraming);
		}
		if (supportScanOptions_0.IncludeFoundations)
		{
			list.Add(BuiltInCategory.OST_StructuralFoundation);
		}
		if (list.Count == 0)
		{
			return;
		}
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(list);
		View view = document_0.ActiveView;
		if (bool_0 && view is ViewSheet viewSheet)
		{
			foreach (ElementId allViewport in viewSheet.GetAllViewports())
			{
				if (document_0.GetElement(allViewport) is Viewport viewport && document_0.GetElement(viewport.ViewId) is View view2 && (view2 is ViewPlan || view2.ViewType == ViewType.FloorPlan || view2.ViewType == ViewType.EngineeringPlan))
				{
					view = view2;
					break;
				}
			}
		}
		FilteredElementCollector filteredElementCollector = ((bool_0 && view != null && !(view is ViewSheet)) ? new FilteredElementCollector(document_0, view.Id) : new FilteredElementCollector(document_0));
		List<Element> list2 = (from x in filteredElementCollector.WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(filter)
			where !jjuZYo0oAg2.Contains(x.Id)
			select x).ToList();
		List<Element> list3 = new List<Element>();
		foreach (Element item3 in list2)
		{
			if ((item3 is FamilyInstance || item3 is Wall) && !T3VUZbbsgom(item3))
			{
				list3.Add(item3);
			}
		}
		if (supportScanOptions_0.IncludeFoundations)
		{
			ElementCategoryFilter filter2 = new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation);
			foreach (Element L3bZYzTt3Pj in (from x in new FilteredElementCollector(document_0).WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(filter2).WhereElementIsNotElementType()
				where !jjuZYo0oAg2.Contains(x.Id)
				select x).ToList())
			{
				if (!list3.Any((Element c) => c.Id == L3bZYzTt3Pj.Id))
				{
					list3.Add(L3bZYzTt3Pj);
				}
			}
		}
		if (!(list_2[0].Location is LocationCurve { Curve: Line curve }))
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
		double num4 = 0.0;
		double num5 = xYZ.DistanceTo(xYZ2);
		foreach (FamilyInstance item4 in list_2)
		{
			if (item4.Location is LocationCurve { Curve: Line curve2 })
			{
				double val = (new XYZ(curve2.GetEndPoint(0).X, curve2.GetEndPoint(0).Y, 0.0) - xYZ4).DotProduct(xYZ3);
				double val2 = (new XYZ(curve2.GetEndPoint(1).X, curve2.GetEndPoint(1).Y, 0.0) - xYZ4).DotProduct(xYZ3);
				num4 = Math.Min(num4, Math.Min(val, val2));
				num5 = Math.Max(num5, Math.Max(val, val2));
			}
		}
		XYZ xyz_ = xYZ4 + xYZ3 * num4;
		XYZ xyz_2 = xYZ4 + xYZ3 * num5;
		List<(double, double)> list4 = new List<(double, double)>();
		if (supportScanOptions_0.IncludeFoundations)
		{
			foreach (Element item5 in list3)
			{
				Category category = item5.Category;
				if (category == null || category.Id.bqynAg4Pog4() != -2001300 || !ib2UZTq1kMZ(item5, list_2, document_0) || !KTxUZxdcjbg(document_0, item5))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ3 = PyeUZjAHio2(item5) ?? item5.get_BoundingBox((View)null);
				if (boundingBoxXYZ3 == null)
				{
					continue;
				}
				double num6 = double.MaxValue;
				double num7 = double.MinValue;
				XYZ[] array = new XYZ[4]
				{
					new XYZ(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Min.Y, 0.0),
					new XYZ(boundingBoxXYZ3.Max.X, boundingBoxXYZ3.Min.Y, 0.0),
					new XYZ(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.Y, 0.0),
					new XYZ(boundingBoxXYZ3.Max.X, boundingBoxXYZ3.Max.Y, 0.0)
				};
				for (int num8 = 0; num8 < array.Length; num8++)
				{
					double num9 = (array[num8] - xYZ4).DotProduct(xYZ3);
					if (!(num9 >= num6))
					{
						num6 = num9;
					}
					if (!(num9 <= num7))
					{
						num7 = num9;
					}
				}
				list4.Add((num6, num7));
			}
			if (list4.Count > 0)
			{
				List<(double, double)> list5 = new List<(double, double)>();
				List<(double, double)> list6 = list4.OrderBy(((double MinParam, double MaxParam) r) => r.MinParam).ToList();
				(double, double) item = list6[0];
				for (int num10 = 1; num10 < list6.Count; num10++)
				{
					if (list6[num10].Item1 > item.Item2 + 1.0)
					{
						list5.Add(item);
						item = list6[num10];
					}
					else
					{
						item.Item2 = Math.Max(item.Item2, list6[num10].Item2);
					}
				}
				list5.Add(item);
				list4 = list5;
			}
		}
		List<Tuple<Element, double>> list7 = new List<Tuple<Element, double>>();
		foreach (Element item6 in list3)
		{
			BoundingBoxXYZ boundingBoxXYZ4 = item6.get_BoundingBox((View)null);
			if (boundingBoxXYZ4 == null)
			{
				continue;
			}
			Category category2 = item6.Category;
			bool flag;
			if (!(flag = category2 != null && category2.Id.bqynAg4Pog4() == -2001300))
			{
				double num11 = 0.5;
				if (boundingBoxXYZ4.Min.Z >= z2 + num11 || !(boundingBoxXYZ4.Max.Z > z - num11))
				{
					continue;
				}
			}
			else if (!ib2UZTq1kMZ(item6, list_2, document_0) || !KTxUZxdcjbg(document_0, item6))
			{
				continue;
			}
			XYZ xYZ5 = XYZ.Zero;
			XYZ xyz_4;
			if (!flag)
			{
				if (!(item6.Location is LocationPoint locationPoint))
				{
					if (!(item6.Location is LocationCurve locationCurve3))
					{
						XYZ xYZ6 = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
						xYZ5 = new XYZ(xYZ6.X, xYZ6.Y, 0.0);
					}
					else
					{
						XYZ endPoint3 = locationCurve3.Curve.GetEndPoint(0);
						XYZ endPoint4 = locationCurve3.Curve.GetEndPoint(1);
						XYZ xYZ7 = new XYZ(endPoint3.X, endPoint3.Y, 0.0);
						XYZ xYZ8 = new XYZ(endPoint4.X, endPoint4.Y, 0.0);
						Line line = Line.CreateBound(xYZ7, xYZ8);
						bool flag2 = false;
						List<XYZ> list8 = geometryObject_.nHrnp71Eh1Q(line);
						if (list8 != null && list8.Count > 0)
						{
							xYZ5 = list8[0];
							flag2 = true;
						}
						if (!flag2)
						{
							XYZ point = (xYZ + xYZ2) / 2.0;
							IntersectionResult intersectionResult = line.Project(point);
							xYZ5 = ((intersectionResult != null) ? intersectionResult.XYZPoint : ((xYZ7 + xYZ8) / 2.0));
							if (!(locationCurve3.Curve is Line) && BeamChainGroupingHelper.mQWsU3KINrn(xyz_, xyz_2, locationCurve3.Curve, out var xyz_3, out xyz_4, out var _))
							{
								xYZ5 = xyz_3;
							}
						}
					}
				}
				else
				{
					xYZ5 = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, 0.0);
				}
			}
			else
			{
				BoundingBoxXYZ boundingBoxXYZ5 = PyeUZjAHio2(item6) ?? boundingBoxXYZ4;
				XYZ xYZ9 = (boundingBoxXYZ5.Min + boundingBoxXYZ5.Max) / 2.0;
				xYZ5 = new XYZ(xYZ9.X, xYZ9.Y, 0.0);
			}
			double xmkZdnWVgF9 = (xYZ5 - xYZ4).DotProduct(xYZ3);
			double num12 = (xYZ5 - xYZ4).DotProduct(xYZ3);
			double num13 = (xYZ4 + xYZ3 * num12).DistanceTo(xYZ5);
			if (item6.Category.Id.bqynAg4Pog4() == -2001320 && list4.Count > 0 && list4.Any(((double MinParam, double MaxParam) r) => !(xmkZdnWVgF9 < r.MinParam - 0.5) && xmkZdnWVgF9 <= r.MaxParam + 0.5))
			{
				continue;
			}
			bool flag3 = false;
			if (item6.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (!flag)
				{
					double num14 = 2.0;
					if (num13 < num14)
					{
						flag3 = true;
					}
				}
				else
				{
					flag3 = true;
				}
			}
			else
			{
				if (item6.Location is LocationCurve locationCurve4 && locationCurve4.Curve != null && !(locationCurve4.Curve is Line) && BeamChainGroupingHelper.mQWsU3KINrn(xyz_, xyz_2, locationCurve4.Curve, out xyz_4, out var xyz_5, out var double_2) && double_2 <= 0.85 && Math.Abs(xyz_5.DotProduct(xYZ3)) < 0.95)
				{
					flag3 = true;
				}
				if (item6.Location is LocationCurve { Curve: Line { Direction: var direction } })
				{
					if (!(Math.Abs(new XYZ(direction.X, direction.Y, 0.0).Normalize().DotProduct(xYZ3)) > 0.866))
					{
						flag3 = true;
					}
					else if (num13 < 1.0)
					{
						flag3 = true;
					}
				}
			}
			if (flag3)
			{
				list7.Add(new Tuple<Element, double>(item6, xmkZdnWVgF9));
			}
		}
		if (list4.Count > 0)
		{
			Dictionary<int, List<Tuple<Element, double>>> dictionary = new Dictionary<int, List<Tuple<Element, double>>>();
			List<Tuple<Element, double>> list9 = new List<Tuple<Element, double>>();
			foreach (Tuple<Element, double> item7 in list7)
			{
				int num15 = -1;
				for (int num16 = 0; num16 < list4.Count; num16++)
				{
					if (!(item7.Item2 < list4[num16].Item1 - 0.5) && item7.Item2 <= list4[num16].Item2 + 0.5)
					{
						num15 = num16;
						break;
					}
				}
				if (num15 < 0)
				{
					list9.Add(item7);
					continue;
				}
				if (!dictionary.ContainsKey(num15))
				{
					dictionary[num15] = new List<Tuple<Element, double>>();
				}
				dictionary[num15].Add(item7);
			}
			List<Tuple<Element, double>> list10 = new List<Tuple<Element, double>>(list9);
			foreach (KeyValuePair<int, List<Tuple<Element, double>>> item8 in dictionary)
			{
				List<Tuple<Element, double>> value = item8.Value;
				List<Tuple<Element, double>> list11 = value.Where((Tuple<Element, double> e) =>
				{
					int num23 = e.Item1.Category?.Id.bqynAg4Pog4() ?? 0;
					return num23 == -2001330 || num23 == -2000100;
				}).ToList();
				List<Tuple<Element, double>> list12 = value.Where((Tuple<Element, double> e) => (e.Item1.Category?.Id.bqynAg4Pog4() ?? 0) == -2001300).ToList();
				List<Tuple<Element, double>> collection = value.Where((Tuple<Element, double> e) => (e.Item1.Category?.Id.bqynAg4Pog4() ?? 0) == -2000011).ToList();
				bool prioritizeFoundationOverColumn;
				if (!(prioritizeFoundationOverColumn = supportScanOptions_0.PrioritizeFoundationOverColumn) || list12.Count <= 0)
				{
					if (prioritizeFoundationOverColumn || list11.Count <= 0)
					{
						list10.AddRange(list12);
						list10.AddRange(list11);
						list10.AddRange(collection);
					}
					else
					{
						list10.AddRange(list11);
						list10.AddRange(collection);
					}
				}
				else
				{
					list10.AddRange(list12);
					list10.AddRange(collection);
				}
			}
			list7 = list10;
		}
		double num17 = 1.0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		List<Tuple<Element, double>> list13 = list7.OrderBy((Tuple<Element, double> x) => x.Item2).ToList();
		double num18 = double.MaxValue;
		double num19 = double.MinValue;
		foreach (FamilyInstance item9 in list_2)
		{
			if (item9.Location is LocationCurve { Curve: Line curve4 })
			{
				XYZ xYZ10 = new XYZ(curve4.GetEndPoint(0).X, curve4.GetEndPoint(0).Y, 0.0);
				XYZ xYZ11 = new XYZ(curve4.GetEndPoint(1).X, curve4.GetEndPoint(1).Y, 0.0);
				double val3 = (xYZ10 - xYZ4).DotProduct(xYZ3);
				double val4 = (xYZ11 - xYZ4).DotProduct(xYZ3);
				num18 = Math.Min(num18, Math.Min(val3, val4));
				num19 = Math.Max(num19, Math.Max(val3, val4));
			}
		}
		Func<Element, int> WOAZYA8b7MU = (Element elem) =>
		{
			int num23 = elem.Category?.Id.bqynAg4Pog4() ?? 0;
			bool flag6 = num23 == -2001330 || num23 == -2000100;
			bool flag7 = num23 == -2000011;
			bool flag8 = num23 == -2001300;
			if (!supportScanOptions_0.PrioritizeFoundationOverColumn)
			{
				if (flag7)
				{
					return 0;
				}
				if (!flag6)
				{
					if (flag8)
					{
						return 2;
					}
					return 3;
				}
				return 1;
			}
			if (!flag8)
			{
				if (flag7)
				{
					return 1;
				}
				if (!flag6)
				{
					return 3;
				}
				return 2;
			}
			return 0;
		};
		for (int num20 = 0; num20 < list13.Count; num20++)
		{
			if (hashSet.Contains(list13[num20].Item1.Id))
			{
				continue;
			}
			List<Tuple<Element, double>> list14 = new List<Tuple<Element, double>>();
			list14.Add(list13[num20]);
			hashSet.Add(list13[num20].Item1.Id);
			for (int num21 = num20 + 1; num21 < list13.Count && !(Math.Abs(list13[num21].Item2 - list13[num20].Item2) >= num17); num21++)
			{
				list14.Add(list13[num21]);
				hashSet.Add(list13[num21].Item1.Id);
			}
			double num22 = list14.Average((Tuple<Element, double> x) => x.Item2);
			bool flag4 = num22 < num18 + 1.0;
			bool flag5 = num22 > num19 - 1.0;
			Tuple<Element, double> tuple = null;
			if (!(flag4 | flag5))
			{
				tuple = (from x in list14
					orderby WOAZYA8b7MU(x.Item1), GetBeamHeight(x.Item1) descending
					select x).FirstOrDefault();
			}
			else
			{
				Tuple<Element, double> tuple2 = (from x in list14.Where((Tuple<Element, double> x) =>
					{
						Category category3 = x.Item1.Category;
						return category3 == null || category3.Id.bqynAg4Pog4() != -2001320;
					})
					orderby WOAZYA8b7MU(x.Item1)
					select x).FirstOrDefault();
				if (tuple2 == null)
				{
					List<Tuple<Element, double>> source = list14.OrderBy((Tuple<Element, double> x) => x.Item2).ToList();
					tuple = ((!flag4) ? source.First() : source.Last());
				}
				else
				{
					tuple = tuple2;
				}
			}
			if (tuple != null)
			{
				list_3.Add(tuple.Item1);
			}
			num20 += list14.Count - 1;
		}
	}

	private bool KTxUZxdcjbg(Document document_0, Element element_0)
	{
		if (element_0 != null)
		{
			long key = element_0.Id.bqynAg4Pog4();
			if (qlcUZ6HfQpr.TryGetValue(key, out var value))
			{
				return value;
			}
			bool flag = Qq2UZmf1r2A(document_0, element_0);
			qlcUZ6HfQpr[key] = flag;
			return flag;
		}
		return false;
	}

	private bool Qq2UZmf1r2A(Document document_0, Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		string text = element_0.Name ?? "";
		object obj;
		if (element_0 is FamilyInstance { Symbol: var symbol })
		{
			if (symbol != null)
			{
				obj = symbol.FamilyName;
				if (obj != null)
				{
					goto IL_006c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
		}
		else
		{
			obj = "";
		}
		goto IL_006c;
		IL_006c:
		string text2 = (string)obj;
		string text3 = (text + " " + text2).ToLower();
		if (!text3.Contains("lot") && !text3.Contains("lót") && !text3.Contains("lean"))
		{
			BoundingBoxXYZ boundingBoxXYZ = PyeUZjAHio2(element_0) ?? element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null || !((boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu() >= 250.0))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private BoundingBoxXYZ PyeUZjAHio2(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		long key = element_0.Id.bqynAg4Pog4();
		if (tYGUZQqEcaq.TryGetValue(key, out var value))
		{
			return value;
		}
		BoundingBoxXYZ boundingBoxXYZ = ISKUZNhpTwj(element_0);
		tYGUZQqEcaq[key] = boundingBoxXYZ;
		return boundingBoxXYZ;
	}

	private BoundingBoxXYZ ISKUZNhpTwj(Element element_0)
	{
		Document document = element_0.Document;
		Options options = new Options
		{
			ComputeReferences = false,
			DetailLevel = ViewDetailLevel.Coarse
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			double double_ = double.MaxValue;
			double double_2 = double.MaxValue;
			double double_3 = double.MaxValue;
			double double_4 = double.MinValue;
			double double_5 = double.MinValue;
			double double_6 = double.MinValue;
			bool bool_ = false;
			IUUUZctejA6(geometryElement, document, ref double_, ref double_2, ref double_3, ref double_4, ref double_5, ref double_6, ref bool_);
			if (!bool_)
			{
				return null;
			}
			return new BoundingBoxXYZ
			{
				Min = new XYZ(double_, double_2, double_3),
				Max = new XYZ(double_4, double_5, double_6)
			};
		}
		return null;
	}

	private void IUUUZctejA6(GeometryElement geometryElement_0, Document document_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref bool bool_0)
	{
		Solid solid = null;
		foreach (GeometryObject item in geometryElement_0)
		{
			bool flag;
			object obj2;
			if (!(item is GeometryInstance geometryInstance))
			{
				if ((solid = item as Solid) == null || !(solid.Volume > 0.0))
				{
					continue;
				}
				flag = true;
				if (!(solid.GraphicsStyleId != null) || !(solid.GraphicsStyleId != ElementId.InvalidElementId))
				{
					goto IL_0057;
				}
				GraphicsStyle obj = document_0.GetElement(solid.GraphicsStyleId) as GraphicsStyle;
				if (obj != null)
				{
					Category graphicsStyleCategory = obj.GraphicsStyleCategory;
					if (graphicsStyleCategory != null)
					{
						string name = graphicsStyleCategory.Name;
						if (name == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = name.ToUpper();
							if (obj2 != null)
							{
								goto IL_01ef;
							}
						}
					}
					else
					{
						obj2 = null;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
				goto IL_01ef;
			}
			GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
			if (instanceGeometry != null)
			{
				IUUUZctejA6(instanceGeometry, document_0, ref double_0, ref double_1, ref double_2, ref double_3, ref double_4, ref double_5, ref bool_0);
			}
			continue;
			IL_0057:
			if (!flag)
			{
				continue;
			}
			foreach (Edge edge in solid.Edges)
			{
				using Curve curve = edge.AsCurve();
				for (int i = 0; i <= 1; i++)
				{
					XYZ endPoint = curve.GetEndPoint(i);
					if (!(endPoint.X >= double_0))
					{
						double_0 = endPoint.X;
					}
					if (!(endPoint.Y >= double_1))
					{
						double_1 = endPoint.Y;
					}
					if (!(endPoint.Z >= double_2))
					{
						double_2 = endPoint.Z;
					}
					if (!(endPoint.X <= double_3))
					{
						double_3 = endPoint.X;
					}
					if (!(endPoint.Y <= double_4))
					{
						double_4 = endPoint.Y;
					}
					if (!(endPoint.Z <= double_5))
					{
						double_5 = endPoint.Z;
					}
				}
			}
			bool_0 = true;
			continue;
			IL_01ef:
			string text = (string)obj2;
			if (text.Contains("LOT") || text.Contains("LEAN") || text.Contains("COC") || text.Contains("PILE") || text.Contains("CỌC"))
			{
				flag = false;
			}
			goto IL_0057;
		}
	}

	private bool ib2UZTq1kMZ(Element element_0, List<FamilyInstance> list_2, Document document_0)
	{
		if (element_0 == null || list_2 == null || list_2.Count == 0)
		{
			return false;
		}
		BoundingBoxXYZ boundingBoxXYZ = PyeUZjAHio2(element_0) ?? element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			double num = 0.5;
			double num2 = 0.5;
			foreach (FamilyInstance item in list_2)
			{
				try
				{
					if (JoinGeometryUtils.AreElementsJoined(document_0, item, element_0))
					{
						return true;
					}
				}
				catch
				{
				}
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					bool num3 = !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X + num2) && boundingBoxXYZ.Max.X >= boundingBoxXYZ2.Min.X - num2;
					bool flag = !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y + num2) && boundingBoxXYZ.Max.Y >= boundingBoxXYZ2.Min.Y - num2;
					if (num3 && flag && !(boundingBoxXYZ.Max.Z < boundingBoxXYZ2.Min.Z - num) && boundingBoxXYZ.Min.Z <= boundingBoxXYZ2.Max.Z + num)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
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
					int num = 0;
					double num2;
					while (true)
					{
						if (num < array2.Length)
						{
							string name = array2[num];
							Parameter parameter2 = e.LookupParameter(name);
							if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
							{
								num2 = parameter2.AsDouble().swCnd3aqcXu();
								if (num2 > 1.0)
								{
									break;
								}
							}
							num++;
							continue;
						}
						if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
						{
							array2 = array;
							foreach (string name2 in array2)
							{
								Parameter parameter3 = elementType.LookupParameter(name2);
								if (parameter3 != null && parameter3.StorageType == StorageType.Double && parameter3.HasValue)
								{
									double num3 = parameter3.AsDouble().swCnd3aqcXu();
									if (num3 > 1.0)
									{
										return num3;
									}
								}
							}
						}
						BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)null);
						if (boundingBoxXYZ2 != null)
						{
							double num4 = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z).swCnd3aqcXu();
							if (num4 > 1.0)
							{
								return num4;
							}
						}
						return 0.0;
					}
					return num2;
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
		int num = 0;
		double num2;
		while (true)
		{
			if (num < array2.Length)
			{
				string name = array2[num];
				Parameter parameter2 = e.LookupParameter(name);
				if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
				{
					num2 = parameter2.AsDouble().swCnd3aqcXu();
					if (num2 > 1.0)
					{
						break;
					}
				}
				num++;
				continue;
			}
			if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
			{
				array2 = array;
				foreach (string name2 in array2)
				{
					Parameter parameter3 = elementType.LookupParameter(name2);
					if (parameter3 != null && parameter3.StorageType == StorageType.Double && parameter3.HasValue)
					{
						double num3 = parameter3.AsDouble().swCnd3aqcXu();
						if (num3 > 1.0)
						{
							return num3;
						}
					}
				}
			}
			BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null)
			{
				return 0.0;
			}
			double val3 = (boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X).swCnd3aqcXu();
			double val4 = (boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y).swCnd3aqcXu();
			return Math.Min(val3, val4);
		}
		return num2;
	}

	private (double, double) nR9UZ39qXu1(Element element_0, XYZ xyz_0)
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
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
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

	private bool qSdUZZT4qCi(Element element_0)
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

	private bool gvZUZPGiNtV(Element element_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element_1.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null && boundingBoxXYZ2 != null)
		{
			double num = 0.5;
			bool num2 = !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X + num) && boundingBoxXYZ.Max.X >= boundingBoxXYZ2.Min.X - num;
			bool flag = !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y + num) && boundingBoxXYZ.Max.Y >= boundingBoxXYZ2.Min.Y - num;
			bool flag2 = !(boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z + num) && boundingBoxXYZ.Max.Z >= boundingBoxXYZ2.Min.Z - num;
			return num2 & flag & flag2;
		}
		return false;
	}

	public BeamDetailingModel tBoUZRJQmcf(Document document_0, List<FamilyInstance> list_2, List<Element> list_3)
	{
		Line bqbZYVpWZIV;
		XYZ wPsZYnREIGx;
		XYZ endPoint;
		double num;
		double num5;
		BeamDetailingModel beamDetailingModel;
		object obj;
		if (list_2.Count != 0)
		{
			FamilyInstance familyInstance = list_2.First();
			Curve curve = (familyInstance.Location as LocationCurve)?.Curve;
			bqbZYVpWZIV = curve as Line;
			if ((object)bqbZYVpWZIV != null)
			{
				wPsZYnREIGx = bqbZYVpWZIV.Direction;
				if (!(wPsZYnREIGx.X >= -0.001) || (Math.Abs(wPsZYnREIGx.X) < 0.001 && wPsZYnREIGx.Y < -0.001))
				{
					wPsZYnREIGx = -wPsZYnREIGx;
				}
				endPoint = bqbZYVpWZIV.GetEndPoint(0);
				num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (FamilyInstance item in list_2)
				{
					Curve curve2 = (item.Location as LocationCurve).Curve;
					double num3 = (curve2.GetEndPoint(0) - endPoint).DotProduct(wPsZYnREIGx);
					double num4 = (curve2.GetEndPoint(1) - endPoint).DotProduct(wPsZYnREIGx);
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
				endPoint += wPsZYnREIGx * num;
				num5 = num2 - num;
				beamDetailingModel = new BeamDetailingModel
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
		beamDetailingModel.HostMark = (string)obj;
		beamDetailingModel.BeamWidth = 0.0;
		beamDetailingModel.BeamHeight = 0.0;
		beamDetailingModel.Spans = new List<BeamSpanModel>();
		BeamDetailingModel beamDetailingModel2 = beamDetailingModel;
		List<njHhXBZFvxd9Vt0ok9bZ> R50ZFdaZhfj = new List<njHhXBZFvxd9Vt0ok9bZ>();
		XYZ xYZ = new XYZ(wPsZYnREIGx.X, wPsZYnREIGx.Y, 0.0);
		double length = xYZ.GetLength();
		XYZ xYZ2 = xYZ.Normalize();
		XYZ xYZ3 = new XYZ(endPoint.X, endPoint.Y, 0.0);
		double TB6ZFFkYtrV = list_2.Max((FamilyInstance b) => GetBeamHeight(b));
		double onnZFYR3cn9 = list_2.Max((FamilyInstance b) => GetBeamWidth(b));
		List<(double, double, double, double)> ii1ZFAYlhMk = new List<(double, double, double, double)>();
		foreach (FamilyInstance item2 in list_2)
		{
			Curve curve3 = (item2.Location as LocationCurve).Curve;
			double val = (curve3.GetEndPoint(0) - endPoint).DotProduct(wPsZYnREIGx);
			double val2 = (curve3.GetEndPoint(1) - endPoint).DotProduct(wPsZYnREIGx);
			double beamHeight = GetBeamHeight(item2);
			double beamWidth = GetBeamWidth(item2);
			ii1ZFAYlhMk.Add((Math.Min(val, val2), Math.Max(val, val2), beamHeight, beamWidth));
		}
		Func<double, (double, double)> func = (double paramFeet) =>
		{
			(double, double, double, double) tuple3 = ii1ZFAYlhMk.FirstOrDefault(((double Start, double End, double Height, double Width) s) => !(paramFeet < s.Start - 0.1) && paramFeet <= s.End + 0.1);
			(double, double, double, double) tuple4 = tuple3;
			if (tuple4.Item1 != 0.0 || tuple4.Item2 != 0.0 || tuple4.Item3 != 0.0 || tuple4.Item4 != 0.0)
			{
				return (tuple3.Item3, tuple3.Item4);
			}
			if (ii1ZFAYlhMk.Count <= 0)
			{
				return (TB6ZFFkYtrV, onnZFYR3cn9);
			}
			(double, double, double, double) tuple5 = ii1ZFAYlhMk.OrderBy(((double Start, double End, double Height, double Width) s) => Math.Min(Math.Abs(s.Start - paramFeet), Math.Abs(s.End - paramFeet))).First();
			return (tuple5.Item3, tuple5.Item4);
		};
		List<njHhXBZFvxd9Vt0ok9bZ> fHkZFtcVhMv = new List<njHhXBZFvxd9Vt0ok9bZ>();
		foreach (Element item3 in list_3)
		{
			Category category = item3.Category;
			bool flag;
			object obj2;
			if (flag = category != null && category.Id.bqynAg4Pog4() == -2001300)
			{
				obj2 = PyeUZjAHio2(item3);
				if (obj2 != null)
				{
					goto IL_036c;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = item3.get_BoundingBox((View)null);
			goto IL_036c;
			IL_036c:
			BoundingBoxXYZ boundingBoxXYZ = (BoundingBoxXYZ)obj2;
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num6 = double.MaxValue;
			double num7 = double.MinValue;
			foreach (XYZ item4 in aO0UZwU6A3Y(boundingBoxXYZ))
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
				(num11, num12) = nR9UZ39qXu1(item3, wPsZYnREIGx);
			}
			double num13;
			if (item3.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (item3.Category == null || item3.Category.Id.bqynAg4Pog4() != -2000011)
				{
					num13 = (num7 - num6).swCnd3aqcXu();
					if (!(num13 <= 5000.0))
					{
						num13 = 5000.0;
					}
					if (!(num13 <= 0.0))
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
				if (item3.Location is LocationCurve locationCurve && locationCurve.Curve != null && !(locationCurve.Curve is Line))
				{
					if (!BeamChainGroupingHelper.mQWsU3KINrn(xYZ3, xYZ3 + xYZ2 * (num5 * Math.Max(0.001, length)), locationCurve.Curve, out var xyz_, out var xyz_2, out var double_) || !(double_ <= 0.85))
					{
						continue;
					}
					double num15 = (xyz_ - xYZ3).DotProduct(xYZ2);
					num10 = ((length <= 0.001) ? num15 : (num15 / length));
					double num16 = Math.Abs(xYZ2.DotProduct(xyz_2));
					num14 = Math.Sqrt(Math.Max(0.0, 1.0 - num16 * num16));
					double num17 = num11 / Math.Max(0.25, num14) / 304.8 / 2.0;
					num6 = num10 - num17;
					num7 = num10 + num17;
				}
				if (item3.Location is LocationCurve { Curve: Line curve4 })
				{
					XYZ source = new XYZ(curve4.Direction.X, curve4.Direction.Y, 0.0).Normalize();
					double num18 = Math.Abs(xYZ2.DotProduct(source));
					num14 = Math.Sqrt(1.0 - num18 * num18);
				}
				if (num14 < 0.3)
				{
					continue;
				}
				double num19 = ((num14 <= 0.05) ? num11 : (num11 / num14));
				num13 = ((length <= 0.001) ? num19 : (num19 / length));
			}
			if (!(num11 >= 1.0))
			{
				num11 = num13;
			}
			double num20 = 0.1;
			if (!(num7 > -0.1) || !(num6 < num5 + num20))
			{
				continue;
			}
			double height = 0.0;
			bool flag2 = false;
			if (item3.Category.Id.bqynAg4Pog4() == -2001320)
			{
				height = num12;
				flag2 = true;
			}
			double width = ((!flag2) ? num13 : num11);
			BeamDetailSupportType supportType = BeamDetailSupportType.Column;
			double num21 = 0.0;
			double topColumnOffset = 0.0;
			if (!flag)
			{
				if (item3.Category == null || item3.Category.Id.bqynAg4Pog4() != -2000011)
				{
					if (flag2)
					{
						supportType = BeamDetailSupportType.Beam;
					}
				}
				else
				{
					supportType = BeamDetailSupportType.Wall;
				}
			}
			else
			{
				supportType = BeamDetailSupportType.Foundation;
				if (document_0 != null && boundingBoxXYZ != null)
				{
					try
					{
						LogicalOrFilter filter = new LogicalOrFilter(new List<ElementFilter>
						{
							new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns),
							new ElementCategoryFilter(BuiltInCategory.OST_Columns),
							new ElementCategoryFilter(BuiltInCategory.OST_Walls)
						});
						using Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - 0.15, boundingBoxXYZ.Min.Y - 0.15, boundingBoxXYZ.Min.Z), new XYZ(boundingBoxXYZ.Max.X + 0.15, boundingBoxXYZ.Max.Y + 0.15, boundingBoxXYZ.Max.Z + 3.5));
						using BoundingBoxIntersectsFilter filter2 = new BoundingBoxIntersectsFilter(outline);
						IList<Element> list = new FilteredElementCollector(document_0).WherePasses(filter).WherePasses(filter2).WhereElementIsNotElementType()
							.ToElements();
						double num22 = double.MaxValue;
						foreach (Element item5 in list)
						{
							if (item5 == null)
							{
								continue;
							}
							BoundingBoxXYZ boundingBoxXYZ2 = item5.get_BoundingBox((View)null);
							if (boundingBoxXYZ2 == null || boundingBoxXYZ2.Max.Z <= boundingBoxXYZ.Max.Z + 0.05)
							{
								continue;
							}
							double num23 = double.MaxValue;
							double num24 = double.MinValue;
							foreach (XYZ item6 in aO0UZwU6A3Y(boundingBoxXYZ2))
							{
								double num25 = (new XYZ(item6.X, item6.Y, 0.0) - xYZ3).DotProduct(xYZ2);
								double num26 = ((length <= 0.001) ? num25 : (num25 / length));
								if (!(num26 >= num23))
								{
									num23 = num26;
								}
								if (num26 > num24)
								{
									num24 = num26;
								}
							}
							double num27 = (num24 - num23).swCnd3aqcXu();
							if (!(num27 < 80.0) && !(num27 >= num13 - 5.0))
							{
								XYZ xYZ4 = 0.5 * (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max);
								XYZ xYZ5 = new XYZ(xYZ4.X, xYZ4.Y, 0.0);
								XYZ xYZ6 = xYZ5 - xYZ3;
								double num28 = (xYZ3 + xYZ2 * xYZ6.DotProduct(xYZ2)).DistanceTo(xYZ5);
								if (num28 < num22 && num28 <= 3.0)
								{
									num22 = num28;
									num21 = Math.Round(num27);
									double val3 = (0.5 * (num23 + num24) - num10) * 304.8;
									double num29 = Math.Max(0.0, 0.5 * (num13 - num21));
									topColumnOffset = Math.Round(Math.Max(0.0 - num29, Math.Min(num29, val3)));
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			fHkZFtcVhMv.Add(new njHhXBZFvxd9Vt0ok9bZ
			{
				CenterParam = num10,
				CenterPoint = endPoint + wPsZYnREIGx * num10,
				Width = width,
				SectionWidth = num11,
				Height = height,
				SectionHeight = num12,
				IsBeam = flag2,
				SupportType = supportType,
				TopColumnWidth = num21,
				TopColumnOffset = topColumnOffset,
				Element = item3
			});
		}
		fHkZFtcVhMv = fHkZFtcVhMv.OrderBy((njHhXBZFvxd9Vt0ok9bZ x) => x.CenterParam).ToList();
		double iHdZFpWFOcU = 0.0;
		njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ2 = null;
		foreach (njHhXBZFvxd9Vt0ok9bZ item7 in fHkZFtcVhMv)
		{
			bool flag3 = false;
			if (item7.IsBeam && (!(item7.SectionHeight >= TB6ZFFkYtrV - 1.0) || item7.SectionWidth < onnZFYR3cn9 - 1.0))
			{
				flag3 = true;
			}
			if (!flag3)
			{
				njHhXBZFvxd9Vt0ok9bZ2 = item7;
				break;
			}
		}
		double xN0ZFzByGHq = 0.9842519685039369;
		if (njHhXBZFvxd9Vt0ok9bZ2 != null)
		{
			double num30 = Math.Max(xN0ZFzByGHq, (njHhXBZFvxd9Vt0ok9bZ2.Width / 2.0 + 150.0) / 304.8);
			if (Math.Abs(njHhXBZFvxd9Vt0ok9bZ2.CenterParam) <= num30)
			{
				iHdZFpWFOcU = njHhXBZFvxd9Vt0ok9bZ2.CenterParam;
			}
		}
		foreach (njHhXBZFvxd9Vt0ok9bZ item8 in fHkZFtcVhMv)
		{
			bool flag4 = false;
			if (item8.IsBeam)
			{
				var (num31, num32) = func(item8.CenterParam);
				if (!(item8.SectionHeight >= num31 - 1.0) || item8.SectionWidth < num32 - 1.0)
				{
					flag4 = true;
				}
				if (!(item8.CenterParam >= 1.5) || item8.CenterParam > num5 - 1.5)
				{
					flag4 = false;
				}
			}
			if (!flag4)
			{
				R50ZFdaZhfj.Add(item8);
				continue;
			}
			Element element = item8.Element;
			object obj4;
			object obj5;
			if (element != null)
			{
				obj4 = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (obj4 != null)
				{
					obj5 = ((Parameter)obj4).AsString();
					if (obj5 != null)
					{
						goto IL_0da9;
					}
					goto IL_0e02;
				}
			}
			else
			{
				obj4 = null;
			}
			obj5 = null;
			goto IL_0e02;
			IL_0e02:
			obj5 = "";
			goto IL_0da9;
			IL_0da9:
			string mark = (string)obj5;
			beamDetailingModel2.SecondaryBeams.Add(new SecondaryBeamInfo
			{
				Element = element,
				CenterParam = item8.CenterParam - iHdZFpWFOcU,
				Width = item8.Width,
				Height = item8.SectionHeight,
				Mark = mark
			});
		}
		R50ZFdaZhfj = R50ZFdaZhfj.OrderBy((njHhXBZFvxd9Vt0ok9bZ x) => x.CenterParam).ToList();
		if (R50ZFdaZhfj.Count > 1)
		{
			List<njHhXBZFvxd9Vt0ok9bZ> list2 = new List<njHhXBZFvxd9Vt0ok9bZ>();
			list2.Add(R50ZFdaZhfj[0]);
			for (int num33 = 1; num33 < R50ZFdaZhfj.Count; num33++)
			{
				njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ3 = list2.Last();
				njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ4 = R50ZFdaZhfj[num33];
				double num34 = (njHhXBZFvxd9Vt0ok9bZ4.CenterParam - njHhXBZFvxd9Vt0ok9bZ3.CenterParam) * 304.8;
				double num35 = njHhXBZFvxd9Vt0ok9bZ3.Width / 2.0;
				double num36 = njHhXBZFvxd9Vt0ok9bZ4.Width / 2.0;
				if (!(num34 >= 200.0) || !(num34 >= num35 + num36))
				{
					bool flag5 = !njHhXBZFvxd9Vt0ok9bZ3.IsBeam;
					bool flag6;
					if (!(flag6 = !njHhXBZFvxd9Vt0ok9bZ4.IsBeam) || flag5)
					{
						if (flag6 == flag5 && njHhXBZFvxd9Vt0ok9bZ4.Width > njHhXBZFvxd9Vt0ok9bZ3.Width)
						{
							list2[list2.Count - 1] = njHhXBZFvxd9Vt0ok9bZ4;
						}
					}
					else
					{
						list2[list2.Count - 1] = njHhXBZFvxd9Vt0ok9bZ4;
					}
				}
				else
				{
					list2.Add(njHhXBZFvxd9Vt0ok9bZ4);
				}
			}
			R50ZFdaZhfj = list2;
		}
		if (beamDetailingModel2.SecondaryBeams.Count > 0 && R50ZFdaZhfj.Count > 0)
		{
			beamDetailingModel2.SecondaryBeams.RemoveAll((SecondaryBeamInfo sec) => sec == null || R50ZFdaZhfj.Any((njHhXBZFvxd9Vt0ok9bZ sup) =>
			{
				double num49 = sup.CenterParam - iHdZFpWFOcU;
				double num50 = Math.Max(0.85, (sup.Width / 2.0 + sec.Width / 2.0 + 100.0) / 304.8);
				return Math.Abs(sec.CenterParam - num49) <= num50;
			}));
		}
		List<njHhXBZFvxd9Vt0ok9bZ> list3 = new List<njHhXBZFvxd9Vt0ok9bZ>();
		Func<double, njHhXBZFvxd9Vt0ok9bZ> func2 = (double paramFeet) => fHkZFtcVhMv.FirstOrDefault((njHhXBZFvxd9Vt0ok9bZ c) => c.IsBeam && Math.Abs(c.CenterParam - paramFeet) < Math.Max(xN0ZFzByGHq, (c.Width / 2.0 + 150.0) / 304.8));
		bool flag7 = true;
		if (R50ZFdaZhfj.Count > 0)
		{
			njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ5 = R50ZFdaZhfj[0];
			double num37 = Math.Abs(njHhXBZFvxd9Vt0ok9bZ5.CenterParam);
			double num38 = Math.Max(xN0ZFzByGHq, (njHhXBZFvxd9Vt0ok9bZ5.Width / 2.0 + 150.0) / 304.8);
			if (num37 <= num38)
			{
				flag7 = false;
			}
		}
		if (flag7)
		{
			njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ6 = func2(0.0);
			if (njHhXBZFvxd9Vt0ok9bZ6 == null)
			{
				list3.Add(new njHhXBZFvxd9Vt0ok9bZ
				{
					CenterParam = 0.0,
					CenterPoint = endPoint,
					Width = 0.0,
					Height = 0.0,
					IsBeam = false,
					SupportType = BeamDetailSupportType.Cantilever
				});
			}
			else
			{
				list3.Add(new njHhXBZFvxd9Vt0ok9bZ
				{
					CenterParam = 0.0,
					CenterPoint = endPoint,
					Width = njHhXBZFvxd9Vt0ok9bZ6.SectionWidth,
					Height = njHhXBZFvxd9Vt0ok9bZ6.SectionHeight,
					SectionWidth = njHhXBZFvxd9Vt0ok9bZ6.SectionWidth,
					SectionHeight = njHhXBZFvxd9Vt0ok9bZ6.SectionHeight,
					IsBeam = true,
					SupportType = BeamDetailSupportType.Beam,
					Element = njHhXBZFvxd9Vt0ok9bZ6.Element
				});
			}
		}
		list3.AddRange(R50ZFdaZhfj);
		bool flag8 = true;
		if (R50ZFdaZhfj.Count > 0)
		{
			njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ7 = R50ZFdaZhfj.Last();
			double num39 = Math.Abs(njHhXBZFvxd9Vt0ok9bZ7.CenterParam - num5);
			double num40 = Math.Max(xN0ZFzByGHq, (njHhXBZFvxd9Vt0ok9bZ7.Width / 2.0 + 150.0) / 304.8);
			if (num39 <= num40)
			{
				flag8 = false;
			}
		}
		if (flag8)
		{
			njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ8 = func2(num5);
			if (njHhXBZFvxd9Vt0ok9bZ8 == null)
			{
				list3.Add(new njHhXBZFvxd9Vt0ok9bZ
				{
					CenterParam = num5,
					CenterPoint = endPoint + wPsZYnREIGx * num5,
					Width = 0.0,
					Height = 0.0,
					IsBeam = false,
					SupportType = BeamDetailSupportType.Cantilever
				});
			}
			else
			{
				list3.Add(new njHhXBZFvxd9Vt0ok9bZ
				{
					CenterParam = num5,
					CenterPoint = endPoint + wPsZYnREIGx * num5,
					Width = njHhXBZFvxd9Vt0ok9bZ8.SectionWidth,
					Height = njHhXBZFvxd9Vt0ok9bZ8.SectionHeight,
					SectionWidth = njHhXBZFvxd9Vt0ok9bZ8.SectionWidth,
					SectionHeight = njHhXBZFvxd9Vt0ok9bZ8.SectionHeight,
					IsBeam = true,
					SupportType = BeamDetailSupportType.Beam,
					Element = njHhXBZFvxd9Vt0ok9bZ8.Element
				});
			}
		}
		list3 = list3.OrderBy((njHhXBZFvxd9Vt0ok9bZ n) => n.CenterParam).ToList();
		int num41 = 0;
		for (int num42 = 0; num42 < list3.Count - 1; num42++)
		{
			njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ9 = list3[num42];
			njHhXBZFvxd9Vt0ok9bZ njHhXBZFvxd9Vt0ok9bZ10 = list3[num42 + 1];
			double num43 = (njHhXBZFvxd9Vt0ok9bZ10.CenterParam - njHhXBZFvxd9Vt0ok9bZ9.CenterParam) * 304.8;
			if (!(num43 >= 50.0))
			{
				continue;
			}
			BeamSpanModel beamSpanModel = new BeamSpanModel
			{
				Index = num41,
				StartPoint = njHhXBZFvxd9Vt0ok9bZ9.CenterPoint,
				EndPoint = njHhXBZFvxd9Vt0ok9bZ10.CenterPoint,
				Length = num43,
				LeftSupportWidth = njHhXBZFvxd9Vt0ok9bZ9.Width,
				RightSupportWidth = njHhXBZFvxd9Vt0ok9bZ10.Width,
				LeftSupportHeight = njHhXBZFvxd9Vt0ok9bZ9.Height,
				RightSupportHeight = njHhXBZFvxd9Vt0ok9bZ10.Height,
				LeftSupportType = njHhXBZFvxd9Vt0ok9bZ9.SupportType,
				RightSupportType = njHhXBZFvxd9Vt0ok9bZ10.SupportType,
				LeftTopColumnWidth = njHhXBZFvxd9Vt0ok9bZ9.TopColumnWidth,
				RightTopColumnWidth = njHhXBZFvxd9Vt0ok9bZ10.TopColumnWidth,
				LeftTopColumnOffset = njHhXBZFvxd9Vt0ok9bZ9.TopColumnOffset,
				RightTopColumnOffset = njHhXBZFvxd9Vt0ok9bZ10.TopColumnOffset,
				LeftSupportSectionWidth = njHhXBZFvxd9Vt0ok9bZ9.SectionWidth,
				RightSupportSectionWidth = njHhXBZFvxd9Vt0ok9bZ10.SectionWidth,
				LeftSupportSectionHeight = njHhXBZFvxd9Vt0ok9bZ9.SectionHeight,
				RightSupportSectionHeight = njHhXBZFvxd9Vt0ok9bZ10.SectionHeight
			};
			double num44 = njHhXBZFvxd9Vt0ok9bZ9.CenterParam + num;
			double num45 = njHhXBZFvxd9Vt0ok9bZ10.CenterParam + num;
			List<FamilyInstance> list4 = new List<FamilyInstance>();
			foreach (FamilyInstance item9 in list_2)
			{
				Curve curve5 = (item9.Location as LocationCurve).Curve;
				double val4 = (curve5.GetEndPoint(0) - bqbZYVpWZIV.GetEndPoint(0)).DotProduct(wPsZYnREIGx);
				double val5 = (curve5.GetEndPoint(1) - bqbZYVpWZIV.GetEndPoint(0)).DotProduct(wPsZYnREIGx);
				double val6 = Math.Min(val4, val5);
				double val7 = Math.Max(val4, val5);
				double val8 = num44 + njHhXBZFvxd9Vt0ok9bZ9.Width / 304.8 / 2.0;
				double val9 = num45 - njHhXBZFvxd9Vt0ok9bZ10.Width / 304.8 / 2.0;
				if (Math.Max(0.0, Math.Min(val7, val9) - Math.Max(val6, val8)) > 0.1)
				{
					list4.Add(item9);
				}
			}
			list4 = list4.OrderBy((FamilyInstance b) =>
			{
				Curve curve9 = (b.Location as LocationCurve).Curve;
				return Math.Min((curve9.GetEndPoint(0) - bqbZYVpWZIV.GetEndPoint(0)).DotProduct(wPsZYnREIGx), (curve9.GetEndPoint(1) - bqbZYVpWZIV.GetEndPoint(0)).DotProduct(wPsZYnREIGx));
			}).ToList();
			if (list4.Count <= 0)
			{
				goto IL_1643;
			}
			beamSpanModel.BeamElement = list4[0];
			beamSpanModel.Width = GetBeamWidth(beamSpanModel.BeamElement);
			beamSpanModel.Height = GetBeamHeight(beamSpanModel.BeamElement);
			Parameter parameter2 = beamSpanModel.BeamElement.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj6;
			if (parameter2 != null)
			{
				obj6 = parameter2.AsString();
				if (obj6 != null)
				{
					goto IL_1703;
				}
			}
			else
			{
				obj6 = null;
			}
			obj6 = "";
			goto IL_1703;
			IL_1643:
			if (beamSpanModel.Height == 0.0)
			{
				beamSpanModel.Height = 400.0;
			}
			if (beamSpanModel.Width == 0.0)
			{
				beamSpanModel.Width = 220.0;
			}
			beamDetailingModel2.Spans.Add(beamSpanModel);
			num41++;
			continue;
			IL_1703:
			beamSpanModel.Mark = (string)obj6;
			if (list4.Count > 1)
			{
				beamSpanModel.AdditionalBeamElements = new List<Element>();
				beamSpanModel.VirtualSupports = new List<BeamSectionChangePoint>();
				double widthBefore = beamSpanModel.Width;
				double heightBefore = beamSpanModel.Height;
				for (int num46 = 1; num46 < list4.Count; num46++)
				{
					FamilyInstance familyInstance2 = list4[num46 - 1];
					FamilyInstance familyInstance3 = list4[num46];
					beamSpanModel.AdditionalBeamElements.Add(familyInstance3);
					double beamWidth2 = GetBeamWidth(familyInstance3);
					double beamHeight2 = GetBeamHeight(familyInstance3);
					Curve curve6 = (familyInstance2.Location as LocationCurve).Curve;
					double num47 = Math.Max((curve6.GetEndPoint(0) - bqbZYVpWZIV.GetEndPoint(0)).DotProduct(wPsZYnREIGx), (curve6.GetEndPoint(1) - bqbZYVpWZIV.GetEndPoint(0)).DotProduct(wPsZYnREIGx));
					double distanceFromStart = (num47 - num44) * 304.8;
					XYZ xYZ7 = bqbZYVpWZIV.GetEndPoint(0) + wPsZYnREIGx * num47;
					if (familyInstance2.Location is LocationCurve { Curve: Line curve7 })
					{
						IntersectionResult intersectionResult = Line.CreateUnbound(curve7.Origin, curve7.Direction).Project(xYZ7);
						if (intersectionResult != null)
						{
							xYZ7 = intersectionResult.XYZPoint;
						}
					}
					beamSpanModel.VirtualSupports.Add(new BeamSectionChangePoint
					{
						DistanceFromStart = distanceFromStart,
						Position = xYZ7,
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
			if (beamSpanModel.BeamElement.Location is LocationCurve { Curve: Line curve8 })
			{
				Line line = Line.CreateUnbound(curve8.Origin, curve8.Direction);
				IntersectionResult intersectionResult2 = line.Project(beamSpanModel.StartPoint);
				IntersectionResult intersectionResult3 = line.Project(beamSpanModel.EndPoint);
				if (intersectionResult2 != null)
				{
					beamSpanModel.StartPoint = intersectionResult2.XYZPoint;
				}
				if (intersectionResult3 != null)
				{
					beamSpanModel.EndPoint = intersectionResult3.XYZPoint;
				}
				beamSpanModel.Length = beamSpanModel.StartPoint.DistanceTo(beamSpanModel.EndPoint) * 304.8;
			}
			goto IL_1643;
		}
		DYRUZJIUFkG(document_0, list_2, beamDetailingModel2.Spans, wPsZYnREIGx);
		if (beamDetailingModel2.Spans.Count > 0)
		{
			beamDetailingModel2.BeamHeight = beamDetailingModel2.Spans[0].Height;
			beamDetailingModel2.BeamWidth = beamDetailingModel2.Spans[0].Width;
		}
		for (int num48 = 0; num48 < list3.Count; num48++)
		{
			beamDetailingModel2.SupportLabels.Add((num48 + 1).ToString());
		}
		return beamDetailingModel2;
	}

	private void DYRUZJIUFkG(Document document_0, List<FamilyInstance> list_2, List<BeamSpanModel> list_3, XYZ xyz_0)
	{
		if (document_0 == null || list_2 == null || list_3 == null || list_3.Count == 0)
		{
			return;
		}
		try
		{
			Dictionary<ElementId, Opening> dictionary = new Dictionary<ElementId, Opening>();
			ND7UZDO6OUV(document_0, list_2, list_3, xyz_0);
			HashSet<ElementId> hashSet = new HashSet<ElementId>(from b in list_2
				where b != null
				select b.Id);
			foreach (FamilyInstance item2 in list_2)
			{
				if (item2 == null)
				{
					continue;
				}
				IList<ElementId> dependentElements = item2.GetDependentElements(new ElementClassFilter(typeof(Opening)));
				if (dependentElements == null)
				{
					continue;
				}
				foreach (ElementId item3 in dependentElements)
				{
					if (!dictionary.ContainsKey(item3) && document_0.GetElement(item3) is Opening opening && (opening.Host == null || hashSet.Contains(opening.Host.Id)))
					{
						dictionary[item3] = opening;
					}
				}
			}
			try
			{
				List<BoundingBoxXYZ> list = (from b in list_2
					select ((Element)b).get_BoundingBox((View)null) into bb
					where bb != null
					select bb).ToList();
				double num = ((list.Count <= 0) ? (-1000.0) : (list.Min((BoundingBoxXYZ bb) => bb.Min.X) - 1.0));
				double num2 = ((list.Count <= 0) ? (-1000.0) : (list.Min((BoundingBoxXYZ bb) => bb.Min.Y) - 1.0));
				double num3 = ((list.Count <= 0) ? (-1000.0) : (list.Min((BoundingBoxXYZ bb) => bb.Min.Z) - 1.0));
				double num4 = ((list.Count <= 0) ? 1000.0 : (list.Max((BoundingBoxXYZ bb) => bb.Max.X) + 1.0));
				double num5 = ((list.Count <= 0) ? 1000.0 : (list.Max((BoundingBoxXYZ bb) => bb.Max.Y) + 1.0));
				double num6 = ((list.Count <= 0) ? 1000.0 : (list.Max((BoundingBoxXYZ bb) => bb.Max.Z) + 1.0));
				if (QCEUZrOdKE1 == null)
				{
					QCEUZrOdKE1 = new FilteredElementCollector(document_0).OfClass(typeof(Opening)).Cast<Opening>().ToList();
				}
				foreach (Opening item4 in QCEUZrOdKE1)
				{
					if (dictionary.ContainsKey(item4.Id))
					{
						continue;
					}
					if (item4.Host == null)
					{
						List<XYZ> list2 = OfMUZGEZN2M(item4, document_0);
						if (list2 != null && list2.Count > 0)
						{
							double num7 = list2.Min((XYZ p) => p.X);
							double num8 = list2.Max((XYZ p) => p.X);
							double num9 = list2.Min((XYZ p) => p.Y);
							double num10 = list2.Max((XYZ p) => p.Y);
							double num11 = list2.Min((XYZ p) => p.Z);
							double num12 = list2.Max((XYZ p) => p.Z);
							bool num13 = !(num8 < num) && num7 <= num4;
							bool flag = !(num10 < num2) && num9 <= num5;
							bool flag2 = !(num12 < num3) && num11 <= num6;
							if (num13 & flag & flag2)
							{
								dictionary[item4.Id] = item4;
							}
						}
					}
					else if (hashSet.Contains(item4.Host.Id))
					{
						dictionary[item4.Id] = item4;
					}
				}
			}
			catch
			{
			}
			if (dictionary.Count == 0)
			{
				return;
			}
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			xYZ = ((!xYZ.IsZeroLength()) ? xYZ.Normalize() : XYZ.BasisX);
			double num14 = double.MinValue;
			foreach (FamilyInstance item5 in list_2)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item5).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && boundingBoxXYZ.Max.Z > num14)
				{
					num14 = boundingBoxXYZ.Max.Z;
				}
			}
			foreach (KeyValuePair<ElementId, Opening> item6 in dictionary)
			{
				Opening d22ZYjFo6uL = item6.Value;
				List<XYZ> list3 = OfMUZGEZN2M(d22ZYjFo6uL, document_0);
				if (list3 == null || list3.Count == 0)
				{
					continue;
				}
				double num15 = list3.Min((XYZ p) => p.Z);
				double num16 = list3.Max((XYZ p) => p.Z);
				foreach (BeamSpanModel item7 in list_3)
				{
					if (item7.Length <= 50.0 || (d22ZYjFo6uL.Host != null && (item7.BeamElement == null || !(item7.BeamElement.Id == d22ZYjFo6uL.Host.Id)) && (item7.AdditionalBeamElements == null || !item7.AdditionalBeamElements.Any((Element eb) => eb != null && eb.Id == d22ZYjFo6uL.Host.Id))))
					{
						continue;
					}
					XYZ xYZ2 = new XYZ(item7.StartPoint.X, item7.StartPoint.Y, 0.0);
					XYZ xYZ3 = item7.EndPoint - item7.StartPoint;
					XYZ xYZ4 = new XYZ(xYZ3.X, xYZ3.Y, 0.0);
					xYZ4 = ((!xYZ4.IsZeroLength()) ? xYZ4.Normalize() : xYZ);
					XYZ source = new XYZ(0.0 - xYZ4.Y, xYZ4.X, 0.0);
					double num17 = double.MaxValue;
					double num18 = double.MinValue;
					double num19 = double.MaxValue;
					double num20 = double.MinValue;
					foreach (XYZ item8 in list3)
					{
						XYZ xYZ5 = new XYZ(item8.X, item8.Y, 0.0) - xYZ2;
						double num21 = xYZ5.DotProduct(xYZ4);
						if (!(num21 >= num17))
						{
							num17 = num21;
						}
						if (!(num21 <= num18))
						{
							num18 = num21;
						}
						double num22 = xYZ5.DotProduct(source);
						if (!(num22 >= num19))
						{
							num19 = num22;
						}
						if (num22 > num20)
						{
							num20 = num22;
						}
					}
					double num23 = num17.swCnd3aqcXu();
					double num24 = num18.swCnd3aqcXu();
					if (num24 - num23 < 20.0)
					{
						continue;
					}
					double num25 = ((item7.Width <= 0.0) ? 220.0 : item7.Width) + 50.0;
					double num26 = num19.swCnd3aqcXu();
					if (num20.swCnd3aqcXu() < 0.0 - num25 || num26 > num25 || num24 <= 5.0 || num23 >= item7.Length - 5.0)
					{
						continue;
					}
					double num27 = Math.Max(item7.StartPoint.Z, item7.EndPoint.Z);
					if (!(num14 <= double.MinValue) && num14 > num27)
					{
						num27 = num14;
					}
					if (item7.BeamElement != null)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = item7.BeamElement.get_BoundingBox((View)null);
						if (boundingBoxXYZ2 != null && boundingBoxXYZ2.Max.Z > num27)
						{
							num27 = boundingBoxXYZ2.Max.Z;
						}
					}
					double num28 = (num27 - num15).swCnd3aqcXu();
					if (num28 <= 5.0)
					{
						double num29 = (num16 - num15).swCnd3aqcXu();
						if (num29 > 5.0 && num29 < item7.Height - 10.0)
						{
							num28 = num29;
						}
					}
					if (num16 < num27 - item7.Height * 0.8 / 304.8 || num28 <= 5.0 || num28 >= item7.Height - 10.0)
					{
						continue;
					}
					double num30 = Math.Max(0.0, num23);
					double num31 = Math.Min(item7.Length, num24);
					if (!(num24 < item7.Length - Math.Max(200.0, item7.RightSupportWidth + 50.0)))
					{
						num31 = item7.Length;
					}
					if (!(num23 > Math.Max(200.0, item7.LeftSupportWidth + 50.0)) && item7.Index == 0)
					{
						num30 = 0.0;
					}
					double num32 = num31 - num30;
					if (!(num32 < 20.0))
					{
						BeamDropInfo item = new BeamDropInfo
						{
							DistanceFromStart = Math.Round(num30),
							DropLength = Math.Round(num32),
							DropDepth = Math.Round(num28),
							RemainingHeight = Math.Round(item7.Height - num28),
							OpeningId = d22ZYjFo6uL.Id
						};
						if (item7.DropInfos == null)
						{
							item7.DropInfos = new List<BeamDropInfo>();
						}
						if (!item7.DropInfos.Any((BeamDropInfo d) => d.OpeningId == d22ZYjFo6uL.Id))
						{
							item7.DropInfos.Add(item);
						}
					}
				}
			}
			foreach (BeamSpanModel item9 in list_3)
			{
				if (item9.DropInfos != null && item9.DropInfos.Count > 1)
				{
					item9.DropInfos = item9.DropInfos.OrderBy((BeamDropInfo d) => d.DistanceFromStart).ToList();
				}
			}
		}
		catch
		{
		}
	}

	private void ND7UZDO6OUV(Document document_0, List<FamilyInstance> list_2, List<BeamSpanModel> list_3, XYZ xyz_0)
	{
		if (document_0 == null || list_2 == null || list_3 == null || list_3.Count == 0)
		{
			return;
		}
		try
		{
			Dictionary<ElementId, (FamilyInstance, HashSet<ElementId>)> dictionary = new Dictionary<ElementId, (FamilyInstance, HashSet<ElementId>)>();
			HashSet<ElementId> hashSet = new HashSet<ElementId>(from b in list_2
				where b != null
				select b.Id);
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			xYZ = ((!xYZ.IsZeroLength()) ? xYZ.Normalize() : XYZ.BasisX);
			foreach (FamilyInstance item3 in list_2)
			{
				if (item3 == null)
				{
					continue;
				}
				try
				{
					ICollection<ElementId> cuttingVoidInstances = InstanceVoidCutUtils.GetCuttingVoidInstances(item3);
					if (cuttingVoidInstances != null)
					{
						foreach (ElementId item4 in cuttingVoidInstances)
						{
							if (!(item4 == null) && !(item4 == ElementId.InvalidElementId) && document_0.GetElement(item4) is FamilyInstance item)
							{
								if (!dictionary.TryGetValue(item4, out var value))
								{
									value = (item, new HashSet<ElementId>());
								}
								value.Item2.Add(item3.Id);
								dictionary[item4] = value;
							}
						}
					}
				}
				catch
				{
				}
				try
				{
					ICollection<ElementId> joinedElements = JoinGeometryUtils.GetJoinedElements(document_0, item3);
					if (joinedElements == null)
					{
						continue;
					}
					foreach (ElementId item5 in joinedElements)
					{
						if (!(item5 == null) && !(item5 == ElementId.InvalidElementId) && document_0.GetElement(item5) is FamilyInstance familyInstance && T3VUZbbsgom(familyInstance))
						{
							if (!dictionary.TryGetValue(item5, out var value2))
							{
								value2 = (familyInstance, new HashSet<ElementId>());
							}
							value2.Item2.Add(item3.Id);
							dictionary[item5] = value2;
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				List<BoundingBoxXYZ> list = (from b in list_2
					select ((Element)b).get_BoundingBox((View)null) into bb
					where bb != null
					select bb).ToList();
				double num = ((list.Count <= 0) ? (-1000.0) : (list.Min((BoundingBoxXYZ bb) => bb.Min.X) - 1.0));
				double num2 = ((list.Count <= 0) ? (-1000.0) : (list.Min((BoundingBoxXYZ bb) => bb.Min.Y) - 1.0));
				double num3 = ((list.Count <= 0) ? (-1000.0) : (list.Min((BoundingBoxXYZ bb) => bb.Min.Z) - 1.0));
				double num4 = ((list.Count <= 0) ? 1000.0 : (list.Max((BoundingBoxXYZ bb) => bb.Max.X) + 1.0));
				double num5 = ((list.Count <= 0) ? 1000.0 : (list.Max((BoundingBoxXYZ bb) => bb.Max.Y) + 1.0));
				double num6 = ((list.Count <= 0) ? 1000.0 : (list.Max((BoundingBoxXYZ bb) => bb.Max.Z) + 1.0));
				if (vrhUZ0A6EeZ == null)
				{
					ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
					{
						BuiltInCategory.OST_StructuralFraming,
						BuiltInCategory.OST_GenericModel
					});
					vrhUZ0A6EeZ = (from FamilyInstance fi in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).WherePasses(filter)
						where T3VUZbbsgom(fi)
						select fi).ToList();
				}
				foreach (FamilyInstance item6 in vrhUZ0A6EeZ)
				{
					if (item6 == null || !item6.IsValidObject || dictionary.ContainsKey(item6.Id))
					{
						continue;
					}
					HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
					bool flag = false;
					try
					{
						ICollection<ElementId> elementsBeingCut = InstanceVoidCutUtils.GetElementsBeingCut(item6);
						if (elementsBeingCut != null && elementsBeingCut.Count > 0)
						{
							foreach (ElementId item7 in elementsBeingCut)
							{
								if (hashSet.Contains(item7))
								{
									hashSet2.Add(item7);
								}
							}
							if (hashSet2.Count == 0)
							{
								flag = true;
							}
						}
					}
					catch
					{
					}
					if (flag)
					{
						continue;
					}
					if (hashSet2.Count <= 0)
					{
						try
						{
							Transform transform = item6.GetTransform();
							XYZ xYZ2 = new XYZ(transform.BasisY.X, transform.BasisY.Y, 0.0);
							if (!xYZ2.IsZeroLength())
							{
								xYZ2 = xYZ2.Normalize();
								if (Math.Abs(xYZ2.DotProduct(xYZ)) < 0.85)
								{
									continue;
								}
							}
						}
						catch
						{
						}
						List<XYZ> list2 = EXSUZv5TBdd(item6, document_0);
						if (list2 != null && list2.Count > 0)
						{
							double num7 = list2.Min((XYZ p) => p.X);
							double num8 = list2.Max((XYZ p) => p.X);
							double num9 = list2.Min((XYZ p) => p.Y);
							double num10 = list2.Max((XYZ p) => p.Y);
							double num11 = list2.Min((XYZ p) => p.Z);
							double num12 = list2.Max((XYZ p) => p.Z);
							bool num13 = !(num8 < num) && num7 <= num4;
							bool flag2 = !(num10 < num2) && num9 <= num5;
							bool flag3 = !(num12 < num3) && num11 <= num6;
							if (num13 & flag2 & flag3)
							{
								dictionary[item6.Id] = (item6, hashSet2);
							}
						}
					}
					else
					{
						dictionary[item6.Id] = (item6, hashSet2);
					}
				}
			}
			catch
			{
			}
			if (dictionary.Count == 0)
			{
				return;
			}
			double num14 = double.MinValue;
			foreach (FamilyInstance item8 in list_2)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item8).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && boundingBoxXYZ.Max.Z > num14)
				{
					num14 = boundingBoxXYZ.Max.Z;
				}
			}
			foreach (KeyValuePair<ElementId, (FamilyInstance, HashSet<ElementId>)> item9 in dictionary)
			{
				FamilyInstance lVNZYPT82Zx = item9.Value.Item1;
				HashSet<ElementId> lMQZYZYUIJT = item9.Value.Item2;
				List<XYZ> list3 = EXSUZv5TBdd(lVNZYPT82Zx, document_0);
				if (list3 == null || list3.Count == 0)
				{
					continue;
				}
				double num15 = list3.Min((XYZ p) => p.Z);
				double num16 = list3.Max((XYZ p) => p.Z);
				foreach (BeamSpanModel item10 in list_3)
				{
					if (item10.Length <= 50.0 || (lMQZYZYUIJT != null && lMQZYZYUIJT.Count > 0 && (item10.BeamElement == null || !lMQZYZYUIJT.Contains(item10.BeamElement.Id)) && (item10.AdditionalBeamElements == null || !item10.AdditionalBeamElements.Any((Element eb) => eb != null && lMQZYZYUIJT.Contains(eb.Id)))))
					{
						continue;
					}
					XYZ xYZ3 = new XYZ(item10.StartPoint.X, item10.StartPoint.Y, 0.0);
					XYZ xYZ4 = item10.EndPoint - item10.StartPoint;
					XYZ xYZ5 = new XYZ(xYZ4.X, xYZ4.Y, 0.0);
					xYZ5 = ((!xYZ5.IsZeroLength()) ? xYZ5.Normalize() : xYZ);
					XYZ source = new XYZ(0.0 - xYZ5.Y, xYZ5.X, 0.0);
					double num17 = double.MaxValue;
					double num18 = double.MinValue;
					double num19 = double.MaxValue;
					double num20 = double.MinValue;
					foreach (XYZ item11 in list3)
					{
						XYZ xYZ6 = new XYZ(item11.X, item11.Y, 0.0) - xYZ3;
						double num21 = xYZ6.DotProduct(xYZ5);
						if (!(num21 >= num17))
						{
							num17 = num21;
						}
						if (!(num21 <= num18))
						{
							num18 = num21;
						}
						double num22 = xYZ6.DotProduct(source);
						if (!(num22 >= num19))
						{
							num19 = num22;
						}
						if (num22 > num20)
						{
							num20 = num22;
						}
					}
					double num23 = num17.swCnd3aqcXu();
					double num24 = num18.swCnd3aqcXu();
					if (num24 - num23 < 20.0)
					{
						continue;
					}
					double num25 = ((item10.Width <= 0.0) ? 220.0 : item10.Width) + 50.0;
					double num26 = num19.swCnd3aqcXu();
					if (num20.swCnd3aqcXu() < 0.0 - num25 || num26 > num25 || num24 <= 5.0 || num23 >= item10.Length - 5.0)
					{
						continue;
					}
					double num27 = Math.Max(item10.StartPoint.Z, item10.EndPoint.Z);
					if (!(num14 <= double.MinValue) && num14 > num27)
					{
						num27 = num14;
					}
					if (item10.BeamElement != null)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = item10.BeamElement.get_BoundingBox((View)null);
						if (boundingBoxXYZ2 != null && boundingBoxXYZ2.Max.Z > num27)
						{
							num27 = boundingBoxXYZ2.Max.Z;
						}
					}
					double num28 = (num27 - num15).swCnd3aqcXu();
					if (num28 <= 5.0)
					{
						double num29 = (num16 - num15).swCnd3aqcXu();
						if (num29 > 5.0 && num29 < item10.Height - 10.0)
						{
							num28 = num29;
						}
					}
					if (num16 < num27 - item10.Height * 0.8 / 304.8 || num28 <= 5.0 || num28 >= item10.Height - 10.0)
					{
						continue;
					}
					double num30 = Math.Max(0.0, num23);
					double num31 = Math.Min(item10.Length, num24);
					if (!(num24 < item10.Length - Math.Max(200.0, item10.RightSupportWidth + 50.0)))
					{
						num31 = item10.Length;
					}
					if (!(num23 > Math.Max(200.0, item10.LeftSupportWidth + 50.0)) && item10.Index == 0)
					{
						num30 = 0.0;
					}
					double num32 = num31 - num30;
					if (!(num32 < 20.0))
					{
						BeamDropInfo item2 = new BeamDropInfo
						{
							DistanceFromStart = Math.Round(num30),
							DropLength = Math.Round(num32),
							DropDepth = Math.Round(num28),
							RemainingHeight = Math.Round(item10.Height - num28),
							OpeningId = lVNZYPT82Zx.Id
						};
						if (item10.DropInfos == null)
						{
							item10.DropInfos = new List<BeamDropInfo>();
						}
						if (!item10.DropInfos.Any((BeamDropInfo d) => d.OpeningId == lVNZYPT82Zx.Id))
						{
							item10.DropInfos.Add(item2);
						}
					}
				}
			}
			foreach (BeamSpanModel item12 in list_3)
			{
				if (item12.DropInfos != null && item12.DropInfos.Count > 1)
				{
					item12.DropInfos = item12.DropInfos.OrderBy((BeamDropInfo d) => d.DistanceFromStart).ToList();
				}
			}
		}
		catch
		{
		}
	}

	public static bool T3VUZbbsgom(object object_1)
	{
		if (object_1 is FamilyInstance familyInstance)
		{
			if (!(familyInstance.Location is LocationCurve))
			{
				try
				{
					FamilySymbol symbol = familyInstance.Symbol;
					object obj;
					if (symbol != null)
					{
						obj = symbol.FamilyName;
						if (obj != null)
						{
							goto IL_002f;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_002f;
					IL_00b9:
					object obj2;
					if (((string)obj2).IndexOf("HT_HaCote_WC", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					if (familyInstance.Symbol?.Family != null)
					{
						Parameter parameter = ((Element)familyInstance.Symbol.Family).get_Parameter(BuiltInParameter.FAMILY_ALLOW_CUT_WITH_VOIDS);
						if (parameter != null && parameter.AsInteger() == 1 && familyInstance.LookupParameter("CutWidth") != null && familyInstance.LookupParameter("CutHeight") != null && familyInstance.LookupParameter("CutDepth") != null)
						{
							return true;
						}
					}
					goto end_IL_001e;
					IL_002f:
					string text = (string)obj;
					string text2 = familyInstance.Name ?? "";
					if (text.IndexOf("HT_BeamVoidCutter", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("HT_UniversalVoidCutter", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("HT_BeamVoidCutter", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("HT_UniversalVoidCutter", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					if (parameter2 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = parameter2.AsString();
						if (obj2 != null)
						{
							goto IL_00b9;
						}
					}
					obj2 = "";
					goto IL_00b9;
					end_IL_001e:;
				}
				catch
				{
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private List<XYZ> EXSUZv5TBdd(FamilyInstance familyInstance_0, Document document_0)
	{
		if (familyInstance_0 != null)
		{
			long key = familyInstance_0.Id.bqynAg4Pog4();
			if (!WcaUZ2ts7QH.TryGetValue(key, out var value))
			{
				List<XYZ> list = PXNUZBwvWIk(familyInstance_0, document_0);
				WcaUZ2ts7QH[key] = list;
				return list;
			}
			return value;
		}
		return new List<XYZ>();
	}

	private List<XYZ> PXNUZBwvWIk(FamilyInstance familyInstance_0, Document document_0)
	{
		List<XYZ> list = new List<XYZ>();
		if (familyInstance_0 != null)
		{
			try
			{
				double num = familyInstance_0.LookupParameter("CutWidth")?.AsDouble() ?? 0.0;
				double num2 = familyInstance_0.LookupParameter("CutHeight")?.AsDouble() ?? 0.0;
				double num3 = familyInstance_0.LookupParameter("CutDepth")?.AsDouble() ?? 0.0;
				if (!(num <= 0.0001) && num2 > 0.0001 && num3 > 0.0001)
				{
					Transform transform = familyInstance_0.GetTransform();
					double num4 = num / 2.0;
					double num5 = num2 / 2.0;
					list.Add(transform.OfPoint(new XYZ(0.0 - num4, 0.0 - num5, 0.0)));
					list.Add(transform.OfPoint(new XYZ(num4, 0.0 - num5, 0.0)));
					list.Add(transform.OfPoint(new XYZ(0.0 - num4, num5, 0.0)));
					list.Add(transform.OfPoint(new XYZ(num4, num5, 0.0)));
					list.Add(transform.OfPoint(new XYZ(0.0 - num4, 0.0 - num5, num3)));
					list.Add(transform.OfPoint(new XYZ(num4, 0.0 - num5, num3)));
					list.Add(transform.OfPoint(new XYZ(0.0 - num4, num5, num3)));
					list.Add(transform.OfPoint(new XYZ(num4, num5, num3)));
					return list;
				}
			}
			catch
			{
			}
			try
			{
				Options options = new Options
				{
					ComputeReferences = false,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
				if (geometryElement != null)
				{
					foreach (GeometryObject item in geometryElement)
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							if (!(item is Solid { Edges: not null } solid) || solid.Edges.Size <= 0)
							{
								continue;
							}
							foreach (Edge edge in solid.Edges)
							{
								using Curve curve = edge.AsCurve();
								if (curve != null)
								{
									list.Add(curve.GetEndPoint(0));
									list.Add(curve.GetEndPoint(1));
								}
							}
							continue;
						}
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (!(instanceGeometry != null))
						{
							continue;
						}
						foreach (GeometryObject item2 in instanceGeometry)
						{
							if (!(item2 is Solid { Edges: not null } solid2) || solid2.Edges.Size <= 0)
							{
								continue;
							}
							foreach (Edge edge2 in solid2.Edges)
							{
								using Curve curve2 = edge2.AsCurve();
								if (curve2 != null)
								{
									list.Add(curve2.GetEndPoint(0));
									list.Add(curve2.GetEndPoint(1));
								}
							}
						}
					}
					if (list.Count > 0)
					{
						return list;
					}
				}
			}
			catch
			{
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null) ?? ((document_0?.ActiveView == null) ? null : ((Element)familyInstance_0).get_BoundingBox(document_0.ActiveView));
				if (boundingBoxXYZ != null)
				{
					return aO0UZwU6A3Y(boundingBoxXYZ);
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	private List<XYZ> OfMUZGEZN2M(Opening opening_0, Document document_0)
	{
		if (opening_0 != null)
		{
			long key = opening_0.Id.bqynAg4Pog4();
			if (!TaSUZXpmcQp.TryGetValue(key, out var value))
			{
				List<XYZ> list = E4OUZheY4BJ(opening_0, document_0);
				TaSUZXpmcQp[key] = list;
				return list;
			}
			return value;
		}
		return new List<XYZ>();
	}

	private List<XYZ> E4OUZheY4BJ(Opening opening_0, Document document_0)
	{
		List<XYZ> list = new List<XYZ>();
		if (opening_0 != null)
		{
			try
			{
				CurveArray boundaryCurves = opening_0.BoundaryCurves;
				if (boundaryCurves != null && boundaryCurves.Size > 0)
				{
					foreach (Curve item in boundaryCurves)
					{
						if (!(item == null))
						{
							list.Add(item.GetEndPoint(0));
							list.Add(item.GetEndPoint(1));
						}
					}
					if (list.Count > 0)
					{
						return list;
					}
				}
			}
			catch
			{
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)opening_0).get_BoundingBox((View)null) ?? ((document_0?.ActiveView == null) ? null : ((Element)opening_0).get_BoundingBox(document_0.ActiveView));
				if (boundingBoxXYZ != null)
				{
					list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z));
					list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z));
					list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z));
					list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z));
					list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z));
					list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z));
					list.Add(new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z));
					list.Add(new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	private List<XYZ> aO0UZwU6A3Y(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		List<XYZ> list = new List<XYZ>();
		if (boundingBoxXYZ_0 != null)
		{
			list.Add(new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z));
			list.Add(new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z));
			return list;
		}
		return list;
	}

	private List<List<FamilyInstance>> GroupConnectedBeams(Document doc, List<FamilyInstance> allBeams)
	{
		if (allBeams.Count != 0)
		{
			List<qi9a3HZFI0UGL6AyjIGh> list = new List<qi9a3HZFI0UGL6AyjIGh>();
			foreach (FamilyInstance allBeam in allBeams)
			{
				if (!(allBeam.Location is LocationCurve { Curve: Line curve }))
				{
					continue;
				}
				qi9a3HZFI0UGL6AyjIGh qi9a3HZFI0UGL6AyjIGh2 = new qi9a3HZFI0UGL6AyjIGh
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
				qi9a3HZFI0UGL6AyjIGh2.Mark = (string)obj;
				qi9a3HZFI0UGL6AyjIGh2.Direction = curve.Direction;
				qi9a3HZFI0UGL6AyjIGh2.Processed = false;
				list.Add(qi9a3HZFI0UGL6AyjIGh2);
			}
			List<List<FamilyInstance>> list2 = new List<List<FamilyInstance>>();
			{
				foreach (qi9a3HZFI0UGL6AyjIGh item in list)
				{
					if (item.Processed)
					{
						continue;
					}
					List<qi9a3HZFI0UGL6AyjIGh> list3 = new List<qi9a3HZFI0UGL6AyjIGh> { item };
					item.Processed = true;
					bool flag = true;
					while (flag)
					{
						flag = false;
						foreach (qi9a3HZFI0UGL6AyjIGh item2 in list)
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
							foreach (qi9a3HZFI0UGL6AyjIGh item3 in list3)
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
						XYZ MeTZYvpvHHm = list3[0].Direction;
						XYZ E7TZYbK4qTm = list3[0].StartPoint;
						list3 = list3.OrderBy((qi9a3HZFI0UGL6AyjIGh b) => (b.StartPoint - E7TZYbK4qTm).DotProduct(MeTZYvpvHHm)).ToList();
					}
					list2.Add(list3.Select((qi9a3HZFI0UGL6AyjIGh b) => b.Instance).ToList());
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
		if (element != null)
		{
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
				if (element.GroupId != null && element.GroupId != ElementId.InvalidElementId)
				{
					Element element2 = element.Document.GetElement(element.GroupId);
					if (element2 != null && element2.LevelId != ElementId.InvalidElementId && element.Document.GetElement(element2.LevelId) is Level level3)
					{
						return level3.Name;
					}
				}
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double lv7ZYGnwoyw = boundingBoxXYZ.Max.Z;
						Level level4 = (from Level l in new FilteredElementCollector(element.Document).OfClass(typeof(Level))
							orderby Math.Abs(l.Elevation - lv7ZYGnwoyw)
							select l).FirstOrDefault();
						if (level4 != null)
						{
							return level4.Name;
						}
					}
				}
				catch
				{
				}
				return "Unknown";
			}
			return level.Name;
		}
		return "Unknown";
	}

	internal static bool uy5K6FwZpZEKe3M6pWCb()
	{
		return hQC7PFwZdYDRnis93m2F == null;
	}
}
