using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.ViewSheet.ViewArranger;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ColumnViewArrangerService
{
	public class xZUuQiPcBix96pftmRmT
	{
		[CompilerGenerated]
		private double zXNPcGmk3UX;

		[CompilerGenerated]
		private double NniPchNxYSC;

		[CompilerGenerated]
		private List<Viewport> lMaPcwePwiA = new List<Viewport>();

		private static object N52alM0lhPeRZdSjqIbG;

		public double TopY
		{
			[CompilerGenerated]
			get
			{
				return zXNPcGmk3UX;
			}
			[CompilerGenerated]
			set
			{
				zXNPcGmk3UX = value;
			}
		}

		public double MaxHeight
		{
			[CompilerGenerated]
			get
			{
				return NniPchNxYSC;
			}
			[CompilerGenerated]
			set
			{
				NniPchNxYSC = value;
			}
		}

		public List<Viewport> Viewports
		{
			[CompilerGenerated]
			get
			{
				return lMaPcwePwiA;
			}
			[CompilerGenerated]
			set
			{
				lMaPcwePwiA = value;
			}
		}

		internal static bool REJ18C0lw8xZqWp1yNnv()
		{
			return N52alM0lhPeRZdSjqIbG == null;
		}
	}

	public class DmtYjoPcQKohRqDBaCTP
	{
		[CompilerGenerated]
		private ViewSheet GZQPc6dNpHE;

		[CompilerGenerated]
		private double h5mPcrQNsH3;

		[CompilerGenerated]
		private double T0pPcXPkNIE;

		[CompilerGenerated]
		private double MOiPc0N7glY;

		[CompilerGenerated]
		private string kPcPc2aTGiY;

		[CompilerGenerated]
		private string dqjPcfiFTw7;

		[CompilerGenerated]
		private int XDuPcISFSWj;

		[CompilerGenerated]
		private List<xZUuQiPcBix96pftmRmT> VnrPcyoSMpD = new List<xZUuQiPcBix96pftmRmT>();

		[CompilerGenerated]
		private xZUuQiPcBix96pftmRmT YwLPcSLe2GN;

		[CompilerGenerated]
		private List<Viewport> K8CPcWUH14j = new List<Viewport>();

		[CompilerGenerated]
		private List<Viewport> JqmPc8r5Gai = new List<Viewport>();

		internal static object RX2W9K0l6w4AIRgIWb2u;

		public ViewSheet Sheet
		{
			[CompilerGenerated]
			get
			{
				return GZQPc6dNpHE;
			}
			[CompilerGenerated]
			set
			{
				GZQPc6dNpHE = value;
			}
		}

		public double CurrentX
		{
			[CompilerGenerated]
			get
			{
				return h5mPcrQNsH3;
			}
			[CompilerGenerated]
			set
			{
				h5mPcrQNsH3 = value;
			}
		}

		public double CurrentY
		{
			[CompilerGenerated]
			get
			{
				return T0pPcXPkNIE;
			}
			[CompilerGenerated]
			set
			{
				T0pPcXPkNIE = value;
			}
		}

		public double MaxRowHeight
		{
			[CompilerGenerated]
			get
			{
				return MOiPc0N7glY;
			}
			[CompilerGenerated]
			set
			{
				MOiPc0N7glY = value;
			}
		}

		public string BaseNumber
		{
			[CompilerGenerated]
			get
			{
				return kPcPc2aTGiY;
			}
			[CompilerGenerated]
			set
			{
				kPcPc2aTGiY = value;
			}
		}

		public string BaseName
		{
			[CompilerGenerated]
			get
			{
				return dqjPcfiFTw7;
			}
			[CompilerGenerated]
			set
			{
				dqjPcfiFTw7 = value;
			}
		}

		public int SheetSuffix
		{
			[CompilerGenerated]
			get
			{
				return XDuPcISFSWj;
			}
			[CompilerGenerated]
			set
			{
				XDuPcISFSWj = value;
			}
		}

		public List<xZUuQiPcBix96pftmRmT> Rows
		{
			[CompilerGenerated]
			get
			{
				return VnrPcyoSMpD;
			}
			[CompilerGenerated]
			set
			{
				VnrPcyoSMpD = value;
			}
		}

		public xZUuQiPcBix96pftmRmT CurrentRow
		{
			[CompilerGenerated]
			get
			{
				return YwLPcSLe2GN;
			}
			[CompilerGenerated]
			set
			{
				YwLPcSLe2GN = value;
			}
		}

		public List<Viewport> McdViewports
		{
			[CompilerGenerated]
			get
			{
				return K8CPcWUH14j;
			}
			[CompilerGenerated]
			set
			{
				K8CPcWUH14j = value;
			}
		}

		public List<Viewport> McnViewports
		{
			[CompilerGenerated]
			get
			{
				return JqmPc8r5Gai;
			}
			[CompilerGenerated]
			set
			{
				JqmPc8r5Gai = value;
			}
		}

		internal static bool lwGO5c0lrvsTSgAw4p7k()
		{
			return RX2W9K0l6w4AIRgIWb2u == null;
		}
	}

	public class S8tgWXPc5r3fOVgFsbSJ
	{
		[CompilerGenerated]
		private string HDJPcumnRph;

		[CompilerGenerated]
		private List<View> oYjPc1OPOxA = new List<View>();

		[CompilerGenerated]
		private List<View> bcNPc7Scx0p = new List<View>();

		internal static object s1lRZ30l0vr1YX5iKJ6d;

		public string CoreName
		{
			[CompilerGenerated]
			get
			{
				return HDJPcumnRph;
			}
			[CompilerGenerated]
			set
			{
				HDJPcumnRph = value;
			}
		}

		public List<View> McdViews
		{
			[CompilerGenerated]
			get
			{
				return oYjPc1OPOxA;
			}
			[CompilerGenerated]
			set
			{
				oYjPc1OPOxA = value;
			}
		}

		public List<View> McnViews
		{
			[CompilerGenerated]
			get
			{
				return bcNPc7Scx0p;
			}
			[CompilerGenerated]
			set
			{
				bcNPc7Scx0p = value;
			}
		}

		public bool HasMcn => McnViews.Count > 0;

		internal static bool IrhnO40l26o6i7WOtVWp()
		{
			return s1lRZ30l0vr1YX5iKJ6d == null;
		}
	}

	public class x4WmbRPcO9qh1B7hNYxj : IComparer<string>
	{
		internal static object tMQQ530lIPuWgUBysG0k;

		public int Compare(string x, string y)
		{
			if (x != null || y != null)
			{
				if (x != null)
				{
					if (y != null)
					{
						int num = 0;
						int num2 = 0;
						int num4;
						while (true)
						{
							if (num < x.Length && num2 < y.Length)
							{
								if (char.IsDigit(x[num]) && char.IsDigit(y[num2]))
								{
									string text = "";
									string text2 = "";
									while (num < x.Length && char.IsDigit(x[num]))
									{
										text += x[num++];
									}
									while (num2 < y.Length && char.IsDigit(y[num2]))
									{
										text2 += y[num2++];
									}
									if (long.TryParse(text, out var result) && long.TryParse(text2, out var result2))
									{
										int num3 = result.CompareTo(result2);
										if (num3 != 0)
										{
											return num3;
										}
									}
									else
									{
										num4 = string.Compare(text, text2, StringComparison.OrdinalIgnoreCase);
										if (num4 != 0)
										{
											break;
										}
									}
								}
								else
								{
									int num5 = string.Compare(x[num].ToString(), y[num2].ToString(), StringComparison.OrdinalIgnoreCase);
									if (num5 != 0)
									{
										return num5;
									}
									num++;
									num2++;
								}
								continue;
							}
							return x.Length.CompareTo(y.Length);
						}
						return num4;
					}
					return 1;
				}
				return -1;
			}
			return 0;
		}

		internal static bool sjT3RE0lyRdPMiCbWKjt()
		{
			return tMQQ530lIPuWgUBysG0k == null;
		}
	}

	private class mWe1SgPcq9LDpGTq5K4t
	{
		[CompilerGenerated]
		private View VhMPcgIYbqw;

		[CompilerGenerated]
		private HashSet<string> WPEPcaB3gt8 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		internal static object Hur5Rt0lWNOJCffUuqoT;

		public View View
		{
			[CompilerGenerated]
			get
			{
				return VhMPcgIYbqw;
			}
			[CompilerGenerated]
			set
			{
				VhMPcgIYbqw = value;
			}
		}

		public HashSet<string> ColumnMarks
		{
			[CompilerGenerated]
			get
			{
				return WPEPcaB3gt8;
			}
			[CompilerGenerated]
			set
			{
				WPEPcaB3gt8 = value;
			}
		}

		internal static bool X5Im3y0l8sNRAvdmmOLp()
		{
			return Hur5Rt0lWNOJCffUuqoT == null;
		}
	}

	private readonly Document FPIUpJUFOLV;

	private readonly HashSet<ElementId> YIrUpDDaOw5 = new HashSet<ElementId>();

	[CompilerGenerated]
	private readonly List<ViewSheet> IQUUpbXwqJV = new List<ViewSheet>();

	internal static object Y05hkZw6dbXHyX79ioAn;

	public List<ViewSheet> LastArrangedSheets
	{
		[CompilerGenerated]
		get
		{
			return IQUUpbXwqJV;
		}
	}

	public ColumnViewArrangerService(Document document_1)
	{
		FPIUpJUFOLV = document_1;
	}

	public void ao8UpnCyACT(ArrangeColumnViewsViewModel arrangeColumnViewsViewModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		LastArrangedSheets.Clear();
		List<ColumnViewItem> list = arrangeColumnViewsViewModel_0.T3MUzn3KC3K().ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = Math.Abs(xyz_0.Y - xyz_1.Y);
		double num2 = Math.Abs(xyz_0.X - xyz_1.X);
		try
		{
			string contents = $"\n=== [DEBUG ARRANGE COL] Khoi chay ArrangeViews ===\n  Pick1: {xyz_0}, Pick2: {xyz_1}\n  maxWidth (sheet mm): {num2 * 304.8}\n  maxHeight (sheet mm): {num * 304.8}\n=============================================\n";
			File.AppendAllText("c:\\Temp\\HtRebarLog.txt", contents);
		}
		catch
		{
		}
		if (!(num > 0.1) || !(num2 > 0.1))
		{
			throw new Exception("Vùng bố trí quá nhỏ. Vui lòng chọn lại.");
		}
		XYZ xYZ = new XYZ(Math.Min(xyz_0.X, xyz_1.X), Math.Max(xyz_0.Y, xyz_1.Y), 0.0);
		List<ColumnSheetItem> list2 = arrangeColumnViewsViewModel_0.w4YUzseXgUy().ToList();
		if (list2.Count == 0 && arrangeColumnViewsViewModel_0.SelectedTitleBlock == null)
		{
			return;
		}
		FamilySymbol familySymbol = null;
		familySymbol = ((!string.IsNullOrEmpty(arrangeColumnViewsViewModel_0.SelectedBreakLine?.Name)) ? arrangeColumnViewsViewModel_0.SelectedBreakLine : new FilteredElementCollector(FPIUpJUFOLV).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol s) => s.FamilyName.IndexOf("Break", StringComparison.OrdinalIgnoreCase) >= 0));
		int num3 = 0;
		ViewSheet viewSheet = null;
		if (list2.Count <= 0)
		{
			if (arrangeColumnViewsViewModel_0.SelectedTitleBlock != null)
			{
				using Transaction transaction = new Transaction(FPIUpJUFOLV, "Create Initial Column Sheet From TitleBlock");
				transaction.Start();
				viewSheet = ViewSheet.Create(FPIUpJUFOLV, arrangeColumnViewsViewModel_0.SelectedTitleBlock.Id);
				viewSheet.Name = "CHI TIET COT";
				transaction.Commit();
			}
		}
		else
		{
			viewSheet = FPIUpJUFOLV.GetElement(list2[num3].Id) as ViewSheet;
		}
		num3++;
		if (viewSheet == null)
		{
			return;
		}
		string sheetNumber = viewSheet.SheetNumber;
		string name = viewSheet.Name;
		ColumnViewArrangerTitleBlockOption selectedTitleBlock = arrangeColumnViewsViewModel_0.SelectedTitleBlock;
		object obj2;
		if (selectedTitleBlock == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedTitleBlock.Id;
			if (obj2 != null)
			{
				goto IL_01b2;
			}
		}
		obj2 = AGMUpPGTei6(viewSheet);
		goto IL_01b2;
		IL_01b2:
		ElementId elementId = (ElementId)obj2;
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			elementId = AGMUpPGTei6(viewSheet);
		}
		List<DmtYjoPcQKohRqDBaCTP> list3 = new List<DmtYjoPcQKohRqDBaCTP>();
		DmtYjoPcQKohRqDBaCTP dmtYjoPcQKohRqDBaCTP = new DmtYjoPcQKohRqDBaCTP
		{
			Sheet = viewSheet,
			CurrentX = xYZ.X,
			CurrentY = xYZ.Y,
			MaxRowHeight = 0.0,
			BaseNumber = sheetNumber,
			BaseName = name,
			SheetSuffix = 1
		};
		dmtYjoPcQKohRqDBaCTP.CurrentRow = new xZUuQiPcBix96pftmRmT
		{
			TopY = xYZ.Y
		};
		dmtYjoPcQKohRqDBaCTP.Rows.Add(dmtYjoPcQKohRqDBaCTP.CurrentRow);
		list3.Add(dmtYjoPcQKohRqDBaCTP);
		List<S8tgWXPc5r3fOVgFsbSJ> list4 = new List<S8tgWXPc5r3fOVgFsbSJ>();
		YIrUpDDaOw5.Clear();
		foreach (ColumnViewGroupData item2 in arrangeColumnViewsViewModel_0.j88UzigZOhK())
		{
			S8tgWXPc5r3fOVgFsbSJ s8tgWXPc5r3fOVgFsbSJ = new S8tgWXPc5r3fOVgFsbSJ
			{
				CoreName = item2.CoreName
			};
			foreach (ElementId mcdViewId in item2.McdViewIds)
			{
				if (FPIUpJUFOLV.GetElement(mcdViewId) is View item)
				{
					s8tgWXPc5r3fOVgFsbSJ.McdViews.Add(item);
				}
			}
			foreach (ElementId mcnViewId in item2.McnViewIds)
			{
				if (FPIUpJUFOLV.GetElement(mcnViewId) is View view)
				{
					s8tgWXPc5r3fOVgFsbSJ.McnViews.Add(view);
					YIrUpDDaOw5.Add(view.Id);
				}
			}
			if (s8tgWXPc5r3fOVgFsbSJ.McdViews.Count > 0)
			{
				list4.Add(s8tgWXPc5r3fOVgFsbSJ);
			}
		}
		int count = list4.Count;
		int num4 = 0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		double num5 = arrangeColumnViewsViewModel_0.McdVerticalSpacing / 304.8;
		double num6 = arrangeColumnViewsViewModel_0.McdHorizontalSpacing / 304.8;
		double num7 = arrangeColumnViewsViewModel_0.McnHorizontalSpacing / 304.8;
		double num8 = arrangeColumnViewsViewModel_0.McnToMcdHorizontalSpacing / 304.8;
		double num9 = arrangeColumnViewsViewModel_0.McnToMcdVerticalSpacing / 304.8;
		foreach (S8tgWXPc5r3fOVgFsbSJ item3 in list4)
		{
			num4++;
			arrangeColumnViewsViewModel_0.PickStatus = $"Đang xử lý cột: {item3.CoreName} ({num4}/{count})...";
			Dispatcher.CurrentDispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
			{
			}));
			List<ElementId> list5 = new List<ElementId>();
			List<double> list6 = new List<double>();
			List<double> list7 = new List<double>();
			foreach (View mcdView in item3.McdViews)
			{
				double num10 = FNuUpTFbAsa(mcdView);
				if (!arrangeColumnViewsViewModel_0.AutoSplitExceedingViews || !(num10 > num))
				{
					list5.Add(mcdView.Id);
					continue;
				}
				double double_ = (num * 304.8 - 40.0) * (double)mcdView.Scale;
				List<ElementId> list8 = new BeamViewSplitter(FPIUpJUFOLV).rE1LUd0SZ64(string_1: arrangeColumnViewsViewModel_0.NamingFormat.Replace("{Mark}", item3.CoreName), view_0: mcdView, double_0: double_, double_1: arrangeColumnViewsViewModel_0.SplitOffset, double_2: arrangeColumnViewsViewModel_0.BreakLineExtension, familySymbol_0: familySymbol, bool_0: true);
				if (list8.Count <= 0)
				{
					list5.Add(mcdView.Id);
					continue;
				}
				using (Transaction transaction2 = new Transaction(FPIUpJUFOLV, "Remove Original Column Viewport"))
				{
					transaction2.Start();
					IwOUpZJkVJd(FPIUpJUFOLV, mcdView.Id);
					transaction2.Commit();
				}
				foreach (ElementId item4 in list8)
				{
					list5.Add(item4);
				}
			}
			double num11 = 0.0;
			double num12 = 0.0;
			for (int num13 = 0; num13 < list5.Count; num13++)
			{
				View view2 = FPIUpJUFOLV.GetElement(list5[num13]) as View;
				double num14 = ((view2 != null) ? gLfUpcjZZmG(view2) : 0.0);
				double num15 = ((view2 != null) ? FNuUpTFbAsa(view2) : 0.0);
				list7.Add(num14);
				list6.Add(num15);
				if (!(num14 <= num11))
				{
					num11 = num14;
				}
				if (!(num15 <= num12))
				{
					num12 = num15;
				}
			}
			List<List<View>> list9 = new List<List<View>>();
			List<double> list10 = new List<double>();
			List<double> list11 = new List<double>();
			double num16 = 0.0;
			double num17 = 0.0;
			for (int num18 = 0; num18 < item3.McnViews.Count; num18++)
			{
				double num19 = gLfUpcjZZmG(item3.McnViews[num18]);
				double num20 = FNuUpTFbAsa(item3.McnViews[num18]);
				if (!(num19 <= num16))
				{
					num16 = num19;
				}
				if (num18 > 0)
				{
					num17 += num9;
				}
				num17 += num20;
			}
			if (item3.McnViews.Count > 0)
			{
				List<View> list12 = new List<View>();
				double num21 = 0.0;
				double num22 = 0.0;
				foreach (View mcnView in item3.McnViews)
				{
					double val = gLfUpcjZZmG(mcnView);
					double num23 = FNuUpTFbAsa(mcnView);
					if (list12.Count > 0 && num21 + num9 + num23 > num)
					{
						list9.Add(list12);
						list10.Add(num22);
						list11.Add(num21);
						list12 = new List<View>();
						num21 = 0.0;
						num22 = 0.0;
					}
					if (list12.Count > 0)
					{
						num21 += num9;
					}
					num21 += num23;
					num22 = Math.Max(num22, val);
					list12.Add(mcnView);
				}
				if (list12.Count > 0)
				{
					list9.Add(list12);
					list10.Add(num22);
					list11.Add(num21);
				}
			}
			double num24 = 0.0;
			double val2 = 0.0;
			if (list9.Count > 0)
			{
				num24 = list10.Sum() + (double)(list9.Count - 1) * num7;
				val2 = list11.Max();
			}
			bool flag = false;
			double num25 = 0.0;
			double num26 = 0.0;
			if (list5.Count != 1 || list9.Count > 1 || !(num12 + num17 + num9 <= num))
			{
				flag = false;
				num25 = list7.Sum() + (double)(list5.Count - 1) * num6;
				if (list9.Count > 0)
				{
					num25 += num8 + num24;
				}
				num26 = Math.Max(num12, val2);
			}
			else
			{
				flag = true;
				num25 = Math.Max(num11, num16);
				num26 = num12 + num17 + num9;
			}
			DmtYjoPcQKohRqDBaCTP dmtYjoPcQKohRqDBaCTP2 = null;
			foreach (DmtYjoPcQKohRqDBaCTP item5 in list3)
			{
				double currentX = item5.CurrentX;
				double num27 = item5.CurrentY;
				if (!(currentX <= xYZ.X) && currentX + num25 > xYZ.X + num2)
				{
					currentX = xYZ.X;
					num27 = num27 - item5.MaxRowHeight - num5;
				}
				bool flag2 = item5.CurrentX == xYZ.X && item5.CurrentY == xYZ.Y;
				if ((num27 - num26 >= xYZ.Y - num) | flag2)
				{
					dmtYjoPcQKohRqDBaCTP2 = item5;
					break;
				}
			}
			if (dmtYjoPcQKohRqDBaCTP2 == null)
			{
				DmtYjoPcQKohRqDBaCTP dmtYjoPcQKohRqDBaCTP3 = list3.Last();
				ViewSheet viewSheet2 = null;
				bool flag3 = false;
				if (arrangeColumnViewsViewModel_0.IsOptionA)
				{
					flag3 = true;
					using Transaction transaction3 = new Transaction(FPIUpJUFOLV, "Create Sheet");
					transaction3.Start();
					viewSheet2 = ViewSheet.Create(FPIUpJUFOLV, elementId);
					viewSheet2.Name = dmtYjoPcQKohRqDBaCTP3.BaseName;
					dmtYjoPcQKohRqDBaCTP3.SheetSuffix = zhoUpsTia3p(FPIUpJUFOLV, viewSheet2, dmtYjoPcQKohRqDBaCTP3.BaseNumber, dmtYjoPcQKohRqDBaCTP3.SheetSuffix);
					vpgUpRN6EMq(dmtYjoPcQKohRqDBaCTP3.Sheet, viewSheet2);
					transaction3.Commit();
				}
				else if (arrangeColumnViewsViewModel_0.IsOptionB)
				{
					if (num3 >= list2.Count)
					{
						flag3 = true;
						num3++;
						using Transaction transaction4 = new Transaction(FPIUpJUFOLV, "Create Sheet (Fallback)");
						transaction4.Start();
						ElementId elementId2 = AGMUpPGTei6(dmtYjoPcQKohRqDBaCTP3.Sheet);
						if (elementId2 == null || elementId2 == ElementId.InvalidElementId)
						{
							elementId2 = elementId;
						}
						viewSheet2 = ViewSheet.Create(FPIUpJUFOLV, elementId2);
						viewSheet2.Name = dmtYjoPcQKohRqDBaCTP3.BaseName;
						dmtYjoPcQKohRqDBaCTP3.SheetSuffix = zhoUpsTia3p(FPIUpJUFOLV, viewSheet2, dmtYjoPcQKohRqDBaCTP3.BaseNumber, dmtYjoPcQKohRqDBaCTP3.SheetSuffix);
						vpgUpRN6EMq(dmtYjoPcQKohRqDBaCTP3.Sheet, viewSheet2);
						transaction4.Commit();
					}
					else
					{
						viewSheet2 = FPIUpJUFOLV.GetElement(list2[num3].Id) as ViewSheet;
						num3++;
					}
				}
				string baseNumber = (flag3 ? dmtYjoPcQKohRqDBaCTP3.BaseNumber : viewSheet2.SheetNumber);
				string baseName = (flag3 ? dmtYjoPcQKohRqDBaCTP3.BaseName : viewSheet2.Name);
				int sheetSuffix = ((!flag3) ? 1 : dmtYjoPcQKohRqDBaCTP3.SheetSuffix);
				dmtYjoPcQKohRqDBaCTP2 = new DmtYjoPcQKohRqDBaCTP
				{
					Sheet = viewSheet2,
					CurrentX = xYZ.X,
					CurrentY = xYZ.Y,
					MaxRowHeight = 0.0,
					BaseNumber = baseNumber,
					BaseName = baseName,
					SheetSuffix = sheetSuffix
				};
				dmtYjoPcQKohRqDBaCTP2.CurrentRow = new xZUuQiPcBix96pftmRmT
				{
					TopY = xYZ.Y
				};
				dmtYjoPcQKohRqDBaCTP2.Rows.Add(dmtYjoPcQKohRqDBaCTP2.CurrentRow);
				list3.Add(dmtYjoPcQKohRqDBaCTP2);
			}
			if (!(dmtYjoPcQKohRqDBaCTP2.CurrentX <= xYZ.X) && dmtYjoPcQKohRqDBaCTP2.CurrentX + num25 > xYZ.X + num2)
			{
				dmtYjoPcQKohRqDBaCTP2.CurrentRow.MaxHeight = dmtYjoPcQKohRqDBaCTP2.MaxRowHeight;
				dmtYjoPcQKohRqDBaCTP2.CurrentY = dmtYjoPcQKohRqDBaCTP2.CurrentY - dmtYjoPcQKohRqDBaCTP2.MaxRowHeight - num5;
				dmtYjoPcQKohRqDBaCTP2.CurrentX = xYZ.X;
				dmtYjoPcQKohRqDBaCTP2.MaxRowHeight = 0.0;
				dmtYjoPcQKohRqDBaCTP2.CurrentRow = new xZUuQiPcBix96pftmRmT
				{
					TopY = dmtYjoPcQKohRqDBaCTP2.CurrentY
				};
				dmtYjoPcQKohRqDBaCTP2.Rows.Add(dmtYjoPcQKohRqDBaCTP2.CurrentRow);
			}
			ViewSheet sheet = dmtYjoPcQKohRqDBaCTP2.Sheet;
			double currentX2 = dmtYjoPcQKohRqDBaCTP2.CurrentX;
			double currentY = dmtYjoPcQKohRqDBaCTP2.CurrentY;
			using (Transaction transaction5 = new Transaction(FPIUpJUFOLV, "Place Column Viewports"))
			{
				transaction5.Start();
				double num28 = arrangeColumnViewsViewModel_0.LabelOffsetX / 304.8;
				double y = (0.0 - arrangeColumnViewsViewModel_0.LabelOffsetY) / 304.8;
				double x = 0.0;
				if (arrangeColumnViewsViewModel_0.LabelAlign != 0)
				{
					if (arrangeColumnViewsViewModel_0.LabelAlign == 2)
					{
						x = num28;
					}
				}
				else
				{
					x = 0.0 - num28;
				}
				XYZ labelOffset = new XYZ(x, y, 0.0);
				if (flag)
				{
					List<Viewport> list13 = new List<Viewport>();
					List<View> list14 = ((list9.Count <= 0) ? new List<View>() : list9[0]);
					double num29 = ((list11.Count <= 0) ? 0.0 : list11[0]);
					double num30 = currentY - num29;
					foreach (View item6 in list14)
					{
						eP9UpxsCtS2(item6);
						double num31 = gLfUpcjZZmG(item6);
						double num32 = FNuUpTFbAsa(item6);
						double x2 = currentX2 + (num25 - num31) / 2.0;
						double y2 = num30 + num32;
						Viewport viewport = r0xUp39WwkR(FPIUpJUFOLV, sheet, item6.Id, new XYZ(x2, y2, 0.0));
						if (viewport != null)
						{
							hashSet.Add(item6.Id);
							dmtYjoPcQKohRqDBaCTP2.CurrentRow.Viewports.Add(viewport);
							dmtYjoPcQKohRqDBaCTP2.McnViewports.Add(viewport);
							try
							{
								item6.CropBoxVisible = false;
							}
							catch
							{
							}
							if (arrangeColumnViewsViewModel_0.SelectedMcnViewportType != null && arrangeColumnViewsViewModel_0.SelectedMcnViewportType.ElementType != null)
							{
								try
								{
									viewport.ChangeTypeId(arrangeColumnViewsViewModel_0.SelectedMcnViewportType.ElementType.Id);
								}
								catch
								{
								}
							}
							list13.Add(viewport);
							Outline boxOutline = viewport.GetBoxOutline();
							num32 = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
						}
						num30 += num32 + num9;
					}
					ElementId elementId3 = list5[0];
					View view3 = FPIUpJUFOLV.GetElement(elementId3) as View;
					eP9UpxsCtS2(view3);
					double num33 = num11;
					double x3 = currentX2 + (num25 - num33) / 2.0;
					double y3 = currentY - num29 - num9;
					Viewport viewport2 = r0xUp39WwkR(FPIUpJUFOLV, sheet, elementId3, new XYZ(x3, y3, 0.0));
					if (viewport2 != null)
					{
						hashSet.Add(elementId3);
						dmtYjoPcQKohRqDBaCTP2.CurrentRow.Viewports.Add(viewport2);
						dmtYjoPcQKohRqDBaCTP2.McdViewports.Add(viewport2);
						try
						{
							view3.CropBoxVisible = false;
						}
						catch
						{
						}
						try
						{
							viewport2.LabelOffset = labelOffset;
						}
						catch
						{
						}
						if (arrangeColumnViewsViewModel_0.SelectedMcdViewportType != null && arrangeColumnViewsViewModel_0.SelectedMcdViewportType.ElementType != null)
						{
							try
							{
								viewport2.ChangeTypeId(arrangeColumnViewsViewModel_0.SelectedMcdViewportType.ElementType.Id);
							}
							catch
							{
							}
						}
					}
					foreach (Viewport item7 in list13)
					{
						try
						{
							item7.LabelOffset = labelOffset;
						}
						catch
						{
						}
					}
				}
				else
				{
					double num34 = currentX2;
					for (int num35 = 0; num35 < list5.Count; num35++)
					{
						ElementId elementId4 = list5[num35];
						View view4 = FPIUpJUFOLV.GetElement(elementId4) as View;
						eP9UpxsCtS2(view4);
						Viewport viewport3 = r0xUp39WwkR(FPIUpJUFOLV, sheet, elementId4, new XYZ(num34, currentY, 0.0));
						if (viewport3 != null)
						{
							hashSet.Add(elementId4);
							dmtYjoPcQKohRqDBaCTP2.CurrentRow.Viewports.Add(viewport3);
							dmtYjoPcQKohRqDBaCTP2.McdViewports.Add(viewport3);
							try
							{
								view4.CropBoxVisible = false;
							}
							catch
							{
							}
							try
							{
								viewport3.LabelOffset = labelOffset;
							}
							catch
							{
							}
							if (arrangeColumnViewsViewModel_0.SelectedMcdViewportType != null && arrangeColumnViewsViewModel_0.SelectedMcdViewportType.ElementType != null)
							{
								try
								{
									viewport3.ChangeTypeId(arrangeColumnViewsViewModel_0.SelectedMcdViewportType.ElementType.Id);
								}
								catch
								{
								}
							}
						}
						if (viewport3 != null)
						{
							try
							{
								Outline boxOutline2 = viewport3.GetBoxOutline();
								list7[num35] = Math.Max(list7[num35], boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X);
							}
							catch
							{
							}
						}
						num34 += list7[num35] + num6;
					}
					if (list9.Count > 0)
					{
						double x4 = currentX2 + (list7.Sum() + (double)(list5.Count - 1) * num6) + num8;
						for (int num36 = 0; num36 < list9.Count; num36++)
						{
							List<View> list15 = list9[num36];
							double num37 = list11[num36];
							double num38 = currentY - num37;
							foreach (View item8 in list15)
							{
								eP9UpxsCtS2(item8);
								double num39 = FNuUpTFbAsa(item8);
								double y4 = num38 + num39;
								Viewport viewport4 = r0xUp39WwkR(FPIUpJUFOLV, sheet, item8.Id, new XYZ(x4, y4, 0.0));
								if (viewport4 != null)
								{
									hashSet.Add(item8.Id);
									dmtYjoPcQKohRqDBaCTP2.CurrentRow.Viewports.Add(viewport4);
									dmtYjoPcQKohRqDBaCTP2.McnViewports.Add(viewport4);
									try
									{
										item8.CropBoxVisible = false;
									}
									catch
									{
									}
									try
									{
										viewport4.LabelOffset = labelOffset;
									}
									catch
									{
									}
									if (arrangeColumnViewsViewModel_0.SelectedMcnViewportType != null && arrangeColumnViewsViewModel_0.SelectedMcnViewportType.ElementType != null)
									{
										try
										{
											viewport4.ChangeTypeId(arrangeColumnViewsViewModel_0.SelectedMcnViewportType.ElementType.Id);
										}
										catch
										{
										}
									}
									Outline boxOutline3 = viewport4.GetBoxOutline();
									num39 = boxOutline3.MaximumPoint.Y - boxOutline3.MinimumPoint.Y;
								}
								num38 += num39 + num9;
							}
						}
					}
				}
				transaction5.Commit();
			}
			dmtYjoPcQKohRqDBaCTP2.MaxRowHeight = Math.Max(dmtYjoPcQKohRqDBaCTP2.MaxRowHeight, num26);
			dmtYjoPcQKohRqDBaCTP2.CurrentX = currentX2 + num25 + num6;
		}
		if (hashSet.Count > 0)
		{
			using Transaction transaction6 = new Transaction(FPIUpJUFOLV, "Align Column Viewports to Bottom and Row Align");
			transaction6.Start();
			double num40 = 0.049212598425196846;
			foreach (DmtYjoPcQKohRqDBaCTP item9 in list3)
			{
				if (item9.Rows.Count == 0)
				{
					continue;
				}
				if (item9.CurrentRow != null)
				{
					item9.CurrentRow.MaxHeight = item9.MaxRowHeight;
				}
				double[] array = new double[item9.Rows.Count];
				int num41 = item9.Rows.Count - 1;
				array[num41] = xYZ.Y - num + num40;
				for (int num42 = num41 - 1; num42 >= 0; num42--)
				{
					double num43 = array[num42 + 1];
					double maxHeight = item9.Rows[num42 + 1].MaxHeight;
					array[num42] = num43 + maxHeight + num5;
				}
				for (int num44 = 0; num44 < item9.Rows.Count; num44++)
				{
					xZUuQiPcBix96pftmRmT xZUuQiPcBix96pftmRmT2 = item9.Rows[num44];
					double num45 = array[num44];
					List<Viewport> list16 = xZUuQiPcBix96pftmRmT2.Viewports.Where((Viewport vp) => vp?.IsValidObject ?? false).ToList();
					if (list16.Count == 0)
					{
						continue;
					}
					List<List<Viewport>> list17 = new List<List<Viewport>>();
					foreach (Viewport item10 in list16)
					{
						XYZ boxCenter = item10.GetBoxCenter();
						bool flag4 = false;
						foreach (List<Viewport> item11 in list17)
						{
							if (!(Math.Abs(item11[0].GetBoxCenter().X - boxCenter.X) >= 0.2))
							{
								item11.Add(item10);
								flag4 = true;
								break;
							}
						}
						if (!flag4)
						{
							list17.Add(new List<Viewport> { item10 });
						}
					}
					list17 = list17.OrderBy((List<Viewport> col) => col[0].GetBoxCenter().X).ToList();
					double[] array2 = new double[list17.Count];
					for (int num46 = 0; num46 < list17.Count; num46++)
					{
						List<Viewport> list18 = list17[num46];
						double num47 = double.MaxValue;
						foreach (Viewport item12 in list18)
						{
							Outline boxOutline4 = item12.GetBoxOutline();
							if (boxOutline4.MinimumPoint.Y < num47)
							{
								num47 = boxOutline4.MinimumPoint.Y;
							}
						}
						double num48 = num45 - num47;
						array2[num46] = num48;
					}
					for (int num49 = 0; num49 < list17.Count; num49++)
					{
						double num50 = array2[num49];
						if (Math.Abs(num50) <= 0.001)
						{
							continue;
						}
						foreach (Viewport item13 in list17[num49])
						{
							XYZ boxCenter2 = item13.GetBoxCenter();
							item13.SetBoxCenter(new XYZ(boxCenter2.X, boxCenter2.Y + num50, 0.0));
						}
					}
				}
				foreach (DmtYjoPcQKohRqDBaCTP item14 in list3)
				{
					iswUpHGnfEL(FPIUpJUFOLV, item14.Sheet, item14.McdViewports, item14.McnViewports);
				}
			}
			transaction6.Commit();
		}
		foreach (DmtYjoPcQKohRqDBaCTP KfSPcERrmnu in list3)
		{
			if (KfSPcERrmnu.Sheet != null && KfSPcERrmnu.Sheet.IsValidObject && (KfSPcERrmnu.McdViewports.Count > 0 || KfSPcERrmnu.McnViewports.Count > 0) && !LastArrangedSheets.Any((ViewSheet viewSheet3) => viewSheet3.Id == KfSPcERrmnu.Sheet.Id))
			{
				LastArrangedSheets.Add(KfSPcERrmnu.Sheet);
			}
		}
		if (LastArrangedSheets.Count == 0 && viewSheet != null && viewSheet.IsValidObject)
		{
			LastArrangedSheets.Add(viewSheet);
		}
		arrangeColumnViewsViewModel_0.PickStatus = $"Hoàn tất bố trí {list.Count} view cho {list4.Count} cột!";
		Dispatcher.CurrentDispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
		{
		}));
	}

	private static int zhoUpsTia3p(Document document_1, ViewSheet viewSheet_0, string string_0, int int_0)
	{
		if (document_1 != null && viewSheet_0 != null)
		{
			HashSet<string> hashSet = new HashSet<string>(from ViewSheet s in new FilteredElementCollector(document_1).OfClass(typeof(ViewSheet))
				where s != null && s.Id != viewSheet_0.Id && !string.IsNullOrEmpty(s.SheetNumber)
				select s.SheetNumber, StringComparer.OrdinalIgnoreCase);
			string value = (string.IsNullOrWhiteSpace(string_0) ? "KC-COT-01" : string_0.Trim());
			int num = Math.Max(1, int_0);
			string text = $"{value}.{num}";
			while (hashSet.Contains(text))
			{
				num++;
				text = $"{value}.{num}";
			}
			try
			{
				viewSheet_0.SheetNumber = text;
			}
			catch
			{
			}
			return num + 1;
		}
		return int_0;
	}

	private static void iswUpHGnfEL(object object_1, Element element_0, List<Viewport> list_1, List<Viewport> list_2)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return;
		}
		List<Viewport> list = list_1.Where((Viewport v) => v?.IsValidObject ?? false).ToList();
		List<Viewport> list2 = list_2.Where((Viewport v) => v?.IsValidObject ?? false).ToList();
		if (list.Count == 0 && list2.Count == 0)
		{
			return;
		}
		int num = 90000;
		foreach (Viewport item in list.Concat(list2))
		{
			try
			{
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set($"TMP_{num++}");
				}
			}
			catch
			{
			}
		}
		char c = 'A';
		int num2 = 1;
		foreach (Viewport item2 in list)
		{
			try
			{
				Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					string value = ((c > 'Z') ? $"A{num2++}" : c.ToString());
					parameter2.Set(value);
					c = (char)(c + 1);
				}
			}
			catch
			{
			}
		}
		int num3 = 1;
		foreach (Viewport item3 in list2)
		{
			try
			{
				Parameter parameter3 = ((Element)item3).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(num3.ToString());
					num3++;
				}
			}
			catch
			{
			}
		}
	}

	private HashSet<string> EoWUpU2IB47(Document document_1, ElementId elementId_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (document_1 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return hashSet;
		}
		if (!(document_1.GetElement(elementId_0) is View { IsTemplate: false, ViewType: not ViewType.DraftingView } view))
		{
			return hashSet;
		}
		try
		{
			foreach (Element item in new FilteredElementCollector(document_1, view.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements())
			{
				string text = item.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private string LrgUpLohfER(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string input = string_0;
			string[] array = new string[6] { "CHI TIẾT CỘT", "CHI TIET COT", "CHI TIẾT", "CHI TIET", "MCC", "MCD" };
			foreach (string pattern in array)
			{
				input = Regex.Replace(input, pattern, "", RegexOptions.IgnoreCase);
			}
			input = Regex.Replace(input, "\\s*\\(\\s*(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*\\)", "", RegexOptions.IgnoreCase);
			input = Regex.Replace(input, "\\b(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?", "", RegexOptions.IgnoreCase);
			return input.Trim('_', ' ', '-');
		}
		return "";
	}

	private string PUEUpCZPasd(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "";
		}
		return Regex.Replace(Regex.Replace(string_0, "[\\s_.-]+\\d+$", "", RegexOptions.IgnoreCase), "\\s*\\(\\s*\\d+\\s*\\)$", "", RegexOptions.IgnoreCase).Trim('_', ' ', '-');
	}

	private static bool dBgUpi8j8vM(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim();
			string[] array = new string[28]
			{
				"MÓNG", "MONG", "FOOTING", "FOUNDATION", "ĐÀI", "DAI", "ĐM", "DM", "DẦM MÓNG", "DAM MONG",
				"GIẰNG MÓNG", "GIANG MONG", "CỌC", "COC", "PILE", "DẦM", "DAM", "BEAM", "GIRDER", "VÁCH",
				"VACH", "WALL", "SHEARWALL", "SÀN", "SAN", "SLAB", "THANG", "STAIR"
			};
			foreach (string value in array)
			{
				if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			if (!Regex.IsMatch(text, "^\\s*(F|M|MB|MD|MCoc)[-_\\s]?\\d+", RegexOptions.IgnoreCase))
			{
				if (Regex.IsMatch(text, "^\\s*(B|D|DB|DC|DS)[-_\\s]?\\d+", RegexOptions.IgnoreCase))
				{
					return true;
				}
				if (!Regex.IsMatch(text, "^\\s*(W|SW)[-_\\s]?\\d+", RegexOptions.IgnoreCase))
				{
					return false;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	private static bool WaIUpeQTpwm(Document document_1, ElementId elementId_0)
	{
		if (document_1 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return false;
		}
		try
		{
			if (!(document_1.GetElement(elementId_0) is View { IsTemplate: false, ViewType: not ViewType.DraftingView } view))
			{
				return false;
			}
			return new FilteredElementCollector(document_1, view.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElementIds()
				.Count > 0;
		}
		catch
		{
		}
		return false;
	}

	private List<View> oIXUplLijNN(string string_0, HashSet<string> hashSet_1, List<mWe1SgPcq9LDpGTq5K4t> list_1, HashSet<string> hashSet_2)
	{
		List<View> list = new List<View>();
		string text = PUEUpCZPasd(string_0);
		foreach (mWe1SgPcq9LDpGTq5K4t item in list_1)
		{
			if (dBgUpi8j8vM(item.View.Name))
			{
				continue;
			}
			string text2 = qarUp9UpQ6Q(item.View.Name, 0);
			if (!string.IsNullOrEmpty(text2) && hashSet_2 != null && hashSet_2.Contains(text2) && !text2.Equals(string_0, StringComparison.OrdinalIgnoreCase) && !text2.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (!MDxUpMDL3sp(item.View.Name, string_0, hashSet_2))
			{
				if (string.IsNullOrEmpty(text) || text.Equals(string_0, StringComparison.OrdinalIgnoreCase) || !MDxUpMDL3sp(item.View.Name, text, hashSet_2))
				{
					if (hashSet_1 != null && hashSet_1.Count > 0 && item.ColumnMarks != null && item.ColumnMarks.Count > 0 && hashSet_1.Overlaps(item.ColumnMarks) && (string.IsNullOrEmpty(text2) || text2.Equals(string_0, StringComparison.OrdinalIgnoreCase) || text2.Equals(text, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(item.View);
					}
				}
				else
				{
					list.Add(item.View);
				}
			}
			else
			{
				list.Add(item.View);
			}
		}
		return list.Distinct().ToList();
	}

	private bool MDxUpMDL3sp(string string_0, string string_1, HashSet<string> hashSet_1)
	{
		if (string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			return false;
		}
		int num = string_0.IndexOf(string_1, StringComparison.OrdinalIgnoreCase);
		while (num >= 0)
		{
			if (num <= 0 || !char.IsLetterOrDigit(string_0[num - 1]))
			{
				int num2 = num + string_1.Length;
				if (num2 == string_0.Length)
				{
					return true;
				}
				char c = string_0[num2];
				switch (c)
				{
				case ' ':
				case ')':
				case ',':
				case '/':
				case ':':
				case ';':
				case '\\':
					return true;
				case '-':
				case '.':
				case '_':
					if (num2 + 1 < string_0.Length && char.IsLetterOrDigit(string_0[num2 + 1]))
					{
						string text = qarUp9UpQ6Q(string_0, num);
						if (!string.IsNullOrEmpty(text) && hashSet_1 != null && hashSet_1.Contains(text) && !text.Equals(string_1, StringComparison.OrdinalIgnoreCase))
						{
							num = string_0.IndexOf(string_1, num + 1, StringComparison.OrdinalIgnoreCase);
							break;
						}
					}
					return true;
				default:
					if (char.IsLetterOrDigit(c))
					{
						num = string_0.IndexOf(string_1, num + 1, StringComparison.OrdinalIgnoreCase);
						break;
					}
					return true;
				}
			}
			else
			{
				num = string_0.IndexOf(string_1, num + 1, StringComparison.OrdinalIgnoreCase);
			}
		}
		return false;
	}

	private string qarUp9UpQ6Q(string string_0, int int_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0) && int_0 >= 0 && int_0 < string_0.Length)
		{
			string text = string_0;
			if (int_0 == 0)
			{
				string[] array = new string[8] { "CHI TIẾT CỘT", "CHI TIET COT", "CHI TIẾT", "CHI TIET", "MCC", "MCD", "DETAIL VIEW:", "SECTION:" };
				foreach (string str in array)
				{
					text = Regex.Replace(text, "^\\s*" + Regex.Escape(str) + "\\s*", "", RegexOptions.IgnoreCase);
				}
			}
			int j;
			for (j = 0; j < text.Length && text[j] != ' ' && text[j] != '\t'; j++)
			{
			}
			string text2 = text.Substring(0, j).Trim();
			int num = text2.IndexOf("MCN", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				text2 = text2.Substring(0, num);
			}
			else
			{
				int num2 = text2.IndexOf("_MC", StringComparison.OrdinalIgnoreCase);
				if (num2 > 0)
				{
					text2 = text2.Substring(0, num2);
				}
			}
			return text2.Trim('_', '-', '.', ' ', '(');
		}
		return "";
	}

	private void eP9UpxsCtS2(View view_0)
	{
		if (view_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && !parameter.IsReadOnly && parameter.AsInteger() == 0)
			{
				parameter.Set(1);
			}
			ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
			if (cropRegionShapeManager != null)
			{
				cropRegionShapeManager.LeftAnnotationCropOffset = 0.39370078740157477;
				cropRegionShapeManager.RightAnnotationCropOffset = 0.39370078740157477;
				cropRegionShapeManager.TopAnnotationCropOffset = 0.0;
				cropRegionShapeManager.BottomAnnotationCropOffset = 0.0;
			}
		}
		catch
		{
		}
	}

	private double N10UpmVJw7l(View view_0)
	{
		if (view_0 == null)
		{
			return 0.0;
		}
		try
		{
			if (view_0.GenLevel != null)
			{
				return view_0.GenLevel.Elevation;
			}
			Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.PLAN_VIEW_LEVEL);
			if (parameter != null && parameter.HasValue)
			{
				ElementId elementId = parameter.AsElementId();
				if (elementId != ElementId.InvalidElementId && view_0.Document.GetElement(elementId) is Level { Elevation: var elevation })
				{
					return elevation;
				}
			}
			if (view_0.Origin != null)
			{
				return view_0.Origin.Z;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private static bool f3kUpj74olr(View view_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		if (view_0 == null)
		{
			return false;
		}
		if (!view_0.CropBoxActive)
		{
			return false;
		}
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

	private bool u0xUpN73orQ(View view_0, string string_0 = "MCN")
	{
		if (view_0 != null)
		{
			if (YIrUpDDaOw5.Contains(view_0.Id))
			{
				return true;
			}
			string name = view_0.Name;
			if ((!string.IsNullOrWhiteSpace(string_0) && name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0) || name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("MC ", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Mặt cắt", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return name.IndexOf("Mat cat", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private double gLfUpcjZZmG(View view_0)
	{
		double num = (u0xUpN73orQ(view_0) ? (25.0 / 762.0) : 0.049212598425196846);
		double num2 = 1.0;
		if (view_0.CropBoxActive)
		{
			if (f3kUpj74olr(view_0, out var double_, out var double_2, out var _, out var _))
			{
				num2 = (double_2 - double_) / (double)view_0.Scale + num;
			}
			try
			{
				Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter != null && parameter.AsInteger() == 1)
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						num2 += cropRegionShapeManager.LeftAnnotationCropOffset + cropRegionShapeManager.RightAnnotationCropOffset;
					}
				}
			}
			catch
			{
			}
		}
		else
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num2 = outline.Max.U - outline.Min.U + 0.016404199475065617;
				}
			}
			catch
			{
			}
		}
		if (u0xUpN73orQ(view_0))
		{
			double num3 = 0.21325459317585302;
			if (num2 > num3)
			{
				num2 = num3;
			}
		}
		return num2;
	}

	private double FNuUpTFbAsa(View view_0)
	{
		double num = ((!u0xUpN73orQ(view_0)) ? 0.11482939632545931 : 0.08202099737532809);
		double num2 = 1.0;
		if (!view_0.CropBoxActive)
		{
			try
			{
				BoundingBoxUV outline = view_0.Outline;
				if (outline != null)
				{
					num2 = outline.Max.V - outline.Min.V + 0.09842519685039369;
				}
			}
			catch
			{
			}
		}
		else
		{
			if (f3kUpj74olr(view_0, out var _, out var _, out var double_3, out var double_4))
			{
				num2 = (double_4 - double_3) / (double)view_0.Scale + num;
			}
			try
			{
				Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter != null && parameter.AsInteger() == 1)
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						num2 += cropRegionShapeManager.TopAnnotationCropOffset + cropRegionShapeManager.BottomAnnotationCropOffset;
					}
				}
			}
			catch
			{
			}
		}
		if (u0xUpN73orQ(view_0))
		{
			double num3 = 125.0 / 762.0;
			if (num2 > num3)
			{
				num2 = num3;
			}
		}
		return num2;
	}

	private Viewport r0xUp39WwkR(Document document_1, ViewSheet viewSheet_0, ElementId elementId_0, XYZ xyz_0)
	{
		List<Viewport> list = (from Viewport v in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
			where v.ViewId == elementId_0
			select v).ToList();
		Viewport viewport = null;
		foreach (Viewport item in list)
		{
			if (item.SheetId == viewSheet_0.Id)
			{
				viewport = item;
				continue;
			}
			try
			{
				document_1.Delete(item.Id);
			}
			catch
			{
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

	private void IwOUpZJkVJd(Document document_1, ElementId elementId_0)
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

	private ElementId AGMUpPGTei6(ViewSheet viewSheet_0)
	{
		Element? element = new FilteredElementCollector(FPIUpJUFOLV, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).FirstOrDefault();
		object obj;
		if (element == null)
		{
			obj = null;
		}
		else
		{
			obj = element.GetTypeId();
			if (obj != null)
			{
				goto IL_0048;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_0048;
		IL_0048:
		return (ElementId)obj;
	}

	private void vpgUpRN6EMq(ViewSheet viewSheet_0, ViewSheet viewSheet_1)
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
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				}
			}
		}
	}

	internal static bool Ag9fZiw6pARr0m6ChLU0()
	{
		return Y05hkZw6dbXHyX79ioAn == null;
	}
}
