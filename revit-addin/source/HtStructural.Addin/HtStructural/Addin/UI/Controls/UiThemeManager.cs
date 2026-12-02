using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HtStructural.Addin.UI.Controls;

public static class UiThemeManager
{
	private static ResourceDictionary EAZMhuqC3Q;

	private static readonly object kXOMwhJOvA;

	private static string aQOMQr3gMU;

	private static string LvQM6ZHjvK;

	[CompilerGenerated]
	private static Action<UiThemePalette> dUGMrV0f2X;

	public static readonly IReadOnlyList<UiThemePalette> DQkMXSB5UZ;

	internal static object g2IX6WhIF4lL97hw8abY;

	public static string CurrentPaletteKey
	{
		get
		{
			if (string.IsNullOrEmpty(LvQM6ZHjvK))
			{
				LvQM6ZHjvK = eRxMmx8XXq();
			}
			return LvQM6ZHjvK;
		}
	}

	public static event Action<UiThemePalette> PaletteChanged
	{
		[CompilerGenerated]
		add
		{
			Action<UiThemePalette> action = dUGMrV0f2X;
			Action<UiThemePalette> action2;
			do
			{
				action2 = action;
				Action<UiThemePalette> value2 = (Action<UiThemePalette>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref dUGMrV0f2X, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<UiThemePalette> action = dUGMrV0f2X;
			Action<UiThemePalette> action2;
			do
			{
				action2 = action;
				Action<UiThemePalette> value2 = (Action<UiThemePalette>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref dUGMrV0f2X, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private static Color Hex(string hex)
	{
		return (Color)ColorConverter.ConvertFromString(hex);
	}

	private static string MaWM9KeeIW()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "UiThemeConfig.json");
	}

	public static UiThemePalette BlMMxDg1rl()
	{
		string aIxTbIWL847 = CurrentPaletteKey;
		return DQkMXSB5UZ.FirstOrDefault((UiThemePalette p) => string.Equals(p.Key, aIxTbIWL847, StringComparison.OrdinalIgnoreCase)) ?? DQkMXSB5UZ[0];
	}

	private static string eRxMmx8XXq()
	{
		try
		{
			string path = MaWM9KeeIW();
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path, Encoding.UTF8).Trim();
				foreach (UiThemePalette item in DQkMXSB5UZ)
				{
					if (text.IndexOf("\"" + item.Key + "\"", StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(text, item.Key, StringComparison.OrdinalIgnoreCase))
					{
						return item.Key;
					}
				}
			}
		}
		catch
		{
		}
		return "graphite";
	}

	private static void rXAMjGUCJH(string string_2)
	{
		try
		{
			string path = MaWM9KeeIW();
			string contents = "{\n  \"PaletteKey\": \"" + string_2 + "\"\n}";
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	public static UiThemePalette dLVMNolAL9(string string_2, Window window_0 = null)
	{
		UiThemePalette uiThemePalette2 = DQkMXSB5UZ.FirstOrDefault((UiThemePalette p) => string.Equals(p.Key, string_2, StringComparison.OrdinalIgnoreCase)) ?? DQkMXSB5UZ[0];
		LvQM6ZHjvK = uiThemePalette2.Key;
		rXAMjGUCJH(uiThemePalette2.Key);
		ResourceDictionary resourceDictionary = SYKMJmiw8X();
		if (resourceDictionary != null)
		{
			tg1M3AbPe1(resourceDictionary, uiThemePalette2);
		}
		if (window_0 != null)
		{
			wgOMTbu0EK(window_0, uiThemePalette2);
		}
		if (Application.Current != null)
		{
			tg1M3AbPe1(Application.Current.Resources, uiThemePalette2);
			foreach (Window window in Application.Current.Windows)
			{
				if (window != null && window != window_0)
				{
					wgOMTbu0EK(window, uiThemePalette2);
				}
			}
		}
		dUGMrV0f2X?.Invoke(uiThemePalette2);
		return uiThemePalette2;
	}

	public static UiThemePalette FfeMcem0uS(Window window_0 = null)
	{
		UiThemePalette uiThemePalette2 = BlMMxDg1rl();
		int num = 0;
		for (int i = 0; i < DQkMXSB5UZ.Count; i++)
		{
			if (string.Equals(DQkMXSB5UZ[i].Key, uiThemePalette2.Key, StringComparison.OrdinalIgnoreCase))
			{
				num = i;
				break;
			}
		}
		int index = (num + 1) % DQkMXSB5UZ.Count;
		return dLVMNolAL9(DQkMXSB5UZ[index].Key, window_0);
	}

	public static void wgOMTbu0EK(FrameworkElement frameworkElement_0, UiThemePalette uiThemePalette_0 = null)
	{
		if (frameworkElement_0 != null)
		{
			UiThemePalette uiThemePalette_1 = uiThemePalette_0 ?? BlMMxDg1rl();
			tg1M3AbPe1(frameworkElement_0.Resources, uiThemePalette_1);
		}
	}

	private static void tg1M3AbPe1(ResourceDictionary resourceDictionary_1, UiThemePalette uiThemePalette_0)
	{
		if (resourceDictionary_1 == null || uiThemePalette_0 == null)
		{
			return;
		}
		foreach (ResourceDictionary mergedDictionary in resourceDictionary_1.MergedDictionaries)
		{
			tg1M3AbPe1(mergedDictionary, uiThemePalette_0);
		}
		OyPMZhEuoR(resourceDictionary_1, "PrimaryColor", "PrimaryBrush", uiThemePalette_0.PrimaryColor);
		OyPMZhEuoR(resourceDictionary_1, "PrimaryDarkColor", "PrimaryDarkBrush", uiThemePalette_0.PrimaryDarkColor);
		OyPMZhEuoR(resourceDictionary_1, "PrimaryLightColor", "PrimaryLightBrush", uiThemePalette_0.PrimaryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "PrimaryVeryLightColor", "PrimaryVeryLightBrush", uiThemePalette_0.PrimaryVeryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "AccentColor", "AccentBrush", uiThemePalette_0.AccentColor);
		OyPMZhEuoR(resourceDictionary_1, "AccentDarkColor", "AccentDarkBrush", uiThemePalette_0.AccentDarkColor);
		OyPMZhEuoR(resourceDictionary_1, "AccentLightColor", "AccentLightBrush", uiThemePalette_0.AccentLightColor);
		OyPMZhEuoR(resourceDictionary_1, "AccentVeryLightColor", "AccentVeryLightBrush", uiThemePalette_0.AccentVeryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "CoralAccentColor", "CoralAccentBrush", uiThemePalette_0.PrimaryColor);
		h2PMPBD8ab(resourceDictionary_1, "AccentCoralBrush", uiThemePalette_0.PrimaryColor);
		OyPMZhEuoR(resourceDictionary_1, "CoralAccentDarkColor", "CoralAccentDarkBrush", uiThemePalette_0.PrimaryDarkColor);
		OyPMZhEuoR(resourceDictionary_1, "CoralAccentLightColor", "CoralAccentLightBrush", uiThemePalette_0.PrimaryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "CoralAccentVeryLightColor", "CoralAccentVeryLightBrush", uiThemePalette_0.PrimaryVeryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "SteelNavyBgColor", "SteelNavyBgBrush", uiThemePalette_0.GroupHeaderBgColor);
		OyPMZhEuoR(resourceDictionary_1, "SteelNavyBorderColor", "SteelNavyBorderBrush", uiThemePalette_0.GroupHeaderBorderColor);
		OyPMZhEuoR(resourceDictionary_1, "BorderFocusColor", "BorderFocusBrush", uiThemePalette_0.AccentColor);
		OyPMZhEuoR(resourceDictionary_1, "ModeActiveColor", "ModeActiveBrush", uiThemePalette_0.PrimaryVeryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "ModeActiveBorderColor", "ModeActiveBorderBrush", uiThemePalette_0.AccentColor);
		OyPMZhEuoR(resourceDictionary_1, "TextLinkColor", "TextLinkBrush", uiThemePalette_0.PrimaryLightColor);
		OyPMZhEuoR(resourceDictionary_1, "InfoColor", "InfoBrush", uiThemePalette_0.AccentColor);
		OyPMZhEuoR(resourceDictionary_1, "InfoLightColor", "InfoLightBrush", uiThemePalette_0.AccentVeryLightColor);
	}

	private static void OyPMZhEuoR(ResourceDictionary resourceDictionary_1, object object_2, object object_3, Color color_0)
	{
		if (resourceDictionary_1.Contains(object_2) && (!(resourceDictionary_1[object_2] is Color color) || !(color == color_0)))
		{
			resourceDictionary_1[object_2] = color_0;
		}
		h2PMPBD8ab(resourceDictionary_1, object_3, color_0);
	}

	private static void h2PMPBD8ab(ResourceDictionary resourceDictionary_1, object object_2, Color color_0)
	{
		if (resourceDictionary_1.Contains(object_2) && (!(resourceDictionary_1[object_2] is SolidColorBrush solidColorBrush) || !(solidColorBrush.Color == color_0)))
		{
			if (!(resourceDictionary_1[object_2] is SolidColorBrush solidColorBrush2) || ((Freezable)solidColorBrush2).IsFrozen)
			{
				resourceDictionary_1[object_2] = new SolidColorBrush(color_0);
			}
			else
			{
				solidColorBrush2.Color = color_0;
			}
		}
	}

	public static void K1gMRnZYMU(string string_2)
	{
		if (string.IsNullOrEmpty(string_2))
		{
			throw new ArgumentNullException("assemblyName");
		}
		aQOMQr3gMU = string_2;
		lock (kXOMwhJOvA)
		{
			EAZMhuqC3Q = null;
		}
	}

	public static ResourceDictionary SYKMJmiw8X()
	{
		if (EAZMhuqC3Q != null)
		{
			return EAZMhuqC3Q;
		}
		lock (kXOMwhJOvA)
		{
			if (EAZMhuqC3Q != null)
			{
				return EAZMhuqC3Q;
			}
			try
			{
				Uri source = new Uri("pack://application:,,,/" + aQOMQr3gMU + ";component/UI/Themes/Theme.xaml", UriKind.Absolute);
				EAZMhuqC3Q = new ResourceDictionary
				{
					Source = source
				};
			}
			catch (Exception)
			{
				try
				{
					EAZMhuqC3Q = (ResourceDictionary)Application.LoadComponent(new Uri("/" + aQOMQr3gMU + ";component/UI/Themes/Theme.xaml", UriKind.Relative));
				}
				catch (Exception)
				{
					EAZMhuqC3Q = new ResourceDictionary();
				}
			}
			tg1M3AbPe1(EAZMhuqC3Q, BlMMxDg1rl());
			return EAZMhuqC3Q;
		}
	}

	public static void DPGMDc5tn9(object object_2)
	{
		if (object_2 != null)
		{
			ResourceDictionary resourceDictionary = SYKMJmiw8X();
			if (!((FrameworkElement)object_2).Resources.MergedDictionaries.Contains(resourceDictionary))
			{
				((FrameworkElement)object_2).Resources.MergedDictionaries.Insert(0, resourceDictionary);
			}
			wgOMTbu0EK((FrameworkElement)object_2, BlMMxDg1rl());
			if (resourceDictionary.Contains("WindowBgBrush") && resourceDictionary["WindowBgBrush"] is Brush background)
			{
				((Control)object_2).Background = background;
			}
			if (resourceDictionary.Contains("TextPrimaryBrush") && resourceDictionary["TextPrimaryBrush"] is Brush foreground)
			{
				((Control)object_2).Foreground = foreground;
			}
			return;
		}
		throw new ArgumentNullException("window");
	}

	public static void gZwMbEEwt4()
	{
		if (Application.Current != null)
		{
			ResourceDictionary item = SYKMJmiw8X();
			if (!Application.Current.Resources.MergedDictionaries.Contains(item))
			{
				Application.Current.Resources.MergedDictionaries.Insert(0, item);
			}
		}
	}

	public static void vg3MvAmUu1()
	{
		lock (kXOMwhJOvA)
		{
			EAZMhuqC3Q = null;
		}
	}

	public static T Kk5MBJhYXl<T>(object object_2)
	{
		ResourceDictionary resourceDictionary = SYKMJmiw8X();
		if (resourceDictionary.Contains(object_2))
		{
			object obj = resourceDictionary[object_2];
			if (obj is T)
			{
				return (T)obj;
			}
		}
		return default;
	}

	static UiThemeManager()
	{
		kXOMwhJOvA = new object();
		aQOMQr3gMU = "LSTool";
		DQkMXSB5UZ = new List<UiThemePalette>
		{
			new UiThemePalette
			{
				Key = "graphite",
				DisplayName = "1. Xám Khói (Graphite)",
				DotColor = Hex("#8E96AA"),
				PrimaryColor = Hex("#4A5268"),
				PrimaryDarkColor = Hex("#383E50"),
				PrimaryLightColor = Hex("#CBD5E1"),
				PrimaryVeryLightColor = Hex("#282C37"),
				AccentColor = Hex("#646E85"),
				AccentDarkColor = Hex("#474F63"),
				AccentLightColor = Hex("#94A3B8"),
				AccentVeryLightColor = Hex("#252832"),
				GroupHeaderBgColor = Hex("#1C1E26"),
				GroupHeaderBorderColor = Hex("#2C2F3B"),
				TitleTopColor = Hex("#252832"),
				TitleBottomColor = Hex("#1C1E26")
			},
			new UiThemePalette
			{
				Key = "amber",
				DisplayName = "2. Vàng Hổ Phách (Amber)",
				DotColor = Hex("#D97706"),
				PrimaryColor = Hex("#A35D18"),
				PrimaryDarkColor = Hex("#854A10"),
				PrimaryLightColor = Hex("#FBBF24"),
				PrimaryVeryLightColor = Hex("#332417"),
				AccentColor = Hex("#C67626"),
				AccentDarkColor = Hex("#8F5114"),
				AccentLightColor = Hex("#F59E0B"),
				AccentVeryLightColor = Hex("#261F18"),
				GroupHeaderBgColor = Hex("#211E1B"),
				GroupHeaderBorderColor = Hex("#352E27"),
				TitleTopColor = Hex("#26211D"),
				TitleBottomColor = Hex("#1C1917")
			},
			new UiThemePalette
			{
				Key = "emerald",
				DisplayName = "3. Xanh Lục Bảo (Emerald)",
				DotColor = Hex("#2EA043"),
				PrimaryColor = Hex("#237A4B"),
				PrimaryDarkColor = Hex("#1A5E39"),
				PrimaryLightColor = Hex("#6EE7B7"),
				PrimaryVeryLightColor = Hex("#192E24"),
				AccentColor = Hex("#2E995F"),
				AccentDarkColor = Hex("#1F6B42"),
				AccentLightColor = Hex("#34D399"),
				AccentVeryLightColor = Hex("#182620"),
				GroupHeaderBgColor = Hex("#1B2420"),
				GroupHeaderBorderColor = Hex("#283830"),
				TitleTopColor = Hex("#1D2923"),
				TitleBottomColor = Hex("#161F1B")
			},
			new UiThemePalette
			{
				Key = "copper",
				DisplayName = "4. Đồng Đỏ (Terracotta)",
				DotColor = Hex("#C25E3A"),
				PrimaryColor = Hex("#AA4D30"),
				PrimaryDarkColor = Hex("#8A3B22"),
				PrimaryLightColor = Hex("#FDBA94"),
				PrimaryVeryLightColor = Hex("#331F1B"),
				AccentColor = Hex("#C86242"),
				AccentDarkColor = Hex("#8F3F27"),
				AccentLightColor = Hex("#F97316"),
				AccentVeryLightColor = Hex("#291C19"),
				GroupHeaderBgColor = Hex("#231C1B"),
				GroupHeaderBorderColor = Hex("#382B29"),
				TitleTopColor = Hex("#281E1C"),
				TitleBottomColor = Hex("#1E1716")
			},
			new UiThemePalette
			{
				Key = "indigo",
				DisplayName = "5. Tím Chàm (Indigo)",
				DotColor = Hex("#6366F1"),
				PrimaryColor = Hex("#4C52AD"),
				PrimaryDarkColor = Hex("#3B408C"),
				PrimaryLightColor = Hex("#A5B4FC"),
				PrimaryVeryLightColor = Hex("#22243E"),
				AccentColor = Hex("#636AE0"),
				AccentDarkColor = Hex("#464B9E"),
				AccentLightColor = Hex("#818CF8"),
				AccentVeryLightColor = Hex("#1E2036"),
				GroupHeaderBgColor = Hex("#1D1E2B"),
				GroupHeaderBorderColor = Hex("#2D2F45"),
				TitleTopColor = Hex("#202233"),
				TitleBottomColor = Hex("#181926")
			}
		};
	}

	internal static bool qJ5fpfhIYVT9907DLFB2()
	{
		return g2IX6WhIF4lL97hw8abY == null;
	}
}
