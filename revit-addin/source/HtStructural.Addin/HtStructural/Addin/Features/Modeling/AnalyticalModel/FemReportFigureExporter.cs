using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class FemReportFigureExporter
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static DispatcherOperationCallback _003C_003E9__1_0;

		public static Func<HtLevel, int> _003C_003E9__3_0;

		public static Func<int, int> _003C_003E9__3_1;

		public static Func<HtBeam, int> _003C_003E9__3_2;

		public static Func<HtColumn, int> _003C_003E9__3_3;

		public static Func<int, int> _003C_003E9__3_4;

		public static Func<int, bool> _003C_003E9__3_5;

		private static _003C_003Ec nOZuFqIKYSIXv0Qkft4E;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal object _003CDoEvents_003Eb__1_0(object arg)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((DispatcherFrame)arg).Continue = false;
			return null;
		}

		internal int _003CCaptureAllModelViewsInternal_003Eb__3_0(HtLevel l)
		{
			return l.StoryIndex;
		}

		internal int _003CCaptureAllModelViewsInternal_003Eb__3_1(int s)
		{
			return s;
		}

		internal int _003CCaptureAllModelViewsInternal_003Eb__3_2(HtBeam b)
		{
			return b.Story;
		}

		internal int _003CCaptureAllModelViewsInternal_003Eb__3_3(HtColumn c)
		{
			return c.Story;
		}

		internal int _003CCaptureAllModelViewsInternal_003Eb__3_4(int s)
		{
			return s;
		}

		internal bool _003CCaptureAllModelViewsInternal_003Eb__3_5(int s)
		{
			return s > 0;
		}

		internal static bool K9xX5GIKdBFmpxNGNvYn()
		{
			return nOZuFqIKYSIXv0Qkft4E == null;
		}
	}

	internal static object pOQEDn6YatioSBgIGRAy;

	public static string ofXN7aCdOhe(FrameworkElement? element, int int_0 = 1600, int int_1 = 1000)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (element != null)
		{
			try
			{
				sd1N7Kg76w9();
				double num = ((element.ActualWidth <= 0.0) ? ((double)int_0) : element.ActualWidth);
				double num2 = ((element.ActualHeight <= 0.0) ? ((double)int_1) : element.ActualHeight);
				int num3 = Math.Max(100, (int)num);
				int num4 = Math.Max(100, (int)num2);
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(num3, num4, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(element);
				BitmapSource source = renderTargetBitmap;
				if (element is HtFemCanvas htFemCanvas)
				{
					Int32Rect val = htFemCanvas.rFdcZvYcEDl();
					if (val.Width >= 100 && val.Height >= 100 && (val.X > 0 || val.Y > 0 || val.Width < num3 || val.Height < num4))
					{
						int num5 = Math.Max(0, Math.Min(val.X, num3 - 50));
						int num6 = Math.Max(0, Math.Min(val.Y, num4 - 50));
						int num7 = Math.Min(val.Width, num3 - num5);
						int num8 = Math.Min(val.Height, num4 - num6);
						if (num7 >= 100 && num8 >= 100)
						{
							source = new CroppedBitmap(renderTargetBitmap, new Int32Rect(num5, num6, num7, num8));
						}
					}
				}
				PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
				pngBitmapEncoder.Frames.Add(BitmapFrame.Create(source));
				using MemoryStream memoryStream = new MemoryStream();
				pngBitmapEncoder.Save(memoryStream);
				return Convert.ToBase64String(memoryStream.ToArray());
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	public static void sd1N7Kg76w9()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		DispatcherFrame val = new DispatcherFrame();
		Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
		DispatcherOperationCallback val2 = _003C_003Ec._003C_003E9__1_0;
		if (val2 == null)
		{
			DispatcherOperationCallback val3 = (object arg) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				((DispatcherFrame)arg).Continue = false;
				return (object)null;
			};
			_003C_003Ec._003C_003E9__1_0 = val3;
			val2 = val3;
		}
		currentDispatcher.BeginInvoke((DispatcherPriority)7, (Delegate)(object)val2, (object)val);
		Dispatcher.PushFrame(val);
	}

	public static void ghnN7EJKQNx(HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0)
	{
		if (hTAnalysisViewModel_0 == null || wukCInNO9Iv0eqdr13H4_0 == null)
		{
			return;
		}
		Application current = Application.Current;
		Dispatcher val = ((current != null) ? ((DispatcherObject)current).Dispatcher : null);
		if (val == null || val.CheckAccess())
		{
			yQUN740XMCY(hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0);
			return;
		}
		val.Invoke((Action)(() =>
		{
			yQUN740XMCY(hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0);
		}));
	}

	private static void yQUN740XMCY(HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0)
	{
		object obj = HTAnalysisWindow.ActiveInstance;
		if (obj == null)
		{
			Application current = Application.Current;
			obj = ((current != null) ? current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault() : null);
		}
		HTAnalysisWindow hTAnalysisWindow = (HTAnalysisWindow)obj;
		if (hTAnalysisWindow == null || hTAnalysisWindow.Canvas3D == null || hTAnalysisWindow.Canvas2D == null)
		{
			return;
		}
		bool isCanvasLightMode = hTAnalysisViewModel_0.IsCanvasLightMode;
		string activeViewTab = hTAnalysisViewModel_0.ActiveViewTab;
		int activeStory = hTAnalysisViewModel_0.ActiveStory;
		int activeModule = hTAnalysisViewModel_0.ActiveModule;
		bool isShowForces = hTAnalysisViewModel_0.IsShowForces;
		string activeCase = hTAnalysisViewModel_0.ActiveCase;
		string displayMode = hTAnalysisViewModel_0.DisplayMode;
		string planViewMode = hTAnalysisViewModel_0.PlanViewMode;
		bool isShowBeamRebar = hTAnalysisViewModel_0.IsShowBeamRebar;
		bool isShowColumnRebar = hTAnalysisViewModel_0.IsShowColumnRebar;
		bool showTopRebar = hTAnalysisViewModel_0.ShowTopRebar;
		bool showBotRebar = hTAnalysisViewModel_0.ShowBotRebar;
		bool showStirrup = hTAnalysisViewModel_0.ShowStirrup;
		bool showColLabelRebar = hTAnalysisViewModel_0.ShowColLabelRebar;
		bool showColLabelSection = hTAnalysisViewModel_0.ShowColLabelSection;
		bool isShowBeamSections = hTAnalysisViewModel_0.IsShowBeamSections;
		bool isShowColumnSections = hTAnalysisViewModel_0.IsShowColumnSections;
		bool isShowBeamLabels = hTAnalysisViewModel_0.IsShowBeamLabels;
		bool isShowColumnLabels = hTAnalysisViewModel_0.IsShowColumnLabels;
		bool isShowSlabSections = hTAnalysisViewModel_0.IsShowSlabSections;
		bool isShowDesignStrips = hTAnalysisViewModel_0.IsShowDesignStrips;
		HtGridLine selectedElevationGrid = hTAnalysisViewModel_0.SelectedElevationGrid;
		try
		{
			hTAnalysisViewModel_0.IsCanvasLightMode = true;
			hTAnalysisViewModel_0.PlanViewMode = "FEM";
			hTAnalysisViewModel_0.ActiveViewTab = "3d";
			hTAnalysisViewModel_0.IsShowForces = false;
			hTAnalysisViewModel_0.IsShowBeamRebar = false;
			hTAnalysisViewModel_0.IsShowColumnRebar = false;
			hTAnalysisViewModel_0.ShowColLabelRebar = false;
			hTAnalysisViewModel_0.IsShowBeamSections = true;
			hTAnalysisViewModel_0.IsShowBeamLabels = true;
			hTAnalysisViewModel_0.IsShowColumnSections = true;
			hTAnalysisViewModel_0.ShowColLabelSection = true;
			hTAnalysisViewModel_0.IsShowSlabSections = true;
			hTAnalysisWindow.Canvas3D.BUFcJcqCXXq();
			hTAnalysisWindow.Canvas3D.InvalidateVisual();
			sd1N7Kg76w9();
			string value = ofXN7aCdOhe(hTAnalysisWindow.Canvas3D);
			if (!string.IsNullOrEmpty(value))
			{
				wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig1_3d_model"] = value;
			}
			List<HtLevel> levels = hTAnalysisViewModel_0.Engine.Levels;
			object obj2;
			if (levels != null)
			{
				obj2 = (from s in levels.Select((HtLevel l) => l.StoryIndex).Distinct()
					orderby s
					select s).ToList();
				if (obj2 != null)
				{
					goto IL_01dd;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = new List<int>();
			goto IL_01dd;
			IL_01dd:
			List<int> list = (List<int>)obj2;
			if (list.Count == 0)
			{
				list = (from s in hTAnalysisViewModel_0.Engine.Beams.Select((HtBeam b) => b.Story).Concat(hTAnalysisViewModel_0.Engine.Columns.Select((HtColumn c) => c.Story)).Distinct()
					orderby s
					select s).ToList();
			}
			if (list.Count == 0)
			{
				list.Add(1);
			}
			List<int> list2 = list.Where((int s) => s > 0).ToList();
			if (list2.Count == 0)
			{
				list2 = list;
			}
			foreach (int m3aGBsEVV8e in list2)
			{
				hTAnalysisViewModel_0.ActiveStory = m3aGBsEVV8e;
				hTAnalysisViewModel_0.ActiveViewTab = "plan";
				hTAnalysisViewModel_0.ActiveModule = 1;
				hTAnalysisViewModel_0.IsShowForces = false;
				hTAnalysisViewModel_0.IsShowBeamRebar = false;
				hTAnalysisViewModel_0.IsShowColumnRebar = false;
				hTAnalysisViewModel_0.ShowColLabelRebar = false;
				hTAnalysisViewModel_0.IsShowBeamSections = true;
				hTAnalysisViewModel_0.IsShowBeamLabels = true;
				hTAnalysisViewModel_0.IsShowColumnSections = true;
				hTAnalysisViewModel_0.IsShowColumnLabels = true;
				hTAnalysisViewModel_0.ShowColLabelSection = true;
				hTAnalysisViewModel_0.IsShowSlabSections = true;
				hTAnalysisViewModel_0.IsShowDesignStrips = false;
				hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
				hTAnalysisWindow.Canvas2D.InvalidateVisual();
				sd1N7Kg76w9();
				string value2 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
				if (!string.IsNullOrEmpty(value2))
				{
					wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_section_story_{m3aGBsEVV8e}"] = value2;
					if (!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig2_column_plan"))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig2_column_plan"] = value2;
					}
					if (!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig3_beam_slab_plan"))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig3_beam_slab_plan"] = value2;
					}
				}
				if (hTAnalysisViewModel_0.BeamRebarResults.Any((BeamDesignRow r) => r.Story == m3aGBsEVV8e) || hTAnalysisViewModel_0.ColumnRebarResults.Any((ColumnDesignRow r) => r.Story == m3aGBsEVV8e))
				{
					hTAnalysisViewModel_0.ActiveViewTab = "plan";
					hTAnalysisViewModel_0.ActiveModule = 6;
					hTAnalysisViewModel_0.IsShowForces = false;
					hTAnalysisViewModel_0.IsShowBeamRebar = true;
					hTAnalysisViewModel_0.ShowTopRebar = true;
					hTAnalysisViewModel_0.ShowBotRebar = true;
					hTAnalysisViewModel_0.ShowStirrup = false;
					hTAnalysisViewModel_0.IsShowColumnRebar = true;
					hTAnalysisViewModel_0.ShowColLabelRebar = true;
					hTAnalysisViewModel_0.ShowColLabelSection = false;
					hTAnalysisViewModel_0.IsShowBeamSections = false;
					hTAnalysisViewModel_0.IsShowBeamLabels = true;
					hTAnalysisViewModel_0.IsShowColumnSections = false;
					hTAnalysisViewModel_0.IsShowColumnLabels = true;
					hTAnalysisViewModel_0.IsShowSlabSections = false;
					hTAnalysisViewModel_0.IsShowDesignStrips = false;
					hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
					hTAnalysisWindow.Canvas2D.InvalidateVisual();
					sd1N7Kg76w9();
					string value3 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
					if (!string.IsNullOrEmpty(value3))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_rebar_main_story_{m3aGBsEVV8e}"] = value3;
						if (!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig8_rebar_plan"))
						{
							wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig8_rebar_plan"] = value3;
						}
					}
					hTAnalysisViewModel_0.ActiveViewTab = "plan";
					hTAnalysisViewModel_0.ActiveModule = 6;
					hTAnalysisViewModel_0.IsShowForces = false;
					hTAnalysisViewModel_0.IsShowBeamRebar = true;
					hTAnalysisViewModel_0.ShowTopRebar = false;
					hTAnalysisViewModel_0.ShowBotRebar = false;
					hTAnalysisViewModel_0.ShowStirrup = true;
					hTAnalysisViewModel_0.IsShowColumnRebar = false;
					hTAnalysisViewModel_0.ShowColLabelRebar = false;
					hTAnalysisViewModel_0.ShowColLabelSection = false;
					hTAnalysisViewModel_0.IsShowBeamSections = false;
					hTAnalysisViewModel_0.IsShowBeamLabels = true;
					hTAnalysisViewModel_0.IsShowColumnSections = false;
					hTAnalysisViewModel_0.IsShowColumnLabels = false;
					hTAnalysisViewModel_0.IsShowSlabSections = false;
					hTAnalysisViewModel_0.IsShowDesignStrips = false;
					hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
					hTAnalysisWindow.Canvas2D.InvalidateVisual();
					sd1N7Kg76w9();
					string value4 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
					if (!string.IsNullOrEmpty(value4))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_rebar_stirrup_story_{m3aGBsEVV8e}"] = value4;
					}
				}
				if (hTAnalysisViewModel_0.Engine.DesignStrips.Any((SlabDesignStrip s) => s.Story == m3aGBsEVV8e))
				{
					hTAnalysisViewModel_0.ActiveViewTab = "plan";
					hTAnalysisViewModel_0.ActiveModule = 6;
					hTAnalysisViewModel_0.IsShowForces = false;
					hTAnalysisViewModel_0.IsShowBeamRebar = false;
					hTAnalysisViewModel_0.ShowTopRebar = false;
					hTAnalysisViewModel_0.ShowBotRebar = false;
					hTAnalysisViewModel_0.ShowStirrup = false;
					hTAnalysisViewModel_0.IsShowColumnRebar = false;
					hTAnalysisViewModel_0.ShowColLabelRebar = false;
					hTAnalysisViewModel_0.ShowColLabelSection = false;
					hTAnalysisViewModel_0.IsShowBeamSections = false;
					hTAnalysisViewModel_0.IsShowBeamLabels = false;
					hTAnalysisViewModel_0.IsShowColumnSections = false;
					hTAnalysisViewModel_0.IsShowColumnLabels = false;
					hTAnalysisViewModel_0.IsShowSlabSections = true;
					hTAnalysisViewModel_0.IsShowDesignStrips = true;
					hTAnalysisViewModel_0.ShowStripPX = true;
					hTAnalysisViewModel_0.ShowStripPY = true;
					hTAnalysisViewModel_0.ShowStripName = true;
					hTAnalysisViewModel_0.ShowStripTopRebar = true;
					hTAnalysisViewModel_0.ShowStripBotRebar = true;
					hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
					hTAnalysisWindow.Canvas2D.InvalidateVisual();
					sd1N7Kg76w9();
					string value5 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
					if (!string.IsNullOrEmpty(value5))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_rebar_strip_story_{m3aGBsEVV8e}"] = value5;
					}
				}
				if (!hTAnalysisViewModel_0.HasValidResults)
				{
					continue;
				}
				hTAnalysisViewModel_0.ActiveViewTab = "plan";
				hTAnalysisViewModel_0.IsShowForces = true;
				hTAnalysisViewModel_0.DisplayMode = "M3";
				hTAnalysisViewModel_0.SelectedForceComponent = "M3";
				hTAnalysisViewModel_0.IsShowBeamRebar = false;
				hTAnalysisViewModel_0.ShowTopRebar = false;
				hTAnalysisViewModel_0.ShowBotRebar = false;
				hTAnalysisViewModel_0.ShowStirrup = false;
				hTAnalysisViewModel_0.IsShowColumnRebar = false;
				hTAnalysisViewModel_0.ShowColLabelRebar = false;
				hTAnalysisViewModel_0.ShowColLabelSection = false;
				hTAnalysisViewModel_0.IsShowBeamSections = false;
				hTAnalysisViewModel_0.IsShowBeamLabels = false;
				hTAnalysisViewModel_0.IsShowColumnSections = false;
				hTAnalysisViewModel_0.IsShowColumnLabels = false;
				hTAnalysisViewModel_0.IsShowSlabSections = false;
				hTAnalysisViewModel_0.IsShowDesignStrips = false;
				hTAnalysisViewModel_0.IsShowValues = true;
				hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
				hTAnalysisWindow.Canvas2D.InvalidateVisual();
				sd1N7Kg76w9();
				string value6 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
				if (!string.IsNullOrEmpty(value6))
				{
					wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_moment_story_{m3aGBsEVV8e}"] = value6;
					if (!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig6_beam_moment"))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig6_beam_moment"] = value6;
					}
				}
				hTAnalysisViewModel_0.ActiveViewTab = "plan";
				hTAnalysisViewModel_0.IsShowForces = true;
				hTAnalysisViewModel_0.DisplayMode = "V2";
				hTAnalysisViewModel_0.SelectedForceComponent = "V2";
				hTAnalysisViewModel_0.IsShowBeamRebar = false;
				hTAnalysisViewModel_0.ShowTopRebar = false;
				hTAnalysisViewModel_0.ShowBotRebar = false;
				hTAnalysisViewModel_0.ShowStirrup = false;
				hTAnalysisViewModel_0.IsShowColumnRebar = false;
				hTAnalysisViewModel_0.ShowColLabelRebar = false;
				hTAnalysisViewModel_0.ShowColLabelSection = false;
				hTAnalysisViewModel_0.IsShowBeamSections = false;
				hTAnalysisViewModel_0.IsShowBeamLabels = false;
				hTAnalysisViewModel_0.IsShowColumnSections = false;
				hTAnalysisViewModel_0.IsShowColumnLabels = false;
				hTAnalysisViewModel_0.IsShowSlabSections = false;
				hTAnalysisViewModel_0.IsShowDesignStrips = false;
				hTAnalysisViewModel_0.IsShowValues = true;
				hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
				hTAnalysisWindow.Canvas2D.InvalidateVisual();
				sd1N7Kg76w9();
				string value7 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
				if (!string.IsNullOrEmpty(value7))
				{
					wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_shear_story_{m3aGBsEVV8e}"] = value7;
				}
				hTAnalysisViewModel_0.ActiveViewTab = "plan";
				hTAnalysisViewModel_0.IsShowForces = true;
				hTAnalysisViewModel_0.DisplayMode = "N";
				hTAnalysisViewModel_0.SelectedForceComponent = "N";
				hTAnalysisViewModel_0.IsShowBeamRebar = false;
				hTAnalysisViewModel_0.ShowTopRebar = false;
				hTAnalysisViewModel_0.ShowBotRebar = false;
				hTAnalysisViewModel_0.ShowStirrup = false;
				hTAnalysisViewModel_0.IsShowColumnRebar = false;
				hTAnalysisViewModel_0.ShowColLabelRebar = false;
				hTAnalysisViewModel_0.ShowColLabelSection = false;
				hTAnalysisViewModel_0.IsShowBeamSections = false;
				hTAnalysisViewModel_0.IsShowBeamLabels = false;
				hTAnalysisViewModel_0.IsShowColumnSections = false;
				hTAnalysisViewModel_0.IsShowColumnLabels = false;
				hTAnalysisViewModel_0.IsShowSlabSections = false;
				hTAnalysisViewModel_0.IsShowDesignStrips = false;
				hTAnalysisViewModel_0.IsShowValues = true;
				hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
				hTAnalysisWindow.Canvas2D.InvalidateVisual();
				sd1N7Kg76w9();
				string value8 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
				if (!string.IsNullOrEmpty(value8))
				{
					wukCInNO9Iv0eqdr13H4_0.LiveSnapshots[$"fig_axial_story_{m3aGBsEVV8e}"] = value8;
					if (m3aGBsEVV8e == list2.First() && !wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig7_column_force"))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig7_column_force"] = value8;
					}
				}
			}
			hTAnalysisViewModel_0.ActiveViewTab = "elev";
			if (hTAnalysisViewModel_0.AvailableGrids == null || hTAnalysisViewModel_0.AvailableGrids.Count <= 0)
			{
				return;
			}
			foreach (HtGridLine item in hTAnalysisViewModel_0.AvailableGrids.Take(6).ToList())
			{
				HtGridLine htGridLine = (hTAnalysisViewModel_0.SelectedElevationGrid = item);
				string text = htGridLine.Name.Replace(" ", "_").Replace("/", "_");
				hTAnalysisViewModel_0.IsShowForces = false;
				hTAnalysisViewModel_0.IsShowBeamRebar = false;
				hTAnalysisViewModel_0.IsShowColumnRebar = false;
				hTAnalysisViewModel_0.IsShowBeamSections = true;
				hTAnalysisViewModel_0.IsShowBeamLabels = true;
				hTAnalysisViewModel_0.IsShowColumnSections = true;
				hTAnalysisViewModel_0.IsShowColumnLabels = true;
				hTAnalysisViewModel_0.ShowColLabelSection = true;
				hTAnalysisViewModel_0.ShowColLabelRebar = false;
				hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
				hTAnalysisWindow.Canvas2D.InvalidateVisual();
				sd1N7Kg76w9();
				string value9 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
				if (!string.IsNullOrEmpty(value9))
				{
					wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig_elev_sec_grid_" + text] = value9;
					if (!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig4_elevation_frame"))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig4_elevation_frame"] = value9;
					}
				}
				if (hTAnalysisViewModel_0.HasValidResults)
				{
					hTAnalysisViewModel_0.IsShowForces = true;
					hTAnalysisViewModel_0.DisplayMode = "M3";
					hTAnalysisViewModel_0.SelectedForceComponent = "M3";
					hTAnalysisViewModel_0.IsShowBeamRebar = false;
					hTAnalysisViewModel_0.IsShowColumnRebar = false;
					hTAnalysisViewModel_0.ShowColLabelRebar = false;
					hTAnalysisViewModel_0.IsShowBeamSections = false;
					hTAnalysisViewModel_0.IsShowBeamLabels = false;
					hTAnalysisViewModel_0.IsShowColumnSections = false;
					hTAnalysisViewModel_0.IsShowColumnLabels = false;
					hTAnalysisViewModel_0.ShowColLabelSection = false;
					hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
					hTAnalysisWindow.Canvas2D.InvalidateVisual();
					sd1N7Kg76w9();
					string value10 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
					if (!string.IsNullOrEmpty(value10))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig_elev_mom_grid_" + text] = value10;
					}
					hTAnalysisViewModel_0.IsShowForces = true;
					hTAnalysisViewModel_0.DisplayMode = "V2";
					hTAnalysisViewModel_0.SelectedForceComponent = "V2";
					hTAnalysisViewModel_0.IsShowBeamRebar = false;
					hTAnalysisViewModel_0.IsShowColumnRebar = false;
					hTAnalysisViewModel_0.ShowColLabelRebar = false;
					hTAnalysisViewModel_0.IsShowBeamSections = false;
					hTAnalysisViewModel_0.IsShowBeamLabels = false;
					hTAnalysisViewModel_0.IsShowColumnSections = false;
					hTAnalysisViewModel_0.IsShowColumnLabels = false;
					hTAnalysisViewModel_0.ShowColLabelSection = false;
					hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
					hTAnalysisWindow.Canvas2D.InvalidateVisual();
					sd1N7Kg76w9();
					string value11 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
					if (!string.IsNullOrEmpty(value11))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig_elev_shear_grid_" + text] = value11;
					}
				}
				if (hTAnalysisViewModel_0.BeamRebarResults.Count > 0 || hTAnalysisViewModel_0.ColumnRebarResults.Count > 0)
				{
					hTAnalysisViewModel_0.IsShowForces = false;
					hTAnalysisViewModel_0.IsShowBeamRebar = true;
					hTAnalysisViewModel_0.IsShowColumnRebar = true;
					hTAnalysisViewModel_0.ShowTopRebar = true;
					hTAnalysisViewModel_0.ShowBotRebar = true;
					hTAnalysisViewModel_0.ShowStirrup = true;
					hTAnalysisViewModel_0.ShowColLabelRebar = true;
					hTAnalysisViewModel_0.ShowColLabelSection = false;
					hTAnalysisViewModel_0.IsShowBeamSections = false;
					hTAnalysisViewModel_0.IsShowBeamLabels = false;
					hTAnalysisViewModel_0.IsShowColumnSections = false;
					hTAnalysisViewModel_0.IsShowColumnLabels = false;
					hTAnalysisWindow.Canvas2D.f0ncZbbjWlP();
					hTAnalysisWindow.Canvas2D.InvalidateVisual();
					sd1N7Kg76w9();
					string value12 = ofXN7aCdOhe(hTAnalysisWindow.Canvas2D);
					if (!string.IsNullOrEmpty(value12))
					{
						wukCInNO9Iv0eqdr13H4_0.LiveSnapshots["fig_elev_rebar_grid_" + text] = value12;
					}
				}
			}
		}
		finally
		{
			hTAnalysisViewModel_0.IsCanvasLightMode = isCanvasLightMode;
			hTAnalysisViewModel_0.ActiveViewTab = activeViewTab;
			hTAnalysisViewModel_0.ActiveStory = activeStory;
			hTAnalysisViewModel_0.ActiveModule = activeModule;
			hTAnalysisViewModel_0.IsShowForces = isShowForces;
			hTAnalysisViewModel_0.ActiveCase = activeCase;
			hTAnalysisViewModel_0.DisplayMode = displayMode;
			hTAnalysisViewModel_0.PlanViewMode = planViewMode;
			hTAnalysisViewModel_0.IsShowBeamRebar = isShowBeamRebar;
			hTAnalysisViewModel_0.IsShowColumnRebar = isShowColumnRebar;
			hTAnalysisViewModel_0.ShowTopRebar = showTopRebar;
			hTAnalysisViewModel_0.ShowBotRebar = showBotRebar;
			hTAnalysisViewModel_0.ShowStirrup = showStirrup;
			hTAnalysisViewModel_0.ShowColLabelRebar = showColLabelRebar;
			hTAnalysisViewModel_0.ShowColLabelSection = showColLabelSection;
			hTAnalysisViewModel_0.IsShowBeamSections = isShowBeamSections;
			hTAnalysisViewModel_0.IsShowColumnSections = isShowColumnSections;
			hTAnalysisViewModel_0.IsShowBeamLabels = isShowBeamLabels;
			hTAnalysisViewModel_0.IsShowColumnLabels = isShowColumnLabels;
			hTAnalysisViewModel_0.IsShowSlabSections = isShowSlabSections;
			hTAnalysisViewModel_0.IsShowDesignStrips = isShowDesignStrips;
			hTAnalysisViewModel_0.SelectedElevationGrid = selectedElevationGrid;
			hTAnalysisWindow.Canvas2D.InvalidateVisual();
			hTAnalysisWindow.Canvas3D.InvalidateVisual();
			sd1N7Kg76w9();
		}
	}

	internal static bool TgODaF6YKRrnmVVGxrvw()
	{
		return pOQEDn6YatioSBgIGRAy == null;
	}
}
