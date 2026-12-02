using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public static class FixedBaseEtabsReader
{
	internal static object OSZbuB6jRS4PKfMn59Wk;

	public static List<string> Ap7xIOqHef1()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return LeyxIgW3CjW();
	}

	public static List<FixedBaseConnectionItem> xUBxIq4HpVV(List<string> list_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return Q8wxIa2a1mw(list_0);
	}

	private static List<string> LeyxIgW3CjW()
	{
		cSapModel cSapModel2 = Connect();
		int NumberNames = 0;
		string[] MyName = null;
		Check(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "đọc danh sách tổ hợp");
		return (MyName ?? new string[0]).ToList();
	}

	private static List<FixedBaseConnectionItem> Q8wxIa2a1mw(List<string> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			throw new InvalidOperationException("Hãy chọn ít nhất một tổ hợp tải trọng ETABS.");
		}
		cSapModel cSapModel2 = Connect();
		eUnits presentUnits = cSapModel2.GetPresentUnits();
		int NumberNames = 0;
		string[] MyName = null;
		Check(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "đọc tổ hợp");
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
		List<FixedBaseConnectionItem> list = new List<FixedBaseConnectionItem>();
		try
		{
			Check(cSapModel2.SetPresentUnits(eUnits.kN_m_C), "đổi đơn vị sang kN-m-C");
			Check(cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput(), "bỏ chọn kết quả cũ");
			foreach (string item2 in list_0)
			{
				Check(cSapModel2.Results.Setup.SetComboSelectedForOutput(item2), "chọn tổ hợp " + item2);
			}
			int NumberItems = 0;
			int[] ObjectType = null;
			string[] ObjectName = null;
			Check(cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName), "đọc phần tử đang chọn");
			for (int j = 0; j < NumberItems; j++)
			{
				if (ObjectType[j] != 2)
				{
					continue;
				}
				string Point = "";
				string Point2 = "";
				Check(cSapModel2.FrameObj.GetPoints(ObjectName[j], ref Point, ref Point2), "đọc điểm đầu cuối frame " + ObjectName[j]);
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				double X2 = 0.0;
				double Y2 = 0.0;
				double Z2 = 0.0;
				Check(cSapModel2.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z), "đọc tọa độ đầu I");
				Check(cSapModel2.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2), "đọc tọa độ đầu J");
				if (Z2 > Z + 1E-05)
				{
					FixedBaseDesignInput fixedBaseDesignInput = yH5xIKbfNdM(cSapModel2, ObjectName[j]);
					int NumberResults = 0;
					string[] Obj = null;
					string[] Elm = null;
					string[] fqIbDS1YTdr = null;
					string[] StepType = null;
					double[] k9wbDWc2KQU = null;
					double[] ElmSta = null;
					double[] StepNum = null;
					double[] P = null;
					double[] V = null;
					double[] V2 = null;
					double[] T = null;
					double[] M = null;
					double[] M2 = null;
					Check(cSapModel2.Results.FrameForce(ObjectName[j], eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref k9wbDWc2KQU, ref Elm, ref ElmSta, ref fqIbDS1YTdr, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2), "đọc nội lực " + ObjectName[j]);
					if (NumberResults != 0)
					{
						FixedBaseConnectionItem fixedBaseConnectionItem = new FixedBaseConnectionItem
						{
							ConnectionId = (list.Count + 1).ToString(),
							ColumnName = fixedBaseDesignInput.ColumnName,
							Story = fixedBaseDesignInput.Story,
							Input = fixedBaseDesignInput
						};
						foreach (string combo in list_0)
						{
							List<int> list2 = (from k in Enumerable.Range(0, NumberResults)
								where fqIbDS1YTdr[k] == combo && Math.Abs(k9wbDWc2KQU[k]) < 1E-05
								select k).ToList();
							if (list2.Count == 0)
							{
								continue;
							}
							foreach (int item3 in list2)
							{
								FixedBaseComboForce item = new FixedBaseComboForce
								{
									ComboName = ((list2.Count != 1) ? (combo + " / " + StepType[item3]) : combo),
									AxialKn = rGDxI47Afpt(0.0 - P[item3]),
									ShearXKn = rGDxI47Afpt(V[item3]),
									ShearYKn = rGDxI47Afpt(V2[item3]),
									MomentXKnm = rGDxI47Afpt(M[item3]),
									MomentYKnm = rGDxI47Afpt(M2[item3]),
									TorsionKnm = rGDxI47Afpt(T[item3])
								};
								fixedBaseConnectionItem.AllCombos.Add(item);
							}
						}
						if (fixedBaseConnectionItem.AllCombos.Count > 0)
						{
							fixedBaseConnectionItem.CurrentForce = fixedBaseConnectionItem.AllCombos.FirstOrDefault();
							list.Add(fixedBaseConnectionItem);
						}
						continue;
					}
					throw new InvalidOperationException("Phần tử " + ObjectName[j] + ": Chưa có kết quả phân tích nội lực.");
				}
				throw new InvalidOperationException("Phần tử " + ObjectName[j] + ": Đầu I không phải chân cột. Hãy kiểm tra trục frame.");
			}
			return list;
		}
		finally
		{
			try
			{
				cSapModel2.SetPresentUnits(presentUnits);
				foreach (KeyValuePair<string, bool> item4 in dictionary)
				{
					cSapModel2.Results.Setup.SetComboSelectedForOutput(item4.Key, item4.Value);
				}
				foreach (KeyValuePair<string, bool> item5 in dictionary2)
				{
					cSapModel2.Results.Setup.SetCaseSelectedForOutput(item5.Key, item5.Value);
				}
			}
			catch
			{
			}
		}
	}

	private static FixedBaseDesignInput yH5xIKbfNdM(cSapModel cSapModel_0, string string_0)
	{
		string PropName = "";
		string SAuto = "";
		Check(cSapModel_0.FrameObj.GetSection(string_0, ref PropName, ref SAuto), "đọc tiết diện frame " + string_0);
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
			Check(cSapModel_0.PropFrame.GetNonPrismatic(PropName, ref NumberItems, ref StartSec, ref EndSec, ref MyLength, ref MyType, ref EI, ref EI2, ref Color, ref Notes, ref GUID), "đọc cột vát " + string_0);
			if (NumberItems < 1 || StartSec == null)
			{
				throw new InvalidOperationException("Cột vát thiếu tiết diện đầu I.");
			}
			Check(cSapModel_0.PropFrame.GetISection(StartSec[0], ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID), "đọc tiết diện đầu I");
			isTapered = true;
		}
		if (!(T > 0.0) || !(T2 > 0.0))
		{
			throw new InvalidOperationException("Phần tử " + string_0 + ": Chỉ hỗ trợ cột tiết diện I/H đối xứng.");
		}
		string Label = "";
		string Story = "";
		Check(cSapModel_0.FrameObj.GetLabelFromName(string_0, ref Label, ref Story), "đọc tên cột");
		double num = Math.Round(T * 1000.0, 1);
		double num2 = Math.Round(T2 * 1000.0, 1);
		double webThicknessMm = Math.Round(Tw * 1000.0, 1);
		double flangeThicknessMm = Math.Round(Tf * 1000.0, 1);
		return new FixedBaseDesignInput
		{
			ColumnName = string_0,
			Story = Story,
			SectionPresetName = PropName,
			HeightMm = num,
			FlangeWidthMm = num2,
			WebThicknessMm = webThicknessMm,
			FlangeThicknessMm = flangeThicknessMm,
			IsTapered = isTapered,
			PlateLengthMm = Math.Round(num + 260.0, 0),
			PlateWidthMm = Math.Round(num2 + 100.0, 0),
			PlateThicknessMm = 25.0
		};
	}

	private static void Check(int code, string op)
	{
		if (code != 0)
		{
			throw new InvalidOperationException($"Lỗi kết nối ETABS khi {op} (mã {code}).");
		}
	}

	private static cSapModel Connect()
	{
		ziyxIEN958U("CSI.ETABS.API.ETABSObject", out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var instance);
		cOAPI obj = instance as cOAPI;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.SapModel;
			if (obj2 != null)
			{
				return (cSapModel)obj2;
			}
		}
		else
		{
			obj2 = null;
		}
		throw new InvalidOperationException("Không kết nối được mô hình ETABS đang mở. Hãy mở ETABS và file mô hình.");
	}

	[DllImport("ole32.dll", CharSet = CharSet.Unicode, EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void ziyxIEN958U(string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid clsid, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object instance);

	[CompilerGenerated]
	internal static double rGDxI47Afpt(double double_0)
	{
		if (!(Math.Abs(double_0) >= 1E-05))
		{
			return 0.0;
		}
		return Math.Round(double_0, 3);
	}

	internal static bool MIHGqb6jJ13KJvEr8KEW()
	{
		return OSZbuB6jRS4PKfMn59Wk == null;
	}
}
