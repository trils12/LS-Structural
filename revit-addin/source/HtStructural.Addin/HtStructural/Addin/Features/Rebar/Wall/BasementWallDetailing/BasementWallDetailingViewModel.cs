using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public class BasementWallDetailingViewModel : ObservableObject
{
	private readonly Document Nu1Un87LXUT;

	private object eNoUn5XD7CA;

	private object R8MUnuxEWSN;

	private Canvas HvLUn1SrlMS;

	[CompilerGenerated]
	private ObservableCollection<string> Oe1Un7ho4e4 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> e0wUnO0rArH = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> YWMUnqReEaj = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> SCgUngiIOSv = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<BasementWallDetailModel> HI6Una7cv0W = new ObservableCollection<BasementWallDetailModel>();

	private BasementWallDetailModel yC8UnKR6wuj;

	[CompilerGenerated]
	private readonly ICommand fdUUnErs2Tn;

	[CompilerGenerated]
	private readonly ICommand OKJUn4xPO65;

	[CompilerGenerated]
	private readonly ICommand xsNUnocO158;

	[CompilerGenerated]
	private readonly ICommand no0UnkWSFj4;

	[CompilerGenerated]
	private readonly ICommand GDoUnAWGcrr;

	private List<Rebar> fBpUnFjdUWm = new List<Rebar>();

	private object WryUnYvS33D;

	private bool YshUndIIGkb;

	[CompilerGenerated]
	private Action mWEUnpvprWv;

	private Dictionary<string, Autodesk.Revit.DB.Color> xBSUnteyU6w = new Dictionary<string, Autodesk.Revit.DB.Color>();

	private Random nA8UnzND8cr = new Random();

	internal static object S2DfulwcOx4KWCMFEf4n;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return Oe1Un7ho4e4;
		}
		[CompilerGenerated]
		set
		{
			Oe1Un7ho4e4 = value;
		}
	}

	public ObservableCollection<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return e0wUnO0rArH;
		}
		[CompilerGenerated]
		set
		{
			e0wUnO0rArH = value;
		}
	}

	public ObservableCollection<string> StandardHookTypes
	{
		[CompilerGenerated]
		get
		{
			return YWMUnqReEaj;
		}
		[CompilerGenerated]
		set
		{
			YWMUnqReEaj = value;
		}
	}

	public ObservableCollection<string> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return SCgUngiIOSv;
		}
		[CompilerGenerated]
		set
		{
			SCgUngiIOSv = value;
		}
	}

	public ObservableCollection<BasementWallDetailModel> ConfigList
	{
		[CompilerGenerated]
		get
		{
			return HI6Una7cv0W;
		}
		[CompilerGenerated]
		set
		{
			HI6Una7cv0W = value;
		}
	}

	public BasementWallDetailModel SelectedConfig
	{
		get
		{
			return yC8UnKR6wuj;
		}
		set
		{
			yC8UnKR6wuj = value;
			OnPropertyChanged("SelectedConfig");
			if (value == null)
			{
				return;
			}
			try
			{
				YshUndIIGkb = true;
				BasementWallConfigStorage.lpfsCnKLm8i((BasementWallDetailModel)eNoUn5XD7CA, value);
				if (((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall != null)
				{
					orRUnMXNMPc(((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall, value);
				}
				j4lUnl9sATA(value);
				YshUndIIGkb = false;
				UpdateCanvas();
			}
			catch (Exception)
			{
				YshUndIIGkb = false;
			}
		}
	}

	public BasementWallDetailModel Model
	{
		get
		{
			return (BasementWallDetailModel)eNoUn5XD7CA;
		}
		set
		{
			eNoUn5XD7CA = value;
			OnPropertyChanged("Model");
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return fdUUnErs2Tn;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return OKJUn4xPO65;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return xsNUnocO158;
		}
	}

	public ICommand ApplyPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return no0UnkWSFj4;
		}
	}

	public ICommand CopyConfigToSameSizeCommand
	{
		[CompilerGenerated]
		get
		{
			return GDoUnAWGcrr;
		}
	}

	public event Action On3DSceneNeedsUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = mWEUnpvprWv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mWEUnpvprWv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = mWEUnpvprWv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mWEUnpvprWv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BasementWallDetailingViewModel(Document document_1, BasementWallDetailModel basementWallDetailModel_1)
	{
		Nu1Un87LXUT = document_1;
		eNoUn5XD7CA = basementWallDetailModel_1;
		BasementWallConfigStorage.yJGsLtxZoqf((BasementWallDetailModel)eNoUn5XD7CA);
		u9nUnLVfo6A();
		Yu6UnCG8qSV();
		erlUnneJns8();
		((ObservableObject)eNoUn5XD7CA).PropertyChanged += VOfUnsq4WfV;
		((BasementWallDetailModel)eNoUn5XD7CA).SelectedWalls.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (BasementWallItem newItem in e.NewItems)
				{
					newItem.CopySettingsFrom((BasementWallDetailModel)eNoUn5XD7CA);
					newItem.PropertyChanged += (object? obj, PropertyChangedEventArgs e2) =>
					{
						UpdateCanvas();
					};
				}
			}
			UpdateCanvas();
		};
		foreach (BasementWallItem selectedWall in ((BasementWallDetailModel)eNoUn5XD7CA).SelectedWalls)
		{
			selectedWall.CopySettingsFrom((BasementWallDetailModel)eNoUn5XD7CA);
			selectedWall.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				UpdateCanvas();
			};
		}
		fdUUnErs2Tn = new BeamRelayCommand((object object_5) =>
		{
			DEoUnZ0GEAF();
		});
		OKJUn4xPO65 = new BeamRelayCommand((object object_5) =>
		{
			AtEUnw0YP5P();
		});
		xsNUnocO158 = new BeamRelayCommand((object object_5) =>
		{
			NjcUn6u8hMv();
		});
		no0UnkWSFj4 = new BeamRelayCommand((object object_5) =>
		{
			devUniroReb(object_5);
		});
		GDoUnAWGcrr = new BeamRelayCommand((object object_5) =>
		{
			urNUneokiYo();
		});
		if (((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall != null)
		{
			WryUnYvS33D = ((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall;
			((ObservableObject)WryUnYvS33D).PropertyChanged += LMCUnHOHva6;
		}
	}

	private void erlUnneJns8()
	{
		ConfigList.Clear();
		foreach (BasementWallDetailModel item in BasementWallConfigStorage.JRHsCV88150())
		{
			ConfigList.Add(item);
		}
	}

	private void VOfUnsq4WfV(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CurrentWall")
		{
			if (WryUnYvS33D != null)
			{
				((ObservableObject)WryUnYvS33D).PropertyChanged -= LMCUnHOHva6;
			}
			WryUnYvS33D = ((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall;
			if (WryUnYvS33D != null)
			{
				((ObservableObject)WryUnYvS33D).PropertyChanged += LMCUnHOHva6;
			}
		}
		UpdateCanvas();
	}

	private void LMCUnHOHva6(object sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	public void AyhUnUFa4JF(Canvas canvas_1, Canvas canvas_2 = null)
	{
		R8MUnuxEWSN = canvas_1;
		if (canvas_2 != null)
		{
			HvLUn1SrlMS = canvas_2;
		}
	}

	private void u9nUnLVfo6A()
	{
		BarDiameters.Clear();
		foreach (RebarBarType item2 in (from RebarBarType r in new FilteredElementCollector(Nu1Un87LXUT).OfClass(typeof(RebarBarType))
			orderby r.BarNominalDiameter
			select r).ToList())
		{
			double value = item2.BarNominalDiameter.swCnd3aqcXu();
			string item = $"D{value:F0}";
			if (!BarDiameters.Contains(item))
			{
				BarDiameters.Add(item);
			}
		}
		if (!BarDiameters.Any())
		{
			BarDiameters.Add("D6");
			BarDiameters.Add("D8");
			BarDiameters.Add("D10");
			BarDiameters.Add("D12");
			BarDiameters.Add("D14");
			BarDiameters.Add("D16");
		}
	}

	private void Yu6UnCG8qSV()
	{
		StandardHookTypes.Clear();
		StirrupHookTypes.Clear();
		HookTypes.Clear();
		foreach (RebarHookType item in new FilteredElementCollector(Nu1Un87LXUT).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList())
		{
			HookTypes.Add(item.Name);
			switch (jF8UnhLVWrA(item))
			{
			case RebarStyle.StirrupTie:
				StirrupHookTypes.Add(item.Name);
				break;
			case RebarStyle.Standard:
				StandardHookTypes.Add(item.Name);
				break;
			}
		}
		if (!StandardHookTypes.Any())
		{
			StandardHookTypes.Add("Standard - 90 deg.");
			StandardHookTypes.Add("Standard - 180 deg.");
		}
		if (!StirrupHookTypes.Any())
		{
			StirrupHookTypes.Add("Stirrup/Tie - 135 deg.");
			StirrupHookTypes.Add("Stirrup/Tie - 90 deg.");
		}
		if (!HookTypes.Any())
		{
			HookTypes.Add("Standard - 90 deg.");
			HookTypes.Add("Stirrup/Tie - 135 deg.");
		}
	}

	private void devUniroReb(object object_5)
	{
		if (object_5 is BasementWallDetailModel basementWallDetailModel)
		{
			try
			{
				int value = j4lUnl9sATA(basementWallDetailModel);
				MessageBox.Show($"Đã áp dụng cấu hình '{basementWallDetailModel.ConfigName}' cho {value} vách.", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void urNUneokiYo()
	{
		BasementWallItem gFnZyrrdcTp = Model.CurrentWall;
		if (gFnZyrrdcTp == null)
		{
			MessageBox.Show("Vui lòng chọn một vách trước.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			YshUndIIGkb = true;
			double ReEZyXDaJon = Math.Round(gFnZyrrdcTp.Height, 0);
			double X7dZy0QPw0V = Math.Round(gFnZyrrdcTp.Thickness, 0);
			List<BasementWallItem> list = Model.SelectedWalls.Where((BasementWallItem w) => w != gFnZyrrdcTp && Math.Round(w.Height, 0) == ReEZyXDaJon && Math.Round(w.Thickness, 0) == X7dZy0QPw0V).ToList();
			if (list.Count != 0)
			{
				BasementWallDetailModel basementWallDetailModel = new BasementWallDetailModel();
				vFfUnQlh7kN(basementWallDetailModel, gFnZyrrdcTp);
				basementWallDetailModel.ConfigName = gFnZyrrdcTp.ConfigName;
				foreach (BasementWallItem item in list)
				{
					orRUnMXNMPc(item, basementWallDetailModel);
				}
				YshUndIIGkb = false;
				MessageBox.Show($"Đã sao chép cấu hình sang {list.Count} vách có kích thước {X7dZy0QPw0V}x{ReEZyXDaJon} mm.", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				YshUndIIGkb = false;
				MessageBox.Show($"Không tìm thấy vách nào khác có cùng kích thước ({X7dZy0QPw0V}x{ReEZyXDaJon} mm).", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			YshUndIIGkb = false;
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private int j4lUnl9sATA(BasementWallDetailModel basementWallDetailModel_1)
	{
		if (basementWallDetailModel_1 == null)
		{
			return 0;
		}
		Window window = Application.Current.Windows.OfType<Window>().FirstOrDefault((Window window_0) => window_0.DataContext == this);
		if (window != null)
		{
			DataGrid dataGrid = VisualChildFinder.SeVntXrlrqB<DataGrid>((DependencyObject)(object)window);
			List<BasementWallItem> list = new List<BasementWallItem>();
			if (dataGrid == null || dataGrid.SelectedItems == null || dataGrid.SelectedItems.Count <= 0)
			{
				if (Model.CurrentWall != null)
				{
					list.Add(Model.CurrentWall);
				}
			}
			else
			{
				list = dataGrid.SelectedItems.OfType<BasementWallItem>().ToList();
			}
			if (list.Count != 0)
			{
				YshUndIIGkb = true;
				if (WryUnYvS33D != null)
				{
					((ObservableObject)WryUnYvS33D).PropertyChanged -= LMCUnHOHva6;
				}
				int num = 0;
				foreach (BasementWallItem item in list)
				{
					orRUnMXNMPc(item, basementWallDetailModel_1);
					num++;
				}
				if (WryUnYvS33D != null)
				{
					((ObservableObject)WryUnYvS33D).PropertyChanged += LMCUnHOHva6;
				}
				YshUndIIGkb = false;
				if (Model.CurrentWall != null && list.Contains(Model.CurrentWall))
				{
					try
					{
						UpdateCanvas();
					}
					catch (Exception)
					{
					}
				}
				return num;
			}
			return 0;
		}
		return 0;
	}

	private void orRUnMXNMPc(BasementWallItem basementWallItem_0, BasementWallDetailModel basementWallDetailModel_1)
	{
		if (basementWallItem_0 != null && basementWallDetailModel_1 != null)
		{
			if (!string.IsNullOrEmpty(basementWallDetailModel_1.ConfigName))
			{
				basementWallItem_0.ConfigName = basementWallDetailModel_1.ConfigName;
			}
			if (!string.IsNullOrEmpty(basementWallDetailModel_1.VerticalDiameter))
			{
				basementWallItem_0.VerticalDiameter = basementWallDetailModel_1.VerticalDiameter;
			}
			if (!(basementWallDetailModel_1.VerticalSpacing <= 0.0))
			{
				basementWallItem_0.VerticalSpacing = basementWallDetailModel_1.VerticalSpacing;
			}
			if (!string.IsNullOrEmpty(basementWallDetailModel_1.HorizontalDiameter))
			{
				basementWallItem_0.HorizontalDiameter = basementWallDetailModel_1.HorizontalDiameter;
			}
			if (!(basementWallDetailModel_1.HorizontalSpacing <= 0.0))
			{
				basementWallItem_0.HorizontalSpacing = basementWallDetailModel_1.HorizontalSpacing;
			}
			basementWallItem_0.HasTopHookInner = basementWallDetailModel_1.HasTopHookInner;
			basementWallItem_0.TopHookLengthInner = basementWallDetailModel_1.TopHookLengthInner;
			basementWallItem_0.FlipTopHookInner = basementWallDetailModel_1.FlipTopHookInner;
			basementWallItem_0.HasTopHookOuter = basementWallDetailModel_1.HasTopHookOuter;
			basementWallItem_0.TopHookLengthOuter = basementWallDetailModel_1.TopHookLengthOuter;
			basementWallItem_0.FlipTopHookOuter = basementWallDetailModel_1.FlipTopHookOuter;
			basementWallItem_0.HasBottomHookInner = basementWallDetailModel_1.HasBottomHookInner;
			basementWallItem_0.BottomHookLengthInner = basementWallDetailModel_1.BottomHookLengthInner;
			basementWallItem_0.FlipBottomHookInner = basementWallDetailModel_1.FlipBottomHookInner;
			basementWallItem_0.HasBottomHookOuter = basementWallDetailModel_1.HasBottomHookOuter;
			basementWallItem_0.BottomHookLengthOuter = basementWallDetailModel_1.BottomHookLengthOuter;
			basementWallItem_0.FlipBottomHookOuter = basementWallDetailModel_1.FlipBottomHookOuter;
			basementWallItem_0.HorizontalHookLength = basementWallDetailModel_1.HorizontalHookLength;
			basementWallItem_0.TopOffset = basementWallDetailModel_1.TopOffset;
			basementWallItem_0.BottomOffset = basementWallDetailModel_1.BottomOffset;
			basementWallItem_0.FlipHorizontalLayer = basementWallDetailModel_1.FlipHorizontalLayer;
			basementWallItem_0.HasHorizontalHook = basementWallDetailModel_1.HasHorizontalHook;
			basementWallItem_0.HorizontalHookType = basementWallDetailModel_1.HorizontalHookType;
			basementWallItem_0.HasCLink = basementWallDetailModel_1.HasCLink;
			if (!string.IsNullOrEmpty(basementWallDetailModel_1.CLinkDiameter))
			{
				basementWallItem_0.CLinkDiameter = basementWallDetailModel_1.CLinkDiameter;
			}
			if (basementWallDetailModel_1.CLinkVerticalSpacing > 0.0)
			{
				basementWallItem_0.CLinkVerticalSpacing = basementWallDetailModel_1.CLinkVerticalSpacing;
			}
			if (basementWallDetailModel_1.CLinkHorizontalSpacing > 0.0)
			{
				basementWallItem_0.CLinkHorizontalSpacing = basementWallDetailModel_1.CLinkHorizontalSpacing;
			}
			basementWallItem_0.FlipCLinkHook = basementWallDetailModel_1.FlipCLinkHook;
			if (!string.IsNullOrEmpty(basementWallDetailModel_1.CLinkHookType))
			{
				basementWallItem_0.CLinkHookType = basementWallDetailModel_1.CLinkHookType;
			}
			basementWallItem_0.CLinkStartRow = basementWallDetailModel_1.CLinkStartRow;
			basementWallItem_0.CLinkSkipTopRow = basementWallDetailModel_1.CLinkSkipTopRow;
		}
	}

	public void wP8Un99CNeb(BasementWallItem basementWallItem_0, BasementWallDetailModel basementWallDetailModel_1)
	{
		if (basementWallItem_0 == null || basementWallDetailModel_1 == null)
		{
			return;
		}
		try
		{
			YshUndIIGkb = true;
			orRUnMXNMPc(basementWallItem_0, basementWallDetailModel_1);
			YshUndIIGkb = false;
			if (Model.CurrentWall == basementWallItem_0)
			{
				UpdateCanvas();
			}
		}
		catch (Exception)
		{
			YshUndIIGkb = false;
		}
	}

	public void UpdateCanvas()
	{
		if (YshUndIIGkb)
		{
			return;
		}
		try
		{
			bn3Unxhcuc4();
			mWEUnpvprWv?.Invoke();
		}
		catch (Exception)
		{
		}
	}

	private void bn3Unxhcuc4()
	{
		if (R8MUnuxEWSN == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Clear();
		BasementWallItem currentWall = ((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall;
		if (currentWall == null)
		{
			return;
		}
		if (((FrameworkElement)R8MUnuxEWSN).ActualWidth > 0.0)
		{
			_ = ((FrameworkElement)R8MUnuxEWSN).ActualWidth;
		}
		double num = ((((FrameworkElement)R8MUnuxEWSN).ActualHeight <= 0.0) ? 550.0 : ((FrameworkElement)R8MUnuxEWSN).ActualHeight);
		double thickness = currentWall.Thickness;
		double height = currentWall.Height;
		double length = currentWall.Length;
		double coverLeftRight = ((BasementWallDetailModel)eNoUn5XD7CA).CoverLeftRight;
		double coverTopBottom = ((BasementWallDetailModel)eNoUn5XD7CA).CoverTopBottom;
		double coverStartEnd = ((BasementWallDetailModel)eNoUn5XD7CA).CoverStartEnd;
		double topOffset = currentWall.TopOffset;
		double bottomOffset = currentWall.BottomOffset;
		((BasementWallDetailModel)eNoUn5XD7CA).CalculateAnchorageLength(currentWall.VerticalDiameter);
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 68, 68));
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 158, 11));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 70, 239));
		SolidColorBrush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(248, 250, 252));
		SolidColorBrush brush_2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248));
		SolidColorBrush brush_3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184));
		double num2 = Math.Max(0.0, topOffset);
		double num3 = Math.Max(0.0, bottomOffset);
		double num4 = height - 2.0 * coverTopBottom + topOffset + bottomOffset;
		double num5 = Math.Max(height + num2 + num3, num4);
		double num6 = 16.0;
		double num7 = 65.0;
		double num8 = 45.0;
		double num9 = Math.Max(250.0, num - num7 - num8) / num5 * 0.92;
		double num10 = 1.5;
		double num11 = num9 * num10;
		double num12 = thickness * num11;
		double num13 = height * num9;
		double num14 = topOffset * num9;
		double num15 = bottomOffset * num9;
		double num16 = 70.0;
		double num17 = Math.Max(num14, 0.0) + 35.0;
		double num18 = num7 + num17;
		double num19 = num18 - num14;
		double num20 = num18 + num13 + num15;
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, 45.0, num6, "MẶT CẮT " + currentWall.Mark, 12.5, brush_2, FontWeights.Bold);
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, 45.0, 34.0, $"T={thickness:0} x H={height:0} mm", 10.0, brush_3);
		System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
		{
			Width = num12,
			Height = num13,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Stroke = Brushes.Gray,
			StrokeThickness = 2.0
		};
		Canvas.SetLeft(element, num16);
		Canvas.SetTop(element, num18);
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element);
		double num21 = 2.0;
		double num22 = 3.5;
		double num23 = coverLeftRight * num11;
		double num24;
		double num25;
		double num26;
		double num27;
		if (currentWall.FlipHorizontalLayer)
		{
			num24 = num16 + num23 + num22;
			num25 = num16 + num12 - num23 - num22;
			num26 = num24 + num22 + num21 / 2.0;
			num27 = num25 - num22 - num21 / 2.0;
		}
		else
		{
			num26 = num16 + num23 + num21 / 2.0;
			num27 = num16 + num12 - num23 - num21 / 2.0;
			num24 = num26 + num21 / 2.0 + num22;
			num25 = num27 - num21 / 2.0 - num22;
		}
		System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
		{
			X1 = num26,
			Y1 = num19,
			X2 = num26,
			Y2 = num20,
			Stroke = stroke,
			StrokeThickness = num21
		};
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element2);
		double num28 = currentWall.TopHookLengthInner / ((BasementWallDetailModel)eNoUn5XD7CA).WallHeight * num13 * 1.5;
		double num29 = currentWall.BottomHookLengthInner / ((BasementWallDetailModel)eNoUn5XD7CA).WallHeight * num13 * 1.5;
		double num30 = currentWall.TopHookLengthOuter / ((BasementWallDetailModel)eNoUn5XD7CA).WallHeight * num13 * 1.5;
		double num31 = currentWall.BottomHookLengthOuter / ((BasementWallDetailModel)eNoUn5XD7CA).WallHeight * num13 * 1.5;
		if (currentWall.HasTopHookInner && currentWall.TopHookLengthInner > 1.0)
		{
			double num32 = ((!currentWall.FlipTopHookInner) ? 1 : (-1));
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = num26,
				Y1 = num19,
				X2 = num26 + num28 * num32,
				Y2 = num19,
				Stroke = stroke,
				StrokeThickness = num21
			};
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element3);
		}
		if (currentWall.HasBottomHookInner && currentWall.BottomHookLengthInner > 1.0)
		{
			double num33 = ((!currentWall.FlipBottomHookInner) ? 1 : (-1));
			System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
			{
				X1 = num26,
				Y1 = num20,
				X2 = num26 + num29 * num33,
				Y2 = num20,
				Stroke = stroke,
				StrokeThickness = num21
			};
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element4);
		}
		System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
		{
			X1 = num27,
			Y1 = num19,
			X2 = num27,
			Y2 = num20,
			Stroke = stroke,
			StrokeThickness = num21
		};
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element5);
		if (currentWall.HasTopHookOuter && currentWall.TopHookLengthOuter > 1.0)
		{
			double num34 = (currentWall.FlipTopHookOuter ? 1 : (-1));
			System.Windows.Shapes.Line element6 = new System.Windows.Shapes.Line
			{
				X1 = num27,
				Y1 = num19,
				X2 = num27 + num30 * num34,
				Y2 = num19,
				Stroke = stroke,
				StrokeThickness = num21
			};
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element6);
		}
		if (currentWall.HasBottomHookOuter && currentWall.BottomHookLengthOuter > 1.0)
		{
			double num35 = (currentWall.FlipBottomHookOuter ? 1 : (-1));
			System.Windows.Shapes.Line element7 = new System.Windows.Shapes.Line
			{
				X1 = num27,
				Y1 = num20,
				X2 = num27 + num31 * num35,
				Y2 = num20,
				Stroke = stroke,
				StrokeThickness = num21
			};
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element7);
		}
		double horizontalSpacing = currentWall.HorizontalSpacing;
		if (!(horizontalSpacing <= 50.0))
		{
			double num36 = 50.0;
			double coverTopBottom2 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverTopBottom;
			int num37 = (int)((height - num36 - coverTopBottom2) / horizontalSpacing) + 1;
			if (num37 < 1)
			{
				num37 = 1;
			}
			for (int i = 0; i < num37; i++)
			{
				double num38 = num36 + (double)i * horizontalSpacing;
				double num39 = num18 + num13 - num38 / ((BasementWallDetailModel)eNoUn5XD7CA).WallHeight * num13;
				System.Windows.Shapes.Ellipse element8 = new System.Windows.Shapes.Ellipse
				{
					Width = num22 * 2.0,
					Height = num22 * 2.0,
					Fill = solidColorBrush,
					Stroke = Brushes.Transparent,
					StrokeThickness = 0.0
				};
				Canvas.SetLeft(element8, num24 - num22);
				Canvas.SetTop(element8, num39 - num22);
				((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element8);
				System.Windows.Shapes.Ellipse element9 = new System.Windows.Shapes.Ellipse
				{
					Width = num22 * 2.0,
					Height = num22 * 2.0,
					Fill = solidColorBrush,
					Stroke = Brushes.Transparent,
					StrokeThickness = 0.0
				};
				Canvas.SetLeft(element9, num25 - num22);
				Canvas.SetTop(element9, num39 - num22);
				((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element9);
				if (currentWall.HasCLink)
				{
					int num40 = Math.Max(0, currentWall.CLinkStartRow - 1);
					int num41 = Math.Max(1, (int)Math.Round(currentWall.CLinkVerticalSpacing / horizontalSpacing));
					bool flag = i >= num40 && (i - num40) % num41 == 0;
					if (currentWall.CLinkSkipTopRow && i == num37 - 1)
					{
						flag = false;
					}
					if (flag)
					{
						double double_ = ((!currentWall.FlipCLinkHook) ? (num39 - num22) : (num39 + num22));
						double double_2 = num24 - num22;
						double double_3 = num25 + num22;
						double double_4 = ((!currentWall.FlipCLinkHook) ? 1 : (-1));
						string string_ = currentWall.CLinkHookType ?? "";
						PathGeometry data = ljmUnmkIO61(double_2, double_3, double_, num22, 6.0, string_, double_4);
						Path element10 = new Path
						{
							Data = data,
							Stroke = solidColorBrush2,
							StrokeThickness = 1.75,
							StrokeStartLineCap = PenLineCap.Round,
							StrokeEndLineCap = PenLineCap.Round,
							StrokeLineJoin = PenLineJoin.Round
						};
						((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element10);
					}
				}
			}
		}
		double num42 = num16 - 45.0;
		kVuUncmEt3r((Canvas)R8MUnuxEWSN, num42, num18, num42, num18 + num13, $"{height:F0}");
		if (Math.Abs(topOffset) > 1.0)
		{
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, num42, num19, num42, num18, $"{Math.Abs(topOffset):F0}");
		}
		if (!(Math.Abs(bottomOffset) <= 1.0))
		{
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, num42, num18 + num13, num42, num20, $"{Math.Abs(bottomOffset):F0}");
		}
		double num43 = Math.Min(num18, num19) - 18.0;
		kVuUncmEt3r((Canvas)R8MUnuxEWSN, num16, num43, num16 + num12, num43, $"{((BasementWallDetailModel)eNoUn5XD7CA).WallThickness:F0}", bool_1: true);
		double num44 = Math.Max(165.0, num16 + num12 + 40.0);
		double y = num6;
		double y2 = Math.Max(num - 15.0, num20 + 20.0);
		System.Windows.Shapes.Line element11 = new System.Windows.Shapes.Line
		{
			X1 = num44,
			Y1 = y,
			X2 = num44,
			Y2 = y2,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 4.0 }
		};
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element11);
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, num44 + 25.0, num6, "SHOP BẢN VẼ HÌNH DẠNG THÉP - VÁCH " + currentWall.Mark, 12.5, brush_2, FontWeights.Bold);
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, num44 + 25.0, num6 + 18.0, $"Kích thước: T={thickness:0} x H={height:0} x L={length:0} mm · Lớp bảo vệ c={((BasementWallDetailModel)eNoUn5XD7CA).CommonCover:0}mm", 10.0, brush_3);
		int num45 = (int)((length - 2.0 * coverStartEnd) / currentWall.VerticalSpacing) + 1;
		if (num45 < 1)
		{
			num45 = 1;
		}
		double num46 = ((currentWall.HasTopHookInner && !(currentWall.TopHookLengthInner <= 1.0)) ? currentWall.TopHookLengthInner : 0.0);
		double num47 = ((!currentWall.HasBottomHookInner || currentWall.BottomHookLengthInner <= 1.0) ? 0.0 : currentWall.BottomHookLengthInner);
		double value = num4 + num46 + num47;
		double num48 = ((!currentWall.HasTopHookOuter || currentWall.TopHookLengthOuter <= 1.0) ? 0.0 : currentWall.TopHookLengthOuter);
		double num49 = ((!currentWall.HasBottomHookOuter || currentWall.BottomHookLengthOuter <= 1.0) ? 0.0 : currentWall.BottomHookLengthOuter);
		double value2 = num4 + num48 + num49;
		double num50 = Math.Max(20.0, num46 * num9 * 1.5);
		double num51 = Math.Max(20.0, num48 * num9 * 1.5);
		double num52 = num44 + 45.0;
		if (!(num46 <= 0.0))
		{
			double num53 = ((!currentWall.FlipTopHookInner) ? 1 : (-1));
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = num52,
				Y1 = num19,
				X2 = num52 + num50 * num53,
				Y2 = num19,
				Stroke = stroke,
				StrokeThickness = 2.5
			});
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, Math.Min(num52, num52 + num50 * num53), num19 - 8.0, Math.Max(num52, num52 + num50 * num53), num19 - 8.0, $"{num46:0}", bool_1: true);
		}
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = num52,
			Y1 = num19,
			X2 = num52,
			Y2 = num20,
			Stroke = stroke,
			StrokeThickness = 2.5
		});
		kVuUncmEt3r((Canvas)R8MUnuxEWSN, num52 - 20.0, num19, num52 - 20.0, num20, $"{num4:0}");
		if (!(num47 <= 0.0))
		{
			double num54 = ((!currentWall.FlipBottomHookInner) ? 1 : (-1));
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = num52,
				Y1 = num20,
				X2 = num52 + num50 * num54,
				Y2 = num20,
				Stroke = stroke,
				StrokeThickness = 2.5
			});
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, Math.Min(num52, num52 + num50 * num54), num20 + 10.0, Math.Max(num52, num52 + num50 * num54), num20 + 10.0, $"{num47:0}", bool_1: true);
		}
		string string_2 = $"[1a] Lớp trong: {num45} thanh {currentWall.VerticalDiameter} a{currentWall.VerticalSpacing:0} · L_cắt = {value:0} mm";
		hFsUnNCEwPN((Canvas)R8MUnuxEWSN, num52 + 12.0, num20 - 15.0, string_2, 10.0, brush_, -90.0, FontWeights.Normal);
		double num55 = num52 + 75.0;
		if (!(num48 <= 0.0))
		{
			double num56 = (currentWall.FlipTopHookOuter ? 1 : (-1));
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = num55,
				Y1 = num19,
				X2 = num55 + num51 * num56,
				Y2 = num19,
				Stroke = stroke,
				StrokeThickness = 2.5
			});
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, Math.Min(num55, num55 + num51 * num56), num19 - 8.0, Math.Max(num55, num55 + num51 * num56), num19 - 8.0, $"{num48:0}", bool_1: true);
		}
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = num55,
			Y1 = num19,
			X2 = num55,
			Y2 = num20,
			Stroke = stroke,
			StrokeThickness = 2.5
		});
		if (!(num49 <= 0.0))
		{
			double num57 = (currentWall.FlipBottomHookOuter ? 1 : (-1));
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = num55,
				Y1 = num20,
				X2 = num55 + num51 * num57,
				Y2 = num20,
				Stroke = stroke,
				StrokeThickness = 2.5
			});
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, Math.Min(num55, num55 + num51 * num57), num20 + 10.0, Math.Max(num55, num55 + num51 * num57), num20 + 10.0, $"{num49:0}", bool_1: true);
		}
		string string_3 = $"[1b] Lớp ngoài: {num45} thanh {currentWall.VerticalDiameter} a{currentWall.VerticalSpacing:0} · L_cắt = {value2:0} mm";
		hFsUnNCEwPN((Canvas)R8MUnuxEWSN, num55 + 12.0, num20 - 15.0, string_3, 10.0, brush_, -90.0, FontWeights.Normal);
		double num58 = num55 + 65.0;
		double num59 = num18 + 15.0;
		int num60 = (int)((height - 2.0 * coverTopBottom) / currentWall.HorizontalSpacing) + 1;
		if (num60 < 1)
		{
			num60 = 1;
		}
		int value3 = num60 * 2;
		double num61 = length - 2.0 * coverStartEnd;
		double num62 = ((!currentWall.HasHorizontalHook) ? 0.0 : currentWall.HorizontalHookLength);
		double value4 = num61 + ((!currentWall.HasHorizontalHook) ? 0.0 : (2.0 * num62));
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, num58, num59, "[2] THÉP NGANG (2 LỚP)", 11.5, solidColorBrush, FontWeights.Bold);
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, num58, num59 + 18.0, $"2 x {num60} = {value3} thanh {currentWall.HorizontalDiameter} a{currentWall.HorizontalSpacing:0} · L_cắt = {value4:0} mm", 10.0, brush_);
		double num63 = num58 + 45.0;
		double num64 = 240.0;
		double num65 = num63 + num64;
		double num66 = num59 + 45.0;
		double num67 = 18.0;
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = num63,
			Y1 = num66,
			X2 = num65,
			Y2 = num66,
			Stroke = solidColorBrush,
			StrokeThickness = 2.5
		});
		kVuUncmEt3r((Canvas)R8MUnuxEWSN, num63, num66 + 15.0, num65, num66 + 15.0, $"{num61:0}", bool_1: true);
		if (currentWall.HasHorizontalHook && !(num62 <= 0.0))
		{
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = num63,
				Y1 = num66,
				X2 = num63,
				Y2 = num66 + num67,
				Stroke = solidColorBrush,
				StrokeThickness = 2.5
			});
			((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = num65,
				Y1 = num66,
				X2 = num65,
				Y2 = num66 + num67,
				Stroke = solidColorBrush,
				StrokeThickness = 2.5
			});
			kVuUncmEt3r((Canvas)R8MUnuxEWSN, num63 - 18.0, num66, num63 - 18.0, num66 + num67, $"{num62:0}");
		}
		if (!currentWall.HasCLink)
		{
			return;
		}
		double num68 = num59 + 115.0;
		int num69 = Math.Max(0, currentWall.CLinkStartRow - 1);
		int num70 = Math.Max(1, (int)Math.Round(currentWall.CLinkVerticalSpacing / currentWall.HorizontalSpacing));
		int num71 = 0;
		for (int j = 0; j < num60; j++)
		{
			if (j >= num69 && (j - num69) % num70 == 0 && (!currentWall.CLinkSkipTopRow || j < num60 - 1))
			{
				num71++;
			}
		}
		if (num71 < 1)
		{
			num71 = 1;
		}
		int num72 = (int)((length - 2.0 * coverStartEnd) / currentWall.CLinkHorizontalSpacing) + 1;
		int value5 = Math.Max(1, num71 * num72);
		double num73 = thickness - 2.0 * coverLeftRight;
		double value6 = 80.0;
		double value7 = num73 + 160.0;
		string text = currentWall.CLinkHookType ?? "135°";
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, num58, num68, "[3] ĐAI C CHỐNG PHÌNH (" + text + ")", 11.5, solidColorBrush2, FontWeights.Bold);
		ee3UnjWPv4Q((Canvas)R8MUnuxEWSN, num58, num68 + 18.0, $"{value5} thanh Đai C {currentWall.CLinkDiameter} a{currentWall.CLinkVerticalSpacing:0}x{currentWall.CLinkHorizontalSpacing:0} · L_cắt = {value7:0} mm", 10.0, brush_);
		double num74 = num58 + 45.0;
		double num75 = 130.0;
		double num76 = num74 + num75;
		double num77 = ((!currentWall.FlipCLinkHook) ? 1 : (-1));
		double num78 = ((!currentWall.FlipCLinkHook) ? (num68 + 48.0) : (num68 + 68.0));
		string string_4 = currentWall.CLinkHookType ?? "";
		PathGeometry data2 = ljmUnmkIO61(num74, num76, num78, 8.0, 16.0, string_4, num77);
		Path element12 = new Path
		{
			Data = data2,
			Stroke = solidColorBrush2,
			StrokeThickness = 2.5,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element12);
		SolidColorBrush fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 158, 11));
		double num79 = 5.0;
		double num80 = num78 + 8.0 * num77;
		System.Windows.Shapes.Ellipse element13 = new System.Windows.Shapes.Ellipse
		{
			Width = 10.0,
			Height = 10.0,
			Fill = fill
		};
		Canvas.SetLeft(element13, num74 + 8.0 - num79);
		Canvas.SetTop(element13, num80 - num79);
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element13);
		System.Windows.Shapes.Ellipse element14 = new System.Windows.Shapes.Ellipse
		{
			Width = 10.0,
			Height = 10.0,
			Fill = fill
		};
		Canvas.SetLeft(element14, num76 - 8.0 - num79);
		Canvas.SetTop(element14, num80 - num79);
		((System.Windows.Controls.Panel)R8MUnuxEWSN).Children.Add(element14);
		double num81 = num78 - 15.0 * num77;
		kVuUncmEt3r((Canvas)R8MUnuxEWSN, num74, num81, num76, num81, $"{num73:0}", bool_1: true);
		kVuUncmEt3r((Canvas)R8MUnuxEWSN, num74 - 22.0, Math.Min(num78, num78 + 24.0 * num77), num74 - 22.0, Math.Max(num78, num78 + 24.0 * num77), $"{value6:0}");
	}

	private PathGeometry ljmUnmkIO61(double double_0, double double_1, double double_2, double double_3, double double_4, string string_0, double double_5)
	{
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry pathGeometry = new PathGeometry();
		bool flag = (string_0 ?? "").Contains("180");
		bool flag2 = (string_0 ?? "").Contains("90");
		bool num = !flag && !flag2;
		double num2 = Math.Sqrt(2.0) / 2.0;
		if (num)
		{
			double num3 = double_0 + double_3;
			double num4 = double_2 + double_3 * double_5;
			double num5 = num3 - double_3 * num2;
			double num6 = num4 + double_3 * num2 * double_5;
			double num7 = num5 + double_4 * num2;
			double num8 = num6 + double_4 * num2 * double_5;
			double num9 = double_1 - double_3;
			double num10 = double_2 + double_3 * double_5;
			double num11 = num9 + double_3 * num2;
			double num12 = num10 + double_3 * num2 * double_5;
			double num13 = num11 - double_4 * num2;
			double num14 = num12 + double_4 * num2 * double_5;
			SweepDirection sweepDirection = ((!(double_5 <= 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
			SweepDirection sweepDirection2 = ((!(double_5 <= 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = new Point(num7, num8),
				IsFilled = false
			};
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(num5, num6), isStroked: true));
			pathFigure.Segments.Add(new ArcSegment(new Point(double_0 + double_3, double_2), new Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection, isStroked: true));
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_1 - double_3, double_2), isStroked: true));
			pathFigure.Segments.Add(new ArcSegment(new Point(num11, num12), new Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection2, isStroked: true));
			pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(num13, num14), isStroked: true));
			pathGeometry.Figures.Add(pathFigure);
		}
		else if (!flag2)
		{
			if (flag)
			{
				double num15 = double_0 + double_3 + double_4;
				double num16 = double_2 + 2.0 * double_3 * double_5;
				double num17 = double_0 + double_3;
				double num18 = double_2 + 2.0 * double_3 * double_5;
				double num19 = double_1 - double_3;
				double num20 = double_2 + 2.0 * double_3 * double_5;
				double num21 = double_1 - double_3 - double_4;
				double num22 = double_2 + 2.0 * double_3 * double_5;
				SweepDirection sweepDirection3 = ((!(double_5 <= 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
				PathFigure pathFigure2 = new PathFigure
				{
					StartPoint = new Point(num15, num16),
					IsFilled = false
				};
				pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(new Point(num17, num18), isStroked: true));
				pathFigure2.Segments.Add(new ArcSegment(new Point(double_0 + double_3, double_2), new Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection3, isStroked: true));
				pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_1 - double_3, double_2), isStroked: true));
				pathFigure2.Segments.Add(new ArcSegment(new Point(num19, num20), new Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection3, isStroked: true));
				pathFigure2.Segments.Add(new System.Windows.Media.LineSegment(new Point(num21, num22), isStroked: true));
				pathGeometry.Figures.Add(pathFigure2);
			}
		}
		else
		{
			double num23 = double_2 + (double_3 + double_4) * double_5;
			double num24 = double_2 + double_3 * double_5;
			double num25 = double_2 + double_3 * double_5;
			double num26 = double_2 + (double_3 + double_4) * double_5;
			SweepDirection sweepDirection4 = ((!(double_5 <= 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
			PathFigure pathFigure3 = new PathFigure
			{
				StartPoint = new Point(double_0, num23),
				IsFilled = false
			};
			pathFigure3.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_0, num24), isStroked: true));
			pathFigure3.Segments.Add(new ArcSegment(new Point(double_0 + double_3, double_2), new Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection4, isStroked: true));
			pathFigure3.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_1 - double_3, double_2), isStroked: true));
			pathFigure3.Segments.Add(new ArcSegment(new Point(double_1, num25), new Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection4, isStroked: true));
			pathFigure3.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_1, num26), isStroked: true));
			pathGeometry.Figures.Add(pathFigure3);
		}
		return pathGeometry;
	}

	private void ee3UnjWPv4Q(Canvas canvas_1, double double_0, double double_1, string string_0, double double_2, Brush brush_0, FontWeight? nullable_0 = null)
	{
		TextBlock element = new TextBlock
		{
			Text = string_0,
			FontSize = double_2,
			Foreground = brush_0,
			FontWeight = (nullable_0 ?? FontWeights.Normal)
		};
		Canvas.SetLeft(element, double_0);
		Canvas.SetTop(element, double_1);
		canvas_1.Children.Add(element);
	}

	private void hFsUnNCEwPN(Canvas canvas_1, double double_0, double double_1, string string_0, double double_2, Brush brush_0, double double_3 = -90.0, FontWeight? nullable_0 = null)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		TextBlock element = new TextBlock
		{
			Text = string_0,
			FontSize = double_2,
			Foreground = brush_0,
			FontFamily = new FontFamily("Segoe UI, Arial, sans-serif"),
			FontWeight = (nullable_0 ?? FontWeights.Normal),
			RenderTransform = new RotateTransform(double_3),
			RenderTransformOrigin = new Point(0.0, 0.0)
		};
		Canvas.SetLeft(element, double_0);
		Canvas.SetTop(element, double_1);
		canvas_1.Children.Add(element);
	}

	private void kVuUncmEt3r(Canvas canvas_1, double double_0, double double_1, double double_2, double double_3, string string_0, bool bool_1 = false)
	{
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184));
		SolidColorBrush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(226, 232, 240));
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			Stroke = stroke,
			StrokeThickness = 1.0
		};
		canvas_1.Children.Add(element);
		double num = 4.0;
		if (bool_1)
		{
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = double_0,
				Y1 = double_1 - num,
				X2 = double_0,
				Y2 = double_1 + num,
				Stroke = stroke,
				StrokeThickness = 1.0
			};
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = double_2,
				Y1 = double_3 - num,
				X2 = double_2,
				Y2 = double_3 + num,
				Stroke = stroke,
				StrokeThickness = 1.0
			};
			canvas_1.Children.Add(element2);
			canvas_1.Children.Add(element3);
		}
		else
		{
			System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
			{
				X1 = double_0 - num,
				Y1 = double_1,
				X2 = double_0 + num,
				Y2 = double_1,
				Stroke = stroke,
				StrokeThickness = 1.0
			};
			System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
			{
				X1 = double_2 - num,
				Y1 = double_3,
				X2 = double_2 + num,
				Y2 = double_3,
				Stroke = stroke,
				StrokeThickness = 1.0
			};
			canvas_1.Children.Add(element4);
			canvas_1.Children.Add(element5);
		}
		if (bool_1)
		{
			double double_4 = (double_0 + double_2) / 2.0 - 12.0;
			double double_5 = double_1 + 6.0;
			Jj9UnTflAKh(canvas_1, double_4, double_5, string_0, 10.5, brush_);
		}
		else
		{
			double double_6 = double_0 - 18.0;
			double double_7 = (double_1 + double_3) / 2.0 - 10.0;
			Jj9UnTflAKh(canvas_1, double_6, double_7, string_0, 10.5, brush_, -90.0);
		}
	}

	private void Jj9UnTflAKh(Canvas canvas_1, double double_0, double double_1, string string_0, double double_2, Brush brush_0, double double_3 = 0.0)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_2,
			Foreground = brush_0,
			FontWeight = FontWeights.SemiBold
		};
		if (Math.Abs(double_3) > 0.01)
		{
			textBlock.RenderTransform = new RotateTransform(double_3);
			textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
		}
		Canvas.SetLeft(textBlock, double_0);
		Canvas.SetTop(textBlock, double_1);
		canvas_1.Children.Add(textBlock);
	}

	private void LcRUn3p8PJ1(Canvas canvas_1, double double_0, double double_1, string string_0, double double_2, Brush brush_0, FontWeight? nullable_0 = null, double double_3 = 0.0)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		TextBlock child = new TextBlock
		{
			Text = string_0,
			FontSize = double_2,
			Foreground = brush_0,
			FontWeight = (nullable_0 ?? FontWeights.Normal),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		Border border = new Border
		{
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Padding = new Thickness(4.0, 1.0, 4.0, 1.0),
			CornerRadius = new CornerRadius(3.0),
			Child = child,
			IsHitTestVisible = false,
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(0.5)
		};
		if (Math.Abs(double_3) > 0.01)
		{
			border.RenderTransformOrigin = new Point(0.5, 0.5);
			border.RenderTransform = new RotateTransform(double_3);
		}
		Canvas.SetLeft(border, double_0);
		Canvas.SetTop(border, double_1);
		canvas_1.Children.Add(border);
	}

	private void DEoUnZ0GEAF()
	{
		if (((BasementWallDetailModel)eNoUn5XD7CA).SelectedWalls.Any())
		{
			try
			{
				using (Transaction transaction = new Transaction(Nu1Un87LXUT, "Tạo thép vách hầm (Multi)"))
				{
					transaction.Start();
					fBpUnFjdUWm.Clear();
					foreach (BasementWallItem selectedWall in ((BasementWallDetailModel)eNoUn5XD7CA).SelectedWalls)
					{
						wHeUnPTUxHb(selectedWall);
						v5sUnRHDfh5(selectedWall);
						if (((BasementWallDetailModel)eNoUn5XD7CA).HasCLink)
						{
							UMkUnJ418fb(selectedWall);
						}
						if (((BasementWallDetailModel)eNoUn5XD7CA).CreateReinforcementBars)
						{
							CreateReinforcementBars(selectedWall);
						}
					}
					transaction.Commit();
				}
				MessageBox.Show($"Đã tạo thành công {fBpUnFjdUWm.Count} thanh thép cho {((BasementWallDetailModel)eNoUn5XD7CA).SelectedWalls.Count} vách!", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui lòng chọn ít nhất một vách trong danh sách!", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void wHeUnPTUxHb(BasementWallItem basementWallItem_0)
	{
		if (!(basementWallItem_0.WallElement is Wall wall))
		{
			return;
		}
		if (basementWallItem_0.ElevationGeometry != null && basementWallItem_0.ElevationGeometry.IsProfileEdited)
		{
			new BasementWallRebarCreator(Nu1Un87LXUT, (BasementWallDetailModel)eNoUn5XD7CA, fBpUnFjdUWm).cNhCSEwLBgD(basementWallItem_0, basementWallItem_0.ElevationGeometry);
		}
		else
		{
			if (!(wall.Location is LocationCurve { Curve: var curve }))
			{
				return;
			}
			XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			XYZ orientation = wall.Orientation;
			double num = basementWallItem_0.Length.UkxndTOb2wG();
			double num2 = basementWallItem_0.Height.UkxndTOb2wG();
			double num3 = basementWallItem_0.Thickness.UkxndTOb2wG();
			double num4 = (((BasementWallDetailModel)eNoUn5XD7CA).CoverStartEnd + ((BasementWallDetailModel)eNoUn5XD7CA).StartHorizontalOffset).UkxndTOb2wG();
			double num5 = (((BasementWallDetailModel)eNoUn5XD7CA).CoverStartEnd + ((BasementWallDetailModel)eNoUn5XD7CA).EndHorizontalOffset).UkxndTOb2wG();
			double num6 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverLeftRight.UkxndTOb2wG();
			((BasementWallDetailModel)eNoUn5XD7CA).CoverTopBottom.UkxndTOb2wG();
			double num7 = basementWallItem_0.VerticalSpacing.UkxndTOb2wG();
			RebarBarType rebarBarType = JFnUnBqgUCq(basementWallItem_0.VerticalDiameter);
			if (rebarBarType != null)
			{
				double num8 = h5pUnbwXPNc(wall);
				XYZ endPoint = curve.GetEndPoint(0);
				List<(double, double)> list = new List<(double, double)>();
				if (((BasementWallDetailModel)eNoUn5XD7CA).ExcludeColumnsFromRebar)
				{
					foreach (ColumnIntersection intersectingColumn in basementWallItem_0.IntersectingColumns)
					{
						double num9 = Math.Max(0.0, intersectingColumn.ExclusionStart.UkxndTOb2wG());
						double num10 = Math.Min(num, intersectingColumn.ExclusionEnd.UkxndTOb2wG());
						if (num10 > num9)
						{
							list.Add((num9, num10));
						}
					}
				}
				list = list.OrderBy(((double Start, double End) z) => z.Start).ToList();
				List<(double, double)> list2 = new List<(double, double)>();
				double num11 = num4;
				foreach (var item2 in list)
				{
					if (!(item2.Item1 <= num11))
					{
						list2.Add((num11, item2.Item1));
					}
					num11 = item2.Item2;
				}
				if (!(num11 >= num - num5))
				{
					list2.Add((num11, num - num5));
				}
				if (list2.Count == 0)
				{
					list2.Add((num4, num - num5));
				}
				double num12 = rebarBarType.BarNominalDiameter / 2.0;
				double num13 = 0.0;
				RebarBarType rebarBarType2 = JFnUnBqgUCq(basementWallItem_0.HorizontalDiameter);
				if (rebarBarType2 != null)
				{
					num13 = rebarBarType2.BarNominalDiameter;
				}
				double num14 = num3 / 2.0;
				for (int num15 = 0; num15 < 2; num15++)
				{
					double num16 = (basementWallItem_0.FlipHorizontalLayer ? (num6 + num13 + num12) : (num6 + num12));
					double num17 = ((num15 != 0) ? (num14 - num16) : (0.0 - num14 + num16));
					foreach (var item3 in list2)
					{
						double item = item3.Item1;
						double num18 = item3.Item2 - item;
						if (num18 < num7)
						{
							continue;
						}
						XYZ basisZ = XYZ.BasisZ;
						if (!(Math.Abs(orientation.Z) <= 0.001))
						{
							basisZ = xYZ.CrossProduct(orientation).Normalize();
							if (basisZ.Z < 0.0)
							{
								basisZ = -basisZ;
							}
						}
						double num19 = basementWallItem_0.BottomOffset.UkxndTOb2wG();
						double num20 = basementWallItem_0.TopOffset.UkxndTOb2wG();
						XYZ xYZ2 = new XYZ(endPoint.X + (xYZ * item).X + (orientation * num17).X, endPoint.Y + (xYZ * item).Y + (orientation * num17).Y, 0.0);
						XYZ xYZ3 = xYZ2 + XYZ.BasisZ * (num8 - num19);
						XYZ xYZ4 = xYZ2 + XYZ.BasisZ * (num8 + num2 + num20);
						bool flag = ((num15 == 0) ? basementWallItem_0.HasTopHookInner : basementWallItem_0.HasTopHookOuter);
						double num21 = ((num15 != 0) ? basementWallItem_0.TopHookLengthOuter : basementWallItem_0.TopHookLengthInner).UkxndTOb2wG();
						bool flag2 = ((num15 == 0) ? basementWallItem_0.FlipTopHookInner : basementWallItem_0.FlipTopHookOuter);
						bool flag3 = ((num15 != 0) ? basementWallItem_0.HasBottomHookOuter : basementWallItem_0.HasBottomHookInner);
						double num22 = ((num15 == 0) ? basementWallItem_0.BottomHookLengthInner : basementWallItem_0.BottomHookLengthOuter).UkxndTOb2wG();
						bool flag4 = ((num15 != 0) ? basementWallItem_0.FlipBottomHookOuter : basementWallItem_0.FlipBottomHookInner);
						XYZ xYZ5;
						if (num15 != 0)
						{
							xYZ5 = ((!flag2) ? (-orientation) : orientation);
						}
						else
						{
							xYZ5 = ((!flag2) ? orientation : (-orientation));
						}
						XYZ xYZ6;
						if (num15 != 0)
						{
							xYZ6 = (flag4 ? orientation : (-orientation));
						}
						else
						{
							xYZ6 = (flag4 ? (-orientation) : orientation);
						}
						List<Curve> list3 = new List<Curve>();
						if (flag3 && !(num22 <= 0.003))
						{
							XYZ endpoint = xYZ3 + xYZ6 * num22;
							list3.Add(Autodesk.Revit.DB.Line.CreateBound(endpoint, xYZ3));
						}
						list3.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ3, xYZ4));
						if (flag && num21 > 0.003)
						{
							XYZ endpoint2 = xYZ4 + xYZ5 * num21;
							list3.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ4, endpoint2));
						}
						try
						{
							Rebar rebar = RebarApiCompat.CreateFromCurves(Nu1Un87LXUT, RebarStyle.Standard, rebarBarType, null, null, wall, xYZ, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar != null)
							{
								rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num7, num18, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								fBpUnFjdUWm.Add(rebar);
								fWsUnDYcXFm(rebar, wall, rebarBarType.Name);
							}
						}
						catch (Exception)
						{
						}
					}
				}
			}
			else
			{
				MessageBox.Show("Không tìm thấy loại thép " + basementWallItem_0.VerticalDiameter + "!", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private void v5sUnRHDfh5(BasementWallItem basementWallItem_0)
	{
		if (!(basementWallItem_0.WallElement is Wall wall))
		{
			return;
		}
		if (basementWallItem_0.ElevationGeometry != null && basementWallItem_0.ElevationGeometry.IsProfileEdited)
		{
			new BasementWallRebarCreator(Nu1Un87LXUT, (BasementWallDetailModel)eNoUn5XD7CA, fBpUnFjdUWm).PteCS403dZH(basementWallItem_0, basementWallItem_0.ElevationGeometry);
		}
		else
		{
			if (!(wall.Location is LocationCurve { Curve: var curve }))
			{
				return;
			}
			XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			XYZ xYZ2 = XYZ.BasisZ.CrossProduct(xYZ).Normalize();
			double num = basementWallItem_0.Length.UkxndTOb2wG();
			double num2 = basementWallItem_0.Thickness.UkxndTOb2wG();
			double num3 = (((BasementWallDetailModel)eNoUn5XD7CA).CoverStartEnd + ((BasementWallDetailModel)eNoUn5XD7CA).StartHorizontalOffset).UkxndTOb2wG();
			double num4 = (((BasementWallDetailModel)eNoUn5XD7CA).CoverStartEnd + ((BasementWallDetailModel)eNoUn5XD7CA).EndHorizontalOffset).UkxndTOb2wG();
			double num5 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverLeftRight.UkxndTOb2wG();
			RebarBarType rebarBarType = JFnUnBqgUCq(basementWallItem_0.HorizontalDiameter);
			if (rebarBarType == null)
			{
				return;
			}
			double num6 = 0.0;
			RebarBarType rebarBarType2 = JFnUnBqgUCq(basementWallItem_0.VerticalDiameter);
			if (rebarBarType2 != null)
			{
				num6 = rebarBarType2.BarNominalDiameter;
			}
			double num7 = rebarBarType.BarNominalDiameter / 2.0;
			XYZ endPoint = curve.GetEndPoint(0);
			double num8 = h5pUnbwXPNc(wall);
			RebarHookType rebarHookType = (basementWallItem_0.HasHorizontalHook ? VOFUnGnOMs4(basementWallItem_0.HorizontalHookType ?? ((BasementWallDetailModel)eNoUn5XD7CA).HorizontalHookType ?? ((BasementWallDetailModel)eNoUn5XD7CA).TopHookType, RebarStyle.Standard) : null);
			double num9 = basementWallItem_0.HorizontalSpacing.UkxndTOb2wG();
			double num10 = 50.0.UkxndTOb2wG();
			double num11 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverTopBottom.UkxndTOb2wG();
			int num12 = (int)((basementWallItem_0.Height.UkxndTOb2wG() - num10 - num11) / num9) + 1;
			if (num12 < 1)
			{
				num12 = 1;
			}
			double num13 = num2 / 2.0;
			for (int i = 0; i < 2; i++)
			{
				double num14 = (basementWallItem_0.FlipHorizontalLayer ? (num5 + num7) : (num5 + num6 + num7));
				double num15 = ((i != 0) ? (num13 - num14) : (0.0 - num13 + num14));
				XYZ xYZ3 = new XYZ(endPoint.X, endPoint.Y, 0.0) + xYZ * num3 + xYZ2 * num15 + XYZ.BasisZ * (num8 + num10);
				XYZ xYZ4 = new XYZ(endPoint.X, endPoint.Y, 0.0) + xYZ * (num - num4) + xYZ2 * num15 + XYZ.BasisZ * (num8 + num10);
				if (xYZ3.DistanceTo(xYZ4) < 0.01)
				{
					continue;
				}
				List<Curve> curves = new List<Curve> { Autodesk.Revit.DB.Line.CreateBound(xYZ3, xYZ4) };
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(Nu1Un87LXUT, RebarStyle.Standard, rebarBarType, rebarHookType, rebarHookType, wall, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsNumberWithSpacing(num12, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						fBpUnFjdUWm.Add(rebar);
						fWsUnDYcXFm(rebar, wall, rebarBarType.Name);
					}
				}
				catch
				{
				}
			}
		}
	}

	private void UMkUnJ418fb(BasementWallItem basementWallItem_0)
	{
		if (!(basementWallItem_0.WallElement is Wall wall))
		{
			return;
		}
		if (basementWallItem_0.ElevationGeometry == null || !basementWallItem_0.ElevationGeometry.IsProfileEdited)
		{
			if (!(wall.Location is LocationCurve { Curve: var curve }))
			{
				return;
			}
			XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			XYZ orientation = wall.Orientation;
			double num = basementWallItem_0.Length.UkxndTOb2wG();
			double num2 = basementWallItem_0.Thickness.UkxndTOb2wG();
			double num3 = basementWallItem_0.Height.UkxndTOb2wG();
			double num4 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverLeftRight.UkxndTOb2wG();
			((BasementWallDetailModel)eNoUn5XD7CA).CoverTopBottom.UkxndTOb2wG();
			double num5 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverStartEnd.UkxndTOb2wG();
			RebarBarType rebarBarType = JFnUnBqgUCq(basementWallItem_0.CLinkDiameter);
			if (rebarBarType == null)
			{
				return;
			}
			RebarHookType rebarHookType = VOFUnGnOMs4(basementWallItem_0.CLinkHookType);
			if (rebarHookType == null)
			{
				rebarHookType = VOFUnGnOMs4("Stirrup/Tie - 135 deg.");
			}
			_ = JFnUnBqgUCq(basementWallItem_0.VerticalDiameter)?.BarNominalDiameter;
			RebarBarType rebarBarType2 = JFnUnBqgUCq(basementWallItem_0.HorizontalDiameter);
			if (rebarBarType2 != null)
			{
				_ = rebarBarType2.BarNominalDiameter / 2.0;
			}
			double num6 = basementWallItem_0.CLinkVerticalSpacing.UkxndTOb2wG();
			double num7 = basementWallItem_0.CLinkHorizontalSpacing.UkxndTOb2wG();
			List<(double, double)> list = new List<(double, double)>();
			if (((BasementWallDetailModel)eNoUn5XD7CA).ExcludeColumnsFromRebar)
			{
				foreach (ColumnIntersection intersectingColumn in basementWallItem_0.IntersectingColumns)
				{
					double num8 = Math.Max(0.0, intersectingColumn.ExclusionStart.UkxndTOb2wG());
					double num9 = Math.Min(num, intersectingColumn.ExclusionEnd.UkxndTOb2wG());
					if (num9 > num8)
					{
						list.Add((num8, num9));
					}
				}
			}
			list = list.OrderBy(((double Start, double End) z) => z.Start).ToList();
			XYZ endPoint = curve.GetEndPoint(0);
			double num10 = num2 / 2.0;
			double num11 = basementWallItem_0.HorizontalSpacing.UkxndTOb2wG();
			double num12 = 50.0.UkxndTOb2wG();
			double num13 = ((BasementWallDetailModel)eNoUn5XD7CA).CoverTopBottom.UkxndTOb2wG();
			double num14 = h5pUnbwXPNc(wall);
			int num15 = (int)((num3 - num12 - num13) / num11) + 1;
			if (num15 < 1)
			{
				num15 = 1;
			}
			List<(double, double)> list2 = new List<(double, double)>();
			double num16 = num5;
			foreach (var item in list)
			{
				if (!(item.Item1 <= num16 + 0.05))
				{
					list2.Add((num16, item.Item1));
				}
				num16 = Math.Max(num16, item.Item2);
			}
			if (!(num16 >= num - num5 - 0.05))
			{
				list2.Add((num16, num - num5));
			}
			if (list2.Count == 0 && list.Count == 0)
			{
				list2.Add((num5, num - num5));
			}
			int num17 = Math.Max(0, basementWallItem_0.CLinkStartRow - 1);
			int num18 = Math.Max(1, (int)Math.Round(num6 / num11));
			for (int num19 = 0; num19 < num15; num19++)
			{
				double num20 = num12 + (double)num19 * num11;
				bool flag = num19 >= num17 && (num19 - num17) % num18 == 0;
				if (basementWallItem_0.CLinkSkipTopRow && num19 == num15 - 1)
				{
					flag = false;
				}
				if (!flag)
				{
					continue;
				}
				foreach (var item2 in list2)
				{
					double num21 = item2.Item2 - item2.Item1;
					if (num21 < num7)
					{
						continue;
					}
					XYZ xYZ2 = endPoint + xYZ * item2.Item1;
					XYZ xYZ3 = new XYZ(xYZ2.X, xYZ2.Y, num14 + num20);
					XYZ endpoint = xYZ3 + orientation * (0.0 - num10 + num4);
					XYZ endpoint2 = xYZ3 + orientation * (num10 - num4);
					List<Curve> curves = new List<Curve> { Autodesk.Revit.DB.Line.CreateBound(endpoint, endpoint2) };
					try
					{
						Rebar rebar = RebarApiCompat.CreateFromCurves(Nu1Un87LXUT, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, wall, xYZ, curves, (!basementWallItem_0.FlipCLinkHook) ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left, (!basementWallItem_0.FlipCLinkHook) ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar != null)
						{
							rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num7, num21, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							fBpUnFjdUWm.Add(rebar);
							fWsUnDYcXFm(rebar, wall, rebarBarType.Name);
						}
					}
					catch
					{
					}
				}
			}
		}
		else
		{
			new BasementWallRebarCreator(Nu1Un87LXUT, (BasementWallDetailModel)eNoUn5XD7CA, fBpUnFjdUWm).PjNCSo7jQss(basementWallItem_0, basementWallItem_0.ElevationGeometry);
		}
	}

	private void CreateReinforcementBars(BasementWallItem wallItem)
	{
	}

	private void fWsUnDYcXFm(Rebar rebar_0, Wall wall_0, string string_0)
	{
		try
		{
			string value = ((Element)wall_0).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			if (!string.IsNullOrEmpty(value))
			{
				Parameter parameter = rebar_0.LookupParameter("Partition");
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(value);
				}
			}
		}
		catch
		{
		}
		View3D view3D = Nu1Un87LXUT.ActiveView as View3D;
		if (view3D == null)
		{
			view3D = new FilteredElementCollector(Nu1Un87LXUT).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate && v.Name.Contains("{3D}"));
		}
		if (view3D == null)
		{
			return;
		}
		try
		{
			rebar_0.SetUnobscuredInView(view3D, unobscured: true);
		}
		catch
		{
		}
		if (!xBSUnteyU6w.ContainsKey(string_0))
		{
			byte red = (byte)nA8UnzND8cr.Next(50, 200);
			byte green = (byte)nA8UnzND8cr.Next(50, 200);
			byte blue = (byte)nA8UnzND8cr.Next(50, 200);
			xBSUnteyU6w[string_0] = new Autodesk.Revit.DB.Color(red, green, blue);
		}
		try
		{
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			Autodesk.Revit.DB.Color color = xBSUnteyU6w[string_0];
			FillPatternElement fillPatternElement = new FilteredElementCollector(Nu1Un87LXUT).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fp) => fp.GetFillPattern().IsSolidFill);
			overrideGraphicSettings.SetProjectionLineColor(color);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			}
			view3D.SetElementOverrides(rebar_0.Id, overrideGraphicSettings);
		}
		catch
		{
		}
	}

	private double h5pUnbwXPNc(Wall wall_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				return boundingBoxXYZ.Min.Z;
			}
		}
		catch
		{
		}
		Parameter parameter = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
		Parameter parameter2 = ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
		double num = 0.0;
		if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId && Nu1Un87LXUT.GetElement(parameter.AsElementId()) is Level level)
		{
			num += level.Elevation;
		}
		if (parameter2 != null)
		{
			num += parameter2.AsDouble();
		}
		return num;
	}

	private double a2rUnv3dfEI(Wall wall_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				return boundingBoxXYZ.Max.Z;
			}
		}
		catch
		{
		}
		return (h5pUnbwXPNc(wall_0) + ((Element)wall_0).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble()).GetValueOrDefault();
	}

	private RebarBarType JFnUnBqgUCq(string string_0)
	{
		List<RebarBarType> list = new FilteredElementCollector(Nu1Un87LXUT).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		foreach (RebarBarType item in list)
		{
			double value = item.BarNominalDiameter.swCnd3aqcXu();
			if ($"D{value:F0}" == string_0)
			{
				return item;
			}
		}
		return list.FirstOrDefault();
	}

	private RebarHookType VOFUnGnOMs4(string string_0, RebarStyle? nullable_0 = null)
	{
		List<RebarHookType> source = new FilteredElementCollector(Nu1Un87LXUT).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		if (!string.IsNullOrEmpty(string_0))
		{
			RebarHookType rebarHookType = source.FirstOrDefault((RebarHookType h) => h.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
			if (rebarHookType != null && (!nullable_0.HasValue || jF8UnhLVWrA(rebarHookType) == nullable_0.Value))
			{
				return rebarHookType;
			}
		}
		if (nullable_0.HasValue)
		{
			RebarHookType rebarHookType2 = source.FirstOrDefault((RebarHookType h) => jF8UnhLVWrA(h) == nullable_0.Value);
			if (rebarHookType2 != null)
			{
				return rebarHookType2;
			}
		}
		return source.FirstOrDefault();
	}

	private RebarStyle jF8UnhLVWrA(RebarHookType rebarHookType_0)
	{
		if (rebarHookType_0 == null)
		{
			return RebarStyle.Standard;
		}
		try
		{
			Parameter parameter = ((Element)rebarHookType_0).get_Parameter(BuiltInParameter.REBAR_HOOK_STYLE);
			if (parameter != null)
			{
				return (parameter.AsInteger() == 1) ? RebarStyle.StirrupTie : RebarStyle.Standard;
			}
		}
		catch
		{
		}
		string text = rebarHookType_0.Name ?? "";
		if (text.IndexOf("stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("tie", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("đai", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return RebarStyle.StirrupTie;
		}
		return RebarStyle.Standard;
	}

	private void AtEUnw0YP5P()
	{
		try
		{
			if (((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall != null)
			{
				vFfUnQlh7kN((BasementWallDetailModel)eNoUn5XD7CA, ((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall);
			}
			BasementWallConfigStorage.tiUsLpBYGu2(eNoUn5XD7CA);
			string X3wZy8Yi0Y3 = ((BasementWallDetailModel)eNoUn5XD7CA).ConfigName;
			if (string.IsNullOrEmpty(X3wZy8Yi0Y3))
			{
				X3wZy8Yi0Y3 = "Default";
			}
			BasementWallConfigStorage.DQ5sLzVTEup(X3wZy8Yi0Y3, eNoUn5XD7CA);
			erlUnneJns8();
			SelectedConfig = ConfigList.FirstOrDefault((BasementWallDetailModel c) => c.ConfigName == X3wZy8Yi0Y3);
			if (((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall != null)
			{
				((BasementWallDetailModel)eNoUn5XD7CA).CurrentWall.ConfigName = X3wZy8Yi0Y3;
			}
			MessageBox.Show("Đã lưu cấu hình thiết lập: " + X3wZy8Yi0Y3, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void vFfUnQlh7kN(BasementWallDetailModel basementWallDetailModel_1, BasementWallItem basementWallItem_0)
	{
		if (basementWallItem_0 != null)
		{
			basementWallDetailModel_1.VerticalDiameter = basementWallItem_0.VerticalDiameter;
			basementWallDetailModel_1.VerticalSpacing = basementWallItem_0.VerticalSpacing;
			basementWallDetailModel_1.HorizontalDiameter = basementWallItem_0.HorizontalDiameter;
			basementWallDetailModel_1.HorizontalSpacing = basementWallItem_0.HorizontalSpacing;
			basementWallDetailModel_1.HasTopHookInner = basementWallItem_0.HasTopHookInner;
			basementWallDetailModel_1.TopHookLengthInner = basementWallItem_0.TopHookLengthInner;
			basementWallDetailModel_1.FlipTopHookInner = basementWallItem_0.FlipTopHookInner;
			basementWallDetailModel_1.HasTopHookOuter = basementWallItem_0.HasTopHookOuter;
			basementWallDetailModel_1.TopHookLengthOuter = basementWallItem_0.TopHookLengthOuter;
			basementWallDetailModel_1.FlipTopHookOuter = basementWallItem_0.FlipTopHookOuter;
			basementWallDetailModel_1.HasBottomHookInner = basementWallItem_0.HasBottomHookInner;
			basementWallDetailModel_1.BottomHookLengthInner = basementWallItem_0.BottomHookLengthInner;
			basementWallDetailModel_1.FlipBottomHookInner = basementWallItem_0.FlipBottomHookInner;
			basementWallDetailModel_1.HasBottomHookOuter = basementWallItem_0.HasBottomHookOuter;
			basementWallDetailModel_1.BottomHookLengthOuter = basementWallItem_0.BottomHookLengthOuter;
			basementWallDetailModel_1.FlipBottomHookOuter = basementWallItem_0.FlipBottomHookOuter;
			basementWallDetailModel_1.HorizontalHookLength = basementWallItem_0.HorizontalHookLength;
			basementWallDetailModel_1.TopOffset = basementWallItem_0.TopOffset;
			basementWallDetailModel_1.BottomOffset = basementWallItem_0.BottomOffset;
			basementWallDetailModel_1.FlipHorizontalLayer = basementWallItem_0.FlipHorizontalLayer;
			basementWallDetailModel_1.HasHorizontalHook = basementWallItem_0.HasHorizontalHook;
			basementWallDetailModel_1.HorizontalHookType = basementWallItem_0.HorizontalHookType;
			basementWallDetailModel_1.HasCLink = basementWallItem_0.HasCLink;
			basementWallDetailModel_1.CLinkDiameter = basementWallItem_0.CLinkDiameter;
			basementWallDetailModel_1.CLinkVerticalSpacing = basementWallItem_0.CLinkVerticalSpacing;
			basementWallDetailModel_1.CLinkHorizontalSpacing = basementWallItem_0.CLinkHorizontalSpacing;
			basementWallDetailModel_1.CLinkHookType = basementWallItem_0.CLinkHookType;
			basementWallDetailModel_1.FlipCLinkHook = basementWallItem_0.FlipCLinkHook;
			basementWallDetailModel_1.CLinkStartRow = basementWallItem_0.CLinkStartRow;
			basementWallDetailModel_1.CLinkSkipTopRow = basementWallItem_0.CLinkSkipTopRow;
		}
	}

	private void NjcUn6u8hMv()
	{
		if (SelectedConfig != null)
		{
			try
			{
				BasementWallConfigStorage.oZTsCsqX3Og(SelectedConfig.ConfigName);
				erlUnneJns8();
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	[CompilerGenerated]
	private void VB9UnroZJAK(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (BasementWallItem newItem in e.NewItems)
			{
				newItem.CopySettingsFrom((BasementWallDetailModel)eNoUn5XD7CA);
				newItem.PropertyChanged += (object? obj, PropertyChangedEventArgs e2) =>
				{
					UpdateCanvas();
				};
			}
		}
		UpdateCanvas();
	}

	[CompilerGenerated]
	private void d1HUnXu0yTj(object? sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	[CompilerGenerated]
	private void HTPUn0vsRnk(object? sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	[CompilerGenerated]
	private void l1qUn2tFifF(object object_5)
	{
		DEoUnZ0GEAF();
	}

	[CompilerGenerated]
	private void QtVUnfFxCIZ(object object_5)
	{
		AtEUnw0YP5P();
	}

	[CompilerGenerated]
	private void LgPUnIKBVKX(object object_5)
	{
		NjcUn6u8hMv();
	}

	[CompilerGenerated]
	private void zShUnyFbCwx(object object_5)
	{
		devUniroReb(object_5);
	}

	[CompilerGenerated]
	private void K2GUnSWhs0F(object object_5)
	{
		urNUneokiYo();
	}

	[CompilerGenerated]
	private bool RgcUnWEpwRJ(Window window_0)
	{
		return window_0.DataContext == this;
	}

	internal static bool mjxA42wcqx7TdTY1LeKS()
	{
		return S2DfulwcOx4KWCMFEf4n == null;
	}
}
