using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public static class McpUnitHelper
{
	private static object lHIRkhw752GQK4hlxmPK;

	public static double oMPLKCxaIFv(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	public static double NaILKiM0nmS(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	public static View kqXLKeHpk57(JObject jobject_0, Document document_0)
	{
		object obj;
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = jobject_0["viewId"];
			if (obj != null)
			{
				goto IL_0009;
			}
		}
		obj = jobject_0?["view_id"];
		goto IL_0009;
		IL_0009:
		JToken jToken = (JToken)obj;
		if (jToken != null && jToken.Type != JTokenType.Null)
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jToken.Value<int>());
			if (document_0.GetElement(id) is View result)
			{
				return result;
			}
		}
		return document_0.ActiveView;
	}

	internal static bool qJsqnOw7uwTwjgaq4VhU()
	{
		return lHIRkhw752GQK4hlxmPK == null;
	}
}
