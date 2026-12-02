using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Estimation.Quantity;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarNumberingService
{
	private static object Dnj9yAQMxwIGldDvXAtn;

	public static void rEneLxHrFfs(Document document_0, object object_1, out List<RebarNumberGroup> list_0)
	{
		list_0 = new List<RebarNumberGroup>();
		foreach (IGrouping<string, Rebar> item in from g in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).Cast<Rebar>().ToList()
				.GroupBy((Rebar r) =>
				{
					Parameter parameter2 = r.LookupParameter("Partition");
					return (parameter2 != null) ? parameter2.AsString() : "Chưa gắn Partition";
				})
			where !string.IsNullOrEmpty(g.Key) && g.Key != "Chưa gắn Partition"
			select g)
		{
			string key = item.Key;
			using IEnumerator<IGrouping<string, Rebar>> enumerator2 = item.GroupBy((Rebar r) =>
			{
				Parameter parameter2 = ((Element)r).get_Parameter(BuiltInParameter.REBAR_NUMBER);
				return (parameter2 == null) ? "0" : parameter2.AsString();
			}).GetEnumerator();
			RebarNumberGroup rebarNumberGroup2;
			object obj3;
			IGrouping<string, Rebar> current2;
			Rebar rebar;
			List<RebarNumberGroup> obj2;
			for (; enumerator2.MoveNext(); rebarNumberGroup2.Diameter = (string)obj3, rebarNumberGroup2.Count = current2.Sum((Rebar r) => r.Quantity), rebarNumberGroup2.RepresentativeRebar = rebar, rebarNumberGroup2.ShapeImage = RebarShapeImageRenderer.p78eC1kFr5p(rebar), obj2.Add(rebarNumberGroup2))
			{
				current2 = enumerator2.Current;
				string key2 = current2.Key;
				rebar = current2.First();
				Element element = null;
				try
				{
					ElementId hostId = rebar.GetHostId();
					if (hostId != ElementId.InvalidElementId)
					{
						element = document_0.GetElement(hostId);
					}
				}
				catch
				{
				}
				string categoryName = "Khác";
				if (element != null)
				{
					string text = element.Category.Name.ToLower();
					if (!text.Contains("beam") && !text.Contains("dầm") && !text.Contains("framing"))
					{
						if (text.Contains("column") || text.Contains("cột"))
						{
							categoryName = "Cột (Column)";
						}
						else if (!text.Contains("foundation") && !text.Contains("móng"))
						{
							if (text.Contains("floor") || text.Contains("sàn"))
							{
								categoryName = "Sàn (Slab)";
							}
						}
						else
						{
							categoryName = "Móng (Foundation)";
						}
					}
					else
					{
						categoryName = "Dầm (Beam)";
					}
				}
				string roleMatched = RebarRoleResolver.l5DeC6V1Sic(rebar, element);
				obj2 = list_0;
				rebarNumberGroup2 = new RebarNumberGroup
				{
					CategoryName = categoryName,
					PartitionName = key,
					RoleMatched = roleMatched,
					OldNumber = key2,
					NewNumber = ""
				};
				Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = parameter.AsValueString();
					if (obj3 != null)
					{
						continue;
					}
				}
				obj3 = "";
			}
		}
	}

	public static void TlqeLmR5Ik3(List<RebarNumberGroup> list_0, object object_1, int int_0)
	{
		hhqeLjJyEIa(list_0, new List<RebarNumberSortingRule> { (RebarNumberSortingRule)object_1 }, int_0);
	}

	public static void hhqeLjJyEIa(List<RebarNumberGroup> list_0, List<RebarNumberSortingRule> list_1, int int_0)
	{
		foreach (IGrouping<string, RebarNumberGroup> item in from p in list_0
			group p by p.PartitionName)
		{
			IOrderedEnumerable<RebarNumberGroup> orderedEnumerable = item.OrderBy((RebarNumberGroup p) => p.CategoryName).ThenBy((RebarNumberGroup p) =>
			{
				RebarNumberSortingRule zf7WqeC0AMe2EGfGVGV = list_1.FirstOrDefault((RebarNumberSortingRule r) => r.CategoryName == p.CategoryName);
				if (zf7WqeC0AMe2EGfGVGV == null)
				{
					return 999;
				}
				int num2 = zf7WqeC0AMe2EGfGVGV.RolesPriority.IndexOf(p.RoleMatched);
				return (num2 < 0) ? 999 : num2;
			}).ThenBy((RebarNumberGroup p) =>
			{
				RebarNumberSortingRule zf7WqeC0AMe2EGfGVGV = list_1.FirstOrDefault((RebarNumberSortingRule r) => r.CategoryName == p.CategoryName);
				return (zf7WqeC0AMe2EGfGVGV == null || !zf7WqeC0AMe2EGfGVGV.SortByElevation || p.RepresentativeRebar == null) ? 0.0 : (((Element)p.RepresentativeRebar).get_BoundingBox((View)null)?.Min.Z ?? 0.0);
			})
				.ThenByDescending((RebarNumberGroup p) =>
				{
					RebarNumberSortingRule zf7WqeC0AMe2EGfGVGV = list_1.FirstOrDefault((RebarNumberSortingRule r) => r.CategoryName == p.CategoryName);
					return (zf7WqeC0AMe2EGfGVGV != null && zf7WqeC0AMe2EGfGVGV.SortByDiameter && p.RepresentativeRebar != null) ? (((Element)p.RepresentativeRebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? 0.0) : 0.0;
				})
				.ThenByDescending((RebarNumberGroup p) =>
				{
					RebarNumberSortingRule zf7WqeC0AMe2EGfGVGV = list_1.FirstOrDefault((RebarNumberSortingRule r) => r.CategoryName == p.CategoryName);
					return (zf7WqeC0AMe2EGfGVGV == null || !zf7WqeC0AMe2EGfGVGV.SortByLength || p.RepresentativeRebar == null) ? 0.0 : (((Element)p.RepresentativeRebar).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? 0.0);
				});
			int num = int_0;
			foreach (RebarNumberGroup item2 in orderedEnumerable)
			{
				item2.NewNumber = num.ToString();
				num++;
			}
		}
	}

	public static void RD4eLNjUe0U(Document document_0, List<RebarNumberGroup> list_0)
	{
		IEnumerable<IGrouping<string, RebarNumberGroup>> enumerable = from p in list_0
			group p by p.PartitionName;
		NumberingSchemaType rebar = NumberingSchemaTypes.StructuralNumberingSchemas.Rebar;
		NumberingSchema numberingSchema = NumberingSchema.GetNumberingSchema(document_0, rebar);
		foreach (IGrouping<string, RebarNumberGroup> item in enumerable)
		{
			string key = item.Key;
			IList<IntegerRange> numbers = numberingSchema.GetNumbers(key);
			HashSet<int> hashSet = new HashSet<int>();
			foreach (IntegerRange item2 in numbers)
			{
				for (int num = item2.Low; num <= item2.High; num++)
				{
					hashSet.Add(num);
				}
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (RebarNumberGroup item3 in item)
			{
				if (int.TryParse(item3.OldNumber, out var result))
				{
					hashSet2.Add(result);
				}
			}
			HashSet<int> hashSet3 = new HashSet<int>(hashSet);
			hashSet3.ExceptWith(hashSet2);
			foreach (RebarNumberGroup item4 in item)
			{
				if (int.TryParse(item4.NewNumber, out var result2) && hashSet3.Contains(result2))
				{
					item4.RowGroupColor = "#40FF3333";
				}
			}
		}
	}

	public static void iD1eLcWJAo6(Document document_0, List<RebarNumberGroup> list_0)
	{
		IEnumerable<IGrouping<string, RebarNumberGroup>> enumerable = from p in list_0
			group p by p.PartitionName;
		NumberingSchemaType rebar = NumberingSchemaTypes.StructuralNumberingSchemas.Rebar;
		NumberingSchema numberingSchema = NumberingSchema.GetNumberingSchema(document_0, rebar);
		foreach (IGrouping<string, RebarNumberGroup> item in enumerable)
		{
			string FCcRY02Oupb = item.Key;
			IList<IntegerRange> numbers = numberingSchema.GetNumbers(FCcRY02Oupb);
			HashSet<int> hashSet = new HashSet<int>();
			foreach (IntegerRange item2 in numbers)
			{
				for (int num = item2.Low; num <= item2.High; num++)
				{
					hashSet.Add(num);
				}
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (RebarNumberGroup item3 in item)
			{
				if (int.TryParse(item3.OldNumber, out var result))
				{
					hashSet2.Add(result);
				}
			}
			HashSet<int> hashSet3 = new HashSet<int>(hashSet);
			hashSet3.ExceptWith(hashSet2);
			List<int> list = new List<int>();
			foreach (RebarNumberGroup item4 in item)
			{
				if (int.TryParse(item4.NewNumber, out var result2) && hashSet3.Contains(result2))
				{
					list.Add(result2);
				}
			}
			if (list.Count <= 0)
			{
				int num2 = ((numbers.Count > 0) ? numbers.Max((IntegerRange r) => r.High) : 0) + 1000;
				Dictionary<RebarNumberGroup, int> dictionary = new Dictionary<RebarNumberGroup, int>();
				foreach (RebarNumberGroup item5 in item)
				{
					if (int.TryParse(item5.OldNumber, out var result3) && int.TryParse(item5.NewNumber, out var result4) && result3 != result4)
					{
						int num3 = num2++;
						numberingSchema.ChangeNumber(FCcRY02Oupb, result3, num3);
						dictionary[item5] = num3;
					}
				}
				document_0.Regenerate();
				foreach (RebarNumberGroup item6 in item)
				{
					if (dictionary.TryGetValue(item6, out var value) && int.TryParse(item6.NewNumber, out var result5))
					{
						numberingSchema.ChangeNumber(FCcRY02Oupb, value, result5);
					}
				}
				continue;
			}
			List<ElementId> list2 = new List<ElementId>();
			foreach (Rebar item7 in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).Cast<Rebar>().Where((Rebar r) =>
			{
				Parameter parameter2 = r.LookupParameter("Partition");
				return parameter2 != null && parameter2.AsString() == FCcRY02Oupb;
			}))
			{
				Parameter parameter = ((Element)item7).get_Parameter(BuiltInParameter.REBAR_NUMBER);
				if (parameter != null && int.TryParse(parameter.AsString(), out var result6) && list.Contains(result6))
				{
					list2.Add(item7.Id);
				}
			}
			string string_ = $"Phát hiện trùng lặp số hiệu với các cấu kiện không được chọn hoặc khác Category trong cùng Partition '{FCcRY02Oupb}'.\nCác số hiệu bị trùng: {string.Join(", ", list.Distinct())}.\n\nVui lòng:\n1. Chọn 'Bắt đầu từ số hiệu' khác lớn hơn để tránh trùng.\n2. Hoặc tắt lọc Category (chọn 'Lọc Category: Tất cả') để quét và đánh số lại toàn bộ thép trong Partition.";
			throw new RebarNumberConflictException(FCcRY02Oupb, list.Distinct().ToList(), list2, string_);
		}
	}

	internal static bool tunDpTQMmu8Iecjk5Okt()
	{
		return Dnj9yAQMxwIGldDvXAtn == null;
	}
}
