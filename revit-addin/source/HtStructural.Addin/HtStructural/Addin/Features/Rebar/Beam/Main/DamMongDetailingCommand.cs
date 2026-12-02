using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Beam.DamMong;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DamMongDetailing", Text = "Vẽ Thép Dầm Móng", Tooltip = "Bố trí thép dầm móng chi tiết (Dọc/Đai/Giá) với giao diện trực quan", Panel = "Rebar", Order = 14)]
public class DamMongDetailingCommand : IExternalCommand
{
	private class vF1dO6ZAMY3AYvJHI362
	{
		[CompilerGenerated]
		private double DkxZA9RLuRi;

		[CompilerGenerated]
		private XYZ RwGZAxIoeed;

		[CompilerGenerated]
		private double NipZAmCOXmy;

		[CompilerGenerated]
		private double WxmZAjbl8Bv;

		[CompilerGenerated]
		private double RxiZANrdG77;

		[CompilerGenerated]
		private double RBNZAc2dGM2;

		[CompilerGenerated]
		private bool V3WZATxESPK;

		[CompilerGenerated]
		private Element WYHZA3BfoZd;

		internal static object tT0ZMuXKZsjvDWWyqb07;

		public double CenterParam
		{
			[CompilerGenerated]
			get
			{
				return DkxZA9RLuRi;
			}
			[CompilerGenerated]
			set
			{
				DkxZA9RLuRi = value;
			}
		}

		public XYZ CenterPoint
		{
			[CompilerGenerated]
			get
			{
				return RwGZAxIoeed;
			}
			[CompilerGenerated]
			set
			{
				RwGZAxIoeed = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return NipZAmCOXmy;
			}
			[CompilerGenerated]
			set
			{
				NipZAmCOXmy = value;
			}
		}

		public double SectionWidth
		{
			[CompilerGenerated]
			get
			{
				return WxmZAjbl8Bv;
			}
			[CompilerGenerated]
			set
			{
				WxmZAjbl8Bv = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return RxiZANrdG77;
			}
			[CompilerGenerated]
			set
			{
				RxiZANrdG77 = value;
			}
		}

		public double SectionHeight
		{
			[CompilerGenerated]
			get
			{
				return RBNZAc2dGM2;
			}
			[CompilerGenerated]
			set
			{
				RBNZAc2dGM2 = value;
			}
		}

