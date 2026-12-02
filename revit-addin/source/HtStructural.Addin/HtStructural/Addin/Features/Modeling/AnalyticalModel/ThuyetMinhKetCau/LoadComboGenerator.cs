using System.Data;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class LoadComboGenerator
{
	private static readonly string[] slhmrh3DFF1;

	private static readonly string[] JEemrwshZSO;

	private static readonly string[] aupmrQawYAa;

	private static readonly string[] CKomr67Va6c;

	private static readonly string[][] Aolmrrfp6PW;

	private static readonly string[][] fnPmrX9trTC;

	internal static object NRYjUv6vBeOJerwsPgeU;

	public static LoadComboData WPNmrBNUgCX(string string_6 = "C2", double double_0 = 1.0)
	{
		LoadComboData loadComboData = new LoadComboData
		{
			CapCongTrinh = string_6,
			GammaNUls = double_0,
			GammaNSls = double_0,
			EnvUlsName = "ENVULS",
			EnvSlsName = "ENVSLS"
		};
		for (int i = 0; i < slhmrh3DFF1.Length; i++)
		{
			loadComboData.LoadCases.Add(new LoadCaseItem
			{
				Type = JEemrwshZSO[i],
				CaseName = slhmrh3DFF1[i],
				Description = aupmrQawYAa[i],
				Note = ((i >= CKomr67Va6c.Length) ? "" : CKomr67Va6c[i])
			});
		}
		loadComboData.UlsTable = C6bmrGfL7hg();
		loadComboData.SlsTable = C6bmrGfL7hg();
		for (int j = 0; j < Aolmrrfp6PW.Length; j++)
		{
			DataRow dataRow = loadComboData.UlsTable.NewRow();
			dataRow["Combo"] = $"ULS{j + 1}";
			dataRow["γn"] = double_0;
			for (int k = 0; k < slhmrh3DFF1.Length; k++)
			{
				dataRow[slhmrh3DFF1[k]] = Aolmrrfp6PW[j][k];
			}
			dataRow["Ghi chú"] = "";
			loadComboData.UlsTable.Rows.Add(dataRow);
		}
		for (int l = 0; l < fnPmrX9trTC.Length; l++)
		{
			DataRow dataRow2 = loadComboData.SlsTable.NewRow();
			dataRow2["Combo"] = $"SLS{l + 1}";
			dataRow2["γn"] = double_0;
			for (int m = 0; m < slhmrh3DFF1.Length; m++)
			{
				dataRow2[slhmrh3DFF1[m]] = fnPmrX9trTC[l][m];
			}
			dataRow2["Ghi chú"] = "";
			loadComboData.SlsTable.Rows.Add(dataRow2);
		}
		return loadComboData;
	}

	static LoadComboGenerator()
	{
		slhmrh3DFF1 = new string[12]
		{
			"DL", "SDL", "WL", "Water", "Machine", "LL2", "LL4", "LL5", "WX", "WY",
			"EX", "EY"
		};
		JEemrwshZSO = new string[12]
		{
			"G", "G", "G", "QL", "QL", "Qt", "Qt", "Qt", "Qt", "Qt",
			"A", "A"
		};
		aupmrQawYAa = new string[12]
		{
			"Trọng lượng bản thân kết cấu", "Tải trọng lớp hoàn thiện", "Tải trọng tường xây, tường bao che, cửa, vách kính...", "Trọng lượng lớp nước trên các mái bằng đầy nước", "Trọng lượng của thiết bị cố định (máy cái, mô tơ, kết cấu chứa...)", "Hoạt tải sử dụng được nêu trong Bảng 2 TCVN 2737:2023", "Hoạt tải sử dụng được nêu trong Bảng 4 TCVN 2737:2023", "Hoạt tải sử dụng được nêu trong Bảng 5 TCVN 2737:2023", "Tải trọng gió phương X", "Tải trọng gió phương Y",
			"Động đất phương X", "Động đất phương Y"
		};
		CKomr67Va6c = new string[12]
		{
			"Phần mềm tự tính", "", "", "", "", "Khu vực E. Khu vực kho", "Khu vực A, B, C, D, H, I, L", "Khu vực F, G, G1", "Gắn vào tâm hình học (Diaphragm)", "Gắn vào tâm hình học (Diaphragm)",
			"", ""
		};
		Aolmrrfp6PW = new string[13][]
		{
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "1.3", "1.2", "", "",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "", "", "2.1", "",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "", "", "", "-2.1",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "", "", "", "2.1",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "", "", "", "",
				"", "-2.1"
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "1*1.3", "1*1.2", "0.9*2.1", "",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "1*1.3", "1*1.2", "0.9*-2.1", "",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "1*1.3", "1*1.2", "", "",
				"0.9*2.1", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "1*1.3", "1*1.2", "", "",
				"0.9*-2.1", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "0.9*1.3", "0.9*1.2", "1*2.1", "",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "0.9*1.3", "0.9*1.2", "1*-2.1", "",
				"", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "0.9*1.3", "0.9*1.2", "", "",
				"1*2.1", ""
			},
			new string[12]
			{
				"1.1", "1.2", "1.2", "1", "1.05", "1.2", "0.9*1.3", "0.9*1.2", "", "",
				"1*-2.1", ""
			}
		};
		fnPmrX9trTC = new string[13][]
		{
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "1", "1", "", "",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "", "", "1", "",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "", "", "-1", "",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "", "", "", "1",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "", "", "", "",
				"", "-1"
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "1", "1", "", "",
				"0.9", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "1", "1", "-0.9", "",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "1", "1", "", "",
				"0.9", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "1", "1", "", "",
				"", "-0.9"
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "0.9", "0.9", "1", "",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "0.9", "0.9", "-1", "",
				"", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "0.9", "0.9", "", "",
				"1", ""
			},
			new string[12]
			{
				"1", "1", "1", "1", "1", "1", "0.9", "0.9", "", "",
				"-1", ""
			}
		};
	}

	[CompilerGenerated]
	internal static DataTable C6bmrGfL7hg()
	{
		DataTable dataTable = new DataTable
		{
			Columns = 
			{
				{
					"Combo",
					typeof(string)
				},
				{
					"γn",
					typeof(double)
				}
			}
		};
		string[] array = slhmrh3DFF1;
		foreach (string columnName in array)
		{
			dataTable.Columns.Add(columnName, typeof(string));
		}
		dataTable.Columns.Add("Ghi chú", typeof(string));
		return dataTable;
	}

	internal static bool w07g9I6vGFR9MeqpiUaw()
	{
		return NRYjUv6vBeOJerwsPgeU == null;
	}
}
