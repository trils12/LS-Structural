#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.ElementNumbering;

using Parameter = Autodesk.Revit.DB.Parameter;
using Selection = Autodesk.Revit.UI.Selection.Selection;

public partial class ElementNumberingWindow : BaseWindow, IComponentConnector
{
	public class md9B83ToKaqDc9YABolJ
	{
		[CompilerGenerated]
		private string q6qToE7TEUD = string.Empty;

		[CompilerGenerated]
		private ElementId eDpTo4RGNwv = ElementId.InvalidElementId;

		[CompilerGenerated]
		private double Tm9Too23Bbv;

		[CompilerGenerated]
		private double vSjTokLfsA0;

		[CompilerGenerated]
		private double IZ8ToAuALrh;

		private static object YMRoOGr6iSJ607HKop1C;

		public string NumberValue
		{
			[CompilerGenerated]
			get
			{
				return q6qToE7TEUD;
			}
			[CompilerGenerated]
			set
			{
				q6qToE7TEUD = value;
			}
		}

		public ElementId TypeId
		{
			[CompilerGenerated]
			get
			{
				return eDpTo4RGNwv;
			}
			[CompilerGenerated]
			set
			{
				eDpTo4RGNwv = value;
			}
		}

		public double BaseLength
		{
			[CompilerGenerated]
			get
			{
				return Tm9Too23Bbv;
			}
			[CompilerGenerated]
			set
			{
				Tm9Too23Bbv = value;
			}
		}

		public double CutLength
		{
			[CompilerGenerated]
			get
			{
				return vSjTokLfsA0;
			}
			[CompilerGenerated]
			set
			{
				vSjTokLfsA0 = value;
			}
		}

		public double Volume
		{
			[CompilerGenerated]
			get
			{
				return IZ8ToAuALrh;
			}
			[CompilerGenerated]
			set
			{
				IZ8ToAuALrh = value;
			}
		}

		internal static bool q91sjPr6efkDqfOwL4NT()
		{
			return YMRoOGr6iSJ607HKop1C == null;
		}
	}

	public class vrWQv2ToFCqIirPt5bJ4
	{
		[CompilerGenerated]
		private string MdSToYK52Nh = string.Empty;

		[CompilerGenerated]
		private Category? N8ZTodPKuAV;

		[CompilerGenerated]
		private BuiltInCategory oo4TopUXufj;

