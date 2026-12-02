using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.ViewSheet.View.CreatePlanViewsFromLevel;

using Parameter = Autodesk.Revit.DB.Parameter;
using View = Autodesk.Revit.DB.View;

public partial class CreatePlanViewsFromLevelWindow : BaseWindow, IComponentConnector
{
	private sealed class B0toaMTKDmAtJlAsXYgh
	{
		[CompilerGenerated]
		private readonly ObservableCollection<string> IXNTKbFaWwj;

		[CompilerGenerated]
		private readonly ObservableCollection<string> hVgTKvN9hco;

		public ObservableCollection<string> TemplateOptions
		{
			[CompilerGenerated]
			get
			{
				return IXNTKbFaWwj;
			}
		}

		public ObservableCollection<string> ViewTypeOptions
		{
			[CompilerGenerated]
			get
			{
				return hVgTKvN9hco;
			}
		}

		public B0toaMTKDmAtJlAsXYgh(ObservableCollection<string> observableCollection_2, ObservableCollection<string> observableCollection_3)
		{
			IXNTKbFaWwj = observableCollection_2;
			hVgTKvN9hco = observableCollection_3;
		}
	}

	private sealed class JMvhuXTKBoUJMNUZKkX1 : ObservableObject
	{
		private bool VILTKG9VScx;

		private string wuDTKhYk9Wn;

		[CompilerGenerated]
		private readonly Level gpITKwtKwDO;

		[CompilerGenerated]
		private readonly string hXKTKQ34L44;

		internal static object UmWSYPrhcXVGjVwlr8By;

		public Level Element
		{
			[CompilerGenerated]
			get
			{
				return gpITKwtKwDO;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return hXKTKQ34L44;
			}
		}

