using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class QuickBeamEtabsExporter
{
	internal static object fxGnMY6u132Et4xTfAvU;

	public static bool b1qjon8OBxi(IEnumerable<FrameNode> ienumerable_0, IEnumerable<FrameElement2D> ienumerable_1, ConcreteGrade concreteGrade_0, bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			return SfAjosH5t2M(ienumerable_0, ienumerable_1, concreteGrade_0, bool_0, out string_0);
		}
		catch (Exception ex)
		{
			string_0 = "Loi khi ket noi hoac xuat mo hinh sang ETABS: " + ex.Message;
			LogHelper.dJPnYzDI6v1("[QuickBeamExport] ETABS export error", ex);
			return false;
		}
	}

	private static bool SfAjosH5t2M(IEnumerable<FrameNode> ienumerable_0, IEnumerable<FrameElement2D> ienumerable_1, ConcreteGrade concreteGrade_0, bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.ToList();
			if (obj != null)
			{
				goto IL_0014;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<FrameNode>();
		goto IL_0014;
		IL_0021:
		object obj2;
		List<FrameElement2D> list = (List<FrameElement2D>)obj2;
		List<FrameNode> list2;
		if (list2.Count < 2 || list.Count < 1)
		{
			string_0 = "Du lieu so do khung 2D khong hop le (can it nhat 2 nut va 1 thanh).";
			return false;
		}
		cOAPI cOAPI2 = null;
		cSapModel cSapModel2 = null;
		cHelper cHelper2 = new Helper();
		try
		{
			cOAPI2 = cHelper2.GetObject("CSI.ETABS.API.ETABSObject");
		}
		catch
		{
		}
		if (cOAPI2 == null)
		{
			try
			{
				cOAPI2 = cHelper2.CreateObjectProgID("CSI.ETABS.API.ETABSObject");
				cOAPI2?.ApplicationStart();
			}
			catch (Exception ex)
			{
				string_0 = "Khong the khoi chay ung dung ETABS: " + ex.Message;
				return false;
			}
		}
		if (cOAPI2 != null)
		{
			cSapModel2 = cOAPI2.SapModel;
			if (cSapModel2 != null)
			{
				cSapModel2.InitializeNewModel(eUnits.kN_m_C);
				cSapModel2.File.NewBlank();
				string text = concreteGrade_0.ToString();
				double num = MaterialPropertyTables.GetConcrete(concreteGrade_0).Eb * 1000.0;
				cSapModel2.PropMaterial.SetMaterial(text, eMatType.Concrete);
				double temp = num / 2.4;
				cSapModel2.PropMaterial.SetMPIsotropic(text, num, 0.2, 1E-05, temp);
				cSapModel2.PropMaterial.SetWeightAndMass(text, 1, 25.0);
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (FrameElement2D item in list)
				{
					int value = (int)Math.Round(item.Width * 1000.0);
					int value2 = (int)Math.Round(item.Height * 1000.0);
					string text2 = $"D{value}x{value2}";
					if (hashSet.Add(text2))
					{
						cSapModel2.PropFrame.SetRectangle(text2, text, item.Height, item.Width);
					}
				}
				Dictionary<int, FrameNode> dictionary = list2.ToDictionary((FrameNode n) => n.Id);
				foreach (FrameElement2D item2 in list)
				{
					if (dictionary.TryGetValue(item2.NodeIId, out var value3) && dictionary.TryGetValue(item2.NodeJId, out var value4))
					{
						int value5 = (int)Math.Round(item2.Width * 1000.0);
						int value6 = (int)Math.Round(item2.Height * 1000.0);
						string propName = $"D{value5}x{value6}";
						string Name = "";
						cSapModel2.FrameObj.AddByCoord(value3.X, 0.0, value3.Y, value4.X, 0.0, value4.Y, ref Name, propName, "E" + item2.Id);
					}
				}
				foreach (FrameNode item3 in list2)
				{
					if (item3.SupportType != FrameSupportType.Free)
					{
						string Name2 = "";
						cSapModel2.PointObj.AddCartesian(item3.X, 0.0, item3.Y, ref Name2, "Global");
						bool[] Value = new bool[6];
						switch (item3.SupportType)
						{
						case FrameSupportType.RollerX:
							Value = new bool[6] { true, true, false, false, false, false };
							break;
						case FrameSupportType.Fixed:
							Value = new bool[6] { true, true, true, true, true, true };
							break;
						case FrameSupportType.Pin:
							Value = new bool[6] { true, true, true, false, false, false };
							break;
						case FrameSupportType.RollerY:
							Value = new bool[6] { false, true, true, false, false, false };
							break;
						}
						cSapModel2.PointObj.SetRestraint(Name2, ref Value);
					}
				}
				cSapModel2.LoadPatterns.Add("DEAD", eLoadPatternType.Dead, (!bool_0) ? 0.0 : 1.0);
				foreach (FrameElement2D item4 in list)
				{
					string name = "E" + item4.Id;
					if (!(item4.Q <= 0.0))
					{
						cSapModel2.FrameObj.SetLoadDistributed(name, "DEAD", 1, 10, 0.0, 1.0, item4.Q, item4.Q, "Global", RelDist: true, Replace: false);
					}
					if (item4.PointLoadP.HasValue && item4.PointLoadP.Value > 0.0)
					{
						double dist = item4.PointLoadPos ?? (item4.Length / 2.0);
						cSapModel2.FrameObj.SetLoadPoint(name, "DEAD", 1, 10, dist, item4.PointLoadP.Value, "Global", RelDist: false, Replace: false);
					}
				}
				try
				{
					string text3 = Path.Combine(Path.GetTempPath(), "HtStructural");
					if (!Directory.Exists(text3))
					{
						Directory.CreateDirectory(text3);
					}
					string fileName = Path.Combine(text3, $"QuickBeam2D_{DateTime.Now:yyyyMMdd_HHmmss}.edb");
					cSapModel2.File.Save(fileName);
					cSapModel2.Analyze.RunAnalysis();
				}
				catch (Exception ex2)
				{
					LogHelper.WjZndVAcK3k("[QuickBeamExport] Chay RunAnalysis ETABS co canh bao: " + ex2.Message);
				}
				cSapModel2.View.RefreshView(0, Zoom: false);
				try
				{
					cOAPI2.Unhide();
				}
				catch
				{
				}
				LogHelper.Log($"[QuickBeamExport] Da xuat thanh cong sang ETABS: {list.Count} thanh, {list2.Count} nut.");
				return true;
			}
			string_0 = "Khong lay duoc SapModel tu ETABS.";
			return false;
		}
		string_0 = "Khong the ket noi hoac khoi chay ETABS. Vui long kiem tra ETABS v20+ da cai dat.";
		return false;
		IL_0014:
		list2 = (List<FrameNode>)obj;
		if (ienumerable_1 != null)
		{
			obj2 = ienumerable_1.ToList();
			if (obj2 != null)
			{
				goto IL_0021;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = new List<FrameElement2D>();
		goto IL_0021;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void jQMjoHmXQiL([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object JQrjoUNbyCj()
	{
		try
		{
			jQMjoHmXQiL("Robot.Application", out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	public static bool ojVjoLVFTUn(IEnumerable<FrameNode> ienumerable_0, IEnumerable<FrameElement2D> ienumerable_1, ConcreteGrade concreteGrade_0, bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.ToList();
			if (obj != null)
			{
				goto IL_0014;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<FrameNode>();
		goto IL_0014;
		IL_0021:
		object obj2;
		List<FrameElement2D> list = (List<FrameElement2D>)obj2;
		List<FrameNode> list2;
		if (list2.Count < 2 || list.Count < 1)
		{
			string_0 = "Du lieu so do khung 2D khong hop le (can it nhat 2 nut va 1 thanh).";
			return false;
		}
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (!(typeFromProgID == null))
			{
				object obj3 = JQrjoUNbyCj();
				if (obj3 == null)
				{
					obj3 = Activator.CreateInstance(typeFromProgID);
				}
				if (obj3 != null)
				{
					typeFromProgID.InvokeMember("Visible", BindingFlags.SetProperty, null, obj3, new object[1] { true });
					object obj4 = typeFromProgID.InvokeMember("Project", BindingFlags.GetProperty, null, obj3, null);
					Type type = obj4.GetType();
					type.InvokeMember("New", BindingFlags.InvokeMethod, null, obj4, new object[1] { 1 });
					object obj5 = type.InvokeMember("Structure", BindingFlags.GetProperty, null, obj4, null);
					Type type2 = obj5.GetType();
					object obj6 = type2.InvokeMember("Nodes", BindingFlags.GetProperty, null, obj5, null);
					Type type3 = obj6.GetType();
					object obj7 = type2.InvokeMember("Bars", BindingFlags.GetProperty, null, obj5, null);
					Type type4 = obj7.GetType();
					object P0rBgqZAjKR = type2.InvokeMember("Labels", BindingFlags.GetProperty, null, obj5, null);
					Type XqrBgOTOYho = P0rBgqZAjKR.GetType();
					foreach (FrameNode item in list2)
					{
						type3.InvokeMember("Create", BindingFlags.InvokeMethod, null, obj6, new object[4] { item.Id, item.X, 0.0, item.Y });
					}
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (FrameElement2D item2 in list)
					{
						int value = (int)Math.Round(item2.Width * 1000.0);
						int value2 = (int)Math.Round(item2.Height * 1000.0);
						string text = $"D{value}x{value2}";
						if (!hashSet.Add(text))
						{
							continue;
						}
						object obj8 = XqrBgOTOYho.InvokeMember("Create", BindingFlags.InvokeMethod, null, P0rBgqZAjKR, new object[2] { 3, text });
						if (obj8 != null)
						{
							object obj9 = obj8.GetType().InvokeMember("Data", BindingFlags.GetProperty, null, obj8, null);
							Type type5 = obj9.GetType();
							type5.InvokeMember("Type", BindingFlags.SetProperty, null, obj9, new object[1] { 5 });
							type5.InvokeMember("MaterialName", BindingFlags.SetProperty, null, obj9, new object[1] { "CONCR" });
							object obj10 = type5.InvokeMember("CreateNonstd", BindingFlags.InvokeMethod, null, obj9, new object[1] { 0.0 });
							if (obj10 != null)
							{
								Type type6 = obj10.GetType();
								type6.InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj10, new object[2] { 0, item2.Width });
								type6.InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj10, new object[2] { 1, item2.Height });
							}
							type5.InvokeMember("CalcNonstdGeometry", BindingFlags.InvokeMethod, null, obj9, null);
							XqrBgOTOYho.InvokeMember("Store", BindingFlags.InvokeMethod, null, P0rBgqZAjKR, new object[1] { obj8 });
						}
					}
					foreach (FrameElement2D item3 in list)
					{
						int value3 = (int)Math.Round(item3.Width * 1000.0);
						int value4 = (int)Math.Round(item3.Height * 1000.0);
						string text2 = $"D{value3}x{value4}";
						type4.InvokeMember("Create", BindingFlags.InvokeMethod, null, obj7, new object[3] { item3.Id, item3.NodeIId, item3.NodeJId });
						object obj11 = type4.InvokeMember("Get", BindingFlags.InvokeMethod, null, obj7, new object[1] { item3.Id });
						obj11?.GetType().InvokeMember("SetLabel", BindingFlags.InvokeMethod, null, obj11, new object[2] { 3, text2 });
					}
					Action<string, int, int, int, int, int, int> action = (string supName, int ux, int uy, int uz, int rx, int ry, int rz) =>
					{
						try
						{
							object obj24 = XqrBgOTOYho.InvokeMember("Create", BindingFlags.InvokeMethod, null, P0rBgqZAjKR, new object[2] { 0, supName });
							if (obj24 != null)
							{
								object obj25 = obj24.GetType().InvokeMember("Data", BindingFlags.GetProperty, null, obj24, null);
								Type type12 = obj25.GetType();
								type12.InvokeMember("UX", BindingFlags.SetProperty, null, obj25, new object[1] { ux });
								type12.InvokeMember("UY", BindingFlags.SetProperty, null, obj25, new object[1] { uy });
								type12.InvokeMember("UZ", BindingFlags.SetProperty, null, obj25, new object[1] { uz });
								type12.InvokeMember("RX", BindingFlags.SetProperty, null, obj25, new object[1] { rx });
								type12.InvokeMember("RY", BindingFlags.SetProperty, null, obj25, new object[1] { ry });
								type12.InvokeMember("RZ", BindingFlags.SetProperty, null, obj25, new object[1] { rz });
								XqrBgOTOYho.InvokeMember("Store", BindingFlags.InvokeMethod, null, P0rBgqZAjKR, new object[1] { obj24 });
							}
						}
						catch
						{
						}
					};
					action("Fixed_Support", 1, 1, 1, 1, 1, 1);
					action("Pin_Support", 1, 1, 1, 0, 0, 0);
					action("RollerY_Support", 0, 1, 1, 0, 0, 0);
					action("RollerX_Support", 1, 1, 0, 0, 0, 0);
					foreach (FrameNode item4 in list2)
					{
						if (item4.SupportType == FrameSupportType.Free)
						{
							continue;
						}
						string text3 = "Pin_Support";
						if (item4.SupportType != FrameSupportType.Fixed)
						{
							if (item4.SupportType != FrameSupportType.RollerY)
							{
								if (item4.SupportType == FrameSupportType.RollerX)
								{
									text3 = "RollerX_Support";
								}
							}
							else
							{
								text3 = "RollerY_Support";
							}
						}
						else
						{
							text3 = "Fixed_Support";
						}
						object obj12 = type3.InvokeMember("Get", BindingFlags.InvokeMethod, null, obj6, new object[1] { item4.Id });
						obj12?.GetType().InvokeMember("SetLabel", BindingFlags.InvokeMethod, null, obj12, new object[2] { 0, text3 });
					}
					object obj13 = type2.InvokeMember("Cases", BindingFlags.GetProperty, null, obj5, null);
					Type type7 = obj13.GetType();
					type7.InvokeMember("CreateSimple", BindingFlags.InvokeMethod, null, obj13, new object[4] { 1, "DEAD", 0, 1 });
					object obj14 = type7.InvokeMember("Get", BindingFlags.InvokeMethod, null, obj13, new object[1] { 1 });
					if (obj14 != null)
					{
						object obj15 = obj14.GetType().InvokeMember("Records", BindingFlags.GetProperty, null, obj14, null);
						Type type8 = obj15.GetType();
						if (bool_0)
						{
							try
							{
								int num = (int)type8.InvokeMember("New", BindingFlags.InvokeMethod, null, obj15, new object[1] { 1 });
								object obj16 = type8.InvokeMember("Get", BindingFlags.InvokeMethod, null, obj15, new object[1] { num });
								if (obj16 != null)
								{
									object obj17 = obj16.GetType().InvokeMember("Objects", BindingFlags.GetProperty, null, obj16, null);
									obj17?.GetType().InvokeMember("FromText", BindingFlags.InvokeMethod, null, obj17, new object[1] { "all" });
									obj16.GetType().InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj16, new object[2] { 2, -1.0 });
								}
							}
							catch
							{
							}
						}
						foreach (FrameElement2D item5 in list)
						{
							if (!(item5.Q <= 0.0))
							{
								try
								{
									int num2 = (int)type8.InvokeMember("New", BindingFlags.InvokeMethod, null, obj15, new object[1] { 5 });
									object obj19 = type8.InvokeMember("Get", BindingFlags.InvokeMethod, null, obj15, new object[1] { num2 });
									if (obj19 != null)
									{
										Type type9 = obj19.GetType();
										object obj20 = type9.InvokeMember("Objects", BindingFlags.GetProperty, null, obj19, null);
										obj20?.GetType().InvokeMember("FromText", BindingFlags.InvokeMethod, null, obj20, new object[1] { item5.Id.ToString() });
										type9.InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj19, new object[2]
										{
											2,
											(0.0 - item5.Q) * 1000.0
										});
									}
								}
								catch (Exception ex)
								{
									LogHelper.WjZndVAcK3k($"[QuickBeamExport] Loi gan tai deu Robot thanh {item5.Id}: {ex.Message}");
								}
							}
							if (!item5.PointLoadP.HasValue || !(item5.PointLoadP.Value > 0.0))
							{
								continue;
							}
							double num3 = item5.PointLoadPos ?? (item5.Length / 2.0);
							try
							{
								int num4 = (int)type8.InvokeMember("New", BindingFlags.InvokeMethod, null, obj15, new object[1] { 8 });
								object obj21 = type8.InvokeMember("Get", BindingFlags.InvokeMethod, null, obj15, new object[1] { num4 });
								if (obj21 != null)
								{
									Type type10 = obj21.GetType();
									object obj22 = type10.InvokeMember("Objects", BindingFlags.GetProperty, null, obj21, null);
									obj22?.GetType().InvokeMember("FromText", BindingFlags.InvokeMethod, null, obj22, new object[1] { item5.Id.ToString() });
									type10.InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj21, new object[2]
									{
										2,
										(0.0 - item5.PointLoadP.Value) * 1000.0
									});
									type10.InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj21, new object[2] { 3, num3 });
									type10.InvokeMember("SetValue", BindingFlags.InvokeMethod, null, obj21, new object[2] { 4, 0 });
								}
							}
							catch (Exception ex2)
							{
								LogHelper.WjZndVAcK3k($"[QuickBeamExport] Loi gan tai tap trung Robot thanh {item5.Id}: {ex2.Message}");
							}
						}
					}
					try
					{
						object obj23 = type.InvokeMember("CalcEngine", BindingFlags.GetProperty, null, obj4, null);
						if (obj23 != null)
						{
							Type type11 = obj23.GetType();
							type11.InvokeMember("GenerateModel", BindingFlags.InvokeMethod, null, obj23, null);
							type11.InvokeMember("Calculate", BindingFlags.InvokeMethod, null, obj23, null);
						}
					}
					catch (Exception ex3)
					{
						LogHelper.WjZndVAcK3k("[QuickBeamExport] Chay Calculate Robot co canh bao: " + ex3.Message);
					}
					LogHelper.Log($"[QuickBeamExport] Da xuat thanh cong sang Robot: {list.Count} thanh, {list2.Count} nut.");
					return true;
				}
				string_0 = "Khong the khoi tao doi tuong ket noi voi Robot Structural Analysis.";
				return false;
			}
			string_0 = "Khong tim thay phan mem Autodesk Robot Structural Analysis tren may tinh.";
			return false;
		}
		catch (Exception ex4)
		{
			string_0 = "Loi khi xuat sang Robot Structural Analysis: " + ex4.Message;
			LogHelper.dJPnYzDI6v1("[QuickBeamExport] Robot export error", ex4);
			return false;
		}
		IL_0014:
		list2 = (List<FrameNode>)obj;
		if (ienumerable_1 != null)
		{
			obj2 = ienumerable_1.ToList();
			if (obj2 != null)
			{
				goto IL_0021;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = new List<FrameElement2D>();
		goto IL_0021;
	}

	internal static bool k5VjsD6u725tqriJg9js()
	{
		return fxGnMY6u132Et4xTfAvU == null;
	}
}
