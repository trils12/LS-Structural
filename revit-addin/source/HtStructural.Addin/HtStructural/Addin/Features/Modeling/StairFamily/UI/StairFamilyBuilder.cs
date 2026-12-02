using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public class StairFamilyBuilder
{
	internal sealed class hRrNpwheo5JIujDZ56OR
	{
		[CompilerGenerated]
		private XYZ aNdheARsKSy;

		[CompilerGenerated]
		private XYZ lAbheFgn18k;

		[CompilerGenerated]
		private XYZ jUOheYXZZQt;

		[CompilerGenerated]
		private double nWqhedgcSU8;

		[CompilerGenerated]
		private readonly List<double> BlPhepUu39H = new List<double>();

		[CompilerGenerated]
		private readonly List<double> d1Lhetim6Zu = new List<double>();

		[CompilerGenerated]
		private readonly List<bool> rq4hezMupVo = new List<bool>();

		[CompilerGenerated]
		private int NgIhlVp319n;

		internal static object m06nwGyBsYlfPTLZnDvD;

		public XYZ Origin
		{
			[CompilerGenerated]
			get
			{
				return aNdheARsKSy;
			}
			[CompilerGenerated]
			set
			{
				aNdheARsKSy = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return lAbheFgn18k;
			}
			[CompilerGenerated]
			set
			{
				lAbheFgn18k = value;
			}
		}

		public XYZ WidthVector
		{
			[CompilerGenerated]
			get
			{
				return jUOheYXZZQt;
			}
			[CompilerGenerated]
			set
			{
				jUOheYXZZQt = value;
			}
		}

		public double WidthInternal
		{
			[CompilerGenerated]
			get
			{
				return nWqhedgcSU8;
			}
			[CompilerGenerated]
			set
			{
				nWqhedgcSU8 = value;
			}
		}

		public List<double> Stations
		{
			[CompilerGenerated]
			get
			{
				return BlPhepUu39H;
			}
		}

		public List<double> WalkingTops
		{
			[CompilerGenerated]
			get
			{
				return d1Lhetim6Zu;
			}
		}

		public List<bool> IsLanding
		{
			[CompilerGenerated]
			get
			{
				return rq4hezMupVo;
			}
		}

		public int FirstInterval
		{
			[CompilerGenerated]
			get
			{
				return NgIhlVp319n;
			}
			[CompilerGenerated]
			set
			{
				NgIhlVp319n = value;
			}
		}

		public int StepCount => Stations.Count - 1;

		public double IK1hekru9JO(int int_1)
		{
			if (!IsLanding[int_1])
			{
				double num = Stations[int_1 + 1] - Stations[int_1];
				if (!(num > 1E-09))
				{
					return 0.0;
				}
				return (WalkingTops[int_1 + 1] - WalkingTops[int_1]) / num;
			}
			return 0.0;
		}

		internal static bool gDTNIQyBHZLI1mnHJ87n()
		{
			return m06nwGyBsYlfPTLZnDvD == null;
		}
	}

	private sealed class BmsBwFhlnUoEYaZV68pM
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<StairPlanPoint> ql1hlHEPPK1;

		[CompilerGenerated]
		private readonly IReadOnlyList<double> MtYhlUaWOtp;

		[CompilerGenerated]
		private readonly IReadOnlyList<double> CGohlLUPx1P;

		private static object Ggx55iyBL1MSgaV2Lmr4;

		public IReadOnlyList<StairPlanPoint> Polygon
		{
			[CompilerGenerated]
			get
			{
				return ql1hlHEPPK1;
			}
		}

		public IReadOnlyList<double> BottomMm
		{
			[CompilerGenerated]
			get
			{
				return MtYhlUaWOtp;
			}
		}

		public IReadOnlyList<double> TopMm
		{
			[CompilerGenerated]
			get
			{
				return CGohlLUPx1P;
			}
		}

		public bool IsValid
		{
			get
			{
				if (Polygon == null || Polygon.Count < 3 || BottomMm.Count != Polygon.Count)
				{
					return false;
				}
				return TopMm.Count == Polygon.Count;
			}
		}

		private BmsBwFhlnUoEYaZV68pM(IReadOnlyList<StairPlanPoint> ireadOnlyList_3, IReadOnlyList<double> ireadOnlyList_4, IReadOnlyList<double> ireadOnlyList_5)
		{
			ql1hlHEPPK1 = ireadOnlyList_3;
			MtYhlUaWOtp = ireadOnlyList_4;
			CGohlLUPx1P = ireadOnlyList_5;
		}

		public static BmsBwFhlnUoEYaZV68pM LIShlsF0hHw(IReadOnlyList<StairPlanPoint> ireadOnlyList_3, IReadOnlyList<double> ireadOnlyList_4, IReadOnlyList<double> ireadOnlyList_5)
		{
			if (ireadOnlyList_3 == null || ireadOnlyList_4 == null || ireadOnlyList_5 == null)
			{
				return null;
			}
			if (ireadOnlyList_4.Count != ireadOnlyList_3.Count || ireadOnlyList_5.Count != ireadOnlyList_3.Count)
			{
				return null;
			}
			return new BmsBwFhlnUoEYaZV68pM(ireadOnlyList_3, ireadOnlyList_4, ireadOnlyList_5);
		}

		public static BmsBwFhlnUoEYaZV68pM Flat(IReadOnlyList<StairPlanPoint> polygon, double bottomMm, double topMm)
		{
			if (polygon == null || polygon.Count < 3)
			{
				return null;
			}
			return new BmsBwFhlnUoEYaZV68pM(polygon, Enumerable.Repeat(bottomMm, polygon.Count).ToList(), Enumerable.Repeat(topMm, polygon.Count).ToList());
		}

		internal static bool avgt2EyBCWTTwr8A663s()
		{
			return Ggx55iyBL1MSgaV2Lmr4 == null;
		}
	}

	private readonly UIApplication R7xc4Nfc5Vv;

	private static FamilyParameter QKDc4c7PlM1;

	private static FamilyParameter M7sc4TYsIGA;

	private static FamilyParameter Yvrc43EH1Mp;

	private static FamilyParameter FGlc4ZCEqqd;

	private static FamilyParameter jm0c4PAcsdY;

	private static FamilyParameter QIvc4RqddNU;

	private static double lUmc4JN5Yn6;

	private static double qF3c4DoBWCE;

	private static double piKc4bZJGE2;

	private static readonly string IlGc4v1rjhw;

	private static string Lfjc4B5KVc7;

	private static IReadOnlyList<XYZ> otTc4GlJrhB;

	private static string bY0c4hrpkPj;

	private static string OLAc4wLBqt7;

	internal static object C5txPhrHtRZbNWGOnnUq;

	public static string zyqcKwYdMyl()
	{
		return IlGc4v1rjhw;
	}

	public static void kUscKQ7a3Ri(string string_4)
	{
		bgWcK61imwM(string_4);
	}

	private static void bgWcK61imwM(string string_4)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(IlGc4v1rjhw);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.AppendAllText(IlGc4v1rjhw, DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + string_4 + Environment.NewLine);
		}
		catch
		{
		}
	}

	private static void GPmcKrFJTHx(string string_4)
	{
		Lfjc4B5KVc7 = string_4;
		bgWcK61imwM("  > " + string_4);
	}

	private static string l5ZcKXcIkyW(IReadOnlyList<XYZ> ireadOnlyList_1)
	{
		if (ireadOnlyList_1 != null)
		{
			return ireadOnlyList_1.Count + " diem: " + string.Join(" | ", ireadOnlyList_1.Select((XYZ point) => string.Format(CultureInfo.InvariantCulture, "({0:F1},{1:F1},{2:F1})", point.X * 304.8, point.Y * 304.8, point.Z * 304.8)));
		}
		return "(khong co profile)";
	}

	private static void LgMcK01Hhan(StairLayout stairLayout_0)
	{
		lUmc4JN5Yn6 = un5cEK1SmHx(Math.Max(0.0, stairLayout_0.TreadFinishMm));
		qF3c4DoBWCE = un5cEK1SmHx(Math.Max(0.0, stairLayout_0.RiserFinishMm));
		piKc4bZJGE2 = un5cEK1SmHx(Math.Max(0.0, stairLayout_0.NosingLengthMm));
	}

	public StairFamilyBuilder(UIApplication uiapplication_1)
	{
		R7xc4Nfc5Vv = uiapplication_1;
	}

	public static string MjWcK2aGOSH(string string_4)
	{
		return W4gcKfDLYfK(string_4, null);
	}

	private static string W4gcKfDLYfK(string string_4, Application application_0)
	{
		if (string.IsNullOrWhiteSpace(string_4) || !File.Exists(string_4))
		{
			EmbeddedFamilyExtractor.J9Gl9oImXOU();
			string text = Path.Combine(EmbeddedFamilyExtractor.TargetTemplateFolder, "Metric Generic Model.rft");
			if (!File.Exists(text))
			{
				string text2 = i0JcKIuiOPD(application_0?.FamilyTemplatePath);
				if (string.IsNullOrEmpty(text2))
				{
					string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
					if (application_0 != null && int.TryParse(application_0.VersionNumber, out var result))
					{
						int num = result;
						while (num >= 2019)
						{
							string text3 = i0JcKIuiOPD(Path.Combine(folderPath, "Autodesk", $"RVT {num}", "Family Templates"));
							if (string.IsNullOrEmpty(text3))
							{
								num--;
								continue;
							}
							return text3;
						}
					}
					string text4 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families", "Templates", "Metric Generic Model.rft");
					if (!File.Exists(text4))
					{
						return "C:\\ProgramData\\Autodesk\\RVT 2019\\Family Templates\\English\\Metric Generic Model.rft";
					}
					return text4;
				}
				return text2;
			}
			return text;
		}
		return string_4;
	}

	private static string i0JcKIuiOPD(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4) || !Directory.Exists(string_4))
		{
			return null;
		}
		try
		{
			return Directory.GetFiles(string_4, "Metric Generic Model.rft", SearchOption.AllDirectories).FirstOrDefault();
		}
		catch
		{
			return null;
		}
	}

	public static string H6GcKyAd9ml(StairLayout stairLayout_0)
	{
		string text;
		if (stairLayout_0.Preset == StairPreset.CustomDetailPlan)
		{
			StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
			if (importedPlan != null && importedPlan.SourceKind == StairImportedPlanSource.RevitStair)
			{
				text = "RevitStair";
				goto IL_00ae;
			}
		}
		if (stairLayout_0.Preset != StairPreset.CustomDetailPlan)
		{
			if (stairLayout_0.Preset != StairPreset.Straight)
			{
				if (stairLayout_0.Preset != StairPreset.LShape)
				{
					if (stairLayout_0.Preset != StairPreset.LShapeWinder)
					{
						if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
						{
							text = ((stairLayout_0.Preset != StairPreset.ThreeFlightU) ? "UShape" : "ThreeFlightU");
						}
						else
						{
							text = "ThreeFlightUWinder";
						}
					}
					else
					{
						text = "LShapeWinder";
					}
				}
				else
				{
					text = "LShape";
				}
			}
			else
			{
				text = "Straight";
			}
		}
		else
		{
			text = "DetailPlan";
		}
		goto IL_00ae;
		IL_00ae:
		string value = text;
		return $"HT_Stair_{value}_H{stairLayout_0.FloorToFloorMm:F0}_W{stairLayout_0.StairWidthMm:F0}";
	}

	private static string DCEcKScIseR(Document document_0, StairLayout stairLayout_0)
	{
		string text = H6GcKyAd9ml(stairLayout_0);
		if (document_0 != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				foreach (Element item in new FilteredElementCollector(document_0).OfClass(typeof(Family)))
				{
					if (!(item is Family family) || family.Name.IndexOf("HT_Stair_", StringComparison.OrdinalIgnoreCase) != 0)
					{
						continue;
					}
					string value = string.Empty;
					foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
					{
						string text2 = (document_0.GetElement(familySymbolId) as FamilySymbol)?.LookupParameter("HT_Stair_DesignId")?.AsString();
						if (!string.IsNullOrWhiteSpace(text2))
						{
							value = text2;
							break;
						}
					}
					dictionary[family.Name] = value;
				}
			}
			catch
			{
				return text;
			}
			if (PgOcKWn2q5v(dictionary, text, stairLayout_0.DesignId))
			{
				return text;
			}
			for (int i = 2; i < 200; i++)
			{
				string text3 = text + "_" + i.ToString(CultureInfo.InvariantCulture);
				if (PgOcKWn2q5v(dictionary, text3, stairLayout_0.DesignId))
				{
					bgWcK61imwM($"  Ten '{text}' da bi thiet ke khac chiem -> dung '{text3}'.");
					return text3;
				}
			}
			return text + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
		}
		return text;
	}

	private static bool PgOcKWn2q5v(Dictionary<string, string> dictionary_0, object object_1, string string_4)
	{
		if (dictionary_0.TryGetValue((string)object_1, out var value))
		{
			if (string.IsNullOrWhiteSpace(string_4))
			{
				return false;
			}
			return string.Equals(value, string_4, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static string u51cK8Q4SKK(StairLayout stairLayout_0)
	{
		if (!string.IsNullOrWhiteSpace(stairLayout_0.TypeNameOverride))
		{
			return stairLayout_0.TypeNameOverride.Trim();
		}
		string text;
		if (stairLayout_0.Preset == StairPreset.CustomDetailPlan)
		{
			StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
			if (importedPlan != null && importedPlan.SourceKind == StairImportedPlanSource.RevitStair)
			{
				text = "Thang Theo Stair Revit";
				goto IL_002d;
			}
		}
		if (stairLayout_0.Preset == StairPreset.CustomDetailPlan)
		{
			text = "Thang Theo Mat Bang Detail";
		}
		else if (stairLayout_0.Preset != StairPreset.Straight)
		{
			if (stairLayout_0.Preset == StairPreset.LShape)
			{
				text = "Thang L";
			}
			else if (stairLayout_0.Preset == StairPreset.LShapeWinder)
			{
				text = "Thang L Re Quat";
			}
			else if (stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)
			{
				text = "Thang U Ba Ve Re Quat";
			}
			else
			{
				text = ((stairLayout_0.Preset != StairPreset.ThreeFlightU) ? "Thang U" : "Thang U Ba Ve Chieu Nghi");
			}
		}
		else
		{
			text = "Thang Thang";
		}
		goto IL_002d;
		IL_002d:
		string text2 = text;
		if (stairLayout_0.IsZigzag)
		{
			text2 += " ZicZac";
		}
		return $"{text2} {stairLayout_0.FloorToFloorMm:F0}x{stairLayout_0.StairWidthMm:F0}mm ({stairLayout_0.TotalRisers} bac)";
	}

	public string JoqcK5vmH37(StairLayout stairLayout_0, string string_4)
	{
		return ElmcKuoyoHo(stairLayout_0, null, string_4);
	}

	public string ElmcKuoyoHo(StairLayout stairLayout_0, string string_4, string string_5)
	{
		if (stairLayout_0 == null)
		{
			throw new ArgumentNullException("layout");
		}
		string text = stairLayout_0.Validate();
		if (!string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException(text);
		}
		string text2 = W4gcKfDLYfK(string_4, R7xc4Nfc5Vv.Application);
		if (File.Exists(text2))
		{
			if (!string.IsNullOrWhiteSpace(string_5) && string.Equals(Path.GetExtension(string_5), ".rfa", StringComparison.OrdinalIgnoreCase))
			{
				bgWcK61imwM("=== Bat dau tao " + H6GcKyAd9ml(stairLayout_0) + " / " + u51cK8Q4SKK(stairLayout_0) + " ===");
				bgWcK61imwM("  Template: " + text2);
				Lfjc4B5KVc7 = "Khoi tao Family Document";
				otTc4GlJrhB = null;
				bY0c4hrpkPj = string.Empty;
				OLAc4wLBqt7 = string.Empty;
				Document document = R7xc4Nfc5Vv.Application.NewFamilyDocument(text2);
				try
				{
					using (Transaction transaction = new Transaction(document, "HT Stair Family - Generate geometry"))
					{
						transaction.Start();
						GPmcKrFJTHx("Bat 'Can host rebar'");
						cEWcKq7ngj7(document);
						GPmcKrFJTHx("Them tham so Family");
						GDOcKguFLo6(document, stairLayout_0);
						P9qcKEvcCuE(document, stairLayout_0);
						GPmcKrFJTHx("Gop khoi be tong (CombineElements)");
						hQPcEO58bUm(document, stairLayout_0);
						k7kcEdcRxfQ(document, stairLayout_0);
						transaction.Commit();
					}
					string directoryName = Path.GetDirectoryName(string_5);
					if (!string.IsNullOrEmpty(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					SaveAsOptions options = new SaveAsOptions
					{
						OverwriteExistingFile = true
					};
					GPmcKrFJTHx("Luu file .rfa: " + string_5);
					document.SaveAs(string_5, options);
					bgWcK61imwM("=== Tao Family thanh cong ===");
					return string_5;
				}
				catch (Exception ex)
				{
					bgWcK61imwM("!!! LOI tai buoc: " + Lfjc4B5KVc7);
					bgWcK61imwM("    " + ex.GetType().Name + ": " + ex.Message);
					bgWcK61imwM("    Profile cuoi cung gui cho Revit: " + l5ZcKXcIkyW(otTc4GlJrhB));
					bgWcK61imwM("    " + ex.StackTrace);
					throw new InvalidOperationException($"{ex.Message} (buoc: {Lfjc4B5KVc7}). Chi tiet trong log: {IlGc4v1rjhw}", ex);
				}
				finally
				{
					document.Close(saveModified: false);
				}
			}
			throw new InvalidOperationException("Duong dan xuat phai la tep .rfa.");
		}
		throw new FileNotFoundException("Khong tim thay Revit family template (.rft).", text2);
	}

	public string QpNcK11lsLy(StairLayout stairLayout_0, string string_4, out FamilySymbol familySymbol_0, out string string_5)
	{
		if (R7xc4Nfc5Vv?.ActiveUIDocument?.Document != null)
		{
			Document document = R7xc4Nfc5Vv.ActiveUIDocument.Document;
			string text = Path.Combine(Path.GetTempPath(), "HtStructural_Stairs");
			Directory.CreateDirectory(text);
			string text2 = DCEcKScIseR(document, stairLayout_0);
			string text3 = Path.Combine(text, text2 + ".rfa");
			ElmcKuoyoHo(stairLayout_0, string_4, text3);
			string_5 = string.Empty;
			Family family = null;
			familySymbol_0 = null;
			try
			{
				using Transaction transaction = new Transaction(document, "HT Stair - Load Family Into Project");
				transaction.Start();
				GPmcKrFJTHx("Nap Family vao Project: " + text3);
				document.LoadFamily(text3, new StairFamilyLoadOptions(), out family);
				if (family == null)
				{
					foreach (Family item in new FilteredElementCollector(document).OfClass(typeof(Family)))
					{
						if (string.Equals(item.Name, text2, StringComparison.OrdinalIgnoreCase))
						{
							family = item;
							break;
						}
					}
				}
				if (family != null)
				{
					string b = u51cK8Q4SKK(stairLayout_0);
					foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
					{
						if (document.GetElement(familySymbolId) is FamilySymbol familySymbol && (string.Equals(familySymbol.Name, b, StringComparison.OrdinalIgnoreCase) || familySymbol_0 == null))
						{
							if (!familySymbol.IsActive)
							{
								familySymbol.Activate();
							}
							familySymbol_0 = familySymbol;
						}
					}
				}
				if (familySymbol_0 != null)
				{
					GPmcKrFJTHx("Gan vat lieu mac dinh cho Type");
					string_5 = wn7cK7tk6Ql(document, familySymbol_0);
				}
				transaction.Commit();
				return text3;
			}
			catch (Exception ex)
			{
				bgWcK61imwM("!!! LOI tai buoc: " + Lfjc4B5KVc7);
				bgWcK61imwM("    " + ex.GetType().Name + ": " + ex.Message);
				bgWcK61imwM("    " + ex.StackTrace);
				throw new InvalidOperationException($"{ex.Message} (buoc: {Lfjc4B5KVc7}). Chi tiet trong log: {IlGc4v1rjhw}", ex);
			}
		}
		throw new InvalidOperationException("Khong co du an Revit nao dang mo.");
	}

	private static string wn7cK7tk6Ql(Document document_0, Element element_0)
	{
		Dictionary<string, Material> dictionary = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);
		foreach (Element item in new FilteredElementCollector(document_0).OfClass(typeof(Material)))
		{
			if (item is Material material && !dictionary.ContainsKey(material.Name))
			{
				dictionary.Add(material.Name, material);
			}
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		kw5cKO9vgje(element_0, "HT_Material_ConcreteSlab", "@BS-BeTongCotThep", dictionary, hashSet, list);
		kw5cKO9vgje(element_0, "HT_Material_MortarBedding", "@BS-BeTong", dictionary, hashSet, list);
		kw5cKO9vgje(element_0, "HT_Material_StepTopping", "@BS-GachXay", dictionary, hashSet, list);
		if (list.Count <= 0)
		{
			if (hashSet.Count > 0)
			{
				return "Đã gán các vật liệu tìm thấy. Dự án thiếu: " + string.Join(", ", hashSet) + ".";
			}
			return "Đã gán sẵn vật liệu bê tông bản, vữa lót và bậc gạch theo thư viện dự án.";
		}
		return "Không thể gán tham số vật liệu: " + string.Join(", ", list) + ".";
	}

	private static void kw5cKO9vgje(Element element_0, string string_4, object object_1, IReadOnlyDictionary<string, Material> ireadOnlyDictionary_0, ISet<string> iset_0, ICollection<string> icollection_0)
	{
		Parameter parameter = element_0.LookupParameter(string_4);
		Material value;
		if (parameter == null || parameter.IsReadOnly)
		{
			icollection_0.Add(string_4);
		}
		else if (ireadOnlyDictionary_0.TryGetValue((string)object_1, out value))
		{
			parameter.Set(value.Id);
		}
		else
		{
			iset_0.Add((string)object_1);
		}
	}

	private static void cEWcKq7ngj7(Document document_0)
	{
		try
		{
			if (document_0.OwnerFamily == null)
			{
				return;
			}
			Parameter parameter = document_0.OwnerFamily.LookupParameter("Can host rebar");
			if (parameter == null)
			{
				foreach (Parameter parameter2 in document_0.OwnerFamily.Parameters)
				{
					if (parameter2.Definition != null && string.Equals(parameter2.Definition.Name, "Can host rebar", StringComparison.OrdinalIgnoreCase))
					{
						parameter = parameter2;
						break;
					}
				}
			}
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(1);
			}
		}
		catch
		{
		}
	}

	private static void GDOcKguFLo6(Document document_0, StairLayout stairLayout_0)
	{
		FamilyManager familyManager = document_0.FamilyManager;
		string text = u51cK8Q4SKK(stairLayout_0);
		FamilyType familyType = null;
		foreach (FamilyType type in familyManager.Types)
		{
			if (string.Equals(type.Name, text, StringComparison.OrdinalIgnoreCase))
			{
				familyType = type;
				break;
			}
		}
		if (familyType != null)
		{
			familyManager.CurrentType = familyType;
		}
		else
		{
			familyManager.NewType(text);
		}
		QMZcKaK00BO(familyManager, "HT_Stair_Width", stairLayout_0.StairWidthMm);
		QMZcKaK00BO(familyManager, "HT_Floor_To_Floor", stairLayout_0.FloorToFloorMm);
		QMZcKaK00BO(familyManager, "HT_Riser_Height", stairLayout_0.ActualRiserMm);
		QMZcKaK00BO(familyManager, "HT_Tread_Depth", stairLayout_0.TreadMm);
		QMZcKaK00BO(familyManager, "HT_Landing_Depth", stairLayout_0.LandingDepthMm);
		QMZcKaK00BO(familyManager, "HT_Waist_Thickness", stairLayout_0.WaistThicknessMm);
		QMZcKaK00BO(familyManager, "HT_Mortar_Thickness", stairLayout_0.MortarThicknessMm);
		QMZcKaK00BO(familyManager, "HT_Flight_Gap", stairLayout_0.FlightGapMm);
		QMZcKaK00BO(familyManager, "HT_Tread_Finish", stairLayout_0.TreadFinishMm);
		QMZcKaK00BO(familyManager, "HT_Riser_Finish", stairLayout_0.RiserFinishMm);
		QMZcKaK00BO(familyManager, "HT_Nosing_Length", stairLayout_0.NosingLengthMm);
		QMZcKaK00BO(familyManager, "HT_Zigzag_Thickness", stairLayout_0.ZigzagThicknessMm);
		AddText(familyManager, "HT_Is_Zigzag", stairLayout_0.IsZigzag ? "1" : "0");
		StairDesignDataSerializer.zX3c4rrXUHh(stairLayout_0);
		AddText(familyManager, "HT_Stair_DesignId", stairLayout_0.DesignId);
		AddText(familyManager, "HT_Stair_DataVersion", 16.ToString(CultureInfo.InvariantCulture));
		AddText(familyManager, "HT_Stair_DesignData", StairDesignDataSerializer.Rrgc4X58D15(stairLayout_0));
		QKDc4c7PlM1 = familyManager.get_Parameter("HT_Material_ConcreteSlab") ?? familyManager.AddParameter("HT_Material_ConcreteSlab", GroupTypeId.Materials, SpecTypeId.Reference.Material, isInstance: false);
		M7sc4TYsIGA = familyManager.get_Parameter("HT_Material_MortarBedding") ?? familyManager.AddParameter("HT_Material_MortarBedding", GroupTypeId.Materials, SpecTypeId.Reference.Material, isInstance: false);
		Yvrc43EH1Mp = familyManager.get_Parameter("HT_Material_StepTopping") ?? familyManager.AddParameter("HT_Material_StepTopping", GroupTypeId.Materials, SpecTypeId.Reference.Material, isInstance: false);
		FGlc4ZCEqqd = familyManager.get_Parameter("HT_Material_TreadFinish") ?? familyManager.AddParameter("HT_Material_TreadFinish", GroupTypeId.Materials, SpecTypeId.Reference.Material, isInstance: false);
		jm0c4PAcsdY = familyManager.get_Parameter("HT_Material_RiserFinish") ?? familyManager.AddParameter("HT_Material_RiserFinish", GroupTypeId.Materials, SpecTypeId.Reference.Material, isInstance: false);
		QIvc4RqddNU = familyManager.get_Parameter("HT_Material_LandingBeam") ?? familyManager.AddParameter("HT_Material_LandingBeam", GroupTypeId.Materials, SpecTypeId.Reference.Material, isInstance: false);
	}

	private static void QMZcKaK00BO(FamilyManager familyManager_0, string string_4, double double_3)
	{
		FamilyParameter familyParameter = familyManager_0.get_Parameter(string_4) ?? EoWcKKZXrnJ(familyManager_0, string_4);
		familyManager_0.Set(familyParameter, double_3 / 304.8);
	}

	private static FamilyParameter EoWcKKZXrnJ(FamilyManager familyManager_0, string string_4)
	{
		return familyManager_0.AddParameter(string_4, GroupTypeId.Geometry, SpecTypeId.Length, isInstance: false);
	}

	private static void AddText(FamilyManager manager, string name, object value)
	{
		FamilyParameter familyParameter = manager.get_Parameter(name) ?? manager.AddParameter(name, GroupTypeId.IdentityData, SpecTypeId.String.Text, isInstance: false);
		manager.Set(familyParameter, (string)(value ?? string.Empty));
	}

	private static void P9qcKEvcCuE(Document document_0, StairLayout stairLayout_0)
	{
		LgMcK01Hhan(stairLayout_0);
		GPmcKrFJTHx("Dung dam chieu nghi");
		SbFcE9Ssd5s(document_0, stairLayout_0);
		if (stairLayout_0.HasImportedPlan)
		{
			rSacEUoXrIM(document_0, stairLayout_0);
			return;
		}
		GPmcKrFJTHx("Dung hinh theo kieu thang co san: " + stairLayout_0.Preset);
		if (stairLayout_0.Preset == StairPreset.LShapeWinder)
		{
			axOcE6PIwFu(document_0, stairLayout_0);
		}
		else if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
		{
			if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
			{
				double num = stairLayout_0.StairWidthMm / 304.8;
				double num2 = stairLayout_0.TreadMm / 304.8;
				double num3 = stairLayout_0.LandingDepthMm / 304.8;
				double num4 = stairLayout_0.ActualRiserMm / 304.8;
				double double_ = ((!stairLayout_0.IsZigzag) ? stairLayout_0.WaistThicknessMm : stairLayout_0.ZigzagThicknessMm) / 304.8;
				double double_2 = stairLayout_0.MortarThicknessMm / 304.8;
				double num5 = stairLayout_0.FlightGapMm / 304.8;
				IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
				IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
				int num6 = 0;
				XYZ zero = XYZ.Zero;
				XYZ basisY = XYZ.BasisY;
				int num7 = readOnlyList[0];
				qUtcEEkx3kd(document_0, zero, basisY, num, num2, num4, double_, double_2, num7, readOnlyList2[0], 0, bool_0: false, readOnlyList.Count > 1, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
				num6 = 0 + num7;
				if (readOnlyList.Count > 1)
				{
					double double_3;
					if (stairLayout_0.Preset == StairPreset.UShape)
					{
						double_3 = 2.0 * num + num5;
					}
					else
					{
						double_3 = ((stairLayout_0.Preset != StairPreset.LShape) ? num : Math.Max(num, num3));
					}
					double num8 = ((stairLayout_0.Preset != StairPreset.LShape && stairLayout_0.Preset != StairPreset.LShapeWinder) ? num3 : Math.Max(num, num3));
					XYZ xYZ = zero + basisY * ((double)readOnlyList2[0] * num2);
					NBecEtYkFyl(document_0, xYZ, basisY, double_3, num8, (double)num6 * num4, double_, double_2);
					if (stairLayout_0.Preset == StairPreset.LShape || stairLayout_0.Preset == StairPreset.LShapeWinder)
					{
						XYZ xyz_ = new XYZ(num, (double)readOnlyList2[0] * num2, 0.0);
						XYZ basisX = XYZ.BasisX;
						int int_ = readOnlyList[1];
						qUtcEEkx3kd(document_0, xyz_, basisX, num, num2, num4, double_, double_2, int_, readOnlyList2[1], num6, bool_0: true, bool_1: false, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
					}
					else if (stairLayout_0.Preset != StairPreset.UShape)
					{
						XYZ xyz_2 = xYZ + basisY * num8;
						int int_2 = readOnlyList[1];
						qUtcEEkx3kd(document_0, xyz_2, basisY, num, num2, num4, double_, double_2, int_2, readOnlyList2[1], num6, bool_0: true, bool_1: false, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
					}
					else
					{
						XYZ xyz_3 = new XYZ(num + num5, (double)readOnlyList2[0] * num2, 0.0);
						XYZ xyz_4 = -XYZ.BasisY;
						int int_3 = readOnlyList[1];
						qUtcEEkx3kd(document_0, xyz_3, xyz_4, num, num2, num4, double_, double_2, int_3, readOnlyList2[1], num6, bool_0: true, bool_1: false, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
					}
				}
			}
			else
			{
				l00cEfENcSd(document_0, stairLayout_0);
			}
		}
		else
		{
			S8LcErbxt9F(document_0, stairLayout_0);
		}
	}

	internal static bool BoQcK4TthsE(StairImportedPlan stairImportedPlan_0, int int_0, int int_1, double double_3, double double_4, out hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0)
	{
		hRrNpwheo5JIujDZ56OR_0 = null;
		int num = int_1 + 1;
		if (num < stairImportedPlan_0.Divisions.Count)
		{
			for (int i = int_0; i <= int_1; i++)
			{
				if (xm1cKkxR39w(stairImportedPlan_0, i) || stairImportedPlan_0.IsWinderInterval(i))
				{
					return false;
				}
			}
			StairPlanDivision stairPlanDivision = stairImportedPlan_0.Divisions[int_0];
			XYZ xYZ = new XYZ(un5cEK1SmHx(stairPlanDivision.Start.X), un5cEK1SmHx(stairPlanDivision.Start.Y), 0.0);
			XYZ xYZ2 = new XYZ(un5cEK1SmHx(stairPlanDivision.End.X), un5cEK1SmHx(stairPlanDivision.End.Y), 0.0) - xYZ;
			double length = xYZ2.GetLength();
			if (length >= un5cEK1SmHx(50.0))
			{
				xYZ2 = xYZ2.Normalize();
				StairPlanDivision stairPlanDivision2 = stairImportedPlan_0.Divisions[num];
				XYZ xYZ3 = new XYZ(un5cEK1SmHx(stairPlanDivision2.MidPoint.X), un5cEK1SmHx(stairPlanDivision2.MidPoint.Y), 0.0);
				XYZ xYZ4 = new XYZ(un5cEK1SmHx(stairPlanDivision.MidPoint.X), un5cEK1SmHx(stairPlanDivision.MidPoint.Y), 0.0);
				XYZ xYZ5 = xYZ3 - xYZ4;
				if (xYZ5.GetLength() >= un5cEK1SmHx(10.0))
				{
					XYZ xYZ6 = xYZ5 - xYZ2 * xYZ5.DotProduct(xYZ2);
					if (xYZ6.GetLength() >= un5cEK1SmHx(10.0))
					{
						xYZ6 = xYZ6.Normalize();
						double num2 = un5cEK1SmHx(2.0);
						hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR2 = new hRrNpwheo5JIujDZ56OR
						{
							Origin = xYZ,
							Direction = xYZ6,
							WidthVector = xYZ2,
							WidthInternal = length
						};
						for (int j = int_0; j <= num; j++)
						{
							StairPlanDivision stairPlanDivision3 = stairImportedPlan_0.Divisions[j];
							XYZ xYZ7 = new XYZ(un5cEK1SmHx(stairPlanDivision3.Start.X), un5cEK1SmHx(stairPlanDivision3.Start.Y), 0.0);
							XYZ xYZ8 = new XYZ(un5cEK1SmHx(stairPlanDivision3.End.X), un5cEK1SmHx(stairPlanDivision3.End.Y), 0.0) - xYZ7;
							if (Math.Abs(xYZ8.GetLength() - length) <= num2)
							{
								if (!(Math.Abs(xYZ8.Normalize().DotProduct(xYZ2) - 1.0) > 0.001))
								{
									XYZ xYZ9 = xYZ7 - xYZ;
									if (Math.Abs(xYZ9.DotProduct(xYZ2)) <= num2)
									{
										hRrNpwheo5JIujDZ56OR2.Stations.Add(xYZ9.DotProduct(xYZ6));
										hRrNpwheo5JIujDZ56OR2.WalkingTops.Add(un5cEK1SmHx(stairImportedPlan_0.GetDivisionElevationMm(j, double_3) - double_4));
										continue;
									}
									return false;
								}
								return false;
							}
							return false;
						}
						for (int k = 1; k < hRrNpwheo5JIujDZ56OR2.Stations.Count; k++)
						{
							if (hRrNpwheo5JIujDZ56OR2.Stations[k] - hRrNpwheo5JIujDZ56OR2.Stations[k - 1] <= num2)
							{
								return false;
							}
						}
						hRrNpwheo5JIujDZ56OR2.FirstInterval = int_0;
						for (int l = int_0; l <= int_1; l++)
						{
							hRrNpwheo5JIujDZ56OR2.IsLanding.Add(stairImportedPlan_0.IsLandingInterval(l));
						}
						hRrNpwheo5JIujDZ56OR_0 = hRrNpwheo5JIujDZ56OR2;
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static List<hRrNpwheo5JIujDZ56OR> TwZcKoLXJdD(StairImportedPlan stairImportedPlan_0, double double_3, double double_4, out List<Tuple<int, int>> list_0, out List<int> list_1, out List<Tuple<int, int>> list_2)
	{
		List<hRrNpwheo5JIujDZ56OR> list = new List<hRrNpwheo5JIujDZ56OR>();
		list_0 = new List<Tuple<int, int>>();
		list_1 = new List<int>();
		list_2 = new List<Tuple<int, int>>();
		int num = 0;
		while (num < stairImportedPlan_0.IntervalCount)
		{
			if (!xm1cKkxR39w(stairImportedPlan_0, num))
			{
				hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR2 = null;
				int num2 = -1;
				hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_;
				for (int i = num; i < stairImportedPlan_0.IntervalCount && !xm1cKkxR39w(stairImportedPlan_0, i) && !stairImportedPlan_0.IsWinderInterval(i) && BoQcK4TthsE(stairImportedPlan_0, num, i, double_3, double_4, out hRrNpwheo5JIujDZ56OR_); i++)
				{
					hRrNpwheo5JIujDZ56OR2 = hRrNpwheo5JIujDZ56OR_;
					num2 = i;
				}
				if (hRrNpwheo5JIujDZ56OR2 != null)
				{
					list.Add(hRrNpwheo5JIujDZ56OR2);
					num = num2 + 1;
					continue;
				}
				if (stairImportedPlan_0.IsLandingInterval(num) || stairImportedPlan_0.IsWinderInterval(num))
				{
					list_1.Add(num);
				}
				else
				{
					list_0.Add(Tuple.Create(num, num));
				}
				num++;
			}
			else
			{
				int j;
				for (j = num; j + 1 < stairImportedPlan_0.IntervalCount && xm1cKkxR39w(stairImportedPlan_0, j + 1); j++)
				{
				}
				list_2.Add(Tuple.Create(num, j));
				num = j + 1;
			}
		}
		return list;
	}

	private static bool xm1cKkxR39w(StairImportedPlan stairImportedPlan_0, int int_0)
	{
		if (stairImportedPlan_0.HasArcGeometry(int_0))
		{
			return true;
		}
		return stairImportedPlan_0.IsCurvedInterval(int_0);
	}

	private static bool XV9cKAZ8dfX(StairImportedPlan stairImportedPlan_0, int int_0)
	{
		if (int_0 < 0 || int_0 >= stairImportedPlan_0.IntervalCount)
		{
			return false;
		}
		return stairImportedPlan_0.IsFlatInterval(int_0);
	}

	private static double gi1cKFbhavB(StairImportedPlan stairImportedPlan_0, int int_0, double double_3)
	{
		if (!xm1cKkxR39w(stairImportedPlan_0, int_0) || stairImportedPlan_0.IsWinderInterval(int_0))
		{
			return stairImportedPlan_0.GetFlatIntervalStructureTopMm(int_0, double_3);
		}
		return stairImportedPlan_0.GetDivisionElevationMm(int_0 + 1, double_3);
	}

	private static XYZ mn8cKY59SdG(hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, double double_3, double double_4)
	{
		return hRrNpwheo5JIujDZ56OR_0.Origin + hRrNpwheo5JIujDZ56OR_0.Direction * double_3 + XYZ.BasisZ * double_4;
	}

	private static Extrusion J62cKdqvaCs(Document document_0, StairLayout stairLayout_0, hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, StairImportedPlan stairImportedPlan_0, double double_3, double double_4)
	{
		double num = un5cEK1SmHx(stairLayout_0.MortarThicknessMm);
		un5cEK1SmHx(stairLayout_0.WaistThicknessMm);
		StairFlightProfile stairFlightProfile = jkDcKp8689L(stairLayout_0, hRrNpwheo5JIujDZ56OR_0, stairImportedPlan_0, double_3, double_4);
		List<double[]> topLine = stairFlightProfile.TopLine;
		List<double[]> bottomLine = stairFlightProfile.BottomLine;
		List<double[]> walkLine = stairFlightProfile.WalkLine;
		List<double[]> topTail = stairFlightProfile.TopTail;
		Ex0cEiAXMIK(hRrNpwheo5JIujDZ56OR_0, topLine, bottomLine);
		List<XYZ> list = new List<XYZ>();
		foreach (double[] item in topLine)
		{
			list.Add(mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, item[0], item[1]));
		}
		foreach (double[] item2 in topTail)
		{
			list.Add(mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, item2[0], item2[1]));
		}
		for (int num2 = bottomLine.Count - 1; num2 >= 0; num2--)
		{
			list.Add(mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, bottomLine[num2][0], bottomLine[num2][1]));
		}
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(hRrNpwheo5JIujDZ56OR_0.WidthVector, hRrNpwheo5JIujDZ56OR_0.Origin));
		Extrusion result = pK8cEFpYm4w(document_0, sketchPlane_, bsTcEHDRBdx(list, document_0), hRrNpwheo5JIujDZ56OR_0.WidthInternal, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
		if (num > 0.0)
		{
			Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding");
			double num3 = un5cEK1SmHx(0.5);
			int num4 = 0;
			for (int i = 0; i < walkLine.Count; i++)
			{
				if (i + 1 >= walkLine.Count || (!(Math.Abs(walkLine[i + 1][0] - walkLine[i][0]) > num3) && Math.Abs(walkLine[i + 1][1] - walkLine[i][1]) > num3))
				{
					List<XYZ> list2 = new List<XYZ>();
					for (int j = num4; j <= i; j++)
					{
						list2.Add(mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, walkLine[j][0], walkLine[j][1]));
					}
					for (int num5 = i; num5 >= num4; num5--)
					{
						list2.Add(mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, topLine[num5][0], topLine[num5][1]));
					}
					pK8cEFpYm4w(document_0, sketchPlane_, bsTcEHDRBdx(list2, document_0), hRrNpwheo5JIujDZ56OR_0.WidthInternal, category_, M7sc4TYsIGA);
					num4 = i + 1;
				}
			}
		}
		Category category_2 = XwAcEpS0WEp(document_0, "HT_Stair_StepTopping");
		for (int k = 0; k < hRrNpwheo5JIujDZ56OR_0.StepCount; k++)
		{
			if (!hRrNpwheo5JIujDZ56OR_0.IsLanding[k])
			{
				double num6 = hRrNpwheo5JIujDZ56OR_0.Stations[k] + qF3c4DoBWCE;
				double num7 = hRrNpwheo5JIujDZ56OR_0.Stations[k + 1];
				if (!(num7 - num6 <= document_0.Application.ShortCurveTolerance))
				{
					double num8 = hRrNpwheo5JIujDZ56OR_0.WalkingTops[k + 1];
					double double_5 = Math.Min(stairFlightProfile.SimcFqt6kbQ(num6), num8);
					double double_6 = Math.Min(stairFlightProfile.SimcFqt6kbQ(num7), num8);
					XYZ[] ireadOnlyList_ = new XYZ[4]
					{
						mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num6, double_5),
						mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num6, num8),
						mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num7, num8),
						mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num7, double_6)
					};
					pK8cEFpYm4w(document_0, sketchPlane_, bsTcEHDRBdx(ireadOnlyList_, document_0), hRrNpwheo5JIujDZ56OR_0.WidthInternal, category_2, Yvrc43EH1Mp);
				}
			}
		}
		Category category_3 = XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish");
		Category category_4 = XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish");
		for (int l = 0; l < hRrNpwheo5JIujDZ56OR_0.StepCount; l++)
		{
			double num9 = hRrNpwheo5JIujDZ56OR_0.Stations[l];
			double num10 = hRrNpwheo5JIujDZ56OR_0.WalkingTops[l + 1];
			if (!(qF3c4DoBWCE <= 0.0))
			{
				XYZ[] ireadOnlyList_2 = new XYZ[4]
				{
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num9, hRrNpwheo5JIujDZ56OR_0.WalkingTops[l]),
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num9 + qF3c4DoBWCE, hRrNpwheo5JIujDZ56OR_0.WalkingTops[l]),
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num9 + qF3c4DoBWCE, num10),
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, num9, num10)
				};
				pK8cEFpYm4w(document_0, sketchPlane_, ireadOnlyList_2, hRrNpwheo5JIujDZ56OR_0.WidthInternal, category_4, jm0c4PAcsdY);
			}
			if (!(lUmc4JN5Yn6 <= 0.0))
			{
				double double_7 = num9 - piKc4bZJGE2;
				XYZ[] ireadOnlyList_3 = new XYZ[4]
				{
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, double_7, num10),
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, hRrNpwheo5JIujDZ56OR_0.Stations[l + 1], num10),
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, hRrNpwheo5JIujDZ56OR_0.Stations[l + 1], num10 + lUmc4JN5Yn6),
					mn8cKY59SdG(hRrNpwheo5JIujDZ56OR_0, double_7, num10 + lUmc4JN5Yn6)
				};
				pK8cEFpYm4w(document_0, sketchPlane_, ireadOnlyList_3, hRrNpwheo5JIujDZ56OR_0.WidthInternal, category_3, FGlc4ZCEqqd);
			}
		}
		return result;
	}

	internal static StairFlightProfile jkDcKp8689L(StairLayout stairLayout_0, hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, StairImportedPlan stairImportedPlan_0, double double_3, double double_4)
	{
		double num = un5cEK1SmHx(stairLayout_0.MortarThicknessMm);
		double num2 = un5cEK1SmHx(stairLayout_0.WaistThicknessMm);
		List<double[]> lkNhlmSPshm = new List<double[]>();
		List<double[]> KDQhljjd0a6 = new List<double[]>();
		List<double[]> IMvhlxci55A = new List<double[]>();
		List<int[]> list = new List<int[]>();
		int num3 = 0;
		while (num3 < hRrNpwheo5JIujDZ56OR_0.StepCount)
		{
			int i = num3;
			if (!hRrNpwheo5JIujDZ56OR_0.IsLanding[num3])
			{
				for (; i + 1 < hRrNpwheo5JIujDZ56OR_0.StepCount && !hRrNpwheo5JIujDZ56OR_0.IsLanding[i + 1]; i++)
				{
				}
			}
			list.Add(new int[2] { num3, i });
			num3 = i + 1;
		}
		double num4 = 0.0;
		double num5 = 0.0;
		for (int j = 0; j < list.Count; j++)
		{
			int[] array = list[j];
			int num6 = array[0];
			int num7 = array[1];
			double num8 = hRrNpwheo5JIujDZ56OR_0.Stations[num6];
			double num9 = hRrNpwheo5JIujDZ56OR_0.Stations[num7 + 1];
			double num10;
			double num13;
			double num14;
			if (!hRrNpwheo5JIujDZ56OR_0.IsLanding[num6])
			{
				num10 = hBicEL6nD6p(hRrNpwheo5JIujDZ56OR_0, num6, num7, out var _);
				double num11 = double.PositiveInfinity;
				for (int k = num6; k <= num7 + 1; k++)
				{
					double num12 = hRrNpwheo5JIujDZ56OR_0.WalkingTops[k] - num10 * hRrNpwheo5JIujDZ56OR_0.Stations[k];
					if (!(num12 >= num11))
					{
						num11 = num12;
					}
				}
				num13 = num11 + num10 * num8;
				num14 = num11 + num10 * num9;
			}
			else
			{
				num13 = hRrNpwheo5JIujDZ56OR_0.WalkingTops[num6 + 1];
				num14 = hRrNpwheo5JIujDZ56OR_0.WalkingTops[num7 + 1];
				double num15 = num9 - num8;
				num10 = ((!(Math.Abs(num15) >= 1E-09)) ? 0.0 : ((num14 - num13) / num15));
			}
			double num16 = Math.Sqrt(1.0 + num10 * num10);
			double num17 = num * num16;
			double num18 = num2 * num16;
			num4 = num10;
			if (j == 0)
			{
				num5 = num10;
			}
			lkNhlmSPshm.Add(new double[2]
			{
				num8,
				num13 - num17
			});
			lkNhlmSPshm.Add(new double[2]
			{
				num9,
				num14 - num17
			});
			IMvhlxci55A.Add(new double[2] { num8, num13 });
			IMvhlxci55A.Add(new double[2] { num9, num14 });
			KDQhljjd0a6.Add(new double[2]
			{
				num8,
				num13 - num17 - num18
			});
			KDQhljjd0a6.Add(new double[2]
			{
				num9,
				num14 - num17 - num18
			});
		}
		if (KDQhljjd0a6.Count >= 2 && num5 > 1E-09 && hRrNpwheo5JIujDZ56OR_0.FirstInterval > 0 && stairImportedPlan_0.IsLandingInterval(hRrNpwheo5JIujDZ56OR_0.FirstInterval - 1) && !stairImportedPlan_0.IsLandingInterval(hRrNpwheo5JIujDZ56OR_0.FirstInterval))
		{
			double num19 = un5cEK1SmHx(stairImportedPlan_0.GetDivisionElevationMm(hRrNpwheo5JIujDZ56OR_0.FirstInterval, double_3) - double_4 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm);
			double num20 = KDQhljjd0a6[0][1];
			double val = (num19 - num20) / num5;
			val = Math.Min(val, un5cEK1SmHx(stairImportedPlan_0.GetIntervalRunMm(hRrNpwheo5JIujDZ56OR_0.FirstInterval) * 0.45));
			if (val > un5cEK1SmHx(0.01))
			{
				bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "      [trim dau ve] day {0:F1} -> {1:F1}, doan phang dai {2:F1}", W5DcEeXqd3w(num20), W5DcEeXqd3w(num19), W5DcEeXqd3w(val)));
				KDQhljjd0a6[0] = new double[2]
				{
					hRrNpwheo5JIujDZ56OR_0.Stations[0],
					num19
				};
				KDQhljjd0a6.Insert(1, new double[2]
				{
					hRrNpwheo5JIujDZ56OR_0.Stations[0] + val,
					num19
				});
			}
		}
		List<double[]> list2 = new List<double[]>();
		int num21 = hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount;
		if (!hRrNpwheo5JIujDZ56OR_0.IsLanding[hRrNpwheo5JIujDZ56OR_0.StepCount - 1] && Math.Abs(num4) > 1E-09 && num21 < stairImportedPlan_0.IntervalCount && XV9cKAZ8dfX(stairImportedPlan_0, num21))
		{
			double num22 = gi1cKFbhavB(stairImportedPlan_0, num21, double_3) - double_4;
			double num23 = un5cEK1SmHx(num22 - stairLayout_0.MortarThicknessMm);
			double num24 = un5cEK1SmHx(num22 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm);
			double num25 = hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount];
			double num26 = KDQhljjd0a6[KDQhljjd0a6.Count - 1][1];
			double num27 = num4;
			double val2 = num25 + (num24 - num26) / num27;
			val2 = Math.Max(val2, num25 + un5cEK1SmHx(1.0));
			list2.Add(new double[2] { num25, num23 });
			list2.Add(new double[2] { val2, num23 });
			KDQhljjd0a6.Add(new double[2] { val2, num24 });
		}
		List<int> source = z8JcKt6wJLg(IMvhlxci55A, lkNhlmSPshm);
		IMvhlxci55A = source.Select((int index) => IMvhlxci55A[index]).ToList();
		lkNhlmSPshm = source.Select((int index) => lkNhlmSPshm[index]).ToList();
		KDQhljjd0a6 = nyAcEn5fxIq((from index in z8JcKt6wJLg(KDQhljjd0a6, KDQhljjd0a6)
			select KDQhljjd0a6[index]).ToList());
		int num28 = hRrNpwheo5JIujDZ56OR_0.FirstInterval - 1;
		if (num28 >= 0 && stairImportedPlan_0.IsWinderInterval(num28) && KDQhljjd0a6.Count >= 2)
		{
			double num29 = gi1cKFbhavB(stairImportedPlan_0, num28, double_3) - double_4;
			double num30 = stairImportedPlan_0.GetDivisionElevationMm(hRrNpwheo5JIujDZ56OR_0.FirstInterval, double_3) - double_4;
			double val3 = Math.Min(num2, (hRrNpwheo5JIujDZ56OR_0.Stations[1] - hRrNpwheo5JIujDZ56OR_0.Stations[0]) * 0.9);
			double num31 = KDQhljjd0a6[0][0];
			double num32 = KDQhljjd0a6[KDQhljjd0a6.Count - 1][0];
			val3 = Math.Min(val3, (num32 - num31) * 0.9);
			if (num30 - num29 > 0.5 && val3 > un5cEK1SmHx(1.0))
			{
				double num33 = un5cEK1SmHx(num29 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm);
				double num34 = num31 + val3;
				double num35 = dq7cElhGZ4q(KDQhljjd0a6, num34);
				while (KDQhljjd0a6.Count > 1 && !(KDQhljjd0a6[1][0] > num34 + un5cEK1SmHx(0.5)))
				{
					KDQhljjd0a6.RemoveAt(1);
				}
				bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "      [ban dung sau re quat] khoang truoc = {0}, day {1:F1} -> {2:F1}, sau {3:F1}", num28 + 1, W5DcEeXqd3w(KDQhljjd0a6[0][1]), W5DcEeXqd3w(num33), W5DcEeXqd3w(val3)));
				KDQhljjd0a6[0] = new double[2] { num31, num33 };
				KDQhljjd0a6.Insert(1, new double[2] { num34, num33 });
				KDQhljjd0a6.Insert(2, new double[2] { num34, num35 });
			}
		}
		return new StairFlightProfile(hRrNpwheo5JIujDZ56OR_0, lkNhlmSPshm, KDQhljjd0a6, IMvhlxci55A, list2);
	}

	private static List<int> z8JcKt6wJLg(IReadOnlyList<double[]> ireadOnlyList_1, IReadOnlyList<double[]> ireadOnlyList_2)
	{
		double double_ = un5cEK1SmHx(0.2);
		List<int> list = new List<int>();
		for (int i = 0; i < ireadOnlyList_1.Count; i++)
		{
			if (list.Count > 0)
			{
				int index = list[list.Count - 1];
				if (aRJcKzWVEtL(ireadOnlyList_1[index], ireadOnlyList_1[i], double_) && aRJcKzWVEtL(ireadOnlyList_2[index], ireadOnlyList_2[i], double_))
				{
					continue;
				}
			}
			list.Add(i);
			while (list.Count >= 3)
			{
				int index2 = list[list.Count - 3];
				int index3 = list[list.Count - 2];
				int index4 = list[list.Count - 1];
				if (!KtpcEV6nGWA(ireadOnlyList_1[index2], ireadOnlyList_1[index3], ireadOnlyList_1[index4], double_) || !KtpcEV6nGWA(ireadOnlyList_2[index2], ireadOnlyList_2[index3], ireadOnlyList_2[index4], double_))
				{
					break;
				}
				list.RemoveAt(list.Count - 2);
			}
		}
		return list;
	}

	private static bool aRJcKzWVEtL(object object_1, object object_2, double double_3)
	{
		if (Math.Abs(((double[])object_1)[0] - ((double[])object_2)[0]) > double_3)
		{
			return false;
		}
		return Math.Abs(((double[])object_1)[1] - ((double[])object_2)[1]) <= double_3;
	}

	private static bool KtpcEV6nGWA(object object_1, object object_2, object object_3, double double_3)
	{
		double num = ((double[])object_3)[0] - ((double[])object_1)[0];
		double num2 = ((double[])object_3)[1] - ((double[])object_1)[1];
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-09)
		{
			return Math.Abs(num * (((double[])object_2)[1] - ((double[])object_1)[1]) - num2 * (((double[])object_2)[0] - ((double[])object_1)[0])) / num3 <= double_3;
		}
		return false;
	}

	private static List<double[]> nyAcEn5fxIq(List<double[]> list_0)
	{
		double num = un5cEK1SmHx(0.5);
		int num2 = 1;
		while (num2 + 2 < list_0.Count)
		{
			if (Math.Abs(list_0[num2 + 1][0] - list_0[num2][0]) > num || !(Math.Abs(list_0[num2 + 1][1] - list_0[num2][1]) > num) || !vlVcEs01joi(list_0[num2 - 1], list_0[num2], list_0[num2 + 1], list_0[num2 + 2], out var double_))
			{
				num2++;
				continue;
			}
			list_0[num2] = double_;
			list_0.RemoveAt(num2 + 1);
		}
		return list_0;
	}

	private static bool vlVcEs01joi(object object_1, object object_2, object object_3, object object_4, out double[] double_3)
	{
		double_3 = null;
		double num = ((double[])object_2)[0] - ((double[])object_1)[0];
		double num2 = ((double[])object_2)[1] - ((double[])object_1)[1];
		double num3 = ((double[])object_4)[0] - ((double[])object_3)[0];
		double num4 = ((double[])object_4)[1] - ((double[])object_3)[1];
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-12)
		{
			double num6 = ((((double[])object_3)[0] - ((double[])object_1)[0]) * num4 - (((double[])object_3)[1] - ((double[])object_1)[1]) * num3) / num5;
			double num7 = ((double[])object_1)[0] + num * num6;
			double num8 = Math.Abs(num) + Math.Abs(num3);
			double num9 = Math.Min(((double[])object_1)[0], ((double[])object_4)[0]) - num8;
			double num10 = Math.Max(((double[])object_1)[0], ((double[])object_4)[0]) + num8;
			if (!(num7 >= num9) || num7 > num10)
			{
				return false;
			}
			double_3 = new double[2]
			{
				num7,
				((double[])object_1)[1] + num2 * num6
			};
			return true;
		}
		return false;
	}

	private static XYZ[] bsTcEHDRBdx(IReadOnlyList<XYZ> ireadOnlyList_1, Document document_0)
	{
		double shortCurveTolerance = document_0.Application.ShortCurveTolerance;
		List<XYZ> list = new List<XYZ>(ireadOnlyList_1.Count);
		foreach (XYZ item in ireadOnlyList_1)
		{
			if (list.Count == 0 || list[list.Count - 1].DistanceTo(item) > shortCurveTolerance)
			{
				list.Add(item);
			}
		}
		while (list.Count > 3 && list[0].DistanceTo(list[list.Count - 1]) <= shortCurveTolerance)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list.ToArray();
	}

	private static void rSacEUoXrIM(Document document_0, StairLayout stairLayout_0)
	{
		StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
		double actualRiserMm = stairLayout_0.ActualRiserMm;
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab");
		XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding");
		XwAcEpS0WEp(document_0, "HT_Stair_StepTopping");
		XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish");
		XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish");
		double treadFinishMm = stairLayout_0.TreadFinishMm;
		double riserFinishMm = stairLayout_0.RiserFinishMm;
		double mortarThicknessMm = stairLayout_0.MortarThicknessMm;
		double waistThicknessMm = stairLayout_0.WaistThicknessMm;
		TINcE3DeIsN(importedPlan);
		List<int> list = new List<int>();
		GPmcKrFJTHx("Phan tich mat bang nhap (" + importedPlan.IntervalCount + " khoang bac)");
		List<hRrNpwheo5JIujDZ56OR> list2 = TwZcKoLXJdD(importedPlan, actualRiserMm, treadFinishMm, out var list_, out var list_2, out var list_3);
		bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Ket qua chia: {0} ve lang tru, {1} chieu nghi rieng, {2} doan khoi tu do", list2.Count, list_2.Count, list_.Count));
		if (list_3.Count > 0)
		{
			bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Ve cong rieng: {0} doan", list_3.Count));
		}
		foreach (hRrNpwheo5JIujDZ56OR item in list2)
		{
			bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "      Ve lang tru: khoang {0}..{1}, be rong {2:F1}mm", item.FirstInterval + 1, item.FirstInterval + item.StepCount, item.WidthInternal * 304.8));
		}
		List<Extrusion> list3 = new List<Extrusion>();
		foreach (hRrNpwheo5JIujDZ56OR item2 in list2)
		{
			GPmcKrFJTHx(string.Format(CultureInfo.InvariantCulture, "Dung ve lang tru khoang {0}..{1}", item2.FirstInterval + 1, item2.FirstInterval + item2.StepCount));
			Extrusion extrusion = J62cKdqvaCs(document_0, stairLayout_0, item2, importedPlan, actualRiserMm, treadFinishMm);
			if (extrusion != null)
			{
				list3.Add(extrusion);
			}
		}
		foreach (int item3 in list_2)
		{
			GPmcKrFJTHx("Dung chieu nghi khoang " + (item3 + 1));
			lABcEcNUfkt(document_0, stairLayout_0, importedPlan, item3, actualRiserMm, treadFinishMm, riserFinishMm);
		}
		foreach (Tuple<int, int> item4 in list_)
		{
			GPmcKrFJTHx("Dung khoi tu do khoang " + (item4.Item1 + 1) + ".." + (item4.Item2 + 1));
			list.Add(item4.Item1 + 1);
			sK8cET3byyd(document_0, stairLayout_0, importedPlan, item4.Item1, item4.Item2, actualRiserMm, treadFinishMm, riserFinishMm);
		}
		foreach (Tuple<int, int> item5 in list_3)
		{
			GPmcKrFJTHx("Dung ve cong khoang " + (item5.Item1 + 1) + ".." + (item5.Item2 + 1));
			list.Add(item5.Item1 + 1);
			q1XcEzOsKV1(document_0, stairLayout_0, importedPlan, item5.Item1, item5.Item2, actualRiserMm, treadFinishMm, riserFinishMm);
		}
		GPmcKrFJTHx("Regenerate sau khi dung xong cac ve");
		document_0.Regenerate();
		GPmcKrFJTHx("Join be tong giua cac ve");
		for (int i = 1; i < list3.Count; i++)
		{
			VOrcEJHCULd(document_0, list3[i - 1], list3[i]);
		}
		foreach (StairLandingSlab item6 in importedPlan.BuildLandingConnectors(waistThicknessMm, mortarThicknessMm, treadFinishMm, actualRiserMm))
		{
			if (importedPlan.IsFlatInterval(item6.LowerIntervalIndex))
			{
				GPmcKrFJTHx("Dung khoi noi vao chieu nghi khoang " + (item6.LowerIntervalIndex + 1));
				SC4cE1t4dQQ(document_0, BwGcEN1lEcn(item6.Polygon), un5cEK1SmHx(item6.BottomElevationsMm.Min()), Math.Max(un5cEK1SmHx(1.0), un5cEK1SmHx(item6.TopElevationsMm.Max() - item6.BottomElevationsMm.Min())), category_, QKDc4c7PlM1);
			}
		}
		if (list.Count <= 0)
		{
			bY0c4hrpkPj = string.Empty;
		}
		else
		{
			bY0c4hrpkPj = "Ve so " + string.Join(", ", list) + " khong phai lang tru (ve cong hoac doi be rong) nen dung bang khoi tu do, khong sua duoc sketch.";
		}
	}

	private static double hBicEL6nD6p(hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, int int_0, int int_1, out int int_2)
	{
		int num = int_0;
		int num2 = int_1;
		if (int_1 - int_0 >= 2)
		{
			num = int_0 + 1;
			num2 = int_1 - 1;
		}
		int_2 = num;
		List<double> list = new List<double>();
		for (int i = num; i <= num2; i++)
		{
			list.Add(hRrNpwheo5JIujDZ56OR_0.IK1hekru9JO(i));
		}
		if (list.Count == 0)
		{
			return hRrNpwheo5JIujDZ56OR_0.IK1hekru9JO(int_0);
		}
		list.Sort();
		return list[list.Count / 2];
	}

	private static double pcscECSB3OQ(StairImportedPlan stairImportedPlan_0, int int_0, double double_3, double double_4, double double_5)
	{
		if (int_0 <= 0 || int_0 >= stairImportedPlan_0.IntervalCount)
		{
			return 0.0;
		}
		if (stairImportedPlan_0.IsLandingInterval(int_0) || !stairImportedPlan_0.IsLandingInterval(int_0 - 1))
		{
			return 0.0;
		}
		if (!(double_3 <= 1E-06))
		{
			double num = Math.Sqrt(1.0 + double_3 * double_3);
			return Math.Min((double_5 + double_4) * (num - 1.0) / double_3, stairImportedPlan_0.GetIntervalRunMm(int_0) * 0.45);
		}
		return 0.0;
	}

	private static void Ex0cEiAXMIK(hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, List<double[]> list_0, List<double[]> list_1)
	{
		try
		{
			if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count < 2)
			{
				return;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < list_0.Count; i++)
			{
				double double_ = list_0[i][0];
				double num = list_0[i][1];
				double num2 = dq7cElhGZ4q(list_1, double_);
				int num3 = Math.Min(i, list_0.Count - 2);
				if (i > 0 && i == list_0.Count - 1)
				{
					num3 = list_0.Count - 2;
				}
				double num4 = list_0[num3 + 1][0] - list_0[num3][0];
				double num5 = ((!(Math.Abs(num4) < 1E-09)) ? ((list_0[num3 + 1][1] - list_0[num3][1]) / num4) : 0.0);
				double double_2 = (num - num2) / Math.Sqrt(1.0 + num5 * num5);
				list.Add(string.Format(CultureInfo.InvariantCulture, "s={0:F0} dinh={1:F1} day={2:F1} dayVG={3:F1}", W5DcEeXqd3w(double_), W5DcEeXqd3w(num), W5DcEeXqd3w(num2), W5DcEeXqd3w(double_2)));
			}
			bgWcK61imwM("    Be day ban xien (khoang " + (hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1) + ".." + (hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount) + "): " + string.Join(" | ", list));
		}
		catch
		{
		}
	}

	private static double W5DcEeXqd3w(double double_3)
	{
		return UnitUtils.ConvertFromInternalUnits(double_3, UnitTypeId.Millimeters);
	}

	private static double dq7cElhGZ4q(List<double[]> list_0, double double_3)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 0.0;
		}
		if (double_3 > list_0[0][0])
		{
			for (int i = 0; i + 1 < list_0.Count; i++)
			{
				double num = list_0[i][0];
				double num2 = list_0[i + 1][0];
				if (num2 - num >= 1E-09 && !(double_3 > num2))
				{
					return list_0[i][1] + (list_0[i + 1][1] - list_0[i][1]) * (double_3 - num) / (num2 - num);
				}
			}
			return list_0[list_0.Count - 1][1];
		}
		return list_0[0][1];
	}

	private static string PjicEMkOciX(IReadOnlyList<StairPlanPoint> ireadOnlyList_1)
	{
		if (ireadOnlyList_1 == null || ireadOnlyList_1.Count == 0)
		{
			return "(rong)";
		}
		return string.Join(" ", ireadOnlyList_1.Select((StairPlanPoint point) => string.Format(CultureInfo.InvariantCulture, "({0:F1}|{1:F1})", point.X, point.Y)));
	}

	private static void SbFcE9Ssd5s(Document document_0, StairLayout stairLayout_0)
	{
		if (stairLayout_0.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0)
		{
			return;
		}
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_LandingBeam");
		foreach (StairLandingBeam landingBeam in stairLayout_0.LandingBeams)
		{
			if (landingBeam.IsValid)
			{
				XYZ P74hlc5sfRP = new XYZ(un5cEK1SmHx(landingBeam.Start.X), un5cEK1SmHx(landingBeam.Start.Y), 0.0);
				XYZ TA6hlTDvMCy = new XYZ((landingBeam.End.X - landingBeam.Start.X) / landingBeam.LengthMm, (landingBeam.End.Y - landingBeam.Start.Y) / landingBeam.LengthMm, 0.0);
				XYZ normal = new XYZ(landingBeam.OutwardX, landingBeam.OutwardY, 0.0);
				SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(normal, P74hlc5sfRP));
				bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Dam ({0:F0},{1:F0})->({2:F0},{3:F0}) dai {4:F0} rong {5:F0} cao {6:F0}", landingBeam.Start.X, landingBeam.Start.Y, landingBeam.End.X, landingBeam.End.Y, landingBeam.LengthMm, landingBeam.WidthMm, landingBeam.HeightMm));
				bgWcK61imwM("      dinh: " + PjicEMkOciX(landingBeam.BuildTopPolyline()));
				bgWcK61imwM("      day : " + PjicEMkOciX(landingBeam.BuildBottomPolyline()));
				XYZ[] ireadOnlyList_ = (from point in landingBeam.BuildSideProfile()
					select P74hlc5sfRP + TA6hlTDvMCy * un5cEK1SmHx(point.X) + XYZ.BasisZ * un5cEK1SmHx(point.Y)).ToArray();
				pK8cEFpYm4w(document_0, sketchPlane_, ireadOnlyList_, un5cEK1SmHx(landingBeam.WidthMm), category_, QIvc4RqddNU);
			}
		}
	}

	public static string jAccEx4Yirm()
	{
		return bY0c4hrpkPj;
	}

	public static string Wp9cEmHV7Cd()
	{
		return OLAc4wLBqt7;
	}

	public static string hq3cEjvcxL2()
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(bY0c4hrpkPj))
		{
			list.Add(bY0c4hrpkPj);
		}
		if (!string.IsNullOrWhiteSpace(OLAc4wLBqt7))
		{
			list.Add(OLAc4wLBqt7);
		}
		if (list.Count != 0)
		{
			return string.Join(" ", list);
		}
		return string.Empty;
	}

	private static List<XYZ> BwGcEN1lEcn(IReadOnlyList<StairPlanPoint> ireadOnlyList_1)
	{
		return ireadOnlyList_1.Select((StairPlanPoint point) => new XYZ(un5cEK1SmHx(point.X), un5cEK1SmHx(point.Y), 0.0)).ToList();
	}

	private static void lABcEcNUfkt(Document document_0, StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, int int_0, double double_3, double double_4, double double_5)
	{
		IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(int_0);
		if (intervalPolygon.Count >= 3)
		{
			List<XYZ> ireadOnlyList_ = BwGcEN1lEcn(intervalPolygon);
			double num = stairImportedPlan_0.GetDivisionElevationMm(int_0 + 1, double_3) - double_4;
			bool flag = stairImportedPlan_0.IsWinderInterval(int_0);
			double num2 = num;
			double num3 = ((!flag) ? num : (stairImportedPlan_0.GetWinderGroupBaseTopMm(int_0, double_3) - double_4));
			double num4 = num3 - stairLayout_0.MortarThicknessMm;
			SC4cE1t4dQQ(document_0, ireadOnlyList_, un5cEK1SmHx(num4 - stairLayout_0.WaistThicknessMm), un5cEK1SmHx(stairLayout_0.WaistThicknessMm), XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
			if (!(stairLayout_0.MortarThicknessMm <= 0.0))
			{
				SC4cE1t4dQQ(document_0, ireadOnlyList_, un5cEK1SmHx(num4), un5cEK1SmHx(stairLayout_0.MortarThicknessMm), XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding"), M7sc4TYsIGA);
			}
			if (flag && !(num2 - num3 <= 0.5))
			{
				SC4cE1t4dQQ(document_0, BwGcEN1lEcn((double_5 <= 0.0) ? intervalPolygon : stairImportedPlan_0.GetIntervalPolygonSetBack(int_0, double_5)), un5cEK1SmHx(num3), un5cEK1SmHx(num2 - num3), XwAcEpS0WEp(document_0, "HT_Stair_StepTopping"), Yvrc43EH1Mp);
			}
			StairPolygonVolume stairPolygonVolume = stairImportedPlan_0.BuildTreadFinishLayer(int_0, double_4, stairLayout_0.NosingLengthMm, double_3);
			if (stairPolygonVolume != null && stairPolygonVolume.IsValid)
			{
				jetcEuMp0ZF(document_0, BwGcEN1lEcn(stairPolygonVolume.Polygon), un5cEK1SmHx(stairPolygonVolume.BottomMm), un5cEK1SmHx(stairPolygonVolume.TopMm - stairPolygonVolume.BottomMm), XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish"), FGlc4ZCEqqd);
			}
			StairPolygonVolume stairPolygonVolume2 = stairImportedPlan_0.BuildRiserFinishLayer(int_0, double_5, double_4, double_3);
			if (stairPolygonVolume2 != null && stairPolygonVolume2.IsValid)
			{
				jetcEuMp0ZF(document_0, BwGcEN1lEcn(stairPolygonVolume2.Polygon), un5cEK1SmHx(stairPolygonVolume2.BottomMm), un5cEK1SmHx(stairPolygonVolume2.TopMm - stairPolygonVolume2.BottomMm), XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish"), jm0c4PAcsdY);
			}
		}
	}

	private static void sK8cET3byyd(Document document_0, StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, int int_0, int int_1, double double_3, double double_4, double double_5)
	{
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab");
		Category category_2 = XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding");
		Category category_3 = XwAcEpS0WEp(document_0, "HT_Stair_StepTopping");
		int num = 0;
		int num2 = 0;
		for (int i = int_0; i <= int_1; i++)
		{
			IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(i);
			if (intervalPolygon.Count >= 3)
			{
				num++;
				if (!stairImportedPlan_0.IntervalHasRise(i))
				{
					bgWcK61imwM($"    Khoang {i + 1} khong co do cao chenh -> khong dung khoi bac.");
				}
				else
				{
					num2++;
				}
				IReadOnlyList<StairPlanPoint> readOnlyList = ((double_5 <= 0.0) ? intervalPolygon : stairImportedPlan_0.GetIntervalPolygonSetBack(i, double_5));
				double double_6 = stairImportedPlan_0.GetDivisionElevationMm(i, double_3) - double_4;
				double fpBhlJ85uOh = stairImportedPlan_0.GetDivisionElevationMm(i + 1, double_3) - double_4;
				double intervalSlopeFactor = stairImportedPlan_0.GetIntervalSlopeFactor(i, double_3);
				double KXehlPbQrLO = stairLayout_0.MortarThicknessMm * intervalSlopeFactor;
				double IAWhlROPrdu = stairLayout_0.WaistThicknessMm * intervalSlopeFactor;
				List<double> list = eEIcEZJZK4u(stairImportedPlan_0, i, intervalPolygon, double_6, fpBhlJ85uOh, bool_0: false);
				List<double> list2 = list.Select((double value) => value - KXehlPbQrLO).ToList();
				List<double> ireadOnlyList_ = list2.Select((double value) => value - IAWhlROPrdu).ToList();
				WuPcERiYwaR(document_0, intervalPolygon, ireadOnlyList_, list2, category_, QKDc4c7PlM1);
				if (!(stairLayout_0.MortarThicknessMm <= 0.0))
				{
					WuPcERiYwaR(document_0, intervalPolygon, list2, list, category_2, M7sc4TYsIGA);
				}
				if (stairImportedPlan_0.IntervalHasRise(i))
				{
					double ToVhlbbwLwb = 1.0;
					List<double> ireadOnlyList_2 = (from value in eEIcEZJZK4u(stairImportedPlan_0, i, readOnlyList, double_6, fpBhlJ85uOh, bool_0: false)
						select Math.Min(value, fpBhlJ85uOh - ToVhlbbwLwb)).ToList();
					List<double> ireadOnlyList_3 = Enumerable.Repeat(fpBhlJ85uOh, readOnlyList.Count).ToList();
					WuPcERiYwaR(document_0, readOnlyList, ireadOnlyList_2, ireadOnlyList_3, category_3, Yvrc43EH1Mp);
				}
				StairPolygonVolume stairPolygonVolume = stairImportedPlan_0.BuildTreadFinishLayer(i, double_4, stairLayout_0.NosingLengthMm, double_3);
				if (stairPolygonVolume != null && stairPolygonVolume.IsValid)
				{
					jetcEuMp0ZF(document_0, BwGcEN1lEcn(stairPolygonVolume.Polygon), un5cEK1SmHx(stairPolygonVolume.BottomMm), un5cEK1SmHx(stairPolygonVolume.TopMm - stairPolygonVolume.BottomMm), XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish"), FGlc4ZCEqqd);
				}
				StairPolygonVolume stairPolygonVolume2 = stairImportedPlan_0.BuildRiserFinishLayer(i, double_5, double_4, double_3);
				if (stairPolygonVolume2 != null && stairPolygonVolume2.IsValid)
				{
					jetcEuMp0ZF(document_0, BwGcEN1lEcn(stairPolygonVolume2.Polygon), un5cEK1SmHx(stairPolygonVolume2.BottomMm), un5cEK1SmHx(stairPolygonVolume2.TopMm - stairPolygonVolume2.BottomMm), XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish"), jm0c4PAcsdY);
				}
			}
			else
			{
				bgWcK61imwM($"    [BO QUA O] khoang {i + 1}: polygon chi co {intervalPolygon.Count} dinh.");
			}
		}
		bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Luoi tam giac: {0}/{1} o dung ban, {2} o co khoi bac.", num, int_1 - int_0 + 1, num2));
	}

	private static List<Tuple<int, int, bool>> TINcE3DeIsN(StairImportedPlan stairImportedPlan_0)
	{
		List<Tuple<int, int, bool>> list = new List<Tuple<int, int, bool>>();
		int num = 0;
		while (num < stairImportedPlan_0.IntervalCount)
		{
			bool flag = stairImportedPlan_0.IsLandingInterval(num);
			int i = num;
			if (!flag)
			{
				for (; i + 1 < stairImportedPlan_0.IntervalCount && !stairImportedPlan_0.IsLandingInterval(i + 1); i++)
				{
				}
			}
			list.Add(Tuple.Create(num, i, flag));
			num = i + 1;
		}
		return list;
	}

	private static List<double> eEIcEZJZK4u(StairImportedPlan stairImportedPlan_0, int int_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_1, double double_3, double double_4, bool bool_0)
	{
		List<double> list = new List<double>(ireadOnlyList_1.Count);
		foreach (StairPlanPoint item in ireadOnlyList_1)
		{
			double num = StairPolygonHelper.amCcFQdW9uM(item, stairImportedPlan_0.Divisions[int_0], stairImportedPlan_0.Divisions[int_0 + 1], (!stairImportedPlan_0.IsCurvedInterval(int_0)) ? null : ireadOnlyList_1);
			list.Add((!bool_0) ? (double_3 + (double_4 - double_3) * num) : double_4);
		}
		return list;
	}

	private static FreeFormElement vercEPN5HQh(Document document_0, StairPolygonVolume stairPolygonVolume_0, Category category_0, FamilyParameter familyParameter_6)
	{
		List<double> ireadOnlyList_ = Enumerable.Repeat(stairPolygonVolume_0.BottomMm, stairPolygonVolume_0.Polygon.Count).ToList();
		List<double> ireadOnlyList_2 = Enumerable.Repeat(stairPolygonVolume_0.TopMm, stairPolygonVolume_0.Polygon.Count).ToList();
		return WuPcERiYwaR(document_0, stairPolygonVolume_0.Polygon, ireadOnlyList_, ireadOnlyList_2, category_0, familyParameter_6);
	}

	private static FreeFormElement WuPcERiYwaR(Document document_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_1, IReadOnlyList<double> ireadOnlyList_2, IReadOnlyList<double> ireadOnlyList_3, Category category_0, FamilyParameter familyParameter_6)
	{
		double num = document_0.Application.ShortCurveTolerance * 2.0;
		List<XYZ> list = new List<XYZ>(ireadOnlyList_1.Count);
		List<XYZ> list2 = new List<XYZ>(ireadOnlyList_1.Count);
		for (int i = 0; i < ireadOnlyList_1.Count; i++)
		{
			XYZ xYZ = new XYZ(un5cEK1SmHx(ireadOnlyList_1[i].X), un5cEK1SmHx(ireadOnlyList_1[i].Y), 0.0);
			if (list.Count > 0)
			{
				XYZ xYZ2 = list[list.Count - 1];
				double num2 = xYZ.X - xYZ2.X;
				double num3 = xYZ.Y - xYZ2.Y;
				if (Math.Sqrt(num2 * num2 + num3 * num3) <= num)
				{
					continue;
				}
			}
			list.Add(new XYZ(xYZ.X, xYZ.Y, un5cEK1SmHx(ireadOnlyList_2[i])));
			list2.Add(new XYZ(xYZ.X, xYZ.Y, un5cEK1SmHx(ireadOnlyList_3[i])));
		}
		while (list.Count > 3)
		{
			double num4 = list[list.Count - 1].X - list[0].X;
			double num5 = list[list.Count - 1].Y - list[0].Y;
			if (!(Math.Sqrt(num4 * num4 + num5 * num5) <= num))
			{
				break;
			}
			list.RemoveAt(list.Count - 1);
			list2.RemoveAt(list2.Count - 1);
		}
		if (list.Count >= 3)
		{
			TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder
			{
				Target = TessellatedShapeBuilderTarget.Solid,
				Fallback = TessellatedShapeBuilderFallback.Abort,
				GraphicsStyleId = ElementId.InvalidElementId
			};
			tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
			NjZcED8RwFX(tessellatedShapeBuilder, list2, bool_0: false);
			NjZcED8RwFX(tessellatedShapeBuilder, list, bool_0: true);
			for (int j = 0; j < list.Count; j++)
			{
				int index = (j + 1) % list.Count;
				r03cEhLCAaU(tessellatedShapeBuilder, list[j], list[index], list2[index], list2[j]);
			}
			tessellatedShapeBuilder.CloseConnectedFaceSet();
			try
			{
				tessellatedShapeBuilder.Build();
			}
			catch (Exception ex)
			{
				OLAc4wLBqt7 = "Co khoi khong dung duoc tu polygon nhan dien: " + ex.Message;
				bgWcK61imwM("    [BO QUA KHOI] " + Lfjc4B5KVc7 + " - " + ex.Message);
				bgWcK61imwM("      Polygon: " + l5ZcKXcIkyW(list));
				return null;
			}
			bool flag = false;
			FreeFormElement freeFormElement = null;
			foreach (GeometryObject geometricalObject in tessellatedShapeBuilder.GetBuildResult().GetGeometricalObjects())
			{
				Solid solid = geometricalObject as Solid;
				if (!(solid == null) && !(solid.Volume <= 0.0))
				{
					FreeFormElement freeFormElement2 = FreeFormElement.Create(document_0, solid);
					freeFormElement2.Subcategory = category_0;
					k1QcE7vGrd2(document_0, freeFormElement2, familyParameter_6);
					if (freeFormElement == null)
					{
						freeFormElement = freeFormElement2;
					}
					flag = true;
				}
			}
			if (flag)
			{
				return freeFormElement;
			}
			OLAc4wLBqt7 = "Co polygon nhan dien khong dung duoc thanh khoi 3D.";
			return null;
		}
		OLAc4wLBqt7 = "Co polygon con duoi ba dinh sau khi loc dinh trung.";
		bgWcK61imwM("    [BO QUA KHOI] " + Lfjc4B5KVc7 + " - con duoi ba dinh sau khi loc.");
		return null;
	}

	private static void VOrcEJHCULd(Document document_0, Element element_0, Element element_1)
	{
		if (element_0 == null || element_1 == null)
		{
			return;
		}
		try
		{
			if (!JoinGeometryUtils.AreElementsJoined(document_0, element_0, element_1))
			{
				JoinGeometryUtils.JoinGeometry(document_0, element_0, element_1);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void NjZcED8RwFX(TessellatedShapeBuilder tessellatedShapeBuilder_0, IReadOnlyList<XYZ> ireadOnlyList_1, bool bool_0)
	{
		foreach (XYZ[] item in KOKcEbIDKRe(ireadOnlyList_1))
		{
			if (!bool_0)
			{
				d53cEwEchdu(tessellatedShapeBuilder_0, item[0], item[1], item[2]);
			}
			else
			{
				d53cEwEchdu(tessellatedShapeBuilder_0, item[0], item[2], item[1]);
			}
		}
	}

	private static IReadOnlyList<XYZ[]> KOKcEbIDKRe(IReadOnlyList<XYZ> ireadOnlyList_1)
	{
		List<XYZ[]> list = new List<XYZ[]>();
		if (ireadOnlyList_1.Count >= 3)
		{
			List<int> list2 = Enumerable.Range(0, ireadOnlyList_1.Count).ToList();
			double num = 0.0;
			for (int i = 0; i < ireadOnlyList_1.Count; i++)
			{
				XYZ xYZ = ireadOnlyList_1[i];
				XYZ xYZ2 = ireadOnlyList_1[(i + 1) % ireadOnlyList_1.Count];
				num += xYZ.X * xYZ2.Y - xYZ2.X * xYZ.Y;
			}
			if (!(num >= 0.0))
			{
				list2.Reverse();
			}
			int num2 = 0;
			bool flag;
			do
			{
				if (list2.Count <= 3 || num2++ >= ireadOnlyList_1.Count * ireadOnlyList_1.Count)
				{
					if (list2.Count != 3)
					{
						if (list2.Count > 3)
						{
							tqDcEv9bmYt(list, ireadOnlyList_1, list2, "vuot gioi han vong lap cat tai");
						}
					}
					else
					{
						list.Add(new XYZ[3]
						{
							ireadOnlyList_1[list2[0]],
							ireadOnlyList_1[list2[1]],
							ireadOnlyList_1[list2[2]]
						});
					}
					return list;
				}
				int num3 = -1;
				double num4 = double.NegativeInfinity;
				for (int j = 0; j < list2.Count; j++)
				{
					int fZmhlhXVnFX = list2[(j + list2.Count - 1) % list2.Count];
					int wWAhlwAuQBT = list2[j];
					int b14hlQkrPMV = list2[(j + 1) % list2.Count];
					double num5 = IRvcEBp6lYq(ireadOnlyList_1[fZmhlhXVnFX], ireadOnlyList_1[wWAhlwAuQBT], ireadOnlyList_1[b14hlQkrPMV]);
					if (num5 > 1E-12 && !list2.Any((int num8) => num8 != fZmhlhXVnFX && num8 != wWAhlwAuQBT && num8 != b14hlQkrPMV && tq9cEGZVlQk(ireadOnlyList_1[num8], ireadOnlyList_1[fZmhlhXVnFX], ireadOnlyList_1[wWAhlwAuQBT], ireadOnlyList_1[b14hlQkrPMV])))
					{
						double num6 = ireadOnlyList_1[fZmhlhXVnFX].DistanceTo(ireadOnlyList_1[wWAhlwAuQBT]) + ireadOnlyList_1[wWAhlwAuQBT].DistanceTo(ireadOnlyList_1[b14hlQkrPMV]) + ireadOnlyList_1[b14hlQkrPMV].DistanceTo(ireadOnlyList_1[fZmhlhXVnFX]);
						double num7 = ((num6 > 1E-12) ? (num5 / (num6 * num6)) : 0.0);
						if (!(num7 <= num4))
						{
							num4 = num7;
							num3 = j;
						}
					}
				}
				if (flag = num3 >= 0)
				{
					int index = list2[(num3 + list2.Count - 1) % list2.Count];
					int index2 = list2[num3];
					int index3 = list2[(num3 + 1) % list2.Count];
					list.Add(new XYZ[3]
					{
						ireadOnlyList_1[index],
						ireadOnlyList_1[index2],
						ireadOnlyList_1[index3]
					});
					list2.RemoveAt(num3);
				}
			}
			while (flag);
			tqDcEv9bmYt(list, ireadOnlyList_1, list2, "khong tim duoc tai de cat");
			return list;
		}
		return list;
	}

	private static void tqDcEv9bmYt(List<XYZ[]> list_0, IReadOnlyList<XYZ> ireadOnlyList_1, IReadOnlyList<int> ireadOnlyList_2, string string_4)
	{
		if (ireadOnlyList_2.Count < 3)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (int item in ireadOnlyList_2)
		{
			num += ireadOnlyList_1[item].X;
			num2 += ireadOnlyList_1[item].Y;
			num3 += ireadOnlyList_1[item].Z;
		}
		XYZ xYZ = new XYZ(num / (double)ireadOnlyList_2.Count, num2 / (double)ireadOnlyList_2.Count, num3 / (double)ireadOnlyList_2.Count);
		for (int i = 0; i < ireadOnlyList_2.Count; i++)
		{
			XYZ xYZ2 = ireadOnlyList_1[ireadOnlyList_2[i]];
			XYZ xYZ3 = ireadOnlyList_1[ireadOnlyList_2[(i + 1) % ireadOnlyList_2.Count]];
			list_0.Add(new XYZ[3] { xYZ, xYZ2, xYZ3 });
		}
		OLAc4wLBqt7 = "Co polygon mat bang phai chia tam giac bang quat trong tam (" + string_4 + ").";
		bgWcK61imwM($"    [QUAT TRONG TAM] {Lfjc4B5KVc7} - {string_4}, con {ireadOnlyList_2.Count} dinh.");
	}

	private static double IRvcEBp6lYq(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		return (xyz_1.X - xyz_0.X) * (xyz_2.Y - xyz_0.Y) - (xyz_1.Y - xyz_0.Y) * (xyz_2.X - xyz_0.X);
	}

	private static bool tq9cEGZVlQk(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = IRvcEBp6lYq(xyz_1, xyz_2, xyz_0);
		double num2 = IRvcEBp6lYq(xyz_2, xyz_3, xyz_0);
		double num3 = IRvcEBp6lYq(xyz_3, xyz_1, xyz_0);
		if (num <= 1E-12 || !(num2 > 1E-12))
		{
			return false;
		}
		return num3 > 1E-12;
	}

	private static void r03cEhLCAaU(TessellatedShapeBuilder tessellatedShapeBuilder_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = 1E-09;
		bool flag = xyz_0.DistanceTo(xyz_1) <= num;
		bool flag2 = xyz_2.DistanceTo(xyz_3) <= num;
		if (flag & flag2)
		{
			return;
		}
		if (!flag)
		{
			if (!flag2)
			{
				XYZ xYZ = (xyz_1 - xyz_0).CrossProduct(xyz_3 - xyz_0);
				double length = xYZ.GetLength();
				if (((length > num) ? (Math.Abs(xYZ.DotProduct(xyz_2 - xyz_0)) / length) : double.MaxValue) <= un5cEK1SmHx(0.05))
				{
					tessellatedShapeBuilder_0.AddFace(new TessellatedFace(new List<XYZ> { xyz_0, xyz_1, xyz_2, xyz_3 }, ElementId.InvalidElementId));
				}
				else
				{
					d53cEwEchdu(tessellatedShapeBuilder_0, xyz_0, xyz_1, xyz_2);
					d53cEwEchdu(tessellatedShapeBuilder_0, xyz_0, xyz_2, xyz_3);
				}
			}
			else
			{
				d53cEwEchdu(tessellatedShapeBuilder_0, xyz_0, xyz_1, xyz_2);
			}
		}
		else
		{
			d53cEwEchdu(tessellatedShapeBuilder_0, xyz_1, xyz_2, xyz_3);
		}
	}

	private static void d53cEwEchdu(TessellatedShapeBuilder tessellatedShapeBuilder_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = 1E-09;
		if (xyz_0.DistanceTo(xyz_1) > num && !(xyz_1.DistanceTo(xyz_2) <= num) && !(xyz_2.DistanceTo(xyz_0) <= num))
		{
			tessellatedShapeBuilder_0.AddFace(new TessellatedFace(new List<XYZ> { xyz_0, xyz_1, xyz_2 }, ElementId.InvalidElementId));
		}
	}

	private static double sgxcEQsG1f1(StairPlanPoint stairPlanPoint_0, StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1)
	{
		StairPlanPoint midPoint = stairPlanDivision_0.MidPoint;
		StairPlanPoint midPoint2 = stairPlanDivision_1.MidPoint;
		double num = midPoint2.X - midPoint.X;
		double num2 = midPoint2.Y - midPoint.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			return ((stairPlanPoint_0.X - midPoint.X) * num + (stairPlanPoint_0.Y - midPoint.Y) * num2) / num3;
		}
		return 0.5;
	}

	private static void axOcE6PIwFu(Document document_0, StairLayout stairLayout_0)
	{
		TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
		if (string.IsNullOrEmpty(twoFlightStairGeometry2.ValidationError))
		{
			if (!stairLayout_0.IsZigzag)
			{
				double double_ = un5cEK1SmHx(stairLayout_0.StairWidthMm);
				double double_2 = un5cEK1SmHx(stairLayout_0.TreadMm);
				double num = un5cEK1SmHx(stairLayout_0.ActualRiserMm);
				double double_3 = un5cEK1SmHx(stairLayout_0.WaistThicknessMm);
				double num2 = un5cEK1SmHx(stairLayout_0.MortarThicknessMm);
				double y = un5cEK1SmHx(twoFlightStairGeometry2.Flight1LengthMm);
				IReadOnlyList<int> readOnlyList = stairLayout_0.UWLTV370J76();
				new XYZ(0.0, y, 0.0);
				double double_4 = (double)twoFlightStairGeometry2.Flight1Risers * num;
				TGwcEW8pIsb(document_0, double_, double_2, num, double_3, num2, twoFlightStairGeometry2.Flight1Risers, readOnlyList[0]);
				E6ocE59bmEa(document_0, XYZ.Zero, XYZ.BasisY, double_, double_2, num, num2, readOnlyList[0], 0, bool_0: false);
				cq5cESSuKA0(document_0, twoFlightStairGeometry2.WinderSteps, double_4, num2);
				XYZ xyz_ = new XYZ(un5cEK1SmHx(twoFlightStairGeometry2.Flight2StartCenter.X), y, 0.0);
				int num3 = twoFlightStairGeometry2.Flight1Risers + stairLayout_0.WinderStepCount - 1;
				ixlcE8dAdtN(document_0, twoFlightStairGeometry2, xyz_, double_, double_2, num, double_3, num2, num3, (readOnlyList.Count <= 1) ? twoFlightStairGeometry2.Flight2Risers : readOnlyList[1]);
				E6ocE59bmEa(document_0, xyz_, XYZ.BasisX, double_, double_2, num, num2, (readOnlyList.Count <= 1) ? twoFlightStairGeometry2.Flight2Risers : readOnlyList[1], num3, bool_0: false);
			}
			else
			{
				OUVcEXlffXY(document_0, stairLayout_0, twoFlightStairGeometry2);
			}
			return;
		}
		throw new InvalidOperationException(twoFlightStairGeometry2.ValidationError);
	}

	private static void S8LcErbxt9F(Document document_0, StairLayout stairLayout_0)
	{
		ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
		if (string.IsNullOrEmpty(threeFlightWinderStairGeometry2.ValidationError))
		{
			if (stairLayout_0.IsZigzag)
			{
				Tb0cE0vJmLN(document_0, stairLayout_0, threeFlightWinderStairGeometry2);
				return;
			}
			double num = un5cEK1SmHx(stairLayout_0.StairWidthMm);
			double double_ = un5cEK1SmHx(stairLayout_0.TreadMm);
			double num2 = un5cEK1SmHx(stairLayout_0.ActualRiserMm);
			double double_2 = un5cEK1SmHx(stairLayout_0.WaistThicknessMm);
			double num3 = un5cEK1SmHx(stairLayout_0.MortarThicknessMm);
			double y = un5cEK1SmHx(threeFlightWinderStairGeometry2.Flight1LengthMm);
			double num4 = un5cEK1SmHx(threeFlightWinderStairGeometry2.Flight2LengthMm);
			IReadOnlyList<int> readOnlyList = stairLayout_0.UWLTV370J76();
			double double_3 = (double)threeFlightWinderStairGeometry2.Flight1Risers * num2;
			TGwcEW8pIsb(document_0, num, double_, num2, double_2, num3, threeFlightWinderStairGeometry2.Flight1Risers, readOnlyList[0]);
			E6ocE59bmEa(document_0, XYZ.Zero, XYZ.BasisY, num, double_, num2, num3, readOnlyList[0], 0, bool_0: false);
			cq5cESSuKA0(document_0, threeFlightWinderStairGeometry2.FirstWinderSteps, double_3, num3);
			int num5 = threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers - 1;
			XYZ xyz_ = new XYZ(num, y, 0.0);
			double double_4 = (double)(num5 + threeFlightWinderStairGeometry2.Flight2Risers) * num2;
			XYZ xyz_2 = new XYZ(num + num4, y, 0.0);
			xEfcEIDEtmM(document_0, threeFlightWinderStairGeometry2, xyz_, num, double_, num2, double_2, num3, num5, readOnlyList[1]);
			E6ocE59bmEa(document_0, xyz_, XYZ.BasisX, num, double_, num2, num3, readOnlyList[1], num5, bool_0: false);
			cq5cESSuKA0(document_0, threeFlightWinderStairGeometry2.SecondWinderSteps, double_4, num3);
			int int_ = num5 + threeFlightWinderStairGeometry2.Flight2Risers + threeFlightWinderStairGeometry2.SecondWinderRisers - 1;
			OFecEyFPU4Z(document_0, xyz_2, -XYZ.BasisY, num, double_, num2, double_2, num3, (readOnlyList.Count <= 2) ? threeFlightWinderStairGeometry2.Flight3Risers : readOnlyList[2], int_, un5cEK1SmHx(threeFlightWinderStairGeometry2.SecondConnectorBottomElevationMm) - lUmc4JN5Yn6);
			E6ocE59bmEa(document_0, xyz_2, -XYZ.BasisY, num, double_, num2, num3, (readOnlyList.Count <= 2) ? threeFlightWinderStairGeometry2.Flight3Risers : readOnlyList[2], int_, bool_0: false);
			return;
		}
		throw new InvalidOperationException(threeFlightWinderStairGeometry2.ValidationError);
	}

	private static void OUVcEXlffXY(Document document_0, StairLayout stairLayout_0, TwoFlightStairGeometry twoFlightStairGeometry_0)
	{
		double double_ = un5cEK1SmHx(stairLayout_0.StairWidthMm);
		double double_2 = un5cEK1SmHx(stairLayout_0.TreadMm);
		double num = un5cEK1SmHx(stairLayout_0.ActualRiserMm);
		double num2 = un5cEK1SmHx((stairLayout_0.ZigzagThicknessMm <= 0.0) ? 100.0 : stairLayout_0.ZigzagThicknessMm);
		double y = un5cEK1SmHx(twoFlightStairGeometry_0.Flight1LengthMm);
		IReadOnlyList<int> readOnlyList = stairLayout_0.UWLTV370J76();
		VNGcE4GIHa2(document_0, XYZ.Zero, XYZ.BasisY, double_, double_2, num, num2, twoFlightStairGeometry_0.Flight1Risers, readOnlyList[0], 0);
		iC5cE2ci5X3(document_0, twoFlightStairGeometry_0.WinderSteps, num2, num);
		XYZ xyz_ = new XYZ(un5cEK1SmHx(twoFlightStairGeometry_0.Flight2StartCenter.X), y, 0.0);
		int int_ = twoFlightStairGeometry_0.Flight1Risers + stairLayout_0.WinderStepCount - 1;
		VNGcE4GIHa2(document_0, xyz_, XYZ.BasisX, double_, double_2, num, num2, twoFlightStairGeometry_0.Flight2Risers, readOnlyList[1], int_);
	}

	private static void Tb0cE0vJmLN(Document document_0, StairLayout stairLayout_0, ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry_0)
	{
		double num = un5cEK1SmHx(stairLayout_0.StairWidthMm);
		double double_ = un5cEK1SmHx(stairLayout_0.TreadMm);
		double num2 = un5cEK1SmHx(stairLayout_0.ActualRiserMm);
		double num3 = un5cEK1SmHx((stairLayout_0.ZigzagThicknessMm <= 0.0) ? 100.0 : stairLayout_0.ZigzagThicknessMm);
		double y = un5cEK1SmHx(threeFlightWinderStairGeometry_0.Flight1LengthMm);
		double num4 = un5cEK1SmHx(threeFlightWinderStairGeometry_0.Flight2LengthMm);
		IReadOnlyList<int> readOnlyList = stairLayout_0.UWLTV370J76();
		VNGcE4GIHa2(document_0, XYZ.Zero, XYZ.BasisY, num, double_, num2, num3, threeFlightWinderStairGeometry_0.Flight1Risers, readOnlyList[0], 0);
		iC5cE2ci5X3(document_0, threeFlightWinderStairGeometry_0.FirstWinderSteps, num3, num2);
		int num5 = threeFlightWinderStairGeometry_0.Flight1Risers + threeFlightWinderStairGeometry_0.FirstWinderRisers - 1;
		XYZ xyz_ = new XYZ(num, y, 0.0);
		VNGcE4GIHa2(document_0, xyz_, XYZ.BasisX, num, double_, num2, num3, threeFlightWinderStairGeometry_0.Flight2Risers, readOnlyList[1], num5);
		iC5cE2ci5X3(document_0, threeFlightWinderStairGeometry_0.SecondWinderSteps, num3, num2);
		int int_ = num5 + threeFlightWinderStairGeometry_0.Flight2Risers + threeFlightWinderStairGeometry_0.SecondWinderRisers - 1;
		XYZ xyz_2 = new XYZ(num + num4, y, 0.0);
		VNGcE4GIHa2(document_0, xyz_2, -XYZ.BasisY, num, double_, num2, num3, threeFlightWinderStairGeometry_0.Flight3Risers, readOnlyList[2], int_);
	}

	private static void iC5cE2ci5X3(Document document_0, IReadOnlyList<StairStepGeometry> ireadOnlyList_1, double double_3, double double_4)
	{
		if (ireadOnlyList_1 == null || ireadOnlyList_1.Count == 0)
		{
			return;
		}
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab");
		for (int i = 0; i < ireadOnlyList_1.Count; i++)
		{
			StairStepGeometry stairStepGeometry = ireadOnlyList_1[i];
			double num = un5cEK1SmHx(stairStepGeometry.TopElevationMm) - lUmc4JN5Yn6;
			double double_5 = num - double_3;
			List<XYZ> list = new List<XYZ>(stairStepGeometry.PlanPolygon.Count);
			foreach (StairPoint3 item in stairStepGeometry.PlanPolygon)
			{
				list.Add(new XYZ(un5cEK1SmHx(item.X), un5cEK1SmHx(item.Y), num));
			}
			try
			{
				SC4cE1t4dQQ(document_0, list, double_5, double_3, category_, QKDc4c7PlM1);
			}
			catch (Exception ex)
			{
				bgWcK61imwM($"[CreateZigzagWinderSolids] Loi tao mat bac quat {i + 1}: {ex.Message}");
			}
			if (!(lUmc4JN5Yn6 <= 0.0))
			{
				try
				{
					SC4cE1t4dQQ(document_0, list, num, lUmc4JN5Yn6, XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish"), FGlc4ZCEqqd);
				}
				catch (Exception ex2)
				{
					bgWcK61imwM($"[CreateZigzagWinderSolids] Loi tao gach lat mat bac quat {i + 1}: {ex2.Message}");
				}
			}
			if (i <= 0)
			{
				continue;
			}
			StairStepGeometry stairStepGeometry2 = ireadOnlyList_1[i - 1];
			double num2 = un5cEK1SmHx(stairStepGeometry2.TopElevationMm) - lUmc4JN5Yn6 - double_3;
			double num3 = num - num2;
			if (!(num3 > un5cEK1SmHx(1.0)) || list.Count < 2)
			{
				continue;
			}
			XYZ xYZ = list[0];
			XYZ xYZ2 = list[1];
			XYZ xYZ3 = xYZ2 - xYZ;
			if (!(xYZ3.GetLength() > un5cEK1SmHx(10.0)))
			{
				continue;
			}
			XYZ xYZ4 = xYZ3.Normalize();
			XYZ xYZ5 = new XYZ(0.0 - xYZ4.Y, xYZ4.X, 0.0).Normalize();
			XYZ xYZ6 = xYZ5 * double_3;
			List<XYZ> ireadOnlyList_2 = new List<XYZ>
			{
				xYZ,
				xYZ2,
				xYZ2 + xYZ6,
				xYZ + xYZ6
			};
			try
			{
				SC4cE1t4dQQ(document_0, ireadOnlyList_2, num2, num3, category_, QKDc4c7PlM1);
			}
			catch
			{
			}
			if (!(qF3c4DoBWCE > 0.0))
			{
				continue;
			}
			XYZ xYZ7 = -xYZ5 * qF3c4DoBWCE;
			List<XYZ> ireadOnlyList_3 = new List<XYZ>
			{
				xYZ,
				xYZ2,
				xYZ2 + xYZ7,
				xYZ + xYZ7
			};
			double num4 = un5cEK1SmHx(stairStepGeometry2.TopElevationMm) - lUmc4JN5Yn6;
			double num5 = num - num4;
			if (num5 > un5cEK1SmHx(1.0))
			{
				try
				{
					SC4cE1t4dQQ(document_0, ireadOnlyList_3, num4, num5, XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish"), jm0c4PAcsdY);
				}
				catch
				{
				}
			}
		}
	}

	private static void l00cEfENcSd(Document document_0, StairLayout stairLayout_0)
	{
		ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
		if (string.IsNullOrEmpty(threeFlightStairGeometry2.ValidationError))
		{
			double num = un5cEK1SmHx(stairLayout_0.StairWidthMm);
			double double_ = un5cEK1SmHx(stairLayout_0.TreadMm);
			double num2 = un5cEK1SmHx(stairLayout_0.ActualRiserMm);
			double double_2 = un5cEK1SmHx(stairLayout_0.IsZigzag ? stairLayout_0.ZigzagThicknessMm : stairLayout_0.WaistThicknessMm);
			double double_3 = un5cEK1SmHx(stairLayout_0.MortarThicknessMm);
			double num3 = un5cEK1SmHx(threeFlightStairGeometry2.LandingSizeMm);
			double y = un5cEK1SmHx(threeFlightStairGeometry2.Flight1LengthMm);
			double num4 = un5cEK1SmHx(threeFlightStairGeometry2.Flight2LengthMm);
			IReadOnlyList<int> readOnlyList = stairLayout_0.UWLTV370J76();
			qUtcEEkx3kd(document_0, XYZ.Zero, XYZ.BasisY, num, double_, num2, double_2, double_3, threeFlightStairGeometry2.Flight1Risers, readOnlyList[0], 0, bool_0: false, bool_1: true, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
			NBecEtYkFyl(document_0, new XYZ(0.0, y, 0.0), XYZ.BasisY, num3, num, (double)threeFlightStairGeometry2.Flight1Risers * num2, double_2, double_3);
			XYZ xyz_ = new XYZ(num3, y, 0.0);
			qUtcEEkx3kd(document_0, xyz_, XYZ.BasisX, num, double_, num2, double_2, double_3, threeFlightStairGeometry2.Flight2Risers, readOnlyList[1], threeFlightStairGeometry2.Flight1Risers, bool_0: true, bool_1: true, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
			NBecEtYkFyl(document_0, new XYZ(num3 + num4, y, 0.0), XYZ.BasisX, num, num3, (double)(threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers) * num2, double_2, double_3);
			XYZ xyz_2 = new XYZ(num3 + num4 + num3 - num, y, 0.0);
			qUtcEEkx3kd(document_0, xyz_2, -XYZ.BasisY, num, double_, num2, double_2, double_3, threeFlightStairGeometry2.Flight3Risers, readOnlyList[2], threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers, bool_0: true, bool_1: false, stairLayout_0.IsZigzag, un5cEK1SmHx(stairLayout_0.ZigzagThicknessMm));
			return;
		}
		throw new InvalidOperationException(threeFlightStairGeometry2.ValidationError);
	}

	private static void xEfcEIDEtmM(Document document_0, ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry_0, XYZ xyz_0, double double_3, double double_4, double double_5, double double_6, double double_7, int int_0, int int_1)
	{
		double num = (double)int_0 * double_5 - lUmc4JN5Yn6;
		double num2 = un5cEK1SmHx(threeFlightWinderStairGeometry_0.Flight2LengthMm);
		double num3 = num + (double)int_1 * double_5;
		double num4 = num + (double)threeFlightWinderStairGeometry_0.Flight2Risers * double_5;
		double num5 = double_5 / double_4;
		double num6 = Math.Sqrt(1.0 + num5 * num5);
		double num7 = double_6 * num6;
		double num8 = double_7 * num6;
		double num9 = un5cEK1SmHx(threeFlightWinderStairGeometry_0.FirstConnectorBoundary[1].X - threeFlightWinderStairGeometry_0.FirstConnectorBoundary[0].X);
		double num10 = un5cEK1SmHx(threeFlightWinderStairGeometry_0.FirstConnectorBottomElevationMm) - lUmc4JN5Yn6;
		double num11 = num - num8 - num7;
		double num12 = num3 - num8 - num7;
		double num13 = num4 - double_7 - double_6;
		double num14 = Math.Max(un5cEK1SmHx(1.0), (num13 - num12) / num5);
		double num15 = num11 + num9 * num5;
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisY, xyz_0));
		XYZ xYZ = xyz_0 + XYZ.BasisZ * (num - num8);
		XYZ xYZ2 = xyz_0 + XYZ.BasisX * num2 + XYZ.BasisZ * (num3 - num8);
		XYZ xYZ3 = xyz_0 + XYZ.BasisX * num2 + XYZ.BasisZ * (num4 - double_7);
		XYZ xYZ4 = xyz_0 + XYZ.BasisX * (num2 + double_3) + XYZ.BasisZ * (num4 - double_7);
		XYZ xYZ5 = xyz_0 + XYZ.BasisX * (num2 + double_3) + XYZ.BasisZ * num13;
		XYZ xYZ6 = xyz_0 + XYZ.BasisX * (num2 + num14) + XYZ.BasisZ * num13;
		XYZ xYZ7 = xyz_0 + XYZ.BasisX * num9 + XYZ.BasisZ * num15;
		XYZ xYZ8 = xyz_0 + XYZ.BasisX * num9 + XYZ.BasisZ * num10;
		XYZ xYZ9 = xyz_0 + XYZ.BasisZ * num10;
		pK8cEFpYm4w(document_0, sketchPlane_, new XYZ[9] { xYZ, xYZ2, xYZ3, xYZ4, xYZ5, xYZ6, xYZ7, xYZ8, xYZ9 }, double_3, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
	}

	private static void OFecEyFPU4Z(Document document_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, double double_6, double double_7, int int_0, int int_1, double double_8)
	{
		double num = (double)int_1 * double_5 - lUmc4JN5Yn6;
		double num2 = (double)int_0 * double_4;
		double num3 = num + (double)int_0 * double_5;
		double num4 = double_5 / double_4;
		double num5 = Math.Sqrt(1.0 + num4 * num4);
		double num6 = double_6 * num5;
		double num7 = double_7 * num5;
		XYZ normal = k5PcEA9JPFp(xyz_1);
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(normal, xyz_0));
		XYZ xYZ = xyz_0 + XYZ.BasisZ * (num - num7);
		XYZ xYZ2 = xyz_0 + xyz_1 * num2 + XYZ.BasisZ * (num3 - num7);
		XYZ xYZ3 = xYZ2 - XYZ.BasisZ * num6;
		XYZ xYZ4 = xyz_0 + xyz_1 * double_6 + XYZ.BasisZ * (num - num7 - num6 + double_6 * num4);
		XYZ xYZ5 = xyz_0 + xyz_1 * double_6 + XYZ.BasisZ * double_8;
		XYZ xYZ6 = xyz_0 + XYZ.BasisZ * double_8;
		pK8cEFpYm4w(document_0, sketchPlane_, new XYZ[6] { xYZ, xYZ2, xYZ3, xYZ4, xYZ5, xYZ6 }, double_3, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
	}

	private static void cq5cESSuKA0(Document document_0, IReadOnlyList<StairStepGeometry> ireadOnlyList_1, double double_3, double double_4)
	{
		if (ireadOnlyList_1 == null || ireadOnlyList_1.Count == 0)
		{
			return;
		}
		double num = double_3 - lUmc4JN5Yn6;
		for (int i = 0; i < ireadOnlyList_1.Count; i++)
		{
			StairStepGeometry stairStepGeometry = ireadOnlyList_1[i];
			List<XYZ> list = new List<XYZ>(stairStepGeometry.PlanPolygon.Count);
			foreach (StairPoint3 item in stairStepGeometry.PlanPolygon)
			{
				list.Add(new XYZ(un5cEK1SmHx(item.X), un5cEK1SmHx(item.Y), num));
			}
			double num2 = un5cEK1SmHx(stairStepGeometry.TopElevationMm) - lUmc4JN5Yn6;
			if (!(double_4 <= 0.0))
			{
				SC4cE1t4dQQ(document_0, list, num - double_4, double_4, XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding"), M7sc4TYsIGA);
			}
			if (i > 0)
			{
				SC4cE1t4dQQ(document_0, list, num, Math.Max(un5cEK1SmHx(1.0), num2 - num), XwAcEpS0WEp(document_0, "HT_Stair_StepTopping"), Yvrc43EH1Mp);
			}
			if (!(lUmc4JN5Yn6 <= 0.0))
			{
				SC4cE1t4dQQ(document_0, list, num2, lUmc4JN5Yn6, XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish"), FGlc4ZCEqqd);
			}
		}
	}

	private static void TGwcEW8pIsb(Document document_0, double double_3, double double_4, double double_5, double double_6, double double_7, int int_0, int int_1)
	{
		double num = (double)int_1 * double_4;
		double num2 = (double)int_1 * double_5 - lUmc4JN5Yn6;
		double num3 = (double)int_0 * double_5 - lUmc4JN5Yn6;
		double num4 = double_5 / double_4;
		double num5 = Math.Sqrt(1.0 + num4 * num4);
		double num6 = double_6 * num5;
		double num7 = double_7 * num5;
		double num8 = num2 - num7 - num6;
		double num9 = num3 - double_7 - double_6;
		double num10 = Math.Max(un5cEK1SmHx(1.0), (num9 - num8) / num4);
		XYZ zero = XYZ.Zero;
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisX, zero));
		XYZ[] ireadOnlyList_ = new XYZ[7]
		{
			zero + XYZ.BasisZ * (0.0 - num7),
			zero + XYZ.BasisY * num + XYZ.BasisZ * (num2 - num7),
			zero + XYZ.BasisY * num + XYZ.BasisZ * (num3 - double_7),
			zero + XYZ.BasisY * (num + double_3) + XYZ.BasisZ * (num3 - double_7),
			zero + XYZ.BasisY * (num + double_3) + XYZ.BasisZ * (num3 - double_7 - double_6),
			zero + XYZ.BasisY * (num + num10) + XYZ.BasisZ * num9,
			zero + XYZ.BasisZ * (0.0 - num7 - num6)
		};
		pK8cEFpYm4w(document_0, sketchPlane_, ireadOnlyList_, double_3, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
	}

	private static void ixlcE8dAdtN(Document document_0, TwoFlightStairGeometry twoFlightStairGeometry_0, XYZ xyz_0, double double_3, double double_4, double double_5, double double_6, double double_7, int int_0, int int_1)
	{
		double num = (double)int_0 * double_5 - lUmc4JN5Yn6;
		double num2 = (double)Math.Max(1, int_1) * double_4;
		double num3 = num + (double)Math.Max(1, int_1) * double_5;
		double num4 = double_5 / double_4;
		double num5 = Math.Sqrt(1.0 + num4 * num4);
		double num6 = double_6 * num5;
		double num7 = double_7 * num5;
		double num8 = un5cEK1SmHx(twoFlightStairGeometry_0.Flight2ConcreteOffsetMm);
		double num9 = un5cEK1SmHx(twoFlightStairGeometry_0.VerticalConnectorBottomElevationMm) - lUmc4JN5Yn6;
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisY, xyz_0));
		XYZ xYZ = xyz_0 + XYZ.BasisZ * (num - num7);
		XYZ xYZ2 = xyz_0 + XYZ.BasisX * num2 + XYZ.BasisZ * (num3 - num7);
		XYZ xYZ3 = xYZ2 - XYZ.BasisZ * num6;
		XYZ xYZ4 = xyz_0 + XYZ.BasisX * num8 + XYZ.BasisZ * (num - num7 - num6 + num8 * num4);
		XYZ xYZ5 = xyz_0 + XYZ.BasisX * num8 + XYZ.BasisZ * num9;
		XYZ xYZ6 = xyz_0 + XYZ.BasisZ * num9;
		pK8cEFpYm4w(document_0, sketchPlane_, new XYZ[6] { xYZ, xYZ2, xYZ3, xYZ4, xYZ5, xYZ6 }, double_3, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
	}

	private static void E6ocE59bmEa(Document document_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, double double_6, int int_0, int int_1, bool bool_0)
	{
		XYZ normal = k5PcEA9JPFp(xyz_1);
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(normal, xyz_0));
		double num = (double)int_1 * double_5;
		double num2 = num - lUmc4JN5Yn6;
		double num3 = num2 + (double)int_0 * double_5;
		double num4 = Math.Sqrt(1.0 + Math.Pow(double_5 / double_4, 2.0));
		double num5 = double_6 * num4;
		XYZ xYZ = xyz_0 + XYZ.BasisZ * (num2 - num5);
		XYZ xYZ2 = xyz_0 + xyz_1 * ((double)int_0 * double_4) + XYZ.BasisZ * (num3 - (bool_0 ? double_6 : num5));
		if (double_6 > 0.0)
		{
			XYZ xYZ3 = xyz_0 + XYZ.BasisZ * num2;
			XYZ xYZ4 = xyz_0 + xyz_1 * ((double)int_0 * double_4) + XYZ.BasisZ * num3;
			pK8cEFpYm4w(document_0, sketchPlane_, new XYZ[4] { xYZ3, xYZ4, xYZ2, xYZ }, double_3, XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding"), M7sc4TYsIGA);
		}
		NoIcEkXabZ8(document_0, sketchPlane_, xyz_0, xyz_1, double_3, double_4, double_5, int_0, num2, num, double_5 / double_4);
	}

	private static bool jetcEuMp0ZF(Document document_0, IReadOnlyList<XYZ> ireadOnlyList_1, double double_3, double double_4, Category category_0, FamilyParameter familyParameter_6)
	{
		try
		{
			SC4cE1t4dQQ(document_0, ireadOnlyList_1, double_3, double_4, category_0, familyParameter_6);
			return true;
		}
		catch (Exception ex)
		{
			OLAc4wLBqt7 = "Co lop khong dung duoc tu bien cong: " + ex.Message;
			bgWcK61imwM("    [BO QUA LOP] " + Lfjc4B5KVc7 + " - " + ex.Message);
			bgWcK61imwM("      Bien: " + l5ZcKXcIkyW(ireadOnlyList_1));
			return false;
		}
	}

	private static void SC4cE1t4dQQ(Document document_0, IReadOnlyList<XYZ> ireadOnlyList_1, double double_3, double double_4, Category category_0, FamilyParameter familyParameter_6)
	{
		double shortCurveTolerance = document_0.Application.ShortCurveTolerance;
		List<XYZ> list = new List<XYZ>(ireadOnlyList_1.Count);
		foreach (XYZ item in ireadOnlyList_1)
		{
			XYZ xYZ = new XYZ(item.X, item.Y, double_3);
			if (list.Count == 0 || list[list.Count - 1].DistanceTo(xYZ) > shortCurveTolerance)
			{
				list.Add(xYZ);
			}
		}
		if (list.Count > 1 && list[0].DistanceTo(list[list.Count - 1]) <= shortCurveTolerance)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			double num = 0.0;
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ2 = list[i];
				XYZ xYZ3 = list[(i + 1) % list.Count];
				num += xYZ2.X * xYZ3.Y - xYZ3.X * xYZ2.Y;
			}
			if (Math.Abs(num) * 0.5 >= shortCurveTolerance * shortCurveTolerance)
			{
				SketchPlane sketchPlane = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.BasisZ * double_3));
				CurveArray curveArray = new CurveArray();
				for (int j = 0; j < list.Count; j++)
				{
					XYZ xYZ4 = list[j];
					XYZ xYZ5 = list[(j + 1) % list.Count];
					if (xYZ4.DistanceTo(xYZ5) > shortCurveTolerance)
					{
						curveArray.Append(Line.CreateBound(xYZ4, xYZ5));
						continue;
					}
					throw new InvalidOperationException("Bien extrusion con canh ngan hon ShortCurveTolerance cua Revit.");
				}
				CurveArrArray curveArrArray = new CurveArrArray();
				curveArrArray.Append(curveArray);
				otTc4GlJrhB = list;
				Extrusion extrusion = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray, sketchPlane, double_4);
				extrusion.Subcategory = category_0;
				k1QcE7vGrd2(document_0, extrusion, familyParameter_6);
				return;
			}
			throw new InvalidOperationException("Bien extrusion bi suy bien (dien tich bang 0 / cac diem thang hang).");
		}
		throw new InvalidOperationException("Bien extrusion co it hon ba diem hop le sau khi loai diem trung.");
	}

	private static void k1QcE7vGrd2(Document document_0, Element element_0, FamilyParameter familyParameter_6)
	{
		if (familyParameter_6 == null)
		{
			return;
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
		if (parameter == null || parameter.IsReadOnly)
		{
			return;
		}
		try
		{
			document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter, familyParameter_6);
		}
		catch
		{
		}
	}

	private static void hQPcEO58bUm(Document document_0, StairLayout stairLayout_0)
	{
		document_0.Regenerate();
		LogicalOrFilter filter = new LogicalOrFilter(new ElementClassFilter(typeof(Extrusion)), new ElementClassFilter(typeof(FreeFormElement)));
		List<GenericForm> ienumerable_ = (from GenericForm form in new FilteredElementCollector(document_0).WherePasses(filter)
			where form.Subcategory != null
			select form).ToList();
		StairImportedPlan q4DhlXKRtFe = stairLayout_0.ImportedPlan;
		if (q4DhlXKRtFe == null || !Enumerable.Range(0, q4DhlXKRtFe.IntervalCount).Any((int interval) => xm1cKkxR39w(q4DhlXKRtFe, interval)))
		{
			nyvcEquMWyB(document_0, stairLayout_0, ienumerable_, "HT_Stair_ConcreteSlab", bool_0: true);
		}
		else
		{
			bgWcK61imwM("    Bo qua buoc gop: thang co ve cong.");
		}
	}

	private static void nyvcEquMWyB(Document document_0, StairLayout stairLayout_0, IEnumerable<GenericForm> ienumerable_0, string string_4, bool bool_0)
	{
		List<CombinableElement> list = ienumerable_0.Where((GenericForm form) => string.Equals(form.Subcategory.Name, string_4, StringComparison.OrdinalIgnoreCase)).Cast<CombinableElement>().ToList();
		if (list.Count <= 1)
		{
			return;
		}
		double double_ = Math.Max(un5cEK1SmHx(2.0), document_0.Application.ShortCurveTolerance * 2.0);
		if (VaVcEgxwa1Z(list, double_))
		{
			CombinableElementArray combinableElementArray = new CombinableElementArray();
			foreach (CombinableElement item in list)
			{
				combinableElementArray.Append(item);
			}
			try
			{
				document_0.CombineElements(combinableElementArray);
				document_0.Regenerate();
				return;
			}
			catch (Exception ex)
			{
				if (bool_0)
				{
					throw new InvalidOperationException("Khong the combine cac khoi BTCT cua " + u51cK8Q4SKK(stairLayout_0) + ": " + ex.Message, ex);
				}
				return;
			}
		}
		if (bool_0)
		{
			throw new InvalidOperationException("Ban BTCT cua " + u51cK8Q4SKK(stairLayout_0) + " chua lien tuc tai nut ve xien - chieu nghi.");
		}
		bgWcK61imwM("    Bo qua buoc gop: ban BTCT khong lien tuc (co ve cong).");
	}

	private static bool VaVcEgxwa1Z(IReadOnlyList<CombinableElement> ireadOnlyList_1, double double_3)
	{
		List<BoundingBoxXYZ> list = new List<BoundingBoxXYZ>(ireadOnlyList_1.Count);
		foreach (CombinableElement item in ireadOnlyList_1)
		{
			list.Add(((Element)item).get_BoundingBox((View)null));
		}
		if (!list.Any((BoundingBoxXYZ box) => box == null))
		{
			bool[] array = new bool[ireadOnlyList_1.Count];
			Queue<int> queue = new Queue<int>();
			array[0] = true;
			queue.Enqueue(0);
			while (queue.Count > 0)
			{
				int index = queue.Dequeue();
				for (int num = 0; num < ireadOnlyList_1.Count; num++)
				{
					if (!array[num] && AYqcEakl5v7(list[index], list[num], double_3))
					{
						array[num] = true;
						queue.Enqueue(num);
					}
				}
			}
			return array.All((bool value) => value);
		}
		return false;
	}

	private static bool AYqcEakl5v7(BoundingBoxXYZ boundingBoxXYZ_0, BoundingBoxXYZ boundingBoxXYZ_1, double double_3)
	{
		if (boundingBoxXYZ_0.Min.X > boundingBoxXYZ_1.Max.X + double_3 || !(boundingBoxXYZ_0.Max.X + double_3 >= boundingBoxXYZ_1.Min.X) || !(boundingBoxXYZ_0.Min.Y <= boundingBoxXYZ_1.Max.Y + double_3) || !(boundingBoxXYZ_0.Max.Y + double_3 >= boundingBoxXYZ_1.Min.Y) || !(boundingBoxXYZ_0.Min.Z <= boundingBoxXYZ_1.Max.Z + double_3))
		{
			return false;
		}
		return boundingBoxXYZ_0.Max.Z + double_3 >= boundingBoxXYZ_1.Min.Z;
	}

	private static double un5cEK1SmHx(double double_3)
	{
		return UnitUtils.ConvertToInternalUnits(double_3, UnitTypeId.Millimeters);
	}

	private static void qUtcEEkx3kd(Document document_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, double double_6, double double_7, int int_0, int int_1, int int_2, bool bool_0 = false, bool bool_1 = false, bool bool_2 = false, double double_8 = 0.0)
	{
		if (bool_2)
		{
			double double_9 = ((double_8 <= 0.0001) ? double_6 : double_8);
			VNGcE4GIHa2(document_0, xyz_0, xyz_1, double_3, double_4, double_5, double_9, int_0, int_1, int_2, bool_0, bool_1);
			return;
		}
		XYZ normal = k5PcEA9JPFp(xyz_1);
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(normal, xyz_0));
		double num = (double)int_2 * double_5;
		double num2 = num - lUmc4JN5Yn6;
		double num3 = num2 + (double)int_0 * double_5;
		double num4 = num2 + (double)int_1 * double_5;
		double num5 = (double)int_1 * double_4;
		double num6 = Math.Sqrt(1.0 + Math.Pow(double_5 / double_4, 2.0));
		double num7 = double_6 * num6;
		double num8 = double_7 * num6;
		double num9 = double_5 / double_4;
		double num10 = ((num9 <= 1E-09) ? 0.0 : Math.Max(0.0, (num8 - double_7) / num9));
		double num11 = ((num9 <= 1E-09) ? 0.0 : Math.Max(0.0, (num8 + num7 - double_7 - double_6) / num9));
		double shortCurveTolerance = document_0.Application.ShortCurveTolerance;
		XYZ xYZ = xyz_0 + XYZ.BasisZ * (num2 - num8);
		XYZ xYZ2 = xyz_0 + xyz_1 * num5 + XYZ.BasisZ * (num4 - num8);
		XYZ xYZ3 = xYZ2 - XYZ.BasisZ * num7;
		XYZ item = xYZ - XYZ.BasisZ * num7;
		List<XYZ> list = new List<XYZ>();
		if (!bool_0)
		{
			list.Add(xYZ);
		}
		else
		{
			list.Add(xyz_0 + XYZ.BasisZ * (num2 - double_7));
			if (num10 > shortCurveTolerance)
			{
				list.Add(xyz_0 + xyz_1 * num10 + XYZ.BasisZ * (num2 - double_7));
			}
		}
		if (!bool_1)
		{
			list.Add(xYZ2);
			list.Add(xYZ3);
		}
		else
		{
			list.Add(xYZ2);
			XYZ item2 = xyz_0 + xyz_1 * num5 + XYZ.BasisZ * (num3 - double_7);
			double num12 = num3 - double_7 - double_6;
			double num13 = Math.Max(un5cEK1SmHx(1.0), (num12 - xYZ3.Z) / num9);
			XYZ item3 = xyz_0 + xyz_1 * (num5 + num13) + XYZ.BasisZ * (num3 - double_7);
			XYZ item4 = xyz_0 + xyz_1 * (num5 + num13) + XYZ.BasisZ * num12;
			list.Add(item2);
			list.Add(item3);
			list.Add(item4);
		}
		if (!bool_0)
		{
			list.Add(item);
		}
		else
		{
			if (num11 > shortCurveTolerance)
			{
				list.Add(xyz_0 + xyz_1 * num11 + XYZ.BasisZ * (num2 - double_7 - double_6));
			}
			list.Add(xyz_0 + XYZ.BasisZ * (num2 - double_7 - double_6));
		}
		pK8cEFpYm4w(document_0, sketchPlane_, list.ToArray(), double_3, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
		if (double_7 > 0.0)
		{
			XYZ xYZ4 = xyz_0 + XYZ.BasisZ * num2;
			XYZ xYZ5 = xyz_0 + xyz_1 * num5 + XYZ.BasisZ * num4;
			pK8cEFpYm4w(document_0, sketchPlane_, new XYZ[4] { xYZ4, xYZ5, xYZ2, xYZ }, double_3, XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding"), M7sc4TYsIGA);
		}
		NoIcEkXabZ8(document_0, sketchPlane_, xyz_0, xyz_1, double_3, double_4, double_5, int_1, num2, num, num9);
	}

	private static void VNGcE4GIHa2(Document document_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, double double_6, int int_0, int int_1, int int_2, bool bool_0 = false, bool bool_1 = false)
	{
		XYZ normal = k5PcEA9JPFp(xyz_1);
		SketchPlane sketchPlane_ = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(normal, xyz_0));
		double num = (double)int_2 * double_5;
		double num2 = num - lUmc4JN5Yn6;
		double num3 = num2 + (double)int_0 * double_5;
		double num4 = num2 + (double)int_1 * double_5;
		List<XYZ> list = new List<XYZ>();
		XYZ item = xyz_0 + XYZ.BasisZ * num2;
		list.Add(item);
		for (int i = 0; i < int_1; i++)
		{
			item = xyz_0 + xyz_1 * ((double)i * double_4) + XYZ.BasisZ * (num2 + (double)(i + 1) * double_5);
			list.Add(item);
			item = xyz_0 + xyz_1 * ((double)(i + 1) * double_4) + XYZ.BasisZ * (num2 + (double)(i + 1) * double_5);
			list.Add(item);
		}
		if (int_0 > int_1)
		{
			item = xyz_0 + xyz_1 * ((double)int_1 * double_4) + XYZ.BasisZ * num3;
			list.Add(item);
			if (bool_1)
			{
				item = xyz_0 + xyz_1 * ((double)int_1 * double_4 + double_6) + XYZ.BasisZ * num3;
				list.Add(item);
				item = xyz_0 + xyz_1 * ((double)int_1 * double_4 + double_6) + XYZ.BasisZ * (num3 - double_6);
				list.Add(item);
			}
			else
			{
				item = xyz_0 + xyz_1 * ((double)int_1 * double_4 + double_6) + XYZ.BasisZ * (num3 - double_6);
				list.Add(item);
			}
			item = xyz_0 + xyz_1 * ((double)int_1 * double_4 + double_6) + XYZ.BasisZ * (num4 - double_6);
			list.Add(item);
		}
		else
		{
			item = xyz_0 + xyz_1 * ((double)int_1 * double_4) + XYZ.BasisZ * (num4 - double_6);
			list.Add(item);
		}
		for (int num5 = int_1 - 1; num5 >= 1; num5--)
		{
			item = xyz_0 + xyz_1 * ((double)num5 * double_4 + double_6) + XYZ.BasisZ * (num2 + (double)(num5 + 1) * double_5 - double_6);
			list.Add(item);
			item = xyz_0 + xyz_1 * ((double)num5 * double_4 + double_6) + XYZ.BasisZ * (num2 + (double)num5 * double_5 - double_6);
			list.Add(item);
		}
		item = xyz_0 + xyz_1 * double_6 + XYZ.BasisZ * (num2 + double_5 - double_6);
		list.Add(item);
		item = xyz_0 + xyz_1 * double_6 + XYZ.BasisZ * (num2 - double_6);
		list.Add(item);
		item = xyz_0 + XYZ.BasisZ * (num2 - double_6);
		list.Add(item);
		pK8cEFpYm4w(document_0, sketchPlane_, list.ToArray(), double_3, XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab"), QKDc4c7PlM1);
		if (!(lUmc4JN5Yn6 <= 0.0) || qF3c4DoBWCE > 0.0)
		{
			BKXcEoZtV6Y(document_0, sketchPlane_, xyz_0, xyz_1, double_3, double_4, double_5, int_1, num2, num);
		}
	}

	private static void BKXcEoZtV6Y(Document document_0, SketchPlane sketchPlane_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, int int_0, double double_6, double double_7)
	{
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish");
		Category category_2 = XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish");
		for (int i = 1; i <= int_0; i++)
		{
			if (!(qF3c4DoBWCE <= 0.0))
			{
				double num = double_6 + (double)(i - 1) * double_5;
				double num2 = double_6 + (double)i * double_5;
				double num3 = (double)(i - 1) * double_4;
				XYZ xYZ = xyz_0 + xyz_1 * (num3 - qF3c4DoBWCE) + XYZ.BasisZ * num;
				XYZ xYZ2 = xyz_0 + xyz_1 * num3 + XYZ.BasisZ * num;
				XYZ xYZ3 = xyz_0 + xyz_1 * num3 + XYZ.BasisZ * num2;
				XYZ xYZ4 = xyz_0 + xyz_1 * (num3 - qF3c4DoBWCE) + XYZ.BasisZ * num2;
				pK8cEFpYm4w(document_0, sketchPlane_0, new XYZ[4] { xYZ, xYZ2, xYZ3, xYZ4 }, double_3, category_2, jm0c4PAcsdY);
			}
			if (!(lUmc4JN5Yn6 <= 0.0))
			{
				double num4 = double_6 + (double)i * double_5;
				double num5 = double_7 + (double)i * double_5;
				double num6 = (double)(i - 1) * double_4 - piKc4bZJGE2;
				XYZ xYZ5 = xyz_0 + xyz_1 * num6 + XYZ.BasisZ * num4;
				XYZ xYZ6 = xyz_0 + xyz_1 * ((double)i * double_4) + XYZ.BasisZ * num4;
				XYZ xYZ7 = xyz_0 + xyz_1 * ((double)i * double_4) + XYZ.BasisZ * num5;
				XYZ xYZ8 = xyz_0 + xyz_1 * num6 + XYZ.BasisZ * num5;
				pK8cEFpYm4w(document_0, sketchPlane_0, new XYZ[4] { xYZ5, xYZ6, xYZ7, xYZ8 }, double_3, category_, FGlc4ZCEqqd);
			}
		}
	}

	private static void NoIcEkXabZ8(Document document_0, SketchPlane sketchPlane_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, int int_0, double double_6, double double_7, double double_8)
	{
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_StepTopping");
		Category category_2 = XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish");
		Category category_3 = XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish");
		for (int i = 1; i <= int_0; i++)
		{
			double num = (double)(i - 1) * double_4 + qF3c4DoBWCE;
			double num2 = double_6 + (double)(i - 1) * double_5 + qF3c4DoBWCE * double_8;
			XYZ xYZ = xyz_0 + xyz_1 * num + XYZ.BasisZ * num2;
			XYZ xYZ2 = xyz_0 + xyz_1 * num + XYZ.BasisZ * (double_6 + (double)i * double_5);
			XYZ xYZ3 = xyz_0 + xyz_1 * ((double)i * double_4) + XYZ.BasisZ * (double_6 + (double)i * double_5);
			pK8cEFpYm4w(document_0, sketchPlane_0, new XYZ[3] { xYZ, xYZ2, xYZ3 }, double_3, category_, Yvrc43EH1Mp);
			if (!(qF3c4DoBWCE <= 0.0))
			{
				double num3 = double_6 + (double)(i - 1) * double_5;
				double num4 = double_6 + (double)i * double_5;
				XYZ xYZ4 = xyz_0 + xyz_1 * ((double)(i - 1) * double_4) + XYZ.BasisZ * num3;
				XYZ xYZ5 = xyz_0 + xyz_1 * num + XYZ.BasisZ * num3;
				XYZ xYZ6 = xyz_0 + xyz_1 * num + XYZ.BasisZ * num4;
				XYZ xYZ7 = xyz_0 + xyz_1 * ((double)(i - 1) * double_4) + XYZ.BasisZ * num4;
				pK8cEFpYm4w(document_0, sketchPlane_0, new XYZ[4] { xYZ4, xYZ5, xYZ6, xYZ7 }, double_3, category_3, jm0c4PAcsdY);
			}
			if (!(lUmc4JN5Yn6 <= 0.0))
			{
				double num5 = double_6 + (double)i * double_5;
				double num6 = double_7 + (double)i * double_5;
				double num7 = (double)(i - 1) * double_4 - piKc4bZJGE2;
				XYZ xYZ8 = xyz_0 + xyz_1 * num7 + XYZ.BasisZ * num5;
				XYZ xYZ9 = xyz_0 + xyz_1 * ((double)i * double_4) + XYZ.BasisZ * num5;
				XYZ xYZ10 = xyz_0 + xyz_1 * ((double)i * double_4) + XYZ.BasisZ * num6;
				XYZ xYZ11 = xyz_0 + xyz_1 * num7 + XYZ.BasisZ * num6;
				pK8cEFpYm4w(document_0, sketchPlane_0, new XYZ[4] { xYZ8, xYZ9, xYZ10, xYZ11 }, double_3, category_2, FGlc4ZCEqqd);
			}
		}
	}

	private static XYZ k5PcEA9JPFp(XYZ xyz_0)
	{
		if (Math.Abs(xyz_0.X - 1.0) >= 0.0001)
		{
			if (Math.Abs(xyz_0.X + 1.0) >= 0.0001)
			{
				if (Math.Abs(xyz_0.Y - 1.0) >= 0.0001)
				{
					if (Math.Abs(xyz_0.Y + 1.0) >= 0.0001)
					{
						return new XYZ(0.0 - xyz_0.Y, xyz_0.X, 0.0).Normalize();
					}
					return XYZ.BasisX;
				}
				return XYZ.BasisX;
			}
			return XYZ.BasisY;
		}
		return XYZ.BasisY;
	}

	private static Extrusion pK8cEFpYm4w(Document document_0, SketchPlane sketchPlane_0, IReadOnlyList<XYZ> ireadOnlyList_1, double double_3, Category category_0, FamilyParameter familyParameter_6 = null)
	{
		ireadOnlyList_1 = bsTcEHDRBdx(ireadOnlyList_1, document_0);
		if (((Array)ireadOnlyList_1).Length >= 3)
		{
			CurveArray curveArray = new CurveArray();
			for (int i = 0; i < ((Array)ireadOnlyList_1).Length; i++)
			{
				curveArray.Append(Line.CreateBound((XYZ)((object[])ireadOnlyList_1)[i], (XYZ)((object[])ireadOnlyList_1)[(i + 1) % ((Array)ireadOnlyList_1).Length]));
			}
			CurveArrArray curveArrArray = new CurveArrArray();
			curveArrArray.Append(curveArray);
			otTc4GlJrhB = ireadOnlyList_1;
			Extrusion extrusion = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray, sketchPlane_0, double_3);
			extrusion.Subcategory = category_0;
			if (familyParameter_6 != null)
			{
				Parameter parameter = ((Element)extrusion).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
				if (parameter != null && !parameter.IsReadOnly)
				{
					try
					{
						document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter, familyParameter_6);
					}
					catch
					{
					}
				}
			}
			return extrusion;
		}
		return null;
	}

	public static Transform qXscEYrdIQA(StairLayout stairLayout_0)
	{
		if (stairLayout_0 != null && stairLayout_0.HasPlanOrientation)
		{
			Transform transform = Transform.Identity;
			if (stairLayout_0.PlanMirrored)
			{
				Transform identity = Transform.Identity;
				identity.BasisX = -XYZ.BasisX;
				transform = identity;
			}
			if (!(Math.Abs(stairLayout_0.PlanRotationDeg) <= 1E-06))
			{
				transform = Transform.CreateRotation(XYZ.BasisZ, stairLayout_0.PlanRotationDeg * Math.PI / 180.0).Multiply(transform);
			}
			return transform;
		}
		return Transform.Identity;
	}

	private static void k7kcEdcRxfQ(Document document_0, StairLayout stairLayout_0)
	{
		if (document_0 == null || stairLayout_0 == null || !stairLayout_0.HasPlanOrientation)
		{
			return;
		}
		try
		{
			GPmcKrFJTHx(string.Format(CultureInfo.InvariantCulture, "Dat huong mat bang: xoay {0:F1} do{1}", stairLayout_0.PlanRotationDeg, (!stairLayout_0.PlanMirrored) ? string.Empty : ", co lat doi xung"));
			List<ElementId> list = new List<ElementId>();
			list.AddRange(new FilteredElementCollector(document_0).OfClass(typeof(GenericForm)).ToElementIds());
			list.AddRange(new FilteredElementCollector(document_0).OfClass(typeof(FreeFormElement)).ToElementIds());
			if (list.Count == 0)
			{
				bgWcK61imwM("    Huong mat bang: khong co khoi nao de bien doi.");
				return;
			}
			if (stairLayout_0.PlanMirrored)
			{
				Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisX, XYZ.Zero);
				ElementTransformUtils.MirrorElements(document_0, list, plane, mirrorCopies: false);
				document_0.Regenerate();
			}
			if (!(Math.Abs(stairLayout_0.PlanRotationDeg) <= 1E-06))
			{
				Line axis = Line.CreateBound(XYZ.Zero, XYZ.BasisZ);
				ElementTransformUtils.RotateElements(document_0, list, axis, stairLayout_0.PlanRotationDeg * Math.PI / 180.0);
				document_0.Regenerate();
			}
			bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Da dat huong mat bang cho {0} khoi: xoay {1:F1} do, lat={2}", list.Count, stairLayout_0.PlanRotationDeg, stairLayout_0.PlanMirrored ? "co" : "khong"));
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Khong dat duoc huong mat bang cho Family: " + ex.Message, ex);
		}
	}

	private static Category XwAcEpS0WEp(Document document_0, string string_4)
	{
		Category category = document_0.Settings.Categories.get_Item(BuiltInCategory.OST_GenericModel);
		foreach (Category subCategory in category.SubCategories)
		{
			if (string.Equals(subCategory.Name, string_4, StringComparison.OrdinalIgnoreCase))
			{
				return subCategory;
			}
		}
		return document_0.Settings.Categories.NewSubcategory(category, string_4);
	}

	private static void NBecEtYkFyl(Document document_0, XYZ xyz_0, XYZ xyz_1, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		XYZ xYZ = k5PcEA9JPFp(xyz_1);
		double num = double_5;
		double_5 -= lUmc4JN5Yn6;
		if (!(lUmc4JN5Yn6 <= 0.0))
		{
			SketchPlane sketchPlane = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.BasisZ * double_5));
			XYZ xYZ2 = xyz_0 + XYZ.BasisZ * double_5;
			XYZ xYZ3 = xYZ2 + xYZ * double_3;
			XYZ xYZ4 = xYZ3 + xyz_1 * double_4;
			XYZ xYZ5 = xYZ2 + xyz_1 * double_4;
			CurveArray curveArray = new CurveArray();
			curveArray.Append(Line.CreateBound(xYZ2, xYZ3));
			curveArray.Append(Line.CreateBound(xYZ3, xYZ4));
			curveArray.Append(Line.CreateBound(xYZ4, xYZ5));
			curveArray.Append(Line.CreateBound(xYZ5, xYZ2));
			CurveArrArray curveArrArray = new CurveArrArray();
			curveArrArray.Append(curveArray);
			Extrusion extrusion = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray, sketchPlane, num - double_5);
			extrusion.Subcategory = XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish");
			k1QcE7vGrd2(document_0, extrusion, FGlc4ZCEqqd);
		}
		if (!(double_7 <= 0.0))
		{
			double num2 = Math.Max(0.0, double_5 - double_7);
			SketchPlane sketchPlane2 = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.BasisZ * num2));
			XYZ xYZ6 = xyz_0 + XYZ.BasisZ * num2;
			XYZ xYZ7 = xYZ6 + xYZ * double_3;
			XYZ xYZ8 = xYZ7 + xyz_1 * double_4;
			XYZ xYZ9 = xYZ6 + xyz_1 * double_4;
			CurveArray curveArray2 = new CurveArray();
			curveArray2.Append(Line.CreateBound(xYZ6, xYZ7));
			curveArray2.Append(Line.CreateBound(xYZ7, xYZ8));
			curveArray2.Append(Line.CreateBound(xYZ8, xYZ9));
			curveArray2.Append(Line.CreateBound(xYZ9, xYZ6));
			CurveArrArray curveArrArray2 = new CurveArrArray();
			curveArrArray2.Append(curveArray2);
			Extrusion extrusion2 = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray2, sketchPlane2, double_7);
			extrusion2.Subcategory = XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding");
			if (M7sc4TYsIGA != null)
			{
				Parameter parameter = ((Element)extrusion2).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
				if (parameter != null && !parameter.IsReadOnly)
				{
					try
					{
						document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter, M7sc4TYsIGA);
					}
					catch
					{
					}
				}
			}
		}
		double num3 = Math.Max(0.0, double_5 - double_7 - double_6);
		SketchPlane sketchPlane3 = SketchPlane.Create(document_0, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.BasisZ * num3));
		XYZ xYZ10 = xyz_0 + XYZ.BasisZ * num3;
		XYZ xYZ11 = xYZ10 + xYZ * double_3;
		XYZ xYZ12 = xYZ11 + xyz_1 * double_4;
		XYZ xYZ13 = xYZ10 + xyz_1 * double_4;
		CurveArray curveArray3 = new CurveArray();
		curveArray3.Append(Line.CreateBound(xYZ10, xYZ11));
		curveArray3.Append(Line.CreateBound(xYZ11, xYZ12));
		curveArray3.Append(Line.CreateBound(xYZ12, xYZ13));
		curveArray3.Append(Line.CreateBound(xYZ13, xYZ10));
		CurveArrArray curveArrArray3 = new CurveArrArray();
		curveArrArray3.Append(curveArray3);
		Extrusion extrusion3 = document_0.FamilyCreate.NewExtrusion(isSolid: true, curveArrArray3, sketchPlane3, double_6);
		extrusion3.Subcategory = XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab");
		if (QKDc4c7PlM1 == null)
		{
			return;
		}
		Parameter parameter2 = ((Element)extrusion3).get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
		if (parameter2 != null && !parameter2.IsReadOnly)
		{
			try
			{
				document_0.FamilyManager.AssociateElementParameterToFamilyParameter(parameter2, QKDc4c7PlM1);
			}
			catch
			{
			}
		}
	}

	private static void q1XcEzOsKV1(Document document_0, StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, int int_0, int int_1, double double_3, double double_4, double double_5)
	{
		bool flag;
		if (!(flag = Enumerable.Range(0, stairImportedPlan_0.IntervalCount).All((int interval) => xm1cKkxR39w(stairImportedPlan_0, interval))) || ((!Enumerable.Range(int_0, int_1 - int_0 + 1).All(stairImportedPlan_0.IsFlatInterval) || !Pklc4VnOoAS(document_0, stairLayout_0, stairImportedPlan_0, int_0, int_1, double_3, double_4, double_5)) && !Rg4c4n5vSUB(document_0, stairLayout_0, stairImportedPlan_0, int_0, int_1, double_3, double_4, double_5)))
		{
			bgWcK61imwM(flag ? "    Ve cong dung bang luoi tam giac (khong dung duoc mat cong that)." : "    Ve cong dung bang luoi tam giac (thang co ca ve thang - luoi de giap khong ho).");
			sK8cET3byyd(document_0, stairLayout_0, stairImportedPlan_0, int_0, int_1, double_3, double_4, double_5);
		}
	}

	private static bool Pklc4VnOoAS(Document document_0, StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, int int_0, int int_1, double double_3, double double_4, double double_5)
	{
		if (!Q5wc4CkQscS(stairImportedPlan_0, int_0, int_1, out var xyz_, out var _, out var double_7, out var double_8, out var double_9))
		{
			return false;
		}
		Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab");
		Category category_2 = XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding");
		int num = 0;
		if (gpWc4lwsW3G(stairImportedPlan_0, int_0, int_1, xyz_, double_8, double_9, out var double_10))
		{
			double double_11 = double_8;
			double double_12 = double_9;
			for (int i = int_0; i <= int_1; i++)
			{
				if (!Xb3c4Mp55CH(stairImportedPlan_0, i, xyz_, out var double_13, out var double_14, out var _))
				{
					continue;
				}
				double num2 = stairImportedPlan_0.GetDivisionElevationMm(i + 1, double_3) - double_4;
				double num3 = num2 - stairLayout_0.MortarThicknessMm;
				double double_15 = num3 - stairLayout_0.WaistThicknessMm;
				if (AEec4Ln431Q(document_0, xyz_, double_13, double_14, double_11, double_12, un5cEK1SmHx(double_15), un5cEK1SmHx(num3), category_, QKDc4c7PlM1))
				{
					num++;
					if (stairLayout_0.MortarThicknessMm > 0.0)
					{
						AEec4Ln431Q(document_0, xyz_, double_13, double_14, double_11, double_12, un5cEK1SmHx(num3), un5cEK1SmHx(num2), category_2, M7sc4TYsIGA);
					}
				}
			}
			if (num != 0)
			{
				bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Ve cong dung bang KHOI QUAY: {0} bac, R {1:F0}..{2:F0}mm, quet {3:F1} do (mat tru that).", num, double_8 * 304.8, double_9 * 304.8, double_7 * 180.0 / Math.PI));
				return true;
			}
			return false;
		}
		bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Ve cong KHONG phai vanh khan dong tam (lech toi da {0:F0}mm).", double_10));
		return false;
	}

	private static bool Rg4c4n5vSUB(Document document_0, StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, int int_0, int int_1, double double_3, double double_4, double double_5)
	{
		if (Q5wc4CkQscS(stairImportedPlan_0, int_0, int_1, out var xyz_, out var _, out var _, out var double_8, out var double_9))
		{
			Category category_ = XwAcEpS0WEp(document_0, "HT_Stair_ConcreteSlab");
			Category category_2 = XwAcEpS0WEp(document_0, "HT_Stair_MortarBedding");
			Category category_3 = XwAcEpS0WEp(document_0, "HT_Stair_StepTopping");
			Category category_4 = XwAcEpS0WEp(document_0, "HT_Stair_TreadFinish");
			Category category_5 = XwAcEpS0WEp(document_0, "HT_Stair_RiserFinish");
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			List<double> list5 = new List<double>();
			List<double> list6 = new List<double>();
			int num = int_0;
			while (true)
			{
				if (num <= int_1 + 1)
				{
					if (!EaOc4eE1VZg(stairImportedPlan_0, num, xyz_, out var double_10, out var double_11, out var double_12))
					{
						break;
					}
					zBKc4itEafs(stairImportedPlan_0, num, stairLayout_0, double_3, out var double_13, out var double_14);
					double num2 = stairImportedPlan_0.GetDivisionElevationMm(num, double_3) - double_4;
					list.Add(double_12);
					list2.Add(double_10);
					list3.Add(double_11);
					list5.Add(un5cEK1SmHx(num2 - double_13));
					list4.Add(un5cEK1SmHx(num2 - double_13 - double_14));
					list6.Add(un5cEK1SmHx(num2));
					num++;
					continue;
				}
				o6Wc4xOPs8e(list);
				if (!(list[list.Count - 1] >= list[0]))
				{
					list.Reverse();
					list2.Reverse();
					list3.Reverse();
					list4.Reverse();
					list5.Reverse();
					list6.Reverse();
				}
				if (!ooAc4HrSWNo(document_0, xyz_, list, list2, list3, list4, list5, category_, QKDc4c7PlM1))
				{
					return false;
				}
				if (stairLayout_0.MortarThicknessMm > 0.0)
				{
					ooAc4HrSWNo(document_0, xyz_, list, list2, list3, list5, list6, category_2, M7sc4TYsIGA);
				}
				int num3 = 0;
				for (int i = int_0; i <= int_1; i++)
				{
					if (!Xb3c4Mp55CH(stairImportedPlan_0, i, xyz_, out var double_15, out var double_16, out var bool_) || !EaOc4eE1VZg(stairImportedPlan_0, i, xyz_, out var double_17, out var double_18, out var double_19) || !EaOc4eE1VZg(stairImportedPlan_0, i + 1, xyz_, out var double_20, out var double_21, out double_19))
					{
						continue;
					}
					double num4 = Math.Min(double_17, double_20);
					double num5 = Math.Max(double_18, double_21);
					double num6 = (num4 + num5) / 2.0 * 304.8;
					double num7 = ((num6 <= 1.0) ? 0.0 : (double_5 / num6));
					double num8 = ((num6 <= 1.0) ? 0.0 : (stairLayout_0.NosingLengthMm / num6));
					double num9 = stairImportedPlan_0.GetDivisionElevationMm(i, double_3) - double_4;
					double num10 = stairImportedPlan_0.GetDivisionElevationMm(i + 1, double_3) - double_4;
					zBKc4itEafs(stairImportedPlan_0, i, stairLayout_0, double_3, out var _, out var _);
					zBKc4itEafs(stairImportedPlan_0, i + 1, stairLayout_0, double_3, out var _, out var _);
					stairImportedPlan_0.GetIntervalSlope(i, double_3);
					num3++;
					if (!stairImportedPlan_0.IntervalHasRise(i))
					{
						continue;
					}
					if (double_5 > 0.0 && num7 > 1E-06)
					{
						C3uc49KLtlu(double_15, double_16, bool_, 0.0, num7, out var double_26, out var double_27);
						AEec4Ln431Q(document_0, xyz_, double_26, double_27, num4, num5, un5cEK1SmHx(num9), un5cEK1SmHx(num10), category_5, jm0c4PAcsdY);
					}
					C3uc49KLtlu(double_15, double_16, bool_, num7, double_16, out var double_28, out var double_29);
					if (double_29 > 1E-05)
					{
						double num11 = un5cEK1SmHx(1.0);
						double double_30 = num9 + (num10 - num9) * (num7 / double_16);
						eaQc4sXmlNr(document_0, xyz_, double_28, double_29, bool_, double_17, double_18, double_20, double_21, un5cEK1SmHx(double_30), un5cEK1SmHx(num10), un5cEK1SmHx(num10) - num11, un5cEK1SmHx(num10), category_3, Yvrc43EH1Mp);
					}
					if (!(double_4 > 0.0))
					{
						continue;
					}
					C3uc49KLtlu(double_15, double_16, bool_, 0.0 - num8, double_16, out var double_31, out var double_32);
					if (num8 > 1E-06)
					{
						double_32 += num8;
						if (bool_)
						{
							double_31 -= num8;
						}
					}
					AEec4Ln431Q(document_0, xyz_, double_31, double_32, num4, num5, un5cEK1SmHx(num10), un5cEK1SmHx(num10 + double_4), category_4, FGlc4ZCEqqd);
				}
				if (num3 != 0)
				{
					bgWcK61imwM(string.Format(CultureInfo.InvariantCulture, "    Ve cong dung bang TRUOT TIET DIEN: {0} bac, R {1:F0}..{2:F0}mm (mat cong that, khong co net tam giac).", num3, double_8 * 304.8, double_9 * 304.8));
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool eaQc4sXmlNr(Document document_0, XYZ xyz_0, double double_3, double double_4, bool bool_0, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, Category category_0, FamilyParameter familyParameter_6)
	{
		if (!(double_6 - double_5 > un5cEK1SmHx(1.0)) || double_8 - double_7 <= un5cEK1SmHx(1.0))
		{
			return false;
		}
		if (!(double_10 - double_9 > un5cEK1SmHx(0.5)) || !(double_12 - double_11 > un5cEK1SmHx(0.5)))
		{
			return false;
		}
		if (!(double_4 > 0.0001) || !(double_4 < Math.PI * 2.0))
		{
			return false;
		}
		if (!bool_0)
		{
			double num = double_9;
			double num2 = double_10;
			double_9 = double_11;
			double_10 = double_12;
			double_11 = num;
			double_12 = num2;
			double num3 = double_5;
			double num4 = double_6;
			double_5 = double_7;
			double_6 = double_8;
			double_7 = num3;
			double_8 = num4;
		}
		try
		{
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			double radius = (double_5 + double_6 + double_7 + double_8) / 4.0;
			Arc arc = Arc.Create(xYZ, radius, double_3, double_3 + double_4, XYZ.BasisX, XYZ.BasisY);
			CurveLoop item = Iabc4UHWuIx(xYZ, double_3, double_5, double_6, double_9, double_10);
			CurveLoop item2 = Iabc4UHWuIx(xYZ, double_3 + double_4, double_7, double_8, double_11, double_12);
			List<double> pathParams = new List<double>
			{
				arc.GetEndParameter(0),
				arc.GetEndParameter(1)
			};
			List<CurveLoop> profileLoops = new List<CurveLoop> { item, item2 };
			Solid solid = GeometryCreationUtilities.CreateSweptBlendGeometry(arc, pathParams, profileLoops, null);
			if (solid == null || !(solid.Volume > 0.0))
			{
				return false;
			}
			FreeFormElement freeFormElement = FreeFormElement.Create(document_0, solid);
			freeFormElement.Subcategory = category_0;
			k1QcE7vGrd2(document_0, freeFormElement, familyParameter_6);
			return true;
		}
		catch (Exception ex)
		{
			bgWcK61imwM("    [TRUOT TIET DIEN THAT BAI] " + Lfjc4B5KVc7 + " - " + ex.Message);
			return false;
		}
	}

	private static bool ooAc4HrSWNo(Document document_0, XYZ xyz_0, IReadOnlyList<double> ireadOnlyList_1, IReadOnlyList<double> ireadOnlyList_2, IReadOnlyList<double> ireadOnlyList_3, IReadOnlyList<double> ireadOnlyList_4, IReadOnlyList<double> ireadOnlyList_5, Category category_0, FamilyParameter familyParameter_6)
	{
		if (ireadOnlyList_1.Count >= 2)
		{
			for (int i = 0; i < ireadOnlyList_1.Count; i++)
			{
				if (ireadOnlyList_3[i] - ireadOnlyList_2[i] > un5cEK1SmHx(1.0))
				{
					if (!(ireadOnlyList_5[i] - ireadOnlyList_4[i] > un5cEK1SmHx(0.5)))
					{
						return false;
					}
					continue;
				}
				return false;
			}
			try
			{
				XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
				double num = ireadOnlyList_1[0];
				double num2 = ireadOnlyList_1[ireadOnlyList_1.Count - 1];
				double num3 = num2 - num;
				if (!(Math.Abs(num3) > 0.0001) || !(Math.Abs(num3) < Math.PI * 2.0))
				{
					return false;
				}
				double radius = (ireadOnlyList_2.Average() + ireadOnlyList_3.Average()) / 2.0;
				Arc arc = Arc.Create(xYZ, radius, num, num2, XYZ.BasisX, XYZ.BasisY);
				List<CurveLoop> list = new List<CurveLoop>(ireadOnlyList_1.Count);
				List<double> list2 = new List<double>(ireadOnlyList_1.Count);
				double endParameter = arc.GetEndParameter(0);
				double endParameter2 = arc.GetEndParameter(1);
				for (int j = 0; j < ireadOnlyList_1.Count; j++)
				{
					list.Add(Iabc4UHWuIx(xYZ, ireadOnlyList_1[j], ireadOnlyList_2[j], ireadOnlyList_3[j], ireadOnlyList_4[j], ireadOnlyList_5[j]));
					double num4 = (ireadOnlyList_1[j] - num) / num3;
					list2.Add(endParameter + (endParameter2 - endParameter) * num4);
				}
				Solid solid = GeometryCreationUtilities.CreateSweptBlendGeometry(arc, list2, list, null);
				if (solid == null || !(solid.Volume > 0.0))
				{
					return false;
				}
				FreeFormElement freeFormElement = FreeFormElement.Create(document_0, solid);
				freeFormElement.Subcategory = category_0;
				k1QcE7vGrd2(document_0, freeFormElement, familyParameter_6);
				return true;
			}
			catch (Exception ex)
			{
				bgWcK61imwM("    [TRUOT CA VE THAT BAI] " + Lfjc4B5KVc7 + " - " + ex.Message);
				return false;
			}
		}
		return false;
	}

	private static CurveLoop Iabc4UHWuIx(XYZ xyz_0, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		XYZ xYZ = new XYZ(Math.Cos(double_3), Math.Sin(double_3), 0.0);
		XYZ xYZ2 = xyz_0 + xYZ * double_4 + XYZ.BasisZ * double_6;
		XYZ xYZ3 = xyz_0 + xYZ * double_5 + XYZ.BasisZ * double_6;
		XYZ xYZ4 = xyz_0 + xYZ * double_5 + XYZ.BasisZ * double_7;
		XYZ xYZ5 = xyz_0 + xYZ * double_4 + XYZ.BasisZ * double_7;
		CurveLoop curveLoop = new CurveLoop();
		curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
		curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
		curveLoop.Append(Line.CreateBound(xYZ4, xYZ5));
		curveLoop.Append(Line.CreateBound(xYZ5, xYZ2));
		return curveLoop;
	}

	private static bool AEec4Ln431Q(Document document_0, XYZ xyz_0, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, Category category_0, FamilyParameter familyParameter_6)
	{
		if (double_6 - double_5 > un5cEK1SmHx(1.0))
		{
			if (double_8 - double_7 > un5cEK1SmHx(0.5))
			{
				if (!(double_4 > 0.0001) || double_4 > 6.283184307179586)
				{
					return false;
				}
				try
				{
					XYZ basisZ = XYZ.BasisZ;
					XYZ xYZ = new XYZ(Math.Cos(double_3), Math.Sin(double_3), 0.0);
					XYZ vec = basisZ.CrossProduct(xYZ);
					XYZ xYZ2 = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
					Frame frame = new Frame(xYZ2, xYZ, vec, basisZ);
					if (!frame.IsRightHanded())
					{
						return false;
					}
					XYZ xYZ3 = xYZ2 + xYZ * double_5 + basisZ * double_7;
					XYZ xYZ4 = xYZ2 + xYZ * double_6 + basisZ * double_7;
					XYZ xYZ5 = xYZ2 + xYZ * double_6 + basisZ * double_8;
					XYZ xYZ6 = xYZ2 + xYZ * double_5 + basisZ * double_8;
					CurveLoop curveLoop = new CurveLoop();
					curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
					curveLoop.Append(Line.CreateBound(xYZ4, xYZ5));
					curveLoop.Append(Line.CreateBound(xYZ5, xYZ6));
					curveLoop.Append(Line.CreateBound(xYZ6, xYZ3));
					Solid solid = GeometryCreationUtilities.CreateRevolvedGeometry(frame, new List<CurveLoop> { curveLoop }, 0.0, double_4);
					if (!(solid == null) && !(solid.Volume <= 0.0))
					{
						FreeFormElement freeFormElement = FreeFormElement.Create(document_0, solid);
						freeFormElement.Subcategory = category_0;
						k1QcE7vGrd2(document_0, freeFormElement, familyParameter_6);
						return true;
					}
					return false;
				}
				catch (Exception ex)
				{
					OLAc4wLBqt7 = "Khong dung duoc khoi quay cho ve cong: " + ex.Message;
					bgWcK61imwM("    [KHOI QUAY THAT BAI] " + Lfjc4B5KVc7 + " - " + ex.Message);
					return false;
				}
			}
			return false;
		}
		return false;
	}

	private static bool Q5wc4CkQscS(StairImportedPlan stairImportedPlan_0, int int_0, int int_1, out XYZ xyz_0, out double double_3, out double double_4, out double double_5, out double double_6)
	{
		xyz_0 = null;
		double_3 = 0.0;
		double_4 = 0.0;
		double_5 = 0.0;
		double_6 = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		for (int i = int_0; i < int_1 + 1; i++)
		{
			if (StairPolygonHelper.H8ncFwboQjE(stairImportedPlan_0.Divisions[i], stairImportedPlan_0.Divisions[i + 1], null, out var double_7, out var double_8))
			{
				num += double_7;
				num2 += double_8;
				num3++;
			}
		}
		if (num3 == 0)
		{
			return false;
		}
		double num4 = num / (double)num3;
		double num5 = num2 / (double)num3;
		StairPlanPoint stairPlanPoint = new StairPlanPoint(num4, num5);
		double num6 = 0.0;
		for (int j = int_0; j < int_1 + 1; j++)
		{
			double num7 = eHgc4mxKDTj(stairImportedPlan_0.Divisions[j].MidPoint, stairPlanPoint);
			double num8 = eHgc4mxKDTj(stairImportedPlan_0.Divisions[j + 1].MidPoint, stairPlanPoint);
			num6 += FSoc4jPYyxR(num8 - num7);
		}
		if (Math.Abs(num6) >= 0.0001)
		{
			int index = ((num6 <= 0.0) ? (int_1 + 1) : int_0);
			double_3 = eHgc4mxKDTj(stairImportedPlan_0.Divisions[index].MidPoint, stairPlanPoint);
			double_4 = Math.Abs(num6);
			double num9 = double.MaxValue;
			double num10 = 0.0;
			for (int k = int_0; k <= int_1; k++)
			{
				foreach (StairPlanPoint item in stairImportedPlan_0.GetIntervalPolygon(k))
				{
					double num11 = Distance(item, stairPlanPoint);
					if (!(num11 >= num9))
					{
						num9 = num11;
					}
					if (num11 > num10)
					{
						num10 = num11;
					}
				}
			}
			if (!(num10 > 0.0) || !(num10 - num9 >= 50.0))
			{
				return false;
			}
			xyz_0 = new XYZ(un5cEK1SmHx(num4), un5cEK1SmHx(num5), 0.0);
			double_5 = un5cEK1SmHx(num9);
			double_6 = un5cEK1SmHx(num10);
			return true;
		}
		return false;
	}

	private static void zBKc4itEafs(StairImportedPlan stairImportedPlan_0, int int_0, StairLayout stairLayout_0, double double_3, out double double_4, out double double_5)
	{
		List<double> list = new List<double>();
		if (int_0 - 1 >= 0 && int_0 - 1 < stairImportedPlan_0.IntervalCount)
		{
			list.Add(stairImportedPlan_0.GetIntervalSlopeFactor(int_0 - 1, double_3));
		}
		if (int_0 >= 0 && int_0 < stairImportedPlan_0.IntervalCount)
		{
			list.Add(stairImportedPlan_0.GetIntervalSlopeFactor(int_0, double_3));
		}
		double num = ((list.Count == 0) ? 1.0 : list.Average());
		double_4 = stairLayout_0.MortarThicknessMm * num;
		double_5 = stairLayout_0.WaistThicknessMm * num;
	}

	private static bool EaOc4eE1VZg(StairImportedPlan stairImportedPlan_0, int int_0, XYZ xyz_0, out double double_3, out double double_4, out double double_5)
	{
		double_3 = 0.0;
		double_4 = 0.0;
		double_5 = 0.0;
		if (int_0 < 0 || int_0 >= stairImportedPlan_0.Divisions.Count)
		{
			return false;
		}
		StairPlanPoint stairPlanPoint = new StairPlanPoint(xyz_0.X * 304.8, xyz_0.Y * 304.8);
		StairPlanDivision stairPlanDivision = stairImportedPlan_0.Divisions[int_0];
		double val = Distance(stairPlanDivision.Start, stairPlanPoint);
		double val2 = Distance(stairPlanDivision.End, stairPlanPoint);
		double num = Math.Min(val, val2);
		double num2 = Math.Max(val, val2);
		if (!(num2 - num < 50.0))
		{
			double_3 = un5cEK1SmHx(num);
			double_4 = un5cEK1SmHx(num2);
			double_5 = eHgc4mxKDTj(stairPlanDivision.MidPoint, stairPlanPoint);
			return true;
		}
		return false;
	}

	private static bool gpWc4lwsW3G(StairImportedPlan stairImportedPlan_0, int int_0, int int_1, XYZ xyz_0, double double_3, double double_4, out double double_5)
	{
		double_5 = 0.0;
		StairPlanPoint second = new StairPlanPoint(xyz_0.X * 304.8, xyz_0.Y * 304.8);
		double num = double_3 * 304.8;
		double num2 = double_4 * 304.8;
		for (int i = int_0; i <= int_1; i++)
		{
			foreach (StairPlanPoint item in stairImportedPlan_0.GetIntervalPolygon(i))
			{
				double num3 = Distance(item, second);
				double num4 = Math.Min(Math.Abs(num3 - num), Math.Abs(num3 - num2));
				if (num4 > double_5)
				{
					double_5 = num4;
				}
			}
		}
		return double_5 <= 15.0;
	}

	private static bool Xb3c4Mp55CH(StairImportedPlan stairImportedPlan_0, int int_0, XYZ xyz_0, out double double_3, out double double_4, out bool bool_0)
	{
		StairPlanPoint stairPlanPoint_ = new StairPlanPoint(xyz_0.X * 304.8, xyz_0.Y * 304.8);
		double num = eHgc4mxKDTj(stairImportedPlan_0.Divisions[int_0].MidPoint, stairPlanPoint_);
		double num2 = eHgc4mxKDTj(stairImportedPlan_0.Divisions[int_0 + 1].MidPoint, stairPlanPoint_);
		double num3 = FSoc4jPYyxR(num2 - num);
		bool_0 = num3 > 0.0;
		double_3 = (bool_0 ? num : num2);
		double_4 = Math.Abs(num3);
		return double_4 > 0.0001;
	}

	private static void C3uc49KLtlu(double double_3, double double_4, bool bool_0, double double_5, double double_6, out double double_7, out double double_8)
	{
		double num = Math.Max(0.0, Math.Min(double_5, double_4));
		double num2 = Math.Max(num, Math.Min(double_6, double_4));
		double_8 = num2 - num;
		double_7 = (bool_0 ? (double_3 + num) : (double_3 + double_4 - num2));
	}

	private static void o6Wc4xOPs8e(IList<double> ilist_0)
	{
		for (int i = 1; i < ilist_0.Count; i++)
		{
			double num = FSoc4jPYyxR(ilist_0[i] - ilist_0[i - 1]);
			ilist_0[i] = ilist_0[i - 1] + num;
		}
	}

	private static double eHgc4mxKDTj(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
	{
		return Math.Atan2(stairPlanPoint_0.Y - stairPlanPoint_1.Y, stairPlanPoint_0.X - stairPlanPoint_1.X);
	}

	private static double FSoc4jPYyxR(double double_3)
	{
		while (double_3 <= -Math.PI)
		{
			double_3 += Math.PI * 2.0;
		}
		while (double_3 > Math.PI)
		{
			double_3 -= Math.PI * 2.0;
		}
		return double_3;
	}

	private static double Distance(StairPlanPoint first, StairPlanPoint second)
	{
		double num = second.X - first.X;
		double num2 = second.Y - first.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	static StairFamilyBuilder()
	{
		IlGc4v1rjhw = Path.Combine(Path.GetTempPath(), "HtStructural_Stairs", "StairFamilyBuild.log");
		Lfjc4B5KVc7 = string.Empty;
		bY0c4hrpkPj = string.Empty;
		OLAc4wLBqt7 = string.Empty;
	}

	internal static bool GvQjT7rHzf0IMYHb1yu0()
	{
		return C5txPhrHtRZbNWGOnnUq == null;
	}
}
