using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotModelExporter : IDisposable
{
	private class BUVNPnvExvLqmUx70Ygb
	{
		public int ExAvEmYN8yn;

		public double PobvEjgZ5Lh;

		public double GGYvENx2Q9x;

		public double eGkvEcFqjcq;

		public double X1;

		public double Y1;

		public double Z1;

		private static object mYRssPIeSDZcuymO7vmu;

		internal static bool wui2jsIeWZ4EJHtqZ4UP()
		{
			return mYRssPIeSDZcuymO7vmu == null;
		}
	}

	private enum SectionOutcome
	{
		Ok,
		SkippedByData,
		RobotRejected
	}

	private readonly RobotComConnection OARm1P1oUgE = new RobotComConnection();

	private RobotExportOptions tRhm1RIRw2d;

	private RobotExportResult nwSm1JwQXbt;

	private object E6Dm1DUXxQo;

	private object VWem1bRqgac;

	private object Yrbm1vh3FQZ;

	private object GPMm1B0xVT6;

	private object y3Pm1GZxWn5;

	private object r5lm1hpp4oK;

	private object TMSm1wGoPY6;

	private object KHIm1QoNyEj;

	private double fsjm16VD9BS;

	private readonly Dictionary<string, int> uefm1ruqA8w = new Dictionary<string, int>();

	private readonly List<BUVNPnvExvLqmUx70Ygb> kH8m1XaStlW = new List<BUVNPnvExvLqmUx70Ygb>();

	private readonly Dictionary<int, int> fSTm10DJ3ki = new Dictionary<int, int>();

	private readonly Dictionary<int, int> sIZm12uadU8 = new Dictionary<int, int>();

	private readonly Dictionary<string, int> orbm1fWRkTQ = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> KQnm1I6g9Qt = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> O3lm1ykR9jR = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> Td0m1S7LAmM = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<int> t9Fm1WW4Rk6 = new HashSet<int>();

	private readonly HashSet<string> Labm18Wj9Sa = new HashSet<string>();

	private readonly HashSet<int> wAbm150AHes = new HashSet<int>();

	private readonly List<int> r6Jm1uLPrnv = new List<int>();

	private readonly Dictionary<int, double[]> nxVm11f33KZ = new Dictionary<int, double[]>();

	private int E2Xm17E4it7 = 1;

	private int MScm1OebMrT = 1;

	private static object qAfKxn6GOqjPotvUDIeP;

	public RobotExportResult Export(EtabsExportData data, Dictionary<int, List<PanelOpeningData>> openingsByPanel, RobotExportOptions options)
	{
		tRhm1RIRw2d = options ?? new RobotExportOptions();
		nwSm1JwQXbt = new RobotExportResult
		{
			WasAddMode = tRhm1RIRw2d.AddToExistingModel
		};
		Stopwatch stopwatch_ = Stopwatch.StartNew();
		try
		{
			if (data != null)
			{
				if (Connect())
				{
					if (!tRhm1RIRw2d.AddToExistingModel)
					{
						if (tRhm1RIRw2d.ClearExistingModel)
						{
							msPmu52Dq2h();
						}
					}
					else
					{
						iJ2mu1oLGgs();
					}
					NNdmuaogVJp(data);
					if (tRhm1RIRw2d.CreateGrids && !tRhm1RIRw2d.AddToExistingModel)
					{
						CreateGrids(data);
					}
					if (tRhm1RIRw2d.CreateMaterials)
					{
						CreateMaterials(data);
					}
					v5HmuEFh5Ne(data);
					if (tRhm1RIRw2d.CreateFixedSupports)
					{
						CreateFixedSupports();
					}
					if (tRhm1RIRw2d.ExportPanels)
					{
						Rhdm1s8TpMP(data, openingsByPanel);
					}
					if (tRhm1RIRw2d.CreateStoreys)
					{
						CreateStoreys(data);
					}
					if (tRhm1RIRw2d.ExportLoads)
					{
						T41m1iASiFD(data);
					}
					if (tRhm1RIRw2d.ExportCombinations && !tRhm1RIRw2d.AddToExistingModel)
					{
						AoXm1NZUxa1(data);
					}
					if (tRhm1RIRw2d.GenerateModelAfterExport)
					{
						GenerateModel();
					}
					wv3m1c8MhxY();
					nwSm1JwQXbt.Success = nwSm1JwQXbt.Errors.Count == 0;
					return ks6muS2n5pn(stopwatch_);
				}
				return ks6muS2n5pn(stopwatch_);
			}
			Error("Khong co du lieu de xuat (data = null).");
			return ks6muS2n5pn(stopwatch_);
		}
		catch (Exception ex)
		{
			Error("Loi khong luong truoc: " + RobotComConnection.rdCm86MFy0R(ex));
			LogHelper.dJPnYzDI6v1("[RobotExport] Export that bai", ex);
			return ks6muS2n5pn(stopwatch_);
		}
	}

	private RobotExportResult ks6muS2n5pn(Stopwatch stopwatch_0)
	{
		if (OARm1P1oUgE.IsConnected)
		{
			OARm1P1oUgE.Set(OARm1P1oUgE.App, "Interactive", true);
		}
		stopwatch_0.Stop();
		nwSm1JwQXbt.ElapsedSeconds = stopwatch_0.Elapsed.TotalSeconds;
		nwSm1JwQXbt.ComCallCount = OARm1P1oUgE.CallCount;
		foreach (string error in OARm1P1oUgE.Errors)
		{
			if (!nwSm1JwQXbt.Errors.Contains(error) && !nwSm1JwQXbt.Warnings.Contains(error))
			{
				nwSm1JwQXbt.Warnings.Add(error);
			}
		}
		LogHelper.Log($"[RobotExport] Ket thuc sau {nwSm1JwQXbt.ElapsedSeconds:F1}s, {nwSm1JwQXbt.ComCallCount} lenh COM, {nwSm1JwQXbt.Errors.Count} loi, {nwSm1JwQXbt.Warnings.Count} canh bao.");
		LogHelper.fNHndsZyglE();
		return nwSm1JwQXbt;
	}

	private bool Connect()
	{
		LogHelper.Log("[RobotExport] === Buoc 1: Ket noi Robot ===");
		if (OARm1P1oUgE.Connect())
		{
			nwSm1JwQXbt.RobotProcessInfo = OARm1P1oUgE.ProcessInfo;
			E6Dm1DUXxQo = OARm1P1oUgE.Get(OARm1P1oUgE.App, "Project");
			if (E6Dm1DUXxQo != null)
			{
				OARm1P1oUgE.Set(OARm1P1oUgE.App, "Interactive", false);
				if (!xTZmuW5iBU0())
				{
					return false;
				}
				VWem1bRqgac = OARm1P1oUgE.Get(E6Dm1DUXxQo, "Structure");
				if (VWem1bRqgac != null)
				{
					Yrbm1vh3FQZ = OARm1P1oUgE.Get(VWem1bRqgac, "Nodes");
					GPMm1B0xVT6 = OARm1P1oUgE.Get(VWem1bRqgac, "Bars");
					y3Pm1GZxWn5 = OARm1P1oUgE.Get(VWem1bRqgac, "Objects");
					r5lm1hpp4oK = OARm1P1oUgE.Get(VWem1bRqgac, "Labels");
					TMSm1wGoPY6 = OARm1P1oUgE.Get(VWem1bRqgac, "Cases");
					if (Yrbm1vh3FQZ != null && GPMm1B0xVT6 != null && r5lm1hpp4oK != null)
					{
						KHIm1QoNyEj = OARm1P1oUgE.Get(OARm1P1oUgE.App, "CmpntFactory");
						if (KHIm1QoNyEj == null)
						{
							Warn("Khong truy cap duoc Application.CmpntFactory - se KHONG tao duoc tam nao: " + OARm1P1oUgE.LastError);
						}
						E2Xm17E4it7 = UXDmu84m4JR(Yrbm1vh3FQZ, 1);
						MScm1OebMrT = UXDmu84m4JR(GPMm1B0xVT6, 1);
						LogHelper.Log($"[RobotExport] Ket noi OK. FreeNumber nut={E2Xm17E4it7}, thanh={MScm1OebMrT}");
						return true;
					}
					Error("Khong doc duoc Nodes/Bars/Labels tu Robot - phien ban Robot co the khong tuong thich.");
					return false;
				}
				Error("Khong doc duoc Project.Structure.");
				return false;
			}
			Error("Khong doc duoc Robot.Project.");
			return false;
		}
		Error(OARm1P1oUgE.LastError);
		return false;
	}

	private bool xTZmuW5iBU0()
	{
		object obj = OARm1P1oUgE.Get(E6Dm1DUXxQo, "IsActive");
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
			LogHelper.Log("[RobotExport] Robot chua mo project nao - tu tao project nha moi.");
			OARm1P1oUgE.iPnm8BEC5XZ(E6Dm1DUXxQo, "New", 19);
			if (OARm1P1oUgE.LastOk)
			{
				object value = OARm1P1oUgE.Get(E6Dm1DUXxQo, "Type");
				object obj3 = OARm1P1oUgE.Get(E6Dm1DUXxQo, "IsActive");
				bool flag2 = false;
				if (obj3 != null)
				{
					try
					{
						flag2 = Convert.ToBoolean(obj3);
					}
					catch
					{
					}
				}
				if (!flag2)
				{
					Error("Da goi lenh tao project moi nhung Robot van bao chua co project dang mo. Hay tu tao mot project trong Robot (New > Building) roi xuat lai.");
					return false;
				}
				nwSm1JwQXbt.Warnings.Add($"Robot chua mo project nao nen tool da tu tao mot project nha moi (kieu {value}). Nho luu lai file sau khi xuat xong.");
				LogHelper.Log($"[RobotExport] Da tao project moi, Type = {value}.");
				return true;
			}
			Error("Robot chua mo project nao va tool khong tao duoc project moi: " + OARm1P1oUgE.LastError + ". Hay tu tao mot project trong Robot (New > Building) roi xuat lai.");
			return false;
		}
		return true;
	}

	private int UXDmu84m4JR(object object_9, int int_2)
	{
		object obj = OARm1P1oUgE.Get(object_9, "FreeNumber");
		if (OARm1P1oUgE.LastOk && obj != null)
		{
			try
			{
				return Convert.ToInt32(obj);
			}
			catch
			{
			}
		}
		int num = OARm1P1oUgE.wVXm8hPeS8J(object_9, "FreeNumber");
		if (num > 0)
		{
			return num;
		}
		LogHelper.WjZndVAcK3k($"[RobotExport] Khong doc duoc FreeNumber, dung mac dinh {int_2}.");
		return int_2;
	}

	private void msPmu52Dq2h()
	{
		LogHelper.Log("[RobotExport] === Buoc 2: Xoa model cu ===");
		OARm1P1oUgE.iPnm8BEC5XZ(VWem1bRqgac, "Clear");
		if (!OARm1P1oUgE.LastOk)
		{
			Warn("Structure.Clear() that bai (" + OARm1P1oUgE.LastError + ") - thu xoa tung phan.");
			object obj = OARm1P1oUgE.Get(VWem1bRqgac, "Selections");
			if (obj != null)
			{
				is6muuWlQYi(obj, y3Pm1GZxWn5, 5, "tam/object");
				is6muuWlQYi(obj, GPMm1B0xVT6, 1, "thanh");
				is6muuWlQYi(obj, Yrbm1vh3FQZ, 0, "nut");
			}
			else
			{
				Warn("Khong truy cap duoc Structure.Selections - KHONG xoa duoc model cu. Model xuat ra se chong len model dang co.");
			}
		}
		else
		{
			LogHelper.Log("[RobotExport] Da xoa sach model cu bang Structure.Clear().");
		}
	}

	private void is6muuWlQYi(object object_9, object object_10, int int_2, string string_0)
	{
		if (object_10 == null)
		{
			return;
		}
		object obj = OARm1P1oUgE.iPnm8BEC5XZ(object_9, "Create", int_2);
		if (obj == null)
		{
			Warn("Khong tao duoc vung chon de xoa " + string_0 + ": " + OARm1P1oUgE.LastError);
			return;
		}
		OARm1P1oUgE.iPnm8BEC5XZ(obj, "FromText", "all");
		if (OARm1P1oUgE.LastOk)
		{
			OARm1P1oUgE.iPnm8BEC5XZ(object_10, "DeleteMany", obj);
			LogHelper.Log((!OARm1P1oUgE.LastOk) ? ("[RobotExport] Xoa " + string_0 + " that bai: " + OARm1P1oUgE.LastError) : ("[RobotExport] Da xoa toan bo " + string_0 + " cu."));
		}
		else
		{
			Warn("Khong chon duoc toan bo " + string_0 + ": " + OARm1P1oUgE.LastError);
		}
	}

	private void iJ2mu1oLGgs()
	{
		LogHelper.Log("[RobotExport] === Buoc 2b: Nap model Robot dang co (che do them) ===");
		int num = avfmu73LSkQ();
		int num2 = Sw4muOZTyft();
		int value = LukmuqJ3bs9();
		nwSm1JwQXbt.PreloadedNodeCount = num;
		nwSm1JwQXbt.PreloadedBarCount = num2;
		LogHelper.Log($"[RobotExport] Da nap {num} nut, {num2} thanh, {value} truong hop tai san co.");
		if (num == 0)
		{
			Warn("Model Robot dang mo khong co nut nao. Che do 'them vao model dang co' chi co y nghia khi da xuat truoc do - hay kiem tra dung file Robot chua.");
		}
	}

	private int avfmu73LSkQ()
	{
		object obj = OARm1P1oUgE.iPnm8BEC5XZ(Yrbm1vh3FQZ, "GetAll");
		if (obj != null)
		{
			int num = xQemugjtbBb(obj);
			int num2 = 0;
			int num3 = 0;
			for (int i = 1; i <= num; i++)
			{
				object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(obj, "Get", i);
				if (obj2 == null)
				{
					continue;
				}
				object obj3 = OARm1P1oUgE.Get(obj2, "X");
				object obj4 = OARm1P1oUgE.Get(obj2, "Y");
				object obj5 = OARm1P1oUgE.Get(obj2, "Z");
				object obj6 = OARm1P1oUgE.Get(obj2, "Number");
				if (obj3 == null || obj4 == null || obj5 == null || obj6 == null)
				{
					continue;
				}
				try
				{
					int num4 = Convert.ToInt32(obj6);
					double num5 = Convert.ToDouble(obj3);
					double num6 = Convert.ToDouble(obj4);
					double num7 = Convert.ToDouble(obj5);
					string text = NodeKey(num5, num6, num7);
					if (!uefm1ruqA8w.ContainsKey(text))
					{
						uefm1ruqA8w[text] = num4;
					}
					Labm18Wj9Sa.Add(text);
					nxVm11f33KZ[num4] = new double[3] { num5, num6, num7 };
					if (num4 > num3)
					{
						num3 = num4;
					}
					num2++;
				}
				catch
				{
				}
			}
			if (num3 >= E2Xm17E4it7)
			{
				E2Xm17E4it7 = num3 + 1;
			}
			return num2;
		}
		Warn("Khong doc duoc danh sach nut dang co (" + OARm1P1oUgE.LastError + "). Cau kien them vao co the KHONG lien ket duoc voi model cu.");
		return 0;
	}

	private int Sw4muOZTyft()
	{
		object obj = OARm1P1oUgE.iPnm8BEC5XZ(GPMm1B0xVT6, "GetAll");
		if (obj == null)
		{
			Warn("Khong doc duoc danh sach thanh dang co (" + OARm1P1oUgE.LastError + "). Se khong phat hien duoc thanh trung voi model cu.");
			return 0;
		}
		int num = xQemugjtbBb(obj);
		int num2 = 0;
		int num3 = 0;
		for (int i = 1; i <= num; i++)
		{
			object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(obj, "Get", i);
			if (obj2 == null)
			{
				continue;
			}
			object obj3 = OARm1P1oUgE.Get(obj2, "StartNode");
			object obj4 = OARm1P1oUgE.Get(obj2, "EndNode");
			object obj5 = OARm1P1oUgE.Get(obj2, "Number");
			if (obj3 == null || obj4 == null || obj5 == null)
			{
				continue;
			}
			try
			{
				int num4 = Convert.ToInt32(obj5);
				if (num4 > num3)
				{
					num3 = num4;
				}
				if (nxVm11f33KZ.TryGetValue(Convert.ToInt32(obj3), out var value) && nxVm11f33KZ.TryGetValue(Convert.ToInt32(obj4), out var value2))
				{
					kH8m1XaStlW.Add(new BUVNPnvExvLqmUx70Ygb
					{
						ExAvEmYN8yn = num4,
						PobvEjgZ5Lh = value[0],
						GGYvENx2Q9x = value[1],
						eGkvEcFqjcq = value[2],
						X1 = value2[0],
						Y1 = value2[1],
						Z1 = value2[2]
					});
					num2++;
				}
			}
			catch
			{
			}
		}
		if (num3 >= MScm1OebMrT)
		{
			MScm1OebMrT = num3 + 1;
		}
		return num2;
	}

	private int LukmuqJ3bs9()
	{
		if (TMSm1wGoPY6 != null)
		{
			object obj = OARm1P1oUgE.iPnm8BEC5XZ(TMSm1wGoPY6, "GetAll");
			if (obj == null)
			{
				Warn("Khong doc duoc danh sach truong hop tai dang co (" + OARm1P1oUgE.LastError + "). Tai them vao co the tao ra truong hop tai trung ten.");
				return 0;
			}
			int num = xQemugjtbBb(obj);
			int num2 = 0;
			for (int i = 1; i <= num; i++)
			{
				object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(obj, "Get", i);
				if (obj2 == null)
				{
					continue;
				}
				object obj3 = OARm1P1oUgE.Get(obj2, "Name");
				object obj4 = OARm1P1oUgE.Get(obj2, "Number");
				if (obj3 == null || obj4 == null)
				{
					continue;
				}
				try
				{
					string text = jcom130oSN2(Convert.ToString(obj3));
					if (!string.IsNullOrWhiteSpace(text) && !orbm1fWRkTQ.ContainsKey(text))
					{
						orbm1fWRkTQ[text] = Convert.ToInt32(obj4);
						num2++;
					}
				}
				catch
				{
				}
			}
			return num2;
		}
		return 0;
	}

	private int xQemugjtbBb(object object_9)
	{
		object obj = OARm1P1oUgE.Get(object_9, "Count");
		if (obj == null)
		{
			return 0;
		}
		try
		{
			return Convert.ToInt32(obj);
		}
		catch
		{
			return 0;
		}
	}

	private void NNdmuaogVJp(EtabsExportData etabsExportData_0)
	{
		fsjm16VD9BS = 0.0;
		if (!tRhm1RIRw2d.NormalizeBaseToZero)
		{
			return;
		}
		double num = double.MaxValue;
		foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
		{
			num = Math.Min(num, Math.Min(frame.Z1, frame.Z2));
		}
		foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
		{
			if (area.Z != null)
			{
				double[] z = area.Z;
				foreach (double val in z)
				{
					num = Math.Min(num, val);
				}
			}
		}
		foreach (EtabsStoryInfo story in etabsExportData_0.Stories)
		{
			num = Math.Min(num, story.Elevation);
		}
		if (Math.Abs(num - double.MaxValue) >= 1E-09)
		{
			fsjm16VD9BS = 0.0 - num;
			LogHelper.Log($"[RobotExport] === Buoc 3: Dich cao do {fsjm16VD9BS:F3} m (Zmin cu = {num:F3} m) ===");
		}
		else
		{
			LogHelper.WjZndVAcK3k("[RobotExport] Model rong - khong tinh duoc cao do goc.");
		}
	}

	private double Z(double z)
	{
		return Math.Round(z + fsjm16VD9BS, 4);
	}

	private void CreateStoreys(EtabsExportData data)
	{
		LogHelper.Log("[RobotExport] === Buoc 9: Tao tang ===");
		object obj = OARm1P1oUgE.Get(VWem1bRqgac, "Storeys");
		if (obj == null)
		{
			Warn("Khong truy cap duoc Structure.Storeys - bo qua tao tang.");
			return;
		}
		List<EtabsStoryInfo> list = data.Stories.OrderBy((EtabsStoryInfo s) => s.Elevation).ToList();
		if (list.Count >= 2)
		{
			OARm1P1oUgE.iPnm8BEC5XZ(obj, "DeleteAll");
			double num = Z(list[0].Elevation);
			OARm1P1oUgE.Set(obj, "BaseLevel", num);
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				string text = jcom130oSN2(list[num2].Name);
				double num3 = Z(list[num2].Elevation);
				double num4 = Z(list[num2 + 1].Elevation) - num3;
				if (num4 > 0.0)
				{
					int num5 = OARm1P1oUgE.wVXm8hPeS8J(obj, "Create", text, num3, num4);
					if (num5 >= 0)
					{
						nwSm1JwQXbt.StoreyCount++;
						LogHelper.Log($"[RobotExport] Tang '{text}': day {num3:F3} m, cao {num4:F3} m");
						object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(obj, "Get", num5);
						if (obj2 != null)
						{
							OARm1P1oUgE.Set(obj2, "AutomaticSelection", true);
						}
					}
					else
					{
						Warn($"Khong tao duoc tang '{text}' (day {num3:F3} m, cao {num4:F3} m): {OARm1P1oUgE.LastError}");
					}
				}
				else
				{
					Warn($"Tang '{text}' co chieu cao {num4:F3} m - bo qua.");
				}
			}
			LogHelper.Log($"[RobotExport] Da tao {nwSm1JwQXbt.StoreyCount} tang tu {list.Count} cao do (BaseLevel = {num:F3} m; cao do cao nhat '{list[list.Count - 1].Name}' la dinh nha).");
		}
		else
		{
			Warn("Can it nhat 2 cao do (Level) moi xac dinh duoc mot tang - bo qua tao tang.");
		}
	}

	private void CreateGrids(EtabsExportData data)
	{
		LogHelper.Log("[RobotExport] === Buoc 4: Tao luoi truc ===");
		if (data.Grids == null || data.Grids.Count == 0)
		{
			return;
		}
		object obj = OARm1P1oUgE.Get(E6Dm1DUXxQo, "AxisMngr");
		if (obj == null)
		{
			Warn("Khong truy cap duoc Project.AxisMngr - bo qua luoi truc (khong anh huong ket qua tinh).");
			return;
		}
		object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(obj, "Create", 1, "Revit_Grid");
		if (obj2 == null)
		{
			Warn("Khong tao duoc luoi truc 'Revit_Grid': " + OARm1P1oUgE.LastError);
			return;
		}
		int num = 0;
		num = 0 + YGnmuKQya4K(obj2, "X", data.Grids.Where((EtabsGridInfo g) => g.Direction == "X").ToList());
		num += YGnmuKQya4K(obj2, "Y", data.Grids.Where((EtabsGridInfo g) => g.Direction == "Y").ToList());
		if (num == 0)
		{
			Warn("Tao duoc doi tuong luoi nhung khong ghi duoc truc nao - bo qua luoi truc (khong anh huong ket qua tinh).");
			return;
		}
		OARm1P1oUgE.iPnm8BEC5XZ(obj2, "Save");
		if (!OARm1P1oUgE.LastOk)
		{
			Warn("Khong luu duoc luoi truc: " + OARm1P1oUgE.LastError);
		}
		nwSm1JwQXbt.GridCount = num;
		LogHelper.Log($"[RobotExport] Da tao {num} truc luoi.");
	}

	private int YGnmuKQya4K(object object_9, string string_0, List<EtabsGridInfo> list_2)
	{
		if (list_2.Count != 0)
		{
			object obj = OARm1P1oUgE.Get(object_9, string_0);
			if (obj != null)
			{
				List<EtabsGridInfo> list = (from g in list_2
					group g by Math.Round(g.Coordinate, 4) into g
					select g.First() into g
					orderby g.Coordinate
					select g).ToList();
				OARm1P1oUgE.Set(obj, "StartPosition", list[0].Coordinate);
				if (!OARm1P1oUgE.LastOk)
				{
					LogHelper.WjZndVAcK3k("[RobotExport] Khong dat duoc StartPosition cho " + string_0 + ": " + OARm1P1oUgE.LastError);
				}
				for (int num = 1; num < list.Count; num++)
				{
					double num2 = list[num].Coordinate - list[num - 1].Coordinate;
					if (num2 > 0.0)
					{
						OARm1P1oUgE.iPnm8BEC5XZ(obj, "AddSequence", num2, 1);
						if (!OARm1P1oUgE.LastOk)
						{
							LogHelper.WjZndVAcK3k($"[RobotExport] AddSequence that bai tai truc '{list[num].Name}' phuong {string_0}: {OARm1P1oUgE.LastError}");
							return 0;
						}
					}
				}
				int num3 = 0;
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetAxisLabel", num4 + 1, jcom130oSN2(list[num4].Name));
					if (OARm1P1oUgE.LastOk)
					{
						num3++;
					}
				}
				if (num3 > 0)
				{
					return num3;
				}
				return list.Count;
			}
			LogHelper.WjZndVAcK3k("[RobotExport] Khong truy cap duoc luoi phuong " + string_0 + ": " + OARm1P1oUgE.LastError);
			return 0;
		}
		return 0;
	}

	private void v5HmuEFh5Ne(EtabsExportData etabsExportData_0)
	{
		LogHelper.Log("[RobotExport] === Buoc 5-6: Tao tiet dien, nut, thanh ===");
		Dictionary<string, EtabsSectionInfo> dictionary = new Dictionary<string, EtabsSectionInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (EtabsSectionInfo frameSection in etabsExportData_0.FrameSections)
		{
			if (!string.IsNullOrWhiteSpace(frameSection.Name))
			{
				dictionary[frameSection.Name] = frameSection;
			}
		}
		object obj = (tRhm1RIRw2d.AddToExistingModel ? null : OARm1P1oUgE.iPnm8BEC5XZ(VWem1bRqgac, "CreateCache"));
		bool flag;
		if (!(flag = obj != null) && !tRhm1RIRw2d.AddToExistingModel)
		{
			Warn("Khong tao duoc cache - se tao tung thanh mot (cham hon dang ke).");
		}
		int num = 0;
		foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
		{
			if (!IsSelected(frame.RevitId))
			{
				continue;
			}
			try
			{
				double x = frame.X1;
				double y = frame.Y1;
				double num2 = Z(frame.Z1);
				double x2 = frame.X2;
				double y2 = frame.Y2;
				double num3 = Z(frame.Z2);
				if (Tkom1nmDQSK(x, y, num2, x2, y2, num3) >= 0.0001)
				{
					if (aifm1VcN0WD(x, y, num2, x2, y2, num3))
					{
						nwSm1JwQXbt.SkippedDuplicateBars++;
						continue;
					}
					string string_;
					switch (NrImuAfEi8O(frame, dictionary, out string_))
					{
					case SectionOutcome.SkippedByData:
						if (frame.RevitId > 0)
						{
							nwSm1JwQXbt.SkippedFrameRevitIds.Add(frame.RevitId);
						}
						continue;
					case SectionOutcome.RobotRejected:
						if (++num < 5)
						{
							continue;
						}
						Error($"Robot tu choi tao {num} tiet dien lien tiep - " + "dung xuat. Gan nhu chac chan phien Robot dang khong dung duoc, khong phai loi du lieu Revit.");
						goto end_IL_0520;
					}
					num = 0;
					int num4 = GbCmukF2UOq(obj, flag, x, y, num2);
					int num5 = GbCmukF2UOq(obj, flag, x2, y2, num3);
					if (num4 >= 0 && num5 >= 0)
					{
						if (!(Math.Abs(num2) >= tRhm1RIRw2d.BaseLevelToleranceM))
						{
							t9Fm1WW4Rk6.Add(num4);
						}
						if (Math.Abs(num3) < tRhm1RIRw2d.BaseLevelToleranceM)
						{
							t9Fm1WW4Rk6.Add(num5);
						}
						int num6 = MScm1OebMrT++;
						string text = NSBmudho4Iw(frame.SectionName, dictionary);
						if (flag)
						{
							OARm1P1oUgE.iPnm8BEC5XZ(obj, "AddBar", num6, num4, num5, string_, text, frame.Rotation);
						}
						else
						{
							OARm1P1oUgE.iPnm8BEC5XZ(GPMm1B0xVT6, "Create", num6, num4, num5);
						}
						if (!OARm1P1oUgE.LastOk)
						{
							Warn($"Khong tao duoc thanh tu Revit {frame.RevitId}: {OARm1P1oUgE.LastError}");
							MScm1OebMrT--;
							continue;
						}
						if (!flag)
						{
							IqWmu4h93C7(num6, string_, frame.Rotation, frame.RevitId);
						}
						nwSm1JwQXbt.BarCount++;
						r6Jm1uLPrnv.Add(num6);
						if (frame.RevitId > 0)
						{
							fSTm10DJ3ki[frame.RevitId] = num6;
						}
						kH8m1XaStlW.Add(new BUVNPnvExvLqmUx70Ygb
						{
							ExAvEmYN8yn = num6,
							PobvEjgZ5Lh = x,
							GGYvENx2Q9x = y,
							eGkvEcFqjcq = num2,
							X1 = x2,
							Y1 = y2,
							Z1 = num3
						});
						continue;
					}
					continue;
				}
				Warn($"Thanh Revit {frame.RevitId} co chieu dai ~0 m - bo qua.");
			}
			catch (Exception exception_)
			{
				Warn($"Loi khi xu ly thanh Revit {frame.RevitId}: {RobotComConnection.rdCm86MFy0R(exception_)}");
			}
			continue;
			end_IL_0520:
			break;
		}
		if (flag)
		{
			OARm1P1oUgE.iPnm8BEC5XZ(VWem1bRqgac, "ApplyCache", obj);
			if (!OARm1P1oUgE.LastOk)
			{
				Error("ApplyCache that bai - toan bo nut va thanh KHONG duoc tao: " + OARm1P1oUgE.LastError);
				nwSm1JwQXbt.NodeCount = 0;
				nwSm1JwQXbt.BarCount = 0;
				return;
			}
			LogHelper.Log("[RobotExport] ApplyCache thanh cong.");
		}
		nwSm1JwQXbt.NodeCount = uefm1ruqA8w.Count - nwSm1JwQXbt.PreloadedNodeCount;
		if (nwSm1JwQXbt.NodeCount < 0)
		{
			nwSm1JwQXbt.NodeCount = 0;
		}
		nwSm1JwQXbt.ReusedNodeCount = wAbm150AHes.Count;
		LogHelper.Log($"[RobotExport] Da tao {nwSm1JwQXbt.NodeCount} nut moi (dung lai {nwSm1JwQXbt.ReusedNodeCount} nut cu), {nwSm1JwQXbt.BarCount} thanh, loai {nwSm1JwQXbt.SkippedDuplicateBars} thanh trung.");
	}

	private void IqWmu4h93C7(int int_2, string string_0, double double_1, int int_3)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		object obj = OARm1P1oUgE.iPnm8BEC5XZ(GPMm1B0xVT6, "Get", int_2);
		if (obj != null)
		{
			OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetLabel", 3, string_0);
			if (OARm1P1oUgE.LastOk)
			{
				if (Math.Abs(double_1) > 1E-06)
				{
					OARm1P1oUgE.Set(obj, "Gamma", double_1);
				}
				return;
			}
			Warn($"Khong gan duoc tiet dien '{string_0}' cho thanh {int_2} (Revit {int_3}): {OARm1P1oUgE.LastError}");
		}
		else
		{
			Warn($"Tao xong thanh {int_2} (Revit {int_3}) nhung khong doc lai duoc de gan tiet dien: {OARm1P1oUgE.LastError}. Thanh nay se KHONG co tiet dien trong Robot.");
		}
	}

	private void IemmuoF7i70()
	{
		if (r6Jm1uLPrnv.Count == 0)
		{
			return;
		}
		int num = 0;
		List<int> list = new List<int>();
		foreach (int item in r6Jm1uLPrnv)
		{
			object obj = OARm1P1oUgE.iPnm8BEC5XZ(GPMm1B0xVT6, "Get", item);
			if (obj == null)
			{
				continue;
			}
			object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(obj, "GetLabelName", 3);
			if (string.IsNullOrWhiteSpace((obj2 == null) ? null : Convert.ToString(obj2)))
			{
				num++;
				if (list.Count < 20)
				{
					list.Add(item);
				}
			}
		}
		if (num != 0)
		{
			Error($"{num}/{r6Jm1uLPrnv.Count} thanh vua tao KHONG co tiet dien trong Robot (so hieu: {string.Join(", ", list)}" + ((num > list.Count) ? ", ..." : "") + "). Cac thanh nay khong dung de tinh toan duoc - hay xoa chung trong Robot roi them lai.");
		}
		else
		{
			LogHelper.Log($"[RobotExport] Da kiem chung {r6Jm1uLPrnv.Count} thanh moi deu co tiet dien.");
		}
	}

	private int GbCmukF2UOq(object object_9, bool bool_0, double double_1, double double_2, double double_3)
	{
		string text = NodeKey(double_1, double_2, double_3);
		if (!uefm1ruqA8w.TryGetValue(text, out var value))
		{
			int num = E2Xm17E4it7++;
			if (bool_0)
			{
				OARm1P1oUgE.iPnm8BEC5XZ(object_9, "AddNode", num, double_1, double_2, double_3);
			}
			else
			{
				OARm1P1oUgE.iPnm8BEC5XZ(Yrbm1vh3FQZ, "Create", num, double_1, double_2, double_3);
			}
			if (OARm1P1oUgE.LastOk)
			{
				uefm1ruqA8w[text] = num;
				return num;
			}
			Warn($"Khong tao duoc nut tai ({double_1:F3}, {double_2:F3}, {double_3:F3}): {OARm1P1oUgE.LastError}");
			E2Xm17E4it7--;
			return -1;
		}
		if (Labm18Wj9Sa.Contains(text))
		{
			wAbm150AHes.Add(value);
		}
		return value;
	}

	private static string NodeKey(double x, double y, double z)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:F3}_{1:F3}_{2:F3}", x, y, z);
	}

	private bool IsSelected(int revitId)
	{
		if (!tRhm1RIRw2d.HasSelectionFilter)
		{
			return true;
		}
		if (revitId <= 0)
		{
			return false;
		}
		return tRhm1RIRw2d.SelectedRevitIds.Contains(revitId);
	}

	private SectionOutcome NrImuAfEi8O(EtabsFrameInfo etabsFrameInfo_0, Dictionary<string, EtabsSectionInfo> dictionary_5, out string string_0)
	{
		string_0 = null;
		EtabsSectionInfo value = null;
		if (!string.IsNullOrWhiteSpace(etabsFrameInfo_0.SectionName))
		{
			dictionary_5.TryGetValue(etabsFrameInfo_0.SectionName, out value);
		}
		if (!gHvmuFqmo8d(value))
		{
			bool flag;
			if (!(flag = string.Equals(value.ShapeType, "Rectangular", StringComparison.OrdinalIgnoreCase)) || value.Width <= 0.0 || !(value.Height > 0.0))
			{
				string value2 = ((!flag) ? ("dang '" + value.ShapeType + "' chua ho tro o giai doan 1") : $"kich thuoc khong hop le (b={value.Width:F3} m, h={value.Height:F3} m)");
				Warn($"Tiet dien '{value.Name}' bi bo qua: {value2}. Cac thanh dung tiet dien nay khong duoc xuat.");
				return SectionOutcome.SkippedByData;
			}
			string value3 = ((!string.Equals(etabsFrameInfo_0.FrameType, "Column", StringComparison.OrdinalIgnoreCase)) ? "D" : "C");
			string_0 = $"{value3}{Math.Round(value.Width * 1000.0)}x{Math.Round(value.Height * 1000.0)}";
			return g9XmuYtjjy6(string_0, value.Width, value.Height, value.MaterialName, ref string_0);
		}
		if (tRhm1RIRw2d.UseDefaultSectionForUndefined)
		{
			string_0 = jcom130oSN2(tRhm1RIRw2d.DefaultSectionName);
			return g9XmuYtjjy6(string_0, tRhm1RIRw2d.DefaultSectionWidthM, tRhm1RIRw2d.DefaultSectionHeightM, tRhm1RIRw2d.DefaultMaterialName, ref string_0);
		}
		Warn($"Thanh Revit {etabsFrameInfo_0.RevitId} chua co tiet dien ('{etabsFrameInfo_0.SectionName}') - bo qua.");
		return SectionOutcome.SkippedByData;
	}

	private static bool gHvmuFqmo8d(EtabsSectionInfo etabsSectionInfo_0)
	{
		if (etabsSectionInfo_0 == null)
		{
			return true;
		}
		if (!(etabsSectionInfo_0.Width > 0.0) && etabsSectionInfo_0.Height <= 0.0 && etabsSectionInfo_0.Diameter <= 0.0)
		{
			return (string.IsNullOrWhiteSpace(etabsSectionInfo_0.Name) || string.Equals(etabsSectionInfo_0.Name, "None", StringComparison.OrdinalIgnoreCase)) | (string.IsNullOrWhiteSpace(etabsSectionInfo_0.ShapeType) || string.Equals(etabsSectionInfo_0.ShapeType, "General", StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	private SectionOutcome g9XmuYtjjy6(string string_0, double double_1, double double_2, string string_1, ref string string_2)
	{
		string_2 = string_0;
		if (string.IsNullOrWhiteSpace(string_0) || double_1 <= 0.0 || double_2 <= 0.0)
		{
			Warn($"Tiet dien '{string_0}' co kich thuoc khong hop le (b={double_1:F3} m, h={double_2:F3} m) - bo qua.");
			string_2 = null;
			return SectionOutcome.SkippedByData;
		}
		if (!KQnm1I6g9Qt.Contains(string_0))
		{
			object obj = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Exist", 3, string_0);
			if (!OARm1P1oUgE.LastOk || obj == null || !Convert.ToBoolean(obj))
			{
				object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Create", 3, string_0);
				if (obj2 == null)
				{
					Warn("Robot tu choi tao nhan tiet dien '" + string_0 + "': " + OARm1P1oUgE.LastError);
					string_2 = null;
					return SectionOutcome.RobotRejected;
				}
				object obj3 = OARm1P1oUgE.Get(obj2, "Data");
				if (obj3 != null)
				{
					OARm1P1oUgE.Set(obj3, "Type", 5);
					OARm1P1oUgE.Set(obj3, "MaterialName", N0Gmup6N7dL(string_1));
					object obj4 = OARm1P1oUgE.iPnm8BEC5XZ(obj3, "CreateNonstd", 0.0);
					if (obj4 != null)
					{
						OARm1P1oUgE.iPnm8BEC5XZ(obj4, "SetValue", 0, double_1);
						OARm1P1oUgE.iPnm8BEC5XZ(obj4, "SetValue", 1, double_2);
						OARm1P1oUgE.iPnm8BEC5XZ(obj3, "CalcNonstdGeometry");
						OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Store", obj2);
						KQnm1I6g9Qt.Add(string_0);
						nwSm1JwQXbt.SectionCount++;
						LogHelper.Log($"[RobotExport] Tao tiet dien '{string_0}' ({double_1 * 1000.0:F0}x{double_2 * 1000.0:F0} mm)");
						return SectionOutcome.Ok;
					}
					Warn("Robot tu choi tao du lieu tiet dien phi tieu chuan cho '" + string_0 + "': " + OARm1P1oUgE.LastError);
					string_2 = null;
					return SectionOutcome.RobotRejected;
				}
				Warn("Khong doc duoc Data cua nhan tiet dien '" + string_0 + "' (late-binding khong lay duoc IRobotBarSectionData): " + OARm1P1oUgE.LastError);
				string_2 = null;
				return SectionOutcome.RobotRejected;
			}
			KQnm1I6g9Qt.Add(string_0);
			return SectionOutcome.Ok;
		}
		return SectionOutcome.Ok;
	}

	private string NSBmudho4Iw(string string_0, Dictionary<string, EtabsSectionInfo> dictionary_5)
	{
		if (string.IsNullOrWhiteSpace(string_0) || !dictionary_5.TryGetValue(string_0, out var value))
		{
			return tRhm1RIRw2d.DefaultMaterialName;
		}
		return N0Gmup6N7dL(value.MaterialName);
	}

	private string N0Gmup6N7dL(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return tRhm1RIRw2d.DefaultMaterialName;
		}
		if (tRhm1RIRw2d.MaterialNameMap == null || !tRhm1RIRw2d.MaterialNameMap.TryGetValue(string_0, out var value) || string.IsNullOrWhiteSpace(value) || !(value != "(Theo Revit)"))
		{
			return jcom130oSN2(string_0);
		}
		return jcom130oSN2(value);
	}

	private void CreateMaterials(EtabsExportData data)
	{
		LogHelper.Log("[RobotExport] === Buoc 4b: Dinh nghia vat lieu ===");
		if (data.Materials != null && data.Materials.Count != 0)
		{
			foreach (EtabsMaterialInfo material in data.Materials)
			{
				try
				{
					aAgmutxLCS3(material);
				}
				catch (Exception exception_)
				{
					Warn("Loi khi tao vat lieu '" + material.Name + "': " + RobotComConnection.rdCm86MFy0R(exception_));
				}
			}
			LogHelper.Log($"[RobotExport] Da dinh nghia {nwSm1JwQXbt.MaterialCount} vat lieu.");
		}
		else
		{
			Warn("Khong doc duoc vat lieu nao tu Revit - tiet dien se dung vat lieu mac dinh '" + tRhm1RIRw2d.DefaultMaterialName + "' cua Robot.");
		}
	}

	private string aAgmutxLCS3(EtabsMaterialInfo etabsMaterialInfo_0)
	{
		if (etabsMaterialInfo_0 == null || string.IsNullOrWhiteSpace(etabsMaterialInfo_0.Name))
		{
			return null;
		}
		string text = N0Gmup6N7dL(etabsMaterialInfo_0.Name);
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!O3lm1ykR9jR.Contains(text))
			{
				object obj = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Exist", 8, text);
				if (!OARm1P1oUgE.LastOk || obj == null || !Convert.ToBoolean(obj))
				{
					object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Create", 8, text);
					if (obj2 == null)
					{
						Warn("Robot tu choi tao nhan vat lieu '" + text + "': " + OARm1P1oUgE.LastError);
						return null;
					}
					object obj3 = OARm1P1oUgE.Get(obj2, "Data");
					if (obj3 == null)
					{
						Warn("Khong doc duoc Data cua nhan vat lieu '" + text + "' (late-binding khong lay duoc IRobotMaterialData): " + OARm1P1oUgE.LastError);
						return null;
					}
					RobotMaterialPreset robotMaterialPreset2 = RobotMaterialPresets.Find(text);
					string text2 = ((robotMaterialPreset2 != null) ? robotMaterialPreset2.Type : etabsMaterialInfo_0.Type);
					double num = robotMaterialPreset2?.EMpa ?? (etabsMaterialInfo_0.E / 1000.0);
					double num2 = robotMaterialPreset2?.Poisson ?? etabsMaterialInfo_0.Poisson;
					double num3 = robotMaterialPreset2?.UnitWeightKnM3 ?? etabsMaterialInfo_0.UnitWeight;
					double num4 = robotMaterialPreset2?.StrengthMpa ?? ((etabsMaterialInfo_0.Fy <= 0.0) ? etabsMaterialInfo_0.Fc : etabsMaterialInfo_0.Fy);
					OARm1P1oUgE.Set(obj3, "Name", text);
					OARm1P1oUgE.Set(obj3, "Type", dRJmuzYsEGW(text2));
					if (!(num <= 0.0))
					{
						OARm1P1oUgE.Set(obj3, "E", num * 1000000.0);
					}
					if (!(num2 <= 0.0))
					{
						OARm1P1oUgE.Set(obj3, "NU", num2);
					}
					if (!(num3 <= 0.0))
					{
						OARm1P1oUgE.Set(obj3, "RO", num3 * 1000.0);
					}
					if (num > 0.0 && num2 > 0.0)
					{
						double num5 = num * 1000000.0 / (2.0 * (1.0 + num2));
						OARm1P1oUgE.Set(obj3, "Kirchoff", num5);
					}
					if (!(num4 <= 0.0))
					{
						OARm1P1oUgE.Set(obj3, "RE", num4 * 1000000.0);
					}
					OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Store", obj2);
					if (!OARm1P1oUgE.LastOk)
					{
						Warn("Khong luu duoc nhan vat lieu '" + text + "': " + OARm1P1oUgE.LastError);
						return null;
					}
					if (!(num > 0.0))
					{
						Warn("Vat lieu '" + text + "' khong co mo dun dan hoi E. Robot se dung gia tri mac dinh cua no va ket qua tinh se sai. Hay anh xa vat lieu nay sang mot mac trong thu vien o tab Vat lieu.");
					}
					O3lm1ykR9jR.Add(text);
					nwSm1JwQXbt.MaterialCount++;
					LogHelper.Log($"[RobotExport] Tao vat lieu '{text}' (loai={text2}, nguon={((robotMaterialPreset2 != null) ? "thu vien TCVN" : "Revit")}, E={num:F0} MPa, RO={num3:F1} kN/m3, R={num4:F1} MPa)");
					return text;
				}
				O3lm1ykR9jR.Add(text);
				LogHelper.Log("[RobotExport] Vat lieu '" + text + "' da co trong Robot - dung lai.");
				return text;
			}
			return text;
		}
		return null;
	}

	private static int dRJmuzYsEGW(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 2;
		}
		string text = HR7m1Zbhu1O(string_0).ToUpperInvariant();
		if (!text.Contains("STEEL") && !text.Contains("THEP"))
		{
			if (text.Contains("CONCRETE") || text.Contains("BETONG") || text.Contains("BE TONG"))
			{
				return 2;
			}
			if (!text.Contains("ALUMIN"))
			{
				if (text.Contains("TIMBER") || text.Contains("WOOD") || text.Contains("GO"))
				{
					return 4;
				}
				return 5;
			}
			return 3;
		}
		return 1;
	}

	private bool aifm1VcN0WD(double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		double barOverlapToleranceM = tRhm1RIRw2d.BarOverlapToleranceM;
		foreach (BUVNPnvExvLqmUx70Ygb item in kH8m1XaStlW)
		{
			if ((!(Tkom1nmDQSK(double_1, double_2, double_3, item.PobvEjgZ5Lh, item.GGYvENx2Q9x, item.eGkvEcFqjcq) >= barOverlapToleranceM) && Tkom1nmDQSK(double_4, double_5, double_6, item.X1, item.Y1, item.Z1) < barOverlapToleranceM) | (!(Tkom1nmDQSK(double_1, double_2, double_3, item.X1, item.Y1, item.Z1) >= barOverlapToleranceM) && Tkom1nmDQSK(double_4, double_5, double_6, item.PobvEjgZ5Lh, item.GGYvENx2Q9x, item.eGkvEcFqjcq) < barOverlapToleranceM))
			{
				return true;
			}
		}
		return false;
	}

	private static double Tkom1nmDQSK(double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		double num = double_1 - double_4;
		double num2 = double_2 - double_5;
		double num3 = double_3 - double_6;
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	private void CreateFixedSupports()
	{
		if (t9Fm1WW4Rk6.Count != 0)
		{
			LogHelper.Log($"[RobotExport] === Buoc 7: Gan goi tua cho {t9Fm1WW4Rk6.Count} nut ===");
			object obj = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Exist", 0, "Fixed_Support");
			if (!OARm1P1oUgE.LastOk || obj == null || !Convert.ToBoolean(obj))
			{
				object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Create", 0, "Fixed_Support");
				if (obj2 == null)
				{
					Warn("Khong tao duoc nhan goi tua: " + OARm1P1oUgE.LastError + ". Model se KHONG co goi tua.");
					return;
				}
				object obj3 = OARm1P1oUgE.Get(obj2, "Data");
				if (obj3 == null)
				{
					Warn("Khong doc duoc Data cua nhan goi tua: " + OARm1P1oUgE.LastError);
					return;
				}
				string[] array = new string[6] { "UX", "UY", "UZ", "RX", "RY", "RZ" };
				foreach (string property in array)
				{
					OARm1P1oUgE.Set(obj3, property, 1);
				}
				OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Store", obj2);
			}
			foreach (int item in t9Fm1WW4Rk6)
			{
				object obj4 = OARm1P1oUgE.iPnm8BEC5XZ(Yrbm1vh3FQZ, "Get", item);
				if (obj4 != null)
				{
					OARm1P1oUgE.iPnm8BEC5XZ(obj4, "SetLabel", 0, "Fixed_Support");
					if (OARm1P1oUgE.LastOk)
					{
						nwSm1JwQXbt.SupportCount++;
					}
				}
			}
			LogHelper.Log($"[RobotExport] Da gan goi tua cho {nwSm1JwQXbt.SupportCount}/{t9Fm1WW4Rk6.Count} nut.");
		}
		else
		{
			LogHelper.Log("[RobotExport] === Buoc 7: Khong co nut nao o cao do day mong ===");
		}
	}

	private void Rhdm1s8TpMP(EtabsExportData etabsExportData_0, Dictionary<int, List<PanelOpeningData>> dictionary_5)
	{
		LogHelper.Log("[RobotExport] === Buoc 8: Tao tam ===");
		if (y3Pm1GZxWn5 != null)
		{
			Dictionary<string, EtabsAreaSectionInfo> dictionary = new Dictionary<string, EtabsAreaSectionInfo>(StringComparer.OrdinalIgnoreCase);
			foreach (EtabsAreaSectionInfo areaSection in etabsExportData_0.AreaSections)
			{
				if (!string.IsNullOrWhiteSpace(areaSection.Name))
				{
					dictionary[areaSection.Name] = areaSection;
				}
			}
			foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
			{
				if (!IsSelected(area.RevitId))
				{
					continue;
				}
				try
				{
					if (area.X == null || area.X.Length < 3)
					{
						Warn($"Tam Revit {area.RevitId} chi co {area.X?.Length ?? 0} dinh - bo qua.");
						continue;
					}
					string text = w3km1CBTLUj(area, dictionary);
					if (text == null)
					{
						continue;
					}
					object obj = Wmim1U5ky9p(area.X, area.Y, area.Z);
					if (obj != null)
					{
						int num = UXDmu84m4JR(y3Pm1GZxWn5, -1);
						if (num >= 0)
						{
							object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(y3Pm1GZxWn5, "Create", num);
							if (obj2 != null)
							{
								object obj3 = OARm1P1oUgE.Get(obj2, "Main");
								if (obj3 != null)
								{
									OARm1P1oUgE.Set(obj3, "Geometry", obj);
									object obj4 = OARm1P1oUgE.Get(obj3, "Attribs");
									if (obj4 == null)
									{
										Warn($"Khong dat duoc Meshed cho tam Revit {area.RevitId} - tam co the khong duoc chia luoi.");
									}
									else
									{
										OARm1P1oUgE.Set(obj4, "Meshed", 1);
									}
									OARm1P1oUgE.iPnm8BEC5XZ(obj2, "SetLabel", 11, text);
									OARm1P1oUgE.iPnm8BEC5XZ(obj2, "Initialize");
									OARm1P1oUgE.iPnm8BEC5XZ(obj2, "Update");
									nwSm1JwQXbt.PanelCount++;
									if (area.RevitId > 0)
									{
										sIZm12uadU8[area.RevitId] = num;
									}
									if (tRhm1RIRw2d.ExportOpenings && dictionary_5 != null && dictionary_5.TryGetValue(area.RevitId, out var value))
									{
										uEem1HUwHWQ(value, area.RevitId);
									}
								}
								else
								{
									Warn($"Khong truy cap duoc Main cua tam Revit {area.RevitId}: {OARm1P1oUgE.LastError}");
								}
							}
							else
							{
								Warn($"Khong tao duoc doi tuong tam Revit {area.RevitId}: {OARm1P1oUgE.LastError}");
							}
						}
						else
						{
							Warn($"Khong lay duoc so hieu tu do cho tam Revit {area.RevitId} - bo qua.");
						}
					}
					else
					{
						Warn($"Khong dung duoc contour cho tam Revit {area.RevitId} - bo qua.");
					}
				}
				catch (Exception exception_)
				{
					Warn($"Loi khi xu ly tam Revit {area.RevitId}: {RobotComConnection.rdCm86MFy0R(exception_)}");
				}
			}
			LogHelper.Log($"[RobotExport] Da tao {nwSm1JwQXbt.PanelCount}/{etabsExportData_0.Areas.Count} tam, {nwSm1JwQXbt.OpeningCount} lo mo.");
		}
		else
		{
			Warn("Khong truy cap duoc Structure.Objects - bo qua toan bo tam.");
		}
	}

	private void uEem1HUwHWQ(List<PanelOpeningData> list_2, int int_2)
	{
		foreach (PanelOpeningData item in list_2)
		{
			if (item.NumPoints < 3)
			{
				continue;
			}
			object obj = Wmim1U5ky9p(item.X, item.Y, item.Z);
			if (obj != null)
			{
				int num = UXDmu84m4JR(y3Pm1GZxWn5, -1);
				if (num < 0)
				{
					continue;
				}
				object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(y3Pm1GZxWn5, "Create", num);
				if (obj2 != null)
				{
					object obj3 = OARm1P1oUgE.Get(obj2, "Main");
					if (obj3 != null)
					{
						OARm1P1oUgE.Set(obj3, "Geometry", obj);
						object obj4 = OARm1P1oUgE.Get(obj3, "Attribs");
						if (obj4 != null)
						{
							OARm1P1oUgE.Set(obj4, "Meshed", 0);
						}
						OARm1P1oUgE.iPnm8BEC5XZ(obj2, "Initialize");
						OARm1P1oUgE.iPnm8BEC5XZ(obj2, "Update");
						nwSm1JwQXbt.OpeningCount++;
					}
				}
				else
				{
					Warn($"Khong tao duoc lo mo {item.RevitId}: {OARm1P1oUgE.LastError}");
				}
			}
			else
			{
				Warn($"Khong dung duoc contour cho lo mo {item.RevitId} (tam {int_2}).");
			}
		}
	}

	private object Wmim1U5ky9p(double[] double_1, double[] double_2, double[] double_3)
	{
		object obj = HoJm1L5iS9W(13, "contour");
		if (obj == null)
		{
			return null;
		}
		int num = 0;
		while (true)
		{
			if (num < double_1.Length)
			{
				object obj2 = HoJm1L5iS9W(9, "doan thang");
				if (obj2 == null)
				{
					return null;
				}
				object obj3 = OARm1P1oUgE.Get(obj2, "P1");
				if (obj3 == null)
				{
					Warn("Khong truy cap duoc P1 cua doan thang: " + OARm1P1oUgE.LastError);
					return null;
				}
				OARm1P1oUgE.iPnm8BEC5XZ(obj3, "Set", double_1[num], double_2[num], Z(double_3[num]));
				if (OARm1P1oUgE.LastOk)
				{
					OARm1P1oUgE.iPnm8BEC5XZ(obj, "Add", obj2);
					if (!OARm1P1oUgE.LastOk)
					{
						break;
					}
					num++;
					continue;
				}
				return null;
			}
			OARm1P1oUgE.iPnm8BEC5XZ(obj, "Initialize");
			return obj;
		}
		return null;
	}

	private object HoJm1L5iS9W(int int_2, string string_0)
	{
		if (KHIm1QoNyEj == null)
		{
			Warn("Khong co CmpntFactory - khong tao duoc " + string_0 + ".");
			return null;
		}
		object obj = OARm1P1oUgE.iPnm8BEC5XZ(KHIm1QoNyEj, "Create", int_2);
		if (obj == null)
		{
			Warn($"CmpntFactory.Create({int_2}) tao {string_0} that bai: {OARm1P1oUgE.LastError}");
		}
		return obj;
	}

	private string w3km1CBTLUj(EtabsAreaInfo etabsAreaInfo_0, Dictionary<string, EtabsAreaSectionInfo> dictionary_5)
	{
		double num = ((etabsAreaInfo_0.AnalyticalThicknessFt <= 0.0) ? 0.0 : (etabsAreaInfo_0.AnalyticalThicknessFt * 0.3048));
		EtabsAreaSectionInfo value = null;
		if (!string.IsNullOrWhiteSpace(etabsAreaInfo_0.SectionName))
		{
			dictionary_5.TryGetValue(etabsAreaInfo_0.SectionName, out value);
		}
		if (!(num > 0.0) && value != null)
		{
			num = value.Thickness;
		}
		if (num > 0.0)
		{
			string text = "S" + Math.Round(num * 1000.0).ToString(CultureInfo.InvariantCulture);
			if (!Td0m1S7LAmM.Contains(text))
			{
				object obj = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Exist", 11, text);
				if (!OARm1P1oUgE.LastOk || obj == null || !Convert.ToBoolean(obj))
				{
					object obj2 = OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Create", 11, text);
					if (obj2 != null)
					{
						object obj3 = OARm1P1oUgE.Get(obj2, "Data");
						if (obj3 != null)
						{
							string value2 = ((value == null) ? N0Gmup6N7dL(etabsAreaInfo_0.AnalyticalMaterialName) : N0Gmup6N7dL(value.MaterialName));
							OARm1P1oUgE.Set(obj3, "MaterialName", value2);
							OARm1P1oUgE.Set(obj3, "ThicknessType", 0);
							object obj4 = OARm1P1oUgE.Get(obj3, "Data");
							if (obj4 != null)
							{
								OARm1P1oUgE.Set(obj4, "ThickConst", num);
								OARm1P1oUgE.iPnm8BEC5XZ(r5lm1hpp4oK, "Store", obj2);
								Td0m1S7LAmM.Add(text);
								nwSm1JwQXbt.ThicknessCount++;
								LogHelper.Log($"[RobotExport] Tao chieu day '{text}' ({num * 1000.0:F0} mm, VL={value2})");
								return text;
							}
							Warn("Khong truy cap duoc du lieu chieu day dong nhat cua '" + text + "': " + OARm1P1oUgE.LastError);
							return null;
						}
						Warn("Khong doc duoc Data cua nhan chieu day '" + text + "': " + OARm1P1oUgE.LastError);
						return null;
					}
					Warn("Khong tao duoc nhan chieu day '" + text + "': " + OARm1P1oUgE.LastError);
					return null;
				}
				Td0m1S7LAmM.Add(text);
				return text;
			}
			return text;
		}
		Warn($"Tam Revit {etabsAreaInfo_0.RevitId} khong xac dinh duoc chieu day - bo qua " + "(khong doan chieu day de tranh ket qua tinh sai).");
		return null;
	}

	private void T41m1iASiFD(EtabsExportData etabsExportData_0)
	{
		LogHelper.Log("[RobotExport] === Buoc 10-12: Truong hop tai va gia tri tai ===");
		if (TMSm1wGoPY6 != null)
		{
			List<EtabsLoadAssignment> list = new List<EtabsLoadAssignment>();
			if (tRhm1RIRw2d.ExportLoads && etabsExportData_0.LoadAssignments != null)
			{
				foreach (EtabsLoadAssignment loadAssignment in etabsExportData_0.LoadAssignments)
				{
					if (IsSelected(loadAssignment.HostRevitId))
					{
						list.Add(loadAssignment);
					}
				}
			}
			if (tRhm1RIRw2d.HasSelectionFilter)
			{
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (EtabsLoadAssignment item in list)
				{
					if (!string.IsNullOrWhiteSpace(item.LoadPattern))
					{
						hashSet.Add(item.LoadPattern);
					}
				}
				foreach (EtabsLoadCaseInfo loadCase in etabsExportData_0.LoadCases)
				{
					if (hashSet.Contains(loadCase.Name))
					{
						VeWm1eSvGBU(loadCase.Name, loadCase.LoadType);
					}
				}
			}
			else
			{
				foreach (EtabsLoadCaseInfo loadCase2 in etabsExportData_0.LoadCases)
				{
					VeWm1eSvGBU(loadCase2.Name, loadCase2.LoadType);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			foreach (EtabsLoadAssignment item2 in list)
			{
				try
				{
					cIcm1M5xnW2(item2);
				}
				catch (Exception exception_)
				{
					Warn($"Loi khi gan tai Revit {item2.RevitLoadId}: {RobotComConnection.rdCm86MFy0R(exception_)}");
				}
			}
			LogHelper.Log($"[RobotExport] Da tao {nwSm1JwQXbt.LoadCaseCount} truong hop tai, {nwSm1JwQXbt.LoadRecordCount} ban ghi tai, {nwSm1JwQXbt.OrphanLoads} tai khong gan duoc.");
		}
		else
		{
			Warn("Khong truy cap duoc Structure.Cases - bo qua toan bo tai trong.");
		}
	}

	private int VeWm1eSvGBU(string string_0, string string_1)
	{
		string text = jcom130oSN2(string_0);
		if (string.IsNullOrWhiteSpace(text))
		{
			return -1;
		}
		if (!orbm1fWRkTQ.TryGetValue(text, out var value))
		{
			int num = UXDmu84m4JR(TMSm1wGoPY6, -1);
			if (num >= 0)
			{
				int num2 = iJ8m1lSfjGJ(string_1);
				OARm1P1oUgE.iPnm8BEC5XZ(TMSm1wGoPY6, "CreateSimple", num, text, num2, 1);
				if (OARm1P1oUgE.LastOk)
				{
					orbm1fWRkTQ[text] = num;
					nwSm1JwQXbt.LoadCaseCount++;
					LogHelper.Log($"[RobotExport] Tao truong hop tai '{text}' (id={num}, nature={num2})");
					return num;
				}
				Warn("Khong tao duoc truong hop tai '" + text + "': " + OARm1P1oUgE.LastError);
				return -1;
			}
			Warn("Khong lay duoc so hieu tu do cho truong hop tai '" + text + "'.");
			return -1;
		}
		return value;
	}

	private static int iJ8m1lSfjGJ(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = HR7m1Zbhu1O(string_0).ToUpperInvariant();
			if (text.Contains("WIND") || text.Contains("GIO"))
			{
				return 2;
			}
			if (text.Contains("SEISMIC") || text.Contains("QUAKE") || text.Contains("DONG DAT"))
			{
				return 4;
			}
			if (text.Contains("SNOW"))
			{
				return 3;
			}
			if (!text.Contains("LIVE") && !text.Contains("HOAT TAI"))
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	private void cIcm1M5xnW2(EtabsLoadAssignment etabsLoadAssignment_0)
	{
		if (!orbm1fWRkTQ.TryGetValue(jcom130oSN2(etabsLoadAssignment_0.LoadPattern), out var value))
		{
			value = VeWm1eSvGBU(etabsLoadAssignment_0.LoadPattern, etabsLoadAssignment_0.LoadPattern);
			if (value < 0)
			{
				nwSm1JwQXbt.OrphanLoads++;
				return;
			}
		}
		object obj = OARm1P1oUgE.iPnm8BEC5XZ(TMSm1wGoPY6, "Get", value);
		if (obj != null)
		{
			object obj2 = OARm1P1oUgE.Get(obj, "Records");
			if (obj2 != null)
			{
				int num = rfCm1jFkJFL(etabsLoadAssignment_0);
				if (num >= 0)
				{
					switch (etabsLoadAssignment_0.LoadType)
					{
					case "Point":
						uhOm1mbLtTS(obj2, 0, num, etabsLoadAssignment_0.PointValue, etabsLoadAssignment_0.Direction);
						return;
					case "Distributed":
						cobm1932FHf(obj2, num, etabsLoadAssignment_0);
						return;
					case "Uniform":
						uhOm1mbLtTS(obj2, 26, num, etabsLoadAssignment_0.UniformValue, etabsLoadAssignment_0.Direction);
						return;
					}
					Warn($"Loai tai '{etabsLoadAssignment_0.LoadType}' chua ho tro - bo qua tai Revit {etabsLoadAssignment_0.RevitLoadId}.");
				}
				else
				{
					nwSm1JwQXbt.OrphanLoads++;
					if (etabsLoadAssignment_0.RevitLoadId > 0)
					{
						nwSm1JwQXbt.OrphanLoadRevitIds.Add(etabsLoadAssignment_0.RevitLoadId);
					}
					Warn($"Tai Revit {etabsLoadAssignment_0.RevitLoadId} ({etabsLoadAssignment_0.LoadType}) khong tim duoc phan tu chu (HostRevitId={etabsLoadAssignment_0.HostRevitId}) - bo qua. " + "Thuong do phan tu chu da bi loai vi trung lap hoac tiet dien chua ho tro.");
				}
			}
			else
			{
				Warn("Khong truy cap duoc Records cua truong hop tai (late-binding khong lay duoc IRobotSimpleCase). Toan bo gia tri tai KHONG duoc xuat: " + OARm1P1oUgE.LastError);
				nwSm1JwQXbt.OrphanLoads++;
			}
		}
		else
		{
			Warn($"Khong lay duoc truong hop tai id={value}: {OARm1P1oUgE.LastError}");
			nwSm1JwQXbt.OrphanLoads++;
		}
	}

	private void cobm1932FHf(object object_9, int int_2, EtabsLoadAssignment etabsLoadAssignment_0)
	{
		double dist = etabsLoadAssignment_0.Dist1;
		double dist2 = etabsLoadAssignment_0.Dist2;
		if (dist2 > dist + 1E-06)
		{
			if ((!(dist > 0.001) && dist2 >= 0.999) & (Math.Abs(etabsLoadAssignment_0.Val1 - etabsLoadAssignment_0.Val2) <= 1E-06))
			{
				uhOm1mbLtTS(object_9, 5, int_2, etabsLoadAssignment_0.Val1, etabsLoadAssignment_0.Direction);
				return;
			}
			object obj = QSkm1xdjLbk(object_9, 6, int_2);
			if (obj != null)
			{
				OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetValue", 13, 1.0);
				OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetValue", 7, dist);
				OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetValue", 6, dist2);
				OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetValue", EnumIndexMapper.S5nm854VtJN(etabsLoadAssignment_0.Direction), etabsLoadAssignment_0.Val1 * 1000.0);
				OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetValue", EnumIndexMapper.HnTm8uEyB0C(etabsLoadAssignment_0.Direction), etabsLoadAssignment_0.Val2 * 1000.0);
				if (!OARm1P1oUgE.LastOk)
				{
					Warn($"Khong dat duoc gia tri tai doan cho tai Revit {etabsLoadAssignment_0.RevitLoadId}: {OARm1P1oUgE.LastError}");
					return;
				}
				nwSm1JwQXbt.LoadRecordCount++;
				nwSm1JwQXbt.PartialBarLoadCount++;
				LogHelper.Log($"[RobotExport] Tai doan tren thanh {int_2}: x={dist:F3}..{dist2:F3}, p={etabsLoadAssignment_0.Val1:F2}..{etabsLoadAssignment_0.Val2:F2} kN/m (Revit {etabsLoadAssignment_0.RevitLoadId})");
			}
		}
		else
		{
			Warn($"Tai Revit {etabsLoadAssignment_0.RevitLoadId} co doan gan khong hop le (Dist1={dist:F3}, Dist2={dist2:F3}) - bo qua.");
			nwSm1JwQXbt.OrphanLoads++;
		}
	}

	private object QSkm1xdjLbk(object object_9, int int_2, int int_3)
	{
		int num = OARm1P1oUgE.wVXm8hPeS8J(object_9, "New", int_2);
		if (num >= 0)
		{
			object obj = OARm1P1oUgE.iPnm8BEC5XZ(object_9, "Get", num);
			if (obj == null)
			{
				Warn($"Khong doc duoc ban ghi tai id={num}: {OARm1P1oUgE.LastError}");
				return null;
			}
			object obj2 = OARm1P1oUgE.Get(obj, "Objects");
			if (obj2 != null)
			{
				OARm1P1oUgE.iPnm8BEC5XZ(obj2, "FromText", int_3.ToString(CultureInfo.InvariantCulture));
				if (!OARm1P1oUgE.LastOk)
				{
					Warn($"Khong gan duoc phan tu {int_3} vao ban ghi tai: {OARm1P1oUgE.LastError}");
				}
			}
			else
			{
				Warn($"Khong truy cap duoc Objects cua ban ghi tai id={num}: {OARm1P1oUgE.LastError}");
			}
			return obj;
		}
		Warn($"Khong tao duoc ban ghi tai (type={int_2}): {OARm1P1oUgE.LastError}");
		return null;
	}

	private void uhOm1mbLtTS(object object_9, int int_2, int int_3, double double_1, int int_4)
	{
		object obj = QSkm1xdjLbk(object_9, int_2, int_3);
		if (obj != null)
		{
			double num = double_1 * 1000.0;
			int num2 = EnumIndexMapper.s6rm81J4jjM(int_4);
			OARm1P1oUgE.iPnm8BEC5XZ(obj, "SetValue", num2, num);
			if (OARm1P1oUgE.LastOk)
			{
				nwSm1JwQXbt.LoadRecordCount++;
				return;
			}
			Warn($"Khong dat duoc gia tri tai (type={int_2}, phan tu {int_3}): {OARm1P1oUgE.LastError}");
		}
	}

	private int rfCm1jFkJFL(EtabsLoadAssignment etabsLoadAssignment_0)
	{
		Dictionary<int, int> dictionary = (string.Equals(etabsLoadAssignment_0.ElementType, "Area", StringComparison.OrdinalIgnoreCase) ? sIZm12uadU8 : fSTm10DJ3ki);
		if (etabsLoadAssignment_0.HostRevitId > 0 && dictionary.TryGetValue(etabsLoadAssignment_0.HostRevitId, out var value))
		{
			return value;
		}
		return -1;
	}

	private void AoXm1NZUxa1(EtabsExportData etabsExportData_0)
	{
		LogHelper.Log("[RobotExport] === Buoc 13: To hop tai trong ===");
		if (TMSm1wGoPY6 == null || etabsExportData_0.LoadCombos == null || etabsExportData_0.LoadCombos.Count == 0)
		{
			return;
		}
		foreach (EtabsLoadComboInfo loadCombo in etabsExportData_0.LoadCombos)
		{
			try
			{
				string text = jcom130oSN2(loadCombo.Name);
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				if (loadCombo.Components != null && loadCombo.Components.Count != 0)
				{
					int num = UXDmu84m4JR(TMSm1wGoPY6, -1);
					if (num >= 0)
					{
						object obj = OARm1P1oUgE.iPnm8BEC5XZ(TMSm1wGoPY6, "CreateCombination", num, text, 0, 1, 0);
						if (obj == null)
						{
							Warn("Khong tao duoc to hop '" + text + "': " + OARm1P1oUgE.LastError);
							continue;
						}
						object obj2 = OARm1P1oUgE.Get(obj, "CaseFactors");
						if (obj2 == null)
						{
							Warn("Khong truy cap duoc CaseFactors cua to hop '" + text + "': " + OARm1P1oUgE.LastError);
							continue;
						}
						int num2 = 0;
						foreach (EtabsComboComponent component in loadCombo.Components)
						{
							string text2 = jcom130oSN2(component.CaseName);
							if (!orbm1fWRkTQ.TryGetValue(text2, out var value))
							{
								Warn($"To hop '{text}' tham chieu truong hop tai '{text2}' " + "chua duoc tao - bo qua thanh phan nay.");
							}
							else
							{
								OARm1P1oUgE.iPnm8BEC5XZ(obj2, "New", value, component.ScaleFactor);
								if (OARm1P1oUgE.LastOk)
								{
									num2++;
								}
							}
						}
						if (num2 <= 0)
						{
							Warn("To hop '" + text + "' khong them duoc thanh phan nao.");
						}
						else
						{
							nwSm1JwQXbt.CombinationCount++;
						}
					}
					else
					{
						Warn("Khong lay duoc so hieu tu do cho to hop '" + text + "'.");
					}
				}
				else
				{
					Warn("To hop '" + text + "' khong co thanh phan nao - bo qua.");
				}
			}
			catch (Exception exception_)
			{
				Warn("Loi khi tao to hop '" + loadCombo.Name + "': " + RobotComConnection.rdCm86MFy0R(exception_));
			}
		}
		LogHelper.Log($"[RobotExport] Da tao {nwSm1JwQXbt.CombinationCount}/{etabsExportData_0.LoadCombos.Count} to hop.");
	}

	private void wv3m1c8MhxY()
	{
		LogHelper.Log("[RobotExport] === Buoc 15: Doc nguoc kiem chung ===");
		int num = Bohm1T2pxtF(Yrbm1vh3FQZ, "Nodes");
		int num2 = Bohm1T2pxtF(GPMm1B0xVT6, "Bars");
		int num3 = Bohm1T2pxtF(y3Pm1GZxWn5, "Objects");
		int num4 = Bohm1T2pxtF(TMSm1wGoPY6, "Cases");
		nwSm1JwQXbt.VerifiedNodeCount = num;
		nwSm1JwQXbt.VerifiedBarCount = num2;
		nwSm1JwQXbt.VerifiedObjectCount = num3;
		nwSm1JwQXbt.VerifiedCaseCount = num4;
		LogHelper.Log($"[RobotExport] Robot bao cao: {num} nut, {num2} thanh, {num3} doi tuong, {num4} truong hop tai.");
		IemmuoF7i70();
		if (tRhm1RIRw2d.AddToExistingModel)
		{
			int num5 = nwSm1JwQXbt.PreloadedBarCount + nwSm1JwQXbt.BarCount;
			if (num2 >= 0 && num2 < num5)
			{
				Error($"Sau khi them, Robot chi con {num2} thanh trong khi phai co it nhat {num5} ({nwSm1JwQXbt.PreloadedBarCount} thanh cu + {nwSm1JwQXbt.BarCount} thanh moi). " + "Hay kiem tra model cu truoc khi luu de.");
			}
			if (nwSm1JwQXbt.BarCount == 0 && nwSm1JwQXbt.PanelCount == 0)
			{
				Error("Khong them duoc cau kien nao. Thuong do cau kien duoc chon DA CO SAN trong Robot (bi loai vi trung lap), hoac chua co tiet dien dung duoc - xem danh sach canh bao ben duoi.");
			}
			return;
		}
		if (nwSm1JwQXbt.BarCount > 0 && num2 == 0)
		{
			Error($"Da goi lenh tao {nwSm1JwQXbt.BarCount} thanh nhung Robot bao model KHONG co thanh nao. " + "Du lieu chua vao model dang mo - hay kiem tra Robot co dung mot phien ban/phien lam viec voi Revit khong, va ca hai co cung quyen (deu Administrator hoac deu khong).");
		}
		else if (nwSm1JwQXbt.BarCount > 0 && num2 < nwSm1JwQXbt.BarCount)
		{
			Warn($"Da goi lenh tao {nwSm1JwQXbt.BarCount} thanh nhung Robot chi co {num2}. " + "Mot so thanh bi Robot tu choi (thuong do tiet dien hoac nut khong hop le).");
		}
		if (nwSm1JwQXbt.PanelCount > 0 && num3 == 0)
		{
			Error($"Da goi lenh tao {nwSm1JwQXbt.PanelCount} tam nhung Robot bao model khong co doi tuong nao.");
		}
		if (nwSm1JwQXbt.LoadCaseCount > 0 && num4 == 0)
		{
			Error($"Da goi lenh tao {nwSm1JwQXbt.LoadCaseCount} truong hop tai nhung Robot khong co truong hop nao.");
		}
		if (nwSm1JwQXbt.BarCount == 0 && nwSm1JwQXbt.PanelCount == 0)
		{
			Error("Khong co thanh hay tam nao duoc tao. Xem danh sach canh bao ben duoi de biet ly do.");
		}
	}

	private int Bohm1T2pxtF(object object_9, string string_0)
	{
		if (object_9 != null)
		{
			object obj = OARm1P1oUgE.iPnm8BEC5XZ(object_9, "GetAll");
			if (obj == null)
			{
				LogHelper.WjZndVAcK3k("[RobotExport] " + string_0 + ".GetAll() that bai: " + OARm1P1oUgE.LastError);
				return -1;
			}
			object obj2 = OARm1P1oUgE.Get(obj, "Count");
			if (obj2 != null)
			{
				try
				{
					return Convert.ToInt32(obj2);
				}
				catch
				{
					return -1;
				}
			}
			return -1;
		}
		return -1;
	}

	private void GenerateModel()
	{
		LogHelper.Log("[RobotExport] === Buoc 14: Sinh model tinh toan ===");
		object obj = OARm1P1oUgE.Get(E6Dm1DUXxQo, "CalcEngine");
		if (obj != null)
		{
			OARm1P1oUgE.iPnm8BEC5XZ(obj, "GenerateModel");
			if (!OARm1P1oUgE.LastOk)
			{
				Warn("GenerateModel() that bai: " + OARm1P1oUgE.LastError + ". Model da duoc tao, hay chay 'Generate model' thu cong trong Robot.");
			}
		}
		else
		{
			Warn("Khong truy cap duoc Project.CalcEngine - hay tu chay 'Generate model' trong Robot.");
		}
	}

	public static string jcom130oSN2(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = HR7m1Zbhu1O(string_0);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			string text2 = text;
			foreach (char c in text2)
			{
				if (char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == ' ' || c == '.')
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append('_');
				}
			}
			return stringBuilder.ToString().Trim();
		}
		return string.Empty;
	}

	private static string HR7m1Zbhu1O(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string_0 = string_0.Replace('Đ', 'D').Replace('đ', 'd');
			string text = string_0.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}
		return string.Empty;
	}

	private void Warn(string message)
	{
		nwSm1JwQXbt.Warnings.Add(message);
		LogHelper.WjZndVAcK3k("[RobotExport] " + message);
	}

	private void Error(string message)
	{
		nwSm1JwQXbt.Errors.Add(message);
		LogHelper.dJPnYzDI6v1("[RobotExport] " + message);
	}

	public void Dispose()
	{
		OARm1P1oUgE?.Dispose();
	}

	internal static bool qloCG46GqYRlTnf1eRk6()
	{
		return qAfKxn6GOqjPotvUDIeP == null;
	}
}
