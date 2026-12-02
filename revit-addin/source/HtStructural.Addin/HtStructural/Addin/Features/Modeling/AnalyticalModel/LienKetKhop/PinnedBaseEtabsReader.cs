using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBaseEtabsReader
{
	private static object Y3tNU76NdYg6Sx6xkFnL;

	public static List<string> cM2xunM2PEf()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return MMyxuHmXFxb();
	}

	public static List<PinnedBaseDesignInput> Y80xusvSw7a(List<string> list_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return GpexuUF1u1x(list_0);
	}

	private static List<string> MMyxuHmXFxb()
	{
		cSapModel cSapModel2 = Connect();
		int NumberNames = 0;
		string[] MyName = null;
		Check(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "đọc tổ hợp");
		return (MyName ?? new string[0]).ToList();
	}

	private static List<PinnedBaseDesignInput> GpexuUF1u1x(List<string> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			throw new InvalidOperationException("Hãy tick ít nhất một tổ hợp ETABS.");
		}
		cSapModel cSapModel2 = Connect();
		eUnits presentUnits = cSapModel2.GetPresentUnits();
		int NumberNames = 0;
		string[] MyName = null;
		Check(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "đọc danh sách tổ hợp");
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		string[] array = MyName ?? new string[0];
		foreach (string text in array)
		{
			bool Selected = false;
			Check(cSapModel2.Results.Setup.GetComboSelectedForOutput(text, ref Selected), "đọc lựa chọn tổ hợp");
			dictionary[text] = Selected;
		}
		int NumberNames2 = 0;
		string[] MyName2 = null;
		Check(cSapModel2.LoadCases.GetNameList(ref NumberNames2, ref MyName2), "đọc trường hợp tải");
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
		array = MyName2 ?? new string[0];
		foreach (string text2 in array)
		{
			bool Selected2 = false;
			Check(cSapModel2.Results.Setup.GetCaseSelectedForOutput(text2, ref Selected2), "đọc lựa chọn tải");
			dictionary2[text2] = Selected2;
		}
		List<PinnedBaseDesignInput> list = new List<PinnedBaseDesignInput>();
		try
		{
			Check(cSapModel2.SetPresentUnits(eUnits.kN_m_C), "đổi đơn vị");
			Check(cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput(), "chọn kết quả");
			foreach (string item in list_0)
			{
				Check(cSapModel2.Results.Setup.SetComboSelectedForOutput(item), "chọn " + item);
			}
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			Check(cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName), "đọc đối tượng đang chọn");
			for (int j = 0; j < NumberItems; j++)
			{
				if (ObjectType[j] != 2)
				{
					continue;
				}
				string Point = "";
				string Point2 = "";
				Check(cSapModel2.FrameObj.GetPoints(ObjectName[j], ref Point, ref Point2), "đọc đầu cột");
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				double Z2 = 0.0;
				Check(cSapModel2.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z), "đọc đầu I");
				Check(cSapModel2.PointObj.GetCoordCartesian(Point2, ref X, ref Y, ref Z2), "đọc đầu J");
				if (Z2 > Z + 1E-06)
				{
					PinnedBaseDesignInput pinnedBaseDesignInput = DyBxuLZiJGN(cSapModel2, ObjectName[j]);
					int NumberResults = 0;
					string[] Obj = null;
					string[] Elm = null;
					string[] AnAbvQ0lMWc = null;
					string[] StepType = null;
					double[] VYfbv6F5trv = null;
					double[] ElmSta = null;
					double[] StepNum = null;
					double[] P = null;
					double[] V = null;
					double[] V2 = null;
					double[] T = null;
					double[] M = null;
					double[] M2 = null;
					Check(cSapModel2.Results.FrameForce(ObjectName[j], eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref VYfbv6F5trv, ref Elm, ref ElmSta, ref AnAbvQ0lMWc, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2), "đọc nội lực " + ObjectName[j]);
					if (NumberResults != 0)
					{
						foreach (string combo in list_0)
						{
							List<int> list2 = (from k in Enumerable.Range(0, NumberResults)
								where AnAbvQ0lMWc[k] == combo && Math.Abs(VYfbv6F5trv[k]) < 1E-06
								select k).ToList();
							if (list2.Count != 0)
							{
								foreach (int item2 in list2)
								{
									if (string.Equals(StepType[item2], "Max", StringComparison.OrdinalIgnoreCase) || string.Equals(StepType[item2], "Min", StringComparison.OrdinalIgnoreCase))
									{
										throw new InvalidOperationException(combo + ": tổ hợp bao Max/Min không bảo đảm N và V đồng thời. Chọn các tổ hợp thành phần.");
									}
									pinnedBaseDesignInput.Combos.Add(new PinnedBaseComboForce
									{
										ComboName = ((list2.Count != 1) ? $"{combo} / {StepType[item2]} {StepNum[item2]:G} / {item2}" : combo),
										AxialKn = gCfxuiyKpxQ(0.0 - P[item2]),
										ShearXKn = gCfxuiyKpxQ(V[item2]),
										ShearYKn = gCfxuiyKpxQ(V2[item2]),
										MomentXKnm = gCfxuiyKpxQ(M[item2]),
										MomentYKnm = gCfxuiyKpxQ(M2[item2]),
										TorsionKnm = gCfxuiyKpxQ(T[item2])
									});
								}
								continue;
							}
							throw new InvalidOperationException(ObjectName[j] + ": thiếu nội lực station 0 tại đầu I của " + combo + ". Kiểm tra end offset/output station.");
						}
						list.Add(pinnedBaseDesignInput);
						continue;
					}
					throw new InvalidOperationException(ObjectName[j] + ": chưa có kết quả phân tích.");
				}
				throw new InvalidOperationException(ObjectName[j] + ": đầu I không phải chân cột. Hãy kiểm tra hướng frame.");
			}
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Hãy chọn cột I/H trong ETABS trước khi nạp.");
			}
			return list;
		}
		finally
		{
			List<string> list3 = new List<string>();
			if (cSapModel2.SetPresentUnits(presentUnits) != 0)
			{
				list3.Add("đơn vị");
			}
			foreach (KeyValuePair<string, bool> item3 in dictionary)
			{
				if (cSapModel2.Results.Setup.SetComboSelectedForOutput(item3.Key, item3.Value) != 0)
				{
					list3.Add(item3.Key);
				}
			}
			foreach (KeyValuePair<string, bool> item4 in dictionary2)
			{
				if (cSapModel2.Results.Setup.SetCaseSelectedForOutput(item4.Key, item4.Value) != 0)
				{
					list3.Add(item4.Key);
				}
			}
			if (list3.Count > 0)
			{
				throw new InvalidOperationException("ETABS không khôi phục được: " + string.Join(", ", list3));
			}
		}
	}

	private static PinnedBaseDesignInput DyBxuLZiJGN(cSapModel cSapModel_0, string string_0)
	{
		string PropName = "";
		string SAuto = "";
		Check(cSapModel_0.FrameObj.GetSection(string_0, ref PropName, ref SAuto), "đọc tiết diện");
		string FileName = "";
		string MatProp = "";
		string Notes = "";
		string GUID = "";
		int Color = 0;
		double T = 0.0;
		double T2 = 0.0;
		double Tf = 0.0;
		double Tw = 0.0;
		double T2b = 0.0;
		double Tfb = 0.0;
		bool isTapered = false;
		if (cSapModel_0.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) != 0)
		{
			int NumberItems = 0;
			string[] StartSec = null;
			string[] EndSec = null;
			double[] MyLength = null;
			int[] MyType = null;
			int[] EI = null;
			int[] EI2 = null;
			Check(cSapModel_0.PropFrame.GetNonPrismatic(PropName, ref NumberItems, ref StartSec, ref EndSec, ref MyLength, ref MyType, ref EI, ref EI2, ref Color, ref Notes, ref GUID), "đọc cột vát I/H " + string_0);
			if (NumberItems < 1 || StartSec == null)
			{
				throw new InvalidOperationException("Cột vát thiếu tiết diện đầu I.");
			}
			Check(cSapModel_0.PropFrame.GetISection(StartSec[0], ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID), "đọc tiết diện I/H đầu I");
			isTapered = true;
		}
		if (!(T > 0.0) || T2 <= 0.0 || Math.Abs(T2b - T2) > 1E-06 || Math.Abs(Tfb - Tf) > 1E-06)
		{
			throw new InvalidOperationException(string_0 + ": chỉ hỗ trợ I/H hai cánh đối xứng.");
		}
		string Label = "";
		string Story = "";
		Check(cSapModel_0.FrameObj.GetLabelFromName(string_0, ref Label, ref Story), "đọc tên cột");
		return new PinnedBaseDesignInput
		{
			ColumnName = string_0,
			Story = Story,
			SectionPresetName = PropName,
			HeightMm = Math.Round(T * 1000.0, 1),
			FlangeWidthMm = Math.Round(T2 * 1000.0, 1),
			WebThicknessMm = Math.Round(Tw * 1000.0, 1),
			FlangeThicknessMm = Math.Round(Tf * 1000.0, 1),
			IsTapered = isTapered,
			PlateLengthMm = Math.Round(T * 1000.0 + 100.0, 0),
			PlateWidthMm = Math.Round(T2 * 1000.0 + 100.0, 0)
		};
	}

	private static void Check(int code, string operation)
	{
		if (code != 0)
		{
			throw new InvalidOperationException($"ETABS: lỗi {operation} (mã {code}).");
		}
	}

	private static cSapModel Connect()
	{
		m49xuCtw4O0("CSI.ETABS.API.ETABSObject", out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var instance);
		cOAPI obj = instance as cOAPI;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = obj.SapModel;
			if (obj2 != null)
			{
				return (cSapModel)obj2;
			}
		}
		throw new InvalidOperationException("Không kết nối được mô hình ETABS đang mở.");
	}

	[DllImport("ole32.dll", CharSet = CharSet.Unicode, EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void m49xuCtw4O0(string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid clsid, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object instance);

	[CompilerGenerated]
	internal static double gCfxuiyKpxQ(double double_0)
	{
		if (!(Math.Abs(double_0) >= 1E-05))
		{
			return 0.0;
		}
		return Math.Round(double_0, 3);
	}

	internal static bool XU1fVD6Np5ImE8QSdPZD()
	{
		return Y3tNU76NdYg6Sx6xkFnL == null;
	}
}
