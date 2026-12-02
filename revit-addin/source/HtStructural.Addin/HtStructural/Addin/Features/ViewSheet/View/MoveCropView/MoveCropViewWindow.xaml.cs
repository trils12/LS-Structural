using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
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

namespace HtStructural.Addin.Features.ViewSheet.View.MoveCropView;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public partial class MoveCropViewWindow : BaseWindow, IComponentConnector
{
	private sealed class mQDls4T4vw7Oqjm7Hc6g : ObservableObject
	{
		private bool KAnT4BZvTFu;

		[CompilerGenerated]
		private readonly View McbT4GcjqMC;

		[CompilerGenerated]
		private readonly string MilT4hLhAif;

		private static object KENXWirw2JJisHxh1igm;

		public View View
		{
			[CompilerGenerated]
			get
			{
				return McbT4GcjqMC;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return MilT4hLhAif;
			}
		}

		public bool IsSelected
		{
			get
			{
				return KAnT4BZvTFu;
			}
			set
			{
				if (KAnT4BZvTFu != value)
				{
					KAnT4BZvTFu = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public mQDls4T4vw7Oqjm7Hc6g(View view_1)
		{
			McbT4GcjqMC = view_1;
			MilT4hLhAif = $"{view_1.Name} (ID: {view_1.Id.bqynAg4Pog4()})";
			KAnT4BZvTFu = true;
		}

		internal static bool rY9WIFrwfRDFCWNg4HBW()
		{
			return KENXWirw2JJisHxh1igm == null;
		}
	}

	private readonly UIApplication NsR4X4T83p;

	private readonly UIDocument eEK40ApBqV;

	private readonly Document Ccj42hMueI;

	private readonly ObservableCollection<mQDls4T4vw7Oqjm7Hc6g> EBe4f62EOV = new ObservableCollection<mQDls4T4vw7Oqjm7Hc6g>();

	private bool y9L4IgGoZJ;

	private static object VvYQEThqQ7dxo3N0qOwS;

	public MoveCropViewWindow(UIApplication uiapplication_1)
	{
		NsR4X4T83p = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		eEK40ApBqV = NsR4X4T83p.ActiveUIDocument ?? throw new InvalidOperationException("ActiveUIDocument is null.");
		Ccj42hMueI = eEK40ApBqV.Document;
		InitializeComponent();
		xEK4Zm427a();
		d3U4PTUHCt();
		zMR4RW7ndq();
	}

	private void xEK4Zm427a()
	{
		((ItemsControl)lst_views).ItemsSource = EBe4f62EOV;
	}

	private void d3U4PTUHCt()
	{
		((ButtonBase)btn_check_all).Click += (object sender, RoutedEventArgs e) =>
		{
			GBH4Jew2NH(bool_2: true);
		};
		((ButtonBase)btn_uncheck_all).Click += (object sender, RoutedEventArgs e) =>
		{
			GBH4Jew2NH(bool_2: false);
		};
		((ButtonBase)btn_apply).Click += (object sender, RoutedEventArgs e) =>
		{
			xjD4DL7KaE();
		};
		((ButtonBase)btn_close).Click += (object sender, RoutedEventArgs e) =>
		{
			Close();
		};
	}

	private void zMR4RW7ndq()
	{
		EBe4f62EOV.Clear();
		if (!(eEK40ApBqV.ActiveView is ViewSheet viewSheet))
		{
			((ContentControl)lbl_status).Content = "Không có Sheet nào được kích hoạt.";
			return;
		}
		foreach (ElementId allViewport in viewSheet.GetAllViewports())
		{
			if (Ccj42hMueI.GetElement(allViewport) is Viewport viewport && Ccj42hMueI.GetElement(viewport.ViewId) is View view && (view.CropBoxActive || view.CropBoxVisible))
			{
				EBe4f62EOV.Add(new mQDls4T4vw7Oqjm7Hc6g(view));
			}
		}
		((ContentControl)lbl_status).Content = string.Format(CultureInfo.CurrentCulture, "Tìm thấy {0} viewport hợp lệ.", EBe4f62EOV.Count);
	}

	private void GBH4Jew2NH(bool bool_2)
	{
		foreach (mQDls4T4vw7Oqjm7Hc6g item in EBe4f62EOV)
		{
			item.IsSelected = bool_2;
		}
	}

	private void xjD4DL7KaE()
	{
		List<mQDls4T4vw7Oqjm7Hc6g> list = EBe4f62EOV.Where((mQDls4T4vw7Oqjm7Hc6g v) => v.IsSelected).ToList();
		double double_;
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn ít nhất một view.");
		}
		else if (((Selector)tab_control).SelectedIndex == 0)
		{
			if (Pr14bflBCj(out var xyz_))
			{
				PsD4G5qVbe(list, xyz_);
			}
		}
		else if (FIc4vu7tEh(out double_))
		{
			zHt4hLAYIC(list, double_);
		}
	}

	private bool Pr14bflBCj(out XYZ xyz_0)
	{
		xyz_0 = XYZ.Zero;
		if (!cTD4BxnSFF(txt_dX.Text, out var double_) || !cTD4BxnSFF(txt_dY.Text, out var double_2) || !cTD4BxnSFF(txt_dZ.Text, out var double_3))
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, "Giá trị dịch chuyển không hợp lệ.");
			return false;
		}
		xyz_0 = new XYZ(double_ * 0.0032808398950131, double_2 * 0.0032808398950131, double_3 * 0.0032808398950131);
		return true;
	}

