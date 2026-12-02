using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.UI.Themes;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

using Geometry = System.Windows.Media.Geometry;

public class HtDialogShell : BaseWindow
{
	private static ResourceDictionary? sHSmyixehY;

	private static readonly object yMNmS07lgL;

	private readonly ContentControl HqGmWFM9EV;

	private readonly StatusFooter ONcm8uF9ms;

	private readonly TextBlock Ycgm5Y9vgl;

	private readonly ContentPresenter lkdmue8ip0;

	private readonly object Cufm1CJ4hH;

	private readonly object i8Gm7Djrc6;

	private ListBox? uWomOP0x8T;

	private ListCollectionView? dGgmq5YImx;

	public static readonly DependencyProperty pLnmgviM3t;

	public static readonly DependencyProperty NebmaE3gOL;

	public static readonly DependencyProperty Sq0mK0IYB8;

	public static readonly DependencyProperty ANVmEovKWR;

	public static readonly DependencyProperty WMAm4BKij2;

	public static readonly DependencyProperty aiwmowcxQR;

	public static readonly DependencyProperty pljmkaCbrQ;

	public static readonly DependencyProperty aLkmAlX0EG;

	public static readonly DependencyProperty pE2mFFEEQw;

	public static readonly DependencyProperty HIXmYgeZJ2;

	public static readonly DependencyProperty VaxmdBWpRC;

	public static readonly DependencyProperty NtRmpBH6c3;

	public static readonly DependencyProperty O0xmtmBJZy;

	public static readonly DependencyProperty JLKmz223xJ;

	public static readonly DependencyProperty fI8jV6coEA;

	public static readonly DependencyProperty OSgjn379SX;

	public static readonly DependencyProperty oExjs52qti;

	public static readonly DependencyProperty TvSjHqFFKi;

	public static readonly DependencyProperty e3RjUr9bOC;

	public static readonly DependencyProperty TEojL7M7rG;

	public static readonly DependencyProperty ON0jCgY1lD;

	public static readonly DependencyProperty oLQji1ZRoN;

	public static readonly DependencyProperty QHKjeb88St;

	[CompilerGenerated]
	private Func<object, string>? T5yjlKto2b;

	[CompilerGenerated]
	private EventHandler<DialogApplyEventArgs>? GqljMpdPTo;

	private static object ovBXxahSMwVNREV6ba67;

	public static ResourceDictionary SharedTheme
	{
		get
		{
			if (sHSmyixehY == null)
			{
				lock (yMNmS07lgL)
				{
					if (sHSmyixehY == null)
					{
						string text = typeof(HtDialogShell).Assembly.GetName().Name ?? "LSTool";
						try
						{
							sHSmyixehY = new CadDialog();
						}
						catch (Exception)
						{
							sHSmyixehY = (ResourceDictionary)Application.LoadComponent(new Uri("/" + text + ";component/htstructural/addin/ui/themes/caddialog.xaml", UriKind.Relative));
						}
						return sHSmyixehY;
					}
					return sHSmyixehY;
				}
			}
			return sHSmyixehY;
		}
	}

