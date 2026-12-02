using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Setup.Management;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Estimation.Quantity;

namespace HtStructural.Addin.Features.Estimation.Excel;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class ElementToExcelWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private class c9cZVYThVjOn9UCdftYs
	{
		[CompilerGenerated]
		private List<string> d68ThncjP2t = new List<string>();

		[CompilerGenerated]
		private List<string> tdpThsT41Jj = new List<string>();

		[CompilerGenerated]
		private List<string> wMXThHhxrek = new List<string>();

		[CompilerGenerated]
		private List<string> zi8ThUopnov = new List<string>();

		internal static object lw8ydHrTy6xIu1PTmtMQ;

		public List<string> ModelCategories
		{
			[CompilerGenerated]
			get
			{
				return d68ThncjP2t;
			}
			[CompilerGenerated]
			set
			{
				d68ThncjP2t = value;
			}
		}

		public List<string> AnnoCategories
		{
			[CompilerGenerated]
			get
			{
				return tdpThsT41Jj;
			}
			[CompilerGenerated]
			set
			{
				tdpThsT41Jj = value;
			}
		}

		public List<string> SpatialCategories
		{
			[CompilerGenerated]
			get
			{
				return wMXThHhxrek;
			}
			[CompilerGenerated]
			set
			{
				wMXThHhxrek = value;
			}
		}

		public List<string> Parameters
		{
			[CompilerGenerated]
			get
			{
				return zi8ThUopnov;
			}
			[CompilerGenerated]
			set
			{
				zi8ThUopnov = value;
			}
		}

		internal static bool qE4YFVrTS2wnowvMV35J()
		{
			return lw8ydHrTy6xIu1PTmtMQ == null;
		}
	}

	private struct TMHpXNThLKlTU7TCdf5d(ElementId elementId_1, string string_1, string? newValue)
	{
		[CompilerGenerated]
		private readonly ElementId nZoThCD9Z8u = elementId_1;

		[CompilerGenerated]
		private readonly string uqJThi1KiM3 = string_1;

		[CompilerGenerated]
		private readonly string? GVnTheUW5jb = newValue;

		internal static object sQYq3ErT8hpTrn6t1rI6;

		public readonly ElementId ElementId
		{
			[CompilerGenerated]
			get
			{
				return nZoThCD9Z8u;
			}
		}

		public readonly string ParameterName
		{
			[CompilerGenerated]
			get
			{
				return uqJThi1KiM3;
			}
		}

		public readonly string? NewValue
		{
			[CompilerGenerated]
			get
			{
				return GVnTheUW5jb;
			}
		}

		internal static bool kSiYPIrT5hmqqdFycsOB()
		{
			return sQYq3ErT8hpTrn6t1rI6 == null;
		}
	}

	public class x1YlxXThlwmFuFt6Tvpi
	{
		[CompilerGenerated]
		private string tr6ThM6pMpO = string.Empty;

		[CompilerGenerated]
		private ElementId hJATh9PKUrn = ElementId.InvalidElementId;

		[CompilerGenerated]
		private bool MqoThx7vR14;

		[CompilerGenerated]
		private string gsuThm2MflY = "Architecture";

		[CompilerGenerated]
		private Category NGtThjJISmP;

		internal static object mpirgLrT1ESgnOXk6cw8;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return tr6ThM6pMpO;
			}
			[CompilerGenerated]
			set
			{
				tr6ThM6pMpO = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return hJATh9PKUrn;
			}
			[CompilerGenerated]
			set
			{
				hJATh9PKUrn = value;
			}
		}

		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return MqoThx7vR14;
			}
			[CompilerGenerated]
			set
			{
				MqoThx7vR14 = value;
			}
		}

		public string Discipline
		{
			[CompilerGenerated]
			get
			{
				return gsuThm2MflY;
			}
			[CompilerGenerated]
			set
			{
				gsuThm2MflY = value;
			}
		}

		public Category Category
		{
			[CompilerGenerated]
			get
			{
				return NGtThjJISmP;
			}
			[CompilerGenerated]
			set
			{
				NGtThjJISmP = value;
			}
		}

		internal static bool bqMUD7rT74srksdbxEGQ()
		{
			return mpirgLrT1ESgnOXk6cw8 == null;
		}
	}

	public class AIA5EFThNI5PV0Qr6SPF
	{
		[CompilerGenerated]
		private string pKEThcnX0nQ = string.Empty;

		[CompilerGenerated]
		private bool KqLThTGaIJi;

		[CompilerGenerated]
		private bool WZDTh3X7pfQ;

		private static object CfAZPOrTqkdXeE09j4QK;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return pKEThcnX0nQ;
			}
			[CompilerGenerated]
			set
			{
				pKEThcnX0nQ = value;
			}
		}

		public bool IsReadOnly
		{
			[CompilerGenerated]
			get
			{
				return KqLThTGaIJi;
			}
			[CompilerGenerated]
			set
			{
				KqLThTGaIJi = value;
			}
		}

		public bool IsType
		{
			[CompilerGenerated]
			get
			{
				return WZDTh3X7pfQ;
			}
			[CompilerGenerated]
			set
			{
				WZDTh3X7pfQ = value;
			}
		}

		public string BackgroundColor
		{
			get
			{
				if (!IsReadOnly)
				{
					if (IsType)
					{
						return "#FFF2CC";
					}
					return "#E2F0D9";
				}
				return "#FCE4D6";
			}
		}

		public string ForegroundColor
		{
			get
			{
				if (!IsReadOnly)
				{
					if (IsType)
					{
						return "#7F6000";
					}
					return "#385723";
				}
				return "#C65911";
			}
		}

		public string ParameterTypeLabel
		{
			get
			{
				if (IsReadOnly)
				{
					return "Chỉ đọc";
				}
				if (!IsType)
				{
					return "Instance";
				}
				return "Type";
			}
		}

		internal static bool PVHuMUrTgK9AE3DoseLa()
		{
			return CfAZPOrTqkdXeE09j4QK == null;
		}
	}

	public class vJptf8ThZhVBhyKdi7W0
	{
		[CompilerGenerated]
		private string VeJThPOUrQl = string.Empty;

		[CompilerGenerated]
		private string GirThRagXU3 = string.Empty;

		[CompilerGenerated]
		private string bsIThJppYJ7 = string.Empty;

		[CompilerGenerated]
		private string eTlThDRGFGw = string.Empty;

		[CompilerGenerated]
		private string dUQThbD6mIV = string.Empty;

		[CompilerGenerated]
		private bool fDFThvqDAho = true;

		[CompilerGenerated]
		private Element wYiThBIKkS6;

		private static object dHBQinrTKSVauBMgfPmm;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return VeJThPOUrQl;
			}
			[CompilerGenerated]
			set
			{
				VeJThPOUrQl = value;
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return GirThRagXU3;
			}
			[CompilerGenerated]
			set
			{
				GirThRagXU3 = value;
			}
		}

		public string CategoryName
		{
			[CompilerGenerated]
			get
			{
				return bsIThJppYJ7;
			}
			[CompilerGenerated]
			set
			{
				bsIThJppYJ7 = value;
			}
		}

		public string FamilyName
		{
			[CompilerGenerated]
			get
			{
				return eTlThDRGFGw;
			}
			[CompilerGenerated]
			set
			{
				eTlThDRGFGw = value;
			}
		}

		public string TypeName
		{
			[CompilerGenerated]
			get
			{
				return dUQThbD6mIV;
			}
			[CompilerGenerated]
			set
			{
				dUQThbD6mIV = value;
			}
		}

		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return fDFThvqDAho;
			}
			[CompilerGenerated]
			set
			{
				fDFThvqDAho = value;
			}
		}

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return wYiThBIKkS6;
			}
			[CompilerGenerated]
			set
			{
				wYiThBIKkS6 = value;
			}
		}

		internal static bool i4gBvnrTEvLfXvJE916d()
		{
			return dHBQinrTKSVauBMgfPmm == null;
		}
	}

	public class tOg1oPThGcQjVYU18fdD
	{
		[CompilerGenerated]
		private string xJlThhJWK49 = string.Empty;

		[CompilerGenerated]
		private ElementId m8ZThwDwHu9 = ElementId.InvalidElementId;

		[CompilerGenerated]
		private bool yMEThQCJrhD;

		[CompilerGenerated]
		private ViewSchedule pZbTh6oQmoR;

		private static object LF1o3ArToCN7ULtNlKhf;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return xJlThhJWK49;
			}
			[CompilerGenerated]
			set
			{
				xJlThhJWK49 = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return m8ZThwDwHu9;
			}
			[CompilerGenerated]
			set
			{
				m8ZThwDwHu9 = value;
			}
		}

		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return yMEThQCJrhD;
			}
			[CompilerGenerated]
			set
			{
				yMEThQCJrhD = value;
			}
		}

		public ViewSchedule Schedule
		{
			[CompilerGenerated]
			get
			{
				return pZbTh6oQmoR;
			}
			[CompilerGenerated]
			set
			{
				pZbTh6oQmoR = value;
			}
		}

		internal static bool inZFNSrTkeGZk34ngOYe()
		{
			return LF1o3ArToCN7ULtNlKhf == null;
		}
	}

	private class FnyKOSThrhug2D6FDiyL
	{
		[CompilerGenerated]
		private readonly string TiUThXn9PRp;

		[CompilerGenerated]
		private readonly bool D2mTh0lkU7F;

		private static object Bk4S4FrTFx2W12qwrTgt;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return TiUThXn9PRp;
			}
		}

		public bool IsReadOnly
		{
			[CompilerGenerated]
			get
			{
				return D2mTh0lkU7F;
			}
		}

		public FnyKOSThrhug2D6FDiyL(string string_1, bool bool_1)
		{
			TiUThXn9PRp = string_1;
			D2mTh0lkU7F = bool_1;
		}

		internal static bool ovOXV4rTYI54sEC8YBt2()
		{
			return Bk4S4FrTFx2W12qwrTgt == null;
		}
	}

	private readonly UIApplication LtCBqn7F8s;

	private readonly UIDocument plmBgfj4pb;

	private readonly Document zJGBaUumLN;

	private readonly Dictionary<string, ElementId> rDJBKFwB0s = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);

	private readonly List<TMHpXNThLKlTU7TCdf5d> Hf3BELpeG8 = new List<TMHpXNThLKlTU7TCdf5d>();

	private readonly string YnDB4ksgMy;

	private readonly string YchBorrvd9;

	private readonly ExternalEvent TnqBkVg7PU;

	private readonly EstimationHandler io9BAhHRbk;

	private DataView? Sp1BFlRq0p;

	private readonly ObservableCollection<x1YlxXThlwmFuFt6Tvpi> mumBYiVfSg = new ObservableCollection<x1YlxXThlwmFuFt6Tvpi>();

	private readonly ObservableCollection<AIA5EFThNI5PV0Qr6SPF> GDcBdUFkt5 = new ObservableCollection<AIA5EFThNI5PV0Qr6SPF>();

	private readonly ObservableCollection<AIA5EFThNI5PV0Qr6SPF> u2IBplJ9QE = new ObservableCollection<AIA5EFThNI5PV0Qr6SPF>();

	private readonly ObservableCollection<x1YlxXThlwmFuFt6Tvpi> av5Bt9Yvoh = new ObservableCollection<x1YlxXThlwmFuFt6Tvpi>();

	private readonly ObservableCollection<AIA5EFThNI5PV0Qr6SPF> J9TBzKP0To = new ObservableCollection<AIA5EFThNI5PV0Qr6SPF>();

	private readonly ObservableCollection<AIA5EFThNI5PV0Qr6SPF> ktdGVvRGjX = new ObservableCollection<AIA5EFThNI5PV0Qr6SPF>();

	private readonly ObservableCollection<vJptf8ThZhVBhyKdi7W0> imkGnlyO8B = new ObservableCollection<vJptf8ThZhVBhyKdi7W0>();

	private readonly ObservableCollection<tOg1oPThGcQjVYU18fdD> gP3Gs1ff17 = new ObservableCollection<tOg1oPThGcQjVYU18fdD>();

	private readonly ObservableCollection<x1YlxXThlwmFuFt6Tvpi> MqyGHKHn5I = new ObservableCollection<x1YlxXThlwmFuFt6Tvpi>();

	private readonly ObservableCollection<AIA5EFThNI5PV0Qr6SPF> zOVGUL9q02 = new ObservableCollection<AIA5EFThNI5PV0Qr6SPF>();

	private readonly ObservableCollection<AIA5EFThNI5PV0Qr6SPF> BG1GL5KQxo = new ObservableCollection<AIA5EFThNI5PV0Qr6SPF>();

	private readonly Dictionary<string, bool> bJRGCycUxc = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private bool oX9GiQ2c6N;

	internal static object XGwfdSh5d9RbrYwGehkn;

	public ElementToExcelWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		LtCBqn7F8s = uiapplication_1;
		plmBgfj4pb = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		zJGBaUumLN = plmBgfj4pb.Document;
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		Directory.CreateDirectory(text);
		YnDB4ksgMy = Path.Combine(text, "ElementToExcelSettings.json");
		YchBorrvd9 = Path.Combine(text, "ElementToExcel.log");
		io9BAhHRbk = new EstimationHandler();
		TnqBkVg7PU = ExternalEvent.Create(io9BAhHRbk);
		Loaded += gr0v9ELRGe;
		((DataGrid)dg_preview).AutoGeneratedColumns += be3BI0Q3T7;
		((DataGrid)dg_preview).LoadingRow += aepBymvl3n;
		((ExcelLikeDataGrid)dg_preview).GroupingPanel = (System.Windows.Controls.Panel)pnlGrouping;
	}

	private void gr0v9ELRGe(object sender, RoutedEventArgs e)
	{
		try
		{
			hJ8vxgX88X();
			O0vvjDN5av();
			LoadSavedSettings();
			((ExcelLikeDataGrid)dg_preview).RevitDocument = zJGBaUumLN;
			tb_status.Text = "Ready.";
		}
		catch (Exception exception_)
		{
			QICB7gOate("Startup failure", exception_);
			TaskDialog.Show("Lỗi", "Không thể khởi tạo giao diện. Vui lòng kiểm tra file log.");
			Close();
		}
	}

	private void hJ8vxgX88X()
	{
		((ItemsControl)cb_model_discipline).ItemsSource = new List<string> { "Structure", "Architecture", "MEP", "All" };
		((Selector)cb_model_discipline).SelectedIndex = 3;
		((ItemsControl)cb_model_param_filter).ItemsSource = new List<string> { "All", "Instance", "Type", "Read-only" };
		((Selector)cb_model_param_filter).SelectedIndex = 0;
		((ItemsControl)cb_anno_param_filter).ItemsSource = new List<string> { "All", "Instance", "Type", "Read-only" };
		((Selector)cb_anno_param_filter).SelectedIndex = 0;
		((ItemsControl)cb_spatial_param_filter).ItemsSource = new List<string> { "All", "Instance", "Type", "Read-only" };
		((Selector)cb_spatial_param_filter).SelectedIndex = 0;
	}

	private string dbvvm0c5Et(Category category_0)
	{
		if (category_0 != null)
		{
			string text = category_0.Name.ToLowerInvariant();
			if (text.Contains("structural") || text.Contains("rebar") || text.Contains("connection") || text.Contains("framing") || text.Contains("foundation") || text.Contains("mesh") || text.Contains("column") || text.Contains("beam"))
			{
				return "Structure";
			}
			if (text.Contains("duct") || text.Contains("pipe") || text.Contains("cable") || text.Contains("conduit") || text.Contains("lighting") || text.Contains("electrical") || text.Contains("mechanical") || text.Contains("air terminal") || text.Contains("fixture") || text.Contains("sprinkler") || text.Contains("wire"))
			{
				return "MEP";
			}
			return "Architecture";
		}
		return "Architecture";
	}

	private void O0vvjDN5av()
	{
		mumBYiVfSg.Clear();
		av5Bt9Yvoh.Clear();
		MqyGHKHn5I.Clear();
		gP3Gs1ff17.Clear();
		foreach (Category category in zJGBaUumLN.Settings.Categories)
		{
			if (!category.AllowsBoundParameters)
			{
				continue;
			}
			int num = category.Id.bqynAg4Pog4();
			if (num == -2000160 || num == -2003200 || num == -2003600)
			{
				MqyGHKHn5I.Add(new x1YlxXThlwmFuFt6Tvpi
				{
					Name = category.Name,
					Id = category.Id,
					Category = category,
					Discipline = "Architecture"
				});
			}
			else if (category.CategoryType != CategoryType.Annotation)
			{
				if (category.CategoryType == CategoryType.Model || num == -2003100)
				{
					mumBYiVfSg.Add(new x1YlxXThlwmFuFt6Tvpi
					{
						Name = category.Name,
						Id = category.Id,
						Category = category,
						Discipline = dbvvm0c5Et(category)
					});
				}
			}
			else
			{
				av5Bt9Yvoh.Add(new x1YlxXThlwmFuFt6Tvpi
				{
					Name = category.Name,
					Id = category.Id,
					Category = category,
					Discipline = "Architecture"
				});
			}
		}
		foreach (ViewSchedule item in (from ViewSchedule s in new FilteredElementCollector(zJGBaUumLN).OfClass(typeof(ViewSchedule))
			where !s.IsTemplate
			orderby s.Name
			select s).ToList())
		{
			gP3Gs1ff17.Add(new tOg1oPThGcQjVYU18fdD
			{
				Name = item.Name,
				Id = item.Id,
				Schedule = item
			});
		}
		((ItemsControl)lb_model_categories).ItemsSource = mumBYiVfSg;
		((ItemsControl)lb_anno_categories).ItemsSource = av5Bt9Yvoh;
		((ItemsControl)lb_spatial_categories).ItemsSource = MqyGHKHn5I;
		((ItemsControl)lb_schedules).ItemsSource = gP3Gs1ff17;
		((ItemsControl)lb_model_selected_params).ItemsSource = u2IBplJ9QE;
		((ItemsControl)lb_anno_selected_params).ItemsSource = ktdGVvRGjX;
		((ItemsControl)lb_spatial_selected_params).ItemsSource = BG1GL5KQxo;
	}

	private void TPhvNjTvvG(object sender, RoutedEventArgs e)
	{
		b60vcLtILu();
		gUNvTWjRuX();
		bVjv3lhcFy();
		PcBB9ettVZ();
	}

	private void b60vcLtILu()
	{
		List<x1YlxXThlwmFuFt6Tvpi> list = mumBYiVfSg.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked).ToList();
		GDcBdUFkt5.Clear();
		if (list.Count != 0)
		{
			Dictionary<string, AIA5EFThNI5PV0Qr6SPF> dictionary = new Dictionary<string, AIA5EFThNI5PV0Qr6SPF>(StringComparer.OrdinalIgnoreCase);
			foreach (x1YlxXThlwmFuFt6Tvpi item in list)
			{
				Element element = new FilteredElementCollector(zJGBaUumLN).OfCategoryId(item.Id).WhereElementIsNotElementType().FirstOrDefault();
				if (element == null)
				{
					continue;
				}
				foreach (Parameter parameter3 in element.Parameters)
				{
					if (parameter3.Definition != null && !string.IsNullOrEmpty(parameter3.Definition.Name) && !dictionary.ContainsKey(parameter3.Definition.Name))
					{
						dictionary[parameter3.Definition.Name] = new AIA5EFThNI5PV0Qr6SPF
						{
							Name = parameter3.Definition.Name,
							IsReadOnly = parameter3.IsReadOnly,
							IsType = false
						};
					}
				}
				ElementId typeId = element.GetTypeId();
				if (!(typeId != ElementId.InvalidElementId))
				{
					continue;
				}
				Element element2 = zJGBaUumLN.GetElement(typeId);
				if (element2 == null)
				{
					continue;
				}
				foreach (Parameter parameter4 in element2.Parameters)
				{
					if (parameter4.Definition != null && !string.IsNullOrEmpty(parameter4.Definition.Name) && !dictionary.ContainsKey(parameter4.Definition.Name))
					{
						dictionary[parameter4.Definition.Name] = new AIA5EFThNI5PV0Qr6SPF
						{
							Name = parameter4.Definition.Name,
							IsReadOnly = parameter4.IsReadOnly,
							IsType = true
						};
					}
				}
			}
			foreach (AIA5EFThNI5PV0Qr6SPF item2 in dictionary.Values.OrderBy((AIA5EFThNI5PV0Qr6SPF x) => x.Name))
			{
				GDcBdUFkt5.Add(item2);
			}
			JMjvZ8pIlc();
		}
		else
		{
			((ItemsControl)lb_model_available_params).ItemsSource = null;
		}
	}

	private void gUNvTWjRuX()
	{
		List<x1YlxXThlwmFuFt6Tvpi> list = av5Bt9Yvoh.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked).ToList();
		J9TBzKP0To.Clear();
		if (list.Count == 0)
		{
			((ItemsControl)lb_anno_available_params).ItemsSource = null;
			return;
		}
		Dictionary<string, AIA5EFThNI5PV0Qr6SPF> dictionary = new Dictionary<string, AIA5EFThNI5PV0Qr6SPF>(StringComparer.OrdinalIgnoreCase);
		foreach (x1YlxXThlwmFuFt6Tvpi item in list)
		{
			Element element = new FilteredElementCollector(zJGBaUumLN).OfCategoryId(item.Id).WhereElementIsNotElementType().FirstOrDefault();
			if (element == null)
			{
				continue;
			}
			foreach (Parameter parameter in element.Parameters)
			{
				if (parameter.Definition != null && !string.IsNullOrEmpty(parameter.Definition.Name) && !dictionary.ContainsKey(parameter.Definition.Name))
				{
					dictionary[parameter.Definition.Name] = new AIA5EFThNI5PV0Qr6SPF
					{
						Name = parameter.Definition.Name,
						IsReadOnly = parameter.IsReadOnly,
						IsType = false
					};
				}
			}
		}
		foreach (AIA5EFThNI5PV0Qr6SPF item2 in dictionary.Values.OrderBy((AIA5EFThNI5PV0Qr6SPF x) => x.Name))
		{
			J9TBzKP0To.Add(item2);
		}
		YsbvP60Vtt();
	}

	private void bVjv3lhcFy()
	{
		List<x1YlxXThlwmFuFt6Tvpi> list = MqyGHKHn5I.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked).ToList();
		zOVGUL9q02.Clear();
		if (list.Count != 0)
		{
			Dictionary<string, AIA5EFThNI5PV0Qr6SPF> dictionary = new Dictionary<string, AIA5EFThNI5PV0Qr6SPF>(StringComparer.OrdinalIgnoreCase);
			foreach (x1YlxXThlwmFuFt6Tvpi item in list)
			{
				Element element = new FilteredElementCollector(zJGBaUumLN).OfCategoryId(item.Id).WhereElementIsNotElementType().FirstOrDefault();
				if (element == null)
				{
					continue;
				}
				foreach (Parameter parameter in element.Parameters)
				{
					if (parameter.Definition != null && !string.IsNullOrEmpty(parameter.Definition.Name) && !dictionary.ContainsKey(parameter.Definition.Name))
					{
						dictionary[parameter.Definition.Name] = new AIA5EFThNI5PV0Qr6SPF
						{
							Name = parameter.Definition.Name,
							IsReadOnly = parameter.IsReadOnly,
							IsType = false
						};
					}
				}
			}
			foreach (AIA5EFThNI5PV0Qr6SPF item2 in dictionary.Values.OrderBy((AIA5EFThNI5PV0Qr6SPF x) => x.Name))
			{
				zOVGUL9q02.Add(item2);
			}
			hIOvRfK0d8();
		}
		else
		{
			((ItemsControl)lb_spatial_available_params).ItemsSource = null;
		}
	}

	private void JMjvZ8pIlc()
	{
		string DkuTh866f1N = ((System.Windows.Controls.TextBox)txt_search_model_params).Text?.Trim().ToLowerInvariant();
		string text = (((Selector)cb_model_param_filter).SelectedItem as string) ?? "All";
		IEnumerable<AIA5EFThNI5PV0Qr6SPF> source = GDcBdUFkt5.AsEnumerable();
		if (!string.IsNullOrEmpty(DkuTh866f1N))
		{
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.Name.ToLowerInvariant().Contains(DkuTh866f1N));
		}
		switch (text)
		{
		case "Type":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.IsType);
			break;
		case "Read-only":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.IsReadOnly);
			break;
		case "Instance":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => !p.IsType);
			break;
		}
		((ItemsControl)lb_model_available_params).ItemsSource = source.ToList();
	}

	private void YsbvP60Vtt()
	{
		string QyxThuuZkOX = ((System.Windows.Controls.TextBox)txt_search_anno_params).Text?.Trim().ToLowerInvariant();
		string text = (((Selector)cb_anno_param_filter).SelectedItem as string) ?? "All";
		IEnumerable<AIA5EFThNI5PV0Qr6SPF> source = J9TBzKP0To.AsEnumerable();
		if (!string.IsNullOrEmpty(QyxThuuZkOX))
		{
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.Name.ToLowerInvariant().Contains(QyxThuuZkOX));
		}
		switch (text)
		{
		case "Instance":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => !p.IsType);
			break;
		case "Type":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.IsType);
			break;
		case "Read-only":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.IsReadOnly);
			break;
		}
		((ItemsControl)lb_anno_available_params).ItemsSource = source.ToList();
	}

	private void hIOvRfK0d8()
	{
		string PEXTh7PHSSa = ((System.Windows.Controls.TextBox)txt_search_spatial_params).Text?.Trim().ToLowerInvariant();
		string text = (((Selector)cb_spatial_param_filter).SelectedItem as string) ?? "All";
		IEnumerable<AIA5EFThNI5PV0Qr6SPF> source = zOVGUL9q02.AsEnumerable();
		if (!string.IsNullOrEmpty(PEXTh7PHSSa))
		{
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.Name.ToLowerInvariant().Contains(PEXTh7PHSSa));
		}
		switch (text)
		{
		case "Read-only":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.IsReadOnly);
			break;
		case "Type":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => p.IsType);
			break;
		case "Instance":
			source = source.Where((AIA5EFThNI5PV0Qr6SPF p) => !p.IsType);
			break;
		}
		((ItemsControl)lb_spatial_available_params).ItemsSource = source.ToList();
	}

	private void zCdvJ5Fmx9()
	{
		string UjEThgGP5GX = ((System.Windows.Controls.TextBox)txt_search_model_categories).Text?.Trim().ToLowerInvariant();
		string kdITha3dKxE = (((Selector)cb_model_discipline).SelectedItem as string) ?? "All";
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_hide_unchecked_model).IsChecked == true;
		IEnumerable<x1YlxXThlwmFuFt6Tvpi> source = mumBYiVfSg.AsEnumerable();
		if (!string.IsNullOrEmpty(UjEThgGP5GX))
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => c.Name.ToLowerInvariant().Contains(UjEThgGP5GX));
		}
		if (kdITha3dKxE != "All")
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => string.Equals(c.Discipline, kdITha3dKxE, StringComparison.OrdinalIgnoreCase));
		}
		if (valueOrDefault)
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked);
		}
		((ItemsControl)lb_model_categories).ItemsSource = source.ToList();
	}

	private void QJUvDsoD6L()
	{
		string zfUThE1fMty = ((System.Windows.Controls.TextBox)txt_search_anno_categories).Text?.Trim().ToLowerInvariant();
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_hide_unchecked_anno).IsChecked == true;
		IEnumerable<x1YlxXThlwmFuFt6Tvpi> source = av5Bt9Yvoh.AsEnumerable();
		if (!string.IsNullOrEmpty(zfUThE1fMty))
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => c.Name.ToLowerInvariant().Contains(zfUThE1fMty));
		}
		if (valueOrDefault)
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked);
		}
		((ItemsControl)lb_anno_categories).ItemsSource = source.ToList();
	}

	private void yTRvbcFdk2()
	{
		string nOBThoCfYNM = ((System.Windows.Controls.TextBox)txt_search_spatial_categories).Text?.Trim().ToLowerInvariant();
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_hide_unchecked_spatial).IsChecked == true;
		IEnumerable<x1YlxXThlwmFuFt6Tvpi> source = MqyGHKHn5I.AsEnumerable();
		if (!string.IsNullOrEmpty(nOBThoCfYNM))
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => c.Name.ToLowerInvariant().Contains(nOBThoCfYNM));
		}
		if (valueOrDefault)
		{
			source = source.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked);
		}
		((ItemsControl)lb_spatial_categories).ItemsSource = source.ToList();
	}

	private void iV1vvHUZ1k(object sender, RoutedEventArgs e)
	{
		if (((ListBox)lb_model_available_params).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (AIA5EFThNI5PV0Qr6SPF tmhThAsRYr1 in ((ListBox)lb_model_available_params).SelectedItems)
		{
			if (!u2IBplJ9QE.Any((AIA5EFThNI5PV0Qr6SPF p) => string.Equals(p.Name, tmhThAsRYr1.Name, StringComparison.OrdinalIgnoreCase)))
			{
				u2IBplJ9QE.Add(tmhThAsRYr1);
			}
		}
		h0bv6JKwy6();
		PcBB9ettVZ();
	}

	private void RmevBP6VZa(object sender, RoutedEventArgs e)
	{
		if (((ListBox)lb_model_selected_params).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (AIA5EFThNI5PV0Qr6SPF item in ((ListBox)lb_model_selected_params).SelectedItems.Cast<AIA5EFThNI5PV0Qr6SPF>().ToList())
		{
			u2IBplJ9QE.Remove(item);
		}
		h0bv6JKwy6();
		PcBB9ettVZ();
	}

	private void Dc0vGytJ6b(object sender, RoutedEventArgs e)
	{
		if (((ListBox)lb_anno_available_params).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (AIA5EFThNI5PV0Qr6SPF QmZThY787r3 in ((ListBox)lb_anno_available_params).SelectedItems)
		{
			if (!ktdGVvRGjX.Any((AIA5EFThNI5PV0Qr6SPF p) => string.Equals(p.Name, QmZThY787r3.Name, StringComparison.OrdinalIgnoreCase)))
			{
				ktdGVvRGjX.Add(QmZThY787r3);
			}
		}
		SJGvro4ROC();
		PcBB9ettVZ();
	}

	private void N8GvhhUVbg(object sender, RoutedEventArgs e)
	{
		if (((ListBox)lb_anno_selected_params).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (AIA5EFThNI5PV0Qr6SPF item in ((ListBox)lb_anno_selected_params).SelectedItems.Cast<AIA5EFThNI5PV0Qr6SPF>().ToList())
		{
			ktdGVvRGjX.Remove(item);
		}
		SJGvro4ROC();
		PcBB9ettVZ();
	}

	private void Fo7vwwlumd(object sender, RoutedEventArgs e)
	{
		if (((ListBox)lb_spatial_available_params).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (AIA5EFThNI5PV0Qr6SPF x1LThpivlB1 in ((ListBox)lb_spatial_available_params).SelectedItems)
		{
			if (!BG1GL5KQxo.Any((AIA5EFThNI5PV0Qr6SPF p) => string.Equals(p.Name, x1LThpivlB1.Name, StringComparison.OrdinalIgnoreCase)))
			{
				BG1GL5KQxo.Add(x1LThpivlB1);
			}
		}
		Am4vXFxkeE();
		PcBB9ettVZ();
	}

	private void mK9vQQkOuu(object sender, RoutedEventArgs e)
	{
		if (((ListBox)lb_spatial_selected_params).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (AIA5EFThNI5PV0Qr6SPF item in ((ListBox)lb_spatial_selected_params).SelectedItems.Cast<AIA5EFThNI5PV0Qr6SPF>().ToList())
		{
			BG1GL5KQxo.Remove(item);
		}
		Am4vXFxkeE();
		PcBB9ettVZ();
	}

	private void h0bv6JKwy6()
	{
		string rOoThz646TQ = ((System.Windows.Controls.TextBox)txt_search_model_selected).Text?.Trim().ToLowerInvariant();
		if (string.IsNullOrEmpty(rOoThz646TQ))
		{
			((ItemsControl)lb_model_selected_params).ItemsSource = u2IBplJ9QE;
			return;
		}
		((ItemsControl)lb_model_selected_params).ItemsSource = u2IBplJ9QE.Where((AIA5EFThNI5PV0Qr6SPF p) => p.Name.ToLowerInvariant().Contains(rOoThz646TQ)).ToList();
	}

	private void SJGvro4ROC()
	{
		string jWyTwnG2qRj = ((System.Windows.Controls.TextBox)txt_search_anno_selected).Text?.Trim().ToLowerInvariant();
		if (!string.IsNullOrEmpty(jWyTwnG2qRj))
		{
			((ItemsControl)lb_anno_selected_params).ItemsSource = ktdGVvRGjX.Where((AIA5EFThNI5PV0Qr6SPF p) => p.Name.ToLowerInvariant().Contains(jWyTwnG2qRj)).ToList();
		}
		else
		{
			((ItemsControl)lb_anno_selected_params).ItemsSource = ktdGVvRGjX;
		}
	}

	private void Am4vXFxkeE()
	{
		string JBMTwHabjUS = ((System.Windows.Controls.TextBox)txt_search_spatial_selected).Text?.Trim().ToLowerInvariant();
		if (!string.IsNullOrEmpty(JBMTwHabjUS))
		{
			((ItemsControl)lb_spatial_selected_params).ItemsSource = BG1GL5KQxo.Where((AIA5EFThNI5PV0Qr6SPF p) => p.Name.ToLowerInvariant().Contains(JBMTwHabjUS)).ToList();
		}
		else
		{
			((ItemsControl)lb_spatial_selected_params).ItemsSource = BG1GL5KQxo;
		}
	}

	private void ksov0mrqIl(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_model_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = u2IBplJ9QE.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num > 0)
			{
				u2IBplJ9QE.Move(num, 0);
				h0bv6JKwy6();
				((Selector)lb_model_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void rDkv2a399e(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_model_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = u2IBplJ9QE.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num > 0)
			{
				u2IBplJ9QE.Move(num, num - 1);
				h0bv6JKwy6();
				((Selector)lb_model_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void l1KvfpU95Q(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_model_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = u2IBplJ9QE.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num >= 0 && num < u2IBplJ9QE.Count - 1)
			{
				u2IBplJ9QE.Move(num, num + 1);
				h0bv6JKwy6();
				((Selector)lb_model_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void vx6vIhIFMj(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_model_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = u2IBplJ9QE.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num >= 0 && num < u2IBplJ9QE.Count - 1)
			{
				u2IBplJ9QE.Move(num, u2IBplJ9QE.Count - 1);
				h0bv6JKwy6();
				((Selector)lb_model_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void lWavy3lnom(object sender, RoutedEventArgs e)
	{
		u2IBplJ9QE.Clear();
		h0bv6JKwy6();
		PcBB9ettVZ();
	}

	private void gtCvSin6Zd(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_anno_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = ktdGVvRGjX.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num > 0)
			{
				ktdGVvRGjX.Move(num, 0);
				SJGvro4ROC();
				((Selector)lb_anno_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void mxuvWdGdeH(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_anno_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = ktdGVvRGjX.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num > 0)
			{
				ktdGVvRGjX.Move(num, num - 1);
				SJGvro4ROC();
				((Selector)lb_anno_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void yEPv8xJeM9(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_anno_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = ktdGVvRGjX.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num >= 0 && num < ktdGVvRGjX.Count - 1)
			{
				ktdGVvRGjX.Move(num, num + 1);
				SJGvro4ROC();
				((Selector)lb_anno_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void kE3v5shTgi(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_anno_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = ktdGVvRGjX.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num >= 0 && num < ktdGVvRGjX.Count - 1)
			{
				ktdGVvRGjX.Move(num, ktdGVvRGjX.Count - 1);
				SJGvro4ROC();
				((Selector)lb_anno_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void ABavu9FVt5(object sender, RoutedEventArgs e)
	{
		ktdGVvRGjX.Clear();
		SJGvro4ROC();
		PcBB9ettVZ();
	}

	private void YHTv1IYPne(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_spatial_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = BG1GL5KQxo.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num > 0)
			{
				BG1GL5KQxo.Move(num, 0);
				Am4vXFxkeE();
				((Selector)lb_spatial_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void iGqv7EN112(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_spatial_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = BG1GL5KQxo.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num > 0)
			{
				BG1GL5KQxo.Move(num, num - 1);
				Am4vXFxkeE();
				((Selector)lb_spatial_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void d2HvOnWhSn(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_spatial_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = BG1GL5KQxo.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num >= 0 && num < BG1GL5KQxo.Count - 1)
			{
				BG1GL5KQxo.Move(num, num + 1);
				Am4vXFxkeE();
				((Selector)lb_spatial_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void sjmvqAKTeZ(object sender, RoutedEventArgs e)
	{
		if (((Selector)lb_spatial_selected_params).SelectedItem is AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF)
		{
			int num = BG1GL5KQxo.IndexOf(aIA5EFThNI5PV0Qr6SPF);
			if (num >= 0 && num < BG1GL5KQxo.Count - 1)
			{
				BG1GL5KQxo.Move(num, BG1GL5KQxo.Count - 1);
				Am4vXFxkeE();
				((Selector)lb_spatial_selected_params).SelectedItem = aIA5EFThNI5PV0Qr6SPF;
			}
		}
	}

	private void rdSvgwUPrH(object sender, RoutedEventArgs e)
	{
		BG1GL5KQxo.Clear();
		Am4vXFxkeE();
		PcBB9ettVZ();
	}

	private void xZ7vat3wBk(object sender, TextChangedEventArgs e)
	{
		zCdvJ5Fmx9();
	}

	private void Li0vKjfHPX(object sender, TextChangedEventArgs e)
	{
		JMjvZ8pIlc();
	}

	private void QIlvE7ExRY(object sender, TextChangedEventArgs e)
	{
		h0bv6JKwy6();
	}

	private void Mt0v412EGT(object sender, SelectionChangedEventArgs e)
	{
		zCdvJ5Fmx9();
	}

	private void BT9voWcVHX(object sender, SelectionChangedEventArgs e)
	{
		JMjvZ8pIlc();
	}

	private void HGyvk7OMoH(object sender, RoutedEventArgs e)
	{
		zCdvJ5Fmx9();
	}

	private void j9kvArauvY(object sender, TextChangedEventArgs e)
	{
		QJUvDsoD6L();
	}

	private void yy1vFn9P9O(object sender, TextChangedEventArgs e)
	{
		YsbvP60Vtt();
	}

	private void RiHvY5EBHw(object sender, TextChangedEventArgs e)
	{
		SJGvro4ROC();
	}

	private void cYcvdxTY9x(object sender, SelectionChangedEventArgs e)
	{
		YsbvP60Vtt();
	}

	private void n5JvpHJrNL(object sender, RoutedEventArgs e)
	{
		QJUvDsoD6L();
	}

	private void zUovtuoTt7(object sender, TextChangedEventArgs e)
	{
		yTRvbcFdk2();
	}

	private void fCGvzssn8a(object sender, TextChangedEventArgs e)
	{
		hIOvRfK0d8();
	}

	private void yGCBV1kQTr(object sender, TextChangedEventArgs e)
	{
		Am4vXFxkeE();
	}

	private void GjWBnAwQqw(object sender, SelectionChangedEventArgs e)
	{
		hIOvRfK0d8();
	}

	private void SJJBst3RnC(object sender, RoutedEventArgs e)
	{
		yTRvbcFdk2();
	}

	private void V1UBH4fltR(object sender, TextChangedEventArgs e)
	{
		I9tBNtJCxg();
	}

	private void seeBUjPVFt(object sender, TextChangedEventArgs e)
	{
		TAaBL061nk();
	}

	private void TAaBL061nk()
	{
		string nuiTwLv5VPn = ((System.Windows.Controls.TextBox)txt_search_schedules).Text?.Trim().ToLowerInvariant();
		if (!string.IsNullOrEmpty(nuiTwLv5VPn))
		{
			((ItemsControl)lb_schedules).ItemsSource = gP3Gs1ff17.Where((tOg1oPThGcQjVYU18fdD s) => s.Name.ToLowerInvariant().Contains(nuiTwLv5VPn)).ToList();
		}
		else
		{
			((ItemsControl)lb_schedules).ItemsSource = gP3Gs1ff17;
		}
	}

	private void gjCBCTWLUd(object sender, RoutedEventArgs e)
	{
		foreach (vJptf8ThZhVBhyKdi7W0 item in imkGnlyO8B)
		{
			item.IsChecked = true;
		}
		((ItemsControl)dg_elements).Items.Refresh();
	}

	private void DN9BikWNRW(object sender, RoutedEventArgs e)
	{
		foreach (vJptf8ThZhVBhyKdi7W0 item in imkGnlyO8B)
		{
			item.IsChecked = false;
		}
		((ItemsControl)dg_elements).Items.Refresh();
	}

	private void aHbBeLMy6p(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)lb_schedules).SelectedItem is tOg1oPThGcQjVYU18fdD tOg1oPThGcQjVYU18fdD2))
		{
			return;
		}
		try
		{
			ViewSchedule schedule = tOg1oPThGcQjVYU18fdD2.Schedule;
			ScheduleDefinition definition = schedule.Definition;
			int fieldCount = definition.GetFieldCount();
			List<string> list = new List<string>();
			for (int i = 0; i < fieldCount; i++)
			{
				list.Add(definition.GetField(i).GetName());
			}
			txt_schedule_info.Text = $"Bảng thống kê: {schedule.Name}\nSố cột: {fieldCount}\nCác trường cột hiển thị:";
			((ItemsControl)lb_schedule_fields).ItemsSource = list;
		}
		catch (Exception ex)
		{
			txt_schedule_info.Text = "Lỗi đọc thông tin: " + ex.Message;
			((ItemsControl)lb_schedule_fields).ItemsSource = null;
		}
	}

	private void hoZBly3sGO(object sender, RoutedEventArgs e)
	{
		PcBB9ettVZ();
	}

	private void NeEBMfQxdX(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			beSBj0DO3n();
			PcBB9ettVZ();
		}
	}

	private void PcBB9ettVZ()
	{
		int value = Enumerable.Count(mumBYiVfSg, (x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked) + Enumerable.Count(av5Bt9Yvoh, (x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked) + Enumerable.Count(MqyGHKHn5I, (x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked);
		int value2 = u2IBplJ9QE.Count + ktdGVvRGjX.Count + BG1GL5KQxo.Count;
		int num = Enumerable.Count(gP3Gs1ff17, (tOg1oPThGcQjVYU18fdD s) => s.IsChecked);
		if (num <= 0)
		{
			tb_status.Text = $"Danh mục đã chọn: {value} | Tham số đã chọn: {value2} | Số đối tượng: {Enumerable.Count(imkGnlyO8B, (vJptf8ThZhVBhyKdi7W0 el) => el.IsChecked)}";
		}
		else
		{
			tb_status.Text = $"Bảng thống kê đã chọn: {num}.";
		}
	}

	private void gMNBxhyqvX(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl)
		{
			if (((Selector)mainTabControl).SelectedIndex == 2)
			{
				beSBj0DO3n();
			}
			PcBB9ettVZ();
		}
	}

	private List<Element> TbYBmQUXy2()
	{
		List<ElementId> list = (from c in mumBYiVfSg
			where c.IsChecked
			select c.Id).Concat(from c in av5Bt9Yvoh
			where c.IsChecked
			select c.Id).Concat(from c in MqyGHKHn5I
			where c.IsChecked
			select c.Id).ToList();
		if (list.Count != 0)
		{
			FilteredElementCollector filteredElementCollector;
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_active_view).IsChecked != true)
			{
				if (((System.Windows.Controls.Primitives.ToggleButton)rb_current_selection).IsChecked != true)
				{
					filteredElementCollector = new FilteredElementCollector(zJGBaUumLN);
				}
				else
				{
					ICollection<ElementId> elementIds = plmBgfj4pb.Selection.GetElementIds();
					if (elementIds.Count == 0)
					{
						return new List<Element>();
					}
					filteredElementCollector = new FilteredElementCollector(zJGBaUumLN, elementIds);
				}
			}
			else
			{
				filteredElementCollector = new FilteredElementCollector(zJGBaUumLN, zJGBaUumLN.ActiveView.Id);
			}
			List<ElementFilter> list2 = new List<ElementFilter>();
			foreach (ElementId item in list)
			{
				list2.Add(new ElementCategoryFilter(item));
			}
			ElementFilter filter = new LogicalOrFilter(list2);
			filteredElementCollector.WherePasses(filter).WhereElementIsNotElementType();
			return filteredElementCollector.ToElements().ToList();
		}
		return new List<Element>();
	}

	private void beSBj0DO3n()
	{
		imkGnlyO8B.Clear();
		using (List<Element>.Enumerator enumerator = TbYBmQUXy2().GetEnumerator())
		{
			vJptf8ThZhVBhyKdi7W0 vJptf8ThZhVBhyKdi7W1;
			object obj;
			string familyName;
			string typeName;
			Element current;
			ObservableCollection<vJptf8ThZhVBhyKdi7W0> observableCollection;
			for (; enumerator.MoveNext(); vJptf8ThZhVBhyKdi7W1.CategoryName = (string)obj, vJptf8ThZhVBhyKdi7W1.FamilyName = familyName, vJptf8ThZhVBhyKdi7W1.TypeName = typeName, vJptf8ThZhVBhyKdi7W1.IsChecked = true, vJptf8ThZhVBhyKdi7W1.Element = current, observableCollection.Add(vJptf8ThZhVBhyKdi7W1))
			{
				current = enumerator.Current;
				familyName = string.Empty;
				typeName = string.Empty;
				if (current is FamilyInstance familyInstance)
				{
					familyName = familyInstance.Symbol.Family.Name;
					typeName = familyInstance.Symbol.Name;
				}
				else
				{
					ElementId typeId = current.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						Element element = zJGBaUumLN.GetElement(typeId);
						if (element != null)
						{
							familyName = element.Name;
						}
					}
				}
				observableCollection = imkGnlyO8B;
				vJptf8ThZhVBhyKdi7W1 = new vJptf8ThZhVBhyKdi7W0
				{
					Name = current.Name,
					Id = current.Id.bqynAg4Pog4().ToString()
				};
				Category category = current.Category;
				if (category != null)
				{
					obj = category.Name;
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = "N/A";
			}
		}
		I9tBNtJCxg();
	}

	private void I9tBNtJCxg()
	{
		string SbmTwil2pBX = ((System.Windows.Controls.TextBox)txt_search_elements).Text?.Trim().ToLowerInvariant();
		if (string.IsNullOrEmpty(SbmTwil2pBX))
		{
			((ItemsControl)dg_elements).ItemsSource = imkGnlyO8B;
			return;
		}
		((ItemsControl)dg_elements).ItemsSource = imkGnlyO8B.Where((vJptf8ThZhVBhyKdi7W0 e) => e.Name.ToLowerInvariant().Contains(SbmTwil2pBX) || e.Id.Contains(SbmTwil2pBX) || e.CategoryName.ToLowerInvariant().Contains(SbmTwil2pBX) || e.FamilyName.ToLowerInvariant().Contains(SbmTwil2pBX)).ToList();
	}

	private void Ig0BccsrCI(object sender, RoutedEventArgs e)
	{
		List<ElementId> d6cTwlPjed0 = (from el in imkGnlyO8B
			where el.IsChecked
			select el.Element.Id).ToList();
		if (d6cTwlPjed0.Count == 0)
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một cấu kiện trong Tab Elements.");
			return;
		}
		io9BAhHRbk.rOvcwcfJN5((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument.Document;
			try
			{
				using Transaction transaction = new Transaction(document, "Isolate Elements");
				transaction.Start();
				document.ActiveView.IsolateElementsTemporary(d6cTwlPjed0);
				transaction.Commit();
				tb_status.Text = $"Đã cô lập {d6cTwlPjed0.Count} phần tử trên View active.";
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi", "Không thể cô lập đối tượng: " + ex.Message);
			}
		});
		TnqBkVg7PU.Raise();
	}

	private void ve2BTecBRT(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "JSON Files (*.json)|*.json",
			FileName = "HtExcelProjectStandards.json"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			Dictionary<string, object> gparam_ = new Dictionary<string, object>
			{
				{
					"ModelCategories",
					(from c in mumBYiVfSg
						where c.IsChecked
						select c.Name).ToList()
				},
				{
					"ModelSelectedParameters",
					u2IBplJ9QE.Select((AIA5EFThNI5PV0Qr6SPF p) => p.Name).ToList()
				},
				{
					"AnnoCategories",
					(from c in av5Bt9Yvoh
						where c.IsChecked
						select c.Name).ToList()
				},
				{
					"AnnoSelectedParameters",
					ktdGVvRGjX.Select((AIA5EFThNI5PV0Qr6SPF p) => p.Name).ToList()
				}
			};
			try
			{
				string contents = JsonSerializerHelper.McUnYeWLV6q(gparam_);
				File.WriteAllText(saveFileDialog.FileName, contents);
				TaskDialog.Show("Thành công", "Đã xuất cấu hình chuẩn ra file.");
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi", "Lỗi lưu cấu hình: " + ex.Message);
			}
		}
	}

	private void DFkB3181Ky(object sender, RoutedEventArgs e)
	{
		((ItemsControl)dg_preview).ItemsSource = null;
		Sp1BFlRq0p = null;
		Hf3BELpeG8.Clear();
		foreach (x1YlxXThlwmFuFt6Tvpi item in mumBYiVfSg)
		{
			item.IsChecked = false;
		}
		foreach (x1YlxXThlwmFuFt6Tvpi item2 in av5Bt9Yvoh)
		{
			item2.IsChecked = false;
		}
		foreach (x1YlxXThlwmFuFt6Tvpi item3 in MqyGHKHn5I)
		{
			item3.IsChecked = false;
		}
		foreach (tOg1oPThGcQjVYU18fdD item4 in gP3Gs1ff17)
		{
			item4.IsChecked = false;
		}
		u2IBplJ9QE.Clear();
		ktdGVvRGjX.Clear();
		BG1GL5KQxo.Clear();
		b60vcLtILu();
		gUNvTWjRuX();
		bVjv3lhcFy();
		h0bv6JKwy6();
		SJGvro4ROC();
		Am4vXFxkeE();
		beSBj0DO3n();
		PcBB9ettVZ();
	}

	private void HGuBZpyNKH(object sender, RoutedEventArgs e)
	{
		((ItemsControl)dg_preview).ItemsSource = null;
		Sp1BFlRq0p = null;
		Hf3BELpeG8.Clear();
		io9BAhHRbk.rOvcwcfJN5((UIApplication uiapplication_1) =>
		{
			_ = uiapplication_1.ActiveUIDocument.Document;
			List<tOg1oPThGcQjVYU18fdD> list = gP3Gs1ff17.Where((tOg1oPThGcQjVYU18fdD s) => s.IsChecked).ToList();
			if (list.Count <= 0)
			{
				List<x1YlxXThlwmFuFt6Tvpi> list2 = mumBYiVfSg.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked).Concat(av5Bt9Yvoh.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked)).Concat(MqyGHKHn5I.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked))
					.ToList();
				List<AIA5EFThNI5PV0Qr6SPF> list3 = u2IBplJ9QE.Concat(ktdGVvRGjX).Concat(BG1GL5KQxo).ToList();
				if (list2.Count == 0 || list3.Count == 0)
				{
					TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một danh mục và một tham số.");
					return;
				}
				try
				{
					List<Element> list4 = (from el in imkGnlyO8B
						where el.IsChecked
						select el.Element).ToList();
					if (list4.Count == 0)
					{
						list4 = TbYBmQUXy2();
					}
					List<FnyKOSThrhug2D6FDiyL> ienumerable_ = list3.Select((AIA5EFThNI5PV0Qr6SPF p) => new FnyKOSThrhug2D6FDiyL(p.Name, p.IsReadOnly)).ToList();
					DataTable dataTable = aTsB0EjaBv(list4, ienumerable_);
					if (dataTable != null)
					{
						Sp1BFlRq0p = dataTable.DefaultView;
						((ItemsControl)dg_preview).ItemsSource = Sp1BFlRq0p;
						((Selector)mainTabControl).SelectedIndex = 5;
						tb_status.Text = $"Xem trước sẵn sàng. Tìm thấy {dataTable.Rows.Count} phần tử.";
					}
					else
					{
						tb_status.Text = "Không có dữ liệu.";
					}
					return;
				}
				catch (Exception ex)
				{
					QICB7gOate("Preview failure", ex);
					TaskDialog.Show("Lỗi", "Tạo dữ liệu xem trước thất bại: " + ex.Message);
					return;
				}
			}
			ViewSchedule schedule = list[0].Schedule;
			try
			{
				DataTable dataTable2 = E3ABPYTSrG(schedule);
				Sp1BFlRq0p = dataTable2.DefaultView;
				((ItemsControl)dg_preview).ItemsSource = Sp1BFlRq0p;
				((Selector)mainTabControl).SelectedIndex = 5;
				tb_status.Text = $"Đã tải {dataTable2.Rows.Count} dòng dữ liệu từ bảng thống kê '{schedule.Name}'.";
			}
			catch (Exception ex2)
			{
				QICB7gOate("Preview schedule failure", ex2);
				TaskDialog.Show("Lỗi", "Không thể tạo bảng xem trước từ Schedule: " + ex2.Message);
			}
		});
		TnqBkVg7PU.Raise();
	}

	private DataTable E3ABPYTSrG(ViewSchedule viewSchedule_0)
	{
		DataTable dataTable = new DataTable();
		dataTable.TableName = viewSchedule_0.Name;
		dataTable.Columns.Add("ElementId");
		ScheduleDefinition definition = viewSchedule_0.Definition;
		int fieldCount = definition.GetFieldCount();
		bJRGCycUxc.Clear();
		List<Element> list = new FilteredElementCollector(zJGBaUumLN, viewSchedule_0.Id).WhereElementIsNotElementType().ToElements().ToList();
		Element element = list.FirstOrDefault();
		List<ScheduleField> list2 = new List<ScheduleField>();
		for (int i = 0; i < fieldCount; i++)
		{
			ScheduleField field = definition.GetField(i);
			list2.Add(field);
			string text = field.GetName();
			if (dataTable.Columns.Contains(text))
			{
				text = $"{text}_{i}";
			}
			dataTable.Columns.Add(text);
			bool value = false;
			if (field.FieldType == ScheduleFieldType.Formula || field.FieldType == ScheduleFieldType.CombinedParameter)
			{
				value = true;
			}
			else if (element != null)
			{
				Parameter parameter = element.LookupParameter(field.GetName());
				if (parameter == null && field.ParameterId != ElementId.InvalidElementId)
				{
					parameter = element.get_Parameter((BuiltInParameter)field.ParameterId.bqynAg4Pog4());
				}
				if (parameter == null || parameter.IsReadOnly)
				{
					value = true;
				}
			}
			else
			{
				value = field.FieldType != ScheduleFieldType.Instance && field.FieldType != ScheduleFieldType.ElementType;
			}
			bJRGCycUxc[text] = value;
		}
		foreach (Element item in list)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["ElementId"] = item.Id.bqynAg4Pog4().ToString();
			for (int j = 0; j < fieldCount; j++)
			{
				ScheduleField scheduleField_ = list2[j];
				string columnName = dataTable.Columns[j + 1].ColumnName;
				string value2 = lMRBRgNd0N(item, scheduleField_);
				dataRow[columnName] = value2;
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private string lMRBRgNd0N(Element element_0, ScheduleField scheduleField_0)
	{
		try
		{
			if (scheduleField_0.ParameterId != ElementId.InvalidElementId)
			{
				Parameter parameter = element_0.get_Parameter((BuiltInParameter)scheduleField_0.ParameterId.bqynAg4Pog4());
				if (parameter == null)
				{
					parameter = element_0.GetParameters(scheduleField_0.GetName()).FirstOrDefault();
				}
				if (parameter != null)
				{
					return s44B6hwJZ2(parameter);
				}
			}
			Parameter parameter2 = element_0.LookupParameter(scheduleField_0.GetName());
			if (parameter2 != null)
			{
				return s44B6hwJZ2(parameter2);
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private void gSXBJ1dJiZ(object sender, RoutedEventArgs e)
	{
		if (((ItemsControl)dg_preview).Items.Count == 0)
		{
			TaskDialog.Show("Thông báo", "Không có dữ liệu hiển thị để xuất Excel.");
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel Workbook (*.xlsx)|*.xlsx",
			FileName = "Export.xlsx"
		};
		if (saveFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.ActiveSheet;
				WriteGridItemsToWorksheet((ExcelLikeDataGrid)dg_preview, val3);
				ApplyExcelGrouping(val3, (ExcelLikeDataGrid)dg_preview, 1);
				val3.Name = "SheetLink Export";
				val2.SaveAs(saveFileDialog.FileName);
				tb_status.Text = $"Exported {((ItemsControl)dg_preview).Items.Count} row(s) to Excel.";
				TaskDialog.Show("Thành công", "Xuất Excel thành công.");
				return;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		catch (Exception ex)
		{
			QICB7gOate("Excel export failure", ex);
			TaskDialog.Show("Lỗi", "Xuất Excel thất bại: " + ex.Message);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close(false);
				Marshal.FinalReleaseComObject((object)val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.FinalReleaseComObject((object)val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	private static void WriteGridItemsToWorksheet(ItemsControl grid, dynamic worksheet)
	{
		if (!(grid.ItemsSource is DataView dataView))
		{
			return;
		}
		List<DataColumn> list = dataView.Table.Columns.Cast<DataColumn>().ToList();
		for (int i = 0; i < list.Count; i++)
		{
			worksheet.Cells[1, i + 1].Value2 = list[i].ColumnName;
		}
		for (int j = 0; j < grid.Items.Count; j++)
		{
			if (!(grid.Items[j] is DataRowView dataRowView))
			{
				continue;
			}
			for (int num = 0; num < list.Count; num++)
			{
				dynamic val = worksheet.Cells[j + 2, num + 1];
				object obj = dataRowView[list[num].ColumnName];
				object obj2;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = obj.ToString();
					if (obj2 != null)
					{
						goto IL_0262;
					}
				}
				obj2 = string.Empty;
				goto IL_0262;
				IL_0262:
				val.Value2 = (string)obj2;
			}
		}
	}

	private static void ApplyExcelGrouping(dynamic worksheet, ItemsControl grid, int headerRowCount)
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(grid.ItemsSource);
		if (defaultView == null || defaultView.GroupDescriptions.Count == 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (GroupDescription groupDescription in defaultView.GroupDescriptions)
		{
			if (groupDescription is PropertyGroupDescription propertyGroupDescription)
			{
				list.Add(propertyGroupDescription.PropertyName);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int count = grid.Items.Count;
		if (count <= 1)
		{
			return;
		}
		foreach (string item in list)
		{
			int num = -1;
			object obj = null;
			for (int i = 0; i < count; i++)
			{
				if (!(grid.Items[i] is DataRowView dataRowView))
				{
					continue;
				}
				object obj2 = dataRowView[item];
				int num2 = i + headerRowCount + 1;
				if (i != 0)
				{
					if ((obj == null && obj2 != null) || (obj != null && !obj.Equals(obj2)))
					{
						int num3 = num2 - 1;
						if (num3 >= num)
						{
							dynamic val = worksheet.Range[$"{num}:{num3}"];
							val.Group();
						}
						num = num2;
						obj = obj2;
					}
				}
				else
				{
					num = num2;
					obj = obj2;
				}
			}
			int num4 = count + headerRowCount;
			if (num4 >= num)
			{
				dynamic val2 = worksheet.Range[$"{num}:{num4}"];
				val2.Group();
			}
		}
		worksheet.Outline.SummaryRow = 0;
	}

	private void Y4UBD6ODyd(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Excel Workbook (*.xlsx)|*.xlsx"
		};
		if (openFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val2 = val.Workbooks.Open(openFileDialog.FileName);
				dynamic val3 = val2.Worksheets[1];
				dynamic val4 = val3.UsedRange;
				int num = (int)val4.Rows.Count;
				int num2 = (int)val4.Columns.Count;
				if (num >= 2 && num2 >= 2)
				{
					List<string> list = new List<string>();
					for (int num3 = 1; num3 <= num2; num3++)
					{
						object obj = val4.Cells[1, num3];
						dynamic val5 = obj;
						dynamic val7;
						if ((object)val5 != null)
						{
							dynamic val6 = val5.Value2;
							if ((object)val6 == null)
							{
								val7 = null;
							}
							else
							{
								val7 = val6.ToString();
								if ((object)val7 != null)
								{
									goto IL_04aa;
								}
							}
						}
						else
						{
							val7 = null;
						}
						val7 = string.Empty;
						goto IL_04aa;
						IL_04aa:
						list.Add(val7);
					}
					Dictionary<int, Dictionary<string, string>> dictionary = new Dictionary<int, Dictionary<string, string>>();
					for (int i = 2; i <= num; i++)
					{
						dynamic val8 = val4.Cells[i, 1]?.Value2;
						int result = 0;
						if ((val8 == null) || !int.TryParse((string?)(object)val8.ToString(), out result))
						{
							continue;
						}
						Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
						for (int j = 2; j <= num2; j++)
						{
							string text = list[j - 1];
							if (!string.IsNullOrWhiteSpace(text))
							{
								dictionary2[text] = val4.Cells[i, j]?.Value2?.ToString();
							}
						}
						dictionary[result] = dictionary2;
					}
					DZ1Bbbb8Ht(dictionary);
					if (Hf3BELpeG8.Count > 0)
					{
						string mainInstruction = $"Tìm thấy {Hf3BELpeG8.Count} thay đổi.\nBạn có muốn áp dụng trực tiếp vào Revit không?";
						if (TaskDialog.Show("Nhập dữ liệu", mainInstruction, TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
						{
							KdfBv7N2wN();
						}
					}
					else
					{
						TaskDialog.Show("Thông báo", "Không phát hiện thay đổi nào so với mô hình Revit.");
					}
				}
				else
				{
					TaskDialog.Show("Thông báo", "Tệp Excel không chứa dữ liệu hợp lệ.");
				}
				return;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		catch (Exception ex)
		{
			QICB7gOate("Excel import failure", ex);
			TaskDialog.Show("Lỗi", "Lỗi đọc Excel: " + ex.Message);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close(false);
				Marshal.FinalReleaseComObject((object)val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.FinalReleaseComObject((object)val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	private void DZ1Bbbb8Ht(Dictionary<int, Dictionary<string, string?>> excelData)
	{
		List<x1YlxXThlwmFuFt6Tvpi> list = mumBYiVfSg.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked).Concat(av5Bt9Yvoh.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked)).Concat(MqyGHKHn5I.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked))
			.ToList();
		List<AIA5EFThNI5PV0Qr6SPF> list2 = u2IBplJ9QE.Concat(ktdGVvRGjX).Concat(BG1GL5KQxo).ToList();
		if (list.Count == 0 || list2.Count == 0)
		{
			return;
		}
		List<Element> list3 = TbYBmQUXy2();
		List<Dictionary<string, object>> list4 = new List<Dictionary<string, object>>();
		Hf3BELpeG8.Clear();
		List<string> list5 = list2.Select((AIA5EFThNI5PV0Qr6SPF p) => p.Name).ToList();
		int num = 0;
		foreach (Element item in list3)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["ElementId"] = item.Id.bqynAg4Pog4();
			excelData.TryGetValue(item.Id.bqynAg4Pog4(), out Dictionary<string, string> value);
			foreach (string item2 in list5)
			{
				string text = kL6BrnPrvy(item, item2);
				string text2 = ((value != null && value.TryGetValue(item2, out var value2)) ? value2 : null);
				if (text2 == null || string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
				{
					dictionary[item2] = text;
					continue;
				}
				dictionary[item2] = text + " -> " + text2;
				Hf3BELpeG8.Add(new TMHpXNThLKlTU7TCdf5d(item.Id, item2, text2));
				num++;
			}
			list4.Add(dictionary);
		}
		Sp1BFlRq0p = lSnBfKFJdM(list4)?.DefaultView;
		((ItemsControl)dg_preview).ItemsSource = Sp1BFlRq0p;
		tb_status.Text = ((num <= 0) ? "Không có thay đổi nào." : $"Phát hiện {num} thay đổi.");
	}

	private void KdfBv7N2wN()
	{
		int num = 0;
		int num2 = 0;
		try
		{
			using Transaction transaction = new Transaction(zJGBaUumLN, "Import từ Excel");
			transaction.Start();
			foreach (TMHpXNThLKlTU7TCdf5d item in Hf3BELpeG8)
			{
				Element element = zJGBaUumLN.GetElement(item.ElementId);
				if (element != null)
				{
					Parameter parameter = element.LookupParameter(item.ParameterName);
					if (parameter == null || parameter.IsReadOnly || item.NewValue == null)
					{
						num2++;
					}
					else if (MVNBGlMUuu(parameter, item.NewValue))
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			transaction.Commit();
			TaskDialog.Show("Hoàn tất", $"Đã cập nhật {num} giá trị. Bỏ qua {num2}.");
			tb_status.Text = "Cập nhật dữ liệu Revit hoàn tất.";
			Hf3BELpeG8.Clear();
			((ItemsControl)dg_preview).ItemsSource = null;
			Sp1BFlRq0p = null;
		}
		catch (Exception ex)
		{
			QICB7gOate("Execute import failure", ex);
			TaskDialog.Show("Lỗi", "Lỗi cập nhật Revit: " + ex.Message);
		}
	}

	private void iErBBTRNmf(object sender, RoutedEventArgs e)
	{
		if (Sp1BFlRq0p == null)
		{
			return;
		}
		DataTable AxZThI6qmv3 = Sp1BFlRq0p.Table;
		if (AxZThI6qmv3 == null || AxZThI6qmv3.Rows.Count == 0)
		{
			return;
		}
		io9BAhHRbk.rOvcwcfJN5((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument.Document;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			try
			{
				using Transaction transaction = new Transaction(document, "Lưu thay đổi bảng tính");
				transaction.Start();
				List<tOg1oPThGcQjVYU18fdD> list = gP3Gs1ff17.Where((tOg1oPThGcQjVYU18fdD s) => s.IsChecked).ToList();
				List<FnyKOSThrhug2D6FDiyL> list2;
				if (list.Count <= 0)
				{
					list2 = (from p in u2IBplJ9QE.Concat(ktdGVvRGjX).Concat(BG1GL5KQxo).ToList()
						select new FnyKOSThrhug2D6FDiyL(p.Name, p.IsReadOnly)).ToList();
				}
				else
				{
					ScheduleDefinition definition = list[0].Schedule.Definition;
					list2 = new List<FnyKOSThrhug2D6FDiyL>();
					for (int num4 = 0; num4 < definition.GetFieldCount(); num4++)
					{
						string name = definition.GetField(num4).GetName();
						bJRGCycUxc.TryGetValue(name, out var value);
						list2.Add(new FnyKOSThrhug2D6FDiyL(name, value));
					}
				}
				foreach (DataRow row in AxZThI6qmv3.Rows)
				{
					string text = row["ElementId"]?.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						if (int.TryParse(text, out var result))
						{
							ElementId id = new ElementId(result);
							Element element = document.GetElement(id);
							if (element != null)
							{
								foreach (FnyKOSThrhug2D6FDiyL item in list2)
								{
									if (!item.IsReadOnly && AxZThI6qmv3.Columns.Contains(item.Name))
									{
										string text2 = row[item.Name]?.ToString();
										if (text2 != null)
										{
											string text3 = text2;
											if (text2.Contains(" -> "))
											{
												int num5 = text2.IndexOf(" -> ");
												text3 = text2.Substring(num5 + 4).Trim();
											}
											Parameter parameter = element.LookupParameter(item.Name);
											if (parameter != null && !parameter.IsReadOnly && !string.Equals(kL6BrnPrvy(element, item.Name), text3, StringComparison.OrdinalIgnoreCase))
											{
												if (!MVNBGlMUuu(parameter, text3))
												{
													num3++;
												}
												else
												{
													num++;
													row[item.Name] = text3;
												}
											}
										}
									}
								}
							}
							else
							{
								num2++;
							}
						}
						else
						{
							num2++;
						}
					}
					else
					{
						num2++;
					}
				}
				transaction.Commit();
				TaskDialog.Show("Hoàn tất", $"Đã cập nhật {num} giá trị vào Revit. Bỏ qua {num2}. Lỗi {num3}.");
				tb_status.Text = "Lưu thay đổi vào Revit thành công.";
			}
			catch (Exception ex)
			{
				QICB7gOate("Save changes failure", ex);
				TaskDialog.Show("Lỗi", "Lỗi lưu thay đổi: " + ex.Message);
			}
		});
		TnqBkVg7PU.Raise();
	}

	private bool MVNBGlMUuu(Parameter parameter_0, string string_1)
	{
		try
		{
			switch (parameter_0.StorageType)
			{
			case StorageType.ElementId:
			{
				ElementId elementId = tEsBhADOx8(string_1);
				if (!(elementId != null) || elementId.Equals(ElementId.InvalidElementId))
				{
					break;
				}
				parameter_0.Set(elementId);
				return true;
			}
			case StorageType.Integer:
			{
				if (!int.TryParse(string_1, out var result2))
				{
					break;
				}
				parameter_0.Set(result2);
				return true;
			}
			case StorageType.String:
				parameter_0.Set(string_1);
				return true;
			case StorageType.Double:
			{
				if (!double.TryParse(string_1, out var result))
				{
					break;
				}
				parameter_0.Set(result);
				return true;
			}
			}
		}
		catch
		{
		}
		return false;
	}

	private ElementId tEsBhADOx8(string string_1)
	{
		string key = string_1.Trim().ToLowerInvariant();
		if (rDJBKFwB0s.TryGetValue(key, out var value))
		{
			return value;
		}
		Element element = null;
		element = BcaBwEB0Jd<Level>(string_1);
		if (element == null)
		{
			element = BcaBwEB0Jd<Material>(string_1);
		}
		if (element == null)
		{
			foreach (FamilySymbol item in new FilteredElementCollector(zJGBaUumLN).OfClass(typeof(FamilySymbol)))
			{
				if (string.Equals(item.Family.Name + " : " + item.Name, string_1, StringComparison.OrdinalIgnoreCase))
				{
					element = item;
					break;
				}
			}
		}
		object obj;
		if (element == null)
		{
			obj = null;
		}
		else
		{
			obj = element.Id;
			if (obj != null)
			{
				goto IL_00c2;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_00c2;
		IL_00c2:
		ElementId elementId = (ElementId)obj;
		rDJBKFwB0s[key] = elementId;
		return elementId;
	}

	private Element? BcaBwEB0Jd<T>(string string_1) where T : Element
	{
		foreach (Element item in new FilteredElementCollector(zJGBaUumLN).OfClass(typeof(T)))
		{
			if (string.Equals(item.Name, string_1, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return null;
	}

	private string s44B6hwJZ2(Parameter parameter_0)
	{
		if (parameter_0 == null)
		{
			return "N/A";
		}
		if (parameter_0.HasValue)
		{
			try
			{
				string text = parameter_0.AsValueString();
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			catch
			{
			}
			return parameter_0.StorageType switch
			{
				StorageType.Integer => parameter_0.AsInteger().ToString(CultureInfo.InvariantCulture), 
				StorageType.Double => parameter_0.AsDouble().ToString(CultureInfo.InvariantCulture), 
				StorageType.ElementId => dtlBX8whF9(parameter_0.AsElementId()), 
				StorageType.String => parameter_0.AsString() ?? string.Empty, 
				_ => string.Empty, 
			};
		}
		return string.Empty;
	}

	private string kL6BrnPrvy(Element element_0, string string_1)
	{
		try
		{
			Parameter parameter_ = element_0.LookupParameter(string_1);
			return s44B6hwJZ2(parameter_);
		}
		catch
		{
			return "#ERROR#";
		}
	}

	private string dtlBX8whF9(ElementId elementId_0)
	{
		if (elementId_0 == null || elementId_0.Equals(ElementId.InvalidElementId))
		{
			return string.Empty;
		}
		Element element = zJGBaUumLN.GetElement(elementId_0);
		if (element != null)
		{
			if (element is FamilySymbol familySymbol)
			{
				return familySymbol.Family.Name + " : " + familySymbol.Name;
			}
			return element.Name;
		}
		return string.Empty;
	}

	private static DataTable? aTsB0EjaBv(IEnumerable<Element> ienumerable_0, IEnumerable<FnyKOSThrhug2D6FDiyL> ienumerable_1)
	{
		List<FnyKOSThrhug2D6FDiyL> list = ienumerable_1.ToList();
		if (list.Count != 0)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("ElementId");
			foreach (FnyKOSThrhug2D6FDiyL item in list)
			{
				dataTable.Columns.Add(item.Name);
			}
			{
				foreach (Element item2 in ienumerable_0)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["ElementId"] = item2.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture);
					using (List<FnyKOSThrhug2D6FDiyL>.Enumerator enumerator = list.GetEnumerator())
					{
						string name;
						object obj;
						for (; enumerator.MoveNext(); dataRow[name] = obj)
						{
							FnyKOSThrhug2D6FDiyL current3 = enumerator.Current;
							name = current3.Name;
							Parameter parameter = item2.LookupParameter(current3.Name);
							if (parameter != null)
							{
								obj = parameter.AsValueString();
								if (obj != null)
								{
									continue;
								}
							}
							else
							{
								obj = null;
							}
							Parameter parameter2 = item2.LookupParameter(current3.Name);
							if (parameter2 != null)
							{
								obj = parameter2.AsString();
								if (obj != null)
								{
									continue;
								}
							}
							else
							{
								obj = null;
							}
							obj = FKpB2IVCL0(item2, current3.Name);
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
		}
		return null;
	}

	private static string FKpB2IVCL0(Element element_0, string string_1)
	{
		Parameter parameter = element_0.LookupParameter(string_1);
		if (parameter == null || !parameter.HasValue)
		{
			return string.Empty;
		}
		object obj;
		switch (parameter.StorageType)
		{
		case StorageType.ElementId:
		{
			ElementId elementId = parameter.AsElementId();
			if ((object)elementId != null)
			{
				obj = elementId.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture);
				if (obj != null)
				{
					goto IL_0059;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0059;
		}
		case StorageType.Integer:
			return parameter.AsInteger().ToString(CultureInfo.InvariantCulture);
		default:
			return string.Empty;
		case StorageType.String:
			return parameter.AsString() ?? string.Empty;
		case StorageType.Double:
			{
				return parameter.AsDouble().ToString(CultureInfo.InvariantCulture);
			}
			IL_0059:
			return (string)obj;
		}
	}

	private static DataTable lSnBfKFJdM(IEnumerable<Dictionary<string, object?>> rows)
	{
		DataTable dataTable = new DataTable();
		List<Dictionary<string, object>> list = rows.ToList();
		if (list.Count != 0)
		{
			foreach (string key2 in list[0].Keys)
			{
				dataTable.Columns.Add(key2);
			}
			{
				foreach (Dictionary<string, object> item in list)
				{
					DataRow dataRow = dataTable.NewRow();
					using (Dictionary<string, object>.Enumerator enumerator3 = item.GetEnumerator())
					{
						string key;
						object obj;
						for (; enumerator3.MoveNext(); dataRow[key] = obj)
						{
							KeyValuePair<string, object> current3 = enumerator3.Current;
							key = current3.Key;
							object value = current3.Value;
							if (value != null)
							{
								obj = value.ToString();
								if (obj != null)
								{
									continue;
								}
							}
							else
							{
								obj = null;
							}
							obj = string.Empty;
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
		}
		return dataTable;
	}

	private void dg_preview_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
	{
		if (!(e.PropertyName == "ElementId"))
		{
			if (bJRGCycUxc.TryGetValue(e.PropertyName, out var value) & value)
			{
				e.Column.IsReadOnly = true;
				e.Column.Header = e.PropertyName + " (\ud83d\udd12)";
				return;
			}
			AIA5EFThNI5PV0Qr6SPF aIA5EFThNI5PV0Qr6SPF = u2IBplJ9QE.Concat(ktdGVvRGjX).Concat(BG1GL5KQxo).ToList()
				.FirstOrDefault((AIA5EFThNI5PV0Qr6SPF p) => string.Equals(p.Name, e.PropertyName, StringComparison.OrdinalIgnoreCase));
			if (aIA5EFThNI5PV0Qr6SPF != null && aIA5EFThNI5PV0Qr6SPF.IsReadOnly)
			{
				e.Column.IsReadOnly = true;
				e.Column.Header = e.PropertyName + " (\ud83d\udd12)";
			}
		}
		else
		{
			e.Column.IsReadOnly = true;
		}
	}

	private void be3BI0Q3T7(object sender, EventArgs e)
	{
		for (int i = 0; i < ((DataGrid)dg_preview).Columns.Count; i++)
		{
			DataGridColumn dataGridColumn = ((DataGrid)dg_preview).Columns[i];
			dataGridColumn.DisplayIndex = i;
			string text = ((ExcelLikeDataGrid)dg_preview).jesxIvBheN(i);
			string text2 = dataGridColumn.Header.ToString();
			if (text2.StartsWith("["))
			{
				int num = text2.IndexOf(']');
				if (num >= 0 && num < text2.Length - 1)
				{
					text2 = text2.Substring(num + 1).Trim();
				}
			}
			int num2 = text2.IndexOf('\n');
			if (num2 >= 0)
			{
				text2 = text2.Substring(num2 + 1).Trim();
			}
			dataGridColumn.Header = text + "\n" + text2;
		}
	}

	private void aepBymvl3n(object sender, DataGridRowEventArgs e)
	{
		e.Row.Header = (e.Row.GetIndex() + 1).ToString();
	}

	private void dg_preview_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if ((int)e.Key == 65 && (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
		{
			YYwBS5Y6Pt();
			e.Handled = true;
		}
	}

	private void YYwBS5Y6Pt()
	{
		try
		{
			string text = Clipboard.GetText();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.None);
			if (array.Length != 0 && string.IsNullOrEmpty(array[^1]))
			{
				array = array.Take(array.Length - 1).ToArray();
			}
			List<string[]> list = new List<string[]>();
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				list.Add(text2.Split('\t'));
			}
			if (list.Count == 0)
			{
				return;
			}
			IList<DataGridCellInfo> selectedCells = ((DataGrid)dg_preview).SelectedCells;
			if (selectedCells.Count == 0)
			{
				return;
			}
			if (selectedCells.Count == 1)
			{
				DataGridCellInfo dataGridCellInfo = selectedCells[0];
				DataGridColumn column = dataGridCellInfo.Column;
				if (!(dataGridCellInfo.Item is DataRowView dataRowView))
				{
					return;
				}
				DataTable table = dataRowView.Row.Table;
				int num = table.Rows.IndexOf(dataRowView.Row);
				int num2 = ((DataGrid)dg_preview).Columns.IndexOf(column);
				for (int j = 0; j < list.Count; j++)
				{
					int num3 = num + j;
					if (num3 >= table.Rows.Count)
					{
						break;
					}
					DataRow dataRow = table.Rows[num3];
					string[] array3 = list[j];
					for (int k = 0; k < array3.Length; k++)
					{
						int num4 = num2 + k;
						if (num4 >= ((DataGrid)dg_preview).Columns.Count)
						{
							break;
						}
						DataGridColumn dataGridColumn = ((DataGrid)dg_preview).Columns[num4];
						if (dataGridColumn.IsReadOnly)
						{
							continue;
						}
						System.Windows.Data.Binding obj = (dataGridColumn as DataGridBoundColumn)?.Binding as System.Windows.Data.Binding;
						object obj2;
						if (obj == null)
						{
							obj2 = null;
						}
						else
						{
							PropertyPath path = obj.Path;
							if (path == null)
							{
								obj2 = null;
							}
							else
							{
								obj2 = path.Path;
								if (obj2 != null)
								{
									goto IL_0124;
								}
							}
						}
						obj2 = dataGridColumn.Header?.ToString();
						goto IL_0124;
						IL_0124:
						string text3 = (string)obj2;
						if (text3 != null)
						{
							text3 = text3.Replace(" (\ud83d\udd12)", "");
							if (table.Columns.Contains(text3))
							{
								dataRow[text3] = array3[k];
							}
						}
					}
				}
			}
			tb_status.Text = "Đã dán dữ liệu từ Clipboard.";
		}
		catch (Exception exception_)
		{
			QICB7gOate("Loi dan clipboard", exception_);
			tb_status.Text = "Loi khi dan Clipboard.";
		}
	}

	private void LoadSavedSettings()
	{
		Dictionary<string, c9cZVYThVjOn9UCdftYs> dictionary = lSmBW5oK4M();
		((ItemsControl)cb_saved_settings).ItemsSource = dictionary.Keys.OrderBy((string k) => k).ToList();
	}

	private Dictionary<string, c9cZVYThVjOn9UCdftYs> lSmBW5oK4M()
	{
		if (File.Exists(YnDB4ksgMy))
		{
			try
			{
				Dictionary<string, c9cZVYThVjOn9UCdftYs> dictionary = JsonSerializerHelper.cGBnYC0I6N9<Dictionary<string, c9cZVYThVjOn9UCdftYs>>(File.ReadAllText(YnDB4ksgMy));
				return (dictionary == null) ? new Dictionary<string, c9cZVYThVjOn9UCdftYs>(StringComparer.OrdinalIgnoreCase) : new Dictionary<string, c9cZVYThVjOn9UCdftYs>(dictionary, StringComparer.OrdinalIgnoreCase);
			}
			catch (Exception exception_)
			{
				QICB7gOate("Failed to load settings", exception_);
				return new Dictionary<string, c9cZVYThVjOn9UCdftYs>(StringComparer.OrdinalIgnoreCase);
			}
		}
		return new Dictionary<string, c9cZVYThVjOn9UCdftYs>(StringComparer.OrdinalIgnoreCase);
	}

	private void MLvB8RNSAT(Dictionary<string, c9cZVYThVjOn9UCdftYs> dictionary_2)
	{
		try
		{
			string contents = JsonSerializerHelper.McUnYeWLV6q(dictionary_2);
			File.WriteAllText(YnDB4ksgMy, contents);
		}
		catch (Exception exception_)
		{
			QICB7gOate("Failed to save settings", exception_);
		}
	}

	private void TbEB54w9T1(object sender, RoutedEventArgs e)
	{
		List<string> list = (from c in mumBYiVfSg
			where c.IsChecked
			select c.Name).ToList();
		List<string> list2 = (from c in av5Bt9Yvoh
			where c.IsChecked
			select c.Name).ToList();
		List<string> list3 = (from c in MqyGHKHn5I
			where c.IsChecked
			select c.Name).ToList();
		if (list.Count != 0 || list2.Count != 0 || list3.Count != 0)
		{
			InputDialog inputDialog2 = new InputDialog("Save Preset", "Preset name:", "My Preset");
			inputDialog2.Owner = this;
			if (inputDialog2.ShowDialog() == true && !string.IsNullOrWhiteSpace(inputDialog2.ResponseText))
			{
				string text = inputDialog2.ResponseText.Trim();
				Dictionary<string, c9cZVYThVjOn9UCdftYs> dictionary = lSmBW5oK4M();
				dictionary[text] = new c9cZVYThVjOn9UCdftYs
				{
					ModelCategories = list,
					AnnoCategories = list2,
					SpatialCategories = list3,
					Parameters = u2IBplJ9QE.Select((AIA5EFThNI5PV0Qr6SPF p) => p.Name).Concat(ktdGVvRGjX.Select((AIA5EFThNI5PV0Qr6SPF p) => p.Name)).Concat(BG1GL5KQxo.Select((AIA5EFThNI5PV0Qr6SPF p) => p.Name))
						.ToList()
				};
				MLvB8RNSAT(dictionary);
				LoadSavedSettings();
				((Selector)cb_saved_settings).SelectedItem = text;
				tb_status.Text = "Saved preset '" + text + "'.";
			}
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một danh mục.");
		}
	}

	private void j5IBu2fBM2(object sender, RoutedEventArgs e)
	{
		if (((Selector)cb_saved_settings).SelectedItem is string text)
		{
			Dictionary<string, c9cZVYThVjOn9UCdftYs> dictionary = lSmBW5oK4M();
			if (dictionary.Remove(text))
			{
				MLvB8RNSAT(dictionary);
				LoadSavedSettings();
				tb_status.Text = "Deleted preset '" + text + "'.";
			}
		}
	}

	private void dsDB1GukWF(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)cb_saved_settings).SelectedItem is string key) || !lSmBW5oK4M().TryGetValue(key, out var value))
		{
			return;
		}
		foreach (x1YlxXThlwmFuFt6Tvpi item in mumBYiVfSg)
		{
			item.IsChecked = value.ModelCategories?.Contains(item.Name) ?? false;
		}
		foreach (x1YlxXThlwmFuFt6Tvpi item2 in av5Bt9Yvoh)
		{
			item2.IsChecked = value.AnnoCategories?.Contains(item2.Name) ?? false;
		}
		foreach (x1YlxXThlwmFuFt6Tvpi item3 in MqyGHKHn5I)
		{
			item3.IsChecked = value.SpatialCategories?.Contains(item3.Name) ?? false;
		}
		TPhvNjTvvG(null, null);
		u2IBplJ9QE.Clear();
		ktdGVvRGjX.Clear();
		BG1GL5KQxo.Clear();
		Dictionary<string, AIA5EFThNI5PV0Qr6SPF> dictionary = GDcBdUFkt5.ToDictionary((AIA5EFThNI5PV0Qr6SPF p) => p.Name, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, AIA5EFThNI5PV0Qr6SPF> dictionary2 = J9TBzKP0To.ToDictionary((AIA5EFThNI5PV0Qr6SPF p) => p.Name, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, AIA5EFThNI5PV0Qr6SPF> dictionary3 = zOVGUL9q02.ToDictionary((AIA5EFThNI5PV0Qr6SPF p) => p.Name, StringComparer.OrdinalIgnoreCase);
		foreach (string parameter in value.Parameters)
		{
			if (dictionary.TryGetValue(parameter, out var value2))
			{
				u2IBplJ9QE.Add(value2);
			}
			if (dictionary2.TryGetValue(parameter, out var value3))
			{
				ktdGVvRGjX.Add(value3);
			}
			if (dictionary3.TryGetValue(parameter, out var value4))
			{
				BG1GL5KQxo.Add(value4);
			}
		}
		h0bv6JKwy6();
		SJGvro4ROC();
		Am4vXFxkeE();
		PcBB9ettVZ();
	}

	private void QICB7gOate(string string_1, Exception exception_0)
	{
		try
		{
			File.AppendAllText(YchBorrvd9, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}\n{exception_0}\n");
		}
		catch
		{
		}
	}


	[CompilerGenerated]
	private void nKSBOXrI2a(UIApplication uiapplication_1)
	{
		_ = uiapplication_1.ActiveUIDocument.Document;
		List<tOg1oPThGcQjVYU18fdD> list = gP3Gs1ff17.Where((tOg1oPThGcQjVYU18fdD s) => s.IsChecked).ToList();
		if (list.Count <= 0)
		{
			List<x1YlxXThlwmFuFt6Tvpi> list2 = mumBYiVfSg.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked).Concat(av5Bt9Yvoh.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked)).Concat(MqyGHKHn5I.Where((x1YlxXThlwmFuFt6Tvpi c) => c.IsChecked))
				.ToList();
			List<AIA5EFThNI5PV0Qr6SPF> list3 = u2IBplJ9QE.Concat(ktdGVvRGjX).Concat(BG1GL5KQxo).ToList();
			if (list2.Count == 0 || list3.Count == 0)
			{
				TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một danh mục và một tham số.");
				return;
			}
			try
			{
				List<Element> list4 = (from el in imkGnlyO8B
					where el.IsChecked
					select el.Element).ToList();
				if (list4.Count == 0)
				{
					list4 = TbYBmQUXy2();
				}
				List<FnyKOSThrhug2D6FDiyL> ienumerable_ = list3.Select((AIA5EFThNI5PV0Qr6SPF p) => new FnyKOSThrhug2D6FDiyL(p.Name, p.IsReadOnly)).ToList();
				DataTable dataTable = aTsB0EjaBv(list4, ienumerable_);
				if (dataTable != null)
				{
					Sp1BFlRq0p = dataTable.DefaultView;
					((ItemsControl)dg_preview).ItemsSource = Sp1BFlRq0p;
					((Selector)mainTabControl).SelectedIndex = 5;
					tb_status.Text = $"Xem trước sẵn sàng. Tìm thấy {dataTable.Rows.Count} phần tử.";
				}
				else
				{
					tb_status.Text = "Không có dữ liệu.";
				}
				return;
			}
			catch (Exception ex)
			{
				QICB7gOate("Preview failure", ex);
				TaskDialog.Show("Lỗi", "Tạo dữ liệu xem trước thất bại: " + ex.Message);
				return;
			}
		}
		ViewSchedule schedule = list[0].Schedule;
		try
		{
			DataTable dataTable2 = E3ABPYTSrG(schedule);
			Sp1BFlRq0p = dataTable2.DefaultView;
			((ItemsControl)dg_preview).ItemsSource = Sp1BFlRq0p;
			((Selector)mainTabControl).SelectedIndex = 5;
			tb_status.Text = $"Đã tải {dataTable2.Rows.Count} dòng dữ liệu từ bảng thống kê '{schedule.Name}'.";
		}
		catch (Exception ex2)
		{
			QICB7gOate("Preview schedule failure", ex2);
			TaskDialog.Show("Lỗi", "Không thể tạo bảng xem trước từ Schedule: " + ex2.Message);
		}
	}

	internal static bool nC0U8Dh5pCNH9rLoFLWg()
	{
		return XGwfdSh5d9RbrYwGehkn == null;
	}
}
