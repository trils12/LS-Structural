using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP.Models;
using Newtonsoft.Json.Linq;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class DevWpfMcpTools
{
	internal static object xGA5PHwOzYiBkxwWN3my;

	public static bool OEjLA5SFi1h(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		switch (string_0)
		{
		default:
			return string_0 == "revit_dev_reload_and_run";
		case "revit_wpf_list_windows":
		case "revit_wpf_inspect":
		case "revit_wpf_action":
		case "revit_wpf_inspect_canvas":
			return true;
		}
	}

	public static async Task<McpToolResult> xMhLAuaAyoO(McpCommand mcpCommand_0, UIApplication uiapplication_0)
	{
		McpToolResult qjEPwsiSU4f = new McpToolResult
		{
			RequestId = mcpCommand_0?.RequestId,
			Success = false,
			Data = new JObject()
		};
		if (mcpCommand_0 == null)
		{
			qjEPwsiSU4f.Error = "McpCommand is null.";
			return qjEPwsiSU4f;
		}
		try
		{
			Application current = Application.Current;
			Dispatcher val = ((current != null) ? ((DispatcherObject)current).Dispatcher : null);
			if (val == null)
			{
				qjEPwsiSU4f.Error = "Khong lay duoc Application.Current.Dispatcher.";
				return qjEPwsiSU4f;
			}
			JObject p = mcpCommand_0.Params ?? new JObject();
			Document YZZPwH7gBFj = null;
			try
			{
				YZZPwH7gBFj = uiapplication_0?.ActiveUIDocument?.Document;
			}
			catch
			{
			}
			if (mcpCommand_0.Action == "revit_dev_reload_and_run")
			{
				await UmyLA7FYhJu(val, p, uiapplication_0, YZZPwH7gBFj, qjEPwsiSU4f);
				return qjEPwsiSU4f;
			}
			await val.InvokeAsync((Action)(() =>
			{
				switch (mcpCommand_0.Action)
				{
				case "revit_wpf_inspect":
					NTULAqgZ9Fu(p, uiapplication_0, YZZPwH7gBFj, qjEPwsiSU4f);
					break;
				case "revit_wpf_action":
					t6FLAg9QQMj(p, uiapplication_0, YZZPwH7gBFj, qjEPwsiSU4f);
					break;
				case "revit_wpf_inspect_canvas":
					DaNLAaOpOb7(p, uiapplication_0, YZZPwH7gBFj, qjEPwsiSU4f);
					break;
				case "revit_wpf_list_windows":
					SKKLAOvRFN5(p, uiapplication_0, YZZPwH7gBFj, qjEPwsiSU4f);
					break;
				default:
					qjEPwsiSU4f.Error = "Action khong hop le: " + mcpCommand_0.Action;
					break;
				}
			}), (DispatcherPriority)10);
		}
		catch (Exception ex)
		{
			qjEPwsiSU4f.Success = false;
			qjEPwsiSU4f.Error = "Loi ExecuteOnWpfDispatcherAsync: " + ex.Message;
		}
		return qjEPwsiSU4f;
	}

	[McpToolAttribute("revit_dev_reload_and_run", "Tu dong Reload file .dll moi build tren cua so RevitTestRunner (hoac nap Assembly truc tiep tu bin/Debug) va chay bat ky IExternalCommand nao theo ten class, kem tuy chon chon san element_ids va tra ve cau truc cua so WPF vua mo + Log.", "{\"type\":\"object\",\"properties\":{\"command_name\":{\"type\":\"string\",\"description\":\"Ten class IExternalCommand can chay (vd: BeamDetailingCommand, StairDetailingCommand, ColumnDetailingCommand)\"},\"dll_path\":{\"type\":\"string\",\"description\":\"Duong dan file .dll (mac dinh tro toi bin/Debug/net10.0-windows7.0/HtStructural.Addin.dll)\"},\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId can chon san truoc khi chay Command\"},\"reload_first\":{\"type\":\"boolean\",\"description\":\"Tu dong bam Load / Reload truoc khi chay (mac dinh true)\"},\"wait_ms\":{\"type\":\"integer\",\"description\":\"Thoi gian cho (ms) de cua so WPF cua Command bat len (mac dinh 500)\"}},\"required\":[\"command_name\"]}", RequiresTransaction = false)]
	public static void cRXLA1VXZf7(JObject jobject_0, UIApplication uiapplication_0, object object_1, McpToolResult mcpToolResult_0)
	{
		Application current = Application.Current;
		Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
		if (val == null)
		{
			mcpToolResult_0.Error = "Khong co Application.Current.Dispatcher.";
		}
		else
		{
			UmyLA7FYhJu(val, jobject_0 ?? new JObject(), uiapplication_0, object_1, mcpToolResult_0).GetAwaiter().GetResult();
		}
	}

	private static async Task UmyLA7FYhJu(Dispatcher dispatcher_0, JObject jobject_0, UIApplication uiapplication_0, object object_1, McpToolResult mcpToolResult_0)
	{
		string TOrPwNM6voF = jobject_0.Value<string>("command_name")?.Trim();
		if (!string.IsNullOrEmpty(TOrPwNM6voF))
		{
			string kn7Pwxcfu6E = jobject_0.Value<string>("dll_path")?.Trim();
			if (string.IsNullOrEmpty(kn7Pwxcfu6E))
			{
				kn7Pwxcfu6E = "f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\bin\\Debug\\net10.0-windows7.0\\HtStructural.Addin.dll";
			}
			bool Lk3PwmsWQPr = jobject_0.Value<bool?>("reload_first") ?? true;
			int waitMs = jobject_0.Value<int?>("wait_ms") ?? 500;
			if (waitMs < 100)
			{
				waitMs = 100;
			}
			if (waitMs > 5000)
			{
				waitMs = 5000;
			}
			JArray SP7Pwe2LPvi = jobject_0["element_ids"] as JArray;
			if (SP7Pwe2LPvi != null && SP7Pwe2LPvi.Count > 0 && uiapplication_0?.ActiveUIDocument != null)
			{
				await dispatcher_0.InvokeAsync((Action)(() =>
				{
					try
					{
						UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
						Document document = activeUIDocument.Document;
						List<ElementId> list = new List<ElementId>();
						foreach (JToken item in SP7Pwe2LPvi)
						{
							ElementId elementId = ElementIdCompat.pgWnAK5KghJ(item.Value<long>());
							if (document.GetElement(elementId) != null)
							{
								list.Add(elementId);
							}
						}
						activeUIDocument.Selection.SetElementIds(list);
						mcpToolResult_0.Data["selected_count"] = list.Count;
					}
					catch (Exception ex)
					{
						mcpToolResult_0.Data["selection_warning"] = ex.Message;
					}
				}), (DispatcherPriority)10);
			}
			bool FMhPw9UjK0U = false;
			string v8bPwM57fVZ = null;
			string yvTPwccGEN7 = null;
			await dispatcher_0.InvokeAsync((Action)(() =>
			{
				Window window = jPELAE1X8RW("RevitTestRunner", bool_0: true);
				if (window != null)
				{
					FMhPw9UjK0U = true;
					List<FrameworkElement> source = ugELAkIvroE((DependencyObject)(object)window, bool_0: true);
					List<System.Windows.Controls.TextBox> list = source.OfType<System.Windows.Controls.TextBox>().ToList();
					if (list.Count > 0 && !string.IsNullOrEmpty(kn7Pwxcfu6E) && File.Exists(kn7Pwxcfu6E))
					{
						System.Windows.Controls.TextBox textBox = list.FirstOrDefault((System.Windows.Controls.TextBox tb) => (tb.Text ?? "").IndexOf(".dll", StringComparison.OrdinalIgnoreCase) >= 0) ?? list[0];
						if (!string.Equals(textBox.Text?.Trim(), kn7Pwxcfu6E, StringComparison.OrdinalIgnoreCase))
						{
							XQrLAzhpBgL(textBox, kn7Pwxcfu6E);
						}
					}
					List<ButtonBase> source2 = source.OfType<ButtonBase>().ToList();
					ButtonBase buttonBase = source2.FirstOrDefault((ButtonBase b) => CAELFNtUPQ7(d3mLAYBo9ZM(b), "xoa log"));
					if (buttonBase != null)
					{
						Iw6LFsoUMId(buttonBase);
					}
					if (Lk3PwmsWQPr)
					{
						ButtonBase buttonBase2 = source2.FirstOrDefault((ButtonBase b) => CAELFNtUPQ7(d3mLAYBo9ZM(b), "load / reload") || CAELFNtUPQ7(d3mLAYBo9ZM(b), "reload"));
						if (buttonBase2 != null)
						{
							Iw6LFsoUMId(buttonBase2);
							SJILFl4V7Gj(dispatcher_0);
						}
					}
					System.Windows.Controls.TextBox textBox2 = ((list.Count <= 1) ? null : list[1]);
					if (textBox2 != null)
					{
						XQrLAzhpBgL(textBox2, TOrPwNM6voF);
						SJILFl4V7Gj(dispatcher_0);
					}
					Selector selector = source.OfType<ListBox>().FirstOrDefault() ?? source.OfType<Selector>().FirstOrDefault();
					if (selector != null)
					{
						object obj = null;
						int num = -1;
						string text = Xx6LFcxI4jy(TOrPwNM6voF);
						foreach (object item2 in (IEnumerable)selector.Items)
						{
							string text2 = Xx6LFcxI4jy(tZZLFMd5km1(item2));
							int num2 = -1;
							if (text2 == text || text2.StartsWith(text + " ") || text2.StartsWith(text + "\n"))
							{
								num2 = 100;
							}
							else if (text2.Contains(text))
							{
								num2 = 50;
							}
							if (num2 > num)
							{
								num = num2;
								obj = item2;
							}
						}
						if (obj == null)
						{
							v8bPwM57fVZ = "Khong tim thay Command '" + TOrPwNM6voF + "' trong danh sach cua RevitTestRunner.";
							return;
						}
						selector.SelectedItem = obj;
						yvTPwccGEN7 = tZZLFMd5km1(obj);
						selector.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
						SJILFl4V7Gj(dispatcher_0);
					}
					ButtonBase MFLPw3xLJ0e = source2.FirstOrDefault((ButtonBase b) => CAELFNtUPQ7(d3mLAYBo9ZM(b), "chay command") || CAELFNtUPQ7(d3mLAYBo9ZM(b), "run"));
					if (MFLPw3xLJ0e != null)
					{
						dispatcher_0.BeginInvoke((DispatcherPriority)4, (Delegate)(Action)(() =>
						{
							try
							{
								Iw6LFsoUMId(MFLPw3xLJ0e);
							}
							catch
							{
							}
						}));
					}
					else
					{
						v8bPwM57fVZ = "Khong tim thay nut 'Chay Command' tren RevitTestRunner.";
					}
				}
				else
				{
					v8bPwM57fVZ = "Khong tim thay cua so 'RevitTestRunner' dang mo. Hay mo 'Load Addin' tren tab Add-Ins.";
				}
			}), (DispatcherPriority)10);
			if (string.IsNullOrEmpty(v8bPwM57fVZ))
			{
				await Task.Delay(waitMs);
				await dispatcher_0.InvokeAsync((Action)(() =>
				{
					mcpToolResult_0.Data["used_test_runner"] = FMhPw9UjK0U;
					mcpToolResult_0.Data["matched_command"] = yvTPwccGEN7 ?? TOrPwNM6voF;
					Window window = jPELAE1X8RW("RevitTestRunner", bool_0: true);
					if (window != null)
					{
						System.Windows.Controls.TextBox textBox = ugELAkIvroE((DependencyObject)(object)window, bool_0: true).OfType<System.Windows.Controls.TextBox>().ToList().LastOrDefault((System.Windows.Controls.TextBox tb) => tb.IsReadOnly || (tb.Text ?? "").Contains("["));
						if (textBox != null)
						{
							mcpToolResult_0.Data["runner_log"] = textBox.Text ?? "";
						}
					}
					Window window2 = jPELAE1X8RW(null, bool_0: false);
					if (window2 != null)
					{
						mcpToolResult_0.Data["opened_window"] = K5mLA4Nn16D(window2, bool_0: true, bool_1: true, bool_2: false);
					}
					mcpToolResult_0.Success = true;
				}), (DispatcherPriority)10);
			}
			else
			{
				mcpToolResult_0.Error = v8bPwM57fVZ;
			}
		}
		else
		{
			mcpToolResult_0.Error = "Thieu tham so command_name.";
		}
	}

	[McpToolAttribute("revit_wpf_list_windows", "Liet ke toan bo cac cua so WPF dang mo trong tien trinh Revit (ke ca cua so Modal ShowDialog va Modeless), kem Title, TypeName, DataContextType va trang thai IsVisible.", "{\"type\":\"object\",\"properties\":{}}", RequiresTransaction = false)]
	public static void SKKLAOvRFN5(object object_1, object object_2, object object_3, McpToolResult mcpToolResult_0)
	{
		try
		{
			JArray jArray = new JArray();
			List<Window> list = xLjLAK84DpL();
			JObject jObject;
			object obj;
			Window window;
			for (int i = 0; i < list.Count; jObject["data_context"] = (string?)obj, jObject["is_visible"] = window.IsVisible, jObject["is_active"] = window.IsActive, jObject["width"] = Math.Round(window.ActualWidth, 1), jObject["height"] = Math.Round(window.ActualHeight, 1), jArray.Add(jObject), i++)
			{
				window = list[i];
				jObject = new JObject
				{
					["index"] = i,
					["title"] = window.Title ?? "",
					["type_name"] = ((object)window).GetType().FullName,
					["short_type"] = ((object)window).GetType().Name
				};
				object dataContext = window.DataContext;
				if (dataContext != null)
				{
					obj = dataContext.GetType().FullName;
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
			}
			mcpToolResult_0.Data["count"] = jArray.Count;
			mcpToolResult_0.Data["windows"] = jArray;
			mcpToolResult_0.Data["is_thread_modal"] = ComponentDispatcher.IsThreadModal;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_wpf_list_windows: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_wpf_inspect", "Doc truc tiep cay VisualTree va ViewModel (DataContext) cua cua so WPF dang mo trong RAM (<2ms). Tra ve danh sach Control kem x:Name, BindingPath (ten bien C# trong ViewModel), Label, Value hien tai, danh sach ComboBox Items, ten Command va cac thuoc tinh ViewModel.", "{\"type\":\"object\",\"properties\":{\"window_title\":{\"type\":\"string\",\"description\":\"Tieu de hoac ten class cua cua so can doc (bo trong se tu lay cua so tinh nang tren cung)\"},\"include_vm_properties\":{\"type\":\"boolean\",\"description\":\"Doc kem danh sach thuoc tinh va ICommand cua ViewModel (mac dinh true)\"},\"include_hidden\":{\"type\":\"boolean\",\"description\":\"Bao gom ca control dang an (mac dinh false)\"}}}", RequiresTransaction = false)]
	public static void NTULAqgZ9Fu(JToken jtoken_0, object object_1, object object_2, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jtoken_0 == null)
			{
				jtoken_0 = new JObject();
			}
			string text = jtoken_0.Value<string>("window_title")?.Trim();
			bool bool_ = jtoken_0.Value<bool?>("include_vm_properties") ?? true;
			bool valueOrDefault = jtoken_0.Value<bool?>("include_hidden") == true;
			bool bool_2 = !string.IsNullOrEmpty(text) && CAELFNtUPQ7(text, "revittestrunner");
			Window window = jPELAE1X8RW(text, bool_2);
			if (window == null && string.IsNullOrEmpty(text))
			{
				window = jPELAE1X8RW(null, bool_0: true);
			}
			if (window != null)
			{
				mcpToolResult_0.Data["window"] = K5mLA4Nn16D(window, bool_0: true, bool_, valueOrDefault);
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay cua so WPF nao khop voi '" + (text ?? "active") + "'.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_wpf_inspect: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_wpf_action", "Dieu khien truc tiep cua so WPF va ViewModel ngay trong RAM (<2ms, hoat dong xuyen qua ca ShowDialog Modal ma khong can chuot). Ho tro gan gia tri theo BindingPath, x:Name, Label hoac ID; chon Tab/ComboBox; goi ICommand hoac su kien Click; dong cua so.", "{\"type\":\"object\",\"properties\":{\"window_title\":{\"type\":\"string\",\"description\":\"Tieu de hoac ten class cua cua so muc tieu (bo trong tu lay cua so tinh nang tren cung)\"},\"actions\":{\"type\":\"array\",\"description\":\"Danh sach thao tac: [{action: 'set'|'select'|'toggle'|'click'|'set_vm'|'invoke_vm'|'close', target: '...', value: '...', async: false}]\",\"items\":{\"type\":\"object\"}}},\"required\":[\"actions\"]}", RequiresTransaction = false)]
	public static void t6FLAg9QQMj(object object_1, object object_2, object object_3, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (object_1 == null)
			{
				object_1 = new JObject();
			}
			string text = ((JToken)object_1).Value<string>((object)"window_title")?.Trim();
			if (((JObject)object_1)["actions"] is JArray { Count: not 0 } jArray)
			{
				bool bool_ = !string.IsNullOrEmpty(text) && CAELFNtUPQ7(text, "revittestrunner");
				Window window = jPELAE1X8RW(text, bool_);
				if (window == null && string.IsNullOrEmpty(text))
				{
					window = jPELAE1X8RW(null, bool_0: true);
				}
				if (window != null)
				{
					JArray jArray2 = new JArray();
					List<FrameworkElement> list_ = Y6iLAodt5D9((DependencyObject)(object)window, bool_0: true);
					foreach (JObject item in jArray.OfType<JObject>())
					{
						string text2 = (item.Value<string>("action") ?? "").Trim().ToLowerInvariant();
						string text3 = (item.Value<string>("target") ?? item.Value<string>("label") ?? item.Value<string>("binding") ?? item.Value<string>("name") ?? "").Trim();
						JToken jToken = item["value"] ?? item["text"] ?? item["checked"];
						bool valueOrDefault = item.Value<bool?>("async") == true;
						JObject jObject = new JObject
						{
							["action"] = text2,
							["target"] = text3,
							["success"] = false
						};
						try
						{
							switch (text2)
							{
							case "set_vm":
							case "set_property":
							{
								if (!e4iLFHQLq56(window.DataContext, text3, jToken, out var string_2))
								{
									jObject["error"] = string_2;
									break;
								}
								jObject["success"] = true;
								SJILFl4V7Gj(((DispatcherObject)window).Dispatcher);
								break;
							}
							case "close":
								window.Close();
								jObject["success"] = true;
								jArray2.Add(jObject);
								goto end_IL_015c;
							default:
							{
								FrameworkElement frameworkElement = BisLAtqtgVB(list_, text3);
								if (frameworkElement == null)
								{
									if ((text2 == "set" || text2 == "set_text") && window.DataContext != null && e4iLFHQLq56(window.DataContext, text3, jToken, out var _))
									{
										jObject["success"] = true;
										jObject["note"] = "Updated via ViewModel property directly.";
										jArray2.Add(jObject);
									}
									else
									{
										jObject["error"] = "Khong tim thay control khop voi '" + text3 + "'.";
										jArray2.Add(jObject);
									}
									continue;
								}
								jObject["matched_control"] = w5cLF9DbWIG(frameworkElement);
								object obj;
								string text4;
								switch (text2)
								{
								case "click":
								case "invoke":
								{
									ButtonBase MQIPwPWJBZx = frameworkElement as ButtonBase;
									if (MQIPwPWJBZx == null)
									{
										if (frameworkElement is TabItem tabItem)
										{
											tabItem.IsSelected = true;
											jObject["success"] = true;
											break;
										}
										frameworkElement.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
										{
											RoutedEvent = UIElement.MouseLeftButtonDownEvent,
											Source = frameworkElement
										});
										jObject["success"] = true;
										break;
									}
									if (valueOrDefault)
									{
										((DispatcherObject)window).Dispatcher.BeginInvoke((DispatcherPriority)4, (Delegate)(Action)(() =>
										{
											Iw6LFsoUMId(MQIPwPWJBZx);
										}));
									}
									else
									{
										Iw6LFsoUMId(MQIPwPWJBZx);
									}
									jObject["success"] = true;
									break;
								}
								case "select":
									if (frameworkElement is TabItem tabItem2)
									{
										tabItem2.IsSelected = true;
										TabControl tabControl = pGMLFmQr5H4<TabControl>((DependencyObject)(object)tabItem2);
										if (tabControl != null)
										{
											tabControl.SelectedItem = tabItem2;
										}
										jObject["success"] = true;
									}
									else if (!(frameworkElement is System.Windows.Controls.ComboBox object_4))
									{
										if (frameworkElement is Selector object_5)
										{
											kqCLFnRMjQ6(object_5, jToken);
											jObject["success"] = true;
										}
										else if (frameworkElement is ListBoxItem listBoxItem)
										{
											listBoxItem.IsSelected = true;
											jObject["success"] = true;
										}
										else
										{
											jObject["error"] = "Control khong ho tro select.";
										}
									}
									else
									{
										gWnLFVQXQxW(object_4, jToken);
										jObject["success"] = true;
									}
									break;
								case "set":
								case "set_text":
									if (jToken != null)
									{
										obj = jToken.ToString();
										if (obj != null)
										{
											goto IL_0580;
										}
									}
									else
									{
										obj = null;
									}
									obj = "";
									goto IL_0580;
								case "toggle":
									if (frameworkElement is System.Windows.Controls.Primitives.ToggleButton toggleButton)
									{
										bool flag = ((jToken == null) ? (toggleButton.IsChecked != true) : jToken.Value<bool>());
										toggleButton.IsChecked = flag;
										toggleButton.GetBindingExpression(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty)?.UpdateSource();
										toggleButton.RaiseEvent(new RoutedEventArgs((!flag) ? System.Windows.Controls.Primitives.ToggleButton.UncheckedEvent : System.Windows.Controls.Primitives.ToggleButton.CheckedEvent, toggleButton));
										toggleButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, toggleButton));
										jObject["success"] = true;
										jObject["checked"] = flag;
									}
									else
									{
										jObject["error"] = "Control khong phai CheckBox/RadioButton/ToggleButton.";
									}
									break;
								default:
									{
										jObject["error"] = "Action khong ho tro: " + text2;
										break;
									}
									IL_0580:
									text4 = (string)obj;
									if (!(frameworkElement is System.Windows.Controls.TextBox object_6))
									{
										if (!(frameworkElement is System.Windows.Controls.ComboBox object_7))
										{
											if (frameworkElement is Slider slider && double.TryParse(text4, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
											{
												slider.Value = result;
												slider.GetBindingExpression(RangeBase.ValueProperty)?.UpdateSource();
												jObject["success"] = true;
											}
											else
											{
												jObject["error"] = "Control kieu " + ((object)frameworkElement).GetType().Name + " khong ho tro set_text.";
											}
										}
										else
										{
											gWnLFVQXQxW(object_7, jToken);
											jObject["success"] = true;
										}
									}
									else
									{
										XQrLAzhpBgL(object_6, text4);
										jObject["success"] = true;
									}
									break;
								}
								SJILFl4V7Gj(((DispatcherObject)window).Dispatcher);
								list_ = Y6iLAodt5D9((DependencyObject)(object)window, bool_0: true);
								break;
							}
							case "invoke_vm":
							case "invoke_command":
							{
								if (!BrlLFU4drEo(window.DataContext, text3, jToken, valueOrDefault, ((DispatcherObject)window).Dispatcher, out var string_))
								{
									jObject["error"] = string_;
									break;
								}
								jObject["success"] = true;
								SJILFl4V7Gj(((DispatcherObject)window).Dispatcher);
								break;
							}
							}
							goto IL_084c;
							end_IL_015c:;
						}
						catch (Exception ex)
						{
							jObject["error"] = ex.Message;
							goto IL_084c;
						}
						break;
						IL_084c:
						jArray2.Add(jObject);
					}
					mcpToolResult_0.Data["results"] = jArray2;
					mcpToolResult_0.Success = jArray2.All((JToken r) => r.Value<bool>("success"));
				}
				else
				{
					mcpToolResult_0.Error = "Khong tim thay cua so WPF muc tieu.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Thieu mang actions.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi revit_wpf_action: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_wpf_inspect_canvas", "Trich xuat toan bo cac phan tu hinh hoc (Line, Polyline, Polygon, Rectangle, Ellipse, TextBlock) tren Canvas 2D cua cua so WPF ra JSON de AI kiem toan toa do toan hoc, dong thoi ket xuat anh PNG sieu net truc tiep tu bo nho bang RenderTargetBitmap.", "{\"type\":\"object\",\"properties\":{\"window_title\":{\"type\":\"string\",\"description\":\"Tieu de hoac ten class cua cua so muc tieu\"},\"canvas_name\":{\"type\":\"string\",\"description\":\"x:Name cua Canvas (bo trong se tu chon Canvas co nhieu phan tu nhat)\"},\"export_image_path\":{\"type\":\"string\",\"description\":\"Duong dan luu anh PNG chup truc tiep tu bo nho WPF (tuy chon)\"},\"capture_full_window\":{\"type\":\"boolean\",\"description\":\"Neu true thi chup toan bo cua so WPF, neu false chi chup Canvas (mac dinh true)\"},\"max_elements\":{\"type\":\"integer\",\"description\":\"So luong phan tu hinh hoc toi da tra ve (mac dinh 300)\"}}}", RequiresTransaction = false)]
	public static void DaNLAaOpOb7(JToken jtoken_0, object object_1, object object_2, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jtoken_0 == null)
			{
				jtoken_0 = new JObject();
			}
			string string_ = jtoken_0.Value<string>("window_title")?.Trim();
			string qbnPwJQaiJ1 = jtoken_0.Value<string>("canvas_name")?.Trim();
			string text = jtoken_0.Value<string>("export_image_path")?.Trim();
			bool flag = jtoken_0.Value<bool?>("capture_full_window") ?? true;
			int num = jtoken_0.Value<int?>("max_elements") ?? 300;
			Window window = jPELAE1X8RW(string_, bool_0: false);
			if (window != null)
			{
				List<Canvas> list = ugELAkIvroE((DependencyObject)(object)window, bool_0: false).OfType<Canvas>().ToList();
				Canvas canvas = null;
				if (!string.IsNullOrEmpty(qbnPwJQaiJ1))
				{
					canvas = list.FirstOrDefault((Canvas c) => string.Equals(c.Name, qbnPwJQaiJ1, StringComparison.OrdinalIgnoreCase));
				}
				if (canvas == null && list.Count > 0)
				{
					canvas = (from c in list
						orderby c.Children.Count descending, c.ActualWidth * c.ActualHeight descending
						select c).First();
				}
				if (canvas != null)
				{
					JArray jArray = new JArray();
					int num2 = 0;
					foreach (UIElement child in canvas.Children)
					{
						if (num2 < num)
						{
							JObject jObject = l8WLFCwW6xO(child);
							if (jObject != null)
							{
								jArray.Add(jObject);
								num2++;
							}
							continue;
						}
						break;
					}
					mcpToolResult_0.Data["canvas_name"] = canvas.Name ?? "";
					mcpToolResult_0.Data["canvas_width"] = Math.Round(canvas.ActualWidth, 1);
					mcpToolResult_0.Data["canvas_height"] = Math.Round(canvas.ActualHeight, 1);
					mcpToolResult_0.Data["total_children"] = canvas.Children.Count;
					mcpToolResult_0.Data["returned_primitives_count"] = jArray.Count;
					mcpToolResult_0.Data["primitives"] = jArray;
				}
				else
				{
					mcpToolResult_0.Data["canvas_warning"] = "Khong tim thay Canvas nao trong cua so.";
				}
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = YTyLFiWmcDm((!flag && canvas != null) ? ((object)canvas) : ((object)window), text);
					mcpToolResult_0.Data["exported_image"] = text2;
				}
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay cua so WPF muc tieu.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi revit_wpf_inspect_canvas: " + ex.Message;
		}
	}

	private static List<Window> xLjLAK84DpL()
	{
		List<Window> list = new List<Window>();
		if (Application.Current?.Windows != null)
		{
			foreach (Window window in Application.Current.Windows)
			{
				if (window != null && window.IsVisible)
				{
					list.Add(window);
				}
			}
		}
		return list;
	}

	private static Window jPELAE1X8RW(string string_0, bool bool_0)
	{
		List<Window> source = xLjLAK84DpL();
		if (!bool_0)
		{
			source = source.Where((Window w) => !CAELFNtUPQ7(w.Title, "revittestrunner") && !CAELFNtUPQ7(((object)w).GetType().Name, "revittestrunner") && !CAELFNtUPQ7(w.Title, "addin loader")).ToList();
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			Window window = source.FirstOrDefault((Window w) => CAELFNtUPQ7(w.Title, string_0) || CAELFNtUPQ7(((object)w).GetType().FullName, string_0) || CAELFNtUPQ7(((object)w).GetType().Name, string_0));
			if (window != null)
			{
				return window;
			}
		}
		return source.FirstOrDefault((Window w) => w.IsActive) ?? source.LastOrDefault();
	}

	private static JObject K5mLA4Nn16D(object object_1, bool bool_0, bool bool_1, bool bool_2)
	{
		JObject jObject = new JObject
		{
			["title"] = ((Window)object_1).Title ?? "",
			["type_name"] = object_1.GetType().FullName,
			["short_type"] = object_1.GetType().Name
		};
		object dataContext = ((FrameworkElement)object_1).DataContext;
		object obj;
		if (dataContext != null)
		{
			obj = dataContext.GetType().FullName;
			if (obj != null)
			{
				goto IL_0083;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0083;
		IL_0083:
		jObject["data_context_type"] = (string?)obj;
		jObject["is_active"] = ((Window)object_1).IsActive;
		jObject["width"] = Math.Round(((FrameworkElement)object_1).ActualWidth, 1);
		jObject["height"] = Math.Round(((FrameworkElement)object_1).ActualHeight, 1);
		JObject jObject2 = jObject;
		if (bool_0)
		{
			List<FrameworkElement> list = Y6iLAodt5D9((DependencyObject)object_1, bool_2);
			JArray jArray = new JArray();
			for (int i = 0; i < list.Count; i++)
			{
				FrameworkElement frameworkElement = list[i];
				JObject jObject3 = new JObject
				{
					["id"] = i,
					["type"] = ((object)frameworkElement).GetType().Name,
					["name"] = frameworkElement.Name ?? "",
					["label"] = d3mLAYBo9ZM(frameworkElement),
					["binding"] = AJwLAFX1BOA((DependencyObject)(object)frameworkElement),
					["enabled"] = frameworkElement.IsEnabled
				};
				if (!(frameworkElement is System.Windows.Controls.TextBox textBox))
				{
					if (!(frameworkElement is System.Windows.Controls.Primitives.ToggleButton toggleButton))
					{
						if (!(frameworkElement is System.Windows.Controls.ComboBox comboBox))
						{
							if (frameworkElement is TabItem tabItem)
							{
								jObject3["selected"] = tabItem.IsSelected;
							}
							else if (frameworkElement is DataGrid dataGrid)
							{
								int num = 0;
								num = ((dataGrid.ItemsSource is ICollection collection) ? collection.Count : dataGrid.Items.Count);
								jObject3["rows_count"] = num;
							}
						}
						else
						{
							jObject3["value"] = tZZLFMd5km1(comboBox.SelectedItem) ?? comboBox.Text ?? "";
							jObject3["selected_index"] = comboBox.SelectedIndex;
							JArray jArray2 = new JArray();
							int num2 = Math.Min(comboBox.Items.Count, 30);
							for (int j = 0; j < num2; j++)
							{
								jArray2.Add(tZZLFMd5km1(comboBox.Items[j]));
							}
							jObject3["items"] = jArray2;
						}
					}
					else
					{
						jObject3["checked"] = toggleButton.IsChecked == true;
					}
				}
				else
				{
					jObject3["value"] = textBox.Text ?? "";
				}
				jArray.Add(jObject3);
			}
			jObject2["controls_count"] = jArray.Count;
			jObject2["controls"] = jArray;
		}
		if (bool_1 && ((FrameworkElement)object_1).DataContext != null)
		{
			object dataContext2 = ((FrameworkElement)object_1).DataContext;
			Type type = dataContext2.GetType();
			JObject jObject4 = new JObject();
			JArray jArray3 = new JArray();
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (!propertyInfo.CanRead || propertyInfo.GetIndexParameters().Length != 0)
				{
					continue;
				}
				try
				{
					if (typeof(ICommand).IsAssignableFrom(propertyInfo.PropertyType))
					{
						jArray3.Add(propertyInfo.Name);
					}
					else if (FnJLFxy4VcR(propertyInfo.PropertyType))
					{
						object value = propertyInfo.GetValue(dataContext2);
						jObject4[propertyInfo.Name] = ((value != null) ? JToken.FromObject(value) : JValue.CreateNull());
					}
					else if (typeof(ICollection).IsAssignableFrom(propertyInfo.PropertyType))
					{
						ICollection collection2 = propertyInfo.GetValue(dataContext2) as ICollection;
						jObject4[propertyInfo.Name + "_Count"] = collection2?.Count ?? 0;
					}
				}
				catch
				{
				}
			}
			jObject2["vm_commands"] = jArray3;
			jObject2["vm_properties"] = jObject4;
		}
		return jObject2;
	}

	private static List<FrameworkElement> Y6iLAodt5D9(DependencyObject dependencyObject_0, bool bool_0)
	{
		List<FrameworkElement> list = ugELAkIvroE(dependencyObject_0, bool_0);
		List<FrameworkElement> list2 = new List<FrameworkElement>();
		foreach (FrameworkElement item in list)
		{
			if ((item is ButtonBase || item is System.Windows.Controls.TextBox || item is System.Windows.Controls.ComboBox || item is TabItem || item is DataGrid || item is ListBox || item is Slider) && (!(item is ButtonBase) || (item is System.Windows.Controls.Primitives.ToggleButton && !(item.TemplatedParent is System.Windows.Controls.ComboBox)) || (!(item.TemplatedParent is ScrollBar) && !(item.TemplatedParent is DataGridColumnHeader) && !(item.TemplatedParent is System.Windows.Controls.ComboBox))) && (!(item is System.Windows.Controls.TextBox) || !(item.TemplatedParent is System.Windows.Controls.ComboBox)))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private static List<FrameworkElement> ugELAkIvroE(DependencyObject dependencyObject_0, bool bool_0)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		HashSet<DependencyObject> hashSet_ = new HashSet<DependencyObject>();
		p74LAAeikIP(dependencyObject_0, list, hashSet_, bool_0);
		return list;
	}

	private static void p74LAAeikIP(DependencyObject dependencyObject_0, List<FrameworkElement> list_0, HashSet<DependencyObject> hashSet_0, bool bool_0)
	{
		if (dependencyObject_0 == null || !hashSet_0.Add(dependencyObject_0))
		{
			return;
		}
		if (dependencyObject_0 is FrameworkElement frameworkElement)
		{
			if (!bool_0 && frameworkElement.Visibility != System.Windows.Visibility.Visible)
			{
				return;
			}
			list_0.Add(frameworkElement);
		}
		int num = 0;
		try
		{
			if (dependencyObject_0 is Visual || dependencyObject_0 is Visual3D)
			{
				num = VisualTreeHelper.GetChildrenCount(dependencyObject_0);
			}
		}
		catch
		{
		}
		for (int i = 0; i < num; i++)
		{
			DependencyObject val = null;
			try
			{
				val = VisualTreeHelper.GetChild(dependencyObject_0, i);
			}
			catch
			{
			}
			if (val != null)
			{
				p74LAAeikIP(val, list_0, hashSet_0, bool_0);
			}
		}
		if (!(dependencyObject_0 is ItemsControl itemsControl))
		{
			return;
		}
		foreach (object item in (IEnumerable)itemsControl.Items)
		{
			DependencyObject val2 = (DependencyObject)((item is DependencyObject) ? item : null);
			if (val2 != null)
			{
				p74LAAeikIP(val2, list_0, hashSet_0, bool_0);
			}
		}
	}

	private static string AJwLAFX1BOA(DependencyObject dependencyObject_0)
	{
		if (dependencyObject_0 == null)
		{
			return "";
		}
		DependencyProperty[] array = new DependencyProperty[9]
		{
			System.Windows.Controls.TextBox.TextProperty,
			Selector.SelectedItemProperty,
			Selector.SelectedValueProperty,
			Selector.SelectedIndexProperty,
			System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty,
			ButtonBase.CommandProperty,
			ItemsControl.ItemsSourceProperty,
			RangeBase.ValueProperty,
			ContentControl.ContentProperty
		};
		foreach (DependencyProperty dp in array)
		{
			System.Windows.Data.Binding binding = BindingOperations.GetBinding(dependencyObject_0, dp);
			if (binding?.Path != null && !string.IsNullOrEmpty(binding.Path.Path))
			{
				return binding.Path.Path;
			}
		}
		return "";
	}

	private static string d3mLAYBo9ZM(object object_1)
	{
		if (object_1 != null)
		{
			if (object_1 is HeaderedContentControl { Header: not null } headeredContentControl)
			{
				string text = aSfLAdgxSWA(headeredContentControl.Header);
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text.Trim();
				}
			}
			if (object_1 is ContentControl { Content: not null } contentControl)
			{
				string text2 = aSfLAdgxSWA(contentControl.Content);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					return text2.Trim();
				}
			}
			if (((FrameworkElement)object_1).ToolTip != null)
			{
				string text3 = aSfLAdgxSWA(((FrameworkElement)object_1).ToolTip);
				if (!string.IsNullOrWhiteSpace(text3))
				{
					return text3.Trim();
				}
			}
			if ((VisualTreeHelper.GetParent((DependencyObject)object_1) ?? LogicalTreeHelper.GetParent((DependencyObject)object_1)) is System.Windows.Controls.Panel panel)
			{
				int num = panel.Children.IndexOf((UIElement)object_1) - 1;
				while (num >= 0)
				{
					string text4 = aSfLAdgxSWA(panel.Children[num]);
					if (string.IsNullOrWhiteSpace(text4))
					{
						num--;
						continue;
					}
					return text4.Trim();
				}
			}
			return ((FrameworkElement)object_1).Name ?? "";
		}
		return "";
	}

	private static string aSfLAdgxSWA(object object_1)
	{
		if (object_1 != null)
		{
			if (object_1 is string result)
			{
				return result;
			}
			if (!(object_1 is TextBlock { Text: var text }))
			{
				if (!(object_1 is Label label))
				{
					DependencyObject val = (DependencyObject)((object_1 is DependencyObject) ? object_1 : null);
					if (val != null)
					{
						List<string> list = new List<string>();
						HashSet<DependencyObject> hashSet_ = new HashSet<DependencyObject>();
						RHrLApCHcJC(val, list, hashSet_);
						if (list.Count > 0)
						{
							return string.Join(" ", list);
						}
					}
					return object_1.ToString();
				}
				return aSfLAdgxSWA(label.Content);
			}
			if (text == null)
			{
				text = "";
			}
			return text;
		}
		return "";
	}

	private static void RHrLApCHcJC(DependencyObject dependencyObject_0, List<string> list_0, HashSet<DependencyObject> hashSet_0)
	{
		if (dependencyObject_0 == null || !hashSet_0.Add(dependencyObject_0))
		{
			return;
		}
		if (dependencyObject_0 is TextBlock textBlock && !string.IsNullOrWhiteSpace(textBlock.Text))
		{
			list_0.Add(textBlock.Text.Trim());
		}
		int num = 0;
		try
		{
			if (dependencyObject_0 is Visual)
			{
				num = VisualTreeHelper.GetChildrenCount(dependencyObject_0);
			}
		}
		catch
		{
		}
		for (int i = 0; i < num; i++)
		{
			RHrLApCHcJC(VisualTreeHelper.GetChild(dependencyObject_0, i), list_0, hashSet_0);
		}
	}

	private static FrameworkElement BisLAtqtgVB(List<FrameworkElement> list_0, string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (!int.TryParse(string_0.Trim('[', ']', '#', ' '), out var result) || result < 0 || result >= list_0.Count)
			{
				FrameworkElement frameworkElement = list_0.FirstOrDefault((FrameworkElement c) => string.Equals(c.Name, string_0, StringComparison.OrdinalIgnoreCase) || string.Equals(AJwLAFX1BOA((DependencyObject)(object)c), string_0, StringComparison.OrdinalIgnoreCase));
				if (frameworkElement == null)
				{
					string IW1PhqIe7PK = Xx6LFcxI4jy(string_0);
					FrameworkElement frameworkElement2 = list_0.FirstOrDefault((FrameworkElement c) => Xx6LFcxI4jy(d3mLAYBo9ZM(c)) == IW1PhqIe7PK || Xx6LFcxI4jy(AJwLAFX1BOA((DependencyObject)(object)c)) == IW1PhqIe7PK || Xx6LFcxI4jy(c.Name) == IW1PhqIe7PK);
					if (frameworkElement2 == null)
					{
						return list_0.FirstOrDefault((FrameworkElement c) => CAELFNtUPQ7(d3mLAYBo9ZM(c), string_0) || CAELFNtUPQ7(AJwLAFX1BOA((DependencyObject)(object)c), string_0) || CAELFNtUPQ7(c.Name, string_0));
					}
					return frameworkElement2;
				}
				return frameworkElement;
			}
			return list_0[result];
		}
		return null;
	}

	private static void XQrLAzhpBgL(object object_1, object object_2)
	{
		((System.Windows.Controls.TextBox)object_1).Text = (string)(object_2 ?? "");
		((FrameworkElement)object_1).GetBindingExpression(System.Windows.Controls.TextBox.TextProperty)?.UpdateSource();
		((UIElement)object_1).RaiseEvent((RoutedEventArgs)new TextChangedEventArgs(TextBoxBase.TextChangedEvent, UndoAction.None));
	}

	private static void gWnLFVQXQxW(object object_1, object object_2)
	{
		if (object_2 == null)
		{
			return;
		}
		if (((JToken)object_2).Type == JTokenType.Integer)
		{
			int num = ((IEnumerable<JToken>)object_2).Value<int>();
			if (num >= 0 && num < ((ItemsControl)object_1).Items.Count)
			{
				((Selector)object_1).SelectedIndex = num;
			}
		}
		else
		{
			string string_ = object_2.ToString();
			for (int i = 0; i < ((ItemsControl)object_1).Items.Count; i++)
			{
				if (CAELFNtUPQ7(tZZLFMd5km1(((ItemsControl)object_1).Items[i]), string_))
				{
					((Selector)object_1).SelectedIndex = i;
					break;
				}
			}
		}
		((FrameworkElement)object_1).GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
		((FrameworkElement)object_1).GetBindingExpression(Selector.SelectedValueProperty)?.UpdateSource();
		((FrameworkElement)object_1).GetBindingExpression(Selector.SelectedIndexProperty)?.UpdateSource();
	}

	private static void kqCLFnRMjQ6(object object_1, object object_2)
	{
		if (object_2 == null)
		{
			return;
		}
		if (((JToken)object_2).Type != JTokenType.Integer)
		{
			string string_ = object_2.ToString();
			for (int i = 0; i < ((ItemsControl)object_1).Items.Count; i++)
			{
				if (CAELFNtUPQ7(tZZLFMd5km1(((ItemsControl)object_1).Items[i]), string_))
				{
					((Selector)object_1).SelectedIndex = i;
					break;
				}
			}
		}
		else
		{
			int num = ((IEnumerable<JToken>)object_2).Value<int>();
			if (num >= 0 && num < ((ItemsControl)object_1).Items.Count)
			{
				((Selector)object_1).SelectedIndex = num;
			}
		}
		((FrameworkElement)object_1).GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
	}

	private static void Iw6LFsoUMId(object object_1)
	{
		if (object_1 != null)
		{
			if (((ButtonBase)object_1).Command == null || !((ButtonBase)object_1).Command.CanExecute(((ButtonBase)object_1).CommandParameter))
			{
				((UIElement)object_1).RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, object_1));
			}
			else
			{
				((ButtonBase)object_1).Command.Execute(((ButtonBase)object_1).CommandParameter);
			}
		}
	}

	private static bool e4iLFHQLq56(object object_1, string string_0, JToken jtoken_0, out string string_1)
	{
		string_1 = null;
		if (object_1 != null)
		{
			PropertyInfo propertyInfo = object_1.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((PropertyInfo p) => string.Equals(p.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (propertyInfo == null || !propertyInfo.CanWrite)
			{
				string_1 = "Khong tim thay thuoc tinh ghi duoc '" + string_0 + "' tren " + object_1.GetType().Name;
				return false;
			}
			try
			{
				object value = RCOLFLhkNf6(jtoken_0, propertyInfo.PropertyType);
				propertyInfo.SetValue(object_1, value);
				return true;
			}
			catch (Exception ex)
			{
				string_1 = ex.Message;
				return false;
			}
		}
		string_1 = "Window khong co DataContext (ViewModel).";
		return false;
	}

	private static bool BrlLFU4drEo(object object_1, string string_0, JToken jtoken_0, bool bool_0, Dispatcher dispatcher_0, out string string_1)
	{
		string_1 = null;
		if (object_1 != null)
		{
			PropertyInfo propertyInfo = object_1.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((PropertyInfo p) => string.Equals(p.Name, string_0, StringComparison.OrdinalIgnoreCase) || string.Equals(p.Name, string_0 + "Command", StringComparison.OrdinalIgnoreCase));
			if (!(propertyInfo != null) || !typeof(ICommand).IsAssignableFrom(propertyInfo.PropertyType))
			{
				MethodInfo uIaPhkud9dm = object_1.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo m) => string.Equals(m.Name, string_0, StringComparison.OrdinalIgnoreCase) && m.GetParameters().Length == 0);
				if (!(uIaPhkud9dm != null))
				{
					string_1 = "Khong tim thay ICommand hoac Method '" + string_0 + "' tren " + object_1.GetType().Name;
					return false;
				}
				if (!bool_0)
				{
					uIaPhkud9dm.Invoke(object_1, null);
				}
				else
				{
					dispatcher_0.BeginInvoke((DispatcherPriority)4, (Delegate)(Action)(() =>
					{
						uIaPhkud9dm.Invoke(object_1, null);
					}));
				}
				return true;
			}
			ICommand ao3PhYLgcbV = propertyInfo.GetValue(object_1) as ICommand;
			if (ao3PhYLgcbV != null)
			{
				object aElPhdY3QbW = jtoken_0?.ToObject<object>();
				if (!bool_0)
				{
					ao3PhYLgcbV.Execute(aElPhdY3QbW);
				}
				else
				{
					dispatcher_0.BeginInvoke((DispatcherPriority)4, (Delegate)(Action)(() =>
					{
						ao3PhYLgcbV.Execute(aElPhdY3QbW);
					}));
				}
				return true;
			}
			string_1 = "ICommand '" + propertyInfo.Name + "' la null.";
			return false;
		}
		string_1 = "Window khong co DataContext (ViewModel).";
		return false;
	}

	private static object RCOLFLhkNf6(JToken jtoken_0, Type type_0)
	{
		if (jtoken_0 != null && jtoken_0.Type != JTokenType.Null)
		{
			Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
			if (type.IsEnum)
			{
				return Enum.Parse(type, jtoken_0.ToString(), ignoreCase: true);
			}
			return Convert.ChangeType(jtoken_0.ToObject<object>(), type, CultureInfo.InvariantCulture);
		}
		return null;
	}

	private static JObject l8WLFCwW6xO(UIElement uielement_0)
	{
		if (uielement_0 == null || uielement_0.Visibility != System.Windows.Visibility.Visible)
		{
			return null;
		}
		double left = Canvas.GetLeft(uielement_0);
		double top = Canvas.GetTop(uielement_0);
		if (double.IsNaN(left))
		{
			left = 0.0;
		}
		if (double.IsNaN(top))
		{
			top = 0.0;
		}
		if (uielement_0 is System.Windows.Shapes.Line line)
		{
			return new JObject
			{
				["type"] = "Line",
				["x1"] = Math.Round(left + line.X1, 1),
				["y1"] = Math.Round(top + line.Y1, 1),
				["x2"] = Math.Round(left + line.X2, 1),
				["y2"] = Math.Round(top + line.Y2, 1),
				["stroke"] = l8wLFein15N(line.Stroke),
				["thickness"] = Math.Round(line.StrokeThickness, 2)
			};
		}
		if (uielement_0 is Polyline polyline)
		{
			return new JObject
			{
				["type"] = "Polyline",
				["points"] = new JArray(polyline.Points.Select((Point pt) => $"{Math.Round(left + pt.X, 1)},{Math.Round(top + pt.Y, 1)}")),
				["stroke"] = l8wLFein15N(polyline.Stroke)
			};
		}
		if (uielement_0 is Polygon polygon)
		{
			return new JObject
			{
				["type"] = "Polygon",
				["points"] = new JArray(polygon.Points.Select((Point pt) => $"{Math.Round(left + pt.X, 1)},{Math.Round(top + pt.Y, 1)}")),
				["stroke"] = l8wLFein15N(polygon.Stroke),
				["fill"] = l8wLFein15N(polygon.Fill)
			};
		}
		if (!(uielement_0 is System.Windows.Shapes.Rectangle rectangle))
		{
			if (uielement_0 is System.Windows.Shapes.Ellipse ellipse)
			{
				return new JObject
				{
					["type"] = "Ellipse",
					["x"] = Math.Round(left, 1),
					["y"] = Math.Round(top, 1),
					["w"] = Math.Round((ellipse.ActualWidth <= 0.0) ? ellipse.Width : ellipse.ActualWidth, 1),
					["h"] = Math.Round((ellipse.ActualHeight <= 0.0) ? ellipse.Height : ellipse.ActualHeight, 1),
					["fill"] = l8wLFein15N(ellipse.Fill)
				};
			}
			if (uielement_0 is TextBlock textBlock && !string.IsNullOrWhiteSpace(textBlock.Text))
			{
				return new JObject
				{
					["type"] = "TextBlock",
					["x"] = Math.Round(left, 1),
					["y"] = Math.Round(top, 1),
					["text"] = textBlock.Text,
					["font_size"] = Math.Round(textBlock.FontSize, 1)
				};
			}
			return null;
		}
		return new JObject
		{
			["type"] = "Rectangle",
			["x"] = Math.Round(left, 1),
			["y"] = Math.Round(top, 1),
			["w"] = Math.Round((rectangle.ActualWidth <= 0.0) ? rectangle.Width : rectangle.ActualWidth, 1),
			["h"] = Math.Round((rectangle.ActualHeight <= 0.0) ? rectangle.Height : rectangle.ActualHeight, 1),
			["stroke"] = l8wLFein15N(rectangle.Stroke),
			["fill"] = l8wLFein15N(rectangle.Fill)
		};
	}

	private static string YTyLFiWmcDm(object object_1, string string_0)
	{
		int pixelWidth = (int)Math.Ceiling((((FrameworkElement)object_1).ActualWidth <= 10.0) ? 800.0 : ((FrameworkElement)object_1).ActualWidth);
		int pixelHeight = (int)Math.Ceiling((((FrameworkElement)object_1).ActualHeight <= 10.0) ? 600.0 : ((FrameworkElement)object_1).ActualHeight);
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)object_1);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		string directoryName = System.IO.Path.GetDirectoryName(string_0);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using FileStream stream = new FileStream(string_0, FileMode.Create, FileAccess.Write);
		pngBitmapEncoder.Save(stream);
		return string_0;
	}

	private static string l8wLFein15N(object object_1)
	{
		if (object_1 is SolidColorBrush { Color: var color })
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}
		return "";
	}

	private static void SJILFl4V7Gj(Dispatcher dispatcher_0)
	{
		try
		{
			dispatcher_0.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
			{
			}));
		}
		catch
		{
		}
	}

	private static string tZZLFMd5km1(object object_1)
	{
		if (object_1 != null)
		{
			if (!(object_1 is string result))
			{
				if (object_1 is FrameworkElement object_2)
				{
					return d3mLAYBo9ZM(object_2);
				}
				Type type = object_1.GetType();
				string[] array = new string[7] { "Name", "Title", "DisplayName", "Header", "Text", "CommandName", "FullName" };
				int num = 0;
				object value;
				while (true)
				{
					if (num < array.Length)
					{
						string name = array[num];
						PropertyInfo property = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
						if (property != null)
						{
							value = property.GetValue(object_1);
							if (value != null)
							{
								break;
							}
						}
						num++;
						continue;
					}
					return object_1.ToString();
				}
				return value.ToString();
			}
			return result;
		}
		return "";
	}

	private static string w5cLF9DbWIG(object object_1)
	{
		return $"{object_1.GetType().Name}(name='{((FrameworkElement)object_1).Name}', binding='{AJwLAFX1BOA((DependencyObject)object_1)}', label='{d3mLAYBo9ZM(object_1)}')";
	}

	private static bool FnJLFxy4VcR(Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type.IsPrimitive || type.IsEnum || type == typeof(string))
		{
			return true;
		}
		return type == typeof(decimal);
	}

	private static T pGMLFmQr5H4<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		while (dependencyObject_0 != null)
		{
			T val = (T)(object)((dependencyObject_0 is T) ? dependencyObject_0 : null);
			if (val == null)
			{
				dependencyObject_0 = VisualTreeHelper.GetParent(dependencyObject_0) ?? LogicalTreeHelper.GetParent(dependencyObject_0);
				continue;
			}
			return val;
		}
		return default;
	}

	private static bool CAELFNtUPQ7(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			return false;
		}
		return Xx6LFcxI4jy(string_0).Contains(Xx6LFcxI4jy(string_1));
	}

	private static string Xx6LFcxI4jy(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "";
		}
		string text = string_0.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
		}
		return stringBuilder.ToString().Trim();
	}

	internal static bool k2FSSYwqVQRISfT7fw4K()
	{
		return xGA5PHwOzYiBkxwWN3my == null;
	}
}