	public string DialogTitle
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(pLnmgviM3t);
		}
		set
		{
			((DependencyObject)this).SetValue(pLnmgviM3t, (object)value);
		}
	}

	public string? StandardText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(NebmaE3gOL);
		}
		set
		{
			((DependencyObject)this).SetValue(NebmaE3gOL, (object)value);
		}
	}

	public Geometry? TitleIcon
	{
		get
		{
			return (Geometry)((DependencyObject)this).GetValue(Sq0mK0IYB8);
		}
		set
		{
			((DependencyObject)this).SetValue(Sq0mK0IYB8, (object)value);
		}
	}

	public string ListHeader
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ANVmEovKWR);
		}
		set
		{
			((DependencyObject)this).SetValue(ANVmEovKWR, (object)value);
		}
	}

	public IEnumerable? ItemsSource
	{
		get
		{
			return (IEnumerable)((DependencyObject)this).GetValue(WMAm4BKij2);
		}
		set
		{
			((DependencyObject)this).SetValue(WMAm4BKij2, (object)value);
		}
	}

	public object? SelectedItem
	{
		get
		{
			return ((DependencyObject)this).GetValue(aiwmowcxQR);
		}
		set
		{
			((DependencyObject)this).SetValue(aiwmowcxQR, value);
		}
	}

	public DataTemplate? ItemTemplate
	{
		get
		{
			return (DataTemplate)((DependencyObject)this).GetValue(pljmkaCbrQ);
		}
		set
		{
			((DependencyObject)this).SetValue(pljmkaCbrQ, (object)value);
		}
	}

	public string? GroupPropertyName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(aLkmAlX0EG);
		}
		set
		{
			((DependencyObject)this).SetValue(aLkmAlX0EG, (object)value);
		}
	}

	public string SearchText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(pE2mFFEEQw);
		}
		set
		{
			((DependencyObject)this).SetValue(pE2mFFEEQw, (object)value);
		}
	}

	public object? FormContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(HIXmYgeZJ2);
		}
		set
		{
			((DependencyObject)this).SetValue(HIXmYgeZJ2, value);
		}
	}

	public object? InfoContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(VaxmdBWpRC);
		}
		set
		{
			((DependencyObject)this).SetValue(VaxmdBWpRC, value);
		}
	}

	public object? FooterLeftContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(NtRmpBH6c3);
		}
		set
		{
			((DependencyObject)this).SetValue(NtRmpBH6c3, value);
		}
	}

	public string? UnitsText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(O0xmtmBJZy);
		}
		set
		{
			((DependencyObject)this).SetValue(O0xmtmBJZy, (object)value);
		}
	}

	public ICommand? AddCommand
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(JLKmz223xJ);
		}
		set
		{
			((DependencyObject)this).SetValue(JLKmz223xJ, (object)value);
		}
	}

	public ICommand? DuplicateCommand
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(fI8jV6coEA);
		}
		set
		{
			((DependencyObject)this).SetValue(fI8jV6coEA, (object)value);
		}
	}

	public ICommand? DeleteCommand
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(OSgjn379SX);
		}
		set
		{
			((DependencyObject)this).SetValue(OSgjn379SX, (object)value);
		}
	}

	public ICommand? ExtraActionCommand
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(oExjs52qti);
		}
		set
		{
			((DependencyObject)this).SetValue(oExjs52qti, (object)value);
		}
	}

	public string? ExtraActionText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TvSjHqFFKi);
		}
		set
		{
			((DependencyObject)this).SetValue(TvSjHqFFKi, (object)value);
		}
	}

	public ICommand? HelpCommand
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(e3RjUr9bOC);
		}
		set
		{
			((DependencyObject)this).SetValue(e3RjUr9bOC, (object)value);
		}
	}

	public bool ShowList
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(TEojL7M7rG);
		}
		set
		{
			((DependencyObject)this).SetValue(TEojL7M7rG, (object)value);
		}
	}

	public bool ShowListActions
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ON0jCgY1lD);
		}
		set
		{
			((DependencyObject)this).SetValue(ON0jCgY1lD, (object)value);
		}
	}

	public bool ShowApply
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(oLQji1ZRoN);
		}
		set
		{
			((DependencyObject)this).SetValue(oLQji1ZRoN, (object)value);
		}
	}

	public string OkText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(QHKjeb88St);
		}
		set
		{
			((DependencyObject)this).SetValue(QHKjeb88St, (object)value);
		}
	}

	public Func<object, string>? SearchSelector
	{
		[CompilerGenerated]
		get
		{
			return T5yjlKto2b;
		}
		[CompilerGenerated]
		set
		{
			T5yjlKto2b = value;
		}
	}

	public event EventHandler<DialogApplyEventArgs>? Applying
	{
		[CompilerGenerated]
		add
		{
			EventHandler<DialogApplyEventArgs> eventHandler = GqljMpdPTo;
			EventHandler<DialogApplyEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DialogApplyEventArgs> value2 = (EventHandler<DialogApplyEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref GqljMpdPTo, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<DialogApplyEventArgs> eventHandler = GqljMpdPTo;
			EventHandler<DialogApplyEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DialogApplyEventArgs> value2 = (EventHandler<DialogApplyEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref GqljMpdPTo, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public HtDialogShell()
	{
		Resources.MergedDictionaries.Add(SharedTheme);
		Width = 1000.0;
		Height = 660.0;
		MinWidth = 720.0;
		MinHeight = 480.0;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		FontFamily = new FontFamily("Segoe UI");
		FontSize = 12.0;
		SetResourceReference(Control.ForegroundProperty, "Cad.Text");
		UseLayoutRounding = true;
		TextOptions.SetTextFormattingMode((DependencyObject)(object)this, (TextFormattingMode)1);
		HqGmWFM9EV = new ContentControl
		{
			Focusable = false,
			IsTabStop = false
		};
		HqGmWFM9EV.SetResourceReference(Control.TemplateProperty, "Cad.DialogShellTemplate");
		HqGmWFM9EV.Loaded += KjLmJYir2i;
		Ycgm5Y9vgl = new TextBlock
		{
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
		};
		Ycgm5Y9vgl.SetResourceReference(TextBlock.ForegroundProperty, "Cad.Text.Muted");
		lkdmue8ip0 = new ContentPresenter
		{
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
		};
		Button button = oKrmZHEgED("Hủy", "Cad.Button.Footer", () =>
		{
			eBGmvjbJC3(bool_1: false);
		});
		Cufm1CJ4hH = oKrmZHEgED("Áp dụng", "Cad.Button.Footer", () =>
		{
			junmbk9anb(bool_1: false);
		});
		Button button2 = (Button)(i8Gm7Djrc6 = oKrmZHEgED("OK", "Cad.Button.Primary", () =>
		{
			junmbk9anb(bool_1: true);
		}));
		button2.ToolTip = "Enter";
		button.ToolTip = "Esc";
		UniformGrid uniformGrid = new UniformGrid
		{
			Rows = 1,
			Columns = 3
		};
		button.Margin = new Thickness(0.0, 0.0, 4.0, 0.0);
		((FrameworkElement)Cufm1CJ4hH).Margin = new Thickness(2.0, 0.0, 2.0, 0.0);
		button2.Margin = new Thickness(4.0, 0.0, 0.0, 0.0);
		uniformGrid.Children.Add(button);
		uniformGrid.Children.Add((UIElement)Cufm1CJ4hH);
		uniformGrid.Children.Add(button2);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 4.0, 0.0, 4.0)
		};
		stackPanel.Children.Add(lkdmue8ip0);
		stackPanel.Children.Add(Ycgm5Y9vgl);
		stackPanel.Children.Add(uniformGrid);
		ONcm8uF9ms = new StatusFooter
		{
			StatusText = "Sẵn sàng",
			StatusType = StatusLevel.Info,
			FooterContent = stackPanel
		};
		DockPanel.SetDock(ONcm8uF9ms, Dock.Bottom);
		DockPanel dockPanel = new DockPanel
		{
			LastChildFill = true
		};
		dockPanel.SetResourceReference(Panel.BackgroundProperty, "Cad.Bg.Dialog");
		dockPanel.Children.Add(ONcm8uF9ms);
		dockPanel.Children.Add(HqGmWFM9EV);
		Content = dockPanel;
		PreviewKeyDown += AYZmGQgmJZ;
	}

	private Button oKrmZHEgED(string string_0, string string_1, Action action_1)
	{
		Button button = new Button();
		button.Content = string_0;
		button.SetResourceReference(FrameworkElement.StyleProperty, string_1);
		button.MinWidth = 84.0;
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			action_1();
		};
		return button;
	}

	public void Q11mPBUgT8(string string_0, StatusLevel statusLevel_0 = StatusLevel.Info)
	{
		ONcm8uF9ms.StatusText = string_0;
		ONcm8uF9ms.StatusType = statusLevel_0;
	}

	private void HGqmRea1if()
	{
		string text = StandardText ?? string.Empty;
		Title = ((!string.IsNullOrWhiteSpace(text)) ? (DialogTitle + "  —  " + text.TrimStart('—', ' ')) : DialogTitle);
	}

	private void KjLmJYir2i(object sender, RoutedEventArgs e)
	{
		if (uWomOP0x8T != null)
		{
			return;
		}
		HqGmWFM9EV.ApplyTemplate();
		uWomOP0x8T = HqGmWFM9EV.Template?.FindName("PART_List", HqGmWFM9EV) as ListBox;
		if (uWomOP0x8T == null)
		{
			return;
		}
		if (TryFindResource("Cad.GroupHeaderTemplate") is DataTemplate headerTemplate)
		{
			uWomOP0x8T.GroupStyle.Add(new GroupStyle
			{
				HeaderTemplate = headerTemplate
			});
		}
		uWomOP0x8T.ItemsSource = dGgmq5YImx;
		uWomOP0x8T.SelectionChanged += (object obj, SelectionChangedEventArgs e2) =>
		{
			if (uWomOP0x8T.SelectedItem != null)
			{
				uWomOP0x8T.ScrollIntoView(uWomOP0x8T.SelectedItem);
			}
		};
		if (SelectedItem != null)
		{
			uWomOP0x8T.ScrollIntoView(SelectedItem);
		}
	}

	public bool? z6kmDwBupQ(Window? window_0)
	{
		if (window_0 == null || !window_0.IsLoaded)
		{
			WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		else
		{
			Owner = window_0;
		}
		return ShowDialog();
	}

	protected bool junmbk9anb(bool bool_1)
	{
		ES1mBcsSPd();
		DialogApplyEventArgs dialogApplyEventArgs2 = new DialogApplyEventArgs(bool_1);
		srwhBvUMM5D(dialogApplyEventArgs2);
		if (!dialogApplyEventArgs2.Cancel)
		{
			Q11mPBUgT8(bool_1 ? "Đã áp dụng." : "Đã áp dụng vào mô hình.", StatusLevel.Success);
			if (bool_1)
			{
				eBGmvjbJC3(bool_1: true);
			}
			return true;
		}
		Q11mPBUgT8(string.IsNullOrEmpty(dialogApplyEventArgs2.ErrorMessage) ? "Dữ liệu chưa hợp lệ." : dialogApplyEventArgs2.ErrorMessage, StatusLevel.Error);
		return false;
	}

	protected virtual void srwhBvUMM5D(DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		GqljMpdPTo?.Invoke(this, dialogApplyEventArgs_0);
	}

	protected void eBGmvjbJC3(bool bool_1)
	{
		try
		{
			DialogResult = bool_1;
		}
		catch (InvalidOperationException)
		{
			Close();
		}
	}

	private static void ES1mBcsSPd()
	{
		if (Keyboard.FocusedElement is TextBox textBox)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
		}
	}

	private void AYZmGQgmJZ(object sender, KeyEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Invalid comparison between Unknown and I4
		IInputElement focusedElement = Keyboard.FocusedElement;
		DependencyObject val = (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		if ((int)e.Key != 13)
		{
			if ((int)e.Key != 6 || (int)Keyboard.Modifiers != 0)
			{
				if ((int)e.Key != 47 || (int)Keyboard.Modifiers != 2)
				{
					if ((int)e.Key != 32 || uWomOP0x8T == null || !uWomOP0x8T.IsKeyboardFocusWithin)
					{
						if ((int)e.Key == 90 && HelpCommand != null)
						{
							AVemhyYHuS(HelpCommand);
							e.Handled = true;
						}
					}
					else
					{
						AVemhyYHuS(DeleteCommand);
						e.Handled = true;
					}
				}
				else
				{
					AVemhyYHuS(DuplicateCommand);
					e.Handled = true;
				}
			}
			else if (!(val is TextBox { AcceptsReturn: not false }) && !(val is ButtonBase) && !(val is ComboBox) && !(val is ComboBoxItem) && UlomwDijIx<DataGrid>(val) == null)
			{
				junmbk9anb(bool_1: true);
				e.Handled = true;
			}
		}
		else if (!(val is ComboBoxItem) && !(val is ComboBox { IsDropDownOpen: not false }))
		{
			DataGrid dataGrid = UlomwDijIx<DataGrid>(val);
			if (dataGrid == null || !IsEditing(dataGrid))
			{
				eBGmvjbJC3(bool_1: false);
				e.Handled = true;
			}
		}
	}

	private static bool IsEditing(DataGrid g)
	{
		if (g.CurrentCell.Column == null || g.CurrentCell.Item == null || !(g.CurrentCell.Column.GetCellContent(g.CurrentCell.Item)?.Parent is DataGridCell dataGridCell))
		{
			return false;
		}
		return dataGridCell.IsEditing;
	}

	private static void AVemhyYHuS(ICommand? icommand_0)
	{
		if (icommand_0 != null && icommand_0.CanExecute(null))
		{
			icommand_0.Execute(null);
		}
	}

	private static T? UlomwDijIx<T>(DependencyObject? d) where T : DependencyObject
	{
		while (d != null)
		{
			T val = (T)(object)((d is T) ? d : null);
			if (val == null)
			{
				d = ((!(d is Visual) && !(d is Visual3D)) ? LogicalTreeHelper.GetParent(d) : VisualTreeHelper.GetParent(d));
				continue;
			}
			return val;
		}
		return default;
	}

	private void lgMm6AAdET()
	{
		IEnumerable itemsSource = ItemsSource;
		if (itemsSource == null)
		{
			dGgmq5YImx = null;
		}
		else
		{
			IList list = (itemsSource as IList) ?? itemsSource.Cast<object>().ToList();
			dGgmq5YImx = new ListCollectionView(list)
			{
				Filter = YOdmrm17C2
			};
			string groupPropertyName = GroupPropertyName;
			if (!string.IsNullOrEmpty(groupPropertyName))
			{
				dGgmq5YImx.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription(groupPropertyName));
				dGgmq5YImx.IsLiveGrouping = true;
				dGgmq5YImx.LiveGroupingProperties.Add(groupPropertyName);
			}
		}
		if (uWomOP0x8T != null)
		{
			uWomOP0x8T.ItemsSource = dGgmq5YImx;
		}
	}

	private bool YOdmrm17C2(object object_5)
	{
		string text = (SearchText ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			return true;
		}
		Func<object, string>? searchSelector = SearchSelector;
		object obj;
		if (searchSelector != null)
		{
			obj = searchSelector(object_5);
			if (obj != null)
			{
				goto IL_004d;
			}
		}
		else
		{
			obj = null;
		}
		if (object_5 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_5.ToString();
			if (obj != null)
			{
				goto IL_004d;
			}
		}
		obj = string.Empty;
		goto IL_004d;
		IL_004d:
		string source = (string)obj;
		return CultureInfo.InvariantCulture.CompareInfo.IndexOf(source, text, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
	}

	private void KwhmXNiXLs()
	{
		if (uWomOP0x8T != null && SelectedItem != null)
		{
			uWomOP0x8T.ScrollIntoView(SelectedItem);
		}
	}

	static HtDialogShell()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected Obj, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected Obj, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected Obj, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected Obj, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected Obj, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected Obj, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected Obj, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected Obj, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected Obj, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Expected Obj, but got Unknown
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Expected Obj, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected Obj, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected Obj, but got Unknown
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Expected Obj, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected Obj, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Expected Obj, but got Unknown
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Expected Obj, but got Unknown
		yMNmS07lgL = new object();
		pLnmgviM3t = DependencyProperty.Register("DialogTitle", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).HGqmRea1if();
		})));
		NebmaE3gOL = DependencyProperty.Register("StandardText", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).HGqmRea1if();
		})));
		Sq0mK0IYB8 = DependencyProperty.Register("TitleIcon", typeof(Geometry), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		ANVmEovKWR = DependencyProperty.Register("ListHeader", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)"ĐÃ ĐỊNH NGHĨA"));
		WMAm4BKij2 = DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(HtDialogShell), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).lgMm6AAdET();
		})));
		aiwmowcxQR = DependencyProperty.Register("SelectedItem", typeof(object), typeof(HtDialogShell), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).KwhmXNiXLs();
		}));
		pljmkaCbrQ = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		aLkmAlX0EG = DependencyProperty.Register("GroupPropertyName", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).lgMm6AAdET();
		})));
		pE2mFFEEQw = DependencyProperty.Register("SearchText", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).dGgmq5YImx?.Refresh();
		})));
		HIXmYgeZJ2 = DependencyProperty.Register("FormContent", typeof(object), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		VaxmdBWpRC = DependencyProperty.Register("InfoContent", typeof(object), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		NtRmpBH6c3 = DependencyProperty.Register("FooterLeftContent", typeof(object), typeof(HtDialogShell), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtDialogShell)(object)d).lkdmue8ip0.Content = e.NewValue;
		})));
		O0xmtmBJZy = DependencyProperty.Register("UnitsText", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			HtDialogShell htDialogShell2 = (HtDialogShell)(object)d;
			string text = e.NewValue as string;
			htDialogShell2.Ycgm5Y9vgl.Text = (string.IsNullOrEmpty(text) ? string.Empty : ("Đơn vị: " + text));
			htDialogShell2.Ycgm5Y9vgl.Visibility = (string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible);
		})));
		JLKmz223xJ = DependencyProperty.Register("AddCommand", typeof(ICommand), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		fI8jV6coEA = DependencyProperty.Register("DuplicateCommand", typeof(ICommand), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		OSgjn379SX = DependencyProperty.Register("DeleteCommand", typeof(ICommand), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		oExjs52qti = DependencyProperty.Register("ExtraActionCommand", typeof(ICommand), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		TvSjHqFFKi = DependencyProperty.Register("ExtraActionText", typeof(string), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		e3RjUr9bOC = DependencyProperty.Register("HelpCommand", typeof(ICommand), typeof(HtDialogShell), new PropertyMetadata((PropertyChangedCallback)null));
		TEojL7M7rG = DependencyProperty.Register("ShowList", typeof(bool), typeof(HtDialogShell), new PropertyMetadata((object)true));
		ON0jCgY1lD = DependencyProperty.Register("ShowListActions", typeof(bool), typeof(HtDialogShell), new PropertyMetadata((object)true));
		oLQji1ZRoN = DependencyProperty.Register("ShowApply", typeof(bool), typeof(HtDialogShell), new PropertyMetadata((object)true, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((UIElement)((HtDialogShell)(object)d).Cufm1CJ4hH).Visibility = ((!(bool)e.NewValue) ? Visibility.Hidden : Visibility.Visible);
		})));
		QHKjeb88St = DependencyProperty.Register("OkText", typeof(string), typeof(HtDialogShell), new PropertyMetadata((object)"OK", (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((ContentControl)((HtDialogShell)(object)d).i8Gm7Djrc6).Content = (e.NewValue as string) ?? "OK";
		})));
	}

	[CompilerGenerated]
	private void pRGm0eahm5()
	{
		eBGmvjbJC3(bool_1: false);
	}

	[CompilerGenerated]
	private void uM7m2TxZ1q()
	{
		junmbk9anb(bool_1: false);
	}

	[CompilerGenerated]
	private void CPjmfpvTNm()
	{
		junmbk9anb(bool_1: true);
	}

	[CompilerGenerated]
	private void mmOmIBn6Ft(object sender, SelectionChangedEventArgs e)
	{
		if (uWomOP0x8T.SelectedItem != null)
		{
			uWomOP0x8T.ScrollIntoView(uWomOP0x8T.SelectedItem);
		}
	}

	internal static bool gl0HLyhS9yI4bk48W835()
	{
		return ovBXxahSMwVNREV6ba67 == null;
	}
}