		public bool IsSelected
		{
			get
			{
				return VILTKG9VScx;
			}
			set
			{
				if (VILTKG9VScx != value)
				{
					VILTKG9VScx = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public string CustomName
		{
			get
			{
				return wuDTKhYk9Wn;
			}
			set
			{
				if (!(wuDTKhYk9Wn == value))
				{
					wuDTKhYk9Wn = value;
					OnPropertyChanged("CustomName");
				}
			}
		}

		public JMvhuXTKBoUJMNUZKkX1(Level level_1)
		{
			gpITKwtKwDO = level_1;
			hXKTKQ34L44 = level_1.Name;
			wuDTKhYk9Wn = level_1.Name;
		}

		internal static bool gE171qrhTbwXh6iG0QYR()
		{
			return UmWSYPrhcXVGjVwlr8By == null;
		}
	}

	private sealed class gILpZwTK68Ie5sxiK75I : ObservableObject
	{
		private string gERTKrVNbv4;

		private string qppTKXb8X4l;

		private string eqRTK08Y1DQ;

		private string BNHTK26AYjW;

		private static object kZpRdurhZBQ8MWK2ZnbX;

		public string Name
		{
			get
			{
				return gERTKrVNbv4;
			}
			set
			{
				if (!(gERTKrVNbv4 == value))
				{
					gERTKrVNbv4 = value;
					OnPropertyChanged("Name");
				}
			}
		}

		public string Rule
		{
			get
			{
				return qppTKXb8X4l;
			}
			set
			{
				if (!(qppTKXb8X4l == value))
				{
					qppTKXb8X4l = ((!string.IsNullOrWhiteSpace(value)) ? value : "{View Name} - {Level}");
					OnPropertyChanged("Rule");
				}
			}
		}

		public string Template
		{
			get
			{
				return eqRTK08Y1DQ;
			}
			set
			{
				if (!(eqRTK08Y1DQ == value))
				{
					eqRTK08Y1DQ = value ?? string.Empty;
					OnPropertyChanged("Template");
				}
			}
		}

		public string ViewType
		{
			get
			{
				return BNHTK26AYjW;
			}
			set
			{
				if (!(BNHTK26AYjW == value))
				{
					BNHTK26AYjW = value ?? string.Empty;
					OnPropertyChanged("ViewType");
				}
			}
		}

		public gILpZwTK68Ie5sxiK75I(string string_4, string string_5, string string_6, string string_7)
		{
			gERTKrVNbv4 = string_4;
			qppTKXb8X4l = ((!string.IsNullOrWhiteSpace(string_5)) ? string_5 : "{View Name} - {Level}");
			eqRTK08Y1DQ = string_6 ?? string.Empty;
			BNHTK26AYjW = string_7 ?? string.Empty;
		}

		internal static bool j8JnSDrhPSnNsUkqdJEK()
		{
			return kZpRdurhZBQ8MWK2ZnbX == null;
		}
	}

	private sealed class BUAhOKTKfdsA0ur9CjsF : ObservableObject
	{
		private bool vHBTKISTQqS = true;

		[CompilerGenerated]
		private readonly gILpZwTK68Ie5sxiK75I my3TKyPjtFM;

		private static object QSZIRdrhJUTAEbVl3JeE;

		public gILpZwTK68Ie5sxiK75I Config
		{
			[CompilerGenerated]
			get
			{
				return my3TKyPjtFM;
			}
		}

		public string Name => Config.Name;

		public string Rule => Config.Rule;

		public bool IsSelected
		{
			get
			{
				return vHBTKISTQqS;
			}
			set
			{
				if (vHBTKISTQqS != value)
				{
					vHBTKISTQqS = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public BUAhOKTKfdsA0ur9CjsF(gILpZwTK68Ie5sxiK75I gILpZwTK68Ie5sxiK75I_1)
		{
			my3TKyPjtFM = gILpZwTK68Ie5sxiK75I_1;
		}

		internal static bool xfp0O9rhDIE2FAJtQoWn()
		{
			return QSZIRdrhJUTAEbVl3JeE == null;
		}
	}

	private sealed class JusmHiTKSMkTTap2mOFf
	{
		[CompilerGenerated]
		private readonly JMvhuXTKBoUJMNUZKkX1 Ub6TKWYuXQT;

		[CompilerGenerated]
		private readonly gILpZwTK68Ie5sxiK75I VQtTK85a4xC;

		[CompilerGenerated]
		private readonly string umITK56b8Of;

		[CompilerGenerated]
		private readonly string VwWTKuLwpa4;

		[CompilerGenerated]
		private readonly string yThTK1mAVFT;

		[CompilerGenerated]
		private readonly string Cj5TK7tJdxu;

		[CompilerGenerated]
		private readonly string M6dTKO7NwOo;

		private static object qZUr5NrhvxowKt9DsULV;

		public JMvhuXTKBoUJMNUZKkX1 Level
		{
			[CompilerGenerated]
			get
			{
				return Ub6TKWYuXQT;
			}
		}

		public gILpZwTK68Ie5sxiK75I Config
		{
			[CompilerGenerated]
			get
			{
				return VQtTK85a4xC;
			}
		}

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return umITK56b8Of;
			}
		}

		public string ViewBaseName
		{
			[CompilerGenerated]
			get
			{
				return VwWTKuLwpa4;
			}
		}

		public string FullViewName
		{
			[CompilerGenerated]
			get
			{
				return yThTK1mAVFT;
			}
		}

		public string Template
		{
			[CompilerGenerated]
			get
			{
				return Cj5TK7tJdxu;
			}
		}

		public string ViewType
		{
			[CompilerGenerated]
			get
			{
				return M6dTKO7NwOo;
			}
		}

		public JusmHiTKSMkTTap2mOFf(JMvhuXTKBoUJMNUZKkX1 jmvhuXTKBoUJMNUZKkX1_1, gILpZwTK68Ie5sxiK75I gILpZwTK68Ie5sxiK75I_1, string string_5)
		{
			Ub6TKWYuXQT = jmvhuXTKBoUJMNUZKkX1_1;
			VQtTK85a4xC = gILpZwTK68Ie5sxiK75I_1;
			umITK56b8Of = jmvhuXTKBoUJMNUZKkX1_1.Name;
			VwWTKuLwpa4 = gILpZwTK68Ie5sxiK75I_1.Name;
			yThTK1mAVFT = string_5;
			Cj5TK7tJdxu = gILpZwTK68Ie5sxiK75I_1.Template;
			M6dTKO7NwOo = gILpZwTK68Ie5sxiK75I_1.ViewType;
		}

		internal static bool AX6EgdrhBETcLBTaCoVe()
		{
			return qZUr5NrhvxowKt9DsULV == null;
		}
	}

	private sealed class fhYgn8TKqu5bVlkRrrBD
	{
		[CompilerGenerated]
		private string? wcqTKgnR8Gl;

		[CompilerGenerated]
		private string? jQmTKa0X9h5;

		[CompilerGenerated]
		private string? r0JTKKTnimA;

		[CompilerGenerated]
		private string? uGBTKEhrOCJ;

		private static object? ixropsrhhMPZZnt1ofdA;

		[JsonPropertyName("name")]
		public string? Name
		{
			[CompilerGenerated]
			get
			{
				return wcqTKgnR8Gl;
			}
			[CompilerGenerated]
			set
			{
				wcqTKgnR8Gl = value;
			}
		}

		[JsonPropertyName("rule")]
		public string? Rule
		{
			[CompilerGenerated]
			get
			{
				return jQmTKa0X9h5;
			}
			[CompilerGenerated]
			set
			{
				jQmTKa0X9h5 = value;
			}
		}

		[JsonPropertyName("template")]
		public string? Template
		{
			[CompilerGenerated]
			get
			{
				return r0JTKKTnimA;
			}
			[CompilerGenerated]
			set
			{
				r0JTKKTnimA = value;
			}
		}

		[JsonPropertyName("view_type")]
		public string? ViewType
		{
			[CompilerGenerated]
			get
			{
				return uGBTKEhrOCJ;
			}
			[CompilerGenerated]
			set
			{
				uGBTKEhrOCJ = value;
			}
		}

		internal static bool EYeSoPrhwNrqJxxcm02D()
		{
			return ixropsrhhMPZZnt1ofdA == null;
		}
	}

	private readonly UIApplication pS2Krxkqxa;

	private readonly UIDocument kRSKXuCXKg;

	private readonly Document i9cK0nmr2D;

	private readonly CreatePlanViewsFromLevelHandler m8cK2i0LpN;

	private readonly ExternalEvent Us7KfRhjM9;

	private readonly ObservableCollection<JMvhuXTKBoUJMNUZKkX1> fVnKI3Qbfb = new ObservableCollection<JMvhuXTKBoUJMNUZKkX1>();

	private readonly ObservableCollection<BUAhOKTKfdsA0ur9CjsF> RlWKy5SgFZ = new ObservableCollection<BUAhOKTKfdsA0ur9CjsF>();

	private readonly ObservableCollection<JusmHiTKSMkTTap2mOFf> M71KSQHvTe = new ObservableCollection<JusmHiTKSMkTTap2mOFf>();

	private readonly ObservableCollection<gILpZwTK68Ie5sxiK75I> xwbKWBbHqg = new ObservableCollection<gILpZwTK68Ie5sxiK75I>();

	private readonly ObservableCollection<string> aoFK8piggv = new ObservableCollection<string>();

	private readonly ObservableCollection<string> lVSK5OkvHI = new ObservableCollection<string>();

	private string JuKKuWBjER;

	private readonly string d6mK1pi3dQ;

	private readonly string oXtK76AOFc;

	private bool y8KKOtFkM8;

	private static object QIxGhhhqCAunpt0LfEMm;

	public CreatePlanViewsFromLevelWindow(UIApplication uiapplication_1)
	{
		pS2Krxkqxa = uiapplication_1 ?? throw new System.ArgumentNullException("uiApp");
		kRSKXuCXKg = pS2Krxkqxa.ActiveUIDocument ?? throw new System.InvalidOperationException("ActiveUIDocument is null.");
		i9cK0nmr2D = kRSKXuCXKg.Document;
		InitializeComponent();
		m8cK2i0LpN = new CreatePlanViewsFromLevelHandler();
		Us7KfRhjM9 = ExternalEvent.Create(m8cK2i0LpN);
		d6mK1pi3dQ = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "CreatePlanViews_ConfigPath.txt");
		oXtK76AOFc = Path.Combine(Path.GetTempPath(), "HtStructural_CreatePlanViews_log.txt");
		string text = null;
		try
		{
			if (File.Exists(d6mK1pi3dQ))
			{
				string text2 = File.ReadAllText(d6mK1pi3dQ, Encoding.UTF8)?.Trim();
				if (!string.IsNullOrEmpty(text2) && (Directory.Exists(Path.GetDirectoryName(text2)) || File.Exists(text2)))
				{
					text = text2;
				}
			}
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(text))
		{
			JuKKuWBjER = text;
		}
		else
		{
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural");
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			JuKKuWBjER = Path.Combine(text3, "HtStructural_PlanViewConfig.txt");
			try
			{
				File.WriteAllText(d6mK1pi3dQ, JuKKuWBjER, Encoding.UTF8);
			}
			catch
			{
			}
		}
		configPathTextBox.Text = JuKKuWBjER;
		((ItemsControl)levelsDataGrid).ItemsSource = fVnKI3Qbfb;
		((ItemsControl)viewSelectionListBox).ItemsSource = RlWKy5SgFZ;
		((ItemsControl)reviewDataGrid).ItemsSource = M71KSQHvTe;
		((ItemsControl)viewConfigDataGrid).ItemsSource = xwbKWBbHqg;
		DataContext = new B0toaMTKDmAtJlAsXYgh(aoFK8piggv, lVSK5OkvHI);
		BMdazXOGcS();
		DtkKVwTcuV();
		wEjKn8FXOa();
		JqDKCFL0Np();
		E5fKi8Im2i();
	}

	private void Log(string message)
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter(oXtK76AOFc, append: true, Encoding.UTF8);
			streamWriter.WriteLine("[{0:yyyy-MM-dd HH:mm:ss}] {1}", DateTime.Now, message);
		}
		catch
		{
		}
	}

