using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.Truss.Models;
using HtStructural.Addin.Features.Modeling.Truss.Services;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class EtabsTrussExporter
{
	private cOAPI B4Fljq88kwc;

	private cSapModel YqAljgnsgId;

	private TrussAnalysisPayload vmhljaBQaL6;

	private EtabsExportOptions cIqljKSaRJm;

	private TrussEtabsExportResult BchljEcfJl7;

	private readonly Dictionary<string, string> WXxlj4X5H8p = new Dictionary<string, string>(StringComparer.Ordinal);

	private readonly Dictionary<int, string> dMtljolZoLN = new Dictionary<int, string>();

	private readonly Dictionary<string, string> Pa4ljkrujfd = new Dictionary<string, string>(StringComparer.Ordinal);

	private readonly Dictionary<int, bool[]> cHJljAWaY5k = new Dictionary<int, bool[]>();

	private string GtvljFwtRjU = "TR_MAC_DINH";

	private static readonly bool[] FZbljYNy4Df;

	private static object j7KZDEQBn4r8yRqG1gZY;

	public static string LogFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "TrussEtabs.log");

	private bool IsRotatedPlacement
	{
		get
		{
			if (!vmhljaBQaL6.HasPickedPlacement || !cIqljKSaRJm.UsePickedPlacement)
			{
				return false;
			}
			return Math.Abs(vmhljaBQaL6.PlacementRotationRad) > 1E-06;
		}
	}

	public TrussEtabsExportResult Export(TrussAnalysisPayload payload, EtabsExportOptions opt)
	{
		vmhljaBQaL6 = payload;
		cIqljKSaRJm = opt ?? new EtabsExportOptions();
		BchljEcfJl7 = new TrussEtabsExportResult
		{
			LogPath = LogFilePath
		};
		WXxlj4X5H8p.Clear();
		dMtljolZoLN.Clear();
		Pa4ljkrujfd.Clear();
		cHJljAWaY5k.Clear();
		qHWljyPL1C2();
		Log(string.Empty);
		Log("===== BAT DAU XUAT DAN SANG ETABS '" + payload?.TrussName + "' =====");
		if (payload == null)
		{
			BchljEcfJl7.Message = "Không có dữ liệu dàn.";
			return BchljEcfJl7;
		}
		Log($"Mode={(cIqljKSaRJm.CreateNewModel ? "NEW" : ("ATTACH pid=" + cIqljKSaRJm.AttachPid))} nut={payload.Nodes.Count} thanh={payload.Members.Count} tai nut={payload.Analysis?.NodalLoads.Count} tai thanh={payload.Analysis?.MemberLoads.Count} goi={payload.Analysis?.Supports.Count} mac thep={cIqljKSaRJm.MaterialGrade}");
		try
		{
			if (!fEFljPafJ5x(out var string_))
			{
				BchljEcfJl7.Message = string_;
				Log("[FAIL] " + string_);
				return BchljEcfJl7;
			}
			BchljEcfJl7.FrameCountBefore = YqAljgnsgId.FrameObj.Count("Frame");
			Log($"[Connect] So frame co san trong mo hinh = {BchljEcfJl7.FrameCountBefore}");
			yorljRC5Cu5(cIqljKSaRJm.MaterialGrade);
			Js1ljDLRNCy();
			UNaljIgXfnx("GroupDef.SetGroup " + cIqljKSaRJm.GroupName, () => YqAljgnsgId.GroupDef.SetGroup(cIqljKSaRJm.GroupName));
			pQsljB7sGdh();
			mxOljGFIn53();
			KAMljhG7lXr();
			N7MljQnvZFR();
			Ay5ljrkIUUf();
			jLgljXdWEaf();
			if (cIqljKSaRJm.CreateCombos)
			{
				bb4lj0Y69bX();
			}
			UNaljIgXfnx("View.RefreshView", () => YqAljgnsgId.View.RefreshView(0, Zoom: false));
			b28lj2Es6Dh();
			BchljEcfJl7.Success = BchljEcfJl7.FrameCount > 0;
			BchljEcfJl7.Message = wEXljfsWL9e();
			return BchljEcfJl7;
		}
		catch (Exception ex)
		{
			Log("[FATAL] " + ex);
			BchljEcfJl7.Success = false;
			BchljEcfJl7.Message = "Lỗi xuất ETABS: " + ex.Message + "\nXem log: " + LogFilePath;
			return BchljEcfJl7;
		}
		finally
		{
			Log("===== KET THUC =====");
		}
	}

	private bool fEFljPafJ5x(out string string_1)
	{
		string_1 = null;
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		if (!cIqljKSaRJm.CreateNewModel)
		{
			EtabsConnector etabsConnector2 = new EtabsConnector();
			if (!((cIqljKSaRJm.AttachPid <= 0) ? etabsConnector2.JDAj9GADoon(out string_1, bool_0: false) : etabsConnector2.ulEj9BvJUPW(cIqljKSaRJm.AttachPid, out string_1, bool_0: false)) || etabsConnector2.Model == null)
			{
				if (string.IsNullOrEmpty(string_1))
				{
					string_1 = "Không kết nối được ETABS đang chạy.";
				}
				return false;
			}
			YqAljgnsgId = etabsConnector2.Model;
			if (YqAljgnsgId.GetModelIsLocked())
			{
				Log("[Connect] Mo hinh dang KHOA -> SetModelIsLocked(false) (xoa ket qua phan tich).");
				UNaljIgXfnx("SetModelIsLocked(false)", () => YqAljgnsgId.SetModelIsLocked(Lockit: false));
			}
			UNaljIgXfnx("SetPresentUnits(kN_m_C)", () => YqAljgnsgId.SetPresentUnits(eUnits.kN_m_C));
			return true;
		}
		cHelper cHelper2 = new Helper();
		try
		{
			B4Fljq88kwc = cHelper2.GetObject("CSI.ETABS.API.ETABSObject");
		}
		catch (Exception ex)
		{
			Log("[Connect] GetObject that bai: " + ex.Message);
		}
		if (B4Fljq88kwc == null)
		{
			Log("[Connect] Khong co ETABS dang chay -> CreateObjectProgID + ApplicationStart");
			B4Fljq88kwc = cHelper2.CreateObjectProgID("CSI.ETABS.API.ETABSObject");
			if (B4Fljq88kwc == null)
			{
				string_1 = "Không khởi chạy được ETABS. Kiểm tra cài đặt ETABS v20+.";
				return false;
			}
			UNaljIgXfnx("ApplicationStart", () => B4Fljq88kwc.ApplicationStart());
		}
		YqAljgnsgId = B4Fljq88kwc.SapModel;
		UNaljIgXfnx("InitializeNewModel(kN_m_C)", () => YqAljgnsgId.InitializeNewModel(eUnits.kN_m_C));
		UNaljIgXfnx("File.NewBlank", () => YqAljgnsgId.File.NewBlank());
		return true;
	}

	private void yorljRC5Cu5(string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			string_1 = "CCT34";
		}
		UNaljIgXfnx("PropMaterial.SetMaterial(" + string_1 + ")", () => YqAljgnsgId.PropMaterial.SetMaterial(string_1, eMatType.Steel, -1, string.Empty, string.Empty));
		UNaljIgXfnx("PropMaterial.SetMPIsotropic", () => YqAljgnsgId.PropMaterial.SetMPIsotropic(string_1, 210000000.0, 0.3, 1.2E-05));
		UNaljIgXfnx("PropMaterial.SetWeightAndMass", () => YqAljgnsgId.PropMaterial.SetWeightAndMass(string_1, 1, 78.5));
		YS4ljJ2flkO(string_1, out var fy, out var fu);
		UNaljIgXfnx("PropMaterial.SetOSteel_1", () => YqAljgnsgId.PropMaterial.SetOSteel_1(string_1, fy, fu, 1.1 * fy, 1.1 * fu, 1, 2, 0.02, 0.1, 0.2, -0.1));
		int NumberNames = 0;
		string[] MyName = null;
		YqAljgnsgId.PropMaterial.GetNameList(ref NumberNames, ref MyName, eMatType.Steel);
		Log($"[Material] Vat lieu thep trong mo hinh ({NumberNames}): [{string.Join(", ", MyName ?? new string[0])}]");
	}

	private static void YS4ljJ2flkO(string string_1, out double double_0, out double double_1)
	{
		switch ((string_1 ?? string.Empty).ToUpperInvariant())
		{
		case "SS400":
			double_0 = 245000.0;
			double_1 = 400000.0;
			break;
		case "Q345":
			double_0 = 345000.0;
			double_1 = 470000.0;
			break;
		case "CCT38":
			double_0 = 240000.0;
			double_1 = 380000.0;
			break;
		default:
			double_0 = 220000.0;
			double_1 = 340000.0;
			break;
		case "A36":
			double_0 = 248000.0;
			double_1 = 400000.0;
			break;
		}
	}

	private void Js1ljDLRNCy()
	{
		string string_ = (string.IsNullOrWhiteSpace(cIqljKSaRJm.MaterialGrade) ? "CCT34" : cIqljKSaRJm.MaterialGrade);
		Func<string, string> func_ = EtabsSectionMapper.Qdrlxj2PNaM();
		Dictionary<string, SteelProfile> dictionary = new Dictionary<string, SteelProfile>(StringComparer.Ordinal);
		foreach (TrussMemberData member in vmhljaBQaL6.Members)
		{
			SteelProfile profile = member.Profile;
			object obj;
			if (profile == null)
			{
				obj = null;
			}
			else
			{
				obj = profile.Name;
				if (obj != null)
				{
					goto IL_0062;
				}
			}
			obj = string.Empty;
			goto IL_0062;
			IL_0062:
			string key = (string)obj;
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = member.Profile;
			}
		}
		bool flag = dictionary.ContainsKey(string.Empty);
		foreach (KeyValuePair<string, SteelProfile> item in dictionary)
		{
			if (item.Key.Length != 0)
			{
				EtabsSectionSpec etabsSectionSpec2 = EtabsSectionMapper.VrRlx9UM5In(item.Value, func_);
				if (!string.IsNullOrEmpty(etabsSectionSpec2.Warning))
				{
					Warn(etabsSectionSpec2.Warning);
				}
				vnQljbq0is4(etabsSectionSpec2, string_);
				WXxlj4X5H8p[item.Key] = etabsSectionSpec2.Name;
				BchljEcfJl7.SectionCount++;
			}
		}
		if (flag || dictionary.Count == 0)
		{
			EtabsSectionSpec etabsSectionSpec3 = EtabsSectionMapper.VrRlx9UM5In(null, func_);
			Warn("Có thanh chưa gán tiết diện — dùng hộp 100x100x4 thay thế.");
			vnQljbq0is4(etabsSectionSpec3, string_);
			GtvljFwtRjU = etabsSectionSpec3.Name;
			WXxlj4X5H8p[string.Empty] = etabsSectionSpec3.Name;
			BchljEcfJl7.SectionCount++;
		}
		else
		{
			GtvljFwtRjU = WXxlj4X5H8p.Values.FirstOrDefault() ?? "TR_MAC_DINH";
		}
	}

	private void vnQljbq0is4(EtabsSectionSpec etabsSectionSpec_0, string string_1)
	{
		string oJqJBVaY7XC = etabsSectionSpec_0.OriginalName ?? string.Empty;
		string string_2 = $"PropFrame.{etabsSectionSpec_0.Shape}('{etabsSectionSpec_0.Name}' <- '{oJqJBVaY7XC}')";
		switch (etabsSectionSpec_0.Shape)
		{
		case EtabsSectionShape.Pipe:
			UNaljIgXfnx(string_2, () => YqAljgnsgId.PropFrame.SetPipe(etabsSectionSpec_0.Name, string_1, etabsSectionSpec_0.T3, etabsSectionSpec_0.Tw, -1, oJqJBVaY7XC, string.Empty));
			break;
		default:
			UNaljIgXfnx(string_2, () => YqAljgnsgId.PropFrame.SetTube(etabsSectionSpec_0.Name, string_1, etabsSectionSpec_0.T3, etabsSectionSpec_0.T2, etabsSectionSpec_0.Tf, etabsSectionSpec_0.Tw, -1, oJqJBVaY7XC, string.Empty));
			break;
		case EtabsSectionShape.DblAngle:
			UNaljIgXfnx(string_2, () => YqAljgnsgId.PropFrame.SetDblAngle(etabsSectionSpec_0.Name, string_1, etabsSectionSpec_0.T3, etabsSectionSpec_0.T2, etabsSectionSpec_0.Tf, etabsSectionSpec_0.Tw, etabsSectionSpec_0.Dis, -1, oJqJBVaY7XC, string.Empty));
			break;
		case EtabsSectionShape.Angle:
			UNaljIgXfnx(string_2, () => YqAljgnsgId.PropFrame.SetAngle(etabsSectionSpec_0.Name, string_1, etabsSectionSpec_0.T3, etabsSectionSpec_0.T2, etabsSectionSpec_0.Tf, etabsSectionSpec_0.Tw, -1, oJqJBVaY7XC, string.Empty));
			break;
		case EtabsSectionShape.ISection:
			UNaljIgXfnx(string_2, () => YqAljgnsgId.PropFrame.SetISection(etabsSectionSpec_0.Name, string_1, etabsSectionSpec_0.T3, etabsSectionSpec_0.T2, etabsSectionSpec_0.Tf, etabsSectionSpec_0.Tw, etabsSectionSpec_0.T2b, etabsSectionSpec_0.Tfb, -1, oJqJBVaY7XC, string.Empty));
			break;
		case EtabsSectionShape.Channel:
			UNaljIgXfnx(string_2, () => YqAljgnsgId.PropFrame.SetChannel(etabsSectionSpec_0.Name, string_1, etabsSectionSpec_0.T3, etabsSectionSpec_0.T2, etabsSectionSpec_0.Tf, etabsSectionSpec_0.Tw, -1, oJqJBVaY7XC, string.Empty));
			break;
		}
	}

	private void I2tljv0VF2b(TrussNodeData trussNodeData_0, out double double_0, out double double_1, out double double_2)
	{
		double num = trussNodeData_0.X / 1000.0;
		double num2 = trussNodeData_0.Y / 1000.0;
		if (vmhljaBQaL6.HasPickedPlacement && cIqljKSaRJm.UsePickedPlacement)
		{
			double num3 = Math.Cos(vmhljaBQaL6.PlacementRotationRad);
			double num4 = Math.Sin(vmhljaBQaL6.PlacementRotationRad);
			double_0 = vmhljaBQaL6.PlacementXFt * 0.3048 + num * num3;
			double_1 = vmhljaBQaL6.PlacementYFt * 0.3048 + num * num4;
			double_2 = vmhljaBQaL6.PlacementZFt * 0.3048 + num2;
		}
		else
		{
			double_0 = num;
			double_1 = 0.0;
			double_2 = num2;
		}
	}

	private void pQsljB7sGdh()
	{
		Dictionary<int, TrussNodeData> dictionary = vmhljaBQaL6.Nodes.ToDictionary((TrussNodeData n) => n.Id);
		foreach (TrussMemberData member in vmhljaBQaL6.Members)
		{
			if (!dictionary.TryGetValue(member.StartNodeId, out var value) || !dictionary.TryGetValue(member.EndNodeId, out var value2))
			{
				Warn($"Thanh M{member.Id}: không tìm thấy nút đầu/cuối — bỏ qua.");
				continue;
			}
			I2tljv0VF2b(value, out var double_, out var double_2, out var double_3);
			I2tljv0VF2b(value2, out var double_4, out var double_5, out var double_6);
			SteelProfile profile = member.Profile;
			object obj;
			if (profile == null)
			{
				obj = null;
			}
			else
			{
				obj = profile.Name;
				if (obj != null)
				{
					goto IL_05d3;
				}
			}
			obj = string.Empty;
			goto IL_05d3;
			IL_05d3:
			string key = (string)obj;
			if (!WXxlj4X5H8p.TryGetValue(key, out var value3))
			{
				value3 = GtvljFwtRjU;
			}
			string LwjJBsK3h5G = string.Empty;
			string userName = $"{cIqljKSaRJm.GroupName}_M{member.Id}";
			int value4;
			try
			{
				value4 = YqAljgnsgId.FrameObj.AddByCoord(double_, double_2, double_3, double_4, double_5, double_6, ref LwjJBsK3h5G, value3, userName);
			}
			catch (Exception ex)
			{
				Warn($"M{member.Id}: AddByCoord ném lỗi — {ex.Message}");
				Log($"[Frame] M{member.Id} EXCEPTION: {ex.Message}");
				continue;
			}
			Log($"[Frame] M{member.Id} {value.Key}->{value2.Key} sec={value3} ({double_:F3},{double_2:F3},{double_3:F3})-({double_4:F3},{double_5:F3},{double_6:F3}) ret={value4} name='{LwjJBsK3h5G}'");
			if (!string.IsNullOrEmpty(LwjJBsK3h5G))
			{
				string Point = string.Empty;
				string Point2 = string.Empty;
				int points = YqAljgnsgId.FrameObj.GetPoints(LwjJBsK3h5G, ref Point, ref Point2);
				Log($"[Frame] GetPoints '{LwjJBsK3h5G}' ret={points} p1='{Point}' p2='{Point2}'");
				if (points == 0 && !string.IsNullOrEmpty(Point) && !string.IsNullOrEmpty(Point2))
				{
					dMtljolZoLN[member.Id] = LwjJBsK3h5G;
					if (!string.IsNullOrEmpty(value.Key))
					{
						Pa4ljkrujfd[value.Key] = Point;
					}
					if (!string.IsNullOrEmpty(value2.Key))
					{
						Pa4ljkrujfd[value2.Key] = Point2;
					}
					BchljEcfJl7.FrameCount++;
					UNaljIgXfnx($"FrameObj.SetGroupAssign M{member.Id}", () => YqAljgnsgId.FrameObj.SetGroupAssign(LwjJBsK3h5G, cIqljKSaRJm.GroupName));
				}
				else
				{
					Warn($"M{member.Id}: frame '{LwjJBsK3h5G}' không thực sự tồn tại trong ETABS — bỏ qua.");
				}
			}
			else
			{
				Warn($"M{member.Id}: không lấy được tên frame — bỏ qua.");
			}
		}
		List<string> list = (from n in vmhljaBQaL6.Nodes
			where !string.IsNullOrEmpty(n.Key) && !Pa4ljkrujfd.ContainsKey(n.Key)
			select n.Key).ToList();
		if (list.Count > 0)
		{
			Warn("Nút cô lập (không thanh nào nối tới): " + string.Join(", ", list) + " — tải/gối tại đó bị bỏ qua.");
		}
	}

	private void mxOljGFIn53()
	{
		TrussLoadModel analysis = vmhljaBQaL6.Analysis;
		if (analysis == null || (!analysis.ReleaseWebEnds && !analysis.ReleaseChordEnds))
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (TrussMemberData member in vmhljaBQaL6.Members)
		{
			dictionary[member.StartNodeId] = ((!dictionary.ContainsKey(member.StartNodeId)) ? 1 : (dictionary[member.StartNodeId] + 1));
			dictionary[member.EndNodeId] = ((!dictionary.ContainsKey(member.EndNodeId)) ? 1 : (dictionary[member.EndNodeId] + 1));
		}
		foreach (TrussMemberData member2 in vmhljaBQaL6.Members)
		{
			if (!((member2.Type != TrussMemberType.VerticalWeb && member2.Type != TrussMemberType.DiagonalWeb) ? analysis.ReleaseChordEnds : analysis.ReleaseWebEnds) || !dMtljolZoLN.TryGetValue(member2.Id, out var value))
			{
				continue;
			}
			int num = (dictionary.ContainsKey(member2.StartNodeId) ? dictionary[member2.StartNodeId] : 0);
			int num2 = (dictionary.ContainsKey(member2.EndNodeId) ? dictionary[member2.EndNodeId] : 0);
			if (num < 2 || num2 < 2)
			{
				Warn($"M{member2.Id}: bỏ qua giải phóng mô men (nút bậc 1 — sẽ sinh cơ cấu).");
				continue;
			}
			bool[] II = (bool[])FZbljYNy4Df.Clone();
			bool[] JJ = (bool[])FZbljYNy4Df.Clone();
			double[] StartValue = new double[6];
			double[] EndValue = new double[6];
			int num3 = YqAljgnsgId.FrameObj.SetReleases(value, ref II, ref JJ, ref StartValue, ref EndValue);
			Log($"[Release] M{member2.Id} '{value}' II/JJ=M2,M3 ret={num3}");
			if (num3 == 0)
			{
				BchljEcfJl7.ReleaseCount++;
				cHJljAWaY5k[member2.Id] = new bool[2] { true, true };
				continue;
			}
			bool[] II2 = new bool[6];
			bool[] JJ2 = (bool[])FZbljYNy4Df.Clone();
			int num4 = YqAljgnsgId.FrameObj.SetReleases(value, ref II2, ref JJ2, ref StartValue, ref EndValue);
			Log($"[Release] M{member2.Id} thu lai chi tha dau J ret={num4}");
			if (num4 != 0)
			{
				Warn($"M{member2.Id}: SetReleases thất bại (ETABS từ chối vì bất định?).");
			}
			else
			{
				BchljEcfJl7.ReleaseCount++;
				cHJljAWaY5k[member2.Id] = new bool[2] { false, true };
			}
		}
	}

	private void KAMljhG7lXr()
	{
		TrussLoadModel analysis = vmhljaBQaL6.Analysis;
		if (analysis == null)
		{
			return;
		}
		if (IsRotatedPlacement)
		{
			double deg = vmhljaBQaL6.PlacementRotationRad * 180.0 / Math.PI;
			Warn($"Dàn đặt xoay {deg:F2}° — đã xoay trục địa phương từng nút để ràng buộc ngoài mặt phẳng vẫn đúng.");
			foreach (string TJJJBCjt2uM in Pa4ljkrujfd.Values.Distinct())
			{
				UNaljIgXfnx("PointObj.SetLocalAxes '" + TJJJBCjt2uM + "'", () => YqAljgnsgId.PointObj.SetLocalAxes(TJJJBCjt2uM, deg, 0.0, 0.0));
			}
		}
		Dictionary<string, TrussSupport> dictionary = analysis.Supports.Where((TrussSupport s) => !s.IsOrphan && !string.IsNullOrEmpty(s.NodeKey)).GroupBy((TrussSupport s) => s.NodeKey, StringComparer.Ordinal).ToDictionary((IGrouping<string, TrussSupport> g) => g.Key, (IGrouping<string, TrussSupport> g) => g.First(), StringComparer.Ordinal);
		HashSet<string> hashSet = J6AljwItYxJ();
		if (hashSet.Count > 0)
		{
			Warn($"{hashSet.Count} nút có MỌI thanh đều đã thả mô men → bậc xoay trong mặt phẳng (RY) " + "không còn độ cứng. Đã tự chặn RY tại các nút đó để ETABS không báo 'UNSTABLE OR ILL-CONDITIONED'. Muốn tránh triệt để: bỏ chọn 'giải phóng mô men 2 đầu thanh cánh'.");
		}
		foreach (KeyValuePair<string, string> item in Pa4ljkrujfd)
		{
			bool[] Value;
			if (dictionary.TryGetValue(item.Key, out var value))
			{
				if (value.Type == TrussSupportType.None && !analysis.ApplyPlanarRestraint && !hashSet.Contains(item.Key))
				{
					continue;
				}
				Value = value.ToEtabsRestraint();
			}
			else
			{
				if (!analysis.ApplyPlanarRestraint && !hashSet.Contains(item.Key))
				{
					continue;
				}
				Value = (bool[])TrussSupport.PlanarOnly.Clone();
			}
			if (hashSet.Contains(item.Key) && !Value[4])
			{
				Value[4] = true;
				Log("[Restraint] " + item.Key + ": chan them RY (moi thanh deu da tha mo men)");
			}
			int num = YqAljgnsgId.PointObj.SetRestraint(item.Value, ref Value);
			Log($"[Restraint] {item.Key} -> '{item.Value}' [{string.Join(",", Value.Select((bool b) => (!b) ? "0" : "1"))}] ret={num}");
			if (num != 0)
			{
				Warn("SetRestraint thất bại tại nút " + item.Key + ".");
			}
			else
			{
				BchljEcfJl7.RestraintCount++;
			}
		}
	}

	private HashSet<string> J6AljwItYxJ()
	{
		Dictionary<int, TrussNodeData> dictionary = vmhljaBQaL6.Nodes.ToDictionary((TrussNodeData n) => n.Id);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (TrussMemberData member in vmhljaBQaL6.Members)
		{
			if (dMtljolZoLN.ContainsKey(member.Id))
			{
				cHJljAWaY5k.TryGetValue(member.Id, out var value);
				bool num = value != null && value[0];
				bool flag = value != null && value[1];
				if (!num && dictionary.TryGetValue(member.StartNodeId, out var value2) && !string.IsNullOrEmpty(value2.Key))
				{
					hashSet.Add(value2.Key);
				}
				if (!flag && dictionary.TryGetValue(member.EndNodeId, out var value3) && !string.IsNullOrEmpty(value3.Key))
				{
					hashSet.Add(value3.Key);
				}
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (string key in Pa4ljkrujfd.Keys)
		{
			if (!hashSet.Contains(key))
			{
				hashSet2.Add(key);
			}
		}
		Log($"[Restraint] Nut mat do cung xoay RY: {hashSet2.Count}/{Pa4ljkrujfd.Count}" + ((hashSet2.Count <= 0) ? string.Empty : (" -> [" + string.Join(", ", hashSet2) + "]")));
		return hashSet2;
	}

	private void N7MljQnvZFR()
	{
		TrussLoadModel analysis = vmhljaBQaL6.Analysis;
		if (analysis == null)
		{
			return;
		}
		foreach (TrussLoadPattern pattern in analysis.Patterns)
		{
			if (!string.IsNullOrWhiteSpace(pattern.Name))
			{
				double num = ((!analysis.IncludeSelfWeight || pattern.SelfWeightMultiplier <= 0.0) ? 0.0 : pattern.SelfWeightMultiplier);
				int num2 = YqAljgnsgId.LoadPatterns.Add(pattern.Name, hSglj6soghX(pattern.Kind), num);
				Log($"[Pattern] Add '{pattern.Name}' type={pattern.Kind} sw={num} ret={num2}");
				if (num2 != 0)
				{
					Warn("Trường hợp tải '" + pattern.Name + "' có thể đã tồn tại trong mô hình — tải vẫn được gán vào nó.");
				}
				else
				{
					BchljEcfJl7.PatternCount++;
				}
			}
		}
	}

	private static eLoadPatternType hSglj6soghX(TrussLoadPatternKind trussLoadPatternKind_0)
	{
		return trussLoadPatternKind_0 switch
		{
			TrussLoadPatternKind.Snow => eLoadPatternType.Snow, 
			TrussLoadPatternKind.Dead => eLoadPatternType.Dead, 
			TrussLoadPatternKind.SuperDead => eLoadPatternType.SuperDead, 
			TrussLoadPatternKind.Live => eLoadPatternType.Live, 
			TrussLoadPatternKind.RoofLive => eLoadPatternType.Rooflive, 
			TrussLoadPatternKind.Wind => eLoadPatternType.Wind, 
			_ => eLoadPatternType.Other, 
		};
	}

	private void Ay5ljrkIUUf()
	{
		TrussLoadModel analysis = vmhljaBQaL6.Analysis;
		if (analysis == null)
		{
			return;
		}
		foreach (TrussNodalLoad nodalLoad in analysis.NodalLoads)
		{
			if (nodalLoad.IsOrphan || !nodalLoad.HasValue)
			{
				continue;
			}
			if (string.IsNullOrEmpty(nodalLoad.NodeKey) || !Pa4ljkrujfd.TryGetValue(nodalLoad.NodeKey, out var value))
			{
				Warn("Tải nút " + nodalLoad.NodeKey + ": không có điểm tương ứng trong ETABS — BỎ QUA.");
				continue;
			}
			double[] Value = new double[6] { nodalLoad.Fx, 0.0, nodalLoad.Fz, 0.0, nodalLoad.My, 0.0 };
			int num = YqAljgnsgId.PointObj.SetLoadForce(value, nodalLoad.PatternName, ref Value, Replace: true);
			Log($"[NodalLoad] {nodalLoad.NodeKey}->'{value}' pat={nodalLoad.PatternName} F=({Value[0]:F3},{Value[1]:F3},{Value[2]:F3}) M2={Value[4]:F3} ret={num}");
			if (num == 0)
			{
				BchljEcfJl7.NodalLoadCount++;
				continue;
			}
			Warn($"Gán tải nút {nodalLoad.NodeKey} thất bại (ret={num}).");
		}
	}

	private void jLgljXdWEaf()
	{
		TrussLoadModel analysis = vmhljaBQaL6.Analysis;
		if (analysis == null)
		{
			return;
		}
		Dictionary<int, TrussNodeData> X73JBeMhJOh = vmhljaBQaL6.Nodes.ToDictionary((TrussNodeData n) => n.Id);
		foreach (TrussMemberLoad bt3JBMdtlfQ in analysis.MemberLoads)
		{
			if (bt3JBMdtlfQ.IsOrphan || !bt3JBMdtlfQ.HasValue)
			{
				continue;
			}
			TrussMemberData trussMemberData = vmhljaBQaL6.Members.FirstOrDefault((TrussMemberData x) => TrussMemberKeyHelper.vlLlZOC6tlF(x, X73JBeMhJOh) == bt3JBMdtlfQ.MemberKey);
			if (trussMemberData == null || !dMtljolZoLN.TryGetValue(trussMemberData.Id, out var value))
			{
				Warn("Tải phân bố trên thanh " + bt3JBMdtlfQ.MemberKey + ": không có frame tương ứng — BỎ QUA.");
				continue;
			}
			int dir = (int)bt3JBMdtlfQ.Dir;
			double num = Math.Abs(bt3JBMdtlfQ.W1);
			double num2 = Math.Abs(bt3JBMdtlfQ.W2);
			if (bt3JBMdtlfQ.Dir == TrussMemberLoadDir.GlobalZ)
			{
				num = 0.0 - num;
				num2 = 0.0 - num2;
			}
			int num3 = YqAljgnsgId.FrameObj.SetLoadDistributed(value, bt3JBMdtlfQ.PatternName, 1, dir, 0.0, 1.0, num, num2);
			Log($"[MemberLoad] {bt3JBMdtlfQ.MemberKey}->'{value}' pat={bt3JBMdtlfQ.PatternName} dir={dir} w=({num:F3},{num2:F3}) ret={num3}");
			if (num3 != 0)
			{
				Warn($"Gán tải phân bố cho {bt3JBMdtlfQ.MemberKey} thất bại (ret={num3}).");
			}
			else
			{
				BchljEcfJl7.MemberLoadCount++;
			}
		}
	}

	private void bb4lj0Y69bX()
	{
		TrussLoadModel analysis = vmhljaBQaL6.Analysis;
		if (analysis == null)
		{
			return;
		}
		string text = (cIqljKSaRJm.CreateNewModel ? string.Empty : (cIqljKSaRJm.GroupName + "_"));
		foreach (TrussLoadCombo combo in analysis.Combos)
		{
			if (string.IsNullOrWhiteSpace(combo.Name))
			{
				continue;
			}
			string text2 = text + combo.Name;
			int num = YqAljgnsgId.RespCombo.Add(text2, combo.EtabsType);
			Log($"[Combo] Add '{text2}' type={combo.EtabsType} ret={num}");
			eCNameType eCNameType2 = ((combo.EtabsType == 1) ? eCNameType.LoadCombo : eCNameType.LoadCase);
			foreach (TrussLoadComboTerm term in combo.Terms)
			{
				string text3 = ((combo.EtabsType != 1) ? term.PatternName : (text + term.PatternName));
				eCNameType CNameType = eCNameType2;
				int value = YqAljgnsgId.RespCombo.SetCaseList(text2, ref CNameType, text3, term.Factor);
				Log($"[Combo]   {text2} += {term.Factor} * {text3} ret={value}");
			}
			if (num == 0)
			{
				BchljEcfJl7.ComboCount++;
			}
		}
	}

	private void b28lj2Es6Dh()
	{
		int num = YqAljgnsgId.FrameObj.Count("Frame");
		int value = YqAljgnsgId.PointObj.Count();
		int NumberNames = 0;
		string[] MyName = null;
		YqAljgnsgId.PropFrame.GetNameList(ref NumberNames, ref MyName);
		int NumberNames2 = 0;
		string[] MyName2 = null;
		YqAljgnsgId.LoadPatterns.GetNameList(ref NumberNames2, ref MyName2);
		BchljEcfJl7.FrameCountAfter = num;
		int num2 = num - BchljEcfJl7.FrameCountBefore;
		Log($"[VERIFY] Frame truoc={BchljEcfJl7.FrameCountBefore} sau={num} (tao moi={num2}), mong doi={vmhljaBQaL6.Members.Count}");
		Log($"[VERIFY] Point={value}, FrameSections={NumberNames}, Patterns={NumberNames2}");
		Log("[VERIFY] Sections trong ETABS: [" + string.Join(", ", MyName ?? new string[0]) + "]");
		Log("[VERIFY] Patterns trong ETABS: [" + string.Join(", ", MyName2 ?? new string[0]) + "]");
		if (num2 != vmhljaBQaL6.Members.Count)
		{
			Warn($"SỐ THANH KHÔNG KHỚP: tạo {num2}/{vmhljaBQaL6.Members.Count}. Xem log để biết thanh nào bị bỏ.");
		}
		HashSet<string> hashSet = new HashSet<string>(MyName ?? new string[0], StringComparer.OrdinalIgnoreCase);
		foreach (string item in WXxlj4X5H8p.Values.Distinct())
		{
			if (!hashSet.Contains(item))
			{
				Warn("Tiết diện '" + item + "' KHÔNG tồn tại trong ETABS dù lệnh tạo trả về 0.");
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(MyName2 ?? new string[0], StringComparer.OrdinalIgnoreCase);
		IEnumerable<TrussLoadPattern> enumerable = vmhljaBQaL6.Analysis?.Patterns;
		foreach (TrussLoadPattern item2 in enumerable ?? Enumerable.Empty<TrussLoadPattern>())
		{
			if (!string.IsNullOrWhiteSpace(item2.Name) && !hashSet2.Contains(item2.Name))
			{
				Warn("Trường hợp tải '" + item2.Name + "' KHÔNG tồn tại trong ETABS.");
			}
		}
	}

	private string wEXljfsWL9e()
	{
		List<string> list = new List<string>
		{
			BchljEcfJl7.Success ? "Xuất ETABS xong." : "Xuất ETABS KHÔNG tạo được thanh nào.",
			$"Thanh: {BchljEcfJl7.FrameCount}/{vmhljaBQaL6.Members.Count}  |  Tiết diện: {BchljEcfJl7.SectionCount}  |  Gối: {BchljEcfJl7.RestraintCount}",
			$"Giải phóng: {BchljEcfJl7.ReleaseCount}  |  TH tải: {BchljEcfJl7.PatternCount}  |  Tải nút: {BchljEcfJl7.NodalLoadCount}  |  Tải thanh: {BchljEcfJl7.MemberLoadCount}  |  Tổ hợp: {BchljEcfJl7.ComboCount}"
		};
		if (BchljEcfJl7.Warnings.Count > 0)
		{
			list.Add($"⚠ {BchljEcfJl7.Warnings.Count} cảnh báo — mở log để xem.");
		}
		return string.Join("\n", list);
	}

	private int UNaljIgXfnx(string string_1, Func<int> func_0)
	{
		int num;
		try
		{
			num = func_0();
		}
		catch (Exception ex)
		{
			Log("[OAPI] " + string_1 + " EXCEPTION: " + ex.Message);
			Warn(string_1 + ": " + ex.Message);
			return -999;
		}
		Log($"[OAPI] {string_1} ret={num}");
		if (num != 0)
		{
			Warn($"{string_1} trả về ret={num}");
		}
		return num;
	}

	private void Warn(string w)
	{
		BchljEcfJl7?.Warnings.Add(w);
		Log("[WARN] " + w);
	}

	private static void Log(string msg)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(LogFilePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.AppendAllText(LogFilePath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void qHWljyPL1C2()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(LogFilePath);
			if (fileInfo.Exists && fileInfo.Length >= 2097152L)
			{
				string text = LogFilePath + ".1";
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

	static EtabsTrussExporter()
	{
		FZbljYNy4Df = new bool[6] { false, false, false, false, true, true };
	}

	[CompilerGenerated]
	private int diqljSZxKyG()
	{
		return YqAljgnsgId.GroupDef.SetGroup(cIqljKSaRJm.GroupName);
	}

	[CompilerGenerated]
	private int JbEljWIHuVv()
	{
		return YqAljgnsgId.View.RefreshView(0, Zoom: false);
	}

	[CompilerGenerated]
	private int tDflj8iFSne()
	{
		return B4Fljq88kwc.ApplicationStart();
	}

	[CompilerGenerated]
	private int mnDlj5MwnAf()
	{
		return YqAljgnsgId.InitializeNewModel(eUnits.kN_m_C);
	}

	[CompilerGenerated]
	private int TBmljuV2R9y()
	{
		return YqAljgnsgId.File.NewBlank();
	}

	[CompilerGenerated]
	private int mf2lj1mwVG4()
	{
		return YqAljgnsgId.SetModelIsLocked(Lockit: false);
	}

	[CompilerGenerated]
	private int i07lj7UoBtj()
	{
		return YqAljgnsgId.SetPresentUnits(eUnits.kN_m_C);
	}

	[CompilerGenerated]
	private bool PhpljOCxLOi(TrussNodeData trussNodeData_0)
	{
		if (string.IsNullOrEmpty(trussNodeData_0.Key))
		{
			return false;
		}
		return !Pa4ljkrujfd.ContainsKey(trussNodeData_0.Key);
	}

	internal static bool Xcf2WOQBsN8FCgv2Y633()
	{
		return j7KZDEQBn4r8yRqG1gZY == null;
	}
}
