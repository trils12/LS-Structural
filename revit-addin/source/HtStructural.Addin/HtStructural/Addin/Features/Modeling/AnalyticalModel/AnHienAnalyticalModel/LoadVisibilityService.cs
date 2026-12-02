using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

public class LoadVisibilityService
{
	private class BaVykOBl4uZ85ytfMB0b
	{
		[CompilerGenerated]
		private XYZ xe3Blo6p6xJ;

		[CompilerGenerated]
		private ElementId BjLBlkUjorb;

		private static object tdptmwI3v0KpvVgqNcDN;

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return xe3Blo6p6xJ;
			}
			[CompilerGenerated]
			set
			{
				xe3Blo6p6xJ = value;
			}
		}

		public ElementId MemberId
		{
			[CompilerGenerated]
			get
			{
				return BjLBlkUjorb;
			}
			[CompilerGenerated]
			set
			{
				BjLBlkUjorb = value;
			}
		}

		internal static bool m5pA3pI3BgEQV7185KRe()
		{
			return tdptmwI3v0KpvVgqNcDN == null;
		}
	}

	private readonly Document CxCjm1XJKjX;

	private readonly UIDocument bWkjm75OK6M;

	private static object Kv7HOV60KZBbsWoCvcRQ;

	public LoadVisibilityService(UIDocument uidocument_1)
	{
		bWkjm75OK6M = uidocument_1;
		CxCjm1XJKjX = uidocument_1.Document;
	}

	public List<PointLoad> YsEjmCEt31f()
	{
		return new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(PointLoad)).Cast<PointLoad>().ToList();
	}

	public List<LineLoad> pcmjmir8HDP()
	{
		return new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(LineLoad)).Cast<LineLoad>().ToList();
	}

	public List<AreaLoad> UC6jmeGelVT()
	{
		return new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(AreaLoad)).Cast<AreaLoad>().ToList();
	}

	public List<LoadGroupItem> LQljmlrFnkW()
	{
		Dictionary<string, LoadGroupItem> dictionary = new Dictionary<string, LoadGroupItem>();
		foreach (PointLoad item in YsEjmCEt31f())
		{
			string string_ = IZTjmyhJS3o(item.LoadCaseId);
			z35jmZMxO22(dictionary, string_, item.Id);
		}
		foreach (LineLoad item2 in pcmjmir8HDP())
		{
			string string_2 = IZTjmyhJS3o(item2.LoadCaseId);
			z35jmZMxO22(dictionary, string_2, item2.Id);
		}
		foreach (AreaLoad item3 in UC6jmeGelVT())
		{
			string string_3 = IZTjmyhJS3o(item3.LoadCaseId);
			z35jmZMxO22(dictionary, string_3, item3.Id);
		}
		return dictionary.Values.OrderBy((LoadGroupItem x) => x.Name).ToList();
	}

	public List<LoadGroupItem> hFmjmMNDl9S()
	{
		Dictionary<string, LoadGroupItem> dictionary = new Dictionary<string, LoadGroupItem>();
		List<Level> xvrBlpKsoXp = (from Level l in new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		foreach (PointLoad item in YsEjmCEt31f())
		{
			string string_ = TawjmSMHFFD(IsDjmWZjIFk(item));
			kJ8jmPLoi7a(dictionary, string_, item.Id, LoadTypeGroup.PointLoad);
		}
		foreach (LineLoad item2 in pcmjmir8HDP())
		{
			string string_2 = TawjmSMHFFD(IsDjmWZjIFk(item2));
			kJ8jmPLoi7a(dictionary, string_2, item2.Id, LoadTypeGroup.LineLoad);
		}
		foreach (AreaLoad item3 in UC6jmeGelVT())
		{
			string string_3 = TawjmSMHFFD(IsDjmWZjIFk(item3));
			kJ8jmPLoi7a(dictionary, string_3, item3.Id, LoadTypeGroup.AreaLoad);
		}
		return dictionary.Values.OrderBy((LoadGroupItem x) => x.Name).ToList();
		double IsDjmWZjIFk(Element element_0)
		{
			try
			{
				if (element_0 is PointLoad pointLoad)
				{
					return pointLoad.Point.Z;
				}
			}
			catch
			{
			}
			try
			{
				if (element_0 is LineLoad lineLoad)
				{
					return lineLoad.StartPoint.Z;
				}
			}
			catch
			{
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					return (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
				}
			}
			catch
			{
			}
			try
			{
				if (CxCjm1XJKjX.ActiveView != null)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox(CxCjm1XJKjX.ActiveView);
					if (boundingBoxXYZ2 != null)
					{
						return (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) / 2.0;
					}
				}
			}
			catch
			{
			}
			return 0.0;
		}
		string TawjmSMHFFD(double double_0)
		{
			if (xvrBlpKsoXp.Count != 0)
			{
				Level level = xvrBlpKsoXp[0];
				double num = Math.Abs(double_0 - level.Elevation);
				for (int i = 1; i < xvrBlpKsoXp.Count; i++)
				{
					double num2 = Math.Abs(double_0 - xvrBlpKsoXp[i].Elevation);
					if (!(num2 >= num))
					{
						num = num2;
						level = xvrBlpKsoXp[i];
					}
				}
				return level.Name;
			}
			return "Khong xac dinh";
		}
	}

	public List<LoadGroupItem> IJnjm9Kf1Iq()
	{
		List<LoadGroupItem> list = new List<LoadGroupItem>();
		List<PointLoad> list2 = YsEjmCEt31f();
		List<LineLoad> list3 = pcmjmir8HDP();
		List<AreaLoad> list4 = UC6jmeGelVT();
		if (list2.Count > 0)
		{
			list.Add(new LoadGroupItem
			{
				Name = "Point Load",
				LoadType = LoadTypeGroup.PointLoad,
				Count = list2.Count,
				ElementIds = list2.Select((PointLoad p) => p.Id).ToList()
			});
		}
		if (list3.Count > 0)
		{
			list.Add(new LoadGroupItem
			{
				Name = "Line Load",
				LoadType = LoadTypeGroup.LineLoad,
				Count = list3.Count,
				ElementIds = list3.Select((LineLoad l) => l.Id).ToList()
			});
		}
		if (list4.Count > 0)
		{
			list.Add(new LoadGroupItem
			{
				Name = "Area Load",
				LoadType = LoadTypeGroup.AreaLoad,
				Count = list4.Count,
				ElementIds = list4.Select((AreaLoad a) => a.Id).ToList()
			});
		}
		return list;
	}

	public void LRUjmx7G8ro(View view_0, ICollection<ElementId> icollection_0)
	{
		if (icollection_0 == null || icollection_0.Count == 0)
		{
			return;
		}
		List<ElementId> list = icollection_0.Where((ElementId elementId_0) => CxCjm1XJKjX.GetElement(elementId_0) != null).ToList();
		if (list.Count == 0)
		{
			return;
		}
		try
		{
			view_0.HideElements(list);
		}
		catch (Autodesk.Revit.Exceptions.ArgumentException)
		{
		}
	}

	public void uPGjmmhIA1O(View view_0, ICollection<ElementId> icollection_0)
	{
		if (icollection_0 != null && icollection_0.Count != 0)
		{
			view_0.UnhideElements(icollection_0.ToList());
		}
	}

	public void AC4jmjRnMVo(View view_0, ICollection<ElementId> icollection_0)
	{
		if (icollection_0 != null && icollection_0.Count != 0)
		{
			view_0.IsolateElementsTemporary(icollection_0.ToList());
		}
	}

	public void mn5jmNgB4VX(View view_0)
	{
		view_0.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
	}

	public void l7ijmcntjEB(ICollection<ElementId> icollection_0)
	{
		if (icollection_0 != null && icollection_0.Count != 0)
		{
			bWkjm75OK6M.ShowElements(icollection_0.ToList());
		}
	}

	public bool GImjmTipVXS(View view_0, ElementId elementId_0)
	{
		try
		{
			return CxCjm1XJKjX.GetElement(elementId_0)?.IsHidden(view_0) ?? false;
		}
		catch
		{
			return false;
		}
	}

	public void fJKjm3VPOW4(View view_0, List<LoadGroupItem> list_0)
	{
		foreach (LoadGroupItem item in list_0)
		{
			if (item.ElementIds.Count != 0)
			{
				bool isVisible = false;
				foreach (ElementId elementId in item.ElementIds)
				{
					if (!GImjmTipVXS(view_0, elementId))
					{
						isVisible = true;
						break;
					}
				}
				item.IsVisible = isVisible;
			}
			else
			{
				item.IsVisible = true;
			}
		}
	}

	private void z35jmZMxO22(Dictionary<string, LoadGroupItem> dictionary_0, string string_0, ElementId elementId_0)
	{
		if (!dictionary_0.ContainsKey(string_0))
		{
			dictionary_0[string_0] = new LoadGroupItem
			{
				Name = string_0,
				LoadCaseName = string_0,
				LoadType = LoadTypeGroup.All,
				Count = 0,
				ElementIds = new List<ElementId>()
			};
		}
		dictionary_0[string_0].ElementIds.Add(elementId_0);
		dictionary_0[string_0].Count = dictionary_0[string_0].ElementIds.Count;
	}

	private void kJ8jmPLoi7a(Dictionary<string, LoadGroupItem> dictionary_0, string string_0, ElementId elementId_0, LoadTypeGroup loadTypeGroup_0)
	{
		if (!dictionary_0.ContainsKey(string_0))
		{
			dictionary_0[string_0] = new LoadGroupItem
			{
				Name = string_0,
				LevelName = string_0,
				LoadType = LoadTypeGroup.All,
				Count = 0
			};
		}
		dictionary_0[string_0].ElementIds.Add(elementId_0);
		dictionary_0[string_0].Count = dictionary_0[string_0].ElementIds.Count;
	}

	private int RFpjmRtRktQ(ElementId elementId_0)
	{
		return (int)elementId_0.Value;
	}

	public List<ComponentColorGroup> G54jmJqo0r9()
	{
		List<ComponentColorGroup> list = new List<ComponentColorGroup>();
		ComponentColorGroup componentColorGroup = new ComponentColorGroup
		{
			RoleName = "Cột Sơ Đồ Tính",
			RoleKey = "Column",
			ColorHex = "#1E88E5"
		};
		ComponentColorGroup componentColorGroup2 = new ComponentColorGroup
		{
			RoleName = "Dầm Sơ Đồ Tính",
			RoleKey = "Beam",
			ColorHex = "#43A047"
		};
		ComponentColorGroup componentColorGroup3 = new ComponentColorGroup
		{
			RoleName = "Giằng Sơ Đồ Tính",
			RoleKey = "Brace",
			ColorHex = "#FB8C00"
		};
		ComponentColorGroup componentColorGroup4 = new ComponentColorGroup
		{
			RoleName = "Sàn Sơ Đồ Tính",
			RoleKey = "Floor",
			ColorHex = "#00ACC1"
		};
		ComponentColorGroup componentColorGroup5 = new ComponentColorGroup
		{
			RoleName = "Vách Sơ Đồ Tính",
			RoleKey = "Wall",
			ColorHex = "#8E24AA"
		};
		foreach (AnalyticalMember item in new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>())
		{
			AnalyticalStructuralRole structuralRole = item.StructuralRole;
			switch (structuralRole)
			{
			case AnalyticalStructuralRole.StructuralRoleBeam:
			case AnalyticalStructuralRole.StructuralRoleMember:
				componentColorGroup2.ElementIds.Add(item.Id);
				continue;
			case AnalyticalStructuralRole.StructuralRoleColumn:
				componentColorGroup.ElementIds.Add(item.Id);
				continue;
			}
			if (structuralRole.ToString().IndexOf("Brac", StringComparison.OrdinalIgnoreCase) < 0)
			{
				componentColorGroup2.ElementIds.Add(item.Id);
			}
			else
			{
				componentColorGroup3.ElementIds.Add(item.Id);
			}
		}
		foreach (AnalyticalPanel item2 in new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>())
		{
			switch (item2.StructuralRole)
			{
			default:
				componentColorGroup4.ElementIds.Add(item2.Id);
				break;
			case AnalyticalStructuralRole.StructuralRoleFloor:
				componentColorGroup4.ElementIds.Add(item2.Id);
				break;
			case AnalyticalStructuralRole.StructuralRoleWall:
				componentColorGroup5.ElementIds.Add(item2.Id);
				break;
			}
		}
		componentColorGroup.Count = componentColorGroup.ElementIds.Count;
		componentColorGroup2.Count = componentColorGroup2.ElementIds.Count;
		componentColorGroup3.Count = componentColorGroup3.ElementIds.Count;
		componentColorGroup4.Count = componentColorGroup4.ElementIds.Count;
		componentColorGroup5.Count = componentColorGroup5.ElementIds.Count;
		list.Add(componentColorGroup);
		list.Add(componentColorGroup2);
		list.Add(componentColorGroup3);
		list.Add(componentColorGroup4);
		list.Add(componentColorGroup5);
		return list;
	}

	public void Xg2jmDyScIh(View view_0, List<ElementId> list_0, string string_0)
	{
		if (view_0 == null || list_0 == null || list_0.Count == 0 || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		Autodesk.Revit.DB.Color color = NfljmIqwPuo(string_0);
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		overrideGraphicSettings.SetProjectionLineColor(color);
		overrideGraphicSettings.SetProjectionLineWeight(5);
		ElementId elementId = zXLjmfMvBLu();
		if (elementId != ElementId.InvalidElementId)
		{
			overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
			overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
		}
		foreach (ElementId item in list_0)
		{
			try
			{
				view_0.SetElementOverrides(item, overrideGraphicSettings);
			}
			catch
			{
			}
		}
	}

	public void RF3jmboVMpc(View view_0, IEnumerable<ComponentColorGroup> ienumerable_0)
	{
		if (view_0 == null || ienumerable_0 == null)
		{
			return;
		}
		ElementId elementId = zXLjmfMvBLu();
		foreach (ComponentColorGroup item in ienumerable_0)
		{
			if (item.ElementIds.Count == 0 || string.IsNullOrWhiteSpace(item.ColorHex))
			{
				continue;
			}
			Autodesk.Revit.DB.Color color = NfljmIqwPuo(item.ColorHex);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetProjectionLineWeight(3);
			if (elementId != ElementId.InvalidElementId)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			}
			foreach (ElementId elementId2 in item.ElementIds)
			{
				try
				{
					view_0.SetElementOverrides(elementId2, overrideGraphicSettings);
				}
				catch
				{
				}
			}
		}
	}

	public void QGQjmvsIbe0(View view_0, IEnumerable<ComponentColorGroup> ienumerable_0)
	{
		if (view_0 == null || ienumerable_0 == null)
		{
			return;
		}
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		foreach (ComponentColorGroup item in ienumerable_0)
		{
			foreach (ElementId elementId in item.ElementIds)
			{
				try
				{
					view_0.SetElementOverrides(elementId, overrideGraphicSettings);
				}
				catch
				{
				}
			}
		}
	}

	public List<LoadCaseColorGroup> vd6jmBsthbu()
	{
		Dictionary<string, LoadCaseColorGroup> MxKBlFt9u7C = new Dictionary<string, LoadCaseColorGroup>();
		string[] CMCBlYwn0XH = new string[9] { "#E53935", "#D81B60", "#8E24AA", "#1E88E5", "#00ACC1", "#43A047", "#FB8C00", "#6D4C41", "#546E7A" };
		int DrQBldPKP1c = 0;
		foreach (PointLoad item in YsEjmCEt31f())
		{
			lGPjmuxrFOJ(item.LoadCaseId, item.Id);
		}
		foreach (LineLoad item2 in pcmjmir8HDP())
		{
			lGPjmuxrFOJ(item2.LoadCaseId, item2.Id);
		}
		foreach (AreaLoad item3 in UC6jmeGelVT())
		{
			lGPjmuxrFOJ(item3.LoadCaseId, item3.Id);
		}
		return MxKBlFt9u7C.Values.OrderBy((LoadCaseColorGroup x) => x.LoadCaseName).ToList();
		string EChjm5DCkEt(ElementId elementId_0)
		{
			if (elementId_0 == null || RFpjmRtRktQ(elementId_0) < 0)
			{
				return "[Chưa gán Load Case]";
			}
			if (CxCjm1XJKjX.GetElement(elementId_0) is LoadCase loadCase && !string.IsNullOrWhiteSpace(loadCase.Name))
			{
				return loadCase.Name;
			}
			return "[Chưa gán Load Case]";
		}
		void lGPjmuxrFOJ(ElementId elementId_0, ElementId elementId_1)
		{
			string text = EChjm5DCkEt(elementId_0);
			if (!MxKBlFt9u7C.ContainsKey(text))
			{
				string colorHex = CMCBlYwn0XH[DrQBldPKP1c % CMCBlYwn0XH.Length];
				DrQBldPKP1c++;
				MxKBlFt9u7C[text] = new LoadCaseColorGroup
				{
					LoadCaseId = elementId_0,
					LoadCaseName = text,
					ColorHex = colorHex,
					Count = 0,
					ElementIds = new List<ElementId>()
				};
			}
			MxKBlFt9u7C[text].ElementIds.Add(elementId_1);
			MxKBlFt9u7C[text].Count = MxKBlFt9u7C[text].ElementIds.Count;
		}
	}

	public void UevjmGarigM(View view_0, IEnumerable<LoadCaseColorGroup> ienumerable_0)
	{
		if (view_0 == null || ienumerable_0 == null)
		{
			return;
		}
		ElementId elementId = zXLjmfMvBLu();
		foreach (LoadCaseColorGroup item in ienumerable_0)
		{
			if (item.ElementIds.Count == 0 || string.IsNullOrWhiteSpace(item.ColorHex))
			{
				continue;
			}
			Autodesk.Revit.DB.Color color = NfljmIqwPuo(item.ColorHex);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetProjectionLineWeight(4);
			if (elementId != ElementId.InvalidElementId)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			}
			foreach (ElementId elementId2 in item.ElementIds)
			{
				try
				{
					view_0.SetElementOverrides(elementId2, overrideGraphicSettings);
				}
				catch
				{
				}
			}
		}
	}

	public void IZjjmhNeP3S(View view_0, IEnumerable<LoadCaseColorGroup> ienumerable_0)
	{
		if (view_0 == null || ienumerable_0 == null)
		{
			return;
		}
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		foreach (LoadCaseColorGroup item in ienumerable_0)
		{
			foreach (ElementId elementId in item.ElementIds)
			{
				try
				{
					view_0.SetElementOverrides(elementId, overrideGraphicSettings);
				}
				catch
				{
				}
			}
		}
	}

	public (int, int) uuejmwwRw5G(double double_0)
	{
		double double_1 = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		List<BaVykOBl4uZ85ytfMB0b> list_ = k9GjmXymef3();
		List<List<BaVykOBl4uZ85ytfMB0b>> list = ViCjm0OWnty(list_, double_1);
		int num = 0;
		int num2 = 0;
		foreach (List<BaVykOBl4uZ85ytfMB0b> item in list)
		{
			if (item.Select((BaVykOBl4uZ85ytfMB0b r) => r.MemberId).Distinct().Count() >= 2 || item.Count >= 2)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		return (num, num2);
	}

	public void l8djmQHiRaL(View view_0, NodeConnectivitySettings nodeConnectivitySettings_0)
	{
		if (view_0 == null || nodeConnectivitySettings_0 == null)
		{
			return;
		}
		pP2jmrjfT0D(view_0);
		Autodesk.Revit.DB.Color color = NfljmIqwPuo(nodeConnectivitySettings_0.ConnectedColorHex);
		Autodesk.Revit.DB.Color color2 = NfljmIqwPuo(nodeConnectivitySettings_0.UnconnectedColorHex);
		ElementId elementId = zXLjmfMvBLu();
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		overrideGraphicSettings.SetProjectionLineColor(color);
		overrideGraphicSettings.SetProjectionLineWeight(6);
		OverrideGraphicSettings overrideGraphicSettings2 = new OverrideGraphicSettings();
		overrideGraphicSettings2.SetProjectionLineColor(color2);
		overrideGraphicSettings2.SetProjectionLineWeight(6);
		if (elementId != ElementId.InvalidElementId)
		{
			overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
			overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			overrideGraphicSettings2.SetSurfaceForegroundPatternId(elementId);
			overrideGraphicSettings2.SetSurfaceForegroundPatternColor(color2);
		}
		List<Element> list = new FilteredElementCollector(CxCjm1XJKjX).OfCategory(BuiltInCategory.OST_AnalyticalNodes).WhereElementIsNotElementType().ToList();
		int num = 0;
		int num2 = 0;
		if (list.Count <= 0)
		{
			List<BaVykOBl4uZ85ytfMB0b> list_ = k9GjmXymef3();
			foreach (List<BaVykOBl4uZ85ytfMB0b> item in ViCjm0OWnty(list_, 0.328))
			{
				XYZ zero = XYZ.Zero;
				foreach (BaVykOBl4uZ85ytfMB0b item2 in item)
				{
					zero += item2.Point;
				}
				zero /= (double)item.Count;
				int num3;
				if (item.Select((BaVykOBl4uZ85ytfMB0b r) => r.MemberId).Distinct().Count() >= 2)
				{
					num3 = 1;
				}
				else
				{
					num3 = ((item.Count >= 2) ? 1 : 0);
					if (num3 == 0)
					{
						num2++;
						goto IL_008d;
					}
				}
				num++;
				goto IL_008d;
				IL_008d:
				OverrideGraphicSettings overrideGraphicSettings3 = ((num3 == 0) ? overrideGraphicSettings2 : overrideGraphicSettings);
				try
				{
					DirectShape directShape = zMUjm2LGDlS(zero);
					if (directShape != null)
					{
						view_0.SetElementOverrides(directShape.Id, overrideGraphicSettings3);
					}
				}
				catch
				{
				}
			}
		}
		else
		{
			foreach (Element item3 in list)
			{
				try
				{
					bool flag = aYXjm6nbfE6(item3);
					if (flag)
					{
						num++;
					}
					else
					{
						num2++;
					}
					OverrideGraphicSettings overrideGraphicSettings4 = (flag ? overrideGraphicSettings : overrideGraphicSettings2);
					view_0.SetElementOverrides(item3.Id, overrideGraphicSettings4);
				}
				catch
				{
				}
			}
		}
		nodeConnectivitySettings_0.ConnectedCount = num;
		nodeConnectivitySettings_0.UnconnectedCount = num2;
	}

	private bool aYXjm6nbfE6(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				foreach (Parameter parameter3 in element_0.Parameters)
				{
					if (parameter3.Definition == null)
					{
						continue;
					}
					string name = parameter3.Definition.Name;
					if (name.IndexOf("Connection Status", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("Trạng thái", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("Status", StringComparison.OrdinalIgnoreCase) < 0)
					{
						continue;
					}
					string text = parameter3.AsValueString();
					string text2 = parameter3.AsString();
					if (!string.IsNullOrEmpty(text))
					{
						if (text.IndexOf("Unconnected", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Chưa", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
						if (text.IndexOf("Connected", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Đã", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Khớp", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Cố định", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						if (text2.IndexOf("Unconnected", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return false;
						}
						if (text2.IndexOf("Connected", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
					if (parameter3.StorageType == StorageType.Integer)
					{
						int num = parameter3.AsInteger();
						if (num > 0)
						{
							return true;
						}
						if (num == 0)
						{
							return false;
						}
					}
				}
				Parameter parameter2 = element_0.LookupParameter("Connection Status") ?? element_0.LookupParameter("Trạng thái liên kết");
				if (parameter2 != null)
				{
					string text3 = parameter2.AsValueString() ?? parameter2.AsString() ?? "";
					if (text3.IndexOf("Unconnected", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return false;
					}
					if (text3.IndexOf("Connected", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	public void pP2jmrjfT0D(View view_0)
	{
		if (view_0 == null)
		{
			return;
		}
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		foreach (Element item in new FilteredElementCollector(CxCjm1XJKjX).OfCategory(BuiltInCategory.OST_AnalyticalNodes).WhereElementIsNotElementType().ToList())
		{
			try
			{
				view_0.SetElementOverrides(item.Id, overrideGraphicSettings);
			}
			catch
			{
			}
		}
		List<Element> list = new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(DirectShape)).WherePasses(new ElementStructuralTypeFilter(StructuralType.NonStructural)).ToList();
		List<ElementId> list2 = new List<ElementId>();
		foreach (Element item2 in list)
		{
			Parameter parameter = item2.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter != null && parameter.AsString() == "HT_ANALYTICAL_NODE_MARKER")
			{
				list2.Add(item2.Id);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		try
		{
			CxCjm1XJKjX.Delete(list2);
		}
		catch
		{
		}
	}

	private List<BaVykOBl4uZ85ytfMB0b> k9GjmXymef3()
	{
		List<BaVykOBl4uZ85ytfMB0b> list = new List<BaVykOBl4uZ85ytfMB0b>();
		foreach (AnalyticalMember item in new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>())
		{
			try
			{
				Curve curve = item.GetCurve();
				if (curve != null)
				{
					list.Add(new BaVykOBl4uZ85ytfMB0b
					{
						Point = curve.GetEndPoint(0),
						MemberId = item.Id
					});
					list.Add(new BaVykOBl4uZ85ytfMB0b
					{
						Point = curve.GetEndPoint(1),
						MemberId = item.Id
					});
				}
			}
			catch
			{
			}
		}
		foreach (AnalyticalPanel item2 in new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>())
		{
			try
			{
				CurveLoop outerContour = item2.GetOuterContour();
				if (outerContour == null)
				{
					continue;
				}
				foreach (Curve item3 in outerContour)
				{
					list.Add(new BaVykOBl4uZ85ytfMB0b
					{
						Point = item3.GetEndPoint(0),
						MemberId = item2.Id
					});
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private List<List<BaVykOBl4uZ85ytfMB0b>> ViCjm0OWnty(List<BaVykOBl4uZ85ytfMB0b> list_0, double double_0)
	{
		List<List<BaVykOBl4uZ85ytfMB0b>> list = new List<List<BaVykOBl4uZ85ytfMB0b>>();
		foreach (BaVykOBl4uZ85ytfMB0b item in list_0)
		{
			bool flag = false;
			foreach (List<BaVykOBl4uZ85ytfMB0b> item2 in list)
			{
				if (!(item2[0].Point.DistanceTo(item.Point) > double_0))
				{
					item2.Add(item);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new List<BaVykOBl4uZ85ytfMB0b> { item });
			}
		}
		return list;
	}

	private DirectShape zMUjm2LGDlS(XYZ xyz_0)
	{
		try
		{
			double num = 0.25;
			CurveLoop curveLoop = new CurveLoop();
			curveLoop.Append(Line.CreateBound(new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num), new XYZ(xyz_0.X + num, xyz_0.Y - num, xyz_0.Z - num)));
			curveLoop.Append(Line.CreateBound(new XYZ(xyz_0.X + num, xyz_0.Y - num, xyz_0.Z - num), new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z - num)));
			curveLoop.Append(Line.CreateBound(new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z - num), new XYZ(xyz_0.X - num, xyz_0.Y + num, xyz_0.Z - num)));
			curveLoop.Append(Line.CreateBound(new XYZ(xyz_0.X - num, xyz_0.Y + num, xyz_0.Z - num), new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num)));
			Solid item = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, XYZ.BasisZ, 0.5);
			DirectShape directShape = DirectShape.CreateElement(CxCjm1XJKjX, new ElementId(BuiltInCategory.OST_GenericModel));
			directShape.SetShape(new List<GeometryObject> { item });
			Parameter parameter = ((Element)directShape).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set("HT_ANALYTICAL_NODE_MARKER");
			}
			return directShape;
		}
		catch
		{
			return null;
		}
	}

	private ElementId zXLjmfMvBLu()
	{
		try
		{
			FillPatternElement? fillPatternElement = new FilteredElementCollector(CxCjm1XJKjX).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement f) => f.GetFillPattern().IsSolidFill);
			object obj;
			if (fillPatternElement == null)
			{
				obj = null;
			}
			else
			{
				obj = fillPatternElement.Id;
				if (obj != null)
				{
					goto IL_0059;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_0059;
			IL_0059:
			return (ElementId)obj;
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	private Autodesk.Revit.DB.Color NfljmIqwPuo(string string_0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				return new Autodesk.Revit.DB.Color(128, 128, 128);
			}
			System.Windows.Media.Color color = (System.Windows.Media.Color)ColorConverter.ConvertFromString(string_0);
			return new Autodesk.Revit.DB.Color(color.R, color.G, color.B);
		}
		catch
		{
			return new Autodesk.Revit.DB.Color(128, 128, 128);
		}
	}

	[CompilerGenerated]
	private string IZTjmyhJS3o(ElementId elementId_0)
	{
		if (elementId_0 == null || RFpjmRtRktQ(elementId_0) < 0)
		{
			return "[Chưa gán Load Case]";
		}
		if (CxCjm1XJKjX.GetElement(elementId_0) is LoadCase loadCase && !string.IsNullOrWhiteSpace(loadCase.Name))
		{
			return loadCase.Name;
		}
		return "[Chưa gán Load Case]";
	}

	[CompilerGenerated]
	private bool eZSjm8QGXnm(ElementId elementId_0)
	{
		return CxCjm1XJKjX.GetElement(elementId_0) != null;
	}

	internal static bool nfL4q360ER4iU6oXG7tt()
	{
		return Kv7HOV60KZBbsWoCvcRQ == null;
	}
}
