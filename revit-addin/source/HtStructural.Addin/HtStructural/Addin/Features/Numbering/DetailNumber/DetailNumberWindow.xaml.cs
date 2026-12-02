using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Numbering.DetailNumber;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class DetailNumberWindow : BaseWindow, IComponentConnector
{
	private class GM1XY1To0P1r9DMWc0M9 : ObservableObject
	{
		private string Rf9To2TKGFg;

		private bool DoxTofX7Q4j;

		[CompilerGenerated]
		private readonly string i9wToI7d0Q9;

		[CompilerGenerated]
		private readonly string BIlToygfVZ2;

		[CompilerGenerated]
		private readonly Parameter? THqToSCYMhT;

		internal static object zqwqYDrQkHwyVaj2KE8I;

		public string OldDetailNumber
		{
			[CompilerGenerated]
			get
			{
				return i9wToI7d0Q9;
			}
		}

		public string ViewName
		{
			[CompilerGenerated]
			get
			{
				return BIlToygfVZ2;
			}
		}

		public Parameter? Parameter
		{
			[CompilerGenerated]
			get
			{
				return THqToSCYMhT;
			}
		}

		public string? NewDetailNumber
		{
			get
			{
				return Rf9To2TKGFg;
			}
			set
			{
				string text = value ?? string.Empty;
				if (!string.Equals(Rf9To2TKGFg, text, StringComparison.Ordinal))
				{
					Rf9To2TKGFg = text;
					OnPropertyChanged("NewDetailNumber");
				}
			}
		}

		public bool HasConflict
		{
			get
			{
				return DoxTofX7Q4j;
			}
			set
			{
				if (DoxTofX7Q4j != value)
				{
					DoxTofX7Q4j = value;
					OnPropertyChanged("HasConflict");
				}
			}
		}

		public bool HasChanges => !string.Equals(OldDetailNumber, Rf9To2TKGFg, StringComparison.Ordinal);

		public GM1XY1To0P1r9DMWc0M9(Document document_0, Viewport viewport_0)
		{
			THqToSCYMhT = ((Element)viewport_0).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER);
			Parameter? parameter = Parameter;
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_002d;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_002d;
			IL_0071:
			object obj2;
			BIlToygfVZ2 = (string)obj2;
			return;
			IL_002d:
			i9wToI7d0Q9 = (string)obj;
			Rf9To2TKGFg = OldDetailNumber;
			View view = document_0.GetElement(viewport_0.ViewId) as View;
			if (view == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = view.Name;
				if (obj2 != null)
				{
					goto IL_0071;
				}
			}
			obj2 = "View not found";
			goto IL_0071;
		}

		internal static bool jE4fNErQAftIxV7lxssG()
		{
			return zqwqYDrQkHwyVaj2KE8I == null;
		}
	}

	private readonly Document T64Ar3vBZ5;

	private readonly ObservableCollection<GM1XY1To0P1r9DMWc0M9> Aq4AXBNcjs = new ObservableCollection<GM1XY1To0P1r9DMWc0M9>();

	private System.Windows.Point? oUgA0q0PNP;

	private GM1XY1To0P1r9DMWc0M9? lYNA2K4Oii;

	private bool emSAfU3Uf4;

	internal static object eqHIJchqtxNyy6wUfSJi;

	public DetailNumberWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		T64Ar3vBZ5 = uidocument_0.Document;
		CJfAj9BsuY();
		((ItemsControl)ViewportDataGrid).ItemsSource = Aq4AXBNcjs;
		oILAbTyDG0();
	}

	private void CJfAj9BsuY()
	{
		if (T64Ar3vBZ5.ActiveView is ViewSheet viewSheet)
		{
			List<Viewport> list = (from elementId_0 in viewSheet.GetAllViewports()
				select T64Ar3vBZ5.GetElement(elementId_0)).OfType<Viewport>().OrderBy(hoSANTSGES).ToList();
			Aq4AXBNcjs.Clear();
			{
				foreach (Viewport item in list)
				{
					GM1XY1To0P1r9DMWc0M9 gM1XY1To0P1r9DMWc0M = new GM1XY1To0P1r9DMWc0M9(T64Ar3vBZ5, item);
					gM1XY1To0P1r9DMWc0M.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
					{
						if (e.PropertyName == "NewDetailNumber")
						{
							PX1AvQ9fmb();
						}
					};
					Aq4AXBNcjs.Add(gM1XY1To0P1r9DMWc0M);
				}
				return;
			}
		}
		TaskDialog.Show("Error", "Please open a sheet view before running this tool.");
		DialogResult = false;
		Close();
	}

	private static int hoSANTSGES(Element element_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			return int.MaxValue;
		}
		if (int.TryParse(new string(text.Where(char.IsDigit).ToArray()), out var result))
		{
			return result;
		}
		return int.MaxValue;
	}

	private void y0SAcMIT6A(object sender, MouseButtonEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		if (!(e.OriginalSource is System.Windows.Controls.TextBox) && y8GAR9XPU4<System.Windows.Controls.TextBox>((DependencyObject)e.OriginalSource) == null)
		{
			if ((Keyboard.Modifiers & (ModifierKeys)6) == (ModifierKeys)0)
			{
				oUgA0q0PNP = e.GetPosition(null);
				lYNA2K4Oii = y8GAR9XPU4<DataGridRow>((DependencyObject)e.OriginalSource)?.DataContext as GM1XY1To0P1r9DMWc0M9;
			}
			else
			{
				oUgA0q0PNP = null;
				lYNA2K4Oii = null;
			}
		}
		else
		{
			oUgA0q0PNP = null;
			lYNA2K4Oii = null;
		}
	}

	private void eCOATln9Tm(object sender, MouseEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!oUgA0q0PNP.HasValue || lYNA2K4Oii == null || e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		Point position = e.GetPosition(null);
		double x = position.X;
		Point value = oUgA0q0PNP.Value;
		if (Math.Abs(x - value.X) <= SystemParameters.MinimumHorizontalDragDistance)
		{
			double y = position.Y;
			value = oUgA0q0PNP.Value;
			if (!(Math.Abs(y - value.Y) > SystemParameters.MinimumVerticalDragDistance))
			{
				return;
			}
		}
		DragDrop.DoDragDrop((DependencyObject)ViewportDataGrid, lYNA2K4Oii, DragDropEffects.Move);
	}

	private void Jt9A3dMkLl(object sender, DragEventArgs e)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (!e.Data.GetDataPresent(typeof(GM1XY1To0P1r9DMWc0M9)) || !(e.Data.GetData(typeof(GM1XY1To0P1r9DMWc0M9)) is GM1XY1To0P1r9DMWc0M9 gM1XY1To0P1r9DMWc0M))
		{
			return;
		}
		if (y8GAR9XPU4<DataGridRow>((DependencyObject)e.OriginalSource)?.DataContext is GM1XY1To0P1r9DMWc0M9 gM1XY1To0P1r9DMWc0M2)
		{
			if (gM1XY1To0P1r9DMWc0M != gM1XY1To0P1r9DMWc0M2)
			{
				int int_ = Aq4AXBNcjs.IndexOf(gM1XY1To0P1r9DMWc0M2);
				iseAZKQ8OF(gM1XY1To0P1r9DMWc0M, int_);
			}
		}
		else
		{
			iseAZKQ8OF(gM1XY1To0P1r9DMWc0M, Aq4AXBNcjs.Count - 1);
		}
		oUgA0q0PNP = null;
		lYNA2K4Oii = null;
		bawAPGYIW3();
	}

	private void iseAZKQ8OF(GM1XY1To0P1r9DMWc0M9 gm1XY1To0P1r9DMWc0M9_1, int int_0)
	{
		int num = Aq4AXBNcjs.IndexOf(gm1XY1To0P1r9DMWc0M9_1);
		if (num >= 0)
		{
			int_0 = Math.Max(0, Math.Min(int_0, Aq4AXBNcjs.Count - 1));
			if (num != int_0)
			{
				Aq4AXBNcjs.Move(num, int_0);
			}
		}
	}

	private void bawAPGYIW3()
	{
		for (int i = 0; i < Aq4AXBNcjs.Count; i++)
		{
			Aq4AXBNcjs[i].NewDetailNumber = (i + 1).ToString();
		}
		PX1AvQ9fmb();
	}

	private static T? y8GAR9XPU4<T>(DependencyObject? origin) where T : DependencyObject
	{
		DependencyObject val = origin;
		while (val != null)
		{
			T val2 = (T)(object)((val is T) ? val : null);
			if (val2 == null)
			{
				if (!(val is Window))
				{
					val = VisualTreeHelper.GetParent(val);
					continue;
				}
				return default;
			}
			return val2;
		}
		return default;
	}

	private void i65ADb4yRx(object sender, SelectionChangedEventArgs e)
	{
		oILAbTyDG0();
	}

	private void oILAbTyDG0()
	{
		int count = ((MultiSelector)ViewportDataGrid).SelectedItems.Count;
		SelectionStatusLabel.Text = $"Selected: {count} item(s)";
	}

	private void PX1AvQ9fmb()
	{
		Dictionary<string, int> dictionary = Aq4AXBNcjs.Where((GM1XY1To0P1r9DMWc0M9 i) => !string.IsNullOrWhiteSpace(i.NewDetailNumber)).GroupBy((GM1XY1To0P1r9DMWc0M9 i) => i.NewDetailNumber, StringComparer.Ordinal).ToDictionary((IGrouping<string, GM1XY1To0P1r9DMWc0M9> g) => g.Key, (IGrouping<string, GM1XY1To0P1r9DMWc0M9> g) => g.Count());
		foreach (GM1XY1To0P1r9DMWc0M9 aq4AXBNcj in Aq4AXBNcjs)
		{
			aq4AXBNcj.HasConflict = !string.IsNullOrWhiteSpace(aq4AXBNcj.NewDetailNumber) && dictionary.TryGetValue(aq4AXBNcj.NewDetailNumber, out var value) && value > 1;
		}
		int num = Enumerable.Count(Aq4AXBNcjs, (GM1XY1To0P1r9DMWc0M9 i) => i.HasConflict);
		if (num > 0)
		{
			((TextBlock)ConflictStatusLabel).Text = $"{num} conflict(s)";
			((UIElement)ConflictStatusLabel).Visibility = System.Windows.Visibility.Visible;
			((UIElement)ConflictSeparator).Visibility = System.Windows.Visibility.Visible;
		}
		else
		{
			((UIElement)ConflictStatusLabel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)ConflictSeparator).Visibility = System.Windows.Visibility.Collapsed;
		}
	}

	private void tA4ABUc0vm(object sender, RoutedEventArgs e)
	{
		List<GM1XY1To0P1r9DMWc0M9> kjxToqBlPNF = ((MultiSelector)ViewportDataGrid).SelectedItems.Cast<GM1XY1To0P1r9DMWc0M9>().ToList();
		if (kjxToqBlPNF.Count != 0)
		{
			if (!int.TryParse(StartNumberTextBox.Text, out var result))
			{
				TaskDialog.Show("Error", "Starting number must be an integer.");
				return;
			}
			string text = PrefixTextBox.Text ?? string.Empty;
			string text2 = SuffixTextBox.Text ?? string.Empty;
			bool flag = ((Selector)NumberingTypeComboBox).SelectedIndex == 0;
			List<GM1XY1To0P1r9DMWc0M9> list = kjxToqBlPNF.OrderBy((GM1XY1To0P1r9DMWc0M9 item) => Aq4AXBNcjs.IndexOf(item)).ToList();
			HashSet<int> lJ8ToOeMPQf = new HashSet<int>(Enumerable.Range(result, list.Count));
			for (int num = 0; num < list.Count; num++)
			{
				int num2 = result + num;
				string text3 = ((!flag) ? QVsAwdS70G(num2 - 1) : num2.ToString());
				list[num].NewDetailNumber = text + text3 + text2;
			}
			IEnumerator<int> enumerator = (from n in Enumerable.Range(1, 99999)
				where !lJ8ToOeMPQf.Contains(n)
				select n).GetEnumerator();
			foreach (GM1XY1To0P1r9DMWc0M9 item in Aq4AXBNcjs.Where((GM1XY1To0P1r9DMWc0M9 i) => !kjxToqBlPNF.Contains(i)).ToList())
			{
				enumerator.MoveNext();
				string text4 = (flag ? enumerator.Current.ToString() : QVsAwdS70G(enumerator.Current - 1));
				item.NewDetailNumber = text + text4 + text2;
			}
			PX1AvQ9fmb();
		}
		else
		{
			TaskDialog.Show("Notice", "Select at least one viewport to renumber.");
		}
	}

	private void cGaAGm90nt(object sender, RoutedEventArgs e)
	{
		List<string> list = (from item in Aq4AXBNcjs
			where !string.IsNullOrWhiteSpace(item.NewDetailNumber)
			group item by item.NewDetailNumber into @group
			where @group.Count() > 1
			select @group.Key).ToList();
		if (list.Count > 0 && new TaskDialog("Duplicate Detail Numbers")
		{
			MainInstruction = "Duplicate detail numbers detected",
			MainContent = $"The following detail numbers are duplicated: {string.Join(", ", list)}{Environment.NewLine}{Environment.NewLine}Do you want to continue anyway?",
			CommonButtons = (TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No),
			DefaultButton = TaskDialogResult.No
		}.Show() != TaskDialogResult.Yes)
		{
			return;
		}
		using Transaction transaction = new Transaction(T64Ar3vBZ5, "Renumber Detail Numbers");
		transaction.Start();
		try
		{
			List<GM1XY1To0P1r9DMWc0M9> list2 = Aq4AXBNcjs.Where((GM1XY1To0P1r9DMWc0M9 i) =>
			{
				if (i.HasChanges)
				{
					Parameter parameter = i.Parameter;
					if (parameter != null)
					{
						return !parameter.IsReadOnly;
					}
				}
				return false;
			}).ToList();
			if (list2.Count == 0)
			{
				transaction.RollBack();
				TaskDialog.Show("Notice", "No detail numbers required updating.");
				return;
			}
			for (int num = 0; num < list2.Count; num++)
			{
				list2[num].Parameter.Set($"__tmp_{num}__");
			}
			foreach (GM1XY1To0P1r9DMWc0M9 item in list2)
			{
				item.Parameter.Set(item.NewDetailNumber ?? string.Empty);
			}
			transaction.Commit();
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			TaskDialog.Show("Error", "An error occurred: " + ex.Message);
			return;
		}
		DialogResult = true;
		Close();
		TaskDialog.Show("Success", "Detail numbers updated successfully.");
	}

	private void ceGAh5pfAS(object sender, TextChangedEventArgs e)
	{
		string AIvToaPPR07 = ((System.Windows.Controls.TextBox)SearchTextBox).Text;
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(Aq4AXBNcjs);
		if (string.IsNullOrWhiteSpace(AIvToaPPR07))
		{
			defaultView.Filter = null;
		}
		else
		{
			defaultView.Filter = (object obj) => obj is GM1XY1To0P1r9DMWc0M9 gM1XY1To0P1r9DMWc0M && gM1XY1To0P1r9DMWc0M.ViewName.IndexOf(AIvToaPPR07, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		oILAbTyDG0();
	}

	private static string QVsAwdS70G(int int_0)
	{
		if (int_0 < 0)
		{
			return string.Empty;
		}
		Stack<char> stack = new Stack<char>();
		for (int num = int_0; num >= 0; num = num / 26 - 1)
		{
			stack.Push((char)(65 + num % 26));
		}
		return new string(stack.ToArray());
	}


	[CompilerGenerated]
	private Element uTkAQljCMv(ElementId elementId_0)
	{
		return T64Ar3vBZ5.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private void iu7A6RZl5Z(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "NewDetailNumber")
		{
			PX1AvQ9fmb();
		}
	}

	internal static bool cdD85FhqzrHC4c4XuOty()
	{
		return eqHIJchqtxNyy6wUfSJi == null;
	}
}
