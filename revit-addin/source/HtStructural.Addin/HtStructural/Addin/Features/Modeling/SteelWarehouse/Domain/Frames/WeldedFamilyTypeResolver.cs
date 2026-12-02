using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Revit.Families;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class WeldedFamilyTypeResolver
{
	private static readonly IReadOnlyDictionary<string, Func<WeldedSectionDefinition, double>> QrrMyd4NgvS;

	private readonly Document jDuMypdpc0E;

	private readonly WeldedFamilyManifestService RdQMyt3sdFn;

	private static object TQrFt8Q7eDMse1XivTSG;

	public WeldedFamilyTypeResolver(Document document_1, WeldedFamilyManifestService weldedFamilyManifestService_1)
	{
		jDuMypdpc0E = document_1 ?? throw new ArgumentNullException("document");
		RdQMyt3sdFn = weldedFamilyManifestService_1 ?? throw new ArgumentNullException("catalog");
	}

	public NativeFamilyCheckResult m02My12bskq(WeldedSectionDefinition weldedSectionDefinition_0, FrameMemberRole frameMemberRole_0)
	{
		if (weldedSectionDefinition_0 == null)
		{
			throw new ArgumentNullException("section");
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		WeldedFamilyAssetDefinition SF2DVS2tIrU = RdQMyt3sdFn.hvIMywpgDHE(frameMemberRole_0, weldedSectionDefinition_0.IsTapered);
		FamilySymbol familySymbol = pc2Myq4Uy2r(SF2DVS2tIrU);
		if (familySymbol == null)
		{
			FamilyAssetStatus familyAssetStatus2 = RdQMyt3sdFn.dr1MyQSE6fR().First((FamilyAssetStatus item) => string.Equals(item.Asset.Key, SF2DVS2tIrU.Key, StringComparison.OrdinalIgnoreCase));
			if (!familyAssetStatus2.Embedded)
			{
				list.Add(familyAssetStatus2.Message);
			}
			else
			{
				list2.Add("Family chua load trong project: " + SF2DVS2tIrU.FamilyName);
			}
			return new NativeFamilyCheckResult(list, list2);
		}
		jsaMyoJy5K7(familySymbol, SF2DVS2tIrU, list);
		Bv7My4KUfKe(familySymbol, list);
		if (PsjMyEasQkx(weldedSectionDefinition_0.MaterialName) == null)
		{
			list.Add("Khong tim thay material: " + weldedSectionDefinition_0.MaterialName);
		}
		Parameter parameter = ((Element)familySymbol).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter == null || parameter.IsReadOnly)
		{
			list2.Add("Family type khong cho gan Structural Material truc tiep.");
		}
		return new NativeFamilyCheckResult(list, list2);
	}

	public FamilySymbol wqHMy7nNelC(WeldedSectionDefinition weldedSectionDefinition_0, FrameMemberRole frameMemberRole_0)
	{
		if (weldedSectionDefinition_0 == null)
		{
			throw new ArgumentNullException("section");
		}
		if (jDuMypdpc0E.IsModifiable)
		{
			WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_ = RdQMyt3sdFn.hvIMywpgDHE(frameMemberRole_0, weldedSectionDefinition_0.IsTapered);
			FamilySymbol familySymbol = pc2Myq4Uy2r(weldedFamilyAssetDefinition_) ?? NM0MyOWKMvZ(weldedFamilyAssetDefinition_);
			List<string> list = new List<string>();
			jsaMyoJy5K7(familySymbol, weldedFamilyAssetDefinition_, list);
			Bv7My4KUfKe(familySymbol, list);
			if (list.Count <= 0)
			{
				string SymDV8CF01q = KxJMyFhuUjI(weldedSectionDefinition_0);
				FamilySymbol familySymbol2 = w32Myge8TqO(weldedFamilyAssetDefinition_).FirstOrDefault((FamilySymbol item) => string.Equals(item.Name, SymDV8CF01q, StringComparison.OrdinalIgnoreCase)) ?? ((FamilySymbol)familySymbol.Duplicate(SymDV8CF01q));
				hHtMyaBXi1c(familySymbol2, weldedSectionDefinition_0);
				ktRMyKEPyq2(familySymbol2, weldedSectionDefinition_0.MaterialName);
				if (!familySymbol2.IsActive)
				{
					familySymbol2.Activate();
				}
				return familySymbol2;
			}
			throw new InvalidOperationException(string.Join(Environment.NewLine, list));
		}
		throw new InvalidOperationException("ResolveOrCreateType phai chay trong Transaction cua caller.");
	}

	private FamilySymbol NM0MyOWKMvZ(WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0)
	{
		string string_ = Path.Combine(Path.GetTempPath(), "HtStructural", "SteelWarehouse", "Families");
		if (RdQMyt3sdFn.eHnMy63tnXk(weldedFamilyAssetDefinition_0, string_, out var string_2, out var string_3))
		{
			if (!jDuMypdpc0E.LoadFamily(string_2, out var family) || family == null)
			{
				throw new InvalidOperationException("Khong load duoc family: " + weldedFamilyAssetDefinition_0.FamilyName);
			}
			return (from elementId_0 in family.GetFamilySymbolIds()
				select jDuMypdpc0E.GetElement(elementId_0)).OfType<FamilySymbol>().FirstOrDefault() ?? throw new InvalidOperationException("Family khong co FamilySymbol: " + weldedFamilyAssetDefinition_0.FamilyName);
		}
		throw new FileNotFoundException(string_3, weldedFamilyAssetDefinition_0.FileName);
	}

	private FamilySymbol? pc2Myq4Uy2r(WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0)
	{
		return w32Myge8TqO(weldedFamilyAssetDefinition_0).FirstOrDefault();
	}

	private IEnumerable<FamilySymbol> w32Myge8TqO(WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0)
	{
		BuiltInCategory category = ((weldedFamilyAssetDefinition_0.GetCategory() != WeldedFamilyCategory.StructuralColumns) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
		return from FamilySymbol item in new FilteredElementCollector(jDuMypdpc0E).OfClass(typeof(FamilySymbol)).OfCategory(category)
			where item.Family != null && string.Equals(item.Family.Name, weldedFamilyAssetDefinition_0.FamilyName, StringComparison.OrdinalIgnoreCase)
			select item;
	}

	private void hHtMyaBXi1c(FamilySymbol familySymbol_0, WeldedSectionDefinition weldedSectionDefinition_0)
	{
		foreach (KeyValuePair<string, Func<WeldedSectionDefinition, double>> qrrMyd4Ngv in QrrMyd4NgvS)
		{
			AJfMyki3Tg5(familySymbol_0, qrrMyd4Ngv.Key, StorageType.Double).Set(UnitUtils.ConvertToInternalUnits(qrrMyd4Ngv.Value(weldedSectionDefinition_0), UnitTypeId.Millimeters));
		}
		OFyMyAg4hmm(familySymbol_0, "HT_SectionShape", weldedSectionDefinition_0.Shape.ToString());
		OFyMyAg4hmm(familySymbol_0, "HT_FabricationDescription", weldedSectionDefinition_0.Name);
	}

	private void ktRMyKEPyq2(FamilySymbol familySymbol_0, string string_0)
	{
		Material material = PsjMyEasQkx(string_0) ?? throw new InvalidOperationException("Khong tim thay material: " + string_0);
		Parameter parameter = ((Element)familySymbol_0).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter == null || parameter.IsReadOnly || parameter.StorageType != StorageType.ElementId)
		{
			throw new InvalidOperationException("Family type khong co Structural Material parameter ghi duoc.");
		}
		parameter.Set(material.Id);
	}

	private Material? PsjMyEasQkx(string string_0)
	{
		return new FilteredElementCollector(jDuMypdpc0E).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material item) => string.Equals(item.Name, string_0, StringComparison.OrdinalIgnoreCase));
	}

	private void Bv7My4KUfKe(FamilySymbol familySymbol_0, ICollection<string> icollection_0)
	{
		foreach (string requiredTypeParameter in RdQMyt3sdFn.Manifest.RequiredTypeParameters)
		{
			Parameter parameter = familySymbol_0.LookupParameter(requiredTypeParameter);
			if (parameter != null)
			{
				if (!parameter.IsReadOnly)
				{
					if (parameter.StorageType != StorageType.Double)
					{
						icollection_0.Add("Type parameter khong phai Length: " + requiredTypeParameter);
					}
				}
				else
				{
					icollection_0.Add("Type parameter dang read-only: " + requiredTypeParameter);
				}
			}
			else
			{
				icollection_0.Add("Family thieu type parameter: " + requiredTypeParameter);
			}
		}
	}

	private static void jsaMyoJy5K7(Element element_0, WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0, ICollection<string> icollection_0)
	{
		int num = ((weldedFamilyAssetDefinition_0.GetCategory() != WeldedFamilyCategory.StructuralColumns) ? (-2001320) : (-2001330));
		if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != num)
		{
			icollection_0.Add("Family sai category: " + weldedFamilyAssetDefinition_0.FamilyName);
		}
	}

	private static Parameter AJfMyki3Tg5(Element element_0, string string_0, StorageType storageType_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0) ?? throw new InvalidOperationException("Thieu parameter whitelist: " + string_0);
		if (parameter.IsReadOnly)
		{
			throw new InvalidOperationException("Parameter whitelist read-only: " + string_0);
		}
		if (parameter.StorageType != storageType_0)
		{
			throw new InvalidOperationException("Sai StorageType cho parameter: " + string_0);
		}
		return parameter;
	}

	private static void OFyMyAg4hmm(Element element_0, string string_0, string string_1)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
		{
			parameter.Set(string_1);
		}
	}

	private static string KxJMyFhuUjI(WeldedSectionDefinition weldedSectionDefinition_0)
	{
		return string.Format(CultureInfo.InvariantCulture, "HT-h{0:0.#}-{1:0.#}-bt{2:0.#}-{3:0.#}-bb{4:0.#}-{5:0.#}-tw{6:0.#}-tft{7:0.#}-tfb{8:0.#}", weldedSectionDefinition_0.Start.DepthMm, weldedSectionDefinition_0.End.DepthMm, weldedSectionDefinition_0.Start.TopFlangeWidthMm, weldedSectionDefinition_0.End.TopFlangeWidthMm, weldedSectionDefinition_0.Start.BottomFlangeWidthMm, weldedSectionDefinition_0.End.BottomFlangeWidthMm, weldedSectionDefinition_0.WebThicknessMm, weldedSectionDefinition_0.TopFlangeThicknessMm, weldedSectionDefinition_0.BottomFlangeThicknessMm);
	}

	static WeldedFamilyTypeResolver()
	{
		QrrMyd4NgvS = new ReadOnlyDictionary<string, Func<WeldedSectionDefinition, double>>(new Dictionary<string, Func<WeldedSectionDefinition, double>>(StringComparer.Ordinal)
		{
			["HT_hStart"] = (WeldedSectionDefinition section) => section.Start.DepthMm,
			["HT_hEnd"] = (WeldedSectionDefinition section) => section.End.DepthMm,
			["HT_bfTopStart"] = (WeldedSectionDefinition section) => section.Start.TopFlangeWidthMm,
			["HT_bfTopEnd"] = (WeldedSectionDefinition section) => section.End.TopFlangeWidthMm,
			["HT_bfBottomStart"] = (WeldedSectionDefinition section) => section.Start.BottomFlangeWidthMm,
			["HT_bfBottomEnd"] = (WeldedSectionDefinition section) => section.End.BottomFlangeWidthMm,
			["HT_tw"] = (WeldedSectionDefinition section) => section.WebThicknessMm,
			["HT_tfTop"] = (WeldedSectionDefinition section) => section.TopFlangeThicknessMm,
			["HT_tfBottom"] = (WeldedSectionDefinition section) => section.BottomFlangeThicknessMm
		});
	}

	[CompilerGenerated]
	private Element Mx3MyYV8tP6(ElementId elementId_0)
	{
		return jDuMypdpc0E.GetElement(elementId_0);
	}

	internal static bool cyOSDpQ7lHCuUGZigJUy()
	{
		return TQrFt8Q7eDMse1XivTSG == null;
	}
}