	private bool FIc4vu7tEh(out double double_0)
	{
		double_0 = 0.0;
		if (!cTD4BxnSFF(txt_offset.Text, out var double_1))
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, "Giá trị offset không hợp lệ.");
			return false;
		}
		double_0 = double_1 * 0.0032808398950131;
		return true;
	}

	private static bool cTD4BxnSFF(object? object_2, out double double_0)
	{
		return double.TryParse((string?)(object_2 ?? string.Empty), NumberStyles.Float, CultureInfo.CurrentCulture, out double_0);
	}

	private void PsD4G5qVbe(IEnumerable<mQDls4T4vw7Oqjm7Hc6g> ienumerable_0, XYZ xyz_0)
	{
		using Transaction transaction = new Transaction(Ccj42hMueI, "Move Crop Region");
		try
		{
			transaction.Start();
			int num = 0;
			foreach (mQDls4T4vw7Oqjm7Hc6g item in ienumerable_0)
			{
				View view = item.View;
				try
				{
					BoundingBoxXYZ cropBox = view.CropBox;
					if (cropBox != null)
					{
						cropBox.Min = cropBox.Min.Add(xyz_0);
						cropBox.Max = cropBox.Max.Add(xyz_0);
						view.CropBox = cropBox;
						num++;
					}
				}
				catch (Exception ex)
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				}
			}
			transaction.Commit();
			TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã di chuyển crop cho {num} view.");
			Close();
		}
		catch (Exception ex2)
		{
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}

	private void zHt4hLAYIC(IEnumerable<mQDls4T4vw7Oqjm7Hc6g> ienumerable_0, double double_0)
	{
		using Transaction transaction = new Transaction(Ccj42hMueI, "Offset Crop Region");
		try
		{
			transaction.Start();
			int num = 0;
			XYZ source = new XYZ(double_0, double_0, double_0);
			foreach (mQDls4T4vw7Oqjm7Hc6g item in ienumerable_0)
			{
				View view = item.View;
				try
				{
					BoundingBoxXYZ cropBox = view.CropBox;
					if (cropBox != null)
					{
						cropBox.Min = cropBox.Min.Subtract(source);
						cropBox.Max = cropBox.Max.Add(source);
						view.CropBox = cropBox;
						num++;
					}
				}
				catch (Exception ex)
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				}
			}
			transaction.Commit();
			TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã điều chỉnh crop cho {num} view.");
			Close();
		}
		catch (Exception ex2)
		{
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}


	[CompilerGenerated]
	private void lCb4w86xVi(object sender, RoutedEventArgs e)
	{
		GBH4Jew2NH(bool_2: true);
	}

	[CompilerGenerated]
	private void clT4QE3rpw(object sender, RoutedEventArgs e)
	{
		GBH4Jew2NH(bool_2: false);
	}

	[CompilerGenerated]
	private void eFl46vlDTV(object sender, RoutedEventArgs e)
	{
		xjD4DL7KaE();
	}

	[CompilerGenerated]
	private void Jon4rP7EWW(object sender, RoutedEventArgs e)
	{
		Close();
	}

	internal static bool hGJ0H3hq6HF6iL7CGa7D()
	{
		return VvYQEThqQ7dxo3N0qOwS == null;
	}
}
