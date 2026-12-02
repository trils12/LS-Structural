using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

using Family = Autodesk.Revit.DB.Family;

public sealed class RC2DFamilyGenerationJob
{
	private sealed class p1Z69EPvBGWiM0IgodiH : IFamilyLoadOptions
	{
		private static object rtExjZ0RmeZCOgyy6B8I;

		public bool OnFamilyFound(bool bool_0, out bool bool_1)
		{
			bool_1 = false;
			return false;
		}

		public bool OnSharedFamilyFound(Family family_0, bool bool_0, out FamilySource familySource_0, out bool bool_1)
		{
			familySource_0 = FamilySource.Project;
			bool_1 = false;
			return true;
		}

		internal static bool OogUv30RjPtCfBo56Qkf()
		{
			return rtExjZ0RmeZCOgyy6B8I == null;
		}
	}

	private sealed class z0AXScPvG5lG0mqI0vWg : IFailuresPreprocessor
	{
		private readonly List<string> TVpPvhwFDu4;

		private static object CSN8mj0Rcgpa9qEWL7oI;

		public z0AXScPvG5lG0mqI0vWg(List<string> list_1)
		{
			TVpPvhwFDu4 = list_1;
		}

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			bool flag = false;
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				TVpPvhwFDu4.Add("Revit: " + failureMessage.GetDescriptionText());
				if (failureMessage.GetSeverity() != FailureSeverity.Warning)
				{
					flag = true;
				}
				else
				{
					failuresAccessor_0.DeleteWarning(failureMessage);
				}
			}
			if (!flag)
			{
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.ProceedWithRollBack;
		}