	private void BMdazXOGcS()
	{
		try
		{
			fVnKI3Qbfb.Clear();
			foreach (Level item in (from Level l in new FilteredElementCollector(i9cK0nmr2D).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList())
			{
				fVnKI3Qbfb.Add(new JMvhuXTKBoUJMNUZKkX1(item));
			}
			Log($"Loaded {fVnKI3Qbfb.Count} levels.");
		}
		catch (Exception ex)
		{
			Log("Failed to load levels: " + ex);
			TaskDialog.Show("Loi", "Khong the tai danh sach levels.");
		}
	}

	private void DtkKVwTcuV()
	{
		aoFK8piggv.Clear();
		aoFK8piggv.Add(string.Empty);
		try
		{
			foreach (string item in (from v in (from View v in new FilteredElementCollector(i9cK0nmr2D).OfClass(typeof(View))
					where v.IsTemplate
					select v).OrderBy((View v) => v.Name, StringComparer.CurrentCultureIgnoreCase)
				select v.Name).Distinct(StringComparer.CurrentCultureIgnoreCase))
			{
				aoFK8piggv.Add(item);
			}
		}
		catch (Exception ex)
		{
			Log("Failed to load templates: " + ex);
		}
		lVSK5OkvHI.Clear();
		lVSK5OkvHI.Add(string.Empty);
		try
		{
			foreach (ViewFamilyType item2 in (from ViewFamilyType t in new FilteredElementCollector(i9cK0nmr2D).OfClass(typeof(ViewFamilyType))
				where t.ViewFamily == ViewFamily.StructuralPlan || t.ViewFamily == ViewFamily.FloorPlan || t.ViewFamily == ViewFamily.CeilingPlan
				select t).OrderBy((ViewFamilyType t) => t.Name, StringComparer.CurrentCultureIgnoreCase))
			{
				lVSK5OkvHI.Add(item2.Name);
			}
		}
		catch (Exception ex2)
		{
			Log("Failed to load view types: " + ex2);
		}
	}

	private void wEjKn8FXOa()
	{
		xwbKWBbHqg.Clear();
		bool flag = false;
		try
		{
			if (File.Exists(JuKKuWBjER))
			{
				string[] array = File.ReadAllLines(JuKKuWBjER, Encoding.UTF8);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('\t');
					if (array2.Length >= 4)
					{
						xwbKWBbHqg.Add(new gILpZwTK68Ie5sxiK75I(array2[0], array2[1], array2[2], array2[3]));
					}
				}
				flag = true;
				Log($"Loaded {xwbKWBbHqg.Count} view configs from file.");
			}
			if (flag && xwbKWBbHqg.Count != 0)
			{
				if (!IMjKwPxDds(xwbKWBbHqg))
				{
					return;
				}
				Log("Legacy config detected. Upgrading from bundled database.");
				IReadOnlyList<gILpZwTK68Ie5sxiK75I> readOnlyList = E5EKUmVbRK();
				if (readOnlyList.Count > 0)
				{
					xwbKWBbHqg.Clear();
					foreach (gILpZwTK68Ie5sxiK75I item in readOnlyList)
					{
						xwbKWBbHqg.Add(item);
					}
					cEBKsUbxq9();
					TaskDialog.Show("Thong bao", "Da cap nhat cau hinh view mau moi.");
				}
				else
				{
					Log("Bundled database unavailable during upgrade.");
				}
			}
			else
			{
				Kg7KH4lgqb();
				cEBKsUbxq9();
			}
		}
		catch (Exception ex)
		{
			Log("Failed to load config: " + ex);
			Kg7KH4lgqb();
		}
	}

