using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Parameter.PurgeUnused;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class PurgeUnusedWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	public class v1l883T7TbokNhn6I4oc : INotifyPropertyChanged
	{
		private bool dOjT7ZvKNr1;

		private int XHsT7Pi3wXA;

		private int SqjT7R0uRse;

		[CompilerGenerated]
		private string VoBT7JQjoen = string.Empty;

		[CompilerGenerated]
		private string jg8T7DODHPW = string.Empty;

		[CompilerGenerated]
		private bool NYoT7bFKmoq;

		[CompilerGenerated]
		private bool p05T7vwxT7r;

		internal static object Y9JuYSrDejrQvCM2T25X;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return VoBT7JQjoen;
			}
			[CompilerGenerated]
			set
			{
				VoBT7JQjoen = value;
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return jg8T7DODHPW;
			}
			[CompilerGenerated]
			set
			{
				jg8T7DODHPW = value;
			}
		}

		public bool IsSectionHeader
		{
			[CompilerGenerated]
			get
			{
				return NYoT7bFKmoq;
			}
			[CompilerGenerated]
			set
			{
				NYoT7bFKmoq = value;
			}
		}

		public bool IsSafeTier
		{
			[CompilerGenerated]
			get
			{
				return p05T7vwxT7r;
			}
			[CompilerGenerated]
			set
			{
				p05T7vwxT7r = value;
			}
		}

		public bool IsChecked
		{
			get
			{
				return dOjT7ZvKNr1;
			}
			set
			{
				if (dOjT7ZvKNr1 != value)
				{
					dOjT7ZvKNr1 = value;
					q24T735CRwl("IsChecked");
					q24T735CRwl("CountText");
				}
			}
		}

		public int Count
		{
			get
			{
				return XHsT7Pi3wXA;
			}
			set
			{
				if (XHsT7Pi3wXA != value)
				{
					XHsT7Pi3wXA = value;
					q24T735CRwl("Count");
					q24T735CRwl("CountText");
				}
			}
		}

		public int CheckedCount
		{
			get
			{
				return SqjT7R0uRse;
			}
			set
			{
				if (SqjT7R0uRse != value)
				{
					SqjT7R0uRse = value;
					q24T735CRwl("CheckedCount");
					q24T735CRwl("CountText");
				}
			}
		}

		public string CountText
		{
			get
			{
				if (!IsSectionHeader)
				{
					if (dOjT7ZvKNr1 && SqjT7R0uRse > 0 && SqjT7R0uRse < XHsT7Pi3wXA)
					{
						return $"({SqjT7R0uRse}/{XHsT7Pi3wXA})";
					}
					return $"({XHsT7Pi3wXA})";
				}
				return string.Empty;
			}
		}

		public System.Windows.Visibility HeaderVisibility
		{
			get
			{
				if (!IsSectionHeader)
				{
					return System.Windows.Visibility.Collapsed;
				}
				return System.Windows.Visibility.Visible;
			}
		}

		public System.Windows.Visibility ItemVisibility
		{
			get
			{
				if (!IsSectionHeader)
				{
					return System.Windows.Visibility.Visible;
				}
				return System.Windows.Visibility.Collapsed;
			}
		}

		public System.Windows.Visibility CheckboxVisibility
		{
			get
			{
				if (!IsSectionHeader)
				{
					return System.Windows.Visibility.Visible;
				}
				return System.Windows.Visibility.Collapsed;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void q24T735CRwl(string string_2)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
		}

		internal static bool lkeF4CrDlOo3WLUYSQDy()
		{
			return Y9JuYSrDejrQvCM2T25X == null;
		}
	}

	public class N3eluBT7BJLF1fN5XC9e : INotifyPropertyChanged
	{
		private bool xSOT7hytLH9;

		[CompilerGenerated]
		private string nseT7wDCQNx = string.Empty;

		[CompilerGenerated]
		private string MvkT7QsRKqa = string.Empty;

		[CompilerGenerated]
		private string nsST76MwU2j = string.Empty;

		[CompilerGenerated]
		private string nlAT7rv4xmh = string.Empty;

		[CompilerGenerated]
		private string Vo5T7XeeOJL = string.Empty;

		[CompilerGenerated]
		private ElementId OgNT70efMYc = ElementId.InvalidElementId;

		[CompilerGenerated]
		private long FXhT72GStRv;

		[CompilerGenerated]
		private bool Q1PT7fXOMKW;

		[CompilerGenerated]
		private int q2oT7Inqsvr = 50;

		private static object vT0XjFrD9CeakwnUQf2l;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return nseT7wDCQNx;
			}
			[CompilerGenerated]
			set
			{
				nseT7wDCQNx = value;
			}
		}

		public string DetailInfo
		{
			[CompilerGenerated]
			get
			{
				return MvkT7QsRKqa;
			}
			[CompilerGenerated]
			set
			{
				MvkT7QsRKqa = value;
			}
		}

		public string ElementType
		{
			[CompilerGenerated]
			get
			{
				return nsST76MwU2j;
			}
			[CompilerGenerated]
			set
			{
				nsST76MwU2j = value;
			}
		}

		public string CategoryKey
		{
			[CompilerGenerated]
			get
			{
				return nlAT7rv4xmh;
			}
			[CompilerGenerated]
			set
			{
				nlAT7rv4xmh = value;
			}
		}

		public string CategoryGroupName
		{
			[CompilerGenerated]
			get
			{
				return Vo5T7XeeOJL;
			}
			[CompilerGenerated]
			set
			{
				Vo5T7XeeOJL = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return OgNT70efMYc;
			}
			[CompilerGenerated]
			set
			{
				OgNT70efMYc = value;
			}
		}

		public long IdValue
		{
			[CompilerGenerated]
			get
			{
				return FXhT72GStRv;
			}
			[CompilerGenerated]
			set
			{
				FXhT72GStRv = value;
			}
		}

		public string ElementIdText
		{
			get
			{
				if (IdValue > 0L)
				{
					return IdValue.ToString();
				}
				return string.Empty;
			}
		}

		public bool IsSafeTier
		{
			[CompilerGenerated]
			get
			{
				return Q1PT7fXOMKW;
			}
			[CompilerGenerated]
			set
			{
				Q1PT7fXOMKW = value;
			}
		}

		public int DeletePriority
		{
			[CompilerGenerated]
			get
			{
				return q2oT7Inqsvr;
			}
			[CompilerGenerated]
			set
			{
				q2oT7Inqsvr = value;
			}
		}

		public bool IsChecked
		{
			get
			{
				return xSOT7hytLH9;
			}
			set
			{
				if (xSOT7hytLH9 != value)
				{
					xSOT7hytLH9 = value;
					RDqT7Gnua5a("IsChecked");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void RDqT7Gnua5a(string string_5)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_5));
		}

		internal static bool LDdDEPrDxmh6B3IN2MPx()
		{
			return vT0XjFrD9CeakwnUQf2l == null;
		}
	}

	private sealed class Np0qVlT7yHfrvpYnDQBe : IFailuresPreprocessor
	{
		internal static object prG8OArDj11wNCJLSybu;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			try
			{
				IList<FailureMessageAccessor> failureMessages = failuresAccessor_0.GetFailureMessages();
				if (failureMessages == null || failureMessages.Count == 0)
				{
					return FailureProcessingResult.Continue;
				}
				bool flag = false;
				foreach (FailureMessageAccessor item in failureMessages)
				{
					switch (item.GetSeverity())
					{
					case FailureSeverity.Error:
						if (item.HasResolutions())
						{
							try
							{
								failuresAccessor_0.ResolveFailure(item);
							}
							catch
							{
								goto IL_004e;
							}
							break;
						}
						goto IL_004e;
					case FailureSeverity.Warning:
						{
							failuresAccessor_0.DeleteWarning(item);
							break;
						}
						IL_004e:
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return FailureProcessingResult.ProceedWithRollBack;
				}
			}
			catch
			{
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool iRlBYUrDNLFpNAbnmJ6W()
		{
			return prG8OArDj11wNCJLSybu == null;
		}
	}

	private readonly UIApplication vHFI1fHL8p;

	private readonly UIDocument yeZI770CPW;

	private readonly Document iA3IOdCRc0;

	private readonly List<N3eluBT7BJLF1fN5XC9e> nrNIq86Nyc = new List<N3eluBT7BJLF1fN5XC9e>();

	private readonly ObservableCollection<N3eluBT7BJLF1fN5XC9e> XGeIghNKW9 = new ObservableCollection<N3eluBT7BJLF1fN5XC9e>();

	private readonly ObservableCollection<v1l883T7TbokNhn6I4oc> notIaWSky5 = new ObservableCollection<v1l883T7TbokNhn6I4oc>();

	private bool xjCIKgjwRa;

	private bool smkIE4bpE1;

	private N3eluBT7BJLF1fN5XC9e DwPI4YOBX4;

	private bool A11Iowv0st;

	private static object lZJkZch1EUlTFQ8f49XQ;

	public PurgeUnusedWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		if (uiapplication_1 == null)
		{
			throw new ArgumentNullException("app");
		}
		vHFI1fHL8p = uiapplication_1;
		yeZI770CPW = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active UIDocument");
		iA3IOdCRc0 = yeZI770CPW.Document ?? throw new InvalidOperationException("No active Document");
		((ItemsControl)CategoryListBox).ItemsSource = notIaWSky5;
		((ItemsControl)ElementDataGrid).ItemsSource = XGeIghNKW9;
		KaGIUHRsCs();
		Loaded += async (object sender, RoutedEventArgs e) =>
		{
			await yp8ICfWGIE();
		};
	}

	private void KaGIUHRsCs()
	{
		notIaWSky5.Clear();
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "HEADER_SAFE",
			Title = "1. RÁC HỆ THỐNG (AN TOÀN 100%)",
			IsSectionHeader = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "ParamsOrphan",
			Title = "Shared / Project Params thừa",
			IsSafeTier = true,
			IsChecked = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "Families",
			Title = "Families, Types & Groups",
			IsSafeTier = true,
			IsChecked = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "Rebar",
			Title = "Rebar Shapes / Types / Images",
			IsSafeTier = true,
			IsChecked = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "Templates",
			Title = "View Templates & Filters",
			IsSafeTier = true,
			IsChecked = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "Styles",
			Title = "Materials, Assets & Styles",
			IsSafeTier = true,
			IsChecked = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "HEADER_DEEP",
			Title = "2. DỌN SÂU MÔ HÌNH (TỰ CHỌN)",
			IsSectionHeader = true
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "ParamsEmpty",
			Title = "Project / Shared Params rỗng",
			IsSafeTier = false,
			IsChecked = false
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "Views",
			Title = "Views chưa lên Sheet & Sheets rỗng",
			IsSafeTier = false,
			IsChecked = false
		});
		notIaWSky5.Add(new v1l883T7TbokNhn6I4oc
		{
			Key = "CadAndRooms",
			Title = "CAD Imports, RefPlanes & Rooms",
			IsSafeTier = false,
			IsChecked = false
		});
	}

	private void wmtILIyut3(bool bool_4, string string_0 = null, StatusLevel statusLevel_0 = StatusLevel.Info)
	{
		xjCIKgjwRa = bool_4;
		((UIElement)BtnRescan).IsEnabled = !bool_4;
		((UIElement)BtnSelectSafe).IsEnabled = !bool_4;
		((UIElement)BtnSelectAll).IsEnabled = !bool_4;
		((UIElement)BtnSelectNone).IsEnabled = !bool_4;
		((UIElement)FooterStatus).IsEnabled = !bool_4;
		((UIElement)CategoryListBox).IsEnabled = !bool_4;
		((UIElement)ElementDataGrid).IsEnabled = !bool_4;
		if (!string.IsNullOrEmpty(string_0))
		{
			((StatusFooter)FooterStatus).StatusText = string_0;
			((StatusFooter)FooterStatus).StatusType = statusLevel_0;
		}
	}

	private async Task yp8ICfWGIE()
	{
		if (xjCIKgjwRa)
		{
			return;
		}
		try
		{
			wmtILIyut3(bool_4: true, "Đang phân tích bản đồ tham chiếu mô hình...");
			await Dispatcher.Yield((DispatcherPriority)4);
			Dictionary<string, bool> activeCatStates = new Dictionary<string, bool>();
			foreach (v1l883T7TbokNhn6I4oc item in notIaWSky5)
			{
				if (!item.IsSectionHeader)
				{
					activeCatStates[item.Key] = item.IsChecked;
				}
			}
			nrNIq86Nyc.Clear();
			XGeIghNKW9.Clear();
			DwPI4YOBX4 = null;
			HashSet<long> addedIds = new HashSet<long>();
			HashSet<long> nativeUnusedIds = Mr4IiHZ6af();
			wmtILIyut3(bool_4: true, "Đang quét Parameters, Families, Views và Styles...");
			await Dispatcher.Yield((DispatcherPriority)4);
			eWnIlKTdPD(addedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			XFuIxPPMRy(addedIds, nativeUnusedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			vkKImFtbi6(addedIds, nativeUnusedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			bQFIjLfxk0(addedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			fqFINNFUVD(addedIds, nativeUnusedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			rppIchffcl(addedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			XkiITNu9ML(addedIds);
			await Dispatcher.Yield((DispatcherPriority)4);
			foreach (N3eluBT7BJLF1fN5XC9e item2 in nrNIq86Nyc)
			{
				if (activeCatStates.TryGetValue(item2.CategoryKey, out var value))
				{
					item2.IsChecked = value;
				}
			}
			egUI3N8P4u(bool_4: false);
			BExIZkd7xw();
			wuwIPqhMp7();
		}
		catch (Exception ex)
		{
			wmtILIyut3(bool_4: false, "Lỗi khi quét mô hình: " + ex.Message, StatusLevel.Error);
		}
		finally
		{
			xjCIKgjwRa = false;
			((UIElement)BtnRescan).IsEnabled = true;
			((UIElement)BtnSelectSafe).IsEnabled = true;
			((UIElement)BtnSelectAll).IsEnabled = true;
			((UIElement)BtnSelectNone).IsEnabled = true;
			((UIElement)FooterStatus).IsEnabled = true;
			((UIElement)CategoryListBox).IsEnabled = true;
			((UIElement)ElementDataGrid).IsEnabled = true;
		}
	}

	private HashSet<long> Mr4IiHZ6af()
	{
		HashSet<long> hashSet = new HashSet<long>();
		try
		{
			MethodInfo method = typeof(Document).GetMethod("GetUnusedElements", new Type[1] { typeof(ISet<ElementId>) });
			if (method != null)
			{
				HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
				if (method.Invoke(iA3IOdCRc0, new object[1] { hashSet2 }) is ICollection<ElementId> collection)
				{
					foreach (ElementId item in collection)
					{
						if (item != null && item != ElementId.InvalidElementId)
						{
							hashSet.Add(item.HRlnAakAwKx());
						}
					}
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private void EYHIewsE0U(HashSet<long> hashSet_0, ElementId elementId_0, string string_0, string string_1, string string_2, string string_3, string string_4, bool bool_4, int int_0)
	{
		if (!(elementId_0 == null) && !(elementId_0 == ElementId.InvalidElementId))
		{
			long num = elementId_0.HRlnAakAwKx();
			if (num > 0L && !hashSet_0.Contains(num))
			{
				hashSet_0.Add(num);
				nrNIq86Nyc.Add(new N3eluBT7BJLF1fN5XC9e
				{
					Id = elementId_0,
					IdValue = num,
					Name = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : $"Unnamed ({num})"),
					DetailInfo = (string_1 ?? string.Empty),
					ElementType = string_2,
					CategoryKey = string_3,
					CategoryGroupName = string_4,
					IsSafeTier = bool_4,
					IsChecked = bool_4,
					DeletePriority = int_0
				});
			}
		}
	}

	private void eWnIlKTdPD(HashSet<long> hashSet_0)
	{
		try
		{
			HashSet<long> hashSet = new HashSet<long>();
			foreach (ViewSchedule item2 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>())
			{
				try
				{
					ScheduleDefinition definition = item2.Definition;
					if (definition == null)
					{
						continue;
					}
					foreach (ScheduleFieldId item3 in definition.GetFieldOrder())
					{
						ScheduleField field = definition.GetField(item3);
						if (field != null && field.ParameterId != null && field.ParameterId != ElementId.InvalidElementId)
						{
							hashSet.Add(field.ParameterId.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			foreach (ParameterFilterElement item4 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>())
			{
				try
				{
					ISet<ElementId> elementFilterParameters = item4.GetElementFilterParameters();
					if (elementFilterParameters == null)
					{
						continue;
					}
					foreach (ElementId item5 in elementFilterParameters)
					{
						if (item5 != null && item5 != ElementId.InvalidElementId)
						{
							hashSet.Add(item5.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			Dictionary<long, (Definition, ElementBinding)> As4T7WvwotC = new Dictionary<long, (Definition, ElementBinding)>();
			BindingMap parameterBindings = iA3IOdCRc0.ParameterBindings;
			if (parameterBindings != null)
			{
				DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
				definitionBindingMapIterator.Reset();
				while (definitionBindingMapIterator.MoveNext())
				{
					Definition key = definitionBindingMapIterator.Key;
					ElementBinding item = definitionBindingMapIterator.Current as ElementBinding;
					if (key is InternalDefinition internalDefinition && internalDefinition.Id != null && internalDefinition.Id != ElementId.InvalidElementId)
					{
						As4T7WvwotC[internalDefinition.Id.HRlnAakAwKx()] = (key, item);
					}
				}
			}
			HashSet<long> WjcT7S6LCda = new HashSet<long>();
			HashSet<long> Q6NT75hVM9V = new HashSet<long>();
			Dictionary<long, int> GG2T78ROGNU = new Dictionary<long, int>();
			IList<Element> ilist_ = new FilteredElementCollector(iA3IOdCRc0).WhereElementIsNotElementType().ToElements();
			IList<Element> ilist_2 = new FilteredElementCollector(iA3IOdCRc0).WhereElementIsElementType().ToElements();
			sdGIuJ5Q40(ilist_);
			sdGIuJ5Q40(ilist_2);
			foreach (ParameterElement item6 in (from ParameterElement p in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ParameterElement))
				orderby p.Name
				select p).ToList())
			{
				try
				{
					if (item6 == null)
					{
						continue;
					}
					string text = item6.Name ?? string.Empty;
					if (text.IndexOf("HT_", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("HTS_", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						continue;
					}
					if (!(item6 is GlobalParameter globalParameter))
					{
						InternalDefinition definition2 = item6.GetDefinition();
						if (definition2 == null)
						{
							goto IL_02b2;
						}
						InternalDefinition internalDefinition2 = definition2;
						if (internalDefinition2.BuiltInParameter == BuiltInParameter.INVALID)
						{
							goto IL_02b2;
						}
					}
					else
					{
						ISet<ElementId> affectedElements = globalParameter.GetAffectedElements();
						ISet<ElementId> labeledDimensions = globalParameter.GetLabeledDimensions();
						if ((affectedElements == null || affectedElements.Count <= 0) && (labeledDimensions == null || labeledDimensions.Count <= 0))
						{
							EYHIewsE0U(hashSet_0, globalParameter.Id, globalParameter.Name, "Biến toàn cục không gắn vào đối tượng/Dim nào", "GlobalParameter", "ParamsOrphan", "Params (Không dùng)", bool_4: true, 30);
						}
					}
					continue;
					IL_02b2:
					long num = item6.Id.HRlnAakAwKx();
					bool flag;
					string string_ = ((!(flag = item6 is SharedParameterElement)) ? "ProjectParameter" : "SharedParameter");
					if (hashSet.Contains(num))
					{
						continue;
					}
					if (As4T7WvwotC.TryGetValue(num, out var value))
					{
						if (!Q6NT75hVM9V.Contains(num))
						{
							int value2 = (GG2T78ROGNU.TryGetValue(num, out var value3) ? value3 : 0);
							string value4 = UqdI91rqiD(value.Item2);
							string string_2 = $"0/{value2} đối tượng có giá trị ({value4})";
							EYHIewsE0U(hashSet_0, item6.Id, text, string_2, string_, "ParamsEmpty", "Params (Rỗng)", bool_4: false, 30);
						}
					}
					else if (!WjcT7S6LCda.Contains(num))
					{
						string string_3 = ((flag && item6 is SharedParameterElement sharedParameterElement) ? ("Shared Parameter không sử dụng (GUID: " + sharedParameterElement.GuidValue.ToString().Substring(0, 8) + "...)") : "Đã gỡ liên kết (Không gắn với Category/Cấu kiện nào)");
						EYHIewsE0U(hashSet_0, item6.Id, text, string_3, string_, "ParamsOrphan", "Params (Không dùng)", bool_4: true, 30);
					}
				}
				catch
				{
				}
			}
			void sdGIuJ5Q40(IList<Element> list)
			{
				foreach (Element item7 in list)
				{
					if (item7 != null && !(item7 is ParameterElement))
					{
						try
						{
							foreach (Parameter parameter in item7.Parameters)
							{
								if (parameter != null && !(parameter.Id == null) && !(parameter.Id == ElementId.InvalidElementId))
								{
									long num2 = parameter.Id.HRlnAakAwKx();
									if (num2 > 0L)
									{
										WjcT7S6LCda.Add(num2);
										if (As4T7WvwotC.ContainsKey(num2))
										{
											GG2T78ROGNU[num2] = (GG2T78ROGNU.TryGetValue(num2, out var value5) ? value5 : 0) + 1;
										}
										if (!Q6NT75hVM9V.Contains(num2) && WLxIMy0fEX(parameter))
										{
											Q6NT75hVM9V.Add(num2);
										}
									}
								}
							}
						}
						catch
						{
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private static bool WLxIMy0fEX(Parameter parameter_0)
	{
		try
		{
			if (parameter_0 == null || !parameter_0.HasValue)
			{
				return false;
			}
			switch (parameter_0.StorageType)
			{
			case StorageType.ElementId:
			{
				ElementId elementId = parameter_0.AsElementId();
				return elementId != null && elementId != ElementId.InvalidElementId && elementId.HRlnAakAwKx() > 0L;
			}
			case StorageType.String:
				return !string.IsNullOrWhiteSpace(parameter_0.AsString());
			case StorageType.Integer:
				return parameter_0.AsInteger() != 0;
			default:
				return false;
			case StorageType.Double:
				return Math.Abs(parameter_0.AsDouble()) > 1E-09;
			}
		}
		catch
		{
			return false;
		}
	}

	private static string UqdI91rqiD(ElementBinding elementBinding_0)
	{
		if (elementBinding_0?.Categories == null)
		{
			return "Không rõ Category";
		}
		List<string> list = new List<string>();
		foreach (Category category in elementBinding_0.Categories)
		{
			if (category != null && !string.IsNullOrEmpty(category.Name))
			{
				list.Add(category.Name);
			}
		}
		if (list.Count != 0)
		{
			if (list.Count <= 2)
			{
				return string.Join(", ", list);
			}
			return $"{list[0]}, {list[1]} +{list.Count - 2}";
		}
		return "0 Category";
	}

	private void XFuIxPPMRy(HashSet<long> hashSet_0, HashSet<long> hashSet_1)
	{
		try
		{
			long num = -2009013L;
			HashSet<long> hashSet = new HashSet<long>();
			HashSet<long> hashSet2 = new HashSet<long>();
			foreach (FamilyInstance item5 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>())
			{
				try
				{
					ElementId typeId = item5.GetTypeId();
					if (typeId != null && typeId != ElementId.InvalidElementId)
					{
						hashSet.Add(typeId.HRlnAakAwKx());
					}
					FamilySymbol symbol = item5.Symbol;
					if (symbol != null)
					{
						hashSet.Add(symbol.Id.HRlnAakAwKx());
						if (symbol.Family != null)
						{
							hashSet2.Add(symbol.Family.Id.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			foreach (Element item6 in new FilteredElementCollector(iA3IOdCRc0).WhereElementIsNotElementType())
			{
				try
				{
					ElementId typeId2 = item6.GetTypeId();
					if (typeId2 != null && typeId2 != ElementId.InvalidElementId)
					{
						hashSet.Add(typeId2.HRlnAakAwKx());
						if (iA3IOdCRc0.GetElement(typeId2) is FamilySymbol { Family: not null } familySymbol)
						{
							hashSet2.Add(familySymbol.Family.Id.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			List<Family> list = (from Family f in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(Family))
				orderby f.Name
				select f).ToList();
			HashSet<long> hashSet3 = new HashSet<long>();
			foreach (Family item7 in list)
			{
				try
				{
					if (item7 == null || item7.IsInPlace || (item7.FamilyCategory != null && item7.FamilyCategory.Id.HRlnAakAwKx() == num))
					{
						continue;
					}
					long item = item7.Id.HRlnAakAwKx();
					if (hashSet2.Contains(item) || (hashSet_1.Count > 0 && !hashSet_1.Contains(item)))
					{
						continue;
					}
					hashSet3.Add(item);
					Category familyCategory = item7.FamilyCategory;
					object obj3;
					if (familyCategory != null)
					{
						obj3 = familyCategory.Name;
						if (obj3 != null)
						{
							goto IL_023b;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "Family";
					goto IL_023b;
					IL_023b:
					string text = (string)obj3;
					EYHIewsE0U(hashSet_0, item7.Id, item7.Name, "Họ Family không có đối tượng (" + text + ")", "Family", "Families", "Families & Groups", bool_4: true, 25);
				}
				catch
				{
				}
			}
			foreach (FamilySymbol item8 in (from FamilySymbol s in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(FamilySymbol))
				orderby s.FamilyName, s.Name
				select s).ToList())
			{
				try
				{
					if (item8 == null || (item8.Category != null && item8.Category.Id.HRlnAakAwKx() == num))
					{
						continue;
					}
					long item2 = item8.Id.HRlnAakAwKx();
					long item3 = ((item8.Family == null) ? (-1L) : item8.Family.Id.HRlnAakAwKx());
					if (hashSet3.Contains(item3) || hashSet.Contains(item2) || (hashSet_1.Count > 0 && !hashSet_1.Contains(item2)))
					{
						continue;
					}
					Category category = item8.Category;
					object obj5;
					if (category != null)
					{
						obj5 = category.Name;
						if (obj5 != null)
						{
							goto IL_03ad;
						}
					}
					else
					{
						obj5 = null;
					}
					obj5 = "Family Type";
					goto IL_03ad;
					IL_03ad:
					string text2 = (string)obj5;
					EYHIewsE0U(hashSet_0, item8.Id, item8.FamilyName + " : " + item8.Name, "Kiểu tiết diện không sử dụng (" + text2 + ")", "FamilySymbol", "Families", "Families & Groups", bool_4: true, 20);
				}
				catch
				{
				}
			}
			HashSet<long> hashSet4 = new HashSet<long>();
			foreach (Group item9 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(Group)).Cast<Group>())
			{
				if (item9?.GroupType != null)
				{
					hashSet4.Add(item9.GroupType.Id.HRlnAakAwKx());
				}
			}
			foreach (GroupType item10 in (from GroupType gt in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(GroupType))
				orderby gt.Name
				select gt).ToList())
			{
				try
				{
					long item4 = item10.Id.HRlnAakAwKx();
					if ((item10.Groups != null && item10.Groups.Size > 0) || hashSet4.Contains(item4))
					{
						continue;
					}
					Category category2 = item10.Category;
					object obj7;
					if (category2 != null)
					{
						obj7 = category2.Name;
						if (obj7 != null)
						{
							goto IL_057d;
						}
					}
					else
					{
						obj7 = null;
					}
					obj7 = "Group";
					goto IL_057d;
					IL_057d:
					string text3 = (string)obj7;
					EYHIewsE0U(hashSet_0, item10.Id, item10.Name, "Nhóm không được đặt trong mô hình (" + text3 + ")", "GroupType", "Families", "Families & Groups", bool_4: true, 15);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void vkKImFtbi6(HashSet<long> hashSet_0, HashSet<long> hashSet_1)
	{
		try
		{
			HashSet<long> hashSet = new HashSet<long>();
			HashSet<long> hashSet2 = new HashSet<long>();
			HashSet<long> hashSet3 = new HashSet<long>();
			HashSet<long> hashSet4 = new HashSet<long>();
			foreach (Element item5 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ImageInstance)))
			{
				ElementId typeId = item5.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId)
				{
					hashSet4.Add(typeId.HRlnAakAwKx());
				}
			}
			foreach (Rebar item6 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(Rebar)).Cast<Rebar>())
			{
				try
				{
					ElementId typeId2 = item6.GetTypeId();
					if (typeId2 != null && typeId2 != ElementId.InvalidElementId)
					{
						hashSet2.Add(typeId2.HRlnAakAwKx());
					}
					IList<ElementId> allRebarShapeIds = item6.GetAllRebarShapeIds();
					if (allRebarShapeIds != null)
					{
						foreach (ElementId item7 in allRebarShapeIds)
						{
							if (item7 != null && item7 != ElementId.InvalidElementId)
							{
								hashSet.Add(item7.HRlnAakAwKx());
							}
						}
					}
					for (int i = 0; i <= 1; i++)
					{
						ElementId hookTypeId = item6.GetHookTypeId(i);
						if (hookTypeId != null && hookTypeId != ElementId.InvalidElementId)
						{
							hashSet3.Add(hookTypeId.HRlnAakAwKx());
						}
					}
					Parameter parameter = ((Element)item6).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE);
					if (parameter != null && parameter.StorageType == StorageType.ElementId)
					{
						ElementId elementId = parameter.AsElementId();
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							hashSet4.Add(elementId.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			foreach (RebarInSystem item8 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(RebarInSystem)).Cast<RebarInSystem>())
			{
				try
				{
					ElementId typeId3 = item8.GetTypeId();
					if (typeId3 != null && typeId3 != ElementId.InvalidElementId)
					{
						hashSet2.Add(typeId3.HRlnAakAwKx());
					}
				}
				catch
				{
				}
			}
			List<ImageType> list = (from ImageType it in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ImageType))
				orderby it.Name
				select it).ToList();
			if (list.Count > 0)
			{
				HashSet<long> hashSet5 = new HashSet<long>(list.Select((ImageType x) => x.Id.HRlnAakAwKx()));
				foreach (Element item9 in new FilteredElementCollector(iA3IOdCRc0).WhereElementIsNotElementType().ToElements())
				{
					try
					{
						Parameter parameter2 = item9.get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE);
						if (parameter2 != null && parameter2.StorageType == StorageType.ElementId)
						{
							long item = parameter2.AsElementId().HRlnAakAwKx();
							if (hashSet5.Contains(item))
							{
								hashSet4.Add(item);
							}
						}
					}
					catch
					{
					}
				}
				foreach (Element item10 in new FilteredElementCollector(iA3IOdCRc0).WhereElementIsElementType().ToElements())
				{
					try
					{
						Parameter parameter3 = item10.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_IMAGE);
						if (parameter3 != null && parameter3.StorageType == StorageType.ElementId)
						{
							long item2 = parameter3.AsElementId().HRlnAakAwKx();
							if (hashSet5.Contains(item2))
							{
								hashSet4.Add(item2);
							}
						}
					}
					catch
					{
					}
				}
				foreach (ImageType item11 in list)
				{
					long item3 = item11.Id.HRlnAakAwKx();
					if (!hashSet4.Contains(item3))
					{
						EYHIewsE0U(hashSet_0, item11.Id, item11.Name, "Ảnh nạp vào dự án nhưng không còn đối tượng/Sheet sử dụng", "ImageType", "Rebar", "Rebar & Images", bool_4: true, 18);
					}
				}
			}
			foreach (RebarShape item12 in (from RebarShape rs in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(RebarShape))
				orderby rs.Name
				select rs).ToList())
			{
				long item4 = item12.Id.HRlnAakAwKx();
				if (!hashSet.Contains(item4) && (hashSet_1.Count <= 0 || hashSet_1.Contains(item4)))
				{
					EYHIewsE0U(hashSet_0, item12.Id, item12.Name, "Hình dạng cốt thép (RebarShape) không có thanh thép nào sử dụng", "RebarShape", "Rebar", "Rebar & Images", bool_4: true, 22);
				}
			}
		}
		catch
		{
		}
	}

	private void bQFIjLfxk0(HashSet<long> hashSet_0)
	{
		try
		{
			HashSet<long> hashSet = new HashSet<long>();
			HashSet<long> hashSet2 = new HashSet<long>();
			List<View> list = new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(View)).Cast<View>().ToList();
			foreach (View item3 in list)
			{
				try
				{
					if (item3 == null)
					{
						continue;
					}
					if (!item3.IsTemplate && item3.ViewTemplateId != null && item3.ViewTemplateId != ElementId.InvalidElementId)
					{
						hashSet.Add(item3.ViewTemplateId.HRlnAakAwKx());
					}
					if (!item3.AreGraphicsOverridesAllowed())
					{
						continue;
					}
					ICollection<ElementId> filters = item3.GetFilters();
					if (filters == null)
					{
						continue;
					}
					foreach (ElementId item4 in filters)
					{
						if (item4 != null && item4 != ElementId.InvalidElementId)
						{
							hashSet2.Add(item4.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			foreach (View item5 in from v in list
				where v?.IsTemplate ?? false
				orderby v.Name
				select v)
			{
				long item = item5.Id.HRlnAakAwKx();
				if (!hashSet.Contains(item))
				{
					EYHIewsE0U(hashSet_0, item5.Id, item5.Name, $"View Template không gán cho bất kỳ View nào ({item5.ViewType})", "ViewTemplate", "Templates", "Templates & Filters", bool_4: true, 15);
				}
			}
			foreach (ParameterFilterElement item6 in (from ParameterFilterElement f in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ParameterFilterElement))
				orderby f.Name
				select f).ToList())
			{
				long item2 = item6.Id.HRlnAakAwKx();
				if (!hashSet2.Contains(item2))
				{
					EYHIewsE0U(hashSet_0, item6.Id, item6.Name, "Bộ lọc hiển thị (View Filter) không gắn vào View/Template nào", "ParameterFilter", "Templates", "Templates & Filters", bool_4: true, 12);
				}
			}
		}
		catch
		{
		}
	}

	private void fqFINNFUVD(HashSet<long> hashSet_0, HashSet<long> hashSet_1)
	{
		try
		{
			HashSet<long> hashSet = new HashSet<long>();
			HashSet<long> hashSet2 = new HashSet<long>();
			HashSet<long> hashSet3 = new HashSet<long>();
			HashSet<long> hashSet4 = new HashSet<long>();
			HashSet<long> hashSet5 = new HashSet<long>();
			HashSet<long> hashSet6 = new HashSet<long>();
			HashSet<long> hashSet7 = new HashSet<long>();
			foreach (Element item7 in new FilteredElementCollector(iA3IOdCRc0).WhereElementIsElementType().ToElements())
			{
				try
				{
					ICollection<ElementId> materialIds = item7.GetMaterialIds(returnPaintMaterials: false);
					if (materialIds != null)
					{
						foreach (ElementId item8 in materialIds)
						{
							hashSet.Add(item8.HRlnAakAwKx());
						}
					}
					if (!(item7 is HostObjAttributes hostObjAttributes))
					{
						continue;
					}
					CompoundStructure compoundStructure = hostObjAttributes.GetCompoundStructure();
					if (compoundStructure == null)
					{
						continue;
					}
					foreach (CompoundStructureLayer layer in compoundStructure.GetLayers())
					{
						ElementId materialId = compoundStructure.GetMaterialId(layer.LayerId);
						if (materialId != null && materialId != ElementId.InvalidElementId)
						{
							hashSet.Add(materialId.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			foreach (Element item9 in new FilteredElementCollector(iA3IOdCRc0).WhereElementIsNotElementType().ToElements())
			{
				try
				{
					Parameter parameter = item9.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM) ?? item9.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					if (parameter != null && parameter.StorageType == StorageType.ElementId)
					{
						ElementId elementId = parameter.AsElementId();
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							hashSet.Add(elementId.HRlnAakAwKx());
						}
					}
				}
				catch
				{
				}
			}
			foreach (Category category3 in iA3IOdCRc0.Settings.Categories)
			{
				try
				{
					if (category3 == null)
					{
						continue;
					}
					if (category3.Material != null)
					{
						hashSet.Add(category3.Material.Id.HRlnAakAwKx());
					}
					ElementId linePatternId = category3.GetLinePatternId(GraphicsStyleType.Projection);
					if (linePatternId != null && linePatternId != ElementId.InvalidElementId)
					{
						hashSet5.Add(linePatternId.HRlnAakAwKx());
					}
					ElementId linePatternId2 = category3.GetLinePatternId(GraphicsStyleType.Cut);
					if (linePatternId2 != null && linePatternId2 != ElementId.InvalidElementId)
					{
						hashSet5.Add(linePatternId2.HRlnAakAwKx());
					}
					if (category3.SubCategories == null)
					{
						continue;
					}
					foreach (Category subCategory in category3.SubCategories)
					{
						if (subCategory != null)
						{
							if (subCategory.Material != null)
							{
								hashSet.Add(subCategory.Material.Id.HRlnAakAwKx());
							}
							ElementId linePatternId3 = subCategory.GetLinePatternId(GraphicsStyleType.Projection);
							if (linePatternId3 != null && linePatternId3 != ElementId.InvalidElementId)
							{
								hashSet5.Add(linePatternId3.HRlnAakAwKx());
							}
						}
					}
				}
				catch
				{
				}
			}
			foreach (Material item10 in (from Material m in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(Material))
				orderby m.Name
				select m).ToList())
			{
				try
				{
					long item = item10.Id.HRlnAakAwKx();
					if (!hashSet.Contains(item) && (hashSet_1.Count <= 0 || hashSet_1.Contains(item)))
					{
						EYHIewsE0U(hashSet_0, item10.Id, item10.Name, "Vật liệu không được gán cho bất kỳ cấu kiện nào", "Material", "Styles", "Materials & Styles", bool_4: true, 40);
						continue;
					}
					if (item10.AppearanceAssetId != null && item10.AppearanceAssetId != ElementId.InvalidElementId)
					{
						hashSet2.Add(item10.AppearanceAssetId.HRlnAakAwKx());
					}
					if (item10.StructuralAssetId != null && item10.StructuralAssetId != ElementId.InvalidElementId)
					{
						hashSet3.Add(item10.StructuralAssetId.HRlnAakAwKx());
					}
					if (item10.ThermalAssetId != null && item10.ThermalAssetId != ElementId.InvalidElementId)
					{
						hashSet3.Add(item10.ThermalAssetId.HRlnAakAwKx());
					}
					if (item10.SurfaceForegroundPatternId != ElementId.InvalidElementId)
					{
						hashSet4.Add(item10.SurfaceForegroundPatternId.HRlnAakAwKx());
					}
					if (item10.SurfaceBackgroundPatternId != ElementId.InvalidElementId)
					{
						hashSet4.Add(item10.SurfaceBackgroundPatternId.HRlnAakAwKx());
					}
					if (item10.CutForegroundPatternId != ElementId.InvalidElementId)
					{
						hashSet4.Add(item10.CutForegroundPatternId.HRlnAakAwKx());
					}
					if (item10.CutBackgroundPatternId != ElementId.InvalidElementId)
					{
						hashSet4.Add(item10.CutBackgroundPatternId.HRlnAakAwKx());
					}
				}
				catch
				{
				}
			}
			foreach (AppearanceAssetElement item11 in (from AppearanceAssetElement a in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(AppearanceAssetElement))
				orderby a.Name
				select a).ToList())
			{
				long item2 = item11.Id.HRlnAakAwKx();
				if (!hashSet2.Contains(item2) && (hashSet_1.Count == 0 || hashSet_1.Contains(item2)))
				{
					EYHIewsE0U(hashSet_0, item11.Id, item11.Name, "Tài nguyên hiển thị (Appearance Asset) không sử dụng", "AppearanceAsset", "Styles", "Materials & Styles", bool_4: true, 50);
				}
			}
			foreach (PropertySetElement item12 in (from PropertySetElement p in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(PropertySetElement))
				orderby p.Name
				select p).ToList())
			{
				long item3 = item12.Id.HRlnAakAwKx();
				if (!hashSet3.Contains(item3) && (hashSet_1.Count == 0 || hashSet_1.Contains(item3)))
				{
					EYHIewsE0U(hashSet_0, item12.Id, item12.Name, "Tài nguyên cơ lý/nhiệt (Physical/Thermal Asset) không sử dụng", "PropertySetElement", "Styles", "Materials & Styles", bool_4: true, 50);
				}
			}
			foreach (Dimension item13 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(Dimension)).Cast<Dimension>())
			{
				if (item13?.DimensionType != null)
				{
					hashSet6.Add(item13.DimensionType.Id.HRlnAakAwKx());
				}
			}
			foreach (DimensionType item14 in (from DimensionType d in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(DimensionType))
				orderby d.Name
				select d).ToList())
			{
				long item4 = item14.Id.HRlnAakAwKx();
				if (!hashSet6.Contains(item4) && (hashSet_1.Count == 0 || hashSet_1.Contains(item4)))
				{
					EYHIewsE0U(hashSet_0, item14.Id, item14.Name, "Kiểu đường kích thước (Dimension Style) không sử dụng", "DimensionType", "Styles", "Materials & Styles", bool_4: true, 25);
				}
			}
			foreach (TextNote item15 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(TextNote)).Cast<TextNote>())
			{
				ElementId typeId = item15.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId)
				{
					hashSet7.Add(typeId.HRlnAakAwKx());
				}
			}
			foreach (TextNoteType item16 in (from TextNoteType t in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(TextNoteType))
				orderby t.Name
				select t).ToList())
			{
				long item5 = item16.Id.HRlnAakAwKx();
				if (!hashSet7.Contains(item5) && (hashSet_1.Count == 0 || hashSet_1.Contains(item5)))
				{
					EYHIewsE0U(hashSet_0, item16.Id, item16.Name, "Kiểu chữ (Text Note Style) không sử dụng", "TextNoteType", "Styles", "Materials & Styles", bool_4: true, 25);
				}
			}
			foreach (LinePatternElement item17 in (from LinePatternElement lp in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(LinePatternElement))
				orderby lp.Name
				select lp).ToList())
			{
				long item6 = item17.Id.HRlnAakAwKx();
				if (!hashSet5.Contains(item6))
				{
					bool flag = item17.Name != null && item17.Name.IndexOf("IMPORT", StringComparison.OrdinalIgnoreCase) >= 0;
					EYHIewsE0U(hashSet_0, item17.Id, item17.Name, (!flag) ? "Mẫu đường nét (Line Pattern) không sử dụng" : "Mẫu nét rác sinh ra từ file CAD Import", "LinePatternElement", "Styles", "Materials & Styles", bool_4: true, 45);
				}
			}
		}
		catch
		{
		}
	}

	private void rppIchffcl(HashSet<long> hashSet_0)
	{
		try
		{
			long num = ((iA3IOdCRc0.ActiveView == null) ? (-1L) : iA3IOdCRc0.ActiveView.Id.HRlnAakAwKx());
			HashSet<long> Tw1T71o6HXK = new HashSet<long>();
			HashSet<long> hashSet = new HashSet<long>();
			foreach (Viewport item in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(Viewport)).Cast<Viewport>())
			{
				if (item == null)
				{
					continue;
				}
				Tw1T71o6HXK.Add(item.ViewId.HRlnAakAwKx());
				hashSet.Add(item.SheetId.HRlnAakAwKx());
				if (iA3IOdCRc0.GetElement(item.ViewId) is View view)
				{
					ElementId primaryViewId = view.GetPrimaryViewId();
					if (primaryViewId != null && primaryViewId != ElementId.InvalidElementId)
					{
						Tw1T71o6HXK.Add(primaryViewId.HRlnAakAwKx());
					}
				}
			}
			foreach (ScheduleSheetInstance item2 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ScheduleSheetInstance)).Cast<ScheduleSheetInstance>())
			{
				if (item2 != null)
				{
					Tw1T71o6HXK.Add(item2.ScheduleId.HRlnAakAwKx());
					hashSet.Add(item2.OwnerViewId.HRlnAakAwKx());
				}
			}
			foreach (View item3 in (from View v in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(View))
				where v != null && !v.IsTemplate && !(v is ViewSheet)
				orderby v.ViewType.ToString(), v.Name
				select v).ToList())
			{
				try
				{
					long num2 = item3.Id.HRlnAakAwKx();
					if (num2 == num || item3.ViewType == ViewType.ProjectBrowser || item3.ViewType == ViewType.SystemBrowser || item3.ViewType == ViewType.Internal || item3.ViewType == ViewType.Undefined || item3.ViewType == ViewType.DrawingSheet)
					{
						continue;
					}
					bool flag = false;
					try
					{
						ICollection<ElementId> dependentViewIds = item3.GetDependentViewIds();
						if (dependentViewIds != null && dependentViewIds.Any((ElementId d) => Tw1T71o6HXK.Contains(d.HRlnAakAwKx())))
						{
							flag = true;
						}
					}
					catch
					{
					}
					if (!Tw1T71o6HXK.Contains(num2) && !flag)
					{
						EYHIewsE0U(hashSet_0, item3.Id, item3.Name, $"Khung nhìn ({item3.ViewType}) chưa được đặt lên bất kỳ Sheet nào", item3.ViewType.ToString(), "Views", "Views & Sheets", bool_4: false, 10);
					}
				}
				catch
				{
				}
			}
			foreach (ViewSheet item4 in (from ViewSheet s in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ViewSheet))
				orderby s.SheetNumber
				select s).ToList())
			{
				long num3 = item4.Id.HRlnAakAwKx();
				if (num3 != num && !hashSet.Contains(num3))
				{
					EYHIewsE0U(hashSet_0, item4.Id, item4.SheetNumber + " - " + item4.Name, "Tờ bản vẽ (Sheet) trống — không chứa Viewport hay Bảng thống kê nào", "ViewSheet", "Views", "Views & Sheets", bool_4: false, 10);
				}
			}
		}
		catch
		{
		}
	}

	private void XkiITNu9ML(HashSet<long> hashSet_0)
	{
		try
		{
			HashSet<long> hashSet = new HashSet<long>();
			foreach (ImportInstance item2 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ImportInstance)).Cast<ImportInstance>().ToList())
			{
				try
				{
					ElementId typeId = item2.GetTypeId();
					if (typeId != null && typeId != ElementId.InvalidElementId)
					{
						hashSet.Add(typeId.HRlnAakAwKx());
					}
					if (item2.IsLinked)
					{
						continue;
					}
					Category category = item2.Category;
					object obj;
					if (category != null)
					{
						obj = category.Name;
						if (obj != null)
						{
							goto IL_0088;
						}
					}
					else
					{
						obj = null;
					}
					obj = item2.Name ?? "Imported CAD";
					goto IL_0088;
					IL_0088:
					string string_ = (string)obj;
					EYHIewsE0U(hashSet_0, item2.Id, string_, "Bản vẽ AutoCAD được Import trực tiếp (Gây nặng file Revit)", "ImportInstance", "CadAndRooms", "CAD, RefPlanes & Rooms", bool_4: false, 10);
				}
				catch
				{
				}
			}
			foreach (CADLinkType item3 in (from CADLinkType c in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(CADLinkType))
				orderby c.Name
				select c).ToList())
			{
				long item = item3.Id.HRlnAakAwKx();
				if (!hashSet.Contains(item))
				{
					EYHIewsE0U(hashSet_0, item3.Id, item3.Name, "Liên kết CAD (CADLinkType) không còn bản thể nào trong mô hình", "CADLinkType", "CadAndRooms", "CAD, RefPlanes & Rooms", bool_4: true, 20);
				}
			}
			foreach (ReferencePlane item4 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList())
			{
				try
				{
					if (string.IsNullOrWhiteSpace(item4.Name) || string.Equals(item4.Name, "Reference Plane", StringComparison.OrdinalIgnoreCase))
					{
						EYHIewsE0U(hashSet_0, item4.Id, $"Reference Plane #{item4.Id.HRlnAakAwKx()}", "Mặt phẳng tham chiếu (Reference Plane) nháp chưa đặt tên", "ReferencePlane", "CadAndRooms", "CAD, RefPlanes & Rooms", bool_4: false, 10);
					}
				}
				catch
				{
				}
			}
			foreach (SpatialElement item5 in new FilteredElementCollector(iA3IOdCRc0).OfClass(typeof(SpatialElement)).Cast<SpatialElement>().ToList())
			{
				try
				{
					bool flag2;
					bool flag = !(flag2 = item5.Location == null) && item5.Area <= 1E-06;
					if (flag2 | flag)
					{
						string text = ((!flag2) ? "Không khép kín / Trùng lặp (Not Enclosed)" : "Chưa đặt vào mặt bằng (Not Placed)");
						EYHIewsE0U(hashSet_0, item5.Id, item5.Name + " (" + item5.Number + ")", "Phòng/Khu vực lỗi: " + text, item5.GetType().Name, "CadAndRooms", "CAD, RefPlanes & Rooms", bool_4: false, 10);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void egUI3N8P4u(bool bool_4)
	{
		smkIE4bpE1 = true;
		try
		{
			foreach (v1l883T7TbokNhn6I4oc kceT7qOX9YY in notIaWSky5)
			{
				if (!kceT7qOX9YY.IsSectionHeader)
				{
					List<N3eluBT7BJLF1fN5XC9e> list = nrNIq86Nyc.Where((N3eluBT7BJLF1fN5XC9e x) => x.CategoryKey == kceT7qOX9YY.Key).ToList();
					kceT7qOX9YY.Count = list.Count;
					int num = Enumerable.Count(list, (N3eluBT7BJLF1fN5XC9e x) => x.IsChecked);
					kceT7qOX9YY.CheckedCount = num;
					if (bool_4)
					{
						kceT7qOX9YY.IsChecked = num > 0;
					}
				}
			}
		}
		finally
		{
			smkIE4bpE1 = false;
		}
	}

	private void BExIZkd7xw()
	{
		string yk8T7E8xQMw = (((System.Windows.Controls.TextBox)TxtSearch).Text ?? string.Empty).Trim();
		List<v1l883T7TbokNhn6I4oc> list = notIaWSky5.Where((v1l883T7TbokNhn6I4oc c) => !c.IsSectionHeader && c.IsChecked).ToList();
		HashSet<string> hVJT7K2lKgH = new HashSet<string>(list.Select((v1l883T7TbokNhn6I4oc c) => c.Key));
		IEnumerable<N3eluBT7BJLF1fN5XC9e> enumerable = nrNIq86Nyc.Where((N3eluBT7BJLF1fN5XC9e x) => hVJT7K2lKgH.Contains(x.CategoryKey));
		if (!string.IsNullOrEmpty(yk8T7E8xQMw))
		{
			enumerable = enumerable.Where((N3eluBT7BJLF1fN5XC9e x) =>
			{
				if ((x.Name != null && x.Name.IndexOf(yk8T7E8xQMw, StringComparison.OrdinalIgnoreCase) >= 0) || (x.DetailInfo != null && x.DetailInfo.IndexOf(yk8T7E8xQMw, StringComparison.OrdinalIgnoreCase) >= 0) || (x.ElementType != null && x.ElementType.IndexOf(yk8T7E8xQMw, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					return true;
				}
				return x.ElementIdText != null && x.ElementIdText.IndexOf(yk8T7E8xQMw, StringComparison.OrdinalIgnoreCase) >= 0;
			});
		}
		XGeIghNKW9.Clear();
		foreach (N3eluBT7BJLF1fN5XC9e item in enumerable)
		{
			XGeIghNKW9.Add(item);
		}
		if (list.Count != 0)
		{
			if (list.Count != 1)
			{
				TxtGridHeader.Text = $"DANH SÁCH ĐỐI TƯỢNG ĐANG CHỌN — {list.Count} HẠNG MỤC ({XGeIghNKW9.Count})";
			}
			else
			{
				TxtGridHeader.Text = $"DANH SÁCH ĐỐI TƯỢNG — {list[0].Title.ToUpperInvariant()} ({XGeIghNKW9.Count})";
			}
		}
		else
		{
			TxtGridHeader.Text = "DANH SÁCH ĐỐI TƯỢNG — CHƯA CHỌN HẠNG MỤC NÀO (0)";
		}
	}

	private void wuwIPqhMp7()
	{
		int count = nrNIq86Nyc.Count;
		int value = Enumerable.Count(nrNIq86Nyc, (N3eluBT7BJLF1fN5XC9e x) => x.IsChecked);
		TxtTotalFound.Text = count.ToString();
		TxtSelectedCount.Text = value.ToString();
		if (count != 0)
		{
			((StatusFooter)FooterStatus).StatusText = $"Sẵn sàng — Phát hiện {count} đối tượng (Đang chọn xoá {value} đối tượng)";
			((StatusFooter)FooterStatus).StatusType = StatusLevel.Info;
		}
		else
		{
			((StatusFooter)FooterStatus).StatusText = "Mô hình sạch — Không phát hiện đối tượng rác cần dọn dẹp";
			((StatusFooter)FooterStatus).StatusType = StatusLevel.Success;
		}
	}

	private void sUWIRw9Qbp(object sender, RoutedEventArgs e)
	{
		if (!smkIE4bpE1 && sender is CheckBox { DataContext: v1l883T7TbokNhn6I4oc { IsSectionHeader: false } dataContext } checkBox)
		{
			QUxIDNLQPN(dataContext, checkBox.IsChecked == true);
			e.Handled = true;
		}
	}

	private void Lw0IJqb75d(object sender, MouseButtonEventArgs e)
	{
		if (!xjCIKgjwRa && !smkIE4bpE1)
		{
			object originalSource = e.OriginalSource;
			DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
			if ((val == null || ASaIbe3a1r<CheckBox>(val) == null) && sender is FrameworkElement { DataContext: v1l883T7TbokNhn6I4oc { IsSectionHeader: false } dataContext })
			{
				bool bool_ = (dataContext.IsChecked = !dataContext.IsChecked);
				QUxIDNLQPN(dataContext, bool_);
				e.Handled = true;
			}
		}
	}

	private void QUxIDNLQPN(v1l883T7TbokNhn6I4oc v1l883T7TbokNhn6I4oc_0, bool bool_4)
	{
		foreach (N3eluBT7BJLF1fN5XC9e item in nrNIq86Nyc.Where((N3eluBT7BJLF1fN5XC9e x) => x.CategoryKey == v1l883T7TbokNhn6I4oc_0.Key))
		{
			item.IsChecked = bool_4;
		}
		egUI3N8P4u(bool_4: false);
		BExIZkd7xw();
		wuwIPqhMp7();
	}

	private static T ASaIbe3a1r<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject val = dependencyObject_0;
		while (val != null)
		{
			T val2 = (T)(object)((val is T) ? val : null);
			if (val2 == null)
			{
				val = VisualTreeHelper.GetParent(val);
				continue;
			}
			return val2;
		}
		return default;
	}

	private void ksvIBSY4PN(object sender, MouseButtonEventArgs e)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (xjCIKgjwRa || smkIE4bpE1 || !(sender is CheckBox { DataContext: N3eluBT7BJLF1fN5XC9e dataContext }))
		{
			return;
		}
		if ((Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4 && DwPI4YOBX4 != null)
		{
			int num = XGeIghNKW9.IndexOf(DwPI4YOBX4);
			int num2 = XGeIghNKW9.IndexOf(dataContext);
			if (num >= 0 && num2 >= 0)
			{
				bool isChecked = !dataContext.IsChecked;
				int num3 = Math.Min(num, num2);
				int num4 = Math.Max(num, num2);
				((MultiSelector)ElementDataGrid).SelectedItems.Clear();
				for (int i = num3; i <= num4; i++)
				{
					XGeIghNKW9[i].IsChecked = isChecked;
					((MultiSelector)ElementDataGrid).SelectedItems.Add(XGeIghNKW9[i]);
				}
				egUI3N8P4u(bool_4: false);
				wuwIPqhMp7();
				e.Handled = true;
				return;
			}
		}
		if (((MultiSelector)ElementDataGrid).SelectedItems == null || ((MultiSelector)ElementDataGrid).SelectedItems.Count <= 1 || !((MultiSelector)ElementDataGrid).SelectedItems.Contains(dataContext))
		{
			DwPI4YOBX4 = dataContext;
			return;
		}
		bool isChecked2 = !dataContext.IsChecked;
		foreach (object selectedItem in ((MultiSelector)ElementDataGrid).SelectedItems)
		{
			if (selectedItem is N3eluBT7BJLF1fN5XC9e n3eluBT7BJLF1fN5XC9e)
			{
				n3eluBT7BJLF1fN5XC9e.IsChecked = isChecked2;
			}
		}
		DwPI4YOBX4 = dataContext;
		egUI3N8P4u(bool_4: false);
		wuwIPqhMp7();
		e.Handled = true;
	}

	private void CGCIG5JJTO(object sender, RoutedEventArgs e)
	{
		if (!smkIE4bpE1)
		{
			if (sender is CheckBox { DataContext: N3eluBT7BJLF1fN5XC9e dataContext })
			{
				DwPI4YOBX4 = dataContext;
			}
			egUI3N8P4u(bool_4: false);
			wuwIPqhMp7();
		}
	}

	private void CFEIhS7Z9k(object sender, KeyEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (xjCIKgjwRa || (int)e.Key != 18 || ((MultiSelector)ElementDataGrid).SelectedItems == null || ((MultiSelector)ElementDataGrid).SelectedItems.Count <= 0)
		{
			return;
		}
		List<N3eluBT7BJLF1fN5XC9e> list = ((MultiSelector)ElementDataGrid).SelectedItems.OfType<N3eluBT7BJLF1fN5XC9e>().ToList();
		if (list.Count <= 0)
		{
			return;
		}
		bool isChecked = list.Any((N3eluBT7BJLF1fN5XC9e x) => !x.IsChecked);
		foreach (N3eluBT7BJLF1fN5XC9e item in list)
		{
			item.IsChecked = isChecked;
		}
		egUI3N8P4u(bool_4: false);
		wuwIPqhMp7();
		e.Handled = true;
	}

	private void DuyIwmow43(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (N3eluBT7BJLF1fN5XC9e item in XGeIghNKW9)
		{
			item.IsChecked = valueOrDefault;
		}
		egUI3N8P4u(bool_4: false);
		wuwIPqhMp7();
	}

	private void NBCIQrMKeX(object sender, TextChangedEventArgs e)
	{
		BExIZkd7xw();
	}

	private void ztKI67mQU3(object sender, RoutedEventArgs e)
	{
		smkIE4bpE1 = true;
		try
		{
			foreach (v1l883T7TbokNhn6I4oc item in notIaWSky5)
			{
				if (!item.IsSectionHeader)
				{
					item.IsChecked = item.IsSafeTier;
				}
			}
			foreach (N3eluBT7BJLF1fN5XC9e item2 in nrNIq86Nyc)
			{
				item2.IsChecked = item2.IsSafeTier;
			}
		}
		finally
		{
			smkIE4bpE1 = false;
		}
		egUI3N8P4u(bool_4: false);
		BExIZkd7xw();
		wuwIPqhMp7();
	}

	private void DabIrlWKYh(object sender, RoutedEventArgs e)
	{
		smkIE4bpE1 = true;
		try
		{
			foreach (v1l883T7TbokNhn6I4oc item in notIaWSky5)
			{
				if (!item.IsSectionHeader)
				{
					item.IsChecked = true;
				}
			}
			foreach (N3eluBT7BJLF1fN5XC9e item2 in nrNIq86Nyc)
			{
				item2.IsChecked = true;
			}
		}
		finally
		{
			smkIE4bpE1 = false;
		}
		egUI3N8P4u(bool_4: false);
		BExIZkd7xw();
		wuwIPqhMp7();
	}

	private void qaAIXqHdD8(object sender, RoutedEventArgs e)
	{
		smkIE4bpE1 = true;
		try
		{
			foreach (v1l883T7TbokNhn6I4oc item in notIaWSky5)
			{
				if (!item.IsSectionHeader)
				{
					item.IsChecked = false;
				}
			}
			foreach (N3eluBT7BJLF1fN5XC9e item2 in nrNIq86Nyc)
			{
				item2.IsChecked = false;
			}
		}
		finally
		{
			smkIE4bpE1 = false;
		}
		egUI3N8P4u(bool_4: false);
		BExIZkd7xw();
		wuwIPqhMp7();
	}

	private async void mTWI05Inj6(object sender, RoutedEventArgs e)
	{
		await yp8ICfWGIE();
	}

	private void nAOI2jb7qR(object sender, MouseButtonEventArgs e)
	{
		eP4IIK922I();
	}

	private void J7lIfHmBfM(object sender, RoutedEventArgs e)
	{
		eP4IIK922I();
	}

	private void eP4IIK922I()
	{
		try
		{
			if (!(((Selector)ElementDataGrid).SelectedItem is N3eluBT7BJLF1fN5XC9e n3eluBT7BJLF1fN5XC9e))
			{
				((StatusFooter)FooterStatus).StatusText = "Vui lòng chọn một dòng trong bảng để kiểm tra trên Revit";
				((StatusFooter)FooterStatus).StatusType = StatusLevel.Warning;
				return;
			}
			Element element = iA3IOdCRc0.GetElement(n3eluBT7BJLF1fN5XC9e.Id);
			if (element != null)
			{
				yeZI770CPW.Selection.SetElementIds(new List<ElementId> { element.Id });
				if (element is ImportInstance || element is ReferencePlane || element is SpatialElement)
				{
					try
					{
						yeZI770CPW.ShowElements(element.Id);
					}
					catch
					{
					}
				}
				((StatusFooter)FooterStatus).StatusText = $"Đã chọn đối tượng '{n3eluBT7BJLF1fN5XC9e.Name}' (ID: {n3eluBT7BJLF1fN5XC9e.IdValue}) trong mô hình Revit";
				((StatusFooter)FooterStatus).StatusType = StatusLevel.Info;
			}
			else
			{
				((StatusFooter)FooterStatus).StatusText = "Đối tượng không còn tồn tại trong mô hình";
				((StatusFooter)FooterStatus).StatusType = StatusLevel.Warning;
			}
		}
		catch (Exception ex)
		{
			((StatusFooter)FooterStatus).StatusText = "Không thể hiển thị đối tượng này trực tiếp trên màn hình: " + ex.Message;
			((StatusFooter)FooterStatus).StatusType = StatusLevel.Warning;
		}
	}

	private async void EDTIy2iraV(object sender, RoutedEventArgs e)
	{
		if (xjCIKgjwRa)
		{
			return;
		}
		List<N3eluBT7BJLF1fN5XC9e> itemsToDelete = (from x in nrNIq86Nyc
			where x.IsChecked
			orderby x.DeletePriority
			select x).ToList();
		if (itemsToDelete.Count == 0)
		{
			MessageBox.Show("Vui lòng tích chọn ít nhất một đối tượng cần xoá.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		int num = Enumerable.Count(itemsToDelete, (N3eluBT7BJLF1fN5XC9e x) => !x.IsSafeTier);
		string text = $"Bạn có chắc chắn muốn xoá {itemsToDelete.Count} đối tượng đã chọn?";
		if (num > 0)
		{
			text += $"\n\nLưu ý: Có {num} đối tượng thuộc Nhóm 2 (Dọn sâu: Views, Sheets, CAD, Parameters rỗng).";
		}
		if (MessageBox.Show(text, "Xác nhận dọn rác mô hình", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		bool multiPass = ((System.Windows.Controls.Primitives.ToggleButton)ChkMultiPass).IsChecked == true;
		HashSet<string> TRwT7Ff1aKW = new HashSet<string>(from x in itemsToDelete
			where x.IsSafeTier
			select x.CategoryKey);
		try
		{
			wmtILIyut3(bool_4: true, $"Đang xoá {itemsToDelete.Count} đối tượng...");
			await Dispatcher.Yield((DispatcherPriority)4);
			int totalDeleted = 0;
			int totalSkipped = 0;
			int passCount = 1;
			using (TransactionGroup tg = new TransactionGroup(iA3IOdCRc0, "HT - Don rac mo hinh (Purge Unused)"))
			{
				tg.Start();
				(int, int) tuple = y69ISvn1aO(itemsToDelete);
				int item = tuple.Item1;
				int item2 = tuple.Item2;
				totalDeleted += item;
				totalSkipped += item2;
				if (multiPass && item > 0 && TRwT7Ff1aKW.Count > 0)
				{
					for (int pass = 2; pass <= 3; pass++)
					{
						wmtILIyut3(bool_4: true, $"Đang quét đệ quy vòng {pass} (Multi-pass)...");
						await Dispatcher.Yield((DispatcherPriority)4);
						nrNIq86Nyc.Clear();
						HashSet<long> hashSet_ = new HashSet<long>();
						HashSet<long> hashSet_2 = Mr4IiHZ6af();
						if (TRwT7Ff1aKW.Contains("ParamsOrphan"))
						{
							eWnIlKTdPD(hashSet_);
						}
						if (TRwT7Ff1aKW.Contains("Families"))
						{
							XFuIxPPMRy(hashSet_, hashSet_2);
						}
						if (TRwT7Ff1aKW.Contains("Rebar"))
						{
							vkKImFtbi6(hashSet_, hashSet_2);
						}
						if (TRwT7Ff1aKW.Contains("Templates"))
						{
							bQFIjLfxk0(hashSet_);
						}
						if (TRwT7Ff1aKW.Contains("Styles"))
						{
							fqFINNFUVD(hashSet_, hashSet_2);
						}
						List<N3eluBT7BJLF1fN5XC9e> list = (from x in nrNIq86Nyc
							where x.IsSafeTier && TRwT7Ff1aKW.Contains(x.CategoryKey)
							orderby x.DeletePriority
							select x).ToList();
						if (list.Count == 0)
						{
							break;
						}
						int item3 = y69ISvn1aO(list).Item1;
						if (item3 == 0)
						{
							break;
						}
						totalDeleted += item3;
						passCount = pass;
					}
				}
				tg.Assimilate();
			}
			await yp8ICfWGIE();
			string text2 = ((passCount <= 1) ? $"Hoàn tất dọn rác — Đã xoá thành công {totalDeleted} đối tượng" : $"Hoàn tất dọn rác ({passCount} vòng Multi-pass) — Đã xoá thành công {totalDeleted} đối tượng");
			if (totalSkipped > 0)
			{
				text2 += $" (Bỏ qua {totalSkipped} đối tượng hệ thống bị khoá)";
			}
			((StatusFooter)FooterStatus).StatusText = text2;
			((StatusFooter)FooterStatus).StatusType = StatusLevel.Success;
		}
		catch (Exception ex)
		{
			wmtILIyut3(bool_4: false, "Lỗi khi xoá đối tượng: " + ex.Message, StatusLevel.Error);
		}
	}

	private (int, int) y69ISvn1aO(List<N3eluBT7BJLF1fN5XC9e> list_1)
	{
		int num = 0;
		int num2 = 0;
		foreach (IGrouping<int, N3eluBT7BJLF1fN5XC9e> item in from x in list_1
			group x by x.DeletePriority into g
			orderby g.Key
			select g)
		{
			List<ElementId> list = new List<ElementId>();
			foreach (N3eluBT7BJLF1fN5XC9e item2 in item)
			{
				if (item2.Id != null && item2.Id != ElementId.InvalidElementId && iA3IOdCRc0.GetElement(item2.Id) != null)
				{
					list.Add(item2.Id);
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			bool flag = false;
			using (Transaction transaction = new Transaction(iA3IOdCRc0, "Purge Batch"))
			{
				h4bIWDJiId(transaction);
				transaction.Start();
				try
				{
					iA3IOdCRc0.Delete(list);
					if (transaction.Commit() == TransactionStatus.Committed)
					{
						num += list.Count;
						flag = true;
					}
				}
				catch
				{
					if (transaction.HasStarted())
					{
						transaction.RollBack();
					}
				}
			}
			if (flag)
			{
				continue;
			}
			foreach (ElementId item3 in list)
			{
				if (iA3IOdCRc0.GetElement(item3) == null)
				{
					continue;
				}
				using Transaction transaction2 = new Transaction(iA3IOdCRc0, "Purge Single");
				h4bIWDJiId(transaction2);
				transaction2.Start();
				try
				{
					iA3IOdCRc0.Delete(item3);
					if (transaction2.Commit() != TransactionStatus.Committed)
					{
						num2++;
					}
					else
					{
						num++;
					}
				}
				catch
				{
					if (transaction2.HasStarted())
					{
						transaction2.RollBack();
					}
					num2++;
				}
			}
		}
		return (num, num2);
	}

	private static void h4bIWDJiId(Transaction transaction_0)
	{
		try
		{
			FailureHandlingOptions failureHandlingOptions = transaction_0.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new Np0qVlT7yHfrvpYnDQBe());
			failureHandlingOptions.SetClearAfterRollback(bFlag: true);
			failureHandlingOptions.SetDelayedMiniWarnings(bFlag: false);
			transaction_0.SetFailureHandlingOptions(failureHandlingOptions);
		}
		catch
		{
		}
	}

	private void XiLI8eL6gc(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private async void aP8I5kMnaB(object sender, RoutedEventArgs e)
	{
		await yp8ICfWGIE();
	}

	internal static bool mvpKZRh14w0TFvRUwjYY()
	{
		return lZJkZch1EUlTFQ8f49XQ == null;
	}
}