		internal static bool fFCTLN0RToOSqKkpiCFQ()
		{
			return CSN8mj0Rcgpa9qEWL7oI == null;
		}
	}

	private readonly RC2DPackage F7ZLfeAEWFB;

	private readonly RC2DBeamSectionModel hj3LflwtxSk;

	private readonly string X99LfMsamGN;

	private readonly string uWILf91Ex74;

	private readonly string H0DLfxrGWi2;

	private readonly object PSFLfmIrGaY;

	private readonly string weZLfjuDCPg;

	private readonly Dictionary<string, string> nuhLfNm829p = new Dictionary<string, string>();

	private readonly List<string> A4aLfc0nRTa = new List<string>();

	private readonly Document? Rh2LfTnOD1M;

	private int YexLf3wbWIH;

	private bool vAsLfZMQYWH;

	private static object bepwrrw53jglEnkv5QeZ;

	public string OutputPath
	{
		get
		{
			if (!vAsLfZMQYWH)
			{
				return uWILf91Ex74;
			}
			return H0DLfxrGWi2;
		}
	}

	public IReadOnlyList<string> Log => A4aLfc0nRTa;

	public bool Published => vAsLfZMQYWH;

	public RC2DFamilyGenerationJob(UIApplication uiapplication_0, RC2DPackage rC2DPackage_1, string string_4, string string_5, bool bool_1, string string_6)
	{
		F7ZLfeAEWFB = rC2DPackage_1 ?? throw new ArgumentNullException("package");
		weZLfjuDCPg = string_6;
		PSFLfmIrGaY = RC2DSupportedComponents.BfSLIRCc64w(string_6);
		hj3LflwtxSk = RC2DParameterValidator.FvuLIqwRTiO(rC2DPackage_1.BeamProfile);
		X99LfMsamGN = Path.GetFullPath(string_4);
		if (!File.Exists(X99LfMsamGN) || !string.Equals(Path.GetExtension(X99LfMsamGN), ".rft", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Chọn Family Template .rft thuộc Detail Items.");
		}
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			if (bool_1)
			{
				Rh2LfTnOD1M = uiapplication_0.ActiveUIDocument?.Document;
				if (Rh2LfTnOD1M == null || Rh2LfTnOD1M.IsFamilyDocument || Rh2LfTnOD1M.IsReadOnly || Rh2LfTnOD1M.IsModifiable)
				{
					throw new InvalidOperationException("Nạp Family cần project hiện hành cho phép chỉnh sửa và không có transaction mở.");
				}
				HashSet<string> Y5oPvQDVWLn = new HashSet<string>(from c in rC2DPackage_1.Components
					where ((IEnumerable<string>)PSFLfmIrGaY).Contains(c.Code)
					select c.FamilyName, StringComparer.OrdinalIgnoreCase);
				if (new FilteredElementCollector(Rh2LfTnOD1M).OfClass(typeof(Family)).Cast<Family>().Any((Family f) => Y5oPvQDVWLn.Contains(f.Name)))
				{
					throw new InvalidOperationException("Project đã có Family trùng tên. Bỏ chọn Nạp để xuất riêng và xem xét cập nhật.");
				}
			}
			string text = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
			string path = Path.Combine(Path.GetFullPath(string_5), "Revit_" + uiapplication_0.Application.VersionNumber);
			uWILf91Ex74 = Path.Combine(path, ".staging_" + text);
			H0DLfxrGWi2 = Path.Combine(path, "RC2D_" + text);
			Directory.CreateDirectory(uWILf91Ex74);
			File.WriteAllText(Path.Combine(uWILf91Ex74, "HT_RC_SharedParameters.txt"), rC2DPackage_1.SharedParameterText, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			A4aLfc0nRTa.Add("Revit " + uiapplication_0.Application.VersionNumber + "; gói " + rC2DPackage_1.Manifest.Version + "; profile " + rC2DPackage_1.BeamProfile.Id);
			A4aLfc0nRTa.Add("Family riêng: " + string_6 + "; thứ tự: " + string.Join(", ", (string?[])PSFLfmIrGaY) + ". Không tạo tổ hợp mặt cắt. QTO tắt.");
			return;
		}
		throw new InvalidOperationException("Chọn thư mục kết quả.");
	}

	public bool Step(UIApplication app)
	{
		if (vAsLfZMQYWH)
		{
			return true;
		}
		if (YexLf3wbWIH < ((Array)PSFLfmIrGaY).Length)
		{
			string S85PvrayOIS = (string)((object[])PSFLfmIrGaY)[YexLf3wbWIH];
			RC2DComponentInfo mpbMrZLfyCFkn6jyaDB10 = F7ZLfeAEWFB.Components.Single((RC2DComponentInfo c) => c.Code == S85PvrayOIS);
			string text = Path.Combine(uWILf91Ex74, mpbMrZLfyCFkn6jyaDB10.FamilyName + ".rfa");
			A4aLfc0nRTa.Add("Đang dựng " + mpbMrZLfyCFkn6jyaDB10.Code + " / " + mpbMrZLfyCFkn6jyaDB10.FamilyName + ".");
			FdLLfC4ER0R("Đang dựng " + mpbMrZLfyCFkn6jyaDB10.Code);
			try
			{
				CsHLfs0k3aA(app, mpbMrZLfyCFkn6jyaDB10, text);
			}
			catch (Exception ex)
			{
				A4aLfc0nRTa.Add("Chi tiết lỗi " + mpbMrZLfyCFkn6jyaDB10.Code + ": " + ex.ToString());
				throw;
			}
			nuhLfNm829p.Add(S85PvrayOIS, text);
			YexLf3wbWIH++;
			A4aLfc0nRTa.Add("Đã tạo và flex hình học: " + mpbMrZLfyCFkn6jyaDB10.FamilyName + " (" + YexLf3wbWIH + "/" + ((Array)PSFLfmIrGaY).Length + ").");
			FdLLfC4ER0R("Đang tạo");
			return false;
		}
		FdLLfC4ER0R("Đã sinh Family riêng; chờ nghiệm thu trực quan/lưu-mở lại");
		Directory.Move(uWILf91Ex74, H0DLfxrGWi2);
		vAsLfZMQYWH = true;
		A4aLfc0nRTa.Add("Đã xuất: " + H0DLfxrGWi2);
		if (Rh2LfTnOD1M != null)
		{
			if (!Rh2LfTnOD1M.IsValidObject || app.ActiveUIDocument?.Document != Rh2LfTnOD1M)
			{
				throw new InvalidOperationException("Project hiện hành đã thay đổi. RFA đã xuất; chưa nạp project.");
			}
			using (Transaction transaction = new Transaction(Rh2LfTnOD1M, "Nạp thư viện RC 2D - M1"))
			{
				transaction.Start();
				AFULfLnJ6M9(transaction);
				string[] pSFLfmIrGaY = (string[])PSFLfmIrGaY;
				foreach (string key in pSFLfmIrGaY)
				{
					string text2 = Path.Combine(H0DLfxrGWi2, Path.GetFileName(nuhLfNm829p[key]));
					if (!Rh2LfTnOD1M.LoadFamily(text2, new p1Z69EPvBGWiM0IgodiH(), out var family) || family == null)
					{
						throw new InvalidOperationException("Không nạp được hoặc trùng Family: " + text2);
					}
				}
				if (transaction.Commit() != TransactionStatus.Committed)
				{
					throw new InvalidOperationException("Revit không chấp nhận transaction nạp Family.");
				}
			}
			A4aLfc0nRTa.Add("Đã nạp " + ((Array)PSFLfmIrGaY).Length + " Family vào project (một bước Undo).");
		}
		FdLLfC4ER0R("Hoàn tất sinh; chờ nghiệm thu trực quan/lưu-mở lại");
		return true;
	}

	private void CsHLfs0k3aA(UIApplication uiapplication_0, RC2DComponentInfo rC2DComponentInfo_0, string string_4)
	{
		string sharedParametersFilename = uiapplication_0.Application.SharedParametersFilename;
		Document mQLPv05kYji = null;
		try
		{
			uiapplication_0.Application.SharedParametersFilename = Path.Combine(uWILf91Ex74, "HT_RC_SharedParameters.txt");
			DefinitionFile definitionFile = uiapplication_0.Application.OpenSharedParameterFile() ?? throw new InvalidOperationException("Revit không đọc được Shared Parameters.");
			Dictionary<Guid, ExternalDefinition> dictionary = new Dictionary<Guid, ExternalDefinition>();
			foreach (DefinitionGroup group in definitionFile.Groups)
			{
				foreach (ExternalDefinition definition in group.Definitions)
				{
					dictionary.Add(definition.GUID, definition);
				}
			}
			Document document = uiapplication_0.Application.NewFamilyDocument(X99LfMsamGN);
			if (document != null)
			{
				mQLPv05kYji = document;
				Dictionary<string, FamilySymbol> DNmPvfwtfrs = new Dictionary<string, FamilySymbol>();
				Func<string, FamilySymbol> func_ = (string code) =>
				{
					if (!DNmPvfwtfrs.TryGetValue(code, out var value))
					{
						if (!mQLPv05kYji.LoadFamily(nuhLfNm829p[code], out var family) || family == null)
						{
							throw new InvalidOperationException("Không nạp được Family con " + code);
						}
						value = (FamilySymbol)mQLPv05kYji.GetElement(family.GetFamilySymbolIds().First());
						DNmPvfwtfrs.Add(code, value);
						return value;
					}
					return value;
				};
				RC2DFamilyBuilder rC2DFamilyBuilder;
				using (Transaction transaction = new Transaction(mQLPv05kYji, "Dựng RC 2D " + rC2DComponentInfo_0.Code))
				{
					transaction.Start();
					AFULfLnJ6M9(transaction);
					rC2DFamilyBuilder = new RC2DFamilyBuilder(mQLPv05kYji, F7ZLfeAEWFB, rC2DComponentInfo_0, dictionary);
					RC2DFamilyParameterWriter.xlKL2kPf5ey(rC2DFamilyBuilder, rC2DComponentInfo_0.Code, hj3LflwtxSk, func_);
					rC2DFamilyBuilder.YUyL2IbPA2I();
					if (transaction.Commit() != TransactionStatus.Committed)
					{
						throw new InvalidOperationException("Revit từ chối ràng buộc Family " + rC2DComponentInfo_0.Code);
					}
				}
				rC2DFamilyBuilder.d5uL2SoomI8(A4aLfc0nRTa);
				A4aLfc0nRTa.Add("Đã kiểm tra hình học sau commit; bắt đầu kiểm tra flex " + rC2DComponentInfo_0.Code + ".");
				FdLLfC4ER0R("Đang kiểm tra flex " + rC2DComponentInfo_0.Code);
				CJKLfHjTqdK(rC2DFamilyBuilder, rC2DComponentInfo_0.Code);
				A4aLfc0nRTa.Add("Đã kiểm tra flex " + rC2DComponentInfo_0.Code + "; chuẩn bị lưu RFA.");
				using SaveAsOptions options = new SaveAsOptions
				{
					OverwriteExistingFile = false,
					MaximumBackups = 1
				};
				mQLPv05kYji.SaveAs(string_4, options);
				return;
			}
			throw new InvalidOperationException("Không tạo được Family Document.");
		}
		finally
		{
			try
			{
				if (mQLPv05kYji != null && mQLPv05kYji.IsValidObject)
				{
					mQLPv05kYji.Close(saveModified: false);
				}
			}
			finally
			{
				uiapplication_0.Application.SharedParametersFilename = sharedParametersFilename;
			}
		}
	}

	private void CJKLfHjTqdK(RC2DFamilyBuilder bspdg2L2DR33L1kC3r33_0, string string_4)
	{
		if (string_4 == "SEC_RECT")
		{
			double valueOrDefault = bspdg2L2DR33L1kC3r33_0.Manager.CurrentType.AsDouble(bspdg2L2DR33L1kC3r33_0.Parameters["HT_B"]).GetValueOrDefault();
			double valueOrDefault2 = bspdg2L2DR33L1kC3r33_0.Manager.CurrentType.AsDouble(bspdg2L2DR33L1kC3r33_0.Parameters["HT_H"]).GetValueOrDefault();
			(double, double)[] array = new (double, double)[5]
			{
				(valueOrDefault * 0.75, valueOrDefault2),
				(valueOrDefault, valueOrDefault2 * 0.75),
				(valueOrDefault * 1.25, valueOrDefault2 * 1.25),
				(valueOrDefault * 0.5, valueOrDefault2 * 0.5),
				(valueOrDefault, valueOrDefault2)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(double, double) tuple = array[i];
				using (Transaction transaction = new Transaction(bspdg2L2DR33L1kC3r33_0.Document, "Flex SEC_RECT có commit"))
				{
					transaction.Start();
					AFULfLnJ6M9(transaction);
					bspdg2L2DR33L1kC3r33_0.Manager.Set(bspdg2L2DR33L1kC3r33_0.Parameters["HT_B"], tuple.Item1);
					bspdg2L2DR33L1kC3r33_0.Manager.Set(bspdg2L2DR33L1kC3r33_0.Parameters["HT_H"], tuple.Item2);
					bspdg2L2DR33L1kC3r33_0.YUyL2IbPA2I();
					if (transaction.Commit() != TransactionStatus.Committed)
					{
						throw new InvalidOperationException("Revit từ chối commit kích thước SEC_RECT.");
					}
				}
				bspdg2L2DR33L1kC3r33_0.pPuL2fi06NJ();
				A4aLfc0nRTa.Add("SEC_RECT flex commit đạt: B=" + UnitUtils.ConvertFromInternalUnits(tuple.Item1, UnitTypeId.Millimeters) + ", H=" + UnitUtils.ConvertFromInternalUnits(tuple.Item2, UnitTypeId.Millimeters) + " mm.");
			}
			return;
		}
		using Transaction transaction2 = new Transaction(bspdg2L2DR33L1kC3r33_0.Document, "Kiểm tra flex RC 2D");
		transaction2.Start();
		try
		{
			foreach (KeyValuePair<string, FamilyParameter> parameter in bspdg2L2DR33L1kC3r33_0.Parameters)
			{
				string key = parameter.Key;
				FamilyParameter value = parameter.Value;
				if (value.IsDeterminedByFormula || !value.Definition.GetDataType().Equals(SpecTypeId.Length))
				{
					continue;
				}
				double num = bspdg2L2DR33L1kC3r33_0.Manager.CurrentType.AsDouble(value) ?? throw new InvalidOperationException("Tham số chưa có giá trị: " + key);
				if (num != 0.0)
				{
					double[] array2 = new double[2] { 0.95, 1.05 };
					foreach (double num2 in array2)
					{
						bspdg2L2DR33L1kC3r33_0.Manager.Set(value, num * num2);
						bspdg2L2DR33L1kC3r33_0.YUyL2IbPA2I();
					}
					bspdg2L2DR33L1kC3r33_0.Manager.Set(value, num);
					bspdg2L2DR33L1kC3r33_0.YUyL2IbPA2I();
				}
			}
			if (string_4 == "BAR_ROW")
			{
				bspdg2L2DR33L1kC3r33_0.Manager.Set(bspdg2L2DR33L1kC3r33_0.Parameters["HT_Width"], RC2DFamilyBuilder.c3iL2G6hxGj(4000.0));
				int[] array3 = new int[4] { 1, 4, 7, 40 };
				foreach (int num3 in array3)
				{
					bspdg2L2DR33L1kC3r33_0.Manager.Set(bspdg2L2DR33L1kC3r33_0.Parameters["HT_Bar_Count"], num3);
					bspdg2L2DR33L1kC3r33_0.YUyL2IbPA2I();
					if (new FilteredElementCollector(bspdg2L2DR33L1kC3r33_0.Document).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>().Count((FamilyInstance familyInstance) => familyInstance.LookupParameter("HT_Show_Component").AsInteger() == 1) != num3)
					{
						throw new InvalidOperationException("Flex test: số thanh hiển thị không khớp.");
					}
				}
			}
			string[] array4 = new string[2] { "Start", "End" };
			foreach (string text in array4)
			{
				string key2 = "HT_Hook_" + text + "_Angle_deg";
				if (!bspdg2L2DR33L1kC3r33_0.Parameters.TryGetValue(key2, out var value2))
				{
					continue;
				}
				int[] array3 = new int[4] { 0, 90, 135, 180 };
				foreach (int num5 in array3)
				{
					bspdg2L2DR33L1kC3r33_0.Manager.Set(value2, (double)num5);
					bspdg2L2DR33L1kC3r33_0.YUyL2IbPA2I();
					int[] array5 = new int[3] { 90, 135, 180 };
					for (int num6 = 0; num6 < array5.Length; num6++)
					{
						int num7 = array5[num6];
						if (bspdg2L2DR33L1kC3r33_0.Manager.CurrentType.AsInteger(bspdg2L2DR33L1kC3r33_0.Parameters["HT_Show_" + text + "Hook" + num7]) != ((num5 == num7) ? ((int?)1) : ((int?)0)))
						{
							throw new InvalidOperationException("Flex test: nhánh móc không đúng góc.");
						}
					}
				}
			}
		}
		finally
		{
			transaction2.RollBack();
		}
	}

	public void GQqLfUAN5mK(string string_4)
	{
		A4aLfc0nRTa.Add(string_4);
		FdLLfC4ER0R(vAsLfZMQYWH ? "Đã xuất RFA; thao tác sau xuất bị dừng" : "Dừng; staging chưa công bố");
	}

	private void AFULfLnJ6M9(Transaction transaction_0)
	{
		transaction_0.SetFailureHandlingOptions(transaction_0.GetFailureHandlingOptions().SetFailuresPreprocessor(new z0AXScPvG5lG0mqI0vWg(A4aLfc0nRTa)).SetClearAfterRollback(bFlag: true));
	}

	private void FdLLfC4ER0R(string string_4)
	{
		File.WriteAllText(Path.Combine(vAsLfZMQYWH ? H0DLfxrGWi2 : uWILf91Ex74, "generation-report.json"), JsonConvert.SerializeObject(new
		{
			status = string_4,
			selected_component = weZLfjuDCPg,
			profile_id = F7ZLfeAEWFB.BeamProfile.Id,
			completed = YexLf3wbWIH,
			total_supported = ((Array)PSFLfmIrGaY).Length,
			generation_mode = "STANDALONE_FAMILY",
			planned_components = (string[])PSFLfmIrGaY,
			catalog_total = F7ZLfeAEWFB.Components.Count,
			visual_acceptance = false,
			reopen_acceptance = false,
			qto_enabled = false,
			messages = A4aLfc0nRTa
		}, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	[CompilerGenerated]
	private bool kqPLfifJM8Z(RC2DComponentInfo rC2DComponentInfo_0)
	{
		return ((IEnumerable<string>)PSFLfmIrGaY).Contains(rC2DComponentInfo_0.Code);
	}

	internal static bool cbfAhtw5ZvxKRjdtL4dO()
	{
		return bepwrrw53jglEnkv5QeZ == null;
	}
}
