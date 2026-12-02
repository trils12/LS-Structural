using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public partial class WallLoadConfigWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private ObservableCollection<AnalyticalWallLoadConfig> Gve9bxE8WTw;

	private bool rTi9bmDqCDW;

	internal static object ciR4ALQdl3nOMJJ8h5r9;

	public ObservableCollection<AnalyticalWallLoadConfig> ListConfigs
	{
		[CompilerGenerated]
		get
		{
			return Gve9bxE8WTw;
		}
		[CompilerGenerated]
		set
		{
			Gve9bxE8WTw = value;
		}
	}

	public WallLoadConfigWindow()
	{
		InitializeComponent();
		List<AnalyticalWallLoadConfig> list = AnalyticalWallLoadConfig.LoadAllConfigs();
		ListConfigs = new ObservableCollection<AnalyticalWallLoadConfig>(list);
		((ItemsControl)GridConfigs).ItemsSource = ListConfigs;
		WuU9bCih68k();
	}

	private void WuU9bCih68k()
	{
		try
		{
			TxtConfigPath.Text = LoadDatabasePathSettings.HX7nAcmY3XO("WallLoad");
		}
		catch (Exception ex)
		{
			TxtConfigPath.Text = "Loi lay thu muc: " + ex.Message;
		}
	}

	private void vXA9biHiexn(object sender, RoutedEventArgs e)
	{
		if (!LoadDatabasePathSettings.WCXnATYyJxm("WallLoad"))
		{
			return;
		}
		WuU9bCih68k();
		List<AnalyticalWallLoadConfig> list = AnalyticalWallLoadConfig.LoadAllConfigs();
		ListConfigs.Clear();
		foreach (AnalyticalWallLoadConfig item in list)
		{
			ListConfigs.Add(item);
		}
	}

	private void KYe9bejbjpT(object sender, RoutedEventArgs e)
	{
		ListConfigs.Add(new AnalyticalWallLoadConfig
		{
			TenCauTao = "Tuong Moi",
			DayGachMem = 200.0,
			TrongLuongRiengGach = 18.0,
			HeSoVuotTaiGach = 1.3,
			DayVuaTrat = 30.0,
			TrongLuongRiengVua = 18.0,
			HeSoVuotTaiVua = 1.1
		});
	}

	private void wRo9blfm3BE(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)GridConfigs).SelectedItem is AnalyticalWallLoadConfig analyticalWallLoadConfig))
		{
			MessageBox.Show("Vui long chon mot cau tao de xoa.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (MessageBox.Show("Ban co chac chan muon xoa cau tao '" + analyticalWallLoadConfig.TenCauTao + "' khong?", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ListConfigs.Remove(analyticalWallLoadConfig);
		}
	}

	private void XqS9bMQ4N1G(object sender, RoutedEventArgs e)
	{
		foreach (IGrouping<string, AnalyticalWallLoadConfig> item in from c in ListConfigs
			group c by c.TenCauTao.Trim())
		{
			if (!string.IsNullOrWhiteSpace(item.Key))
			{
				if (item.Count() > 1)
				{
					MessageBox.Show("Ten cau tao '" + item.Key + "' bi trung lap. Vui long kiem tra lai.", "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
				continue;
			}
			MessageBox.Show("Ten cau tao khong duoc de trong.", "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		try
		{
			AnalyticalWallLoadConfig.SaveAllConfigs(ListConfigs.ToList());
			DialogResult = true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi luu cau hinh: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void gbJ9b9JWbf9(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}


	internal static bool hUfAcwQdMiIHY6hkCVFe()
	{
		return ciR4ALQdl3nOMJJ8h5r9 == null;
	}
}
