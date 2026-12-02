using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtQuickModelDialog : HtDialogShell, IComponentConnector
{
	[CompilerGenerated]
	private QuickModelSettings PwfcT2Rui2t = new QuickModelSettings();

	private string yaZcTfX45wb = "gridX";

	private bool z3UcTIWifmx;

	internal static object nujeiO6tJ6Jtl1OCB9AD;

	public QuickModelSettings ModelParams
	{
		[CompilerGenerated]
		get
		{
			return PwfcT2Rui2t;
		}
		[CompilerGenerated]
		private set
		{
			PwfcT2Rui2t = value;
		}
	}

	public HtQuickModelDialog(QuickModelSettings? quickModelSettings_1 = null)
	{
		InitializeComponent();
		Applying += rVXcT6gRlpA;
		if (quickModelSettings_1 != null)
		{
			ModelParams = quickModelSettings_1.fq9N1sDtowV();
		}
		JyhcTTVGuhi();
	}

	private void JyhcTTVGuhi()
	{
		TxtSpanX.Text = ModelParams.SpanStringX;
		TxtSpanY.Text = ModelParams.SpanStringY;
		TxtStoryHeights.Text = ModelParams.StoryHeightString;
		TxtBeamW.Text = ModelParams.BeamWidthMm.ToString("F0", CultureInfo.InvariantCulture);
		TxtBeamH.Text = ModelParams.BeamHeightMm.ToString("F0", CultureInfo.InvariantCulture);
		TxtColW.Text = ModelParams.ColumnWidthMm.ToString("F0", CultureInfo.InvariantCulture);
		TxtColH.Text = ModelParams.ColumnHeightMm.ToString("F0", CultureInfo.InvariantCulture);
		TxtSlabThick.Text = ModelParams.SlabThicknessMm.ToString("F0", CultureInfo.InvariantCulture);
		foreach (ComboBoxItem item in (IEnumerable)((ItemsControl)CmbConcrete).Items)
		{
			if (string.Equals(item.Tag?.ToString(), ModelParams.ConcreteGrade, StringComparison.OrdinalIgnoreCase))
			{
				item.IsSelected = true;
				break;
			}
		}
		TxtWallLoad.Text = ModelParams.WallLoadOnBeams.ToString("F1", CultureInfo.InvariantCulture);
		TxtSlabSdl.Text = ModelParams.SlabSdl.ToString("F1", CultureInfo.InvariantCulture);
		TxtSlabLl.Text = ModelParams.SlabLl.ToString("F1", CultureInfo.InvariantCulture);
		((ToggleButton)ChkSelfWeight).IsChecked = ModelParams.AutoAddSelfWeight;
		((ToggleButton)ChkBaseSupports).IsChecked = ModelParams.AutoAddBaseSupports;
		((ToggleButton)ChkBlankModelOnly).IsChecked = ModelParams.BlankModelOnly;
		((ItemsControl)DgGridsX).ItemsSource = ModelParams.GridsX;
		((ItemsControl)DgGridsY).ItemsSource = ModelParams.GridsY;
		((ItemsControl)DgStories).ItemsSource = ModelParams.Stories;
		ModelParams.WhpN1VPKwej();
		yfOcTPc843D();
	}

	private void EMGcT3xT7AM()
	{
		ModelParams.SpanStringX = TxtSpanX.Text.Trim();
		ModelParams.SpanStringY = TxtSpanY.Text.Trim();
		ModelParams.StoryHeightString = TxtStoryHeights.Text.Trim();
		if (double.TryParse(TxtBeamW.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && !(result <= 0.0))
		{
			ModelParams.BeamWidthMm = result;
		}
		if (double.TryParse(TxtBeamH.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) && result2 > 0.0)
		{
			ModelParams.BeamHeightMm = result2;
		}
		if (double.TryParse(TxtColW.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3) && !(result3 <= 0.0))
		{
			ModelParams.ColumnWidthMm = result3;
		}
		if (double.TryParse(TxtColH.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result4) && !(result4 <= 0.0))
		{
			ModelParams.ColumnHeightMm = result4;
		}
		if (double.TryParse(TxtSlabThick.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result5) && result5 > 0.0)
		{
			ModelParams.SlabThicknessMm = result5;
		}
		if (((Selector)CmbConcrete).SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem)
		{
			ModelParams.ConcreteGrade = comboBoxItem.Tag.ToString() ?? "B25";
		}
		if (double.TryParse(TxtWallLoad.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result6))
		{
			ModelParams.WallLoadOnBeams = Math.Max(0.0, result6);
		}
		if (double.TryParse(TxtSlabSdl.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result7))
		{
			ModelParams.SlabSdl = Math.Max(0.0, result7);
		}
		if (double.TryParse(TxtSlabLl.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result8))
		{
			ModelParams.SlabLl = Math.Max(0.0, result8);
		}
		ModelParams.AutoAddSelfWeight = ((ToggleButton)ChkSelfWeight).IsChecked == true;
		ModelParams.AutoAddBaseSupports = ((ToggleButton)ChkBaseSupports).IsChecked == true;
		ModelParams.BlankModelOnly = ((ToggleButton)ChkBlankModelOnly).IsChecked == true;
		ModelParams.WhpN1VPKwej();
		ModelParams.kEpN1njYKCH();
	}

	private void fBQcTZe3Eww(object sender, RoutedEventArgs e)
	{
		yfOcTPc843D();
	}

	private void yfOcTPc843D()
	{
		int count = ModelParams.GridsX.Count;
		int count2 = ModelParams.GridsY.Count;
		int num = Math.Max(1, ModelParams.Stories.Count - 1);
		double value = ModelParams.Stories.LastOrDefault()?.Elevation ?? 0.0;
		if (ChkBlankModelOnly != null && ((ToggleButton)ChkBlankModelOnly).IsChecked == true)
		{
			TxtStatsSummary.Text = $"[MÔ HÌNH TRỐNG VẼ THỦ CÔNG] {num} tầng (H={value:F1}m) | {count} trục X × {count2} trục Y | 0 Cột, 0 Dầm, 0 Sàn";
			return;
		}
		int value2 = count * count2 * (num + 1);
		int value3 = count * count2 * num;
		int value4 = (Math.Max(0, count - 1) * count2 + Math.Max(0, count2 - 1) * count) * num;
		int value5 = Math.Max(0, count - 1) * Math.Max(0, count2 - 1) * num;
		TxtStatsSummary.Text = $"{num} tầng (H={value:F1}m) | {count} trục X × {count2} trục Y | {value2} nút | {value3} cột | {value4} dầm | {value5} sàn";
	}

	private void SBxcTRgP8Yb(object sender, RoutedEventArgs e)
	{
		yaZcTfX45wb = "gridX";
		((UIElement)DgGridsX).Visibility = Visibility.Visible;
		((UIElement)DgGridsY).Visibility = Visibility.Collapsed;
		((UIElement)DgStories).Visibility = Visibility.Collapsed;
	}

	private void kbBcTJJSsuh(object sender, RoutedEventArgs e)
	{
		yaZcTfX45wb = "gridY";
		((UIElement)DgGridsX).Visibility = Visibility.Collapsed;
		((UIElement)DgGridsY).Visibility = Visibility.Visible;
		((UIElement)DgStories).Visibility = Visibility.Collapsed;
	}

	private void BeRcTDqbM5P(object sender, RoutedEventArgs e)
	{
		yaZcTfX45wb = "story";
		((UIElement)DgGridsX).Visibility = Visibility.Collapsed;
		((UIElement)DgGridsY).Visibility = Visibility.Collapsed;
		((UIElement)DgStories).Visibility = Visibility.Visible;
	}

	private void bOycTb37C9m(object sender, RoutedEventArgs e)
	{
		ModelParams.SpanStringX = TxtSpanX.Text.Trim();
		ModelParams.SpanStringY = TxtSpanY.Text.Trim();
		ModelParams.StoryHeightString = TxtStoryHeights.Text.Trim();
		ModelParams.OV8NuzeRs1v();
		ModelParams.WhpN1VPKwej();
		yfOcTPc843D();
	}

	private void epVcTvubRAh(object sender, RoutedEventArgs e)
	{
		if (yaZcTfX45wb == "gridX")
		{
			string name = (ModelParams.GridsX.Count + 1).ToString();
			ModelParams.GridsX.Add(new QuickModelGridRow
			{
				Name = name,
				Spacing = 6.0,
				Ordinate = 0.0
			});
			ModelParams.WhpN1VPKwej();
		}
		else if (yaZcTfX45wb == "gridY")
		{
			string name2 = QuickModelGenerator.UHDN1hilduf(ModelParams.GridsY.Count);
			ModelParams.GridsY.Add(new QuickModelGridRow
			{
				Name = name2,
				Spacing = 5.0,
				Ordinate = 0.0
			});
			ModelParams.WhpN1VPKwej();
		}
		else if (yaZcTfX45wb == "story")
		{
			string name3 = $"Tầng {ModelParams.Stories.Count}";
			ModelParams.Stories.Add(new QuickModelStoryRow
			{
				Name = name3,
				Height = 3.3,
				Elevation = 0.0
			});
			ModelParams.WhpN1VPKwej();
		}
		yfOcTPc843D();
	}

	private void gNUcTBW5jy6(object sender, RoutedEventArgs e)
	{
		if (!(yaZcTfX45wb == "gridX") || ModelParams.GridsX.Count <= 2)
		{
			if (yaZcTfX45wb == "gridY" && ModelParams.GridsY.Count > 2)
			{
				if (!(((Selector)DgGridsY).SelectedItem is QuickModelGridRow item) || ModelParams.GridsY.IndexOf(item) <= 0)
				{
					ModelParams.GridsY.RemoveAt(ModelParams.GridsY.Count - 1);
				}
				else
				{
					ModelParams.GridsY.Remove(item);
				}
				ModelParams.WhpN1VPKwej();
			}
			else if (yaZcTfX45wb == "story" && ModelParams.Stories.Count > 2)
			{
				if (((Selector)DgStories).SelectedItem is QuickModelStoryRow item2 && ModelParams.Stories.IndexOf(item2) > 0)
				{
					ModelParams.Stories.Remove(item2);
				}
				else
				{
					ModelParams.Stories.RemoveAt(ModelParams.Stories.Count - 1);
				}
				ModelParams.WhpN1VPKwej();
			}
		}
		else
		{
			if (!(((Selector)DgGridsX).SelectedItem is QuickModelGridRow item3) || ModelParams.GridsX.IndexOf(item3) <= 0)
			{
				ModelParams.GridsX.RemoveAt(ModelParams.GridsX.Count - 1);
			}
			else
			{
				ModelParams.GridsX.Remove(item3);
			}
			ModelParams.WhpN1VPKwej();
		}
		yfOcTPc843D();
	}

	private void nmTcTGUxb7e(object? sender, DataGridCellEditEndingEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			ModelParams.WhpN1VPKwej();
			yfOcTPc843D();
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void Gi3cThUjqk9(object sender, RoutedEventArgs e)
	{
		ModelParams = QuickModelSettings.ABxN1HRrI2o(1);
		JyhcTTVGuhi();
	}

	private void lXlcTwOWWoJ(object sender, RoutedEventArgs e)
	{
		ModelParams = QuickModelSettings.ABxN1HRrI2o(2);
		JyhcTTVGuhi();
	}

	private void KXCcTQAT6Ar(object sender, RoutedEventArgs e)
	{
		ModelParams = QuickModelSettings.ABxN1HRrI2o(3);
		JyhcTTVGuhi();
	}

	private void rVXcT6gRlpA(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		EMGcT3xT7AM();
	}

	private void yxdcTr86Gq8(object sender, RoutedEventArgs e)
	{
		EMGcT3xT7AM();
		DialogResult = true;
		Close();
	}

	private void bamcTXx64JD(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	[CompilerGenerated]
	private void CFlcT08mLlm()
	{
		ModelParams.WhpN1VPKwej();
		yfOcTPc843D();
	}

	internal static bool AH1CpB6tDGIjEAlvvyo7()
	{
		return nujeiO6tJ6Jtl1OCB9AD == null;
	}
}
