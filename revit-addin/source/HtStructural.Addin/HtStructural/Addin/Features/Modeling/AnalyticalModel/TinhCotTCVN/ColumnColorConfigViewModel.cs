using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class ColumnColorConfigViewModel : INotifyPropertyChanged
{
	private readonly ColumnDisplayThemeSettings V8mmxzxkFAW;

	private readonly List<ThemeColorDefinition> HjNmmV540qZ;

	private bool XEtmmnHSj6d;

	[CompilerGenerated]
	private readonly ObservableCollection<ThemeColorItem> uOamms0uvm7 = new ObservableCollection<ThemeColorItem>();

	[CompilerGenerated]
	private readonly List<string> DNBmmHRf0Hd = new List<string>();

	[CompilerGenerated]
	private readonly List<ColorSwatch> CjmmmUsyoXc = new List<ColorSwatch>();

	public Action HCmmmLqDDsc;

	private string SoYmmCBMWnh;

	private string FcCmmix0pCu = "";

	private ThemeColorItem BDimmeEeA3I;

	private byte YtZmmlbMKab = 100;

	private byte p6ImmM1jMCO = 110;

	private byte qjomm9sL9V4 = 133;

	internal static object oQVY1t6JP4PRvHIHXbkG;

	public ColumnDisplayThemeSettings WorkingSettings => V8mmxzxkFAW;

	public ObservableCollection<ThemeColorItem> FilteredItems
	{
		[CompilerGenerated]
		get
		{
			return uOamms0uvm7;
		}
	}

	public List<string> Categories
	{
		[CompilerGenerated]
		get
		{
			return DNBmmHRf0Hd;
		}
	}

	public List<ColorSwatch> StandardSwatches
	{
		[CompilerGenerated]
		get
		{
			return CjmmmUsyoXc;
		}
	}

	public bool IsEditingDark
	{
		get
		{
			return V8mmxzxkFAW.Mode == ColumnCanvasThemeMode.Dark;
		}
		set
		{
			if (value && V8mmxzxkFAW.Mode != ColumnCanvasThemeMode.Dark)
			{
				V8mmxzxkFAW.Mode = ColumnCanvasThemeMode.Dark;
				gqqmxtiJlfO("IsEditingDark");
				gqqmxtiJlfO("IsEditingWhite");
				TfxmxYoHEih();
				HCmmmLqDDsc?.Invoke();
			}
		}
	}

	public bool IsEditingWhite
	{
		get
		{
			return V8mmxzxkFAW.Mode == ColumnCanvasThemeMode.White;
		}
		set
		{
			if (value && V8mmxzxkFAW.Mode != ColumnCanvasThemeMode.White)
			{
				V8mmxzxkFAW.Mode = ColumnCanvasThemeMode.White;
				gqqmxtiJlfO("IsEditingWhite");
				gqqmxtiJlfO("IsEditingDark");
				TfxmxYoHEih();
				HCmmmLqDDsc?.Invoke();
			}
		}
	}

	public bool ForceWhiteOnExport
	{
		get
		{
			return V8mmxzxkFAW.ForceWhiteOnExport;
		}
		set
		{
			if (V8mmxzxkFAW.ForceWhiteOnExport != value)
			{
				V8mmxzxkFAW.ForceWhiteOnExport = value;
				gqqmxtiJlfO("ForceWhiteOnExport");
			}
		}
	}

	public string ExportDpiString
	{
		get
		{
			return V8mmxzxkFAW.ExportDpi.ToString(CultureInfo.InvariantCulture);
		}
		set
		{
			if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && (result == 192 || result == 240 || result == 300))
			{
				V8mmxzxkFAW.ExportDpi = result;
				gqqmxtiJlfO("ExportDpiString");
			}
		}
	}

	public string SelectedCategory
	{
		get
		{
			return SoYmmCBMWnh;
		}
		set
		{
			if (SoYmmCBMWnh != value)
			{
				SoYmmCBMWnh = value;
				gqqmxtiJlfO("SelectedCategory");
				TfxmxYoHEih();
			}
		}
	}

	public string SearchText
	{
		get
		{
			return FcCmmix0pCu;
		}
		set
		{
			if (FcCmmix0pCu != value)
			{
				FcCmmix0pCu = value ?? "";
				gqqmxtiJlfO("SearchText");
				TfxmxYoHEih();
			}
		}
	}

	public ThemeColorItem SelectedColorItem
	{
		get
		{
			return BDimmeEeA3I;
		}
		set
		{
			if (BDimmeEeA3I != value)
			{
				BDimmeEeA3I = value;
				gqqmxtiJlfO("SelectedColorItem");
				eT9mxdrjjRb();
			}
		}
	}

	public byte PickerR
	{
		get
		{
			return YtZmmlbMKab;
		}
		set
		{
			if (YtZmmlbMKab != value)
			{
				YtZmmlbMKab = value;
				gqqmxtiJlfO("PickerR");
				osqmxpCi9KQ();
			}
		}
	}

	public byte PickerG
	{
		get
		{
			return p6ImmM1jMCO;
		}
		set
		{
			if (p6ImmM1jMCO != value)
			{
				p6ImmM1jMCO = value;
				gqqmxtiJlfO("PickerG");
				osqmxpCi9KQ();
			}
		}
	}

	public byte PickerB
	{
		get
		{
			return qjomm9sL9V4;
		}
		set
		{
			if (qjomm9sL9V4 != value)
			{
				qjomm9sL9V4 = value;
				gqqmxtiJlfO("PickerB");
				osqmxpCi9KQ();
			}
		}
	}

	public Brush ActivePickerBrush => ColumnThemePalette.U2Wmm81tytl(Color.FromRgb(YtZmmlbMKab, p6ImmM1jMCO, qjomm9sL9V4));

	public event PropertyChangedEventHandler PropertyChanged;

	public ColumnColorConfigViewModel(ColumnDisplayThemeSettings columnDisplayThemeSettings_1)
	{
		V8mmxzxkFAW = (columnDisplayThemeSettings_1 ?? new ColumnDisplayThemeSettings()).Clone();
		HjNmmV540qZ = ColumnDisplayThemeSettings.GetColorItemDescriptors();
		Categories.Add("Tất cả nhóm");
		foreach (ThemeColorDefinition item in HjNmmV540qZ)
		{
			if (!Categories.Contains(item.Category))
			{
				Categories.Add(item.Category);
			}
		}
		SoYmmCBMWnh = Categories[0];
		string[] array = new string[18]
		{
			"#14151B", "#FFFFFF", "#0F172A", "#334155", "#64748B", "#CBD5E1", "#15803D", "#34D399", "#0284C7", "#38BDF8",
			"#2563EB", "#60A5FA", "#D97706", "#FBBF24", "#DC2626", "#F87171", "#7C3AED", "#C084FC"
		};
		foreach (string text in array)
		{
			StandardSwatches.Add(new ColorSwatch
			{
				Hex = text,
				Brush = ColumnThemePalette.OC4mmWe9KVc(text, "#646E85")
			});
		}
		TfxmxYoHEih();
		if (FilteredItems.Count > 0)
		{
			SelectedColorItem = FilteredItems[0];
		}
	}

	public void nj7mxAcFfKe(string string_2)
	{
		if (SelectedColorItem != null && !string.IsNullOrWhiteSpace(string_2))
		{
			ColumnThemeColorSet activeSet = V8mmxzxkFAW.GetActiveSet();
			PropertyInfo property = typeof(ColumnThemeColorSet).GetProperty(SelectedColorItem.PropertyName, BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanWrite)
			{
				property.SetValue(activeSet, string_2, null);
			}
			SelectedColorItem.HexValue = string_2;
			eT9mxdrjjRb();
			HCmmmLqDDsc?.Invoke();
		}
	}

	public void qrVmxFJxWE0()
	{
		if (V8mmxzxkFAW.Mode != ColumnCanvasThemeMode.White)
		{
			V8mmxzxkFAW.DarkSet = ColumnThemeColorSet.CreateDarkDefault();
		}
		else
		{
			V8mmxzxkFAW.WhiteSet = ColumnThemeColorSet.CreateWhiteDefault();
		}
		TfxmxYoHEih();
		HCmmmLqDDsc?.Invoke();
	}

	public void TfxmxYoHEih()
	{
		string AS5vsG9kUqg = SelectedColorItem?.PropertyName;
		FilteredItems.Clear();
		ColumnThemeColorSet activeSet = V8mmxzxkFAW.GetActiveSet();
		string value = (FcCmmix0pCu ?? "").Trim();
		foreach (ThemeColorDefinition item2 in HjNmmV540qZ)
		{
			if ((string.IsNullOrEmpty(SoYmmCBMWnh) || !(SoYmmCBMWnh != "Tất cả nhóm") || !(item2.Category != SoYmmCBMWnh)) && (string.IsNullOrEmpty(value) || item2.DisplayName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 || item2.Category.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				string hexValue = (typeof(ColumnThemeColorSet).GetProperty(item2.PropertyName, BindingFlags.Instance | BindingFlags.Public)?.GetValue(activeSet, null) as string) ?? "#646E85";
				ThemeColorItem item = new ThemeColorItem
				{
					Category = item2.Category,
					PropertyName = item2.PropertyName,
					DisplayName = item2.DisplayName,
					HexValue = hexValue
				};
				FilteredItems.Add(item);
			}
		}
		if (!string.IsNullOrEmpty(AS5vsG9kUqg))
		{
			SelectedColorItem = FilteredItems.FirstOrDefault((ThemeColorItem x) => x.PropertyName == AS5vsG9kUqg) ?? FilteredItems.FirstOrDefault();
		}
		else if (FilteredItems.Count > 0)
		{
			SelectedColorItem = FilteredItems[0];
		}
	}

	private void eT9mxdrjjRb()
	{
		if (SelectedColorItem == null)
		{
			return;
		}
		XEtmmnHSj6d = true;
		try
		{
			Color color = ColumnThemePalette.LZ0mmS4T56B(SelectedColorItem.HexValue, Color.FromRgb(100, 110, 133));
			YtZmmlbMKab = color.R;
			p6ImmM1jMCO = color.G;
			qjomm9sL9V4 = color.B;
			gqqmxtiJlfO("PickerR");
			gqqmxtiJlfO("PickerG");
			gqqmxtiJlfO("PickerB");
			gqqmxtiJlfO("ActivePickerBrush");
		}
		finally
		{
			XEtmmnHSj6d = false;
		}
	}

	private void osqmxpCi9KQ()
	{
		gqqmxtiJlfO("ActivePickerBrush");
		if (!XEtmmnHSj6d && SelectedColorItem != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", YtZmmlbMKab, p6ImmM1jMCO, qjomm9sL9V4);
			ColumnThemeColorSet activeSet = V8mmxzxkFAW.GetActiveSet();
			PropertyInfo property = typeof(ColumnThemeColorSet).GetProperty(SelectedColorItem.PropertyName, BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanWrite)
			{
				property.SetValue(activeSet, text, null);
			}
			SelectedColorItem.HexValue = text;
			HCmmmLqDDsc?.Invoke();
		}
	}

	protected void gqqmxtiJlfO([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool jJOu876JRVFkOnyDBh7q()
	{
		return oQVY1t6JP4PRvHIHXbkG == null;
	}
}
