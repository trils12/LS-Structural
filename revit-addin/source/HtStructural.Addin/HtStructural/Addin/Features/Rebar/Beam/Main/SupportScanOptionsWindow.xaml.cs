using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public partial class SupportScanOptionsWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private SupportScanOptions kxEsGfGpLWo;

	[CompilerGenerated]
	private bool ctBsGIH2pSn;

	private bool gcosGyr7VR7;

	private static object qKDFogwlXO1VjajR6chK;

	public SupportScanOptions Options
	{
		[CompilerGenerated]
		get
		{
			return kxEsGfGpLWo;
		}
		[CompilerGenerated]
		private set
		{
			kxEsGfGpLWo = value;
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return ctBsGIH2pSn;
		}
		[CompilerGenerated]
		private set
		{
			ctBsGIH2pSn = value;
		}
	}

	private static string SettingsFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "BeamDetailing", "support_scan_options.json");

	public SupportScanOptionsWindow()
	{
		InitializeComponent();
		Options = ScnsG0y4uj3();
		UC2sGQJPmuc(Options);
	}

	public SupportScanOptionsWindow(SupportScanOptions supportScanOptions_1)
	{
		InitializeComponent();
		Options = supportScanOptions_1 ?? ScnsG0y4uj3();
		UC2sGQJPmuc(Options);
	}

	private void UC2sGQJPmuc(SupportScanOptions supportScanOptions_1)
	{
		if (supportScanOptions_1 != null)
		{
			((ToggleButton)ChkColumn).IsChecked = supportScanOptions_1.IncludeColumns;
			((ToggleButton)ChkWall).IsChecked = supportScanOptions_1.IncludeWalls;
			((ToggleButton)ChkBeam).IsChecked = supportScanOptions_1.IncludeBeams;
			((ToggleButton)ChkFoundation).IsChecked = supportScanOptions_1.IncludeFoundations;
			((ToggleButton)ChkOnlyActiveView).IsChecked = supportScanOptions_1.OnlyActiveView;
			if (supportScanOptions_1.PrioritizeFoundationOverColumn)
			{
				((ToggleButton)RadPrioritizeFoundation).IsChecked = true;
			}
			else
			{
				((ToggleButton)RadPrioritizeColumn).IsChecked = true;
			}
		}
	}

	private SupportScanOptions sM9sG6ZGgnW()
	{
		return new SupportScanOptions
		{
			IncludeColumns = (((ToggleButton)ChkColumn).IsChecked == true),
			IncludeWalls = (((ToggleButton)ChkWall).IsChecked == true),
			IncludeBeams = (((ToggleButton)ChkBeam).IsChecked == true),
			IncludeFoundations = (((ToggleButton)ChkFoundation).IsChecked == true),
			PrioritizeFoundationOverColumn = (((ToggleButton)RadPrioritizeFoundation).IsChecked == true),
			OnlyActiveView = (((ToggleButton)ChkOnlyActiveView).IsChecked == true)
		};
	}

	private void UwKsGrSb54D(object sender, RoutedEventArgs e)
	{
		SupportScanOptions supportScanOptions = sM9sG6ZGgnW();
		if (supportScanOptions.IncludeColumns || supportScanOptions.IncludeWalls || supportScanOptions.IncludeBeams || supportScanOptions.IncludeFoundations)
		{
			Options = supportScanOptions;
			if (((ToggleButton)ChkRemember).IsChecked == true)
			{
				qflsG2tEPTa(Options);
			}
			IsConfirmed = true;
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show("Vui long chon it nhat mot loai cau kien lam goi do!", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void TqVsGX34xhd(object sender, RoutedEventArgs e)
	{
		IsConfirmed = false;
		DialogResult = false;
		Close();
	}

	public static SupportScanOptions ScnsG0y4uj3()
	{
		try
		{
			string settingsFilePath = SettingsFilePath;
			if (File.Exists(settingsFilePath))
			{
				SupportScanOptions supportScanOptions = JsonConvert.DeserializeObject<SupportScanOptions>(File.ReadAllText(settingsFilePath));
				if (supportScanOptions != null)
				{
					return supportScanOptions;
				}
			}
		}
		catch
		{
		}
		return new SupportScanOptions
		{
			IncludeColumns = true,
			IncludeWalls = true,
			IncludeBeams = true,
			IncludeFoundations = true,
			PrioritizeFoundationOverColumn = true,
			OnlyActiveView = false
		};
	}

	public static void qflsG2tEPTa(object object_2)
	{
		if (object_2 == null)
		{
			return;
		}
		try
		{
			string settingsFilePath = SettingsFilePath;
			string directoryName = Path.GetDirectoryName(settingsFilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(object_2, Formatting.Indented);
			File.WriteAllText(settingsFilePath, contents);
		}
		catch
		{
		}
	}


	internal static bool f4MI9bwl0LxgE31glOZc()
	{
		return qKDFogwlXO1VjajR6chK == null;
	}
}
