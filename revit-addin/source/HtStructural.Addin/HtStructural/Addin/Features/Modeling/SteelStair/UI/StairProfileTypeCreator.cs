using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.Truss.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class StairProfileTypeCreator
{
	private readonly Document jmkeAEa97Q5;

	internal static object i8xv1fQPWhi4UmC4AEAB;

	public StairProfileTypeCreator(Document document_1)
	{
		jmkeAEa97Q5 = document_1 ?? throw new ArgumentNullException("document");
	}

	public StairProfileTypeResult Create(StairProfileTypeRequest request)
	{
		Validate(request);
		BuiltInCategory category = ((request.Target != SteelStairProfileTarget.Column) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
		List<FamilySymbol> ienumerable_ = new FilteredElementCollector(jmkeAEa97Q5).OfCategory(category).OfClass(typeof(FamilySymbol)).WhereElementIsElementType()
			.Cast<FamilySymbol>()
			.ToList();
		FamilySymbol familySymbol = TfJeA58koZN(ienumerable_, request);
		if (familySymbol == null)
		{
			throw new InvalidOperationException("Không tìm thấy Family nền đúng dạng tiết diện trong Project. Hãy nạp một Family " + FamilyHint(request.Category) + " rồi thử lại.");
		}
		FamilySymbol familySymbol2;
		using (Transaction transaction = new Transaction(jmkeAEa97Q5, "HT: Tạo tiết diện cầu thang thép"))
		{
			transaction.Start();
			string name = lxPeAOqfDq5(familySymbol, request.Name.Trim());
			familySymbol2 = familySymbol.Duplicate(name) as FamilySymbol;
			if (familySymbol2 == null)
			{
				transaction.RollBack();
				throw new InvalidOperationException("Không nhân bản được Family Type nền đã chọn.");
			}
			List<string> list = XbZeAqoRuiR(familySymbol2, request);
			if (list.Count > 0)
			{
				transaction.RollBack();
				throw new InvalidOperationException("Family nền không có đủ tham số kích thước có thể chỉnh: " + string.Join(", ", list) + ". Không tạo Type để tránh sai hình học.");
			}
			transaction.Commit();
		}
		StairProfileTypeResult stairProfileTypeResult2 = new StairProfileTypeResult
		{
			UniqueId = familySymbol2.UniqueId,
			FamilyName = familySymbol2.FamilyName,
			TypeName = familySymbol2.Name,
			Target = request.Target
		};
		if (request.SaveToLibrary)
		{
			try
			{
				SteelProfile xrQ3Qgl3YVo1VrSAZkRG_ = new SteelProfile
				{
					Name = familySymbol2.Name,
					Category = request.Category,
					Standard = "HT Custom",
					Height = request.HeightMm,
					Width = request.WidthMm,
					WebThickness = request.WebThicknessMm,
					FlangeThickness = request.FlangeThicknessMm,
					Gap = request.GapMm,
					IsCustom = true
				};
				stairProfileTypeResult2.SavedToLibrary = SteelProfileDatabase.Instance.hm4lMEJJqLg(xrQ3Qgl3YVo1VrSAZkRG_, out var string_);
				if (!stairProfileTypeResult2.SavedToLibrary)
				{
					stairProfileTypeResult2.Warning = "Đã tạo Family Type nhưng chưa lưu được thư viện SQLite: " + string_;
				}
			}
			catch (Exception ex)
			{
				stairProfileTypeResult2.Warning = "Đã tạo Family Type nhưng chưa lưu được thư viện SQLite: " + ex.Message;
			}
		}
		return stairProfileTypeResult2;
	}

	private static void Validate(StairProfileTypeRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (!string.IsNullOrWhiteSpace(request.Name))
		{
			if (!(request.HeightMm > 0.0) || !(request.WebThicknessMm > 0.0))
			{
				throw new InvalidOperationException("Chiều cao và chiều dày phải lớn hơn 0.");
			}
			if (request.Category != "PIPE_ROUND" && request.WidthMm <= 0.0)
			{
				throw new InvalidOperationException("Chiều rộng phải lớn hơn 0.");
			}
			if (!KrheAKZlmef(request.Category) || request.FlangeThicknessMm > 0.0)
			{
				double val = ((!(request.Category == "PIPE_ROUND")) ? request.WidthMm : request.HeightMm);
				if (request.WebThicknessMm * 2.0 >= Math.Min(request.HeightMm, val))
				{
					throw new InvalidOperationException("Chiều dày tiết diện quá lớn so với kích thước bao.");
				}
				return;
			}
			throw new InvalidOperationException("Chiều dày cánh phải lớn hơn 0.");
		}
		throw new InvalidOperationException("Tên tiết diện đang để trống.");
	}

	private FamilySymbol TfJeA58koZN(IEnumerable<FamilySymbol> ienumerable_0, StairProfileTypeRequest stairProfileTypeRequest_0)
	{
		FamilySymbol iQBJZOsbff6 = null;
		if (!string.IsNullOrWhiteSpace(stairProfileTypeRequest_0.PreferredBaseSymbolUniqueId))
		{
			iQBJZOsbff6 = jmkeAEa97Q5.GetElement(stairProfileTypeRequest_0.PreferredBaseSymbolUniqueId) as FamilySymbol;
		}
		if (iQBJZOsbff6 == null || !ienumerable_0.Any((FamilySymbol item) => item.Id == iQBJZOsbff6.Id) || !jsmeAuPTqGd(iQBJZOsbff6, stairProfileTypeRequest_0))
		{
			return (from symbol in ienumerable_0
				where jsmeAuPTqGd(symbol, stairProfileTypeRequest_0)
				orderby Vl2eA1uE8Dy(symbol, stairProfileTypeRequest_0.Category) descending, symbol.FamilyName
				select symbol).FirstOrDefault();
		}
		return iQBJZOsbff6;
	}

	private static bool jsmeAuPTqGd(object object_1, StairProfileTypeRequest stairProfileTypeRequest_0)
	{
		object obj;
		if (object_1 != null)
		{
			obj = ((ElementType)object_1).FamilyName;
			if (obj != null)
			{
				goto IL_0015;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0015;
		IL_0028:
		object obj2;
		string text = ((string?)obj + " " + (string?)obj2).ToLowerInvariant();
		if (new string[5] { "concrete", "precast", "btct", "timber", "wood" }.Any(text.Contains))
		{
			return false;
		}
		object obj3;
		if (stairProfileTypeRequest_0 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = stairProfileTypeRequest_0.Category;
			if (obj3 != null)
			{
				goto IL_01eb;
			}
		}
		obj3 = string.Empty;
		goto IL_01eb;
		IL_01eb:
		switch (((string)obj3).ToUpperInvariant())
		{
		case "C_CHANNEL":
			return FO7eA7AGxJA(text, "channel", "c shape", "c-shape", "pfc", "u profile", "c150");
		case "LL_DOUBLE_ANGLE":
			return FO7eA7AGxJA(text, "double angle", "2l", "double l");
		default:
			return false;
		case "L_ANGLE":
			if (FO7eA7AGxJA(text, "angle", "l shape", "l-angle"))
			{
				return !text.Contains("double");
			}
			return false;
		case "PIPE_ROUND":
			return FO7eA7AGxJA(text, "round", "pipe", "circular", "chs", "ống", "ong");
		case "H_BEAM":
		case "I_BEAM":
			return FO7eA7AGxJA(text, "wide flange", "universal beam", "universal column", "i shape", "w shape", "hea", "heb", "ipe", "h beam", "i beam");
		case "BOX_RECT":
			if (FO7eA7AGxJA(text, "hss", "hollow", "shs", "rhs", "tube", "box", "hộp", "hop") && !FO7eA7AGxJA(text, "round", "pipe", "circular"))
			{
				bool flag;
				if (!(flag = Math.Abs(stairProfileTypeRequest_0.WidthMm - stairProfileTypeRequest_0.HeightMm) < 1.0) || !FO7eA7AGxJA(text, "rectangular", "rhs"))
				{
					if (flag || !FO7eA7AGxJA(text, "square", "shs"))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		IL_0015:
		if (object_1 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = ((Element)object_1).Name;
			if (obj2 != null)
			{
				goto IL_0028;
			}
		}
		obj2 = string.Empty;
		goto IL_0028;
	}

	private static int Vl2eA1uE8Dy(ElementType elementType_0, string string_0)
	{
		object obj;
		if (elementType_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = elementType_0.FamilyName;
			if (obj != null)
			{
				goto IL_000d;
			}
		}
		obj = string.Empty;
		goto IL_000d;
		IL_000d:
		string text = ((string)obj).ToLowerInvariant();
		int num = ((text.Contains("metric") || text.StartsWith("m_")) ? 4 : 0);
		string text2 = (string_0 ?? string.Empty).ToUpperInvariant();
		if (text2 == "BOX_RECT" && FO7eA7AGxJA(text, "shs", "rhs", "hss"))
		{
			num += 8;
		}
		if (text2 == "C_CHANNEL" && FO7eA7AGxJA(text, "channel", "c shape", "pfc"))
		{
			num += 8;
		}
		if ((text2 == "H_BEAM" || text2 == "I_BEAM") && FO7eA7AGxJA(text, "wide flange", "universal", "i shape"))
		{
			num += 8;
		}
		return num;
	}

	private static bool FO7eA7AGxJA(string string_0, params string[] tokens)
	{
		return tokens.Any((string token) => string_0.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0);
	}

	private string lxPeAOqfDq5(FamilySymbol familySymbol_0, string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from FamilySymbol symbol in new FilteredElementCollector(jmkeAEa97Q5).OfClass(typeof(FamilySymbol)).WhereElementIsElementType()
			where symbol.Family != null && familySymbol_0.Family != null && symbol.Family.Id == familySymbol_0.Family.Id
			select symbol.Name, StringComparer.OrdinalIgnoreCase);
		if (!hashSet.Contains(string_0))
		{
			return string_0;
		}
		int num = 2;
		string text;
		while (true)
		{
			if (num >= 1000)
			{
				throw new InvalidOperationException("Không tạo được tên Family Type duy nhất.");
			}
			text = string_0 + "-" + num;
			if (!hashSet.Contains(text))
			{
				break;
			}
			num++;
		}
		return text;
	}

	private static List<string> XbZeAqoRuiR(Element element_0, StairProfileTypeRequest stairProfileTypeRequest_0)
	{
		List<string> list = new List<string>();
		HashSet<string> iset_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<int> iset_2 = new HashSet<int>();
		mTyeAgI3q09(element_0, "chiều cao", stairProfileTypeRequest_0.HeightMm, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, new string[6] { "ht", "h", "d", "D", "Depth", "Height" }, iset_, iset_2, list);
		bool flag = (stairProfileTypeRequest_0.Category == "L_ANGLE" || stairProfileTypeRequest_0.Category == "LL_DOUBLE_ANGLE") && Math.Abs(stairProfileTypeRequest_0.WidthMm - stairProfileTypeRequest_0.HeightMm) < 1.0;
		bool flag2 = stairProfileTypeRequest_0.Category == "BOX_RECT" && Math.Abs(stairProfileTypeRequest_0.WidthMm - stairProfileTypeRequest_0.HeightMm) < 1.0;
		if (stairProfileTypeRequest_0.Category != "PIPE_ROUND")
		{
			List<string> list2 = new List<string>();
			mTyeAgI3q09(element_0, "chiều rộng", stairProfileTypeRequest_0.WidthMm, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, new string[5] { "b", "bf", "w", "W", "Width" }, iset_, iset_2, list2);
			if (list2.Count > 0 && !flag && !flag2)
			{
				list.AddRange(list2);
			}
		}
		BuiltInParameter value = ((!(stairProfileTypeRequest_0.Category == "BOX_RECT") && !(stairProfileTypeRequest_0.Category == "PIPE_ROUND")) ? BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS : BuiltInParameter.STRUCTURAL_SECTION_PIPESTANDARD_WALLNOMINALTHICKNESS);
		mTyeAgI3q09(element_0, "chiều dày", stairProfileTypeRequest_0.WebThicknessMm, value, new string[5] { "t", "tw", "Wall Nominal Thickness", "Wall Thickness", "Thickness" }, iset_, iset_2, list);
		if (KrheAKZlmef(stairProfileTypeRequest_0.Category))
		{
			mTyeAgI3q09(element_0, "chiều dày cánh", stairProfileTypeRequest_0.FlangeThicknessMm, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, new string[3] { "tf", "Flange Thickness", "flangeThickness" }, iset_, iset_2, list);
		}
		if (stairProfileTypeRequest_0.Category == "LL_DOUBLE_ANGLE")
		{
			mTyeAgI3q09(element_0, "khoảng hở", stairProfileTypeRequest_0.GapMm, null, new string[6] { "Gap", "gap", "g", "Separation", "Back to Back Distance", "s" }, iset_, iset_2, list);
		}
		return list;
	}

	private static void mTyeAgI3q09(Element element_0, object object_1, double double_0, BuiltInParameter? nullable_0, IEnumerable<string> ienumerable_0, ISet<string> iset_0, ISet<int> iset_1, ICollection<string> icollection_0)
	{
		double double_1 = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		if (nullable_0.HasValue)
		{
			Parameter parameter = element_0.get_Parameter(nullable_0.Value);
			if (parameter != null && !iset_1.Contains(parameter.Id.bqynAg4Pog4()) && Lq6eAarFKm4(parameter, double_1))
			{
				iset_1.Add(parameter.Id.bqynAg4Pog4());
				return;
			}
		}
		foreach (string item in ienumerable_0.Where((string name) => !iset_0.Contains(name)))
		{
			Parameter parameter2 = element_0.LookupParameter(item);
			if ((parameter2 == null || !iset_1.Contains(parameter2.Id.bqynAg4Pog4())) && Lq6eAarFKm4(parameter2, double_1))
			{
				iset_0.Add(item);
				iset_1.Add(parameter2.Id.bqynAg4Pog4());
				return;
			}
		}
		icollection_0.Add((string)object_1);
	}

	private static bool Lq6eAarFKm4(object object_1, double double_0)
	{
		if (object_1 == null || ((APIObject)object_1).IsReadOnly || ((Parameter)object_1).StorageType != StorageType.Double)
		{
			return false;
		}
		try
		{
			return ((Parameter)object_1).Set(double_0);
		}
		catch
		{
			return false;
		}
	}

	private static bool KrheAKZlmef(string string_0)
	{
		if (string_0 == "C_CHANNEL" || string_0 == "H_BEAM")
		{
			return true;
		}
		return string_0 == "I_BEAM";
	}

	private static string FamilyHint(object category)
	{
		return ((string)(category ?? string.Empty)).ToUpperInvariant() switch
		{
			"C_CHANNEL" => "C/U Channel", 
			"L_ANGLE" => "L-Angle", 
			"LL_DOUBLE_ANGLE" => "Double Angle", 
			"PIPE_ROUND" => "CHS/Pipe", 
			"BOX_RECT" => "HSS/SHS/RHS", 
			_ => "I/H/Wide Flange", 
		};
	}

	internal static bool j420BSQP8nG00jgRRHc4()
	{
		return i8xv1fQPWhi4UmC4AEAB == null;
	}
}
