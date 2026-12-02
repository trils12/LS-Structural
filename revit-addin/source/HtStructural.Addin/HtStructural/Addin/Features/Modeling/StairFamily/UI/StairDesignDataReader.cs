using System;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairDesignDataReader
{
	internal static object sRj3QBQC8B00QKv30Yae;

	public static bool zhaiAAOXFwT(Document document_0, object object_1, out StairFamilyContext stairFamilyContext_0, out string string_0)
	{
		stairFamilyContext_0 = null;
		string_0 = string.Empty;
		try
		{
			if (object_1 is FamilyInstance { Symbol: var symbol } familyInstance)
			{
				if (symbol != null)
				{
					if (symbol.LookupParameter("HT_Stair_DesignData") != null || symbol.LookupParameter("HT_Stair_Width") != null)
					{
						if (!StairDesignDataSerializer.jQEc40UXqlH(symbol, out var vhuFOwTVNoCaN7jEGYxK_, out var string_1) || vhuFOwTVNoCaN7jEGYxK_ == null)
						{
							string_0 = string_1;
							return false;
						}
						StairImportedPlan plan = vhuFOwTVNoCaN7jEGYxK_.ImportedPlan ?? StairLayoutPlanConverter.fL9cYU3EBmA(vhuFOwTVNoCaN7jEGYxK_);
						Transform right = StairFamilyBuilder.qXscEYrdIQA(vhuFOwTVNoCaN7jEGYxK_);
						Transform toProject = familyInstance.GetTotalTransform().Multiply(right);
						stairFamilyContext_0 = new StairFamilyContext
						{
							Document = document_0,
							Instance = familyInstance,
							Layout = vhuFOwTVNoCaN7jEGYxK_,
							Plan = plan,
							ToProject = toProject
						};
						string_0 = string_1;
						return true;
					}
					string_0 = "Family duoc chon khong phai cau thang HT.";
					return false;
				}
				string_0 = "Family Instance khong co Type hop le.";
				return false;
			}
			string_0 = "Phan tu duoc chon khong phai Family Instance.";
			return false;
		}
		catch (Exception ex)
		{
			stairFamilyContext_0 = null;
			string_0 = "Khong doc duoc du lieu thiet ke cau thang: " + ex.Message;
			return false;
		}
	}

	internal static bool aFNYRpQC5lNZr9lu3YpW()
	{
		return sRj3QBQC8B00QKv30Yae == null;
	}
}
