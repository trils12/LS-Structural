using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.ViewSheet.View.Create3DViewLevel;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class Create3DViewLevelWindow : BaseWindow, IComponentConnector
{
	private sealed class gX3PbRTKUnJRslwC636w : ObservableObject
	{
		private bool g7TTKLyXDZr;

		[CompilerGenerated]
		private readonly Level JM2TKCCrkEl;

		[CompilerGenerated]
		private readonly string e9eTKi38uIh;

		private static object cpZxXkrGkqlQiVmWPmSm;

		public Level Level
		{
			[CompilerGenerated]
			get
			{
				return JM2TKCCrkEl;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return e9eTKi38uIh;
			}
		}

		public bool IsSelected
		{
			get
			{
				return g7TTKLyXDZr;
			}
			set
			{
				if (g7TTKLyXDZr != value)
				{
					g7TTKLyXDZr = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public gX3PbRTKUnJRslwC636w(Level level_1)
		{
			JM2TKCCrkEl = level_1;
			e9eTKi38uIh = level_1.Name;
		}

		internal static bool vDvEMwrGAuqBXl3i72hV()
		{
			return cpZxXkrGkqlQiVmWPmSm == null;
		}
	}

	private sealed class g4CLdpTKe4yZ1Uda7ZeM
	{
		[CompilerGenerated]
		private readonly ViewSheet? F0TTKlv4uA4;

		[CompilerGenerated]
		private readonly string ux5TKMBrWnu;

		internal static object iyD9SCrGYbYXGba1HXrj;

		public ViewSheet? Sheet
		{
			[CompilerGenerated]
			get
			{
				return F0TTKlv4uA4;
			}
		}

		public string Display
		{
			[CompilerGenerated]
			get
			{
				return ux5TKMBrWnu;
			}
		}

		public g4CLdpTKe4yZ1Uda7ZeM(ViewSheet? viewSheet_1)
		{
			F0TTKlv4uA4 = viewSheet_1;
			ux5TKMBrWnu = ((viewSheet_1 == null) ? "<Không chèn vào Sheet>" : (viewSheet_1.SheetNumber + " - " + viewSheet_1.Name));
		}

		internal static bool afEjAdrGdtyXwG48K493()
		{
			return iyD9SCrGYbYXGba1HXrj == null;
		}
	}

	private sealed class IJE03pTK91BPN0VL1Rsl : ObservableObject
	{
		private g4CLdpTKe4yZ1Uda7ZeM? nUxTKxolauV;

		[CompilerGenerated]
		private readonly string whXTKmMCCp9;

		[CompilerGenerated]
		private readonly Level t2kTKjU7Msh;

		[CompilerGenerated]
		private readonly ObservableCollection<g4CLdpTKe4yZ1Uda7ZeM> zesTKNlP3MO;

		internal static object DVra4TrGtAJn0gQSbbkb;

		public string ViewName
		{
			[CompilerGenerated]
			get
			{
				return whXTKmMCCp9;
			}
		}

		public Level Level
		{
			[CompilerGenerated]
			get
			{
				return t2kTKjU7Msh;
			}
		}

		public ObservableCollection<g4CLdpTKe4yZ1Uda7ZeM> SheetOptions
		{
			[CompilerGenerated]
			get
			{
				return zesTKNlP3MO;
			}
		}

		public g4CLdpTKe4yZ1Uda7ZeM? SelectedSheetOption
		{
			get
			{
				return nUxTKxolauV;
			}
			set
			{
				if (nUxTKxolauV != value)
				{
					nUxTKxolauV = value;
					OnPropertyChanged("SelectedSheetOption");
				}
			}
		}

		public IJE03pTK91BPN0VL1Rsl(string string_1, Level level_1, ObservableCollection<g4CLdpTKe4yZ1Uda7ZeM> observableCollection_1)
		{
			whXTKmMCCp9 = string_1;
			t2kTKjU7Msh = level_1;
			zesTKNlP3MO = observableCollection_1;
			nUxTKxolauV = SheetOptions.FirstOrDefault();
		}

		internal static bool obq4I4rGzP4V67LSrUy0()
		{
			return DVra4TrGtAJn0gQSbbkb == null;
		}
	}

	private sealed class K0KHErTKctc2iAnpKpgO
	{
		[CompilerGenerated]
		private readonly View? lN1TKT5gDS2;

		[CompilerGenerated]
		private readonly string Wx2TK3fnGAJ;

		private static object cJs7nTrhnpENnxGuAeRr;

		public View? View
		{
			[CompilerGenerated]
			get
			{
				return lN1TKT5gDS2;
			}
		}

		public string Display
		{
			[CompilerGenerated]
			get
			{
				return Wx2TK3fnGAJ;
			}
		}

		public K0KHErTKctc2iAnpKpgO(View? view_1)
		{
			lN1TKT5gDS2 = view_1;
			object obj;
			if (view_1 == null)
			{
				obj = null;
			}
			else
			{
				obj = view_1.Name;
				if (obj != null)
				{
					goto IL_0024;
				}
			}
			obj = "<Không áp dụng>";
			goto IL_0024;
			IL_0024:
			Wx2TK3fnGAJ = (string)obj;
		}

		internal static bool SJRwyorhsNjG6O7UDntN()
		{
			return cJs7nTrhnpENnxGuAeRr == null;
		}
	}

	private readonly UIApplication LHgag2HGhY;

	private readonly UIDocument aIxaaIRN4y;

	private readonly Document rFbaKRjxcB;

	private readonly ObservableCollection<gX3PbRTKUnJRslwC636w> nEeaEUXIiR = new ObservableCollection<gX3PbRTKUnJRslwC636w>();

	private readonly ObservableCollection<string> FZoa4dG4pp = new ObservableCollection<string>();

	private readonly ObservableCollection<IJE03pTK91BPN0VL1Rsl> JxtaoLrBZ0 = new ObservableCollection<IJE03pTK91BPN0VL1Rsl>();

	private readonly List<View> vEJakYt8qS = new List<View>();

	private readonly List<ViewSheet?> B7haArsb3n = new List<ViewSheet>();

	private readonly List<Level> hh1aFY5In0 = new List<Level>();

	private readonly string P08aYbJsjG;

	private bool IAIad721Ji;

	private static object nUPOE5hqHBsQOUJeFO2B;

	public Create3DViewLevelWindow(UIApplication uiapplication_1)
	{
		LHgag2HGhY = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		aIxaaIRN4y = LHgag2HGhY.ActiveUIDocument ?? throw new InvalidOperationException("ActiveUIDocument is null.");
		rFbaKRjxcB = aIxaaIRN4y.Document;
		InitializeComponent();
		P08aYbJsjG = Path.Combine(Path.GetTempPath(), "HtStructural_Create3DViewLevel.log");
		((System.Windows.Controls.TextBox)prefixTextBox).Text = "3D - ";
		((System.Windows.Controls.TextBox)suffixTextBox).Text = string.Empty;
		bottomOffsetTextBox.Text = (-300.0).ToString("F0", CultureInfo.CurrentCulture);
		topOffsetTextBox.Text = 3000.0.ToString("F0", CultureInfo.CurrentCulture);
		((ItemsControl)previewListBox).ItemsSource = FZoa4dG4pp;
		((ItemsControl)mappingListView).ItemsSource = JxtaoLrBZ0;
		ccsahIQZh2();
		iTPaw2k9I7();
		u30aQPQsOy();
		HETaIAB7ba();
	}

	private void ccsahIQZh2()
	{
		try
		{
			nEeaEUXIiR.Clear();
			hh1aFY5In0.Clear();
			foreach (Level item in (from Level l in new FilteredElementCollector(rFbaKRjxcB).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList())
			{
				hh1aFY5In0.Add(item);
				gX3PbRTKUnJRslwC636w gX3PbRTKUnJRslwC636w2 = new gX3PbRTKUnJRslwC636w(item);
				gX3PbRTKUnJRslwC636w2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					HETaIAB7ba();
				};
				nEeaEUXIiR.Add(gX3PbRTKUnJRslwC636w2);
			}
			((ItemsControl)levelListBox).ItemsSource = nEeaEUXIiR;
			WPwauZ5O1n($"Loaded {nEeaEUXIiR.Count} levels.");
		}
		catch (Exception ex)
		{
			jrla7ti5W8("Failed to load levels.", ex);
			TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể tải danh sách Level.");
		}
	}

	private void iTPaw2k9I7()
	{
		try
		{
			B7haArsb3n.Clear();
			B7haArsb3n.Add(null);
			List<ViewSheet> list = new FilteredElementCollector(rFbaKRjxcB).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.CurrentCultureIgnoreCase)
				.ToList();
			foreach (ViewSheet item in list)
			{
				B7haArsb3n.Add(item);
			}
			WPwauZ5O1n($"Loaded {list.Count} sheets.");
		}
		catch (Exception ex)
		{
			jrla7ti5W8("Failed to load sheets.", ex);
			B7haArsb3n.Clear();
			B7haArsb3n.Add(null);
		}
	}

	private void u30aQPQsOy()
	{
		try
		{
			vEJakYt8qS.Clear();
			List<View> collection = (from View3D v in new FilteredElementCollector(rFbaKRjxcB).OfClass(typeof(View3D))
				where v.IsTemplate
				select v).OrderBy((View3D v) => v.Name, StringComparer.CurrentCultureIgnoreCase).Cast<View>().ToList();
			vEJakYt8qS.AddRange(collection);
			List<K0KHErTKctc2iAnpKpgO> list = new List<K0KHErTKctc2iAnpKpgO>
			{
				new K0KHErTKctc2iAnpKpgO(null)
			};
			list.AddRange(vEJakYt8qS.Select((View v) => new K0KHErTKctc2iAnpKpgO(v)));
			((ItemsControl)viewTemplateCombo).ItemsSource = list;
			((Selector)viewTemplateCombo).SelectedIndex = 0;
			WPwauZ5O1n($"Loaded {vEJakYt8qS.Count} 3D view templates.");
		}
		catch (Exception ex)
		{
			jrla7ti5W8("Failed to load view templates.", ex);
			((ItemsControl)viewTemplateCombo).ItemsSource = new List<K0KHErTKctc2iAnpKpgO>
			{
				new K0KHErTKctc2iAnpKpgO(null)
			};
			((Selector)viewTemplateCombo).SelectedIndex = 0;
		}
	}

	private void uw7a6PDiX1(object sender, TextChangedEventArgs e)
	{
		HETaIAB7ba();
	}

	private void lE5arFDybu(object sender, RoutedEventArgs e)
	{
		foreach (gX3PbRTKUnJRslwC636w item in nEeaEUXIiR)
		{
			item.IsSelected = true;
		}
		HETaIAB7ba();
	}

	private void B6KaXmW2Uk(object sender, RoutedEventArgs e)
	{
		foreach (gX3PbRTKUnJRslwC636w item in nEeaEUXIiR)
		{
			item.IsSelected = false;
		}
		HETaIAB7ba();
	}

	private void hSaa0iYg1n(object sender, RoutedEventArgs e)
	{
		((UIElement)mappingListView).IsEnabled = ((System.Windows.Controls.Primitives.ToggleButton)placeOnSheetCheckBox).IsChecked == true;
	}

	private void sb7a2LFy6v(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void PDPaf4C8hj(object sender, RoutedEventArgs e)
	{
		siaaSjI3UE();
	}

	private void HETaIAB7ba()
	{
		string text = ((System.Windows.Controls.TextBox)prefixTextBox).Text ?? string.Empty;
		string text2 = ((System.Windows.Controls.TextBox)suffixTextBox).Text ?? string.Empty;
		Dictionary<int, ElementId> dictionary = JxtaoLrBZ0.ToDictionary((IJE03pTK91BPN0VL1Rsl m) => m.Level.Id.bqynAg4Pog4(), (IJE03pTK91BPN0VL1Rsl m) => m.SelectedSheetOption?.Sheet?.Id, EqualityComparer<int>.Default);
		FZoa4dG4pp.Clear();
		JxtaoLrBZ0.Clear();
		foreach (gX3PbRTKUnJRslwC636w item in nEeaEUXIiR.Where((gX3PbRTKUnJRslwC636w li) => li.IsSelected))
		{
			string text3 = text + item.Name + text2;
			FZoa4dG4pp.Add(text3);
			IJE03pTK91BPN0VL1Rsl iJE03pTK91BPN0VL1Rsl = new IJE03pTK91BPN0VL1Rsl(text3, item.Level, T9kaygbtB0());
			if (dictionary.TryGetValue(item.Level.Id.bqynAg4Pog4(), out var H0fTKPwsYMS) && H0fTKPwsYMS != null)
			{
				g4CLdpTKe4yZ1Uda7ZeM g4CLdpTKe4yZ1Uda7ZeM2 = iJE03pTK91BPN0VL1Rsl.SheetOptions.FirstOrDefault((g4CLdpTKe4yZ1Uda7ZeM s) => s.Sheet != null && s.Sheet.Id == H0fTKPwsYMS);
				if (g4CLdpTKe4yZ1Uda7ZeM2 != null)
				{
					iJE03pTK91BPN0VL1Rsl.SelectedSheetOption = g4CLdpTKe4yZ1Uda7ZeM2;
				}
			}
			JxtaoLrBZ0.Add(iJE03pTK91BPN0VL1Rsl);
		}
	}

	private ObservableCollection<g4CLdpTKe4yZ1Uda7ZeM> T9kaygbtB0()
	{
		ObservableCollection<g4CLdpTKe4yZ1Uda7ZeM> observableCollection = new ObservableCollection<g4CLdpTKe4yZ1Uda7ZeM>();
		foreach (ViewSheet item in B7haArsb3n)
		{
			observableCollection.Add(new g4CLdpTKe4yZ1Uda7ZeM(item));
		}
		return observableCollection;
	}

	private void siaaSjI3UE()
	{
		try
		{
			double num = ie5a5Y7anq(bottomOffsetTextBox, -300.0, "giới hạn dưới");
			double num2 = ie5a5Y7anq(topOffsetTextBox, 3000.0, "giới hạn trên");
			double value = num * 304.8;
			double value2 = num2 * 304.8;
			if (num2 > num)
			{
				View view = (((Selector)viewTemplateCombo).SelectedItem as K0KHErTKctc2iAnpKpgO)?.View;
				List<IJE03pTK91BPN0VL1Rsl> list = JxtaoLrBZ0.ToList();
				if (list.Count == 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectLevel);
					dvna1pd9On("No levels selected.");
					return;
				}
				ViewFamilyType viewFamilyType = new FilteredElementCollector(rFbaKRjxcB).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType v) => v.ViewFamily == ViewFamily.ThreeDimensional);
				if (viewFamilyType != null)
				{
					Dictionary<string, View3D> dictionary = new FilteredElementCollector(rFbaKRjxcB).OfClass(typeof(View3D)).Cast<View3D>().ToDictionary((View3D v) => v.Name, StringComparer.CurrentCultureIgnoreCase);
					using Transaction transaction = new Transaction(rFbaKRjxcB, "Create 3D Views by Level");
					transaction.Start();
					int num3 = 0;
					foreach (IJE03pTK91BPN0VL1Rsl item in list)
					{
						Level level = item.Level;
						string viewName = item.ViewName;
						View3D view3D;
						if (!dictionary.TryGetValue(viewName, out var value3))
						{
							view3D = View3D.CreateIsometric(rFbaKRjxcB, viewFamilyType.Id);
							view3D.Name = viewName;
							dictionary[viewName] = view3D;
							num3++;
						}
						else
						{
							dvna1pd9On("View '" + viewName + "' already exists. Reusing.");
							view3D = value3;
						}
						k7laWQL3pC(view3D, level, num, num2);
						if (view != null)
						{
							try
							{
								view3D.ViewTemplateId = view.Id;
								WPwauZ5O1n($"Applied view template '{view.Name}' to '{viewName}'.");
							}
							catch (Exception ex)
							{
								jrla7ti5W8($"Failed to apply view template '{view.Name}' to '{viewName}'.", ex);
							}
						}
						if (((System.Windows.Controls.Primitives.ToggleButton)placeOnSheetCheckBox).IsChecked == true)
						{
							LiAa8DRrBe(view3D, item.SelectedSheetOption);
						}
					}
					transaction.Commit();
					TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã tạo thành công {num3} view 3D.");
					WPwauZ5O1n($"Completed creating {num3} 3D views.");
					Close();
					return;
				}
				TaskDialog.Show(Strings.Common_Dialog_Error, "Không tìm thấy ViewFamilyType cho View 3D.");
				jrla7ti5W8("ViewFamilyType for 3D not found.");
			}
			else
			{
				string mainInstruction = $"Giới hạn trên phải lớn hơn giới hạn dưới.{Environment.NewLine}Giới hạn dưới hiện tại: {value:F1} mm{Environment.NewLine}Giới hạn trên hiện tại: {value2:F1} mm";
				TaskDialog.Show(Strings.Common_Dialog_Error, mainInstruction);
				dvna1pd9On($"Invalid offsets (top <= bottom). bottom={value:F1}mm top={value2:F1}mm");
			}
		}
		catch (Exception ex2)
		{
			jrla7ti5W8("Unhandled error while creating views.", ex2);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}

	private void k7laWQL3pC(View3D view3D_0, Level level_0, double double_0, double double_1)
	{
		int num = hh1aFY5In0.FindIndex((Level l) => l.Id == level_0.Id);
		Level level = null;
		if (num >= 0 && num + 1 < hh1aFY5In0.Count)
		{
			level = hh1aFY5In0[num + 1];
		}
		double num2 = level_0.Elevation + double_0;
		double num3 = level_0.Elevation + double_1;
		double num4 = 0.09842519685039369;
		double num5;
		if (level == null || !(num3 >= level.Elevation - num4))
		{
			num5 = num3;
		}
		else
		{
			num5 = level.Elevation - num4;
			WPwauZ5O1n($"Adjusted top limit for level '{level_0.Name}' to avoid overlap with '{level.Name}'.");
		}
		if (!(num5 > num2))
		{
			double num6 = Math.Max(0.09842519685039369, 0.01);
			num5 = num2 + num6;
			dvna1pd9On($"Top limit <= bottom limit for level '{level_0.Name}'. Increased by {num6 * 304.8:F1} mm.");
		}
		BoundingBoxXYZ boundingBoxXYZ = view3D_0.GetSectionBox();
		if (boundingBoxXYZ == null)
		{
			boundingBoxXYZ = new BoundingBoxXYZ
			{
				Min = new XYZ(-10.0, -10.0, num2),
				Max = new XYZ(10.0, 10.0, num5)
			};
		}
		BoundingBoxXYZ sectionBox = new BoundingBoxXYZ
		{
			Min = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, num2),
			Max = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, num5)
		};
		view3D_0.SetSectionBox(sectionBox);
		view3D_0.IsSectionBoxActive = true;
	}

	private void LiAa8DRrBe(View3D view3D_0, g4CLdpTKe4yZ1Uda7ZeM? option)
	{
		ViewSheet viewSheet = option?.Sheet;
		if (viewSheet == null)
		{
			return;
		}
		if (Viewport.CanAddViewToSheet(rFbaKRjxcB, viewSheet.Id, view3D_0.Id))
		{
			try
			{
				Viewport.Create(rFbaKRjxcB, viewSheet.Id, view3D_0.Id, XYZ.Zero);
				WPwauZ5O1n($"Placed view '{view3D_0.Name}' on sheet '{viewSheet.SheetNumber}'.");
				return;
			}
			catch (Exception ex)
			{
				jrla7ti5W8($"Failed to place view '{view3D_0.Name}' on sheet '{viewSheet.SheetNumber}'.", ex);
				return;
			}
		}
		dvna1pd9On($"Cannot place view '{view3D_0.Name}' on sheet '{viewSheet.SheetNumber}'.");
	}

	private double ie5a5Y7anq(System.Windows.Controls.TextBox textBox_0, double double_0, string string_1)
	{
		string s = textBox_0.Text?.Trim();
		if (!double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && !double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			textBox_0.Text = double_0.ToString("F0", CultureInfo.CurrentCulture);
			dvna1pd9On($"Không đọc được {string_1}, dùng mặc định {double_0} mm.");
			return double_0 / 304.8;
		}
		return result / 304.8;
	}

	private void WPwauZ5O1n(string string_1)
	{
		nhraOYZI26("INFO", string_1);
	}

	private void dvna1pd9On(string string_1)
	{
		nhraOYZI26("WARN", string_1);
	}

	private void jrla7ti5W8(string string_1, Exception? ex = null)
	{
		nhraOYZI26("ERROR", (ex == null) ? string_1 : $"{string_1} | {ex}");
	}

	private void nhraOYZI26(string string_1, string string_2)
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter(P08aYbJsjG, append: true);
			streamWriter.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}: {string_2}");
		}
		catch
		{
		}
	}


	[CompilerGenerated]
	private void QySaqj2Bhr(object? sender, PropertyChangedEventArgs e)
	{
		HETaIAB7ba();
	}

	internal static bool UEgjE0hqUN9uIuDvPiy2()
	{
		return nUPOE5hqHBsQOUJeFO2B == null;
	}
}
