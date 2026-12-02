using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public static class BeamSpliceEtabsReader
{
	private static object pl2hiy6MeXIvF1UGB54n;

	public static List<string> Tp4xJ2fILkp()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return WvBxJyaDnqQ();
	}

	public static List<BeamSpliceConnectionItem> tOOxJfAOjny(List<string> list_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return pbaxJSq5T78(list_0);
	}

	public static List<BeamSpliceForceCombo> KdlxJIoCA0O(List<string> list_0, out string string_0)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return NrIxJ8GMBxh(list_0, out string_0);
	}

	private static List<string> WvBxJyaDnqQ()
	{
		cSapModel cSapModel2 = Connect();
		int NumberNames = 0;
		string[] MyName = null;
		Check(cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName), "doc danh sach to hop");
		return (MyName ?? new string[0]).ToList();
	}

	private static List<BeamSpliceConnectionItem> pbaxJSq5T78(List<string> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			throw new InvalidOperationException("Chua chon to hop nao tu ETABS.");
		}
		cSapModel cSapModel2 = Connect();
		eUnits presentUnits = cSapModel2.GetPresentUnits();
		int NumberItems = 0;
		int[] ObjectType = null;
		string[] ObjectName = null;
		cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
		List<string> list = new List<string>();
		if (NumberItems > 0 && ObjectName != null)
		{
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 2)
				{
					list.Add(ObjectName[i]);
				}
			}
		}
		if (list.Count != 0)
		{
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.RespCombo.GetNameList(ref NumberNames, ref MyName);
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			string[] array = MyName ?? new string[0];
			foreach (string text in array)
			{
				bool Selected = false;
				cSapModel2.Results.Setup.GetComboSelectedForOutput(text, ref Selected);
				dictionary[text] = Selected;
			}
			List<BeamSpliceConnectionItem> list2 = new List<BeamSpliceConnectionItem>();
			try
			{
				cSapModel2.SetPresentUnits(eUnits.kN_m_C);
				cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
				foreach (string item in list_0)
				{
					cSapModel2.Results.Setup.SetComboSelectedForOutput(item);
				}
				int num = 1;
				foreach (string item2 in list)
				{
					BeamSpliceConnectionItem beamSpliceConnectionItem = gnVxJW0pRw7(cSapModel2, item2, num++);
					if (beamSpliceConnectionItem != null)
					{
						list2.Add(beamSpliceConnectionItem);
					}
				}
				return list2;
			}
			finally
			{
				try
				{
					cSapModel2.SetPresentUnits(presentUnits);
					foreach (KeyValuePair<string, bool> item3 in dictionary)
					{
						cSapModel2.Results.Setup.SetComboSelectedForOutput(item3.Key, item3.Value);
					}
				}
				catch
				{
				}
			}
		}
		throw new InvalidOperationException("Chua chon phan tu Frame (Dam/Keo) nao tren giao dien ETABS.");
	}

	private static BeamSpliceConnectionItem gnVxJW0pRw7(cSapModel cSapModel_0, string string_0, int int_0)
	{
		BeamSplicePlateDesignInput beamSplicePlateDesignInput = new BeamSplicePlateDesignInput
		{
			ConnectionId = $"SP{int_0}",
			BeamName = "Keo_" + string_0
		};
		string PropName = "";
		string SAuto = "";
		if (cSapModel_0.FrameObj.GetSection(string_0, ref PropName, ref SAuto) == 0 && !string.IsNullOrEmpty(PropName))
		{
			beamSplicePlateDesignInput.BeamName = string_0 + " (" + PropName + ")";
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
			if (cSapModel_0.PropFrame.GetISection(PropName, ref FileName, ref MatProp, ref T, ref T2, ref Tf, ref Tw, ref T2b, ref Tfb, ref Color, ref Notes, ref GUID) == 0)
			{
				if (T > 0.0)
				{
					beamSplicePlateDesignInput.BeamHeightMm = Math.Round(T * 1000.0, 1);
				}
				if (!(T2 <= 0.0))
				{
					beamSplicePlateDesignInput.BeamFlangeWidthMm = Math.Round(T2 * 1000.0, 1);
				}
				if (!(Tw <= 0.0))
				{
					beamSplicePlateDesignInput.BeamWebThicknessMm = Math.Round(Tw * 1000.0, 1);
				}
				if (!(Tf <= 0.0))
				{
					beamSplicePlateDesignInput.BeamFlangeThicknessMm = Math.Round(Tf * 1000.0, 1);
				}
				beamSplicePlateDesignInput.PlateWidthMm = beamSplicePlateDesignInput.BeamFlangeWidthMm;
				beamSplicePlateDesignInput.PlateHeightMm = beamSplicePlateDesignInput.BeamHeightMm + beamSplicePlateDesignInput.DistFMm + beamSplicePlateDesignInput.DistBMm + beamSplicePlateDesignInput.DistCMm;
			}
		}
		string Point = "";
		string Point2 = "";
		if (cSapModel_0.FrameObj.GetPoints(string_0, ref Point, ref Point2) == 0)
		{
			double X = 0.0;
			double Y = 0.0;
			double Z = 0.0;
			double X2 = 0.0;
			double Y2 = 0.0;
			double Z2 = 0.0;
			cSapModel_0.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
			cSapModel_0.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
			double num = X2 - X;
			double num2 = Y2 - Y;
			double value = Z2 - Z;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 > 0.0001)
			{
				beamSplicePlateDesignInput.BeamSlopePercent = Math.Round(Math.Abs(value) / num3 * 100.0, 1);
			}
		}
		int NumberResults = 0;
		string[] Obj = null;
		double[] ObjSta = null;
		string[] Elm = null;
		double[] ElmSta = null;
		string[] LoadCase = null;
		string[] StepType = null;
		double[] StepNum = null;
		double[] P = null;
		double[] V = null;
		double[] V2 = null;
		double[] T3 = null;
		double[] M = null;
		double[] M2 = null;
		if (cSapModel_0.Results.FrameForce(string_0, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T3, ref M, ref M2) == 0 && NumberResults > 0 && LoadCase != null)
		{
			beamSplicePlateDesignInput.Combos.Clear();
			Dictionary<string, (double, double, double)> dictionary = new Dictionary<string, (double, double, double)>();
			for (int i = 0; i < NumberResults; i++)
			{
				string text = LoadCase[i];
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				double item = P[i];
				double item2 = V[i];
				double value2 = M2[i];
				if (dictionary.ContainsKey(text))
				{
					if (Math.Abs(value2) > dictionary[text].Item1)
					{
						dictionary[text] = (Math.Abs(value2), item, item2);
					}
				}
				else
				{
					dictionary[text] = (Math.Abs(value2), item, item2);
				}
			}
			foreach (KeyValuePair<string, (double, double, double)> item3 in dictionary)
			{
				beamSplicePlateDesignInput.Combos.Add(new BeamSpliceForceCombo
				{
					Name = item3.Key,
					MomentKnm = Math.Round(item3.Value.Item1, 1),
					AxialKn = Math.Round(item3.Value.Item2, 1),
					ShearKn = Math.Round(Math.Abs(item3.Value.Item3), 1),
					IsSelected = true
				});
			}
		}
		if (beamSplicePlateDesignInput.Combos.Count == 0)
		{
			beamSplicePlateDesignInput.Combos.Add(new BeamSpliceForceCombo
			{
				Name = "TH1",
				MomentKnm = 80.0,
				AxialKn = 30.0,
				ShearKn = 20.0,
				IsSelected = true
			});
		}
		BeamSpliceDesignResult result = BeamSpliceCalculator.Calculate(beamSplicePlateDesignInput);
		return new BeamSpliceConnectionItem
		{
			Input = beamSplicePlateDesignInput,
			Result = result
		};
	}

	private static List<BeamSpliceForceCombo> NrIxJ8GMBxh(List<string> list_0, out string string_0)
	{
		string_0 = "";
		cSapModel cSapModel2 = Connect();
		int NumberItems = 0;
		int[] ObjectType = null;
		string[] ObjectName = null;
		cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
		string text = null;
		if (NumberItems > 0 && ObjectName != null)
		{
			for (int i = 0; i < NumberItems; i++)
			{
				if (ObjectType[i] == 2)
				{
					text = ObjectName[i];
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			string PropName = "";
			string SAuto = "";
			cSapModel2.FrameObj.GetSection(text, ref PropName, ref SAuto);
			string_0 = PropName;
			cSapModel2.Results.Setup.DeselectAllCasesAndCombosForOutput();
			foreach (string item3 in list_0)
			{
				cSapModel2.Results.Setup.SetComboSelectedForOutput(item3);
			}
			int NumberResults = 0;
			string[] Obj = null;
			double[] ObjSta = null;
			string[] Elm = null;
			double[] ElmSta = null;
			string[] LoadCase = null;
			string[] StepType = null;
			double[] StepNum = null;
			double[] P = null;
			double[] V = null;
			double[] V2 = null;
			double[] T = null;
			double[] M = null;
			double[] M2 = null;
			Check(cSapModel2.Results.FrameForce(text, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2), "doc noi luc frame");
			List<BeamSpliceForceCombo> list = new List<BeamSpliceForceCombo>();
			if (NumberResults <= 0 || LoadCase == null)
			{
				return list;
			}
			eUnits presentUnits = cSapModel2.GetPresentUnits();
			Dictionary<string, (double, double, double)> dictionary = new Dictionary<string, (double, double, double)>();
			for (int j = 0; j < NumberResults; j++)
			{
				string text2 = LoadCase[j];
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				double double_ = P[j];
				double double_2 = V[j];
				double double_3 = M2[j];
				double item = X4fxJuNBJsb(double_, presentUnits);
				double item2 = X4fxJuNBJsb(double_2, presentUnits);
				double value = Aw0xJ1HjU3H(double_3, presentUnits);
				if (dictionary.ContainsKey(text2))
				{
					(double, double, double) tuple = dictionary[text2];
					if (Math.Abs(value) > tuple.Item1)
					{
						dictionary[text2] = (Math.Abs(value), item, item2);
					}
				}
				else
				{
					dictionary[text2] = (Math.Abs(value), item, item2);
				}
			}
			{
				foreach (KeyValuePair<string, (double, double, double)> item4 in dictionary)
				{
					list.Add(new BeamSpliceForceCombo
					{
						Name = item4.Key,
						MomentKnm = Math.Round(item4.Value.Item1, 1),
						AxialKn = Math.Round(item4.Value.Item2, 1),
						ShearKn = Math.Round(Math.Abs(item4.Value.Item3), 1),
						IsSelected = true
					});
				}
				return list;
			}
		}
		throw new InvalidOperationException("Chua chon phan tu Frame (Dam/Keo) nao tren giao dien ETABS.");
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void rApxJ5fPduN([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		rApxJ5fPduN(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	private static cSapModel Connect()
	{
		try
		{
			return (((cOAPI)GetActiveObject("CSI.ETABS.API.ETABSObject")) ?? throw new InvalidOperationException("Khong the ket noi voi ETABS. Hay dam bao ETABS dang bat va mo file mo hinh.")).SapModel;
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Loi ket noi ETABS: " + ex.Message);
		}
	}

	private static void Check(int ret, string action)
	{
		if (ret != 0)
		{
			throw new InvalidOperationException($"Loi ETABS OAPI khi {action} (code: {ret}).");
		}
	}

	private static double X4fxJuNBJsb(double double_0, eUnits eUnits_0)
	{
		switch (eUnits_0)
		{
		case eUnits.Ton_mm_C:
		case eUnits.Ton_m_C:
			return double_0 * 9.80665;
		case eUnits.N_mm_C:
		case eUnits.N_m_C:
			return double_0 / 1000.0;
		default:
			return double_0;
		}
	}

	private static double Aw0xJ1HjU3H(double double_0, eUnits eUnits_0)
	{
		return eUnits_0 switch
		{
			eUnits.Ton_m_C => double_0 * 9.80665, 
			eUnits.N_mm_C => double_0 / 1000000.0, 
			eUnits.N_m_C => double_0 / 1000.0, 
			eUnits.kN_mm_C => double_0 / 1000.0, 
			eUnits.Ton_mm_C => double_0 * 9.80665 / 1000.0, 
			_ => double_0, 
		};
	}

	internal static bool lQrTYX6MlO5dVfnHPjB1()
	{
		return pl2hiy6MeXIvF1UGB54n == null;
	}
}
