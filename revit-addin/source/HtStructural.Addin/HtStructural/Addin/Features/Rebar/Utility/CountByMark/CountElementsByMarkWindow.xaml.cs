using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.CountByMark;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class CountElementsByMarkWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	public class CT8vZmTOqyiKWECND6j7 : INotifyPropertyChanged
	{
		private int xaoTOKbOJLV;

		private string EGtTOE1VULP = "0";

		[CompilerGenerated]
		private string UK4TO4RluFJ = string.Empty;

		[CompilerGenerated]
		private string L0xTOogANql = "-";

		[CompilerGenerated]
		private bool lICTOkDG8ha;

		[CompilerGenerated]
		private bool SlOTOAJGbaV;

		internal static object gMT1QcrbGpRWNybp2DIA;

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return UK4TO4RluFJ;
			}
			[CompilerGenerated]
			set
			{
				UK4TO4RluFJ = value;
			}
		}

		public string Level
		{
			[CompilerGenerated]
			get
			{
				return L0xTOogANql;
			}
			[CompilerGenerated]
			set
			{
				L0xTOogANql = value;
			}
		}

		public int Count
		{
			get
			{
				return xaoTOKbOJLV;
			}
			set
			{
				int num = (xaoTOKbOJLV = ((value >= 0) ? value : 0));
				EGtTOE1VULP = num.ToString();
				iWfTOaIVQ0c("Count");
				iWfTOaIVQ0c("CountText");
			}
		}

		public string CountText
		{
			get
			{
				return EGtTOE1VULP;
			}
			set
			{
				EGtTOE1VULP = value ?? string.Empty;
				if (int.TryParse(EGtTOE1VULP.Trim(), out var result) && result >= 0)
				{
					xaoTOKbOJLV = result;
					iWfTOaIVQ0c("Count");
				}
				iWfTOaIVQ0c("CountText");
			}
		}

		public bool IsColumn
		{
			[CompilerGenerated]
			get
			{
				return lICTOkDG8ha;
			}
			[CompilerGenerated]
			set
			{
				lICTOkDG8ha = value;
			}
		}

		public bool IsFloor
		{
			[CompilerGenerated]
			get
			{
				return SlOTOAJGbaV;
			}
			[CompilerGenerated]
			set
			{
				SlOTOAJGbaV = value;
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public void jO8TOgc8501()
		{
			string text = xaoTOKbOJLV.ToString();
			if (EGtTOE1VULP != text)
			{
				EGtTOE1VULP = text;
				iWfTOaIVQ0c("CountText");
			}
		}

		protected void iWfTOaIVQ0c(string string_3)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
		}

		internal static bool YyR7VErbhlwKRk0w0NXZ()
		{
			return gMT1QcrbGpRWNybp2DIA == null;
		}
	}

	private readonly UIDocument WFZS6fCGni;

	private readonly Document nGoSrVFmhj;

	private List<CT8vZmTOqyiKWECND6j7> OdMSXp0Msl = new List<CT8vZmTOqyiKWECND6j7>();

	private readonly ElementId pCqS0eDkPs = new ElementId(BuiltInCategory.OST_StructuralColumns);

	private readonly ElementId reZS2syEV5 = new ElementId(BuiltInCategory.OST_StructuralFraming);

	private readonly ElementId QFKSfYOBYi = new ElementId(BuiltInCategory.OST_Floors);

	private readonly ElementId EdSSImTopR = new ElementId(BuiltInCategory.OST_StructuralFoundation);

	private readonly ElementId o64SymILoT = new ElementId(BuiltInCategory.OST_Walls);

	private readonly ElementId fZZSSCkkLK = new ElementId(BuiltInCategory.OST_GenericModel);

	private bool cktSW4WroM;

	private static object RgBoCIh7UVUGKW4x2Wc0;

	public CountElementsByMarkWindow(UIDocument uidocument_1)
	{
		WFZS6fCGni = uidocument_1 ?? throw new ArgumentNullException("uiDocument");
		nGoSrVFmhj = uidocument_1.Document;
		InitializeComponent();
		j5nSiqXtoo();
	}

	private void j5nSiqXtoo()
	{
		List<string> list = new List<string> { "Comments", "Partition", "STT", "Số lượng", "Count", "Quantity", "SCK", "Số cấu kiện", "So cau kien" };
		Element element = new FilteredElementCollector(nGoSrVFmhj).OfClass(typeof(Rebar)).FirstOrDefault();
		if (element != null)
		{
			foreach (Parameter parameter in element.Parameters)
			{
				if ((parameter.StorageType == StorageType.String || parameter.StorageType == StorageType.Integer || parameter.StorageType == StorageType.Double) && !parameter.IsReadOnly && parameter.Definition != null)
				{
					string name = parameter.Definition.Name;
					if (!list.Contains(name) && !name.StartsWith("_"))
					{
						list.Add(name);
					}
				}
			}
		}
		try
		{
			Category category = Category.GetCategory(nGoSrVFmhj, BuiltInCategory.OST_Rebar);
			DefinitionBindingMapIterator definitionBindingMapIterator = nGoSrVFmhj.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				Definition key = definitionBindingMapIterator.Key;
				if (definitionBindingMapIterator.Current is ElementBinding elementBinding && elementBinding.Categories.Contains(category))
				{
					string name2 = key.Name;
					if (!list.Contains(name2) && !name2.StartsWith("_"))
					{
						list.Add(name2);
					}
				}
			}
		}
		catch
		{
		}
		((ItemsControl)TargetParameterComboBox).ItemsSource = list.OrderBy((string p) => p).ToList();
		int num = list.IndexOf("STT");
		((Selector)TargetParameterComboBox).SelectedIndex = ((num >= 0) ? num : 0);
	}

	private void bn4SeGoKUo(object sender, RoutedEventArgs e)
	{
		FxTSM5PSt6(bool_2: true);
	}

	private void x0RSlsMNYB(object sender, RoutedEventArgs e)
	{
		FxTSM5PSt6(bool_2: false);
	}

	private void FxTSM5PSt6(bool bool_2)
	{
		((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = bool_2;
	}

	private void fwwS9GUlGn(object sender, RoutedEventArgs e)
	{
		FRcSxqeEiQ();
	}

	private void FRcSxqeEiQ()
	{
		List<BuiltInCategory> list = V2kSPYx9DI();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
			return;
		}
		OdMSXp0Msl = P6DSmn7hud(list);
		if (OdMSXp0Msl.Count != 0)
		{
			((ItemsControl)PreviewDataGrid).ItemsSource = OdMSXp0Msl;
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoMatchingElement);
		}
	}

	private List<CT8vZmTOqyiKWECND6j7> P6DSmn7hud(List<BuiltInCategory> list_1)
	{
		List<CT8vZmTOqyiKWECND6j7> list = new List<CT8vZmTOqyiKWECND6j7>();
		foreach (BuiltInCategory item in list_1)
		{
			IList<Element> source = new FilteredElementCollector(nGoSrVFmhj).OfCategory(item).WhereElementIsNotElementType().ToElements();
			switch (item)
			{
			default:
			{
				List<CT8vZmTOqyiKWECND6j7> collection3 = (from element_0 in source
					select new
					{
						Element = element_0,
						Mark = jbOS3pWEfi(element_0)
					} into x
					where !string.IsNullOrEmpty(x.Mark)
					group x by x.Mark into g
					select new CT8vZmTOqyiKWECND6j7
					{
						Mark = g.Key,
						Level = "-",
						Count = g.Count(),
						IsColumn = false,
						IsFloor = false
					} into x
					orderby x.Mark
					select x).ToList();
				list.AddRange(collection3);
				break;
			}
			case BuiltInCategory.OST_StructuralColumns:
			{
				List<CT8vZmTOqyiKWECND6j7> collection4 = (from element_0 in source
					select new
					{
						Element = element_0,
						Mark = jbOS3pWEfi(element_0),
						Level = miaSZ1fioI(element_0)
					} into x
					where !string.IsNullOrEmpty(x.Mark)
					group x by new { x.Mark, x.Level } into g
					select new CT8vZmTOqyiKWECND6j7
					{
						Mark = g.Key.Mark,
						Level = g.Key.Level,
						Count = g.Count(),
						IsColumn = true
					} into x
					orderby x.Mark, x.Level
					select x).ToList();
				list.AddRange(collection4);
				break;
			}
			case BuiltInCategory.OST_StructuralFraming:
			{
				List<CT8vZmTOqyiKWECND6j7> collection2 = (from x in (from FamilyInstance familyInstance_0 in source
						where !string.IsNullOrEmpty(jbOS3pWEfi(familyInstance_0))
						group familyInstance_0 by jbOS3pWEfi(familyInstance_0)).Select((IGrouping<string, FamilyInstance> igrouping_0) =>
					{
						List<List<FamilyInstance>> list2 = MgOSN79UPm(igrouping_0.ToList());
						return new CT8vZmTOqyiKWECND6j7
						{
							Mark = igrouping_0.Key,
							Level = "-",
							Count = list2.Count,
							IsColumn = false
						};
					})
					orderby x.Mark
					select x).ToList();
				list.AddRange(collection2);
				break;
			}
			case BuiltInCategory.OST_Floors:
			{
				List<Level> t0qTOdLDh7x = (from Level l in new FilteredElementCollector(nGoSrVFmhj).OfClass(typeof(Level))
					orderby l.Elevation
					select l).ToList();
				List<CT8vZmTOqyiKWECND6j7> collection = (from x in source.Select((Element e) => new
					{
						Element = e,
						Mark = jbOS3pWEfi(e),
						LevelObj = JGDSjE8WZl(e, t0qTOdLDh7x)
					}).GroupBy(x =>
					{
						Level levelObj = x.LevelObj;
						object obj;
						if (levelObj != null)
						{
							obj = levelObj.Name;
							if (obj != null)
							{
								goto IL_001c;
							}
						}
						else
						{
							obj = null;
						}
						obj = "-";
						goto IL_001c;
						IL_001c:
						return (string)obj;
					}).Select(g =>
					{
						string text = g.FirstOrDefault(x => !string.IsNullOrEmpty(x.Mark))?.Mark;
						if (string.IsNullOrEmpty(text))
						{
							text = "San " + g.Key;
						}
						return new CT8vZmTOqyiKWECND6j7
						{
							Mark = text,
							Level = g.Key,
							Count = 1,
							IsColumn = false,
							IsFloor = true
						};
					})
					orderby x.Level
					select x).ToList();
				list.AddRange(collection);
				break;
			}
			}
		}
		return list;
	}

	private Level JGDSjE8WZl(Element element_0, List<Level> list_1)
	{
		if (element_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double z = boundingBoxXYZ.Max.Z;
				double num = 1.6404199475065617;
				double num2 = 0.9842519685039369;
				foreach (Level item in list_1)
				{
					double elevation = item.Elevation;
					if (z >= elevation - num && !(z > elevation + num2))
					{
						return item;
					}
				}
				ElementId levelId = element_0.LevelId;
				if (!(levelId != ElementId.InvalidElementId))
				{
					return null;
				}
				return nGoSrVFmhj.GetElement(levelId) as Level;
			}
			return null;
		}
		return null;
	}

	private List<List<FamilyInstance>> MgOSN79UPm(List<FamilyInstance> list_1, double double_0 = 4.0, double double_1 = 1.5)
	{
		List<List<FamilyInstance>> list = new List<List<FamilyInstance>>();
		List<FamilyInstance> list2 = new List<FamilyInstance>(list_1);
		while (list2.Count > 0)
		{
			List<FamilyInstance> list3 = new List<FamilyInstance>();
			FamilyInstance item = list2[0];
			list2.RemoveAt(0);
			list3.Add(item);
			bool flag;
			do
			{
				flag = false;
				FamilyInstance familyInstance = null;
				foreach (FamilyInstance item2 in list2)
				{
					foreach (FamilyInstance item3 in list3)
					{
						if (dyoScRxOQl(item3, item2, double_0, double_1))
						{
							familyInstance = item2;
							break;
						}
					}
					if (familyInstance != null)
					{
						break;
					}
				}
				if (familyInstance != null)
				{
					list3.Add(familyInstance);
					list2.Remove(familyInstance);
					flag = true;
				}
			}
			while (flag);
			list.Add(list3);
		}
		return list;
	}

	private bool dyoScRxOQl(FamilyInstance familyInstance_0, FamilyInstance familyInstance_1, double double_0, double double_1)
	{
		LocationCurve locationCurve = familyInstance_0.Location as LocationCurve;
		LocationCurve locationCurve2 = familyInstance_1.Location as LocationCurve;
		if (locationCurve != null && locationCurve2 != null)
		{
			Curve curve = locationCurve.Curve;
			Curve curve2 = locationCurve2.Curve;
			if (curve == null || curve2 == null)
			{
				return false;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ endPoint3 = curve2.GetEndPoint(0);
			XYZ endPoint4 = curve2.GetEndPoint(1);
			double val = endPoint.DistanceTo(endPoint3);
			double val2 = endPoint.DistanceTo(endPoint4);
			double val3 = endPoint2.DistanceTo(endPoint3);
			if (Math.Min(val2: Math.Min(val3, endPoint2.DistanceTo(endPoint4)), val1: Math.Min(val, val2)) <= double_0)
			{
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				XYZ source = (endPoint4 - endPoint3).Normalize();
				if (Math.Abs(xYZ.DotProduct(source)) >= 0.95)
				{
					XYZ xYZ2 = new XYZ(endPoint.X, endPoint.Y, 0.0);
					XYZ xYZ3 = new XYZ(endPoint2.X, endPoint2.Y, 0.0);
					XYZ xYZ4 = new XYZ(endPoint3.X, endPoint3.Y, 0.0);
					XYZ source2 = (xYZ3 - xYZ2).Normalize();
					if ((xYZ4 - xYZ2).CrossProduct(source2).GetLength() <= double_1)
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void bJZSTcUKcw(object sender, RoutedEventArgs e)
	{
		((DataGrid)PreviewDataGrid).CommitEdit(DataGridEditingUnit.Cell, true);
		((DataGrid)PreviewDataGrid).CommitEdit(DataGridEditingUnit.Row, true);
		foreach (CT8vZmTOqyiKWECND6j7 item in OdMSXp0Msl)
		{
			item.jO8TOgc8501();
		}
		if (((Selector)TargetParameterComboBox).SelectedItem == null)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectParam);
			return;
		}
		string name = ((Selector)TargetParameterComboBox).SelectedItem.ToString();
		List<BuiltInCategory> list = V2kSPYx9DI();
		if (list.Count != 0)
		{
			if (OdMSXp0Msl.Count == 0)
			{
				OdMSXp0Msl = P6DSmn7hud(list);
			}
			if (OdMSXp0Msl.Count != 0)
			{
				Dictionary<string, int> dictionary = (from x in OdMSXp0Msl
					where x.IsColumn
					group x by x.Mark + "|" + x.Level).ToDictionary((IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Key, (IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Last().Count);
				(from x in OdMSXp0Msl
					where x.IsColumn
					group x by x.Mark).ToDictionary((IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Key, (IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Sum((CT8vZmTOqyiKWECND6j7 x) => x.Count));
				Dictionary<string, int> dictionary2 = (from x in OdMSXp0Msl
					where x.IsFloor
					group x by x.Level).ToDictionary((IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Key, (IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Last().Count);
				Dictionary<string, int> dictionary3 = (from x in OdMSXp0Msl
					where !x.IsColumn && !x.IsFloor
					group x by x.Mark).ToDictionary((IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Key, (IGrouping<string, CT8vZmTOqyiKWECND6j7> g) => g.Last().Count);
				List<Level> list_ = (from Level l in new FilteredElementCollector(nGoSrVFmhj).OfClass(typeof(Level))
					orderby l.Elevation
					select l).ToList();
				List<Rebar> list2 = new FilteredElementCollector(nGoSrVFmhj).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
				int num = 0;
				int num2 = 0;
				using Transaction transaction = new Transaction(nGoSrVFmhj, "Gán số lượng cấu kiện cho thép");
				transaction.Start();
				try
				{
					foreach (Rebar item2 in list2)
					{
						ElementId hostId = item2.GetHostId();
						if (hostId == null || hostId == ElementId.InvalidElementId)
						{
							continue;
						}
						Element element = nGoSrVFmhj.GetElement(hostId);
						if (element == null)
						{
							continue;
						}
						ElementId elementId = element.Category?.Id;
						if (elementId == null)
						{
							continue;
						}
						string text = jbOS3pWEfi(element);
						if (string.IsNullOrEmpty(text))
						{
							num2++;
							continue;
						}
						int value = 0;
						bool flag = false;
						object obj;
						if (!elementId.Equals(pCqS0eDkPs) || ((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked != true)
						{
							if (elementId.Equals(QFKSfYOBYi) && ((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true)
							{
								Level level = JGDSjE8WZl(element, list_);
								if (level != null)
								{
									obj = level.Name;
									if (obj != null)
									{
										goto IL_03e0;
									}
								}
								else
								{
									obj = null;
								}
								obj = "-";
								goto IL_03e0;
							}
							if (dictionary3.TryGetValue(text, out value))
							{
								flag = true;
							}
						}
						else
						{
							string text2 = miaSZ1fioI(element);
							string key = text + "|" + text2;
							if (dictionary.TryGetValue(key, out value))
							{
								flag = true;
							}
						}
						goto IL_03a2;
						IL_03e0:
						string key2 = (string)obj;
						if (dictionary2.TryGetValue(key2, out value))
						{
							flag = true;
						}
						goto IL_03a2;
						IL_03a2:
						if (!flag)
						{
							num2++;
							continue;
						}
						Parameter parameter = item2.LookupParameter(name);
						if (parameter == null || parameter.IsReadOnly)
						{
							continue;
						}
						try
						{
							if (parameter.StorageType != StorageType.String)
							{
								if (parameter.StorageType != StorageType.Integer)
								{
									if (parameter.StorageType == StorageType.Double)
									{
										parameter.Set((double)value);
										num++;
									}
								}
								else
								{
									parameter.Set(value);
									num++;
								}
							}
							else
							{
								parameter.Set(value.ToString());
								num++;
							}
						}
						catch
						{
						}
					}
					transaction.Commit();
					string text3 = string.Format(Strings.Common_Msg_CompletedCount, num);
					if (num2 > 0)
					{
						text3 += $"\n{num2} rebar(s) - no matching host.";
					}
					TaskDialog.Show(Strings.Common_Dialog_Completed, text3);
					return;
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorWhenAction, "Assign", ex.Message));
					return;
				}
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoMatchingElement);
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
		}
	}

	private string jbOS3pWEfi(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter != null && parameter.HasValue)
		{
			string text = parameter.AsString();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		ElementId typeId = element_0.GetTypeId();
		if (typeId != ElementId.InvalidElementId)
		{
			Parameter parameter2 = nGoSrVFmhj.GetElement(typeId)?.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID);
			if (parameter2 != null && parameter2.HasValue)
			{
				return parameter2.AsString();
			}
		}
		return string.Empty;
	}

	private string miaSZ1fioI(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
		object obj2;
		if (parameter != null && parameter.HasValue)
		{
			ElementId elementId = parameter.AsElementId();
			if (elementId != ElementId.InvalidElementId)
			{
				Level obj = nGoSrVFmhj.GetElement(elementId) as Level;
				if (obj != null)
				{
					obj2 = obj.Name;
					if (obj2 != null)
					{
						goto IL_00b9;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "-";
				goto IL_00b9;
			}
		}
		Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
		object obj4;
		if (parameter2 != null && parameter2.HasValue)
		{
			ElementId elementId2 = parameter2.AsElementId();
			if (elementId2 != ElementId.InvalidElementId)
			{
				Level obj3 = nGoSrVFmhj.GetElement(elementId2) as Level;
				if (obj3 != null)
				{
					obj4 = obj3.Name;
					if (obj4 != null)
					{
						goto IL_01a6;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "-";
				goto IL_01a6;
			}
		}
		Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
		object obj6;
		if (parameter3 != null && parameter3.HasValue)
		{
			ElementId elementId3 = parameter3.AsElementId();
			if (elementId3 != ElementId.InvalidElementId)
			{
				Level obj5 = nGoSrVFmhj.GetElement(elementId3) as Level;
				if (obj5 == null)
				{
					obj6 = null;
				}
				else
				{
					obj6 = obj5.Name;
					if (obj6 != null)
					{
						goto IL_0115;
					}
				}
				obj6 = "-";
				goto IL_0115;
			}
		}
		Parameter parameter4 = element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
		object obj8;
		if (parameter4 != null && parameter4.HasValue)
		{
			ElementId elementId4 = parameter4.AsElementId();
			if (elementId4 != ElementId.InvalidElementId)
			{
				Level obj7 = nGoSrVFmhj.GetElement(elementId4) as Level;
				if (obj7 == null)
				{
					obj8 = null;
				}
				else
				{
					obj8 = obj7.Name;
					if (obj8 != null)
					{
						goto IL_00da;
					}
				}
				obj8 = "-";
				goto IL_00da;
			}
		}
		return "-";
		IL_00da:
		return (string)obj8;
		IL_00b9:
		return (string)obj2;
		IL_0115:
		return (string)obj6;
		IL_01a6:
		return (string)obj4;
	}

	private List<BuiltInCategory> V2kSPYx9DI()
	{
		List<BuiltInCategory> list = new List<BuiltInCategory>();
		if (((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true)
		{
			list.Add(BuiltInCategory.OST_StructuralColumns);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true)
		{
			list.Add(BuiltInCategory.OST_StructuralFraming);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true)
		{
			list.Add(BuiltInCategory.OST_Floors);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true)
		{
			list.Add(BuiltInCategory.OST_StructuralFoundation);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true)
		{
			list.Add(BuiltInCategory.OST_Walls);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true)
		{
			list.Add(BuiltInCategory.OST_GenericModel);
		}
		return list;
	}

	private void IEKSRD6URT(object sender, TextCompositionEventArgs e)
	{
		if (!string.IsNullOrEmpty(e.Text) && !e.Text.All(char.IsDigit))
		{
			e.Handled = true;
		}
	}

	private void UkaSJRE3o2(object sender, DataObjectPastingEventArgs e)
	{
		if (e.DataObject.GetDataPresent(typeof(string)))
		{
			string text = e.DataObject.GetData(typeof(string)) as string;
			if (string.IsNullOrEmpty(text) || !text.Trim().All(char.IsDigit))
			{
				e.CancelCommand();
			}
		}
		else
		{
			e.CancelCommand();
		}
	}

	private void d6mSDfMHwT(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private void vKiSbudYDA(object sender, MouseButtonEventArgs e)
	{
		if (sender is System.Windows.Controls.TextBox { IsKeyboardFocusWithin: false } textBox)
		{
			e.Handled = true;
			textBox.Focus();
		}
	}

	private void XpVSv6ZntS(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.TextBox { DataContext: CT8vZmTOqyiKWECND6j7 dataContext })
		{
			dataContext.jO8TOgc8501();
		}
	}


	[CompilerGenerated]
	private dynamic MIeSBHB7BG(Element element_0)
	{
		return new
		{
			Element = element_0,
			Mark = jbOS3pWEfi(element_0),
			Level = miaSZ1fioI(element_0)
		};
	}

	[CompilerGenerated]
	private bool MLmSGyJ8kq(FamilyInstance familyInstance_0)
	{
		return !string.IsNullOrEmpty(jbOS3pWEfi(familyInstance_0));
	}

	[CompilerGenerated]
	private string wAvSh1VvmQ(FamilyInstance familyInstance_0)
	{
		return jbOS3pWEfi(familyInstance_0);
	}

	[CompilerGenerated]
	private CT8vZmTOqyiKWECND6j7 Q77SwtY2KS(IGrouping<string, FamilyInstance> igrouping_0)
	{
		List<List<FamilyInstance>> list = MgOSN79UPm(igrouping_0.ToList());
		return new CT8vZmTOqyiKWECND6j7
		{
			Mark = igrouping_0.Key,
			Level = "-",
			Count = list.Count,
			IsColumn = false
		};
	}

	[CompilerGenerated]
	private dynamic yNjSQDVR5a(Element element_0)
	{
		return new
		{
			Element = element_0,
			Mark = jbOS3pWEfi(element_0)
		};
	}

	internal static bool YQQKVhh7LBHhnOMXyLrA()
	{
		return RgBoCIh7UVUGKW4x2Wc0 == null;
	}
}