		public bool IsBeam
		{
			[CompilerGenerated]
			get
			{
				return V3WZATxESPK;
			}
			[CompilerGenerated]
			set
			{
				V3WZATxESPK = value;
			}
		}

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return WYHZA3BfoZd;
			}
			[CompilerGenerated]
			set
			{
				WYHZA3BfoZd = value;
			}
		}

		internal static bool UgDYIrXKP73350wfNVja()
		{
			return tT0ZMuXKZsjvDWWyqb07 == null;
		}
	}

	private class g4irGgZAZFH52FpJaaFT
	{
		[CompilerGenerated]
		private FamilyInstance rIxZAP9aW5u;

		[CompilerGenerated]
		private XYZ lJDZARAJvYl;

		[CompilerGenerated]
		private XYZ cvfZAJWD6Ka;

		[CompilerGenerated]
		private double ltyZADHr6rw;

		[CompilerGenerated]
		private double Is8ZAbqsPwp;

		[CompilerGenerated]
		private string ePuZAvR4mvS;

		[CompilerGenerated]
		private XYZ QwsZABGbIJJ;

		[CompilerGenerated]
		private bool Me4ZAGh5tdO;

		private static object dW3TbPXKJ5d9GF3qUje5;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return rIxZAP9aW5u;
			}
			[CompilerGenerated]
			set
			{
				rIxZAP9aW5u = value;
			}
		}

		public XYZ StartPoint
		{
			[CompilerGenerated]
			get
			{
				return lJDZARAJvYl;
			}
			[CompilerGenerated]
			set
			{
				lJDZARAJvYl = value;
			}
		}

		public XYZ EndPoint
		{
			[CompilerGenerated]
			get
			{
				return cvfZAJWD6Ka;
			}
			[CompilerGenerated]
			set
			{
				cvfZAJWD6Ka = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return ltyZADHr6rw;
			}
			[CompilerGenerated]
			set
			{
				ltyZADHr6rw = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return Is8ZAbqsPwp;
			}
			[CompilerGenerated]
			set
			{
				Is8ZAbqsPwp = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return ePuZAvR4mvS;
			}
			[CompilerGenerated]
			set
			{
				ePuZAvR4mvS = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return QwsZABGbIJJ;
			}
			[CompilerGenerated]
			set
			{
				QwsZABGbIJJ = value;
			}
		}

		public bool Processed
		{
			[CompilerGenerated]
			get
			{
				return Me4ZAGh5tdO;
			}
			[CompilerGenerated]
			set
			{
				Me4ZAGh5tdO = value;
			}
		}

		internal static bool MTJ7OYXKD4TjCupTujVL()
		{
			return dW3TbPXKJ5d9GF3qUje5 == null;
		}
	}

	private class sNYRmEZAhKTH34JoyNDK : ISelectionFilter
	{
		private static object O90KGRXKveNkqXnrkqp5;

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

		internal static bool V5JcZBXKBB2YSBZ7dv9d()
		{
			return O90KGRXKveNkqXnrkqp5 == null;
		}
	}

	private class lcPHW8ZAwjnVSwZauJ8E : ISelectionFilter
	{
		private static object PYcWrDXKhk6bD9HwZfmj;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001330 || num == -2000100 || num == -2001320)
			{
				return true;
			}
			return num == -2001300;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool caSGskXKwcJwNp39uDWg()
		{
			return PYcWrDXKhk6bD9HwZfmj == null;
		}
	}

	private static object wM3BjowZOO4rvN1oWVkV;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document OVQZA62uXun = activeUIDocument.Document;
		try
		{
			if (LicenseGuard.BjWnYDo19to(bool_1: true, bool_2: false, out var string_1))
			{
				activeUIDocument.RefreshActiveView();
				IList<Reference> source;
				try
				{
					source = activeUIDocument.Selection.PickObjects(ObjectType.Element, new sNYRmEZAhKTH34JoyNDK(), Strings.Common_Msg_SelectDamMong);
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return Result.Cancelled;
				}
				List<FamilyInstance> list = (from r in source
					select OVQZA62uXun.GetElement(r) as FamilyInstance into x
					where x != null
					select x).ToList();
				if (list.Count == 0)
				{
					return Result.Failed;
				}
				bool bool_ = false;
				TaskDialog taskDialog = new TaskDialog("Tuy chon goi do");
				taskDialog.MainInstruction = "Chon uu tien goi do tai vi tri Mong/Cot chung:";
				taskDialog.MainContent = "Khi Dam Mong giao voi ca Mong va Cot tai cung vi tri,\ntool se uu tien chon loai goi do theo lua chon ben duoi.";
				taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Uu tien Mong (Foundation)", "Tai vi tri Mong/Cot chung, chon Mong lam goi do (Mac dinh)");
				taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Uu tien Cot (Column)", "Tai vi tri Mong/Cot chung, chon Cot lam goi do");
				taskDialog.DefaultButton = TaskDialogResult.CommandLink1;
				if (taskDialog.Show() == TaskDialogResult.CommandLink2)
				{
					bool_ = true;
				}
				List<List<FamilyInstance>> list2 = GroupConnectedBeams(OVQZA62uXun, list);
				if (list2.Count != 0)
				{
					BeamDetailingModel beamDetailingModel = new BeamDetailingModel();
					int num = 0;
					foreach (List<FamilyInstance> item in list2)
					{
						if (item.Count == 0 || !(item[0].Location is LocationCurve { Curve: Line curve }))
						{
							continue;
						}
						XYZ GklZA0q8SNC = curve.Direction;
						XYZ VuJZAXSlWqA = curve.GetEndPoint(0);
						List<FamilyInstance> list3 = item.OrderBy((FamilyInstance b) => ((b.Location as LocationCurve).Curve.GetEndPoint(0) - VuJZAXSlWqA).DotProduct(GklZA0q8SNC)).ToList();
						L0nU3XgfDt9(OVQZA62uXun, list3, out var list_, out var _, bool_);
						BeamDetailingModel beamDetailingModel2 = NDaU3S57a98(OVQZA62uXun, list3, list_);
						if (beamDetailingModel2 != null && beamDetailingModel2.Spans.Count != 0)
						{
							BeamGroupModel beamGroupModel = new BeamGroupModel
							{
								Index = num,
								Name = CreateGroupName(list3),
								Direction = DetermineGroupDirection(list3),
								BeamWidth = beamDetailingModel2.BeamWidth,
								BeamHeight = beamDetailingModel2.BeamHeight,
								Cover = beamDetailingModel2.Cover,
								Spans = beamDetailingModel2.Spans,
								SupportLabels = beamDetailingModel2.SupportLabels,
								RebarSets = beamDetailingModel2.RebarSets,
								StructuralStirrupList = beamDetailingModel2.StructuralStirrupList,
								SecondaryBeams = beamDetailingModel2.SecondaryBeams,
								HostElement = list3.FirstOrDefault(),
								BeamElementIds = list3.Select((FamilyInstance b) => b.Id).ToList()
							};
							beamGroupModel.puenbgQ8S64();
							beamDetailingModel.BeamGroups.Add(beamGroupModel);
							num++;
						}
					}
					if (beamDetailingModel.BeamGroups.Count == 0)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAnalyzeBeamSpan);
						return Result.Failed;
					}
					BeamGroupModel beamGroupModel2 = beamDetailingModel.BeamGroups[0];
					beamDetailingModel.Spans = beamGroupModel2.Spans;
					beamDetailingModel.BeamWidth = beamGroupModel2.BeamWidth;
					beamDetailingModel.BeamHeight = beamGroupModel2.BeamHeight;
					beamDetailingModel.Cover = beamGroupModel2.Cover;
					beamDetailingModel.SupportLabels = beamGroupModel2.SupportLabels;
					beamDetailingModel.RebarSets = beamGroupModel2.RebarSets;
					beamDetailingModel.StructuralStirrupList = beamGroupModel2.StructuralStirrupList;
					beamDetailingModel.SecondaryBeams = beamGroupModel2.SecondaryBeams;
					beamDetailingModel.HostElement = beamGroupModel2.HostElement;
					beamDetailingModel.HostMark = beamGroupModel2.Name;
					BeamSettingViewModel beamSettingViewModel = new BeamSettingViewModel(activeUIDocument, OVQZA62uXun, beamDetailingModel);
					DamMongDetailingWindow damMongDetailingWindow = new DamMongDetailingWindow();
					damMongDetailingWindow.DataContext = beamSettingViewModel;
					WindowOwnerHelper.SetRevitOwner(damMongDetailingWindow, application);
					activeUIDocument.Selection.SetElementIds(new List<ElementId>());
					damMongDetailingWindow.ShowDialog();
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "HtStructural_DamMong_Command_Debug.txt");
					File.AppendAllText(path, $"\n=== {DateTime.Now} ===\n");
					File.AppendAllText(path, $"ShouldCreateRebar: {damMongDetailingWindow.ShouldCreateRebar}\n");
					if (!damMongDetailingWindow.ShouldCreateRebar)
					{
						File.AppendAllText(path, "User cancelled (ShouldCreateRebar = false)\n");
					}
					else
					{
						try
						{
							File.AppendAllText(path, "About to call CreateReinforcement...\n");
							beamSettingViewModel.CreateReinforcement();
							File.AppendAllText(path, "CreateReinforcement completed successfully\n");
						}
						catch (Exception ex2)
						{
							File.AppendAllText(path, $"CreateReinforcement FAILED: {ex2.Message}\n{ex2.StackTrace}\n");
							TaskDialog.Show(Strings.Common_Msg_RebarCreateError, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
							throw;
						}
					}
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAnalyzeBeamGroup);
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
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	private void L0nU3XgfDt9(Document document_0, List<FamilyInstance> list_0, out List<Element> list_1, out List<SecondaryBeamInfo> list_2, bool bool_0 = false)
	{
		list_1 = new List<Element>();
		list_2 = new List<SecondaryBeamInfo>();
		List<ElementId> HIUZA1Gu9kr = list_0.Select((FamilyInstance b) => b.Id).ToList();
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (FamilyInstance item2 in list_0)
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
		double num2 = 2.0;
		double z = boundingBoxXYZ.Min.Z;
		double z2 = boundingBoxXYZ.Max.Z;
		Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, boundingBoxXYZ.Min.Z - num2), new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, boundingBoxXYZ.Max.Z + num2));
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralFoundation
		});
		List<Element> collection = (from x in new FilteredElementCollector(document_0, document_0.ActiveView.Id).WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(filter).OfClass(typeof(FamilyInstance))
			where !HIUZA1Gu9kr.Contains(x.Id)
			select x).ToList();
		ElementCategoryFilter filter2 = new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation);
		List<Element> collection2 = (from x in new FilteredElementCollector(document_0, document_0.ActiveView.Id).WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(filter2).WhereElementIsNotElementType()
			where !(x is FamilyInstance)
			where !HIUZA1Gu9kr.Contains(x.Id)
			select x).ToList();
		List<Element> list = new List<Element>();
		list.AddRange(collection);
		list.AddRange(collection2);
		if (!(list_0[0].Location is LocationCurve { Curve: Line curve }))
		{
			return;
		}
		XYZ endPoint = curve.GetEndPoint(0);
		XYZ endPoint2 = curve.GetEndPoint(1);
		XYZ xYZ = new XYZ(endPoint.X, endPoint.Y, 0.0);
		XYZ xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, 0.0);
		Line.CreateBound(xYZ, xYZ2);
		XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
		XYZ xYZ4 = xYZ;
		List<(double, double)> list2 = new List<(double, double)>();
		foreach (Element item3 in list)
		{
			Category category = item3.Category;
			if (category == null || category.Id.bqynAg4Pog4() != -2001300 || !qFWU30mMJLo(document_0, item3))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ3 = NoZU323fHpy(item3) ?? item3.get_BoundingBox((View)null);
			if (boundingBoxXYZ3 == null)
			{
				continue;
			}
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			XYZ[] array = new XYZ[4]
			{
				new XYZ(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Min.Y, 0.0),
				new XYZ(boundingBoxXYZ3.Max.X, boundingBoxXYZ3.Min.Y, 0.0),
				new XYZ(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.Y, 0.0),
				new XYZ(boundingBoxXYZ3.Max.X, boundingBoxXYZ3.Max.Y, 0.0)
			};
			for (int num5 = 0; num5 < array.Length; num5++)
			{
				double num6 = (array[num5] - xYZ4).DotProduct(xYZ3);
				if (!(num6 >= num3))
				{
					num3 = num6;
				}
				if (!(num6 <= num4))
				{
					num4 = num6;
				}
			}
			list2.Add((num3, num4));
		}
		if (list2.Count > 0)
		{
			List<(double, double)> list3 = new List<(double, double)>();
			List<(double, double)> list4 = list2.OrderBy(((double MinParam, double MaxParam) r) => r.MinParam).ToList();
			(double, double) item = list4[0];
			for (int num7 = 1; num7 < list4.Count; num7++)
			{
				if (list4[num7].Item1 > item.Item2 + 1.0)
				{
					list3.Add(item);
					item = list4[num7];
				}
				else
				{
					item.Item2 = Math.Max(item.Item2, list4[num7].Item2);
				}
			}
			list3.Add(item);
			list2 = list3;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
		handler.AppendLiteral("=== DamMong ScanForSupports Debug ");
		handler.AppendFormatted(DateTime.Now);
		handler.AppendLiteral(" ===");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
		handler.AppendLiteral("Total candidates: ");
		handler.AppendFormatted(list.Count);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
		handler.AppendLiteral("  FI candidates: ");
		handler.AppendFormatted(Enumerable.Count(list, (Element c) => c is FamilyInstance));
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
		handler.AppendLiteral("  Floor candidates: ");
		handler.AppendFormatted(Enumerable.Count(list, (Element c) => !(c is FamilyInstance)));
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("  Foundation category: ");
		handler.AppendFormatted(Enumerable.Count(list, (Element c) =>
		{
			Category category3 = c.Category;
			return category3 != null && category3.Id.bqynAg4Pog4() == -2001300;
		}));
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("BTM Axis Ranges count: ");
		handler.AppendFormatted(list2.Count);
		stringBuilder8.AppendLine(ref handler);
		for (int num8 = 0; num8 < list2.Count; num8++)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 3, stringBuilder2);
			handler.AppendLiteral("  Range[");
			handler.AppendFormatted(num8);
			handler.AppendLiteral("]: MinParam=");
			handler.AppendFormatted(list2[num8].Item1, "F3");
			handler.AppendLiteral(" MaxParam=");
			handler.AppendFormatted(list2[num8].Item2, "F3");
			handler.AppendLiteral(" (ft)");
			stringBuilder9.AppendLine(ref handler);
		}
		List<Tuple<Element, double>> list5 = new List<Tuple<Element, double>>();
		foreach (Element item4 in list)
		{
			BoundingBoxXYZ boundingBoxXYZ4 = item4.get_BoundingBox((View)null);
			if (boundingBoxXYZ4 == null)
			{
				continue;
			}
			double num9 = 0.5;
			if (boundingBoxXYZ4.Min.Z >= z2 + num9 || !(boundingBoxXYZ4.Max.Z > z - num9) || (item4.Category.Id.bqynAg4Pog4() == -2001300 && !qFWU30mMJLo(document_0, item4)))
			{
				continue;
			}
			XYZ xYZ5 = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
			XYZ xYZ6 = new XYZ(xYZ5.X, xYZ5.Y, 0.0);
			double NooZAEXHVam = (xYZ6 - xYZ4).DotProduct(xYZ3);
			double num10 = (xYZ6 - xYZ4).DotProduct(xYZ3);
			double num11 = (xYZ4 + xYZ3 * num10).DistanceTo(xYZ6);
			bool flag = false;
			if (item4.Category.Id.bqynAg4Pog4() == -2001320 && list2.Any(((double MinParam, double MaxParam) r) => !(NooZAEXHVam < r.MinParam - 0.5) && NooZAEXHVam <= r.MaxParam + 0.5))
			{
				continue;
			}
			if (item4.Category.Id.bqynAg4Pog4() != -2001320)
			{
				if (item4.Category.Id.bqynAg4Pog4() != -2001300)
				{
					double num12 = 2.0;
					if (num11 < num12)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else if (item4.Location is LocationCurve { Curve: Line { Direction: var direction } })
			{
				if (!(Math.Abs(new XYZ(direction.X, direction.Y, 0.0).Normalize().DotProduct(xYZ3)) > 0.866))
				{
					flag = true;
				}
				else if (num11 < 1.0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				list5.Add(new Tuple<Element, double>(item4, NooZAEXHVam));
			}
		}
		if (list2.Count > 0)
		{
			Dictionary<int, List<Tuple<Element, double>>> dictionary = new Dictionary<int, List<Tuple<Element, double>>>();
			List<Tuple<Element, double>> list6 = new List<Tuple<Element, double>>();
			foreach (Tuple<Element, double> item5 in list5)
			{
				int num13 = -1;
				for (int num14 = 0; num14 < list2.Count; num14++)
				{
					if (!(item5.Item2 < list2[num14].Item1 - 0.5) && item5.Item2 <= list2[num14].Item2 + 0.5)
					{
						num13 = num14;
						break;
					}
				}
				if (num13 < 0)
				{
					list6.Add(item5);
					continue;
				}
				if (!dictionary.ContainsKey(num13))
				{
					dictionary[num13] = new List<Tuple<Element, double>>();
				}
				dictionary[num13].Add(item5);
			}
			List<Tuple<Element, double>> list7 = new List<Tuple<Element, double>>(list6);
			foreach (KeyValuePair<int, List<Tuple<Element, double>>> item6 in dictionary)
			{
				List<Tuple<Element, double>> value = item6.Value;
				List<Tuple<Element, double>> list8 = value.Where((Tuple<Element, double> e) =>
				{
					int num21 = e.Item1.Category?.Id.bqynAg4Pog4() ?? 0;
					return num21 == -2001330 || num21 == -2000100;
				}).ToList();
				List<Tuple<Element, double>> list9 = value.Where((Tuple<Element, double> e) => (e.Item1.Category?.Id.bqynAg4Pog4() ?? 0) == -2001300).ToList();
				if (!bool_0 || list8.Count <= 0)
				{
					if (bool_0 || list9.Count <= 0)
					{
						list7.AddRange(list9);
						list7.AddRange(list8);
					}
					else
					{
						list7.AddRange(list9);
					}
				}
				else
				{
					list7.AddRange(list8);
				}
			}
			list5 = list7;
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("CandidateInfos after post-filter: ");
		handler.AppendFormatted(list5.Count);
		stringBuilder10.AppendLine(ref handler);
		using (List<Tuple<Element, double>>.Enumerator enumerator3 = list5.GetEnumerator())
		{
			string value3;
			object obj2;
			StringBuilder stringBuilder11;
			Tuple<Element, double> current4;
			string value2;
			for (; enumerator3.MoveNext(); value3 = (string)obj2, stringBuilder2 = stringBuilder, stringBuilder11 = stringBuilder2, handler = new StringBuilder.AppendInterpolatedStringHandler(24, 4, stringBuilder2), handler.AppendLiteral("  param="), handler.AppendFormatted(current4.Item2, "F3"), handler.AppendLiteral("ft cat="), handler.AppendFormatted(value2), handler.AppendLiteral(" fam="), handler.AppendFormatted(value3), handler.AppendLiteral(" id="), handler.AppendFormatted(current4.Item1.Id), stringBuilder11.AppendLine(ref handler))
			{
				current4 = enumerator3.Current;
				Category category2 = current4.Item1.Category;
				object obj;
				if (category2 != null)
				{
					obj = category2.Name;
					if (obj != null)
					{
						goto IL_0bc4;
					}
				}
				else
				{
					obj = null;
				}
				obj = "null";
				goto IL_0bc4;
				IL_0bc4:
				value2 = (string)obj;
				if (current4.Item1 is FamilyInstance { Symbol: var symbol })
				{
					if (symbol != null)
					{
						obj2 = symbol.FamilyName;
						if (obj2 != null)
						{
							continue;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "SysFamily";
				}
				else
				{
					obj2 = "Floor/SysFamily";
				}
			}
		}
		File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "DamMong_ScanSupports_Debug.txt"), stringBuilder.ToString());
		double num15 = 1.0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		List<Tuple<Element, double>> list10 = list5.OrderBy((Tuple<Element, double> x) => x.Item2).ToList();
		double num16 = double.MaxValue;
		double num17 = double.MinValue;
		foreach (FamilyInstance item7 in list_0)
		{
			if (item7.Location is LocationCurve { Curve: Line curve3 })
			{
				XYZ xYZ7 = new XYZ(curve3.GetEndPoint(0).X, curve3.GetEndPoint(0).Y, 0.0);
				XYZ xYZ8 = new XYZ(curve3.GetEndPoint(1).X, curve3.GetEndPoint(1).Y, 0.0);
				double val = (xYZ7 - xYZ4).DotProduct(xYZ3);
				double val2 = (xYZ8 - xYZ4).DotProduct(xYZ3);
				num16 = Math.Min(num16, Math.Min(val, val2));
				num17 = Math.Max(num17, Math.Max(val, val2));
			}
		}
		if (list_0.Count > 0)
		{
			list_0.Max((FamilyInstance b) => GetBeamHeight(b));
		}
		for (int num18 = 0; num18 < list10.Count; num18++)
		{
			if (hashSet.Contains(list10[num18].Item1.Id))
			{
				continue;
			}
			List<Tuple<Element, double>> list11 = new List<Tuple<Element, double>>();
			list11.Add(list10[num18]);
			hashSet.Add(list10[num18].Item1.Id);
			for (int num19 = num18 + 1; num19 < list10.Count && !(Math.Abs(list10[num19].Item2 - list10[num18].Item2) >= num15); num19++)
			{
				list11.Add(list10[num19]);
				hashSet.Add(list10[num19].Item1.Id);
			}
			double num20 = list11.Average((Tuple<Element, double> x) => x.Item2);
			bool flag2 = num20 < num16 + 1.0;
			bool flag3 = num20 > num17 - 1.0;
			Tuple<Element, double> tuple = null;
			Func<Element, int> nBtZAkcvKUW = (Element elem) =>
			{
				int num21 = elem.Category?.Id.bqynAg4Pog4() ?? 0;
				bool flag4 = num21 == -2001330 || num21 == -2000100;
				bool flag5 = num21 == -2001300;
				if (!bool_0)
				{
					if (flag5)
					{
						return 0;
					}
					if (!flag4)
					{
						return 2;
					}
					return 1;
				}
				return (!flag4) ? (flag5 ? 1 : 2) : 0;
			};
			if (!(flag2 | flag3))
			{
				tuple = (from x in list11
					orderby nBtZAkcvKUW(x.Item1), GetBeamHeight(x.Item1) descending
					select x).FirstOrDefault();
			}
			else
			{
				List<Tuple<Element, double>> source = list11.OrderBy((Tuple<Element, double> x) => x.Item2).ToList();
				Tuple<Element, double> tuple2 = ((!flag2) ? source.First() : source.Last());
				Tuple<Element, double> tuple3 = ((!flag2) ? source.Last() : source.First());
				tuple = ((!(Math.Abs(tuple2.Item2 - tuple3.Item2) <= 0.3)) ? tuple2 : (from x in list11
					orderby nBtZAkcvKUW(x.Item1), GetBeamHeight(x.Item1) descending
					select x).FirstOrDefault());
			}
			if (tuple != null)
			{
				list_1.Add(tuple.Item1);
			}
			num18 += list11.Count - 1;
		}
	}

	private double GetBeamHeight(Element e)
	{
		Category category = e.Category;
		if (category == null || category.Id.bqynAg4Pog4() != -2001330)
		{
			Category category2 = e.Category;
			if (category2 == null || category2.Id.bqynAg4Pog4() != -2000100)
			{
				Parameter parameter = e.LookupParameter("h") ?? e.LookupParameter("H") ?? e.LookupParameter("Depth") ?? e.LookupParameter("Height") ?? e.LookupParameter("Chiều cao") ?? e.LookupParameter("h Chiều cao");
				if ((parameter == null || !parameter.HasValue) && e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
				{
					parameter = elementType.LookupParameter("h") ?? elementType.LookupParameter("H") ?? elementType.LookupParameter("Depth") ?? elementType.LookupParameter("Height") ?? elementType.LookupParameter("Chiều cao") ?? elementType.LookupParameter("h Chiều cao");
				}
				if (parameter != null)
				{
					return parameter.AsDouble().swCnd3aqcXu();
				}
				BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double num = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
					if (num > 1.0)
					{
						return num;
					}
				}
				return 0.0;
			}
		}
		return 0.0;
	}

	private bool qFWU30mMJLo(Document document_0, Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(document_0.ActiveView);
		if (boundingBoxXYZ == null)
		{
			boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		}
		if (boundingBoxXYZ == null || !((boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu() >= 300.0))
		{
			return false;
		}
		return true;
	}

	private BoundingBoxXYZ NoZU323fHpy(Element element_0)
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
			OeWU3fhZQgT(geometryElement, document, ref double_, ref double_2, ref double_3, ref double_4, ref double_5, ref double_6, ref bool_);
			if (bool_)
			{
				return new BoundingBoxXYZ
				{
					Min = new XYZ(double_, double_2, double_3),
					Max = new XYZ(double_4, double_5, double_6)
				};
			}
			return null;
		}
		return null;
	}

	private void OeWU3fhZQgT(GeometryElement geometryElement_0, Document document_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref bool bool_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is GeometryInstance geometryInstance)
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					OeWU3fhZQgT(instanceGeometry, document_0, ref double_0, ref double_1, ref double_2, ref double_3, ref double_4, ref double_5, ref bool_0);
				}
				continue;
			}
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				continue;
			}
			bool flag = true;
			object obj2;
			if (solid.GraphicsStyleId != null && solid.GraphicsStyleId != ElementId.InvalidElementId)
			{
				GraphicsStyle obj = document_0.GetElement(solid.GraphicsStyleId) as GraphicsStyle;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					Category graphicsStyleCategory = obj.GraphicsStyleCategory;
					if (graphicsStyleCategory == null)
					{
						obj2 = null;
					}
					else
					{
						string name = graphicsStyleCategory.Name;
						if (name != null)
						{
							obj2 = name.ToUpper();
							if (obj2 != null)
							{
								goto IL_00b5;
							}
						}
						else
						{
							obj2 = null;
						}
					}
				}
				obj2 = "";
				goto IL_00b5;
			}
			goto IL_0104;
			IL_0104:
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
			IL_00b5:
			string text = (string)obj2;
			if (text.Contains("LOT") || text.Contains("LEAN") || text.Contains("COC") || text.Contains("PILE") || text.Contains("CỌC"))
			{
				flag = false;
			}
			goto IL_0104;
		}
	}

	private double GetBeamWidth(Element e)
	{
		Parameter parameter = e.LookupParameter("b") ?? e.LookupParameter("B") ?? e.LookupParameter("Width") ?? e.LookupParameter("Breadth") ?? e.LookupParameter("Bề rộng") ?? e.LookupParameter("b Bề rộng");
		if ((parameter == null || !parameter.HasValue) && e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
		{
			parameter = elementType.LookupParameter("b") ?? elementType.LookupParameter("B") ?? elementType.LookupParameter("Width") ?? elementType.LookupParameter("Breadth") ?? elementType.LookupParameter("Bề rộng") ?? elementType.LookupParameter("b Bề rộng");
		}
		if (parameter != null)
		{
			return parameter.AsDouble().swCnd3aqcXu();
		}
		BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
		double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
		return Math.Min(val, val2);
	}

	private bool c95U3IDXX8U(Element element_0)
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

	private bool Un4U3yym37B(Element element_0, Element element_1)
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

	private BeamDetailingModel NDaU3S57a98(Document document_0, List<FamilyInstance> list_0, List<Element> list_1)
	{
		Line zKhZFUbwlL1;
		XYZ yfJZFLrbefo;
		XYZ endPoint;
		double num;
		double num5;
		BeamDetailingModel beamDetailingModel;
		object obj;
		if (list_0.Count != 0)
		{
			FamilyInstance familyInstance = list_0.First();
			Curve curve = (familyInstance.Location as LocationCurve)?.Curve;
			zKhZFUbwlL1 = curve as Line;
			if ((object)zKhZFUbwlL1 != null)
			{
				yfJZFLrbefo = zKhZFUbwlL1.Direction;
				if (!(yfJZFLrbefo.X >= -0.001) || (Math.Abs(yfJZFLrbefo.X) < 0.001 && yfJZFLrbefo.Y < -0.001))
				{
					yfJZFLrbefo = -yfJZFLrbefo;
				}
				endPoint = zKhZFUbwlL1.GetEndPoint(0);
				num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (FamilyInstance item in list_0)
				{
					Curve curve2 = (item.Location as LocationCurve).Curve;
					double num3 = (curve2.GetEndPoint(0) - endPoint).DotProduct(yfJZFLrbefo);
					double num4 = (curve2.GetEndPoint(1) - endPoint).DotProduct(yfJZFLrbefo);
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
				endPoint += yfJZFLrbefo * num;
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
		List<vF1dO6ZAMY3AYvJHI362> list = new List<vF1dO6ZAMY3AYvJHI362>();
		XYZ xYZ = new XYZ(yfJZFLrbefo.X, yfJZFLrbefo.Y, 0.0);
		double length = xYZ.GetLength();
		XYZ xYZ2 = xYZ.Normalize();
		XYZ xYZ3 = new XYZ(endPoint.X, endPoint.Y, 0.0);
		double fL9ZFVSifM6 = list_0.Max((FamilyInstance b) => GetBeamHeight(b));
		double CdCZFnLdjGu = list_0.Max((FamilyInstance b) => GetBeamWidth(b));
		List<(double, double, double, double)> Tw2ZAz2i1kF = new List<(double, double, double, double)>();
		foreach (FamilyInstance item2 in list_0)
		{
			Curve curve3 = (item2.Location as LocationCurve).Curve;
			double val = (curve3.GetEndPoint(0) - endPoint).DotProduct(yfJZFLrbefo);
			double val2 = (curve3.GetEndPoint(1) - endPoint).DotProduct(yfJZFLrbefo);
			double beamHeight = GetBeamHeight(item2);
			double beamWidth = GetBeamWidth(item2);
			Tw2ZAz2i1kF.Add((Math.Min(val, val2), Math.Max(val, val2), beamHeight, beamWidth));
		}
		Func<double, (double, double)> func = (double paramFeet) =>
		{
			(double, double, double, double) tuple2 = Tw2ZAz2i1kF.FirstOrDefault(((double Start, double End, double Height, double Width) s) => !(paramFeet < s.Start - 0.1) && paramFeet <= s.End + 0.1);
			(double, double, double, double) tuple3 = tuple2;
			if (tuple3.Item1 != 0.0 || tuple3.Item2 != 0.0 || tuple3.Item3 != 0.0 || tuple3.Item4 != 0.0)
			{
				return (tuple2.Item3, tuple2.Item4);
			}
			if (Tw2ZAz2i1kF.Count <= 0)
			{
				return (fL9ZFVSifM6, CdCZFnLdjGu);
			}
			(double, double, double, double) tuple4 = Tw2ZAz2i1kF.OrderBy(((double Start, double End, double Height, double Width) s) => Math.Min(Math.Abs(s.Start - paramFeet), Math.Abs(s.End - paramFeet))).First();
			return (tuple4.Item3, tuple4.Item4);
		};
		List<vF1dO6ZAMY3AYvJHI362> yn6ZFsbbjNC = new List<vF1dO6ZAMY3AYvJHI362>();
		foreach (Element item3 in list_1)
		{
			Category category = item3.Category;
			object obj2;
			if (category != null && category.Id.bqynAg4Pog4() == -2001300)
			{
				obj2 = NoZU323fHpy(item3);
				if (obj2 != null)
				{
					goto IL_035e;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = item3.get_BoundingBox((View)null);
			goto IL_035e;
			IL_035e:
			BoundingBoxXYZ boundingBoxXYZ = (BoundingBoxXYZ)obj2;
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num6 = double.MaxValue;
			double num7 = double.MinValue;
			foreach (XYZ item4 in Ia9U3Wm2dkc(boundingBoxXYZ))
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
			double num11 = GetBeamWidth(item3);
			double beamHeight2 = GetBeamHeight(item3);
			double num12;
			if (item3.Category.Id.bqynAg4Pog4() != -2001320)
			{
				num12 = (num7 - num6).swCnd3aqcXu();
			}
			else
			{
				double num13 = 1.0;
				if (item3.Location is LocationCurve { Curve: Line curve4 })
				{
					XYZ source = new XYZ(curve4.Direction.X, curve4.Direction.Y, 0.0).Normalize();
					double num14 = Math.Abs(xYZ2.DotProduct(source));
					num13 = Math.Sqrt(1.0 - num14 * num14);
				}
				if (num13 < 0.3)
				{
					continue;
				}
				double num15 = ((num13 <= 0.05) ? num11 : (num11 / num13));
				num12 = ((length <= 0.001) ? num15 : (num15 / length));
			}
			if (!(num11 >= 1.0))
			{
				num11 = num12;
			}
			double num16 = 0.1;
			if (num7 > -0.1 && num6 < num5 + num16)
			{
				double height = 0.0;
				bool flag = false;
				if (item3.Category.Id.bqynAg4Pog4() == -2001320)
				{
					height = beamHeight2;
					flag = true;
				}
				double width = ((!flag) ? num12 : num11);
				yn6ZFsbbjNC.Add(new vF1dO6ZAMY3AYvJHI362
				{
					CenterParam = num10,
					CenterPoint = endPoint + yfJZFLrbefo * num10,
					Width = width,
					SectionWidth = num11,
					Height = height,
					SectionHeight = beamHeight2,
					IsBeam = flag,
					Element = item3
				});
			}
		}
		yn6ZFsbbjNC = yn6ZFsbbjNC.OrderBy((vF1dO6ZAMY3AYvJHI362 x) => x.CenterParam).ToList();
		double num17 = 0.0;
		vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI363 = null;
		foreach (vF1dO6ZAMY3AYvJHI362 item5 in yn6ZFsbbjNC)
		{
			bool flag2 = false;
			if (item5.IsBeam && (!(item5.SectionHeight >= fL9ZFVSifM6 - 1.0) || item5.SectionWidth < CdCZFnLdjGu - 1.0))
			{
				flag2 = true;
			}
			if (!flag2)
			{
				vF1dO6ZAMY3AYvJHI363 = item5;
				break;
			}
		}
		double XiCZFHOgDWq = 0.9842519685039369;
		if (vF1dO6ZAMY3AYvJHI363 != null && Math.Abs(vF1dO6ZAMY3AYvJHI363.CenterParam) < XiCZFHOgDWq)
		{
			num17 = vF1dO6ZAMY3AYvJHI363.CenterParam;
		}
		foreach (vF1dO6ZAMY3AYvJHI362 item6 in yn6ZFsbbjNC)
		{
			bool flag3 = false;
			if (item6.IsBeam)
			{
				var (num18, num19) = func(item6.CenterParam);
				if (!(item6.SectionHeight >= num18 - 1.0) || item6.SectionWidth < num19 - 1.0)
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
			object obj3;
			object obj4;
			if (familyInstance2 != null)
			{
				obj3 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (obj3 != null)
				{
					obj4 = ((Parameter)obj3).AsString();
					if (obj4 != null)
					{
						goto IL_07fc;
					}
					goto IL_0851;
				}
			}
			else
			{
				obj3 = null;
			}
			obj4 = null;
			goto IL_0851;
			IL_0851:
			obj4 = "";
			goto IL_07fc;
			IL_07fc:
			string mark = (string)obj4;
			beamDetailingModel2.SecondaryBeams.Add(new SecondaryBeamInfo
			{
				Element = familyInstance2,
				CenterParam = item6.CenterParam - num17,
				Width = item6.Width,
				Height = item6.SectionHeight,
				Mark = mark
			});
		}
		list = list.OrderBy((vF1dO6ZAMY3AYvJHI362 x) => x.CenterParam).ToList();
		if (list.Count > 1)
		{
			List<vF1dO6ZAMY3AYvJHI362> list2 = new List<vF1dO6ZAMY3AYvJHI362>();
			list2.Add(list[0]);
			for (int num20 = 1; num20 < list.Count; num20++)
			{
				vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI364 = list2.Last();
				vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI365 = list[num20];
				double num21 = (vF1dO6ZAMY3AYvJHI365.CenterParam - vF1dO6ZAMY3AYvJHI364.CenterParam) * 304.8;
				double num22 = vF1dO6ZAMY3AYvJHI364.Width / 2.0;
				double num23 = vF1dO6ZAMY3AYvJHI365.Width / 2.0;
				if (!(num21 >= 200.0) || !(num21 >= num22 + num23))
				{
					bool flag4 = !vF1dO6ZAMY3AYvJHI364.IsBeam;
					bool flag5;
					if (!(flag5 = !vF1dO6ZAMY3AYvJHI365.IsBeam) || flag4)
					{
						if (flag5 == flag4 && vF1dO6ZAMY3AYvJHI365.Width > vF1dO6ZAMY3AYvJHI364.Width)
						{
							list2[list2.Count - 1] = vF1dO6ZAMY3AYvJHI365;
						}
					}
					else
					{
						list2[list2.Count - 1] = vF1dO6ZAMY3AYvJHI365;
					}
				}
				else
				{
					list2.Add(vF1dO6ZAMY3AYvJHI365);
				}
			}
			list = list2;
		}
		List<vF1dO6ZAMY3AYvJHI362> list3 = new List<vF1dO6ZAMY3AYvJHI362>();
		Func<double, vF1dO6ZAMY3AYvJHI362> func2 = (double paramFeet) => yn6ZFsbbjNC.FirstOrDefault((vF1dO6ZAMY3AYvJHI362 c) => c.IsBeam && Math.Abs(c.CenterParam - paramFeet) < XiCZFHOgDWq);
		bool flag6 = true;
		if (list.Count > 0 && list[0].CenterParam - list[0].Width / 304.8 / 2.0 < XiCZFHOgDWq)
		{
			flag6 = false;
		}
		if (flag6)
		{
			vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI366 = func2(0.0);
			if (vF1dO6ZAMY3AYvJHI366 == null)
			{
				list3.Add(new vF1dO6ZAMY3AYvJHI362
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
				list3.Add(new vF1dO6ZAMY3AYvJHI362
				{
					CenterParam = 0.0,
					CenterPoint = endPoint,
					Width = vF1dO6ZAMY3AYvJHI366.SectionWidth,
					Height = vF1dO6ZAMY3AYvJHI366.SectionHeight,
					SectionWidth = vF1dO6ZAMY3AYvJHI366.SectionWidth,
					SectionHeight = vF1dO6ZAMY3AYvJHI366.SectionHeight,
					IsBeam = true,
					Element = vF1dO6ZAMY3AYvJHI366.Element
				});
			}
		}
		list3.AddRange(list);
		bool flag7 = true;
		if (list.Count > 0 && list.Last().CenterParam + list.Last().Width / 304.8 / 2.0 > num5 - XiCZFHOgDWq)
		{
			flag7 = false;
		}
		if (flag7)
		{
			vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI367 = func2(num5);
			if (vF1dO6ZAMY3AYvJHI367 == null)
			{
				list3.Add(new vF1dO6ZAMY3AYvJHI362
				{
					CenterParam = num5,
					CenterPoint = endPoint + yfJZFLrbefo * num5,
					Width = 0.0,
					Height = 0.0,
					IsBeam = false
				});
			}
			else
			{
				list3.Add(new vF1dO6ZAMY3AYvJHI362
				{
					CenterParam = num5,
					CenterPoint = endPoint + yfJZFLrbefo * num5,
					Width = vF1dO6ZAMY3AYvJHI367.SectionWidth,
					Height = vF1dO6ZAMY3AYvJHI367.SectionHeight,
					SectionWidth = vF1dO6ZAMY3AYvJHI367.SectionWidth,
					SectionHeight = vF1dO6ZAMY3AYvJHI367.SectionHeight,
					IsBeam = true,
					Element = vF1dO6ZAMY3AYvJHI367.Element
				});
			}
		}
		list3 = list3.OrderBy((vF1dO6ZAMY3AYvJHI362 n) => n.CenterParam).ToList();
		int num24 = 0;
		for (int num25 = 0; num25 < list3.Count - 1; num25++)
		{
			vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI368 = list3[num25];
			vF1dO6ZAMY3AYvJHI362 vF1dO6ZAMY3AYvJHI369 = list3[num25 + 1];
			double num26 = (vF1dO6ZAMY3AYvJHI369.CenterParam - vF1dO6ZAMY3AYvJHI368.CenterParam) * 304.8;
			if (!(num26 >= 50.0))
			{
				continue;
			}
			BeamSpanModel beamSpanModel = new BeamSpanModel
			{
				Index = num24,
				StartPoint = vF1dO6ZAMY3AYvJHI368.CenterPoint,
				EndPoint = vF1dO6ZAMY3AYvJHI369.CenterPoint,
				Length = num26,
				LeftSupportWidth = vF1dO6ZAMY3AYvJHI368.Width,
				RightSupportWidth = vF1dO6ZAMY3AYvJHI369.Width,
				LeftSupportHeight = vF1dO6ZAMY3AYvJHI368.Height,
				RightSupportHeight = vF1dO6ZAMY3AYvJHI369.Height,
				LeftSupportSectionWidth = vF1dO6ZAMY3AYvJHI368.SectionWidth,
				RightSupportSectionWidth = vF1dO6ZAMY3AYvJHI369.SectionWidth,
				LeftSupportSectionHeight = vF1dO6ZAMY3AYvJHI368.SectionHeight,
				RightSupportSectionHeight = vF1dO6ZAMY3AYvJHI369.SectionHeight
			};
			double num27 = vF1dO6ZAMY3AYvJHI368.CenterParam + num;
			double num28 = vF1dO6ZAMY3AYvJHI369.CenterParam + num;
			List<FamilyInstance> list4 = new List<FamilyInstance>();
			foreach (FamilyInstance item7 in list_0)
			{
				Curve curve5 = (item7.Location as LocationCurve).Curve;
				double val3 = (curve5.GetEndPoint(0) - zKhZFUbwlL1.GetEndPoint(0)).DotProduct(yfJZFLrbefo);
				double val4 = (curve5.GetEndPoint(1) - zKhZFUbwlL1.GetEndPoint(0)).DotProduct(yfJZFLrbefo);
				double val5 = Math.Min(val3, val4);
				double val6 = Math.Max(val3, val4);
				double val7 = num27 + vF1dO6ZAMY3AYvJHI368.Width / 304.8 / 2.0;
				double val8 = num28 - vF1dO6ZAMY3AYvJHI369.Width / 304.8 / 2.0;
				if (Math.Max(0.0, Math.Min(val6, val8) - Math.Max(val5, val7)) > 0.1)
				{
					list4.Add(item7);
				}
			}
			list4 = list4.OrderBy((FamilyInstance b) =>
			{
				Curve curve9 = (b.Location as LocationCurve).Curve;
				return Math.Min((curve9.GetEndPoint(0) - zKhZFUbwlL1.GetEndPoint(0)).DotProduct(yfJZFLrbefo), (curve9.GetEndPoint(1) - zKhZFUbwlL1.GetEndPoint(0)).DotProduct(yfJZFLrbefo));
			}).ToList();
			if (list4.Count > 0)
			{
				beamSpanModel.BeamElement = list4[0];
				beamSpanModel.Width = GetBeamWidth(beamSpanModel.BeamElement);
				beamSpanModel.Height = GetBeamHeight(beamSpanModel.BeamElement);
				if (list4.Count > 1)
				{
					beamSpanModel.AdditionalBeamElements = new List<Element>();
					beamSpanModel.VirtualSupports = new List<BeamSectionChangePoint>();
					double widthBefore = beamSpanModel.Width;
					double heightBefore = beamSpanModel.Height;
					for (int num29 = 1; num29 < list4.Count; num29++)
					{
						FamilyInstance familyInstance3 = list4[num29 - 1];
						FamilyInstance familyInstance4 = list4[num29];
						beamSpanModel.AdditionalBeamElements.Add(familyInstance4);
						double beamWidth2 = GetBeamWidth(familyInstance4);
						double beamHeight3 = GetBeamHeight(familyInstance4);
						Curve curve6 = (familyInstance3.Location as LocationCurve).Curve;
						double num30 = Math.Max((curve6.GetEndPoint(0) - zKhZFUbwlL1.GetEndPoint(0)).DotProduct(yfJZFLrbefo), (curve6.GetEndPoint(1) - zKhZFUbwlL1.GetEndPoint(0)).DotProduct(yfJZFLrbefo));
						double distanceFromStart = (num30 - num27) * 304.8;
						XYZ xYZ4 = zKhZFUbwlL1.GetEndPoint(0) + yfJZFLrbefo * num30;
						if (familyInstance3.Location is LocationCurve { Curve: Line curve7 })
						{
							IntersectionResult intersectionResult = Line.CreateUnbound(curve7.Origin, curve7.Direction).Project(xYZ4);
							if (intersectionResult != null)
							{
								xYZ4 = intersectionResult.XYZPoint;
							}
						}
						beamSpanModel.VirtualSupports.Add(new BeamSectionChangePoint
						{
							DistanceFromStart = distanceFromStart,
							Position = xYZ4,
							WidthBefore = widthBefore,
							HeightBefore = heightBefore,
							WidthAfter = beamWidth2,
							HeightAfter = beamHeight3,
							SupportWidth = 0.0
						});
						widthBefore = beamWidth2;
						heightBefore = beamHeight3;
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
			}
			if (beamSpanModel.Height == 0.0)
			{
				beamSpanModel.Height = 400.0;
			}
			if (beamSpanModel.Width == 0.0)
			{
				beamSpanModel.Width = 220.0;
			}
			beamDetailingModel2.Spans.Add(beamSpanModel);
			num24++;
		}
		if (beamDetailingModel2.Spans.Count > 0)
		{
			beamDetailingModel2.BeamHeight = beamDetailingModel2.Spans[0].Height;
			beamDetailingModel2.BeamWidth = beamDetailingModel2.Spans[0].Width;
		}
		for (int num31 = 0; num31 < list3.Count; num31++)
		{
			beamDetailingModel2.SupportLabels.Add((num31 + 1).ToString());
		}
		return beamDetailingModel2;
	}

	private List<XYZ> Ia9U3Wm2dkc(BoundingBoxXYZ boundingBoxXYZ_0)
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
			List<g4irGgZAZFH52FpJaaFT> list = new List<g4irGgZAZFH52FpJaaFT>();
			foreach (FamilyInstance allBeam in allBeams)
			{
				if (!(allBeam.Location is LocationCurve { Curve: Line curve }))
				{
					continue;
				}
				g4irGgZAZFH52FpJaaFT g4irGgZAZFH52FpJaaFT2 = new g4irGgZAZFH52FpJaaFT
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
				g4irGgZAZFH52FpJaaFT2.Mark = (string)obj;
				g4irGgZAZFH52FpJaaFT2.Direction = curve.Direction;
				g4irGgZAZFH52FpJaaFT2.Processed = false;
				list.Add(g4irGgZAZFH52FpJaaFT2);
			}
			List<List<FamilyInstance>> list2 = new List<List<FamilyInstance>>();
			{
				foreach (g4irGgZAZFH52FpJaaFT item in list)
				{
					if (item.Processed)
					{
						continue;
					}
					List<g4irGgZAZFH52FpJaaFT> list3 = new List<g4irGgZAZFH52FpJaaFT> { item };
					item.Processed = true;
					bool flag = true;
					while (flag)
					{
						flag = false;
						foreach (g4irGgZAZFH52FpJaaFT item2 in list)
						{
							if (item2.Processed || Math.Abs(item2.Direction.DotProduct(item.Direction)) < 0.95 || Math.Abs(item2.Width - item.Width) > 10.0)
							{
								continue;
							}
							double num = 250.0 / 381.0;
							XYZ xYZ = new XYZ(item.Direction.X, item.Direction.Y, 0.0).Normalize();
							XYZ xYZ2 = new XYZ(item.StartPoint.X, item.StartPoint.Y, 0.0);
							XYZ xYZ3 = new XYZ(item2.StartPoint.X, item2.StartPoint.Y, 0.0);
							double num2 = (xYZ3 - xYZ2).DotProduct(xYZ);
							XYZ source = xYZ2 + xYZ * num2;
							if (xYZ3.DistanceTo(source) > num)
							{
								continue;
							}
							foreach (g4irGgZAZFH52FpJaaFT item3 in list3)
							{
								double length = (item2.StartPoint - item3.EndPoint).GetLength();
								double length2 = (item2.EndPoint - item3.StartPoint).GetLength();
								double length3 = (item2.StartPoint - item3.StartPoint).GetLength();
								double length4 = (item2.EndPoint - item3.EndPoint).GetLength();
								if (!(Math.Abs(item2.StartPoint.Z - item3.StartPoint.Z) >= 0.5) && (!(length >= 1.6404199475065617) || length2 < 1.6404199475065617 || length3 < 1.6404199475065617 || length4 < 1.6404199475065617))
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
						XYZ uqPZAINuUqr = list3[0].Direction;
						XYZ fZvZAfFGcos = list3[0].StartPoint;
						list3 = list3.OrderBy((g4irGgZAZFH52FpJaaFT b) => (b.StartPoint - fZvZAfFGcos).DotProduct(uqPZAINuUqr)).ToList();
					}
					list2.Add(list3.Select((g4irGgZAZFH52FpJaaFT b) => b.Instance).ToList());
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

	internal static bool iJEEdiwZqVe3DX9qH65g()
	{
		return wM3BjowZOO4rvN1oWVkV == null;
	}
}
