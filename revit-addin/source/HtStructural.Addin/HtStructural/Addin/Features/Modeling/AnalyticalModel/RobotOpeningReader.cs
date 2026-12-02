using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotOpeningReader
{
	private readonly Document ql7m1ov9kII;

	private double I9Bm1kS7k1o;

	private double Unmm1Aqj0sj;

	private static object yDjhWE6GaWnLaSpVn3W5;

	public RobotOpeningReader(Document document_1)
	{
		ql7m1ov9kII = document_1 ?? throw new ArgumentNullException("doc");
	}

	public RobotOpeningReader LG8m1aoepcy(double double_2, double double_3)
	{
		I9Bm1kS7k1o = double_2;
		Unmm1Aqj0sj = double_3;
		return this;
	}

	public Dictionary<int, List<PanelOpeningData>> NlMm1KqttHP()
	{
		Dictionary<int, List<PanelOpeningData>> dictionary = new Dictionary<int, List<PanelOpeningData>>();
		foreach (AnalyticalPanel item in new FilteredElementCollector(ql7m1ov9kII).OfClass(typeof(AnalyticalPanel)).Cast<AnalyticalPanel>())
		{
			int num;
			try
			{
				num = item.Id.bqynAg4Pog4();
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("[RobotOpenings] Bo qua panel khong doc duoc Id: " + ex.Message);
				continue;
			}
			ICollection<ElementId> analyticalOpeningsIds;
			try
			{
				analyticalOpeningsIds = item.GetAnalyticalOpeningsIds();
			}
			catch (Exception ex2)
			{
				LogHelper.WjZndVAcK3k($"[RobotOpenings] Panel {num}: GetAnalyticalOpeningsIds loi - {ex2.Message}");
				continue;
			}
			if (analyticalOpeningsIds == null || analyticalOpeningsIds.Count == 0)
			{
				continue;
			}
			foreach (ElementId item2 in analyticalOpeningsIds)
			{
				PanelOpeningData panelOpeningData2 = Dkpm1EDmu0O(item2, num);
				if (panelOpeningData2 != null)
				{
					if (!dictionary.TryGetValue(num, out var value))
					{
						value = (dictionary[num] = new List<PanelOpeningData>());
					}
					value.Add(panelOpeningData2);
				}
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<int, List<PanelOpeningData>> item3 in dictionary)
		{
			num2 += item3.Value.Count;
		}
		LogHelper.Log($"[RobotOpenings] Thu thap {num2} lo mo tren {dictionary.Count} tam.");
		return dictionary;
	}

	private PanelOpeningData Dkpm1EDmu0O(ElementId elementId_0, int int_0)
	{
		try
		{
			if (!(ql7m1ov9kII.GetElement(elementId_0) is AnalyticalOpening analyticalOpening))
			{
				return null;
			}
			CurveLoop outerContour = analyticalOpening.GetOuterContour();
			if (outerContour != null)
			{
				List<double> list = new List<double>();
				List<double> list2 = new List<double>();
				List<double> list3 = new List<double>();
				foreach (Curve item in outerContour)
				{
					if (item is Line)
					{
						CMMm14Rdjpw(item.GetEndPoint(0), list, list2, list3);
						continue;
					}
					IList<XYZ> list4 = item.Tessellate();
					if (list4 == null || list4.Count <= 1)
					{
						CMMm14Rdjpw(item.GetEndPoint(0), list, list2, list3);
						continue;
					}
					for (int i = 0; i < list4.Count - 1; i++)
					{
						CMMm14Rdjpw(list4[i], list, list2, list3);
					}
				}
				if (list.Count >= 3)
				{
					return new PanelOpeningData
					{
						HostPanelRevitId = int_0,
						RevitId = elementId_0.bqynAg4Pog4(),
						X = list.ToArray(),
						Y = list2.ToArray(),
						Z = list3.ToArray()
					};
				}
				LogHelper.WjZndVAcK3k($"[RobotOpenings] Lo mo {elementId_0.bqynAg4Pog4()} chi co {list.Count} dinh - bo qua.");
				return null;
			}
			return null;
		}
		catch (Exception exception_)
		{
			LogHelper.WjZndVAcK3k("[RobotOpenings] Doc lo mo that bai: " + RobotComConnection.rdCm86MFy0R(exception_));
			return null;
		}
	}

	private void CMMm14Rdjpw(XYZ xyz_0, List<double> list_0, List<double> list_1, List<double> list_2)
	{
		list_0.Add(Math.Round((xyz_0.X - I9Bm1kS7k1o) * 0.3048, 4));
		list_1.Add(Math.Round((xyz_0.Y - Unmm1Aqj0sj) * 0.3048, 4));
		list_2.Add(Math.Round(xyz_0.Z * 0.3048, 4));
	}

	internal static bool vKtnwR6GKVT8T02eCnmR()
	{
		return yDjhWE6GaWnLaSpVn3W5 == null;
	}
}
