using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.ViewUnobscured;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class RebarViewUnobscuredWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly UIDocument aet8IV1yGj;

	private readonly Document eb78yrERiL;

	private readonly ElementId xut8SYIE63 = new ElementId(BuiltInCategory.OST_StructuralColumns);

	private readonly ElementId bjd8WLUanW = new ElementId(BuiltInCategory.OST_StructuralFraming);

	private readonly ElementId H5888io9sH = new ElementId(BuiltInCategory.OST_Floors);

	private readonly ElementId QLI851FxuA = new ElementId(BuiltInCategory.OST_StructuralFoundation);

	private readonly ElementId gRd8uOf8rE = new ElementId(BuiltInCategory.OST_Walls);

	private readonly ElementId KkE818HTDD = new ElementId(BuiltInCategory.OST_GenericModel);

	private readonly ElementId Sbs87njFkM = new ElementId(BuiltInCategory.OST_Stairs);

	private readonly ElementId VCj8OmBY3W = new ElementId(BuiltInCategory.OST_AreaRein);

	private readonly ElementId w268qYxdLg = new ElementId(BuiltInCategory.OST_PathRein);

	private readonly ObservableCollection<RebarDiameterColorItem> B5p8gMEJWo = new ObservableCollection<RebarDiameterColorItem>();

	private static readonly List<System.Windows.Media.Color> BOO8akXfZk;

	private bool Q5M8K6XyBe;

	internal static object Hhiqcwh76NOiiBQG5PKo;

	public RebarViewUnobscuredWindow(UIDocument uidocument_1)
	{
		aet8IV1yGj = uidocument_1 ?? throw new ArgumentNullException("uiDocument");
		eb78yrERiL = uidocument_1.Document;
		InitializeComponent();
		DiameterColorList.ItemsSource = B5p8gMEJWo;
	}

	private void d0B8mUcWer(object sender, RoutedEventArgs e)
	{
		fPm8NGTMij(bool_2: true);
	}

	private void tbv8j5Sh7R(object sender, RoutedEventArgs e)
	{
		fPm8NGTMij(bool_2: false);
	}

	private void fPm8NGTMij(bool bool_2)
	{
		((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)StairsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)AreaReinCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)PathReinCheckBox).IsChecked = bool_2;
	}

	private void uPr8cmm9f5(object sender, RoutedEventArgs e)
	{
		wTZ83uZ5ru(bool_2: true);
	}

	private void vAi8TCDPmG(object sender, RoutedEventArgs e)
	{
		wTZ83uZ5ru(bool_2: false);
	}

	private void wTZ83uZ5ru(bool bool_2)
	{
		((System.Windows.Controls.Primitives.ToggleButton)VisColumnsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisFramingCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisFloorsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisFoundationsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisWallsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisGenericCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisStairsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisAreaReinCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)VisPathReinCheckBox).IsChecked = bool_2;
	}

	private void LXk8ZwxOC7(object sender, RoutedEventArgs e)
	{
		iUA8RgIZ0p(bool_2: true);
	}

	private void aZH8PHZyeL(object sender, RoutedEventArgs e)
	{
		iUA8RgIZ0p(bool_2: false);
	}

	private void iUA8RgIZ0p(bool bool_2)
	{
		Autodesk.Revit.DB.View activeView = aet8IV1yGj.ActiveView;
		if (activeView != null)
		{
			List<ElementId> list = VNL8rqPuxx();
			if (list.Count == 0)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
				return;
			}
			List<Rebar> list2 = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			List<AreaReinforcement> list3 = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(AreaReinforcement)).Cast<AreaReinforcement>().ToList();
			List<PathReinforcement> list4 = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(PathReinforcement)).Cast<PathReinforcement>().ToList();
			if (list2.Count != 0 || list3.Count != 0 || list4.Count != 0)
			{
				int num = 0;
				using Transaction transaction = new Transaction(eb78yrERiL, (!bool_2) ? "Tắt Unobscured" : "Bật Unobscured");
				transaction.Start();
				try
				{
					foreach (Rebar item in list2)
					{
						if (VRS8J0ADlN(item, activeView, bool_2, list))
						{
							num++;
						}
					}
					foreach (AreaReinforcement item2 in list3)
					{
						if (VRS8J0ADlN(item2, activeView, bool_2, list))
						{
							num++;
						}
					}
					foreach (PathReinforcement item3 in list4)
					{
						if (VRS8J0ADlN(item3, activeView, bool_2, list))
						{
							num++;
						}
					}
					transaction.Commit();
					string value = (bool_2 ? "bật" : "tắt");
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã {value} Unobscured cho {num} đối tượng thép.");
					return;
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_UnobscuredError, ex.Message));
					return;
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoRebarFound);
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoViewOpen);
		}
	}

	private bool VRS8J0ADlN(Element element_0, Autodesk.Revit.DB.View view_0, bool bool_2, List<ElementId> list_1)
	{
		try
		{
			if (element_0 is AreaReinforcement areaReinforcement)
			{
				if (!list_1.Contains(VCj8OmBY3W))
				{
					return false;
				}
				areaReinforcement.SetUnobscuredInView(view_0, bool_2);
				return true;
			}
			if (element_0 is PathReinforcement pathReinforcement)
			{
				if (!list_1.Contains(w268qYxdLg))
				{
					return false;
				}
				pathReinforcement.SetUnobscuredInView(view_0, bool_2);
				return true;
			}
			if (element_0 is Rebar rebar)
			{
				ElementId hostId = rebar.GetHostId();
				if (hostId == null || hostId == ElementId.InvalidElementId)
				{
					return false;
				}
				Element element = eb78yrERiL.GetElement(hostId);
				if (element == null)
				{
					return false;
				}
				ElementId elementId = element.Category?.Id;
				if (elementId == null)
				{
					return false;
				}
				if (list_1.Contains(elementId))
				{
					rebar.SetUnobscuredInView(view_0, bool_2);
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void Xi18DQ8QIB(object sender, RoutedEventArgs e)
	{
		afU8vuVK58(bool_2: true);
	}

	private void l4Z8bdHUQl(object sender, RoutedEventArgs e)
	{
		afU8vuVK58(bool_2: false);
	}

	private void afU8vuVK58(bool bool_2)
	{
		Autodesk.Revit.DB.View activeView = aet8IV1yGj.ActiveView;
		if (activeView == null)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoViewOpen);
			return;
		}
		List<ElementId> list = VNL8rqPuxx();
		if (list.Count != 0)
		{
			List<Rebar> list2 = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			if (list2.Count != 0)
			{
				int num = 0;
				ElementId elementId = null;
				if (bool_2)
				{
					elementId = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement p) => p.GetFillPattern().IsSolidFill)?.Id;
				}
				Dictionary<string, Autodesk.Revit.DB.Color> dictionary = new Dictionary<string, Autodesk.Revit.DB.Color>();
				if (B5p8gMEJWo.Count > 0)
				{
					foreach (RebarDiameterColorItem item in B5p8gMEJWo)
					{
						dictionary[item.DiameterName] = item.RevitColor;
					}
				}
				int num2 = 0;
				using Transaction transaction = new Transaction(eb78yrERiL, (!bool_2) ? "Reset Màu Thép" : "Tô màu Thép Kín");
				transaction.Start();
				try
				{
					foreach (Rebar item2 in list2)
					{
						ElementId hostId = item2.GetHostId();
						if (hostId == null || hostId == ElementId.InvalidElementId)
						{
							continue;
						}
						Element element = eb78yrERiL.GetElement(hostId);
						if (element == null)
						{
							continue;
						}
						ElementId elementId2 = element.Category?.Id;
						if (elementId2 == null || !list.Contains(elementId2))
						{
							continue;
						}
						try
						{
							object obj;
							if (bool_2)
							{
								Element element2 = eb78yrERiL.GetElement(item2.GetTypeId());
								if (element2 != null)
								{
									obj = element2.Name;
									if (obj != null)
									{
										goto IL_0109;
									}
								}
								else
								{
									obj = null;
								}
								obj = "Unknown";
								goto IL_0109;
							}
							activeView.SetElementOverrides(item2.Id, new OverrideGraphicSettings());
							num++;
							continue;
							IL_0109:
							string key = (string)obj;
							if (!dictionary.ContainsKey(key))
							{
								if (num2 < BOO8akXfZk.Count)
								{
									System.Windows.Media.Color color = BOO8akXfZk[num2];
									dictionary[key] = new Autodesk.Revit.DB.Color(color.R, color.G, color.B);
								}
								else
								{
									byte red = (byte)(50 + num2 * 67 % 200);
									byte green = (byte)(50 + num2 * 131 % 200);
									byte blue = (byte)(50 + num2 * 197 % 200);
									dictionary[key] = new Autodesk.Revit.DB.Color(red, green, blue);
								}
								num2++;
							}
							Autodesk.Revit.DB.Color color2 = dictionary[key];
							OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
							overrideGraphicSettings.SetProjectionLineColor(color2);
							overrideGraphicSettings.SetSurfaceForegroundPatternColor(color2);
							if (elementId != null)
							{
								overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
							}
							activeView.SetElementOverrides(item2.Id, overrideGraphicSettings);
							num++;
						}
						catch
						{
						}
					}
					transaction.Commit();
					if (!bool_2)
					{
						Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã reset màu cho {num} thanh thép.");
					}
					else
					{
						Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã tô màu cho {num} thanh thép kín.");
					}
					return;
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
					return;
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoRebarFound);
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
		}
	}

	private void dZt8BOZBcd(object sender, RoutedEventArgs e)
	{
		AMV8h2GkqQ(bool_2: true);
	}

	private void H9y8GLVgMR(object sender, RoutedEventArgs e)
	{
		AMV8h2GkqQ(bool_2: false);
	}

	private void AMV8h2GkqQ(bool bool_2)
	{
		Autodesk.Revit.DB.View activeView = aet8IV1yGj.ActiveView;
		if (activeView == null)
		{
			return;
		}
		List<ElementId> list = uIc8X4JbWI();
		if (list.Count != 0)
		{
			List<ElementId> list2 = new List<ElementId>();
			foreach (Rebar item in new FilteredElementCollector(eb78yrERiL).OfClass(typeof(Rebar)).Cast<Rebar>())
			{
				ElementId hostId = item.GetHostId();
				if (hostId != null && hostId != ElementId.InvalidElementId)
				{
					Element element = eb78yrERiL.GetElement(hostId);
					if (element != null && element.Category != null && list.Contains(element.Category.Id))
					{
						list2.Add(item.Id);
					}
				}
			}
			if (list.Contains(VCj8OmBY3W))
			{
				ICollection<ElementId> collection = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(AreaReinforcement)).ToElementIds();
				list2.AddRange(collection);
			}
			if (list.Contains(w268qYxdLg))
			{
				ICollection<ElementId> collection2 = new FilteredElementCollector(eb78yrERiL).OfClass(typeof(PathReinforcement)).ToElementIds();
				list2.AddRange(collection2);
			}
			if (list2.Count != 0)
			{
				using (Transaction transaction = new Transaction(eb78yrERiL, bool_2 ? "Hiện Thép" : "Ẩn Thép"))
				{
					transaction.Start();
					try
					{
						if (!bool_2)
						{
							activeView.HideElements(list2);
						}
						else
						{
							activeView.UnhideElements(list2);
						}
						transaction.Commit();
						string value = (bool_2 ? "hiện" : "ẩn");
						Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã {value} {list2.Count} đối tượng thép.");
						return;
					}
					catch (Exception ex)
					{
						transaction.RollBack();
						Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_VisibilityError, ex.Message));
						return;
					}
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoMatchingCondition);
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
		}
	}

	private void b9t8wK1rgn<T>(IEnumerable<T> ienumerable_0, List<ElementId> list_1, List<ElementId> list_2) where T : Element
	{
	}

	private bool mvb86gbADg(Rebar rebar_0)
	{
		try
		{
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				IList<Curve> list = shapeDrivenAccessor.ComputeDrivingCurves();
				if (list == null || list.Count == 0)
				{
					return false;
				}
				XYZ endPoint = list.First().GetEndPoint(0);
				XYZ endPoint2 = list.Last().GetEndPoint(1);
				return endPoint.IsAlmostEqualTo(endPoint2, 0.01);
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private List<ElementId> VNL8rqPuxx()
	{
		List<ElementId> list = new List<ElementId>();
		if (((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true)
		{
			list.Add(xut8SYIE63);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true)
		{
			list.Add(bjd8WLUanW);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true)
		{
			list.Add(H5888io9sH);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true)
		{
			list.Add(QLI851FxuA);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true)
		{
			list.Add(gRd8uOf8rE);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true)
		{
			list.Add(KkE818HTDD);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)StairsCheckBox).IsChecked == true)
		{
			list.Add(Sbs87njFkM);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)AreaReinCheckBox).IsChecked == true)
		{
			list.Add(VCj8OmBY3W);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)PathReinCheckBox).IsChecked == true)
		{
			list.Add(w268qYxdLg);
		}
		return list;
	}

	private List<ElementId> uIc8X4JbWI()
	{
		List<ElementId> list = new List<ElementId>();
		if (((System.Windows.Controls.Primitives.ToggleButton)VisColumnsCheckBox).IsChecked == true)
		{
			list.Add(xut8SYIE63);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisFramingCheckBox).IsChecked == true)
		{
			list.Add(bjd8WLUanW);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisFloorsCheckBox).IsChecked == true)
		{
			list.Add(H5888io9sH);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisFoundationsCheckBox).IsChecked == true)
		{
			list.Add(QLI851FxuA);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisWallsCheckBox).IsChecked == true)
		{
			list.Add(gRd8uOf8rE);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisGenericCheckBox).IsChecked == true)
		{
			list.Add(KkE818HTDD);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisStairsCheckBox).IsChecked == true)
		{
			list.Add(Sbs87njFkM);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisAreaReinCheckBox).IsChecked == true)
		{
			list.Add(VCj8OmBY3W);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)VisPathReinCheckBox).IsChecked == true)
		{
			list.Add(w268qYxdLg);
		}
		return list;
	}

	private void X5l80m8hrC(object sender, RoutedEventArgs e)
	{
		List<ElementId> list = (from Rebar r in new FilteredElementCollector(eb78yrERiL).OfClass(typeof(Rebar))
			select r.GetTypeId()).Distinct().ToList();
		if (list.Count != 0)
		{
			List<string> list2 = (from elementId_9 in list
				select eb78yrERiL.GetElement(elementId_9)?.Name into n
				where n != null
				orderby n
				select n).ToList();
			B5p8gMEJWo.Clear();
			int num = 0;
			{
				foreach (string item in list2)
				{
					System.Windows.Media.Color color = ((num < BOO8akXfZk.Count) ? BOO8akXfZk[num] : System.Windows.Media.Color.FromRgb((byte)(50 + num * 67 % 200), (byte)(50 + num * 131 % 200), (byte)(50 + num * 197 % 200)));
					B5p8gMEJWo.Add(new RebarDiameterColorItem
					{
						DiameterName = item,
						DisplayBrush = new SolidColorBrush(color),
						RevitColor = new Autodesk.Revit.DB.Color(color.R, color.G, color.B)
					});
					num++;
				}
				return;
			}
		}
		Autodesk.Revit.UI.TaskDialog.Show("Thong bao", "Khong tim thay thep trong mo hinh.");
	}

	private void FY282ZAHWS(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is FrameworkElement { DataContext: RebarDiameterColorItem dataContext }))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.Color = System.Drawing.Color.FromArgb(dataContext.RevitColor.Red, dataContext.RevitColor.Green, dataContext.RevitColor.Blue);
		colorDialog.FullOpen = true;
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			System.Drawing.Color color = colorDialog.Color;
			dataContext.RevitColor = new Autodesk.Revit.DB.Color(color.R, color.G, color.B);
			dataContext.DisplayBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(color.R, color.G, color.B));
		}
	}


	static RebarViewUnobscuredWindow()
	{
		BOO8akXfZk = new List<System.Windows.Media.Color>
		{
			System.Windows.Media.Color.FromRgb(220, 50, 50),
			System.Windows.Media.Color.FromRgb(50, 120, 220),
			System.Windows.Media.Color.FromRgb(50, 180, 80),
			System.Windows.Media.Color.FromRgb(240, 160, 30),
			System.Windows.Media.Color.FromRgb(150, 50, 200),
			System.Windows.Media.Color.FromRgb(30, 190, 190),
			System.Windows.Media.Color.FromRgb(200, 50, 150),
			System.Windows.Media.Color.FromRgb(140, 180, 40),
			System.Windows.Media.Color.FromRgb(80, 80, 200),
			System.Windows.Media.Color.FromRgb(220, 120, 60),
			System.Windows.Media.Color.FromRgb(100, 200, 160),
			System.Windows.Media.Color.FromRgb(200, 80, 80),
			System.Windows.Media.Color.FromRgb(60, 160, 220),
			System.Windows.Media.Color.FromRgb(180, 140, 60),
			System.Windows.Media.Color.FromRgb(160, 60, 180),
			System.Windows.Media.Color.FromRgb(60, 140, 120)
		};
	}

	[CompilerGenerated]
	private string F778fssP65(ElementId elementId_9)
	{
		return eb78yrERiL.GetElement(elementId_9)?.Name;
	}

	internal static bool DKx5Qxh7rVhIc6A5oxTe()
	{
		return Hhiqcwh76NOiiBQG5PKo == null;
	}
}
