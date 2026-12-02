using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class BeamViewSheetPlacer
{
	public class FtUB4cPTrhwWpxDjICEP
	{
		[CompilerGenerated]
		private ViewSheet QUhPTX5fTHo;

		[CompilerGenerated]
		private double nPkPT0BZ0fQ;

		[CompilerGenerated]
		private double fJWPT2fFNGm;

		[CompilerGenerated]
		private double PQ2PTfMEa6M;

		[CompilerGenerated]
		private bool TRePTIiH1KE;

		[CompilerGenerated]
		private string L3JPTycdBP8;

		[CompilerGenerated]
		private string NFAPTSDpNPd;

		[CompilerGenerated]
		private int OEUPTWyVsVb;

		[CompilerGenerated]
		private XYZ DkfPT8Bhk4f;

		[CompilerGenerated]
		private double qO6PT5FykyQ;

		[CompilerGenerated]
		private double EMIPTu2gYn2;

		internal static object Hryrtj0MyfaXJupeleiD;

		public ViewSheet Sheet
		{
			[CompilerGenerated]
			get
			{
				return QUhPTX5fTHo;
			}
			[CompilerGenerated]
			set
			{
				QUhPTX5fTHo = value;
			}
		}

		public double CurrentY
		{
			[CompilerGenerated]
			get
			{
				return nPkPT0BZ0fQ;
			}
			[CompilerGenerated]
			set
			{
				nPkPT0BZ0fQ = value;
			}
		}

		public double SharedRowX
		{
			[CompilerGenerated]
			get
			{
				return fJWPT2fFNGm;
			}
			[CompilerGenerated]
			set
			{
				fJWPT2fFNGm = value;
			}
		}

		public double SharedRowMaxHeight
		{
			[CompilerGenerated]
			get
			{
				return PQ2PTfMEa6M;
			}
			[CompilerGenerated]
			set
			{
				PQ2PTfMEa6M = value;
			}
		}

		public bool IsSharedRowActive
		{
			[CompilerGenerated]
			get
			{
				return TRePTIiH1KE;
			}
			[CompilerGenerated]
			set
			{
				TRePTIiH1KE = value;
			}
		}

		public string BaseNumber
		{
			[CompilerGenerated]
			get
			{
				return L3JPTycdBP8;
			}
			[CompilerGenerated]
			set
			{
				L3JPTycdBP8 = value;
			}
		}

		public string BaseName
		{
			[CompilerGenerated]
			get
			{
				return NFAPTSDpNPd;
			}
			[CompilerGenerated]
			set
			{
				NFAPTSDpNPd = value;
			}
		}

		public int SheetSuffix
		{
			[CompilerGenerated]
			get
			{
				return OEUPTWyVsVb;
			}
			[CompilerGenerated]
			set
			{
				OEUPTWyVsVb = value;
			}
		}

		public XYZ Origin
		{
			[CompilerGenerated]
			get
			{
				return DkfPT8Bhk4f;
			}
			[CompilerGenerated]
			set
			{
				DkfPT8Bhk4f = value;
			}
		}

		public double MaxWidth
		{
			[CompilerGenerated]
			get
			{
				return qO6PT5FykyQ;
			}
			[CompilerGenerated]
			set
			{
				qO6PT5FykyQ = value;
			}
		}

		public double MaxHeight
		{
			[CompilerGenerated]
			get
			{
				return EMIPTu2gYn2;
			}
			[CompilerGenerated]
			set
			{
				EMIPTu2gYn2 = value;
			}
		}

		internal static bool EtwWWn0MSi0EWqB3ijVL()
		{
			return Hryrtj0MyfaXJupeleiD == null;
		}
	}

	private class Lvrh9kPT1oqWpd89fyDa
	{
		[CompilerGenerated]
		private Viewport mqAPT7u4HCa;

		[CompilerGenerated]
		private View gG6PTOhmPYR;

		[CompilerGenerated]
		private double sjaPTqIJXGe;

		[CompilerGenerated]
		private XYZ MJhPTg6DCkX;

		internal static object DhG4ta0M8uIQQCQWTo7b;

		public Viewport Vp
		{
			[CompilerGenerated]
			get
			{
				return mqAPT7u4HCa;
			}
			[CompilerGenerated]
			set
			{
				mqAPT7u4HCa = value;
			}
		}

		public View View
		{
			[CompilerGenerated]
			get
			{
				return gG6PTOhmPYR;
			}
			[CompilerGenerated]
			set
			{
				gG6PTOhmPYR = value;
			}
		}

		public double OffsetY
		{
			[CompilerGenerated]
			get
			{
				return sjaPTqIJXGe;
			}
			[CompilerGenerated]
			set
			{
				sjaPTqIJXGe = value;
			}
		}

		public XYZ TargetTopLeft
		{
			[CompilerGenerated]
			get
			{
				return MJhPTg6DCkX;
			}
			[CompilerGenerated]
			set
			{
				MJhPTg6DCkX = value;
			}
		}

		internal static bool McJ2G60M5ycxPTjgaFuV()
		{
			return DhG4ta0M8uIQQCQWTo7b == null;
		}
	}

	private class FJXeESPTaHDP1IeXI4BR
	{
		[CompilerGenerated]
		private List<Lvrh9kPT1oqWpd89fyDa> jx2PTKvp3Li = new List<Lvrh9kPT1oqWpd89fyDa>();

		internal static object uS6w0b0M1cp3M0nAK9ml;

		public List<Lvrh9kPT1oqWpd89fyDa> Viewports
		{
			[CompilerGenerated]
			get
			{
				return jx2PTKvp3Li;
			}
			[CompilerGenerated]
			set
			{
				jx2PTKvp3Li = value;
			}
		}

		internal static bool qVVZkB0M7KsIDMKUyvcm()
		{
			return uS6w0b0M1cp3M0nAK9ml == null;
		}
	}

	private readonly Document vhKLnWM2PGc;

	private HashSet<ElementId> BQQLn8SWYFt = new HashSet<ElementId>();

	internal static object WUlUaewrowmgwH0DO5MU;

	public BeamViewSheetPlacer(Document document_1)
	{
		vhKLnWM2PGc = document_1;
	}

	private void N8JLnlHUDi2(ArrangeBeamViewsViewModel arrangeBeamViewsViewModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<BeamSheetItem> list = arrangeBeamViewsViewModel_0.PC2LHHtx1Y4().ToList();
		if (list.Count == 0 && arrangeBeamViewsViewModel_0.SelectedTitleBlock == null)
		{
			return;
		}
		XYZ xYZ = new XYZ(Math.Min(xyz_0.X, xyz_1.X), Math.Max(xyz_0.Y, xyz_1.Y), 0.0);
		List<VirtualSheet> list2 = (from sheet in arrangeBeamViewsViewModel_0.VirtualSheets
			where sheet.Viewports.Count > 0
			orderby sheet.SheetIndex
			select sheet).ToList();
		if (list2.Count == 0)
		{
			return;
		}
		ViewSheet viewSheet = null;
		if (list.Count > 0)
		{
			viewSheet = vhKLnWM2PGc.GetElement(list[0].Id) as ViewSheet;
		}
		else if (arrangeBeamViewsViewModel_0.SelectedTitleBlock != null)
		{
			using Transaction transaction = new Transaction(vhKLnWM2PGc, "Create Initial Sheet From TitleBlock");
			transaction.Start();
			viewSheet = ViewSheet.Create(vhKLnWM2PGc, arrangeBeamViewsViewModel_0.SelectedTitleBlock.Id);
			viewSheet.Name = "CHI TIET DAM";
			transaction.Commit();
		}
		if (viewSheet == null)
		{
			return;
		}
		List<ViewSheet> list3 = new List<ViewSheet> { viewSheet };
		ElementId elementId = wNxLnGE7pAZ(viewSheet);
		int num = 1;
		while (list3.Count < list2.Count)
		{
			ViewSheet viewSheet2 = null;
			if (!arrangeBeamViewsViewModel_0.IsOptionB || num >= list.Count)
			{
				ViewSheet viewSheet_ = list3.Last();
				using Transaction transaction2 = new Transaction(vhKLnWM2PGc, "Create Sheet From Preview");
				transaction2.Start();
				TitleBlockTypeItem selectedTitleBlock = arrangeBeamViewsViewModel_0.SelectedTitleBlock;
				object obj;
				if (selectedTitleBlock == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedTitleBlock.Id;
					if (obj != null)
					{
						goto IL_00d0;
					}
				}
				obj = wNxLnGE7pAZ(viewSheet_);
				goto IL_00d0;
				IL_00d0:
				ElementId elementId2 = (ElementId)obj;
				if (elementId2 == null || elementId2 == ElementId.InvalidElementId)
				{
					elementId2 = elementId;
				}
				viewSheet2 = ViewSheet.Create(vhKLnWM2PGc, elementId2);
				viewSheet2.Name = viewSheet.Name;
				try
				{
					viewSheet2.SheetNumber = viewSheet.SheetNumber + "." + list3.Count;
				}
				catch
				{
				}
				Y79LnhCneOL(viewSheet_, viewSheet2);
				transaction2.Commit();
			}
			else
			{
				viewSheet2 = vhKLnWM2PGc.GetElement(list[num].Id) as ViewSheet;
				num++;
			}
			if (viewSheet2 == null)
			{
				throw new InvalidOperationException("Khong the tao Sheet theo ke hoach canvas.");
			}
			list3.Add(viewSheet2);
		}
		Dictionary<ElementId, Queue<ElementId>> dictionary = new Dictionary<ElementId, Queue<ElementId>>();
		foreach (IGrouping<ElementId, VirtualViewportPlacement> item in from virtualViewportPlacement2 in list2.SelectMany((VirtualSheet sheet) => sheet.Viewports)
			where !virtualViewportPlacement2.IsMcn
			group virtualViewportPlacement2 by virtualViewportPlacement2.ViewId into @group
			where @group.Count() > 1
			select @group)
		{
			if (!(vhKLnWM2PGc.GetElement(item.Key) is View view))
			{
				throw new InvalidOperationException("Khong tim thay MCD trong ke hoach canvas.");
			}
			double double_ = (list2.First().Width * 304.8 - 40.0) * (double)view.Scale;
			string newValue = ggrLnmSpo0i(view.Name);
			string string_ = arrangeBeamViewsViewModel_0.NamingFormat.Replace("{Mark}", newValue);
			List<ElementId> list4 = new BeamViewSplitter(vhKLnWM2PGc).rE1LUd0SZ64(view, double_, arrangeBeamViewsViewModel_0.SplitOffset, arrangeBeamViewsViewModel_0.BreakLineExtension, arrangeBeamViewsViewModel_0.SelectedBreakLine, string_);
			if (list4.Count != item.Count())
			{
				throw new InvalidOperationException("So doan MCD tao trong Revit khong trung voi ke hoach canvas. Vui long cap nhat preview truoc khi thuc thi.");
			}
			dictionary[item.Key] = new Queue<ElementId>(list4);
		}
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			VirtualSheet virtualSheet2 = list2[num2];
			ViewSheet viewSheet_2 = list3[num2];
			BoundingBoxXYZ boundingBoxXYZ = (arrangeBeamViewsViewModel_0.HasPickedRegion ? null : AehLnQm3BWW(viewSheet_2));
			XYZ xYZ2 = ((boundingBoxXYZ != null) ? new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, 0.0) : xYZ);
			using Transaction transaction3 = new Transaction(vhKLnWM2PGc, "Place Canvas Layout");
			transaction3.Start();
			foreach (VirtualViewportPlacement viewport2 in virtualSheet2.Viewports)
			{
				ElementId elementId3 = viewport2.ViewId;
				if (!viewport2.IsMcn && dictionary.TryGetValue(viewport2.ViewId, out var value))
				{
					elementId3 = value.Dequeue();
				}
				if (!(vhKLnWM2PGc.GetElement(elementId3) is View view2))
				{
					continue;
				}
				if (!viewport2.IsMcn)
				{
					YvvLnNNHfv9(view2, dictionary.ContainsKey(viewport2.ViewId));
					try
					{
						view2.CropBoxVisible = false;
					}
					catch
					{
					}
				}
				else
				{
					try
					{
						view2.CropBoxVisible = false;
					}
					catch
					{
					}
					try
					{
						Parameter parameter = ((Element)view2).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(0);
						}
					}
					catch
					{
					}
				}
				XYZ xyz_2 = new XYZ(xYZ2.X + viewport2.X, xYZ2.Y + viewport2.Y, 0.0);
				Viewport viewport = CFJLnviexXS(vhKLnWM2PGc, viewSheet_2, elementId3, xyz_2);
				if (viewport != null)
				{
					if (viewport2.BeamTopY.HasValue)
					{
						xsGLnMcBbay(viewport, view2, xYZ2.Y + viewport2.BeamTopY.Value);
					}
					ViewportTypeItem viewportTypeItem2 = HF6Ln9ipmiW(arrangeBeamViewsViewModel_0, elementId3, viewport2.IsMcn);
					if (viewportTypeItem2?.ElementType != null)
					{
						viewport.ChangeTypeId(viewportTypeItem2.ElementType.Id);
					}
				}
			}
			transaction3.Commit();
		}
	}

	private void xsGLnMcBbay(Viewport viewport_0, View view_0, double double_0)
	{
		if (viewport_0 == null || view_0?.CropBox == null || !view_0.CropBoxActive || view_0.Scale <= 0)
		{
			return;
		}
		try
		{
			IList<Element> list = new FilteredElementCollector(vhKLnWM2PGc, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
			if (list.Count == 0)
			{
				return;
			}
			Transform inverse = view_0.CropBox.Transform.Inverse;
			double num = double.MinValue;
			foreach (Element item in list)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				foreach (XYZ item2 in MDDLnxXsO6W(boundingBoxXYZ))
				{
					num = Math.Max(num, inverse.OfPoint(item2).Y);
				}
			}
			if (num != double.MinValue)
			{
				double num2 = viewport_0.GetBoxOutline().MaximumPoint.Y - view_0.Outline.Max.V + num / (double)view_0.Scale;
				XYZ boxCenter = viewport_0.GetBoxCenter();
				viewport_0.SetBoxCenter(new XYZ(boxCenter.X, boxCenter.Y + double_0 - num2, 0.0));
			}
		}
		catch
		{
		}
	}

	private static ViewportTypeItem HF6Ln9ipmiW(ArrangeBeamViewsViewModel arrangeBeamViewsViewModel_0, ElementId elementId_0, bool bool_0)
	{
		bool flag = arrangeBeamViewsViewModel_0.Views.Any((BeamViewItem item) => item.Id == elementId_0 && item.Role == BeamViewRole.McnNamedBeamDetail);
		if (!bool_0 || flag)
		{
			return arrangeBeamViewsViewModel_0.SelectedMcdViewportType;
		}
		return arrangeBeamViewsViewModel_0.SelectedMcnViewportType;
	}

	private static IEnumerable<XYZ> MDDLnxXsO6W(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double[] array = new double[2]
		{
			boundingBoxXYZ_0.Min.X,
			boundingBoxXYZ_0.Max.X
		};
		foreach (double x in array)
		{
			double[] array2 = new double[2]
			{
				boundingBoxXYZ_0.Min.Y,
				boundingBoxXYZ_0.Max.Y
			};
			foreach (double y in array2)
			{
				double[] array3 = new double[2]
				{
					boundingBoxXYZ_0.Min.Z,
					boundingBoxXYZ_0.Max.Z
				};
				foreach (double z in array3)
				{
					yield return new XYZ(x, y, z);
				}
			}
		}
	}

	private static string ggrLnmSpo0i(string string_0)
	{
		string text = string_0 ?? string.Empty;
		string[] array = new string[5] { "CHI TIẾT DẦM", "CHI TIET DAM", "CHI TIẾT", "CHI TIET", "MCD" };
		foreach (string pattern in array)
		{
			text = Regex.Replace(text, pattern, "", RegexOptions.IgnoreCase);
		}
		return text.Trim('_', ' ', '-');
	}

	public void TJfLnjuN2js(ArrangeBeamViewsViewModel arrangeBeamViewsViewModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (!arrangeBeamViewsViewModel_0.VirtualSheets.Any((VirtualSheet virtualSheet2) => virtualSheet2.Viewports.Count > 0))
		{
			BQQLn8SWYFt = new HashSet<ElementId>(from beamViewItem in arrangeBeamViewsViewModel_0.KEELHnvhC5R()
				select beamViewItem.Id);
			List<BeamViewItem> list = arrangeBeamViewsViewModel_0.iuMLHsCwtv1().ToList();
			if (list.Count == 0)
			{
				return;
			}
			int count = list.Count;
			List<FJXeESPTaHDP1IeXI4BR> list2 = new List<FJXeESPTaHDP1IeXI4BR>();
			using (TransactionGroup transactionGroup = new TransactionGroup(vhKLnWM2PGc, "Dan View Dam"))
			{
				transactionGroup.Start();
				double num = Math.Abs(xyz_0.Y - xyz_1.Y);
				double num2 = Math.Abs(xyz_0.X - xyz_1.X);
				try
				{
					string contents = $"\n=== [DEBUG ARRANGE] Khoi chay ArrangeViews ===\n  Pick1: {xyz_0}, Pick2: {xyz_1}\n  maxWidth (sheet ft): {num2}, (sheet mm): {num2 * 304.8}\n  maxHeight (sheet ft): {num}, (sheet mm): {num * 304.8}\n=============================================\n";
					File.AppendAllText("c:\\Temp\\HtRebarLog.txt", contents);
				}
				catch
				{
				}
				if (!(num > 0.1) || num2 <= 0.1)
				{
					throw new Exception("Vung bo tri qua nho. Vui long chon lai.");
				}
				XYZ xYZ = new XYZ(Math.Min(xyz_0.X, xyz_1.X), Math.Max(xyz_0.Y, xyz_1.Y), 0.0);
				List<BeamSheetItem> list3 = arrangeBeamViewsViewModel_0.PC2LHHtx1Y4().ToList();
				if (list3.Count == 0 && arrangeBeamViewsViewModel_0.SelectedTitleBlock == null)
				{
					return;
				}
				new FilteredElementCollector(vhKLnWM2PGc).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
					.FirstOrDefault((FamilySymbol s) => s.FamilyName.IndexOf("Break", StringComparison.OrdinalIgnoreCase) >= 0);
				int num3 = 0;
				ViewSheet viewSheet = null;
				if (list3.Count <= 0)
				{
					if (arrangeBeamViewsViewModel_0.SelectedTitleBlock != null)
					{
						using Transaction transaction = new Transaction(vhKLnWM2PGc, "Create Initial Sheet From TitleBlock");
						transaction.Start();
						viewSheet = ViewSheet.Create(vhKLnWM2PGc, arrangeBeamViewsViewModel_0.SelectedTitleBlock.Id);
						viewSheet.Name = "CHI TIET DAM";
						transaction.Commit();
					}
				}
				else
				{
					viewSheet = vhKLnWM2PGc.GetElement(list3[num3].Id) as ViewSheet;
				}
				num3++;
				if (viewSheet == null)
				{
					return;
				}
				string sheetNumber = viewSheet.SheetNumber;
				string name = viewSheet.Name;
				ElementId elementId = wNxLnGE7pAZ(viewSheet);
				XYZ xYZ2 = xYZ;
				double HkhPTdpP8rl = num2;
				double maxHeight = num;
				List<FtUB4cPTrhwWpxDjICEP> list4 = new List<FtUB4cPTrhwWpxDjICEP>();
				list4.Add(new FtUB4cPTrhwWpxDjICEP
				{
					Sheet = viewSheet,
					Origin = xYZ2,
					MaxWidth = HkhPTdpP8rl,
					MaxHeight = maxHeight,
					CurrentY = xYZ2.Y,
					SharedRowX = xYZ2.X,
					SharedRowMaxHeight = 0.0,
					IsSharedRowActive = false,
					BaseNumber = sheetNumber,
					BaseName = name,
					SheetSuffix = 1
				});
				int num4 = 0;
				List<View> UuqPTFeVcCy = (from xmcFEJLn5THjyTRDJc06_0 in arrangeBeamViewsViewModel_0.KEELHnvhC5R()
					select vhKLnWM2PGc.GetElement(xmcFEJLn5THjyTRDJc06_0.Id) as View).OfType<View>().ToList();
				HashSet<ElementId> ThmPTAIrVlP = new HashSet<ElementId>();
				foreach (BeamViewItem item8 in arrangeBeamViewsViewModel_0.BLKLHVYXbsO())
				{
					View Y4UPTtxo7yO = vhKLnWM2PGc.GetElement(item8.Id) as View;
					if (Y4UPTtxo7yO == null)
					{
						continue;
					}
					string text = Y4UPTtxo7yO.Name;
					string[] array = new string[5] { "CHI TIẾT DẦM", "CHI TIET DAM", "CHI TIẾT", "CHI TIET", "MCD" };
					foreach (string pattern in array)
					{
						text = Regex.Replace(text, pattern, "", RegexOptions.IgnoreCase);
					}
					text = text.Trim('_', ' ', '-');
					foreach (string A5bP3VuQ5y1 in UGCLncMEo60(text))
					{
						foreach (View item9 in UuqPTFeVcCy.Where((View view10) => view10.Id != Y4UPTtxo7yO.Id && C4MLnTD4fAl(view10.Name, A5bP3VuQ5y1) && sRBLnZRxBWx(Y4UPTtxo7yO, view10)))
						{
							ThmPTAIrVlP.Add(item9.Id);
						}
					}
				}
				list = list.Where((BeamViewItem beamViewItem) => beamViewItem.Role == BeamViewRole.Mcd || !ThmPTAIrVlP.Contains(beamViewItem.Id)).ToList();
				count = list.Count;
				if (count == 0)
				{
					return;
				}
				Func<View, bool> TMxPTYTYBQ7 = (View view10) =>
				{
					if (view10 == null)
					{
						return false;
					}
					string text4 = view10.Name;
					string[] array2 = new string[5] { "CHI TIẾT DẦM", "CHI TIET DAM", "CHI TIẾT", "CHI TIET", "MCD" };
					foreach (string pattern3 in array2)
					{
						text4 = Regex.Replace(text4, pattern3, "", RegexOptions.IgnoreCase);
					}
					text4 = text4.Trim('_', ' ', '-');
					if (string.IsNullOrWhiteSpace(text4))
					{
						return false;
					}
					List<string> OsuP3UPRC9e = UGCLncMEo60(text4);
					return OsuP3UPRC9e.Count != 0 && UuqPTFeVcCy.Any((View v) => OsuP3UPRC9e.Any((string bn) => C4MLnTD4fAl(v.Name, bn)) && sRBLnZRxBWx(view10, v));
				};
				ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj comparer = new ColumnViewArrangerService.x4WmbRPcO9qh1B7hNYxj();
				list = list.OrderBy((BeamViewItem v) =>
				{
					View arg = vhKLnWM2PGc.GetElement(v.Id) as View;
					return (!TMxPTYTYBQ7(arg)) ? 1 : 0;
				}).ThenBy((BeamViewItem v) => (!(vhKLnWM2PGc.GetElement(v.Id) is View view_) || utnLnDInd2X(view_) > HkhPTdpP8rl) ? 1 : 0).ThenBy((BeamViewItem v) => v.Name, comparer)
					.ToList();
				foreach (BeamViewItem item10 in list)
				{
					num4++;
					arrangeBeamViewsViewModel_0.PickStatus = $"Dang xu ly: {item10.Name} ({num4}/{count})...";
					Dispatcher.CurrentDispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
					{
					}));
					View E5MP3MS7Hf5 = vhKLnWM2PGc.GetElement(item10.Id) as View;
					if (E5MP3MS7Hf5 == null)
					{
						continue;
					}
					try
					{
						string text2 = $"\n=== [DEBUG] Bat dau xu ly View: {E5MP3MS7Hf5.Name} ===\n  CropBoxActive: {E5MP3MS7Hf5.CropBoxActive}, CropBoxVisible: {E5MP3MS7Hf5.CropBoxVisible}, Scale: {E5MP3MS7Hf5.Scale}\n";
						if (E5MP3MS7Hf5.CropBox != null)
						{
							text2 += $"  CropBox Min: {E5MP3MS7Hf5.CropBox.Min}, Max: {E5MP3MS7Hf5.CropBox.Max}\n  CropBox Width (ft): {E5MP3MS7Hf5.CropBox.Max.X - E5MP3MS7Hf5.CropBox.Min.X}, Width (m): {(E5MP3MS7Hf5.CropBox.Max.X - E5MP3MS7Hf5.CropBox.Min.X) * 0.3048}\n";
						}
						ViewCropRegionShapeManager cropRegionShapeManager = E5MP3MS7Hf5.GetCropRegionShapeManager();
						if (cropRegionShapeManager != null)
						{
							IList<CurveLoop> cropShape = cropRegionShapeManager.GetCropShape();
							if (cropShape != null)
							{
								text2 += $"  GetCropShape count: {cropShape.Count}\n";
								int num6 = 0;
								foreach (CurveLoop item11 in cropShape)
								{
									text2 += $"    Loop {num6++}:\n";
									foreach (Curve item12 in item11)
									{
										XYZ endPoint = item12.GetEndPoint(0);
										XYZ endPoint2 = item12.GetEndPoint(1);
										XYZ value = E5MP3MS7Hf5.CropBox.Transform.Inverse.OfPoint(endPoint);
										XYZ value2 = E5MP3MS7Hf5.CropBox.Transform.Inverse.OfPoint(endPoint2);
										text2 += $"      Curve type: {item12.GetType().Name}\n        Start (world): {endPoint}, End (world): {endPoint2}\n        Start (local): {value}, End (local): {value2}\n";
									}
								}
							}
							else
							{
								text2 += "  GetCropShape tra ve null!\n";
							}
						}
						else
						{
							text2 += "  CropRegionShapeManager null!\n";
						}
						double num7 = utnLnDInd2X(E5MP3MS7Hf5);
						text2 += $"  Calculated mcdWidth (sheet ft): {num7}, (sheet mm): {num7 * 304.8}\n=== [DEBUG] Ket thuc View: {E5MP3MS7Hf5.Name} ===\n";
						File.AppendAllText("c:\\Temp\\HtRebarLog.txt", text2);
					}
					catch (Exception ex)
					{
						File.AppendAllText("c:\\Temp\\HtRebarLog.txt", "[DEBUG ArrangeViews] Error logging: " + ex.Message + "\n");
					}
					string text3 = E5MP3MS7Hf5.Name;
					string[] array = new string[5] { "CHI TIẾT DẦM", "CHI TIET DAM", "CHI TIẾT", "CHI TIET", "MCD" };
					foreach (string pattern2 in array)
					{
						text3 = Regex.Replace(text3, pattern2, "", RegexOptions.IgnoreCase);
					}
					text3 = text3.Trim('_', ' ', '-');
					List<View> list5 = new List<View>();
					if (!string.IsNullOrWhiteSpace(text3))
					{
						List<string> bFoP3xaO0hM = UGCLncMEo60(text3);
						if (bFoP3xaO0hM.Count > 0)
						{
							list5 = (from v in (from v in UuqPTFeVcCy
									where v.Id != E5MP3MS7Hf5.Id
									where bFoP3xaO0hM.Any((string bn) => C4MLnTD4fAl(v.Name, bn))
									where sRBLnZRxBWx(E5MP3MS7Hf5, v)
									select v).OrderBy((View v) => v.Name, comparer)
								group v by v.Id into @group
								select @group.First()).ToList();
						}
					}
					BeamViewSplitter beamViewSplitter2 = new BeamViewSplitter(vhKLnWM2PGc);
					List<BeamViewSplitter.MbrNI9PZx6hdUZtyICgk> list6 = new List<BeamViewSplitter.MbrNI9PZx6hdUZtyICgk>();
					List<ElementId> list7 = new List<ElementId>();
					double num8 = utnLnDInd2X(E5MP3MS7Hf5);
					if (!arrangeBeamViewsViewModel_0.AutoSplitExceedingViews || !(num8 > HkhPTdpP8rl))
					{
						list7.Add(E5MP3MS7Hf5.Id);
					}
					else
					{
						double double_ = (HkhPTdpP8rl * 304.8 - 40.0) * (double)E5MP3MS7Hf5.Scale;
						list7 = new BeamViewSplitter(vhKLnWM2PGc).rE1LUd0SZ64(string_1: arrangeBeamViewsViewModel_0.NamingFormat.Replace("{Mark}", text3), view_0: E5MP3MS7Hf5, double_0: double_, double_1: arrangeBeamViewsViewModel_0.SplitOffset, double_2: arrangeBeamViewsViewModel_0.BreakLineExtension, familySymbol_0: arrangeBeamViewsViewModel_0.SelectedBreakLine);
						if (list7.Count > 0)
						{
							using Transaction transaction2 = new Transaction(vhKLnWM2PGc, "Remove Original MCD Viewport");
							transaction2.Start();
							WU0LnBepD29(vhKLnWM2PGc, E5MP3MS7Hf5.Id);
							transaction2.Commit();
						}
						if (list7.Count == 0)
						{
							list7.Add(E5MP3MS7Hf5.Id);
							list6 = beamViewSplitter2.RKqLUzDI6Fx(E5MP3MS7Hf5, 1000000000.0, arrangeBeamViewsViewModel_0.SplitOffset);
						}
					}
					double num9 = arrangeBeamViewsViewModel_0.McdVerticalSpacing / 304.8;
					double num10 = arrangeBeamViewsViewModel_0.McdHorizontalSpacing / 304.8;
					double num11 = arrangeBeamViewsViewModel_0.McnHorizontalSpacing / 304.8;
					double double_2 = arrangeBeamViewsViewModel_0.McnRowVerticalSpacing / 304.8;
					double num12 = arrangeBeamViewsViewModel_0.McnToMcdHorizontalSpacing / 304.8;
					double num13 = arrangeBeamViewsViewModel_0.McnToMcdVerticalSpacing / 304.8;
					if (!arrangeBeamViewsViewModel_0.AutoSplitExceedingViews || !(num8 > HkhPTdpP8rl))
					{
						list6 = beamViewSplitter2.RKqLUzDI6Fx(E5MP3MS7Hf5, 1000000000.0, arrangeBeamViewsViewModel_0.SplitOffset);
					}
					else
					{
						double double_3 = (HkhPTdpP8rl * 304.8 - 40.0) * (double)E5MP3MS7Hf5.Scale;
						list6 = beamViewSplitter2.RKqLUzDI6Fx(E5MP3MS7Hf5, double_3, arrangeBeamViewsViewModel_0.SplitOffset);
					}
					if (list6.Count == 0)
					{
						continue;
					}
					Dictionary<int, List<ElementId>> dictionary = BeamViewSplitter.XbxLLnlnf50(E5MP3MS7Hf5, list6, list5);
					FtUB4cPTrhwWpxDjICEP ftUB4cPTrhwWpxDjICEP = list4.Last();
					bool flag = false;
					FtUB4cPTrhwWpxDjICEP ftUB4cPTrhwWpxDjICEP2 = ftUB4cPTrhwWpxDjICEP;
					double num14 = ftUB4cPTrhwWpxDjICEP2.CurrentY;
					double num15 = ftUB4cPTrhwWpxDjICEP2.SharedRowMaxHeight;
					bool flag2 = false;
					bool flag3 = list5.Count == 0 && list6.Count == 1 && list6[0].WidthOnSheet <= ftUB4cPTrhwWpxDjICEP2.MaxWidth;
					if (!(ftUB4cPTrhwWpxDjICEP2.IsSharedRowActive & flag3) || ftUB4cPTrhwWpxDjICEP2.SharedRowX - ftUB4cPTrhwWpxDjICEP2.Origin.X + list6[0].WidthOnSheet > ftUB4cPTrhwWpxDjICEP2.MaxWidth)
					{
						if (ftUB4cPTrhwWpxDjICEP2.IsSharedRowActive)
						{
							num14 -= ftUB4cPTrhwWpxDjICEP2.SharedRowMaxHeight + num9;
							num15 = 0.0;
						}
					}
					else
					{
						flag2 = true;
						num15 = Math.Max(ftUB4cPTrhwWpxDjICEP2.SharedRowMaxHeight, LlDLnbs9Xc1(E5MP3MS7Hf5));
					}
					double num16 = fgKLnwdPYEl(list6, list7, dictionary, list5, ftUB4cPTrhwWpxDjICEP2.MaxWidth, num9, num11, double_2, num12, num13);
					double num17 = num14;
					num17 = (flag2 ? (num17 - num15) : (num17 - num16));
					if (!(num14 < ftUB4cPTrhwWpxDjICEP2.Origin.Y - 0.01) || num17 >= ftUB4cPTrhwWpxDjICEP2.Origin.Y - ftUB4cPTrhwWpxDjICEP2.MaxHeight)
					{
						flag = true;
					}
					if (!flag)
					{
						FtUB4cPTrhwWpxDjICEP ftUB4cPTrhwWpxDjICEP3 = list4.Last();
						ViewSheet viewSheet2 = null;
						if (arrangeBeamViewsViewModel_0.IsOptionA)
						{
							using Transaction transaction3 = new Transaction(vhKLnWM2PGc, "Create Sheet");
							transaction3.Start();
							viewSheet2 = ViewSheet.Create(vhKLnWM2PGc, elementId);
							viewSheet2.Name = ftUB4cPTrhwWpxDjICEP3.BaseName;
							try
							{
								viewSheet2.SheetNumber = ftUB4cPTrhwWpxDjICEP3.BaseNumber + "." + ftUB4cPTrhwWpxDjICEP3.SheetSuffix;
							}
							catch
							{
							}
							Y79LnhCneOL(ftUB4cPTrhwWpxDjICEP3.Sheet, viewSheet2);
							transaction3.Commit();
						}
						else if (arrangeBeamViewsViewModel_0.IsOptionB)
						{
							if (num3 >= list3.Count)
							{
								using Transaction transaction4 = new Transaction(vhKLnWM2PGc, "Create Sheet (Fallback)");
								transaction4.Start();
								ElementId elementId2 = wNxLnGE7pAZ(ftUB4cPTrhwWpxDjICEP3.Sheet);
								if (elementId2 == null || elementId2 == ElementId.InvalidElementId)
								{
									elementId2 = elementId;
								}
								viewSheet2 = ViewSheet.Create(vhKLnWM2PGc, elementId2);
								viewSheet2.Name = ftUB4cPTrhwWpxDjICEP3.BaseName;
								try
								{
									viewSheet2.SheetNumber = ftUB4cPTrhwWpxDjICEP3.BaseNumber + "." + ftUB4cPTrhwWpxDjICEP3.SheetSuffix;
								}
								catch
								{
								}
								Y79LnhCneOL(ftUB4cPTrhwWpxDjICEP3.Sheet, viewSheet2);
								transaction4.Commit();
							}
							else
							{
								viewSheet2 = vhKLnWM2PGc.GetElement(list3[num3].Id) as ViewSheet;
								num3++;
							}
						}
						string baseNumber = viewSheet2.SheetNumber;
						string baseName = viewSheet2.Name;
						int sheetSuffix = 1;
						if (arrangeBeamViewsViewModel_0.IsOptionA || num3 > list3.Count)
						{
							baseNumber = ftUB4cPTrhwWpxDjICEP3.BaseNumber;
							baseName = ftUB4cPTrhwWpxDjICEP3.BaseName;
							sheetSuffix = ++ftUB4cPTrhwWpxDjICEP3.SheetSuffix;
						}
						XYZ xYZ3 = xYZ;
						double maxWidth = num2;
						double maxHeight2 = num;
						ftUB4cPTrhwWpxDjICEP = new FtUB4cPTrhwWpxDjICEP
						{
							Sheet = viewSheet2,
							Origin = xYZ3,
							MaxWidth = maxWidth,
							MaxHeight = maxHeight2,
							CurrentY = xYZ3.Y,
							SharedRowX = xYZ3.X,
							SharedRowMaxHeight = 0.0,
							IsSharedRowActive = false,
							BaseNumber = baseNumber,
							BaseName = baseName,
							SheetSuffix = sheetSuffix
						};
						list4.Add(ftUB4cPTrhwWpxDjICEP);
					}
					ViewSheet sheet = ftUB4cPTrhwWpxDjICEP.Sheet;
					double num18 = ftUB4cPTrhwWpxDjICEP.CurrentY;
					double num19 = ftUB4cPTrhwWpxDjICEP.SharedRowX;
					double num20 = ftUB4cPTrhwWpxDjICEP.SharedRowMaxHeight;
					bool isSharedRowActive = ftUB4cPTrhwWpxDjICEP.IsSharedRowActive;
					List<View> list8 = new List<View>();
					for (int num21 = 0; num21 < list6.Count; num21++)
					{
						foreach (ElementId item13 in dictionary[num21])
						{
							if (vhKLnWM2PGc.GetElement(item13) is View item)
							{
								list8.Add(item);
							}
						}
					}
					if (list8.Count != 0 || list6.Count != 1 || !(list6[0].WidthOnSheet <= ftUB4cPTrhwWpxDjICEP.MaxWidth))
					{
						if (isSharedRowActive)
						{
							num18 -= num20 + num9;
							num19 = ftUB4cPTrhwWpxDjICEP.Origin.X;
							num20 = 0.0;
							isSharedRowActive = false;
						}
						double num22 = num18;
						double offsetY = (0.0 - arrangeBeamViewsViewModel_0.LabelOffsetY) / 304.8;
						List<Viewport> list9 = new List<Viewport>();
						List<double> list10 = new List<double>();
						List<FJXeESPTaHDP1IeXI4BR> list11 = new List<FJXeESPTaHDP1IeXI4BR>();
						for (int num23 = 0; num23 < list6.Count; num23++)
						{
							FJXeESPTaHDP1IeXI4BR item2 = new FJXeESPTaHDP1IeXI4BR();
							list2.Add(item2);
							list11.Add(item2);
						}
						using (Transaction transaction5 = new Transaction(vhKLnWM2PGc, "Place MCD Viewports"))
						{
							transaction5.Start();
							double num24 = 0.0;
							for (int num25 = 0; num25 < list6.Count; num25++)
							{
								_ = list6[num25];
								ElementId elementId3 = list7[num25];
								View view = vhKLnWM2PGc.GetElement(elementId3) as View;
								double num26 = ((view != null) ? LlDLnbs9Xc1(view) : 1.0);
								list10.Add(num26);
								double x = ftUB4cPTrhwWpxDjICEP.Origin.X;
								double y = num22 - num24;
								YvvLnNNHfv9(view, list6.Count > 1);
								Viewport viewport = CFJLnviexXS(vhKLnWM2PGc, sheet, elementId3, new XYZ(x, y, 0.0));
								if (view != null)
								{
									try
									{
										view.CropBoxVisible = false;
									}
									catch
									{
									}
								}
								if (viewport != null)
								{
									list9.Add(viewport);
									Lvrh9kPT1oqWpd89fyDa item3 = new Lvrh9kPT1oqWpd89fyDa
									{
										Vp = viewport,
										View = view,
										OffsetY = offsetY,
										TargetTopLeft = new XYZ(x, y, 0.0)
									};
									list11[num25].Viewports.Add(item3);
									if (arrangeBeamViewsViewModel_0.SelectedMcdViewportType != null && arrangeBeamViewsViewModel_0.SelectedMcdViewportType.ElementType != null)
									{
										try
										{
											viewport.ChangeTypeId(arrangeBeamViewsViewModel_0.SelectedMcdViewportType.ElementType.Id);
										}
										catch
										{
										}
									}
								}
								else
								{
									list9.Add(null);
								}
								num24 += num26 + num9;
							}
							transaction5.Commit();
						}
						double num27 = 0.0;
						for (int num28 = 0; num28 < list6.Count; num28++)
						{
							num27 += list10[num28];
							if (num28 > 0)
							{
								num27 += num9;
							}
						}
						double num29 = num22 - num27;
						List<double?> list12 = new List<double?>();
						for (int num30 = 0; num30 < list6.Count; num30++)
						{
							Viewport viewport2 = list9[num30];
							View view2 = vhKLnWM2PGc.GetElement(list7[num30]) as View;
							double? item4 = null;
							if (viewport2 != null && view2 != null)
							{
								try
								{
									double num31 = 0.0;
									if (view2.CropBoxActive)
									{
										double double_4 = 0.0;
										double double_5 = 0.0;
										double double_6 = 0.0;
										double double_7 = 0.0;
										num31 = ((!WKMLn3HRn4o(view2, out double_4, out double_5, out double_6, out double_7)) ? ((view2.CropBox.Max.Y + view2.CropBox.Min.Y) / (2.0 * (double)view2.Scale)) : ((double_7 + double_6) / (2.0 * (double)view2.Scale)));
									}
									double num32 = viewport2.GetBoxOutline().MaximumPoint.Y - view2.Outline.Max.V;
									item4 = num32 + num31;
								}
								catch
								{
								}
							}
							list12.Add(item4);
						}
						Queue<View> queue = new Queue<View>(list8);
						using (Transaction transaction6 = new Transaction(vhKLnWM2PGc, "Place MCNs on the Right"))
						{
							transaction6.Start();
							for (int num33 = 0; num33 < list6.Count; num33++)
							{
								double widthOnSheet = list6[num33].WidthOnSheet;
								double num34 = list10[num33];
								double num35 = num22 - (double)num33 * (num34 + num9);
								double num36 = ftUB4cPTrhwWpxDjICEP.Origin.X + widthOnSheet + num12;
								while (queue.Count > 0)
								{
									View view3 = queue.Peek();
									double num37 = utnLnDInd2X(view3);
									double num38 = LlDLnbs9Xc1(view3);
									if (num36 + num37 > ftUB4cPTrhwWpxDjICEP.Origin.X + ftUB4cPTrhwWpxDjICEP.MaxWidth)
									{
										break;
									}
									double num39 = (list8.Any() ? list8.Max((View view_0) => LlDLnbs9Xc1(view_0)) : num38);
									double y2 = num35 - (num34 - num39) / 2.0;
									Viewport viewport3 = CFJLnviexXS(vhKLnWM2PGc, sheet, view3.Id, new XYZ(num36, y2, 0.0));
									if (view3 != null)
									{
										try
										{
											view3.CropBoxVisible = false;
										}
										catch
										{
										}
										try
										{
											Parameter parameter = ((Element)view3).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
											if (parameter != null && !parameter.IsReadOnly)
											{
												parameter.Set(0);
											}
										}
										catch
										{
										}
									}
									if (viewport3 != null)
									{
										ViewportTypeItem viewportTypeItem2 = HF6Ln9ipmiW(arrangeBeamViewsViewModel_0, view3.Id, bool_0: true);
										if (viewportTypeItem2?.ElementType != null)
										{
											viewport3.ChangeTypeId(viewportTypeItem2.ElementType.Id);
										}
										Lvrh9kPT1oqWpd89fyDa item5 = new Lvrh9kPT1oqWpd89fyDa
										{
											Vp = viewport3,
											View = view3,
											OffsetY = offsetY,
											TargetTopLeft = new XYZ(num36, y2, 0.0)
										};
										list11[num33].Viewports.Add(item5);
									}
									num36 += num37 + num11;
									queue.Dequeue();
								}
							}
							transaction6.Commit();
						}
						if (queue.Count <= 0)
						{
							num18 = num29 - num9;
						}
						else
						{
							double num40 = num29 - num13;
							while (queue.Count > 0)
							{
								double num41 = ftUB4cPTrhwWpxDjICEP.Origin.X;
								double num42 = 0.0;
								FJXeESPTaHDP1IeXI4BR fJXeESPTaHDP1IeXI4BR = new FJXeESPTaHDP1IeXI4BR();
								list2.Add(fJXeESPTaHDP1IeXI4BR);
								using (Transaction transaction7 = new Transaction(vhKLnWM2PGc, "Place MCNs Below"))
								{
									transaction7.Start();
									while (queue.Count > 0)
									{
										View view4 = queue.Peek();
										double num43 = utnLnDInd2X(view4);
										double num44 = LlDLnbs9Xc1(view4);
										if (!(num41 + num43 <= ftUB4cPTrhwWpxDjICEP.Origin.X + ftUB4cPTrhwWpxDjICEP.MaxWidth) && num41 > ftUB4cPTrhwWpxDjICEP.Origin.X)
										{
											break;
										}
										Viewport viewport4 = CFJLnviexXS(vhKLnWM2PGc, sheet, view4.Id, new XYZ(num41, num40, 0.0));
										if (view4 != null)
										{
											try
											{
												view4.CropBoxVisible = false;
											}
											catch
											{
											}
											try
											{
												Parameter parameter2 = ((Element)view4).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
												if (parameter2 != null && !parameter2.IsReadOnly)
												{
													parameter2.Set(0);
												}
											}
											catch
											{
											}
										}
										if (viewport4 != null)
										{
											ViewportTypeItem viewportTypeItem3 = HF6Ln9ipmiW(arrangeBeamViewsViewModel_0, view4.Id, bool_0: true);
											if (viewportTypeItem3?.ElementType != null)
											{
												viewport4.ChangeTypeId(viewportTypeItem3.ElementType.Id);
											}
											Lvrh9kPT1oqWpd89fyDa item6 = new Lvrh9kPT1oqWpd89fyDa
											{
												Vp = viewport4,
												View = view4,
												OffsetY = offsetY,
												TargetTopLeft = new XYZ(num41, num40, 0.0)
											};
											fJXeESPTaHDP1IeXI4BR.Viewports.Add(item6);
										}
										num41 += num43 + num11;
										if (!(num44 <= num42))
										{
											num42 = num44;
										}
										queue.Dequeue();
									}
									transaction7.Commit();
								}
								num40 -= num42 + num9;
							}
							num18 = num40;
						}
						isSharedRowActive = false;
						num19 = ftUB4cPTrhwWpxDjICEP.Origin.X;
						num20 = 0.0;
					}
					else
					{
						double widthOnSheet2 = list6[0].WidthOnSheet;
						ElementId elementId4 = list7[0];
						View view5 = vhKLnWM2PGc.GetElement(elementId4) as View;
						double num45 = ((view5 == null) ? 1.0 : LlDLnbs9Xc1(view5));
						if (isSharedRowActive && !(num19 + widthOnSheet2 <= ftUB4cPTrhwWpxDjICEP.Origin.X + ftUB4cPTrhwWpxDjICEP.MaxWidth))
						{
							num18 -= num20 + num9;
							num19 = ftUB4cPTrhwWpxDjICEP.Origin.X;
							num20 = 0.0;
						}
						isSharedRowActive = true;
						FJXeESPTaHDP1IeXI4BR fJXeESPTaHDP1IeXI4BR2;
						if (!(num19 > ftUB4cPTrhwWpxDjICEP.Origin.X + 0.01) || list2.Count <= 0)
						{
							fJXeESPTaHDP1IeXI4BR2 = new FJXeESPTaHDP1IeXI4BR();
							list2.Add(fJXeESPTaHDP1IeXI4BR2);
						}
						else
						{
							fJXeESPTaHDP1IeXI4BR2 = list2.Last();
						}
						using (Transaction transaction8 = new Transaction(vhKLnWM2PGc, "Place Shared Viewport"))
						{
							transaction8.Start();
							double x2 = num19;
							double y3 = num18;
							YvvLnNNHfv9(view5, list6.Count > 1);
							Viewport viewport5 = CFJLnviexXS(vhKLnWM2PGc, sheet, elementId4, new XYZ(x2, y3, 0.0));
							if (view5 != null)
							{
								try
								{
									view5.CropBoxVisible = false;
								}
								catch
								{
								}
							}
							if (viewport5 != null)
							{
								double offsetY2 = (0.0 - arrangeBeamViewsViewModel_0.LabelOffsetY) / 304.8;
								Lvrh9kPT1oqWpd89fyDa item7 = new Lvrh9kPT1oqWpd89fyDa
								{
									Vp = viewport5,
									View = view5,
									OffsetY = offsetY2,
									TargetTopLeft = new XYZ(x2, y3, 0.0)
								};
								fJXeESPTaHDP1IeXI4BR2.Viewports.Add(item7);
								if (arrangeBeamViewsViewModel_0.SelectedMcdViewportType != null && arrangeBeamViewsViewModel_0.SelectedMcdViewportType.ElementType != null)
								{
									try
									{
										viewport5.ChangeTypeId(arrangeBeamViewsViewModel_0.SelectedMcdViewportType.ElementType.Id);
									}
									catch
									{
									}
								}
							}
							transaction8.Commit();
						}
						num19 += widthOnSheet2 + num10;
						if (num45 > num20)
						{
							num20 = num45;
						}
					}
					ftUB4cPTrhwWpxDjICEP.CurrentY = num18;
					ftUB4cPTrhwWpxDjICEP.SharedRowX = num19;
					ftUB4cPTrhwWpxDjICEP.SharedRowMaxHeight = num20;
					ftUB4cPTrhwWpxDjICEP.IsSharedRowActive = isSharedRowActive;
				}
				try
				{
					vhKLnWM2PGc.Regenerate();
				}
				catch
				{
				}
				using (Transaction transaction9 = new Transaction(vhKLnWM2PGc, "Can chinh va can dong viewports"))
				{
					transaction9.Start();
					Dictionary<ElementId, ElementId> dictionary2 = new Dictionary<ElementId, ElementId>();
					Dictionary<ElementId, bool> dictionary3 = new Dictionary<ElementId, bool>();
					foreach (FJXeESPTaHDP1IeXI4BR item14 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport6 in item14.Viewports)
						{
							View view6 = viewport6.View;
							if (view6 != null)
							{
								View view7 = view6;
								if (view6.GetPrimaryViewId() != ElementId.InvalidElementId)
								{
									view7 = vhKLnWM2PGc.GetElement(view6.GetPrimaryViewId()) as View;
								}
								if (view7 != null && view7.ViewTemplateId != ElementId.InvalidElementId && !dictionary2.ContainsKey(view7.Id))
								{
									dictionary2[view7.Id] = view7.ViewTemplateId;
									view7.ViewTemplateId = ElementId.InvalidElementId;
								}
								if (!dictionary3.ContainsKey(view6.Id))
								{
									dictionary3[view6.Id] = view6.AreAnnotationCategoriesHidden;
									view6.AreAnnotationCategoriesHidden = true;
								}
								if (view7 != null && !dictionary3.ContainsKey(view7.Id))
								{
									dictionary3[view7.Id] = view7.AreAnnotationCategoriesHidden;
									view7.AreAnnotationCategoriesHidden = true;
								}
							}
						}
					}
					try
					{
						vhKLnWM2PGc.Regenerate();
					}
					catch
					{
					}
					Dictionary<ElementId, XYZ> dictionary4 = new Dictionary<ElementId, XYZ>();
					foreach (FJXeESPTaHDP1IeXI4BR item15 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport7 in item15.Viewports)
						{
							dictionary4[viewport7.Vp.Id] = viewport7.Vp.LabelOffset;
							try
							{
								viewport7.Vp.LabelOffset = new XYZ(10.0, 10.0, 0.0);
							}
							catch
							{
							}
						}
					}
					try
					{
						vhKLnWM2PGc.Regenerate();
					}
					catch
					{
					}
					Dictionary<ElementId, XYZ> dictionary5 = new Dictionary<ElementId, XYZ>();
					foreach (FJXeESPTaHDP1IeXI4BR item16 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport8 in item16.Viewports)
						{
							Outline outline = null;
							try
							{
								outline = viewport8.Vp.GetBoxOutline();
							}
							catch
							{
							}
							if (outline == null)
							{
								dictionary5[viewport8.Vp.Id] = viewport8.Vp.GetBoxCenter();
							}
							else
							{
								dictionary5[viewport8.Vp.Id] = outline.MinimumPoint;
							}
						}
					}
					foreach (FJXeESPTaHDP1IeXI4BR item17 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport9 in item17.Viewports)
						{
							try
							{
								viewport9.Vp.LabelOffset = new XYZ(-10.0, -10.0, 0.0);
							}
							catch
							{
							}
						}
					}
					try
					{
						vhKLnWM2PGc.Regenerate();
					}
					catch
					{
					}
					Dictionary<ElementId, Outline> dictionary6 = new Dictionary<ElementId, Outline>();
					foreach (FJXeESPTaHDP1IeXI4BR item18 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport10 in item18.Viewports)
						{
							Outline outline2 = null;
							try
							{
								outline2 = viewport10.Vp.GetBoxOutline();
							}
							catch
							{
							}
							XYZ minimumPoint = ((!dictionary5.ContainsKey(viewport10.Vp.Id)) ? viewport10.Vp.GetBoxCenter() : dictionary5[viewport10.Vp.Id]);
							XYZ maximumPoint = ((outline2 == null) ? viewport10.Vp.GetBoxCenter() : outline2.MaximumPoint);
							dictionary6[viewport10.Vp.Id] = new Outline(minimumPoint, maximumPoint);
						}
					}
					Dictionary<ElementId, Outline> dictionary7 = new Dictionary<ElementId, Outline>(dictionary6);
					foreach (KeyValuePair<ElementId, bool> item19 in dictionary3)
					{
						try
						{
							if (vhKLnWM2PGc.GetElement(item19.Key) is View view8)
							{
								view8.AreAnnotationCategoriesHidden = item19.Value;
							}
						}
						catch
						{
						}
					}
					try
					{
						vhKLnWM2PGc.Regenerate();
					}
					catch
					{
					}
					foreach (FJXeESPTaHDP1IeXI4BR item20 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport11 in item20.Viewports)
						{
							try
							{
								viewport11.Vp.LabelOffset = new XYZ(10.0, 10.0, 0.0);
							}
							catch
							{
							}
						}
					}
					try
					{
						vhKLnWM2PGc.Regenerate();
					}
					catch
					{
					}
					Dictionary<ElementId, XYZ> dictionary8 = new Dictionary<ElementId, XYZ>();
					Dictionary<ElementId, Outline> dictionary9 = new Dictionary<ElementId, Outline>();
					foreach (FJXeESPTaHDP1IeXI4BR item21 in list2)
					{
						foreach (Lvrh9kPT1oqWpd89fyDa viewport12 in item21.Viewports)
						{
							Outline outline3 = null;
							try
							{
								outline3 = viewport12.Vp.GetBoxOutline();
							}
							catch
							{
							}
							Dictionary<ElementId, XYZ> dictionary10 = dictionary8;
							ElementId id = viewport12.Vp.Id;
							XYZ value3;
							if (outline3 != null)
							{
								value3 = outline3.MinimumPoint;
							}
							else
							{
								value3 = ((!dictionary7.ContainsKey(viewport12.Vp.Id)) ? viewport12.Vp.GetBoxCenter() : dictionary7[viewport12.Vp.Id].MinimumPoint);
							}
							dictionary10[id] = value3;
							Outline outline4 = null;
							try
							{
								outline4 = viewport12.Vp.GetLabelOutline();
							}
							catch
							{
							}
							if (outline4 == null)
							{
								outline4 = outline3;
							}
							dictionary9[viewport12.Vp.Id] = outline4;
						}
					}
					foreach (KeyValuePair<ElementId, ElementId> item22 in dictionary2)
					{
						try
						{
							if (vhKLnWM2PGc.GetElement(item22.Key) is View view9)
							{
								view9.ViewTemplateId = item22.Value;
							}
						}
						catch
						{
						}
					}
					try
					{
						vhKLnWM2PGc.Regenerate();
					}
					catch
					{
					}
					foreach (FJXeESPTaHDP1IeXI4BR item23 in list2)
					{
						if (item23.Viewports.Count == 0)
						{
							continue;
						}
						double num46 = 0.0;
						Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa = item23.Viewports.FirstOrDefault((Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa_0) => !bE1LnJqxxZq(lvrh9kPT1oqWpd89fyDa_0.View));
						if (lvrh9kPT1oqWpd89fyDa == null || !dictionary6.ContainsKey(lvrh9kPT1oqWpd89fyDa.Vp.Id))
						{
							double num47 = double.MinValue;
							foreach (Lvrh9kPT1oqWpd89fyDa viewport13 in item23.Viewports)
							{
								if (dictionary6.TryGetValue(viewport13.Vp.Id, out var value4) && value4.MaximumPoint.Y > num47)
								{
									num47 = value4.MaximumPoint.Y;
								}
							}
							num46 = ((num47 <= double.MinValue) ? item23.Viewports[0].TargetTopLeft.Y : num47);
						}
						else
						{
							num46 = dictionary6[lvrh9kPT1oqWpd89fyDa.Vp.Id].MaximumPoint.Y;
						}
						foreach (Lvrh9kPT1oqWpd89fyDa viewport14 in item23.Viewports)
						{
							if (dictionary6.TryGetValue(viewport14.Vp.Id, out var value5))
							{
								double y4 = value5.MaximumPoint.Y;
								double x3 = value5.MinimumPoint.X;
								double num48 = num46 - y4;
								double num49 = viewport14.TargetTopLeft.X - x3;
								XYZ boxCenter = viewport14.Vp.GetBoxCenter();
								viewport14.Vp.SetBoxCenter(new XYZ(boxCenter.X + num49, boxCenter.Y + num48, 0.0));
								dictionary6[viewport14.Vp.Id] = new Outline(new XYZ(value5.MinimumPoint.X + num49, value5.MinimumPoint.Y + num48, 0.0), new XYZ(value5.MaximumPoint.X + num49, value5.MaximumPoint.Y + num48, 0.0));
							}
						}
					}
					double num50 = (0.0 - arrangeBeamViewsViewModel_0.McdLabelOffsetY) / 304.8;
					double num51 = (0.0 - arrangeBeamViewsViewModel_0.McnLabelOffsetY) / 304.8;
					foreach (FJXeESPTaHDP1IeXI4BR item24 in list2)
					{
						if (item24.Viewports.Count == 0)
						{
							continue;
						}
						List<Lvrh9kPT1oqWpd89fyDa> list13 = item24.Viewports.Where((Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa_0) => !bE1LnJqxxZq(lvrh9kPT1oqWpd89fyDa_0.View)).ToList();
						List<Lvrh9kPT1oqWpd89fyDa> list14 = item24.Viewports.Where((Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa_0) => bE1LnJqxxZq(lvrh9kPT1oqWpd89fyDa_0.View)).ToList();
						double num52 = 0.0;
						foreach (Lvrh9kPT1oqWpd89fyDa item25 in list13)
						{
							if (dictionary7.TryGetValue(item25.Vp.Id, out var value6))
							{
								XYZ xYZ4 = (dictionary8.ContainsKey(item25.Vp.Id) ? dictionary8[item25.Vp.Id] : value6.MinimumPoint);
								double num53 = value6.MinimumPoint.Y - xYZ4.Y;
								if (num53 > num52)
								{
									num52 = num53;
								}
							}
						}
						num52 = Math.Max(0.0, num52);
						double num54 = 0.0;
						foreach (Lvrh9kPT1oqWpd89fyDa item26 in list14)
						{
							if (dictionary7.TryGetValue(item26.Vp.Id, out var value7))
							{
								XYZ xYZ5 = (dictionary8.ContainsKey(item26.Vp.Id) ? dictionary8[item26.Vp.Id] : value7.MinimumPoint);
								double num55 = value7.MinimumPoint.Y - xYZ5.Y;
								if (num55 > num54)
								{
									num54 = num55;
								}
							}
						}
						num54 = Math.Max(0.0, num54);
						foreach (Lvrh9kPT1oqWpd89fyDa item27 in list13)
						{
							if (dictionary7.TryGetValue(item27.Vp.Id, out var value8))
							{
								double num56 = value8.MinimumPoint.Y - num52 + num50;
								XYZ xYZ6 = (dictionary9.ContainsKey(item27.Vp.Id) ? dictionary9[item27.Vp.Id].MinimumPoint : value8.MinimumPoint);
								XYZ xYZ7 = ((!dictionary9.ContainsKey(item27.Vp.Id)) ? value8.MaximumPoint : dictionary9[item27.Vp.Id].MaximumPoint);
								double num57 = (xYZ6.X + xYZ7.X) / 2.0;
								double y5 = xYZ7.Y;
								double num58 = (value8.MinimumPoint.X + value8.MaximumPoint.X) / 2.0 - num57;
								double num59 = num56 - y5;
								try
								{
									item27.Vp.LabelOffset = new XYZ(10.0 + num58, 10.0 + num59, 0.0);
								}
								catch
								{
								}
							}
						}
						foreach (Lvrh9kPT1oqWpd89fyDa item28 in list14)
						{
							if (dictionary7.TryGetValue(item28.Vp.Id, out var value9))
							{
								double num60 = value9.MinimumPoint.Y - num54 + num51;
								XYZ xYZ8 = (dictionary9.ContainsKey(item28.Vp.Id) ? dictionary9[item28.Vp.Id].MinimumPoint : value9.MinimumPoint);
								XYZ xYZ9 = ((!dictionary9.ContainsKey(item28.Vp.Id)) ? value9.MaximumPoint : dictionary9[item28.Vp.Id].MaximumPoint);
								double num61 = (xYZ8.X + xYZ9.X) / 2.0;
								double y6 = xYZ9.Y;
								double num62 = (value9.MinimumPoint.X + value9.MaximumPoint.X) / 2.0 - num61;
								double num63 = num60 - y6;
								try
								{
									item28.Vp.LabelOffset = new XYZ(10.0 + num62, 10.0 + num63, 0.0);
								}
								catch
								{
								}
							}
						}
					}
					transaction9.Commit();
				}
				transactionGroup.Assimilate();
			}
			arrangeBeamViewsViewModel_0.PickStatus = $"Hoàn tất bố trí {count} dầm!";
			Dispatcher.CurrentDispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
			{
			}));
		}
		else
		{
			N8JLnlHUDi2(arrangeBeamViewsViewModel_0, xyz_0, xyz_1);
		}
	}

	private void YvvLnNNHfv9(View view_0, bool bool_0)
	{
		if (view_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(bool_0 ? 1 : 0);
			}
			if (bool_0)
			{
				ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
				if (cropRegionShapeManager != null)
				{
					cropRegionShapeManager.LeftAnnotationCropOffset = 0.0;
					cropRegionShapeManager.RightAnnotationCropOffset = 0.0;
					cropRegionShapeManager.TopAnnotationCropOffset = 0.5;
					cropRegionShapeManager.BottomAnnotationCropOffset = 0.5;
				}
			}
		}
		catch
		{
		}
	}

	private static List<string> UGCLncMEo60(string string_0)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Replace(" và ", ",").Replace(" va ", ",").Split(new char[4] { ',', ';', '&', '+' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim('_', ' ', '-');
				if (!string.IsNullOrWhiteSpace(text))
				{
					list.Add(text);
				}
			}
			return list;
		}
		return list;
	}

	private static bool C4MLnTD4fAl(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			return false;
		}
		int num = string_0.IndexOf(string_1, StringComparison.OrdinalIgnoreCase);
		while (true)
		{
			if (num < 0)
			{
				return false;
			}
			if (num <= 0 || !char.IsLetterOrDigit(string_0[num - 1]))
			{
				int num2 = num + string_1.Length;
				if (num2 == string_0.Length)
				{
					return true;
				}
				char c = string_0[num2];
				if (char.IsLetterOrDigit(c))
				{
					num = string_0.IndexOf(string_1, num + 1, StringComparison.OrdinalIgnoreCase);
					continue;
				}
				if (num2 + 1 >= string_0.Length || !char.IsDigit(string_0[num2 + 1]) || (c != '-' && c != '_' && c != ' '))
				{
					break;
				}
				num = string_0.IndexOf(string_1, num + 1, StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				num = string_0.IndexOf(string_1, num + 1, StringComparison.OrdinalIgnoreCase);
			}
		}
		return true;
	}

	private static bool WKMLn3HRn4o(View view_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		if (view_0 != null)
		{
			if (view_0.CropBoxActive)
			{
				try
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						IList<CurveLoop> cropShape = cropRegionShapeManager.GetCropShape();
						if (cropShape != null && cropShape.Count > 0)
						{
							Transform inverse = view_0.CropBox.Transform.Inverse;
							double num = double.MaxValue;
							double num2 = double.MinValue;
							double num3 = double.MaxValue;
							double num4 = double.MinValue;
							bool flag = false;
							foreach (CurveLoop item in cropShape)
							{
								foreach (Curve item2 in item)
								{
									for (int i = 0; i < 2; i++)
									{
										XYZ endPoint = item2.GetEndPoint(i);
										XYZ xYZ = inverse.OfPoint(endPoint);
										if (!(xYZ.X >= num))
										{
											num = xYZ.X;
										}
										if (!(xYZ.X <= num2))
										{
											num2 = xYZ.X;
										}
										if (!(xYZ.Y >= num3))
										{
											num3 = xYZ.Y;
										}
										if (!(xYZ.Y <= num4))
										{
											num4 = xYZ.Y;
										}
										flag = true;
									}
								}
							}
							if (flag)
							{
								double_0 = num;
								double_1 = num2;
								double_2 = num3;
								double_3 = num4;
								return true;
							}
						}
					}
				}
				catch
				{
				}
				BoundingBoxXYZ cropBox = view_0.CropBox;
				if (cropBox != null)
				{
					double_0 = cropBox.Min.X;
					double_1 = cropBox.Max.X;
					double_2 = cropBox.Min.Y;
					double_3 = cropBox.Max.Y;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool sRBLnZRxBWx(View view_0, View view_1, double double_0 = 500.0)
	{
		if (view_0 != null && view_1 != null)
		{
			if (view_1.ViewType != ViewType.DraftingView)
			{
				try
				{
					if (view_0.CropBox == null || !view_0.CropBoxActive)
					{
						return true;
					}
					if (WKMLn3HRn4o(view_0, out var double_1, out var double_2, out var _, out var _))
					{
						XYZ xYZ = view_0.CropBox.Transform.Inverse.OfPoint(view_1.Origin);
						double num = double_0 / 304.8;
						return !(xYZ.X < double_1 - num) && xYZ.X <= double_2 + num;
					}
					return true;
				}
				catch
				{
					return true;
				}
			}
			return true;
		}
		return false;
	}

	private double nZkLnP7cqyn(View view_0)
	{
		if (view_0 == null)
		{
			return 1.0;
		}
		if (view_0.CropBoxActive)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			if (WKMLn3HRn4o(view_0, out double_, out double_2, out double_3, out double_4))
			{
				return (double_2 - double_) / (double)view_0.Scale;
			}
			if (view_0.CropBox != null)
			{
				return (view_0.CropBox.Max.X - view_0.CropBox.Min.X) / (double)view_0.Scale;
			}
		}
		try
		{
			BoundingBoxUV outline = view_0.Outline;
			if (outline != null)
			{
				return outline.Max.U - outline.Min.U;
			}
		}
		catch
		{
		}
		return 1.0;
	}

	private double G9yLnRq6Hry(Viewport viewport_0, View view_0)
	{
		if (view_0 == null || viewport_0 == null)
		{
			return 0.0;
		}
		double num = ((view_0.Scale <= 0) ? 1 : view_0.Scale);
		Outline labelOutline = viewport_0.GetLabelOutline();
		if (labelOutline != null)
		{
			double num2 = 0.0;
			bool flag = false;
			try
			{
				num2 = viewport_0.LabelLineLength;
			}
			catch
			{
			}
			if (!(num2 <= 1E-09))
			{
				try
				{
					viewport_0.LabelLineLength = 0.0;
					vhKLnWM2PGc.Regenerate();
					flag = true;
				}
				catch
				{
				}
			}
			Outline outline;
			try
			{
				outline = viewport_0.GetLabelOutline();
			}
			catch
			{
				outline = labelOutline;
			}
			if (outline == null)
			{
				outline = labelOutline;
			}
			double num3 = (outline.MinimumPoint.X + outline.MaximumPoint.X) / 2.0;
			ElementId viewTemplateId = ElementId.InvalidElementId;
			bool flag2 = false;
			View view = view_0;
			if (view_0.GetPrimaryViewId() != ElementId.InvalidElementId)
			{
				view = vhKLnWM2PGc.GetElement(view_0.GetPrimaryViewId()) as View;
			}
			try
			{
				if (view != null && view.ViewTemplateId != ElementId.InvalidElementId)
				{
					viewTemplateId = view.ViewTemplateId;
					view.ViewTemplateId = ElementId.InvalidElementId;
					flag2 = true;
				}
			}
			catch
			{
			}
			bool areAnnotationCategoriesHidden = false;
			bool flag3 = false;
			double num4 = 0.0;
			try
			{
				if (!(areAnnotationCategoriesHidden = view?.AreAnnotationCategoriesHidden ?? view_0.AreAnnotationCategoriesHidden))
				{
					if (view != null)
					{
						view.AreAnnotationCategoriesHidden = true;
					}
					view_0.AreAnnotationCategoriesHidden = true;
					vhKLnWM2PGc.Regenerate();
					flag3 = true;
				}
				double num5 = 0.0;
				BoundingBoxXYZ cropBox = view_0.CropBox;
				if (cropBox != null)
				{
					num5 = (cropBox.Min.X + cropBox.Max.X) / 2.0;
				}
				double num6 = viewport_0.GetBoxCenter().X - num5 / num;
				double num7 = num5;
				if (view_0.CropBoxActive)
				{
					IList<CurveLoop> list = view_0.GetCropRegionShapeManager()?.GetCropShape();
					if (list != null && list.Count > 0)
					{
						Transform inverse = view_0.CropBox.Transform.Inverse;
						double num8 = double.MaxValue;
						double num9 = double.MinValue;
						foreach (CurveLoop item in list)
						{
							foreach (Curve item2 in item)
							{
								for (int i = 0; i < 2; i++)
								{
									double x = inverse.OfPoint(item2.GetEndPoint(i)).X;
									if (!(x >= num8))
									{
										num8 = x;
									}
									if (!(x <= num9))
									{
										num9 = x;
									}
								}
							}
						}
						if (num8 <= num9)
						{
							num7 = (num8 + num9) / 2.0;
						}
					}
				}
				double num10 = num7;
				num4 = num6 + num10 / num;
			}
			catch
			{
				num4 = viewport_0.GetBoxCenter().X;
			}
			finally
			{
				if (flag3)
				{
					try
					{
						if (view != null)
						{
							view.AreAnnotationCategoriesHidden = areAnnotationCategoriesHidden;
						}
						view_0.AreAnnotationCategoriesHidden = areAnnotationCategoriesHidden;
					}
					catch
					{
					}
				}
				if (flag2 && view != null)
				{
					try
					{
						view.ViewTemplateId = viewTemplateId;
					}
					catch
					{
					}
				}
				if (flag)
				{
					try
					{
						viewport_0.LabelLineLength = num2;
					}
					catch
					{
					}
				}
				try
				{
					vhKLnWM2PGc.Regenerate();
				}
				catch
				{
				}
			}
			double num11 = num4 - num3;
			return viewport_0.LabelOffset.X + num11;
		}
		return viewport_0.LabelOffset.X;
	}

	private bool bE1LnJqxxZq(View view_0)
	{
		if (view_0 != null)
		{
			return BQQLn8SWYFt.Contains(view_0.Id);
		}
		return false;
	}

	private double utnLnDInd2X(View view_0)
	{
		double result = 1.0;
		double double_;
		double double_2;
		double double_3;
		double double_4;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					result = outline.Max.U - outline.Min.U + 0.016404199475065617;
				}
			}
			catch
			{
			}
		}
		else if (WKMLn3HRn4o(view_0, out double_, out double_2, out double_3, out double_4))
		{
			result = (double_2 - double_) / (double)view_0.Scale + 25.0 / 381.0;
		}
		return result;
	}

	private double LlDLnbs9Xc1(View view_0)
	{
		double result = 1.0;
		double double_;
		double double_2;
		double double_3;
		double double_4;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					result = outline.Max.V - outline.Min.V + 25.0 / 762.0;
				}
			}
			catch
			{
			}
		}
		else if (WKMLn3HRn4o(view_0, out double_, out double_2, out double_3, out double_4))
		{
			result = (double_4 - double_3) / (double)view_0.Scale + 25.0 / 762.0;
		}
		return result;
	}

	private Viewport CFJLnviexXS(Document document_1, ViewSheet viewSheet_0, ElementId elementId_0, XYZ xyz_0)
	{
		List<Viewport> list = (from Viewport v in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
			where v.ViewId == elementId_0
			select v).ToList();
		Viewport viewport = null;
		foreach (Viewport item in list)
		{
			if (!(item.SheetId == viewSheet_0.Id))
			{
				try
				{
					document_1.Delete(item.Id);
				}
				catch
				{
				}
			}
			else
			{
				viewport = item;
			}
		}
		if (viewport == null)
		{
			if (!Viewport.CanAddViewToSheet(document_1, viewSheet_0.Id, elementId_0))
			{
				return null;
			}
			viewport = Viewport.Create(document_1, viewSheet_0.Id, elementId_0, xyz_0);
		}
		Outline boxOutline = viewport.GetBoxOutline();
		double x = boxOutline.MinimumPoint.X;
		double y = boxOutline.MaximumPoint.Y;
		double num = xyz_0.X - x;
		double num2 = xyz_0.Y - y;
		XYZ boxCenter = viewport.GetBoxCenter();
		viewport.SetBoxCenter(new XYZ(boxCenter.X + num, boxCenter.Y + num2, 0.0));
		return viewport;
	}

	private void WU0LnBepD29(Document document_1, ElementId elementId_0)
	{
		foreach (Viewport item in (from Viewport v in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
			where v.ViewId == elementId_0
			select v).ToList())
		{
			try
			{
				document_1.Delete(item.Id);
			}
			catch
			{
			}
		}
	}

	private ElementId wNxLnGE7pAZ(ViewSheet viewSheet_0)
	{
		Element? element = new FilteredElementCollector(vhKLnWM2PGc, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault();
		object obj;
		if (element != null)
		{
			obj = element.GetTypeId();
			if (obj != null)
			{
				goto IL_004a;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_004a;
		IL_004a:
		return (ElementId)obj;
	}

	private void Y79LnhCneOL(ViewSheet viewSheet_0, ViewSheet viewSheet_1)
	{
		foreach (Parameter parameter3 in viewSheet_0.Parameters)
		{
			if (parameter3.IsReadOnly || !(parameter3.Definition.Name != "Sheet Number") || !(parameter3.Definition.Name != "Sheet Name"))
			{
				continue;
			}
			Parameter parameter2 = ((Element)viewSheet_1).get_Parameter(parameter3.Definition);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				switch (parameter3.StorageType)
				{
				case StorageType.ElementId:
					parameter2.Set(parameter3.AsElementId());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				}
			}
		}
	}

	private double fgKLnwdPYEl(List<BeamViewSplitter.MbrNI9PZx6hdUZtyICgk> list_0, List<ElementId> list_1, Dictionary<int, List<ElementId>> dictionary_0, List<View> list_2, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			double num2 = ((!(vhKLnWM2PGc.GetElement(list_1[i]) is View view_)) ? 1.0 : LlDLnbs9Xc1(view_));
			num += num2;
			if (i > 0)
			{
				num += double_1;
			}
		}
		double num3 = 0.0 - num;
		double num4 = num3;
		List<View> list = new List<View>();
		for (int j = 0; j < list_0.Count; j++)
		{
			if (!dictionary_0.TryGetValue(j, out var value))
			{
				continue;
			}
			foreach (ElementId item2 in value)
			{
				if (vhKLnWM2PGc.GetElement(item2) is View item)
				{
					list.Add(item);
				}
			}
		}
		Queue<View> queue = new Queue<View>(list);
		double num5 = 0.0;
		for (int k = 0; k < list_0.Count; k++)
		{
			double num6 = ((!(vhKLnWM2PGc.GetElement(list_1[k]) is View view_2)) ? 1.0 : LlDLnbs9Xc1(view_2));
			double widthOnSheet = list_0[k].WidthOnSheet;
			double num7 = widthOnSheet + double_4;
			double num8 = num5 - num6 / 2.0;
			while (queue.Count > 0)
			{
				View view_3 = queue.Peek();
				double num9 = utnLnDInd2X(view_3);
				double num10 = LlDLnbs9Xc1(view_3);
				if (num7 + num9 > double_0)
				{
					break;
				}
				double num11 = num8 - num10 / 2.0;
				if (!(num11 >= num4))
				{
					num4 = num11;
				}
				num7 += num9 + double_2;
				queue.Dequeue();
			}
			num5 -= num6 + double_1;
		}
		if (queue.Count > 0)
		{
			double num12 = num3 - double_5;
			while (queue.Count > 0)
			{
				double num13 = 0.0;
				double num14 = 0.0;
				while (queue.Count > 0)
				{
					View view_4 = queue.Peek();
					double num15 = utnLnDInd2X(view_4);
					double num16 = LlDLnbs9Xc1(view_4);
					if (!(num13 + num15 <= double_0) && !(num13 <= 0.0))
					{
						break;
					}
					num13 += num15 + double_2;
					if (!(num16 <= num14))
					{
						num14 = num16;
					}
					queue.Dequeue();
				}
				num12 -= num14;
				if (!(num12 >= num4))
				{
					num4 = num12;
				}
				if (queue.Count > 0)
				{
					num12 -= double_3;
				}
			}
		}
		return 0.0 - num4;
	}

	private BoundingBoxXYZ AehLnQm3BWW(ViewSheet viewSheet_0)
	{
		if (viewSheet_0 != null)
		{
			return ArrangeBeamViewsViewModel.cqnLHBWhQ5K(new FilteredElementCollector(vhKLnWM2PGc, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault() as FamilyInstance);
		}
		return null;
	}

	public static BoundingBoxXYZ KMyLn6uOC2n(object object_1)
	{
		return ArrangeBeamViewsViewModel.cqnLHBWhQ5K(object_1);
	}

	private static BoundingBoxXYZ zUBLnrQyy8i(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		Document document = element_0.Document;
		Options options = new Options();
		options.ComputeReferences = false;
		options.DetailLevel = ViewDetailLevel.Fine;
		if (element_0.OwnerViewId != null && element_0.OwnerViewId != ElementId.InvalidElementId && document.GetElement(element_0.OwnerViewId) is View { ViewType: not ViewType.DrawingSheet } view)
		{
			options.View = view;
		}
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		double double_ = double.MaxValue;
		double double_2 = double.MinValue;
		double double_3 = double.MaxValue;
		double double_4 = double.MinValue;
		bool bool_ = false;
		lSDLnXeWvS2(geometryElement, document, ref double_, ref double_2, ref double_3, ref double_4, ref bool_);
		if (bool_)
		{
			return new BoundingBoxXYZ
			{
				Min = new XYZ(double_, double_3, 0.0),
				Max = new XYZ(double_2, double_4, 0.0)
			};
		}
		return null;
	}

	private static void lSDLnXeWvS2(object object_1, Document document_1, ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref bool bool_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Line { GraphicsStyleId: var graphicsStyleId } line))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				try
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						lSDLnXeWvS2(instanceGeometry, document_1, ref double_0, ref double_1, ref double_2, ref double_3, ref bool_0);
					}
				}
				catch
				{
				}
				if (bool_0)
				{
					continue;
				}
				try
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						Transform transform = geometryInstance.Transform;
						PGJLn0XSPY2(symbolGeometry, document_1, transform, ref double_0, ref double_1, ref double_2, ref double_3, ref bool_0);
					}
				}
				catch
				{
				}
			}
			else if (graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId && document_1.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle && graphicsStyle.GraphicsStyleCategory.Name.Equals("Sheets", StringComparison.OrdinalIgnoreCase))
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				double_0 = Math.Min(double_0, Math.Min(endPoint.X, endPoint2.X));
				double_1 = Math.Max(double_1, Math.Max(endPoint.X, endPoint2.X));
				double_2 = Math.Min(double_2, Math.Min(endPoint.Y, endPoint2.Y));
				double_3 = Math.Max(double_3, Math.Max(endPoint.Y, endPoint2.Y));
				bool_0 = true;
			}
		}
	}

	private static void PGJLn0XSPY2(object object_1, Document document_1, Transform transform_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref bool bool_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Line { GraphicsStyleId: var graphicsStyleId } line))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				try
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
						PGJLn0XSPY2(symbolGeometry, document_1, transform_1, ref double_0, ref double_1, ref double_2, ref double_3, ref bool_0);
					}
				}
				catch
				{
				}
			}
			else if (graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId && document_1.GetElement(graphicsStyleId) is GraphicsStyle { GraphicsStyleCategory: not null } graphicsStyle && graphicsStyle.GraphicsStyleCategory.Name.Equals("Sheets", StringComparison.OrdinalIgnoreCase))
			{
				XYZ xYZ = transform_0.OfPoint(line.GetEndPoint(0));
				XYZ xYZ2 = transform_0.OfPoint(line.GetEndPoint(1));
				double_0 = Math.Min(double_0, Math.Min(xYZ.X, xYZ2.X));
				double_1 = Math.Max(double_1, Math.Max(xYZ.X, xYZ2.X));
				double_2 = Math.Min(double_2, Math.Min(xYZ.Y, xYZ2.Y));
				double_3 = Math.Max(double_3, Math.Max(xYZ.Y, xYZ2.Y));
				bool_0 = true;
			}
		}
	}

	[CompilerGenerated]
	private View haxLn2y7qhR(BeamViewItem xmcFEJLn5THjyTRDJc06_0)
	{
		return vhKLnWM2PGc.GetElement(xmcFEJLn5THjyTRDJc06_0.Id) as View;
	}

	[CompilerGenerated]
	private double VVtLnf4UoaO(View view_0)
	{
		return LlDLnbs9Xc1(view_0);
	}

	[CompilerGenerated]
	private bool Mu5LnIYksut(Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa_0)
	{
		return !bE1LnJqxxZq(lvrh9kPT1oqWpd89fyDa_0.View);
	}

	[CompilerGenerated]
	private bool hpnLnyg8dFu(Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa_0)
	{
		return !bE1LnJqxxZq(lvrh9kPT1oqWpd89fyDa_0.View);
	}

	[CompilerGenerated]
	private bool fqqLnSF3sQY(Lvrh9kPT1oqWpd89fyDa lvrh9kPT1oqWpd89fyDa_0)
	{
		return bE1LnJqxxZq(lvrh9kPT1oqWpd89fyDa_0.View);
	}

	internal static bool PFFtbswrkhM020IsVA4r()
	{
		return WUlUaewrowmgwH0DO5MU == null;
	}
}
