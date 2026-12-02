using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.UI;

[Transaction(TransactionMode.Manual)]
public class ExtendTrimAnalyticalMembersCommand : IExternalCommand
{
	private static object kZm1VD67n0i4UlX5ZUsf;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		ToleranceInputDialog toleranceInputDialog2 = new ToleranceInputDialog("Extend/Trim Analytical Members", "Công cụ quét toàn bộ mô hình để Extend hoặc Trim các đầu ngàm tự do (free endpoints) của Analytical Member dọc theo trục của nó để đâm vào thanh giao nhau gần nhất.", 100.0);
		if (toleranceInputDialog2.ShowDialog() != true)
		{
			return Result.Cancelled;
		}
		double num = UnitUtils.ConvertToInternalUnits(toleranceInputDialog2.ToleranceMm, UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters);
		try
		{
			List<AnalyticalMember> list = new FilteredElementCollector(document).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>().ToList();
			List<Tuple<AnalyticalMember, Line, XYZ, XYZ>> list2 = new List<Tuple<AnalyticalMember, Line, XYZ, XYZ>>();
			List<Tuple<AnalyticalMember, XYZ>> list3 = new List<Tuple<AnalyticalMember, XYZ>>();
			foreach (AnalyticalMember item5 in list)
			{
				if (item5.GetCurve() is Line line)
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					list2.Add(new Tuple<AnalyticalMember, Line, XYZ, XYZ>(item5, line, endPoint, endPoint2));
					list3.Add(new Tuple<AnalyticalMember, XYZ>(item5, endPoint));
					list3.Add(new Tuple<AnalyticalMember, XYZ>(item5, endPoint2));
				}
			}
			Dictionary<ElementId, XYZ[]> dictionary = new Dictionary<ElementId, XYZ[]>();
			foreach (Tuple<AnalyticalMember, Line, XYZ, XYZ> item6 in list2)
			{
				dictionary[item6.Item1.Id] = new XYZ[2] { item6.Item3, item6.Item4 };
			}
			int num3 = 0;
			foreach (Tuple<AnalyticalMember, Line, XYZ, XYZ> item7 in list2)
			{
				AnalyticalMember item = item7.Item1;
				Line item2 = item7.Item2;
				XYZ[] array = new XYZ[2] { item7.Item3, item7.Item4 };
				for (int i = 0; i < 2; i++)
				{
					XYZ xYZ = array[i];
					bool flag = true;
					foreach (Tuple<AnalyticalMember, XYZ> item8 in list3)
					{
						if (item8.Item1.Id != item.Id && !(item8.Item2.DistanceTo(xYZ) >= 1E-05))
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
					XYZ xYZ2 = null;
					double num4 = double.MaxValue;
					foreach (Tuple<AnalyticalMember, Line, XYZ, XYZ> item9 in list2)
					{
						AnalyticalMember item3 = item9.Item1;
						if (item.Id == item3.Id)
						{
							continue;
						}
						Line item4 = item9.Item2;
						if (!sntjdDBXlDo(item2, item4, out var xyz_, out var xyz_2) || !(xyz_.DistanceTo(xyz_2) <= num2))
						{
							continue;
						}
						XYZ endPoint3 = item4.GetEndPoint(0);
						XYZ endPoint4 = item4.GetEndPoint(1);
						if ((xyz_2 - endPoint3).DotProduct(xyz_2 - endPoint4) <= 1E-05)
						{
							double num5 = xYZ.DistanceTo(xyz_2);
							if (num5 > 1E-05 && num5 <= num && num5 < num4)
							{
								num4 = num5;
								xYZ2 = xyz_2;
							}
						}
					}
					if (xYZ2 != null)
					{
						dictionary[item.Id][i] = xYZ2;
					}
				}
			}
			using (Transaction transaction = new Transaction(document, "Auto Extend/Trim Analytical Members"))
			{
				transaction.Start();
				foreach (AnalyticalMember item10 in list)
				{
					if (dictionary.ContainsKey(item10.Id))
					{
						XYZ xYZ3 = dictionary[item10.Id][0];
						XYZ xYZ4 = dictionary[item10.Id][1];
						if (!xYZ3.IsAlmostEqualTo(xYZ4) && item10.GetCurve() is Line line2 && (!line2.GetEndPoint(0).IsAlmostEqualTo(xYZ3) || !line2.GetEndPoint(1).IsAlmostEqualTo(xYZ4)))
						{
							item10.SetCurve(Line.CreateBound(xYZ3, xYZ4));
							num3++;
						}
					}
				}
				transaction.Commit();
			}
			TaskDialog.Show("Hoàn tất", $"Đã Extend/Trim thành công {num3} điểm đầu mút (nodes) vào các dầm/cột giao thoa.");
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	private bool sntjdDBXlDo(Line line_0, Line line_1, out XYZ xyz_0, out XYZ xyz_1)
	{
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ direction = line_0.Direction;
		XYZ endPoint2 = line_1.GetEndPoint(0);
		XYZ direction2 = line_1.Direction;
		XYZ source = endPoint - endPoint2;
		double num = direction.DotProduct(direction);
		double num2 = direction.DotProduct(direction2);
		double num3 = direction2.DotProduct(direction2);
		double num4 = direction.DotProduct(source);
		double num5 = direction2.DotProduct(source);
		double num6 = num * num3 - num2 * num2;
		if (Math.Abs(num6) >= 1E-09)
		{
			double num7 = (num2 * num5 - num3 * num4) / num6;
			double num8 = (num * num5 - num2 * num4) / num6;
			xyz_0 = endPoint + num7 * direction;
			xyz_1 = endPoint2 + num8 * direction2;
			return true;
		}
		xyz_0 = XYZ.Zero;
		xyz_1 = XYZ.Zero;
		return false;
	}

	internal static bool FDVW3v67sAT1FexQPgAJ()
	{
		return kZm1VD67n0i4UlX5ZUsf == null;
	}
}