		internal static object lWuGqWr6MKpuI1DZVOWd;

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return MdSToYK52Nh;
			}
			[CompilerGenerated]
			set
			{
				MdSToYK52Nh = value;
			}
		}

		public Category? Category
		{
			[CompilerGenerated]
			get
			{
				return N8ZTodPKuAV;
			}
			[CompilerGenerated]
			set
			{
				N8ZTodPKuAV = value;
			}
		}

		public BuiltInCategory BuiltInCategory
		{
			[CompilerGenerated]
			get
			{
				return oo4TopUXufj;
			}
			[CompilerGenerated]
			set
			{
				oo4TopUXufj = value;
			}
		}

		internal static bool wHc9X0r69yD21kPaNNYh()
		{
			return lWuGqWr6MKpuI1DZVOWd == null;
		}
	}

	public class JHdAQUTotIbCRKZuE5L7
	{
		[CompilerGenerated]
		private int P0rTozwZbvn;

		[CompilerGenerated]
		private List<ElementId> YVBTkVsRHlt = new List<ElementId>();

		[CompilerGenerated]
		private string kViTknapNUV = string.Empty;

		[CompilerGenerated]
		private string AubTksZhWUO = string.Empty;

		internal static object J3K8Ztr6m0iwxQqnEB7L;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return P0rTozwZbvn;
			}
			[CompilerGenerated]
			set
			{
				P0rTozwZbvn = value;
			}
		}

		public List<ElementId> Ids
		{
			[CompilerGenerated]
			get
			{
				return YVBTkVsRHlt;
			}
			[CompilerGenerated]
			set
			{
				YVBTkVsRHlt = value;
			}
		}

		public int Quantity => Ids.Count;

		public string TypeName
		{
			[CompilerGenerated]
			get
			{
				return kViTknapNUV;
			}
			[CompilerGenerated]
			set
			{
				kViTknapNUV = value;
			}
		}

		public string PreviewValue
		{
			[CompilerGenerated]
			get
			{
				return AubTksZhWUO;
			}
			[CompilerGenerated]
			set
			{
				AubTksZhWUO = value;
			}
		}

		internal static bool Bdjc1Qr6jjuUVGhajHTE()
		{
			return J3K8Ztr6m0iwxQqnEB7L == null;
		}
	}

	public class i0nNjGTkHFIqs9vKjAJ5
	{
		[CompilerGenerated]
		private string qxRTkUfdvWc = string.Empty;

		[CompilerGenerated]
		private string qEUTkLGjZML = string.Empty;

		[CompilerGenerated]
		private List<Element> RnTTkCCHC56 = new List<Element>();

		internal static object kH5OrXr6ceEbtH3vJIpR;

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return qxRTkUfdvWc;
			}
			[CompilerGenerated]
			set
			{
				qxRTkUfdvWc = value;
			}
		}

		public string FamilyName
		{
			[CompilerGenerated]
			get
			{
				return qEUTkLGjZML;
			}
			[CompilerGenerated]
			set
			{
				qEUTkLGjZML = value;
			}
		}

		public List<Element> Instances
		{
			[CompilerGenerated]
			get
			{
				return RnTTkCCHC56;
			}
			[CompilerGenerated]
			set
			{
				RnTTkCCHC56 = value;
			}
		}

		internal static bool FetNier6TnaIKqwvGeG8()
		{
			return kH5OrXr6ceEbtH3vJIpR == null;
		}
	}

	public class qZEWbbTki39yB2Ya8Pbb : ISelectionFilter
	{
		private readonly BuiltInCategory s7fTkeYVWuT;

		private static object MjDVKJr6Z61fsrqxeFjP;

		public qZEWbbTki39yB2Ya8Pbb(BuiltInCategory builtInCategory_1)
		{
			s7fTkeYVWuT = builtInCategory_1;
		}

		public bool AllowElement(Element element_0)
		{
			return element_0?.Category?.Id.bqynAg4Pog4() == (int?)s7fTkeYVWuT;
		}

		public bool AllowReference(Autodesk.Revit.DB.Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool EcrXFir6PmUPh0sFM6Cx()
		{
			return MjDVKJr6Z61fsrqxeFjP == null;
		}
	}

	private readonly UIApplication JflFlf5pwb;

	private readonly UIDocument s8cFM4XJcx;

	private readonly Document l7GF9sE26n;

	private readonly ElementNumberingHandler iA8FxdyOu6;

	private readonly ExternalEvent o8LFmCiQns;

	private ObservableCollection<vrWQv2ToFCqIirPt5bJ4> dXvFjrwoCn;

	private ObservableCollection<JHdAQUTotIbCRKZuE5L7> csaFNark18;

	private ObservableCollection<i0nNjGTkHFIqs9vKjAJ5> SA8FcP3ah7;

	private List<Element> Ww0FTFfSBn;

	private List<Element> ImFF3p0wVg;

	private Dictionary<Element, string> HSrFZSdwQf;

	private bool TnXFPMCigJ;

	private static object GNGJqkhgncFYBwBYWklx;

	public ElementNumberingWindow(UIApplication uiapplication_1, ElementNumberingHandler elementNumberingHandler_1, ExternalEvent externalEvent_1)
	{
		InitializeComponent();
		JflFlf5pwb = uiapplication_1;
		s8cFM4XJcx = uiapplication_1.ActiveUIDocument;
		l7GF9sE26n = s8cFM4XJcx.Document;
		iA8FxdyOu6 = elementNumberingHandler_1;
		o8LFmCiQns = externalEvent_1;
		dXvFjrwoCn = new ObservableCollection<vrWQv2ToFCqIirPt5bJ4>();
		csaFNark18 = new ObservableCollection<JHdAQUTotIbCRKZuE5L7>();
		SA8FcP3ah7 = new ObservableCollection<i0nNjGTkHFIqs9vKjAJ5>();
		Ww0FTFfSBn = new List<Element>();
		ImFF3p0wVg = new List<Element>();
		HSrFZSdwQf = new Dictionary<Element, string>();
		((ItemsControl)PreviewDataGrid).ItemsSource = csaFNark18;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			GoJAS4bbOH();
			LoadSavedSettings();
		};
		Closing += (object? sender, CancelEventArgs e) =>
		{
			SaveCurrentSettings();
		};
	}

	private void GoJAS4bbOH()
	{
		Categories categories = l7GF9sE26n.Settings.Categories;
		List<Category> list = new List<Category>();
		foreach (Category item in categories)
		{
			try
			{
				if (item.CategoryType == CategoryType.Model && item.AllowsBoundParameters && new FilteredElementCollector(l7GF9sE26n).OfCategoryId(item.Id).WhereElementIsNotElementType().ToElementIds()
					.Count > 0)
				{
					list.Add(item);
				}
			}
			catch
			{
			}
		}
		foreach (Category item2 in list.OrderBy((Category c) => c.Name))
		{
			try
			{
				BuiltInCategory builtInCategory = (BuiltInCategory)item2.Id.bqynAg4Pog4();
				dXvFjrwoCn.Add(new vrWQv2ToFCqIirPt5bJ4
				{
					DisplayName = item2.Name,
					Category = item2,
					BuiltInCategory = builtInCategory
				});
			}
			catch
			{
			}
		}
		((ItemsControl)CategoryListBox).ItemsSource = dXvFjrwoCn;
		if (dXvFjrwoCn.Count > 0)
		{
			((Selector)CategoryListBox).SelectedIndex = 0;
		}
	}

	private void ykLAWVWGHJ(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)CategoryListBox).SelectedItem is vrWQv2ToFCqIirPt5bJ4 vrWQv2ToFCqIirPt5bJ5)
		{
			if (vrWQv2ToFCqIirPt5bJ5.BuiltInCategory != BuiltInCategory.OST_StructuralFraming)
			{
				((UIElement)BeamDirectionGroupBox).Visibility = System.Windows.Visibility.Collapsed;
			}
			else
			{
				((UIElement)BeamDirectionGroupBox).Visibility = System.Windows.Visibility.Visible;
			}
			if (vrWQv2ToFCqIirPt5bJ5.BuiltInCategory != BuiltInCategory.OST_StructuralFoundation)
			{
				((UIElement)FoundationTypeFilterPanel).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)CompareTypeCheckBox).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)CompareTopAreaCheckBox).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)CompareThicknessCheckBox).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)CompareBaseLengthCheckBox).Visibility = System.Windows.Visibility.Visible;
				((UIElement)CompareCutLengthCheckBox).Visibility = System.Windows.Visibility.Visible;
			}
			else
			{
				((UIElement)FoundationTypeFilterPanel).Visibility = System.Windows.Visibility.Visible;
				((UIElement)CompareTypeCheckBox).Visibility = System.Windows.Visibility.Visible;
				((UIElement)CompareTopAreaCheckBox).Visibility = System.Windows.Visibility.Visible;
				((UIElement)CompareThicknessCheckBox).Visibility = System.Windows.Visibility.Visible;
				((UIElement)CompareBaseLengthCheckBox).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)CompareCutLengthCheckBox).Visibility = System.Windows.Visibility.Collapsed;
			}
			woEA8ZWLT8(vrWQv2ToFCqIirPt5bJ5);
			Ww0FTFfSBn.Clear();
			ImFF3p0wVg.Clear();
			SA8FcP3ah7.Clear();
			((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked = false;
			((UIElement)NestedFamilyComboBox).IsEnabled = false;
			xYuAEVCREE();
		}
	}

	private void woEA8ZWLT8(vrWQv2ToFCqIirPt5bJ4 vrWQv2ToFCqIirPt5bJ4_0)
	{
		((ItemsControl)ParameterComboBox).Items.Clear();
		try
		{
			IList<Element> list = new FilteredElementCollector(l7GF9sE26n).OfCategory(vrWQv2ToFCqIirPt5bJ4_0.BuiltInCategory).WhereElementIsNotElementType().ToElements();
			if (list.Count <= 0)
			{
				return;
			}
			Element element = list.First();
			List<string> list2 = new List<string>();
			foreach (Parameter parameter in element.Parameters)
			{
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
				{
					list2.Add(parameter.Definition.Name);
				}
			}
			list2.Sort();
			foreach (string item in list2)
			{
				((ItemsControl)ParameterComboBox).Items.Add(item);
			}
			if (((ItemsControl)ParameterComboBox).Items.Count > 0)
			{
				((Selector)ParameterComboBox).SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void ytMA5tMimB(object sender, TextChangedEventArgs e)
	{
		if (IsLoaded)
		{
			xYuAEVCREE();
		}
	}

	private void x1XAuLCEpf(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			xYuAEVCREE();
		}
	}

	private void MFYA1LigPG(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			xYuAEVCREE();
		}
	}

	private void FYrA7awAqZ(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded)
		{
			xYuAEVCREE();
		}
	}

	private void pL6AOQdVuF(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			xYuAEVCREE();
		}
	}

	private void uG0Aqh9mfb(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)UseBeamDirectionCheckBox).IsChecked == true)
			{
				((UIElement)BeamDirectionOptionsPanel).IsEnabled = true;
			}
			else
			{
				((UIElement)BeamDirectionOptionsPanel).IsEnabled = false;
			}
			xYuAEVCREE();
		}
	}

	private void beCAgNWo7w(object sender, RoutedEventArgs e)
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked == true)
		{
			if (Ww0FTFfSBn.Count <= 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectBeforeNested);
				((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked = false;
				return;
			}
			QvlAYWLpu9();
			if (SA8FcP3ah7.Count <= 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoNestedFamily);
				((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked = false;
			}
			else
			{
				((UIElement)NestedFamilyComboBox).IsEnabled = true;
			}
		}
		else
		{
			((UIElement)NestedFamilyComboBox).IsEnabled = false;
			ImFF3p0wVg.Clear();
			SA8FcP3ah7.Clear();
			if (((Selector)CategoryListBox).SelectedItem is vrWQv2ToFCqIirPt5bJ4 vrWQv2ToFCqIirPt5bJ4_)
			{
				woEA8ZWLT8(vrWQv2ToFCqIirPt5bJ4_);
			}
			xYuAEVCREE();
		}
	}

	private void XthAa3mq7o(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked == true && ((Selector)NestedFamilyComboBox).SelectedItem != null)
			{
				hHsAd1nPoS();
			}
			xYuAEVCREE();
		}
	}

	private void GQBAKTsRax(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!(((Selector)CategoryListBox).SelectedItem is vrWQv2ToFCqIirPt5bJ4 vrWQv2ToFCqIirPt5bJ5))
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectCategoryFirst);
				return;
			}
			Hide();
			Selection selection = s8cFM4XJcx.Selection;
			qZEWbbTki39yB2Ya8Pbb selectionFilter = new qZEWbbTki39yB2Ya8Pbb(vrWQv2ToFCqIirPt5bJ5.BuiltInCategory);
			IList<Autodesk.Revit.DB.Reference> source = selection.PickObjects(ObjectType.Element, selectionFilter, "Chọn các đối tượng thuộc category " + vrWQv2ToFCqIirPt5bJ5.DisplayName);
			Ww0FTFfSBn = source.Select((Autodesk.Revit.DB.Reference reference_0) => l7GF9sE26n.GetElement(reference_0)).ToList();
			((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked = false;
			((UIElement)NestedFamilyComboBox).IsEnabled = false;
			ImFF3p0wVg.Clear();
			SA8FcP3ah7.Clear();
			Show();
			xYuAEVCREE();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			Show();
		}
		catch (Exception ex2)
		{
			Show();
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}

	private void xYuAEVCREE()
	{
		if (csaFNark18 == null || StepTextBox == null || PrefixTextBox == null || SuffixTextBox == null || UseNestedFamilyCheckBox == null || GroupIdenticalCheckBox == null || ToleranceTextBox == null)
		{
			return;
		}
		csaFNark18.Clear();
		HSrFZSdwQf.Clear();
		List<Element> list = ((((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked != true || ImFF3p0wVg.Count <= 0) ? Ww0FTFfSBn : ImFF3p0wVg);
		vrWQv2ToFCqIirPt5bJ4 vrWQv2ToFCqIirPt5bJ5 = ((Selector)CategoryListBox).SelectedItem as vrWQv2ToFCqIirPt5bJ4;
		if (vrWQv2ToFCqIirPt5bJ5 != null && vrWQv2ToFCqIirPt5bJ5.BuiltInCategory == BuiltInCategory.OST_StructuralFoundation)
		{
			bool J8FTk3CxUBT = ((System.Windows.Controls.Primitives.ToggleButton)FilterFamilyInstanceCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
			bool QPMTkZyg4bs = ((System.Windows.Controls.Primitives.ToggleButton)FilterFoundationSlabCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
			list = list.Where((Element e) => (!(e is FamilyInstance)) ? (!(e is Floor) || QPMTkZyg4bs) : J8FTk3CxUBT).ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		if (!int.TryParse(((System.Windows.Controls.TextBox)StepTextBox).Text, out var result) || result < 1)
		{
			result = 1;
		}
		string value = ((System.Windows.Controls.TextBox)PrefixTextBox).Text ?? "";
		string value2 = ((System.Windows.Controls.TextBox)SuffixTextBox).Text ?? "";
		List<Element> list_ = ((((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked != true) ? UfxAANqyLt(list) : list);
		List<Element> list2 = kplAkhaG50(list_);
		if (!int.TryParse(((System.Windows.Controls.TextBox)StartValueTextBox).Text, out var result2))
		{
			result2 = 1;
		}
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)GroupIdenticalCheckBox).IsChecked == true;
		bool pZfTkMPMi1t = ((System.Windows.Controls.Primitives.ToggleButton)CompareTypeCheckBox).IsChecked == true;
		bool GNMTkjiJFPq = ((System.Windows.Controls.Primitives.ToggleButton)CompareBaseLengthCheckBox).IsChecked == true;
		bool cmBTkNdVNkx = ((System.Windows.Controls.Primitives.ToggleButton)CompareCutLengthCheckBox).IsChecked == true;
		bool hieTk9glVqJ = ((System.Windows.Controls.Primitives.ToggleButton)CompareTopAreaCheckBox).IsChecked == true;
		bool iouTkmVLTUM = ((System.Windows.Controls.Primitives.ToggleButton)CompareThicknessCheckBox).IsChecked == true;
		bool VLbTkcMVBpG = ((System.Windows.Controls.Primitives.ToggleButton)CompareVolumeCheckBox).IsChecked == true;
		bool N9nTklHuXQl = vrWQv2ToFCqIirPt5bJ5 != null && vrWQv2ToFCqIirPt5bJ5.BuiltInCategory == BuiltInCategory.OST_StructuralFoundation;
		double VudTkxISFUW = 1.0;
		if (valueOrDefault && !double.TryParse(((System.Windows.Controls.TextBox)ToleranceTextBox).Text, out VudTkxISFUW))
		{
			VudTkxISFUW = 1.0;
		}
		int num = result2;
		List<md9B83ToKaqDc9YABolJ> list3 = new List<md9B83ToKaqDc9YABolJ>();
		Dictionary<string, JHdAQUTotIbCRKZuE5L7> dictionary = new Dictionary<string, JHdAQUTotIbCRKZuE5L7>();
		foreach (Element item in list2)
		{
			string empty = string.Empty;
			string typeName = kGkA47R0fH(item);
			if (valueOrDefault)
			{
				ElementId eOPTkRx1fZR = item.GetTypeId();
				double FdnTkJPETEk = 0.0;
				double wOsTkDCj0ym = 0.0;
				double OYVTkbhiL1u = 0.0;
				if (!N9nTklHuXQl)
				{
					if (GNMTkjiJFPq)
					{
						Parameter parameter = item.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
						if (parameter == null || !parameter.HasValue)
						{
							BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
							if (boundingBoxXYZ != null)
							{
								FdnTkJPETEk = boundingBoxXYZ.Min.DistanceTo(boundingBoxXYZ.Max);
							}
						}
						else
						{
							FdnTkJPETEk = parameter.AsDouble();
						}
					}
					if (cmBTkNdVNkx)
					{
						Parameter parameter2 = item.get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
						if (parameter2 == null || !parameter2.HasValue)
						{
							Parameter parameter3 = item.LookupParameter("Cut Length") ?? item.LookupParameter("Chiều dài cắt");
							if (parameter3 != null && parameter3.HasValue)
							{
								wOsTkDCj0ym = parameter3.AsDouble();
							}
						}
						else
						{
							wOsTkDCj0ym = parameter2.AsDouble();
						}
					}
					if (VLbTkcMVBpG)
					{
						Parameter parameter4 = item.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
						if (parameter4 != null && parameter4.HasValue)
						{
							OYVTkbhiL1u = parameter4.AsDouble();
						}
					}
				}
				else if (hieTk9glVqJ | iouTkmVLTUM | VLbTkcMVBpG)
				{
					(double, double, double) tuple = YFhAosJZFp(item);
					if (VLbTkcMVBpG)
					{
						(OYVTkbhiL1u, _, _) = tuple;
					}
					if (hieTk9glVqJ)
					{
						FdnTkJPETEk = tuple.Item2;
					}
					if (iouTkmVLTUM)
					{
						wOsTkDCj0ym = tuple.Item3;
					}
				}
				md9B83ToKaqDc9YABolJ md9B83ToKaqDc9YABolJ2 = list3.FirstOrDefault((md9B83ToKaqDc9YABolJ g) =>
				{
					if (!(N9nTklHuXQl & pZfTkMPMi1t) || !(g.TypeId != eOPTkRx1fZR))
					{
						if (N9nTklHuXQl || !(g.TypeId != eOPTkRx1fZR))
						{
							if (!N9nTklHuXQl)
							{
								if (GNMTkjiJFPq)
								{
									double num2 = Math.Max(g.BaseLength, FdnTkJPETEk);
									if (num2 > 0.0 && Math.Abs(g.BaseLength - FdnTkJPETEk) / num2 > VudTkxISFUW / 100.0)
									{
										return false;
									}
								}
								if (cmBTkNdVNkx)
								{
									double num3 = Math.Max(g.CutLength, wOsTkDCj0ym);
									if (!(num3 <= 0.0) && Math.Abs(g.CutLength - wOsTkDCj0ym) / num3 > VudTkxISFUW / 100.0)
									{
										return false;
									}
								}
							}
							else
							{
								if (hieTk9glVqJ)
								{
									double num4 = Math.Max(g.BaseLength, FdnTkJPETEk);
									if (num4 > 0.0 && Math.Abs(g.BaseLength - FdnTkJPETEk) / num4 > VudTkxISFUW / 100.0)
									{
										return false;
									}
								}
								if (iouTkmVLTUM)
								{
									double num5 = Math.Max(g.CutLength, wOsTkDCj0ym);
									if (num5 > 0.0 && Math.Abs(g.CutLength - wOsTkDCj0ym) / num5 > VudTkxISFUW / 100.0)
									{
										return false;
									}
								}
							}
							if (VLbTkcMVBpG)
							{
								double num6 = Math.Max(g.Volume, OYVTkbhiL1u);
								if (!(num6 <= 0.0) && Math.Abs(g.Volume - OYVTkbhiL1u) / num6 > VudTkxISFUW / 100.0)
								{
									return false;
								}
							}
							return true;
						}
						return false;
					}
					return false;
				});
				if (md9B83ToKaqDc9YABolJ2 != null)
				{
					empty = md9B83ToKaqDc9YABolJ2.NumberValue;
				}
				else
				{
					empty = $"{value}{num}{value2}";
					list3.Add(new md9B83ToKaqDc9YABolJ
					{
						NumberValue = empty,
						TypeId = eOPTkRx1fZR,
						BaseLength = FdnTkJPETEk,
						CutLength = wOsTkDCj0ym,
						Volume = OYVTkbhiL1u
					});
					num += result;
				}
			}
			else
			{
				empty = $"{value}{num}{value2}";
				num += result;
			}
			HSrFZSdwQf[item] = empty;
			if (dictionary.TryGetValue(empty, out var value3))
			{
				value3.Ids.Add(item.Id);
				continue;
			}
			dictionary[empty] = new JHdAQUTotIbCRKZuE5L7
			{
				Index = dictionary.Count + 1,
				Ids = new List<ElementId> { item.Id },
				TypeName = typeName,
				PreviewValue = empty
			};
		}
		foreach (JHdAQUTotIbCRKZuE5L7 value4 in dictionary.Values)
		{
			csaFNark18.Add(value4);
		}
	}

	private string kGkA47R0fH(Element element_0)
	{
		try
		{
			ElementId typeId = element_0.GetTypeId();
			if (typeId != null && typeId != ElementId.InvalidElementId)
			{
				Element element = l7GF9sE26n.GetElement(typeId);
				if (element != null)
				{
					return element.Name;
				}
			}
			object obj;
			if (element_0 is FamilyInstance { Symbol: var symbol })
			{
				if (symbol == null)
				{
					obj = null;
				}
				else
				{
					obj = symbol.Name;
					if (obj != null)
					{
						goto IL_0036;
					}
				}
				obj = "N/A";
				goto IL_0036;
			}
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM);
			if (parameter != null && parameter.HasValue)
			{
				Element element2 = l7GF9sE26n.GetElement(parameter.AsElementId());
				if (element2 != null)
				{
					return element2.Name;
				}
			}
			return "N/A";
			IL_0036:
			return (string)obj;
		}
		catch
		{
			return "N/A";
		}
	}

	private (double, double, double) YFhAosJZFp(Element element_0)
	{
		double item = 0.0;
		double item2 = 0.0;
		double item3 = 0.0;
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			Solid solid = null;
			double num = 0.0;
			foreach (GeometryObject item4 in geometryElement)
			{
				if (!(item4 is Solid solid2) || solid2.Faces.Size <= 0 || !(solid2.Volume > 0.0))
				{
					if (!(item4 is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item5 in geometryInstance.GetInstanceGeometry())
					{
						if (item5 is Solid solid3 && solid3.Faces.Size > 0 && solid3.Volume > 0.0 && solid3.Volume > num)
						{
							num = solid3.Volume;
							solid = solid3;
						}
					}
				}
				else if (solid2.Volume > num)
				{
					num = solid2.Volume;
					solid = solid2;
				}
			}
			if (solid != null)
			{
				item = solid.Volume;
				item2 = solid.SurfaceArea;
				BoundingBoxXYZ boundingBox = solid.GetBoundingBox();
				if (boundingBox != null)
				{
					item3 = boundingBox.Max.Z - boundingBox.Min.Z;
				}
			}
			return (item, item2, item3);
		}
		return (0.0, 0.0, 0.0);
	}

	private List<Element> kplAkhaG50(List<Element> list_2)
	{
		var source = list_2.Select((Element e) =>
		{
			BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox((View)null);
			XYZ center = ((boundingBoxXYZ == null) ? XYZ.Zero : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0));
			return new
			{
				Element = e,
				Center = center
			};
		}).ToList();
		bool num = ((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked == true || ((System.Windows.Controls.Primitives.ToggleButton)FromPhaseDownRadio).IsChecked == true;
		bool flag = ((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked == true || ((System.Windows.Controls.Primitives.ToggleButton)FromRightUpRadio).IsChecked == true;
		if (num)
		{
			source = ((!flag) ? (from d in source
				orderby d.Center.X, d.Center.Y descending
				select d).ToList() : (from d in source
				orderby d.Center.X, d.Center.Y
				select d).ToList());
		}
		else
		{
			source = ((!flag) ? (from d in source
				orderby d.Center.X descending, d.Center.Y descending
				select d).ToList() : (from d in source
				orderby d.Center.X descending, d.Center.Y
				select d).ToList());
		}
		return source.Select(d => d.Element).ToList();
	}

	private List<Element> UfxAANqyLt(List<Element> list_2)
	{
		if (!(((Selector)CategoryListBox).SelectedItem is vrWQv2ToFCqIirPt5bJ4 { BuiltInCategory: BuiltInCategory.OST_StructuralFraming }) || ((UIElement)BeamDirectionGroupBox).Visibility != System.Windows.Visibility.Visible || ((System.Windows.Controls.Primitives.ToggleButton)UseBeamDirectionCheckBox).IsChecked != true)
		{
			return list_2;
		}
		return list_2.Where((Element element_0) =>
		{
			if (!(element_0 is FamilyInstance familyInstance))
			{
				return false;
			}
			try
			{
				LocationCurve locationCurve = familyInstance.Location as LocationCurve;
				if (locationCurve?.Curve == null)
				{
					return false;
				}
				XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
				double num = Math.Atan2(Math.Abs(xYZ.Y), Math.Abs(xYZ.X)) * 180.0 / Math.PI;
				if (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionXRadio).IsChecked == true)
				{
					return num <= 30.0;
				}
				if (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionYRadio).IsChecked == true)
				{
					return num >= 60.0;
				}
				if (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionOtherRadio).IsChecked == true)
				{
					return !(num <= 30.0) && num < 60.0;
				}
			}
			catch
			{
				return false;
			}
			return false;
		}).ToList();
	}

	private bool C60AFMraem(List<Element> list_2)
	{
		foreach (Element item in list_2)
		{
			if (item is FamilyInstance familyInstance)
			{
				ICollection<ElementId> subComponentIds = familyInstance.GetSubComponentIds();
				if (subComponentIds != null && subComponentIds.Count > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void QvlAYWLpu9()
	{
		SA8FcP3ah7.Clear();
		((ItemsControl)NestedFamilyComboBox).ItemsSource = null;
		Dictionary<string, List<Element>> dictionary = new Dictionary<string, List<Element>>();
		foreach (Element item in Ww0FTFfSBn)
		{
			if (!(item is FamilyInstance familyInstance))
			{
				continue;
			}
			ICollection<ElementId> subComponentIds = familyInstance.GetSubComponentIds();
			if (subComponentIds == null || subComponentIds.Count <= 0)
			{
				continue;
			}
			foreach (ElementId item2 in subComponentIds)
			{
				if (!(l7GF9sE26n.GetElement(item2) is FamilyInstance { Symbol: var symbol } familyInstance2))
				{
					continue;
				}
				object obj;
				if (symbol == null)
				{
					obj = null;
				}
				else
				{
					obj = symbol.FamilyName;
					if (obj != null)
					{
						goto IL_009e;
					}
				}
				obj = "Unknown";
				goto IL_009e;
				IL_009e:
				string key = (string)obj;
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<Element>();
				}
				dictionary[key].Add(familyInstance2);
			}
		}
		foreach (KeyValuePair<string, List<Element>> item3 in dictionary.OrderBy((KeyValuePair<string, List<Element>> x) => x.Key))
		{
			SA8FcP3ah7.Add(new i0nNjGTkHFIqs9vKjAJ5
			{
				DisplayName = $"{item3.Key} ({item3.Value.Count})",
				FamilyName = item3.Key,
				Instances = item3.Value
			});
		}
		((ItemsControl)NestedFamilyComboBox).ItemsSource = SA8FcP3ah7;
		if (SA8FcP3ah7.Count > 0)
		{
			((Selector)NestedFamilyComboBox).SelectedIndex = 0;
		}
	}

	private void hHsAd1nPoS()
	{
		ImFF3p0wVg.Clear();
		if (((Selector)NestedFamilyComboBox).SelectedItem is i0nNjGTkHFIqs9vKjAJ5 i0nNjGTkHFIqs9vKjAJ6)
		{
			ImFF3p0wVg.AddRange(i0nNjGTkHFIqs9vKjAJ6.Instances);
			if (ImFF3p0wVg.Count > 0)
			{
				KgiApPpMKH(ImFF3p0wVg[0]);
			}
		}
	}

	private void KgiApPpMKH(Element element_0)
	{
		((ItemsControl)ParameterComboBox).Items.Clear();
		try
		{
			List<string> list = new List<string>();
			foreach (Parameter parameter in element_0.Parameters)
			{
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
				{
					list.Add(parameter.Definition.Name);
				}
			}
			list.Sort();
			foreach (string item in list)
			{
				((ItemsControl)ParameterComboBox).Items.Add(item);
			}
			if (((ItemsControl)ParameterComboBox).Items.Count > 0)
			{
				((Selector)ParameterComboBox).SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void jtHAtbfsZL(object sender, RoutedEventArgs e)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		try
		{
			int fmlTkQYaZFt;
			if (Ww0FTFfSBn.Count == 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectElementFirst);
			}
			else if (!(((Selector)ParameterComboBox).SelectedItem is string string_))
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SelectParamToAssign);
			}
			else if (int.TryParse(((System.Windows.Controls.TextBox)StepTextBox).Text, out fmlTkQYaZFt) && fmlTkQYaZFt >= 1)
			{
				if (!int.TryParse(((System.Windows.Controls.TextBox)StartValueTextBox).Text, out var Vc1TkwjGfSW))
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_StartValueMustBeInt);
					return;
				}
				_ = ((System.Windows.Controls.TextBox)PrefixTextBox).Text;
				_ = ((System.Windows.Controls.TextBox)SuffixTextBox).Text;
				List<Element> list_ = ((((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked != true || ImFF3p0wVg.Count <= 0) ? Ww0FTFfSBn : ImFF3p0wVg);
				if (((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked != true)
				{
					UfxAANqyLt(list_);
				}
				if (HSrFZSdwQf.Count != 0)
				{
					iA8FxdyOu6.Sf0cNQnvXx(l7GF9sE26n, HSrFZSdwQf, string_);
					((UIElement)ExecuteButton).IsEnabled = false;
					((ContentControl)ExecuteButton).Content = Strings.Common_Msg_Processing;
					if (o8LFmCiQns.Raise() != ExternalEventRequest.Accepted)
					{
						((UIElement)ExecuteButton).IsEnabled = true;
						((ContentControl)ExecuteButton).Content = Strings.Common_Msg_Execute;
						TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotExecuteRetry);
						return;
					}
					DispatcherTimer EVKTkhW6oKp = new DispatcherTimer
					{
						Interval = TimeSpan.FromMilliseconds(200.0)
					};
					EVKTkhW6oKp.Tick += (object? obj, EventArgs e2) =>
					{
						if (!string.IsNullOrEmpty(iA8FxdyOu6.Status))
						{
							EVKTkhW6oKp.Stop();
							((UIElement)ExecuteButton).IsEnabled = true;
							((ContentControl)ExecuteButton).Content = Strings.Common_Msg_Execute;
							if (!(iA8FxdyOu6.Status == "Success"))
							{
								TaskDialog.Show(Strings.Common_Dialog_Error, iA8FxdyOu6.Status);
							}
							else
							{
								TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_UpdatedObjects, iA8FxdyOu6.UpdatedCount));
								int num = Vc1TkwjGfSW + iA8FxdyOu6.UpdatedCount * fmlTkQYaZFt;
								((System.Windows.Controls.TextBox)StartValueTextBox).Text = num.ToString();
							}
						}
					};
					EVKTkhW6oKp.Start();
				}
				else
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoElementMatchFilter);
				}
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_StepMustBePositiveInt);
			}
		}
		catch (Exception ex)
		{
			((UIElement)ExecuteButton).IsEnabled = true;
			((ContentControl)ExecuteButton).Content = Strings.Common_Msg_Execute;
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void lXCAzBJ84N(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void qbjFVu5Pfn(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (((Selector)PreviewDataGrid).SelectedItem is JHdAQUTotIbCRKZuE5L7 jHdAQUTotIbCRKZuE5L && jHdAQUTotIbCRKZuE5L.Ids.Any())
			{
				s8cFM4XJcx.Selection.SetElementIds(jHdAQUTotIbCRKZuE5L.Ids);
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Error selecting elements: " + ex.Message);
		}
	}

	private void TnOFnlXWfi(object sender, RoutedEventArgs e)
	{
		try
		{
			ICollection<ElementId> elementIds = s8cFM4XJcx.Selection.GetElementIds();
			if (elementIds.Count != 0)
			{
				iA8FxdyOu6.G3Lc3r0gtl(l7GF9sE26n, elementIds);
				o8LFmCiQns.Raise();
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn một nhóm cấu kiện trong bảng để cô lập!");
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void ch4Fs3t2ZY(object sender, RoutedEventArgs e)
	{
		try
		{
			iA8FxdyOu6.uoacZHhIXj(l7GF9sE26n);
			o8LFmCiQns.Raise();
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void V8DFHICnLx(object sender, RoutedEventArgs e)
	{
		try
		{
			if (HSrFZSdwQf != null && HSrFZSdwQf.Count != 0)
			{
				iA8FxdyOu6.OHYccItSiO(l7GF9sE26n, HSrFZSdwQf);
				o8LFmCiQns.Raise();
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng thực thi hoặc cấu hình để có danh sách cấu kiện trước khi gán màu!");
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void dLPFUkxCnM(object sender, RoutedEventArgs e)
	{
		try
		{
			if (HSrFZSdwQf != null && HSrFZSdwQf.Count != 0)
			{
				List<ElementId> icollection_ = HSrFZSdwQf.Keys.Select((Element elem) => elem.Id).ToList();
				iA8FxdyOu6.QZkcTjfQ3g(l7GF9sE26n, icollection_);
				o8LFmCiQns.Raise();
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void SaveCurrentSettings()
	{
		try
		{
			ElementNumberingConfigStorage.Vepsna1M32F(new ElementNumberingSettings
			{
				SelectedCategory = (((Selector)CategoryListBox).SelectedItem as vrWQv2ToFCqIirPt5bJ4)?.DisplayName,
				SelectedParameter = (((Selector)ParameterComboBox).SelectedItem as string),
				Prefix = (((System.Windows.Controls.TextBox)PrefixTextBox).Text ?? string.Empty),
				Suffix = (((System.Windows.Controls.TextBox)SuffixTextBox).Text ?? string.Empty),
				Step = ((!int.TryParse(((System.Windows.Controls.TextBox)StepTextBox).Text, out var result)) ? 1 : result),
				StartValue = ((!int.TryParse(((System.Windows.Controls.TextBox)StartValueTextBox).Text, out var result2)) ? 1 : result2),
				FromPhaseUp = (((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked == true),
				FromPhaseDown = (((System.Windows.Controls.Primitives.ToggleButton)FromPhaseDownRadio).IsChecked == true),
				FromRightUp = (((System.Windows.Controls.Primitives.ToggleButton)FromRightUpRadio).IsChecked == true),
				FromRightDown = (((System.Windows.Controls.Primitives.ToggleButton)FromRightDownRadio).IsChecked == true),
				GroupIdentical = (((System.Windows.Controls.Primitives.ToggleButton)GroupIdenticalCheckBox).IsChecked == true),
				Tolerance = ((!double.TryParse(((System.Windows.Controls.TextBox)ToleranceTextBox).Text, out var result3)) ? 1.0 : result3),
				CompareBaseLength = (((System.Windows.Controls.Primitives.ToggleButton)CompareBaseLengthCheckBox).IsChecked == true),
				CompareCutLength = (((System.Windows.Controls.Primitives.ToggleButton)CompareCutLengthCheckBox).IsChecked == true),
				CompareVolume = (((System.Windows.Controls.Primitives.ToggleButton)CompareVolumeCheckBox).IsChecked == true),
				BeamDirectionX = (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionXRadio).IsChecked == true),
				BeamDirectionY = (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionYRadio).IsChecked == true),
				BeamDirectionOther = (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionOtherRadio).IsChecked == true),
				UseNestedFamily = (((System.Windows.Controls.Primitives.ToggleButton)UseNestedFamilyCheckBox).IsChecked == true),
				SelectedNestedFamily = (((Selector)NestedFamilyComboBox).SelectedItem as i0nNjGTkHFIqs9vKjAJ5)?.FamilyName
			});
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[ElementNumbering] Error saving settings: " + ex.Message);
		}
	}

	private void LoadSavedSettings()
	{
		try
		{
			ElementNumberingSettings Mw9Tk09732e = ElementNumberingConfigStorage.V2NsnKDlmFT();
			if (Mw9Tk09732e == null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked = true;
				return;
			}
			((System.Windows.Controls.TextBox)PrefixTextBox).Text = Mw9Tk09732e.Prefix;
			((System.Windows.Controls.TextBox)SuffixTextBox).Text = Mw9Tk09732e.Suffix;
			((System.Windows.Controls.TextBox)StepTextBox).Text = Mw9Tk09732e.Step.ToString();
			((System.Windows.Controls.TextBox)StartValueTextBox).Text = Mw9Tk09732e.StartValue.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked = Mw9Tk09732e.FromPhaseUp;
			((System.Windows.Controls.Primitives.ToggleButton)FromPhaseDownRadio).IsChecked = Mw9Tk09732e.FromPhaseDown;
			((System.Windows.Controls.Primitives.ToggleButton)FromRightUpRadio).IsChecked = Mw9Tk09732e.FromRightUp;
			((System.Windows.Controls.Primitives.ToggleButton)FromRightDownRadio).IsChecked = Mw9Tk09732e.FromRightDown;
			((System.Windows.Controls.Primitives.ToggleButton)GroupIdenticalCheckBox).IsChecked = Mw9Tk09732e.GroupIdentical;
			((System.Windows.Controls.TextBox)ToleranceTextBox).Text = Mw9Tk09732e.Tolerance.ToString("0.0");
			((System.Windows.Controls.Primitives.ToggleButton)CompareBaseLengthCheckBox).IsChecked = Mw9Tk09732e.CompareBaseLength;
			((System.Windows.Controls.Primitives.ToggleButton)CompareCutLengthCheckBox).IsChecked = Mw9Tk09732e.CompareCutLength;
			((System.Windows.Controls.Primitives.ToggleButton)CompareVolumeCheckBox).IsChecked = Mw9Tk09732e.CompareVolume;
			if (!Mw9Tk09732e.FromPhaseUp && !Mw9Tk09732e.FromPhaseDown && !Mw9Tk09732e.FromRightUp && !Mw9Tk09732e.FromRightDown)
			{
				((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked = true;
			}
			((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionXRadio).IsChecked = Mw9Tk09732e.BeamDirectionX;
			((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionYRadio).IsChecked = Mw9Tk09732e.BeamDirectionY;
			((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionOtherRadio).IsChecked = Mw9Tk09732e.BeamDirectionOther;
			if (!string.IsNullOrEmpty(Mw9Tk09732e.SelectedCategory))
			{
				vrWQv2ToFCqIirPt5bJ4 vrWQv2ToFCqIirPt5bJ5 = dXvFjrwoCn.FirstOrDefault((vrWQv2ToFCqIirPt5bJ4 c) => c.DisplayName == Mw9Tk09732e.SelectedCategory);
				if (vrWQv2ToFCqIirPt5bJ5 != null)
				{
					((Selector)CategoryListBox).SelectedItem = vrWQv2ToFCqIirPt5bJ5;
					if (!string.IsNullOrEmpty(Mw9Tk09732e.SelectedParameter))
					{
						((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
						{
							if (((ItemsControl)ParameterComboBox).Items.Contains(Mw9Tk09732e.SelectedParameter))
							{
								((Selector)ParameterComboBox).SelectedItem = Mw9Tk09732e.SelectedParameter;
							}
						}), (DispatcherPriority)6, Array.Empty<object>());
					}
				}
			}
			Trace.WriteLine("[ElementNumbering] Settings loaded successfully");
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[ElementNumbering] Error loading settings: " + ex.Message);
			((System.Windows.Controls.Primitives.ToggleButton)FromPhaseUpRadio).IsChecked = true;
		}
	}


	[CompilerGenerated]
	private void h9eFL3UPfm(object sender, RoutedEventArgs e)
	{
		GoJAS4bbOH();
		LoadSavedSettings();
	}

	[CompilerGenerated]
	private void I8lFCs96UW(object? sender, CancelEventArgs e)
	{
		SaveCurrentSettings();
	}

	[CompilerGenerated]
	private Element MtmFihWott(Autodesk.Revit.DB.Reference reference_0)
	{
		return l7GF9sE26n.GetElement(reference_0);
	}

	[CompilerGenerated]
	private bool WA1FeyCBZZ(Element element_0)
	{
		if (!(element_0 is FamilyInstance familyInstance))
		{
			return false;
		}
		try
		{
			LocationCurve locationCurve = familyInstance.Location as LocationCurve;
			if (locationCurve?.Curve == null)
			{
				return false;
			}
			XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
			double num = Math.Atan2(Math.Abs(xYZ.Y), Math.Abs(xYZ.X)) * 180.0 / Math.PI;
			if (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionXRadio).IsChecked == true)
			{
				return num <= 30.0;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionYRadio).IsChecked == true)
			{
				return num >= 60.0;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)BeamDirectionOtherRadio).IsChecked == true)
			{
				return !(num <= 30.0) && num < 60.0;
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	internal static bool o88WUQhgsnUnANH5ByIh()
	{
		return GNGJqkhgncFYBwBYWklx == null;
	}
}
