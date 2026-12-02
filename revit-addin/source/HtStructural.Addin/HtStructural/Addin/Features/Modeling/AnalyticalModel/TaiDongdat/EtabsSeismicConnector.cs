using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

internal class EtabsSeismicConnector : ISeismicSoftwareConnector
{
	private readonly EtabsAnalysisConnector JuUxMyEhC7t;

	private readonly cSapModel DNoxMSWF5Xn;

	public static readonly string CuLxMW2VAJx;

	private static object yAn3cK6iji28iyETy6wW;

	public bool IsConnected => DNoxMSWF5Xn != null;

	public EtabsSeismicConnector()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		JuUxMyEhC7t = new EtabsAnalysisConnector();
		DNoxMSWF5Xn = Connect();
	}

	private static cSapModel Connect()
	{
		try
		{
			return ((cOAPI)EtabsAnalysisConnector.GetActiveObject("CSI.ETABS.API.ETABSObject")).SapModel;
		}
		catch (Exception ex)
		{
			throw new Exception("Khong the ket noi den ETABS. Hay chac chan rang ETABS dang chay.\n" + ex.Message);
		}
	}

	public string CrthhRp9b5u()
	{
		return JuUxMyEhC7t.CrthhRp9b5u();
	}

	public List<SeismicStoryItem> TOyhhJZZlB8()
	{
		return (from s in JuUxMyEhC7t.TOyhhJZZlB8()
			select new SeismicStoryItem
			{
				StoryName = s.StoryName,
				Elevation = s.Elevation,
				StoryHeight = s.StoryHeight,
				Lx = s.Bx,
				Ly = s.By,
				CenterX = s.CenterX,
				CenterY = s.CenterY,
				IsIncluded = true
			}).ToList();
	}

	public List<ModalModeItem> ELrhhbZ2d4B()
	{
		return JuUxMyEhC7t.ELrhhbZ2d4B();
	}

	public Dictionary<(string, int), (double, double)> M4VhhvhHJHk()
	{
		Dictionary<(string, int), (double, double)> dictionary = new Dictionary<(string, int), (double, double)>();
		if (IsConnected)
		{
			try
			{
				string[] FieldKeyList = new string[0];
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				if (DNoxMSWF5Xn.DatabaseTables.GetTableForDisplayArray("Diaphragm Center Of Mass Displacements", ref FieldKeyList, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
				{
					return dictionary;
				}
				int num = vOAxMfjPNMj(FieldsKeysIncluded, "Story", "Level");
				int num2 = vOAxMfjPNMj(FieldsKeysIncluded, "StepNum", "Step Num", "Step Number", "Mode");
				int num3 = vOAxMfjPNMj(FieldsKeysIncluded, "UX", "Displ UX", "Ux");
				int num4 = vOAxMfjPNMj(FieldsKeysIncluded, "UY", "Displ UY", "Uy");
				if (num < 0 || num2 < 0 || (num3 < 0 && num4 < 0))
				{
					return dictionary;
				}
				int num5 = FieldsKeysIncluded.Length;
				for (int i = 0; i < NumberRecords; i++)
				{
					int num6 = i * num5;
					string text = TableData[num6 + num] ?? "";
					if (!string.IsNullOrWhiteSpace(text))
					{
						int num7 = (int)Math.Round(ErdxMIoeIdD(TableData, num6, num2));
						if (num7 > 0)
						{
							double item = ((num3 < 0) ? 0.0 : ErdxMIoeIdD(TableData, num6, num3));
							double item2 = ((num4 < 0) ? 0.0 : ErdxMIoeIdD(TableData, num6, num4));
							dictionary[(text, num7)] = (item, item2);
						}
					}
				}
			}
			catch
			{
			}
			return dictionary;
		}
		return dictionary;
	}

	public (double, double) L25hhBy9eu3(string string_1)
	{
		return JuUxMyEhC7t.L25hhBy9eu3(string_1);
	}

	public List<(string, string, double, double)> IN5hhGSLrEm()
	{
		return JuUxMyEhC7t.IN5hhGSLrEm();
	}

	public List<(string, int)> I1Rhhho3W6F()
	{
		return JuUxMyEhC7t.I1Rhhho3W6F();
	}

	public List<string> lZMhhwv819Y()
	{
		List<string> list = new List<string>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (DNoxMSWF5Xn.LoadCases.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return list;
			}
			cCaseResponseSpectrum responseSpectrum = DNoxMSWF5Xn.LoadCases.ResponseSpectrum;
			string[] array = MyName;
			foreach (string text in array)
			{
				try
				{
					int NumberLoads = 0;
					string[] LoadName = null;
					string[] Func = null;
					string[] CSys = null;
					double[] SF = null;
					double[] Ang = null;
					if (responseSpectrum.GetLoads(text, ref NumberLoads, ref LoadName, ref Func, ref SF, ref CSys, ref Ang) == 0)
					{
						list.Add(text);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list.OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase).ToList();
	}

	public bool VtLhhQ1sZwT()
	{
		return JuUxMyEhC7t.VtLhhQ1sZwT();
	}

	public bool qnghh68d05Q()
	{
		try
		{
			return IsConnected && DNoxMSWF5Xn.GetModelIsLocked();
		}
		catch
		{
			return false;
		}
	}

	public bool UhLhhrJjvI0()
	{
		try
		{
			return IsConnected && DNoxMSWF5Xn.SetModelIsLocked(Lockit: false) == 0;
		}
		catch
		{
			return false;
		}
	}

	public Dictionary<string, double> jBXhhD50ChS()
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		if (IsConnected)
		{
			try
			{
				DNoxMSWF5Xn.SetPresentUnits(eUnits.kN_m_C);
			}
			catch
			{
			}
			if (!YSVxMQX1lpq("Centers Of Mass And Rigidity", new string[2] { "MassX", "Mass X" }, dictionary))
			{
				if (!YSVxMQX1lpq("Mass Summary by Story", new string[3] { "UX", "Mass X", "MassX" }, dictionary))
				{
					YSVxMQX1lpq("Assembled Joint Masses", new string[3] { "UX", "Mass X", "MassX" }, dictionary);
					return dictionary;
				}
				return dictionary;
			}
			return dictionary;
		}
		return dictionary;
	}

	private bool YSVxMQX1lpq(string string_1, string[] string_2, Dictionary<string, double> dictionary_0)
	{
		try
		{
			string[] FieldKeyList = new string[0];
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (DNoxMSWF5Xn.DatabaseTables.GetTableForDisplayArray(string_1, ref FieldKeyList, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
			{
				return false;
			}
			int num = vOAxMfjPNMj(FieldsKeysIncluded, "Story", "Level");
			int num2 = vOAxMfjPNMj(FieldsKeysIncluded, string_2);
			if (num < 0 || num2 < 0)
			{
				return false;
			}
			int num3 = FieldsKeysIncluded.Length;
			Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < NumberRecords; i++)
			{
				int num4 = i * num3;
				string text = TableData[num4 + num] ?? "";
				if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "Base", StringComparison.OrdinalIgnoreCase))
				{
					double num5 = ErdxMIoeIdD(TableData, num4, num2);
					if (!(num5 <= 0.0))
					{
						dictionary[text] = ((!dictionary.TryGetValue(text, out var value)) ? 0.0 : value) + num5;
					}
				}
			}
			if (dictionary.Count != 0)
			{
				foreach (KeyValuePair<string, double> item in dictionary)
				{
					dictionary_0[item.Key] = Math.Round(item.Value, 3);
				}
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public (bool, string) DirhhXGXGYc(string string_1)
	{
		if (IsConnected)
		{
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				try
				{
					eLoadPatternType MyType = (eLoadPatternType)0;
					if (DNoxMSWF5Xn.LoadPatterns.GetLoadType(string_1, ref MyType) != 0)
					{
						int num = DNoxMSWF5Xn.LoadPatterns.Add(string_1, eLoadPatternType.Quake);
						return (num != 0) ? (false, $"Khong tao duoc Load Pattern '{string_1}' (ret={num}).") : (true, "Da tao Load Pattern '" + string_1 + "' (Seismic).");
					}
					return (true, "Pattern '" + string_1 + "' da ton tai.");
				}
				catch (Exception ex)
				{
					return (false, ex.Message);
				}
			}
			return (false, "Ten Load Pattern rong.");
		}
		return (false, "Khong ket noi duoc ETABS.");
	}

	public (bool, string) GIfhh0JRCm9(string string_1, List<StoryLateralLoad> list_0)
	{
		if (IsConnected)
		{
			if (!string.IsNullOrEmpty(string_1))
			{
				if (list_0 == null || list_0.Count == 0)
				{
					return (false, "Khong co du lieu tai de gan.");
				}
				try
				{
					if (DNoxMSWF5Xn.SetPresentUnits(eUnits.kN_m_C) == 0)
					{
						if (!DNoxMSWF5Xn.GetModelIsLocked())
						{
							eLoadPatternType MyType = (eLoadPatternType)0;
							if (DNoxMSWF5Xn.LoadPatterns.GetLoadType(string_1, ref MyType) == 0)
							{
								try
								{
									string CodeName = "";
									if (DNoxMSWF5Xn.LoadPatterns.GetAutoSeismicCode(string_1, ref CodeName) == 0 && !string.IsNullOrEmpty(CodeName) && !CodeName.Equals("None", StringComparison.OrdinalIgnoreCase))
									{
										return (false, $"Load Pattern '{string_1}' dang co Auto Lateral Load = '{CodeName}'.\n" + "Vao Define > Load Patterns, doi Auto Lateral Load = None roi gan lai.");
									}
								}
								catch
								{
								}
								int num = 0;
								List<string> list = new List<string>();
								List<string> list2 = new List<string>();
								foreach (StoryLateralLoad item in list_0)
								{
									try
									{
										string text = qFnxM6ksPoT(item.Story, item.X, item.Y);
										if (!string.IsNullOrEmpty(text))
										{
											double[] Value = new double[6] { item.Fx, item.Fy, 0.0, 0.0, 0.0, item.Mz };
											int num2 = DNoxMSWF5Xn.PointObj.SetLoadForce(text, string_1, ref Value, Replace: true);
											if (num2 != 0)
											{
												list2.Add($"  {item.Story} -> {text}: ret={num2}");
											}
											else
											{
												num++;
												double value = ((Math.Abs(item.Fx) <= 0.0) ? item.Fy : item.Fx);
												list.Add($"  {item.Story} -> {text}: F={value:F1} kN, Mz={item.Mz:F1} kNm");
											}
										}
										else
										{
											list2.Add("  " + item.Story + ": khong tim thay Joint.");
										}
									}
									catch (Exception ex)
									{
										list2.Add("  " + item.Story + ": " + ex.Message);
									}
								}
								StringBuilder YyUbLn9Rws7 = new StringBuilder();
								StringBuilder stringBuilder = YyUbLn9Rws7;
								StringBuilder stringBuilder2 = stringBuilder;
								StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
								handler.AppendLiteral("Pattern: ");
								handler.AppendFormatted(string_1);
								stringBuilder2.AppendLine(ref handler);
								stringBuilder = YyUbLn9Rws7;
								StringBuilder stringBuilder3 = stringBuilder;
								handler = new StringBuilder.AppendInterpolatedStringHandler(14, 2, stringBuilder);
								handler.AppendLiteral("Da gan: ");
								handler.AppendFormatted(num);
								handler.AppendLiteral("/");
								handler.AppendFormatted(list_0.Count);
								handler.AppendLiteral(" tang");
								stringBuilder3.AppendLine(ref handler);
								if (list.Count > 0)
								{
									YyUbLn9Rws7.AppendLine("Chi tiet:");
									list.ForEach((string d) =>
									{
										YyUbLn9Rws7.AppendLine(d);
									});
								}
								if (list2.Count > 0)
								{
									YyUbLn9Rws7.AppendLine("Loi:");
									list2.ForEach((string e) =>
									{
										YyUbLn9Rws7.AppendLine(e);
									});
								}
								if (num > 0)
								{
									try
									{
										DNoxMSWF5Xn.View.RefreshView(0, Zoom: false);
									}
									catch
									{
									}
									YyUbLn9Rws7.AppendLine("Kiem tra trong ETABS: Display > Show Load Assigns > Joint > chon pattern.");
								}
								return (num > 0, YyUbLn9Rws7.ToString());
							}
							return (false, "Load Pattern '" + string_1 + "' khong ton tai trong ETABS.");
						}
						return (false, "Model ETABS dang bi khoa (da co ket qua phan tich). Hay Unlock model (Analyze > Unlock Model) roi gan lai.");
					}
					return (false, "Khong the chuyen don vi ETABS ve kN.m.");
				}
				catch (Exception ex2)
				{
					return (false, "Loi khi gan tai: " + ex2.Message);
				}
			}
			return (false, "Chua chon Load Pattern.");
		}
		return (false, "Khong ket noi duoc ETABS.");
	}

	private string qFnxM6ksPoT(string string_1, double double_0, double double_1)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			DNoxMSWF5Xn.PointObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null)
			{
				return null;
			}
			string result = null;
			double num = double.MaxValue;
			string[] array = MyName;
			foreach (string text in array)
			{
				try
				{
					string Label = "";
					string Story = "";
					DNoxMSWF5Xn.PointObj.GetLabelFromName(text, ref Label, ref Story);
					if (string.Equals(Story, string_1, StringComparison.OrdinalIgnoreCase))
					{
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						DNoxMSWF5Xn.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Z);
						double num2 = (X - double_0) * (X - double_0) + (Y - double_1) * (Y - double_1);
						if (!(num2 >= num))
						{
							num = num2;
							result = text;
						}
					}
				}
				catch
				{
				}
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	public (bool, string) ERFhh2ohPff(ResponseSpectrumCaseDefinition responseSpectrumCaseDefinition_0)
	{
		if (IsConnected)
		{
			if (responseSpectrumCaseDefinition_0?.Points == null || responseSpectrumCaseDefinition_0.Points.Count < 2)
			{
				return (false, "Chua co du lieu pho.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(36, 4, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
			handler.AppendLiteral("] Tao RS case '");
			handler.AppendFormatted(responseSpectrumCaseDefinition_0.CaseName);
			handler.AppendLiteral("' (huong U");
			handler.AppendFormatted(responseSpectrumCaseDefinition_0.Direction);
			handler.AppendLiteral(") — ham '");
			handler.AppendFormatted(responseSpectrumCaseDefinition_0.YrdxMJJ9nrT);
			handler.AppendLiteral("'");
			stringBuilder3.AppendLine(ref handler);
			try
			{
				try
				{
					string Version = "";
					double MyVersionNumber = 0.0;
					DNoxMSWF5Xn.GetVersion(ref Version, ref MyVersionNumber);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(11, 2, stringBuilder2);
					handler.AppendLiteral("  ETABS ");
					handler.AppendFormatted(Version);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(MyVersionNumber);
					handler.AppendLiteral(")");
					stringBuilder4.AppendLine(ref handler);
				}
				catch
				{
				}
				eUnits eUnits2 = (eUnits)0;
				try
				{
					eUnits2 = DNoxMSWF5Xn.GetPresentUnits();
				}
				catch
				{
				}
				DNoxMSWF5Xn.SetPresentUnits(eUnits.kN_m_C);
				if (DNoxMSWF5Xn.GetModelIsLocked())
				{
					stringBuilder.AppendLine("  Model dang bi khoa => dung.");
					S74xM05eXYa(stringBuilder);
					return (false, "Model ETABS dang bi khoa (da co ket qua phan tich). Hay Unlock model roi tao lai.");
				}
				var (flag, value) = V5oxMrgjCec(responseSpectrumCaseDefinition_0.YrdxMJJ9nrT, responseSpectrumCaseDefinition_0.Points, responseSpectrumCaseDefinition_0.UseDesignSpectrum, responseSpectrumCaseDefinition_0.x03xMbjYYrH, stringBuilder);
				if (flag)
				{
					try
					{
						int NumberNames = 0;
						string[] MyName = null;
						DNoxMSWF5Xn.Func.GetNameList(ref NumberNames, ref MyName);
						bool flag2 = MyName?.Any((string f) => string.Equals(f, responseSpectrumCaseDefinition_0.YrdxMJJ9nrT, StringComparison.OrdinalIgnoreCase)) ?? false;
						stringBuilder.AppendLine((!flag2) ? ("  CANH BAO: ham pho '" + responseSpectrumCaseDefinition_0.YrdxMJJ9nrT + "' KHONG co trong danh sach Functions!") : ("  Kiem tra: ham pho '" + responseSpectrumCaseDefinition_0.YrdxMJJ9nrT + "' co trong model."));
					}
					catch (Exception ex)
					{
						stringBuilder.AppendLine("  (khong doc duoc danh sach ham pho: " + ex.Message + ")");
					}
					cCaseResponseSpectrum responseSpectrum = DNoxMSWF5Xn.LoadCases.ResponseSpectrum;
					int num = responseSpectrum.SetCase(responseSpectrumCaseDefinition_0.CaseName);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 2, stringBuilder2);
					handler.AppendLiteral("  ResponseSpectrum.SetCase '");
					handler.AppendFormatted(responseSpectrumCaseDefinition_0.CaseName);
					handler.AppendLiteral("': ");
					handler.AppendFormatted((num != 0) ? ("ret=" + num) : "OK");
					stringBuilder5.AppendLine(ref handler);
					if (num == 0)
					{
						string text = ENaxM2X8I4i(responseSpectrumCaseDefinition_0.PjixMv7sHyX);
						try
						{
							int num2 = responseSpectrum.SetModalCase(responseSpectrumCaseDefinition_0.CaseName, text);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder6 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(21, 2, stringBuilder2);
							handler.AppendLiteral("  SetModalCase = '");
							handler.AppendFormatted(text);
							handler.AppendLiteral("': ");
							handler.AppendFormatted((num2 != 0) ? ("ret=" + num2) : "OK");
							stringBuilder6.AppendLine(ref handler);
						}
						catch (Exception ex2)
						{
							stringBuilder.AppendLine("  SetModalCase loi: " + ex2.Message);
						}
						string[] LoadName = new string[1] { (responseSpectrumCaseDefinition_0.Direction != 2) ? "U1" : "U2" };
						string[] Func = new string[1] { responseSpectrumCaseDefinition_0.YrdxMJJ9nrT };
						double[] SF = new double[1] { 1.0 };
						string[] CSys = new string[1] { "Global" };
						double[] Ang = new double[1];
						int num3 = responseSpectrum.SetLoads(responseSpectrumCaseDefinition_0.CaseName, 1, ref LoadName, ref Func, ref SF, ref CSys, ref Ang);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(19, 3, stringBuilder2);
						handler.AppendLiteral("  SetLoads ");
						handler.AppendFormatted(LoadName[0]);
						handler.AppendLiteral(" x SF=");
						handler.AppendFormatted(SF[0]);
						handler.AppendLiteral(": ");
						handler.AppendFormatted((num3 != 0) ? ("ret=" + num3) : "OK");
						stringBuilder7.AppendLine(ref handler);
						if (num3 == 0)
						{
							try
							{
								int num4 = responseSpectrum.SetModalComb_1(responseSpectrumCaseDefinition_0.CaseName, 1, 0.0, 0.0, 0, 0.0);
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder8 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
								handler.AppendLiteral("  SetModalComb_1 (CQC): ");
								handler.AppendFormatted((num4 != 0) ? ("ret=" + num4) : "OK");
								stringBuilder8.AppendLine(ref handler);
							}
							catch (Exception ex3)
							{
								stringBuilder.AppendLine("  SetModalComb_1 loi: " + ex3.Message);
								try
								{
									int num5 = responseSpectrum.SetModalComb(responseSpectrumCaseDefinition_0.CaseName, 1, 0.0, 0.0, 0.0);
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder9 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
									handler.AppendLiteral("  SetModalComb (CQC, fallback): ");
									handler.AppendFormatted((num5 != 0) ? ("ret=" + num5) : "OK");
									stringBuilder9.AppendLine(ref handler);
								}
								catch (Exception ex4)
								{
									stringBuilder.AppendLine("  SetModalComb loi: " + ex4.Message);
								}
							}
							try
							{
								int num6 = responseSpectrum.SetDirComb(responseSpectrumCaseDefinition_0.CaseName, 1, 0.0);
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder10 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
								handler.AppendLiteral("  SetDirComb (SRSS): ");
								handler.AppendFormatted((num6 != 0) ? ("ret=" + num6) : "OK");
								stringBuilder10.AppendLine(ref handler);
							}
							catch (Exception ex5)
							{
								stringBuilder.AppendLine("  SetDirComb loi: " + ex5.Message);
							}
							try
							{
								int num7 = responseSpectrum.SetEccentricity(responseSpectrumCaseDefinition_0.CaseName, responseSpectrumCaseDefinition_0.Vq3xMDnVTwl);
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder11 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(20, 2, stringBuilder2);
								handler.AppendLiteral("  SetEccentricity ");
								handler.AppendFormatted(responseSpectrumCaseDefinition_0.Vq3xMDnVTwl, "P0");
								handler.AppendLiteral(": ");
								handler.AppendFormatted((num7 != 0) ? ("ret=" + num7) : "OK");
								stringBuilder11.AppendLine(ref handler);
							}
							catch (Exception ex6)
							{
								stringBuilder.AppendLine("  SetEccentricity loi: " + ex6.Message);
							}
							try
							{
								int num8 = responseSpectrum.SetDampConstant(responseSpectrumCaseDefinition_0.CaseName, responseSpectrumCaseDefinition_0.x03xMbjYYrH);
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder12 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(20, 2, stringBuilder2);
								handler.AppendLiteral("  SetDampConstant ");
								handler.AppendFormatted(responseSpectrumCaseDefinition_0.x03xMbjYYrH, "P0");
								handler.AppendLiteral(": ");
								handler.AppendFormatted((num8 != 0) ? ("ret=" + num8) : "OK");
								stringBuilder12.AppendLine(ref handler);
							}
							catch (Exception ex7)
							{
								stringBuilder.AppendLine("  SetDampConstant loi: " + ex7.Message);
							}
							int NumberNames2 = 0;
							string[] MyName2 = null;
							DNoxMSWF5Xn.LoadCases.GetNameList(ref NumberNames2, ref MyName2);
							bool flag3 = MyName2?.Any((string c) => string.Equals(c, responseSpectrumCaseDefinition_0.CaseName, StringComparison.OrdinalIgnoreCase)) ?? false;
							stringBuilder.AppendLine((!flag3) ? ("  CANH BAO: khong tim thay case '" + responseSpectrumCaseDefinition_0.CaseName + "' trong danh sach Load Cases!") : ("  Kiem tra: case '" + responseSpectrumCaseDefinition_0.CaseName + "' co trong Load Cases."));
							if (flag3)
							{
								try
								{
									int NumberLoads = 0;
									string[] LoadName2 = null;
									string[] Func2 = null;
									string[] CSys2 = null;
									double[] SF2 = null;
									double[] Ang2 = null;
									responseSpectrum.GetLoads(responseSpectrumCaseDefinition_0.CaseName, ref NumberLoads, ref LoadName2, ref Func2, ref SF2, ref CSys2, ref Ang2);
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder13 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder2);
									handler.AppendLiteral("  Doc lai: ");
									handler.AppendFormatted(NumberLoads);
									handler.AppendLiteral(" load — ");
									handler.AppendFormatted((NumberLoads <= 0) ? "TRONG" : $"{LoadName2[0]} / {Func2[0]} / SF={SF2[0]}");
									stringBuilder13.AppendLine(ref handler);
								}
								catch (Exception ex8)
								{
									stringBuilder.AppendLine("  (khong doc lai duoc loads: " + ex8.Message + ")");
								}
								stringBuilder.AppendLine("  Kiem tra trong ETABS: Define > Load Cases (KHONG phai Load Patterns) va Define > Functions > Response Spectrum.");
							}
							try
							{
								DNoxMSWF5Xn.View.RefreshView(0, Zoom: false);
							}
							catch
							{
							}
							if (eUnits2 > (eUnits)0)
							{
								try
								{
									DNoxMSWF5Xn.SetPresentUnits(eUnits2);
								}
								catch
								{
								}
							}
							S74xM05eXYa(stringBuilder);
							string item = ((!flag3) ? ("Tao Case '" + responseSpectrumCaseDefinition_0.CaseName + "' that bai. Xem log tai " + CuLxMW2VAJx) : $"Case '{responseSpectrumCaseDefinition_0.CaseName}' (U{responseSpectrumCaseDefinition_0.Direction}): OK ({responseSpectrumCaseDefinition_0.Points?.Count ?? 0} diem pho, ham '{responseSpectrumCaseDefinition_0.YrdxMJJ9nrT}').");
							return (flag3, item);
						}
						if (eUnits2 > (eUnits)0)
						{
							try
							{
								DNoxMSWF5Xn.SetPresentUnits(eUnits2);
							}
							catch
							{
							}
						}
						S74xM05eXYa(stringBuilder);
						return (false, $"Khong gan duoc tai cho Case '{responseSpectrumCaseDefinition_0.CaseName}' (ret={num3}). Xem log tai {CuLxMW2VAJx}");
					}
					if (eUnits2 > (eUnits)0)
					{
						try
						{
							DNoxMSWF5Xn.SetPresentUnits(eUnits2);
						}
						catch
						{
						}
					}
					S74xM05eXYa(stringBuilder);
					return (false, $"Khong tao/cap nhat duoc Case '{responseSpectrumCaseDefinition_0.CaseName}' (ret={num}). Xem log tai {CuLxMW2VAJx}");
				}
				if (eUnits2 > (eUnits)0)
				{
					try
					{
						DNoxMSWF5Xn.SetPresentUnits(eUnits2);
					}
					catch
					{
					}
				}
				S74xM05eXYa(stringBuilder);
				return (false, $"Khong tao duoc ham pho '{responseSpectrumCaseDefinition_0.YrdxMJJ9nrT}': {value}. Xem chi tiet tai {CuLxMW2VAJx}");
			}
			catch (Exception ex9)
			{
				stringBuilder.AppendLine("Loi: " + ex9.Message);
				S74xM05eXYa(stringBuilder);
				return (false, "Loi khi tao Case '" + responseSpectrumCaseDefinition_0.CaseName + "': " + ex9.Message);
			}
		}
		return (false, "Khong ket noi duoc ETABS.");
	}

	private (bool, string) V5oxMrgjCec(string string_1, List<SpectrumPoint> list_0, bool bool_0, double double_0, StringBuilder stringBuilder_0)
	{
		List<SpectrumPoint> list = agtxMXAM06r(list_0, bool_0);
		if (list.Count >= 2)
		{
			StringBuilder stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(35, 2, stringBuilder);
			handler.AppendLiteral("  Bat dau tao ham pho '");
			handler.AppendFormatted(string_1);
			handler.AppendLiteral("' (");
			handler.AppendFormatted(list.Count);
			handler.AppendLiteral(" diem)...");
			stringBuilder2.AppendLine(ref handler);
			try
			{
				string text = "Functions - Response Spectrum - User Defined";
				try
				{
					int NumberTables = 0;
					string[] TableKey = null;
					string[] TableName = null;
					int[] ImportType = null;
					if (DNoxMSWF5Xn.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType) == 0 && TableKey != null)
					{
						string text2 = TableKey.FirstOrDefault((string k) => k.IndexOf("Response Spectrum", StringComparison.OrdinalIgnoreCase) >= 0 && k.IndexOf("User", StringComparison.OrdinalIgnoreCase) >= 0);
						if (!string.IsNullOrEmpty(text2))
						{
							text = text2;
						}
					}
				}
				catch
				{
				}
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				int tableForEditingArray = DNoxMSWF5Xn.DatabaseTables.GetTableForEditingArray(text, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder3 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(61, 3, stringBuilder);
				handler.AppendLiteral("  DatabaseTables.GetTableForEditingArray '");
				handler.AppendFormatted(text);
				handler.AppendLiteral("': ret=");
				handler.AppendFormatted(tableForEditingArray);
				handler.AppendLiteral(", dataCount=");
				handler.AppendFormatted(NumberRecords);
				stringBuilder3.AppendLine(ref handler);
				if (FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
				{
					int NumberFields = 0;
					string[] FieldName = null;
					string[] Description = null;
					string[] UnitsString = null;
					bool[] IsImportable = null;
					DNoxMSWF5Xn.DatabaseTables.GetAllFieldsInTable(text, ref TableVersion, ref NumberFields, ref FieldsKeysIncluded, ref FieldName, ref Description, ref UnitsString, ref IsImportable);
				}
				if (FieldsKeysIncluded != null && FieldsKeysIncluded.Length != 0)
				{
					int num = FieldsKeysIncluded.Length;
					int num2 = vOAxMfjPNMj(FieldsKeysIncluded, "Name", "FunctionName", "Func");
					int num3 = vOAxMfjPNMj(FieldsKeysIncluded, "Period", "Per", "Time", "T");
					int num4 = vOAxMfjPNMj(FieldsKeysIncluded, "Value", "Accel", "Value/g", "Sa", "Acceleration");
					int num5 = vOAxMfjPNMj(FieldsKeysIncluded, "DampingRatio", "Damping", "Damp", "DampRatio");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder4 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder);
					handler.AppendLiteral("  Cac cot: Name=");
					handler.AppendFormatted(num2);
					handler.AppendLiteral(", Period=");
					handler.AppendFormatted(num3);
					handler.AppendLiteral(", Value=");
					handler.AppendFormatted(num4);
					handler.AppendLiteral(", Damp=");
					handler.AppendFormatted(num5);
					handler.AppendLiteral(" (tong ");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" cot)");
					stringBuilder4.AppendLine(ref handler);
					if (num2 >= 0 && num3 >= 0 && num4 >= 0)
					{
						List<string[]> list2 = new List<string[]>();
						if (TableData != null && NumberRecords > 0)
						{
							for (int num6 = 0; num6 < NumberRecords; num6++)
							{
								if (!string.Equals(TableData[num6 * num + num2], string_1, StringComparison.OrdinalIgnoreCase))
								{
									string[] array = new string[num];
									Array.Copy(TableData, num6 * num, array, 0, num);
									list2.Add(array);
								}
							}
						}
						foreach (SpectrumPoint item in list)
						{
							string[] array2 = new string[num];
							for (int num7 = 0; num7 < num; num7++)
							{
								array2[num7] = "";
							}
							array2[num2] = string_1;
							array2[num3] = item.T.ToString("0.0000", CultureInfo.InvariantCulture);
							array2[num4] = ((!bool_0) ? item.Se : item.Sd).ToString("0.0000", CultureInfo.InvariantCulture);
							if (num5 >= 0)
							{
								array2[num5] = double_0.ToString("0.0000", CultureInfo.InvariantCulture);
							}
							list2.Add(array2);
						}
						int count = list2.Count;
						string[] TableData2 = new string[count * num];
						for (int num8 = 0; num8 < count; num8++)
						{
							Array.Copy(list2[num8], 0, TableData2, num8 * num, num);
						}
						int value = DNoxMSWF5Xn.DatabaseTables.SetTableForEditingArray(text, ref TableVersion, ref FieldsKeysIncluded, count, ref TableData2);
						stringBuilder = stringBuilder_0;
						StringBuilder stringBuilder5 = stringBuilder;
						handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder);
						handler.AppendLiteral("  DatabaseTables.SetTableForEditingArray: ret=");
						handler.AppendFormatted(value);
						handler.AppendLiteral(", totalRows=");
						handler.AppendFormatted(count);
						stringBuilder5.AppendLine(ref handler);
						int NumFatalErrors = 0;
						int NumErrorMsgs = 0;
						int NumWarnMsgs = 0;
						int NumInfoMsgs = 0;
						string ImportLog = "";
						int value2 = DNoxMSWF5Xn.DatabaseTables.ApplyEditedTables(FillImportLog: true, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
						stringBuilder = stringBuilder_0;
						StringBuilder stringBuilder6 = stringBuilder;
						handler = new StringBuilder.AppendInterpolatedStringHandler(61, 4, stringBuilder);
						handler.AppendLiteral("  DatabaseTables.ApplyEditedTables: ret=");
						handler.AppendFormatted(value2);
						handler.AppendLiteral(", fatal=");
						handler.AppendFormatted(NumFatalErrors);
						handler.AppendLiteral(", err=");
						handler.AppendFormatted(NumErrorMsgs);
						handler.AppendLiteral(", warn=");
						handler.AppendFormatted(NumWarnMsgs);
						stringBuilder6.AppendLine(ref handler);
						if (!string.IsNullOrWhiteSpace(ImportLog))
						{
							stringBuilder_0.AppendLine("  ImportLog: " + ImportLog.Trim());
						}
						if (NumFatalErrors == 0 && NumErrorMsgs == 0)
						{
							stringBuilder = stringBuilder_0;
							StringBuilder stringBuilder7 = stringBuilder;
							handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder);
							handler.AppendLiteral("  Tao ham pho qua DatabaseTables thanh cong (");
							handler.AppendFormatted(list.Count);
							handler.AppendLiteral(" diem).");
							stringBuilder7.AppendLine(ref handler);
							return (true, "OK");
						}
					}
				}
			}
			catch (Exception ex)
			{
				stringBuilder_0.AppendLine("  DatabaseTables exception: " + ex.Message);
			}
			try
			{
				string text3 = Path.Combine(Path.GetTempPath(), "ETABS_RS_" + string_1 + ".txt");
				StringBuilder stringBuilder8 = new StringBuilder();
				foreach (SpectrumPoint item2 in list)
				{
					double num9 = ((!bool_0) ? item2.Se : item2.Sd);
					stringBuilder = stringBuilder8;
					StringBuilder stringBuilder9 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder);
					handler.AppendFormatted(item2.T.ToString("0.0000", CultureInfo.InvariantCulture));
					handler.AppendLiteral("\t");
					handler.AppendFormatted(num9.ToString("0.0000", CultureInfo.InvariantCulture));
					stringBuilder9.AppendLine(ref handler);
				}
				File.WriteAllText(text3, stringBuilder8.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				int num10 = DNoxMSWF5Xn.Func.FuncRS.SetFromFile(string_1, text3, 0, double_0, 1);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder10 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder);
				handler.AppendLiteral("  FuncRS.SetFromFile: ret=");
				handler.AppendFormatted(num10);
				stringBuilder10.AppendLine(ref handler);
				if (num10 == 0)
				{
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder11 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder);
					handler.AppendLiteral("  Tao ham pho qua SetFromFile thanh cong (");
					handler.AppendFormatted(list.Count);
					handler.AppendLiteral(" diem).");
					stringBuilder11.AppendLine(ref handler);
					return (true, "OK");
				}
			}
			catch (Exception ex2)
			{
				stringBuilder_0.AppendLine("  SetFromFile exception: " + ex2.Message);
			}
			try
			{
				double[] Period = list.Select((SpectrumPoint p) => p.T).ToArray();
				double[] Value = list.Select((SpectrumPoint p) => bool_0 ? p.Sd : p.Se).ToArray();
				int num11 = DNoxMSWF5Xn.Func.FuncRS.SetUser(string_1, Period.Length, ref Period, ref Value, double_0);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder12 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder);
				handler.AppendLiteral("  FuncRS.SetUser: ret=");
				handler.AppendFormatted(num11);
				stringBuilder12.AppendLine(ref handler);
				if (num11 == 0)
				{
					return (true, "OK");
				}
			}
			catch (Exception ex3)
			{
				stringBuilder_0.AppendLine("  FuncRS.SetUser exception: " + ex3.Message);
			}
			return (false, "Khong the tao ham pho qua DatabaseTables hoac SetFromFile.");
		}
		return (false, "Du lieu pho khong du (it hon 2 diem).");
	}

	private static List<SpectrumPoint> agtxMXAM06r(List<SpectrumPoint> list_0, bool bool_0)
	{
		if (list_0 != null)
		{
			return (from p in list_0
				where !double.IsNaN(p.T) && !double.IsInfinity(p.T) && !double.IsNaN(bool_0 ? p.Sd : p.Se) && !double.IsInfinity(bool_0 ? p.Sd : p.Se) && p.T >= 0.0
				orderby p.T
				group p by Math.Round(p.T, 6) into g
				select g.First()).ToList();
		}
		return new List<SpectrumPoint>();
	}

	private static void S74xM05eXYa(object object_1)
	{
		try
		{
			File.AppendAllText(CuLxMW2VAJx, object_1.ToString() + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	private string ENaxM2X8I4i(string string_1)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (DNoxMSWF5Xn.LoadCases.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				if (string.IsNullOrEmpty(string_1) || !MyName.Any((string c) => string.Equals(c, string_1, StringComparison.OrdinalIgnoreCase)))
				{
					string text = MyName.FirstOrDefault((string c) => string.Equals(c, "Modal", StringComparison.OrdinalIgnoreCase));
					if (text == null)
					{
						return MyName.FirstOrDefault((string c) => c.IndexOf("Modal", StringComparison.OrdinalIgnoreCase) >= 0) ?? "Modal";
					}
					return text;
				}
				return MyName.First((string c) => string.Equals(c, string_1, StringComparison.OrdinalIgnoreCase));
			}
			return string_1 ?? "Modal";
		}
		catch
		{
			return string_1 ?? "Modal";
		}
	}

	private static int vOAxMfjPNMj(object object_1, params string[] names)
	{
		if (object_1 == null)
		{
			return -1;
		}
		string[] array = names;
		foreach (string value in array)
		{
			int num = Array.IndexOf((string[])object_1, value);
			if (num >= 0)
			{
				return num;
			}
		}
		for (int j = 0; j < ((Array)object_1).Length; j++)
		{
			array = names;
			foreach (string b in array)
			{
				if (string.Equals((string?)((object[])object_1)[j], b, StringComparison.OrdinalIgnoreCase))
				{
					return j;
				}
			}
		}
		for (int k = 0; k < ((Array)object_1).Length; k++)
		{
			array = names;
			foreach (string value2 in array)
			{
				if (((string)((object[])object_1)[k]).IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return k;
				}
			}
		}
		return -1;
	}

	private static double ErdxMIoeIdD(object object_1, int int_0, int int_1)
	{
		if (int_1 < 0 || int_0 + int_1 >= ((Array)object_1).Length)
		{
			return 0.0;
		}
		string text = (string)((object[])object_1)[int_0 + int_1];
		if (string.IsNullOrEmpty(text))
		{
			return 0.0;
		}
		if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			double.TryParse(text, out result);
			return result;
		}
		return result;
	}

	public void Close()
	{
		JuUxMyEhC7t.Close();
	}

	static EtabsSeismicConnector()
	{
		CuLxMW2VAJx = Path.Combine(Path.GetTempPath(), "HtStructural_SeismicRS.log");
	}

	internal static bool mTTgZe6iNue6HbTIxGad()
	{
		return yAn3cK6iji28iyETy6wW == null;
	}
}
