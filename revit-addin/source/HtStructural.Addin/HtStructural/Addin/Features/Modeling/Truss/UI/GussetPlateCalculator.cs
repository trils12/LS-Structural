using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class GussetPlateCalculator
{
	private class TmO1fBJbs3nUvS1kcmpj
	{
		public readonly List<int> q0mJbUthJnO = new List<int>();

		public Vector Axis;

		public Vector Normal;

		public double Fe9JbL5Xp7J;

		public double q5YJbCVkHvK;

		public double Qo4Jbi1ROZk;

		public GussetChordAttachment khGJbeWUFKw;

		private static object hohseG2pKRdLDdts977G;

		public int MemberId
		{
			get
			{
				if (q0mJbUthJnO.Count > 0)
				{
					return q0mJbUthJnO[0];
				}
				return 0;
			}
		}

		public Point Origin
		{
			get
			{
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				return new Point(Normal.X * q5YJbCVkHvK, Normal.Y * q5YJbCVkHvK);
			}
		}

		public double qGPJbHLabST(Point point_0)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			double x = point_0.X;
			Point origin = Origin;
			double num = (x - origin.X) * Normal.X;
			double y = point_0.Y;
			origin = Origin;
			return num + (y - origin.Y) * Normal.Y;
		}

		internal static bool qWcuOB2pETZPm85xu7lm()
		{
			return hohseG2pKRdLDdts977G == null;
		}
	}

	private class oVVj7kJblCdoQRYojgop
	{
		public TrussMemberData Member;

		public Vector U;

		public double Depth;

		public double Width;

		public double Co7JbM6vU9L;

		public bool sciJb9edgQg;

		public string Category = string.Empty;

		public double FlangeThickness;

		public double SrZJbxkLFTt;

		internal static object EtaNWD2poi3SyfCUtuct;

		internal static bool xyLR5B2pkiUdyhhcdYOt()
		{
			return EtaNWD2poi3SyfCUtuct == null;
		}
	}

	internal static object ygA687QvCqguegI6F7lG;

	public GussetJointConfig Aj8lM34q14O(TrussNodeData trussNodeData_0, List<TrussMemberData> list_0, List<TrussNodeData> list_1, GussetJointConfig gussetJointConfig_0)
	{
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		GussetJointConfig gussetJointConfig = gussetJointConfig_0 ?? new GussetJointConfig();
		if (trussNodeData_0 == null || list_0 == null || list_1 == null)
		{
			return gussetJointConfig;
		}
		gussetJointConfig.NodeId = trussNodeData_0.Id;
		gussetJointConfig.NodeX = trussNodeData_0.X;
		gussetJointConfig.NodeY = trussNodeData_0.Y;
		gussetJointConfig.MemberConnections.Clear();
		gussetJointConfig.PolygonPoints = new List<Point>();
		Dictionary<int, TrussNodeData> dictionary_ = jSclMPtdCpr(list_1);
		List<oVVj7kJblCdoQRYojgop> list = N4qlMRyuqFa(trussNodeData_0, list_0, dictionary_);
		List<oVVj7kJblCdoQRYojgop> list_2 = list.Where((oVVj7kJblCdoQRYojgop v) => v.sciJb9edgQg).ToList();
		List<oVVj7kJblCdoQRYojgop> list2 = list.Where((oVVj7kJblCdoQRYojgop v) => !v.sciJb9edgQg).ToList();
		gussetJointConfig.NodeType = s06lMQHGBTw(trussNodeData_0, list_2, list2);
		double num = ((gussetJointConfig.MemberClearanceGap < 0.0) ? 40.0 : gussetJointConfig.MemberClearanceGap);
		double num2 = ((gussetJointConfig.EdgeClearanceGap < 0.0) ? 20.0 : gussetJointConfig.EdgeClearanceGap);
		double num3 = ((gussetJointConfig.DefaultLapLength <= 0.0) ? 150.0 : gussetJointConfig.DefaultLapLength);
		double num4 = ((gussetJointConfig.PlateThickness <= 0.0) ? 10.0 : gussetJointConfig.PlateThickness);
		double num5 = Math.Max(60.0, 4.0 * num4);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
		handler.AppendLiteral("=== DIEN GIAI HINH HOC & DIEU KIEN LIEN KET HAN NUT J");
		handler.AppendFormatted(trussNodeData_0.Id);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(gussetJointConfig.NodeType.ToUpper());
		handler.AppendLiteral(") ===");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("1. THONG SO CAU TAO:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
		handler.AppendLiteral("   Be day ban ma t_p = ");
		handler.AppendFormatted(num4, "F0");
		handler.AppendLiteral(" mm | Khe ho dau thanh bung cach mat trong canh a = ");
		handler.AppendFormatted(num, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(73, 2, stringBuilder2);
		handler.AppendLiteral("   Mep tu do ban ma cach mep thanh bung = ");
		handler.AppendFormatted(num2, "F0");
		handler.AppendLiteral(" mm | Chieu dai phu L_lap = ");
		handler.AppendFormatted(num3, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(103, 2, stringBuilder2);
		handler.AppendLiteral("   Nho mep ngoai lung thep goc (cho dat duong han, Hinh 5.9): canh tren c_t = ");
		handler.AppendFormatted(gussetJointConfig.EdgeProtrusionTopChord, "F0");
		handler.AppendLiteral(" mm | canh duoi c_d = ");
		handler.AppendFormatted(gussetJointConfig.EdgeProtrusionBottomChord, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 1, stringBuilder2);
		handler.AppendLiteral("   Chieu dai duong han toi thieu L_w,min = max(60; 4*t_p) = ");
		handler.AppendFormatted(num5, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
		handler.AppendLiteral("   Che do tao hinh: ");
		handler.AppendFormatted(gussetJointConfig.LayoutMode);
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine();
		if (list2.Count != 0)
		{
			List<TmO1fBJbs3nUvS1kcmpj> list3 = QTNlMBruUX5(list_2, list2, gussetJointConfig.ChordAttachment, gussetJointConfig.EdgeProtrusionTopChord, gussetJointConfig.EdgeProtrusionBottomChord);
			if (list3.Count > 0)
			{
				stringBuilder.AppendLine("   Kieu lien ket ban ma - thanh canh:");
				foreach (TmO1fBJbs3nUvS1kcmpj item in list3)
				{
					string value;
					if (item.khGJbeWUFKw != GussetChordAttachment.ThroughSlot)
					{
						value = ((!(item.q5YJbCVkHvK < 0.0)) ? $"bien ban ma cach truc canh +{item.q5YJbCVkHvK:F0} mm (nam mot phia, han ap mat canh)" : $"bien ban ma cach truc canh {item.q5YJbCVkHvK:F0} mm (op bung, bi 2 ban canh chan nen khong nho ra duoc)");
					}
					else
					{
						double num6 = Math.Abs(item.q5YJbCVkHvK) - item.Fe9JbL5Xp7J;
						string value2 = ((num6 < 8.0) ? "!! QUA NHO - khong con dai de dat duong han mep, tang c len >= 8 mm" : "DU dai dat duong han ban ma - thep goc");
						value = $"ban ma xuyen khe, phu het canh H={item.Fe9JbL5Xp7J * 2.0:F0} mm va NHO ra ngoai lung thep goc c = {num6:F0} mm ---> {value2}";
					}
					string value3 = string.Join("+", item.q0mJbUthJnO.Select((int i) => "M" + i));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(11, 3, stringBuilder2);
					handler.AppendLiteral("     ");
					handler.AppendFormatted(value3);
					handler.AppendLiteral(": ");
					handler.AppendFormatted(NGGlMb7o5bT(item.khGJbeWUFKw));
					handler.AppendLiteral(" -> ");
					handler.AppendFormatted(value);
					stringBuilder9.AppendLine(ref handler);
				}
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine("2. KHOANG LUI DAU THANH VA VUNG PHU LEN BAN MA:");
			List<Point> list4 = new List<Point>();
			foreach (oVVj7kJblCdoQRYojgop HFGJbRe3VeH in list)
			{
				double num7 = HFGJbRe3VeH.Depth / 2.0;
				Vector val = new Vector(0.0 - HFGJbRe3VeH.U.Y, HFGJbRe3VeH.U.X);
				double num8 = ((!HFGJbRe3VeH.sciJb9edgQg) ? M7jlMGSWc70(HFGJbRe3VeH.U, HFGJbRe3VeH.Depth, list3, num) : 0.0);
				double num9 = ((!HFGJbRe3VeH.sciJb9edgQg) ? (num8 + num3) : Math.Max(num3, num5));
				Point startPoint = new Point(HFGJbRe3VeH.U.X * num8, HFGJbRe3VeH.U.Y * num8);
				Point endPoint = new Point(HFGJbRe3VeH.U.X * num9, HFGJbRe3VeH.U.Y * num9);
				GussetMemberInfo gussetMemberInfo = new GussetMemberInfo
				{
					MemberId = HFGJbRe3VeH.Member.Id,
					MemberType = HFGJbRe3VeH.Member.Type
				};
				SteelProfile profile = HFGJbRe3VeH.Member.Profile;
				object obj;
				if (profile != null)
				{
					obj = profile.Name;
					if (obj != null)
					{
						goto IL_04e1;
					}
				}
				else
				{
					obj = null;
				}
				obj = $"M{HFGJbRe3VeH.Member.Id}";
				goto IL_04e1;
				IL_0509:
				object obj2;
				gussetMemberInfo.ProfileCategory = (string)obj2;
				gussetMemberInfo.ProfileHeight = HFGJbRe3VeH.Depth;
				gussetMemberInfo.ProfileWidth = HFGJbRe3VeH.Width;
				gussetMemberInfo.AngleDeg = HFGJbRe3VeH.Co7JbM6vU9L;
				gussetMemberInfo.LapLengthMm = num3;
				gussetMemberInfo.SetbackMm = num8;
				gussetMemberInfo.StartPoint = startPoint;
				gussetMemberInfo.EndPoint = endPoint;
				gussetMemberInfo.CornerPoints = new List<Point>
				{
					new Point(startPoint.X + val.X * num7, startPoint.Y + val.Y * num7),
					new Point(endPoint.X + val.X * num7, endPoint.Y + val.Y * num7),
					new Point(endPoint.X - val.X * num7, endPoint.Y - val.Y * num7),
					new Point(startPoint.X - val.X * num7, startPoint.Y - val.Y * num7)
				};
				GussetMemberInfo gussetMemberInfo2 = gussetMemberInfo;
				gussetJointConfig.MemberConnections.Add(gussetMemberInfo2);
				if (!HFGJbRe3VeH.sciJb9edgQg)
				{
					double num10 = num7 + num2;
					list4.Add(new Point(endPoint.X + val.X * num10, endPoint.Y + val.Y * num10));
					list4.Add(new Point(endPoint.X - val.X * num10, endPoint.Y - val.Y * num10));
					list4.Add(new Point(startPoint.X + val.X * num10, startPoint.Y + val.Y * num10));
					list4.Add(new Point(startPoint.X - val.X * num10, startPoint.Y - val.Y * num10));
					string value4 = ((num3 < num5) ? "!! CAN TANG L_LAP" : "DU CHIEU DAI HAN");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 5, stringBuilder2);
					handler.AppendLiteral("   - Thanh bung M");
					handler.AppendFormatted(HFGJbRe3VeH.Member.Id);
					handler.AppendLiteral(" [");
					handler.AppendFormatted(HFGJbRe3VeH.Member.Type);
					handler.AppendLiteral("] ");
					handler.AppendFormatted(gussetMemberInfo2.ProfileName);
					handler.AppendLiteral(" (H=");
					handler.AppendFormatted(HFGJbRe3VeH.Depth, "F0");
					handler.AppendLiteral(", B=");
					handler.AppendFormatted(HFGJbRe3VeH.Width, "F0");
					handler.AppendLiteral("):");
					stringBuilder10.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(101, 3, stringBuilder2);
					handler.AppendLiteral("     Goc nghieng = ");
					handler.AppendFormatted(HFGJbRe3VeH.Co7JbM6vU9L, "F1");
					handler.AppendLiteral("° | Lui dau thanh khoi tam nut = ");
					handler.AppendFormatted(num8, "F0");
					handler.AppendLiteral(" mm (dam bao khe ho a=");
					handler.AppendFormatted(num, "F0");
					handler.AppendLiteral(" mm tinh tu mat trong canh)");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(62, 7, stringBuilder2);
					handler.AppendLiteral("     P_dau=(");
					handler.AppendFormatted(startPoint.X, "F0");
					handler.AppendLiteral(", ");
					handler.AppendFormatted(startPoint.Y, "F0");
					handler.AppendLiteral(") -> P_cuoi=(");
					handler.AppendFormatted(endPoint.X, "F0");
					handler.AppendLiteral(", ");
					handler.AppendFormatted(endPoint.Y, "F0");
					handler.AppendLiteral(") | L_lap=");
					handler.AppendFormatted(num3, "F0");
					handler.AppendLiteral(" mm / L_w,min=");
					handler.AppendFormatted(num5, "F0");
					handler.AppendLiteral(" mm ---> ");
					handler.AppendFormatted(value4);
					stringBuilder12.AppendLine(ref handler);
				}
				else
				{
					TmO1fBJbs3nUvS1kcmpj tmO1fBJbs3nUvS1kcmpj = list3.FirstOrDefault((TmO1fBJbs3nUvS1kcmpj f) => f.q0mJbUthJnO.Contains(HFGJbRe3VeH.Member.Id)) ?? list3.FirstOrDefault();
					if (tmO1fBJbs3nUvS1kcmpj != null)
					{
						gussetMemberInfo2.ResolvedAttachment = tmO1fBJbs3nUvS1kcmpj.khGJbeWUFKw;
					}
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(73, 5, stringBuilder2);
					handler.AppendLiteral("   - Thanh canh M");
					handler.AppendFormatted(HFGJbRe3VeH.Member.Id);
					handler.AppendLiteral(" [");
					handler.AppendFormatted(HFGJbRe3VeH.Member.Type);
					handler.AppendLiteral("] ");
					handler.AppendFormatted(gussetMemberInfo2.ProfileName);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(HFGJbRe3VeH.Category);
					handler.AppendLiteral(", H=");
					handler.AppendFormatted(HFGJbRe3VeH.Depth, "F0");
					handler.AppendLiteral("): CHAY LIEN TUC qua nut, khong cat (lui = 0).");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder2);
					handler.AppendLiteral("     Goc nghieng = ");
					handler.AppendFormatted(HFGJbRe3VeH.Co7JbM6vU9L, "F1");
					handler.AppendLiteral("° | Lien ket: ");
					handler.AppendFormatted(NGGlMb7o5bT(gussetMemberInfo2.ResolvedAttachment));
					handler.AppendLiteral(".");
					stringBuilder14.AppendLine(ref handler);
				}
				continue;
				IL_04e1:
				gussetMemberInfo.ProfileName = (string)obj;
				SteelProfile profile2 = HFGJbRe3VeH.Member.Profile;
				if (profile2 != null)
				{
					obj2 = profile2.Category;
					if (obj2 != null)
					{
						goto IL_0509;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "ANGLE";
				goto IL_0509;
			}
			List<Point> list_3 = new List<Point>(list4);
			foreach (TmO1fBJbs3nUvS1kcmpj item2 in list3)
			{
				list4.AddRange(OyXlMhcrc1l(list_3, item2, num2));
			}
			List<Point> list_4 = z8mlMyYEfwM(list4);
			foreach (TmO1fBJbs3nUvS1kcmpj item3 in list3)
			{
				list_4 = CaFlM0iIylo(list_4, item3);
			}
			list_4 = tbTlM2ZQbkV(list_4);
			if (BIXlMrpO9g1(gussetJointConfig.LayoutMode) && list_4.Count >= 3)
			{
				list_4 = w7wlMXDYuI0(list_4, list3, list2);
			}
			gussetJointConfig.PolygonPoints = list_4;
			foreach (TmO1fBJbs3nUvS1kcmpj item4 in list3)
			{
				double weldContactLengthMm = UI5lMwi8rcJ(list_4, item4);
				foreach (int i8pJbDf7wy3 in item4.q0mJbUthJnO)
				{
					foreach (GussetMemberInfo item5 in gussetJointConfig.MemberConnections.Where((GussetMemberInfo x) => x.MemberId == i8pJbDf7wy3))
					{
						item5.WeldContactLengthMm = weldContactLengthMm;
					}
				}
			}
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(55, 1, stringBuilder2);
			handler.AppendLiteral("3. TOA DO DINH DA GIAC BAN MA (local so voi tam nut J");
			handler.AppendFormatted(trussNodeData_0.Id);
			handler.AppendLiteral("):");
			stringBuilder15.AppendLine(ref handler);
			if (list_4.Count != 0)
			{
				stringBuilder.AppendLine("   " + string.Join("  ->  ", list_4.Select((Point p, int i) => $"Dinh {i + 1} = ({p.X:F0}, {p.Y:F0}) mm")));
			}
			else
			{
				stringBuilder.AppendLine("   (Khong dung duoc da giac hop le - kiem tra lai khe ho a va L_lap)");
			}
			QOylM6dgC7Q(gussetJointConfig, list_4);
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
			handler.AppendLiteral("4. KICH THUOC VA KHOI LUONG BAN MA NUT J");
			handler.AppendFormatted(trussNodeData_0.Id);
			handler.AppendLiteral(":");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
			handler.AppendLiteral("   Kich thuoc bao: B_p = ");
			handler.AppendFormatted(gussetJointConfig.CalculatedPlateWidth, "F0");
			handler.AppendLiteral(" mm x H_p = ");
			handler.AppendFormatted(gussetJointConfig.CalculatedPlateHeight, "F0");
			handler.AppendLiteral(" mm");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
			handler.AppendLiteral("   Dien tich da giac: A_p = ");
			handler.AppendFormatted(gussetJointConfig.CalculatedPlateAreaCm2, "F1");
			handler.AppendLiteral(" cm2");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 3, stringBuilder2);
			handler.AppendLiteral("   The tich: V_p = A_p * t_p = ");
			handler.AppendFormatted(gussetJointConfig.CalculatedPlateAreaCm2, "F1");
			handler.AppendLiteral(" * ");
			handler.AppendFormatted(num4 / 10.0, "F2");
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(gussetJointConfig.CalculatedPlateAreaCm2 * (num4 / 10.0), "F1");
			handler.AppendLiteral(" cm3");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
			handler.AppendLiteral("   Khoi luong: W_p = V_p * 7.85 kg/dm3 / 1000 = ");
			handler.AppendFormatted(gussetJointConfig.CalculatedPlateWeightKg, "F2");
			handler.AppendLiteral(" kg");
			stringBuilder20.AppendLine(ref handler);
			List<GussetMemberInfo> list5 = gussetJointConfig.MemberConnections.Where((GussetMemberInfo x) => x.WeldContactLengthMm > 0.0).ToList();
			if (list5.Count > 0)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("5. KIEM TRA CHIEU DAI LIEN KET BAN MA - THANH CANH:");
				foreach (GussetMemberInfo item6 in list5)
				{
					string value5 = ((item6.WeldContactLengthMm < num5) ? "!! KHONG DAT" : "DAT");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder21 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(13, 3, stringBuilder2);
					handler.AppendLiteral("   - M");
					handler.AppendFormatted(item6.MemberId);
					handler.AppendLiteral(" [");
					handler.AppendFormatted(item6.MemberType);
					handler.AppendLiteral("] (");
					handler.AppendFormatted(NGGlMb7o5bT(item6.ResolvedAttachment));
					handler.AppendLiteral("):");
					stringBuilder21.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder22 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 3, stringBuilder2);
					handler.AppendLiteral("     L_lienket = ");
					handler.AppendFormatted(item6.WeldContactLengthMm, "F0");
					handler.AppendLiteral(" mm / L_w,min = ");
					handler.AppendFormatted(num5, "F0");
					handler.AppendLiteral(" mm ---> ");
					handler.AppendFormatted(value5);
					stringBuilder22.AppendLine(ref handler);
				}
			}
			List<oVVj7kJblCdoQRYojgop> list6 = (from v in list
				where v.SrZJbxkLFTt > 0.0
				group v by v.Member.Id into g
				select g.First()).ToList();
			if (list6.Count > 0)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("6. KIEM TRA BE DAY BAN MA VOI KHE HO TIET DIEN GHEP DOI (2L):");
				foreach (oVVj7kJblCdoQRYojgop item7 in list6)
				{
					string value6 = ((Math.Abs(item7.SrZJbxkLFTt - num4) >= 0.6) ? $"!! LECH {num4 - item7.SrZJbxkLFTt:+0.#;-0.#} mm - sua t_p thanh {item7.SrZJbxkLFTt:F0} mm hoac chon tiet dien khe ho {num4:F0} mm" : "KHOP");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(41, 5, stringBuilder2);
					handler.AppendLiteral("   - M");
					handler.AppendFormatted(item7.Member.Id);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(item7.Member.Profile?.Name);
					handler.AppendLiteral(": khe ho h = ");
					handler.AppendFormatted(item7.SrZJbxkLFTt, "F0");
					handler.AppendLiteral(" mm / t_p = ");
					handler.AppendFormatted(num4, "F0");
					handler.AppendLiteral(" mm ---> ");
					handler.AppendFormatted(value6);
					stringBuilder23.AppendLine(ref handler);
				}
			}
			gussetJointConfig.GeometryStepsText = stringBuilder.ToString();
			return gussetJointConfig;
		}
		stringBuilder.AppendLine("2. KET LUAN: Nut khong co thanh bung quy tu (chi noi cac doan thanh canh thang hang).");
		stringBuilder.AppendLine("   => KHONG dung ban ma tai nut nay (thanh canh lien tuc / noi bang ban noi rieng).");
		gussetJointConfig.CalculatedPlateWidth = 0.0;
		gussetJointConfig.CalculatedPlateHeight = 0.0;
		gussetJointConfig.CalculatedPlateAreaCm2 = 0.0;
		gussetJointConfig.CalculatedPlateWeightKg = 0.0;
		gussetJointConfig.GeometryStepsText = stringBuilder.ToString();
		return gussetJointConfig;
	}

	public static double jhGlMZy5FUO(TrussMemberData trussMemberData_0, TrussNodeData trussNodeData_0, List<TrussMemberData> list_0, List<TrussNodeData> list_1, double double_0)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (trussMemberData_0 == null || trussNodeData_0 == null || list_0 == null || list_1 == null)
		{
			return 0.0;
		}
		if (trussMemberData_0.Type == TrussMemberType.TopChord || trussMemberData_0.Type == TrussMemberType.BottomChord)
		{
			return 0.0;
		}
		Dictionary<int, TrussNodeData> dictionary_ = jSclMPtdCpr(list_1);
		List<oVVj7kJblCdoQRYojgop> source = N4qlMRyuqFa(trussNodeData_0, list_0, dictionary_);
		oVVj7kJblCdoQRYojgop oVVj7kJblCdoQRYojgop2 = source.FirstOrDefault((oVVj7kJblCdoQRYojgop v) => v.Member.Id == trussMemberData_0.Id);
		if (oVVj7kJblCdoQRYojgop2 != null)
		{
			List<oVVj7kJblCdoQRYojgop> list = source.Where((oVVj7kJblCdoQRYojgop v) => v.sciJb9edgQg).ToList();
			List<oVVj7kJblCdoQRYojgop> list_2 = source.Where((oVVj7kJblCdoQRYojgop v) => !v.sciJb9edgQg).ToList();
			if (list.Count != 0)
			{
				List<TmO1fBJbs3nUvS1kcmpj> list_3 = QTNlMBruUX5(list, list_2, GussetChordAttachment.FaceWeld, 0.0, 0.0);
				double double_1 = ((double_0 <= 0.0) ? 40.0 : double_0);
				return M7jlMGSWc70(oVVj7kJblCdoQRYojgop2.U, oVVj7kJblCdoQRYojgop2.Depth, list_3, double_1);
			}
			return 0.0;
		}
		return 0.0;
	}

	private static Dictionary<int, TrussNodeData> jSclMPtdCpr(List<TrussNodeData> list_0)
	{
		Dictionary<int, TrussNodeData> dictionary = new Dictionary<int, TrussNodeData>();
		foreach (TrussNodeData item in list_0)
		{
			if (item != null)
			{
				dictionary[item.Id] = item;
			}
		}
		return dictionary;
	}

	private static List<oVVj7kJblCdoQRYojgop> N4qlMRyuqFa(TrussNodeData trussNodeData_0, List<TrussMemberData> list_0, Dictionary<int, TrussNodeData> dictionary_0)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		List<oVVj7kJblCdoQRYojgop> list = new List<oVVj7kJblCdoQRYojgop>();
		foreach (TrussMemberData item in list_0)
		{
			if (item == null)
			{
				continue;
			}
			bool flag = item.Type == TrussMemberType.TopChord || item.Type == TrussMemberType.BottomChord;
			if (item.StartNodeId == trussNodeData_0.Id || item.EndNodeId == trussNodeData_0.Id)
			{
				int key = ((item.StartNodeId != trussNodeData_0.Id) ? item.StartNodeId : item.EndNodeId);
				if (dictionary_0.TryGetValue(key, out var value))
				{
					double num = value.X - trussNodeData_0.X;
					double num2 = value.Y - trussNodeData_0.Y;
					double num3 = Math.Sqrt(num * num + num2 * num2);
					if (!(num3 < 0.001))
					{
						list.Add(grklMJSyQ8A(item, new Vector(num / num3, num2 / num3), flag));
					}
				}
			}
			else
			{
				if (!flag || !dictionary_0.TryGetValue(item.StartNodeId, out var value2) || !dictionary_0.TryGetValue(item.EndNodeId, out var value3))
				{
					continue;
				}
				double num4 = value3.X - value2.X;
				double num5 = value3.Y - value2.Y;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
				if (!(num6 < 0.001))
				{
					double num7 = num4 / num6;
					double num8 = num5 / num6;
					double num9 = trussNodeData_0.X - value2.X;
					double num10 = trussNodeData_0.Y - value2.Y;
					double num11 = num9 * num7 + num10 * num8;
					if (!(Math.Abs(num9 * num8 - num10 * num7) > 2.0) && !(num11 < 1.0) && !(num11 > num6 - 1.0))
					{
						list.Add(grklMJSyQ8A(item, new Vector(num7, num8), bool_0: true));
						list.Add(grklMJSyQ8A(item, new Vector(0.0 - num7, 0.0 - num8), bool_0: true));
					}
				}
			}
		}
		return list;
	}

	private static oVVj7kJblCdoQRYojgop grklMJSyQ8A(TrussMemberData trussMemberData_0, Vector vector_0, bool bool_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		oVVj7kJblCdoQRYojgop oVVj7kJblCdoQRYojgop2 = new oVVj7kJblCdoQRYojgop
		{
			Member = trussMemberData_0,
			U = vector_0
		};
		SteelProfile profile = trussMemberData_0.Profile;
		ref double depth = ref oVVj7kJblCdoQRYojgop2.Depth;
		double num;
		if (profile != null && profile.Height > 0.0)
		{
			num = trussMemberData_0.Profile.Height;
		}
		else
		{
			num = ((!bool_0) ? 60.0 : 100.0);
		}
		depth = num;
		SteelProfile profile2 = trussMemberData_0.Profile;
		oVVj7kJblCdoQRYojgop2.Width = ((profile2 != null && profile2.Width > 0.0) ? trussMemberData_0.Profile.Width : 60.0);
		oVVj7kJblCdoQRYojgop2.Co7JbM6vU9L = Math.Atan2(vector_0.Y, vector_0.X) * 180.0 / Math.PI;
		oVVj7kJblCdoQRYojgop2.sciJb9edgQg = bool_0;
		SteelProfile profile3 = trussMemberData_0.Profile;
		object obj;
		if (profile3 != null)
		{
			obj = profile3.Category;
			if (obj != null)
			{
				goto IL_00b1;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_00b1;
		IL_00b1:
		oVVj7kJblCdoQRYojgop2.Category = (string)obj;
		oVVj7kJblCdoQRYojgop2.FlangeThickness = trussMemberData_0.Profile?.FlangeThickness ?? 0.0;
		oVVj7kJblCdoQRYojgop2.SrZJbxkLFTt = trussMemberData_0.Profile?.Gap ?? 0.0;
		return oVVj7kJblCdoQRYojgop2;
	}

	public static GussetChordAttachment BSClMDMJE7d(object object_1, object object_2, GussetChordAttachment gussetChordAttachment_0)
	{
		if (gussetChordAttachment_0 != GussetChordAttachment.Auto)
		{
			return gussetChordAttachment_0;
		}
		switch (((string)(object_1 ?? string.Empty)).Trim().ToUpperInvariant())
		{
		case "C_CHANNEL":
		case "H_BEAM":
		case "I_BEAM":
			return GussetChordAttachment.WebLap;
		default:
		{
			string text = ((string)(object_2 ?? string.Empty)).Trim().ToUpperInvariant();
			if (text.StartsWith("2L"))
			{
				return GussetChordAttachment.ThroughSlot;
			}
			if (text.StartsWith("H") || text.StartsWith("I") || text.StartsWith("C"))
			{
				return GussetChordAttachment.WebLap;
			}
			if (text.StartsWith("L"))
			{
				return GussetChordAttachment.WebLap;
			}
			return GussetChordAttachment.FaceWeld;
		}
		case "LL_DOUBLE_ANGLE":
			return GussetChordAttachment.ThroughSlot;
		case "BOX_RECT":
		case "PIPE_ROUND":
			return GussetChordAttachment.FaceWeld;
		case "L_ANGLE":
			return GussetChordAttachment.WebLap;
		}
	}

	public static string NGGlMb7o5bT(GussetChordAttachment gussetChordAttachment_0)
	{
		return gussetChordAttachment_0 switch
		{
			GussetChordAttachment.WebLap => "Ốp bản bụng / cánh thép góc - bản mã phủ hết chiều cao tiết diện", 
			GussetChordAttachment.ThroughSlot => "Xuyên khe thép góc kép - bản mã phủ trùm & vươn ra ngoài cánh", 
			GussetChordAttachment.FaceWeld => "Hàn áp mặt ngoài cánh hộp/ống - bản mã nằm một phía", 
			_ => "Tự động theo tiết diện cánh", 
		};
	}

	private static double cYflMvq1yrk(GussetChordAttachment gussetChordAttachment_0, double double_0, double double_1, double double_2)
	{
		switch (gussetChordAttachment_0)
		{
		case GussetChordAttachment.ThroughSlot:
			return 0.0 - (double_0 + Math.Max(0.0, double_2));
		case GussetChordAttachment.WebLap:
		{
			double num = ((double_1 <= 0.0) ? 0.0 : double_1);
			if (!(num < double_0))
			{
				num = 0.0;
			}
			return 0.0 - (double_0 - num);
		}
		default:
			return double_0;
		}
	}

	private static List<TmO1fBJbs3nUvS1kcmpj> QTNlMBruUX5(List<oVVj7kJblCdoQRYojgop> list_0, List<oVVj7kJblCdoQRYojgop> list_1, GussetChordAttachment gussetChordAttachment_0, double double_0, double double_1)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		List<TmO1fBJbs3nUvS1kcmpj> list = new List<TmO1fBJbs3nUvS1kcmpj>();
		if (list_0.Count != 0)
		{
			Vector val = new Vector(0.0, 0.0);
			foreach (oVVj7kJblCdoQRYojgop item in list_1)
			{
				val += item.U;
			}
			foreach (oVVj7kJblCdoQRYojgop item2 in list_0)
			{
				Vector val2 = new Vector(0.0 - item2.U.Y, item2.U.X);
				double num = val2.X * val.X + val2.Y * val.Y;
				if (!(Math.Abs(num) >= 1E-09))
				{
					num = ((list_1.Count <= 0) ? 1.0 : (val2.X * list_1[0].U.X + val2.Y * list_1[0].U.Y));
				}
				if (!(num >= 0.0))
				{
					val2 = -val2;
				}
				double num2 = item2.Depth / 2.0;
				GussetChordAttachment gussetChordAttachment = BSClMDMJE7d(item2.Category, item2.Member.Profile?.Name, gussetChordAttachment_0);
				double num3 = ((item2.Member.Type != TrussMemberType.TopChord) ? double_1 : double_0);
				TmO1fBJbs3nUvS1kcmpj tmO1fBJbs3nUvS1kcmpj = new TmO1fBJbs3nUvS1kcmpj
				{
					Axis = item2.U,
					Normal = val2,
					Fe9JbL5Xp7J = num2,
					khGJbeWUFKw = gussetChordAttachment,
					Qo4Jbi1ROZk = num3,
					q5YJbCVkHvK = cYflMvq1yrk(gussetChordAttachment, num2, item2.FlangeThickness, num3)
				};
				tmO1fBJbs3nUvS1kcmpj.q0mJbUthJnO.Add(item2.Member.Id);
				list.Add(tmO1fBJbs3nUvS1kcmpj);
			}
			List<TmO1fBJbs3nUvS1kcmpj> list2 = new List<TmO1fBJbs3nUvS1kcmpj>();
			{
				foreach (TmO1fBJbs3nUvS1kcmpj uYtJbjOJBMy in list)
				{
					TmO1fBJbs3nUvS1kcmpj tmO1fBJbs3nUvS1kcmpj2 = list2.FirstOrDefault((TmO1fBJbs3nUvS1kcmpj g) => !(Math.Abs(g.Normal.X - uYtJbjOJBMy.Normal.X) >= 0.0001) && Math.Abs(g.Normal.Y - uYtJbjOJBMy.Normal.Y) < 0.0001 && Math.Abs(g.q5YJbCVkHvK - uYtJbjOJBMy.q5YJbCVkHvK) < 0.5);
					if (tmO1fBJbs3nUvS1kcmpj2 != null)
					{
						tmO1fBJbs3nUvS1kcmpj2.q0mJbUthJnO.AddRange(uYtJbjOJBMy.q0mJbUthJnO);
					}
					else
					{
						list2.Add(uYtJbjOJBMy);
					}
				}
				return list2;
			}
		}
		return list;
	}

	private static double M7jlMGSWc70(Vector vector_0, double double_0, List<TmO1fBJbs3nUvS1kcmpj> list_0, double double_1)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count == 0)
		{
			return double_1;
		}
		double num = double_0 / 2.0;
		double num2 = double_1;
		foreach (TmO1fBJbs3nUvS1kcmpj item in list_0)
		{
			double num3 = vector_0.X * item.Normal.X + vector_0.Y * item.Normal.Y;
			if (!(num3 <= 0.05))
			{
				Vector val = new Vector(0.0 - vector_0.Y, vector_0.X);
				double num4 = Math.Abs(val.X * item.Normal.X + val.Y * item.Normal.Y);
				double num5 = (item.Fe9JbL5Xp7J + double_1 + num * num4) / num3;
				if (num5 > num2)
				{
					num2 = num5;
				}
			}
		}
		return Math.Ceiling(num2 / 5.0) * 5.0;
	}

	private static List<Point> OyXlMhcrc1l(List<Point> list_0, TmO1fBJbs3nUvS1kcmpj tmO1fBJbs3nUvS1kcmpj_0, double double_0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		Point point_ = list_0[0];
		Point point_2 = list_0[0];
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (Point item in list_0)
		{
			Point current = item;
			double num3 = current.X * tmO1fBJbs3nUvS1kcmpj_0.Axis.X + current.Y * tmO1fBJbs3nUvS1kcmpj_0.Axis.Y;
			if (!(num3 >= num))
			{
				num = num3;
				point_ = current;
			}
			if (num3 > num2)
			{
				num2 = num3;
				point_2 = current;
			}
		}
		double double_1 = Math.Max(0.0, tmO1fBJbs3nUvS1kcmpj_0.qGPJbHLabST(point_));
		double double_2 = Math.Max(0.0, tmO1fBJbs3nUvS1kcmpj_0.qGPJbHLabST(point_2));
		Point TQIJbNWvmwE = tmO1fBJbs3nUvS1kcmpj_0.Origin;
		double double_3 = num - double_0;
		double double_4 = num2 + double_0;
		list.Add(b7ulMW8ByKF(double_3, 0.0));
		list.Add(b7ulMW8ByKF(double_3, double_1));
		list.Add(b7ulMW8ByKF(double_4, 0.0));
		list.Add(b7ulMW8ByKF(double_4, double_2));
		return list;
		Point b7ulMW8ByKF(double num4, double num5)
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			return new Point(TQIJbNWvmwE.X + tmO1fBJbs3nUvS1kcmpj_0.Axis.X * num4 + tmO1fBJbs3nUvS1kcmpj_0.Normal.X * num5, TQIJbNWvmwE.Y + tmO1fBJbs3nUvS1kcmpj_0.Axis.Y * num4 + tmO1fBJbs3nUvS1kcmpj_0.Normal.Y * num5);
		}
	}

	private static double UI5lMwi8rcJ(List<Point> list_0, TmO1fBJbs3nUvS1kcmpj tmO1fBJbs3nUvS1kcmpj_0)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 2)
		{
			return 0.0;
		}
		if (tmO1fBJbs3nUvS1kcmpj_0.khGJbeWUFKw == GussetChordAttachment.FaceWeld)
		{
			double num = 0.0;
			int count = list_0.Count;
			for (int i = 0; i < count; i++)
			{
				Point point_ = list_0[i];
				Point point_2 = list_0[(i + 1) % count];
				if (Math.Abs(tmO1fBJbs3nUvS1kcmpj_0.qGPJbHLabST(point_)) <= 0.5 && !(Math.Abs(tmO1fBJbs3nUvS1kcmpj_0.qGPJbHLabST(point_2)) > 0.5))
				{
					num += Math.Sqrt((point_2.X - point_.X) * (point_2.X - point_.X) + (point_2.Y - point_.Y) * (point_2.Y - point_.Y));
				}
			}
			return num;
		}
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		foreach (Point item in list_0)
		{
			Point current = item;
			double num4 = current.X * tmO1fBJbs3nUvS1kcmpj_0.Axis.X + current.Y * tmO1fBJbs3nUvS1kcmpj_0.Axis.Y;
			if (!(num4 >= num2))
			{
				num2 = num4;
			}
			if (num4 > num3)
			{
				num3 = num4;
			}
		}
		return num3 - num2;
	}

	private static string s06lMQHGBTw(TrussNodeData trussNodeData_0, List<oVVj7kJblCdoQRYojgop> list_0, List<oVVj7kJblCdoQRYojgop> list_1)
	{
		if (list_1.Count != 0)
		{
			bool flag = list_0.Any((oVVj7kJblCdoQRYojgop c) => c.Member.Type == TrussMemberType.TopChord);
			bool flag2 = list_0.Any((oVVj7kJblCdoQRYojgop c) => c.Member.Type == TrussMemberType.BottomChord);
			if (trussNodeData_0.IsSupport || (flag & flag2))
			{
				return "Nút gối / Nút đầu dàn";
			}
			if (!flag)
			{
				if (!flag2)
				{
					return "Nút trung gian";
				}
				return "Nút cánh dưới";
			}
			List<oVVj7kJblCdoQRYojgop> list = list_0.Where((oVVj7kJblCdoQRYojgop c) => c.Member.Type == TrussMemberType.TopChord).ToList();
			if (list.Count >= 2)
			{
				double val = 0.0 - (list[0].U.X * list[1].U.X + list[0].U.Y * list[1].U.Y);
				if (Math.Acos(Math.Max(-1.0, Math.Min(1.0, val))) * 180.0 / Math.PI > 5.0)
				{
					return "Nút đỉnh dàn";
				}
			}
			return "Nút cánh trên";
		}
		return "Nút nối cánh (không cần bản mã)";
	}

	private static void QOylM6dgC7Q(GussetJointConfig gussetJointConfig_0, List<Point> list_0)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 3)
		{
			gussetJointConfig_0.CalculatedPlateWidth = 0.0;
			gussetJointConfig_0.CalculatedPlateHeight = 0.0;
			gussetJointConfig_0.CalculatedPlateAreaCm2 = 0.0;
			gussetJointConfig_0.CalculatedPlateWeightKg = 0.0;
			return;
		}
		gussetJointConfig_0.CalculatedPlateWidth = list_0.Max((Point p) => p.X) - list_0.Min((Point p) => p.X);
		gussetJointConfig_0.CalculatedPlateHeight = list_0.Max((Point p) => p.Y) - list_0.Min((Point p) => p.Y);
		double num = 0.0;
		int count = list_0.Count;
		for (int num2 = 0; num2 < count; num2++)
		{
			Point val = list_0[num2];
			Point val2 = list_0[(num2 + 1) % count];
			num += val.X * val2.Y - val2.X * val.Y;
		}
		gussetJointConfig_0.CalculatedPlateAreaCm2 = Math.Abs(num) / 2.0 / 100.0;
		gussetJointConfig_0.CalculatedPlateWeightKg = gussetJointConfig_0.CalculatedPlateAreaCm2 * (gussetJointConfig_0.PlateThickness / 10.0) * 0.00785;
	}

	private static bool BIXlMrpO9g1(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (string_0.IndexOf("Chữ nhật", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return string_0.IndexOf("Rectang", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private static List<Point> w7wlMXDYuI0(List<Point> list_0, List<TmO1fBJbs3nUvS1kcmpj> list_1, List<oVVj7kJblCdoQRYojgop> list_2)
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		Vector x49JbZx6uCS;
		Vector J7WJb3WScnD;
		Point VGHJbTcaqCe;
		if (list_1.Count <= 0)
		{
			oVVj7kJblCdoQRYojgop oVVj7kJblCdoQRYojgop2 = list_2.FirstOrDefault();
			if (oVVj7kJblCdoQRYojgop2 == null)
			{
				return list_0;
			}
			x49JbZx6uCS = oVVj7kJblCdoQRYojgop2.U;
			J7WJb3WScnD = new Vector(0.0 - oVVj7kJblCdoQRYojgop2.U.Y, oVVj7kJblCdoQRYojgop2.U.X);
			VGHJbTcaqCe = new Point(0.0, 0.0);
		}
		else
		{
			J7WJb3WScnD = list_1[0].Axis;
			x49JbZx6uCS = list_1[0].Normal;
			VGHJbTcaqCe = list_1[0].Origin;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (Point item in list_0)
		{
			Point current = item;
			double num5 = current.X - VGHJbTcaqCe.X;
			double num6 = current.Y - VGHJbTcaqCe.Y;
			double num7 = num5 * J7WJb3WScnD.X + num6 * J7WJb3WScnD.Y;
			double num8 = num5 * x49JbZx6uCS.X + num6 * x49JbZx6uCS.Y;
			if (!(num7 >= num))
			{
				num = num7;
			}
			if (!(num7 <= num2))
			{
				num2 = num7;
			}
			if (!(num8 >= num3))
			{
				num3 = num8;
			}
			if (num8 > num4)
			{
				num4 = num8;
			}
		}
		if (!(num3 >= 0.0))
		{
			num3 = 0.0;
		}
		return new List<Point>
		{
			TvrlM8cHXHa(num, num3),
			TvrlM8cHXHa(num2, num3),
			TvrlM8cHXHa(num2, num4),
			TvrlM8cHXHa(num, num4)
		};
		Point TvrlM8cHXHa(double double_0, double double_1)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			return new Point(VGHJbTcaqCe.X + J7WJb3WScnD.X * double_0 + x49JbZx6uCS.X * double_1, VGHJbTcaqCe.Y + J7WJb3WScnD.Y * double_0 + x49JbZx6uCS.Y * double_1);
		}
	}

	private static List<Point> CaFlM0iIylo(List<Point> list_0, TmO1fBJbs3nUvS1kcmpj tmO1fBJbs3nUvS1kcmpj_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 3)
		{
			return list_0 ?? new List<Point>();
		}
		List<Point> list = new List<Point>();
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			Point val = list_0[i];
			Point point_ = list_0[(i + 1) % count];
			double num = tmO1fBJbs3nUvS1kcmpj_0.qGPJbHLabST(val);
			double num2 = tmO1fBJbs3nUvS1kcmpj_0.qGPJbHLabST(point_);
			if (!(num < -1E-06))
			{
				list.Add(val);
			}
			if ((!(num <= 1E-06) && !(num2 >= -1E-06)) || (!(num >= -1E-06) && num2 > 1E-06))
			{
				double num3 = num / (num - num2);
				list.Add(new Point(val.X + (point_.X - val.X) * num3, val.Y + (point_.Y - val.Y) * num3));
			}
		}
		return list;
	}

	private static List<Point> tbTlM2ZQbkV(List<Point> list_0)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 3)
		{
			return list_0 ?? new List<Point>();
		}
		List<Point> list = new List<Point>();
		foreach (Point item in list_0)
		{
			if (list.Count == 0 || Distance(list[list.Count - 1], item) > 0.5)
			{
				list.Add(item);
			}
		}
		if (list.Count >= 2 && Distance(list[0], list[list.Count - 1]) <= 0.5)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			List<Point> list2 = new List<Point>();
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Point point_ = list[(i - 1 + count) % count];
				Point val = list[i];
				Point point_2 = list[(i + 1) % count];
				if (!(Math.Abs(BN2lMSUJjJS(point_, val, point_2)) <= 1.0))
				{
					list2.Add(val);
				}
			}
			if (list2.Count < 3)
			{
				list2 = list;
			}
			double num = 0.0;
			int count2 = list2.Count;
			for (int j = 0; j < count2; j++)
			{
				Point val2 = list2[j];
				Point val3 = list2[(j + 1) % count2];
				num += val2.X * val3.Y - val3.X * val2.Y;
			}
			if (num < 0.0)
			{
				list2.Reverse();
			}
			return list2;
		}
		return list;
	}

	private static double Distance(Point a, Point b)
	{
		double num = b.X - a.X;
		double num2 = b.Y - a.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	public List<Point> dMblMfvOVU5(List<Point> list_0, int int_0, int int_1)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 3)
		{
			return list_0;
		}
		try
		{
			int count = list_0.Count;
			int num = Math.Min(int_0, int_1);
			int num2 = Math.Max(int_0, int_1);
			if (num < 0 || num2 >= count || num == num2)
			{
				return list_0;
			}
			Point point_ = list_0[num];
			Point point_2 = list_0[(num + 1) % count];
			Point point_3 = list_0[num2];
			Point point_4 = list_0[(num2 + 1) % count];
			if (V2HlMIQr21Y(point_, point_2, point_3, point_4, out var point_5))
			{
				List<Point> list = new List<Point>(list_0);
				if (num2 != num + 1)
				{
					if (num != 0 || num2 != count - 1)
					{
						if (num2 != num + 2)
						{
							if (num != 0 || num2 != count - 2)
							{
								if (num != 1 || num2 != count - 1)
								{
									list[num] = point_5;
								}
								else
								{
									list[0] = point_5;
									list.RemoveAt(1);
								}
							}
							else
							{
								list[0] = point_5;
								list.RemoveAt(count - 1);
							}
						}
						else
						{
							list[num + 1] = point_5;
							list.RemoveAt(num2);
						}
					}
					else
					{
						list[0] = point_5;
					}
				}
				else
				{
					list[num2] = point_5;
				}
				return list;
			}
			return list_0;
		}
		catch
		{
			return list_0;
		}
	}

	public bool V2HlMIQr21Y(Point point_0, Point point_1, Point point_2, Point point_3, out Point point_4)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		point_4 = new Point(0.0, 0.0);
		double num = point_1.Y - point_0.Y;
		double num2 = point_0.X - point_1.X;
		double num3 = num * point_0.X + num2 * point_0.Y;
		double num4 = point_3.Y - point_2.Y;
		double num5 = point_2.X - point_3.X;
		double num6 = num4 * point_2.X + num5 * point_2.Y;
		double num7 = num * num5 - num4 * num2;
		if (Math.Abs(num7) >= 0.0001)
		{
			point_4 = new Point((num5 * num3 - num2 * num6) / num7, (num * num6 - num4 * num3) / num7);
			return true;
		}
		return false;
	}

	private static List<Point> z8mlMyYEfwM(List<Point> list_0)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 3)
		{
			if (list_0 != null)
			{
				return new List<Point>(list_0);
			}
			return new List<Point>();
		}
		List<Point> list = (from p in list_0
			orderby Math.Round(p.X, 3), Math.Round(p.Y, 3)
			select p).ToList();
		List<Point> list2 = new List<Point>();
		foreach (Point item in list)
		{
			if (list2.Count == 0 || Distance(list2[list2.Count - 1], item) > 0.001)
			{
				list2.Add(item);
			}
		}
		if (list2.Count >= 3)
		{
			List<Point> list3 = new List<Point>();
			foreach (Point item2 in list2)
			{
				while (list3.Count >= 2 && BN2lMSUJjJS(list3[list3.Count - 2], list3[list3.Count - 1], item2) <= 1E-06)
				{
					list3.RemoveAt(list3.Count - 1);
				}
				list3.Add(item2);
			}
			List<Point> list4 = new List<Point>();
			for (int num = list2.Count - 1; num >= 0; num--)
			{
				Point val = list2[num];
				while (list4.Count >= 2 && BN2lMSUJjJS(list4[list4.Count - 2], list4[list4.Count - 1], val) <= 1E-06)
				{
					list4.RemoveAt(list4.Count - 1);
				}
				list4.Add(val);
			}
			list3.RemoveAt(list3.Count - 1);
			list4.RemoveAt(list4.Count - 1);
			list3.AddRange(list4);
			if (list3.Count >= 3)
			{
				return list3;
			}
			return new List<Point>();
		}
		return list2;
	}

	private static double BN2lMSUJjJS(Point point_0, Point point_1, Point point_2)
	{
		return (point_1.X - point_0.X) * (point_2.Y - point_0.Y) - (point_1.Y - point_0.Y) * (point_2.X - point_0.X);
	}

	internal static bool jFfY2fQviIh8V1UD9iJR()
	{
		return ygA687QvCqguegI6F7lG == null;
	}
}
