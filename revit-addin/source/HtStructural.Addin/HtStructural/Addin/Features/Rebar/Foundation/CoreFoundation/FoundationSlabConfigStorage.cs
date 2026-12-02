using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

internal class FoundationSlabConfigStorage
{
	private static readonly string uV0iNsVLmiM;

	private static object EIsVA6wzWe3G1Z1Wx1Ue;

	public static FoundationSlabGlobalSettings p4fijKL2ywl()
	{
		try
		{
			if (File.Exists(uV0iNsVLmiM))
			{
				FoundationSlabGlobalSettings foundationSlabGlobalSettings = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabGlobalSettings>(File.ReadAllText(uV0iNsVLmiM));
				if (foundationSlabGlobalSettings != null)
				{
					return foundationSlabGlobalSettings;
				}
			}
		}
		catch (Exception)
		{
		}
		return new FoundationSlabGlobalSettings();
	}

	public static void KEMijEgNFtc(object object_1)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(uV0iNsVLmiM);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((FoundationSlabGlobalSettings)object_1);
			File.WriteAllText(uV0iNsVLmiM, contents);
		}
		catch (Exception)
		{
		}
	}

	public static string RR8ij4GSjuL()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationSlabDetailing", "Configs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void h8cijog2IMh(FoundationSlabConfigData foundationSlabConfigData_0, string string_1)
	{
		try
		{
			if (string.IsNullOrEmpty(string_1) || !Directory.Exists(string_1))
			{
				string_1 = RR8ij4GSjuL();
			}
			string path = "FoundationSlab_" + VU2iNnPxcSF(foundationSlabConfigData_0.Mark) + ".mbcfg";
			string path2 = Path.Combine(string_1, path);
			foundationSlabConfigData_0.LastSaved = DateTime.Now;
			if (File.Exists(path2))
			{
				File.Delete(path2);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(foundationSlabConfigData_0);
			File.WriteAllText(path2, contents);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	public static FoundationSlabConfigData E0EijkdGODB(string string_1, string string_2)
	{
		try
		{
			if (string.IsNullOrEmpty(string_1) || !Directory.Exists(string_1))
			{
				return null;
			}
			string path = "FoundationSlab_" + VU2iNnPxcSF(string_2) + ".mbcfg";
			string path2 = Path.Combine(string_1, path);
			if (File.Exists(path2))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(path2));
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static void zy1ijAkJDRx(string string_1)
	{
		try
		{
			if (string.IsNullOrEmpty(string_1))
			{
				string_1 = RR8ij4GSjuL();
			}
			if (!Directory.Exists(string_1))
			{
				return;
			}
			string[] files = Directory.GetFiles(string_1, "*.mbcfg");
			int num = 0;
			int num2 = 0;
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					File.Delete(path);
					num++;
				}
				catch (Exception ex)
				{
					num2++;
					_ = ex.Message;
				}
			}
			MessageBox.Show($"Đã xoá {num} file cũ.\nLỗi: {num2}.\nTổng file tìm thấy: {files.Length}\nPath: {string_1}", "HT-Structural Clean Debug");
		}
		catch (Exception)
		{
		}
	}

	public static void o8sijF7X6RV(string string_1, string string_2)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_1) && Directory.Exists(string_1))
			{
				string path = "FoundationSlab_" + VU2iNnPxcSF(string_2) + ".mbcfg";
				string path2 = Path.Combine(string_1, path);
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	public static string RZcijY8Vbqr()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationSlabDetailing", "Templates");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		DemijdiQeTR(text);
		return text;
	}

	private static void DemijdiQeTR(string string_1)
	{
		try
		{
			if (Directory.GetFiles(string_1, "*.mbtpl").Length == 0)
			{
				FoundationSlabConfigData foundationSlabConfigData = new FoundationSlabConfigData
				{
					Mark = "Mẫu MĐC D14@150 (Tiêu chuẩn)",
					LastSaved = DateTime.Now,
					CoverTop = 50.0,
					CoverBottom = 70.0,
					CoverSide = 50.0,
					IsTopSwap = false,
					IsBottomSwap = false,
					BottomRebarList = new List<FoundationRebarSetConfig>
					{
						new FoundationRebarSetConfig
						{
							Direction = "X",
							Diameter = "D14",
							Spacing = 150.0,
							BendEnabled = true,
							BendLength = 250.0,
							IsEnabled = true
						},
						new FoundationRebarSetConfig
						{
							Direction = "Y",
							Diameter = "D14",
							Spacing = 150.0,
							BendEnabled = true,
							BendLength = 250.0,
							IsEnabled = true
						}
					},
					TopRebarList = new List<FoundationRebarSetConfig>
					{
						new FoundationRebarSetConfig
						{
							Direction = "X",
							Diameter = "D12",
							Spacing = 200.0,
							BendEnabled = true,
							BendLength = 250.0,
							IsEnabled = true
						},
						new FoundationRebarSetConfig
						{
							Direction = "Y",
							Diameter = "D12",
							Spacing = 200.0,
							BendEnabled = true,
							BendLength = 250.0,
							IsEnabled = true
						}
					},
					BottomReinforceList = new List<FoundationReinforceConfig>(),
					SideVerticalRebarList = new List<FoundationRebarSetConfig>(),
					SideHorizontalRebarList = new List<FoundationRebarSetConfig>(),
					ConstructionRebarList = new List<FoundationConstructionConfig>(),
					OtherConstructionRebarList = new List<FoundationOtherConstructionConfig>()
				};
				cidijtY7i1U(foundationSlabConfigData.Mark, foundationSlabConfigData);
				FoundationSlabConfigData foundationSlabConfigData2 = new FoundationSlabConfigData
				{
					Mark = "Mẫu MĐC D16@150 (Tải lớn)",
					LastSaved = DateTime.Now,
					CoverTop = 50.0,
					CoverBottom = 100.0,
					CoverSide = 50.0,
					IsTopSwap = false,
					IsBottomSwap = false,
					BottomRebarList = new List<FoundationRebarSetConfig>
					{
						new FoundationRebarSetConfig
						{
							Direction = "X",
							Diameter = "D16",
							Spacing = 150.0,
							BendEnabled = true,
							BendLength = 350.0,
							IsEnabled = true
						},
						new FoundationRebarSetConfig
						{
							Direction = "Y",
							Diameter = "D16",
							Spacing = 150.0,
							BendEnabled = true,
							BendLength = 350.0,
							IsEnabled = true
						}
					},
					TopRebarList = new List<FoundationRebarSetConfig>
					{
						new FoundationRebarSetConfig
						{
							Direction = "X",
							Diameter = "D14",
							Spacing = 200.0,
							BendEnabled = true,
							BendLength = 300.0,
							IsEnabled = true
						},
						new FoundationRebarSetConfig
						{
							Direction = "Y",
							Diameter = "D14",
							Spacing = 200.0,
							BendEnabled = true,
							BendLength = 300.0,
							IsEnabled = true
						}
					},
					BottomReinforceList = new List<FoundationReinforceConfig>(),
					SideVerticalRebarList = new List<FoundationRebarSetConfig>(),
					SideHorizontalRebarList = new List<FoundationRebarSetConfig>(),
					ConstructionRebarList = new List<FoundationConstructionConfig>(),
					OtherConstructionRebarList = new List<FoundationOtherConstructionConfig>()
				};
				cidijtY7i1U(foundationSlabConfigData2.Mark, foundationSlabConfigData2);
			}
		}
		catch (Exception)
		{
		}
	}

	public static List<string> gGyijpEeylE()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (string item2 in from f in Directory.GetFiles(RZcijY8Vbqr(), "*.mbtpl")
				orderby f
				select f)
			{
				try
				{
					FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(item2));
					string item = (string.IsNullOrWhiteSpace(foundationSlabConfigData?.Mark) ? Path.GetFileNameWithoutExtension(item2) : foundationSlabConfigData.Mark);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
				catch
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item2);
					if (!list.Contains(fileNameWithoutExtension))
					{
						list.Add(fileNameWithoutExtension);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static void cidijtY7i1U(string string_1, FoundationSlabConfigData foundationSlabConfigData_0)
	{
		if (!string.IsNullOrWhiteSpace(string_1) && foundationSlabConfigData_0 != null)
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationSlabDetailing", "Templates");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			foundationSlabConfigData_0.Mark = string_1.Trim();
			foundationSlabConfigData_0.LastSaved = DateTime.Now;
			string path = VU2iNnPxcSF(foundationSlabConfigData_0.Mark) + ".mbtpl";
			string path2 = Path.Combine(text, path);
			string contents = JsonSerializerHelper.McUnYeWLV6q(foundationSlabConfigData_0);
			File.WriteAllText(path2, contents);
		}
	}

	public static FoundationSlabConfigData jXdijzMsgd1(string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			try
			{
				string text = RZcijY8Vbqr();
				string path = Path.Combine(text, VU2iNnPxcSF(string_1.Trim()) + ".mbtpl");
				if (File.Exists(path))
				{
					return JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(path));
				}
				string[] files = Directory.GetFiles(text, "*.mbtpl");
				for (int i = 0; i < files.Length; i++)
				{
					FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(files[i]));
					if (foundationSlabConfigData != null && string.Equals(foundationSlabConfigData.Mark, string_1.Trim(), StringComparison.OrdinalIgnoreCase))
					{
						return foundationSlabConfigData;
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}
		return null;
	}

	public static bool UGtiNVGWDo0(string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			try
			{
				string text = RZcijY8Vbqr();
				string path = Path.Combine(text, VU2iNnPxcSF(string_1.Trim()) + ".mbtpl");
				if (File.Exists(path))
				{
					File.Delete(path);
					return true;
				}
				string[] files = Directory.GetFiles(text, "*.mbtpl");
				foreach (string path2 in files)
				{
					FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(path2));
					if (foundationSlabConfigData != null && string.Equals(foundationSlabConfigData.Mark, string_1.Trim(), StringComparison.OrdinalIgnoreCase))
					{
						File.Delete(path2);
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}
		return false;
	}

	private static string VU2iNnPxcSF(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return "Unnamed";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			string_1 = string_1.Replace(oldChar, '_');
		}
		return string_1;
	}

	static FoundationSlabConfigStorage()
	{
		uV0iNsVLmiM = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationSlabDetailing", "settings.json");
	}

	internal static bool tGZkbvwz858O4t7jKY4D()
	{
		return EIsVA6wzWe3G1Z1Wx1Ue == null;
	}
}
