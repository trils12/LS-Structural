using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class ProfileFamilyTypeService
{
	private sealed class r4lsCmJRn0KmALgnmLnI
	{
		[CompilerGenerated]
		private readonly string cOJJRsZUhFc;

		[CompilerGenerated]
		private readonly double EpUJRHGxDnf;

		[CompilerGenerated]
		private readonly BuiltInParameter uaBJRU7lytL;

		[CompilerGenerated]
		private readonly string[] tU8JRL6H19J;

		[CompilerGenerated]
		private bool rNZJRCblj0s;

		private static object HQh4WZ2FPkfP0h3au1bW;

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return cOJJRsZUhFc;
			}
		}

		public double ValueMm
		{
			[CompilerGenerated]
			get
			{
				return EpUJRHGxDnf;
			}
		}

		public BuiltInParameter BuiltInParameter
		{
			[CompilerGenerated]
			get
			{
				return uaBJRU7lytL;
			}
		}

		public string[] Names
		{
			[CompilerGenerated]
			get
			{
				return tU8JRL6H19J;
			}
		}

		public bool AllowMissing
		{
			[CompilerGenerated]
			get
			{
				return rNZJRCblj0s;
			}
			[CompilerGenerated]
			set
			{
				rNZJRCblj0s = value;
			}
		}

		public r4lsCmJRn0KmALgnmLnI(string string_2, double double_1, BuiltInParameter builtInParameter_1, params string[] names)
		{
			cOJJRsZUhFc = string_2;
			EpUJRHGxDnf = double_1;
			uaBJRU7lytL = builtInParameter_1;
			tU8JRL6H19J = names ?? new string[0];
		}

		internal static bool oCMaCV2FR4VmIVXXRafS()
		{
			return HQh4WZ2FPkfP0h3au1bW == null;
		}
	}

	private sealed class pMD1kDJRiYxXOaQTHCIw : IFailuresPreprocessor
	{
		internal static object bP3qAa2FDOqfeUBXWsrF;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				string text = failureMessage.GetDescriptionText() ?? string.Empty;
				gZNlVQJ9FjX("REVIT FAILURE | " + failureMessage.GetSeverity().ToString() + " | " + text);
				if (failureMessage.GetSeverity() == FailureSeverity.Error || text.IndexOf("sweep", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return FailureProcessingResult.ProceedWithRollBack;
				}
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool QTIJBj2Fb6iocleXvGhS()
		{
			return bP3qAa2FDOqfeUBXWsrF == null;
		}
	}

	private readonly Document fLIlV61m8gQ;

	private readonly Application ee1lVroO9iU;

	private static readonly object JxDlVXTUAEw;

	internal static object y0ud8lQbsZecKbb0pbuv;

	public static string LogFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs", "SteelProfileLibrary.log");

	public ProfileFamilyTypeService(Document document_1, Application application_1)
	{
		fLIlV61m8gQ = document_1 ?? throw new ArgumentNullException("document");
		ee1lVroO9iU = application_1 ?? throw new ArgumentNullException("application");
	}

	public ProfileFamilyTypeResult CMOlVxJDHjG(ProfileDefinition profileDefinition_0)
	{
		return PLelVj8ml8E(profileDefinition_0, bool_0: false);
	}

	public ProfileFamilyTypeResult uwKlVmFyVnp(ProfileDefinition profileDefinition_0)
	{
		return PLelVj8ml8E(profileDefinition_0, bool_0: true);
	}

	private ProfileFamilyTypeResult PLelVj8ml8E(ProfileDefinition profileDefinition_0, bool bool_0)
	{
		Validate(profileDefinition_0);
		BuiltInCategory builtInCategory_ = ((!bool_0) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
		string text = ((!bool_0) ? "Dầm" : "Cột");
		string text2 = ((!bool_0) ? "Dam" : "Cot");
		ProfileFamilyRule vmn1m1lV0aE2e5Zmn5ii_ = ProfileFamilyRuleCatalog.fMBlV11HEPu(profileDefinition_0, bool_0);
		string string_ = string.Empty;
		ElementId id = ElementId.InvalidElementId;
		bool wasCreated = false;
		List<string> list = new List<string>();
		gZNlVQJ9FjX("BAT DAU " + text2 + " | " + profileDefinition_0.Name + " | " + profileDefinition_0.Category);
		using (Transaction transaction = new Transaction(fLIlV61m8gQ, "HT: Tạo Type " + text + " thép"))
		{
			transaction.Start();
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new pMD1kDJRiYxXOaQTHCIw());
			failureHandlingOptions.SetClearAfterRollback(bFlag: true);
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			FamilySymbol familySymbol = Di0lVNjZgJr(builtInCategory_, vmn1m1lV0aE2e5Zmn5ii_, profileDefinition_0);
			if (familySymbol == null)
			{
				familySymbol = apOlV3L5Son(builtInCategory_, vmn1m1lV0aE2e5Zmn5ii_, profileDefinition_0, bool_0, out string_);
				if (familySymbol == null)
				{
					transaction.RollBack();
					throw new InvalidOperationException("Không tìm thấy Family nền đúng dạng và đủ parameter cho " + text + ". Xem log để biết các Family đã bị loại.");
				}
			}
			FamilySymbol familySymbol2 = dcYlVceyoJn(builtInCategory_, profileDefinition_0.Name, vmn1m1lV0aE2e5Zmn5ii_, profileDefinition_0);
			if (familySymbol2 == null)
			{
				familySymbol2 = familySymbol.Duplicate(lDZlVDZVWvq(familySymbol, profileDefinition_0.Name)) as FamilySymbol;
				if (familySymbol2 == null)
				{
					transaction.RollBack();
					throw new InvalidOperationException("Không nhân bản được Family Type nền cho " + text + ".");
				}
				wasCreated = true;
			}
			jullVbqWAvn(familySymbol2, profileDefinition_0, list);
			if (!familySymbol2.IsActive)
			{
				familySymbol2.Activate();
			}
			fLIlV61m8gQ.Regenerate();
			id = familySymbol2.Id;
			TransactionStatus transactionStatus = transaction.Commit();
			if (transactionStatus != TransactionStatus.Committed)
			{
				throw new InvalidOperationException("Revit không commit được Type " + text + ". Trạng thái: " + transactionStatus);
			}
		}
		if (!(fLIlV61m8gQ.GetElement(id) is FamilySymbol familySymbol3))
		{
			throw new InvalidOperationException("Type " + text + " không tồn tại sau khi commit.");
		}
		gZNlVQJ9FjX("THANH CONG " + text2 + " | " + familySymbol3.FamilyName + " : " + familySymbol3.Name + " | params=" + string.Join(",", list));
		return new ProfileFamilyTypeResult
		{
			Target = text,
			FamilyName = familySymbol3.FamilyName,
			TypeName = familySymbol3.Name,
			SymbolUniqueId = familySymbol3.UniqueId,
			SourcePath = string_,
			WasCreated = wasCreated,
			AppliedParameters = list
		};
	}

	private FamilySymbol Di0lVNjZgJr(BuiltInCategory builtInCategory_0, ProfileFamilyRule profileFamilyRule_0, ProfileDefinition profileDefinition_0)
	{
		foreach (FamilySymbol item in (from symbol in mUElVTI0puC(builtInCategory_0)
			where AVdlVRBWEUW(symbol, profileFamilyRule_0)
			orderby c0clVJcdAV8(symbol, profileFamilyRule_0) descending, symbol.FamilyName
			select symbol).ToList())
		{
			if (!OZRlVvKWTNy(item, profileDefinition_0, out var string_))
			{
				gZNlVQJ9FjX("LOAI FAMILY | " + item.FamilyName + " : " + item.Name + " | " + string_);
				continue;
			}
			gZNlVQJ9FjX("CHON FAMILY | " + item.FamilyName + " : " + item.Name);
			return item;
		}
		return null;
	}

	private FamilySymbol dcYlVceyoJn(BuiltInCategory builtInCategory_0, string string_0, ProfileFamilyRule profileFamilyRule_0, ProfileDefinition profileDefinition_0)
	{
		foreach (FamilySymbol item in from symbol in mUElVTI0puC(builtInCategory_0)
			where string.Equals(symbol.Name, string_0, StringComparison.OrdinalIgnoreCase) && AVdlVRBWEUW(symbol, profileFamilyRule_0)
			select symbol)
		{
			if (!OZRlVvKWTNy(item, profileDefinition_0, out var string_1))
			{
				gZNlVQJ9FjX("LOAI TYPE TRUNG TEN | " + item.FamilyName + " : " + item.Name + " | " + string_1);
				continue;
			}
			return item;
		}
		return null;
	}

	private IEnumerable<FamilySymbol> mUElVTI0puC(BuiltInCategory builtInCategory_0)
	{
		return new FilteredElementCollector(fLIlV61m8gQ).OfCategory(builtInCategory_0).OfClass(typeof(FamilySymbol)).WhereElementIsElementType()
			.Cast<FamilySymbol>()
			.ToList();
	}

	private FamilySymbol apOlV3L5Son(BuiltInCategory builtInCategory_0, ProfileFamilyRule profileFamilyRule_0, ProfileDefinition profileDefinition_0, bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		EmbeddedFamilyExtractor.J9Gl9oImXOU(gZNlVQJ9FjX);
		foreach (string item in pQplVZTLCt7(profileFamilyRule_0, bool_0))
		{
			try
			{
				gZNlVQJ9FjX("THU NAP FAMILY | " + item);
				bool flag = fLIlV61m8gQ.LoadFamily(item, out var family);
				FamilySymbol familySymbol = Di0lVNjZgJr(builtInCategory_0, profileFamilyRule_0, profileDefinition_0);
				if (familySymbol != null)
				{
					string_0 = item;
					return familySymbol;
				}
				string[] array = new string[6]
				{
					"NAP NHUNG KHONG DAT | loaded=",
					flag.ToString(),
					" | family=",
					null,
					null,
					null
				};
				object obj;
				if (family != null)
				{
					obj = family.Name;
					if (obj != null)
					{
						goto IL_00aa;
					}
				}
				else
				{
					obj = null;
				}
				obj = "null";
				goto IL_00aa;
				IL_00aa:
				array[3] = (string)obj;
				array[4] = " | ";
				array[5] = item;
				gZNlVQJ9FjX(string.Concat(array));
			}
			catch (Exception ex)
			{
				gZNlVQJ9FjX("LOI NAP FAMILY | " + item + " | " + ex.Message);
			}
		}
		return null;
	}

	private IEnumerable<string> pQplVZTLCt7(ProfileFamilyRule profileFamilyRule_0, bool bool_0)
	{
		List<string> list = new List<string>();
		string PcnJRcs2hy8 = ((!bool_0) ? EmbeddedFamilyExtractor.TargetSteelFolder : EmbeddedFamilyExtractor.TargetSteelColumnFolder);
		list.AddRange(profileFamilyRule_0.Files.Select((string file) => Path.Combine(PcnJRcs2hy8, file)).Where(File.Exists));
		foreach (string item in LNylVP6SNHL())
		{
			string[] files = profileFamilyRule_0.Files;
			foreach (string searchPattern in files)
			{
				try
				{
					string text = Directory.EnumerateFiles(item, searchPattern, SearchOption.AllDirectories).FirstOrDefault();
					if (!string.IsNullOrWhiteSpace(text))
					{
						list.Add(text);
					}
				}
				catch (Exception ex)
				{
					gZNlVQJ9FjX("Bo qua thu muc '" + item + "': " + ex.Message);
				}
			}
		}
		return list.Distinct(StringComparer.OrdinalIgnoreCase);
	}

	private IEnumerable<string> LNylVP6SNHL()
	{
		List<string> list = new List<string>();
		try
		{
			list.AddRange(ee1lVroO9iU.GetLibraryPaths().Values.Where(Directory.Exists));
		}
		catch
		{
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Autodesk");
		if (Directory.Exists(path))
		{
			try
			{
				list.AddRange((from path2 in Directory.GetDirectories(path, "RVT *")
					select Path.Combine(path2, "Libraries")).Where(Directory.Exists));
			}
			catch
			{
			}
		}
		return list.Distinct(StringComparer.OrdinalIgnoreCase);
	}

	private static bool AVdlVRBWEUW(object object_2, ProfileFamilyRule profileFamilyRule_0)
	{
		object obj;
		if (object_2 == null)
		{
			obj = null;
		}
		else
		{
			obj = ((ElementType)object_2).FamilyName;
			if (obj != null)
			{
				goto IL_000a;
			}
		}
		obj = string.Empty;
		goto IL_000a;
		IL_0030:
		object obj2;
		string string_ = (string?)obj + " " + (string?)obj2;
		return profileFamilyRule_0.QAglVfjOvGr(string_);
		IL_000a:
		if (object_2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = ((Element)object_2).Name;
			if (obj2 != null)
			{
				goto IL_0030;
			}
		}
		obj2 = string.Empty;
		goto IL_0030;
	}

	private static int c0clVJcdAV8(object object_2, ProfileFamilyRule profileFamilyRule_0)
	{
		object obj;
		if (object_2 == null)
		{
			obj = null;
		}
		else
		{
			obj = ((ElementType)object_2).FamilyName;
			if (obj != null)
			{
				goto IL_000a;
			}
		}
		obj = string.Empty;
		goto IL_000a;
		IL_0032:
		object obj2;
		string string_ = (string?)obj + " " + (string?)obj2;
		return profileFamilyRule_0.yUFlVIYSnn5(string_);
		IL_000a:
		if (object_2 != null)
		{
			obj2 = ((Element)object_2).Name;
			if (obj2 != null)
			{
				goto IL_0032;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_0032;
	}

	private string lDZlVDZVWvq(FamilySymbol familySymbol_0, string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from FamilySymbol symbol in new FilteredElementCollector(fLIlV61m8gQ).OfClass(typeof(FamilySymbol)).WhereElementIsElementType()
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
			text = string_0 + "-" + num.ToString(CultureInfo.InvariantCulture);
			if (!hashSet.Contains(text))
			{
				break;
			}
			num++;
		}
		return text;
	}

	private static void jullVbqWAvn(Element element_0, ProfileDefinition profileDefinition_0, ICollection<string> icollection_0)
	{
		HashSet<int> iset_ = new HashSet<int>();
		foreach (r4lsCmJRn0KmALgnmLnI item in dUalVGSbevS(profileDefinition_0))
		{
			string string_ = string.Empty;
			using (IEnumerator<Parameter> enumerator2 = sAKlVBGpyUd(element_0, item).GetEnumerator())
			{
				while (enumerator2.MoveNext() && !cerlVwuf85X(enumerator2.Current, UnitUtils.ConvertToInternalUnits(item.ValueMm, UnitTypeId.Millimeters), iset_, out string_))
				{
				}
			}
			if (!string.IsNullOrWhiteSpace(string_))
			{
				icollection_0.Add(item.Label + "=" + string_);
			}
			else if (!item.AllowMissing)
			{
				throw new InvalidOperationException("Family nền không có tham số điều khiển " + item.Label + ". Các tham số Double có thể sửa: " + yI2lVh7g5qC(element_0));
			}
		}
	}

	private static bool OZRlVvKWTNy(Element element_0, ProfileDefinition profileDefinition_0, out string string_0)
	{
		HashSet<int> mTtJRPHXFga = new HashSet<int>();
		List<string> list = new List<string>();
		foreach (r4lsCmJRn0KmALgnmLnI item in dUalVGSbevS(profileDefinition_0))
		{
			Parameter parameter = sAKlVBGpyUd(element_0, item).FirstOrDefault((Parameter item) => item != null && !item.IsReadOnly && item.StorageType == StorageType.Double && !mTtJRPHXFga.Contains(item.Id.bqynAg4Pog4()));
			if (parameter != null)
			{
				mTtJRPHXFga.Add(parameter.Id.bqynAg4Pog4());
			}
			else if (!item.AllowMissing)
			{
				list.Add(item.Label);
			}
		}
		if (list.Count == 0)
		{
			string_0 = string.Empty;
			return true;
		}
		string_0 = "thieu parameter co the sua: " + string.Join(", ", list) + "; Double writable=[" + yI2lVh7g5qC(element_0) + "]";
		return false;
	}

	private static IEnumerable<Parameter> sAKlVBGpyUd(Element element_0, r4lsCmJRn0KmALgnmLnI r4lsCmJRn0KmALgnmLnI_0)
	{
		HashSet<int> yielded = new HashSet<int>();
		Parameter parameter = element_0.get_Parameter(r4lsCmJRn0KmALgnmLnI_0.BuiltInParameter);
		if (parameter != null && yielded.Add(parameter.Id.bqynAg4Pog4()))
		{
			yield return parameter;
		}
		List<Parameter> parameters = element_0.Parameters.Cast<Parameter>().ToList();
		string[] names = r4lsCmJRn0KmALgnmLnI_0.Names;
		foreach (string hKQJRD95MAa in names)
		{
			foreach (Parameter item in parameters.Where((Parameter item) => string.Equals(item.Definition?.Name, hKQJRD95MAa, StringComparison.OrdinalIgnoreCase)))
			{
				if (yielded.Add(item.Id.bqynAg4Pog4()))
				{
					yield return item;
				}
			}
		}
	}

	private static IEnumerable<r4lsCmJRn0KmALgnmLnI> dUalVGSbevS(ProfileDefinition profileDefinition_0)
	{
		yield return new r4lsCmJRn0KmALgnmLnI("chieu cao", profileDefinition_0.Height, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, "ht", "h", "d", "depth", "height", "od", "outside diameter", "diameter", "nominal diameter");
		if (profileDefinition_0.Category != "PIPE_ROUND")
		{
			bool allowMissing = (profileDefinition_0.Category == "BOX_RECT" || profileDefinition_0.Category == "L_ANGLE") && Math.Abs(profileDefinition_0.Width - profileDefinition_0.Height) < 1.0;
			yield return new r4lsCmJRn0KmALgnmLnI("chieu rong", profileDefinition_0.Width, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, "b", "bf", "w", "width")
			{
				AllowMissing = allowMissing
			};
		}
		BuiltInParameter builtInParameter_ = ((!(profileDefinition_0.Category == "BOX_RECT") && !(profileDefinition_0.Category == "PIPE_ROUND")) ? BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS : BuiltInParameter.STRUCTURAL_SECTION_PIPESTANDARD_WALLNOMINALTHICKNESS);
		yield return new r4lsCmJRn0KmALgnmLnI("chieu day", profileDefinition_0.WebThickness, builtInParameter_, "t", "tw", "tnom", "wall nominal thickness", "nominal wall thickness", "wall thickness", "thickness");
		if (profileDefinition_0.Category == "C_CHANNEL" || profileDefinition_0.Category == "H_BEAM" || profileDefinition_0.Category == "I_BEAM")
		{
			yield return new r4lsCmJRn0KmALgnmLnI("chieu day canh", profileDefinition_0.FlangeThickness, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, "tf", "flange thickness", "flangethickness");
		}
	}

	private static string yI2lVh7g5qC(Element element_0)
	{
		string[] array = (from name in (from Parameter parameter in element_0.Parameters
				where !parameter.IsReadOnly && parameter.StorageType == StorageType.Double
				select parameter).Select((Parameter parameter) =>
			{
				Definition definition = parameter.Definition;
				object obj;
				if (definition == null)
				{
					obj = null;
				}
				else
				{
					obj = definition.Name;
					if (obj != null)
					{
						goto IL_0021;
					}
				}
				obj = parameter.Id.ToString();
				goto IL_0021;
				IL_0021:
				return (string)obj;
			}).Distinct(StringComparer.OrdinalIgnoreCase)
			orderby name
			select name).Take(30).ToArray();
		if (array.Length != 0)
		{
			return string.Join(", ", array);
		}
		return "khong co";
	}

	private static bool cerlVwuf85X(object object_2, double double_0, ISet<int> iset_0, out string string_0)
	{
		string_0 = string.Empty;
		if (object_2 == null || ((APIObject)object_2).IsReadOnly || ((Parameter)object_2).StorageType != StorageType.Double)
		{
			return false;
		}
		int item = ((Parameter)object_2).Id.bqynAg4Pog4();
		if (!iset_0.Contains(item))
		{
			try
			{
				if (!((Parameter)object_2).Set(double_0) || !(Math.Abs(((Parameter)object_2).AsDouble() - double_0) <= 1E-07))
				{
					return false;
				}
				iset_0.Add(item);
				Definition definition = ((Parameter)object_2).Definition;
				object obj;
				if (definition != null)
				{
					obj = definition.Name;
					if (obj != null)
					{
						goto IL_0084;
					}
				}
				else
				{
					obj = null;
				}
				obj = ((Parameter)object_2).Id.ToString();
				goto IL_0084;
				IL_0084:
				string_0 = (string)obj;
				return true;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private static void Validate(ProfileDefinition definition)
	{
		if (definition == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (!string.IsNullOrWhiteSpace(definition.Name))
		{
			if (definition.Height <= 0.0 || definition.WebThickness <= 0.0)
			{
				throw new InvalidOperationException("Chiều cao và chiều dày phải lớn hơn 0.");
			}
			if (!(definition.Category != "PIPE_ROUND") || definition.Width > 0.0)
			{
				double val = ((definition.Category == "PIPE_ROUND") ? definition.Height : definition.Width);
				if (!(definition.WebThickness * 2.0 >= Math.Min(definition.Height, val)))
				{
					if ((definition.Category == "C_CHANNEL" || definition.Category == "H_BEAM" || definition.Category == "I_BEAM") && definition.FlangeThickness <= 0.0)
					{
						throw new InvalidOperationException("Chiều dày cánh phải lớn hơn 0.");
					}
					return;
				}
				throw new InvalidOperationException("Chiều dày tiết diện quá lớn so với kích thước bao.");
			}
			throw new InvalidOperationException("Chiều rộng phải lớn hơn 0.");
		}
		throw new InvalidOperationException("Tên tiết diện đang để trống.");
	}

	private static void gZNlVQJ9FjX(object object_2)
	{
		try
		{
			lock (JxDlVXTUAEw)
			{
				string directoryName = Path.GetDirectoryName(LogFilePath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.AppendAllText(LogFilePath, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + "] " + (string)object_2 + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}

	static ProfileFamilyTypeService()
	{
		JxDlVXTUAEw = new object();
	}

	internal static bool WxHWW6QbHRtf9Jwuo1Ur()
	{
		return y0ud8lQbsZecKbb0pbuv == null;
	}
}
