using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Autodesk.Windows;
using HtStructural.Addin;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Setup.Management;

public partial class TabManagerWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	[DataContract]
	public class ViewTabSetting
	{
		private static ViewTabSetting f32Gh1rBDpJAdhTYx733;

		[DataMember]
		public bool IsPinned { get; set; }

		[DataMember]
		public string ColorTag { get; set; } = string.Empty;

		internal static bool RXEDhkrBb63SLWUPoc7U()
		{
			return f32Gh1rBDpJAdhTYx733 == null;
		}
	}

	[DataContract]
	public class ViewTabSettingsCollection
	{
		private static ViewTabSettingsCollection geDuygrBBPtegeeTNmiM;

		[DataMember]
		public Dictionary<string, ViewTabSetting> Settings { get; set; } = new Dictionary<string, ViewTabSetting>();

		internal static bool UsMowIrBG244kvwwaoba()
		{
			return geDuygrBBPtegeeTNmiM == null;
		}
	}

	public class fyHoTJTgEsiPwM2SUAYL : INotifyPropertyChanged
	{
		private bool bF1TgoSPVMm;

		[CompilerGenerated]
		private string WPBTgkfCv9e = string.Empty;

		[CompilerGenerated]
		private string ccDTgAwxg8h = string.Empty;

		[CompilerGenerated]
		private bool UaITgFKgaOV;

		internal static object fDEtlFrBwa4Rm8pZlSky;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return WPBTgkfCv9e;
			}
			[CompilerGenerated]
			set
			{
				WPBTgkfCv9e = value;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return ccDTgAwxg8h;
			}
			[CompilerGenerated]
			set
			{
				ccDTgAwxg8h = value;
			}
		}

		public bool IsLocked
		{
			[CompilerGenerated]
			get
			{
				return UaITgFKgaOV;
			}
			[CompilerGenerated]
			set
			{
				UaITgFKgaOV = value;
			}
		}

		public bool IsVisible
		{
			get
			{
				return bF1TgoSPVMm;
			}
			set
			{
				if (!IsLocked || value)
				{
					bF1TgoSPVMm = value;
					u8ZTg4vy5WW("IsVisible");
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		private void u8ZTg4vy5WW([CallerMemberName] string? name = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
		}

		internal static bool MwyXe1rBQSg00M5av5sD()
		{
			return fDEtlFrBwa4Rm8pZlSky == null;
		}
	}

	public class ES5352TgYIW7DOILT7wc : INotifyPropertyChanged
	{
		private bool EwRTgpQW03S;

		private bool wrmTgtxTh2R;

		private string uJVTgzfGvwb = string.Empty;

		[CompilerGenerated]
		private ElementId DUkTaVhjvaZ;

		[CompilerGenerated]
		private string WqGTany3Fbd = string.Empty;

		[CompilerGenerated]
		private string MssTasdyZXL = string.Empty;

		[CompilerGenerated]
		private string D4fTaHBxQHR = string.Empty;

		internal static object w9HEuorBrXUYLjHt5QoI;

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return DUkTaVhjvaZ;
			}
			[CompilerGenerated]
			set
			{
				DUkTaVhjvaZ = value;
			}
		}

		public string UniqueId
		{
			[CompilerGenerated]
			get
			{
				return WqGTany3Fbd;
			}
			[CompilerGenerated]
			set
			{
				WqGTany3Fbd = value;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return MssTasdyZXL;
			}
			[CompilerGenerated]
			set
			{
				MssTasdyZXL = value;
			}
		}

		public string ViewType
		{
			[CompilerGenerated]
			get
			{
				return D4fTaHBxQHR;
			}
			[CompilerGenerated]
			set
			{
				D4fTaHBxQHR = value;
			}
		}

		public bool IsPinned
		{
			get
			{
				return EwRTgpQW03S;
			}
			set
			{
				EwRTgpQW03S = value;
				L9wTgdb2ZCn("IsPinned");
			}
		}

		public bool IsActive
		{
			get
			{
				return wrmTgtxTh2R;
			}
			set
			{
				wrmTgtxTh2R = value;
				L9wTgdb2ZCn("IsActive");
			}
		}

		public string ColorTag
		{
			get
			{
				return uJVTgzfGvwb;
			}
			set
			{
				uJVTgzfGvwb = value;
				L9wTgdb2ZCn("ColorTag");
				L9wTgdb2ZCn("ColorTagBrush");
				L9wTgdb2ZCn("HasColorTag");
			}
		}

		public Brush ColorTagBrush
		{
			get
			{
				if (string.IsNullOrEmpty(ColorTag) || ColorTag.Equals("None", StringComparison.OrdinalIgnoreCase))
				{
					return Brushes.Transparent;
				}
				return ColorTag.ToLower() switch
				{
					"yellow" => (Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(253, 216, 53)), 
					"purple" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(142, 36, 170)), 
					"blue" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 136, 229)), 
					"green" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(67, 160, 71)), 
					"red" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 57, 53)), 
					"orange" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 140, 0)), 
					_ => Brushes.Transparent, 
				};
			}
		}

		public bool HasColorTag
		{
			get
			{
				if (!string.IsNullOrEmpty(ColorTag))
				{
					return !ColorTag.Equals("None", StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		private void L9wTgdb2ZCn([CallerMemberName] string? name = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
		}

		internal static bool Bq6pBZrBX74nv5bLEJQW()
		{
			return w9HEuorBrXUYLjHt5QoI == null;
		}
	}

	public class H5pvkeTaUMUcD2okVWEi : INotifyPropertyChanged
	{
		private string JkqTaeNmGhc = "";

		[CompilerGenerated]
		private readonly ObservableCollection<fyHoTJTgEsiPwM2SUAYL> sioTal6ebO9 = new ObservableCollection<fyHoTJTgEsiPwM2SUAYL>();

		[CompilerGenerated]
		private ICollectionView fjATaM3MN9d;

		[CompilerGenerated]
		private readonly ObservableCollection<ES5352TgYIW7DOILT7wc> eooTa95RLPn = new ObservableCollection<ES5352TgYIW7DOILT7wc>();

		[CompilerGenerated]
		private ICollectionView Q4ETaxYu3JO;

		internal static object Kjp0vTrB2AHqGuaQ2Nss;

		public ObservableCollection<fyHoTJTgEsiPwM2SUAYL> Tabs
		{
			[CompilerGenerated]
			get
			{
				return sioTal6ebO9;
			}
		}

		public ICollectionView TabsView
		{
			[CompilerGenerated]
			get
			{
				return fjATaM3MN9d;
			}
			[CompilerGenerated]
			private set
			{
				fjATaM3MN9d = value;
			}
		}

		public ObservableCollection<ES5352TgYIW7DOILT7wc> OpenViews
		{
			[CompilerGenerated]
			get
			{
				return eooTa95RLPn;
			}
		}

		public ICollectionView OpenViewsView
		{
			[CompilerGenerated]
			get
			{
				return Q4ETaxYu3JO;
			}
			[CompilerGenerated]
			private set
			{
				Q4ETaxYu3JO = value;
			}
		}

		public string SearchText
		{
			get
			{
				return JkqTaeNmGhc;
			}
			set
			{
				JkqTaeNmGhc = value;
				XTYTaiUfETd("SearchText");
				TabsView.Refresh();
				OpenViewsView.Refresh();
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public H5pvkeTaUMUcD2okVWEi()
		{
			TabsView = CollectionViewSource.GetDefaultView(Tabs);
			TabsView.Filter = AHhTaLZWvTc;
			OpenViewsView = CollectionViewSource.GetDefaultView(OpenViews);
			OpenViewsView.Filter = EWjTaCjfErm;
		}

		private bool AHhTaLZWvTc(object object_1)
		{
			if (!(object_1 is fyHoTJTgEsiPwM2SUAYL fyHoTJTgEsiPwM2SUAYL2))
			{
				return false;
			}
			if (!string.IsNullOrWhiteSpace(SearchText))
			{
				return fyHoTJTgEsiPwM2SUAYL2.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}

		private bool EWjTaCjfErm(object object_1)
		{
			if (!(object_1 is ES5352TgYIW7DOILT7wc eS5352TgYIW7DOILT7wc))
			{
				return false;
			}
			if (!string.IsNullOrWhiteSpace(SearchText))
			{
				if (eS5352TgYIW7DOILT7wc.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				return eS5352TgYIW7DOILT7wc.ViewType.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}

		private void XTYTaiUfETd([CallerMemberName] string? name = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
		}

		internal static bool c0K7HPrBfaVKXSjcBTJm()
		{
			return Kjp0vTrB2AHqGuaQ2Nss == null;
		}
	}

	[CompilerGenerated]
	private readonly H5pvkeTaUMUcD2okVWEi yMqOojFm1A = new H5pvkeTaUMUcD2okVWEi();

	private readonly UIApplication LIOOkFso6a;

	private readonly ExternalEvent urYOAcHl1O;

	private readonly TabExternalEventHandler fGGOF23N1W;

	private Dictionary<string, ViewTabSetting> siDOYsMLaE = new Dictionary<string, ViewTabSetting>();

	private string MofOdRZvoE = "Purple";

	private bool JevOpCo0Cr;

	internal static object kMyAl1hOwI4TokBSuBhv;

	public H5pvkeTaUMUcD2okVWEi Model
	{
		[CompilerGenerated]
		get
		{
			return yMqOojFm1A;
		}
	}

	public TabManagerWindow()
		: this(ExternalApp.CachedUiApp)
	{
	}

	public TabManagerWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		LIOOkFso6a = uiapplication_1;
		if (LIOOkFso6a != null)
		{
			fGGOF23N1W = new TabExternalEventHandler();
			urYOAcHl1O = ExternalEvent.Create(fGGOF23N1W);
		}
		DataContext = Model;
		PuKOSRiahm();
		if (LIOOkFso6a == null)
		{
			return;
		}
		RloOmkBG1B();
		foreach (ComboBoxItem item in (IEnumerable)((ItemsControl)cboActiveTabColor).Items)
		{
			if (item.Tag?.ToString() == MofOdRZvoE)
			{
				((Selector)cboActiveTabColor).SelectedItem = item;
				break;
			}
		}
		WsLOcA9Ymd();
		LIOOkFso6a.ViewActivated += xyDOMoL4q3;
		LIOOkFso6a.Application.DocumentClosed += sauO9df0fu;
	}

	private void xyDOMoL4q3(object sender, ViewActivatedEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			WsLOcA9Ymd(e.CurrentActiveView);
		}));
	}

	private void sauO9df0fu(object sender, DocumentClosedEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			WsLOcA9Ymd();
		}));
	}

	protected override void OnClosed(EventArgs e)
	{
		if (LIOOkFso6a != null)
		{
			try
			{
				LIOOkFso6a.ViewActivated -= xyDOMoL4q3;
				LIOOkFso6a.Application.DocumentClosed -= sauO9df0fu;
			}
			catch
			{
			}
		}
		base.OnClosed(e);
	}

	private string Tq1OxXOE50()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural");
		Directory.CreateDirectory(text);
		return Path.Combine(text, "pinned-views.json");
	}

	private void RloOmkBG1B()
	{
		siDOYsMLaE.Clear();
		try
		{
			string path = Tq1OxXOE50();
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path).Trim();
				if (text.StartsWith("{") || text.StartsWith("["))
				{
					using FileStream stream = File.OpenRead(path);
					if (new DataContractJsonSerializer(typeof(ViewTabSettingsCollection)).ReadObject(stream) is ViewTabSettingsCollection { Settings: not null } viewTabSettingsCollection)
					{
						siDOYsMLaE = viewTabSettingsCollection.Settings;
					}
				}
				else
				{
					string[] array = File.ReadAllLines(path);
					for (int i = 0; i < array.Length; i++)
					{
						string text2 = array[i].Trim();
						if (!string.IsNullOrEmpty(text2))
						{
							siDOYsMLaE[text2] = new ViewTabSetting
							{
								IsPinned = true
							};
						}
					}
				}
			}
			if (siDOYsMLaE.TryGetValue("__ActiveTabColor__", out var value))
			{
				MofOdRZvoE = value.ColorTag;
			}
		}
		catch
		{
		}
	}

	private void CQGOjjKhyI()
	{
		try
		{
			string path = Tq1OxXOE50();
			ViewTabSettingsCollection graph = new ViewTabSettingsCollection
			{
				Settings = siDOYsMLaE
			};
			using MemoryStream memoryStream = new MemoryStream();
			new DataContractJsonSerializer(typeof(ViewTabSettingsCollection)).WriteObject(memoryStream, graph);
			File.WriteAllBytes(path, memoryStream.ToArray());
		}
		catch
		{
		}
	}

	private void o6PONMvflG(string string_1, Action<ViewTabSetting> action_1)
	{
		if (!siDOYsMLaE.TryGetValue(string_1, out var value))
		{
			value = new ViewTabSetting();
			siDOYsMLaE[string_1] = value;
		}
		action_1(value);
		if (!value.IsPinned && (string.IsNullOrEmpty(value.ColorTag) || value.ColorTag.Equals("None", StringComparison.OrdinalIgnoreCase)))
		{
			siDOYsMLaE.Remove(string_1);
		}
		CQGOjjKhyI();
	}

	private void WsLOcA9Ymd(View view_0 = null)
	{
		Model.OpenViews.Clear();
		UIDocument uIDocument = LIOOkFso6a?.ActiveUIDocument;
		if (uIDocument == null)
		{
			return;
		}
		Document document = uIDocument.Document;
		View view = view_0 ?? uIDocument.ActiveView;
		foreach (UIView openUIView in uIDocument.GetOpenUIViews())
		{
			if (document.GetElement(openUIView.ViewId) is View { IsTemplate: false } view2)
			{
				string viewType = ho7OBnRnuI(view2.ViewType);
				bool isPinned = false;
				string colorTag = "None";
				if (siDOYsMLaE.TryGetValue(view2.UniqueId, out var value))
				{
					isPinned = value.IsPinned;
					colorTag = value.ColorTag;
				}
				bool isActive = view != null && view2.Id == view.Id;
				Model.OpenViews.Add(new ES5352TgYIW7DOILT7wc
				{
					Id = view2.Id,
					UniqueId = view2.UniqueId,
					Title = view2.Name,
					ViewType = viewType,
					IsPinned = isPinned,
					IsActive = isActive,
					ColorTag = colorTag
				});
			}
		}
		OHVOG9SqKw();
		Task.Delay(150).ContinueWith((Task task_0) =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				B5IO3py7Lc();
			}), Array.Empty<object>());
		});
	}

	private void MFdOTKI4SU(string string_1)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "colorize_log.txt"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}\n", Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void B5IO3py7Lc()
	{
		try
		{
			MFdOTKI4SU("Starting ColorizeRevitTabs (Active color: " + MofOdRZvoE + ")...");
			bool flag = string.IsNullOrEmpty(MofOdRZvoE) || MofOdRZvoE.Equals("None", StringComparison.OrdinalIgnoreCase);
			List<DependencyObject> list = new List<DependencyObject>();
			int num = 0;
			foreach (PresentationSource currentSource in PresentationSource.CurrentSources)
			{
				num++;
				if (currentSource != null && currentSource.RootVisual != null)
				{
					D4WOvkSar6((DependencyObject)(object)currentSource.RootVisual, "LayoutDocumentTabItem", list);
					D4WOvkSar6((DependencyObject)(object)currentSource.RootVisual, "MdiTabItem", list);
					D4WOvkSar6((DependencyObject)(object)currentSource.RootVisual, "DocumentTabItem", list);
				}
			}
			MFdOTKI4SU($"CurrentSources evaluated: {num}. Found tab items count: {list.Count}");
			if (list.Count == 0)
			{
				foreach (Window window in Application.Current.Windows)
				{
					if (window != null)
					{
						D4WOvkSar6((DependencyObject)(object)window, "LayoutDocumentTabItem", list);
						D4WOvkSar6((DependencyObject)(object)window, "MdiTabItem", list);
						D4WOvkSar6((DependencyObject)(object)window, "DocumentTabItem", list);
					}
				}
			}
			UIApplication lIOOkFso6a = LIOOkFso6a;
			object obj;
			object obj2;
			object obj3;
			if (lIOOkFso6a == null)
			{
				obj = null;
			}
			else
			{
				obj = lIOOkFso6a.ActiveUIDocument;
				if (obj != null)
				{
					obj2 = ((UIDocument)obj).ActiveView;
					if (obj2 == null)
					{
						goto IL_0186;
					}
					obj3 = ((Element)obj2).Name;
					if (obj3 == null)
					{
						goto IL_0188;
					}
					goto IL_018e;
				}
			}
			obj2 = null;
			goto IL_0186;
			IL_0188:
			obj3 = "";
			goto IL_018e;
			IL_018e:
			string text = (string)obj3;
			MFdOTKI4SU("Active view name in Revit: '" + text + "'");
			foreach (DependencyObject item in list)
			{
				Type type = ((object)item).GetType();
				string text2 = "";
				PropertyInfo property = type.GetProperty("Model");
				if (property != null)
				{
					object value = property.GetValue(item);
					if (value != null)
					{
						PropertyInfo property2 = value.GetType().GetProperty("Title");
						if (property2 != null)
						{
							text2 = (property2.GetValue(value) as string) ?? "";
						}
					}
				}
				object obj4;
				if (string.IsNullOrEmpty(text2))
				{
					PropertyInfo property3 = type.GetProperty("Header");
					if (property3 != null)
					{
						object? value2 = property3.GetValue(item);
						if (value2 != null)
						{
							obj4 = value2.ToString();
							if (obj4 != null)
							{
								goto IL_0352;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = "";
						goto IL_0352;
					}
				}
				goto IL_01f8;
				IL_0233:
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = text2.Trim();
					bool flag2 = text3.EndsWith("...");
					string value3 = text3;
					if (flag2)
					{
						value3 = text3.Substring(0, text3.Length - 3).Trim();
					}
					bool flag3 = false;
					if (!string.IsNullOrEmpty(text))
					{
						flag3 = (flag2 ? text.StartsWith(value3, StringComparison.OrdinalIgnoreCase) : (text3.Equals(text, StringComparison.OrdinalIgnoreCase) || text3.Contains("[" + text + "]") || (text.Length > 3 && text3.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)));
					}
					OpXORCTjhH(item);
					if (flag3 && !flag)
					{
						Brush brush_ = dZoOZ0Ldyc(MofOdRZvoE);
						MFdOTKI4SU("Active tab match found! Title: '" + text2 + "' -> Coloring with " + MofOdRZvoE);
						ltrObGBPFo(item, brush_, bool_2: false);
					}
					else
					{
						ltrObGBPFo(item, null, bool_2: true);
					}
				}
				continue;
				IL_0231:
				object obj5;
				text2 = (string)obj5;
				goto IL_0233;
				IL_01f8:
				if (string.IsNullOrEmpty(text2))
				{
					PropertyInfo property4 = type.GetProperty("Content");
					if (property4 != null)
					{
						object? value4 = property4.GetValue(item);
						if (value4 == null)
						{
							obj5 = null;
						}
						else
						{
							obj5 = value4.ToString();
							if (obj5 != null)
							{
								goto IL_0231;
							}
						}
						obj5 = "";
						goto IL_0231;
					}
				}
				goto IL_0233;
				IL_0352:
				text2 = (string)obj4;
				goto IL_01f8;
			}
			return;
			IL_0186:
			obj3 = null;
			goto IL_0188;
		}
		catch (Exception ex)
		{
			MFdOTKI4SU("Error in ColorizeRevitTabs: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private Brush dZoOZ0Ldyc(string string_1)
	{
		return string_1.ToLower() switch
		{
			"red" => (Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 57, 53)), 
			"purple" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(142, 36, 170)), 
			"orange" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 140, 0)), 
			"green" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(67, 160, 71)), 
			"blue" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 136, 229)), 
			"yellow" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(253, 216, 53)), 
			_ => Brushes.Transparent, 
		};
	}

	private void hHJOPr70Db(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
	{
		if (!(((Selector)cboActiveTabColor).SelectedItem is ComboBoxItem comboBoxItem))
		{
			return;
		}
		object tag = comboBoxItem.Tag;
		object obj;
		if (tag != null)
		{
			obj = tag.ToString();
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj = null;
		}
		obj = "None";
		goto IL_0026;
		IL_0026:
		MofOdRZvoE = (string)obj;
		o6PONMvflG("__ActiveTabColor__", (ViewTabSetting viewTabSetting_0) =>
		{
			viewTabSetting_0.ColorTag = MofOdRZvoE;
		});
		B5IO3py7Lc();
	}

	private void OpXORCTjhH(DependencyObject dependencyObject_0)
	{
		try
		{
			Button button = gKPOJKZspw<Button>(dependencyObject_0);
			if (button != null && VisualTreeHelper.GetParent((DependencyObject)(object)button) is System.Windows.Controls.Panel panel)
			{
				Button button2 = panel.Children.OfType<Button>().FirstOrDefault((Button b) => b.Name == "HTPinButton");
				if (button2 != null)
				{
					panel.Children.Remove(button2);
				}
			}
		}
		catch
		{
		}
	}

	private T gKPOJKZspw<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		if (dependencyObject_0 != null)
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
				T val = (T)(object)((child is T) ? child : null);
				if (val == null)
				{
					T val2 = gKPOJKZspw<T>(child);
					if (val2 != null)
					{
						return val2;
					}
					continue;
				}
				return val;
			}
			return default;
		}
		return default;
	}

	private void ltrObGBPFo(DependencyObject dependencyObject_0, Brush brush_0, bool bool_2)
	{
		if (dependencyObject_0 == null)
		{
			return;
		}
		if (!(dependencyObject_0 is Button))
		{
			if (dependencyObject_0 is System.Windows.Controls.Control control)
			{
				if (!bool_2)
				{
					control.Background = brush_0;
				}
				else
				{
					((DependencyObject)control).ClearValue(System.Windows.Controls.Control.BackgroundProperty);
				}
			}
			else if (!(dependencyObject_0 is Border border))
			{
				if (dependencyObject_0 is System.Windows.Controls.Panel panel)
				{
					if (bool_2)
					{
						((DependencyObject)panel).ClearValue(System.Windows.Controls.Panel.BackgroundProperty);
					}
					else
					{
						panel.Background = brush_0;
					}
				}
			}
			else if (!bool_2)
			{
				border.Background = brush_0;
			}
			else
			{
				((DependencyObject)border).ClearValue(Border.BackgroundProperty);
			}
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
		{
			ltrObGBPFo(VisualTreeHelper.GetChild(dependencyObject_0, i), brush_0, bool_2);
		}
	}

	private void D4WOvkSar6(DependencyObject dependencyObject_0, string string_1, List<DependencyObject> list_0)
	{
		if (dependencyObject_0 == null)
		{
			return;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			if (((object)child).GetType().Name.IndexOf(string_1, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				list_0.Add(child);
			}
			D4WOvkSar6(child, string_1, list_0);
		}
	}

	private string ho7OBnRnuI(ViewType viewType_0)
	{
		return viewType_0 switch
		{
			ViewType.Legend => "Chu thich", 
			ViewType.Rendering => "Render", 
			ViewType.Section => "Mat cat", 
			ViewType.ThreeD => "3D", 
			ViewType.FloorPlan => "Mat bang", 
			ViewType.CeilingPlan => "Tran", 
			ViewType.Elevation => "Mat dung", 
			ViewType.DrawingSheet => "Ban ve", 
			ViewType.Schedule => "Thong ke", 
			ViewType.DraftingView => "Chi tiet", 
			_ => viewType_0.ToString(), 
		};
	}

	private void OHVOG9SqKw()
	{
		List<ES5352TgYIW7DOILT7wc> list = Model.OpenViews.OrderByDescending((ES5352TgYIW7DOILT7wc x) => x.IsActive).ThenBy((ES5352TgYIW7DOILT7wc x) => x.Title, StringComparer.OrdinalIgnoreCase).ToList();
		Model.OpenViews.Clear();
		foreach (ES5352TgYIW7DOILT7wc item in list)
		{
			Model.OpenViews.Add(item);
		}
	}

	private void nK2OhXiFkq(object sender, MouseButtonEventArgs e)
	{
		TNTOQrBFLr();
	}

	private void casOwlv8Ke(object sender, RoutedEventArgs e)
	{
		TNTOQrBFLr();
	}

	private void TNTOQrBFLr()
	{
		if (!(((Selector)lstOpenViews).SelectedItem is ES5352TgYIW7DOILT7wc eS5352TgYIW7DOILT7wc))
		{
			return;
		}
		ElementId g2dTaT0JKaa = eS5352TgYIW7DOILT7wc.Id;
		fGGOF23N1W.Action = (UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			if (activeUIDocument != null && activeUIDocument.Document.GetElement(g2dTaT0JKaa) is View activeView)
			{
				activeUIDocument.ActiveView = activeView;
			}
		};
		urYOAcHl1O.Raise();
	}

	private void G1fO6DhmZI(object sender, RoutedEventArgs e)
	{
		ES5352TgYIW7DOILT7wc eS5352TgYIW7DOILT7wc = null;
		eS5352TgYIW7DOILT7wc = ((sender is FrameworkElement { DataContext: ES5352TgYIW7DOILT7wc dataContext }) ? dataContext : (((Selector)lstOpenViews).SelectedItem as ES5352TgYIW7DOILT7wc));
		if (eS5352TgYIW7DOILT7wc == null)
		{
			return;
		}
		ElementId xZeTaPCBK8u = eS5352TgYIW7DOILT7wc.Id;
		fGGOF23N1W.Action = (UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				if (activeUIDocument.ActiveView != null && activeUIDocument.ActiveView.Id == xZeTaPCBK8u && activeUIDocument.GetOpenUIViews().Count <= 1)
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show("Khong the dong view tab cuoi cung dang mo. Revit yeu cau co it nhat mot view duoc mo.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}));
					return;
				}
				activeUIDocument.GetOpenUIViews().FirstOrDefault((UIView x) => x.ViewId == xZeTaPCBK8u)?.Close();
			}
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				WsLOcA9Ymd();
			}));
		};
		urYOAcHl1O.Raise();
	}

	private void aOYOrL2NSo(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)lstOpenViews).SelectedItem is ES5352TgYIW7DOILT7wc eS5352TgYIW7DOILT7wc))
		{
			return;
		}
		ElementId B47TavmlMGS = eS5352TgYIW7DOILT7wc.Id;
		fGGOF23N1W.Action = (UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				if (activeUIDocument.Document.GetElement(B47TavmlMGS) is View activeView)
				{
					activeUIDocument.ActiveView = activeView;
				}
				IList<UIView> openUIViews = activeUIDocument.GetOpenUIViews();
				ElementId id = activeUIDocument.ActiveView.Id;
				foreach (UIView item in openUIViews)
				{
					if (!(item.ViewId == id))
					{
						item.Close();
					}
				}
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					WsLOcA9Ymd();
				}));
			}
		};
		urYOAcHl1O.Raise();
	}

	private void gCiOXYftqK(object sender, RoutedEventArgs e)
	{
		fGGOF23N1W.Action = (UIApplication uiapplication_1) =>
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				IList<UIView> openUIViews = activeUIDocument.GetOpenUIViews();
				ElementId elementId = activeUIDocument.ActiveView?.Id;
				foreach (UIView item in openUIViews)
				{
					if (!(elementId != null) || !(item.ViewId == elementId))
					{
						item.Close();
					}
				}
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					WsLOcA9Ymd();
				}));
			}
		};
		urYOAcHl1O.Raise();
	}

	private void IRZO06llxA(object sender, RoutedEventArgs e)
	{
		KUWO244v2c();
		WsLOcA9Ymd();
	}

	private void KUWO244v2c()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			using StreamWriter streamWriter = new StreamWriter(Path.Combine(text, "wpf_dump.txt"), append: false, Encoding.UTF8);
			streamWriter.WriteLine($"=== WPF Windows Dump {DateTime.Now} ===");
			WindowCollection windows = Application.Current.Windows;
			streamWriter.WriteLine($"Total windows: {windows.Count}");
			foreach (Window item in windows)
			{
				if (item != null)
				{
					streamWriter.WriteLine($"Window: {((object)item).GetType().FullName} | Title: '{item.Title}' | IsVisible: {item.IsVisible}");
					nuLOfagvnu((DependencyObject)(object)item, 1, streamWriter);
				}
			}
			streamWriter.WriteLine("\n=== Presentation Sources ===");
			int num = 0;
			foreach (PresentationSource currentSource in PresentationSource.CurrentSources)
			{
				num++;
				if (currentSource != null && currentSource.RootVisual != null)
				{
					streamWriter.WriteLine($"Source #{num}: Type: {((object)currentSource).GetType().FullName} | Root Type: {((object)currentSource.RootVisual).GetType().FullName}");
					nuLOfagvnu((DependencyObject)(object)currentSource.RootVisual, 1, streamWriter);
				}
			}
		}
		catch (Exception ex)
		{
			MFdOTKI4SU("Error in DumpWpfTree: " + ex.Message);
		}
	}

	private void nuLOfagvnu(DependencyObject dependencyObject_0, int int_0, StreamWriter streamWriter_0)
	{
		if (dependencyObject_0 == null)
		{
			return;
		}
		try
		{
			string name = ((object)dependencyObject_0).GetType().Name;
			string fullName = ((object)dependencyObject_0).GetType().FullName;
			string value;
			string value2;
			object obj;
			if (name.Contains("Tab") || name.Contains("Mdi") || name.Contains("Dock") || name.Contains("View") || name.Contains("Document") || name.Contains("Window") || name.Contains("Frame") || name.Contains("Host"))
			{
				value = "";
				PropertyInfo property = ((object)dependencyObject_0).GetType().GetProperty("Title");
				if (property != null)
				{
					value = (property.GetValue(dependencyObject_0) as string) ?? "";
				}
				value2 = "";
				PropertyInfo property2 = ((object)dependencyObject_0).GetType().GetProperty("Header");
				if (property2 != null)
				{
					object? value3 = property2.GetValue(dependencyObject_0);
					if (value3 != null)
					{
						obj = value3.ToString();
						if (obj != null)
						{
							goto IL_00ca;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_00ca;
				}
				goto IL_00cb;
			}
			goto IL_0181;
			IL_00ca:
			value2 = (string)obj;
			goto IL_00cb;
			IL_00cb:
			string value4 = "";
			if (dependencyObject_0 is TextBlock textBlock)
			{
				value4 = textBlock.Text;
			}
			streamWriter_0.WriteLine($"{new string(' ', int_0 * 2)}- {name} ({fullName}) | Title: '{value}' | Header: '{value2}' | Text: '{value4}'");
			goto IL_0181;
			IL_0181:
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
			{
				nuLOfagvnu(VisualTreeHelper.GetChild(dependencyObject_0, i), int_0 + 1, streamWriter_0);
			}
		}
		catch
		{
		}
	}

	private void aNrOIWtQTH(object sender, RoutedEventArgs e)
	{
		TNTOQrBFLr();
	}

	private void LFQOyGlRJe(object sender, RoutedEventArgs e)
	{
		G1fO6DhmZI(sender, e);
	}

	private void PuKOSRiahm()
	{
		Model.Tabs.Clear();
		RibbonControl ribbon = ComponentManager.Ribbon;
		if (ribbon == null)
		{
			return;
		}
		foreach (RibbonTab t in ribbon.Tabs)
		{
			bool flag = false;
			string[] source = new string[10] { "ID_TAB_ADDINS", "Modify", "HT-General", "HT-Modeling", "HT-Reinforcement", "LSTool-Gen", "LSTool-3D", "LSTool-Design", "LSTool-Rebar", "HT.TEST" };
			if (t.Id != null && Enumerable.Contains(source, t.Id))
			{
				flag = true;
			}
			string[] source2 = new string[6] { "HT Structural", "HtStructural", "HT-Structural", "HT_Structural", "Add-Ins", "AddIns" };
			if (flag || string.IsNullOrEmpty(t.Title) || !source2.Any((string k) => t.Title.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				if (!flag && !string.IsNullOrEmpty(t.Id) && source2.Any((string k) => t.Id.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				t.IsVisible = true;
			}
			Model.Tabs.Add(new fyHoTJTgEsiPwM2SUAYL
			{
				Id = t.Id,
				Title = t.Title,
				IsVisible = t.IsVisible,
				IsLocked = flag
			});
		}
	}

	private void Apply()
	{
		TabVisibilityStorage.tobnpMdXhDw(new TabVisibilityStorage.TabVisibility
		{
			Tabs = Model.Tabs.ToDictionary((fyHoTJTgEsiPwM2SUAYL x) => x.Id, (fyHoTJTgEsiPwM2SUAYL x) => x.IsVisible)
		});
	}

	private void Save()
	{
		TabVisibilityStorage.Save(new TabVisibilityStorage.TabVisibility
		{
			Tabs = Model.Tabs.ToDictionary((fyHoTJTgEsiPwM2SUAYL x) => x.Id, (fyHoTJTgEsiPwM2SUAYL x) => x.IsVisible)
		});
	}

	private void WjsOWpSgtr(object sender, RoutedEventArgs e)
	{
		Apply();
	}

	private void EbpO8bFEOX(object sender, RoutedEventArgs e)
	{
		Save();
		Apply();
		try
		{
			if (ComponentDispatcher.IsThreadModal)
			{
				DialogResult = true;
			}
		}
		catch
		{
		}
		Close();
	}

	private void pZWO5g7N6D(object sender, RoutedEventArgs e)
	{
		foreach (fyHoTJTgEsiPwM2SUAYL tab in Model.Tabs)
		{
			tab.IsVisible = true;
		}
	}

	private void hNKOuUjrIv(object sender, RoutedEventArgs e)
	{
		foreach (fyHoTJTgEsiPwM2SUAYL tab in Model.Tabs)
		{
			if (!tab.IsLocked)
			{
				tab.IsVisible = false;
			}
		}
	}

	private void qIHO1BLtjS(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Tệp JSON (*.json)|*.json|Tất cả các tệp (*.*)|*.*",
			DefaultExt = ".json",
			FileName = "CauHinhTab.json"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			TabVisibilityStorage.TabVisibility object_ = new TabVisibilityStorage.TabVisibility
			{
				Tabs = Model.Tabs.ToDictionary((fyHoTJTgEsiPwM2SUAYL x) => x.Id, (fyHoTJTgEsiPwM2SUAYL x) => x.IsVisible)
			};
			TabVisibilityStorage.JLxnpeX2m03(saveFileDialog.FileName, object_);
		}
	}

	private void emMO7vOGnZ(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Tệp JSON (*.json)|*.json|Tất cả các tệp (*.*)|*.*",
			DefaultExt = ".json"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		TabVisibilityStorage.TabVisibility tabVisibility = TabVisibilityStorage.xc8npimbV6B(openFileDialog.FileName);
		foreach (fyHoTJTgEsiPwM2SUAYL tab in Model.Tabs)
		{
			if (tabVisibility.Tabs.TryGetValue(tab.Id, out var value))
			{
				tab.IsVisible = value;
			}
		}
	}


	[CompilerGenerated]
	private void HxTOOjlQJv()
	{
		WsLOcA9Ymd();
	}

	[CompilerGenerated]
	private void BOXOqYkVcL(Task task_0)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			B5IO3py7Lc();
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void DMPOgtPFG7()
	{
		B5IO3py7Lc();
	}

	[CompilerGenerated]
	private void Pl9Oa6me4r(ViewTabSetting viewTabSetting_0)
	{
		viewTabSetting_0.ColorTag = MofOdRZvoE;
	}

	[CompilerGenerated]
	private void K5DOKa0ur2()
	{
		WsLOcA9Ymd();
	}

	[CompilerGenerated]
	private void IiROEMiabR(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			return;
		}
		IList<UIView> openUIViews = activeUIDocument.GetOpenUIViews();
		ElementId elementId = activeUIDocument.ActiveView?.Id;
		foreach (UIView item in openUIViews)
		{
			if (!(elementId != null) || !(item.ViewId == elementId))
			{
				item.Close();
			}
		}
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			WsLOcA9Ymd();
		}));
	}

	[CompilerGenerated]
	private void uWsO49bnPo()
	{
		WsLOcA9Ymd();
	}

	internal static bool ByVOPRhOQmYNUd0Eukor()
	{
		return kMyAl1hOwI4TokBSuBhv == null;
	}
}
