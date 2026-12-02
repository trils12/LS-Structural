using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.Truss.Models;
using HtStructural.Addin.Features.Modeling.Truss.Services;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class RobotTrussExporter
{
	private RobotComConnection DsalcbfpJXu;

	private object kuylcvqALcI;

	private object ywKlcB1s91S;

	private object h6VlcGpyPXk;

	private object H7JlchPIkhq;

	private object esqlcwAIgtj;

	private object R7ilcQ7Q7XP;

	private TrussAnalysisPayload nyxlc6VSPVd;

	private TrussRobotExportOptions ps6lcr6j8u1;

	private TrussRobotExportResult PmClcXfaP0T;

	private readonly Dictionary<string, string> oDilc0e2qbg = new Dictionary<string, string>(StringComparer.Ordinal);

	private readonly Dictionary<int, int> n5Ylc2Q6dth = new Dictionary<int, int>();

	private readonly Dictionary<string, int> Oeulcfx3Mov = new Dictionary<string, int>(StringComparer.Ordinal);

	private readonly Dictionary<int, int> BuylcIPcRAs = new Dictionary<int, int>();

	private readonly Dictionary<string, int> H5Blcyur8Yc = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private int CgrlcS57twM = 1;

	private int GS5lcWifhe9 = 1;

	private static object i8NswmQB6nPlueHwyRMr;

	public static string LogFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "TrussRobot.log");

	public static List<RobotProcessInfo> j4mlcnmbD2K()
	{
		List<RobotProcessInfo> list = new List<RobotProcessInfo>();
		try
		{
			Process[] processesByName = Process.GetProcessesByName("Robot");
			foreach (Process process in processesByName)
			{
				try
				{
					if (process.MainWindowHandle != IntPtr.Zero)
					{
						list.Add(new RobotProcessInfo
						{
							Pid = process.Id,
							Title = ((!string.IsNullOrWhiteSpace(process.MainWindowTitle)) ? process.MainWindowTitle : "Robot Structural Analysis")
						});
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
		return list;
	}

	public TrussRobotExportResult Export(TrussAnalysisPayload payload, TrussRobotExportOptions opt)
	{
		Stopwatch stopwatch_ = Stopwatch.StartNew();
		nyxlc6VSPVd = payload;
		ps6lcr6j8u1 = opt ?? new TrussRobotExportOptions();
		PmClcXfaP0T = new TrussRobotExportResult
		{
			LogPath = LogFilePath
		};
		oDilc0e2qbg.Clear();
		n5Ylc2Q6dth.Clear();
		Oeulcfx3Mov.Clear();
		BuylcIPcRAs.Clear();
		H5Blcyur8Yc.Clear();
		VjRlcDuhvLt();
		Log(string.Empty);
		Log("===== BAT DAU XUAT DAN SANG ROBOT STRUCTURAL '" + payload?.TrussName + "' =====");
		if (payload == null)
		{
			PmClcXfaP0T.Message = "Khong co du lieu dan thep.";
			return PmClcXfaP0T;
		}
		Log($"Mode={((!ps6lcr6j8u1.CreateNewModel) ? ("ATTACH pid=" + ps6lcr6j8u1.AttachPid) : "NEW")} nut={payload.Nodes.Count} thanh={payload.Members.Count} tai nut={payload.Analysis?.NodalLoads.Count} tai thanh={payload.Analysis?.MemberLoads.Count} goi={payload.Analysis?.Supports.Count} mac thep={ps6lcr6j8u1.MaterialGrade}");
		DsalcbfpJXu = new RobotComConnection();
		try
		{
			if (Connect())
			{
				b1slcLpDfG2(ps6lcr6j8u1.MaterialGrade);
				uAblciB6vDf();
				Yw1lclxQBp5();
				Q0BlcMlYr6b();
				yVPlc9w3ilI();
				aeTlcxZUjjO();
				HXDlcjcc906();
				fRflcTlNVaC();
				j6clc3lOkh9();
				if (ps6lcr6j8u1.CreateCombos)
				{
					OD8lcZjgHSu();
				}
				SPGlcPLaGk2();
				PmClcXfaP0T.Success = PmClcXfaP0T.BarCount > 0;
				PmClcXfaP0T.Message = iUflcJdlkHh();
				return KyMlcswRFhK(stopwatch_);
			}
			PmClcXfaP0T.Success = false;
			PmClcXfaP0T.Message = DsalcbfpJXu.LastError;
			Log("[FAIL] " + DsalcbfpJXu.LastError);
			return KyMlcswRFhK(stopwatch_);
		}
		catch (Exception ex)
		{
			Log("[FATAL] " + ex);
			PmClcXfaP0T.Success = false;
			PmClcXfaP0T.Message = "Loi xuat Robot: " + ex.Message + "\nXem log: " + LogFilePath;
			return KyMlcswRFhK(stopwatch_);
		}
		finally
		{
			Log("===== KET THUC XUAT ROBOT =====");
		}
	}

	private TrussRobotExportResult KyMlcswRFhK(Stopwatch stopwatch_0)
	{
		if (DsalcbfpJXu != null && DsalcbfpJXu.IsConnected)
		{
			DsalcbfpJXu.Set(DsalcbfpJXu.App, "Interactive", true);
		}
		stopwatch_0.Stop();
		PmClcXfaP0T.ElapsedSeconds = stopwatch_0.Elapsed.TotalSeconds;
		PmClcXfaP0T.ComCallCount = DsalcbfpJXu?.CallCount ?? 0;
		if (DsalcbfpJXu != null)
		{
			foreach (string error in DsalcbfpJXu.Errors)
			{
				if (!PmClcXfaP0T.Warnings.Contains(error))
				{
					PmClcXfaP0T.Warnings.Add(error);
				}
			}
		}
		Log($"[KetThuc] Thoi gian: {PmClcXfaP0T.ElapsedSeconds:F1}s, {PmClcXfaP0T.ComCallCount} lenh COM, {PmClcXfaP0T.Warnings.Count} canh bao.");
		return PmClcXfaP0T;
	}

	private bool Connect()
	{
		Log("[Buoc 1] Ket noi Autodesk Robot...");
		if (DsalcbfpJXu.Connect())
		{
			kuylcvqALcI = DsalcbfpJXu.Get(DsalcbfpJXu.App, "Project");
			if (kuylcvqALcI == null)
			{
				PmClcXfaP0T.Message = "Khong doc duoc Robot.Project.";
				return false;
			}
			DsalcbfpJXu.Set(DsalcbfpJXu.App, "Interactive", false);
			if (!ps6lcr6j8u1.CreateNewModel)
			{
				f1YlcHWLcID();
			}
			else
			{
				Log("[Connect] Tao project moi kieu Building (19)...");
				DsalcbfpJXu.iPnm8BEC5XZ(kuylcvqALcI, "New", 19);
				if (!DsalcbfpJXu.LastOk)
				{
					Log("[WARN] Tao ProjectBuilding that bai, thu kieu Shell (7)...");
					DsalcbfpJXu.iPnm8BEC5XZ(kuylcvqALcI, "New", 7);
				}
			}
			ywKlcB1s91S = DsalcbfpJXu.Get(kuylcvqALcI, "Structure");
			if (ywKlcB1s91S == null)
			{
				PmClcXfaP0T.Message = "Khong doc duoc Project.Structure.";
				return false;
			}
			h6VlcGpyPXk = DsalcbfpJXu.Get(ywKlcB1s91S, "Nodes");
			H7JlchPIkhq = DsalcbfpJXu.Get(ywKlcB1s91S, "Bars");
			esqlcwAIgtj = DsalcbfpJXu.Get(ywKlcB1s91S, "Labels");
			R7ilcQ7Q7XP = DsalcbfpJXu.Get(ywKlcB1s91S, "Cases");
			if (h6VlcGpyPXk == null || H7JlchPIkhq == null || esqlcwAIgtj == null)
			{
				PmClcXfaP0T.Message = "Khong truy cap duoc Nodes/Bars/Labels tu Robot.";
				return false;
			}
			CgrlcS57twM = xxdlcU3GFYs(h6VlcGpyPXk, 1);
			GS5lcWifhe9 = xxdlcU3GFYs(H7JlchPIkhq, 1);
			Log($"[Connect] Ket noi OK. NodeID khoi tao={CgrlcS57twM}, BarID khoi tao={GS5lcWifhe9}");
			return true;
		}
		Log("[FAIL] Ket noi Robot that bai: " + DsalcbfpJXu.LastError);
		return false;
	}

	private void f1YlcHWLcID()
	{
		object obj = DsalcbfpJXu.Get(kuylcvqALcI, "IsActive");
		bool flag = false;
		if (obj != null)
		{
			try
			{
				flag = Convert.ToBoolean(obj);
			}
			catch
			{
			}
		}
		if (!flag)
		{
			Log("[Connect] Robot chua mo project -> Tao project moi kieu Building (19)...");
			DsalcbfpJXu.iPnm8BEC5XZ(kuylcvqALcI, "New", 19);
		}
	}

	private int xxdlcU3GFYs(object object_7, int int_2)
	{
		if (object_7 != null)
		{
			object obj = DsalcbfpJXu.iPnm8BEC5XZ(object_7, "FreeNumber");
			if (obj != null)
			{
				try
				{
					int num = Convert.ToInt32(obj);
					if (num > 0)
					{
						return num;
					}
				}
				catch
				{
				}
			}
			return int_2;
		}
		return int_2;
	}

	private void b1slcLpDfG2(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			string_0 = "CCT34";
		}
		Log("[Buoc 2] Dinh nghia vat lieu thep '" + string_0 + "'...");
		gUHlcCfI74W(string_0, out var double_, out var double_2, out var double_3, out var double_4);
		object obj = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Exist", 8, string_0);
		if (!DsalcbfpJXu.LastOk || obj == null || !Convert.ToBoolean(obj))
		{
			object obj2 = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Create", 8, string_0);
			if (obj2 != null)
			{
				object obj3 = DsalcbfpJXu.Get(obj2, "Data");
				if (obj3 != null)
				{
					DsalcbfpJXu.Set(obj3, "Type", 1);
					DsalcbfpJXu.Set(obj3, "E", double_3);
					DsalcbfpJXu.Set(obj3, "NU", 0.3);
					DsalcbfpJXu.Set(obj3, "RO", double_4);
					DsalcbfpJXu.Set(obj3, "Kirchoff", 81000000000.0);
					DsalcbfpJXu.Set(obj3, "LX", 1.2E-05);
					DsalcbfpJXu.Set(obj3, "RE", double_);
					DsalcbfpJXu.Set(obj3, "RT", double_2);
					DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Store", obj2);
					Log($"[Material] Da tao vat lieu '{string_0}': E={double_3 / 1000000.0:F0} MPa, RO={double_4 / 1000.0:F1} kN/m3, fy={double_ / 1000000.0:F0} MPa, fu={double_2 / 1000000.0:F0} MPa");
				}
				else
				{
					Log("[WARN] Khong doc duoc Data cua nhan vat lieu '" + string_0 + "'");
				}
			}
			else
			{
				Log("[WARN] Khong tao duoc nhan vat lieu '" + string_0 + "': " + DsalcbfpJXu.LastError);
			}
		}
		else
		{
			Log("[Material] Vat lieu '" + string_0 + "' da co san trong Robot.");
		}
	}

	private static void gUHlcCfI74W(object object_7, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_2 = 210000000000.0;
		double_3 = 78500.0;
		switch (((string)(object_7 ?? string.Empty)).ToUpperInvariant())
		{
		case "SS400":
			double_0 = 235000000.0;
			double_1 = 400000000.0;
			break;
		default:
			double_0 = 210000000.0;
			double_1 = 340000000.0;
			break;
		case "CCT38":
			double_0 = 240000000.0;
			double_1 = 380000000.0;
			break;
		case "Q345":
			double_0 = 345000000.0;
			double_1 = 470000000.0;
			double_2 = 206000000000.0;
			break;
		case "A36":
			double_0 = 250000000.0;
			double_1 = 400000000.0;
			double_2 = 200000000000.0;
			break;
		}
	}

	private void uAblciB6vDf()
	{
		Log("[Buoc 3] Dinh nghia cac tiet dien thep...");
		Dictionary<string, SteelProfile> dictionary = new Dictionary<string, SteelProfile>(StringComparer.OrdinalIgnoreCase);
		foreach (TrussMemberData member in nyxlc6VSPVd.Members)
		{
			if (member.Profile != null && !string.IsNullOrWhiteSpace(member.Profile.Name))
			{
				dictionary[member.Profile.Name] = member.Profile;
			}
		}
		Func<string, string> func_ = RobotSectionMapper.c8rlNw4RVTM();
		foreach (KeyValuePair<string, SteelProfile> item in dictionary)
		{
			RobotSectionSpec robotSectionSpec2 = RobotSectionMapper.wQJlNBr3dfO(item.Value, func_);
			oDilc0e2qbg[item.Key] = robotSectionSpec2.Name;
			if (!string.IsNullOrEmpty(robotSectionSpec2.Warning))
			{
				PmClcXfaP0T.Warnings.Add(robotSectionSpec2.Warning);
				Log("[WARN] " + robotSectionSpec2.Warning);
			}
			nislcevahZC(robotSectionSpec2);
		}
		if (!oDilc0e2qbg.Values.Contains("TR_MAC_DINH"))
		{
			RobotSectionSpec f66mWElNxRDe0kug9k7G_ = RobotSectionMapper.wQJlNBr3dfO(null, null);
			nislcevahZC(f66mWElNxRDe0kug9k7G_);
		}
		PmClcXfaP0T.SectionCount = oDilc0e2qbg.Count;
		Log($"[Section] Tong so tiet dien da dinh nghia: {PmClcXfaP0T.SectionCount}");
	}

	private void nislcevahZC(RobotSectionSpec robotSectionSpec_0)
	{
		object obj = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Exist", 3, robotSectionSpec_0.Name);
		if (!DsalcbfpJXu.LastOk || obj == null || !Convert.ToBoolean(obj))
		{
			object obj2 = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Create", 3, robotSectionSpec_0.Name);
			if (obj2 == null)
			{
				Log("[WARN] Robot tu choi tao nhan tiet dien '" + robotSectionSpec_0.Name + "': " + DsalcbfpJXu.LastError);
				return;
			}
			object obj3 = DsalcbfpJXu.Get(obj2, "Data");
			if (obj3 == null)
			{
				Log("[WARN] Khong doc duoc Data cua nhan tiet dien '" + robotSectionSpec_0.Name + "'");
				return;
			}
			DsalcbfpJXu.Set(obj3, "Type", robotSectionSpec_0.SectionTypeCode);
			DsalcbfpJXu.Set(obj3, "MaterialName", ps6lcr6j8u1.MaterialGrade);
			object obj4 = DsalcbfpJXu.iPnm8BEC5XZ(obj3, "CreateNonstd", 0.0);
			if (obj4 != null)
			{
				switch (robotSectionSpec_0.Shape)
				{
				case RobotSectionShape.Box:
				case RobotSectionShape.DblAngle:
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 0, robotSectionSpec_0.B);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 1, robotSectionSpec_0.H);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 2, robotSectionSpec_0.Tf);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 3, robotSectionSpec_0.Tw);
					break;
				case RobotSectionShape.Angle:
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 0, robotSectionSpec_0.H);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 1, robotSectionSpec_0.B);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 2, robotSectionSpec_0.Tf);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 3, robotSectionSpec_0.Tw);
					break;
				case RobotSectionShape.Tube:
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 0, robotSectionSpec_0.H);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 1, robotSectionSpec_0.Tw);
					break;
				case RobotSectionShape.Channel:
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 0, robotSectionSpec_0.H);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 1, robotSectionSpec_0.B);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 2, robotSectionSpec_0.Tf);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 3, robotSectionSpec_0.Tw);
					break;
				case RobotSectionShape.ISection:
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 0, robotSectionSpec_0.H);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 1, robotSectionSpec_0.B);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 2, robotSectionSpec_0.Tf);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 3, robotSectionSpec_0.Tw);
					break;
				default:
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 0, robotSectionSpec_0.B);
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "SetValue", 1, robotSectionSpec_0.H);
					break;
				}
				DsalcbfpJXu.iPnm8BEC5XZ(obj3, "CalcNonstdGeometry");
				DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Store", obj2);
				Log($"[Section] Da tao tiet dien '{robotSectionSpec_0.Name}' (type={robotSectionSpec_0.SectionTypeCode}, H={robotSectionSpec_0.H * 1000.0:F0}mm, B={robotSectionSpec_0.B * 1000.0:F0}mm, tw={robotSectionSpec_0.Tw * 1000.0:F1}mm)");
			}
			else
			{
				Log("[WARN] Khong tao duoc Nonstd cho '" + robotSectionSpec_0.Name + "'");
			}
		}
		else
		{
			Log("[Section] Tiet dien '" + robotSectionSpec_0.Name + "' da co trong Robot.");
		}
	}

	private void Yw1lclxQBp5()
	{
		Log($"[Buoc 4] Tao {nyxlc6VSPVd.Nodes.Count} nut trong Robot...");
		foreach (TrussNodeData node in nyxlc6VSPVd.Nodes)
		{
			double num;
			double num2;
			double num3;
			if (!ps6lcr6j8u1.UsePickedPlacement || !nyxlc6VSPVd.HasPickedPlacement)
			{
				num = Math.Round(node.X / 1000.0, 4);
				num2 = 0.0;
				num3 = Math.Round(node.Y / 1000.0, 4);
			}
			else
			{
				double num4 = nyxlc6VSPVd.PlacementXFt + Math.Cos(nyxlc6VSPVd.PlacementRotationRad) * (node.X * 0.0032808398950131233);
				double num5 = nyxlc6VSPVd.PlacementYFt + Math.Sin(nyxlc6VSPVd.PlacementRotationRad) * (node.X * 0.0032808398950131233);
				double num6 = nyxlc6VSPVd.PlacementZFt + node.Y * 0.0032808398950131233;
				num = Math.Round(num4 * 0.3048, 4);
				num2 = Math.Round(num5 * 0.3048, 4);
				num3 = Math.Round(num6 * 0.3048, 4);
			}
			int num7 = CgrlcS57twM++;
			DsalcbfpJXu.iPnm8BEC5XZ(h6VlcGpyPXk, "Create", num7, num, num2, num3);
			if (!DsalcbfpJXu.LastOk)
			{
				Log($"[WARN] Khong tao duoc nut {num7} tai ({num}, {num2}, {num3}): {DsalcbfpJXu.LastError}");
			}
			else
			{
				n5Ylc2Q6dth[node.Id] = num7;
				if (!string.IsNullOrEmpty(node.Key))
				{
					Oeulcfx3Mov[node.Key] = num7;
				}
			}
		}
		PmClcXfaP0T.NodeCount = n5Ylc2Q6dth.Count;
		Log($"[Node] Da tao thanh cong {PmClcXfaP0T.NodeCount} nut.");
	}

	private void Q0BlcMlYr6b()
	{
		Log($"[Buoc 5] Tao {nyxlc6VSPVd.Members.Count} thanh trong Robot...");
		foreach (TrussMemberData member in nyxlc6VSPVd.Members)
		{
			if (!n5Ylc2Q6dth.TryGetValue(member.StartNodeId, out var value) || !n5Ylc2Q6dth.TryGetValue(member.EndNodeId, out var value2))
			{
				Log($"[WARN] Thanh {member.Id} ({member.Type}) thieu nut dau/cuoi - bo qua.");
			}
			else if (value != value2)
			{
				int num = GS5lcWifhe9++;
				DsalcbfpJXu.iPnm8BEC5XZ(H7JlchPIkhq, "Create", num, value, value2);
				if (DsalcbfpJXu.LastOk)
				{
					BuylcIPcRAs[member.Id] = num;
					string text = "TR_MAC_DINH";
					if (member.Profile != null && oDilc0e2qbg.TryGetValue(member.Profile.Name, out var value3))
					{
						text = value3;
					}
					object obj = DsalcbfpJXu.iPnm8BEC5XZ(H7JlchPIkhq, "Get", num);
					if (obj != null)
					{
						DsalcbfpJXu.iPnm8BEC5XZ(obj, "SetLabel", 3, text);
					}
				}
				else
				{
					Log($"[WARN] Khong tao duoc thanh {num} (nut {value}->{value2}): {DsalcbfpJXu.LastError}");
				}
			}
			else
			{
				Log($"[WARN] Thanh {member.Id} co 2 dau trung nut {value} - bo qua.");
			}
		}
		PmClcXfaP0T.BarCount = BuylcIPcRAs.Count;
		Log($"[Bar] Da tao thanh cong {PmClcXfaP0T.BarCount} thanh.");
	}

	private void yVPlc9w3ilI()
	{
		bool flag = nyxlc6VSPVd.Analysis?.ReleaseWebEnds ?? true;
		bool flag2 = nyxlc6VSPVd.Analysis?.ReleaseChordEnds ?? false;
		if (!flag && !flag2)
		{
			Log("[Buoc 6] Bo qua giai phong lien ket (Releases deu tat).");
			return;
		}
		Log("[Buoc 6] Thiet lap giai phong lien ket (Releases)...");
		object obj = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Exist", 4, "TR_PIN_PIN");
		if (!DsalcbfpJXu.LastOk || obj == null || !Convert.ToBoolean(obj))
		{
			object obj2 = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Create", 4, "TR_PIN_PIN");
			if (obj2 != null)
			{
				object obj3 = DsalcbfpJXu.Get(obj2, "Data");
				if (obj3 != null)
				{
					object obj4 = DsalcbfpJXu.Get(obj3, "StartNode");
					object obj5 = DsalcbfpJXu.Get(obj3, "EndNode");
					if (obj4 != null)
					{
						DsalcbfpJXu.Set(obj4, "RY", 2);
						DsalcbfpJXu.Set(obj4, "RZ", 2);
					}
					if (obj5 != null)
					{
						DsalcbfpJXu.Set(obj5, "RY", 2);
						DsalcbfpJXu.Set(obj5, "RZ", 2);
					}
					DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Store", obj2);
					Log("[Release] Da tao nhan release 'TR_PIN_PIN' (khop quay RY, RZ).");
				}
			}
		}
		int num = 0;
		foreach (TrussMemberData member in nyxlc6VSPVd.Members)
		{
			bool num2 = member.Type == TrussMemberType.DiagonalWeb || member.Type == TrussMemberType.VerticalWeb;
			bool flag3 = member.Type == TrussMemberType.TopChord || member.Type == TrussMemberType.BottomChord;
			if ((!(num2 & flag) && !(flag3 & flag2)) || !BuylcIPcRAs.TryGetValue(member.Id, out var value))
			{
				continue;
			}
			object obj6 = DsalcbfpJXu.iPnm8BEC5XZ(H7JlchPIkhq, "Get", value);
			if (obj6 != null)
			{
				DsalcbfpJXu.iPnm8BEC5XZ(obj6, "SetLabel", 4, "TR_PIN_PIN");
				if (DsalcbfpJXu.LastOk)
				{
					num++;
				}
			}
		}
		PmClcXfaP0T.ReleaseCount = num;
		Log($"[Release] Da gan giai phong lien ket cho {num} thanh.");
	}

	private void aeTlcxZUjjO()
	{
		Log("[Buoc 7] Gan goi tua va rang buoc mat phang...");
		ObservableCollection<TrussSupport> observableCollection = nyxlc6VSPVd.Analysis?.Supports;
		if (observableCollection != null && observableCollection.Count != 0)
		{
			l0qlcmNDHrw("TR_PINNED", bool_0: true, bool_1: true, bool_2: true, bool_3: true, bool_4: false, bool_5: false);
			l0qlcmNDHrw("TR_ROLLER_X", bool_0: false, bool_1: true, bool_2: true, bool_3: true, bool_4: false, bool_5: false);
			l0qlcmNDHrw("TR_FIXED", bool_0: true, bool_1: true, bool_2: true, bool_3: true, bool_4: true, bool_5: true);
			HashSet<int> hashSet = new HashSet<int>();
			foreach (TrussSupport item in observableCollection)
			{
				if (item.IsOrphan || item.Type == TrussSupportType.None || !Oeulcfx3Mov.TryGetValue(item.NodeKey, out var value))
				{
					continue;
				}
				string text = "TR_PINNED";
				TrussSupportType type = item.Type;
				if (type == TrussSupportType.RollerX)
				{
					text = "TR_ROLLER_X";
				}
				else
				{
					text = ((type != TrussSupportType.Fixed) ? "TR_PINNED" : "TR_FIXED");
				}
				object obj = DsalcbfpJXu.iPnm8BEC5XZ(h6VlcGpyPXk, "Get", value);
				if (obj != null)
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj, "SetLabel", 0, text);
					if (DsalcbfpJXu.LastOk)
					{
						PmClcXfaP0T.SupportCount++;
						hashSet.Add(value);
					}
				}
			}
			TrussLoadModel analysis = nyxlc6VSPVd.Analysis;
			if (analysis == null || analysis.ApplyPlanarRestraint)
			{
				l0qlcmNDHrw("TR_PLANAR", bool_0: false, bool_1: true, bool_2: false, bool_3: true, bool_4: false, bool_5: true);
				int num = 0;
				foreach (KeyValuePair<string, int> item2 in Oeulcfx3Mov)
				{
					int value2 = item2.Value;
					if (hashSet.Contains(value2))
					{
						continue;
					}
					object obj2 = DsalcbfpJXu.iPnm8BEC5XZ(h6VlcGpyPXk, "Get", value2);
					if (obj2 != null)
					{
						DsalcbfpJXu.iPnm8BEC5XZ(obj2, "SetLabel", 0, "TR_PLANAR");
						if (DsalcbfpJXu.LastOk)
						{
							num++;
						}
					}
				}
				Log($"[Support] Da gan rang buoc on dinh ngoai mat phang (UY, RX, RZ) cho {num} nut.");
			}
			Log($"[Support] Da gan goi tua chinh cho {PmClcXfaP0T.SupportCount} nut.");
		}
		else
		{
			Log("[WARN] Khong co goi tua nao trong so do tinh!");
		}
	}

	private void l0qlcmNDHrw(string string_0, bool bool_0, bool bool_1, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
	{
		object obj = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Exist", 0, string_0);
		if (DsalcbfpJXu.LastOk && obj != null && Convert.ToBoolean(obj))
		{
			return;
		}
		object obj2 = DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Create", 0, string_0);
		if (obj2 != null)
		{
			object obj3 = DsalcbfpJXu.Get(obj2, "Data");
			if (obj3 != null)
			{
				DsalcbfpJXu.Set(obj3, "UX", bool_0 ? 1 : 0);
				DsalcbfpJXu.Set(obj3, "UY", bool_1 ? 1 : 0);
				DsalcbfpJXu.Set(obj3, "UZ", bool_2 ? 1 : 0);
				DsalcbfpJXu.Set(obj3, "RX", bool_3 ? 1 : 0);
				DsalcbfpJXu.Set(obj3, "RY", bool_4 ? 1 : 0);
				DsalcbfpJXu.Set(obj3, "RZ", bool_5 ? 1 : 0);
				DsalcbfpJXu.iPnm8BEC5XZ(esqlcwAIgtj, "Store", obj2);
			}
		}
	}

	private void HXDlcjcc906()
	{
		Log("[Buoc 8] Tao cac truong hop tai (Load Cases)...");
		ObservableCollection<TrussLoadPattern> observableCollection = nyxlc6VSPVd.Analysis?.Patterns;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return;
		}
		int num = xxdlcU3GFYs(R7ilcQ7Q7XP, 1);
		foreach (TrussLoadPattern item in observableCollection)
		{
			string text = RobotSectionMapper.W8RlNhcji2v(item.Name).Replace("TR_", "");
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "LC_" + num;
			}
			int num2 = kqylccu7wOl(item.Kind, item.Name);
			int num3 = num++;
			DsalcbfpJXu.iPnm8BEC5XZ(R7ilcQ7Q7XP, "CreateSimple", num3, text, num2, 1);
			if (!DsalcbfpJXu.LastOk)
			{
				Log("[WARN] Khong tao duoc load case '" + text + "': " + DsalcbfpJXu.LastError);
				continue;
			}
			H5Blcyur8Yc[item.Name] = num3;
			H5Blcyur8Yc[text] = num3;
			PmClcXfaP0T.LoadCaseCount++;
			if (item.Kind == TrussLoadPatternKind.Dead || item.Kind == TrussLoadPatternKind.SuperDead || item.Name.ToUpperInvariant().Contains("TT"))
			{
				TrussLoadModel analysis = nyxlc6VSPVd.Analysis;
				if (analysis == null || analysis.IncludeSelfWeight)
				{
					AOolcNHIGsE(num3);
				}
			}
		}
		Log($"[LoadCase] Da tao thanh cong {PmClcXfaP0T.LoadCaseCount} truong hop tai.");
	}

	private void AOolcNHIGsE(int int_2)
	{
		object obj = DsalcbfpJXu.iPnm8BEC5XZ(R7ilcQ7Q7XP, "Get", int_2);
		if (obj == null)
		{
			return;
		}
		object obj2 = DsalcbfpJXu.Get(obj, "Records");
		if (obj2 == null)
		{
			return;
		}
		int num = DsalcbfpJXu.wVXm8hPeS8J(obj2, "New", 1);
		if (num <= 0)
		{
			return;
		}
		object obj3 = DsalcbfpJXu.iPnm8BEC5XZ(obj2, "Get", num);
		if (obj3 != null)
		{
			object obj4 = DsalcbfpJXu.Get(obj3, "Objects");
			if (obj4 != null)
			{
				string text = string.Join(" ", BuylcIPcRAs.Values);
				DsalcbfpJXu.iPnm8BEC5XZ(obj4, "FromText", (!string.IsNullOrEmpty(text)) ? text : "all");
			}
			DsalcbfpJXu.iPnm8BEC5XZ(obj3, "SetValue", 2, -1.0);
			Log($"[SelfWeight] Da gan trong luong ban than cho Case ID={int_2}.");
		}
	}

	private static int kqylccu7wOl(TrussLoadPatternKind trussLoadPatternKind_0, object object_7)
	{
		string text = ((string)(object_7 ?? string.Empty)).ToUpperInvariant();
		if (trussLoadPatternKind_0 == TrussLoadPatternKind.Wind || text.Contains("GIO") || text.Contains("WIND"))
		{
			return 2;
		}
		if (trussLoadPatternKind_0 == TrussLoadPatternKind.Live || trussLoadPatternKind_0 == TrussLoadPatternKind.RoofLive || text.Contains("HT") || text.Contains("LIVE"))
		{
			return 1;
		}
		if (text.Contains("DAT") || text.Contains("QUAKE") || text.Contains("SEISMIC"))
		{
			return 4;
		}
		return 0;
	}

	private void fRflcTlNVaC()
	{
		ObservableCollection<TrussNodalLoad> observableCollection = nyxlc6VSPVd.Analysis?.NodalLoads;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return;
		}
		Log($"[Buoc 9] Gan {observableCollection.Count} tai nut...");
		int num = 0;
		foreach (TrussNodalLoad item in observableCollection)
		{
			if (item.IsOrphan || !item.HasValue || !H5Blcyur8Yc.TryGetValue(item.PatternName, out var value) || !Oeulcfx3Mov.TryGetValue(item.NodeKey, out var value2))
			{
				continue;
			}
			object obj = DsalcbfpJXu.iPnm8BEC5XZ(R7ilcQ7Q7XP, "Get", value);
			if (obj == null)
			{
				continue;
			}
			object obj2 = DsalcbfpJXu.Get(obj, "Records");
			if (obj2 == null)
			{
				continue;
			}
			int num2 = DsalcbfpJXu.wVXm8hPeS8J(obj2, "New", 0);
			if (num2 <= 0)
			{
				continue;
			}
			object obj3 = DsalcbfpJXu.iPnm8BEC5XZ(obj2, "Get", num2);
			if (obj3 != null)
			{
				object obj4 = DsalcbfpJXu.Get(obj3, "Objects");
				if (obj4 != null)
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "FromText", value2.ToString(CultureInfo.InvariantCulture));
				}
				if (!(Math.Abs(item.Fx) <= 1E-06))
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj3, "SetValue", 0, item.Fx * 1000.0);
				}
				if (!(Math.Abs(item.Fz) <= 1E-06))
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj3, "SetValue", 2, item.Fz * 1000.0);
				}
				num++;
				PmClcXfaP0T.LoadRecordCount++;
			}
		}
		Log($"[NodalLoad] Da gan thanh cong {num} tai nut.");
	}

	private void j6clc3lOkh9()
	{
		ObservableCollection<TrussMemberLoad> observableCollection = nyxlc6VSPVd.Analysis?.MemberLoads;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return;
		}
		Log($"[Buoc 10] Gan {observableCollection.Count} tai thanh...");
		Dictionary<int, TrussNodeData> idictionary_ = nyxlc6VSPVd.Nodes.ToDictionary((TrussNodeData n) => n.Id);
		int num = 0;
		foreach (TrussMemberLoad item in observableCollection)
		{
			if (item.IsOrphan || !item.HasValue || !H5Blcyur8Yc.TryGetValue(item.PatternName, out var value))
			{
				continue;
			}
			int num2 = -1;
			foreach (TrussMemberData member in nyxlc6VSPVd.Members)
			{
				if (string.Equals(TrussMemberKeyHelper.vlLlZOC6tlF(member, idictionary_), item.MemberKey, StringComparison.Ordinal) && BuylcIPcRAs.TryGetValue(member.Id, out var value2))
				{
					num2 = value2;
					break;
				}
			}
			if (num2 <= 0)
			{
				continue;
			}
			object obj = DsalcbfpJXu.iPnm8BEC5XZ(R7ilcQ7Q7XP, "Get", value);
			if (obj == null)
			{
				continue;
			}
			object obj2 = DsalcbfpJXu.Get(obj, "Records");
			if (obj2 == null)
			{
				continue;
			}
			int num3 = DsalcbfpJXu.wVXm8hPeS8J(obj2, "New", 5);
			if (num3 <= 0)
			{
				continue;
			}
			object obj3 = DsalcbfpJXu.iPnm8BEC5XZ(obj2, "Get", num3);
			if (obj3 != null)
			{
				object obj4 = DsalcbfpJXu.Get(obj3, "Objects");
				if (obj4 != null)
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj4, "FromText", num2.ToString(CultureInfo.InvariantCulture));
				}
				double num4 = Math.Abs(item.W1);
				num4 = ((item.Dir == TrussMemberLoadDir.GlobalZ) ? item.W1 : (0.0 - num4));
				if (!(Math.Abs(num4) <= 1E-06))
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj3, "SetValue", 2, num4 * 1000.0);
				}
				num++;
				PmClcXfaP0T.LoadRecordCount++;
			}
		}
		Log($"[MemberLoad] Da gan thanh cong {num} tai thanh.");
	}

	private void OD8lcZjgHSu()
	{
		ObservableCollection<TrussLoadCombo> observableCollection = nyxlc6VSPVd.Analysis?.Combos;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return;
		}
		Log($"[Buoc 11] Tao {observableCollection.Count} to hop tai trong TCVN 2737...");
		int num = xxdlcU3GFYs(R7ilcQ7Q7XP, 100);
		foreach (TrussLoadCombo item in observableCollection)
		{
			if (item.Terms == null || item.Terms.Count == 0)
			{
				continue;
			}
			string text = RobotSectionMapper.W8RlNhcji2v(item.Name).Replace("TR_", "");
			int num2 = num++;
			int num3 = ((item.Name != null && (item.Name.ToUpperInvariant().Contains("SLS") || item.Name.ToUpperInvariant().Contains("SD"))) ? 1 : 0);
			object obj = DsalcbfpJXu.iPnm8BEC5XZ(R7ilcQ7Q7XP, "CreateCombination", num2, text, num3, 1, 0);
			if (obj == null)
			{
				Log("[WARN] Khong tao duoc to hop '" + text + "': " + DsalcbfpJXu.LastError);
				continue;
			}
			object obj2 = DsalcbfpJXu.Get(obj, "CaseFactors");
			if (obj2 == null)
			{
				continue;
			}
			int num4 = 0;
			foreach (TrussLoadComboTerm term in item.Terms)
			{
				if (H5Blcyur8Yc.TryGetValue(term.PatternName, out var value))
				{
					DsalcbfpJXu.iPnm8BEC5XZ(obj2, "New", value, term.Factor);
					if (DsalcbfpJXu.LastOk)
					{
						num4++;
					}
				}
			}
			if (num4 > 0)
			{
				PmClcXfaP0T.CombinationCount++;
			}
		}
		Log($"[Combination] Da tao thanh cong {PmClcXfaP0T.CombinationCount} to hop.");
	}

	private void SPGlcPLaGk2()
	{
		Log("[Buoc 12] Doc nguoc kiem chung tu Robot...");
		PmClcXfaP0T.VerifiedNodeCount = EpElcRUKkFq(h6VlcGpyPXk);
		PmClcXfaP0T.VerifiedBarCount = EpElcRUKkFq(H7JlchPIkhq);
		PmClcXfaP0T.VerifiedCaseCount = EpElcRUKkFq(R7ilcQ7Q7XP);
		Log($"[Verify] Robot xac nhan: {PmClcXfaP0T.VerifiedNodeCount} nut, {PmClcXfaP0T.VerifiedBarCount} thanh, {PmClcXfaP0T.VerifiedCaseCount} truong hop tai.");
	}

	private int EpElcRUKkFq(object object_7)
	{
		if (object_7 == null)
		{
			return 0;
		}
		object obj = DsalcbfpJXu.Get(object_7, "Count");
		if (obj != null)
		{
			try
			{
				return Convert.ToInt32(obj);
			}
			catch
			{
			}
		}
		return 0;
	}

	private string iUflcJdlkHh()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Xuất mô hình dàn sang Robot Structural thành công!");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(20, 2, stringBuilder2);
		handler.AppendLiteral("• Số nút: ");
		handler.AppendFormatted(PmClcXfaP0T.NodeCount);
		handler.AppendLiteral(" (Robot: ");
		handler.AppendFormatted(PmClcXfaP0T.VerifiedNodeCount);
		handler.AppendLiteral(")");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder2);
		handler.AppendLiteral("• Số thanh: ");
		handler.AppendFormatted(PmClcXfaP0T.BarCount);
		handler.AppendLiteral(" (Robot: ");
		handler.AppendFormatted(PmClcXfaP0T.VerifiedBarCount);
		handler.AppendLiteral(")");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
		handler.AppendLiteral("• Tiết diện: ");
		handler.AppendFormatted(PmClcXfaP0T.SectionCount);
		handler.AppendLiteral(" loại");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
		handler.AppendLiteral("• Gối tựa: ");
		handler.AppendFormatted(PmClcXfaP0T.SupportCount);
		handler.AppendLiteral(" nút");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("• Khớp đầu thanh (Releases): ");
		handler.AppendFormatted(PmClcXfaP0T.ReleaseCount);
		handler.AppendLiteral(" thanh");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
		handler.AppendLiteral("• Trường hợp tải: ");
		handler.AppendFormatted(PmClcXfaP0T.LoadCaseCount);
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
		handler.AppendLiteral("• Tải trọng gán: ");
		handler.AppendFormatted(PmClcXfaP0T.LoadRecordCount);
		handler.AppendLiteral(" bản ghi");
		stringBuilder9.AppendLine(ref handler);
		if (ps6lcr6j8u1.CreateCombos)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
			handler.AppendLiteral("• Tổ hợp tải: ");
			handler.AppendFormatted(PmClcXfaP0T.CombinationCount);
			stringBuilder10.AppendLine(ref handler);
		}
		return stringBuilder.ToString().TrimEnd();
	}

	private static void VjRlcDuhvLt()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(LogFilePath);
			if (fileInfo.Exists && fileInfo.Length > 2097152L)
			{
				string text = LogFilePath + ".old";
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(LogFilePath, text);
			}
		}
		catch
		{
		}
	}

	private static void Log(string message)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(LogFilePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string text = ((!string.IsNullOrEmpty(message)) ? $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}" : string.Empty);
			File.AppendAllLines(LogFilePath, new string[1] { text }, Encoding.UTF8);
		}
		catch
		{
		}
	}

	internal static bool MdMPoDQBrKamtlLnESPR()
	{
		return i8NswmQB6nPlueHwyRMr == null;
	}
}
