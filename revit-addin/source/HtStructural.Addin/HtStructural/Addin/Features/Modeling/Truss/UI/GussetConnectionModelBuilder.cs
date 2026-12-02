using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.Truss.Models;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class GussetConnectionModelBuilder
{
	public sealed class m7NoqHJvI8bk8HEYO4lD
	{
		[CompilerGenerated]
		private string WCtJvyBUMv5 = string.Empty;

		[CompilerGenerated]
		private int QURJvS3xKuW;

		[CompilerGenerated]
		private string F6kJvWMpeqi = string.Empty;

		[CompilerGenerated]
		private double tuXJv8a4SC3;

		[CompilerGenerated]
		private double w5ZJv5f49jB;

		[CompilerGenerated]
		private double F3JJvumLKNK;

		[CompilerGenerated]
		private double wgKJv15NIwY;

		[CompilerGenerated]
		private double RfVJv7htccY;

		internal static object PM6Dd9fVs7XEfpMiar6v;

		public string MemberPartId
		{
			[CompilerGenerated]
			get
			{
				return WCtJvyBUMv5;
			}
			[CompilerGenerated]
			set
			{
				WCtJvyBUMv5 = value;
			}
		}

		public int TrussMemberId
		{
			[CompilerGenerated]
			get
			{
				return QURJvS3xKuW;
			}
			[CompilerGenerated]
			set
			{
				QURJvS3xKuW = value;
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return F6kJvWMpeqi;
			}
			[CompilerGenerated]
			set
			{
				F6kJvWMpeqi = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return tuXJv8a4SC3;
			}
			[CompilerGenerated]
			set
			{
				tuXJv8a4SC3 = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return w5ZJv5f49jB;
			}
			[CompilerGenerated]
			set
			{
				w5ZJv5f49jB = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return F3JJvumLKNK;
			}
			[CompilerGenerated]
			set
			{
				F3JJvumLKNK = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return wgKJv15NIwY;
			}
			[CompilerGenerated]
			set
			{
				wgKJv15NIwY = value;
			}
		}

		public double Gap
		{
			[CompilerGenerated]
			get
			{
				return RfVJv7htccY;
			}
			[CompilerGenerated]
			set
			{
				RfVJv7htccY = value;
			}
		}

		public bool IsDoubleAngle => string.Equals(Category, "LL_DOUBLE_ANGLE", StringComparison.OrdinalIgnoreCase);

		public bool IsSingleAngle => string.Equals(Category, "L_ANGLE", StringComparison.OrdinalIgnoreCase);

		internal static bool NeelJBfVHsHL8AnngiIY()
		{
			return PM6Dd9fVs7XEfpMiar6v == null;
		}
	}

	private static readonly Dictionary<string, m7NoqHJvI8bk8HEYO4lD> bOvlmAqd4E6;

	private static object qHwtPsQvkMwBUM3ThNvh;

	public static m7NoqHJvI8bk8HEYO4lD? qyUlm5d7ha0(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		lock (bOvlmAqd4E6)
		{
			m7NoqHJvI8bk8HEYO4lD value;
			return (!bOvlmAqd4E6.TryGetValue(string_0, out value)) ? null : value;
		}
	}

	private static void f3tlmuTuD0Y(m7NoqHJvI8bk8HEYO4lD m7NoqHJvI8bk8HEYO4lD_0)
	{
		if (m7NoqHJvI8bk8HEYO4lD_0 == null || string.IsNullOrEmpty(m7NoqHJvI8bk8HEYO4lD_0.MemberPartId))
		{
			return;
		}
		lock (bOvlmAqd4E6)
		{
			bOvlmAqd4E6[m7NoqHJvI8bk8HEYO4lD_0.MemberPartId] = m7NoqHJvI8bk8HEYO4lD_0;
		}
	}

	public static ConnectionModel x3klm1iOg90(TrussNodeData trussNodeData_0, IList<TrussMemberData> ilist_0, IList<TrussNodeData> ilist_1, GussetJointConfig gussetJointConfig_0, IDictionary<int, string>? markByMemberId = null, string? plateMark = null, int int_0 = 10, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true)
	{
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		string value = (string.IsNullOrWhiteSpace(plateMark) ? $"BM{trussNodeData_0?.Id ?? 1}" : plateMark);
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = ((trussNodeData_0 == null) ? "CHI TIẾT NÚT DÀN" : $"CHI TIẾT NÚT J{trussNodeData_0.Id} ({value})")
		};
		if (trussNodeData_0 == null || ilist_0 == null || ilist_1 == null)
		{
			return connectionModel;
		}
		GussetPlateCalculator gussetPlateCalculator2 = new GussetPlateCalculator();
		GussetJointConfig gussetJointConfig = gussetJointConfig_0;
		if (gussetJointConfig == null || gussetJointConfig.MemberConnections == null || gussetJointConfig.MemberConnections.Count == 0)
		{
			gussetJointConfig = gussetPlateCalculator2.Aj8lM34q14O(trussNodeData_0, ilist_0.ToList(), ilist_1.ToList(), gussetJointConfig_0 ?? new GussetJointConfig());
		}
		double num = ((gussetJointConfig.PlateThickness <= 0.0) ? 10.0 : gussetJointConfig.PlateThickness);
		double num2 = Math.Max(6.0, Math.Round(num * 0.6));
		if (gussetJointConfig.PolygonPoints != null && gussetJointConfig.PolygonPoints.Count >= 3)
		{
			List<V2> outline = gussetJointConfig.PolygonPoints.Select((Point p) => new V2(p.X, p.Y)).ToList();
			PlatePart item = new PlatePart
			{
				Id = $"BM_{trussNodeData_0.Id}",
				Name = $"{value} (PL{num:0})",
				Plane = PartPlane.XZ,
				Depth = 0.0,
				Thickness = num,
				Side = ThicknessSide.Center,
				Outline = outline
			};
			connectionModel.Plates.Add(item);
		}
		Dictionary<int, TrussMemberData> dictionary = ilist_0.ToDictionary((TrussMemberData m) => m.Id);
		List<GussetMemberInfo> list = gussetJointConfig.MemberConnections ?? new List<GussetMemberInfo>();
		HashSet<int> hashSet = new HashSet<int>();
		double num3 = ((gussetJointConfig.PolygonPoints != null && gussetJointConfig.PolygonPoints.Count > 0) ? gussetJointConfig.PolygonPoints.Min((Point p) => p.Y) : (-80.0));
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			if (hashSet.Contains(num4))
			{
				continue;
			}
			GussetMemberInfo gussetMemberInfo = list[num4];
			dictionary.TryGetValue(gussetMemberInfo.MemberId, out var value2);
			SteelProfile steelProfile = value2?.Profile;
			bool flag = gussetMemberInfo.MemberType == TrussMemberType.TopChord || gussetMemberInfo.MemberType == TrussMemberType.BottomChord;
			Point val = gussetMemberInfo.EndPoint;
			double x = val.X;
			val = gussetMemberInfo.StartPoint;
			double num5 = x - val.X;
			val = gussetMemberInfo.EndPoint;
			double y = val.Y;
			val = gussetMemberInfo.StartPoint;
			double num6 = y - val.Y;
			double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			if (num7 < 0.001)
			{
				continue;
			}
			double num8 = num5 / num7;
			double num9 = num6 / num7;
			int num10 = -1;
			if (flag && gussetMemberInfo.SetbackMm <= 1.0)
			{
				for (int num11 = num4 + 1; num11 < list.Count; num11++)
				{
					if (hashSet.Contains(num11))
					{
						continue;
					}
					GussetMemberInfo gussetMemberInfo2 = list[num11];
					if ((gussetMemberInfo2.MemberType != TrussMemberType.TopChord && gussetMemberInfo2.MemberType != TrussMemberType.BottomChord) || gussetMemberInfo2.SetbackMm > 1.0)
					{
						continue;
					}
					val = gussetMemberInfo2.EndPoint;
					double x2 = val.X;
					val = gussetMemberInfo2.StartPoint;
					double num12 = x2 - val.X;
					val = gussetMemberInfo2.EndPoint;
					double y2 = val.Y;
					val = gussetMemberInfo2.StartPoint;
					double num13 = y2 - val.Y;
					double num14 = Math.Sqrt(num12 * num12 + num13 * num13);
					if (!(num14 < 0.001))
					{
						double num15 = num12 / num14;
						double num16 = num13 / num14;
						if (num8 * num15 + num9 * num16 < -0.985 && string.Equals(gussetMemberInfo.ProfileName, gussetMemberInfo2.ProfileName, StringComparison.OrdinalIgnoreCase))
						{
							num10 = num11;
							break;
						}
					}
				}
			}
			string text = ((markByMemberId != null && markByMemberId.TryGetValue(gussetMemberInfo.MemberId, out var value3) && !string.IsNullOrWhiteSpace(value3)) ? value3 : (kyolmojjqLf(gussetMemberInfo.MemberType) + gussetMemberInfo.MemberId));
			string text2 = $"N{trussNodeData_0.Id}_M{gussetMemberInfo.MemberId}_{num4}";
			string name = (string.IsNullOrWhiteSpace(gussetMemberInfo.ProfileName) ? text : (text + " (" + gussetMemberInfo.ProfileName + ")"));
			double num17;
			if (gussetMemberInfo.ProfileHeight <= 0.0)
			{
				num17 = ((steelProfile != null && !(steelProfile.Height <= 0.0)) ? steelProfile.Height : 80.0);
			}
			else
			{
				num17 = gussetMemberInfo.ProfileHeight;
			}
			double num18;
			if (gussetMemberInfo.ProfileWidth <= 0.0)
			{
				num18 = ((steelProfile != null && !(steelProfile.Width <= 0.0)) ? steelProfile.Width : num17);
			}
			else
			{
				num18 = gussetMemberInfo.ProfileWidth;
			}
			double num19 = ((steelProfile != null && !(steelProfile.WebThickness <= 0.0)) ? steelProfile.WebThickness : Math.Max(5.0, Math.Round(num17 * 0.08)));
			double num20 = ((steelProfile != null && !(steelProfile.FlangeThickness <= 0.0)) ? steelProfile.FlangeThickness : num19);
			object obj;
			if (!string.IsNullOrWhiteSpace(gussetMemberInfo.ProfileCategory))
			{
				obj = gussetMemberInfo.ProfileCategory;
			}
			else
			{
				if (steelProfile != null)
				{
					obj = steelProfile.Category;
					if (obj != null)
					{
						goto IL_0538;
					}
				}
				else
				{
					obj = null;
				}
				obj = "LL_DOUBLE_ANGLE";
			}
			goto IL_0538;
			IL_0538:
			string text3 = (string)obj;
			double gap = Math.Max(num, (steelProfile != null && !(steelProfile.Gap <= 0.0)) ? steelProfile.Gap : num);
			V3 v;
			V3 v2;
			if (num10 < 0)
			{
				double num21 = ((!flag) ? gussetMemberInfo.SetbackMm : 0.0);
				double num22 = num21 + Math.Max(gussetMemberInfo.LapLengthMm, 120.0) + ((!flag) ? 130.0 : 140.0);
				v = new V3(num8 * num21, 0.0, num9 * num21);
				v2 = new V3(num8 * num22, 0.0, num9 * num22);
			}
			else
			{
				hashSet.Add(num10);
				GussetMemberInfo gussetMemberInfo3 = list[num10];
				double num23 = Math.Max(gussetMemberInfo.LapLengthMm, 160.0) + 140.0;
				double num24 = Math.Max(gussetMemberInfo3.LapLengthMm, 160.0) + 140.0;
				V3 v3 = new V3(num8 * num23, 0.0, num9 * num23);
				V3 v4 = new V3((0.0 - num8) * num24, 0.0, (0.0 - num9) * num24);
				if (v3.X > v4.X)
				{
					v = v4;
					v2 = v3;
				}
				else
				{
					v = v3;
					v2 = v4;
				}
			}
			double y3 = 0.0;
			if (gussetMemberInfo.ResolvedAttachment == GussetChordAttachment.FaceWeld && !string.Equals(text3, "LL_DOUBLE_ANGLE", StringComparison.OrdinalIgnoreCase))
			{
				y3 = 0.0;
			}
			v = new V3(v.X, y3, v.Z);
			v2 = new V3(v2.X, y3, v2.Z);
			MemberPart item2 = new MemberPart
			{
				Id = text2,
				Name = name,
				Profile = maNlm4gjfjA(text3),
				H = num17,
				B = num18,
				Tw = num19,
				Tf = num20,
				StartX = v.X,
				StartY = v.Y,
				StartZ = v.Z,
				EndX = v2.X,
				EndY = v2.Y,
				EndZ = v2.Z,
				Roll = 0.0
			};
			connectionModel.Members.Add(item2);
			f3tlmuTuD0Y(new m7NoqHJvI8bk8HEYO4lD
			{
				MemberPartId = text2,
				TrussMemberId = gussetMemberInfo.MemberId,
				Category = text3,
				Height = num17,
				Width = num18,
				WebThickness = num19,
				FlangeThickness = num20,
				Gap = gap
			});
			num3 = Math.Min(num3, Math.Min(v.Z, v2.Z) - num17 * 0.5);
			fZQlm7BkoFH(connectionModel, gussetMemberInfo, num8, num9, num17, num, num2, flag);
		}
		if (trussNodeData_0.IsSupport)
		{
			double num25 = Math.Round(num3 - 4.0);
			double num26 = 16.0;
			PlatePart item3 = new PlatePart
			{
				Id = $"BP_{trussNodeData_0.Id}",
				Name = $"BĐ{trussNodeData_0.Id} (PL{num26:0})",
				Plane = PartPlane.XY,
				Depth = num25,
				Thickness = num26,
				Side = ThicknessSide.Negative,
				Outline = new List<V2>
				{
					new V2(-120.0, -90.0),
					new V2(120.0, -90.0),
					new V2(120.0, 90.0),
					new V2(-120.0, 90.0)
				}
			};
			connectionModel.Plates.Add(item3);
			BoltGroup boltGroup = new BoltGroup
			{
				Id = $"AB_{trussNodeData_0.Id}",
				Name = $"BL neo J{trussNodeData_0.Id}",
				Diameter = 20.0,
				Grade = "8.8",
				BoltType = BoltKind.AnchorL,
				IsAnchorBolt = true,
				AnchorEmbedLength = 320.0,
				AnchorHookLength = 80.0,
				Plane = PartPlane.XY,
				Depth = num25,
				OriginU = 0.0,
				OriginV = 0.0,
				DistUSpec = "140",
				DistVSpec = "0"
			};
			boltGroup.RebuildGridPoints();
			connectionModel.Bolts.Add(boltGroup);
			connectionModel.Welds.Add(new WeldPart
			{
				Id = $"W_BP_{trussNodeData_0.Id}_1",
				Size = Math.Max(8.0, num2),
				StartX = -70.0,
				StartY = num * 0.5,
				StartZ = num25,
				EndX = 70.0,
				EndY = num * 0.5,
				EndZ = num25,
				Leg1Dir = V3.UnitY,
				Leg2Dir = V3.UnitZ
			});
		}
		int num27 = ((int_0 <= 0) ? 10 : int_0);
		connectionModel.Sheet = new DrawingSheetSettings
		{
			Paper = "A3",
			FrameScale = num27,
			TrimMembers = true,
			TrimMargin = 95.0,
			SimpleBolts = true,
			CenterLines = true,
			ShowSectionCallouts = bool_0,
			ShowAutoWeldTags = bool_3,
			IncludePlateDetails = false,
			ShowBomTable = bool_2,
			GroupIdenticalPlates = true
		};
		connectionModel.Views.Clear();
		string text4 = $"MẶT ĐỨNG NÚT J{trussNodeData_0.Id}";
		connectionModel.Views.Add(new DrawingViewDef
		{
			Name = text4,
			Kind = DrawingViewKind.Front,
			Scale = num27,
			IsSection = false,
			ShowHidden = bool_4,
			ShowDims = true,
			ShowTags = true
		});
		if (bool_0)
		{
			connectionModel.Views.Add(new DrawingViewDef
			{
				Name = $"MẶT CẠNH 1-1 (NÚT J{trussNodeData_0.Id})",
				Kind = DrawingViewKind.Right,
				Scale = num27,
				IsSection = true,
				SectionPos = 0.0,
				SectionDepth = 260.0,
				ParentViewName = text4,
				ShowHidden = bool_4,
				ShowDims = true,
				ShowTags = true
			});
		}
		if (bool_1)
		{
			connectionModel.Views.Add(new DrawingViewDef
			{
				Name = $"PHỐI CẢNH 3D NÚT J{trussNodeData_0.Id}",
				Kind = DrawingViewKind.Iso,
				Scale = num27,
				IsSection = false,
				ShowHidden = false,
				ShowDims = false,
				ShowTags = false
			});
		}
		return connectionModel;
	}

	private static void fZQlm7BkoFH(ConnectionModel connectionModel_0, GussetMemberInfo gussetMemberInfo_0, double double_0, double double_1, double double_2, double double_3, double double_4, bool bool_0)
	{
		double num = 0.0 - double_1;
		double num2 = double_2 * 0.5;
		double y = double_3 * 0.5;
		if (!bool_0)
		{
			double num3 = gussetMemberInfo_0.SetbackMm + 5.0;
			double num4 = gussetMemberInfo_0.SetbackMm + Math.Max(45.0, gussetMemberInfo_0.LapLengthMm - 5.0);
			V3 v = new V3(double_0 * num3 + num * num2, y, double_1 * num3 + double_0 * num2);
			V3 v2 = new V3(double_0 * num4 + num * num2, y, double_1 * num4 + double_0 * num2);
			connectionModel_0.Welds.Add(new WeldPart
			{
				Id = $"W_W1_{gussetMemberInfo_0.MemberId}",
				Size = double_4,
				StartX = v.X,
				StartY = v.Y,
				StartZ = v.Z,
				EndX = v2.X,
				EndY = v2.Y,
				EndZ = v2.Z,
				Leg1Dir = new V3(0.0 - num, 0.0, 0.0 - double_0),
				Leg2Dir = V3.UnitY
			});
			V3 v3 = new V3(double_0 * num3 - num * num2, y, double_1 * num3 - double_0 * num2);
			V3 v4 = new V3(double_0 * num4 - num * num2, y, double_1 * num4 - double_0 * num2);
			connectionModel_0.Welds.Add(new WeldPart
			{
				Id = $"W_W2_{gussetMemberInfo_0.MemberId}",
				Size = double_4,
				StartX = v3.X,
				StartY = v3.Y,
				StartZ = v3.Z,
				EndX = v4.X,
				EndY = v4.Y,
				EndZ = v4.Z,
				Leg1Dir = new V3(num, 0.0, double_0),
				Leg2Dir = V3.UnitY
			});
		}
		else
		{
			double val = ((!(gussetMemberInfo_0.WeldContactLengthMm <= 20.0)) ? (gussetMemberInfo_0.WeldContactLengthMm * 0.5) : Math.Max(gussetMemberInfo_0.LapLengthMm, 110.0));
			double num5 = 10.0;
			double num6 = Math.Max(50.0, val);
			V3 v5 = new V3(double_0 * num5 - num * num2, y, double_1 * num5 - double_0 * num2);
			V3 v6 = new V3(double_0 * num6 - num * num2, y, double_1 * num6 - double_0 * num2);
			connectionModel_0.Welds.Add(new WeldPart
			{
				Id = $"W_C_{gussetMemberInfo_0.MemberId}_P",
				Size = double_4,
				StartX = v5.X,
				StartY = v5.Y,
				StartZ = v5.Z,
				EndX = v6.X,
				EndY = v6.Y,
				EndZ = v6.Z,
				Leg1Dir = new V3(num, 0.0, double_0),
				Leg2Dir = V3.UnitY
			});
		}
	}

	public static List<PartSolid> iIBlmOitrRg(ConnectionModel connectionModel_0, out List<BoltGripInfo> list_0, bool bool_0 = true, bool bool_1 = true)
	{
		list_0 = new List<BoltGripInfo>();
		List<PartSolid> list = new List<PartSolid>();
		if (connectionModel_0 != null)
		{
			foreach (MemberPart member in connectionModel_0.Members)
			{
				if (member.Length < 0.001)
				{
					continue;
				}
				m7NoqHJvI8bk8HEYO4lD m7NoqHJvI8bk8HEYO4lD2 = qyUlm5d7ha0(member.Id);
				if (m7NoqHJvI8bk8HEYO4lD2 == null || !m7NoqHJvI8bk8HEYO4lD2.IsDoubleAngle)
				{
					if (m7NoqHJvI8bk8HEYO4lD2 == null || !m7NoqHJvI8bk8HEYO4lD2.IsSingleAngle)
					{
						list.Add(SolidPrimitiveBuilder.bpITDeJ05uv(member));
					}
					else
					{
						list.Add(gxGlmKinM5i(member, m7NoqHJvI8bk8HEYO4lD2.Gap * 0.5));
					}
				}
				else
				{
					List<PartSolid> collection = mdJlmadnLub(member, m7NoqHJvI8bk8HEYO4lD2.Gap);
					list.AddRange(collection);
				}
			}
			if (bool_0)
			{
				foreach (PlatePart plate in connectionModel_0.Plates)
				{
					PartSolid partSolid = SolidPrimitiveBuilder.NmDTD9fiyZr(plate);
					if (partSolid.Faces.Count > 0)
					{
						list.Add(partSolid);
					}
				}
			}
			List<PartSolid> ilist_ = list.Where((PartSolid s) => s.Kind == PartKind.Member || s.Kind == PartKind.Plate).ToList();
			foreach (BoltGroup bolt in connectionModel_0.Bolts)
			{
				list.AddRange(SolidPrimitiveBuilder.tAsTDTG4WIk(bolt, ilist_, list_0));
			}
			if (bool_1)
			{
				foreach (WeldPart weld in connectionModel_0.Welds)
				{
					PartSolid partSolid2 = SolidPrimitiveBuilder.McoTD3OO4Y4(weld);
					if (partSolid2.Faces.Count > 0)
					{
						list.Add(partSolid2);
					}
				}
			}
			return list;
		}
		return list;
	}

	public static ConnectionModel t6tlmqaFP6c(object object_1)
	{
		object obj;
		if (object_1 != null)
		{
			obj = JsonConvert.DeserializeObject<ConnectionModel>(JsonConvert.SerializeObject(object_1));
			if (obj != null)
			{
				goto IL_001a;
			}
		}
		else
		{
			obj = null;
		}
		obj = new ConnectionModel();
		goto IL_001a;
		IL_001a:
		ConnectionModel connectionModel = (ConnectionModel)obj;
		List<MemberPart> list = new List<MemberPart>();
		foreach (MemberPart member in connectionModel.Members)
		{
			m7NoqHJvI8bk8HEYO4lD m7NoqHJvI8bk8HEYO4lD2 = qyUlm5d7ha0(member.Id);
			V3 v3_;
			if (m7NoqHJvI8bk8HEYO4lD2 != null && m7NoqHJvI8bk8HEYO4lD2.IsDoubleAngle)
			{
				oxtlmEh81hm(member.Start, member.End, out v3_, out var v3_2, out var v3_3);
				double num = member.H * 0.5;
				double num2 = Math.Max(4.0, m7NoqHJvI8bk8HEYO4lD2.Gap * 0.5);
				V3 v = -v3_3 * num;
				V3 v2 = v3_2 * num2;
				V3 v3 = -v3_2 * num2;
				MemberPart memberPart = (MemberPart)member.CloneWithNewName(member.Name);
				memberPart.Id = member.Id + "_L1";
				memberPart.Profile = ProfileKind.Angle;
				V3 v4 = member.Start + v + v2;
				V3 v5 = member.End + v + v2;
				memberPart.StartX = v4.X;
				memberPart.StartY = v4.Y;
				memberPart.StartZ = v4.Z;
				memberPart.EndX = v5.X;
				memberPart.EndY = v5.Y;
				memberPart.EndZ = v5.Z;
				list.Add(memberPart);
				MemberPart memberPart2 = (MemberPart)member.CloneWithNewName(member.Name);
				memberPart2.Id = member.Id + "_L2";
				memberPart2.Profile = ProfileKind.Angle;
				V3 v6 = member.End + v + v3;
				V3 v7 = member.Start + v + v3;
				memberPart2.StartX = v6.X;
				memberPart2.StartY = v6.Y;
				memberPart2.StartZ = v6.Z;
				memberPart2.EndX = v7.X;
				memberPart2.EndY = v7.Y;
				memberPart2.EndZ = v7.Z;
				list.Add(memberPart2);
			}
			else if (m7NoqHJvI8bk8HEYO4lD2 == null || !m7NoqHJvI8bk8HEYO4lD2.IsSingleAngle)
			{
				list.Add(member);
			}
			else
			{
				oxtlmEh81hm(member.Start, member.End, out v3_, out var v3_4, out var v3_5);
				V3 v8 = -v3_5 * (member.H * 0.5) + v3_4 * (m7NoqHJvI8bk8HEYO4lD2.Gap * 0.5);
				MemberPart memberPart3 = (MemberPart)member.CloneWithNewName(member.Name);
				memberPart3.Id = member.Id;
				V3 v9 = member.Start + v8;
				V3 v10 = member.End + v8;
				memberPart3.StartX = v9.X;
				memberPart3.StartY = v9.Y;
				memberPart3.StartZ = v9.Z;
				memberPart3.EndX = v10.X;
				memberPart3.EndY = v10.Y;
				memberPart3.EndZ = v10.Z;
				list.Add(memberPart3);
			}
		}
		connectionModel.Members = list;
		return connectionModel;
	}

	public static List<PartSolid> t08lmgckND4(IList<TrussNodeData> ilist_0, IList<TrussMemberData> ilist_1, IDictionary<int, GussetJointConfig>? jointsCache, double double_0, double double_1, GussetJointConfig gussetJointConfig_0, bool bool_0 = true, bool bool_1 = false)
	{
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		List<PartSolid> list = new List<PartSolid>();
		if (ilist_0 == null || ilist_1 == null || ilist_0.Count == 0 || ilist_1.Count == 0)
		{
			return list;
		}
		List<TrussNodeData> list2 = ilist_0.ToList();
		List<TrussMemberData> list3 = ilist_1.ToList();
		double num = ((gussetJointConfig_0 != null && !(gussetJointConfig_0.PlateThickness <= 0.0)) ? gussetJointConfig_0.PlateThickness : 10.0);
		List<TrussMemberBody> list4 = TrussMemberBodyBuilder.mw8lxOcwSut(list3, list2, double_0, double_1);
		Dictionary<int, TrussMemberData> dictionary = list3.ToDictionary((TrussMemberData m) => m.Id);
		foreach (TrussMemberBody item in list4)
		{
			if (!dictionary.TryGetValue(item.MemberId, out var value))
			{
				continue;
			}
			SteelProfile profile = value.Profile;
			object obj;
			if (profile != null)
			{
				obj = profile.Category;
				if (obj != null)
				{
					goto IL_00ab;
				}
			}
			else
			{
				obj = null;
			}
			obj = "LL_DOUBLE_ANGLE";
			goto IL_00ab;
			IL_00ab:
			string text = (string)obj;
			double num2;
			if (profile != null && !(profile.Height <= 0.0))
			{
				num2 = profile.Height;
			}
			else
			{
				num2 = ((item.ProfileDepthMm <= 0.0) ? 80.0 : item.ProfileDepthMm);
			}
			double b = ((profile != null && !(profile.Width <= 0.0)) ? profile.Width : num2);
			double num3 = ((profile != null && !(profile.WebThickness <= 0.0)) ? profile.WebThickness : Math.Max(5.0, Math.Round(num2 * 0.08)));
			double tf = ((profile != null && !(profile.FlangeThickness <= 0.0)) ? profile.FlangeThickness : num3);
			double num4 = Math.Max(num, (profile != null && !(profile.Gap <= 0.0)) ? profile.Gap : num);
			MemberPart memberPart = new MemberPart
			{
				Id = $"MEMBER:{value.Id}"
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
			defaultInterpolatedStringHandler.AppendLiteral("M");
			defaultInterpolatedStringHandler.AppendFormatted(value.Id);
			defaultInterpolatedStringHandler.AppendLiteral(" (");
			object obj2;
			if (profile != null)
			{
				obj2 = profile.Name;
				if (obj2 != null)
				{
					goto IL_019e;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "2L";
			goto IL_019e;
			IL_019e:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj2);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			memberPart.Name = defaultInterpolatedStringHandler.ToStringAndClear();
			memberPart.Profile = maNlm4gjfjA(text);
			memberPart.H = num2;
			memberPart.B = b;
			memberPart.Tw = num3;
			memberPart.Tf = tf;
			memberPart.StartX = item.CutStart.X;
			memberPart.StartY = 0.0;
			memberPart.StartZ = item.CutStart.Y;
			memberPart.EndX = item.CutEnd.X;
			memberPart.EndY = 0.0;
			memberPart.EndZ = item.CutEnd.Y;
			MemberPart memberPart2 = memberPart;
			if (memberPart2.Length < 0.001)
			{
				continue;
			}
			if (!string.Equals(text, "LL_DOUBLE_ANGLE", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(text, "L_ANGLE", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(SolidPrimitiveBuilder.bpITDeJ05uv(memberPart2));
				}
				else
				{
					list.Add(gxGlmKinM5i(memberPart2, num4 * 0.5));
				}
			}
			else
			{
				list.AddRange(mdJlmadnLub(memberPart2, num4));
			}
		}
		if (bool_0 | bool_1)
		{
			GussetPlateCalculator gussetPlateCalculator2 = new GussetPlateCalculator();
			foreach (TrussNodeData ItZJvq3lpmv in list2)
			{
				GussetJointConfig gussetJointConfig = null;
				if (jointsCache != null && jointsCache.TryGetValue(ItZJvq3lpmv.Id, out var value2) && value2 != null)
				{
					gussetJointConfig = value2;
				}
				if (gussetJointConfig == null || gussetJointConfig.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count == 0)
				{
					GussetJointConfig gussetJointConfig_1 = WTilmkyL0M5(gussetJointConfig_0);
					gussetJointConfig = gussetPlateCalculator2.Aj8lM34q14O(ItZJvq3lpmv, list3, list2, gussetJointConfig_1);
				}
				if (bool_0 && gussetJointConfig.PolygonPoints != null && gussetJointConfig.PolygonPoints.Count >= 3)
				{
					double thickness = ((gussetJointConfig.PlateThickness <= 0.0) ? num : gussetJointConfig.PlateThickness);
					List<V2> list5 = gussetJointConfig.PolygonPoints.Select((Point p) => new V2(ItZJvq3lpmv.X + p.X, ItZJvq3lpmv.Y + p.Y)).ToList();
					PartSolid partSolid = SolidPrimitiveBuilder.NmDTD9fiyZr(new PlatePart
					{
						Id = $"NODE:{ItZJvq3lpmv.Id}",
						Name = $"BM{ItZJvq3lpmv.Id} (J{ItZJvq3lpmv.Id})",
						Plane = PartPlane.XZ,
						Depth = 0.0,
						Thickness = thickness,
						Side = ThicknessSide.Center,
						Outline = list5
					});
					if (partSolid.Faces.Count > 0)
					{
						partSolid.PartId = $"NODE:{ItZJvq3lpmv.Id}";
						partSolid.Tag = $"BM{ItZJvq3lpmv.Id}";
						list.Add(partSolid);
					}
					if (ItZJvq3lpmv.IsSupport)
					{
						double depth = list5.Min((V2 p) => p.Y) - 4.0;
						PartSolid partSolid2 = SolidPrimitiveBuilder.NmDTD9fiyZr(new PlatePart
						{
							Id = $"NODE:{ItZJvq3lpmv.Id}",
							Name = $"Gối J{ItZJvq3lpmv.Id}",
							Plane = PartPlane.XY,
							Depth = depth,
							Thickness = 16.0,
							Side = ThicknessSide.Negative,
							Outline = new List<V2>
							{
								new V2(ItZJvq3lpmv.X - 120.0, -90.0),
								new V2(ItZJvq3lpmv.X + 120.0, -90.0),
								new V2(ItZJvq3lpmv.X + 120.0, 90.0),
								new V2(ItZJvq3lpmv.X - 120.0, 90.0)
							}
						});
						if (partSolid2.Faces.Count > 0)
						{
							partSolid2.PartId = $"NODE:{ItZJvq3lpmv.Id}";
							partSolid2.Tag = $"Gối J{ItZJvq3lpmv.Id}";
							list.Add(partSolid2);
						}
					}
				}
				if (!bool_1 || gussetJointConfig.MemberConnections == null || gussetJointConfig.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count < 3)
				{
					continue;
				}
				double num5 = ((gussetJointConfig.PlateThickness <= 0.0) ? num : gussetJointConfig.PlateThickness);
				double double_2 = Math.Max(6.0, Math.Round(num5 * 0.6));
				ConnectionModel connectionModel = new ConnectionModel();
				foreach (GussetMemberInfo memberConnection in gussetJointConfig.MemberConnections)
				{
					Point val = memberConnection.EndPoint;
					double x = val.X;
					val = memberConnection.StartPoint;
					double num6 = x - val.X;
					val = memberConnection.EndPoint;
					double y = val.Y;
					val = memberConnection.StartPoint;
					double num7 = y - val.Y;
					double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
					if (!(num8 < 0.001))
					{
						bool bool_2 = memberConnection.MemberType == TrussMemberType.TopChord || memberConnection.MemberType == TrussMemberType.BottomChord;
						fZQlm7BkoFH(connectionModel, memberConnection, num6 / num8, num7 / num8, (memberConnection.ProfileHeight <= 0.0) ? 80.0 : memberConnection.ProfileHeight, num5, double_2, bool_2);
					}
				}
				foreach (WeldPart weld in connectionModel.Welds)
				{
					weld.StartX += ItZJvq3lpmv.X;
					weld.StartZ += ItZJvq3lpmv.Y;
					weld.EndX += ItZJvq3lpmv.X;
					weld.EndZ += ItZJvq3lpmv.Y;
					PartSolid partSolid3 = SolidPrimitiveBuilder.McoTD3OO4Y4(weld);
					if (partSolid3.Faces.Count > 0)
					{
						partSolid3.PartId = $"NODE:{ItZJvq3lpmv.Id}";
						list.Add(partSolid3);
					}
				}
			}
		}
		return list;
	}

	private static List<PartSolid> mdJlmadnLub(object object_1, double double_0)
	{
		List<PartSolid> list = new List<PartSolid>(2);
		oxtlmEh81hm(((MemberPart)object_1).Start, ((MemberPart)object_1).End, out var _, out var v3_2, out var v3_3);
		double num = ((MemberPart)object_1).H * 0.5;
		double num2 = Math.Max(4.0, double_0 * 0.5);
		V3 v = -v3_3 * num;
		V3 v2 = v3_2 * num2;
		V3 v3 = -v3_2 * num2;
		MemberPart memberPart = (MemberPart)((PartBase)object_1).CloneWithNewName(((PartBase)object_1).Name);
		memberPart.Profile = ProfileKind.Angle;
		V3 v4 = ((MemberPart)object_1).Start + v + v2;
		V3 v5 = ((MemberPart)object_1).End + v + v2;
		memberPart.StartX = v4.X;
		memberPart.StartY = v4.Y;
		memberPart.StartZ = v4.Z;
		memberPart.EndX = v5.X;
		memberPart.EndY = v5.Y;
		memberPart.EndZ = v5.Z;
		PartSolid partSolid = SolidPrimitiveBuilder.bpITDeJ05uv(memberPart);
		partSolid.PartId = ((PartBase)object_1).Id;
		partSolid.Kind = PartKind.Member;
		partSolid.Tag = ((PartBase)object_1).Name;
		list.Add(partSolid);
		MemberPart memberPart2 = (MemberPart)((PartBase)object_1).CloneWithNewName(((PartBase)object_1).Name);
		memberPart2.Profile = ProfileKind.Angle;
		V3 v6 = ((MemberPart)object_1).End + v + v3;
		V3 v7 = ((MemberPart)object_1).Start + v + v3;
		memberPart2.StartX = v6.X;
		memberPart2.StartY = v6.Y;
		memberPart2.StartZ = v6.Z;
		memberPart2.EndX = v7.X;
		memberPart2.EndY = v7.Y;
		memberPart2.EndZ = v7.Z;
		PartSolid partSolid2 = SolidPrimitiveBuilder.bpITDeJ05uv(memberPart2);
		partSolid2.PartId = ((PartBase)object_1).Id;
		partSolid2.Kind = PartKind.Member;
		partSolid2.Tag = ((PartBase)object_1).Name;
		list.Add(partSolid2);
		return list;
	}

	private static PartSolid gxGlmKinM5i(object object_1, double double_0)
	{
		oxtlmEh81hm(((MemberPart)object_1).Start, ((MemberPart)object_1).End, out var _, out var v3_2, out var v3_3);
		V3 v = -v3_3 * (((MemberPart)object_1).H * 0.5) + v3_2 * Math.Max(4.0, double_0);
		MemberPart memberPart = (MemberPart)((PartBase)object_1).CloneWithNewName(((PartBase)object_1).Name);
		memberPart.Profile = ProfileKind.Angle;
		V3 v2 = ((MemberPart)object_1).Start + v;
		V3 v3 = ((MemberPart)object_1).End + v;
		memberPart.StartX = v2.X;
		memberPart.StartY = v2.Y;
		memberPart.StartZ = v2.Z;
		memberPart.EndX = v3.X;
		memberPart.EndY = v3.Y;
		memberPart.EndZ = v3.Z;
		PartSolid partSolid = SolidPrimitiveBuilder.bpITDeJ05uv(memberPart);
		partSolid.PartId = ((PartBase)object_1).Id;
		partSolid.Kind = PartKind.Member;
		partSolid.Tag = ((PartBase)object_1).Name;
		return partSolid;
	}

	private static void oxtlmEh81hm(V3 v3_0, V3 v3_1, out V3 v3_2, out V3 v3_3, out V3 v3_4)
	{
		v3_2 = (v3_1 - v3_0).Normalize();
		if (!(v3_2.Length >= 0.5))
		{
			v3_2 = V3.UnitX;
		}
		V3 v = ((Math.Abs(V3.Dot(v3_2, V3.UnitZ)) <= 0.99) ? V3.UnitZ : V3.UnitX);
		v3_4 = (v - v3_2 * V3.Dot(v, v3_2)).Normalize();
		v3_3 = V3.Cross(v3_4, v3_2).Normalize();
	}

	public static ProfileKind maNlm4gjfjA(string? string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			switch (string_0.Trim().ToUpperInvariant())
			{
			default:
				return ProfileKind.Angle;
			case "H_BEAM":
			case "I_BEAM":
				return ProfileKind.I;
			case "C_CHANNEL":
				return ProfileKind.Channel;
			case "BOX_RECT":
				return ProfileKind.Box;
			case "PIPE_ROUND":
				return ProfileKind.Pipe;
			}
		}
		return ProfileKind.Angle;
	}

	private static string kyolmojjqLf(TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			TrussMemberType.VerticalWeb => "TD", 
			TrussMemberType.TopChord => "CT", 
			TrussMemberType.BottomChord => "CD", 
			_ => "TX", 
		};
	}

	private static GussetJointConfig WTilmkyL0M5(GussetJointConfig? src)
	{
		if (src == null)
		{
			return new GussetJointConfig();
		}
		return new GussetJointConfig
		{
			PlateThickness = src.PlateThickness,
			MemberClearanceGap = src.MemberClearanceGap,
			EdgeClearanceGap = src.EdgeClearanceGap,
			DefaultLapLength = src.DefaultLapLength,
			LayoutMode = src.LayoutMode,
			ChordAttachment = src.ChordAttachment,
			EdgeProtrusionTopChord = src.EdgeProtrusionTopChord,
			EdgeProtrusionBottomChord = src.EdgeProtrusionBottomChord
		};
	}

	static GussetConnectionModelBuilder()
	{
		bOvlmAqd4E6 = new Dictionary<string, m7NoqHJvI8bk8HEYO4lD>(StringComparer.OrdinalIgnoreCase);
	}

	internal static bool suhcXpQvArAjYBrVtJCe()
	{
		return qHwtPsQvkMwBUM3ThNvh == null;
	}
}
