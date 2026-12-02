using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class MemberFitHelper
{
	private static object sr8DdhrxCTZ7LQ6gZxlL;

	public static int RaHTPLYw6VR(ConnectionModel connectionModel_0, MemberPart memberPart_0, ProfileKind profileKind_0)
	{
		if (connectionModel_0 != null && memberPart_0 != null && memberPart_0.Profile != profileKind_0)
		{
			double double_ = ((memberPart_0.SyncedH <= 1.0) ? memberPart_0.H : memberPart_0.SyncedH);
			double num = ((memberPart_0.SyncedB <= 1.0) ? memberPart_0.B : memberPart_0.SyncedB);
			double num2 = ((memberPart_0.SyncedTw <= 0.2) ? memberPart_0.Tw : memberPart_0.SyncedTw);
			double double_2 = ((memberPart_0.SyncedTf <= 0.2) ? memberPart_0.Tf : memberPart_0.SyncedTf);
			if (memberPart_0.Profile == ProfileKind.Pipe && Math.Abs(memberPart_0.B - memberPart_0.H) > 0.5)
			{
				memberPart_0.B = memberPart_0.H;
			}
			double double_3 = ((profileKind_0 != ProfileKind.Box && profileKind_0 != ProfileKind.Pipe) ? num2 : num);
			double double_4 = ((memberPart_0.Profile != ProfileKind.Box && memberPart_0.Profile != ProfileKind.Pipe) ? memberPart_0.Tw : memberPart_0.B);
			int result = fZvTPir9Bn1(connectionModel_0, memberPart_0, double_, num, double_3, double_2, memberPart_0.H, memberPart_0.B, double_4, memberPart_0.Tf, bool_0: true);
			memberPart_0.SyncSectionSnapshot();
			return result;
		}
		return 0;
	}

	public static int DyATPCLZ59b(ConnectionModel connectionModel_0, MemberPart memberPart_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (connectionModel_0 == null || memberPart_0 == null)
		{
			return 0;
		}
		if (memberPart_0.Profile == ProfileKind.Pipe)
		{
			if (!(Math.Abs(memberPart_0.H - double_0) > 0.001) || !(Math.Abs(memberPart_0.B - memberPart_0.H) > 0.001))
			{
				if (!(Math.Abs(memberPart_0.B - double_1) <= 0.001) && Math.Abs(memberPart_0.H - memberPart_0.B) > 0.001)
				{
					memberPart_0.H = memberPart_0.B;
				}
			}
			else
			{
				memberPart_0.B = memberPart_0.H;
			}
			double_1 = double_0;
		}
		double double_4 = ((memberPart_0.Profile != ProfileKind.Box && memberPart_0.Profile != ProfileKind.Pipe) ? double_2 : double_1);
		double double_5 = ((memberPart_0.Profile != ProfileKind.Box && memberPart_0.Profile != ProfileKind.Pipe) ? memberPart_0.Tw : memberPart_0.B);
		int result = fZvTPir9Bn1(connectionModel_0, memberPart_0, double_0, double_1, double_4, double_3, memberPart_0.H, memberPart_0.B, double_5, memberPart_0.Tf, bool_0: true);
		memberPart_0.SyncSectionSnapshot();
		return result;
	}

	private static int fZvTPir9Bn1(ConnectionModel connectionModel_0, MemberPart memberPart_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, bool bool_0)
	{
		if (!(double_0 >= 10.0) || double_4 < 10.0 || double_1 < 5.0 || double_5 < 5.0 || memberPart_0.Length < 10.0)
		{
			return 0;
		}
		if (!(double_2 >= 0.5) || double_6 < 0.5 || double_3 < 0.5 || !(double_7 >= 0.5))
		{
			return 0;
		}
		double num = ((memberPart_0.Profile != ProfileKind.Angle) ? (0.5 * (double_4 - double_0)) : (double_4 - double_0));
		double num2 = 0.5 * double_4 - double_7 - (0.5 * double_0 - double_3);
		double num3 = 0.5 * double_4 - 0.5 * double_7 - (0.5 * double_0 - 0.5 * double_3);
		double num4 = ((memberPart_0.Profile != ProfileKind.Angle) ? (0.5 * (double_5 - double_1)) : (double_5 - double_1));
		double num5 = 0.5 * (double_6 - double_2);
		if (Math.Abs(num) >= 0.001 || !(Math.Abs(num2) < 0.001) || !(Math.Abs(num4) < 0.001) || !(Math.Abs(num5) < 0.001))
		{
			PlaneFrame gLyLilTJsDWwSNMTopQU_ = SolidPrimitiveBuilder.yBiTDCBDiDu(memberPart_0);
			double length = memberPart_0.Length;
			double num6 = 0.5 * double_0;
			double num7 = Math.Max(4.0, 0.5 * double_0 - double_3);
			double num8 = Math.Max(4.0, 0.5 * double_0 - 0.5 * double_3);
			double num9 = 0.5 * double_1;
			double num10 = 0.5 * double_2;
			int num11 = 0;
			if (bool_0)
			{
				foreach (MemberPart member in connectionModel_0.Members)
				{
					if (member != memberPart_0 && member.Profile == memberPart_0.Profile && !(Math.Abs(member.H - double_0) > 1.5) && !(Math.Abs(member.B - double_1) > 1.5))
					{
						PlaneFrame planeFrame2 = SolidPrimitiveBuilder.yBiTDCBDiDu(member);
						if (!(Math.Abs(V3.Dot(gLyLilTJsDWwSNMTopQU_.N, planeFrame2.N)) < 0.98) && !(V3.Cross(member.Start - memberPart_0.Start, gLyLilTJsDWwSNMTopQU_.N).Length > 15.0) && Math.Min(Math.Min(V3.Distance(memberPart_0.Start, member.Start), V3.Distance(memberPart_0.Start, member.End)), Math.Min(V3.Distance(memberPart_0.End, member.Start), V3.Distance(memberPart_0.End, member.End))) <= 55.0)
						{
							member.H = memberPart_0.H;
							member.B = memberPart_0.B;
							member.Tw = memberPart_0.Tw;
							member.Tf = memberPart_0.Tf;
							member.SyncSectionSnapshot();
							num11++;
							num11 += fZvTPir9Bn1(connectionModel_0, member, double_0, double_1, double_2, double_3, double_4, double_5, double_6, double_7, bool_0: false);
						}
					}
				}
			}
			if (!(Math.Abs(num) <= 0.001) && Math.Abs(gLyLilTJsDWwSNMTopQU_.V.Z) > 0.95 && Math.Abs(memberPart_0.StartZ - memberPart_0.EndZ) < 1.0 && Math.Abs(memberPart_0.StartZ) > 3.0)
			{
				double num12 = ((!(gLyLilTJsDWwSNMTopQU_.V.Z < 0.0)) ? 1.0 : (-1.0));
				double DoBhZxM0I3L = memberPart_0.StartZ + num6 * num12;
				double iFIhZmygbsB = memberPart_0.StartZ - num6 * num12;
				bool flag = connectionModel_0.Members.Any((MemberPart g) => g != memberPart_0 && Math.Abs(g.StartZ - g.EndZ) < 1.0 && Math.Abs(g.StartZ + 0.5 * g.H - DoBhZxM0I3L) <= 30.0 && Math.Abs(g.StartZ - memberPart_0.StartZ) > 5.0);
				bool flag2;
				if (flag | (flag2 = !flag && connectionModel_0.Members.Any((MemberPart g) => g != memberPart_0 && Math.Abs(g.StartZ - g.EndZ) < 1.0 && Math.Abs(g.StartZ + 0.5 * g.H - iFIhZmygbsB) <= 15.0)))
				{
					double num13 = (flag2 ? 1.0 : (-1.0)) * num * num12;
					memberPart_0.Start = new V3(memberPart_0.StartX, memberPart_0.StartY, Math.Round(memberPart_0.StartZ + num13, 2));
					memberPart_0.End = new V3(memberPart_0.EndX, memberPart_0.EndY, Math.Round(memberPart_0.EndZ + num13, 2));
					gLyLilTJsDWwSNMTopQU_ = SolidPrimitiveBuilder.yBiTDCBDiDu(memberPart_0);
					num11++;
				}
			}
			HashSet<PlatePart> hashSet = new HashSet<PlatePart>();
			HashSet<BoltGroup> hashSet2 = new HashSet<BoltGroup>();
			HashSet<WeldPart> hashSet3 = new HashSet<WeldPart>();
			foreach (MemberPart member2 in connectionModel_0.Members)
			{
				if (member2 != memberPart_0 && AFnTPNIjoAw(connectionModel_0, member2, memberPart_0, gLyLilTJsDWwSNMTopQU_, length, num6, num9, num10, num, num4, num5, hashSet, hashSet2, hashSet3))
				{
					num11++;
				}
			}
			foreach (PlatePart plate in connectionModel_0.Plates)
			{
				if (!hashSet.Contains(plate) && jCeTPcN6QSJ(plate, memberPart_0, gLyLilTJsDWwSNMTopQU_, length, double_3, num6, num7, num8, num9, num10, num, num2, num3, num4, num5))
				{
					plate.NotifyGeometryChanged();
					num11++;
				}
			}
			foreach (BoltGroup bolt in connectionModel_0.Bolts)
			{
				if (!hashSet2.Contains(bolt) && qf7TPToAJab(bolt, memberPart_0, gLyLilTJsDWwSNMTopQU_, length, num6, num7, num9, num10, num, num4, num5))
				{
					bolt.SyncSpecFromPoints();
					bolt.NotifyGeometryChanged();
					num11++;
				}
			}
			foreach (WeldPart weld in connectionModel_0.Welds)
			{
				if (!hashSet3.Contains(weld) && iWJTP3dntk3(weld, memberPart_0, gLyLilTJsDWwSNMTopQU_, length, num6, num7, num8, num9, num10, num, num2, num3, num4, num5))
				{
					weld.NotifyGeometryChanged();
					num11++;
				}
			}
			if (connectionModel_0.Welds.Count > 0)
			{
				num11 += SolidPrimitiveBuilder.uYuTDh79Mi8(connectionModel_0);
			}
			return num11;
		}
		return 0;
	}

	public static int eQ5TPeyTxR1(ConnectionModel connectionModel_0)
	{
		if (connectionModel_0 != null && connectionModel_0.Members.Count >= 2)
		{
			int num = 0;
			{
				foreach (MemberPart m in connectionModel_0.Members)
				{
					if (m.H < 100.0 || m.Length < 50.0)
					{
						continue;
					}
					PlaneFrame g1VhZjA6K73 = SolidPrimitiveBuilder.yBiTDCBDiDu(m);
					double CElhZNdmFbr = 0.5 * m.H;
					double num2 = V3.Dot(m.Start, g1VhZjA6K73.V);
					double num3 = 0.0;
					foreach (PlatePart plate in connectionModel_0.Plates)
					{
						double num4 = V3.Dot(PartPlaneHelper.bT8TZpUt0cK(plate.Plane), g1VhZjA6K73.V);
						if (!(Math.Abs(num4) < 0.95))
						{
							double VeFhZTsgx8m = plate.Depth * num4 - num2;
							double kyUhZ3mhjBq = Math.Abs(VeFhZTsgx8m);
							if (!(kyUhZ3mhjBq < 40.0) && !(kyUhZ3mhjBq > CElhZNdmFbr - 15.0) && connectionModel_0.Members.Any((MemberPart other) =>
							{
								if (other == m)
								{
									return false;
								}
								double num5 = V3.Dot(other.Start - m.Start, g1VhZjA6K73.V);
								double num6 = V3.Dot(other.End - m.Start, g1VhZjA6K73.V);
								double value = ((Math.Abs(num5) > Math.Abs(num6)) ? num6 : num5);
								double value2 = ((Math.Abs(num5) > Math.Abs(num6)) ? num5 : num6);
								return Math.Sign(value) == Math.Sign(VeFhZTsgx8m) && Math.Abs(Math.Abs(value) - kyUhZ3mhjBq) <= 40.0 && Math.Abs(value2) > CElhZNdmFbr + 40.0;
							}))
							{
								num3 = kyUhZ3mhjBq;
								break;
							}
						}
					}
					if (num3 > 40.0)
					{
						double double_ = Math.Round(2.0 * num3, 1);
						num += DyATPCLZ59b(connectionModel_0, m, double_, m.B, m.Tw, m.Tf);
					}
				}
				return num;
			}
		}
		return 0;
	}

	public static bool WMsTPlVD7DS(ConnectionModel connectionModel_0, object object_1, out string string_0)
	{
		string_0 = string.Empty;
		if (connectionModel_0 == null || object_1 == null || ((MemberPart)object_1).Length < 10.0)
		{
			return false;
		}
		SolidPrimitiveBuilder.yBiTDCBDiDu((MemberPart)object_1);
		bool flag;
		V3 v = ((flag = ((MemberPart)object_1).Start.Length <= ((MemberPart)object_1).End.Length) ? ((MemberPart)object_1).Start : ((MemberPart)object_1).End);
		V3 v2 = (flag ? ((MemberPart)object_1).End : ((MemberPart)object_1).Start);
		V3 v3 = (v2 - v).Normalize();
		double num = double.MaxValue;
		string value = string.Empty;
		foreach (PlatePart plate in connectionModel_0.Plates)
		{
			if (Math.Abs(V3.Dot(PartPlaneHelper.bT8TZpUt0cK(plate.Plane), v3)) < 0.92 || plate.Outline.Count < 3)
			{
				continue;
			}
			V2 v2_ = PartPlaneHelper.Project(plate.Plane, v);
			double num2 = plate.Outline.Min((V2 p) => p.X) - 60.0;
			double num3 = plate.Outline.Max((V2 p) => p.X) + 60.0;
			double num4 = plate.Outline.Min((V2 p) => p.Y) - 60.0;
			double num5 = plate.Outline.Max((V2 p) => p.Y) + 60.0;
			if (v2_.X < num2 || v2_.X > num3 || v2_.Y < num4 || v2_.Y > num5)
			{
				continue;
			}
			double num6 = plate.Depth;
			double num7 = plate.Depth;
			if (plate.Side != ThicknessSide.Center)
			{
				if (plate.Side == ThicknessSide.Positive)
				{
					num7 += plate.Thickness;
				}
				else
				{
					num6 -= plate.Thickness;
				}
			}
			else
			{
				num6 -= 0.5 * plate.Thickness;
				num7 += 0.5 * plate.Thickness;
			}
			V3 v4 = PartPlaneHelper.CspTPVf2uGx(plate.Plane, v2_, num6);
			V3 v5 = PartPlaneHelper.CspTPVf2uGx(plate.Plane, v2_, num7);
			double num8 = V3.Dot(((!(V3.Distance(v4, v2) <= V3.Distance(v5, v2))) ? v5 : v4) - v, v3);
			if (Math.Abs(num8) <= 250.0 && Math.Abs(num8) < Math.Abs(num))
			{
				num = num8;
				value = plate.Name;
			}
		}
		if (!(Math.Abs(num) <= 250.0))
		{
			foreach (MemberPart member in connectionModel_0.Members)
			{
				if (member == object_1 || member.Length < 10.0)
				{
					continue;
				}
				PlaneFrame planeFrame2 = SolidPrimitiveBuilder.yBiTDCBDiDu(member);
				double num9 = V3.Dot(v - member.Start, planeFrame2.N);
				if (num9 < -100.0 || num9 > member.Length + 100.0)
				{
					continue;
				}
				double num10 = V3.Dot(v3, planeFrame2.V);
				double num11 = V3.Dot(v3, planeFrame2.U);
				if (Math.Abs(num10) <= 0.85)
				{
					if (Math.Abs(num11) > 0.85)
					{
						double num12 = ((num11 < 0.0) ? (-1.0) : 1.0);
						double num13 = V3.Dot(v - member.Start, planeFrame2.U) * num12;
						double num14 = ((member.Profile != ProfileKind.Box && member.Profile != ProfileKind.Pipe) ? (0.5 * member.Tw) : (0.5 * member.B));
						double num15 = 0.5 * member.B;
						double num16 = ((Math.Abs(num13 - num14) > Math.Abs(num13 - num15)) ? num15 : num14);
						double num17 = (num16 - num13) / Math.Abs(num11);
						if (Math.Abs(num17) <= 300.0 && Math.Abs(num17) < Math.Abs(num))
						{
							num = num17;
							value = member.Name + " (" + ((Math.Abs(num16 - num14) >= 1.0) ? "mép cánh" : "mặt bụng") + ")";
						}
					}
				}
				else
				{
					double num18 = ((!(num10 < 0.0)) ? 1.0 : (-1.0));
					double num19 = V3.Dot(v - member.Start, planeFrame2.V) * num18;
					double num20 = (0.5 * member.H - num19) / Math.Abs(num10);
					if (Math.Abs(num20) <= 300.0 && Math.Abs(num20) < Math.Abs(num))
					{
						num = num20;
						value = member.Name + " (mặt cánh)";
					}
				}
			}
		}
		if (!(Math.Abs(num) <= 250.0) || !(Math.Abs(num) >= 0.05))
		{
			string_0 = "Đầu cấu kiện đã khớp sát mặt tiếp xúc.";
			return false;
		}
		V3 v6 = cJuTPbMRNHR(v + v3 * num);
		if (!flag)
		{
			((MemberPart)object_1).End = v6;
		}
		else
		{
			((MemberPart)object_1).Start = v6;
		}
		string_0 = $"Đã khớp đầu {((PartBase)object_1).Name} vào {value} (dịch {num:+0.#;-0.#} mm).";
		return true;
	}

	public static bool WG2TPMnYST7(ConnectionModel connectionModel_0, MemberPart memberPart_0, out string string_0)
	{
		string_0 = string.Empty;
		if (connectionModel_0 == null || memberPart_0 == null)
		{
			return false;
		}
		MemberPart memberPart = (from m in connectionModel_0.Members
			where m != memberPart_0
			orderby m.H * m.B descending
			select m).FirstOrDefault();
		if (memberPart == null)
		{
			string_0 = "Cần ít nhất 2 cấu kiện để căn cao độ.";
			return false;
		}
		double num = Math.Max(memberPart.StartZ, memberPart.EndZ) + ((Math.Abs(memberPart.StartZ - memberPart.EndZ) >= 10.0) ? 0.0 : (0.5 * memberPart.H));
		double num2 = 0.5 * (memberPart_0.StartZ + memberPart_0.EndZ) + 0.5 * memberPart_0.H;
		double num3 = 0.5 * (memberPart_0.StartZ + memberPart_0.EndZ) - 0.5 * memberPart_0.H;
		double num4;
		string value;
		if (!(Math.Abs(num2 - num) > 1.0))
		{
			num4 = num - num3;
			value = "gác lên đỉnh";
		}
		else
		{
			num4 = num - num2;
			value = "bằng mặt đỉnh";
		}
		if (Math.Abs(num4) >= 0.1)
		{
			jW3TPjPdoJX(connectionModel_0, memberPart_0, memberPart, num4, null, null, null);
			string_0 = $"Đã căn {memberPart_0.Name} {value} với {memberPart.Name} (dịch Z {num4:+0.#;-0.#} mm).";
			return true;
		}
		return false;
	}

	public static bool Oo8TP9VJwe2(ConnectionModel connectionModel_0, MemberPart memberPart_0, double double_0, out List<PlatePart> list_0, out string string_0)
	{
		list_0 = new List<PlatePart>();
		string_0 = string.Empty;
		if (connectionModel_0 == null || memberPart_0 == null)
		{
			return false;
		}
		PlaneFrame IkZhZbl83Vi = SolidPrimitiveBuilder.yBiTDCBDiDu(memberPart_0);
		double num = Math.Max(20.0, 0.5 * memberPart_0.H - memberPart_0.Tf);
		double num2 = 0.5 * memberPart_0.B;
		double num3 = 0.5 * memberPart_0.Tw;
		double num4 = Math.Min(15.0, Math.Min(0.25 * (num2 - num3), 0.2 * num));
		if (num2 <= num3 + 8.0)
		{
			string_0 = "Tiết diện " + memberPart_0.Name + " không có khoang bụng hở để đặt sườn.";
			return false;
		}
		PartPlane DRxhZvNv8FN;
		if (Math.Abs(IkZhZbl83Vi.N.Z) <= 0.9)
		{
			if (Math.Abs(IkZhZbl83Vi.N.X) <= 0.9)
			{
				if (!(Math.Abs(IkZhZbl83Vi.N.Y) > 0.9))
				{
					string_0 = "Trục cấu kiện " + memberPart_0.Name + " nghiêng, hãy dùng nút Đa giác để vẽ sườn.";
					return false;
				}
				DRxhZvNv8FN = PartPlane.XZ;
			}
			else
			{
				DRxhZvNv8FN = PartPlane.YZ;
			}
		}
		else
		{
			DRxhZvNv8FN = PartPlane.XY;
		}
		List<double> list = new List<double>();
		MemberPart memberPart = connectionModel_0.Members.FirstOrDefault((MemberPart other) => other != memberPart_0 && Math.Abs(V3.Dot(SolidPrimitiveBuilder.yBiTDCBDiDu(other).N, IkZhZbl83Vi.N)) < 0.35);
		if (memberPart == null)
		{
			V3 v = (memberPart_0.Start + memberPart_0.End) * 0.5;
			V3 a;
			if (memberPart_0.Start.Length > 50.0)
			{
				a = ((memberPart_0.End.Length > 50.0) ? v : memberPart_0.End);
			}
			else
			{
				a = memberPart_0.Start;
			}
			double item = Math.Round(V3.Dot(a, PartPlaneHelper.bT8TZpUt0cK(DRxhZvNv8FN)), 1);
			list.Add(item);
		}
		else
		{
			PlaneFrame planeFrame2 = SolidPrimitiveBuilder.yBiTDCBDiDu(memberPart);
			double num5 = V3.Dot((Math.Abs(V3.Dot(memberPart.Start - memberPart_0.Start, IkZhZbl83Vi.V)) > Math.Abs(V3.Dot(memberPart.End - memberPart_0.Start, IkZhZbl83Vi.V))) ? memberPart.End : memberPart.Start, PartPlaneHelper.bT8TZpUt0cK(DRxhZvNv8FN));
			if (Math.Abs(V3.Dot(planeFrame2.V, IkZhZbl83Vi.N)) > 0.85)
			{
				double num6 = 0.5 * memberPart.H - 0.5 * memberPart.Tf;
				double uT5hZhxL3nV = Math.Round(num5 + num6, 1);
				double QOAhZwVYTWn = Math.Round(num5 - num6, 1);
				bool flag = connectionModel_0.Plates.Any((PlatePart p) => p.Plane == DRxhZvNv8FN && Math.Abs(p.Depth - uT5hZhxL3nV) <= 15.0);
				bool flag2 = connectionModel_0.Plates.Any((PlatePart p) => p.Plane == DRxhZvNv8FN && Math.Abs(p.Depth - QOAhZwVYTWn) <= 15.0);
				if (!flag)
				{
					list.Add(uT5hZhxL3nV);
				}
				if (!flag2 && Math.Abs(QOAhZwVYTWn - uT5hZhxL3nV) > 10.0)
				{
					list.Add(QOAhZwVYTWn);
				}
			}
			if (list.Count == 0)
			{
				list.Add(Math.Round(num5, 1));
			}
		}
		V3 v2 = PartPlaneHelper.yRxTZtIs2jy(DRxhZvNv8FN);
		V3 v3 = PartPlaneHelper.hgkTZzDFgQu(DRxhZvNv8FN);
		bool flag3 = Math.Abs(V3.Dot(v2, IkZhZbl83Vi.U)) >= Math.Abs(V3.Dot(v3, IkZhZbl83Vi.U));
		double num7 = V3.Dot(memberPart_0.Start, v2);
		double num8 = V3.Dot(memberPart_0.Start, v3);
		double thickness = Math.Max(6.0, double_0);
		foreach (double item3 in list)
		{
			int[] array = new int[2] { 1, -1 };
			foreach (int num10 in array)
			{
				List<V2> ilist_;
				if (flag3)
				{
					double value = num7 + (double)num10 * num3;
					double value2 = num7 + (double)num10 * num2;
					double value3 = num7 + (double)num10 * (num3 + num4);
					ilist_ = new List<V2>
					{
						new V2(Math.Round(value3, 2), Math.Round(num8 - num, 2)),
						new V2(Math.Round(value2, 2), Math.Round(num8 - num, 2)),
						new V2(Math.Round(value2, 2), Math.Round(num8 + num, 2)),
						new V2(Math.Round(value3, 2), Math.Round(num8 + num, 2)),
						new V2(Math.Round(value, 2), Math.Round(num8 + num - num4, 2)),
						new V2(Math.Round(value, 2), Math.Round(num8 - num + num4, 2))
					};
				}
				else
				{
					double value4 = num8 + (double)num10 * num3;
					double value5 = num8 + (double)num10 * num2;
					double value6 = num8 + (double)num10 * (num3 + num4);
					ilist_ = new List<V2>
					{
						new V2(Math.Round(num7 - num, 2), Math.Round(value6, 2)),
						new V2(Math.Round(num7 + num, 2), Math.Round(value6, 2)),
						new V2(Math.Round(num7 + num, 2), Math.Round(value5, 2)),
						new V2(Math.Round(num7 - num, 2), Math.Round(value5, 2)),
						new V2(Math.Round(num7 - num + num4, 2), Math.Round(value4, 2)),
						new V2(Math.Round(num7 + num - num4, 2), Math.Round(value4, 2))
					};
				}
				PlatePart item2 = new PlatePart
				{
					Name = connectionModel_0.NextName("PL"),
					Plane = DRxhZvNv8FN,
					Depth = item3,
					Thickness = thickness,
					Side = ThicknessSide.Center,
					Outline = Polygon2DUtils.P6FTJmIlNxC(ilist_)
				};
				connectionModel_0.Plates.Add(item2);
				list_0.Add(item2);
			}
		}
		string_0 = $"Đã tạo {list_0.Count} sườn bụng có vát Cope {num4:0}mm cho {memberPart_0.Name}.";
		return list_0.Count > 0;
	}

	public static bool kmkTPx4NGH8(ConnectionModel connectionModel_0, object object_1, double double_0, double double_1, string string_0, out PlatePart? plate, out BoltGroup? bolts, out string string_1)
	{
		plate = null;
		bolts = null;
		string_1 = string.Empty;
		if (connectionModel_0 != null && object_1 != null && ((MemberPart)object_1).Length >= 40.0)
		{
			PlaneFrame planeFrame2 = SolidPrimitiveBuilder.yBiTDCBDiDu((MemberPart)object_1);
			bool flag;
			V3 v = ((flag = ((MemberPart)object_1).Start.Length <= ((MemberPart)object_1).End.Length) ? ((MemberPart)object_1).Start : ((MemberPart)object_1).End);
			V3 v2 = ((flag ? ((MemberPart)object_1).End : ((MemberPart)object_1).Start) - v).Normalize();
			PartPlane partPlane;
			if (Math.Abs(v2.X) <= 0.9)
			{
				if (Math.Abs(v2.Y) <= 0.9)
				{
					if (Math.Abs(v2.Z) <= 0.9)
					{
						string_1 = "Trục cấu kiện " + ((PartBase)object_1).Name + " nghiêng, chưa hỗ trợ tạo bản bích thẳng góc trục chính.";
						return false;
					}
					partPlane = PartPlane.XY;
				}
				else
				{
					partPlane = PartPlane.XZ;
				}
			}
			else
			{
				partPlane = PartPlane.YZ;
			}
			double num = Math.Max(8.0, double_0);
			double num2 = ((!(V3.Dot(v2, PartPlaneHelper.bT8TZpUt0cK(partPlane)) < 0.0)) ? 1.0 : (-1.0));
			V3 v3 = cJuTPbMRNHR(v + v2 * num);
			if (flag)
			{
				((MemberPart)object_1).Start = v3;
			}
			else
			{
				((MemberPart)object_1).End = v3;
			}
			double depth = Math.Round(V3.Dot(v + v2 * (0.5 * num), PartPlaneHelper.bT8TZpUt0cK(partPlane)), 2);
			V2 v4 = PartPlaneHelper.Project(partPlane, v);
			V3 a = PartPlaneHelper.yRxTZtIs2jy(partPlane);
			bool flag2;
			double num3 = ((flag2 = Math.Abs(V3.Dot(PartPlaneHelper.hgkTZzDFgQu(partPlane), planeFrame2.V)) >= Math.Abs(V3.Dot(a, planeFrame2.V))) ? (0.5 * ((MemberPart)object_1).B + 15.0) : (0.5 * ((MemberPart)object_1).H + 20.0));
			double num4 = (flag2 ? (0.5 * ((MemberPart)object_1).H + 20.0) : (0.5 * ((MemberPart)object_1).B + 15.0));
			plate = new PlatePart
			{
				Name = connectionModel_0.NextName("PL"),
				Plane = partPlane,
				Depth = depth,
				Thickness = num,
				Side = ThicknessSide.Center,
				Outline = Polygon2DUtils.P6FTJmIlNxC(new List<V2>
				{
					new V2(Math.Round(v4.X - num3, 2), Math.Round(v4.Y - num4, 2)),
					new V2(Math.Round(v4.X + num3, 2), Math.Round(v4.Y - num4, 2)),
					new V2(Math.Round(v4.X + num3, 2), Math.Round(v4.Y + num4, 2)),
					new V2(Math.Round(v4.X - num3, 2), Math.Round(v4.Y + num4, 2))
				})
			};
			connectionModel_0.Plates.Add(plate);
			double num5 = Math.Max(60.0, Math.Round((((MemberPart)object_1).B - 60.0) / 10.0) * 10.0);
			double num6 = Math.Max(80.0, Math.Round((((MemberPart)object_1).H - 2.0 * ((MemberPart)object_1).Tf - 90.0) / 10.0) * 10.0);
			double num7 = 0.5 * (flag2 ? num5 : num6);
			double num8 = 0.5 * ((!flag2) ? num5 : num6);
			bolts = new BoltGroup
			{
				Name = connectionModel_0.NextName("B"),
				Plane = partPlane,
				Depth = depth,
				Diameter = Math.Max(12.0, double_1),
				Grade = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "8.8"),
				HeadSide = ((!(num2 < 0.0)) ? ThicknessSide.Negative : ThicknessSide.Positive),
				Points = new List<V2>
				{
					new V2(Math.Round(v4.X - num7, 2), Math.Round(v4.Y - num8, 2)),
					new V2(Math.Round(v4.X + num7, 2), Math.Round(v4.Y - num8, 2)),
					new V2(Math.Round(v4.X - num7, 2), Math.Round(v4.Y + num8, 2)),
					new V2(Math.Round(v4.X + num7, 2), Math.Round(v4.Y + num8, 2))
				}
			};
			bolts.SyncSpecFromPoints();
			connectionModel_0.Bolts.Add(bolts);
			string_1 = $"Đã tạo bản bích {plate.Name} (PL{num:0}) và nhóm bu lông {bolts.Name} tại đầu {((PartBase)object_1).Name}.";
			return true;
		}
		return false;
	}

	public static bool U2nTPm78WNL(ConnectionModel connectionModel_0, object object_1, out string string_0)
	{
		string_0 = string.Empty;
		if (connectionModel_0 == null || object_1 == null || ((PlatePart)object_1).Outline.Count < 3)
		{
			return false;
		}
		V3 v = PartPlaneHelper.bT8TZpUt0cK(((PlatePart)object_1).Plane);
		double num = ((((PlatePart)object_1).Side != ThicknessSide.Center) ? 0.0 : (0.5 * ((PlatePart)object_1).Thickness));
		double num2 = double.MaxValue;
		string value = string.Empty;
		foreach (MemberPart member in connectionModel_0.Members)
		{
			PlaneFrame planeFrame2 = SolidPrimitiveBuilder.yBiTDCBDiDu(member);
			List<(double, string)> list = new List<(double, string)>();
			double num3 = V3.Dot(v, planeFrame2.V);
			if (!(Math.Abs(num3) <= 0.95))
			{
				double num4 = ((num3 < 0.0) ? (-1.0) : 1.0);
				double num5 = V3.Dot(member.Start, v);
				double num6 = 0.5 * member.H;
				list.Add((num5 + num4 * num6 + num, member.Name + " (+cánh)"));
				list.Add((num5 - num4 * num6 - num, member.Name + " (-cánh)"));
			}
			double num7 = V3.Dot(v, planeFrame2.U);
			if (!(Math.Abs(num7) <= 0.95))
			{
				double num8 = ((!(num7 < 0.0)) ? 1.0 : (-1.0));
				double num9 = V3.Dot(member.Start, v);
				double num10 = ((member.Profile != ProfileKind.Box && member.Profile != ProfileKind.Pipe) ? (0.5 * member.Tw) : (0.5 * member.B));
				double num11 = 0.5 * member.B;
				list.Add((num9 + num8 * num10 + num, member.Name + " (+bụng)"));
				list.Add((num9 - num8 * num10 - num, member.Name + " (-bụng)"));
				list.Add((num9 + num8 * num11 + num, member.Name + " (+mép cánh)"));
				list.Add((num9 - num8 * num11 - num, member.Name + " (-mép cánh)"));
			}
			double value2 = V3.Dot(v, planeFrame2.N);
			if (!(Math.Abs(value2) <= 0.95))
			{
				double num12 = V3.Dot(member.Start, v);
				double num13 = V3.Dot(member.End, v);
				list.Add((num12 - (double)Math.Sign(value2) * num, member.Name + " (đầu Start)"));
				list.Add((num13 + (double)Math.Sign(value2) * num, member.Name + " (đầu End)"));
			}
			foreach (var item in list)
			{
				double num14 = item.Item1 - ((PlatePart)object_1).Depth;
				if (Math.Abs(num14) <= 220.0 && Math.Abs(num14) < Math.Abs(num2))
				{
					num2 = num14;
					value = item.Item2;
				}
			}
		}
		if (!(Math.Abs(num2) <= 220.0) || !(Math.Abs(num2) >= 0.05))
		{
			string_0 = "Bản mã " + ((PartBase)object_1).Name + " đã áp sát mặt cấu kiện.";
			return false;
		}
		double depth = ((PlatePart)object_1).Depth;
		((PlatePart)object_1).Depth = Math.Round(((PlatePart)object_1).Depth + num2, 2);
		((PartBase)object_1).NotifyGeometryChanged();
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			if (bolt.Plane == ((PlatePart)object_1).Plane && Math.Abs(bolt.Depth - depth) <= ((PlatePart)object_1).Thickness + 5.0)
			{
				bolt.Depth = Math.Round(bolt.Depth + num2, 2);
				bolt.NotifyGeometryChanged();
			}
		}
		string_0 = $"Đã áp {((PartBase)object_1).Name} vào {value} (Depth = {((PlatePart)object_1).Depth:0.#} mm).";
		return true;
	}

	private static void jW3TPjPdoJX(ConnectionModel connectionModel_0, MemberPart memberPart_0, object object_1, double double_0, HashSet<PlatePart>? movedPlates, HashSet<BoltGroup>? movedBolts, HashSet<WeldPart>? movedWelds)
	{
		double num = 0.5 * (memberPart_0.StartZ + memberPart_0.EndZ);
		double num2 = 0.5 * memberPart_0.H;
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = SolidPrimitiveBuilder.yBiTDCBDiDu(memberPart_0);
		double length = memberPart_0.Length;
		memberPart_0.Start = new V3(memberPart_0.StartX, memberPart_0.StartY, Math.Round(memberPart_0.StartZ + double_0, 2));
		memberPart_0.End = new V3(memberPart_0.EndX, memberPart_0.EndY, Math.Round(memberPart_0.EndZ + double_0, 2));
		foreach (PlatePart plate in connectionModel_0.Plates)
		{
			if ((movedPlates == null || !movedPlates.Contains(plate)) && plate.Outline.Count >= 3)
			{
				SLSTPZooj3X(plate, memberPart_0.Start - new V3(0.0, 0.0, double_0), gLyLilTJsDWwSNMTopQU_, out var double_1, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
				if (uyKTPRSx7EO(double_1, double_2, 0.0, length) <= 35.0 && uyKTPRSx7EO(double_3, double_4, -0.5 * memberPart_0.B, 0.5 * memberPart_0.B) <= 40.0 && double_5 >= 0.0 - num2 - 45.0 && double_6 <= num2 + 45.0 && double_6 - double_5 <= memberPart_0.H + 30.0)
				{
					plate.Translate(new V3(0.0, 0.0, double_0));
					movedPlates?.Add(plate);
				}
			}
		}
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			if ((movedBolts == null || !movedBolts.Contains(bolt)) && bolt.Points.Count != 0)
			{
				WbuTPPr2usc(bolt, memberPart_0.Start - new V3(0.0, 0.0, double_0), gLyLilTJsDWwSNMTopQU_, out var double_7, out var double_8, out var double_9, out var double_10, out var double_11, out var double_12);
				if (uyKTPRSx7EO(double_7, double_8, 0.0, length) <= 35.0 && uyKTPRSx7EO(double_9, double_10, -0.5 * memberPart_0.B, 0.5 * memberPart_0.B) <= 50.0 && double_11 >= 0.0 - num2 - 35.0 && double_12 <= num2 + 35.0)
				{
					bolt.Translate(new V3(0.0, 0.0, double_0));
					movedBolts?.Add(bolt);
				}
			}
		}
		foreach (WeldPart weld in connectionModel_0.Welds)
		{
			if (movedWelds != null && movedWelds.Contains(weld))
			{
				continue;
			}
			double num3 = Math.Min(weld.StartZ, weld.EndZ);
			double num4 = Math.Max(weld.StartZ, weld.EndZ);
			if (num3 >= num - num2 - 25.0 && num4 <= num + num2 + 25.0)
			{
				double val = V3.Dot(weld.Start - (memberPart_0.Start - new V3(0.0, 0.0, double_0)), gLyLilTJsDWwSNMTopQU_.N);
				double val2 = V3.Dot(weld.End - (memberPart_0.Start - new V3(0.0, 0.0, double_0)), gLyLilTJsDWwSNMTopQU_.N);
				if (uyKTPRSx7EO(Math.Min(val, val2), Math.Max(val, val2), 0.0, length) <= 35.0)
				{
					weld.Translate(new V3(0.0, 0.0, double_0));
					movedWelds?.Add(weld);
				}
			}
		}
	}

	private static bool AFnTPNIjoAw(ConnectionModel connectionModel_0, MemberPart memberPart_0, MemberPart memberPart_1, PlaneFrame planeFrame_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, HashSet<PlatePart> hashSet_0, HashSet<BoltGroup> hashSet_1, HashSet<WeldPart> hashSet_2)
	{
		bool result = false;
		if (!(Math.Abs(double_4) <= 0.001) && Math.Abs(planeFrame_0.V.Z) > 0.95 && Math.Abs(memberPart_1.StartZ - memberPart_1.EndZ) < 1.0 && Math.Abs(memberPart_0.StartZ - memberPart_0.EndZ) < 1.0 && Math.Abs(memberPart_0.StartZ - memberPart_1.StartZ) > 3.0)
		{
			double num = ((planeFrame_0.V.Z < 0.0) ? (-1.0) : 1.0);
			double num2 = memberPart_1.StartZ + double_1 * num;
			double num3 = memberPart_1.StartZ - double_1 * num;
			double num4 = memberPart_0.StartZ + 0.5 * memberPart_0.H;
			double num5 = memberPart_0.StartZ - 0.5 * memberPart_0.H;
			double num6 = 0.0;
			if (!(Math.Abs(num4 - num2) > 35.0) || !(Math.Abs(num5 - num2) > 18.0))
			{
				num6 = double_4 * num;
			}
			else if (!(Math.Abs(num5 - num3) > 35.0) || Math.Abs(num4 - num3) <= 18.0)
			{
				num6 = (0.0 - double_4) * num;
			}
			if (Math.Abs(num6) > 0.001)
			{
				jW3TPjPdoJX(connectionModel_0, memberPart_0, memberPart_1, num6, hashSet_0, hashSet_1, hashSet_2);
				result = true;
			}
		}
		double val = V3.Dot(memberPart_0.Start - memberPart_1.Start, planeFrame_0.N);
		double val2 = V3.Dot(memberPart_0.End - memberPart_1.Start, planeFrame_0.N);
		if (uyKTPRSx7EO(Math.Min(val, val2), Math.Max(val, val2), 0.0, double_0) <= 100.0)
		{
			double num7 = V3.Dot(memberPart_0.Start - memberPart_1.Start, planeFrame_0.V);
			double num8 = V3.Dot(memberPart_0.End - memberPart_1.Start, planeFrame_0.V);
			double num9 = V3.Dot(memberPart_0.Start - memberPart_1.Start, planeFrame_0.U);
			double num10 = V3.Dot(memberPart_0.End - memberPart_1.Start, planeFrame_0.U);
			if (!(Math.Abs(double_4) <= 0.001) && Math.Abs(num9) <= double_2 + 120.0 && Math.Abs(num10) <= double_2 + 120.0)
			{
				if (Math.Abs(num7) < double_1 - 10.0 || !(Math.Abs(num7) <= double_1 + 95.0) || !(Math.Abs(num8) > Math.Abs(num7) + 50.0))
				{
					if (Math.Abs(num8) >= double_1 - 10.0 && Math.Abs(num8) <= double_1 + 95.0 && Math.Abs(num7) > Math.Abs(num8) + 50.0)
					{
						double num11;
						if (memberPart_1.Profile == ProfileKind.Angle)
						{
							num11 = 1.0;
						}
						else
						{
							num11 = ((num8 < 0.0) ? (-1.0) : 1.0);
						}
						V3 v = planeFrame_0.V * (num11 * double_4);
						memberPart_0.End = cJuTPbMRNHR(memberPart_0.End + v);
						if (!(V3.Distance(memberPart_0.Start, memberPart_0.End) >= 350.0))
						{
							memberPart_0.Start = cJuTPbMRNHR(memberPart_0.Start + v);
						}
						result = true;
					}
				}
				else
				{
					double num12;
					if (memberPart_1.Profile == ProfileKind.Angle)
					{
						num12 = 1.0;
					}
					else
					{
						num12 = ((num7 < 0.0) ? (-1.0) : 1.0);
					}
					V3 v2 = planeFrame_0.V * (num12 * double_4);
					memberPart_0.Start = cJuTPbMRNHR(memberPart_0.Start + v2);
					if (!(V3.Distance(memberPart_0.Start, memberPart_0.End) >= 350.0))
					{
						memberPart_0.End = cJuTPbMRNHR(memberPart_0.End + v2);
					}
					result = true;
				}
			}
			if ((!(Math.Abs(double_6) <= 0.001) || Math.Abs(double_5) > 0.001) && !(Math.Abs(num7) > double_1 + 120.0) && Math.Abs(num8) <= double_1 + 120.0)
			{
				if (Math.Abs(num10) <= Math.Abs(num9) + 50.0)
				{
					if (Math.Abs(num9) > Math.Abs(num10) + 50.0)
					{
						double num13 = 0.0;
						if (Math.Abs(num10) < Math.Max(0.0, double_3 - 6.0) || !(Math.Abs(num10) <= double_3 + 45.0))
						{
							if (!(Math.Abs(Math.Abs(num10) - double_2) > 55.0) && Math.Abs(num10) >= double_2 - 10.0)
							{
								num13 = ((num10 < 0.0) ? (-1.0) : 1.0) * double_5;
							}
						}
						else
						{
							num13 = ((num10 < 0.0) ? (-1.0) : 1.0) * double_6;
						}
						if (Math.Abs(num13) > 0.001)
						{
							memberPart_0.End = cJuTPbMRNHR(memberPart_0.End + planeFrame_0.U * num13);
							result = true;
						}
					}
				}
				else
				{
					double num14 = 0.0;
					if (Math.Abs(num9) < Math.Max(0.0, double_3 - 6.0) || !(Math.Abs(num9) <= double_3 + 45.0))
					{
						if (!(Math.Abs(Math.Abs(num9) - double_2) > 55.0) && Math.Abs(num9) >= double_2 - 10.0)
						{
							num14 = ((num9 < 0.0) ? (-1.0) : 1.0) * double_5;
						}
					}
					else
					{
						num14 = ((num9 < 0.0) ? (-1.0) : 1.0) * double_6;
					}
					if (Math.Abs(num14) > 0.001)
					{
						memberPart_0.Start = cJuTPbMRNHR(memberPart_0.Start + planeFrame_0.U * num14);
						result = true;
					}
				}
			}
			return result;
		}
		return result;
	}

	private static bool jCeTPcN6QSJ(PlatePart platePart_0, MemberPart memberPart_0, PlaneFrame planeFrame_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11)
	{
		if (platePart_0.Outline != null && platePart_0.Outline.Count >= 3)
		{
			SLSTPZooj3X(platePart_0, memberPart_0.Start, planeFrame_0, out var double_12, out var double_13, out var double_14, out var double_15, out var double_16, out var double_17);
			if (uyKTPRSx7EO(double_12, double_13, 0.0, double_0) <= 95.0)
			{
				if (uyKTPRSx7EO(double_14, double_15, 0.0 - double_5, double_5) <= 250.0)
				{
					V3 a = PartPlaneHelper.bT8TZpUt0cK(platePart_0.Plane);
					V3 a2 = PartPlaneHelper.yRxTZtIs2jy(platePart_0.Plane);
					V3 a3 = PartPlaneHelper.hgkTZzDFgQu(platePart_0.Plane);
					double num = V3.Dot(memberPart_0.Start, planeFrame_0.V);
					double num2 = V3.Dot(memberPart_0.Start, planeFrame_0.U);
					bool result = false;
					if (!(Math.Abs(double_7) <= 0.001) || Math.Abs(double_8) > 0.001 || Math.Abs(double_9) > 0.001)
					{
						double num3 = V3.Dot(a, planeFrame_0.V);
						if (Math.Abs(num3) <= 0.95)
						{
							int num4 = -1;
							double num5 = 1.0;
							if (Math.Abs(V3.Dot(a2, planeFrame_0.V)) <= 0.95)
							{
								if (!(Math.Abs(V3.Dot(a3, planeFrame_0.V)) <= 0.95))
								{
									num4 = 1;
									num5 = ((V3.Dot(a3, planeFrame_0.V) < 0.0) ? (-1.0) : 1.0);
								}
							}
							else
							{
								num4 = 0;
								num5 = ((V3.Dot(a2, planeFrame_0.V) < 0.0) ? (-1.0) : 1.0);
							}
							if (num4 >= 0)
							{
								if (!(double_16 >= double_2 - 6.0) || double_16 > double_2 + 95.0)
								{
									if (double_17 > 0.0 - double_2 + 6.0 || !(double_17 >= 0.0 - double_2 - 95.0))
									{
										if (double_16 < -30.0 || !(double_16 <= double_2 - 10.0) || !(double_17 > double_2 + 15.0))
										{
											if (double_17 > 30.0 || !(double_17 >= 0.0 - double_2 + 10.0) || !(double_16 < 0.0 - double_2 - 15.0))
											{
												if (double_16 < 0.0 - double_2 - 2.0 || !(double_17 <= double_2 + 2.0) || !(uyKTPRSx7EO(double_12, double_13, 0.0, double_0) <= 25.0))
												{
													if (double_16 <= 0.0 - double_3 + 25.0 && double_17 >= double_3 - 25.0 && uyKTPRSx7EO(double_12, double_13, 0.0, double_0) <= 45.0)
													{
														double num6 = Math.Max(15.0, double_3 - 35.0);
														for (int i = 0; i < platePart_0.Outline.Count; i++)
														{
															double num7 = ((num4 == 0) ? platePart_0.Outline[i].X : platePart_0.Outline[i].Y) * num5 - num;
															if (num7 < num6)
															{
																if (!(num7 > 0.0 - num6))
																{
																	N0xTPDPem0w(platePart_0.Outline, i, num4, (0.0 - double_7) * num5);
																	result = true;
																}
															}
															else
															{
																N0xTPDPem0w(platePart_0.Outline, i, num4, double_7 * num5);
																result = true;
															}
														}
													}
												}
												else
												{
													double num8 = Math.Max(10.0, double_3 - 40.0);
													for (int j = 0; j < platePart_0.Outline.Count; j++)
													{
														double num9 = ((num4 != 0) ? platePart_0.Outline[j].Y : platePart_0.Outline[j].X) * num5 - num;
														if (num9 < num8)
														{
															if (!(num9 > 0.0 - num8))
															{
																N0xTPDPem0w(platePart_0.Outline, j, num4, (0.0 - double_8) * num5);
																result = true;
															}
														}
														else
														{
															N0xTPDPem0w(platePart_0.Outline, j, num4, double_8 * num5);
															result = true;
														}
													}
												}
											}
											else
											{
												for (int k = 0; k < platePart_0.Outline.Count; k++)
												{
													if (((num4 != 0) ? platePart_0.Outline[k].Y : platePart_0.Outline[k].X) * num5 - num <= 0.0 - double_2 + 15.0)
													{
														N0xTPDPem0w(platePart_0.Outline, k, num4, (0.0 - double_7) * num5);
														result = true;
													}
												}
											}
										}
										else
										{
											for (int l = 0; l < platePart_0.Outline.Count; l++)
											{
												if (((num4 == 0) ? platePart_0.Outline[l].X : platePart_0.Outline[l].Y) * num5 - num >= double_2 - 15.0)
												{
													N0xTPDPem0w(platePart_0.Outline, l, num4, double_7 * num5);
													result = true;
												}
											}
										}
									}
									else
									{
										g57TPJRig6T(platePart_0.Outline, num4, (0.0 - double_7) * num5);
										result = true;
									}
								}
								else
								{
									g57TPJRig6T(platePart_0.Outline, num4, double_7 * num5);
									result = true;
								}
							}
						}
						else
						{
							double num10 = ((num3 < 0.0) ? (-1.0) : 1.0);
							double num11 = platePart_0.Depth * num10 - num;
							double num12 = Math.Abs(num11);
							double num13 = ((num11 < 0.0) ? (-1.0) : 1.0);
							double num14 = 0.0;
							if (Math.Abs(num12 - double_4) > Math.Max(3.5, 0.45 * double_1) || !(Math.Abs(num12 - double_2) > 1.5))
							{
								if (Math.Abs(num12 - double_3) > 3.5 || !(Math.Abs(num12 - double_2) > 1.5))
								{
									if (!(num12 < double_2 - 6.0) && num12 <= double_2 + 75.0)
									{
										num14 = num13 * double_7;
									}
								}
								else
								{
									num14 = num13 * double_8;
								}
							}
							else
							{
								num14 = num13 * double_9;
							}
							if (Math.Abs(num14) > 0.001)
							{
								platePart_0.Depth = Math.Round(platePart_0.Depth + num14 * num10, 2);
								result = true;
							}
						}
					}
					if (!(Math.Abs(double_10) <= 0.001) || Math.Abs(double_11) > 0.001)
					{
						double num15 = V3.Dot(a, planeFrame_0.U);
						if (Math.Abs(num15) <= 0.95)
						{
							int num16 = -1;
							double num17 = 1.0;
							if (Math.Abs(V3.Dot(a2, planeFrame_0.U)) <= 0.95)
							{
								if (!(Math.Abs(V3.Dot(a3, planeFrame_0.U)) <= 0.95))
								{
									num16 = 1;
									num17 = ((!(V3.Dot(a3, planeFrame_0.U) < 0.0)) ? 1.0 : (-1.0));
								}
							}
							else
							{
								num16 = 0;
								num17 = ((!(V3.Dot(a2, planeFrame_0.U) < 0.0)) ? 1.0 : (-1.0));
							}
							if (num16 >= 0 && uyKTPRSx7EO(double_12, double_13, 0.0, double_0) <= 40.0 && double_16 >= 0.0 - double_2 - 220.0 && double_17 <= double_2 + 220.0)
							{
								if (double_14 < double_5 - 6.0 || !(double_14 <= double_5 + 85.0) || !(Math.Abs(double_10) > 0.001))
								{
									if (double_15 > 0.0 - double_5 + 6.0 || !(double_15 >= 0.0 - double_5 - 85.0) || !(Math.Abs(double_10) > 0.001))
									{
										if (double_14 < double_6 - 3.5 || !(double_14 <= double_6 + 18.0) || !(double_15 > double_6 + 20.0))
										{
											if (double_15 > 0.0 - double_6 + 3.5 || !(double_15 >= 0.0 - double_6 - 18.0) || !(double_14 < 0.0 - double_6 - 20.0))
											{
												if (Math.Abs(double_10) > 0.001 && double_14 <= 0.0 - double_5 + 15.0 && double_15 >= double_5 - 15.0)
												{
													double num18 = Math.Max(10.0, double_5 - 30.0);
													for (int m = 0; m < platePart_0.Outline.Count; m++)
													{
														double num19 = ((num16 != 0) ? platePart_0.Outline[m].Y : platePart_0.Outline[m].X) * num17 - num2;
														if (num19 < num18)
														{
															if (!(num19 > 0.0 - num18))
															{
																N0xTPDPem0w(platePart_0.Outline, m, num16, (0.0 - double_10) * num17);
																result = true;
															}
														}
														else
														{
															N0xTPDPem0w(platePart_0.Outline, m, num16, double_10 * num17);
															result = true;
														}
													}
												}
											}
											else
											{
												for (int n = 0; n < platePart_0.Outline.Count; n++)
												{
													double num20 = ((num16 != 0) ? platePart_0.Outline[n].Y : platePart_0.Outline[n].X) * num17 - num2;
													if (num20 < 0.0 - (double_6 + 30.0) || !(Math.Abs(double_11) > 0.001))
													{
														if (!(num20 > 0.0 - double_5 + 15.0) && Math.Abs(double_10) > 0.001)
														{
															N0xTPDPem0w(platePart_0.Outline, n, num16, (0.0 - double_10) * num17);
															result = true;
														}
													}
													else
													{
														N0xTPDPem0w(platePart_0.Outline, n, num16, (0.0 - double_11) * num17);
														result = true;
													}
												}
											}
										}
										else
										{
											for (int num21 = 0; num21 < platePart_0.Outline.Count; num21++)
											{
												double num22 = ((num16 == 0) ? platePart_0.Outline[num21].X : platePart_0.Outline[num21].Y) * num17 - num2;
												if (num22 > double_6 + 30.0 || !(Math.Abs(double_11) > 0.001))
												{
													if (!(num22 < double_5 - 15.0) && Math.Abs(double_10) > 0.001)
													{
														N0xTPDPem0w(platePart_0.Outline, num21, num16, double_10 * num17);
														result = true;
													}
												}
												else
												{
													N0xTPDPem0w(platePart_0.Outline, num21, num16, double_11 * num17);
													result = true;
												}
											}
										}
									}
									else
									{
										g57TPJRig6T(platePart_0.Outline, num16, (0.0 - double_10) * num17);
										result = true;
									}
								}
								else
								{
									g57TPJRig6T(platePart_0.Outline, num16, double_10 * num17);
									result = true;
								}
							}
						}
						else
						{
							double num23 = ((!(num15 < 0.0)) ? 1.0 : (-1.0));
							double num24 = platePart_0.Depth * num23 - num2;
							double num25 = Math.Abs(num24);
							double num26 = ((num24 < 0.0) ? (-1.0) : 1.0);
							double num27 = 0.0;
							if (!(Math.Abs(num25 - double_6) <= 5.5) || !(num25 > 0.2))
							{
								if (num25 >= double_5 - 6.0 && num25 <= double_5 + 55.0)
								{
									num27 = num26 * double_10;
								}
							}
							else
							{
								num27 = num26 * double_11;
							}
							if (Math.Abs(num27) > 0.001)
							{
								platePart_0.Depth = Math.Round(platePart_0.Depth + num27 * num23, 2);
								result = true;
							}
						}
					}
					return result;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool qf7TPToAJab(BoltGroup boltGroup_0, MemberPart memberPart_0, PlaneFrame planeFrame_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		if (boltGroup_0.Points == null || boltGroup_0.Points.Count == 0)
		{
			return false;
		}
		WbuTPPr2usc(boltGroup_0, memberPart_0.Start, planeFrame_0, out var double_8, out var double_9, out var double_10, out var double_11, out var double_12, out var double_13);
		if (uyKTPRSx7EO(double_8, double_9, 0.0, double_0) <= 95.0)
		{
			if (uyKTPRSx7EO(double_10, double_11, 0.0 - double_3, double_3) <= 250.0)
			{
				V3 a = PartPlaneHelper.bT8TZpUt0cK(boltGroup_0.Plane);
				V3 a2 = PartPlaneHelper.yRxTZtIs2jy(boltGroup_0.Plane);
				V3 a3 = PartPlaneHelper.hgkTZzDFgQu(boltGroup_0.Plane);
				double ixRhZiETnyR = V3.Dot(memberPart_0.Start, planeFrame_0.V);
				double num = V3.Dot(memberPart_0.Start, planeFrame_0.U);
				bool result = false;
				if (Math.Abs(double_5) > 0.001)
				{
					double num2 = V3.Dot(a, planeFrame_0.V);
					if (Math.Abs(num2) <= 0.95)
					{
						int Dj6hZePRwQS = -1;
						double J6chZlfI00n = 1.0;
						if (Math.Abs(V3.Dot(a2, planeFrame_0.V)) <= 0.95)
						{
							if (!(Math.Abs(V3.Dot(a3, planeFrame_0.V)) <= 0.95))
							{
								Dj6hZePRwQS = 1;
								J6chZlfI00n = ((V3.Dot(a3, planeFrame_0.V) < 0.0) ? (-1.0) : 1.0);
							}
						}
						else
						{
							Dj6hZePRwQS = 0;
							J6chZlfI00n = ((V3.Dot(a2, planeFrame_0.V) < 0.0) ? (-1.0) : 1.0);
						}
						if (Dj6hZePRwQS >= 0)
						{
							if (!(double_12 >= double_1 - 10.0) || !(double_12 <= double_1 + 160.0))
							{
								if (double_13 > 0.0 - double_1 + 10.0 || !(double_13 >= 0.0 - double_1 - 160.0))
								{
									if (!(double_12 > 0.0 - (double_2 - 65.0)) && double_13 >= double_2 - 65.0 && uyKTPRSx7EO(double_8, double_9, 0.0, double_0) <= 55.0)
									{
										double num3 = boltGroup_0.Points.Select((V2 pt) => Math.Abs(((Dj6hZePRwQS == 0) ? pt.X : pt.Y) * J6chZlfI00n - ixRhZiETnyR)).Min();
										double num4 = Math.Max(30.0, double_2 - 75.0);
										if (!(num3 < num4) || boltGroup_0.IsAnchorBolt)
										{
											double num5 = (boltGroup_0.IsAnchorBolt ? Math.Max(20.0, 0.35 * double_1) : num4);
											for (int num6 = 0; num6 < boltGroup_0.Points.Count; num6++)
											{
												double num7 = ((Dj6hZePRwQS == 0) ? boltGroup_0.Points[num6].X : boltGroup_0.Points[num6].Y) * J6chZlfI00n - ixRhZiETnyR;
												if (num7 < num5)
												{
													if (num7 <= 0.0 - num5)
													{
														N0xTPDPem0w(boltGroup_0.Points, num6, Dj6hZePRwQS, (0.0 - double_5) * J6chZlfI00n);
														result = true;
													}
												}
												else
												{
													N0xTPDPem0w(boltGroup_0.Points, num6, Dj6hZePRwQS, double_5 * J6chZlfI00n);
													result = true;
												}
											}
										}
									}
								}
								else
								{
									g57TPJRig6T(boltGroup_0.Points, Dj6hZePRwQS, (0.0 - double_5) * J6chZlfI00n);
									result = true;
								}
							}
							else
							{
								g57TPJRig6T(boltGroup_0.Points, Dj6hZePRwQS, double_5 * J6chZlfI00n);
								result = true;
							}
						}
					}
					else
					{
						double num8 = ((!(num2 < 0.0)) ? 1.0 : (-1.0));
						double num9 = boltGroup_0.Depth * num8 - ixRhZiETnyR;
						double num10 = Math.Abs(num9);
						if (num10 >= double_1 - 18.0 && num10 <= double_1 + 75.0)
						{
							double num11 = ((num9 < 0.0) ? (-1.0) : 1.0);
							boltGroup_0.Depth = Math.Round(boltGroup_0.Depth + num11 * double_5 * num8, 2);
							result = true;
						}
					}
				}
				if (!(Math.Abs(double_6) <= 0.001) || Math.Abs(double_7) > 0.001)
				{
					double num12 = V3.Dot(a, planeFrame_0.U);
					if (Math.Abs(num12) <= 0.95)
					{
						if (!(Math.Abs(double_6) <= 0.001))
						{
							int num13 = -1;
							double num14 = 1.0;
							if (!(Math.Abs(V3.Dot(a2, planeFrame_0.U)) <= 0.95))
							{
								num13 = 0;
								num14 = ((V3.Dot(a2, planeFrame_0.U) < 0.0) ? (-1.0) : 1.0);
							}
							else if (Math.Abs(V3.Dot(a3, planeFrame_0.U)) > 0.95)
							{
								num13 = 1;
								num14 = ((V3.Dot(a3, planeFrame_0.U) < 0.0) ? (-1.0) : 1.0);
							}
							if (num13 >= 0 && uyKTPRSx7EO(double_8, double_9, 0.0, double_0) <= 55.0)
							{
								if (double_10 < double_3 - 15.0 || !(double_10 <= double_3 + 160.0))
								{
									if (double_11 > 0.0 - double_3 + 15.0 || !(double_11 >= 0.0 - double_3 - 160.0))
									{
										if (boltGroup_0.IsAnchorBolt || (double_10 <= 0.0 - double_3 + 10.0 && double_11 >= double_3 - 10.0))
										{
											double num15 = Math.Max(25.0, double_3 - 35.0);
											for (int num16 = 0; num16 < boltGroup_0.Points.Count; num16++)
											{
												double num17 = ((num13 == 0) ? boltGroup_0.Points[num16].X : boltGroup_0.Points[num16].Y) * num14 - num;
												if (num17 < num15)
												{
													if (num17 <= 0.0 - num15)
													{
														N0xTPDPem0w(boltGroup_0.Points, num16, num13, (0.0 - double_6) * num14);
														result = true;
													}
												}
												else
												{
													N0xTPDPem0w(boltGroup_0.Points, num16, num13, double_6 * num14);
													result = true;
												}
											}
										}
									}
									else
									{
										g57TPJRig6T(boltGroup_0.Points, num13, (0.0 - double_6) * num14);
										result = true;
									}
								}
								else
								{
									g57TPJRig6T(boltGroup_0.Points, num13, double_6 * num14);
									result = true;
								}
							}
						}
					}
					else
					{
						double num18 = ((num12 < 0.0) ? (-1.0) : 1.0);
						double num19 = boltGroup_0.Depth * num18 - num;
						double num20 = Math.Abs(num19);
						double num21 = ((!(num19 < 0.0)) ? 1.0 : (-1.0));
						if (Math.Abs(num20 - double_4) <= 18.0 && !(num20 <= 0.2) && Math.Abs(double_7) > 0.001)
						{
							boltGroup_0.Depth = Math.Round(boltGroup_0.Depth + num21 * double_7 * num18, 2);
							result = true;
						}
						else if (num20 >= double_3 - 15.0 && num20 <= double_3 + 55.0 && Math.Abs(double_6) > 0.001)
						{
							boltGroup_0.Depth = Math.Round(boltGroup_0.Depth + num21 * double_6 * num18, 2);
							result = true;
						}
					}
				}
				return result;
			}
			return false;
		}
		return false;
	}

	private static bool iWJTP3dntk3(WeldPart weldPart_0, MemberPart memberPart_0, PlaneFrame planeFrame_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10)
	{
		double val = V3.Dot(weldPart_0.Start - memberPart_0.Start, planeFrame_0.N);
		double val2 = V3.Dot(weldPart_0.End - memberPart_0.Start, planeFrame_0.N);
		if (uyKTPRSx7EO(Math.Min(val, val2), Math.Max(val, val2), 0.0, double_0) <= 95.0)
		{
			double num = V3.Dot(weldPart_0.Start - memberPart_0.Start, planeFrame_0.V);
			double num2 = V3.Dot(weldPart_0.End - memberPart_0.Start, planeFrame_0.V);
			double num3 = V3.Dot(weldPart_0.Start - memberPart_0.Start, planeFrame_0.U);
			double num4 = V3.Dot(weldPart_0.End - memberPart_0.Start, planeFrame_0.U);
			if (uyKTPRSx7EO(Math.Min(num3, num4), Math.Max(num3, num4), 0.0 - double_4, double_4) <= 250.0)
			{
				V3 start = weldPart_0.Start;
				V3 end = weldPart_0.End;
				bool flag = false;
				if (!(Math.Abs(double_6) <= 0.001) || Math.Abs(double_7) > 0.001 || Math.Abs(double_8) > 0.001)
				{
					double num5 = Math.Min(num, num2);
					double num6 = Math.Max(num, num2);
					if (num5 < double_1 - 6.0 || !(num5 <= double_1 + 90.0))
					{
						if (num6 > 0.0 - double_1 + 6.0 || !(num6 >= 0.0 - double_1 - 90.0))
						{
							if (Math.Abs(num - num2) >= 2.0 || !(Math.Abs(Math.Abs(num) - double_3) <= 6.0))
							{
								if (!(num5 < 0.0 - double_1 - 5.0) && num6 <= double_1 + 5.0)
								{
									double num7 = Math.Max(10.0, double_2 - 35.0);
									if (!(Math.Abs(num) < num7))
									{
										start += planeFrame_0.V * (((num < 0.0) ? (-1.0) : 1.0) * double_7);
										flag = true;
									}
									if (Math.Abs(num2) >= num7)
									{
										end += planeFrame_0.V * (((num2 < 0.0) ? (-1.0) : 1.0) * double_7);
										flag = true;
									}
								}
							}
							else
							{
								double num8 = ((num < 0.0) ? (-1.0) : 1.0);
								start += planeFrame_0.V * (num8 * double_8);
								end += planeFrame_0.V * (num8 * double_8);
								flag = true;
							}
						}
						else
						{
							start -= planeFrame_0.V * double_6;
							end -= planeFrame_0.V * double_6;
							flag = true;
						}
					}
					else
					{
						start += planeFrame_0.V * double_6;
						end += planeFrame_0.V * double_6;
						flag = true;
					}
				}
				if (!(Math.Abs(double_10) <= 0.001) || Math.Abs(double_9) > 0.001)
				{
					if (Math.Abs(Math.Abs(num3) - double_5) > 18.0 || !(Math.Abs(num3) > 0.2))
					{
						if (!(Math.Abs(Math.Abs(num3) - double_4) > 18.0))
						{
							start += planeFrame_0.U * (((num3 < 0.0) ? (-1.0) : 1.0) * double_9);
							flag = true;
						}
					}
					else
					{
						start += planeFrame_0.U * (((num3 < 0.0) ? (-1.0) : 1.0) * double_10);
						flag = true;
					}
					if (Math.Abs(Math.Abs(num4) - double_5) > 18.0 || !(Math.Abs(num4) > 0.2))
					{
						if (!(Math.Abs(Math.Abs(num4) - double_4) > 18.0))
						{
							end += planeFrame_0.U * (((num4 < 0.0) ? (-1.0) : 1.0) * double_9);
							flag = true;
						}
					}
					else
					{
						end += planeFrame_0.U * (((num4 < 0.0) ? (-1.0) : 1.0) * double_10);
						flag = true;
					}
				}
				if (flag)
				{
					weldPart_0.Start = cJuTPbMRNHR(start);
					weldPart_0.End = cJuTPbMRNHR(end);
				}
				return flag;
			}
			return false;
		}
		return false;
	}

	private static void SLSTPZooj3X(PlatePart platePart_0, V3 v3_0, PlaneFrame planeFrame_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double num = double.MaxValue;
		double_4 = double.MaxValue;
		double num2 = num;
		num = double.MaxValue;
		double_2 = num2;
		double_0 = num;
		num = double.MinValue;
		double_5 = double.MinValue;
		double num3 = num;
		num = double.MinValue;
		double_3 = num3;
		double_1 = num;
		foreach (V2 item in platePart_0.Outline)
		{
			V3 a = PartPlaneHelper.CspTPVf2uGx(platePart_0.Plane, item, platePart_0.Depth) - v3_0;
			double num4 = V3.Dot(a, planeFrame_0.N);
			double num5 = V3.Dot(a, planeFrame_0.U);
			double num6 = V3.Dot(a, planeFrame_0.V);
			if (!(num4 >= double_0))
			{
				double_0 = num4;
			}
			if (!(num4 <= double_1))
			{
				double_1 = num4;
			}
			if (!(num5 >= double_2))
			{
				double_2 = num5;
			}
			if (!(num5 <= double_3))
			{
				double_3 = num5;
			}
			if (!(num6 >= double_4))
			{
				double_4 = num6;
			}
			if (num6 > double_5)
			{
				double_5 = num6;
			}
		}
	}

	private static void WbuTPPr2usc(BoltGroup boltGroup_0, V3 v3_0, PlaneFrame planeFrame_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double num = double.MaxValue;
		double_4 = double.MaxValue;
		double num2 = num;
		num = double.MaxValue;
		double_2 = num2;
		double_0 = num;
		num = double.MinValue;
		double_5 = double.MinValue;
		double num3 = num;
		num = double.MinValue;
		double_3 = num3;
		double_1 = num;
		foreach (V2 point in boltGroup_0.Points)
		{
			V3 a = PartPlaneHelper.CspTPVf2uGx(boltGroup_0.Plane, point, boltGroup_0.Depth) - v3_0;
			double num4 = V3.Dot(a, planeFrame_0.N);
			double num5 = V3.Dot(a, planeFrame_0.U);
			double num6 = V3.Dot(a, planeFrame_0.V);
			if (!(num4 >= double_0))
			{
				double_0 = num4;
			}
			if (!(num4 <= double_1))
			{
				double_1 = num4;
			}
			if (!(num5 >= double_2))
			{
				double_2 = num5;
			}
			if (!(num5 <= double_3))
			{
				double_3 = num5;
			}
			if (!(num6 >= double_4))
			{
				double_4 = num6;
			}
			if (num6 > double_5)
			{
				double_5 = num6;
			}
		}
	}

	private static double uyKTPRSx7EO(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_1 >= double_2)
		{
			if (double_0 <= double_3)
			{
				return 0.0;
			}
			return double_0 - double_3;
		}
		return double_2 - double_1;
	}

	private static void g57TPJRig6T(List<V2> list_0, int int_0, double double_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			N0xTPDPem0w(list_0, i, int_0, double_0);
		}
	}

	private static void N0xTPDPem0w(List<V2> list_0, int int_0, int int_1, double double_0)
	{
		V2 v = list_0[int_0];
		list_0[int_0] = ((int_1 != 0) ? new V2(v.X, Math.Round(v.Y + double_0, 2)) : new V2(Math.Round(v.X + double_0, 2), v.Y));
	}

	private static V3 cJuTPbMRNHR(V3 v3_0)
	{
		return new V3(Math.Round(v3_0.X, 2), Math.Round(v3_0.Y, 2), Math.Round(v3_0.Z, 2));
	}

	internal static bool gKlG5srxiQD6Rtiwwv7r()
	{
		return sr8DdhrxCTZ7LQ6gZxlL == null;
	}
}
