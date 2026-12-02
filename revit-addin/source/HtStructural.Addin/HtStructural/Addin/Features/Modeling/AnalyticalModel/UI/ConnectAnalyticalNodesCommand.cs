using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.UI;

[Transaction(TransactionMode.Manual)]
public class ConnectAnalyticalNodesCommand : IExternalCommand
{
	internal static object Mny1Ve67UbQUonm5vGPv;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		ToleranceInputDialog toleranceInputDialog2 = new ToleranceInputDialog("Kết Nối Các Nút Bị Rời", "Công cụ sẽ quét toàn bộ mô hình và tìm các nút (nodes) của Analytical Member nằm trong vùng sai số (tolerance) nhưng chưa liên kết, và tự động gộp (snap) chúng vào nhau.", 100.0);
		if (toleranceInputDialog2.ShowDialog() != true)
		{
			return Result.Cancelled;
		}
		double num = UnitUtils.ConvertToInternalUnits(toleranceInputDialog2.ToleranceMm, UnitTypeId.Millimeters);
		try
		{
			List<AnalyticalMember> list = new FilteredElementCollector(document).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			Dictionary<ElementId, XYZ[]> dictionary = new Dictionary<ElementId, XYZ[]>();
			List<Tuple<AnalyticalMember, int, XYZ>> list2 = new List<Tuple<AnalyticalMember, int, XYZ>>();
			foreach (AnalyticalMember item2 in list)
			{
				if (item2.GetCurve() is Line line)
				{
					list2.Add(new Tuple<AnalyticalMember, int, XYZ>(item2, 0, line.GetEndPoint(0)));
					list2.Add(new Tuple<AnalyticalMember, int, XYZ>(item2, 1, line.GetEndPoint(1)));
					dictionary[item2.Id] = new XYZ[2]
					{
						line.GetEndPoint(0),
						line.GetEndPoint(1)
					};
				}
			}
			List<List<Tuple<AnalyticalMember, int, XYZ>>> list3 = new List<List<Tuple<AnalyticalMember, int, XYZ>>>();
			foreach (Tuple<AnalyticalMember, int, XYZ> item3 in list2)
			{
				bool flag = false;
				foreach (List<Tuple<AnalyticalMember, int, XYZ>> item4 in list3)
				{
					if (!(item4[0].Item3.DistanceTo(item3.Item3) > num))
					{
						item4.Add(item3);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list3.Add(new List<Tuple<AnalyticalMember, int, XYZ>> { item3 });
				}
			}
			int num2 = 0;
			int num3 = 0;
			using (Transaction transaction = new Transaction(document, "Tự động kết nối Analytical Nodes"))
			{
				transaction.Start();
				foreach (List<Tuple<AnalyticalMember, int, XYZ>> item5 in list3)
				{
					if (item5.Count <= 1)
					{
						continue;
					}
					bool flag2 = true;
					XYZ item = item5[0].Item3;
					for (int i = 1; i < item5.Count; i++)
					{
						if (!item5[i].Item3.IsAlmostEqualTo(item))
						{
							flag2 = false;
							break;
						}
					}
					if (flag2)
					{
						continue;
					}
					num2++;
					XYZ xYZ = XYZ.Zero;
					Tuple<AnalyticalMember, int, XYZ> tuple = item5.FirstOrDefault((Tuple<AnalyticalMember, int, XYZ> n) => n.Item1.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn);
					if (tuple != null)
					{
						xYZ = tuple.Item3;
					}
					else
					{
						foreach (Tuple<AnalyticalMember, int, XYZ> item6 in item5)
						{
							xYZ += item6.Item3;
						}
						xYZ /= (double)item5.Count;
					}
					foreach (Tuple<AnalyticalMember, int, XYZ> item7 in item5)
					{
						dictionary[item7.Item1.Id][item7.Item2] = xYZ;
					}
				}
				foreach (AnalyticalMember item8 in list)
				{
					if (dictionary.ContainsKey(item8.Id))
					{
						XYZ xYZ2 = dictionary[item8.Id][0];
						XYZ xYZ3 = dictionary[item8.Id][1];
						if (!xYZ2.IsAlmostEqualTo(xYZ3) && item8.GetCurve() is Line line2 && (!line2.GetEndPoint(0).IsAlmostEqualTo(xYZ2) || !line2.GetEndPoint(1).IsAlmostEqualTo(xYZ3)))
						{
							item8.SetCurve(Line.CreateBound(xYZ2, xYZ3));
							num3++;
						}
					}
				}
				transaction.Commit();
			}
			TaskDialog.Show("Hoàn tất", $"Phát hiện {num2} vị trí rời rạc. Đã tự động kết nối {num3} Analytical Members vào nhau.");
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool M7PV0R67LcSLLERbQeGK()
	{
		return Mny1Ve67UbQUonm5vGPv == null;
	}
}
