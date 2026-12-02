using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public class AutoCadLinkConnector : IDisposable
{
	private dynamic z3ncXXQSXEe;

	private dynamic tdIcX05NkXX;

	private bool pGBcX2RhQvc;

	private static object kWDXOsrnvpB8bjp0Ctlj;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	public static object GetActiveObject(string progId)
	{
		Guid rclsid = Type.GetTypeFromProgID(progId).GUID;
		GetActiveObject(ref rclsid, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public bool A0tcXQ19xSQ()
	{
		try
		{
			z3ncXXQSXEe = GetActiveObject("AutoCAD.Application");
			if (z3ncXXQSXEe != null)
			{
				tdIcX05NkXX = z3ncXXQSXEe.ActiveDocument;
				if (tdIcX05NkXX == null)
				{
					throw new InvalidOperationException("Khong co file AutoCAD nao dang mo.");
				}
				try
				{
					dynamic variable = tdIcX05NkXX.GetVariable("CMDACTIVE");
					if (Convert.ToInt16(variable) > 0)
					{
						throw new InvalidOperationException("AutoCAD dang thuc thi lenh khac, vui long ket thuc lenh truoc.");
					}
				}
				catch (InvalidOperationException)
				{
					throw;
				}
				catch
				{
				}
				AutoCadWindowFocusHelper.FocusAutoCAD(z3ncXXQSXEe);
				return true;
			}
			return false;
		}
		catch (Exception ex2)
		{
			if (ex2 is InvalidOperationException)
			{
				throw;
			}
			return false;
		}
	}

	public double[] tOBcX6tRlY2(string string_0, string string_1, string string_2, bool bool_1, bool bool_2)
	{
		string text = "HTCadLink_" + Guid.NewGuid().ToString("N").Substring(0, 8);
		dynamic val = null;
		try
		{
			tdIcX05NkXX.Utility.Prompt($"\n[HT Revit] Quet chon Mat Bang cho {string_2} (Tep: {string_1}, Nhan ESC de HUY): ");
			try
			{
				val = tdIcX05NkXX.SelectionSets.Add(text);
				val.SelectOnScreen();
			}
			catch
			{
				return null;
			}
			if (!((val == null || val.Count == 0) ? true : false))
			{
				dynamic point = tdIcX05NkXX.Utility.GetPoint(Type.Missing, "\n[HT Revit] Chon diem goc (Base Point) cho " + string_2 + ": ");
				if (!((point == null) ? true : false))
				{
					double[] array = new double[3]
					{
						point[0],
						point[1],
						point[2]
					};
					if (!Directory.Exists(string_0))
					{
						Directory.CreateDirectory(string_0);
					}
					string text2 = Path.Combine(string_0, string_1);
					if (File.Exists(text2))
					{
						try
						{
							File.Delete(text2);
						}
						catch
						{
						}
					}
					try
					{
						tdIcX05NkXX.SendCommand("_.UNDO\n_Begin\n");
						foreach (dynamic item in tdIcX05NkXX.Layers)
						{
							try
							{
								item.Lock = false;
							}
							catch
							{
							}
						}
					}
					catch
					{
					}
					try
					{
						string value = FormattableString.Invariant($"{array[0]},{array[1]},{array[2]}");
						string value2 = "0,0,0";
						string text3 = $"_.MOVE\n_P\n\n_NONE\n{value}\n_NONE\n{value2}\n";
						tdIcX05NkXX.SendCommand(text3);
						tdIcX05NkXX.Wblock(text2, val);
					}
					catch (Exception)
					{
						return null;
					}
					finally
					{
						try
						{
							tdIcX05NkXX.SendCommand("_.UNDO\n_End\n_.U\n");
						}
						catch
						{
						}
					}
					if (bool_1 | bool_2)
					{
						dynamic val2 = null;
						try
						{
							dynamic val3 = z3ncXXQSXEe;
							val2 = val3.Documents.Open(text2, false);
							val2.Activate();
							if (bool_2 && !bool_1)
							{
								try
								{
									val2.SendCommand("_.PURGE\n_A\n*\n_N\n");
								}
								catch
								{
								}
							}
							if (bool_1)
							{
								val2.SendCommand("_.BURST\n_ALL\n\n");
								int num = 5;
								bool flag = true;
								while (flag && num > 0)
								{
									num--;
									flag = false;
									List<object> list = new List<object>();
									foreach (dynamic item2 in val2.ModelSpace)
									{
										try
										{
											if (item2.ObjectName == "AcDbBlockReference" || item2.ObjectName == "AcDbMInsertBlock")
											{
												list.Add(item2);
											}
										}
										catch
										{
										}
									}
									foreach (dynamic item3 in list)
									{
										try
										{
											bool flag2 = false;
											try
											{
												flag2 = item3.HasAttributes;
											}
											catch
											{
											}
											if (flag2)
											{
												dynamic attributes = item3.GetAttributes();
												foreach (dynamic item4 in attributes)
												{
													try
													{
														bool flag3 = false;
														try
														{
															flag3 = item4.Invisible;
														}
														catch
														{
														}
														if (flag3)
														{
															continue;
														}
														string text4 = "";
														try
														{
															text4 = item4.TextString;
														}
														catch
														{
														}
														if (!string.IsNullOrWhiteSpace(text4))
														{
															dynamic val4 = val2.ModelSpace.AddText(text4, item4.InsertionPoint, item4.Height);
															try
															{
																val4.Layer = item4.Layer;
															}
															catch
															{
															}
															try
															{
																val4.StyleName = item4.StyleName;
															}
															catch
															{
															}
															try
															{
																val4.Rotation = item4.Rotation;
															}
															catch
															{
															}
															try
															{
																val4.Color = item4.Color;
															}
															catch
															{
															}
														}
													}
													catch
													{
													}
												}
											}
											try
											{
												dynamic val5 = item3.Explode();
												if (flag2)
												{
													foreach (dynamic item5 in val5)
													{
														try
														{
															if (item5.ObjectName == "AcDbAttributeDefinition")
															{
																item5.Delete();
															}
														}
														catch
														{
														}
													}
												}
												flag = true;
											}
											catch
											{
											}
											item3.Delete();
										}
										catch
										{
										}
									}
								}
							}
							val2.Save();
						}
						catch
						{
						}
						finally
						{
							if (val2 != null)
							{
								try
								{
									val2.Close(false);
								}
								catch
								{
								}
							}
							try
							{
								tdIcX05NkXX.Activate();
							}
							catch
							{
							}
						}
					}
					return array;
				}
				return null;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
		finally
		{
			if (val != null)
			{
				try
				{
					val.Delete();
				}
				catch
				{
				}
			}
		}
	}

	public CadDocumentItem T4OcXrSB3Op(string string_0, string string_1, bool bool_1, bool bool_2)
	{
		string text = string_1 + ".dwg";
		double[] array = tOBcX6tRlY2(string_0, text, string_1, bool_1, bool_2);
		if (array == null)
		{
			return null;
		}
		return new CadDocumentItem
		{
			Name = string_1,
			FilePath = Path.Combine(string_0, text),
			CadBasePoint = array,
			RequiresTranslation = false,
			IsSelected = true
		};
	}

	public void Dispose()
	{
		if (!pGBcX2RhQvc)
		{
			if (tdIcX05NkXX != null)
			{
				Marshal.ReleaseComObject(tdIcX05NkXX);
				tdIcX05NkXX = null;
			}
			if (z3ncXXQSXEe != null)
			{
				Marshal.ReleaseComObject(z3ncXXQSXEe);
				z3ncXXQSXEe = null;
			}
			pGBcX2RhQvc = true;
		}
	}

	internal static bool nZX2wrrnBk2PT9uZa9d6()
	{
		return kWDXOsrnvpB8bjp0Ctlj == null;
	}
}
