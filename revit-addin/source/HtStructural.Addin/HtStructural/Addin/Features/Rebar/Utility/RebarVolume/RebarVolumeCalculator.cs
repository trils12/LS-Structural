using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarVolume;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarVolumeCalculator
{
	private readonly Document nAUeUanLGkW;

	private readonly RebarVolumeViewModel l2meUKQx7T7;

	internal static object mJNTWbQlpbYm9DqZhim2;

	public RebarVolumeCalculator(Document document_1, RebarVolumeViewModel rebarVolumeViewModel_1)
	{
		nAUeUanLGkW = document_1;
		l2meUKQx7T7 = rebarVolumeViewModel_1;
	}

	public void BrXeUgh6eDo()
	{
		List<BuiltInCategory> list = new List<BuiltInCategory>();
		if (l2meUKQx7T7.IncludeColumns)
		{
			list.Add(BuiltInCategory.OST_StructuralColumns);
		}
		if (l2meUKQx7T7.IncludeFraming)
		{
			list.Add(BuiltInCategory.OST_StructuralFraming);
		}
		if (l2meUKQx7T7.IncludeFoundations)
		{
			list.Add(BuiltInCategory.OST_StructuralFoundation);
		}
		if (l2meUKQx7T7.IncludeFloors)
		{
			list.Add(BuiltInCategory.OST_Floors);
		}
		if (l2meUKQx7T7.IncludeWalls)
		{
			list.Add(BuiltInCategory.OST_Walls);
		}
		if (!list.Any())
		{
			return;
		}
		string parameterName = l2meUKQx7T7.ParameterName;
		using Transaction transaction = new Transaction(nAUeUanLGkW, "Tính Thể Tích Thép");
		transaction.Start();
		SharedParameterHelper.stMntVMF4T7(nAUeUanLGkW, parameterName, list, SpecTypeId.Volume);
		IEnumerable<IGrouping<ElementId, Rebar>> enumerable = from r in new FilteredElementCollector(nAUeUanLGkW).OfClass(typeof(Rebar)).Cast<Rebar>().ToList()
			group r by r.GetHostId();
		int num = 0;
		foreach (IGrouping<ElementId, Rebar> item in enumerable)
		{
			ElementId key = item.Key;
			if (key == null || key == ElementId.InvalidElementId)
			{
				continue;
			}
			Element element = nAUeUanLGkW.GetElement(key);
			if (element == null || element.Category == null)
			{
				continue;
			}
			BuiltInCategory value = (BuiltInCategory)element.Category.Id.Value;
			if (list.Contains(value))
			{
				double value2 = item.Sum((Rebar r) => r.Volume);
				Parameter parameter = element.LookupParameter(parameterName);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(value2);
					num++;
				}
			}
		}
		transaction.Commit();
		TaskDialog.Show("Kết Quả", $"Đã tính toán và gán thể tích thép thành công cho {num} cấu kiện.");
	}

	internal static bool bNKPcWQltr2ZsyaWbyib()
	{
		return mJNTWbQlpbYm9DqZhim2 == null;
	}
}
