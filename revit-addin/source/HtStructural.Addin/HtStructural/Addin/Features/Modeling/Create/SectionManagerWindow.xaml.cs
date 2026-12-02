using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Create;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public partial class SectionManagerWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private class EQ3BhITu50Uu5WJEF3UP
	{
		[CompilerGenerated]
		private readonly Family h28TuuKljVU;

		internal static object VtdXdrrRCwuS99WyDOJN;

		public Family Family
		{
			[CompilerGenerated]
			get
			{
				return h28TuuKljVU;
			}
		}

		public string Name
		{
			get
			{
				Family family = Family;
				object obj;
				if (family != null)
				{
					obj = family.Name;
					if (obj != null)
					{
						goto IL_001e;
					}
				}
				else
				{
					obj = null;
				}
				obj = "Unknown";
				goto IL_001e;
				IL_001e:
				return (string)obj;
			}
		}

		public EQ3BhITu50Uu5WJEF3UP(Family family_1)
		{
			h28TuuKljVU = family_1 ?? throw new ArgumentNullException("family");
		}

		internal static bool B8OEhFrRifkRw31GmSaT()
		{
			return VtdXdrrRCwuS99WyDOJN == null;
		}
	}

	private class QdldmwTu1SS0tB5HtqLS
	{
		[CompilerGenerated]
		private readonly FloorType rGdTu7nOngP;

		private static object T4H3SArRlr8JrCsunYIQ;

		public FloorType FloorType
		{
			[CompilerGenerated]
			get
			{
				return rGdTu7nOngP;
			}
		}

		public string Name
		{
			get
			{
				FloorType floorType = FloorType;
				object obj;
				if (floorType != null)
				{
					obj = floorType.Name;
					if (obj != null)
					{
						goto IL_001e;
					}
				}
				else
				{
					obj = null;
				}
				obj = "Unknown";
				goto IL_001e;
				IL_001e:
				return (string)obj;
			}
		}

		public QdldmwTu1SS0tB5HtqLS(FloorType floorType_1)
		{
			rGdTu7nOngP = floorType_1 ?? throw new ArgumentNullException("floorType");
		}

		internal static bool JdlSuYrRM8ByBsOSTLst()
		{
			return T4H3SArRlr8JrCsunYIQ == null;
		}
	}

	private class PjpMqhTuOuKwYOC7ZQfR
	{
		[CompilerGenerated]
		private readonly WallType nRcTuq6bkR4;

		internal static object fKVTkWrRx5sZ7K0KRV6F;

		public WallType WallType
		{
			[CompilerGenerated]
			get
			{
				return nRcTuq6bkR4;
			}
		}

		public string Name
		{
			get
			{
				WallType wallType = WallType;
				object obj;
				if (wallType == null)
				{
					obj = null;
				}
				else
				{
					obj = wallType.Name;
					if (obj != null)
					{
						goto IL_001c;
					}
				}
				obj = "Unknown";
				goto IL_001c;
				IL_001c:
				return (string)obj;
			}
		}

		public PjpMqhTuOuKwYOC7ZQfR(WallType wallType_1)
		{
			nRcTuq6bkR4 = wallType_1 ?? throw new ArgumentNullException("wallType");
		}

		internal static bool skbZZxrRmMcE9GX2kfrt()
		{
			return fKVTkWrRx5sZ7K0KRV6F == null;
		}
	}

	private class Q242udTug0nsBnmrKorp : INotifyPropertyChanged
	{
		private string FUyTuEDQECt;

		private string EevTu40UQf1 = "Chưa tạo";

		private object M7cTuoRGaM7 = Brushes.Orange;

		private double? hJvTukrTd6p;

		internal static object JP2cPLrRNS5wsKbfHRah;

		public string SectionName
		{
			get
			{
				return FUyTuEDQECt;
			}
			set
			{
				if (FUyTuEDQECt != value)
				{
					FUyTuEDQECt = value ?? "";
					tPmTuKcPNwR("SectionName");
				}
			}
		}

		public double? Thickness
		{
			get
			{
				return hJvTukrTd6p;
			}
			set
			{
				if (hJvTukrTd6p != value)
				{
					hJvTukrTd6p = value;
					tPmTuKcPNwR("Thickness");
					tPmTuKcPNwR("ThicknessText");
				}
			}
		}

		public string ThicknessText
		{
			get
			{
				if (hJvTukrTd6p.HasValue)
				{
					return (hJvTukrTd6p.Value * 304.8).ToString("F0");
				}
				return "";
			}
			set
			{
				if (double.TryParse(value, out var result))
				{
					Thickness = result / 304.8;
				}
				else if (string.IsNullOrWhiteSpace(value))
				{
					Thickness = null;
				}
			}
		}

		public string Status
		{
			get
			{
				return EevTu40UQf1;
			}
			private set
			{
				if (EevTu40UQf1 != value)
				{
					EevTu40UQf1 = value;
					tPmTuKcPNwR("Status");
				}
			}
		}

		public Brush StatusColor
		{
			get
			{
				return (Brush)M7cTuoRGaM7;
			}
			private set
			{
				if (M7cTuoRGaM7 != value)
				{
					M7cTuoRGaM7 = value;
					tPmTuKcPNwR("StatusColor");
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public Q242udTug0nsBnmrKorp()
			: this("")
		{
		}

		public Q242udTug0nsBnmrKorp(string string_2)
		{
			FUyTuEDQECt = string_2 ?? "";
		}

		public void JvjTuaaBrCc(HashSet<string> hashSet_0)
		{
			if (!hashSet_0.Contains(SectionName))
			{
				Status = "Chưa tạo";
				StatusColor = Brushes.Orange;
			}
			else
			{
				Status = "Đã tồn tại";
				StatusColor = Brushes.Green;
			}
		}

		private void tPmTuKcPNwR(string string_2)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
		}

		internal static bool gbKy4DrRcDlglOKUMmWZ()
		{
			return JP2cPLrRNS5wsKbfHRah == null;
		}
	}

	private readonly UIApplication sDI0UeHT70;

	private readonly UIDocument jDb0LCTFQX;

	private readonly Document aeC0CGIhtl;

	private readonly ObservableCollection<Q242udTug0nsBnmrKorp> WKt0i6Fylk = new ObservableCollection<Q242udTug0nsBnmrKorp>();

	private readonly ObservableCollection<Q242udTug0nsBnmrKorp> ei20eaFDoH = new ObservableCollection<Q242udTug0nsBnmrKorp>();

	private readonly ObservableCollection<Q242udTug0nsBnmrKorp> sve0ldvkDH = new ObservableCollection<Q242udTug0nsBnmrKorp>();

	private readonly ObservableCollection<Q242udTug0nsBnmrKorp> GXc0Me34kS = new ObservableCollection<Q242udTug0nsBnmrKorp>();

	private readonly ObservableCollection<Q242udTug0nsBnmrKorp> OHU0916dTX = new ObservableCollection<Q242udTug0nsBnmrKorp>();

	private readonly HashSet<string> lNq0xUX5Mc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> VDG0mXoW2K = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> Cun0jMaH7Q = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> b7t0N3Ty19 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> yg50cN2qV4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private object Xb80Tjtrwu;

	private object jkR03AVeHO;

	private Element Scv0ZwoSj3;

	private Element UJA0PMAS8B;

	private Element l0E0RqsvFr;

	private bool y330JyipUZ;

	private static object NtBCPnh1bWBOOdSopI5m;

	public SectionManagerWindow(UIApplication uiapplication_1)
	{
		sDI0UeHT70 = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		jDb0LCTFQX = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException(Strings.Common_Msg_NoDocOpen);
		aeC0CGIhtl = jDb0LCTFQX.Document;
		InitializeComponent();
		((ItemsControl)ConcreteBeamDataGrid).ItemsSource = WKt0i6Fylk;
		((ItemsControl)ColumnDataGrid).ItemsSource = ei20eaFDoH;
		((ItemsControl)FoundationDataGrid).ItemsSource = sve0ldvkDH;
		((ItemsControl)SlabDataGrid).ItemsSource = GXc0Me34kS;
		((ItemsControl)WallDataGrid).ItemsSource = OHU0916dTX;
		((DataGrid)ConcreteBeamDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
		{
			xDaXEooB2y(e, lNq0xUX5Mc);
		};
		((DataGrid)ColumnDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
		{
			xDaXEooB2y(e, VDG0mXoW2K);
		};
		((DataGrid)FoundationDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
		{
			xDaXEooB2y(e, Cun0jMaH7Q);
		};
		((DataGrid)SlabDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
		{
			xDaXEooB2y(e, b7t0N3Ty19);
		};
		((DataGrid)WallDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
		{
			xDaXEooB2y(e, yg50cN2qV4);
		};
		zPsXRCCmFv();
		WwlXx85G4t();
		Loaded += wX4XPVraLC;
	}

	private void WwlXx85G4t()
	{
		try
		{
			List<EQ3BhITu50Uu5WJEF3UP> list = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().OfType<FamilySymbol>()
				group fs by fs.FamilyName into g
				select g.First().Family into f
				where f != null
				orderby f.Name
				select new EQ3BhITu50Uu5WJEF3UP(f)).ToList();
			((ItemsControl)ConcreteBeamFamilyComboBox).ItemsSource = list;
			if (list.Count > 0)
			{
				((Selector)ConcreteBeamFamilyComboBox).SelectedIndex = 0;
				if (((Selector)ConcreteBeamFamilyComboBox).SelectedItem is EQ3BhITu50Uu5WJEF3UP eQ3BhITu50Uu5WJEF3UP)
				{
					Family vVeTuFAtXlL = eQ3BhITu50Uu5WJEF3UP.Family;
					List<FamilySymbol> source = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().OfType<FamilySymbol>()
						where fs.Family.Id == vVeTuFAtXlL.Id
						orderby fs.Name
						select fs).ToList();
					Xb80Tjtrwu = source.FirstOrDefault();
					D8dXN6UtHK(WKt0i6Fylk, source.Select((FamilySymbol fs) => fs.Name).ToList(), lNq0xUX5Mc);
				}
			}
			List<EQ3BhITu50Uu5WJEF3UP> list2 = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType().OfType<FamilySymbol>()
				group fs by fs.FamilyName into g
				select g.First().Family into f
				where f != null
				orderby f.Name
				select new EQ3BhITu50Uu5WJEF3UP(f)).ToList();
			((ItemsControl)ColumnFamilyComboBox).ItemsSource = list2;
			if (list2.Count > 0)
			{
				((Selector)ColumnFamilyComboBox).SelectedIndex = 0;
				if (((Selector)ColumnFamilyComboBox).SelectedItem is EQ3BhITu50Uu5WJEF3UP eQ3BhITu50Uu5WJEF3UP2)
				{
					Family SKrTudXAt6O = eQ3BhITu50Uu5WJEF3UP2.Family;
					List<FamilySymbol> source2 = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType().OfType<FamilySymbol>()
						where fs.Family.Id == SKrTudXAt6O.Id
						orderby fs.Name
						select fs).ToList();
					jkR03AVeHO = source2.FirstOrDefault();
					D8dXN6UtHK(ei20eaFDoH, source2.Select((FamilySymbol fs) => fs.Name).ToList(), VDG0mXoW2K);
				}
			}
			List<FloorType> list3 = (from ft in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
				{
					try
					{
						return ft.IsFoundationSlab;
					}
					catch
					{
						return ft.Name.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0 || ft.FamilyName.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0;
					}
				})
				orderby ft.Name
				select ft).ToList();
			if (list3.Count > 0)
			{
				Scv0ZwoSj3 = list3.First();
			}
			List<string> list_ = list3.Select((FloorType ft) => ft.Name).ToList();
			OSxXcLC6RA(sve0ldvkDH, list_, Cun0jMaH7Q, "Foundation");
			List<FloorType> list4 = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
			{
				try
				{
					if (ft.IsFoundationSlab)
					{
						return false;
					}
				}
				catch
				{
				}
				return ft.Name.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) < 0 && ft.FamilyName.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) < 0;
			})
				.ToList();
			if (list4.Count > 0)
			{
				FloorType floorType = list4.FirstOrDefault((FloorType ft) =>
				{
					try
					{
						CompoundStructure compoundStructure = ft.GetCompoundStructure();
						if (compoundStructure != null)
						{
							IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
							if (layers != null)
							{
								return layers.Cast<CompoundStructureLayer>().Any((CompoundStructureLayer layer) => layer.Function == MaterialFunctionAssignment.Structure);
							}
						}
					}
					catch
					{
					}
					return false;
				});
				UJA0PMAS8B = floorType ?? list4.OrderBy((FloorType ft) => ft.Name).First();
			}
			List<string> list_2 = list4.Select((FloorType ft) => ft.Name).ToList();
			OSxXcLC6RA(GXc0Me34kS, list_2, b7t0N3Ty19, "Slab");
			List<WallType> list5 = (from wt in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(WallType)).OfType<WallType>()
				orderby wt.Name
				select wt).ToList();
			if (list5.Count > 0)
			{
				l0E0RqsvFr = list5.First();
			}
			List<string> list_3 = list5.Select((WallType wt) => wt.Name).ToList();
			OSxXcLC6RA(OHU0916dTX, list_3, yg50cN2qV4, "Wall");
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void KaFXmLKKmb(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)ConcreteBeamFamilyComboBox).SelectedItem is EQ3BhITu50Uu5WJEF3UP eQ3BhITu50Uu5WJEF3UP)
		{
			Family QoUTuthU7C7 = eQ3BhITu50Uu5WJEF3UP.Family;
			List<FamilySymbol> source = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().OfType<FamilySymbol>()
				where fs.Family.Id == QoUTuthU7C7.Id
				orderby fs.Name
				select fs).ToList();
			Xb80Tjtrwu = source.FirstOrDefault();
			D8dXN6UtHK(WKt0i6Fylk, source.Select((FamilySymbol fs) => fs.Name).ToList(), lNq0xUX5Mc);
		}
	}

	private void UrsXjogEn7(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)ColumnFamilyComboBox).SelectedItem is EQ3BhITu50Uu5WJEF3UP eQ3BhITu50Uu5WJEF3UP)
		{
			Family SsNT1VwVqyu = eQ3BhITu50Uu5WJEF3UP.Family;
			List<FamilySymbol> source = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType().OfType<FamilySymbol>()
				where fs.Family.Id == SsNT1VwVqyu.Id
				orderby fs.Name
				select fs).ToList();
			jkR03AVeHO = source.FirstOrDefault();
			D8dXN6UtHK(ei20eaFDoH, source.Select((FamilySymbol fs) => fs.Name).ToList(), VDG0mXoW2K);
		}
	}

	private void D8dXN6UtHK(ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, List<string> list_0, HashSet<string> hashSet_5)
	{
		OSxXcLC6RA(observableCollection_5, list_0, hashSet_5, null);
	}

	private void OSxXcLC6RA(ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, List<string> list_0, HashSet<string> hashSet_5, string string_0)
	{
		foreach (Q242udTug0nsBnmrKorp item in observableCollection_5.Where((Q242udTug0nsBnmrKorp s) => s.Status == "Đã tồn tại").ToList())
		{
			observableCollection_5.Remove(item);
		}
		foreach (string rQ3T1slBW4A in list_0)
		{
			if (!observableCollection_5.Any((Q242udTug0nsBnmrKorp s) => s.SectionName.Equals(rQ3T1slBW4A, StringComparison.OrdinalIgnoreCase)))
			{
				Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp = new Q242udTug0nsBnmrKorp(rQ3T1slBW4A);
				if (!string.IsNullOrEmpty(string_0))
				{
					q242udTug0nsBnmrKorp.Thickness = XVqXT5ASBW(rQ3T1slBW4A, string_0);
				}
				q242udTug0nsBnmrKorp.JvjTuaaBrCc(hashSet_5);
				observableCollection_5.Add(q242udTug0nsBnmrKorp);
			}
		}
	}

	private double? XVqXT5ASBW(string string_0, string string_1)
	{
		try
		{
			switch (string_1)
			{
			case "Foundation":
			case "Slab":
			{
				FloorType floorType = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().FirstOrDefault((FloorType ft) => ft.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (floorType == null)
				{
					break;
				}
				double? result = cdmX3QRbXJ(floorType);
				if (!result.HasValue && string_1 == "Slab")
				{
					result = U1IXuqdGJ0(string_0);
				}
				return result;
			}
			case "Wall":
			{
				WallType wallType = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(WallType)).OfType<WallType>().FirstOrDefault((WallType wt) => wt.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (wallType == null)
				{
					break;
				}
				return tD3XZ6NZD0(wallType);
			}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private double? cdmX3QRbXJ(FloorType floorType_0)
	{
		try
		{
			try
			{
				CompoundStructure compoundStructure = floorType_0.GetCompoundStructure();
				if (compoundStructure != null)
				{
					IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
					if (layers != null && layers.Count > 0)
					{
						CompoundStructureLayer compoundStructureLayer = layers.Cast<CompoundStructureLayer>().FirstOrDefault((CompoundStructureLayer layer) => layer.Function == MaterialFunctionAssignment.Structure);
						if (compoundStructureLayer != null && compoundStructureLayer.Width > 0.0)
						{
							return compoundStructureLayer.Width;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			Parameter parameter = ((Element)floorType_0).get_Parameter(BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM) ?? ((Element)floorType_0).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble();
			}
			foreach (Parameter parameter2 in floorType_0.Parameters)
			{
				if (parameter2 != null && parameter2.Definition?.Name != null)
				{
					string name = parameter2.Definition.Name;
					if ((name.IndexOf("thickness", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("THICKNESS", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("width", StringComparison.OrdinalIgnoreCase) >= 0) && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
					{
						return parameter2.AsDouble();
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private double? tD3XZ6NZD0(WallType wallType_0)
	{
		try
		{
			Parameter parameter = ((Element)wallType_0).get_Parameter(BuiltInParameter.WALL_ATTR_WIDTH_PARAM);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble();
			}
			foreach (Parameter parameter2 in wallType_0.Parameters)
			{
				if (parameter2 != null && parameter2.Definition?.Name != null)
				{
					string name = parameter2.Definition.Name;
					if ((name.IndexOf("thickness", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("THICKNESS", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("width", StringComparison.OrdinalIgnoreCase) >= 0) && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
					{
						return parameter2.AsDouble();
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void wX4XPVraLC(object sender, RoutedEventArgs e)
	{
		a3MXJqhmJ3();
	}

	private void zPsXRCCmFv()
	{
		try
		{
			List<string> other = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().OfType<FamilySymbol>()
				select fs.Name).ToList();
			lNq0xUX5Mc.UnionWith(other);
			List<string> other2 = (from fs in new FilteredElementCollector(aeC0CGIhtl).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType().OfType<FamilySymbol>()
				select fs.Name).ToList();
			VDG0mXoW2K.UnionWith(other2);
			List<string> other3 = (from ft in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
				{
					try
					{
						return ft.IsFoundationSlab;
					}
					catch
					{
						return ft.Name.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0 || ft.FamilyName.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0;
					}
				})
				select ft.Name).ToList();
			Cun0jMaH7Q.UnionWith(other3);
			List<string> other4 = (from ft in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
				{
					try
					{
						if (ft.IsFoundationSlab)
						{
							return false;
						}
					}
					catch
					{
					}
					return ft.Name.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) < 0 && ft.FamilyName.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) < 0;
				})
				select ft.Name).ToList();
			b7t0N3Ty19.UnionWith(other4);
			List<string> other5 = (from wt in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(WallType)).OfType<WallType>()
				select wt.Name).ToList();
			yg50cN2qV4.UnionWith(other5);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void a3MXJqhmJ3()
	{
		NYuXDOgOLD(WKt0i6Fylk, lNq0xUX5Mc);
		NYuXDOgOLD(ei20eaFDoH, VDG0mXoW2K);
		NYuXDOgOLD(sve0ldvkDH, Cun0jMaH7Q);
		NYuXDOgOLD(GXc0Me34kS, b7t0N3Ty19);
		NYuXDOgOLD(OHU0916dTX, yg50cN2qV4);
	}

	private void NYuXDOgOLD(ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, HashSet<string> hashSet_5)
	{
		foreach (Q242udTug0nsBnmrKorp item in observableCollection_5)
		{
			item.JvjTuaaBrCc(hashSet_5);
		}
	}

	private void LJ8XbyswdK(object sender, TextChangedEventArgs e)
	{
	}

	private void EscXvjqiTP(object sender, RoutedEventArgs e)
	{
		WvqXISXDNG(WKt0i6Fylk, ((System.Windows.Controls.TextBox)ConcreteBeamPrefixTextBox).Text, ((System.Windows.Controls.TextBox)ConcreteBeamSuffixTextBox).Text, lNq0xUX5Mc);
	}

	private void SH1XBos0jF(object sender, RoutedEventArgs e)
	{
		WvqXISXDNG(ei20eaFDoH, ((System.Windows.Controls.TextBox)ColumnPrefixTextBox).Text, ((System.Windows.Controls.TextBox)ColumnSuffixTextBox).Text, VDG0mXoW2K);
	}

	private void eX5XGHU8pO(object sender, RoutedEventArgs e)
	{
		WvqXISXDNG(sve0ldvkDH, ((System.Windows.Controls.TextBox)FoundationPrefixTextBox).Text, ((System.Windows.Controls.TextBox)FoundationSuffixTextBox).Text, Cun0jMaH7Q);
	}

	private void AWWXhTS3Uy(object sender, RoutedEventArgs e)
	{
		WvqXISXDNG(GXc0Me34kS, ((System.Windows.Controls.TextBox)SlabPrefixTextBox).Text, ((System.Windows.Controls.TextBox)SlabSuffixTextBox).Text, b7t0N3Ty19);
	}

	private void EJGXwtvyiQ(object sender, RoutedEventArgs e)
	{
		WvqXISXDNG(OHU0916dTX, ((System.Windows.Controls.TextBox)WallPrefixTextBox).Text, ((System.Windows.Controls.TextBox)WallSuffixTextBox).Text, yg50cN2qV4);
	}

	private void bUwXQRZ4Q1(object sender, RoutedEventArgs e)
	{
		CxPX2Pb62u(WKt0i6Fylk, ConcreteBeamFixedSizeTextBox.Text, ConcreteBeamStepSizesTextBox.Text, ConcreteBeamFormatTextBox.Text, ((System.Windows.Controls.TextBox)ConcreteBeamPrefixTextBox).Text, ((System.Windows.Controls.TextBox)ConcreteBeamSuffixTextBox).Text, lNq0xUX5Mc);
	}

	private void uRbX6VKcPo(object sender, RoutedEventArgs e)
	{
		CxPX2Pb62u(ei20eaFDoH, ColumnFixedSizeTextBox.Text, ColumnStepSizesTextBox.Text, ColumnFormatTextBox.Text, ((System.Windows.Controls.TextBox)ColumnPrefixTextBox).Text, ((System.Windows.Controls.TextBox)ColumnSuffixTextBox).Text, VDG0mXoW2K);
	}

	private void rRQXreqVMe(object sender, RoutedEventArgs e)
	{
		i3AXfjpRFn(sve0ldvkDH, FoundationStepSizesTextBox.Text, FoundationFormatTextBox.Text, ((System.Windows.Controls.TextBox)FoundationPrefixTextBox).Text, ((System.Windows.Controls.TextBox)FoundationSuffixTextBox).Text, Cun0jMaH7Q);
	}

	private void yYLXXR7Luj(object sender, RoutedEventArgs e)
	{
		i3AXfjpRFn(GXc0Me34kS, SlabStepSizesTextBox.Text, SlabFormatTextBox.Text, ((System.Windows.Controls.TextBox)SlabPrefixTextBox).Text, ((System.Windows.Controls.TextBox)SlabSuffixTextBox).Text, b7t0N3Ty19);
	}

	private void Is1X0DLnkW(object sender, RoutedEventArgs e)
	{
		i3AXfjpRFn(OHU0916dTX, WallStepSizesTextBox.Text, WallFormatTextBox.Text, ((System.Windows.Controls.TextBox)WallPrefixTextBox).Text, ((System.Windows.Controls.TextBox)WallSuffixTextBox).Text, yg50cN2qV4);
	}

	private void CxPX2Pb62u(ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, string string_0, string string_1, string string_2, string string_3, string string_4, HashSet<string> hashSet_5)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				if (string.IsNullOrWhiteSpace(string_2))
				{
					string_2 = "{FixedSize}x{StepSize}";
				}
				List<string> list = (from s in string_1.Split(',')
					select s.Trim() into s
					where !string.IsNullOrWhiteSpace(s)
					select s).ToList();
				if (list.Count != 0)
				{
					int num = 0;
					int num2 = 0;
					foreach (string item in list)
					{
						string text = string_2.Replace("{}{FixedSize}", string_0).Replace("{FixedSize}", string_0).Replace("{}{StepSize}", item)
							.Replace("{StepSize}", item);
						string PFfT1itYwRC = (string_3 + text + string_4).Trim();
						if (string.IsNullOrWhiteSpace(PFfT1itYwRC))
						{
							continue;
						}
						if (!observableCollection_5.Any((Q242udTug0nsBnmrKorp s) => s.SectionName.Equals(PFfT1itYwRC, StringComparison.OrdinalIgnoreCase)))
						{
							if (!hashSet_5.Contains(PFfT1itYwRC))
							{
								Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp = new Q242udTug0nsBnmrKorp(PFfT1itYwRC);
								q242udTug0nsBnmrKorp.JvjTuaaBrCc(hashSet_5);
								observableCollection_5.Add(q242udTug0nsBnmrKorp);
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
					string text2 = string.Format(Strings.Common_Msg_AddedSections, num);
					if (num2 > 0)
					{
						text2 += string.Format("\n" + Strings.Common_Msg_SkippedDuplicates, num2);
					}
					MessageBox.Show(text2, Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show(Strings.Common_Msg_NoValidStepValue, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_EnterStepSizes, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_EnterFixedSize, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void i3AXfjpRFn(ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, string string_0, string string_1, string string_2, string string_3, HashSet<string> hashSet_5)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (string.IsNullOrWhiteSpace(string_1))
			{
				string_1 = "{StepSize}";
			}
			List<string> list = (from s in string_0.Split(',')
				select s.Trim() into s
				where !string.IsNullOrWhiteSpace(s)
				select s).ToList();
			if (list.Count != 0)
			{
				int num = 0;
				int num2 = 0;
				foreach (string item in list)
				{
					string text = string_1.Replace("{}{StepSize}", item).Replace("{StepSize}", item);
					string S60T1l5c1UB = (string_2 + text + string_3).Trim();
					if (string.IsNullOrWhiteSpace(S60T1l5c1UB))
					{
						continue;
					}
					if (!observableCollection_5.Any((Q242udTug0nsBnmrKorp s) => s.SectionName.Equals(S60T1l5c1UB, StringComparison.OrdinalIgnoreCase)))
					{
						if (!hashSet_5.Contains(S60T1l5c1UB))
						{
							double? thickness = null;
							if (double.TryParse(item, out var result))
							{
								thickness = result / 304.8;
							}
							Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp = new Q242udTug0nsBnmrKorp(S60T1l5c1UB);
							if (thickness.HasValue)
							{
								q242udTug0nsBnmrKorp.Thickness = thickness;
							}
							q242udTug0nsBnmrKorp.JvjTuaaBrCc(hashSet_5);
							observableCollection_5.Add(q242udTug0nsBnmrKorp);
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
				string text2 = string.Format(Strings.Common_Msg_AddedSections, num);
				if (num2 > 0)
				{
					text2 += string.Format("\n" + Strings.Common_Msg_SkippedDuplicates, num2);
				}
				MessageBox.Show(text2, Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_NoValidStepValue, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_EnterStepThickness, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void WvqXISXDNG(ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, string string_0, string string_1, HashSet<string> hashSet_5)
	{
		if (!string.IsNullOrWhiteSpace(string_0) || !string.IsNullOrWhiteSpace(string_1))
		{
			string GlmT19w8SGW = (string_0 + string_1).Trim();
			if (!string.IsNullOrWhiteSpace(GlmT19w8SGW))
			{
				if (!observableCollection_5.Any((Q242udTug0nsBnmrKorp s) => s.SectionName.Equals(GlmT19w8SGW, StringComparison.OrdinalIgnoreCase)))
				{
					if (!hashSet_5.Contains(GlmT19w8SGW))
					{
						Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp = new Q242udTug0nsBnmrKorp(GlmT19w8SGW);
						q242udTug0nsBnmrKorp.JvjTuaaBrCc(hashSet_5);
						observableCollection_5.Add(q242udTug0nsBnmrKorp);
					}
					else
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_SectionExistsInProject, GlmT19w8SGW), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
				}
				else
				{
					MessageBox.Show(string.Format(Strings.Common_Msg_SectionInList, GlmT19w8SGW), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_InvalidSectionName, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_PleaseEnterPrefixSuffix, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void MUsXyWeqvR(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: Q242udTug0nsBnmrKorp tag }) || !(((Selector)MainTabControl).SelectedItem is TabItem tabItem))
		{
			return;
		}
		if (tabItem.Header.ToString() == "Dầm Bê Tông")
		{
			xqwXW8oisT(tag, BuiltInCategory.OST_StructuralFraming, lNq0xUX5Mc);
		}
		else if (tabItem.Header.ToString() == "Cột")
		{
			s5NXStvZXI(tag, BuiltInCategory.OST_StructuralColumns, VDG0mXoW2K);
		}
		else if (!(tabItem.Header.ToString() == "Móng"))
		{
			if (!(tabItem.Header.ToString() == "Sàn"))
			{
				if (tabItem.Header.ToString() == "Tường")
				{
					HvdXaRsEhn(tag, yg50cN2qV4);
				}
			}
			else
			{
				B2iXgXB0Ut(tag, b7t0N3Ty19);
			}
		}
		else
		{
			s5NXStvZXI(tag, BuiltInCategory.OST_StructuralFoundation, Cun0jMaH7Q);
		}
	}

	private void s5NXStvZXI(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, BuiltInCategory builtInCategory_0, HashSet<string> hashSet_5)
	{
		try
		{
			if (!(q242udTug0nsBnmrKorp_0.Status == "Đã tồn tại"))
			{
				if (builtInCategory_0 != BuiltInCategory.OST_StructuralFoundation)
				{
					FamilySymbol familySymbol = null;
					if (builtInCategory_0 == BuiltInCategory.OST_StructuralColumns)
					{
						familySymbol = (FamilySymbol)jkR03AVeHO;
					}
					if (familySymbol != null)
					{
						using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_CreateSectionTransaction, q242udTug0nsBnmrKorp_0.SectionName)))
						{
							transaction.Start();
							if (new FilteredElementCollector(aeC0CGIhtl).OfCategory(builtInCategory_0).WhereElementIsElementType().OfType<FamilySymbol>()
								.FirstOrDefault((FamilySymbol fs) => fs.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase)) == null)
							{
								if (!(familySymbol.Duplicate(q242udTug0nsBnmrKorp_0.SectionName) is FamilySymbol familySymbol_))
								{
									transaction.RollBack();
									MessageBox.Show(string.Format(Strings.Common_Msg_CannotCreateSection, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
								}
								else
								{
									if (builtInCategory_0 == BuiltInCategory.OST_StructuralColumns)
									{
										PFEX55GqtG(familySymbol_, q242udTug0nsBnmrKorp_0.SectionName);
									}
									transaction.Commit();
									hashSet_5.Add(q242udTug0nsBnmrKorp_0.SectionName);
									q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
								}
							}
							else
							{
								transaction.RollBack();
								q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
								MessageBox.Show(string.Format(Strings.Common_Msg_SectionExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
							}
							return;
						}
					}
					MessageBox.Show(Strings.Common_Msg_PleaseSelectFamily, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					kXwXqZX8w4(q242udTug0nsBnmrKorp_0, hashSet_5);
				}
			}
			else
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_SectionExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void xqwXW8oisT(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, BuiltInCategory builtInCategory_0, HashSet<string> hashSet_5)
	{
		try
		{
			if (!(q242udTug0nsBnmrKorp_0.Status == "Đã tồn tại"))
			{
				FamilySymbol xb80Tjtrwu = (FamilySymbol)Xb80Tjtrwu;
				if (xb80Tjtrwu != null)
				{
					using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_CreateSectionTransaction, q242udTug0nsBnmrKorp_0.SectionName)))
					{
						transaction.Start();
						if (new FilteredElementCollector(aeC0CGIhtl).OfCategory(builtInCategory_0).WhereElementIsElementType().OfType<FamilySymbol>()
							.FirstOrDefault((FamilySymbol fs) => fs.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase)) == null)
						{
							if (!(xb80Tjtrwu.Duplicate(q242udTug0nsBnmrKorp_0.SectionName) is FamilySymbol familySymbol_))
							{
								transaction.RollBack();
								MessageBox.Show(string.Format(Strings.Common_Msg_CannotCreateSection, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
							}
							else
							{
								IgKX8MMqbS(familySymbol_, q242udTug0nsBnmrKorp_0.SectionName);
								transaction.Commit();
								hashSet_5.Add(q242udTug0nsBnmrKorp_0.SectionName);
								q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
							}
						}
						else
						{
							transaction.RollBack();
							q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
							MessageBox.Show(string.Format(Strings.Common_Msg_SectionExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						return;
					}
				}
				MessageBox.Show(Strings.Common_Msg_PleaseSelectFamily, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_SectionExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void IgKX8MMqbS(FamilySymbol familySymbol_0, string string_0)
	{
		try
		{
			double? num = null;
			double? num2 = null;
			Match match = Regex.Match(string_0, "(\\d+(?:\\.\\d+)?)\\s*[xX×]\\s*(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
			if (match.Success)
			{
				if (double.TryParse(match.Groups[1].Value, out var result))
				{
					num = result / 304.8;
				}
				if (double.TryParse(match.Groups[2].Value, out var result2))
				{
					num2 = result2 / 304.8;
				}
			}
			Parameter parameter = familySymbol_0.LookupParameter("b");
			Parameter parameter2 = familySymbol_0.LookupParameter("h");
			if (parameter != null && !parameter.IsReadOnly && num.HasValue)
			{
				parameter.Set(num.Value);
			}
			if (parameter2 != null && !parameter2.IsReadOnly && num2.HasValue)
			{
				parameter2.Set(num2.Value);
			}
		}
		catch (Exception)
		{
		}
	}

	private void PFEX55GqtG(FamilySymbol familySymbol_0, string string_0)
	{
		try
		{
			double? num = null;
			double? num2 = null;
			Match match = Regex.Match(string_0, "(\\d+(?:\\.\\d+)?)\\s*[xX×]\\s*(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				Match match2 = Regex.Match(string_0, "(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
				if (match2.Success && double.TryParse(match2.Groups[1].Value, out var result))
				{
					num = result / 304.8;
				}
			}
			else
			{
				if (double.TryParse(match.Groups[1].Value, out var result2))
				{
					num = result2 / 304.8;
				}
				if (double.TryParse(match.Groups[2].Value, out var result3))
				{
					num2 = result3 / 304.8;
				}
			}
			Parameter parameter = familySymbol_0.LookupParameter("d") ?? familySymbol_0.LookupParameter("diameter");
			Parameter parameter2 = familySymbol_0.LookupParameter("b");
			Parameter parameter3 = familySymbol_0.LookupParameter("h");
			if (parameter == null || parameter.IsReadOnly || !num.HasValue)
			{
				if (parameter2 == null || parameter3 == null)
				{
					if (parameter2 != null && !parameter2.IsReadOnly && num.HasValue)
					{
						parameter2.Set(num.Value);
					}
					return;
				}
				if (num.HasValue && !parameter2.IsReadOnly)
				{
					parameter2.Set(num.Value);
				}
				if (num2.HasValue && !parameter3.IsReadOnly)
				{
					parameter3.Set(num2.Value);
				}
				else if (num.HasValue && !parameter3.IsReadOnly)
				{
					parameter3.Set(num.Value);
				}
			}
			else
			{
				parameter.Set(num.Value);
			}
		}
		catch (Exception)
		{
		}
	}

	private double? U1IXuqdGJ0(string string_0)
	{
		try
		{
			Match match = Regex.Match(string_0, "(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
			if (match.Success && double.TryParse(match.Groups[1].Value, out var result))
			{
				return result / 304.8;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void PwjX1WgMow(FamilySymbol familySymbol_0, double double_0)
	{
		try
		{
			Parameter parameter = familySymbol_0.LookupParameter("THICKNESS") ?? familySymbol_0.LookupParameter("Thickness") ?? familySymbol_0.LookupParameter("thickness") ?? familySymbol_0.LookupParameter("Width") ?? familySymbol_0.LookupParameter("width");
			if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
			{
				parameter.Set(double_0);
			}
		}
		catch (Exception)
		{
		}
	}

	private void XGgX7N5kKy(FloorType floorType_0, double double_0)
	{
		try
		{
			bool flag = false;
			Parameter parameter = ((Element)floorType_0).get_Parameter(BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
			if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
			{
				parameter.Set(double_0);
				flag = true;
			}
			if (!flag)
			{
				parameter = ((Element)floorType_0).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					parameter.Set(double_0);
					flag = true;
				}
			}
			if (!flag)
			{
				try
				{
					CompoundStructure compoundStructure = floorType_0.GetCompoundStructure();
					if (compoundStructure != null)
					{
						IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
						if (layers != null && layers.Count > 0)
						{
							int num = -1;
							for (int i = 0; i < layers.Count; i++)
							{
								if (layers[i].Function == MaterialFunctionAssignment.Structure)
								{
									num = i;
									break;
								}
							}
							if (num >= 0)
							{
								List<CompoundStructureLayer> list = new List<CompoundStructureLayer>();
								for (int j = 0; j < layers.Count; j++)
								{
									double width = ((j != num) ? layers[j].Width : double_0);
									list.Add(new CompoundStructureLayer(width, layers[j].Function, layers[j].MaterialId));
								}
								compoundStructure.SetLayers(list);
								floorType_0.SetCompoundStructure(compoundStructure);
								flag = true;
							}
							else
							{
								ElementId elementId = ElementId.InvalidElementId;
								try
								{
									Material material = (from m in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(Material)).OfType<Material>()
										where m.Name.IndexOf("concrete", StringComparison.OrdinalIgnoreCase) >= 0 || m.Name.IndexOf("betong", StringComparison.OrdinalIgnoreCase) >= 0 || m.Name.IndexOf("bê tông", StringComparison.OrdinalIgnoreCase) >= 0
										select m).FirstOrDefault();
									if (material != null)
									{
										elementId = material.Id;
									}
									else
									{
										foreach (CompoundStructureLayer item in layers)
										{
											if (item.MaterialId != ElementId.InvalidElementId)
											{
												elementId = item.MaterialId;
												break;
											}
										}
										if (elementId == ElementId.InvalidElementId)
										{
											Material material2 = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(Material)).OfType<Material>().FirstOrDefault();
											if (material2 != null)
											{
												elementId = material2.Id;
											}
										}
									}
								}
								catch
								{
								}
								List<CompoundStructureLayer> list2 = new List<CompoundStructureLayer>();
								foreach (CompoundStructureLayer item2 in layers)
								{
									if (item2.Function != MaterialFunctionAssignment.StructuralDeck)
									{
										list2.Add(new CompoundStructureLayer(item2.Width, item2.Function, item2.MaterialId));
									}
								}
								int index = ((list2.Count > 0) ? (list2.Count / 2) : 0);
								list2.Insert(index, new CompoundStructureLayer(double_0, MaterialFunctionAssignment.Structure, elementId));
								compoundStructure.SetLayers(list2);
								floorType_0.SetCompoundStructure(compoundStructure);
								flag = true;
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
			if (flag)
			{
				return;
			}
			foreach (Parameter parameter2 in floorType_0.Parameters)
			{
				if (parameter2 != null && parameter2.Definition?.Name != null)
				{
					string name = parameter2.Definition.Name;
					if ((name.IndexOf("thickness", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("width", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("THICKNESS", StringComparison.OrdinalIgnoreCase) >= 0 || name.Equals("Default Thickness", StringComparison.OrdinalIgnoreCase)) && parameter2.StorageType == StorageType.Double && !parameter2.IsReadOnly)
					{
						parameter2.Set(double_0);
						flag = true;
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void MLjXOXFvSY(WallType wallType_0, double double_0)
	{
		try
		{
			bool flag = false;
			try
			{
				CompoundStructure compoundStructure = wallType_0.GetCompoundStructure();
				if (compoundStructure != null)
				{
					IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
					if (layers != null && layers.Count > 0)
					{
						double num = 0.0;
						foreach (CompoundStructureLayer item in layers)
						{
							num += Math.Abs(item.Width);
						}
						if (!(Math.Abs(num - double_0) <= 0.001) && num > 0.001)
						{
							double num2 = double_0 / num;
							List<CompoundStructureLayer> list = new List<CompoundStructureLayer>();
							foreach (CompoundStructureLayer item2 in layers)
							{
								double width = item2.Width * num2;
								list.Add(new CompoundStructureLayer(width, item2.Function, item2.MaterialId));
							}
							compoundStructure.SetLayers(list);
							wallType_0.SetCompoundStructure(compoundStructure);
							flag = true;
						}
						else
						{
							flag = true;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			if (flag)
			{
				return;
			}
			foreach (Parameter parameter in wallType_0.Parameters)
			{
				if (parameter != null && parameter.Definition?.Name != null)
				{
					string name = parameter.Definition.Name;
					if ((name.IndexOf("thickness", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("THICKNESS", StringComparison.OrdinalIgnoreCase) >= 0) && parameter.StorageType == StorageType.Double && !parameter.IsReadOnly)
					{
						parameter.Set(double_0);
						flag = true;
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void kXwXqZX8w4(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, HashSet<string> hashSet_5)
	{
		try
		{
			if (!(q242udTug0nsBnmrKorp_0.Status == "Đã tồn tại"))
			{
				using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_CreateFoundationType, q242udTug0nsBnmrKorp_0.SectionName)))
				{
					transaction.Start();
					if (new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().FirstOrDefault((FloorType ft) => ft.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase)) == null)
					{
						FloorType floorType = null;
						if (Scv0ZwoSj3 != null && Scv0ZwoSj3.IsValidObject)
						{
							floorType = (FloorType)Scv0ZwoSj3;
						}
						if (floorType == null)
						{
							floorType = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
							{
								try
								{
									return ft.IsFoundationSlab;
								}
								catch
								{
									return ft.Name.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0 || ft.FamilyName.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0;
								}
							})
								.FirstOrDefault();
						}
						if (floorType == null || !floorType.IsValidObject)
						{
							transaction.RollBack();
							MessageBox.Show(Strings.Common_Msg_NoFoundationSlabTemplate, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else if (!(floorType.Duplicate(q242udTug0nsBnmrKorp_0.SectionName) is FloorType { IsValidObject: not false } floorType2))
						{
							transaction.RollBack();
							MessageBox.Show(string.Format(Strings.Common_Msg_CannotCreateFoundationType, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
						}
						else
						{
							double? num = q242udTug0nsBnmrKorp_0.Thickness ?? U1IXuqdGJ0(q242udTug0nsBnmrKorp_0.SectionName);
							if (num.HasValue)
							{
								XGgX7N5kKy(floorType2, num.Value);
							}
							transaction.Commit();
							hashSet_5.Add(q242udTug0nsBnmrKorp_0.SectionName);
							q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
						}
					}
					else
					{
						transaction.RollBack();
						q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
						MessageBox.Show(string.Format(Strings.Common_Msg_FoundationTypeExistsDup, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return;
				}
			}
			MessageBox.Show(string.Format(Strings.Common_Msg_FoundationTypeExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void B2iXgXB0Ut(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, HashSet<string> hashSet_5)
	{
		try
		{
			if (!(q242udTug0nsBnmrKorp_0.Status == "Đã tồn tại"))
			{
				using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_CreateFloorType, q242udTug0nsBnmrKorp_0.SectionName)))
				{
					transaction.Start();
					if (new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().FirstOrDefault((FloorType ft) => ft.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase)) == null)
					{
						FloorType floorType = null;
						if (UJA0PMAS8B != null && UJA0PMAS8B.IsValidObject)
						{
							floorType = (FloorType)UJA0PMAS8B;
						}
						if (floorType == null)
						{
							List<FloorType> source = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
							{
								try
								{
									if (ft.IsFoundationSlab)
									{
										return false;
									}
								}
								catch
								{
								}
								return ft.Name.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) < 0 && ft.FamilyName.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) < 0;
							})
								.ToList();
							floorType = source.FirstOrDefault((FloorType ft) =>
							{
								try
								{
									CompoundStructure compoundStructure = ft.GetCompoundStructure();
									if (compoundStructure != null)
									{
										IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
										if (layers != null)
										{
											return layers.Cast<CompoundStructureLayer>().Any((CompoundStructureLayer layer) => layer.Function == MaterialFunctionAssignment.Structure);
										}
									}
								}
								catch
								{
								}
								return false;
							}) ?? source.FirstOrDefault();
						}
						if (floorType == null || !floorType.IsValidObject)
						{
							transaction.RollBack();
							MessageBox.Show(Strings.Common_Msg_NoFloorTemplate, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else if (!(floorType.Duplicate(q242udTug0nsBnmrKorp_0.SectionName) is FloorType { IsValidObject: not false } floorType2))
						{
							transaction.RollBack();
							MessageBox.Show(string.Format(Strings.Common_Msg_CannotCreateFloorType, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
						}
						else
						{
							double? num = q242udTug0nsBnmrKorp_0.Thickness ?? U1IXuqdGJ0(q242udTug0nsBnmrKorp_0.SectionName);
							if (num.HasValue)
							{
								XGgX7N5kKy(floorType2, num.Value);
							}
							transaction.Commit();
							hashSet_5.Add(q242udTug0nsBnmrKorp_0.SectionName);
							q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
						}
					}
					else
					{
						transaction.RollBack();
						q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
						MessageBox.Show(string.Format(Strings.Common_Msg_FloorTypeExistsDup, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return;
				}
			}
			MessageBox.Show(string.Format(Strings.Common_Msg_FloorTypeExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void HvdXaRsEhn(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, HashSet<string> hashSet_5)
	{
		try
		{
			if (!(q242udTug0nsBnmrKorp_0.Status == "Đã tồn tại"))
			{
				using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_CreateWallType, q242udTug0nsBnmrKorp_0.SectionName)))
				{
					transaction.Start();
					if (new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(WallType)).OfType<WallType>().FirstOrDefault((WallType wt) => wt.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase)) == null)
					{
						WallType wallType = null;
						if (l0E0RqsvFr != null && l0E0RqsvFr.IsValidObject)
						{
							wallType = (WallType)l0E0RqsvFr;
						}
						if (wallType == null)
						{
							wallType = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(WallType)).OfType<WallType>().FirstOrDefault();
						}
						if (wallType == null || !wallType.IsValidObject)
						{
							transaction.RollBack();
							MessageBox.Show(Strings.Common_Msg_NoWallTemplate, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else if (!(wallType.Duplicate(q242udTug0nsBnmrKorp_0.SectionName) is WallType { IsValidObject: not false } wallType2))
						{
							transaction.RollBack();
							MessageBox.Show(string.Format(Strings.Common_Msg_CannotCreateWallType, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
						}
						else
						{
							double? num = q242udTug0nsBnmrKorp_0.Thickness ?? U1IXuqdGJ0(q242udTug0nsBnmrKorp_0.SectionName);
							if (num.HasValue)
							{
								MLjXOXFvSY(wallType2, num.Value);
							}
							transaction.Commit();
							hashSet_5.Add(q242udTug0nsBnmrKorp_0.SectionName);
							q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
						}
					}
					else
					{
						transaction.RollBack();
						q242udTug0nsBnmrKorp_0.JvjTuaaBrCc(hashSet_5);
						MessageBox.Show(string.Format(Strings.Common_Msg_WallTypeExistsDup, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return;
				}
			}
			MessageBox.Show(string.Format(Strings.Common_Msg_WallTypeExists, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void uWwXKUMf80(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)MainTabControl).SelectedItem is TabItem tabItem) || MessageBox.Show("Bạn có chắc chắn muốn tạo tất cả các tiết diện chưa tồn tại trong danh sách?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			int num = 0;
			int num2 = 0;
			if (!(tabItem.Header.ToString() == "Dầm Bê Tông"))
			{
				if (tabItem.Header.ToString() == "Cột")
				{
					foreach (Q242udTug0nsBnmrKorp item in ei20eaFDoH.Where((Q242udTug0nsBnmrKorp s) => s.Status != "Đã tồn tại"))
					{
						try
						{
							s5NXStvZXI(item, BuiltInCategory.OST_StructuralColumns, VDG0mXoW2K);
							if (item.Status == "Đã tồn tại")
							{
								num++;
							}
						}
						catch
						{
							num2++;
						}
					}
				}
				else if (tabItem.Header.ToString() == "Móng")
				{
					foreach (Q242udTug0nsBnmrKorp item2 in sve0ldvkDH.Where((Q242udTug0nsBnmrKorp s) => s.Status != "Đã tồn tại"))
					{
						try
						{
							kXwXqZX8w4(item2, Cun0jMaH7Q);
							if (item2.Status == "Đã tồn tại")
							{
								num++;
							}
						}
						catch
						{
							num2++;
						}
					}
				}
				else if (tabItem.Header.ToString() == "Sàn")
				{
					foreach (Q242udTug0nsBnmrKorp item3 in GXc0Me34kS.Where((Q242udTug0nsBnmrKorp s) => s.Status != "Đã tồn tại"))
					{
						try
						{
							B2iXgXB0Ut(item3, b7t0N3Ty19);
							if (item3.Status == "Đã tồn tại")
							{
								num++;
							}
						}
						catch
						{
							num2++;
						}
					}
				}
				else if (tabItem.Header.ToString() == "Tường")
				{
					foreach (Q242udTug0nsBnmrKorp item4 in OHU0916dTX.Where((Q242udTug0nsBnmrKorp s) => s.Status != "Đã tồn tại"))
					{
						try
						{
							HvdXaRsEhn(item4, yg50cN2qV4);
							if (item4.Status == "Đã tồn tại")
							{
								num++;
							}
						}
						catch
						{
							num2++;
						}
					}
				}
			}
			else
			{
				foreach (Q242udTug0nsBnmrKorp item5 in WKt0i6Fylk.Where((Q242udTug0nsBnmrKorp s) => s.Status != "Đã tồn tại"))
				{
					try
					{
						xqwXW8oisT(item5, BuiltInCategory.OST_StructuralFraming, lNq0xUX5Mc);
						if (item5.Status == "Đã tồn tại")
						{
							num++;
						}
					}
					catch
					{
						num2++;
					}
				}
			}
			MessageBox.Show($"Hoàn tất:\n✓ Đã tạo: {num} tiết diện\n⚠ Bỏ qua: {num2} tiết diện", Strings.Common_Dialog_Result, MessageBoxButton.OK, (num > 0) ? MessageBoxImage.Asterisk : MessageBoxImage.Exclamation);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void xDaXEooB2y(DataGridCellEditEndingEventArgs dataGridCellEditEndingEventArgs_0, HashSet<string> hashSet_5)
	{
		if (!(dataGridCellEditEndingEventArgs_0.EditingElement is System.Windows.Controls.TextBox textBox))
		{
			return;
		}
		object item = dataGridCellEditEndingEventArgs_0.Row.Item;
		Q242udTug0nsBnmrKorp dO5T1DVnbk4 = item as Q242udTug0nsBnmrKorp;
		if (dO5T1DVnbk4 == null)
		{
			return;
		}
		string text = textBox.Text;
		object obj;
		if (text != null)
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0048;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0048;
		IL_0048:
		string FUlT1baW1T5 = (string)obj;
		if (!string.IsNullOrEmpty(FUlT1baW1T5))
		{
			if (FUlT1baW1T5 != dO5T1DVnbk4.SectionName)
			{
				ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection = aMCX4Osh6b(dO5T1DVnbk4);
				if (observableCollection == null || !observableCollection.Any((Q242udTug0nsBnmrKorp s) => s != dO5T1DVnbk4 && s.SectionName.Equals(FUlT1baW1T5, StringComparison.OrdinalIgnoreCase)))
				{
					dO5T1DVnbk4.SectionName = FUlT1baW1T5;
					dO5T1DVnbk4.JvjTuaaBrCc(hashSet_5);
				}
				else
				{
					MessageBox.Show(string.Format(Strings.Common_Msg_SectionExistsInList, FUlT1baW1T5), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					dataGridCellEditEndingEventArgs_0.Cancel = true;
				}
			}
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_SectionNameEmpty, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			dataGridCellEditEndingEventArgs_0.Cancel = true;
		}
	}

	private ObservableCollection<Q242udTug0nsBnmrKorp>? aMCX4Osh6b(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0)
	{
		if (!WKt0i6Fylk.Contains(q242udTug0nsBnmrKorp_0))
		{
			if (!ei20eaFDoH.Contains(q242udTug0nsBnmrKorp_0))
			{
				if (!sve0ldvkDH.Contains(q242udTug0nsBnmrKorp_0))
				{
					if (!GXc0Me34kS.Contains(q242udTug0nsBnmrKorp_0))
					{
						if (!OHU0916dTX.Contains(q242udTug0nsBnmrKorp_0))
						{
							return null;
						}
						return OHU0916dTX;
					}
					return GXc0Me34kS;
				}
				return sve0ldvkDH;
			}
			return ei20eaFDoH;
		}
		return WKt0i6Fylk;
	}

	private void IdiXoF8AsS(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)MainTabControl).SelectedItem is TabItem tabItem))
		{
			return;
		}
		DataGrid dataGrid = null;
		ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection = null;
		HashSet<string> hashSet = null;
		BuiltInCategory? builtInCategory = null;
		bool flag = false;
		if (tabItem.Header.ToString() == "Dầm Bê Tông")
		{
			dataGrid = (DataGrid)ConcreteBeamDataGrid;
			observableCollection = WKt0i6Fylk;
			hashSet = lNq0xUX5Mc;
			builtInCategory = BuiltInCategory.OST_StructuralFraming;
		}
		else if (!(tabItem.Header.ToString() == "Cột"))
		{
			if (tabItem.Header.ToString() == "Móng")
			{
				dataGrid = (DataGrid)FoundationDataGrid;
				observableCollection = sve0ldvkDH;
				hashSet = Cun0jMaH7Q;
				flag = true;
			}
			else if (tabItem.Header.ToString() == "Sàn")
			{
				dataGrid = (DataGrid)SlabDataGrid;
				observableCollection = GXc0Me34kS;
				hashSet = b7t0N3Ty19;
				flag = true;
			}
			else if (tabItem.Header.ToString() == "Tường")
			{
				dataGrid = (DataGrid)WallDataGrid;
				observableCollection = OHU0916dTX;
				hashSet = yg50cN2qV4;
				flag = true;
			}
		}
		else
		{
			dataGrid = (DataGrid)ColumnDataGrid;
			observableCollection = ei20eaFDoH;
			hashSet = VDG0mXoW2K;
			builtInCategory = BuiltInCategory.OST_StructuralColumns;
		}
		if (dataGrid == null || observableCollection == null || hashSet == null)
		{
			return;
		}
		List<Q242udTug0nsBnmrKorp> list = (from Q242udTug0nsBnmrKorp item in dataGrid.SelectedItems
			where item.Status == "Đã tồn tại"
			select item).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show(Strings.Common_Msg_SelectExistingSectionToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {list.Count} tiết diện đã chọn?\n\nLưu ý: Thao tác này không thể hoàn tác.", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				int num = 0;
				int num2 = 0;
				foreach (Q242udTug0nsBnmrKorp item in list)
				{
					try
					{
						if (!flag)
						{
							if (builtInCategory.HasValue)
							{
								nFjXFEuyTM(item, builtInCategory.Value, hashSet, observableCollection, bool_2: false);
							}
						}
						else if (!(tabItem.Header.ToString() == "Tường"))
						{
							if (tabItem.Header.ToString() == "Móng")
							{
								Rw7XYPyKhP(item, hashSet, observableCollection, bool_2: false);
							}
							else
							{
								g2OXdq8eU5(item, hashSet, observableCollection, bool_2: false);
							}
						}
						else
						{
							kL5XpmfJ5G(item, hashSet, observableCollection, bool_2: false);
						}
						num++;
					}
					catch
					{
						num2++;
					}
				}
				string text = string.Format(Strings.Common_Msg_DeletedSections, num);
				if (num2 > 0)
				{
					text += $"\nKhông thể xóa {num2} tiết diện.";
				}
				MessageBox.Show(text, Strings.Common_Dialog_Result, MessageBoxButton.OK, (num <= 0) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void E8cXkH1ViY(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)MainTabControl).SelectedItem is TabItem tabItem))
		{
			return;
		}
		DataGrid dataGrid = null;
		ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection = null;
		HashSet<string> hashSet = null;
		BuiltInCategory? builtInCategory = null;
		bool flag = false;
		if (tabItem.Header.ToString() == "Dầm Bê Tông")
		{
			dataGrid = (DataGrid)ConcreteBeamDataGrid;
			observableCollection = WKt0i6Fylk;
			hashSet = lNq0xUX5Mc;
			builtInCategory = BuiltInCategory.OST_StructuralFraming;
		}
		else if (!(tabItem.Header.ToString() == "Cột"))
		{
			if (!(tabItem.Header.ToString() == "Móng"))
			{
				if (tabItem.Header.ToString() == "Sàn")
				{
					dataGrid = (DataGrid)SlabDataGrid;
					observableCollection = GXc0Me34kS;
					hashSet = b7t0N3Ty19;
					flag = true;
				}
				else if (tabItem.Header.ToString() == "Tường")
				{
					dataGrid = (DataGrid)WallDataGrid;
					observableCollection = OHU0916dTX;
					hashSet = yg50cN2qV4;
					flag = true;
				}
			}
			else
			{
				dataGrid = (DataGrid)FoundationDataGrid;
				observableCollection = sve0ldvkDH;
				hashSet = Cun0jMaH7Q;
				flag = true;
			}
		}
		else
		{
			dataGrid = (DataGrid)ColumnDataGrid;
			observableCollection = ei20eaFDoH;
			hashSet = VDG0mXoW2K;
			builtInCategory = BuiltInCategory.OST_StructuralColumns;
		}
		if (dataGrid == null || observableCollection == null || hashSet == null)
		{
			return;
		}
		List<Q242udTug0nsBnmrKorp> list = (from Q242udTug0nsBnmrKorp item in dataGrid.SelectedItems
			where item.Status != "Đã tồn tại"
			select item).ToList();
		if (list.Count != 0)
		{
			if (MessageBox.Show($"Bạn có chắc chắn muốn tạo {list.Count} tiết diện đã chọn?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				int num = 0;
				int num2 = 0;
				foreach (Q242udTug0nsBnmrKorp item in list)
				{
					try
					{
						if (!flag)
						{
							if (!(tabItem.Header.ToString() == "Dầm Bê Tông") || !builtInCategory.HasValue)
							{
								if (builtInCategory.HasValue)
								{
									s5NXStvZXI(item, builtInCategory.Value, hashSet);
								}
							}
							else
							{
								xqwXW8oisT(item, builtInCategory.Value, hashSet);
							}
						}
						else if (tabItem.Header.ToString() == "Tường")
						{
							HvdXaRsEhn(item, hashSet);
						}
						else if (!(tabItem.Header.ToString() == "Móng"))
						{
							B2iXgXB0Ut(item, hashSet);
						}
						else
						{
							kXwXqZX8w4(item, hashSet);
						}
						if (item.Status == "Đã tồn tại")
						{
							num++;
						}
					}
					catch
					{
						num2++;
					}
				}
				string text = string.Format(Strings.Common_Msg_CreatedSections, num);
				if (num2 > 0)
				{
					text += $"\nKhông thể tạo {num2} tiết diện.";
				}
				MessageBox.Show(text, Strings.Common_Dialog_Result, MessageBoxButton.OK, (num <= 0) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show(Strings.Common_Msg_SelectSectionToCreate, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void ERMXAYP1dF(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: Q242udTug0nsBnmrKorp tag }))
		{
			return;
		}
		if (tag.Status != "Đã tồn tại")
		{
			MessageBox.Show(Strings.Common_Msg_OnlyDeleteExisting, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn xóa tiết diện '" + tag.SectionName + "'?\n\nLưu ý: Thao tác này không thể hoàn tác.", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes || !(((Selector)MainTabControl).SelectedItem is TabItem tabItem))
			{
				return;
			}
			try
			{
				if (tabItem.Header.ToString() == "Dầm Bê Tông")
				{
					nFjXFEuyTM(tag, BuiltInCategory.OST_StructuralFraming, lNq0xUX5Mc, WKt0i6Fylk);
				}
				else if (!(tabItem.Header.ToString() == "Cột"))
				{
					if (tabItem.Header.ToString() == "Móng")
					{
						Rw7XYPyKhP(tag, Cun0jMaH7Q, sve0ldvkDH);
					}
					else if (!(tabItem.Header.ToString() == "Sàn"))
					{
						if (tabItem.Header.ToString() == "Tường")
						{
							kL5XpmfJ5G(tag, yg50cN2qV4, OHU0916dTX);
						}
					}
					else
					{
						g2OXdq8eU5(tag, b7t0N3Ty19, GXc0Me34kS);
					}
				}
				else
				{
					nFjXFEuyTM(tag, BuiltInCategory.OST_StructuralColumns, VDG0mXoW2K, ei20eaFDoH);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void nFjXFEuyTM(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, BuiltInCategory builtInCategory_0, HashSet<string> hashSet_5, ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, bool bool_2 = true)
	{
		try
		{
			if (builtInCategory_0 != BuiltInCategory.OST_StructuralFoundation)
			{
				FamilySymbol NYsT1hfspOj = new FilteredElementCollector(aeC0CGIhtl).OfCategory(builtInCategory_0).WhereElementIsElementType().OfType<FamilySymbol>()
					.FirstOrDefault((FamilySymbol fs) => fs.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase));
				if (NYsT1hfspOj == null)
				{
					if (bool_2)
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_SectionNotFoundInProject, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					throw new InvalidOperationException("Không tìm thấy tiết diện '" + q242udTug0nsBnmrKorp_0.SectionName + "'");
				}
				List<Element> list = (from e in new FilteredElementCollector(aeC0CGIhtl).OfCategory(builtInCategory_0).WhereElementIsNotElementType()
					where e.GetTypeId() == NYsT1hfspOj.Id
					select e).ToList();
				if (((list.Count > 0) & bool_2) && MessageBox.Show($"Tiết diện '{q242udTug0nsBnmrKorp_0.SectionName}' đang được sử dụng bởi {list.Count} đối tượng.\n\nBạn có muốn xóa tiết diện này không?", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
				{
					throw new InvalidOperationException(Strings.Common_Msg_UserCancelledDelete);
				}
				using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_DeleteSection, q242udTug0nsBnmrKorp_0.SectionName)))
				{
					transaction.Start();
					aeC0CGIhtl.Delete(NYsT1hfspOj.Id);
					transaction.Commit();
				}
				hashSet_5.Remove(q242udTug0nsBnmrKorp_0.SectionName);
				observableCollection_5.Remove(q242udTug0nsBnmrKorp_0);
				if (bool_2)
				{
					MessageBox.Show(string.Format(Strings.Common_Msg_DeletedSectionSuccess, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			else
			{
				Rw7XYPyKhP(q242udTug0nsBnmrKorp_0, hashSet_5, observableCollection_5, bool_2);
			}
		}
		catch (Exception ex)
		{
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			throw;
		}
	}

	private void Rw7XYPyKhP(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, HashSet<string> hashSet_5, ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, bool bool_2 = true)
	{
		try
		{
			FloorType KcqT1rmK2cI = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().FirstOrDefault((FloorType ft) => ft.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase));
			if (KcqT1rmK2cI != null)
			{
				List<Element> list = (from e in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(Floor))
					where e.GetTypeId() == KcqT1rmK2cI.Id
					select e).ToList();
				if (!((list.Count > 0) & bool_2) || MessageBox.Show($"Loại móng '{q242udTug0nsBnmrKorp_0.SectionName}' đang được sử dụng bởi {list.Count} đối tượng.\n\nBạn có muốn xóa loại móng này không?", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_DeleteFoundationType, q242udTug0nsBnmrKorp_0.SectionName)))
					{
						transaction.Start();
						aeC0CGIhtl.Delete(KcqT1rmK2cI.Id);
						transaction.Commit();
					}
					hashSet_5.Remove(q242udTug0nsBnmrKorp_0.SectionName);
					observableCollection_5.Remove(q242udTug0nsBnmrKorp_0);
					if (bool_2)
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_DeletedFoundation, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return;
				}
				throw new InvalidOperationException(Strings.Common_Msg_UserCancelledDelete);
			}
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_FoundationNotFound, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			throw new InvalidOperationException("Không tìm thấy loại móng '" + q242udTug0nsBnmrKorp_0.SectionName + "'");
		}
		catch (Exception ex)
		{
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			throw;
		}
	}

	private void g2OXdq8eU5(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, HashSet<string> hashSet_5, ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, bool bool_2 = true)
	{
		try
		{
			FloorType KTXT1fgwF4g = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(FloorType)).OfType<FloorType>().FirstOrDefault((FloorType ft) => ft.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase));
			if (KTXT1fgwF4g != null)
			{
				List<Element> list = (from e in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(Floor))
					where e.GetTypeId() == KTXT1fgwF4g.Id
					select e).ToList();
				if (!((list.Count > 0) & bool_2) || MessageBox.Show($"Loại sàn '{q242udTug0nsBnmrKorp_0.SectionName}' đang được sử dụng bởi {list.Count} đối tượng.\n\nBạn có muốn xóa loại sàn này không?", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_DeleteFloorType, q242udTug0nsBnmrKorp_0.SectionName)))
					{
						transaction.Start();
						aeC0CGIhtl.Delete(KTXT1fgwF4g.Id);
						transaction.Commit();
					}
					hashSet_5.Remove(q242udTug0nsBnmrKorp_0.SectionName);
					observableCollection_5.Remove(q242udTug0nsBnmrKorp_0);
					if (bool_2)
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_DeletedFloor, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return;
				}
				throw new InvalidOperationException(Strings.Common_Msg_UserCancelledDelete);
			}
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_FloorNotFound, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			throw new InvalidOperationException("Không tìm thấy loại sàn '" + q242udTug0nsBnmrKorp_0.SectionName + "'");
		}
		catch (Exception ex)
		{
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			throw;
		}
	}

	private void kL5XpmfJ5G(Q242udTug0nsBnmrKorp q242udTug0nsBnmrKorp_0, HashSet<string> hashSet_5, ObservableCollection<Q242udTug0nsBnmrKorp> observableCollection_5, bool bool_2 = true)
	{
		try
		{
			WallType MBvT1W7iNaA = new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(WallType)).OfType<WallType>().FirstOrDefault((WallType wt) => wt.Name.Equals(q242udTug0nsBnmrKorp_0.SectionName, StringComparison.OrdinalIgnoreCase));
			if (MBvT1W7iNaA != null)
			{
				List<Element> list = (from e in new FilteredElementCollector(aeC0CGIhtl).OfClass(typeof(Wall))
					where e.GetTypeId() == MBvT1W7iNaA.Id
					select e).ToList();
				if (!((list.Count > 0) & bool_2) || MessageBox.Show($"Loại tường '{q242udTug0nsBnmrKorp_0.SectionName}' đang được sử dụng bởi {list.Count} đối tượng.\n\nBạn có muốn xóa loại tường này không?", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					using (Transaction transaction = new Transaction(aeC0CGIhtl, string.Format(Strings.Common_Msg_DeleteWallType, q242udTug0nsBnmrKorp_0.SectionName)))
					{
						transaction.Start();
						aeC0CGIhtl.Delete(MBvT1W7iNaA.Id);
						transaction.Commit();
					}
					hashSet_5.Remove(q242udTug0nsBnmrKorp_0.SectionName);
					observableCollection_5.Remove(q242udTug0nsBnmrKorp_0);
					if (bool_2)
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_DeletedWall, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return;
				}
				throw new InvalidOperationException(Strings.Common_Msg_UserCancelledDelete);
			}
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_WallNotFound, q242udTug0nsBnmrKorp_0.SectionName), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			throw new InvalidOperationException("Không tìm thấy loại tường '" + q242udTug0nsBnmrKorp_0.SectionName + "'");
		}
		catch (Exception ex)
		{
			if (bool_2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			throw;
		}
	}

	private void fk8XtdLIsU(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private void iQZXzyVkxX(object? sender, DataGridCellEditEndingEventArgs e)
	{
		xDaXEooB2y(e, lNq0xUX5Mc);
	}

	[CompilerGenerated]
	private void n5b0Vd8bGV(object? sender, DataGridCellEditEndingEventArgs e)
	{
		xDaXEooB2y(e, VDG0mXoW2K);
	}

	[CompilerGenerated]
	private void iZn0nXqRkt(object? sender, DataGridCellEditEndingEventArgs e)
	{
		xDaXEooB2y(e, Cun0jMaH7Q);
	}

	[CompilerGenerated]
	private void CBL0shEFjB(object? sender, DataGridCellEditEndingEventArgs e)
	{
		xDaXEooB2y(e, b7t0N3Ty19);
	}

	[CompilerGenerated]
	private void Lra0HRMDEp(object? sender, DataGridCellEditEndingEventArgs e)
	{
		xDaXEooB2y(e, yg50cN2qV4);
	}

	internal static bool QKgIg3h1vYh9RlLSQj2v()
	{
		return NtBCPnh1bWBOOdSopI5m == null;
	}
}
