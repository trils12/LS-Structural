using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Text;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class TextLineSyncWindow : BaseWindow, IComponentConnector
{
	private class H8CkelTGaMpCkobiei9b : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private readonly ElementId lulTGK0DF2H;

		[CompilerGenerated]
		private readonly string O14TGEs8a0B;

		[CompilerGenerated]
		private readonly string lIgTG4I4X8T;

		[CompilerGenerated]
		private readonly string MvFTGoKEJq5;

		private ElementId Mr9TGkxCqsI;

		internal static object ibRlURrTBT45UsFmipAg;

		public ElementId SourceId
		{
			[CompilerGenerated]
			get
			{
				return lulTGK0DF2H;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return O14TGEs8a0B;
			}
		}

		public string Size
		{
			[CompilerGenerated]
			get
			{
				return lIgTG4I4X8T;
			}
		}

		public string Font
		{
			[CompilerGenerated]
			get
			{
				return MvFTGoKEJq5;
			}
		}

		public ElementId TargetId
		{
			get
			{
				return Mr9TGkxCqsI;
			}
			set
			{
				if (!Mr9TGkxCqsI.Equals(value))
				{
					Mr9TGkxCqsI = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TargetId"));
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public H8CkelTGaMpCkobiei9b(ElementId elementId_2, string string_3, string string_4, string string_5, ElementId elementId_3)
		{
			lulTGK0DF2H = elementId_2;
			O14TGEs8a0B = string_3;
			lIgTG4I4X8T = string_4;
			MvFTGoKEJq5 = string_5;
			Mr9TGkxCqsI = elementId_3;
		}

		internal static bool dGAPg0rTGdRWgxsInOVU()
		{
			return ibRlURrTBT45UsFmipAg == null;
		}
	}

	private class aq5EZ7TGA5nJKEJrGTUs : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private readonly ElementId IsRTGFghh1k;

		[CompilerGenerated]
		private readonly string CIwTGYIig6G;

		private ElementId yd1TGdPEljr;

		private static object p87lPKrTwjs0kKuv6Nki;

		public ElementId SourceId
		{
			[CompilerGenerated]
			get
			{
				return IsRTGFghh1k;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return CIwTGYIig6G;
			}
		}

		public ElementId TargetId
		{
			get
			{
				return yd1TGdPEljr;
			}
			set
			{
				if (!yd1TGdPEljr.Equals(value))
				{
					yd1TGdPEljr = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TargetId"));
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public aq5EZ7TGA5nJKEJrGTUs(ElementId elementId_2, string string_1, ElementId elementId_3)
		{
			IsRTGFghh1k = elementId_2;
			CIwTGYIig6G = string_1;
			yd1TGdPEljr = elementId_3;
		}

		internal static bool FXlCa4rTQojafpuwXJ6e()
		{
			return p87lPKrTwjs0kKuv6Nki == null;
		}
	}

	private class eJ7T7ATGpsrLL1nwfX7J
	{
		[CompilerGenerated]
		private readonly ElementId TJFTGtM9G7q;

		[CompilerGenerated]
		private readonly string yuvTGz5hIVY;

		internal static object EOt89hrTrsOniQcWrMJD;

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return TJFTGtM9G7q;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return yuvTGz5hIVY;
			}
		}

		public eJ7T7ATGpsrLL1nwfX7J(ElementId elementId_1, string string_1)
		{
			TJFTGtM9G7q = elementId_1;
			yuvTGz5hIVY = (string.IsNullOrWhiteSpace(string_1) ? "(Không tên)" : string_1);
		}

		internal static bool hkMGZDrTXnMVF43XjeLK()
		{
			return EOt89hrTrsOniQcWrMJD == null;
		}
	}

	private readonly UIApplication rn1bp80dp0;

	private readonly UIDocument tVAbtb8GRt;

	private readonly Document gN1bzN74Uf;

	private readonly string vLtvV50nNO;

	private readonly ObservableCollection<H8CkelTGaMpCkobiei9b> s1fvnIQS32 = new ObservableCollection<H8CkelTGaMpCkobiei9b>();

	private readonly ObservableCollection<aq5EZ7TGA5nJKEJrGTUs> N2uvspFJQe = new ObservableCollection<aq5EZ7TGA5nJKEJrGTUs>();

	private readonly List<eJ7T7ATGpsrLL1nwfX7J> RRUvHj9nUj = new List<eJ7T7ATGpsrLL1nwfX7J>();

	private readonly List<eJ7T7ATGpsrLL1nwfX7J> IYKvUwc5El = new List<eJ7T7ATGpsrLL1nwfX7J>();

	private readonly Dictionary<int, CheckBox> venvLFmFoN = new Dictionary<int, CheckBox>();

	private bool NnNvea5iSt;

	internal static object SKEc2yh5AVaUB2QIsraL;

	public TextLineSyncWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		rn1bp80dp0 = uiapplication_1;
		tVAbtb8GRt = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		gN1bzN74Uf = tVAbtb8GRt.Document;
		vLtvV50nNO = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SyncTextLine.log");
		Directory.CreateDirectory(Path.GetDirectoryName(vLtvV50nNO));
		((ItemsControl)gridText).ItemsSource = s1fvnIQS32;
		((ItemsControl)gridLine).ItemsSource = N2uvspFJQe;
		((UIElement)treeViews).PreviewKeyDown += rwGbdgy6aV;
		KeyDown += Window_KeyDown;
		try
		{
			aTVbaCNyyt();
			HA0bKy1CqN();
			txtStatus.Text = "Chọn view và nhấn \"Nạp dữ liệu\".";
		}
		catch (Exception ex)
		{
			Log("Không thể khởi tạo: {0}", ex);
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotInitTool);
			Close();
		}
	}

	private void aTVbaCNyyt()
	{
		List<View> source = (from v in new FilteredElementCollector(gN1bzN74Uf).OfClass(typeof(View)).Cast<View>().Where((View v) =>
			{
				if (v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.Legend;
			})
			orderby v.ViewType.ToString(), v.Name
			select v).ToList();
		((ItemsControl)treeViews).Items.Clear();
		venvLFmFoN.Clear();
		foreach (IGrouping<ViewType, View> item in from v in source
			group v by v.ViewType)
		{
			string header = ((item.Key != ViewType.DraftingView) ? "Legends" : "Drafting Views");
			TreeViewItem treeViewItem = new TreeViewItem
			{
				Header = header,
				IsExpanded = true
			};
			foreach (View item2 in item)
			{
				CheckBox checkBox = new CheckBox
				{
					Content = item2.Name,
					Tag = item2.Id
				};
				TreeViewItem newItem = new TreeViewItem
				{
					Header = checkBox
				};
				treeViewItem.Items.Add(newItem);
				venvLFmFoN[item2.Id.bqynAg4Pog4()] = checkBox;
			}
			((ItemsControl)treeViews).Items.Add(treeViewItem);
		}
	}

	private void HA0bKy1CqN()
	{
		RRUvHj9nUj.Clear();
		IYKvUwc5El.Clear();
		foreach (TextNoteType item in new FilteredElementCollector(gN1bzN74Uf).OfClass(typeof(TextNoteType)))
		{
			RRUvHj9nUj.Add(new eJ7T7ATGpsrLL1nwfX7J(item.Id, item.Name));
		}
		Category category = gN1bzN74Uf.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			foreach (Category subCategory in category.SubCategories)
			{
				GraphicsStyle graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					IYKvUwc5El.Add(new eJ7T7ATGpsrLL1nwfX7J(graphicsStyle.Id, graphicsStyle.Name));
				}
			}
		}
		RRUvHj9nUj.Sort((eJ7T7ATGpsrLL1nwfX7J a, eJ7T7ATGpsrLL1nwfX7J b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
		IYKvUwc5El.Sort((eJ7T7ATGpsrLL1nwfX7J a, eJ7T7ATGpsrLL1nwfX7J b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
		((ItemsControl)cmbBulkText).ItemsSource = RRUvHj9nUj;
		((ItemsControl)cmbBulkLine).ItemsSource = IYKvUwc5El;
		j3YvC4ntlO.ItemsSource = RRUvHj9nUj;
		sMiviVpAQ3.ItemsSource = IYKvUwc5El;
	}

	private IList<ElementId> RYkbE3Ogap()
	{
		return (from kvp in venvLFmFoN
			where kvp.Value.IsChecked == true
			select ElementIdCompat.KSInAEUoaV8(kvp.Key)).ToList();
	}

	private void u0mb4nU2eM(object sender, RoutedEventArgs e)
	{
		IList<ElementId> list = RYkbE3Ogap();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectView);
			return;
		}
		s1fvnIQS32.Clear();
		N2uvspFJQe.Clear();
		foreach (H8CkelTGaMpCkobiei9b item in qLWbFHR962(list))
		{
			s1fvnIQS32.Add(item);
		}
		foreach (aq5EZ7TGA5nJKEJrGTUs item2 in FMDbYkEpi6(list))
		{
			N2uvspFJQe.Add(item2);
		}
		((ItemsControl)gridText).Items.Refresh();
		((ItemsControl)gridLine).Items.Refresh();
		txtStatus.Text = $"Đã nạp dữ liệu cho {list.Count} view.";
		Log("Loaded mappings for {0} views.", list.Count);
	}

	private void x1MbowfdMW(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)cmbBulkText).SelectedItem is eJ7T7ATGpsrLL1nwfX7J eJ7T7ATGpsrLL1nwfX7J2))
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectTextStyleFirst);
			return;
		}
		List<H8CkelTGaMpCkobiei9b> list = ((MultiSelector)gridText).SelectedItems.Cast<H8CkelTGaMpCkobiei9b>().ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectTextRow);
			return;
		}
		foreach (H8CkelTGaMpCkobiei9b item in list)
		{
			item.TargetId = eJ7T7ATGpsrLL1nwfX7J2.Id;
		}
		((ItemsControl)gridText).Items.Refresh();
	}

	private void KdsbkyKf8B(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)cmbBulkLine).SelectedItem is eJ7T7ATGpsrLL1nwfX7J eJ7T7ATGpsrLL1nwfX7J2))
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectLineStyleFirst);
			return;
		}
		List<aq5EZ7TGA5nJKEJrGTUs> list = ((MultiSelector)gridLine).SelectedItems.Cast<aq5EZ7TGA5nJKEJrGTUs>().ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectLineRow);
			return;
		}
		foreach (aq5EZ7TGA5nJKEJrGTUs item in list)
		{
			item.TargetId = eJ7T7ATGpsrLL1nwfX7J2.Id;
		}
		((ItemsControl)gridLine).Items.Refresh();
	}

	private void prHbAP2n75(object sender, RoutedEventArgs e)
	{
		IList<ElementId> list = RYkbE3Ogap();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoViewSelected);
			return;
		}
		Dictionary<int, ElementId> dictionary = s1fvnIQS32.Where((H8CkelTGaMpCkobiei9b t) => t.TargetId != null && !t.SourceId.Equals(t.TargetId)).ToDictionary((H8CkelTGaMpCkobiei9b t) => t.SourceId.bqynAg4Pog4(), (H8CkelTGaMpCkobiei9b t) => t.TargetId);
		Dictionary<int, ElementId> dictionary2 = N2uvspFJQe.Where((aq5EZ7TGA5nJKEJrGTUs l) => l.TargetId != null && !l.SourceId.Equals(l.TargetId)).ToDictionary((aq5EZ7TGA5nJKEJrGTUs l) => l.SourceId.bqynAg4Pog4(), (aq5EZ7TGA5nJKEJrGTUs l) => l.TargetId);
		if (dictionary.Count != 0 || dictionary2.Count != 0)
		{
			int num = 0;
			int num2 = 0;
			using Transaction transaction = new Transaction(gN1bzN74Uf, "Sync Text and Line Styles");
			try
			{
				transaction.Start();
				foreach (ElementId item in list)
				{
					if (dictionary.Count > 0)
					{
						foreach (TextNote item2 in new FilteredElementCollector(gN1bzN74Uf, item).OfClass(typeof(TextNote)).Cast<TextNote>())
						{
							int key = item2.GetTypeId().bqynAg4Pog4();
							if (dictionary.TryGetValue(key, out var value))
							{
								item2.ChangeTypeId(value);
								num++;
							}
						}
					}
					if (dictionary2.Count <= 0)
					{
						continue;
					}
					foreach (CurveElement item3 in new FilteredElementCollector(gN1bzN74Uf, item).OfClass(typeof(CurveElement)).Cast<CurveElement>())
					{
						if (item3.LineStyle is GraphicsStyle graphicsStyle)
						{
							int key2 = graphicsStyle.Id.bqynAg4Pog4();
							if (dictionary2.TryGetValue(key2, out var value2) && gN1bzN74Uf.GetElement(value2) is GraphicsStyle lineStyle)
							{
								item3.LineStyle = lineStyle;
								num2++;
							}
						}
					}
				}
				transaction.Commit();
				string text = string.Format(Strings.Common_Msg_UpdatedTextAndLine, num, num2);
				txtStatus.Text = text;
				Log(text);
				return;
			}
			catch (Exception ex)
			{
				if (transaction.HasStarted())
				{
					transaction.RollBack();
				}
				Log("Lỗi áp dụng: {0}", ex);
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return;
			}
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoChangeToApply);
	}

	private IEnumerable<H8CkelTGaMpCkobiei9b> qLWbFHR962(IEnumerable<ElementId> ienumerable_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ElementId item in ienumerable_0)
		{
			foreach (TextNote item2 in new FilteredElementCollector(gN1bzN74Uf, item).OfClass(typeof(TextNote)).Cast<TextNote>())
			{
				hashSet.Add(item2.GetTypeId().bqynAg4Pog4());
			}
		}
		List<H8CkelTGaMpCkobiei9b> list = new List<H8CkelTGaMpCkobiei9b>();
		foreach (int item3 in hashSet)
		{
			if (!(gN1bzN74Uf.GetElement(ElementIdCompat.KSInAEUoaV8(item3)) is TextNoteType textNoteType))
			{
				continue;
			}
			Parameter parameter = ((Element)textNoteType).get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_00ea;
				}
			}
			else
			{
				obj = null;
			}
			obj = textNoteType.Name;
			goto IL_00ea;
			IL_00ea:
			string string_ = (string)obj;
			Parameter parameter2 = ((Element)textNoteType).get_Parameter(BuiltInParameter.TEXT_FONT);
			object obj2;
			if (parameter2 != null)
			{
				obj2 = parameter2.AsString();
				if (obj2 != null)
				{
					goto IL_010d;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_010d;
			IL_010d:
			string string_2 = (string)obj2;
			string string_3;
			try
			{
				double value = (((Element)textNoteType).get_Parameter(BuiltInParameter.TEXT_SIZE)?.AsDouble() ?? 0.0) * 12.0 * 25.4;
				string_3 = $"{value:F2} mm";
			}
			catch
			{
				string_3 = "?";
			}
			list.Add(new H8CkelTGaMpCkobiei9b(textNoteType.Id, string_, string_3, string_2, textNoteType.Id));
		}
		return list.OrderBy((H8CkelTGaMpCkobiei9b t) => t.Name, StringComparer.OrdinalIgnoreCase);
	}

	private IEnumerable<aq5EZ7TGA5nJKEJrGTUs> FMDbYkEpi6(IEnumerable<ElementId> ienumerable_0)
	{
		Dictionary<int, GraphicsStyle> dictionary = new Dictionary<int, GraphicsStyle>();
		foreach (ElementId item in ienumerable_0)
		{
			foreach (CurveElement item2 in new FilteredElementCollector(gN1bzN74Uf, item).OfClass(typeof(CurveElement)).Cast<CurveElement>())
			{
				if (item2.LineStyle is GraphicsStyle graphicsStyle)
				{
					dictionary[graphicsStyle.Id.bqynAg4Pog4()] = graphicsStyle;
				}
			}
		}
		return dictionary.Values.Select((GraphicsStyle gs) => new aq5EZ7TGA5nJKEJrGTUs(gs.Id, gs.Name, gs.Id)).OrderBy((aq5EZ7TGA5nJKEJrGTUs l) => l.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	private void rwGbdgy6aV(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 18 && e.OriginalSource is CheckBox { Tag: ElementId tag } checkBox)
		{
			checkBox.IsChecked = checkBox.IsChecked != true;
			venvLFmFoN[tag.bqynAg4Pog4()].IsChecked = checkBox.IsChecked;
			e.Handled = true;
		}
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13)
		{
			Close();
		}
	}

	private void Log(string message, params object[] args)
	{
		try
		{
			string value = string.Format(message, args);
			File.AppendAllText(vLtvV50nNO, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {value}{Environment.NewLine}");
		}
		catch
		{
		}
	}


	internal static bool ksaiIdh5FMeAgSpdeAEa()
	{
		return SKEc2yh5AVaUB2QIsraL == null;
	}
}
