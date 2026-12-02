using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Revit.Families;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WeldedFamilyManifestService
{
	private readonly Assembly eu3My2g8wok;

	private readonly IReadOnlyList<string> CroMyfXnVi4;

	[CompilerGenerated]
	private readonly WeldedFamilyManifest UrRMyI8c7RP;

	private static object uU1HiAQ7sDxlvhCSLPfh;

	public WeldedFamilyManifest Manifest
	{
		[CompilerGenerated]
		get
		{
			return UrRMyI8c7RP;
		}
	}

	private WeldedFamilyManifestService(Assembly assembly_1, WeldedFamilyManifest weldedFamilyManifest_1)
	{
		eu3My2g8wok = assembly_1;
		UrRMyI8c7RP = weldedFamilyManifest_1;
		CroMyfXnVi4 = new ReadOnlyCollection<string>(assembly_1.GetManifestResourceNames().ToList());
		zriMyXejQr3(weldedFamilyManifest_1);
	}

	public static WeldedFamilyManifestService puGMyh6I5Ak()
	{
		Assembly assembly = typeof(WeldedFamilyManifestService).Assembly;
		string text = assembly.GetManifestResourceNames().FirstOrDefault((string name) => name.EndsWith("SteelWarehouseFamilyManifest.json", StringComparison.OrdinalIgnoreCase));
		if (text == null)
		{
			throw new FileNotFoundException("Khong tim thay embedded family manifest.");
		}
		using Stream stream = assembly.GetManifestResourceStream(text);
		if (stream != null)
		{
			using (StreamReader streamReader = new StreamReader(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true))
			{
				WeldedFamilyManifest weldedFamilyManifest = JsonConvert.DeserializeObject<WeldedFamilyManifest>(streamReader.ReadToEnd());
				return new WeldedFamilyManifestService(assembly, weldedFamilyManifest ?? throw new InvalidDataException("Family manifest rong."));
			}
		}
		throw new FileNotFoundException("Khong doc duoc embedded family manifest.", text);
	}

	public WeldedFamilyAssetDefinition hvIMywpgDHE(FrameMemberRole frameMemberRole_0, bool bool_0)
	{
		WeldedFamilyCategory g2gDV0Os9qZ = ((frameMemberRole_0 == FrameMemberRole.Column || frameMemberRole_0 == FrameMemberRole.MezzanineColumn) ? WeldedFamilyCategory.StructuralColumns : WeldedFamilyCategory.StructuralFraming);
		return Manifest.Assets.FirstOrDefault((WeldedFamilyAssetDefinition item) => item.GetCategory() == g2gDV0Os9qZ && item.SupportsTaper == bool_0) ?? throw new InvalidOperationException("Manifest khong co family phu hop voi role va taper.");
	}

	public IReadOnlyList<FamilyAssetStatus> dr1MyQSE6fR()
	{
		return new ReadOnlyCollection<FamilyAssetStatus>(Manifest.Assets.Select((WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0) =>
		{
			bool bool_;
			string string_ = ((!(bool_ = WhVMyr4QWdM(weldedFamilyAssetDefinition_0.FileName) != null)) ? ("Thieu RFA: " + weldedFamilyAssetDefinition_0.FileName) : "Asset da duoc nhung trong assembly.");
			return new FamilyAssetStatus(weldedFamilyAssetDefinition_0, bool_, string_);
		}).ToList());
	}

	public bool eHnMy63tnXk(WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0, string string_0, out string string_1, out string string_2)
	{
		if (weldedFamilyAssetDefinition_0 != null)
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				string_1 = string.Empty;
				string_2 = string.Empty;
				string text = WhVMyr4QWdM(weldedFamilyAssetDefinition_0.FileName);
				if (text != null)
				{
					Directory.CreateDirectory(string_0);
					string_1 = Path.Combine(string_0, weldedFamilyAssetDefinition_0.FileName);
					using (Stream stream = eu3My2g8wok.GetManifestResourceStream(text))
					{
						if (stream == null)
						{
							string_2 = "Khong doc duoc resource: " + text;
							return false;
						}
						using FileStream destination = File.Create(string_1);
						stream.CopyTo(destination);
					}
					return true;
				}
				string_2 = "RFA chua duoc dong goi: " + weldedFamilyAssetDefinition_0.FileName;
				return false;
			}
			throw new ArgumentException("Thu muc dich khong duoc rong.", "targetDirectory");
		}
		throw new ArgumentNullException("asset");
	}

	private string? WhVMyr4QWdM(string string_0)
	{
		return CroMyfXnVi4.FirstOrDefault((string name) => name.EndsWith(string_0, StringComparison.OrdinalIgnoreCase));
	}

	private static void zriMyXejQr3(WeldedFamilyManifest weldedFamilyManifest_1)
	{
		if (weldedFamilyManifest_1.SchemaVersion == 1)
		{
			if (weldedFamilyManifest_1.Assets.Count == 4)
			{
				if (!weldedFamilyManifest_1.Assets.Any((WeldedFamilyAssetDefinition item) => string.IsNullOrWhiteSpace(item.Key) || string.IsNullOrWhiteSpace(item.FileName) || string.IsNullOrWhiteSpace(item.FamilyName)))
				{
					if (weldedFamilyManifest_1.Assets.Select((WeldedFamilyAssetDefinition item) => item.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count() == weldedFamilyManifest_1.Assets.Count)
					{
						if (new string[9] { "HT_hStart", "HT_hEnd", "HT_bfTopStart", "HT_bfTopEnd", "HT_bfBottomStart", "HT_bfBottomEnd", "HT_tw", "HT_tfTop", "HT_tfBottom" }.Any((string name) => !weldedFamilyManifest_1.RequiredTypeParameters.Contains(name, StringComparer.Ordinal)))
						{
							throw new InvalidDataException("Family manifest thieu parameter bat buoc.");
						}
						return;
					}
					throw new InvalidDataException("Family asset key bi trung.");
				}
				throw new InvalidDataException("Family asset thieu key, fileName hoac familyName.");
			}
			throw new InvalidDataException("Family manifest phai co dung bon asset.");
		}
		throw new InvalidDataException("Family manifest schema khong duoc ho tro.");
	}

	[CompilerGenerated]
	private FamilyAssetStatus U6aMy0JEiMy(WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_0)
	{
		bool bool_;
		string string_ = ((!(bool_ = WhVMyr4QWdM(weldedFamilyAssetDefinition_0.FileName) != null)) ? ("Thieu RFA: " + weldedFamilyAssetDefinition_0.FileName) : "Asset da duoc nhung trong assembly.");
		return new FamilyAssetStatus(weldedFamilyAssetDefinition_0, bool_, string_);
	}

	internal static bool L6atdUQ7HW2w6Wq7aUqn()
	{
		return uU1HiAQ7sDxlvhCSLPfh == null;
	}
}
