using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal class EtabsMassSourceService
{
	private cOAPI OnHxmYlE2Eo;

	private cSapModel RE1xmdiIuTt;

	internal static object bBwCiw6iyd4qhjsB0F9P;

	public bool IsConnected => RE1xmdiIuTt != null;

	public EtabsMassSourceService()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
	}

	public bool Connect(out string message)
	{
		try
		{
			object activeObject = GetActiveObject("CSI.ETABS.API.ETABSObject");
			if (activeObject != null)
			{
				OnHxmYlE2Eo = (cOAPI)activeObject;
				RE1xmdiIuTt = OnHxmYlE2Eo.SapModel;
				message = "Dang ket noi.";
				return true;
			}
			OnHxmYlE2Eo = null;
			RE1xmdiIuTt = null;
			message = "Khong tim thay tien trinh ETABS dang chay.";
			return false;
		}
		catch (Exception ex)
		{
			OnHxmYlE2Eo = null;
			RE1xmdiIuTt = null;
			message = "Loi ket noi: " + ex.Message;
			return false;
		}
	}

	public void hkUxm4d6UT1()
	{
		OnHxmYlE2Eo = null;
		RE1xmdiIuTt = null;
	}

	public string pcLxmo0S12W()
	{
		if (IsConnected)
		{
			try
			{
				string modelFilename = RE1xmdiIuTt.GetModelFilename();
				if (!string.IsNullOrEmpty(modelFilename))
				{
					return Path.GetFileName(modelFilename);
				}
			}
			catch
			{
			}
			return "Unknown.edb";
		}
		return string.Empty;
	}

	public List<(string, int)> a11xmkmwkfZ()
	{
		List<(string, int)> list = new List<(string, int)>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (RE1xmdiIuTt.LoadPatterns.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					for (int i = 0; i < NumberNames; i++)
					{
						eLoadPatternType MyType = (eLoadPatternType)0;
						RE1xmdiIuTt.LoadPatterns.GetLoadType(MyName[i], ref MyType);
						list.Add((MyName[i], (int)MyType));
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public (bool, string) xYFxmAoatvp(string string_0, bool bool_0, bool bool_1, bool bool_2, bool bool_3, List<(string, double)> list_0)
	{
		if (IsConnected)
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				try
				{
					if (!RE1xmdiIuTt.GetModelIsLocked())
					{
						RE1xmdiIuTt.SetPresentUnits(eUnits.kN_m_C);
						bool flag = false;
						string value = "";
						try
						{
							int NumberTables = 0;
							string[] TableKey = null;
							string[] TableName = null;
							int[] ImportType = null;
							int availableTables = RE1xmdiIuTt.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType);
							bool flag2 = false;
							string text = "Mass Source Definition";
							if (availableTables == 0 && TableKey != null)
							{
								string[] array = TableKey;
								for (int i = 0; i < array.Length; i++)
								{
									if (string.Equals(array[i], text, StringComparison.OrdinalIgnoreCase))
									{
										flag2 = true;
										break;
									}
								}
							}
							if (!flag2)
							{
								value = "Khong tim thay bang 'Mass Source Definition'.";
							}
							else
							{
								int TableVersion = 0;
								string[] FieldsKeysIncluded = null;
								int NumberRecords = 0;
								string[] TableData = null;
								int tableForEditingArray = RE1xmdiIuTt.DatabaseTables.GetTableForEditingArray(text, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
								if (tableForEditingArray != 0 || FieldsKeysIncluded == null || TableData == null)
								{
									value = $"Loi get database table array. Code: {tableForEditingArray}";
								}
								else
								{
									int num = FieldsKeysIncluded.Length;
									int num2 = -1;
									int num3 = -1;
									int num4 = -1;
									int num5 = -1;
									int num6 = -1;
									int num7 = -1;
									int num8 = -1;
									int num9 = -1;
									int num10 = -1;
									int num11 = -1;
									int num12 = -1;
									for (int j = 0; j < num; j++)
									{
										switch (FieldsKeysIncluded[j].ToLower())
										{
										case "name":
											num2 = j;
											break;
										case "isdefault":
											num3 = j;
											break;
										case "inclateral":
											num4 = j;
											break;
										case "incvertical":
											num5 = j;
											break;
										case "lumpmass":
											num6 = j;
											break;
										case "sourceself":
											num7 = j;
											break;
										case "sourceadded":
											num8 = j;
											break;
										case "sourceloads":
											num9 = j;
											break;
										case "movemass":
											num10 = j;
											break;
										case "multiplier":
											num12 = j;
											break;
										case "loadpattern":
											num11 = j;
											break;
										}
									}
									List<string[]> list = new List<string[]>();
									for (int k = 0; k < NumberRecords; k++)
									{
										string[] array2 = new string[num];
										for (int l = 0; l < num; l++)
										{
											array2[l] = TableData[k * num + l];
										}
										if (num2 != -1 && !string.Equals(array2[num2], string_0, StringComparison.OrdinalIgnoreCase))
										{
											if (bool_3 && num3 != -1 && array2[num3] == "Yes")
											{
												array2[num3] = "No";
											}
											list.Add(array2);
										}
									}
									int num13 = list_0?.Count ?? 0;
									if (!bool_2 || num13 <= 0)
									{
										string[] array3 = new string[num];
										for (int m = 0; m < num; m++)
										{
											array3[m] = "";
										}
										if (num2 != -1)
										{
											array3[num2] = string_0;
										}
										if (num3 != -1)
										{
											array3[num3] = ((!bool_3) ? "No" : "Yes");
										}
										if (num4 != -1)
										{
											array3[num4] = "Yes";
										}
										if (num5 != -1)
										{
											array3[num5] = "No";
										}
										if (num6 != -1)
										{
											array3[num6] = "Yes";
										}
										if (num7 != -1)
										{
											array3[num7] = ((!bool_0) ? "No" : "Yes");
										}
										if (num8 != -1)
										{
											array3[num8] = ((!bool_1) ? "No" : "Yes");
										}
										if (num9 != -1)
										{
											array3[num9] = "No";
										}
										if (num10 != -1)
										{
											array3[num10] = "No";
										}
										list.Add(array3);
									}
									else
									{
										for (int n = 0; n < num13; n++)
										{
											string[] array4 = new string[num];
											for (int num14 = 0; num14 < num; num14++)
											{
												array4[num14] = "";
											}
											if (num2 != -1)
											{
												array4[num2] = string_0;
											}
											if (n == 0)
											{
												if (num3 != -1)
												{
													array4[num3] = ((!bool_3) ? "No" : "Yes");
												}
												if (num4 != -1)
												{
													array4[num4] = "Yes";
												}
												if (num5 != -1)
												{
													array4[num5] = "No";
												}
												if (num6 != -1)
												{
													array4[num6] = "Yes";
												}
												if (num7 != -1)
												{
													array4[num7] = ((!bool_0) ? "No" : "Yes");
												}
												if (num8 != -1)
												{
													array4[num8] = ((!bool_1) ? "No" : "Yes");
												}
												if (num9 != -1)
												{
													array4[num9] = ((!bool_2) ? "No" : "Yes");
												}
												if (num10 != -1)
												{
													array4[num10] = "No";
												}
											}
											if (num11 != -1)
											{
												array4[num11] = list_0[n].Item1;
											}
											if (num12 != -1)
											{
												array4[num12] = list_0[n].Item2.ToString();
											}
											list.Add(array4);
										}
									}
									int count = list.Count;
									string[] TableData2 = new string[count * num];
									for (int num15 = 0; num15 < count; num15++)
									{
										for (int num16 = 0; num16 < num; num16++)
										{
											TableData2[num15 * num + num16] = list[num15][num16];
										}
									}
									int num17 = RE1xmdiIuTt.DatabaseTables.SetTableForEditingArray(text, ref TableVersion, ref FieldsKeysIncluded, count, ref TableData2);
									if (num17 != 0)
									{
										value = $"Loi set database table array. Code: {num17}";
									}
									else
									{
										int NumFatalErrors = 0;
										int NumErrorMsgs = 0;
										int NumWarnMsgs = 0;
										int NumInfoMsgs = 0;
										string ImportLog = "";
										int num18 = RE1xmdiIuTt.DatabaseTables.ApplyEditedTables(FillImportLog: true, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
										if (num18 != 0 || NumFatalErrors != 0)
										{
											value = $"Loi apply database table. Code: {num18}, Fatal count: {NumFatalErrors}";
										}
										else
										{
											flag = true;
										}
									}
								}
							}
						}
						catch (Exception ex)
						{
							value = "Ngoai le khi dung DatabaseTables: " + ex.Message;
						}
						if (!flag)
						{
							int num19 = list_0?.Count ?? 0;
							string[] LoadPat = new string[num19];
							double[] SF = new double[num19];
							for (int num20 = 0; num20 < num19; num20++)
							{
								LoadPat[num20] = list_0[num20].Item1;
								SF[num20] = list_0[num20].Item2;
							}
							int num21 = -99;
							bool flag3 = false;
							try
							{
								num21 = RE1xmdiIuTt.SourceMass.SetMassSource(string_0, bool_0, bool_1, bool_2, bool_3, num19, ref LoadPat, ref SF);
							}
							catch
							{
								num21 = -99;
							}
							if (num21 == -99)
							{
								try
								{
									bool IncludeElements = bool_0;
									bool IncludeAddedMass = bool_1;
									bool IncludeLoads = bool_2;
									num21 = RE1xmdiIuTt.PropMaterial.SetMassSource_1(ref IncludeElements, ref IncludeAddedMass, ref IncludeLoads, num19, ref LoadPat, ref SF);
									flag3 = true;
								}
								catch (Exception ex2)
								{
									return (false, $"Loi thiet lap Mass Source (DB Table failed: {value}; PropMaterial fallback throwed: {ex2.Message})");
								}
							}
							if (num21 != 0)
							{
								return (false, $"ETABS API tra ve loi khi thiet lap Mass Source. Code: {num21} (Database error context: {value})");
							}
							if (!flag3 & bool_3)
							{
								try
								{
									RE1xmdiIuTt.SourceMass.SetDefault(string_0);
								}
								catch
								{
								}
							}
						}
						return (true, "Dang khai bao.");
					}
					return (false, "Mo hinh ETABS dang bi KHOA (Locked). Vui long mo khoa mo hinh truoc khi khai bao.");
				}
				catch (Exception ex3)
				{
					return (false, "Loi runtime khi goi ETABS API: " + ex3.Message);
				}
			}
			return (false, "Ten Mass Source khong duoc de trong.");
		}
		return (false, "Khong co ket noi voi ETABS.");
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void wXYxmFpoEhv([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		try
		{
			wXYxmFpoEhv(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	internal static bool me0K2F6iSKf5rt4CCFgO()
	{
		return bBwCiw6iyd4qhjsB0F9P == null;
	}
}
