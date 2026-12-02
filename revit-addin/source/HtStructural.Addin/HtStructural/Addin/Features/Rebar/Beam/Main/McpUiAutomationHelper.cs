using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public static class McpUiAutomationHelper
{
	public sealed class vaEAerP4tslDMT3ybVHx
	{
		[CompilerGenerated]
		private int aLBP4zqj0Qy = 1;

		[CompilerGenerated]
		private int LgrPoV21Evr = 2;

		[CompilerGenerated]
		private int C41PonHknJV = 18;

		[CompilerGenerated]
		private string yGfPosdEwck = "D18";

		private static object sfVDKP01XYKudw77RJIw;

		public int LayerIndex
		{
			[CompilerGenerated]
			get
			{
				return aLBP4zqj0Qy;
			}
			[CompilerGenerated]
			set
			{
				aLBP4zqj0Qy = value;
			}
		}

		public int Quantity
		{
			[CompilerGenerated]
			get
			{
				return LgrPoV21Evr;
			}
			[CompilerGenerated]
			set
			{
				LgrPoV21Evr = value;
			}
		}

		public int DiameterMm
		{
			[CompilerGenerated]
			get
			{
				return C41PonHknJV;
			}
			[CompilerGenerated]
			set
			{
				C41PonHknJV = value;
			}
		}

		public string DiameterStr
		{
			[CompilerGenerated]
			get
			{
				return yGfPosdEwck;
			}
			[CompilerGenerated]
			set
			{
				yGfPosdEwck = value;
			}
		}

		internal static bool DeR1uL010yFQxTCEFmx6()
		{
			return sfVDKP01XYKudw77RJIw == null;
		}
	}

	public sealed class NPp0wUPoHKs6w2uTPBXE
	{
		[CompilerGenerated]
		private int NnQPoUjjP6P = 8;

		[CompilerGenerated]
		private string f10PoL2wyXm = "D8";

		[CompilerGenerated]
		private double rFZPoCYII37 = 100.0;

		[CompilerGenerated]
		private double veBPoi8GZgM = 200.0;

		[CompilerGenerated]
		private bool AmVPoed3nrf;

		internal static object n0a2Ag01fiEqISQPsKmo;

		public int DiameterMm
		{
			[CompilerGenerated]
			get
			{
				return NnQPoUjjP6P;
			}
			[CompilerGenerated]
			set
			{
				NnQPoUjjP6P = value;
			}
		}

		public string DiameterStr
		{
			[CompilerGenerated]
			get
			{
				return f10PoL2wyXm;
			}
			[CompilerGenerated]
			set
			{
				f10PoL2wyXm = value;
			}
		}

		public double SpacingSupport
		{
			[CompilerGenerated]
			get
			{
				return rFZPoCYII37;
			}
			[CompilerGenerated]
			set
			{
				rFZPoCYII37 = value;
			}
		}

		public double SpacingCenter
		{
			[CompilerGenerated]
			get
			{
				return veBPoi8GZgM;
			}
			[CompilerGenerated]
			set
			{
				veBPoi8GZgM = value;
			}
		}

		public bool IsUniform
		{
			[CompilerGenerated]
			get
			{
				return AmVPoed3nrf;
			}
			[CompilerGenerated]
			set
			{
				AmVPoed3nrf = value;
			}
		}

		internal static bool W3HHSa01Iv8P0xWj1rVU()
		{
			return n0a2Ag01fiEqISQPsKmo == null;
		}
	}

	private static readonly ConcurrentDictionary<string, MethodInfo> PNAClYWdE4E;

	private static readonly ConcurrentDictionary<string, PropertyInfo> TCDCld8UUEI;

	private static readonly ConcurrentDictionary<string, FieldInfo> KJcClpdycnK;

	internal static object XQ8VLawKsSU9Glva6TKw;

	public static T TaGClwl7JjL<T>(Func<T> func_0)
	{
		Application current = Application.Current;
		Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
		if (val == null || val.CheckAccess())
		{
			return func_0();
		}
		return val.Invoke<T>(func_0, (DispatcherPriority)10);
	}

	public static void rORCl6dDccV(Action action_0)
	{
		Application current = Application.Current;
		Dispatcher val = ((current != null) ? ((DispatcherObject)current).Dispatcher : null);
		if (val == null || val.CheckAccess())
		{
			action_0();
		}
		else
		{
			val.Invoke(action_0, (DispatcherPriority)10);
		}
	}

	public static void J7iClrhDxfR()
	{
		try
		{
			Application current = Application.Current;
			Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
			if (val != null)
			{
				val.Invoke((Action)(() =>
				{
				}), (DispatcherPriority)6);
				val.Invoke((Action)(() =>
				{
				}), (DispatcherPriority)4);
			}
		}
		catch
		{
		}
	}

	public static T caEClXO7P4U<T>() where T : Window
	{
		return TaGClwl7JjL(() =>
		{
			if (Application.Current?.Windows == null)
			{
				return (T)null;
			}
			foreach (Window window in Application.Current.Windows)
			{
				if (window is T val && val.IsLoaded && val.IsVisible)
				{
					return val;
				}
			}
			foreach (Window window2 in Application.Current.Windows)
			{
				if (window2 is T result)
				{
					return result;
				}
			}
			return (T)null;
		});
	}

	public static object P3SCl2S5AqM(object object_1, Type type_0, string string_0, params object[] args)
	{
		if (type_0 == null && object_1 == null)
		{
			return null;
		}
		Type type = type_0 ?? object_1.GetType();
		int dSMPoxjZxWP = args?.Length ?? 0;
		string key = type.FullName + "::" + string_0 + "#" + dSMPoxjZxWP.ToString(CultureInfo.InvariantCulture);
		if (!PNAClYWdE4E.TryGetValue(key, out var value))
		{
			List<MethodInfo> source = (from m in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
				where string.Equals(m.Name, string_0, StringComparison.Ordinal)
				select m).ToList();
			value = source.FirstOrDefault((MethodInfo m) => m.GetParameters().Length == dSMPoxjZxWP) ?? source.FirstOrDefault();
			if (value != null)
			{
				PNAClYWdE4E[key] = value;
			}
		}
		if (value == null)
		{
			throw new MissingMethodException(type.FullName, string_0);
		}
		return value.Invoke(object_1, args);
	}

	public static T kGCClfegoaH<T>(object object_1, string string_0, T gparam_0 = default(T))
	{
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return gparam_0;
		}
		Type type = object_1.GetType();
		string key = type.FullName + "::" + string_0;
		try
		{
			if (!TCDCld8UUEI.TryGetValue(key, out var value))
			{
				value = type.GetProperty(string_0, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (value != null)
				{
					TCDCld8UUEI[key] = value;
				}
			}
			if (value != null)
			{
				object value2 = value.GetValue(object_1, null);
				if (!(value2 is T result))
				{
					if (value2 == null)
					{
						return gparam_0;
					}
					return (T)Convert.ChangeType(value2, typeof(T), CultureInfo.InvariantCulture);
				}
				return result;
			}
			if (!KJcClpdycnK.TryGetValue(key, out var value3))
			{
				value3 = type.GetField(string_0, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (value3 != null)
				{
					KJcClpdycnK[key] = value3;
				}
			}
			if (value3 != null)
			{
				object value4 = value3.GetValue(object_1);
				if (value4 is T result2)
				{
					return result2;
				}
				if (value4 != null)
				{
					return (T)Convert.ChangeType(value4, typeof(T), CultureInfo.InvariantCulture);
				}
			}
		}
		catch
		{
		}
		return gparam_0;
	}

	public static bool eZpClSf3RCv(object object_1, string string_0, object object_2)
	{
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		Type type = object_1.GetType();
		string key = type.FullName + "::" + string_0;
		try
		{
			if (!TCDCld8UUEI.TryGetValue(key, out var value))
			{
				value = type.GetProperty(string_0, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (value != null)
				{
					TCDCld8UUEI[key] = value;
				}
			}
			if (value != null && value.CanWrite)
			{
				value.SetValue(object_1, object_2, null);
				return true;
			}
			if (!KJcClpdycnK.TryGetValue(key, out var value2))
			{
				value2 = type.GetField(string_0, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (value2 != null)
				{
					KJcClpdycnK[key] = value2;
				}
			}
			if (value2 != null)
			{
				value2.SetValue(object_1, object_2);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static FrameworkElement NpDClWJhRrY(object object_1, string string_0)
	{
		if (object_1 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		if (object_1 is FrameworkElement frameworkElement)
		{
			if (string.Equals(frameworkElement.Name, string_0, StringComparison.OrdinalIgnoreCase))
			{
				return frameworkElement;
			}
			try
			{
				if (frameworkElement.FindName(string_0) is FrameworkElement result)
				{
					return result;
				}
			}
			catch
			{
			}
		}
		Queue<DependencyObject> queue = new Queue<DependencyObject>();
		queue.Enqueue((DependencyObject)object_1);
		while (queue.Count > 0)
		{
			DependencyObject reference = queue.Dequeue();
			int num = 0;
			try
			{
				num = VisualTreeHelper.GetChildrenCount(reference);
			}
			catch
			{
			}
			for (int i = 0; i < num; i++)
			{
				DependencyObject val = null;
				try
				{
					val = VisualTreeHelper.GetChild(reference, i);
				}
				catch
				{
				}
				if (val != null)
				{
					if (val is FrameworkElement frameworkElement2 && string.Equals(frameworkElement2.Name, string_0, StringComparison.OrdinalIgnoreCase))
					{
						return frameworkElement2;
					}
					queue.Enqueue(val);
				}
			}
		}
		return null;
	}

	public static string LVRCl8WY4qv(Window window_0, string string_0 = null, string string_1 = "BeamV1")
	{
		if (window_0 != null)
		{
			return TaGClwl7JjL(() =>
			{
				//IL_0139: Unknown result type (might be due to invalid IL or missing references)
				//IL_0179: Unknown result type (might be due to invalid IL or missing references)
				try
				{
					if (window_0.WindowState == WindowState.Minimized)
					{
						window_0.WindowState = WindowState.Normal;
					}
					window_0.UpdateLayout();
					J7iClrhDxfR();
					FrameworkElement frameworkElement = null;
					if (!string.IsNullOrWhiteSpace(string_0))
					{
						frameworkElement = NpDClWJhRrY(window_0, string_0);
						if (frameworkElement != null)
						{
							frameworkElement.UpdateLayout();
							if (!(frameworkElement.ActualWidth >= 30.0) || frameworkElement.ActualHeight < 30.0)
							{
								frameworkElement = null;
							}
						}
					}
					if (frameworkElement == null)
					{
						frameworkElement = window_0;
					}
					double num = frameworkElement.ActualWidth;
					double num2 = frameworkElement.ActualHeight;
					if (!(num >= 20.0) || num2 < 20.0)
					{
						num = Math.Max(800.0, (window_0.Width <= 0.0) ? 1280.0 : window_0.Width);
						num2 = Math.Max(500.0, (window_0.Height <= 0.0) ? 760.0 : window_0.Height);
					}
					double num3 = 1.25;
					int pixelWidth = Math.Max(64, (int)Math.Round(num * num3));
					int pixelHeight = Math.Max(64, (int)Math.Round(num2 * num3));
					DrawingVisual drawingVisual = new DrawingVisual();
					using (DrawingContext drawingContext = drawingVisual.RenderOpen())
					{
						drawingContext.DrawRectangle(new SolidColorBrush(System.Windows.Media.Color.FromRgb(24, 25, 32)), null, new Rect(0.0, 0.0, num, num2));
						VisualBrush brush = new VisualBrush(frameworkElement)
						{
							Stretch = Stretch.Fill,
							AlignmentX = AlignmentX.Left,
							AlignmentY = AlignmentY.Top
						};
						drawingContext.DrawRectangle(brush, null, new Rect(0.0, 0.0, num, num2));
					}
					RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, 96.0 * num3, 96.0 * num3, PixelFormats.Pbgra32);
					renderTargetBitmap.Render(drawingVisual);
					string text = Path.Combine(Path.GetTempPath(), "HtAi_Previews");
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					string value = Regex.Replace(string_1 ?? "Preview", "[^A-Za-z0-9_\\-]", "_");
					string text2 = Path.Combine(text, $"{value}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
					PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder
					{
						Frames = { BitmapFrame.Create(renderTargetBitmap) }
					};
					using (FileStream stream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						pngBitmapEncoder.Save(stream);
					}
					return (!File.Exists(text2)) ? null : text2;
				}
				catch
				{
					return (string)null;
				}
			});
		}
		return null;
	}

	public static List<vaEAerP4tslDMT3ybVHx> AmDCl5nVUZp(string string_0, IList<string> ilist_0 = null, int int_0 = 1)
	{
		List<vaEAerP4tslDMT3ybVHx> list = new List<vaEAerP4tslDMT3ybVHx>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim();
			if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "none", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "tat", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "khong", StringComparison.OrdinalIgnoreCase))
			{
				return list;
			}
			string[] array = text.Split(new char[2] { '+', ';' }, StringSplitOptions.RemoveEmptyEntries);
			int num = Math.Max(1, int_0);
			string[] array2 = array;
			foreach (string obj in array2)
			{
				string text2 = obj.Trim();
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				if (string.Equals(text2, "0", StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "none", StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "-", StringComparison.OrdinalIgnoreCase))
				{
					num++;
					continue;
				}
				int HhoPo3M9ga4 = num;
				string input = RRSClgMDhTY(text2);
				Match match = Regex.Match(input, "^(?:\\(?l(?:op)?\\s*(\\d+)\\)?\\s*[:\\-=\\s]+)(.+)$", RegexOptions.IgnoreCase);
				if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
				{
					Match match2 = Regex.Match(input, "^(.+?)\\s*(?:\\(\\s*l(?:op)?\\s*(\\d+)\\s*\\)|l(?:op)?\\s*(\\d+))$", RegexOptions.IgnoreCase);
					if (match2.Success && int.TryParse(string.IsNullOrEmpty(match2.Groups[2].Value) ? match2.Groups[3].Value : match2.Groups[2].Value, out var result2))
					{
						HhoPo3M9ga4 = Math.Max(1, result2);
						text2 = match2.Groups[1].Value.Trim();
					}
				}
				else
				{
					HhoPo3M9ga4 = Math.Max(1, result);
					text2 = match.Groups[2].Value.Trim();
				}
				Match match3 = Regex.Match(text2, "^(\\d+)\\s*([A-Za-z0-9_\\-øØΦφ]*?)(\\d+)$", RegexOptions.IgnoreCase);
				int result3 = 2;
				int result4 = 18;
				string text3 = null;
				if (!match3.Success)
				{
					Match match4 = Regex.Match(text2, "(\\d+)\\s*(?:[dDtTfFøØΦφ]|phi|PHI|\\s+|x|X)\\s*(\\d+)", RegexOptions.IgnoreCase);
					if (!match4.Success)
					{
						Match match5 = Regex.Match(text2, "(?:[dDtTfFøØΦφ]|phi)?\\s*(\\d+)", RegexOptions.IgnoreCase);
						if (!match5.Success || !int.TryParse(match5.Groups[1].Value, out var result5))
						{
							continue;
						}
						result4 = result5;
						result3 = 2;
					}
					else
					{
						int.TryParse(match4.Groups[1].Value, out result3);
						int.TryParse(match4.Groups[2].Value, out result4);
					}
				}
				else
				{
					int.TryParse(match3.Groups[1].Value, out result3);
					int.TryParse(match3.Groups[3].Value, out result4);
					string text4 = (match3.Groups[2].Value ?? "").Trim();
					if (!string.IsNullOrEmpty(text4) && !string.Equals(text4, "x", StringComparison.OrdinalIgnoreCase))
					{
						string b = text4 + match3.Groups[3].Value;
						if (ilist_0 != null)
						{
							for (int j = 0; j < ilist_0.Count; j++)
							{
								if (string.Equals(ilist_0[j], b, StringComparison.OrdinalIgnoreCase))
								{
									text3 = ilist_0[j];
									break;
								}
							}
						}
					}
				}
				result3 = Math.Max(1, result3);
				int num2 = ((result4 <= 0) ? MSGCl7H316x(result4) : result4);
				string diameterStr = (string.IsNullOrEmpty(text3) ? D7oClOPmiUA(num2, ilist_0) : text3);
				if (ilist_0 == null || ilist_0.Count == 0)
				{
					num2 = MSGCl7H316x(result4);
					diameterStr = "D" + num2.ToString(CultureInfo.InvariantCulture);
				}
				list.RemoveAll((vaEAerP4tslDMT3ybVHx x) => x.LayerIndex == HhoPo3M9ga4);
				list.Add(new vaEAerP4tslDMT3ybVHx
				{
					LayerIndex = HhoPo3M9ga4,
					Quantity = result3,
					DiameterMm = num2,
					DiameterStr = diameterStr
				});
				num = HhoPo3M9ga4 + 1;
			}
			return list;
		}
		return list;
	}

	public static void CEACluArFK2(string string_0, out int? nullable_0, out int? nullable_1)
	{
		nullable_0 = null;
		nullable_1 = null;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string input = RRSClgMDhTY(string_0).ToLowerInvariant();
			Match match = Regex.Match(input, "(?:gia\\s*cuong|gc)\\s*(?:goi\\s*(?:\\/|va|,|\\-)\\s*nhip|ca\\s*goi\\s*va\\s*nhip)?[^.;\\n]{0,25}?\\blop\\s*([123])(?![dDtTfFøØ]\\d)");
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
			{
				nullable_0 = result;
				nullable_1 = result;
			}
			Match match2 = Regex.Match(input, "(?:gia\\s*cuong\\s*(?:goi|tren)|gc\\s*(?:goi|tren))\\s*(?:o|tai|sang|vao|nam\\s*o)?\\s*lop\\s*([123])(?![dDtTfFøØ]\\d)");
			if (match2.Success && int.TryParse(match2.Groups[1].Value, out var result2))
			{
				nullable_0 = result2;
			}
			Match match3 = Regex.Match(input, "(?:gia\\s*cuong\\s*(?:nhip|bung|duoi)|gc\\s*(?:nhip|bung|duoi))\\s*(?:o|tai|sang|vao|nam\\s*o)?\\s*lop\\s*([123])(?![dDtTfFøØ]\\d)");
			if (match3.Success && int.TryParse(match3.Groups[1].Value, out var result3))
			{
				nullable_1 = result3;
			}
		}
	}

	public static NPp0wUPoHKs6w2uTPBXE ebTCl1n93IP(string string_0, IList<string> ilist_0 = null)
	{
		NPp0wUPoHKs6w2uTPBXE nPp0wUPoHKs6w2uTPBXE = new NPp0wUPoHKs6w2uTPBXE();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string input = string_0.Trim();
			Match match = Regex.Match(input, "(?:[dDtTfFøØΦφ]|phi)?\\s*(\\d{1,2})\\s*[aAsS@\\-]\\s*(\\d{2,4})(?:\\s*[/\\-]\\s*(\\d{2,4}))?", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				Match match2 = Regex.Match(input, "[aAsS@]?\\s*(\\d{2,4})(?:\\s*[/\\-]\\s*(\\d{2,4}))?", RegexOptions.IgnoreCase);
				if (!match2.Success || !double.TryParse(match2.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result >= 40.0))
				{
					nPp0wUPoHKs6w2uTPBXE.DiameterStr = D7oClOPmiUA(8, ilist_0);
				}
				else
				{
					nPp0wUPoHKs6w2uTPBXE.DiameterMm = 8;
					nPp0wUPoHKs6w2uTPBXE.DiameterStr = D7oClOPmiUA(8, ilist_0);
					nPp0wUPoHKs6w2uTPBXE.SpacingSupport = Math.Max(40.0, Math.Min(500.0, result));
					if (!match2.Groups[2].Success || !double.TryParse(match2.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
					{
						nPp0wUPoHKs6w2uTPBXE.SpacingCenter = nPp0wUPoHKs6w2uTPBXE.SpacingSupport;
						nPp0wUPoHKs6w2uTPBXE.IsUniform = true;
					}
					else
					{
						nPp0wUPoHKs6w2uTPBXE.SpacingCenter = Math.Max(40.0, Math.Min(500.0, result2));
						nPp0wUPoHKs6w2uTPBXE.IsUniform = Math.Abs(nPp0wUPoHKs6w2uTPBXE.SpacingSupport - nPp0wUPoHKs6w2uTPBXE.SpacingCenter) < 1.0;
					}
				}
				return nPp0wUPoHKs6w2uTPBXE;
			}
			int int_ = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
			double val = double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
			nPp0wUPoHKs6w2uTPBXE.DiameterMm = MSGCl7H316x(int_);
			nPp0wUPoHKs6w2uTPBXE.DiameterStr = D7oClOPmiUA(nPp0wUPoHKs6w2uTPBXE.DiameterMm, ilist_0);
			nPp0wUPoHKs6w2uTPBXE.SpacingSupport = Math.Max(40.0, Math.Min(500.0, val));
			if (!match.Groups[3].Success || !double.TryParse(match.Groups[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
			{
				nPp0wUPoHKs6w2uTPBXE.SpacingCenter = nPp0wUPoHKs6w2uTPBXE.SpacingSupport;
				nPp0wUPoHKs6w2uTPBXE.IsUniform = true;
			}
			else
			{
				nPp0wUPoHKs6w2uTPBXE.SpacingCenter = Math.Max(40.0, Math.Min(500.0, result3));
				nPp0wUPoHKs6w2uTPBXE.IsUniform = Math.Abs(nPp0wUPoHKs6w2uTPBXE.SpacingSupport - nPp0wUPoHKs6w2uTPBXE.SpacingCenter) < 1.0;
			}
			return nPp0wUPoHKs6w2uTPBXE;
		}
		nPp0wUPoHKs6w2uTPBXE.DiameterStr = D7oClOPmiUA(8, ilist_0);
		return nPp0wUPoHKs6w2uTPBXE;
	}

	public static int MSGCl7H316x(int int_0)
	{
		int[] array = new int[15]
		{
			6, 8, 10, 12, 14, 16, 18, 20, 22, 25,
			28, 30, 32, 36, 40
		};
		int result = array[0];
		int num = int.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = Math.Abs(array[i] - int_0);
			if (num2 < num)
			{
				num = num2;
				result = array[i];
			}
		}
		return result;
	}

	public static string D7oClOPmiUA(int int_0, IList<string> ilist_0)
	{
		string result = "D" + int_0.ToString(CultureInfo.InvariantCulture);
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return result;
		}
		string b = "D" + int_0.ToString(CultureInfo.InvariantCulture);
		for (int i = 0; i < ilist_0.Count; i++)
		{
			string text = ilist_0[i];
			if (string.Equals(text, b, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		for (int j = 0; j < ilist_0.Count; j++)
		{
			string text2 = ilist_0[j];
			if (!string.IsNullOrWhiteSpace(text2))
			{
				Match match = Regex.Match(text2, "(\\d+)");
				if (match.Success && int.TryParse(match.Groups[1].Value, out var result2) && result2 == int_0)
				{
					return text2;
				}
			}
		}
		return result;
	}

	public static string RVuClqNxJEY(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return string.Empty;
		}
		return string_0.Trim().Replace(" ", "").ToUpperInvariant();
	}

	public static string RRSClgMDhTY(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		string text = string_0.ToLowerInvariant().Replace('đ', 'd').Replace('Đ', 'd')
			.Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
	}

	public static string nc2Clav2mJt(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return string.Empty;
		}
		string text = RRSClgMDhTY(string_0).Trim().ToLowerInvariant();
		if (text == "all" || text.IndexOf("tat ca", StringComparison.Ordinal) >= 0)
		{
			return "ALL";
		}
		if (text.IndexOf("mai", StringComparison.Ordinal) < 0 && text.IndexOf("roof", StringComparison.Ordinal) < 0 && !(text == "m"))
		{
			if (text.IndexOf("mong", StringComparison.Ordinal) >= 0 || text.IndexOf("found", StringComparison.Ordinal) >= 0 || text.IndexOf("foot", StringComparison.Ordinal) >= 0)
			{
				return "MONG";
			}
			if (text.IndexOf("tum", StringComparison.Ordinal) >= 0 || text.IndexOf("ap mai", StringComparison.Ordinal) >= 0)
			{
				return "TUM";
			}
			if (text.IndexOf("lung", StringComparison.Ordinal) < 0 && text.IndexOf("mezz", StringComparison.Ordinal) < 0)
			{
				if (text.IndexOf("tret", StringComparison.Ordinal) >= 0 || text.IndexOf("ground", StringComparison.Ordinal) >= 0)
				{
					return "T1";
				}
				Match match = Regex.Match(text, "(?:ham|basement|bsmt|b)\\s*[\\.\\-_]?\\s*(\\d+)");
				if (!match.Success)
				{
					if (text.IndexOf("ham", StringComparison.Ordinal) < 0)
					{
						Match match2 = Regex.Match(text, "(?:tang|lau|level|lvl|floor|fl|t)\\s*[\\.\\-_]?\\s*(\\d+)");
						if (!match2.Success)
						{
							Match match3 = Regex.Match(text, "^(\\d+)\\s*(?:f|fl)?$");
							if (match3.Success)
							{
								return "T" + match3.Groups[1].Value;
							}
							return Regex.Replace(text, "[\\s\\.\\-_]+", "").ToUpperInvariant();
						}
						return "T" + match2.Groups[1].Value;
					}
					return "B1";
				}
				return "B" + match.Groups[1].Value;
			}
			return "LUNG";
		}
		return "MAI";
	}

	public static bool XKdClKXXd59(string string_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return true;
		}
		string text = nc2Clav2mJt(string_1);
		if (string.IsNullOrEmpty(text) || text == "ALL")
		{
			return true;
		}
		string text2 = nc2Clav2mJt(string_0);
		if (!string.IsNullOrEmpty(text2))
		{
			if (!string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
			{
				string text3 = RRSClgMDhTY(string_0 ?? string.Empty).Trim();
				string text4 = RRSClgMDhTY(string_1).Trim();
				if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
				{
					if (string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					if (text3.IndexOf(text4, StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static string v2XClETQ4xw(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string input = RRSClgMDhTY(string_0).ToLowerInvariant();
			Match match = Regex.Match(input, "\\b(?:tang|lau|level|floor)\\s*[\\.\\-_]?\\s*(\\d+)\\b");
			if (match.Success)
			{
				return "T" + match.Groups[1].Value;
			}
			Match match2 = Regex.Match(input, "\\bt(\\d)\\b");
			if (!match2.Success)
			{
				if (!Regex.IsMatch(input, "\\b(?:tang\\s+mai|dam\\s+mai)\\b"))
				{
					if (Regex.IsMatch(input, "\\b(?:tang\\s+mong|dam\\s+mong|da\\s+kieng)\\b"))
					{
						return "MÓNG";
					}
					if (Regex.IsMatch(input, "\\b(?:tang\\s+tret)\\b"))
					{
						return "T1";
					}
					return null;
				}
				return "MÁI";
			}
			return "T" + match2.Groups[1].Value;
		}
		return null;
	}

	public static double? RepCl4nx7eH(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = RRSClgMDhTY(string_0).ToLowerInvariant();
			if (text.Contains("gia cuong") || text.Contains("tang cuong"))
			{
				Match match = Regex.Match(text, "(?:nhip|chieu\\s*dai\\s*nhip|ln)\\s*(?:co\\s*chieu\\s*dai\\s*)?(?:<|<=|nho\\s*hon|be\\s*hon|duoi|ngan\\s*hon|>|>=|lon\\s*hon|tren|tu)\\s*(\\d+(?:[.,]\\d+)?)\\s*(mm|m)?\\b");
				if (!match.Success)
				{
					match = Regex.Match(text, "(?:<|<=|nho\\s*hon|be\\s*hon|duoi|ngan\\s*hon)\\s*(\\d+(?:[.,]\\d+)?)\\s*(mm|m)?\\s*(?:thi\\s*)?(?:ko|khong|bo)\\s*(?:bo\\s*tri|dat|rai)?\\s*(?:thep\\s*)?(?:gia\\s*cuong|tang\\s*cuong)");
				}
				if (match.Success)
				{
					if (!double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
					{
						return null;
					}
					string text2 = ((!match.Groups[2].Success) ? "" : match.Groups[2].Value.Trim());
					if (text2 == "m" || (string.IsNullOrEmpty(text2) && result <= 15.0))
					{
						result *= 1000.0;
					}
					if (result < 500.0 || !(result <= 6000.0))
					{
						return null;
					}
					return result;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static void gqFClo8PBca(string string_0, out string string_1, out string string_2, out string string_3, out string string_4, out string string_5)
	{
		string_1 = null;
		string_2 = null;
		string_3 = null;
		string_4 = null;
		string_5 = null;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		string text = RRSClgMDhTY(string_0).ToLowerInvariant();
		Match match = Regex.Match(text, "\\b([dt]?\\s*\\d{1,2}\\s*[a@]\\s*\\d{2,3}(?:\\s*[/\\-]\\s*\\d{2,3})?)\\b");
		if (match.Success)
		{
			string text2 = Regex.Replace(match.Groups[1].Value, "\\s+", "");
			text2 = ((!text2.StartsWith("d", StringComparison.OrdinalIgnoreCase) && !text2.StartsWith("t", StringComparison.OrdinalIgnoreCase)) ? ("D" + text2) : ("D" + text2.Substring(1)));
			string_5 = text2.Replace('@', 'a').Replace('A', 'a');
		}
		string input = text;
		string text3 = string.Empty;
		Match match2 = Regex.Match(text, "\\b(?:gia\\s*cuong|tang\\s*cuong)\\b");
		if (match2.Success)
		{
			input = text.Substring(0, match2.Index);
			text3 = text.Substring(match2.Index);
		}
		Regex regex = new Regex("\\b([1-9]\\d?)\\s*[dt]\\s*(10|12|14|16|18|20|22|25|28|30|32|36|40)(?![a@\\d])\\b", RegexOptions.IgnoreCase);
		MatchCollection matchCollection = regex.Matches(input);
		if (matchCollection.Count < 2)
		{
			if (matchCollection.Count == 1)
			{
				string_2 = (string_1 = matchCollection[0].Groups[1].Value + "D" + matchCollection[0].Groups[2].Value);
			}
		}
		else
		{
			string_1 = matchCollection[0].Groups[1].Value + "D" + matchCollection[0].Groups[2].Value;
			string_2 = matchCollection[1].Groups[1].Value + "D" + matchCollection[1].Groups[2].Value;
		}
		if (string.IsNullOrWhiteSpace(text3))
		{
			return;
		}
		MatchCollection matchCollection2 = regex.Matches(text3);
		if (matchCollection2.Count < 2)
		{
			if (matchCollection2.Count == 1)
			{
				string text4 = matchCollection2[0].Groups[1].Value + "D" + matchCollection2[0].Groups[2].Value;
				bool flag = text3.Contains("goi") || text3.Contains("tren");
				bool flag2 = text3.Contains("nhip") || text3.Contains("duoi");
				if (flag && !flag2)
				{
					string_3 = text4;
					string_4 = "none";
				}
				else if (!flag2 || flag)
				{
					string_3 = text4;
					string_4 = text4;
				}
				else
				{
					string_3 = "none";
					string_4 = text4;
				}
			}
		}
		else
		{
			string_3 = matchCollection2[0].Groups[1].Value + "D" + matchCollection2[0].Groups[2].Value;
			string_4 = matchCollection2[1].Groups[1].Value + "D" + matchCollection2[1].Groups[2].Value;
		}
	}

	public static bool c7BClkCvESD(object object_1, object object_2, out string string_0, out string string_1)
	{
		string_0 = null;
		string_1 = null;
		return false;
	}

	public static bool jCuClARhPt6(BeamGroupModel beamGroupModel_0, HashSet<string> hashSet_0, HashSet<long> hashSet_1, string string_0)
	{
		if (beamGroupModel_0 != null)
		{
			if (string.IsNullOrWhiteSpace(string_0) || XKdClKXXd59(beamGroupModel_0.LevelName, string_0))
			{
				bool flag = hashSet_1 != null && hashSet_1.Count > 0;
				bool flag2 = hashSet_0 != null && hashSet_0.Count > 0;
				if (flag || flag2)
				{
					if (flag)
					{
						if (beamGroupModel_0.HostElement != null && hashSet_1.Contains(beamGroupModel_0.HostElement.Id.bqynAg4Pog4()))
						{
							return true;
						}
						if (beamGroupModel_0.BeamElementIds != null && beamGroupModel_0.BeamElementIds.Any((ElementId id) => id != null && hashSet_1.Contains(id.bqynAg4Pog4())))
						{
							return true;
						}
						if (beamGroupModel_0.Spans != null)
						{
							foreach (BeamSpanModel span in beamGroupModel_0.Spans)
							{
								if (span?.BeamElement == null || !hashSet_1.Contains(span.BeamElement.Id.bqynAg4Pog4()))
								{
									if (span?.AdditionalBeamElements != null && span.AdditionalBeamElements.Any((Element e) => e != null && hashSet_1.Contains(e.Id.bqynAg4Pog4())))
									{
										return true;
									}
									continue;
								}
								return true;
							}
						}
					}
					if (flag2)
					{
						string text = RVuClqNxJEY(beamGroupModel_0.Name);
						if (!string.IsNullOrEmpty(text))
						{
							if (hashSet_0.Contains(text))
							{
								return true;
							}
							string[] array = beamGroupModel_0.Name.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
							for (int num = 0; num < array.Length; num++)
							{
								string item = RVuClqNxJEY(array[num]);
								if (hashSet_0.Contains(item))
								{
									return true;
								}
							}
						}
						if (beamGroupModel_0.Spans != null)
						{
							foreach (BeamSpanModel span2 in beamGroupModel_0.Spans)
							{
								if (span2 != null)
								{
									string text2 = RVuClqNxJEY(span2.Mark);
									if (!string.IsNullOrEmpty(text2) && hashSet_0.Contains(text2))
									{
										return true;
									}
								}
							}
						}
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool YWXClFwcB3w(string string_0, out string string_1, out string string_2)
	{
		string_1 = string.Empty;
		string_2 = "{}";
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		string text = RRSClgMDhTY(string_0).ToLowerInvariant();
		if (!text.Contains("bo tri") && !text.Contains("rai thep") && !text.Contains("ve thep") && !text.Contains("tinh chinh") && !text.Contains("sua ") && !text.Contains("doi ") && !text.Contains("uu tien") && !text.Contains("canh dai") && !text.Contains("canh ngan") && !text.Contains("phuong an") && !text.Contains("de xuat") && !Regex.IsMatch(text, "\\b\\d{1,2}\\s*(?:d|phi|\\u03c6|t)\\s*\\d{2}\\b", RegexOptions.IgnoreCase))
		{
			if (text.Contains("xuat cad") || text.Contains("autocad") || text.Contains("dwg"))
			{
				JObject jObject = new JObject
				{
					["mode"] = "export_autocad_dwg",
					["apply_scope"] = "all",
					["shop_layout_mode"] = ((!text.Contains("ma tran") && !text.Contains("matrix")) ? "SingleColumnDetailed" : "MultiColumnMatrix"),
					["capture_preview"] = true
				};
				string_1 = "revit_column_v1_export_shop_drawing";
				string_2 = jObject.ToString(Formatting.None);
				return true;
			}
			if (!text.Contains("drafting") && !text.Contains("dan sheet") && !text.Contains("xuat sheet"))
			{
				if ((text.Contains("mcd") || text.Contains("mcn") || text.Contains("mat cat")) && (text.Contains("tao view") || text.Contains("ban ve revit")))
				{
					JObject jObject2 = new JObject
					{
						["mode"] = "create_revit_mcd_mcn",
						["apply_scope"] = "selected_or_current",
						["capture_preview"] = true
					};
					string_1 = "revit_column_v1_export_shop_drawing";
					string_2 = jObject2.ToString(Formatting.None);
					return true;
				}
				if (text.Contains("xuat excel") || text.Contains("thong ke"))
				{
					JObject jObject3 = new JObject
					{
						["mode"] = "export_excel_schedule",
						["apply_scope"] = "all"
					};
					string_1 = "revit_column_v1_export_shop_drawing";
					string_2 = jObject3.ToString(Formatting.None);
					return true;
				}
				return false;
			}
			JObject jObject4 = new JObject
			{
				["mode"] = "export_drafting_sheet",
				["apply_scope"] = "all",
				["shop_layout_mode"] = ((text.Contains("ma tran") || text.Contains("matrix")) ? "MultiColumnMatrix" : "SingleColumnDetailed"),
				["capture_preview"] = true
			};
			string_1 = "revit_column_v1_export_shop_drawing";
			string_2 = jObject4.ToString(Formatting.None);
			return true;
		}
		return false;
	}

	static McpUiAutomationHelper()
	{
		PNAClYWdE4E = new ConcurrentDictionary<string, MethodInfo>(StringComparer.Ordinal);
		TCDCld8UUEI = new ConcurrentDictionary<string, PropertyInfo>(StringComparer.Ordinal);
		KJcClpdycnK = new ConcurrentDictionary<string, FieldInfo>(StringComparer.Ordinal);
	}

	internal static bool DPMFTIwKHZibyb9wEl2C()
	{
		return XQ8VLawKsSU9Glva6TKw == null;
	}
}
