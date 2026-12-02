using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public partial class SoilReferenceWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private double f50xsPLyY1i;

	[CompilerGenerated]
	private bool gMoxsR8Wj2K;

	private bool eBhxsJw1hgp;

	internal static object wqeha26LEpFKq5O7eZBh;

	public double SelectedRtc
	{
		[CompilerGenerated]
		get
		{
			return f50xsPLyY1i;
		}
		[CompilerGenerated]
		private set
		{
			f50xsPLyY1i = value;
		}
	}

	public bool IsApplied
	{
		[CompilerGenerated]
		get
		{
			return gMoxsR8Wj2K;
		}
		[CompilerGenerated]
		private set
		{
			gMoxsR8Wj2K = value;
		}
	}

	public SoilReferenceWindow()
	{
		InitializeComponent();
		OnXxsTjAZH5();
	}

	private void OnXxsTjAZH5()
	{
		List<SoilReferenceItem> itemsSource = new List<SoilReferenceItem>
		{
			new SoilReferenceItem("Đá cứng (Granite, Basalt)", "Không nứt nẻ", 3000.0, "2000 - 4000"),
			new SoilReferenceItem("Đá mềm (Đá phiến, Đá vôi)", "Nứt nẻ ít", 1500.0, "1000 - 2000"),
			new SoilReferenceItem("Đất cuội sỏi", "Chặt vừa -> Chặt", 500.0, "400 - 600"),
			new SoilReferenceItem("Đất cát thô, cát sỏi", "Chặt vừa", 400.0, "300 - 500"),
			new SoilReferenceItem("Đất cát mịn", "Chặt vừa", 250.0, "200 - 300"),
			new SoilReferenceItem("Đất á cát (Pha cát)", "Cứng -> Dẻo cứng", 250.0, "200 - 300"),
			new SoilReferenceItem("Đất sét, á sét", "Nửa cứng -> Cứng", 350.0, "300 - 600"),
			new SoilReferenceItem("Đất sét, á sét", "Dẻo cứng", 200.0, "150 - 250"),
			new SoilReferenceItem("Đất sét, á sét", "Dẻo mềm", 120.0, "100 - 150"),
			new SoilReferenceItem("Đất bùn, than bùn", "Chảy", 50.0, "< 80")
		};
		((ItemsControl)dgSoils).ItemsSource = itemsSource;
	}

	private void NIfxs3MiOno(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void EfpxsZi68G3(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)dgSoils).SelectedItem is SoilReferenceItem soilReferenceItem2))
		{
			MessageBox.Show("Vui lòng chọn một loại đất từ danh sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SelectedRtc = soilReferenceItem2.RtcSuggest;
		IsApplied = true;
		Close();
	}


	internal static bool F2hZUZ6L4FqQqfRJHUm1()
	{
		return wqeha26LEpFKq5O7eZBh == null;
	}
}
