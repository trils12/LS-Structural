#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Autodesk.Revit.UI;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class EtabsModelExporter
{
	public class licZQ1BNdIEm44rF55kJ
	{
		[CompilerGenerated]
		private string MJJBNpLI5IV;

		[CompilerGenerated]
		private string il3BNtJFHBM;

		[CompilerGenerated]
		private double h9fBNzMecc3;

		[CompilerGenerated]
		private double guGBcVuIJ9t;

		internal static object mQVh7hIPYLtAfBr1pnqv;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return MJJBNpLI5IV;
			}
			[CompilerGenerated]
			set
			{
				MJJBNpLI5IV = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return il3BNtJFHBM;
			}
			[CompilerGenerated]
			set
			{
				il3BNtJFHBM = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return h9fBNzMecc3;
			}
			[CompilerGenerated]
			set
			{
				h9fBNzMecc3 = value;
			}
		}

		public double Elevation
		{
			[CompilerGenerated]
			get
			{
				return guGBcVuIJ9t;
			}
			[CompilerGenerated]
			set
			{
				guGBcVuIJ9t = value;
			}
		}

		internal static bool Ss67CtIPdqrFwFsXup7i()
		{
			return mQVh7hIPYLtAfBr1pnqv == null;
		}
	}

	public class fhomrHBcnMqjpvjpNmvF
	{
		[CompilerGenerated]
		private string IbRBcsgMjLH;

		[CompilerGenerated]
		private string h1oBcHRP3XN;

		[CompilerGenerated]
		private double MJHBcUrDMSp;

		internal static object BOTBtdIPtO2JZdkbVaiw;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return IbRBcsgMjLH;
			}
			[CompilerGenerated]
			set
			{
				IbRBcsgMjLH = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return h1oBcHRP3XN;
			}
			[CompilerGenerated]
			set
			{
				h1oBcHRP3XN = value;
			}
		}

		public double Elevation
		{
			[CompilerGenerated]
			get
			{
				return MJHBcUrDMSp;
			}
			[CompilerGenerated]
			set
			{
				MJHBcUrDMSp = value;
			}
		}

		internal static bool p89h8iIPzKah9XZBHdId()
		{
			return BOTBtdIPtO2JZdkbVaiw == null;
		}
	}

	public class A7YQUxBcL5hE4kEh7dlL
	{
		[CompilerGenerated]
		private string lFSBcCRTIZf;

		[CompilerGenerated]
		private double CYIBcit2t90;

		[CompilerGenerated]
		private double FIqBcea1ong;

		internal static object UFmVs4IRnd0kap93lEpP;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return lFSBcCRTIZf;
			}
			[CompilerGenerated]
			set
			{
				lFSBcCRTIZf = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return CYIBcit2t90;
			}
			[CompilerGenerated]
			set
			{
				CYIBcit2t90 = value;
			}
		}

		public double Elevation
		{
			[CompilerGenerated]
			get
			{
				return FIqBcea1ong;
			}
			[CompilerGenerated]
			set
			{
				FIqBcea1ong = value;
			}
		}

		internal static bool YIgnY8IRsjmRTmEhnmNF()
		{
			return UFmVs4IRnd0kap93lEpP == null;
		}
	}

	private readonly string Ps8jDQCTEG2;

	private readonly int JN8jD6b0rw0;

	private cOAPI b0yjDr5xacB;

	private cSapModel wEOjDXMa9am;

	private static object rhTXGH6IjddcULYsfJ56;

	public EtabsModelExporter(string string_1, int int_1 = 0)
	{
		Ps8jDQCTEG2 = string_1;
		JN8jD6b0rw0 = int_1;
	}

	public EtabsExportResult Export(EtabsExportData data, bool isAppendMode = false)
	{
		try
		{
			string path = bsUjJzR3kfO();
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
		EtabsExportResult etabsExportResult = new EtabsExportResult();
		string text = "";
		try
		{
			text = "Buoc 1: ConnectOrLaunchEtabs";
			Log(text);
			beLjDC5A5f3();
			if (wEOjDXMa9am == null)
			{
				throw new InvalidOperationException("Ket noi ETABS thanh cong nhung _sapModel = null. Kiem tra phien ban ETABS.");
			}
			if (!isAppendMode)
			{
				text = "Buoc 2: InitializeNewModel";
				Log(text);
				InitializeNewModel();
				text = "Buoc 3: DefineGridsAndStories";
				Log($"{text} - Grids={data.Grids?.Count ?? 0}, Stories={data.Stories?.Count ?? 0}");
				yl2jDeMqI7U(data, etabsExportResult);
			}
			else
			{
				text = "AppendMode: UnlockAndPrepare";
				Log(text);
				try
				{
					if (wEOjDXMa9am.GetModelIsLocked())
					{
						Log("[AppendMode] Mo hinh ETABS dang bi khoa (Locked). Tu dong mo khoa de ghep...");
						wEOjDXMa9am.SetModelIsLocked(Lockit: false);
					}
				}
				catch (Exception ex)
				{
					Log("[AppendMode] Kiem tra lock: " + ex.Message);
				}
				wEOjDXMa9am.SetPresentUnits(eUnits.kN_m_C);
				Log("[AppendMode] Giu nguyen he mo hinh ETABS goc. Kiem tra bo sung Story tren dinh...");
				miVjDxbAjSu(data, etabsExportResult);
			}
			text = "Buoc 4: DefineMaterials";
			Log($"{text} - Materials={data.Materials?.Count ?? 0}");
			JnVjDmlUHjU(data, etabsExportResult, isAppendMode);
			text = "Buoc 5: DefineFrameSections";
			Log($"{text} - Sections={data.FrameSections?.Count ?? 0}");
			nr9jDjGXtBW(data, etabsExportResult, isAppendMode);
			text = "Buoc 6: DefineAreaSections";
			Log($"{text} - Sections={data.AreaSections?.Count ?? 0}");
			FaujDNmMSOo(data, etabsExportResult, isAppendMode);
			text = "Buoc 7: CreateFrames";
			Log($"{text} - Frames={data.Frames?.Count ?? 0}");
			WhEjDcScRld(data, etabsExportResult, isAppendMode);
			text = "Buoc 8: CreateAreas";
			Log($"{text} - Areas={data.Areas?.Count ?? 0}");
			J84jDTeelN7(data, etabsExportResult, isAppendMode);
			text = "Buoc 9: DefineLoadPatterns";
			Log($"{text} - LoadCases={data.LoadCases?.Count ?? 0}");
			v7SjD38Jg0d(data, etabsExportResult, isAppendMode);
			text = "Buoc 10: DefineLoadCombinations";
			Log($"{text} - Combos={data.LoadCombos?.Count ?? 0}");
			BuSjDPWPCvA(data, etabsExportResult, isAppendMode);
			text = "Buoc 11: UpdateLoadAssignmentNames";
			Log($"{text} - Loads={data.LoadAssignments?.Count ?? 0}");
			c0ojDJ996al(data);
			text = "Buoc 12: AssignLoads";
			Log(text);
			JpRjDDDm1b7(data, etabsExportResult);
			text = "RefreshView";
			Log(text);
			wEOjDXMa9am.View.RefreshView(0, Zoom: false);
			etabsExportResult.Success = true;
			Log("Export hoan tat thanh cong!");
		}
		catch (Exception ex2)
		{
			etabsExportResult.Success = false;
			string text2 = "Export failed tai [" + text + "]: " + ex2.Message;
			etabsExportResult.Errors.Add(text2);
			Log("[ERROR] " + text2 + "\n" + ex2.StackTrace);
		}
		if (etabsExportResult.Warnings.Count <= 0)
		{
			Log("=== Khong co canh bao nao ===");
		}
		else
		{
			Log($"=== {etabsExportResult.Warnings.Count} CANH BAO ===");
			foreach (string warning in etabsExportResult.Warnings)
			{
				Log("  [WARN] " + warning);
			}
		}
		return etabsExportResult;
	}

	public static string bsUjJzR3kfO()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return Path.Combine(text, "EtabsExport.log");
		}
		catch
		{
			return Path.Combine(Path.GetTempPath(), "EtabsExport.log");
		}
	}

	public static void Log(string message)
	{
		Trace.WriteLine("[EtabsExport] " + message);
		try
		{
			File.AppendAllText(bsUjJzR3kfO(), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\r\n", Encoding.UTF8);
		}
		catch
		{
		}
	}

	public bool hNnjDVry4BQ(string string_1)
	{
		try
		{
			if (wEOjDXMa9am == null)
			{
				return false;
			}
			return wEOjDXMa9am.File.Save(string_1) == 0;
		}
		catch
		{
			return false;
		}
	}

	public List<string> qopjDn3Xur6()
	{
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject != null)
			{
				if (activeComObject is cOAPI { SapModel: var sapModel })
				{
					if (sapModel != null)
					{
						int NumberNames = 0;
						string[] MyName = null;
						sapModel.PropMaterial.GetNameList(ref NumberNames, ref MyName);
						if (MyName == null || MyName.Length == 0)
						{
							return new List<string>();
						}
						return new List<string>(MyName);
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public List<string> VaxjDsKbUOg()
	{
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject != null)
			{
				if (activeComObject is cOAPI { SapModel: var sapModel })
				{
					if (sapModel != null)
					{
						int NumberNames = 0;
						string[] MyName = null;
						sapModel.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
						if (MyName == null || MyName.Length == 0)
						{
							return new List<string>();
						}
						return new List<string>(MyName);
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public List<A7YQUxBcL5hE4kEh7dlL> g9njDHjk5Wg()
	{
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject != null)
			{
				if (activeComObject is cOAPI { SapModel: var sapModel })
				{
					if (sapModel != null)
					{
						eUnits presentUnits = sapModel.GetPresentUnits();
						sapModel.SetPresentUnits(eUnits.kN_m_C);
						int NumberStories = 0;
						string[] StoryNames = null;
						double[] StoryElevations = null;
						double[] StoryHeights = null;
						bool[] IsMasterStory = null;
						string[] SimilarToStory = null;
						bool[] SpliceAbove = null;
						double[] SpliceHeight = null;
						int[] color = null;
						double BaseElevation = 0.0;
						sapModel.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
						sapModel.SetPresentUnits(presentUnits);
						List<A7YQUxBcL5hE4kEh7dlL> list = new List<A7YQUxBcL5hE4kEh7dlL>();
						for (int i = 0; i < NumberStories; i++)
						{
							list.Add(new A7YQUxBcL5hE4kEh7dlL
							{
								Name = StoryNames[i],
								Height = StoryHeights[i],
								Elevation = StoryElevations[i]
							});
						}
						return list;
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public bool SRYjDURT7b0(out double double_0, out double double_1, out double double_2, out string string_1, out string string_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		string_1 = string.Empty;
		string_2 = string.Empty;
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am != null)
			{
				eUnits presentUnits = wEOjDXMa9am.GetPresentUnits();
				wEOjDXMa9am.SetPresentUnits(eUnits.kN_m_C);
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (wEOjDXMa9am.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0 || ObjectType == null || ObjectName == null)
				{
					wEOjDXMa9am.SetPresentUnits(presentUnits);
					string_2 = "Chua chon doi tuong nao tren ETABS. Vui long click chon 1 Nut (Point/Joint) tren ETABS.";
					return false;
				}
				string text = null;
				for (int i = 0; i < NumberItems; i++)
				{
					if (i < ObjectType.Length && ObjectType[i] == 1 && i < ObjectName.Length)
					{
						text = ObjectName[i];
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					int coordCartesian = wEOjDXMa9am.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Z);
					wEOjDXMa9am.SetPresentUnits(presentUnits);
					if (coordCartesian == 0)
					{
						double_0 = Math.Round(X, 4);
						double_1 = Math.Round(Y, 4);
						double_2 = Math.Round(Z, 4);
						string_1 = text;
						return true;
					}
					string_2 = $"Khong doc duoc toa do Nut '{text}' tren ETABS (ret={coordCartesian}).";
					return false;
				}
				wEOjDXMa9am.SetPresentUnits(presentUnits);
				string_2 = "Cac doi tuong dang chon tren ETABS khong chua Nut (Point). Vui long chon dung 1 Nut tren ETABS.";
				return false;
			}
			string_2 = "Khong the ket noi vao ETABS dang mo.";
			return false;
		}
		catch (Exception ex)
		{
			string_2 = ex.Message;
			return false;
		}
	}

	public List<string> I4VjDLwHZQQ(string string_1)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(string_1) || !File.Exists(string_1))
		{
			string_1 = gXJjDiPMRUQ();
		}
		if (string.IsNullOrEmpty(string_1) || !File.Exists(string_1))
		{
			return list;
		}
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am.File.OpenFile(string_1) != 0)
			{
				return list;
			}
			int NumberNames = 0;
			string[] MyName = null;
			wEOjDXMa9am.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null && MyName.Length != 0)
			{
				list.AddRange(MyName);
			}
			wEOjDXMa9am.InitializeNewModel(eUnits.kN_m_C);
			wEOjDXMa9am.File.NewBlank();
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[EtabsExportService] ReadMaterialsFromTemplate: " + ex.Message);
		}
		return list;
	}

	private void beLjDC5A5f3()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		if (JN8jD6b0rw0 > 0)
		{
			try
			{
				Log($"[Connect] Thu ket noi vao ETABS PID={JN8jD6b0rw0} qua cHelper.GetObjectProcess...");
				Helper obj = new Helper();
				MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					object obj2 = method.Invoke(obj, new object[2] { "CSI.ETABS.API.ETABSObject", JN8jD6b0rw0 });
					if (obj2 != null)
					{
						b0yjDr5xacB = obj2 as cOAPI;
						if (b0yjDr5xacB != null)
						{
							wEOjDXMa9am = b0yjDr5xacB.SapModel;
							if (wEOjDXMa9am != null)
							{
								Log($"[Connect] Ket noi thanh cong vao ETABS dang chay (PID={JN8jD6b0rw0}).");
								return;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log($"[Connect] GetObjectProcess (PID={JN8jD6b0rw0}) that bai: {ex.Message}");
			}
		}
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject != null)
			{
				b0yjDr5xacB = activeComObject as cOAPI;
				if (b0yjDr5xacB != null)
				{
					wEOjDXMa9am = b0yjDr5xacB.SapModel;
					if (wEOjDXMa9am != null)
					{
						Log("[Connect] Ket noi thanh cong vao instance ETABS active qua ROT.");
						return;
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Log("[Connect] ROT attach that bai: " + ex2.Message);
		}
		if (string.IsNullOrEmpty(Ps8jDQCTEG2) || !File.Exists(Ps8jDQCTEG2))
		{
			throw new InvalidOperationException("Không tìm thấy mục tiêu ETABS hợp lệ để kết nối hoặc khởi động.\nVui lòng kiểm tra lại danh sách 'Mục tiêu' trên thanh công cụ.");
		}
		try
		{
			Log("[Connect] Khoi dong ETABS moi tu: " + Ps8jDQCTEG2);
			cHelper cHelper2 = new Helper();
			b0yjDr5xacB = cHelper2.CreateObject(Ps8jDQCTEG2);
			if (b0yjDr5xacB == null)
			{
				throw new InvalidOperationException("Không thể khởi tạo đối tượng ETABS OAPI từ đường dẫn:\n" + Ps8jDQCTEG2 + "\n\nNguyên nhân thường gặp: Windows chưa đăng ký COM OAPI của ETABS.\nCách khắc phục:\n1. Mở thư mục cài đặt ETABS (" + Path.GetDirectoryName(Ps8jDQCTEG2) + ")\n2. Nhấp chuột phải vào 'RegisterETABS.exe' -> chọn 'Run as administrator'\n3. Thử lại sau khi hoàn tất.");
			}
			b0yjDr5xacB.ApplicationStart();
			wEOjDXMa9am = b0yjDr5xacB.SapModel;
			if (wEOjDXMa9am == null)
			{
				throw new InvalidOperationException("Khởi động ETABS thành công nhưng không thể lấy SapModel.");
			}
			Log("[Connect] Khoi dong ETABS moi thanh cong.");
		}
		catch (COMException ex3)
		{
			throw new InvalidOperationException($"Lỗi COM khi kết nối ETABS (0x{ex3.ErrorCode:X8}): {ex3.Message}\n\n" + "Vui lòng chạy 'RegisterETABS.exe' với quyền Administrator trong thư mục cài đặt ETABS.", ex3);
		}
	}

	private string gXJjDiPMRUQ()
	{
		if (!string.IsNullOrEmpty(Ps8jDQCTEG2) && File.Exists(Ps8jDQCTEG2))
		{
			string directoryName = Path.GetDirectoryName(Ps8jDQCTEG2);
			string text = Path.Combine(directoryName, "E22template.edb");
			if (File.Exists(text))
			{
				return text;
			}
			string text2 = Path.Combine(directoryName, "E22template.EDB");
			if (File.Exists(text2))
			{
				return text2;
			}
		}
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (!string.IsNullOrEmpty(location))
			{
				string directoryName2 = Path.GetDirectoryName(location);
				string[] array = new string[4]
				{
					Path.Combine(directoryName2, "Template", "E22template.edb"),
					Path.Combine(directoryName2, "Template", "E22template.EDB"),
					Path.Combine(directoryName2, "Features", "Modeling", "AnalyticalModel", "RevitExportEtabs", "Template", "E22template.edb"),
					Path.Combine(directoryName2, "Features", "Modeling", "AnalyticalModel", "RevitExportEtabs", "Template", "E22template.EDB")
				};
				foreach (string text3 in array)
				{
					if (File.Exists(text3))
					{
						return text3;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void InitializeNewModel()
	{
		string text = gXJjDiPMRUQ();
		Log("[InitModel] Template path: " + (text ?? "None (using NewBlank)"));
		if (!string.IsNullOrEmpty(text))
		{
			if (wEOjDXMa9am.File.OpenFile(text) != 0)
			{
				throw new InvalidOperationException("Khong the mo file template: " + text);
			}
			try
			{
				wEOjDXMa9am.SelectObj.All();
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				wEOjDXMa9am.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
				if (NumberItems > 0 && ObjectType != null && ObjectName != null)
				{
					for (int i = 0; i < NumberItems && i < ObjectType.Length && i < ObjectName.Length; i++)
					{
						if (ObjectType[i] != 2)
						{
							if (ObjectType[i] != 3)
							{
								if (ObjectType[i] == 1)
								{
									try
									{
										wEOjDXMa9am.PointObj.DeleteSpecialPoint(ObjectName[i]);
									}
									catch
									{
									}
								}
							}
							else
							{
								wEOjDXMa9am.AreaObj.Delete(ObjectName[i]);
							}
						}
						else
						{
							wEOjDXMa9am.FrameObj.Delete(ObjectName[i]);
						}
					}
				}
				wEOjDXMa9am.SelectObj.ClearSelection();
			}
			catch
			{
			}
			wEOjDXMa9am.SetPresentUnits(eUnits.kN_m_C);
		}
		else
		{
			if (wEOjDXMa9am.InitializeNewModel(eUnits.kN_m_C) != 0)
			{
				throw new InvalidOperationException("Khong the khoi tao mo hinh moi trong ETABS.");
			}
			if (wEOjDXMa9am.File.NewBlank() != 0)
			{
				throw new InvalidOperationException("Khong the tao file blank trong ETABS.");
			}
		}
	}

	private void yl2jDeMqI7U(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0)
	{
		try
		{
			if (etabsExportData_0.Stories.Count > 0)
			{
				EtabsStoryInfo GB5Bc9NqfiH = etabsExportData_0.Stories.FirstOrDefault((EtabsStoryInfo s) => s.IsBase) ?? etabsExportData_0.Stories.OrderBy((EtabsStoryInfo s) => s.Elevation).First();
				double elevation = GB5Bc9NqfiH.Elevation;
				List<EtabsStoryInfo> list = (from s in etabsExportData_0.Stories
					where s != GB5Bc9NqfiH
					orderby s.Elevation
					select s).ToList();
				if (list.Count != 0)
				{
					int count = list.Count;
					string[] StoryNames = new string[count];
					double[] StoryHeights = new double[count];
					bool[] IsMasterStory = new bool[count];
					string[] SimilarToStory = new string[count];
					bool[] SpliceAbove = new bool[count];
					double[] SpliceHeight = new double[count];
					int[] color = new int[count];
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					for (int num = 0; num < count; num++)
					{
						string text = w6sjDMJ3aDH(list[num].Name);
						if (hashSet.Contains(text))
						{
							int num2 = 2;
							while (hashSet.Contains($"{text}_{num2}"))
							{
								num2++;
							}
							text = $"{text}_{num2}";
						}
						hashSet.Add(text);
						StoryNames[num] = text;
						if (num == 0)
						{
							StoryHeights[num] = list[num].Elevation - elevation;
						}
						else
						{
							StoryHeights[num] = list[num].Elevation - list[num - 1].Elevation;
						}
						if (!(StoryHeights[num] > 0.0))
						{
							StoryHeights[num] = 0.1;
						}
						IsMasterStory[num] = true;
						SimilarToStory[num] = "";
						SpliceAbove[num] = false;
						SpliceHeight[num] = 0.0;
						color[num] = 0;
					}
					Log($"[StoryDebug] Goi SetStories_2 (lan 1 voi similarTo=''): baseElev={elevation}, numStories={count}, stories=[{string.Join(", ", StoryNames)}], heights=[{string.Join(", ", StoryHeights)}]");
					int num3 = wEOjDXMa9am.Story.SetStories_2(elevation, count, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
					Log($"[StoryDebug] SetStories_2 ret={num3}");
					if (num3 != 0)
					{
						for (int num4 = 0; num4 < count; num4++)
						{
							SimilarToStory[num4] = "None";
						}
						Log("[StoryDebug] Thu lai SetStories_2 (lan 2 voi similarTo='None')...");
						num3 = wEOjDXMa9am.Story.SetStories_2(elevation, count, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
						Log($"[StoryDebug] SetStories_2 lan 2 ret={num3}");
					}
					if (num3 == 0)
					{
						etabsExportResult_0.StoryCount = count;
					}
					else
					{
						Log($"[StoryDebug] SetStories_2 that bai (ret={num3}). Thu fallback sang DatabaseTables tu thich ung...");
						if (!hQHjDlg5Qpr(elevation, StoryNames, StoryHeights, IsMasterStory, SimilarToStory))
						{
							etabsExportResult_0.Warnings.Add($"Khong the thiet lap Stories trong ETABS (ret={num3}).");
						}
						else
						{
							etabsExportResult_0.StoryCount = count;
							Log("[StoryDebug] Tao Story qua DatabaseTables thanh cong!");
						}
					}
				}
				else
				{
					etabsExportResult_0.Warnings.Add("Chi co 1 tang (Base), khong tao stories.");
				}
			}
			if (etabsExportData_0.Grids.Count <= 0)
			{
				return;
			}
			try
			{
				List<EtabsGridInfo> list2 = (from g in etabsExportData_0.Grids
					where g.Direction == "X"
					orderby g.Coordinate
					select g).ToList();
				List<EtabsGridInfo> list3 = (from g in etabsExportData_0.Grids
					where g.Direction == "Y"
					orderby g.Coordinate
					select g).ToList();
				Log($"[GridDebug] Tong so luoi tu Revit: {etabsExportData_0.Grids.Count}");
				Log($"[GridDebug] Luoi X: {list2.Count}, Luoi Y: {list3.Count}");
				foreach (EtabsGridInfo grid in etabsExportData_0.Grids)
				{
					Log($"[GridDebug] Revit Grid: Name={grid.Name}, Direction={grid.Direction}, Coord={grid.Coordinate}");
				}
				string text2 = "G1";
				try
				{
					int NumberNames = 0;
					string[] MyName = null;
					int nameList = wEOjDXMa9am.GridSys.GetNameList(ref NumberNames, ref MyName);
					Log($"[GridDebug] GetNameList: ret={nameList}, count={NumberNames}");
					if (nameList == 0 && MyName != null && MyName.Length != 0)
					{
						text2 = MyName[0];
						Log("[GridDebug] GetNameList found systems: " + string.Join(", ", MyName));
					}
				}
				catch (Exception ex)
				{
					etabsExportResult_0.Warnings.Add("Khong the lay danh sach Grid System: " + ex.Message);
					Log("[GridDebug] GetNameList Exception: " + ex.Message);
				}
				Log("[GridDebug] Dung Grid System: " + text2);
				int value = wEOjDXMa9am.GridSys.SetGridSys(text2, 0.0, 0.0, 0.0);
				Log($"[GridDebug] SetGridSys(0,0,0): ret={value}");
				string text3 = "Grid Definitions - Grid Lines";
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				int tableForEditingArray = wEOjDXMa9am.DatabaseTables.GetTableForEditingArray(text3, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
				Log($"[GridDebug] retGetTable={tableForEditingArray}, numRecords={NumberRecords}");
				if (tableForEditingArray != 0 || FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
				{
					FieldsKeysIncluded = new string[6] { "Name", "LineType", "ID", "Ordinate", "Visible", "BubbleLoc" };
					NumberRecords = 0;
					TableData = new string[0];
					TableVersion = 0;
					Log("[GridDebug] Using default fallback fieldKeys because GetTableForEditingArray failed or returned empty.");
				}
				int num5 = FieldsKeysIncluded.Length;
				Log("[GridDebug] Fields: [" + string.Join(", ", FieldsKeysIncluded) + "]");
				int num6 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase));
				int num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("LineType", StringComparison.OrdinalIgnoreCase) || f.Equals("Line Type", StringComparison.OrdinalIgnoreCase));
				if (num7 < 0)
				{
					num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("LineType", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Line Type", StringComparison.OrdinalIgnoreCase) >= 0);
				}
				if (num7 < 0)
				{
					num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0);
				}
				int num8 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("ID", StringComparison.OrdinalIgnoreCase));
				int num9 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Ordinate", StringComparison.OrdinalIgnoreCase));
				if (num9 < 0)
				{
					num9 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Ordinate", StringComparison.OrdinalIgnoreCase) >= 0);
				}
				int num10 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Visible", StringComparison.OrdinalIgnoreCase));
				if (num10 < 0)
				{
					num10 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Visible", StringComparison.OrdinalIgnoreCase) >= 0);
				}
				int num11 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("BubbleLoc", StringComparison.OrdinalIgnoreCase) || f.Equals("Bubble Loc", StringComparison.OrdinalIgnoreCase) || f.Equals("BubbleLocation", StringComparison.OrdinalIgnoreCase));
				if (num11 < 0)
				{
					num11 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Bubble", StringComparison.OrdinalIgnoreCase) >= 0);
				}
				Log($"[GridDebug] Mapping indices: iName={num6}, iType={num7}, iID={num8}, iOrdinate={num9}, iVisible={num10}, iBubble={num11}");
				List<string[]> list4 = new List<string[]>();
				if (NumberRecords > 0 && TableData != null && num6 >= 0)
				{
					for (int num12 = 0; num12 < NumberRecords; num12++)
					{
						int num13 = num12 * num5;
						if (num13 + num5 <= TableData.Length && !string.Equals(TableData[num13 + num6], text2, StringComparison.OrdinalIgnoreCase))
						{
							string[] array = new string[num5];
							Array.Copy(TableData, num13, array, 0, num5);
							list4.Add(array);
						}
					}
				}
				Log($"[GridDebug] keptRows count={list4.Count}");
				int num14 = list2.Count + list3.Count;
				int num15 = list4.Count + num14;
				string[] TableData2 = new string[num15 * num5];
				int num16 = 0;
				foreach (string[] item in list4)
				{
					Array.Copy(item, 0, TableData2, num16, num5);
					num16 += num5;
				}
				foreach (EtabsGridInfo item2 in list2)
				{
					for (int num17 = 0; num17 < num5; num17++)
					{
						TableData2[num16 + num17] = "";
					}
					if (num6 >= 0)
					{
						TableData2[num16 + num6] = text2;
					}
					if (num7 >= 0)
					{
						TableData2[num16 + num7] = "X (Cartesian)";
					}
					if (num8 >= 0)
					{
						TableData2[num16 + num8] = item2.Name;
					}
					if (num9 >= 0)
					{
						TableData2[num16 + num9] = item2.Coordinate.ToString("F4", CultureInfo.InvariantCulture) + " m";
					}
					if (num10 >= 0)
					{
						TableData2[num16 + num10] = "Yes";
					}
					if (num11 >= 0)
					{
						TableData2[num16 + num11] = "End";
					}
					num16 += num5;
				}
				foreach (EtabsGridInfo item3 in list3)
				{
					for (int num18 = 0; num18 < num5; num18++)
					{
						TableData2[num16 + num18] = "";
					}
					if (num6 >= 0)
					{
						TableData2[num16 + num6] = text2;
					}
					if (num7 >= 0)
					{
						TableData2[num16 + num7] = "Y (Cartesian)";
					}
					if (num8 >= 0)
					{
						TableData2[num16 + num8] = item3.Name;
					}
					if (num9 >= 0)
					{
						TableData2[num16 + num9] = item3.Coordinate.ToString("F4", CultureInfo.InvariantCulture) + " m";
					}
					if (num10 >= 0)
					{
						TableData2[num16 + num10] = "Yes";
					}
					if (num11 >= 0)
					{
						TableData2[num16 + num11] = "Start";
					}
					num16 += num5;
				}
				Log($"[GridDebug] totalRows={num15}, tableData length={TableData2.Length}");
				int num19 = wEOjDXMa9am.DatabaseTables.SetTableForEditingArray(text3, ref TableVersion, ref FieldsKeysIncluded, num15, ref TableData2);
				Log($"[GridDebug] retSet={num19}");
				if (num19 == 0)
				{
					int NumFatalErrors = 0;
					int NumErrorMsgs = 0;
					int NumWarnMsgs = 0;
					int NumInfoMsgs = 0;
					string ImportLog = "";
					int num20 = wEOjDXMa9am.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
					Log($"[GridDebug] retApply={num20}, fatal={NumFatalErrors}, err={NumErrorMsgs}, log={ImportLog}");
					if (num20 != 0 || NumFatalErrors != 0)
					{
						string value2 = ((FieldsKeysIncluded != null) ? string.Join(", ", FieldsKeysIncluded) : "null");
						string text4 = $"Grid apply error: fatal={NumFatalErrors}, err={NumErrorMsgs}, log={ImportLog}\nFields in ETABS: [{value2}]";
						etabsExportResult_0.Warnings.Add(text4);
						try
						{
							TaskDialog.Show("HtStructural - Grid Sync Warning", text4);
							return;
						}
						catch
						{
							return;
						}
					}
					etabsExportResult_0.GridCount = etabsExportData_0.Grids.Count;
					return;
				}
				string value3 = ((FieldsKeysIncluded != null) ? string.Join(", ", FieldsKeysIncluded) : "null");
				string text5 = $"SetTable failed (ret={num19}), table='{text3}'\nFields in ETABS: [{value3}]";
				etabsExportResult_0.Warnings.Add(text5);
				try
				{
					TaskDialog.Show("HtStructural - Grid Sync Warning", text5);
				}
				catch
				{
				}
			}
			catch (Exception ex2)
			{
				etabsExportResult_0.Warnings.Add("Grid creation: " + ex2.Message);
				Log("[GridDebug] Exception: " + ex2.Message + "\n" + ex2.StackTrace);
				etabsExportResult_0.GridCount = 0;
			}
		}
		catch (Exception ex3)
		{
			etabsExportResult_0.Warnings.Add("Grid/Story: " + ex3.Message);
		}
	}

	private bool hQHjDlg5Qpr(double double_0, string[] string_1, double[] double_1, bool[] bool_0, string[] string_2)
	{
		try
		{
			string text = "Story Definitions - Story Data";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			int tableForEditingArray = wEOjDXMa9am.DatabaseTables.GetTableForEditingArray(text, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
			Log($"[StoryDebug] GetTableForEditingArray({text}): ret={tableForEditingArray}, numRecords={NumberRecords}");
			if (tableForEditingArray != 0 || FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
			{
				FieldsKeysIncluded = new string[9] { "Story", "Height", "Elevation", "MasterStory", "SimilarTo", "SpliceAbove", "SpliceHeight", "Color", "Tower" };
				TableVersion = 0;
			}
			int num = FieldsKeysIncluded.Length;
			Log("[StoryDebug] Story table fields: [" + string.Join(", ", FieldsKeysIncluded) + "]");
			int num2 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Story", StringComparison.OrdinalIgnoreCase) || f.Equals("Name", StringComparison.OrdinalIgnoreCase) || f.Equals("StoryName", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Story", StringComparison.OrdinalIgnoreCase) >= 0);
			int num3 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Height", StringComparison.OrdinalIgnoreCase));
			int num4 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Elevation", StringComparison.OrdinalIgnoreCase));
			int num5 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Master", StringComparison.OrdinalIgnoreCase) >= 0);
			int num6 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Similar", StringComparison.OrdinalIgnoreCase) >= 0);
			int num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("SpliceAbove", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Splice", StringComparison.OrdinalIgnoreCase) >= 0);
			int num8 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("SpliceHeight", StringComparison.OrdinalIgnoreCase) >= 0);
			int num9 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Color", StringComparison.OrdinalIgnoreCase));
			int num10 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Tower", StringComparison.OrdinalIgnoreCase));
			if (num2 < 0 || num3 < 0)
			{
				Log("[StoryDebug] Khong xac dinh duoc cot Story/Height trong DatabaseTables.");
				return false;
			}
			int num11 = string_1.Length;
			int num12 = num11 + 1;
			string[] TableData2 = new string[num12 * num];
			for (int num13 = 0; num13 < TableData2.Length; num13++)
			{
				TableData2[num13] = "";
			}
			double num14 = double_0;
			TableData2[num2] = "Base";
			TableData2[num3] = "0";
			if (num4 >= 0)
			{
				TableData2[num4] = num14.ToString("F4", CultureInfo.InvariantCulture);
			}
			if (num5 >= 0)
			{
				TableData2[num5] = "No";
			}
			if (num6 >= 0)
			{
				TableData2[num6] = "None";
			}
			if (num7 >= 0)
			{
				TableData2[num7] = "No";
			}
			if (num8 >= 0)
			{
				TableData2[num8] = "0";
			}
			if (num9 >= 0)
			{
				TableData2[num9] = "0";
			}
			if (num10 >= 0)
			{
				TableData2[num10] = "T1";
			}
			for (int num15 = 0; num15 < num11; num15++)
			{
				int num16 = num15 + 1;
				num14 += double_1[num15];
				TableData2[num16 * num + num2] = string_1[num15];
				TableData2[num16 * num + num3] = double_1[num15].ToString("F4", CultureInfo.InvariantCulture);
				if (num4 >= 0)
				{
					TableData2[num16 * num + num4] = num14.ToString("F4", CultureInfo.InvariantCulture);
				}
				if (num5 >= 0)
				{
					TableData2[num16 * num + num5] = ((!bool_0[num15]) ? "No" : "Yes");
				}
				if (num6 >= 0)
				{
					ref string reference = ref TableData2[num16 * num + num6];
					object obj;
					if (bool_0[num15])
					{
						obj = "None";
					}
					else
					{
						obj = (string.IsNullOrEmpty(string_2[num15]) ? "None" : string_2[num15]);
					}
					reference = (string)obj;
				}
				if (num7 >= 0)
				{
					TableData2[num16 * num + num7] = "No";
				}
				if (num8 >= 0)
				{
					TableData2[num16 * num + num8] = "0";
				}
				if (num9 >= 0)
				{
					TableData2[num16 * num + num9] = "0";
				}
				if (num10 >= 0)
				{
					TableData2[num16 * num + num10] = "T1";
				}
			}
			int num17 = wEOjDXMa9am.DatabaseTables.SetTableForEditingArray(text, ref TableVersion, ref FieldsKeysIncluded, num12, ref TableData2);
			Log($"[StoryDebug] SetTableForEditingArray ret={num17}");
			if (num17 == 0)
			{
				int NumFatalErrors = 0;
				int NumErrorMsgs = 0;
				int NumWarnMsgs = 0;
				int NumInfoMsgs = 0;
				string ImportLog = "";
				int num18 = wEOjDXMa9am.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
				Log($"[StoryDebug] ApplyEditedTables ret={num18}, fatal={NumFatalErrors}, err={NumErrorMsgs}, log={ImportLog}");
				return num18 == 0 && NumFatalErrors == 0 && NumErrorMsgs == 0;
			}
			return false;
		}
		catch (Exception ex)
		{
			Log("[StoryDebug] SetStoriesViaDatabaseTables Exception: " + ex.Message);
			return false;
		}
	}

	private static string w6sjDMJ3aDH(string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return "STORY";
		}
		string text = gRsjD9Ali30(string_1);
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = text;
		foreach (char c in text2)
		{
			if (!char.IsLetterOrDigit(c) && c != '_' && c != '-')
			{
				if (char.IsWhiteSpace(c))
				{
					stringBuilder.Append(' ');
				}
				else if (c != '.')
				{
					stringBuilder.Append('_');
				}
				else
				{
					stringBuilder.Append('_');
				}
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		string text3 = stringBuilder.ToString().Trim();
		while (text3.Contains("__"))
		{
			text3 = text3.Replace("__", "_");
		}
		while (text3.Contains("  "))
		{
			text3 = text3.Replace("  ", " ");
		}
		if (!string.IsNullOrEmpty(text3))
		{
			return text3;
		}
		return "STORY";
	}

	private static string gRsjD9Ali30(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			string text = string_1.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC).Replace("đ", "d")
				.Replace("Đ", "D");
		}
		return string_1;
	}

	private void miVjDxbAjSu(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0)
	{
		try
		{
			if (wEOjDXMa9am == null)
			{
				return;
			}
			int NumberStories = 0;
			string[] StoryNames = null;
			double[] StoryElevations = null;
			double[] StoryHeights = null;
			bool[] IsMasterStory = null;
			string[] SimilarToStory = null;
			bool[] SpliceAbove = null;
			double[] SpliceHeight = null;
			int[] color = null;
			double BaseElevation = 0.0;
			if (wEOjDXMa9am.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) != 0 || NumberStories == 0 || StoryElevations == null || StoryElevations.Length == 0)
			{
				Log("[AppendStories] Khong doc duoc stories tu ETABS hoac ETABS chua co story.");
				return;
			}
			double num = StoryElevations.Max();
			Log($"[AppendStories] ETABS dang co {NumberStories} tang, dinh cao nhat={num:F3}m");
			List<double> list = new List<double>();
			if (etabsExportData_0.Frames != null)
			{
				foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
				{
					if (Math.Abs(frame.Z1 - frame.Z2) >= 0.05 || !(frame.Z1 > num + 0.1))
					{
						if (!(frame.Z1 <= num + 0.1))
						{
							list.Add(Math.Round(frame.Z1, 3));
						}
						if (frame.Z2 > num + 0.1)
						{
							list.Add(Math.Round(frame.Z2, 3));
						}
					}
					else
					{
						list.Add(Math.Round(frame.Z1, 3));
					}
				}
			}
			if (etabsExportData_0.Areas != null)
			{
				foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
				{
					if (area.Z != null && area.Z.Length != 0)
					{
						double num2 = area.Z.Average();
						if (num2 > num + 0.1)
						{
							list.Add(Math.Round(num2, 3));
						}
					}
				}
			}
			if (list.Count != 0)
			{
				List<double> list2 = new List<double>();
				foreach (double O0dBcm9nkrZ in list.OrderBy((double x) => x))
				{
					if (!list2.Any((double existing) => Math.Abs(existing - O0dBcm9nkrZ) < 0.3))
					{
						list2.Add(O0dBcm9nkrZ);
					}
				}
				Log($"[AppendStories] Phat hien {list2.Count} cao do tang moi cao hon ETABS: [{string.Join(", ", list2.Select((double d) => d.ToString("F3")))}]");
				if (list2.Count == 0)
				{
					return;
				}
				HashSet<string> hashSet = new HashSet<string>(StoryNames, StringComparer.OrdinalIgnoreCase);
				List<string> list3 = new List<string>(StoryNames);
				List<double> list4 = new List<double>(StoryHeights);
				List<bool> list5 = new List<bool>(IsMasterStory);
				List<string> list6 = new List<string>(SimilarToStory);
				List<bool> list7 = new List<bool>(SpliceAbove);
				List<double> list8 = new List<double>(SpliceHeight);
				List<int> list9 = new List<int>(color);
				double num3 = num;
				int num4 = 0;
				for (int num5 = 0; num5 < list2.Count; num5++)
				{
					double num6 = list2[num5];
					double num7 = num6 - num3;
					if (!(num7 > 0.1))
					{
						num7 = 0.5;
					}
					string string_ = "ROOF";
					if (list2.Count > 1)
					{
						string_ = ((num5 != list2.Count - 1) ? $"STORY_{NumberStories + num5 + 1}" : "ROOF");
					}
					string text = w6sjDMJ3aDH(string_);
					if (hashSet.Contains(text))
					{
						int num8 = 2;
						while (hashSet.Contains($"{text}_{num8}"))
						{
							num8++;
						}
						text = $"{text}_{num8}";
					}
					hashSet.Add(text);
					list3.Add(text);
					list4.Add(Math.Round(num7, 4));
					list5.Add(item: true);
					list6.Add("");
					list7.Add(item: false);
					list8.Add(0.0);
					list9.Add(0);
					num3 = num6;
					num4++;
					Log($"[AppendStories] + Them Story: '{text}' (Height={num7:F3}m, Elevation={num6:F3}m)");
				}
				int count = list3.Count;
				string[] StoryNames2 = list3.ToArray();
				double[] StoryHeights2 = list4.ToArray();
				bool[] IsMasterStory2 = list5.ToArray();
				string[] SimilarToStory2 = list6.ToArray();
				bool[] SpliceAbove2 = list7.ToArray();
				double[] SpliceHeight2 = list8.ToArray();
				int[] color2 = list9.ToArray();
				int num9 = wEOjDXMa9am.Story.SetStories_2(BaseElevation, count, ref StoryNames2, ref StoryHeights2, ref IsMasterStory2, ref SimilarToStory2, ref SpliceAbove2, ref SpliceHeight2, ref color2);
				if (num9 != 0)
				{
					for (int num10 = 0; num10 < count; num10++)
					{
						SimilarToStory2[num10] = "None";
					}
					num9 = wEOjDXMa9am.Story.SetStories_2(BaseElevation, count, ref StoryNames2, ref StoryHeights2, ref IsMasterStory2, ref SimilarToStory2, ref SpliceAbove2, ref SpliceHeight2, ref color2);
				}
				if (num9 == 0)
				{
					Log($"[AppendStories] SetStories_2 thanh cong! Tong so tang hien tai: {count} (+{num4} tang moi)");
					etabsExportResult_0.StoryCount += num4;
					return;
				}
				Log($"[AppendStories] SetStories_2 that bai (ret={num9}), thu DatabaseTables...");
				if (!hQHjDlg5Qpr(BaseElevation, StoryNames2, StoryHeights2, IsMasterStory2, SimilarToStory2))
				{
					Log("[AppendStories] SetStoriesViaDatabaseTables cung that bai.");
					return;
				}
				Log($"[AppendStories] SetStoriesViaDatabaseTables thanh cong! Tong so tang: {count}");
				etabsExportResult_0.StoryCount += num4;
			}
			else
			{
				Log("[AppendStories] Khong co cau kien moi nao cao hon dinh ETABS. Giu nguyen he Story.");
			}
		}
		catch (Exception ex)
		{
			Log("[AppendStories] Exception: " + ex.Message);
		}
	}

	private void JnVjDmlUHjU(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		foreach (var item2 in new List<(string, double, double)>
		{
			("CB240-T", 240.0, 380.0),
			("CB300-T", 300.0, 440.0),
			("CB300-V", 300.0, 450.0),
			("CB400-V", 400.0, 570.0),
			("CB500-V", 500.0, 650.0),
			("CB600-V", 600.0, 710.0)
		})
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				wEOjDXMa9am.PropMaterial.GetNameList(ref NumberNames, ref MyName);
				if ((MyName == null || !Enumerable.Contains(MyName, item2.Item1)) && wEOjDXMa9am.PropMaterial.SetMaterial(item2.Item1, eMatType.Rebar) == 0)
				{
					double e = 200000000.0;
					double u = 0.3;
					double a = 1.2E-05;
					double temp = 76923076.92307693;
					wEOjDXMa9am.PropMaterial.SetMPIsotropic(item2.Item1, e, u, a, temp);
					wEOjDXMa9am.PropMaterial.SetWeightAndMass(item2.Item1, 1, 78.5);
					double num = item2.Item2 * 1000.0;
					double num2 = item2.Item3 * 1000.0;
					double eFy = num * 1.1;
					double eFu = num2 * 1.1;
					wEOjDXMa9am.PropMaterial.SetORebar(item2.Item1, num, num2, eFy, eFu, 0, 0, 0.0, 0.0, UseCaltransSSDefaults: false);
				}
			}
			catch (Exception ex)
			{
				Log("[DefineMaterials] Loi dinh nghia cot thep " + item2.Item1 + ": " + ex.Message);
			}
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			int NumberNames2 = 0;
			string[] MyName2 = null;
			wEOjDXMa9am.PropMaterial.GetNameList(ref NumberNames2, ref MyName2);
			if (MyName2 != null)
			{
				string[] array = MyName2;
				foreach (string item in array)
				{
					hashSet.Add(item);
				}
			}
		}
		catch
		{
		}
		foreach (EtabsMaterialInfo material in etabsExportData_0.Materials)
		{
			try
			{
				if (!bool_0 || !hashSet.Contains(material.Name))
				{
					string type = material.Type;
					eMatType eMatType2 = ((type == "Concrete") ? eMatType.Concrete : ((type == "Steel") ? eMatType.Steel : eMatType.NoDesign));
					int num3 = wEOjDXMa9am.PropMaterial.SetMaterial(material.Name, eMatType2);
					Log($"[Materials] SetMaterial('{material.Name}', {material.Type}) -> ret={num3}");
					if (num3 != 0)
					{
						etabsExportResult_0.Warnings.Add("Material '" + material.Name + "': SetMaterial failed.");
						continue;
					}
					double num4 = material.E;
					double num5 = material.Poisson;
					double value = material.UnitWeight;
					double a2 = 1E-05;
					double num6 = material.Fc;
					string text = material.Name.ToUpper().Replace(" ", "");
					if (eMatType2 == eMatType.Concrete)
					{
						switch (text)
						{
						case "B25":
							num4 = 30000000.0;
							num5 = 0.2;
							value = 24.525;
							a2 = 1E-05;
							num6 = 25.0;
							break;
						case "B30":
							num4 = 32500000.0;
							num5 = 0.2;
							value = 24.525;
							a2 = 1E-05;
							num6 = 30.0;
							break;
						case "B22.5":
							num4 = 28750000.0;
							num5 = 0.2;
							value = 24.525;
							a2 = 1E-05;
							num6 = 22.5;
							break;
						case "B20":
							num4 = 27500000.0;
							num5 = 0.2;
							value = 24.525;
							a2 = 1E-05;
							num6 = 20.0;
							break;
						}
					}
					double temp2 = num4 / (2.0 * (1.0 + num5));
					num3 = wEOjDXMa9am.PropMaterial.SetMPIsotropic(material.Name, num4, num5, a2, temp2);
					num3 = wEOjDXMa9am.PropMaterial.SetWeightAndMass(material.Name, 1, value);
					if (eMatType2 == eMatType.Concrete)
					{
						double fc = num6 * 1000.0;
						num3 = wEOjDXMa9am.PropMaterial.SetOConcrete_1(material.Name, fc, IsLightweight: false, 0.0, 1, 4, 0.002, 0.0035, 0.0);
					}
					etabsExportResult_0.MaterialCount++;
				}
				else
				{
					Log("[Materials] Vat lieu '" + material.Name + "' da co trong ETABS, su dung lai.");
					etabsExportResult_0.MaterialCount++;
				}
			}
			catch (Exception ex2)
			{
				Log("[Materials] '" + material.Name + "': Exception " + ex2.Message);
				etabsExportResult_0.Warnings.Add("Material '" + material.Name + "': " + ex2.Message);
			}
		}
		try
		{
			int NumberNames3 = 0;
			string[] MyName3 = null;
			wEOjDXMa9am.PropMaterial.GetNameList(ref NumberNames3, ref MyName3);
			Log($"[Materials] ETABS dang co {NumberNames3} vat lieu: [{((MyName3 != null) ? string.Join(", ", MyName3) : "")}]");
		}
		catch (Exception ex3)
		{
			Log("[Materials] GetNameList Exception: " + ex3.Message);
		}
	}

	private void nr9jDjGXtBW(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			wEOjDXMa9am.PropFrame.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string item in array)
				{
					hashSet.Add(item);
				}
			}
		}
		catch
		{
		}
		foreach (EtabsSectionInfo frameSection in etabsExportData_0.FrameSections)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(frameSection?.Name) || string.Equals(frameSection.Name, "None", StringComparison.OrdinalIgnoreCase) || string.Equals(frameSection.Name, "Default", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (!bool_0 || !hashSet.Contains(frameSection.Name))
				{
					string matProp = frameSection.MaterialName ?? "C30";
					int num;
					switch (frameSection.ShapeType)
					{
					case "Rectangular":
						num = wEOjDXMa9am.PropFrame.SetRectangle(frameSection.Name, matProp, frameSection.Height, frameSection.Width);
						break;
					default:
					{
						double t = ((frameSection.Width <= 0.0) ? 0.3 : frameSection.Width);
						double t2 = ((frameSection.Height <= 0.0) ? 0.5 : frameSection.Height);
						num = wEOjDXMa9am.PropFrame.SetRectangle(frameSection.Name, matProp, t2, t);
						break;
					}
					case "ISection":
						num = wEOjDXMa9am.PropFrame.SetISection(frameSection.Name, matProp, frameSection.Height, (frameSection.TopFlangeWidth <= 0.0) ? frameSection.Width : frameSection.TopFlangeWidth, frameSection.FlangeThickness, frameSection.WebThickness, (frameSection.BottomFlangeWidth <= 0.0) ? frameSection.Width : frameSection.BottomFlangeWidth, frameSection.FlangeThickness);
						break;
					case "Circular":
						num = wEOjDXMa9am.PropFrame.SetCircle(frameSection.Name, matProp, frameSection.Diameter);
						break;
					}
					if (num != 0)
					{
						etabsExportResult_0.Warnings.Add($"FrameSection '{frameSection.Name}': SetSection failed (ret={num}).");
						continue;
					}
					etabsExportResult_0.FrameSectionCount++;
					try
					{
						if (frameSection.Name.StartsWith("C", StringComparison.OrdinalIgnoreCase))
						{
							int pattern = ((!(frameSection.ShapeType == "Circular")) ? 1 : 2);
							wEOjDXMa9am.PropFrame.SetRebarColumn(frameSection.Name, "CB400-V", "CB240-T", pattern, 1, 0.04, 0, 3, 3, "20d", "10d", 0.1, 3, 3, ToBeDesigned: true);
						}
						else
						{
							wEOjDXMa9am.PropFrame.SetRebarBeam(frameSection.Name, "CB400-V", "CB240-T", 0.03, 0.03, 0.0, 0.0, 0.0, 0.0);
						}
					}
					catch (Exception ex)
					{
						Log("[DefineFrameSections] Loi gan Rebar cho " + frameSection.Name + ": " + ex.Message);
					}
				}
				else
				{
					Log("[DefineFrameSections] Tiet dien '" + frameSection.Name + "' da co trong ETABS, su dung lai.");
					etabsExportResult_0.FrameSectionCount++;
				}
			}
			catch (Exception ex2)
			{
				etabsExportResult_0.Warnings.Add("FrameSection '" + frameSection.Name + "': " + ex2.Message);
			}
		}
	}

	private void FaujDNmMSOo(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			wEOjDXMa9am.PropArea.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string item in array)
				{
					hashSet.Add(item);
				}
			}
		}
		catch
		{
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			int NumberNames2 = 0;
			string[] MyName2 = null;
			wEOjDXMa9am.PropMaterial.GetNameList(ref NumberNames2, ref MyName2);
			if (MyName2 != null)
			{
				string[] array = MyName2;
				foreach (string item2 in array)
				{
					hashSet2.Add(item2);
				}
			}
		}
		catch (Exception ex)
		{
			Log("[AreaSections] Khong doc duoc danh sach vat lieu ETABS: " + ex.Message);
		}
		foreach (EtabsAreaSectionInfo areaSection in etabsExportData_0.AreaSections)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(areaSection?.Name) || string.Equals(areaSection.Name, "None", StringComparison.OrdinalIgnoreCase) || string.Equals(areaSection.Name, "Default", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (!bool_0 || !hashSet.Contains(areaSection.Name))
				{
					string text = areaSection.MaterialName ?? "C30";
					if (hashSet2.Count > 0 && !hashSet2.Contains(text))
					{
						string text2 = $"Tiet dien san '{areaSection.Name}' tham chieu vat lieu '{text}' khong co trong model. Nguyen nhan thuong gap: so do tinh san (Analytical Panel) chua duoc gan Structural Material trong Revit. Hay gan vat lieu cho san roi xuat lai.";
						Log("[AreaSections] THIEU VAT LIEU - " + text2);
						etabsExportResult_0.Warnings.Add(text2);
					}
					int num = 1;
					num = areaSection.ShellType switch
					{
						"Plate" => 4, 
						"Membrane" => 3, 
						"Shell-Thick" => 2, 
						_ => 1, 
					};
					int num2 = ((areaSection.ShellType == "Wall") ? wEOjDXMa9am.PropArea.SetWall(areaSection.Name, eWallPropType.Specified, (eShellType)num, text, areaSection.Thickness, 0) : wEOjDXMa9am.PropArea.SetSlab(areaSection.Name, eSlabType.Slab, (eShellType)num, text, areaSection.Thickness, 0));
					Log($"[AreaSections] '{areaSection.Name}': ShellType='{areaSection.ShellType}'({num}), Mat='{text}', Thickness={areaSection.Thickness} m -> ret={num2}");
					if (num2 == 0)
					{
						etabsExportResult_0.AreaSectionCount++;
						continue;
					}
					etabsExportResult_0.Warnings.Add($"AreaSection '{areaSection.Name}': SetShell failed (ret={num2}).");
				}
				else
				{
					Log("[AreaSections] Tiet dien '" + areaSection.Name + "' da co trong ETABS, su dung lai.");
					etabsExportResult_0.AreaSectionCount++;
				}
			}
			catch (Exception ex2)
			{
				Log("[AreaSections] '" + areaSection.Name + "': Exception " + ex2.Message);
				etabsExportResult_0.Warnings.Add("AreaSection '" + areaSection.Name + "': " + ex2.Message);
			}
		}
		try
		{
			int NumberNames3 = 0;
			string[] MyName3 = null;
			wEOjDXMa9am.PropArea.GetNameList(ref NumberNames3, ref MyName3);
			Log($"[AreaSections] ETABS dang co {NumberNames3} area property: [{((MyName3 != null) ? string.Join(", ", MyName3) : "")}]");
		}
		catch (Exception ex3)
		{
			Log("[AreaSections] GetNameList Exception: " + ex3.Message);
		}
	}

	private void WhEjDcScRld(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
		{
			try
			{
				string Name = (bool_0 ? "" : frame.Name);
				int num = wEOjDXMa9am.FrameObj.AddByCoord(frame.X1, frame.Y1, frame.Z1, frame.X2, frame.Y2, frame.Z2, ref Name, frame.SectionName);
				if (num == 0)
				{
					frame.Name = Name;
					etabsExportResult_0.FrameCount++;
					if (!(frame.FrameType == "Column"))
					{
						if (Math.Abs(frame.Rotation) > 0.01)
						{
							wEOjDXMa9am.FrameObj.SetLocalAxes(Name, frame.Rotation);
						}
					}
					else
					{
						double ang = frame.Rotation + 90.0;
						wEOjDXMa9am.FrameObj.SetLocalAxes(Name, ang);
					}
				}
				else
				{
					etabsExportResult_0.Warnings.Add($"Frame '{frame.Name}': AddByCoord failed (ret={num}).");
				}
			}
			catch (Exception ex)
			{
				etabsExportResult_0.Warnings.Add("Frame '" + frame.Name + "': " + ex.Message);
			}
		}
	}

	private void J84jDTeelN7(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
		{
			try
			{
				string Name = (bool_0 ? "" : area.Name);
				int numPoints = area.NumPoints;
				double[] X = (double[])area.X.Clone();
				double[] Y = (double[])area.Y.Clone();
				double[] Z = (double[])area.Z.Clone();
				int num = wEOjDXMa9am.AreaObj.AddByCoord(numPoints, ref X, ref Y, ref Z, ref Name, area.SectionName);
				if (num == 0)
				{
					Log($"[CreateAreas] RevitId={area.RevitId}, '{area.Name}' -> ETABS '{Name}', ret=0");
					area.Name = Name;
					etabsExportResult_0.AreaCount++;
					continue;
				}
				Log($"[CreateAreas] RevitId={area.RevitId}, '{area.Name}': AddByCoord ret={num} (Section='{area.SectionName}', AreaType='{area.AreaType}', NumPts={numPoints}), ten ETABS tra ve='{Name}'");
				if (!string.IsNullOrEmpty(Name) && Name != area.Name)
				{
					Log($"[CreateAreas] Van nhan ten ETABS '{Name}' cho '{area.Name}' de con gan duoc tai trong.");
					area.Name = Name;
				}
				etabsExportResult_0.Warnings.Add($"Area '{area.Name}': AddByCoord failed (ret={num}).");
			}
			catch (Exception ex)
			{
				etabsExportResult_0.Warnings.Add("Area '" + area.Name + "': " + ex.Message);
			}
		}
	}

	private void v7SjD38Jg0d(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			wEOjDXMa9am.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string item in array)
				{
					hashSet.Add(item);
				}
			}
		}
		catch
		{
		}
		foreach (EtabsLoadCaseInfo loadCase in etabsExportData_0.LoadCases)
		{
			try
			{
				if (!bool_0 || !hashSet.Contains(loadCase.Name))
				{
					eLoadPatternType myType = loadCase.LoadType switch
					{
						"Dead" => eLoadPatternType.Dead, 
						"Live" => eLoadPatternType.Live, 
						"Wind" => eLoadPatternType.Wind, 
						"Seismic" => eLoadPatternType.Quake, 
						"Snow" => eLoadPatternType.Snow, 
						_ => eLoadPatternType.Other, 
					};
					int num = wEOjDXMa9am.LoadPatterns.Add(loadCase.Name, myType, loadCase.SelfWeightMultiplier);
					if (num == 0)
					{
						etabsExportResult_0.LoadCaseCount++;
						continue;
					}
					Log($"[LoadPatterns] '{loadCase.Name}' ({loadCase.LoadType}): Add FAIL ret={num}");
					etabsExportResult_0.Warnings.Add($"LoadPattern '{loadCase.Name}': Add failed (ret={num}).");
				}
				else
				{
					Log("[LoadPatterns] Pattern '" + loadCase.Name + "' da co trong ETABS, su dung lai.");
					etabsExportResult_0.LoadCaseCount++;
				}
			}
			catch (Exception ex)
			{
				Log("[LoadPatterns] '" + loadCase.Name + "': Exception " + ex.Message);
				etabsExportResult_0.Warnings.Add("LoadPattern '" + loadCase.Name + "': " + ex.Message);
			}
		}
		nEyjDZLJ67O(etabsExportData_0, bool_0);
		try
		{
			int NumberNames2 = 0;
			string[] MyName2 = null;
			int nameList = wEOjDXMa9am.LoadPatterns.GetNameList(ref NumberNames2, ref MyName2);
			Log($"[LoadPatterns] ETABS dang co {NumberNames2} pattern (ret={nameList}): [{((MyName2 != null) ? string.Join(", ", MyName2) : "")}]");
		}
		catch (Exception ex2)
		{
			Log("[LoadPatterns] GetNameList Exception: " + ex2.Message);
		}
	}

	private void nEyjDZLJ67O(EtabsExportData etabsExportData_0, bool bool_0)
	{
		if (etabsExportData_0.LoadCases == null || etabsExportData_0.LoadCases.Count == 0)
		{
			return;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			wEOjDXMa9am.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null || MyName.Length == 0)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(etabsExportData_0.LoadCases.Select((EtabsLoadCaseInfo c) => c.Name), StringComparer.OrdinalIgnoreCase);
			List<string> list = new List<string>();
			string[] array = MyName;
			foreach (string text in array)
			{
				if (!hashSet.Contains(text))
				{
					if (!bool_0)
					{
						list.Add(text);
					}
					else if (string.Equals(text, "Dead", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Live", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			Log($"[PurgePatterns] Phat hien {list.Count} pattern can loai bo: [{string.Join(", ", list)}]");
			try
			{
				int NumberNames2 = 0;
				string[] MyName2 = null;
				wEOjDXMa9am.RespCombo.GetNameList(ref NumberNames2, ref MyName2);
				if (MyName2 != null && MyName2.Length != 0)
				{
					array = MyName2;
					foreach (string text2 in array)
					{
						bool flag = false;
						if (!bool_0)
						{
							flag = true;
						}
						else
						{
							try
							{
								int NumberItems = 0;
								eCNameType[] CNameType = null;
								string[] CName = null;
								double[] SF = null;
								wEOjDXMa9am.RespCombo.GetCaseList(text2, ref NumberItems, ref CNameType, ref CName, ref SF);
								if (CName != null)
								{
									string[] array2 = CName;
									foreach (string CtNBcNDG2ju in array2)
									{
										if (list.Any((string pt) => string.Equals(pt, CtNBcNDG2ju, StringComparison.OrdinalIgnoreCase)))
										{
											flag = true;
											break;
										}
									}
								}
							}
							catch
							{
							}
						}
						if (flag)
						{
							int value = wEOjDXMa9am.RespCombo.Delete(text2);
							Log($"[PurgePatterns] Xoa RespCombo '{text2}' (ret={value})");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log("[PurgePatterns] Loi kiem tra/xoa Combos: " + ex.Message);
			}
			foreach (string item in list)
			{
				try
				{
					int value2 = wEOjDXMa9am.LoadCases.Delete(item);
					Log($"[PurgePatterns] Delete LoadCase '{item}': ret={value2}");
					int num3 = wEOjDXMa9am.LoadPatterns.Delete(item);
					if (num3 != 0)
					{
						Log($"[PurgePatterns] -> Xoa LoadPattern '{item}' that bai (ret={num3})");
					}
					else
					{
						Log("[PurgePatterns] -> Da xoa thanh cong LoadPattern '" + item + "'");
					}
				}
				catch (Exception ex2)
				{
					Log("[PurgePatterns] Exception khi xoa '" + item + "': " + ex2.Message);
				}
			}
		}
		catch (Exception ex3)
		{
			Log("[PurgePatterns] Exception tong the: " + ex3.Message);
		}
	}

	private void BuSjDPWPCvA(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0, bool bool_0 = false)
	{
		if (etabsExportData_0.LoadCombos == null || etabsExportData_0.LoadCombos.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			wEOjDXMa9am.RespCombo.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string item in array)
				{
					hashSet.Add(item);
				}
			}
		}
		catch
		{
		}
		foreach (EtabsLoadComboInfo loadCombo in etabsExportData_0.LoadCombos)
		{
			try
			{
				if (loadCombo == null || string.IsNullOrEmpty(loadCombo.Name))
				{
					Log("[DefineLoadCombos] Bo qua combo null hoac khong co ten.");
				}
				else if (!bool_0 || !hashSet.Contains(loadCombo.Name))
				{
					int num = 0;
					num = loadCombo.ComboType switch
					{
						"AbsoluteAdd" => 2, 
						"RangeAdd" => 4, 
						"Envelope" => 1, 
						"SRSS" => 3, 
						_ => 0, 
					};
					int num2 = wEOjDXMa9am.RespCombo.Add(loadCombo.Name, num);
					if (num2 != 0)
					{
						etabsExportResult_0.Warnings.Add($"Combo '{loadCombo.Name}': Add failed (ret={num2}).");
						continue;
					}
					if (loadCombo.Components != null)
					{
						foreach (EtabsComboComponent component in loadCombo.Components)
						{
							if (component != null && !string.IsNullOrEmpty(component.CaseName))
							{
								eCNameType CNameType = eCNameType.LoadCase;
								num2 = wEOjDXMa9am.RespCombo.SetCaseList(loadCombo.Name, ref CNameType, component.CaseName, component.ScaleFactor);
							}
						}
					}
					etabsExportResult_0.LoadComboCount++;
				}
				else
				{
					Log("[DefineLoadCombos] Combo '" + loadCombo.Name + "' da co trong ETABS, su dung lai.");
					etabsExportResult_0.LoadComboCount++;
				}
			}
			catch (Exception ex)
			{
				etabsExportResult_0.Warnings.Add("Combo '" + loadCombo.Name + "': " + ex.Message);
				Log("[DefineLoadCombos] Loi combo '" + loadCombo?.Name + "': " + ex.Message);
			}
		}
	}

	private static object GetActiveComObject(string progId)
	{
		if (z5ejDRkXpRr(progId, out var guid_) >= 0)
		{
			if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) < 0)
			{
				return null;
			}
			return ppunk;
		}
		return null;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int z5ejDRkXpRr([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private void c0ojDJ996al(EtabsExportData etabsExportData_0)
	{
		if (etabsExportData_0.LoadAssignments == null || etabsExportData_0.LoadAssignments.Count == 0)
		{
			return;
		}
		Dictionary<int, (string, string)> dictionary = new Dictionary<int, (string, string)>();
		foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
		{
			dictionary[frame.RevitId] = (frame.Name, "Frame");
		}
		foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
		{
			dictionary[area.RevitId] = (area.Name, "Area");
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (EtabsLoadAssignment loadAssignment in etabsExportData_0.LoadAssignments)
		{
			bool flag;
			if (flag = loadAssignment.ElementType == "Area")
			{
				num2++;
			}
			if (loadAssignment.HostRevitId <= 0 || !dictionary.TryGetValue(loadAssignment.HostRevitId, out var value))
			{
				if (flag)
				{
					num4++;
					Log($"[UpdateLoadNames] KHONG RESOLVE duoc Area '{loadAssignment.ElementName}' (HostRevitId={loadAssignment.HostRevitId}, Pattern={loadAssignment.LoadPattern})");
				}
			}
			else if (loadAssignment.ElementName != value.Item1)
			{
				Log($"[UpdateLoadNames] {loadAssignment.ElementType} '{loadAssignment.ElementName}' -> '{value.Item1}' (HostRevitId={loadAssignment.HostRevitId}, Pattern={loadAssignment.LoadPattern})");
				loadAssignment.ElementName = value.Item1;
				loadAssignment.ElementType = value.Item2;
				num++;
				if (flag)
				{
					num3++;
				}
			}
		}
		Log($"[UpdateLoadNames] Updated {num}/{etabsExportData_0.LoadAssignments.Count} load names. Area loads: total={num2}, renamed={num3}, unresolved={num4}");
	}

	private void JpRjDDDm1b7(EtabsExportData etabsExportData_0, EtabsExportResult etabsExportResult_0)
	{
		if (etabsExportData_0.LoadAssignments == null || etabsExportData_0.LoadAssignments.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (EtabsLoadAssignment loadAssignment in etabsExportData_0.LoadAssignments)
		{
			try
			{
				int num6 = -1;
				if (loadAssignment.ElementType == "Frame")
				{
					if (!(loadAssignment.LoadType == "Point"))
					{
						if (loadAssignment.LoadType == "Distributed")
						{
							num6 = wEOjDXMa9am.FrameObj.SetLoadDistributed(loadAssignment.ElementName, loadAssignment.LoadPattern, 1, loadAssignment.Direction, loadAssignment.Dist1, loadAssignment.Dist2, loadAssignment.Val1, loadAssignment.Val2, "Global", RelDist: true, Replace: false);
						}
					}
					else
					{
						num6 = wEOjDXMa9am.FrameObj.SetLoadPoint(loadAssignment.ElementName, loadAssignment.LoadPattern, 1, loadAssignment.Direction, loadAssignment.PointDist, loadAssignment.PointValue, "Global", RelDist: true, Replace: false);
					}
				}
				else if (loadAssignment.ElementType == "Area" && loadAssignment.LoadType == "Uniform")
				{
					Log($"[AssignLoads] -> AreaObj.SetLoadUniform(Name='{loadAssignment.ElementName}', Pat='{loadAssignment.LoadPattern}', Val={loadAssignment.UniformValue}, Dir={loadAssignment.Direction}, CSys=Global, HostRevitId={loadAssignment.HostRevitId})");
					num6 = wEOjDXMa9am.AreaObj.SetLoadUniform(loadAssignment.ElementName, loadAssignment.LoadPattern, loadAssignment.UniformValue, loadAssignment.Direction, Replace: false);
				}
				bool flag = loadAssignment.ElementType == "Area";
				if (num6 == 0)
				{
					etabsExportResult_0.LoadAssignCount++;
					if (flag)
					{
						num3++;
					}
					else
					{
						num++;
					}
					continue;
				}
				if (!flag)
				{
					if (!(loadAssignment.ElementType == "Frame"))
					{
						num5++;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num4++;
				}
				string text = $"Load assign FAIL: '{loadAssignment.LoadPattern}' on {loadAssignment.ElementType} '{loadAssignment.ElementName}' ({loadAssignment.LoadType}, Dir={loadAssignment.Direction}): ret={num6}";
				Log($"[AssignLoads] {text} (HostRevitId={loadAssignment.HostRevitId})");
				etabsExportResult_0.Warnings.Add(text);
			}
			catch (Exception ex)
			{
				if (loadAssignment.ElementType == "Area")
				{
					num4++;
				}
				else
				{
					num2++;
				}
				Log($"[AssignLoads] EXCEPTION tren {loadAssignment.ElementType} '{loadAssignment.ElementName}' ({loadAssignment.LoadType}, Pat='{loadAssignment.LoadPattern}'): {ex.Message}");
				etabsExportResult_0.Warnings.Add("Load assign error on '" + loadAssignment.ElementName + "': " + ex.Message);
			}
		}
		Log($"[AssignLoads] TONG KET: Frame ok={num} fail={num2} | Area ok={num3} fail={num4} | khong xu ly={num5} | tong={etabsExportData_0.LoadAssignments.Count}");
	}

	private void sgMjDb87vLF(string string_1, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (!string.IsNullOrEmpty(string_1))
		{
			string[] array = string_1.Split('x', 'X', '*', '-');
			if (array.Length >= 2)
			{
				string s = new string(array[0].Where(char.IsDigit).ToArray());
				string s2 = new string(array[1].Where(char.IsDigit).ToArray());
				double.TryParse(s, out double_0);
				double.TryParse(s2, out double_1);
			}
		}
	}

	public void fMGjDvgGlLo(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am != null)
			{
				wEOjDXMa9am.SelectObj.ClearSelection();
				wEOjDXMa9am.FrameObj.SetSelected(string_1, Selected: true);
				wEOjDXMa9am.AreaObj.SetSelected(string_1, Selected: true);
			}
		}
		catch
		{
		}
	}

	public List<licZQ1BNdIEm44rF55kJ> BBGjDBjT5xQ(out string string_1)
	{
		string_1 = string.Empty;
		List<licZQ1BNdIEm44rF55kJ> list = new List<licZQ1BNdIEm44rF55kJ>();
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am == null)
			{
				string_1 = "Không thể kết nối với ETABS.";
				return list;
			}
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			if (wEOjDXMa9am.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0)
			{
				return list;
			}
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 2)
				{
					string name = ObjectName[i];
					string PropName = "";
					string SAuto = "";
					wEOjDXMa9am.FrameObj.GetSection(name, ref PropName, ref SAuto);
					string Point = "";
					string Point2 = "";
					wEOjDXMa9am.FrameObj.GetPoints(name, ref Point, ref Point2);
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					wEOjDXMa9am.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					double double_ = 0.0;
					double double_2 = 0.0;
					double double_3 = 0.0;
					sgMjDb87vLF(PropName, out double_, out double_2, out double_3);
					list.Add(new licZQ1BNdIEm44rF55kJ
					{
						Name = name,
						SectionName = PropName,
						Height = ((double_2 <= 0.0) ? 0.4 : (double_2 / 1000.0)),
						Elevation = Math.Round(Z, 2)
					});
				}
			}
		}
		catch (Exception ex)
		{
			string_1 = ex.Message;
		}
		return list;
	}

	public List<fhomrHBcnMqjpvjpNmvF> qEdjDGV9Ito(out string string_1)
	{
		string_1 = string.Empty;
		List<fhomrHBcnMqjpvjpNmvF> list = new List<fhomrHBcnMqjpvjpNmvF>();
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am == null)
			{
				string_1 = "Không thể kết nối với ETABS.";
				return list;
			}
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			if (wEOjDXMa9am.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0)
			{
				return list;
			}
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 5 || ObjectType[i] == 3)
				{
					string name = ObjectName[i];
					string PropName = "";
					wEOjDXMa9am.AreaObj.GetProperty(name, ref PropName);
					int NumberPoints = 0;
					string[] Point = null;
					wEOjDXMa9am.AreaObj.GetPoints(name, ref NumberPoints, ref Point);
					double Z = 0.0;
					if (NumberPoints > 0)
					{
						double X = 0.0;
						double Y = 0.0;
						wEOjDXMa9am.PointObj.GetCoordCartesian(Point[0], ref X, ref Y, ref Z);
					}
					list.Add(new fhomrHBcnMqjpvjpNmvF
					{
						Name = name,
						SectionName = PropName,
						Elevation = Math.Round(Z, 2)
					});
				}
			}
		}
		catch (Exception ex)
		{
			string_1 = ex.Message;
		}
		return list;
	}

	public bool HtUjDhyM1Sd(List<string> list_0, string string_1, double double_0, out string string_2)
	{
		string_2 = string.Empty;
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am != null)
			{
				if (list_0 == null || list_0.Count == 0)
				{
					string_2 = "Chưa chọn Dầm nào để gán tải.";
					return false;
				}
				int num = 0;
				foreach (string item in list_0)
				{
					if (wEOjDXMa9am.FrameObj.SetLoadDistributed(item, string_1, 1, 10, 0.0, 1.0, double_0, double_0) == 0)
					{
						num++;
					}
				}
				if (num != 0)
				{
					wEOjDXMa9am.View.RefreshView(0, Zoom: false);
					return true;
				}
				string_2 = "Không tìm thấy Dầm/Cột nào trong các đối tượng đang chọn trên ETABS.";
				return false;
			}
			string_2 = "Không thể kết nối với mô hình ETABS hiện tại.";
			return false;
		}
		catch (Exception ex)
		{
			string_2 = ex.Message;
			return false;
		}
	}

	public bool ROdjDw0SRJp(List<string> list_0, string string_1, double double_0, string string_2, double double_1, out string string_3)
	{
		string_3 = string.Empty;
		try
		{
			beLjDC5A5f3();
			if (wEOjDXMa9am != null)
			{
				if (list_0 == null || list_0.Count == 0)
				{
					string_3 = "Chưa chọn Sàn nào để gán tải.";
					return false;
				}
				int num = 0;
				foreach (string item in list_0)
				{
					bool flag = false;
					if (!string.IsNullOrEmpty(string_1) && double_0 > 0.0 && wEOjDXMa9am.AreaObj.SetLoadUniform(item, string_1, double_0, 10) == 0)
					{
						flag = true;
					}
					if (!string.IsNullOrEmpty(string_2) && double_1 > 0.0 && wEOjDXMa9am.AreaObj.SetLoadUniform(item, string_2, double_1, 10) == 0)
					{
						flag = true;
					}
					if (flag)
					{
						num++;
					}
				}
				if (num != 0)
				{
					wEOjDXMa9am.View.RefreshView(0, Zoom: false);
					return true;
				}
				string_3 = "Không tìm thấy Sàn nào trong các đối tượng đang chọn trên ETABS.";
				return false;
			}
			string_3 = "Không thể kết nối với mô hình ETABS hiện tại.";
			return false;
		}
		catch (Exception ex)
		{
			string_3 = ex.Message;
			return false;
		}
	}

	internal static bool bbQkDg6IND0CNmrIjdY6()
	{
		return rhTXGH6IjddcULYsfJ56 == null;
	}
}