	private void cEBKsUbxq9()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (gILpZwTK68Ie5sxiK75I item in xwbKWBbHqg)
			{
				stringBuilder.Append(item.Name.Replace('\t', ' '));
				stringBuilder.Append('\t');
				stringBuilder.Append(item.Rule.Replace('\t', ' '));
				stringBuilder.Append('\t');
				stringBuilder.Append((item.Template ?? string.Empty).Replace('\t', ' '));
				stringBuilder.Append('\t');
				stringBuilder.Append((item.ViewType ?? string.Empty).Replace('\t', ' '));
				stringBuilder.AppendLine();
			}
			File.WriteAllText(JuKKuWBjER, stringBuilder.ToString(), Encoding.UTF8);
			Log("Configuration saved.");
		}
		catch (Exception ex)
		{
			Log("Failed to save config: " + ex);
			TaskDialog.Show("Loi", "Khong the luu cau hinh.");
		}
	}

	private void Kg7KH4lgqb()
	{
		xwbKWBbHqg.Clear();
		IReadOnlyList<gILpZwTK68Ie5sxiK75I> readOnlyList = E5EKUmVbRK();
		if (readOnlyList.Count <= 0)
		{
			xwbKWBbHqg.Add(new gILpZwTK68Ie5sxiK75I("M?t b?ng k?t c?u", "{View Name} - {Level}", string.Empty, "Structural Plan"));
			xwbKWBbHqg.Add(new gILpZwTK68Ie5sxiK75I("Mat bang san", "{Level}_{View Name}", string.Empty, "Floor Plan"));
			Log("Bundled database not found. Loaded fallback configs.");
			return;
		}
		foreach (gILpZwTK68Ie5sxiK75I item in readOnlyList)
		{
			xwbKWBbHqg.Add(item);
		}
		Log($"Loaded {xwbKWBbHqg.Count} view configs from bundled database.");
	}

	private IReadOnlyList<gILpZwTK68Ie5sxiK75I> E5EKUmVbRK()
	{
		try
		{
			string text = lH6KLxTRht();
			if (string.IsNullOrWhiteSpace(text) || !File.Exists(text))
			{
				return Array.Empty<gILpZwTK68Ie5sxiK75I>();
			}
			List<fhYgn8TKqu5bVlkRrrBD> list = JsonSerializerHelper.cGBnYC0I6N9<List<fhYgn8TKqu5bVlkRrrBD>>(File.ReadAllText(text, Encoding.UTF8));
			if (list == null || list.Count == 0)
			{
				return Array.Empty<gILpZwTK68Ie5sxiK75I>();
			}
			return (from r in list
				where !string.IsNullOrWhiteSpace(r.Name)
				select new gILpZwTK68Ie5sxiK75I(r.Name.Trim(), string.IsNullOrWhiteSpace(r.Rule) ? "{View Name} - {Level}" : r.Rule, r.Template ?? string.Empty, r.ViewType ?? string.Empty)).ToList();
		}
		catch (Exception ex)
		{
			Log("Failed to parse bundled config: " + ex);
			return Array.Empty<gILpZwTK68Ie5sxiK75I>();
		}
	}

	private static string? lH6KLxTRht()
	{
		string directoryName = Path.GetDirectoryName(typeof(CreatePlanViewsFromLevelWindow).Assembly.Location);
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			list.Add(Path.Combine(directoryName, "Resources", "CreatePlanViewDefaultConfig.json"));
			list.Add(Path.Combine(directoryName, "CreatePlanViewDefaultConfig.json"));
		}
		if (!string.IsNullOrWhiteSpace(baseDirectory))
		{
			list.Add(Path.Combine(baseDirectory, "Resources", "CreatePlanViewDefaultConfig.json"));
			list.Add(Path.Combine(baseDirectory, "CreatePlanViewDefaultConfig.json"));
		}
		foreach (string item in list)
		{
			if (!string.IsNullOrWhiteSpace(item) && File.Exists(item))
			{
				return item;
			}
		}
		return null;
	}

	private void JqDKCFL0Np()
	{
		bool flag = false;
		foreach (gILpZwTK68Ie5sxiK75I item in xwbKWBbHqg)
		{
			if (!string.IsNullOrEmpty(item.ViewType) && !lVSK5OkvHI.Contains(item.ViewType))
			{
				item.ViewType = string.Empty;
				flag = true;
			}
			if (!string.IsNullOrEmpty(item.Template) && !aoFK8piggv.Contains(item.Template))
			{
				item.Template = string.Empty;
				flag = true;
			}
		}
		if (flag)
		{
			Log("Some configurations were reset because they are not valid in the current document.");
		}
	}

	private void E5fKi8Im2i()
	{
		RlWKy5SgFZ.Clear();
		foreach (gILpZwTK68Ie5sxiK75I item in xwbKWBbHqg)
		{
			RlWKy5SgFZ.Add(new BUAhOKTKfdsA0ur9CjsF(item));
		}
	}

	private void A3hKe7Us8M(object sender, RoutedEventArgs e)
	{
		foreach (JMvhuXTKBoUJMNUZKkX1 item in fVnKI3Qbfb)
		{
			item.IsSelected = true;
		}
	}

	private void CZvKl90aEj(object sender, RoutedEventArgs e)
	{
		foreach (JMvhuXTKBoUJMNUZKkX1 item in fVnKI3Qbfb)
		{
			item.IsSelected = false;
		}
	}

	private void UiUKMW9w8v(object sender, RoutedEventArgs e)
	{
		foreach (BUAhOKTKfdsA0ur9CjsF item in RlWKy5SgFZ)
		{
			item.IsSelected = true;
		}
	}

	private void g3fK9GkHtF(object sender, RoutedEventArgs e)
	{
		foreach (BUAhOKTKfdsA0ur9CjsF item in RlWKy5SgFZ)
		{
			item.IsSelected = false;
		}
	}

	private void iXRKxn1Cn6(object sender, RoutedEventArgs e)
	{
		List<JMvhuXTKBoUJMNUZKkX1> list = fVnKI3Qbfb.Where((JMvhuXTKBoUJMNUZKkX1 l) => l.IsSelected).ToList();
		List<BUAhOKTKfdsA0ur9CjsF> list2 = RlWKy5SgFZ.Where((BUAhOKTKfdsA0ur9CjsF v) => v.IsSelected).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Vui long chon it nhat mot Level.");
		}
		else if (list2.Count != 0)
		{
			int num = 0;
			foreach (JMvhuXTKBoUJMNUZKkX1 item in list)
			{
				foreach (BUAhOKTKfdsA0ur9CjsF item2 in list2)
				{
					string X3RTKoy0QF5 = aqjKhKIiTC(item2.Config.Rule, item2.Config.Name, item.CustomName, item.Name);
					if (!M71KSQHvTe.Any((JusmHiTKSMkTTap2mOFf r) => r.FullViewName.Equals(X3RTKoy0QF5, StringComparison.OrdinalIgnoreCase)))
					{
						M71KSQHvTe.Add(new JusmHiTKSMkTTap2mOFf(item, item2.Config, X3RTKoy0QF5));
						num++;
					}
				}
			}
			Log($"Added {num} items to review.");
		}
		else
		{
			TaskDialog.Show("Thong bao", "Vui long chon it nhat mot View.");
		}
	}

	private void tOZKmb3T0a(object sender, RoutedEventArgs e)
	{
		kMwKDaEuTc();
	}

	private void lWDKjjDe7V(object sender, RoutedEventArgs e)
	{
		kMwKDaEuTc();
	}

	private void O5vKN8bPRd(object sender, RoutedEventArgs e)
	{
		M71KSQHvTe.Clear();
	}

	private void aWaKcBAkxa(object sender, RoutedEventArgs e)
	{
		xwbKWBbHqg.Add(new gILpZwTK68Ie5sxiK75I("View Name", "{View Name} - {Level}", string.Empty, string.Empty));
		E5fKi8Im2i();
	}

	private void V9qKT14S4P(object sender, RoutedEventArgs e)
	{
		if (((Selector)viewConfigDataGrid).SelectedItem is gILpZwTK68Ie5sxiK75I item)
		{
			xwbKWBbHqg.Remove(item);
			E5fKi8Im2i();
		}
	}

	private void iVXK3UXEoX(object sender, RoutedEventArgs e)
	{
		xwbKWBbHqg.Clear();
		E5fKi8Im2i();
	}

	private void TT1KZEfOWC(object sender, RoutedEventArgs e)
	{
		cEBKsUbxq9();
		TaskDialog.Show("Thanh cong", $"Da luu {xwbKWBbHqg.Count} cau hinh view.");
	}

	private void CaRKP00Brp(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Chon file luu cau hinh",
			Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
			DefaultExt = ".txt",
			FileName = Path.GetFileName(JuKKuWBjER)
		};
		if (!string.IsNullOrEmpty(JuKKuWBjER))
		{
			try
			{
				saveFileDialog.InitialDirectory = Path.GetDirectoryName(JuKKuWBjER);
			}
			catch
			{
			}
		}
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		string fileName = saveFileDialog.FileName;
		if (string.IsNullOrWhiteSpace(fileName))
		{
			return;
		}
		JuKKuWBjER = fileName;
		configPathTextBox.Text = JuKKuWBjER;
		try
		{
			string directoryName = Path.GetDirectoryName(d6mK1pi3dQ);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(d6mK1pi3dQ, JuKKuWBjER, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			Log("Failed to save master config path: " + ex);
		}
		if (!File.Exists(JuKKuWBjER))
		{
			cEBKsUbxq9();
			TaskDialog.Show("Thong bao", "Da tao file cau hinh moi va luu thiet la hien tai vao do.");
			return;
		}
		wEjKn8FXOa();
		JqDKCFL0Np();
		E5fKi8Im2i();
		TaskDialog.Show("Thong bao", "Da nap cau hinh tu file moi chon.");
	}

	private void lCtKREpHVe(object sender, RoutedEventArgs e)
	{
		if (M71KSQHvTe.Count == 0)
		{
			TaskDialog.Show("Loi", "Danh sach Review dang trong.");
			return;
		}
		((UIElement)createViewsButton).IsEnabled = false;
		m8cK2i0LpN.HVuKa7tce3((UIApplication uiapplication_1) =>
		{
			try
			{
				Document document = uiapplication_1.ActiveUIDocument?.Document;
				if (document != null)
				{
					nXlKb1O2EH(document);
				}
			}
			finally
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					((UIElement)createViewsButton).IsEnabled = true;
				}));
			}
		});
		Us7KfRhjM9.Raise();
	}

	private void CQqKJTS886(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void kMwKDaEuTc()
	{
		foreach (JusmHiTKSMkTTap2mOFf item in ((MultiSelector)reviewDataGrid).SelectedItems.Cast<JusmHiTKSMkTTap2mOFf>().ToList())
		{
			M71KSQHvTe.Remove(item);
		}
	}

	private void nXlKb1O2EH(Document document_1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string text = string.Empty;
		using Transaction transaction = new Transaction(document_1, "Create Plan Views from Level");
		transaction.Start();
		foreach (JusmHiTKSMkTTap2mOFf item in M71KSQHvTe.ToList())
		{
			if (rxpKvVVRVd(document_1, item.FullViewName) == null)
			{
				ElementId elementId = T42KGbrN9S(document_1, item.Config.ViewType);
				if (!(elementId == ElementId.InvalidElementId))
				{
					try
					{
						ViewPlan viewPlan = ViewPlan.Create(document_1, elementId, item.Level.Element.Id);
						viewPlan.Name = item.FullViewName;
						ElementId elementId2 = YRpKBDriIr(document_1, item.Config.Template);
						if (elementId2 != ElementId.InvalidElementId)
						{
							viewPlan.ViewTemplateId = elementId2;
						}
						M71KSQHvTe.Remove(item);
						num++;
					}
					catch (Autodesk.Revit.Exceptions.ArgumentException)
					{
						num2++;
					}
					catch (Exception ex2)
					{
						num3++;
						text = ex2.Message;
					}
				}
				else
				{
					num3++;
					text = "Khong tim thay View Type: '" + item.Config.ViewType + "'";
				}
			}
			else
			{
				num2++;
			}
		}
		transaction.Commit();
		string text2 = $"Da tao {num} view.";
		if (num2 > 0)
		{
			text2 += $"\nBo qua {num2} view (da ton tai).";
		}
		if (num3 > 0)
		{
			text2 += $"\nG?p l?i v?i {num3} view.";
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text2 + "\nChi tiet loi cuoi cung: " + text;
			}
		}
		TaskDialog.Show("Hoan tat", text2);
	}

	private ViewPlan? rxpKvVVRVd(Document document_1, string string_3)
	{
		return new FilteredElementCollector(document_1).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan v) => v.Name.Equals(string_3, StringComparison.OrdinalIgnoreCase));
	}

	private ElementId YRpKBDriIr(Document document_1, string? templateName)
	{
		if (string.IsNullOrWhiteSpace(templateName))
		{
			return ElementId.InvalidElementId;
		}
		View? view = new FilteredElementCollector(document_1).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => v.IsTemplate && v.Name.Equals(templateName, StringComparison.OrdinalIgnoreCase));
		object obj;
		if (view == null)
		{
			obj = null;
		}
		else
		{
			obj = view.Id;
			if (obj != null)
			{
				goto IL_0060;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_0060;
		IL_0060:
		return (ElementId)obj;
	}

	private ElementId T42KGbrN9S(Document document_1, string? viewTypeName)
	{
		object obj;
		if (string.IsNullOrWhiteSpace(viewTypeName))
		{
			ViewFamilyType? viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.StructuralPlan);
			if (viewFamilyType == null)
			{
				obj = null;
			}
			else
			{
				obj = viewFamilyType.Id;
				if (obj != null)
				{
					goto IL_0052;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_0052;
		}
		List<ViewFamilyType> list = (from ViewFamilyType t in new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType))
			where t.ViewFamily == ViewFamily.StructuralPlan || t.ViewFamily == ViewFamily.FloorPlan || t.ViewFamily == ViewFamily.CeilingPlan
			select t).ToList();
		foreach (ViewFamilyType item in list)
		{
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM);
			if (parameter != null && !string.IsNullOrEmpty(parameter.AsString()) && parameter.AsString().Equals(viewTypeName, StringComparison.OrdinalIgnoreCase))
			{
				return item.Id;
			}
		}
		ViewFamilyType viewFamilyType2 = list.FirstOrDefault((ViewFamilyType t) => t.Name.Equals(viewTypeName, StringComparison.OrdinalIgnoreCase));
		if (viewFamilyType2 == null)
		{
			return ElementId.InvalidElementId;
		}
		return viewFamilyType2.Id;
		IL_0052:
		return (ElementId)obj;
	}

	private static string aqjKhKIiTC(string string_3, string string_4, string string_5, object object_2)
	{
		string text = (string.IsNullOrWhiteSpace(string_3) ? "{View Name} - {Level}" : string_3).Replace("{View Name}", string_4 ?? string.Empty).Replace("{Tên View}", string_4 ?? string.Empty);
		string newValue = (string)((!string.IsNullOrWhiteSpace(string_5)) ? string_5 : (object_2 ?? string.Empty));
		return text.Replace("{Level}", newValue).Replace("{Custom Name}", newValue).Replace("{Tên Custom}", newValue);
	}

	private static bool IMjKwPxDds(IReadOnlyCollection<gILpZwTK68Ie5sxiK75I> ireadOnlyCollection_0)
	{
		if (ireadOnlyCollection_0.Count == 2)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "M?t b?ng k?t c?u|{View Name} - {Level}|Structural Plan", "Mat bang san|{Level}_{View Name}|Floor Plan" };
			foreach (gILpZwTK68Ie5sxiK75I item2 in ireadOnlyCollection_0)
			{
				if (string.IsNullOrEmpty((!string.IsNullOrWhiteSpace(item2.Template)) ? item2.Template : string.Empty))
				{
					string item = $"{item2.Name}|{item2.Rule}|{item2.ViewType}";
					if (!hashSet.Contains(item))
					{
						return false;
					}
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}


	[CompilerGenerated]
	private void gmCKQU3aXi(UIApplication uiapplication_1)
	{
		try
		{
			Document document = uiapplication_1.ActiveUIDocument?.Document;
			if (document != null)
			{
				nXlKb1O2EH(document);
			}
		}
		finally
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				((UIElement)createViewsButton).IsEnabled = true;
			}));
		}
	}

	[CompilerGenerated]
	private void z3yK68Uk5J()
	{
		((UIElement)createViewsButton).IsEnabled = true;
	}

	internal static bool lNn2wEhqiZrtY5XvXf1C()
	{
		return QIxGhhhqCAunpt0LfEMm == null;
	}
}
