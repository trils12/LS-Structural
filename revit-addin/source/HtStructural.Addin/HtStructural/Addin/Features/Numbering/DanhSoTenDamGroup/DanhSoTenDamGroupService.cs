using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DanhSoTenDamGroupService
{
	private class lpGYQCPsZr5An2SIMPFe
	{
		[CompilerGenerated]
		private readonly List<QJZiQmPsJAxuFMBkTAjl> KinPsPk438G;

		[CompilerGenerated]
		private readonly string nDZPsRb720N;

		public List<QJZiQmPsJAxuFMBkTAjl> Beams
		{
			[CompilerGenerated]
			get
			{
				return KinPsPk438G;
			}
		}

		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return nDZPsRb720N;
			}
		}

		public lpGYQCPsZr5An2SIMPFe(List<QJZiQmPsJAxuFMBkTAjl> list_1, string string_1)
		{
			KinPsPk438G = list_1;
			nDZPsRb720N = string_1;
		}
	}

	private class QJZiQmPsJAxuFMBkTAjl
	{
		[CompilerGenerated]
		private readonly FamilyInstance JnwPsDS5Yr9;

		[CompilerGenerated]
		private readonly LocationCurve pxgPsb3POZW;

		[CompilerGenerated]
		private readonly XYZ KedPsvbVC3g;

		[CompilerGenerated]
		private readonly XYZ HX9PsBItomE;

		[CompilerGenerated]
		private readonly XYZ f8uPsGFsMy0;

		[CompilerGenerated]
		private readonly XYZ ApkPshAgAxk;

		private static object WwxsEkXtjNmTF5udcrBl;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return JnwPsDS5Yr9;
			}
		}

		public LocationCurve LocationCurve
		{
			[CompilerGenerated]
			get
			{
				return pxgPsb3POZW;
			}
		}

		public XYZ P0
		{
			[CompilerGenerated]
			get
			{
				return KedPsvbVC3g;
			}
		}

		public XYZ P1
		{
			[CompilerGenerated]
			get
			{
				return HX9PsBItomE;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return f8uPsGFsMy0;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return ApkPshAgAxk;
			}
		}

		public QJZiQmPsJAxuFMBkTAjl(FamilyInstance familyInstance_1)
		{
			JnwPsDS5Yr9 = familyInstance_1;
			pxgPsb3POZW = familyInstance_1.Location as LocationCurve;
			if (LocationCurve != null && LocationCurve.Curve != null)
			{
				KedPsvbVC3g = LocationCurve.Curve.GetEndPoint(0);
				HX9PsBItomE = LocationCurve.Curve.GetEndPoint(1);
				f8uPsGFsMy0 = (P0 + P1) / 2.0;
				ApkPshAgAxk = (P1 - P0).Normalize();
			}
		}

		internal static bool fRMQYwXtN3usoDhVsNUI()
		{
			return WwxsEkXtjNmTF5udcrBl == null;
		}
	}

	private Document AkbUXM2DwhW;

	private List<FamilyInstance> XvvUX9JtxEp;

	private DanhSoTenDamGroupViewModel suOUXxmI2Il;

	internal static object gk2kMhwB8SFqkG0hZXjN;

	public DanhSoTenDamGroupService(Document document_1, List<FamilyInstance> list_1, DanhSoTenDamGroupViewModel danhSoTenDamGroupViewModel_1)
	{
		AkbUXM2DwhW = document_1;
		XvvUX9JtxEp = list_1;
		suOUXxmI2Il = danhSoTenDamGroupViewModel_1;
	}

	public List<DamMarkPreviewItem> eK6UXncsNpq()
	{
		List<QJZiQmPsJAxuFMBkTAjl> list = (from b in XvvUX9JtxEp
			select new QJZiQmPsJAxuFMBkTAjl(b) into w
			where w.LocationCurve != null
			select w).ToList();
		List<DamMarkPreviewItem> list2 = new List<DamMarkPreviewItem>();
		List<QJZiQmPsJAxuFMBkTAjl> list3 = new List<QJZiQmPsJAxuFMBkTAjl>();
		List<QJZiQmPsJAxuFMBkTAjl> list4 = new List<QJZiQmPsJAxuFMBkTAjl>();
		List<QJZiQmPsJAxuFMBkTAjl> list5 = new List<QJZiQmPsJAxuFMBkTAjl>();
		foreach (QJZiQmPsJAxuFMBkTAjl item in list)
		{
			double num = item.Direction.AngleTo(XYZ.BasisX);
			if (!(num <= Math.PI / 2.0))
			{
				num = Math.PI - num;
			}
			if (num >= Math.PI / 6.0)
			{
				if (num <= Math.PI / 3.0)
				{
					list5.Add(item);
				}
				else
				{
					list4.Add(item);
				}
			}
			else
			{
				list3.Add(item);
			}
		}
		List<List<QJZiQmPsJAxuFMBkTAjl>> list6 = nKKUXUfKtyU(list3, "X");
		List<List<QJZiQmPsJAxuFMBkTAjl>> list7 = nKKUXUfKtyU(list4, "Y");
		List<List<QJZiQmPsJAxuFMBkTAjl>> list8 = nKKUXUfKtyU(list5, "S");
		if (!suOUXxmI2Il.SeparateByDirection)
		{
			List<lpGYQCPsZr5An2SIMPFe> list9 = new List<lpGYQCPsZr5An2SIMPFe>();
			foreach (List<QJZiQmPsJAxuFMBkTAjl> item2 in list6)
			{
				list9.Add(new lpGYQCPsZr5An2SIMPFe(item2, "X"));
			}
			foreach (List<QJZiQmPsJAxuFMBkTAjl> item3 in list7)
			{
				list9.Add(new lpGYQCPsZr5An2SIMPFe(item3, "Y"));
			}
			foreach (List<QJZiQmPsJAxuFMBkTAjl> item4 in list8)
			{
				list9.Add(new lpGYQCPsZr5An2SIMPFe(item4, "S"));
			}
			int num2 = suOUXxmI2Il.StartNumber;
			foreach (lpGYQCPsZr5An2SIMPFe item5 in list9)
			{
				K7UUXCADc9B(item5.Beams, num2, item5.Direction, list2);
				num2++;
			}
		}
		else
		{
			woMUXLFlN6M(list6, suOUXxmI2Il.StartNumber, "X", list2);
			woMUXLFlN6M(list7, suOUXxmI2Il.StartNumber, "Y", list2);
			woMUXLFlN6M(list8, suOUXxmI2Il.StartNumber, "S", list2);
		}
		return list2;
	}

	public void jXcUXsDXe2h(IEnumerable<DamMarkPreviewItem> ienumerable_0)
	{
		using TransactionGroup transactionGroup = new TransactionGroup(AkbUXM2DwhW, "Danh so dam tich hop");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(AkbUXM2DwhW, "Gan thong so Mark cho Dam"))
		{
			transaction.Start();
			foreach (DamMarkPreviewItem item in ienumerable_0)
			{
				Element element = AkbUXM2DwhW.GetElement(item.BeamId);
				if (element != null)
				{
					Parameter parameter = lA3UXHPD2Jh(element as FamilyInstance);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(item.NewMark);
					}
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
	}

	private Parameter lA3UXHPD2Jh(FamilyInstance familyInstance_0)
	{
		if (familyInstance_0 == null)
		{
			return null;
		}
		string selectedParameter = suOUXxmI2Il.SelectedParameter;
		if (!string.IsNullOrEmpty(selectedParameter) && !(selectedParameter == "Mark"))
		{
			return familyInstance_0.LookupParameter(selectedParameter);
		}
		return ((Element)familyInstance_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
	}

	private List<List<QJZiQmPsJAxuFMBkTAjl>> nKKUXUfKtyU(List<QJZiQmPsJAxuFMBkTAjl> list_1, string string_0)
	{
		List<List<QJZiQmPsJAxuFMBkTAjl>> list = new List<List<QJZiQmPsJAxuFMBkTAjl>>();
		if (list_1.Count != 0)
		{
			if (!suOUXxmI2Il.GroupContinuousBeams)
			{
				List<QJZiQmPsJAxuFMBkTAjl> source = list_1.ToList();
				source = ((string_0 == "Y") ? (from b in source
					orderby b.Center.X, b.Center.Y
					select b).ToList() : (from b in source
					orderby b.Center.Y, b.Center.X
					select b).ToList());
				foreach (QJZiQmPsJAxuFMBkTAjl item in source)
				{
					list.Add(new List<QJZiQmPsJAxuFMBkTAjl> { item });
				}
			}
			else
			{
				double hYAPsfVSpTU = 25.0 / 762.0;
				List<QJZiQmPsJAxuFMBkTAjl> list2 = new List<QJZiQmPsJAxuFMBkTAjl>();
				List<QJZiQmPsJAxuFMBkTAjl> list3 = list_1.ToList();
				List<QJZiQmPsJAxuFMBkTAjl> list5;
				if (string_0 == "X" || string_0 == "Y")
				{
					while (list3.Count > 0)
					{
						QJZiQmPsJAxuFMBkTAjl qjziQmPsJAxuFMBkTAjl_ = list3.OrderBy((QJZiQmPsJAxuFMBkTAjl b) => pIKUXeVnVak(b, string_0)).First();
						double H8GPsSRn596 = pIKUXeVnVak(qjziQmPsJAxuFMBkTAjl_, string_0);
						List<QJZiQmPsJAxuFMBkTAjl> list4 = list3.Where((QJZiQmPsJAxuFMBkTAjl b) => Math.Abs(pIKUXeVnVak(b, string_0) - H8GPsSRn596) <= hYAPsfVSpTU).ToList();
						if (!(string_0 == "X"))
						{
							List<QJZiQmPsJAxuFMBkTAjl> collection = list4.OrderBy((QJZiQmPsJAxuFMBkTAjl b) => b.Center.Y).ToList();
							list2.AddRange(collection);
						}
						else
						{
							List<QJZiQmPsJAxuFMBkTAjl> collection2 = list4.OrderBy((QJZiQmPsJAxuFMBkTAjl b) => b.Center.X).ToList();
							list2.AddRange(collection2);
						}
						foreach (QJZiQmPsJAxuFMBkTAjl item2 in list4)
						{
							list3.Remove(item2);
						}
					}
					list5 = list2;
				}
				else
				{
					list5 = (from b in list_1
						orderby pIKUXeVnVak(b, string_0), b.Center.X
						select b).ToList();
				}
				if (list5.Count > 0)
				{
					List<QJZiQmPsJAxuFMBkTAjl> list6 = new List<QJZiQmPsJAxuFMBkTAjl> { list5[0] };
					double num = pIKUXeVnVak(list5[0], string_0);
					for (int num2 = 1; num2 < list5.Count; num2++)
					{
						QJZiQmPsJAxuFMBkTAjl qJZiQmPsJAxuFMBkTAjl = list5[num2];
						double num3 = pIKUXeVnVak(qJZiQmPsJAxuFMBkTAjl, string_0);
						if (!((!(Math.Abs(num3 - num) > hYAPsfVSpTU) && CHsUXlYgfqW(list5[0], qJZiQmPsJAxuFMBkTAjl, string_0)) & qG1UXiEetZ0(list6, qJZiQmPsJAxuFMBkTAjl)))
						{
							list.Add(list6);
							list6 = new List<QJZiQmPsJAxuFMBkTAjl> { qJZiQmPsJAxuFMBkTAjl };
							num = num3;
						}
						else
						{
							list6.Add(qJZiQmPsJAxuFMBkTAjl);
							num = list6.Average((QJZiQmPsJAxuFMBkTAjl b) => pIKUXeVnVak(b, string_0));
						}
					}
					list.Add(list6);
				}
			}
			return list;
		}
		return list;
	}

	private void woMUXLFlN6M(List<List<QJZiQmPsJAxuFMBkTAjl>> list_1, int int_0, string string_0, List<DamMarkPreviewItem> list_2)
	{
		int num = int_0;
		foreach (List<QJZiQmPsJAxuFMBkTAjl> item in list_1)
		{
			K7UUXCADc9B(item, num, string_0, list_2);
			num++;
		}
	}

	private void K7UUXCADc9B(List<QJZiQmPsJAxuFMBkTAjl> list_1, int int_0, string string_0, List<DamMarkPreviewItem> list_2)
	{
		List<QJZiQmPsJAxuFMBkTAjl> list = list_1.ToList();
		list = ((string_0 == "Y") ? list_1.OrderBy((QJZiQmPsJAxuFMBkTAjl b) => b.Center.Y).ToList() : list_1.OrderBy((QJZiQmPsJAxuFMBkTAjl b) => b.Center.X).ToList());
		int num = 1;
		string text = null;
		bool flag = true;
		foreach (QJZiQmPsJAxuFMBkTAjl item in list)
		{
			Parameter parameter = lA3UXHPD2Jh(item.Instance);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0071;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0071;
			IL_0071:
			string text2 = (string)obj;
			if (!flag && (!suOUXxmI2Il.GroupSegmentsByOldMark || text2 != text))
			{
				num++;
			}
			flag = false;
			text = text2;
			string newValue = "";
			if (string.IsNullOrWhiteSpace(suOUXxmI2Il.LevelPrefix))
			{
				if (item.Instance.LevelId != ElementId.InvalidElementId && AkbUXM2DwhW.GetElement(item.Instance.LevelId) is Level level)
				{
					newValue = level.Name;
				}
			}
			else
			{
				newValue = suOUXxmI2Il.LevelPrefix;
			}
			string newValue2 = ((!suOUXxmI2Il.SeparateByDirection) ? "" : string_0);
			string text3 = suOUXxmI2Il.NameFormat.Replace("{T}", newValue).Replace("{P}", newValue2).Replace("{N}", int_0.ToString());
			bool flag2 = suOUXxmI2Il.UniqueNamePerBeam;
			if (suOUXxmI2Il.OnlyIndexIfMultiSpan && list.Count <= 1)
			{
				flag2 = false;
			}
			text3 = (flag2 ? text3.Replace("{S}", num.ToString()) : text3.Replace("-{S}", "").Replace(".{S}", "").Replace("_{S}", "")
				.Replace("{S}", ""));
			list_2.Add(new DamMarkPreviewItem
			{
				BeamId = item.Instance.Id,
				DirectionGroup = string_0,
				GroupIndex = int_0,
				OldMark = text2,
				NewMark = text3
			});
		}
	}

	private bool qG1UXiEetZ0(List<QJZiQmPsJAxuFMBkTAjl> list_1, QJZiQmPsJAxuFMBkTAjl qjziQmPsJAxuFMBkTAjl_0)
	{
		double num = 3.2808398950131235;
		foreach (QJZiQmPsJAxuFMBkTAjl item in list_1)
		{
			double num2 = item.Center.DistanceTo(qjziQmPsJAxuFMBkTAjl_0.Center);
			double num3 = ((!(item.LocationCurve?.Curve != null)) ? 0.0 : item.LocationCurve.Curve.Length);
			double num4 = ((!(qjziQmPsJAxuFMBkTAjl_0.LocationCurve?.Curve != null)) ? 0.0 : qjziQmPsJAxuFMBkTAjl_0.LocationCurve.Curve.Length);
			if (!(num2 - (num3 + num4) / 2.0 > num))
			{
				return true;
			}
		}
		return false;
	}

	private double pIKUXeVnVak(QJZiQmPsJAxuFMBkTAjl qjziQmPsJAxuFMBkTAjl_0, string string_0)
	{
		if (!(string_0 == "X"))
		{
			if (string_0 == "Y")
			{
				return qjziQmPsJAxuFMBkTAjl_0.Center.X;
			}
			double y = qjziQmPsJAxuFMBkTAjl_0.Direction.Y;
			double num = 0.0 - qjziQmPsJAxuFMBkTAjl_0.Direction.X;
			double num2 = 0.0 - (y * qjziQmPsJAxuFMBkTAjl_0.P0.X + num * qjziQmPsJAxuFMBkTAjl_0.P0.Y);
			if (qjziQmPsJAxuFMBkTAjl_0.Direction.X < 0.0 || (Math.Abs(qjziQmPsJAxuFMBkTAjl_0.Direction.X) < 1E-06 && qjziQmPsJAxuFMBkTAjl_0.Direction.Y < 0.0))
			{
				num2 = 0.0 - num2;
			}
			return num2;
		}
		return qjziQmPsJAxuFMBkTAjl_0.Center.Y;
	}

	private bool CHsUXlYgfqW(QJZiQmPsJAxuFMBkTAjl qjziQmPsJAxuFMBkTAjl_0, QJZiQmPsJAxuFMBkTAjl qjziQmPsJAxuFMBkTAjl_1, string string_0)
	{
		if (string_0 == "X" || string_0 == "Y")
		{
			return true;
		}
		double num = qjziQmPsJAxuFMBkTAjl_0.Direction.AngleTo(qjziQmPsJAxuFMBkTAjl_1.Direction);
		if (num > Math.PI / 2.0)
		{
			num = Math.PI - num;
		}
		return num < Math.PI / 18.0;
	}

	internal static bool bXpjsxwB5heG6XIThAYh()
	{
		return gk2kMhwB8SFqkG0hZXjN == null;
	}
}
