using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class SteelModelConnectionGenerator
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public HtSteelModel model;

		public Dictionary<string, PartSolid?> UxiJF5ujnA0;

		public Dictionary<string, double> Jj7JFujSKjf;

		public Dictionary<string, V3> kCeJF1DUw8K;

		public HashSet<string> sl0JF7FknY2;

		public int c0GJFOjY0nX;

		public HtConnectionComponent KGZJFqGN4BT;

		public int gkUJFgu421M;

		private static _003C_003Ec__DisplayClass18_0 fAdnDcfBn7XgOCSxPrPj;

		internal HtPart iUcJFyXvJfn(string id)
		{
			return model.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, id, StringComparison.Ordinal));
		}

		internal PartSolid? PViJFSYVx54(HtPart p)
		{
			if (UxiJF5ujnA0.TryGetValue(p.Id, out PartSolid value))
			{
				return value;
			}
			PartSolid partSolid = null;
			try
			{
				partSolid = HtPartSolidBuilder.RUOMwCVryiR(p, bool_0: false);
			}
			catch
			{
			}
			UxiJF5ujnA0[p.Id] = partSolid;
			double num = 0.0;
			V3 value2 = new V3(0.0, 0.0, 0.0);
			if (partSolid != null)
			{
				foreach (SolidFace face in partSolid.Faces)
				{
					if (face.Vertices.Count >= 3)
					{
						num += V3.Dot(Xm0MQbPvakt(face.Vertices), face.Normal.Normalize()) * QYwMQD2Qbxg(face.Vertices);
					}
				}
				List<V3> list = partSolid.Faces.SelectMany((SolidFace f) => f.Vertices).ToList();
				if (list.Count > 0)
				{
					value2 = Xm0MQbPvakt(list);
				}
			}
			Jj7JFujSKjf[p.Id] = ((num < 0.0) ? (-1.0) : 1.0);
			kCeJF1DUw8K[p.Id] = value2;
			return partSolid;
		}

		internal V3 uF4JFWjDWde(HtPart part, SolidFace f)
		{
			V3 v = f.Normal.Normalize();
			if (part.Kind != HtPartKind.Plate)
			{
				return v * Jj7JFujSKjf[part.Id];
			}
			if (!(V3.Dot(Xm0MQbPvakt(f.Vertices) - kCeJF1DUw8K[part.Id], v) < 0.0))
			{
				return v;
			}
			return -v;
		}

		internal void P6XJF8l5E46(HtPart pl, V3 a, V3 b, V3 u, V3 v, double z)
		{
			if ((b - a).Length >= 15.0)
			{
				string item = string.Format(CultureInfo.InvariantCulture, "{0:0}_{1:0}_{2:0}_{3:0}_{4:0}_{5:0}", a.X, a.Y, a.Z, b.X, b.Y, b.Z);
				string item2 = string.Format(CultureInfo.InvariantCulture, "{3:0}_{4:0}_{5:0}_{0:0}_{1:0}_{2:0}", a.X, a.Y, a.Z, b.X, b.Y, b.Z);
				if (!sl0JF7FknY2.Contains(item) && !sl0JF7FknY2.Contains(item2))
				{
					sl0JF7FknY2.Add(item);
					c0GJFOjY0nX++;
					SSpMQBcCxcf(model, KGZJFqGN4BT, string.Format(CultureInfo.InvariantCulture, "C:WELD:{0}:{1}", pl.Id, c0GJFOjY0nX), pl.AssemblyId, a, b, u, v, z);
					gkUJFgu421M++;
				}
			}
		}

		internal static bool nAxOM7fBs36CRixOB2du()
		{
			return fAdnDcfBn7XgOCSxPrPj == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public string jFPJY4l1iit;

		public HtConnectionComponent N9dJYoKeqD0;

		public V3 BkZJYk9g05J;

		public V3 Vg4JYAh3y3B;

		public V3 JrbJYFlVELg;

		internal static _003C_003Ec__DisplayClass74_0 Wt5dH6fBzNMeeNXCOQKA;

		internal bool s1iJYKhh4VY(ConnectionSample s)
		{
			if (string.Equals(s.Code, jFPJY4l1iit, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string.Equals("LK" + s.Code, N9dJYoKeqD0.ComponentCode, StringComparison.OrdinalIgnoreCase);
		}

		internal V3 tbsJYEK0UY7(V3 vTpl)
		{
			return BkZJYk9g05J * vTpl.X + Vg4JYAh3y3B * vTpl.Y + JrbJYFlVELg * vTpl.Z;
		}

		internal static bool aX7KUsfGVBcMgKFA65gq()
		{
			return Wt5dH6fBzNMeeNXCOQKA == null;
		}
	}

	[CompilerGenerated]
	private static string txNM6QtqtaF;

	private static readonly string[] s47M66eVfAU;

	private static object eNqL5lQ5pDtHEOcNyPaJ;

	internal static string LastLayoutWarning
	{
		[CompilerGenerated]
		get
		{
			return txNM6QtqtaF;
		}
		[CompilerGenerated]
		set
		{
			txNM6QtqtaF = value;
		}
	}

	public static HtISection xuPMQl7VQtp(string string_2, string string_3, double double_0, double double_1, double double_2 = 7850.0)
	{
		double num = Math.Max(2.0, double_0);
		double num2 = Math.Max(2.0, double_1);
		return new HtISection
		{
			Name = string_2,
			Material = string_3,
			DensityKgPerM3 = double_2,
			DepthStart = num2,
			DepthEnd = num2,
			TopFlangeWidthStart = num,
			TopFlangeWidthEnd = num,
			BottomFlangeWidthStart = num,
			BottomFlangeWidthEnd = num,
			TopFlangeThickness = num2 * 0.5,
			BottomFlangeThickness = num2 * 0.5,
			WebThickness = num
		};
	}

	public static int cvjMQM5n5E7(HtSteelModel htSteelModel_0, string? defaultEaveVariant = null)
	{
		if (htSteelModel_0 == null)
		{
			throw new ArgumentNullException("model");
		}
		string text = defaultEaveVariant ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			HtGeneratorRecord htGeneratorRecord = htSteelModel_0.Generators.FirstOrDefault((HtGeneratorRecord g) => g.Kind == "Warehouse");
			if (htGeneratorRecord != null && !string.IsNullOrWhiteSpace(htGeneratorRecord.ParametersJson))
			{
				try
				{
					HtWarehouseParameters htWarehouseParameters = JsonConvert.DeserializeObject<HtWarehouseParameters>(htGeneratorRecord.ParametersJson);
					if (htWarehouseParameters != null && !string.IsNullOrWhiteSpace(htWarehouseParameters.EaveVariant))
					{
						text = htWarehouseParameters.EaveVariant;
					}
				}
				catch
				{
				}
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "VerticalInner";
		}
		YttM6ZD49yl(htSteelModel_0, "GEN-PORTAL-CONN");
		htSteelModel_0.Components.RemoveAll((HtConnectionComponent c) => c.Id.StartsWith("COMP:PEB:", StringComparison.Ordinal));
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			part.Holes?.RemoveAll((HtHole3D h) => h.SourceComponentId.StartsWith("COMP:PEB:", StringComparison.Ordinal));
		}
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Beam && string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase) && !p.Mark.StartsWith("MD-", StringComparison.OrdinalIgnoreCase)).ToList();
		double num = ((list.Count <= 0) ? 16500.0 : list.Average((HtPart c) => c.Start.X));
		int num2 = 0;
		for (int num3 = 0; num3 < list3.Count; num3++)
		{
			HtPart htPart = list3[num3];
			for (int num4 = num3 + 1; num4 < list3.Count; num4++)
			{
				HtPart htPart2 = list3[num4];
				if (!(Math.Abs(htPart.Start.Y - htPart2.Start.Y) > 150.0) && aYpM6L33vvr(htPart, htPart2, out var htPoint3_, out var _, out var _))
				{
					bool flag = Math.Abs(htPoint3_.X - num) <= 600.0;
					HtConnectionComponent htConnectionComponent = new HtConnectionComponent
					{
						Id = (flag ? "COMP:PEB:APEX:" : "COMP:PEB:SPL:") + htPart.Id + ":" + htPart2.Id,
						Kind = ((!flag) ? "RafterSplice" : "ApexMoment"),
						ComponentCode = ((!flag) ? "PEB_RAFTER_SPLICE" : "PEB_APEX_SPLICE"),
						Variant = "ExtendedBottom",
						Name = (flag ? "Đỉnh kèo 2 mái dốc" : "Mối nối mặt bích kèo"),
						PrimaryPartId = htPart.Id,
						SecondaryPartId = htPart2.Id,
						Origin = htPoint3_,
						EndPlateThicknessMm = (flag ? 22.0 : 20.0),
						StiffenerThicknessMm = 12.0,
						IncludeCapPlate = false,
						IncludeHaunch = true,
						IncludeTransverseStiffener = flag,
						IncludeWebStiffener = true,
						BoltDiameterMm = ((!flag) ? 20.0 : 22.0),
						BoltRows = 4,
						BoltCols = 2,
						BoltPitchMm = 110.0,
						BoltGaugeMm = 135.0,
						BoltGrade = "10.9",
						ExtensionMm = ((!flag) ? 90.0 : 115.0),
						TopExtensionMm = 20.0
					};
					htSteelModel_0.Components.Add(htConnectionComponent);
					num2 += h6oMQPyig3h(htSteelModel_0, htConnectionComponent, num);
				}
			}
		}
		foreach (HtPart item in list)
		{
			HtPoint3 htPoint = ((item.Start.Z > item.End.Z) ? item.End : item.Start);
			HtPoint3 htPoint2 = ((item.Start.Z > item.End.Z) ? item.Start : item.End);
			HtConnectionComponent htConnectionComponent2 = new HtConnectionComponent
			{
				Id = "COMP:PEB:BASE:" + item.Id,
				Kind = "BasePlate",
				ComponentCode = "PEB_BASE_PLATE",
				Variant = "MomentStiffened",
				Name = "Bản đế chân cột PEB",
				PrimaryPartId = item.Id,
				SecondaryPartId = string.Empty,
				Origin = new HtPoint3(htPoint.X, htPoint.Y, 0.0),
				EndPlateThicknessMm = 25.0,
				StiffenerThicknessMm = 12.0,
				ChamferOuterMm = 35.0,
				ChamferInnerMm = 15.0,
				IncludeTransverseStiffener = true,
				IncludeWebStiffener = true,
				IncludeCapPlate = true,
				BoltDiameterMm = 24.0,
				BoltRows = 3,
				BoltCols = 2,
				BoltPitchMm = 110.0,
				BoltGaugeMm = 240.0,
				BoltGrade = "8.8",
				ExtensionMm = 110.0
			};
			htSteelModel_0.Components.Add(htConnectionComponent2);
			num2 += h6oMQPyig3h(htSteelModel_0, htConnectionComponent2, num);
			HtPart htPart3 = N2yM6RSY5n9(list3, htPoint2, out var _);
			if (htPart3 != null && nQ0MQfekwOf(item, htPart3))
			{
				HtConnectionComponent htConnectionComponent3 = new HtConnectionComponent
				{
					Id = "COMP:PEB:EAVE:" + item.Id,
					Kind = "EaveMoment",
					ComponentCode = "PEB_EAVE_MOMENT",
					Variant = text,
					Name = EOjMQ9QWJjo(text),
					PrimaryPartId = item.Id,
					SecondaryPartId = htPart3.Id,
					Origin = new HtPoint3(htPoint2.X, htPoint2.Y, htPoint2.Z),
					EndPlateThicknessMm = 24.0,
					StiffenerThicknessMm = 12.0,
					IncludeCapPlate = true,
					IncludeHaunch = true,
					IncludeTransverseStiffener = true,
					IncludeDiagonalStiffener = true,
					IncludeWebStiffener = true,
					BoltDiameterMm = 24.0,
					BoltRows = 5,
					BoltCols = 2,
					BoltPitchMm = 115.0,
					BoltGaugeMm = 140.0,
					BoltGrade = "10.9",
					ExtensionMm = 105.0,
					TopExtensionMm = 20.0
				};
				htSteelModel_0.Components.Add(htConnectionComponent3);
				num2 += h6oMQPyig3h(htSteelModel_0, htConnectionComponent3, num);
			}
		}
		using (List<HtPart>.Enumerator enumerator = list2.GetEnumerator())
		{
			HtConnectionComponent htConnectionComponent4;
			object obj2;
			HtPoint3 htPoint3;
			bool flag2;
			HtConnectionComponent htConnectionComponent5;
			for (; enumerator.MoveNext(); htConnectionComponent4.SecondaryPartId = (string)obj2, htConnectionComponent4.Origin = new HtPoint3(htPoint3.X, htPoint3.Y, htPoint3.Z), htConnectionComponent4.EndPlateThicknessMm = (flag2 ? 20.0 : 16.0), htConnectionComponent4.StiffenerThicknessMm = 12.0, htConnectionComponent4.IncludeCapPlate = true, htConnectionComponent4.IncludeTransverseStiffener = true, htConnectionComponent4.IncludeWebStiffener = flag2, htConnectionComponent4.BoltDiameterMm = 20.0, htConnectionComponent4.BoltRows = 2, htConnectionComponent4.BoltCols = 2, htConnectionComponent4.BoltPitchMm = 100.0, htConnectionComponent4.BoltGaugeMm = 120.0, htConnectionComponent4.BoltGrade = "8.8", htConnectionComponent4.ExtensionMm = 80.0, htConnectionComponent5 = htConnectionComponent4, htSteelModel_0.Components.Add(htConnectionComponent5), num2 += h6oMQPyig3h(htSteelModel_0, htConnectionComponent5, num))
			{
				HtPart current2 = enumerator.Current;
				htPoint3 = ((current2.Start.Z > current2.End.Z) ? current2.Start : current2.End);
				HtPart htPart4 = RTlM6UHH7dq(list3, htPoint3);
				flag2 = current2.Mark.StartsWith("CG-", StringComparison.OrdinalIgnoreCase);
				htConnectionComponent4 = new HtConnectionComponent
				{
					Id = "COMP:PEB:GABLE:" + current2.Id,
					Kind = "GablePin",
					ComponentCode = "PEB_GABLE_PIN",
					Variant = (flag2 ? "InteriorTee" : "GablePin"),
					Name = ((!flag2) ? "Liên kết Cột đầu hồi (PL-CDH)" : "Liên kết Đỉnh & Chân Cột giữa (CG)"),
					PrimaryPartId = current2.Id
				};
				if (htPart4 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = htPart4.Id;
					if (obj2 != null)
					{
						continue;
					}
				}
				obj2 = string.Empty;
			}
		}
		List<HtPart> list4 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Bracing", StringComparison.OrdinalIgnoreCase) && !p.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal)).ToList();
		for (int num5 = 0; num5 < list4.Count && num5 + 1 < list4.Count; num5 += 2)
		{
			HtPart htPart5 = list4[num5];
			HtPart htPart6 = list4[num5 + 1];
			HtPoint3 origin = new HtPoint3((htPart5.Start.X + htPart5.End.X + htPart6.Start.X + htPart6.End.X) * 0.25, (htPart5.Start.Y + htPart5.End.Y + htPart6.Start.Y + htPart6.End.Y) * 0.25, (htPart5.Start.Z + htPart5.End.Z + htPart6.Start.Z + htPart6.End.Z) * 0.25);
			HtConnectionComponent htConnectionComponent6 = new HtConnectionComponent
			{
				Id = "COMP:PEB:BRACE:" + htPart5.Id,
				Kind = "BraceGusset",
				ComponentCode = "PEB_BRACE_GUSSET",
				Variant = "FullXBrace",
				Name = "Bản mã giằng chữ X & đầu giằng (GP-X)",
				PrimaryPartId = htPart5.Id,
				SecondaryPartId = htPart6.Id,
				Origin = origin,
				EndPlateThicknessMm = 10.0,
				StiffenerThicknessMm = 10.0,
				IncludeCapPlate = true,
				IncludeTransverseStiffener = true,
				BoltDiameterMm = 16.0,
				BoltRows = 2,
				BoltCols = 2,
				BoltGrade = "8.8",
				ExtensionMm = 140.0
			};
			htSteelModel_0.Components.Add(htConnectionComponent6);
			num2 += h6oMQPyig3h(htSteelModel_0, htConnectionComponent6, num);
		}
		num2 += cECMQpBhJPn(htSteelModel_0);
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
		return num2;
	}

	public static string EOjMQ9QWJjo(string? variant)
	{
		return (variant ?? string.Empty).Trim() switch
		{
			"HorizontalCap" => "Nách khung: Bản bích NGANG đỉnh cột", 
			"DiagonalMiter" => "Nách khung: Bản bích XIÊN phân giác", 
			"PinnedSeat" => "Nách khung: Liên kết KHỚP đỉnh cột", 
			_ => "Nách khung: Bản bích ĐỨNG cánh trong", 
		};
	}

	public static int MKkMQx8AAjG(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, bool bool_0)
	{
		if (htSteelModel_0 != null && htConnectionComponent_0 != null)
		{
			List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && p.Role == "Column").ToList();
			double double_ = ((list.Count <= 0) ? 16500.0 : list.Average((HtPart c) => c.Start.X));
			List<HtConnectionComponent> obj = (bool_0 ? htSteelModel_0.Components.Where((HtConnectionComponent c) => string.Equals(c.ComponentCode, htConnectionComponent_0.ComponentCode, StringComparison.OrdinalIgnoreCase)).ToList() : new List<HtConnectionComponent> { htConnectionComponent_0 });
			bool flag = IVeMQNfxyDC(htSteelModel_0, htConnectionComponent_0);
			int num = 0;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (HtConnectionComponent item in obj)
			{
				if (item == htConnectionComponent_0)
				{
					if (string.Equals(item.ComponentCode, "PEB_EAVE_MOMENT", StringComparison.OrdinalIgnoreCase))
					{
						item.Name = EOjMQ9QWJjo(item.Variant);
					}
				}
				else
				{
					bool flag2 = IVeMQNfxyDC(htSteelModel_0, item);
					xLQMQjX1x3U(htConnectionComponent_0, item, flag != flag2);
				}
				num += h6oMQPyig3h(htSteelModel_0, item, double_);
				hashSet.Add(item.Id);
			}
			if (!bool_0 && (string.Equals(htConnectionComponent_0.ComponentCode, "PEB_GIRT_CLEAT", StringComparison.OrdinalIgnoreCase) || string.Equals(htConnectionComponent_0.ComponentCode, "PEB_PURLIN_CLEAT", StringComparison.OrdinalIgnoreCase)))
			{
				foreach (HtConnectionComponent component in htSteelModel_0.Components)
				{
					if (!hashSet.Contains(component.Id) && string.Equals(component.ComponentCode, htConnectionComponent_0.ComponentCode, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(htConnectionComponent_0.SecondaryPartId) && string.Equals(component.SecondaryPartId, htConnectionComponent_0.SecondaryPartId, StringComparison.Ordinal))
					{
						num += h6oMQPyig3h(htSteelModel_0, component, double_);
					}
				}
			}
			htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
			return num;
		}
		return 0;
	}

	public static int mH6MQmoaRxe(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, IEnumerable<string> ienumerable_0)
	{
		if (htSteelModel_0 == null || htConnectionComponent_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		HashSet<string> FOrJY562Jo5 = new HashSet<string>(ienumerable_0, StringComparer.Ordinal);
		List<HtConnectionComponent> list = htSteelModel_0.Components.Where((HtConnectionComponent c) => FOrJY562Jo5.Contains(c.Id) && c != htConnectionComponent_0).ToList();
		if (list.Count != 0)
		{
			List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && p.Role == "Column").ToList();
			double double_ = ((list2.Count <= 0) ? 16500.0 : list2.Average((HtPart c) => c.Start.X));
			int num = 0;
			foreach (HtConnectionComponent item in list)
			{
				xLQMQjX1x3U(htConnectionComponent_0, item, bool_0: false);
				if (string.Equals(item.ComponentCode, "PEB_EAVE_MOMENT", StringComparison.OrdinalIgnoreCase))
				{
					item.Name = EOjMQ9QWJjo(item.Variant);
				}
				h6oMQPyig3h(htSteelModel_0, item, double_);
				num++;
			}
			htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
			return num;
		}
		return 0;
	}

	private static void xLQMQjX1x3U(HtConnectionComponent htConnectionComponent_0, HtConnectionComponent htConnectionComponent_1, bool bool_0)
	{
		int boltRows = htConnectionComponent_1.BoltRows;
		if (string.Equals(htConnectionComponent_0.ComponentCode, htConnectionComponent_1.ComponentCode, StringComparison.OrdinalIgnoreCase))
		{
			htConnectionComponent_1.Variant = htConnectionComponent_0.Variant;
			htConnectionComponent_1.Name = htConnectionComponent_0.Name;
		}
		htConnectionComponent_1.EndPlateThicknessMm = htConnectionComponent_0.EndPlateThicknessMm;
		htConnectionComponent_1.EndPlateWidthMm = htConnectionComponent_0.EndPlateWidthMm;
		htConnectionComponent_1.ExtensionMm = htConnectionComponent_0.ExtensionMm;
		htConnectionComponent_1.TopExtensionMm = htConnectionComponent_0.TopExtensionMm;
		htConnectionComponent_1.IncludeCapPlate = htConnectionComponent_0.IncludeCapPlate;
		htConnectionComponent_1.IncludeHaunch = htConnectionComponent_0.IncludeHaunch;
		htConnectionComponent_1.StiffenerThicknessMm = htConnectionComponent_0.StiffenerThicknessMm;
		htConnectionComponent_1.StiffenerWidthMm = htConnectionComponent_0.StiffenerWidthMm;
		htConnectionComponent_1.ChamferOuterMm = htConnectionComponent_0.ChamferOuterMm;
		htConnectionComponent_1.ChamferInnerMm = htConnectionComponent_0.ChamferInnerMm;
		htConnectionComponent_1.IncludeTransverseStiffener = htConnectionComponent_0.IncludeTransverseStiffener;
		htConnectionComponent_1.IncludeDiagonalStiffener = htConnectionComponent_0.IncludeDiagonalStiffener;
		htConnectionComponent_1.IncludeWebStiffener = htConnectionComponent_0.IncludeWebStiffener;
		htConnectionComponent_1.ExtraStiffenerPairs = htConnectionComponent_0.ExtraStiffenerPairs;
		htConnectionComponent_1.ExtraPlateCount = htConnectionComponent_0.ExtraPlateCount;
		htConnectionComponent_1.BoltDiameterMm = htConnectionComponent_0.BoltDiameterMm;
		htConnectionComponent_1.BoltRows = ((!bool_0) ? htConnectionComponent_0.BoltRows : boltRows);
		htConnectionComponent_1.BoltCols = htConnectionComponent_0.BoltCols;
		htConnectionComponent_1.BoltPitchMm = htConnectionComponent_0.BoltPitchMm;
		htConnectionComponent_1.BoltGaugeMm = htConnectionComponent_0.BoltGaugeMm;
		htConnectionComponent_1.BoltGrade = htConnectionComponent_0.BoltGrade;
		htConnectionComponent_1.IncludeWelds = htConnectionComponent_0.IncludeWelds;
		htConnectionComponent_1.WeldSizeMm = htConnectionComponent_0.WeldSizeMm;
		htConnectionComponent_1.BoltEdgeStartMm = htConnectionComponent_0.BoltEdgeStartMm;
		htConnectionComponent_1.BoltEdgeEndMm = htConnectionComponent_0.BoltEdgeEndMm;
		htConnectionComponent_1.BoltRowSpacing = (bool_0 ? htConnectionComponent_1.BoltRowSpacing : htConnectionComponent_0.BoltRowSpacing);
		htConnectionComponent_1.BoltHoleToleranceMm = htConnectionComponent_0.BoltHoleToleranceMm;
		htConnectionComponent_1.CapPlateThicknessMm = htConnectionComponent_0.CapPlateThicknessMm;
		htConnectionComponent_1.HaunchLengthMm = htConnectionComponent_0.HaunchLengthMm;
		htConnectionComponent_1.HaunchDepthMm = htConnectionComponent_0.HaunchDepthMm;
		htConnectionComponent_1.WeldPlateMm = htConnectionComponent_0.WeldPlateMm;
		htConnectionComponent_1.WeldStiffenerMm = htConnectionComponent_0.WeldStiffenerMm;
	}

	private static bool IVeMQNfxyDC(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0)
	{
		double double_;
		if (string.Equals(htConnectionComponent_0.ComponentCode, "PEB_PURLIN_CLEAT", StringComparison.OrdinalIgnoreCase))
		{
			IrXMQcuqSo6(htSteelModel_0, "Purlin", htConnectionComponent_0.Origin, V3.UnitY, out var bool_, out double_);
			return bool_;
		}
		if (string.Equals(htConnectionComponent_0.ComponentCode, "PEB_GIRT_CLEAT", StringComparison.OrdinalIgnoreCase))
		{
			HtPart htPart = htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, htConnectionComponent_0.SecondaryPartId, StringComparison.Ordinal));
			V3 v3_ = ((htPart != null && !(Math.Abs(htPart.End.X - htPart.Start.X) <= Math.Abs(htPart.End.Y - htPart.Start.Y))) ? V3.UnitX : V3.UnitY);
			IrXMQcuqSo6(htSteelModel_0, "Girt", htConnectionComponent_0.Origin, v3_, out var bool_2, out double_);
			return bool_2;
		}
		return false;
	}

	private static void IrXMQcuqSo6(HtSteelModel htSteelModel_0, string string_2, HtPoint3 htPoint3_0, V3 v3_0, out bool bool_0, out double double_0)
	{
		bool flag = false;
		bool flag2 = false;
		V3 b = ((v3_0.Length <= 0.0001) ? V3.UnitY : v3_0.Normalize());
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (!string.Equals(part.Role, string_2, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			double num = part.Start.DistanceTo(htPoint3_0);
			double num2 = part.End.DistanceTo(htPoint3_0);
			if (!(num <= 320.0) && num2 > 320.0)
			{
				continue;
			}
			HtPoint3 htPoint3_1 = ((num > num2) ? part.End : part.Start);
			V3 v = nbgMQwZOi59((num > num2) ? part.Start : part.End) - nbgMQwZOi59(htPoint3_1);
			if (v.Length < 50.0)
			{
				continue;
			}
			double num3 = V3.Dot(v.Normalize(), b);
			if (num3 <= 0.35)
			{
				if (num3 < -0.35)
				{
					flag2 = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (flag & flag2)
		{
			bool_0 = false;
			double_0 = 1.0;
		}
		else if (!flag)
		{
			if (!flag2)
			{
				bool_0 = false;
				double_0 = 1.0;
			}
			else
			{
				bool_0 = true;
				double_0 = -1.0;
			}
		}
		else
		{
			bool_0 = true;
			double_0 = 1.0;
		}
	}

	public static int vp6MQTr8koW(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0)
	{
		if (htSteelModel_0 == null || ienumerable_0 == null || htSteelModel_0.Components.Count == 0)
		{
			return 0;
		}
		HashSet<string> KtEJFDRRXmI = new HashSet<string>(ienumerable_0, StringComparer.Ordinal);
		List<HtPart> Vc9JFb1cGSJ = htSteelModel_0.Parts.Where((HtPart p) => KtEJFDRRXmI.Contains(p.Id)).ToList();
		List<HtConnectionComponent> list = htSteelModel_0.Components.Where((HtConnectionComponent c) => KtEJFDRRXmI.Contains(c.PrimaryPartId) || KtEJFDRRXmI.Contains(c.SecondaryPartId) || Vc9JFb1cGSJ.Any((HtPart mp) => !(mp.Start.DistanceTo(c.Origin) > 260.0) || mp.End.DistanceTo(c.Origin) <= 260.0)).ToList();
		if (list.Count != 0)
		{
			List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && p.Role == "Column").ToList();
			double double_ = ((list2.Count <= 0) ? 16500.0 : list2.Average((HtPart c) => c.Start.X));
			int num = 0;
			{
				foreach (HtConnectionComponent item in list)
				{
					num += h6oMQPyig3h(htSteelModel_0, item, double_);
				}
				return num;
			}
		}
		return 0;
	}

	public static int BDUMQ3vEMBd(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0)
	{
		if (htSteelModel_0 != null && htConnectionComponent_0 != null)
		{
			WwpMQZ69Pac(htSteelModel_0, htConnectionComponent_0);
			htSteelModel_0.Components.Remove(htConnectionComponent_0);
			htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
			return 1;
		}
		return 0;
	}

	private static void WwpMQZ69Pac(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0)
	{
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part.Holes != null && part.Holes.Count > 0)
			{
				part.Holes.RemoveAll((HtHole3D h) => string.Equals(h.SourceComponentId, htConnectionComponent_0.Id, StringComparison.Ordinal));
			}
		}
		if (htConnectionComponent_0.PartIds.Count == 0)
		{
			return;
		}
		HashSet<string> VKfJFQbjSty = new HashSet<string>(htConnectionComponent_0.PartIds, StringComparer.Ordinal);
		htSteelModel_0.Parts.RemoveAll((HtPart p) => VKfJFQbjSty.Contains(p.Id));
		foreach (HtAssembly assembly in htSteelModel_0.Assemblies)
		{
			assembly.PartIds.RemoveAll((string id) => VKfJFQbjSty.Contains(id));
		}
		htConnectionComponent_0.PartIds.Clear();
	}

	public static int h6oMQPyig3h(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, double double_0 = 16500.0)
	{
		WwpMQZ69Pac(htSteelModel_0, htConnectionComponent_0);
		HtPart htPart = htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, htConnectionComponent_0.PrimaryPartId, StringComparison.Ordinal));
		HtPart htPart2 = (string.IsNullOrEmpty(htConnectionComponent_0.SecondaryPartId) ? null : htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, htConnectionComponent_0.SecondaryPartId, StringComparison.Ordinal)));
		string componentCode = htConnectionComponent_0.ComponentCode;
		if (componentCode != null)
		{
			switch (componentCode.Length)
			{
			case 15:
				goto IL_00d4;
			case 16:
				goto IL_01de;
			case 17:
				goto IL_02f9;
			case 13:
				goto IL_032b;
			case 14:
				goto IL_0398;
			}
		}
		goto IL_0070;
		IL_0398:
		char c = componentCode[4];
		int num;
		if (c != 'B')
		{
			if (c != 'G' || !(componentCode == "PEB_GIRT_CLEAT"))
			{
				goto IL_0070;
			}
			num = aCyM6VJWl9y(htSteelModel_0, htConnectionComponent_0, htPart, htPart2);
		}
		else
		{
			if (!(componentCode == "PEB_BASE_PLATE"))
			{
				goto IL_0070;
			}
			num = ((htPart != null) ? qVdMQXIOj53(htSteelModel_0, htConnectionComponent_0, htPart, double_0) : 0);
		}
		goto IL_0081;
		IL_0081:
		if (num > 0)
		{
			num += MbUMQvt2Vgg(htSteelModel_0, htConnectionComponent_0);
			foreach (string J84JFINrpE3 in htConnectionComponent_0.PartIds)
			{
				HtPart htPart3 = htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, J84JFINrpE3, StringComparison.Ordinal));
				if (htPart3 != null && htPart3.Kind == HtPartKind.BoltGroup)
				{
					htPart3.BoltHoleToleranceMm = Math.Max(0.0, htConnectionComponent_0.BoltHoleToleranceMm);
				}
			}
			guWMQJQ2lF5(htSteelModel_0, htConnectionComponent_0);
		}
		return num;
		IL_0070:
		num = FmiM6jQSsnr(htSteelModel_0, htConnectionComponent_0, htPart, htPart2, double_0);
		goto IL_0081;
		IL_00d4:
		c = componentCode[4];
		if (c != 'A')
		{
			if (c != 'E' || !(componentCode == "PEB_EAVE_MOMENT"))
			{
				goto IL_0070;
			}
			num = ((htPart != null && htPart2 != null) ? AtXMQIknPTC(htSteelModel_0, htConnectionComponent_0, htPart, htPart2, double_0) : 0);
		}
		else
		{
			if (!(componentCode == "PEB_APEX_SPLICE"))
			{
				goto IL_0070;
			}
			num = ((htPart != null && htPart2 != null) ? rfpMQunyULC(htSteelModel_0, htConnectionComponent_0, htPart, htPart2, bool_0: true) : 0);
		}
		goto IL_0081;
		IL_032b:
		if (!(componentCode == "PEB_GABLE_PIN"))
		{
			goto IL_0070;
		}
		num = ((htPart != null) ? ndHMQO1iGWk(htSteelModel_0, htConnectionComponent_0, htPart, htPart2) : 0);
		goto IL_0081;
		IL_02f9:
		c = componentCode[4];
		if (c == 'R')
		{
			if (!(componentCode == "PEB_RAFTER_SPLICE"))
			{
				goto IL_0070;
			}
			num = ((htPart != null && htPart2 != null) ? rfpMQunyULC(htSteelModel_0, htConnectionComponent_0, htPart, htPart2, bool_0: false) : 0);
		}
		else
		{
			if (c != 'T' || !(componentCode == "PEB_TIESTRUT_CONN"))
			{
				goto IL_0070;
			}
			num = aoDMQtHMYKn(htSteelModel_0, htConnectionComponent_0, htPart, htPart2);
		}
		goto IL_0081;
		IL_01de:
		c = componentCode[4];
		if (c != 'B')
		{
			if (c != 'P' || !(componentCode == "PEB_PURLIN_CLEAT"))
			{
				goto IL_0070;
			}
			num = YF8MQziQYaD(htSteelModel_0, htConnectionComponent_0, htPart, htPart2, double_0);
		}
		else
		{
			if (!(componentCode == "PEB_BRACE_GUSSET"))
			{
				goto IL_0070;
			}
			if (htPart != null && string.Equals(htConnectionComponent_0.Variant, "SingleEnds", StringComparison.OrdinalIgnoreCase))
			{
				num = I0SMQYsuENK(htSteelModel_0, htConnectionComponent_0, htPart);
			}
			else
			{
				num = ((htPart != null && htPart2 != null && string.Equals(htConnectionComponent_0.Variant, "Chevron", StringComparison.OrdinalIgnoreCase)) ? C7YMQF2UUuO(htSteelModel_0, htConnectionComponent_0, htPart, htPart2) : ((htPart != null && htPart2 != null) ? psbMQqNluXq(htSteelModel_0, htConnectionComponent_0, htPart, htPart2) : 0));
			}
		}
		goto IL_0081;
	}

	public static void EyJMQRKpmo6(HtSteelModel? htSteelModel_0)
	{
		if (htSteelModel_0 == null || htSteelModel_0.Components.Count == 0 || htSteelModel_0.Parts.Any((HtPart p) => p.Holes != null && p.Holes.Count > 0))
		{
			return;
		}
		foreach (HtConnectionComponent component in htSteelModel_0.Components)
		{
			guWMQJQ2lF5(htSteelModel_0, component);
		}
	}

	private static void guWMQJQ2lF5(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0)
	{
		if (htSteelModel_0 == null || htConnectionComponent_0 == null || htConnectionComponent_0.PartIds.Count == 0)
		{
			return;
		}
		List<HtHole3D> list = new List<HtHole3D>();
		HashSet<string> hashSet = new HashSet<string>(htConnectionComponent_0.PartIds, StringComparer.Ordinal);
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		foreach (string partId in htConnectionComponent_0.PartIds)
		{
			HtPart htPart = htSteelModel_0.FindPart(partId);
			if (htPart == null || htPart.Kind != HtPartKind.BoltGroup)
			{
				continue;
			}
			foreach (HtHole3D item in HtPartSolidBuilder.docMwipZsVL(htPart))
			{
				item.SourceComponentId = htConnectionComponent_0.Id;
				list.Add(item);
				if (!(item.Center.X >= num))
				{
					num = item.Center.X;
				}
				if (!(item.Center.X <= num2))
				{
					num2 = item.Center.X;
				}
				if (!(item.Center.Y >= num3))
				{
					num3 = item.Center.Y;
				}
				if (!(item.Center.Y <= num4))
				{
					num4 = item.Center.Y;
				}
				if (!(item.Center.Z >= num5))
				{
					num5 = item.Center.Z;
				}
				if (item.Center.Z > num6)
				{
					num6 = item.Center.Z;
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part.Kind == HtPartKind.BoltGroup || string.Equals(part.Role, "Weld", StringComparison.OrdinalIgnoreCase) || string.Equals(part.Role, "SagRod", StringComparison.OrdinalIgnoreCase) || string.Equals(part.Role, "Stiffener", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (part.Kind == HtPartKind.Plate)
			{
				string text = part.Mark ?? string.Empty;
				if (text.StartsWith("ST-", StringComparison.OrdinalIgnoreCase) || text.IndexOf("-ST", StringComparison.OrdinalIgnoreCase) >= 0 || !hashSet.Contains(part.Id))
				{
					continue;
				}
			}
			double num7 = Math.Min(part.Start.X, part.End.X);
			double num8 = Math.Max(part.Start.X, part.End.X);
			double num9 = Math.Min(part.Start.Y, part.End.Y);
			double num10 = Math.Max(part.Start.Y, part.End.Y);
			double num11 = Math.Min(part.Start.Z, part.End.Z);
			double num12 = Math.Max(part.Start.Z, part.End.Z);
			double num13 = Math.Max(part.Section?.DepthStart ?? 150.0, Math.Max(part.Section?.DepthEnd ?? 150.0, part.Section?.TopFlangeWidthStart ?? 150.0)) + 140.0;
			if (num2 < num7 - num13 || num > num8 + num13 || num4 < num9 - num13 || num3 > num10 + num13 || num6 < num11 - num13 || num5 > num12 + num13)
			{
				continue;
			}
			foreach (HtHole3D item2 in list)
			{
				if (!(item2.Center.X < num7 - num13) && !(item2.Center.X > num8 + num13) && !(item2.Center.Y < num9 - num13) && !(item2.Center.Y > num10 + num13) && !(item2.Center.Z < num11 - num13) && !(item2.Center.Z > num12 + num13))
				{
					if (part.Holes == null)
					{
						part.Holes = new List<HtHole3D>();
					}
					part.Holes.Add(item2);
				}
			}
		}
	}

	private static double QYwMQD2Qbxg(IList<V3> ilist_0)
	{
		V3 v = new V3(0.0, 0.0, 0.0);
		for (int i = 0; i < ilist_0.Count; i++)
		{
			v += V3.Cross(ilist_0[i], ilist_0[(i + 1) % ilist_0.Count]);
		}
		return v.Length * 0.5;
	}

	private static V3 Xm0MQbPvakt(IList<V3> ilist_0)
	{
		V3 v = new V3(0.0, 0.0, 0.0);
		foreach (V3 item in ilist_0)
		{
			v += item;
		}
		return v * (1.0 / (double)ilist_0.Count);
	}

	private static int MbUMQvt2Vgg(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0)
	{
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals27 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals27.model = htSteelModel_0;
		CS_0024_003C_003E8__locals27.KGZJFqGN4BT = htConnectionComponent_0;
		if (CS_0024_003C_003E8__locals27.KGZJFqGN4BT != null && CS_0024_003C_003E8__locals27.KGZJFqGN4BT.IncludeWelds && CS_0024_003C_003E8__locals27.KGZJFqGN4BT.WeldSizeMm > 0.5)
		{
			double num = Math.Max(3.0, Math.Min(20.0, CS_0024_003C_003E8__locals27.KGZJFqGN4BT.WeldSizeMm));
			List<HtPart> list = (from id in CS_0024_003C_003E8__locals27.KGZJFqGN4BT.PartIds
				select CS_0024_003C_003E8__locals27.model.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, id, StringComparison.Ordinal)) into p
				where p != null && p.Kind == HtPartKind.Plate && !string.Equals(p.Role, "Weld", StringComparison.OrdinalIgnoreCase) && !string.Equals(p.Mark, "PL-WASH", StringComparison.OrdinalIgnoreCase)
				select p).Cast<HtPart>().ToList();
			CS_0024_003C_003E8__locals27.UxiJF5ujnA0 = new Dictionary<string, PartSolid>(StringComparer.Ordinal);
			CS_0024_003C_003E8__locals27.Jj7JFujSKjf = new Dictionary<string, double>(StringComparer.Ordinal);
			CS_0024_003C_003E8__locals27.kCeJF1DUw8K = new Dictionary<string, V3>(StringComparer.Ordinal);
			CS_0024_003C_003E8__locals27.sl0JF7FknY2 = new HashSet<string>(StringComparer.Ordinal);
			CS_0024_003C_003E8__locals27.gkUJFgu421M = 0;
			CS_0024_003C_003E8__locals27.c0GJFOjY0nX = 0;
			foreach (HtPart v9aJFoFr2sR in list)
			{
				PartSolid partSolid = CS_0024_003C_003E8__locals27.PViJFSYVx54(v9aJFoFr2sR);
				if (partSolid == null || partSolid.Faces.Count < 4)
				{
					continue;
				}
				SolidFace solidFace2 = partSolid.Faces.OrderByDescending((SolidFace f) => QYwMQD2Qbxg(f.Vertices)).First();
				V3 Ym2JFFx9t1Y = solidFace2.Normal.Normalize();
				double num2 = partSolid.Faces.SelectMany((SolidFace f) => f.Vertices).Max((V3 a) => V3.Dot(a, Ym2JFFx9t1Y)) - partSolid.Faces.SelectMany((SolidFace f) => f.Vertices).Min((V3 a) => V3.Dot(a, Ym2JFFx9t1Y));
				_ = v9aJFoFr2sR.Section?.DepthStart;
				bool flag = !(num2 < 18.0) || v9aJFoFr2sR.Mark.StartsWith("BP", StringComparison.OrdinalIgnoreCase) || v9aJFoFr2sR.Mark.StartsWith("EP", StringComparison.OrdinalIgnoreCase);
				bool flag2 = v9aJFoFr2sR.Mark.StartsWith("ST", StringComparison.OrdinalIgnoreCase);
				double val = (((Math.Abs(num - 6.0) < 0.1) & flag) ? 8.0 : num);
				if (!flag || !(CS_0024_003C_003E8__locals27.KGZJFqGN4BT.WeldPlateMm > 0.5))
				{
					if (flag2 && !(CS_0024_003C_003E8__locals27.KGZJFqGN4BT.WeldStiffenerMm <= 0.5))
					{
						val = Math.Max(3.0, Math.Min(25.0, CS_0024_003C_003E8__locals27.KGZJFqGN4BT.WeldStiffenerMm));
					}
				}
				else
				{
					val = Math.Max(3.0, Math.Min(25.0, CS_0024_003C_003E8__locals27.KGZJFqGN4BT.WeldPlateMm));
				}
				val = Math.Min(val, Math.Max(3.0, num2 * 0.7));
				List<HtPart> list2 = new List<HtPart>();
				HtAssembly htAssembly = CS_0024_003C_003E8__locals27.model.Assemblies.FirstOrDefault((HtAssembly x) => string.Equals(x.Id, v9aJFoFr2sR.AssemblyId, StringComparison.Ordinal));
				HtPart htPart = ((htAssembly != null) ? CS_0024_003C_003E8__locals27.model.FindPart(htAssembly.MainPartId) : null);
				if (htPart != null && htPart != v9aJFoFr2sR && htPart.Kind != HtPartKind.BoltGroup && !string.Equals(htPart.Role, "Bracing", StringComparison.OrdinalIgnoreCase))
				{
					list2.Add(htPart);
				}
				list2.AddRange(list.Where((HtPart o) => o != v9aJFoFr2sR && string.Equals(o.AssemblyId, v9aJFoFr2sR.AssemblyId, StringComparison.Ordinal)));
				foreach (HtPart item in list2)
				{
					PartSolid partSolid2 = CS_0024_003C_003E8__locals27.PViJFSYVx54(item);
					if (partSolid2 == null)
					{
						continue;
					}
					foreach (SolidFace face in partSolid.Faces)
					{
						if (face.Vertices.Count < 3)
						{
							continue;
						}
						V3 v = CS_0024_003C_003E8__locals27.uF4JFWjDWde(v9aJFoFr2sR, face);
						V3 v2 = Xm0MQbPvakt(face.Vertices);
						bool flag3 = Math.Abs(V3.Dot(v, Ym2JFFx9t1Y)) < 0.3;
						foreach (SolidFace face2 in partSolid2.Faces)
						{
							if (face2.Vertices.Count < 3)
							{
								continue;
							}
							V3 v3 = CS_0024_003C_003E8__locals27.uF4JFWjDWde(item, face2);
							if (V3.Dot(v, v3) > -0.985 || Math.Abs(V3.Dot(v2 - face2.Vertices[0], v3)) > 3.5)
							{
								continue;
							}
							V3 v4 = Xm0MQbPvakt(face2.Vertices);
							V3 v3_ = v2 - v3 * V3.Dot(v2 - face2.Vertices[0], v3);
							V3 v3_2 = v4 - v * V3.Dot(v4 - face.Vertices[0], v);
							if (!omrMQ4VOkIt(v3_, face2.Vertices, v3, 2.0) && !omrMQ4VOkIt(v3_2, face.Vertices, v, 2.0))
							{
								continue;
							}
							if (flag3)
							{
								int count = face.Vertices.Count;
								for (int num3 = 0; num3 < count; num3++)
								{
									V3 v5 = face.Vertices[num3];
									V3 v6 = face.Vertices[(num3 + 1) % count];
									if (Math.Abs(V3.Dot(v6 - v5, Ym2JFFx9t1Y)) <= 0.5 && (omrMQ4VOkIt(v5 - v3 * V3.Dot(v5 - face2.Vertices[0], v3), face2.Vertices, v3, 3.0) || omrMQ4VOkIt(v6 - v3 * V3.Dot(v6 - face2.Vertices[0], v3), face2.Vertices, v3, 3.0)))
									{
										double num4 = ((V3.Dot(v5 - v2, Ym2JFFx9t1Y) < 0.0) ? (-1.0) : 1.0);
										CS_0024_003C_003E8__locals27.P6XJF8l5E46(v9aJFoFr2sR, v5, v6, Ym2JFFx9t1Y * num4, v3, val);
									}
								}
								continue;
							}
							IList<V3> list3 = ((QYwMQD2Qbxg(face2.Vertices) > QYwMQD2Qbxg(face.Vertices)) ? face.Vertices : face2.Vertices);
							V3 v7 = Xm0MQbPvakt(list3);
							for (int num5 = 0; num5 < list3.Count; num5++)
							{
								V3 v8 = list3[num5];
								V3 v9 = list3[(num5 + 1) % list3.Count];
								V3 v10 = V3.Cross(v3, (v9 - v8).Normalize());
								if (V3.Dot(v10, (v8 + v9) * 0.5 - v7) < 0.0)
								{
									v10 = -v10;
								}
								CS_0024_003C_003E8__locals27.P6XJF8l5E46(v9aJFoFr2sR, v8, v9, v3, v10, val);
							}
						}
					}
				}
			}
			return CS_0024_003C_003E8__locals27.gkUJFgu421M;
		}
		return 0;
	}

	private static void SSpMQBcCxcf(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, string string_2, string string_3, V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, double double_0)
	{
		if ((v3_1 - v3_0).Length >= 12.0)
		{
			double num = Math.Max(7.5, double_0 * 1.35);
			string mark = string.Format(CultureInfo.InvariantCulture, "W-z{0:0}", double_0);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = string_2,
				Kind = HtPartKind.Plate,
				Role = "Weld",
				Mark = mark,
				AssemblyId = string_3,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v3_0),
				End = r34MQhyN2KH(v3_1),
				LocalU = r34MQhyN2KH(v3_2.Normalize()),
				LocalV = r34MQhyN2KH(v3_3.Normalize()),
				Outline2D = new List<HtPoint2>
				{
					new HtPoint2(0.0 - num, 0.0),
					new HtPoint2(0.0, num),
					new HtPoint2(num, 0.0),
					new HtPoint2(0.0, 0.0 - num)
				},
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "Hàn góc z={0:0}mm (AWS E70XX)", double_0), "E70XX", num * 2.0, num * 2.0)
			});
		}
	}

	private static void AOyMQGxaPNv(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0)
	{
		HZaM6Pooipp(htSteelModel_0, htPart_0);
		htConnectionComponent_0.PartIds.Add(htPart_0.Id);
	}

	private static HtPoint3 r34MQhyN2KH(V3 v3_0)
	{
		return new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z);
	}

	private static V3 nbgMQwZOi59(HtPoint3 htPoint3_0)
	{
		return new V3(htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z);
	}

	private static double bsqMQQj5inS(HtSectionAnchor htSectionAnchor_0, double double_0)
	{
		return htSectionAnchor_0 switch
		{
			HtSectionAnchor.TopCenter => (0.0 - double_0) * 0.5, 
			HtSectionAnchor.BottomCenter => double_0 * 0.5, 
			_ => 0.0, 
		};
	}

	private static List<HtPoint2> tcsMQ6OIuiv(double double_0, double double_1, double double_2, double double_3, double double_4 = 0.0)
	{
		double num = Math.Max(30.0, double_0);
		double num2 = Math.Max(40.0, double_1);
		double num3 = Math.Max(0.0, Math.Min(double_3, Math.Min(num * 0.42, num2 * 0.35)));
		double num4 = Math.Max(0.0, Math.Min(double_2, Math.Min(num * 0.78, num2 * 0.78)));
		double num5 = Math.Min(num2 - num3 - 12.0, num4 * 1.45);
		double num6 = ((num2 <= 1.0) ? 0.0 : (double_4 * (num3 / num2)));
		double x = Math.Min(num - 12.0, Math.Max(num3, num6 + num3));
		double x2 = Math.Max(double_4 + 16.0, num - num4);
		List<HtPoint2> list = new List<HtPoint2>(6);
		if (num3 <= 1.0)
		{
			list.Add(new HtPoint2(0.0, 0.0));
			list.Add(new HtPoint2(num, 0.0));
		}
		else
		{
			list.Add(new HtPoint2(x, 0.0));
			list.Add(new HtPoint2(num, 0.0));
		}
		if (num4 <= 1.0)
		{
			list.Add(new HtPoint2(num, num2));
		}
		else
		{
			list.Add(new HtPoint2(num, Math.Max(14.0, num2 - num5)));
			list.Add(new HtPoint2(x2, num2));
		}
		list.Add(new HtPoint2(double_4, num2));
		if (num3 > 1.0)
		{
			list.Add(new HtPoint2(num6, num3));
		}
		return list;
	}

	private static List<HtPoint2> lDqMQrArubq(double double_0, double double_1, double double_2, double double_3)
	{
		double num = Math.Max(25.0, double_0 * 0.5);
		double num2 = Math.Max(18.0, double_1 * 0.5);
		double num3 = Math.Max(0.0, Math.Min(double_3, Math.Min(num2 * 0.72, num * 0.35)));
		double num4 = Math.Max(0.0, Math.Min(double_2, Math.Min(num2 * 0.78, num * 0.42)));
		List<HtPoint2> list = new List<HtPoint2>(8);
		if (num3 <= 1.0)
		{
			list.Add(new HtPoint2(0.0 - num, 0.0 - num2));
			list.Add(new HtPoint2(num, 0.0 - num2));
		}
		else
		{
			list.Add(new HtPoint2(0.0 - num + num3, 0.0 - num2));
			list.Add(new HtPoint2(num - num3, 0.0 - num2));
			list.Add(new HtPoint2(num, 0.0 - num2 + num3));
		}
		if (num4 <= 1.0)
		{
			list.Add(new HtPoint2(num, num2));
			list.Add(new HtPoint2(0.0 - num, num2));
		}
		else
		{
			list.Add(new HtPoint2(num, num2 - num4));
			list.Add(new HtPoint2(num - num4, num2));
			list.Add(new HtPoint2(0.0 - num + num4, num2));
			list.Add(new HtPoint2(0.0 - num, num2 - num4));
		}
		if (num3 > 1.0)
		{
			list.Add(new HtPoint2(0.0 - num, 0.0 - num2 + num3));
		}
		return list;
	}

	private static int qVdMQXIOj53(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, double double_0)
	{
		double num = ((htPart_0.Start.Z <= htPart_0.End.Z) ? htPart_0.Start.Z : htPart_0.End.Z);
		if (!htConnectionComponent_0.BaseElevationMm.HasValue)
		{
			double num2 = Math.Max(14.0, htConnectionComponent_0.EndPlateThicknessMm);
			htConnectionComponent_0.BaseElevationMm = ((Math.Abs(num - num2) >= 1.0 && !(Math.Abs(num) < 1.0)) ? num : 0.0);
		}
		else if (htConnectionComponent_0.LastColumnBottomMm.HasValue && Math.Abs(num - htConnectionComponent_0.LastColumnBottomMm.Value) > 1.0)
		{
			htConnectionComponent_0.BaseElevationMm = num;
		}
		double value = htConnectionComponent_0.BaseElevationMm.Value;
		if (Math.Abs(value) >= 0.01)
		{
			htPart_0.Start = new HtPoint3(htPart_0.Start.X, htPart_0.Start.Y, htPart_0.Start.Z - value);
			htPart_0.End = new HtPoint3(htPart_0.End.X, htPart_0.End.Y, htPart_0.End.Z - value);
			int count = htConnectionComponent_0.PartIds.Count;
			int result;
			try
			{
				result = i9FMQ04rl0K(htSteelModel_0, htConnectionComponent_0, htPart_0, double_0);
			}
			finally
			{
				htPart_0.Start = new HtPoint3(htPart_0.Start.X, htPart_0.Start.Y, htPart_0.Start.Z + value);
				htPart_0.End = new HtPoint3(htPart_0.End.X, htPart_0.End.Y, htPart_0.End.Z + value);
			}
			int BcyJFpaF3nR;
			for (BcyJFpaF3nR = count; BcyJFpaF3nR < htConnectionComponent_0.PartIds.Count; BcyJFpaF3nR++)
			{
				HtPart htPart = htSteelModel_0.Parts.FirstOrDefault((HtPart x) => string.Equals(x.Id, htConnectionComponent_0.PartIds[BcyJFpaF3nR], StringComparison.Ordinal));
				if (htPart != null)
				{
					htPart.Start = new HtPoint3(htPart.Start.X, htPart.Start.Y, htPart.Start.Z + value);
					htPart.End = new HtPoint3(htPart.End.X, htPart.End.Y, htPart.End.Z + value);
				}
			}
			htConnectionComponent_0.Origin = new HtPoint3(htConnectionComponent_0.Origin.X, htConnectionComponent_0.Origin.Y, htConnectionComponent_0.Origin.Z + value);
			htConnectionComponent_0.LastColumnBottomMm = Math.Min(htPart_0.Start.Z, htPart_0.End.Z);
			return result;
		}
		int result2 = i9FMQ04rl0K(htSteelModel_0, htConnectionComponent_0, htPart_0, double_0);
		htConnectionComponent_0.LastColumnBottomMm = Math.Min(htPart_0.Start.Z, htPart_0.End.Z);
		return result2;
	}

	private static int i9FMQ04rl0K(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, double double_0)
	{
		HtPart AxMJYLhXbwA = htPart_0;
		bool flag = AxMJYLhXbwA.Start.Z <= AxMJYLhXbwA.End.Z;
		double KAPJYnEhynm = (flag ? (AxMJYLhXbwA.Section?.DepthStart ?? 400.0) : (AxMJYLhXbwA.Section?.DepthEnd ?? 400.0));
		double AoOJYsLAdmP = (flag ? (AxMJYLhXbwA.Section?.DepthEnd ?? KAPJYnEhynm) : (AxMJYLhXbwA.Section?.DepthStart ?? KAPJYnEhynm));
		double num = (flag ? (AxMJYLhXbwA.Section?.TopFlangeWidthStart ?? 250.0) : (AxMJYLhXbwA.Section?.TopFlangeWidthEnd ?? 250.0));
		double num2 = AxMJYLhXbwA.Section?.WebThickness ?? 8.0;
		double num3 = AxMJYLhXbwA.Section?.TopFlangeThickness ?? 14.0;
		HtISection? section = AxMJYLhXbwA.Section;
		object obj;
		if (section != null)
		{
			obj = section.Material;
			if (obj != null)
			{
				goto IL_00e3;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Q355";
		goto IL_00e3;
		IL_00e3:
		string string_ = (string)obj;
		string a = (htConnectionComponent_0.Variant ?? "MomentStiffened").Trim();
		bool flag2 = string.Equals(a, "PinnedBase", StringComparison.OrdinalIgnoreCase);
		bool flag3 = string.Equals(a, "FlangeStiffened", StringComparison.OrdinalIgnoreCase);
		double B4hJFz7cw51 = Math.Max(14.0, htConnectionComponent_0.EndPlateThicknessMm);
		double num4 = Math.Max(8.0, htConnectionComponent_0.StiffenerThicknessMm);
		double num5 = Math.Max(60.0, htConnectionComponent_0.ExtensionMm);
		double num6 = Math.Max(16.0, htConnectionComponent_0.BoltDiameterMm);
		int num7 = Math.Max(2, htConnectionComponent_0.BoltRows);
		double double_1 = Math.Max(0.0, htConnectionComponent_0.ChamferOuterMm);
		double double_2 = Math.Max(0.0, htConnectionComponent_0.ChamferInnerMm);
		if (flag)
		{
			AxMJYLhXbwA.Start = new HtPoint3(AxMJYLhXbwA.Start.X, AxMJYLhXbwA.Start.Y, B4hJFz7cw51);
		}
		else
		{
			AxMJYLhXbwA.End = new HtPoint3(AxMJYLhXbwA.End.X, AxMJYLhXbwA.End.Y, B4hJFz7cw51);
		}
		HtPoint3 v1iJYHvRZ3g = (flag ? AxMJYLhXbwA.Start : AxMJYLhXbwA.End);
		HtPoint3 htPoint = (flag ? AxMJYLhXbwA.End : AxMJYLhXbwA.Start);
		double E7vJYVBIEDt = Math.Max(500.0, htPoint.Z - B4hJFz7cw51);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(AxMJYLhXbwA);
		V3 width = partAxisFrame.Width;
		V3 ky1JYUQprjh = partAxisFrame.Depth;
		V3 v = nbgMQwZOi59(v1iJYHvRZ3g) + ky1JYUQprjh * bsqMQQj5inS(AxMJYLhXbwA.Anchor, KAPJYnEhynm);
		htConnectionComponent_0.Origin = r34MQhyN2KH(v);
		double num8 = KAPJYnEhynm + num5 * 2.0;
		double num9 = ((htConnectionComponent_0.EndPlateWidthMm <= 50.0) ? (num + 140.0) : htConnectionComponent_0.EndPlateWidthMm);
		int num10 = 0;
		V3 v2 = new V3(v.X, v.Y, B4hJFz7cw51 * 0.5);
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:BP:" + AxMJYLhXbwA.Id,
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = "BP-1",
			AssemblyId = AxMJYLhXbwA.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v2 - ky1JYUQprjh * (num8 * 0.5)),
			End = r34MQhyN2KH(v2 + ky1JYUQprjh * (num8 * 0.5)),
			LocalU = r34MQhyN2KH(width),
			LocalV = new HtPoint3(0.0, 0.0, 1.0),
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", B4hJFz7cw51, num9, num8), string_, num9, B4hJFz7cw51)
		});
		num10 = 1;
		double num11 = ((htConnectionComponent_0.StiffenerWidthMm <= 50.0) ? Math.Max(220.0, KAPJYnEhynm * 0.65) : htConnectionComponent_0.StiffenerWidthMm);
		double num12 = Math.Max(75.0, num5 - 15.0);
		double num13 = ((num7 < 3) ? (num * 0.72) : Math.Min(num9 - 110.0, Math.Max(num * 0.9, (double)(num7 - 1) * num6 * 4.8)));
		double num14 = ((htConnectionComponent_0.BoltGaugeMm <= 50.0) ? num13 : Math.Max(htConnectionComponent_0.BoltGaugeMm, num13));
		if (!flag2 && htConnectionComponent_0.IncludeTransverseStiffener)
		{
			double[] array = ((num7 % 2 == 1) ? new double[2]
			{
				(0.0 - num14) * 0.25,
				num14 * 0.25
			} : new double[2]
			{
				0.0 - Math.Max(55.0, num * 0.5 - num4 * 0.5),
				Math.Max(55.0, num * 0.5 - num4 * 0.5)
			});
			V3 v3 = CL5M6DJcciU(B4hJFz7cw51 + num11);
			double num15 = tnoM6JfNvbE(B4hJFz7cw51 + num11);
			double num16 = V3.Dot(v - nbgMQwZOi59(v1iJYHvRZ3g), ky1JYUQprjh);
			double num17 = V3.Dot(v3 - nbgMQwZOi59(v1iJYHvRZ3g), ky1JYUQprjh);
			for (int i = -1; i <= 1; i += 2)
			{
				V3 v4 = ky1JYUQprjh * i;
				double num18 = num16 + (double)i * (KAPJYnEhynm * 0.5);
				double double_3 = (num17 + (double)i * (num15 * 0.5) - num18) * (double)i;
				List<HtPoint2> collection = tcsMQ6OIuiv(num12, num11, double_1, double_2, double_3);
				for (int j = 0; j < array.Length; j++)
				{
					double num19 = array[j];
					V3 v5 = new V3(v.X, v.Y, B4hJFz7cw51) + v4 * (KAPJYnEhynm * 0.5) + width * num19;
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = string.Format(CultureInfo.InvariantCulture, "C:BP-ST:{0}:{1}:{2}", (i >= 0) ? "R" : "L", j + 1, AxMJYLhXbwA.Id),
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-BP",
						AssemblyId = AxMJYLhXbwA.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = r34MQhyN2KH(v5 - width * (num4 * 0.5)),
						End = r34MQhyN2KH(v5 + width * (num4 * 0.5)),
						LocalU = r34MQhyN2KH(v4),
						LocalV = new HtPoint3(0.0, 0.0, 1.0),
						Outline2D = new List<HtPoint2>(collection),
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num4, num12, num11), string_, num12, num11)
					});
					num10++;
				}
			}
		}
		if (!flag2 && !flag3 && htConnectionComponent_0.IncludeWebStiffener)
		{
			double num20 = Math.Max(60.0, (num - num2) * 0.46);
			double num21 = num11 * 0.85;
			List<HtPoint2> collection2 = tcsMQ6OIuiv(num20, num21, double_1, double_2);
			for (int k = -1; k <= 1; k += 2)
			{
				V3 v6 = width * k;
				V3 v7 = new V3(v.X, v.Y, B4hJFz7cw51) + v6 * (num2 * 0.5);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:BP-STW:" + ((k >= 0) ? "B:" : "F:") + AxMJYLhXbwA.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-BPW",
					AssemblyId = AxMJYLhXbwA.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v7 - ky1JYUQprjh * (num4 * 0.5)),
					End = r34MQhyN2KH(v7 + ky1JYUQprjh * (num4 * 0.5)),
					LocalU = r34MQhyN2KH(v6),
					LocalV = new HtPoint3(0.0, 0.0, 1.0),
					Outline2D = new List<HtPoint2>(collection2),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num4, num20, num21), string_, num20, num21)
				});
				num10++;
			}
		}
		for (int l = 0; l < htConnectionComponent_0.ExtraStiffenerPairs; l++)
		{
			double double_4 = B4hJFz7cw51 + num11 + 60.0 + (double)l * 200.0;
			V3 v8 = CL5M6DJcciU(double_4);
			double num22 = Math.Max(100.0, tnoM6JfNvbE(double_4) - 2.0 * num3);
			double num23 = Math.Max(60.0, (num - num2) * 0.48);
			List<HtPoint2> collection3 = lDqMQrArubq(num22, num23, double_1, double_2);
			for (int m = -1; m <= 1; m += 2)
			{
				V3 v9 = width * m;
				V3 v10 = v8 + v9 * (num2 * 0.5 + num23 * 0.5);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = string.Format(CultureInfo.InvariantCulture, "C:BP-EXST:{0}:{1}:{2}", l + 1, (m >= 0) ? "B" : "F", AxMJYLhXbwA.Id),
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-ADD",
					AssemblyId = AxMJYLhXbwA.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v10 - V3.UnitZ * (num4 * 0.5)),
					End = r34MQhyN2KH(v10 + V3.UnitZ * (num4 * 0.5)),
					LocalU = r34MQhyN2KH(ky1JYUQprjh),
					LocalV = r34MQhyN2KH(v9),
					Outline2D = new List<HtPoint2>(collection3),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num4, num23, num22), string_, num22, num23)
				});
				num10++;
			}
		}
		List<HtPoint2> list = new List<HtPoint2>(num7);
		for (int n = 0; n < num7; n++)
		{
			double x = ((num7 != 1) ? (-0.5 * num14 + num14 * (double)n / (double)(num7 - 1)) : 0.0);
			list.Add(new HtPoint2(x, 0.0));
		}
		for (int num24 = -1; num24 <= 1; num24 += 2)
		{
			V3 v11 = new V3(v.X, v.Y, 0.0) + ky1JYUQprjh * ((double)num24 * (KAPJYnEhynm * 0.5 + num5 * 0.54));
			double num25 = ((htConnectionComponent_0.ExtraPlateCount <= 0) ? 0.0 : 10.0);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:ANCHOR:" + ((num24 >= 0) ? "R:" : "L:") + AxMJYLhXbwA.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "AB-{0}M{1:0}", num7, num6),
				AssemblyId = AxMJYLhXbwA.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(v11.X, v11.Y, -380.0),
				End = new HtPoint3(v11.X, v11.Y, B4hJFz7cw51 + num25 + num6 * 2.1),
				LocalU = r34MQhyN2KH(width),
				LocalV = r34MQhyN2KH(ky1JYUQprjh * num24),
				BoltPoints2D = new List<HtPoint2>(list),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "NEO-{0}xM{1:0} ({2})", num7, num6, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, num14, num6 + 2.0)
			});
			num10++;
			if (htConnectionComponent_0.ExtraPlateCount > 0)
			{
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:BP-WASH:" + ((num24 >= 0) ? "R:" : "L:") + AxMJYLhXbwA.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "PL-WASH",
					AssemblyId = AxMJYLhXbwA.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(new V3(v11.X, v11.Y, B4hJFz7cw51 + 5.0) - width * (num14 * 0.5 + 35.0)),
					End = r34MQhyN2KH(new V3(v11.X, v11.Y, B4hJFz7cw51 + 5.0) + width * (num14 * 0.5 + 35.0)),
					LocalU = r34MQhyN2KH(ky1JYUQprjh),
					LocalV = new HtPoint3(0.0, 0.0, 1.0),
					Section = xuPMQl7VQtp("PL10x70x" + Math.Round(num14 + 70.0), string_, 70.0, 10.0)
				});
				num10++;
			}
		}
		return num10;
		V3 CL5M6DJcciU(double num26)
		{
			double double_5 = tnoM6JfNvbE(num26);
			return new V3(v1iJYHvRZ3g.X, v1iJYHvRZ3g.Y, num26) + ky1JYUQprjh * bsqMQQj5inS(AxMJYLhXbwA.Anchor, double_5);
		}
		double tnoM6JfNvbE(double num27)
		{
			double num26 = Math.Max(0.0, Math.Min(1.0, (num27 - B4hJFz7cw51) / E7vJYVBIEDt));
			return KAPJYnEhynm + (AoOJYsLAdmP - KAPJYnEhynm) * num26;
		}
	}

	private static void SUKMQ2h1qOL(HtPart htPart_0, bool bool_0, out V3 v3_0, out V3 v3_1)
	{
		double num = htPart_0.Section?.DepthStart ?? 500.0;
		double num2 = htPart_0.Section?.DepthEnd ?? 500.0;
		V3 v = new V3(htPart_0.StartCutDxPerDz, 0.0, 1.0);
		V3 v2 = new V3(htPart_0.EndCutDxPerDz, 0.0, 1.0);
		V3 v3 = nbgMQwZOi59(htPart_0.Start) - v * num;
		V3 v4 = nbgMQwZOi59(htPart_0.End) - v2 * num2;
		if (bool_0)
		{
			v3_0 = v3;
			v3_1 = (((v4 - v3).Length <= 0.001) ? V3.UnitX : (v4 - v3).Normalize());
		}
		else
		{
			v3_0 = v4;
			v3_1 = (((v3 - v4).Length <= 0.001) ? (-V3.UnitX) : (v3 - v4).Normalize());
		}
	}

	public static bool nQ0MQfekwOf(HtPart htPart_0, HtPart htPart_1)
	{
		if (htPart_0 == null || htPart_1 == null)
		{
			return false;
		}
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		V3 v = new V3(partAxisFrame.Depth.X, partAxisFrame.Depth.Y, 0.0);
		V3 v2 = new V3(htPart_1.End.X - htPart_1.Start.X, htPart_1.End.Y - htPart_1.Start.Y, 0.0);
		if (!(v.Length >= 0.0001) || !(v2.Length >= 0.0001))
		{
			return true;
		}
		return Math.Abs(V3.Dot(v.Normalize(), v2.Normalize())) >= 0.707;
	}

	private static int AtXMQIknPTC(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, HtPart htPart_1, double double_0)
	{
		HtPart yT7JYjoxDXx = htPart_0;
		HtPoint3 htPoint;
		bool flag;
		HtPoint3 wB6JYxr1nNI;
		double zMcJYMlGgXL;
		double TuPJY9DZ4JS;
		double num;
		double num2;
		double num3;
		object obj;
		if (nQ0MQfekwOf(yT7JYjoxDXx, htPart_1))
		{
			htPoint = ((!(flag = yT7JYjoxDXx.Start.Z <= yT7JYjoxDXx.End.Z)) ? yT7JYjoxDXx.End : yT7JYjoxDXx.Start);
			wB6JYxr1nNI = (flag ? yT7JYjoxDXx.End : yT7JYjoxDXx.Start);
			zMcJYMlGgXL = (flag ? (yT7JYjoxDXx.Section?.DepthStart ?? 400.0) : (yT7JYjoxDXx.Section?.DepthEnd ?? 400.0));
			TuPJY9DZ4JS = ((!flag) ? (yT7JYjoxDXx.Section?.DepthStart ?? 750.0) : (yT7JYjoxDXx.Section?.DepthEnd ?? 750.0));
			num = yT7JYjoxDXx.Section?.TopFlangeWidthEnd ?? 250.0;
			num2 = yT7JYjoxDXx.Section?.WebThickness ?? 8.0;
			num3 = yT7JYjoxDXx.Section?.TopFlangeThickness ?? 14.0;
			HtISection? section = yT7JYjoxDXx.Section;
			if (section != null)
			{
				obj = section.Material;
				if (obj != null)
				{
					goto IL_011d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Q355";
			goto IL_011d;
		}
		return 0;
		IL_011d:
		string text = (string)obj;
		bool flag2;
		HtPoint3 htPoint2 = ((!(flag2 = htPart_1.Start.DistanceTo(wB6JYxr1nNI) <= htPart_1.End.DistanceTo(wB6JYxr1nNI))) ? htPart_1.End : htPart_1.Start);
		HtPoint3 rgrJYCGHo50 = ((!flag2) ? htPart_1.Start : htPart_1.End);
		double num4 = (flag2 ? (htPart_1.Section?.DepthStart ?? TuPJY9DZ4JS) : (htPart_1.Section?.DepthEnd ?? TuPJY9DZ4JS));
		double num5 = (flag2 ? (htPart_1.Section?.TopFlangeWidthStart ?? num) : (htPart_1.Section?.TopFlangeWidthEnd ?? num));
		double num6 = htPart_1.Section?.WebThickness ?? 8.0;
		double num7 = htPart_1.Section?.TopFlangeThickness ?? 12.0;
		double num8 = Math.Max(14.0, htConnectionComponent_0.EndPlateThicknessMm);
		double num9 = Math.Max(8.0, htConnectionComponent_0.StiffenerThicknessMm);
		double num10 = Math.Max(50.0, htConnectionComponent_0.ExtensionMm);
		double num11 = Math.Max(0.0, htConnectionComponent_0.TopExtensionMm);
		double num12 = Math.Max(16.0, htConnectionComponent_0.BoltDiameterMm);
		int num13 = Math.Max(2, htConnectionComponent_0.BoltRows);
		int num14 = Math.Max(2, htConnectionComponent_0.BoltCols);
		int capacity = num13 * num14;
		double num15 = ((htConnectionComponent_0.EndPlateWidthMm <= 50.0) ? (Math.Max(num, num5) + 24.0) : htConnectionComponent_0.EndPlateWidthMm);
		double num16 = ((htConnectionComponent_0.BoltGaugeMm <= 40.0) ? (num5 * 0.62) : htConnectionComponent_0.BoltGaugeMm);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(yT7JYjoxDXx);
		V3 JkPJYmrObGO = partAxisFrame.Depth;
		double HSeJYNqphn6 = ((rgrJYCGHo50.X - htPoint.X < 0.0) ? (-1.0) : 1.0);
		if (!(Math.Abs(rgrJYCGHo50.X - htPoint.X) >= 10.0))
		{
			HSeJYNqphn6 = ((htPoint.X > double_0) ? (-1.0) : 1.0);
		}
		if (htPart_1.Anchor != HtSectionAnchor.TopCenter)
		{
			htPart_1.Anchor = HtSectionAnchor.TopCenter;
		}
		double RpXJYi4BDK7 = ((Math.Abs(rgrJYCGHo50.X - htPoint2.X) <= 20.0) ? (HSeJYNqphn6 * 0.1) : ((rgrJYCGHo50.Z - htPoint2.Z) / (rgrJYCGHo50.X - htPoint2.X)));
		double num17 = htPoint.X + JkPJYmrObGO.X * bsqMQQj5inS(yT7JYjoxDXx.Anchor, TuPJY9DZ4JS);
		double num18 = num17 - HSeJYNqphn6 * (TuPJY9DZ4JS * 0.5);
		double num19 = num17 + HSeJYNqphn6 * (TuPJY9DZ4JS * 0.5);
		double num20 = benM6beh2TD(num19);
		double num21 = benM6beh2TD(num18);
		string a = (htConnectionComponent_0.Variant ?? "VerticalInner").Trim();
		if (string.Equals(a, "HorizontalCap", StringComparison.OrdinalIgnoreCase))
		{
			double num22 = num20 - num4;
			double num23 = num22 - num8;
			double z = num22 - 2.0 * num8;
			if (!flag)
			{
				yT7JYjoxDXx.Start = new HtPoint3(yT7JYjoxDXx.Start.X, yT7JYjoxDXx.Start.Y, z);
			}
			else
			{
				yT7JYjoxDXx.End = new HtPoint3(yT7JYjoxDXx.End.X, yT7JYjoxDXx.End.Y, z);
			}
			wB6JYxr1nNI = ((!flag) ? yT7JYjoxDXx.Start : yT7JYjoxDXx.End);
			if (!flag2)
			{
				htPart_1.End = new HtPoint3(num19, wB6JYxr1nNI.Y, num20);
				htPart_1.EndCutDxPerDz = 0.0;
			}
			else
			{
				htPart_1.Start = new HtPoint3(num19, wB6JYxr1nNI.Y, num20);
				htPart_1.StartCutDxPerDz = 0.0;
			}
			htConnectionComponent_0.Origin = new HtPoint3((num18 + num19) * 0.5, wB6JYxr1nNI.Y, num23);
			int num24 = 0;
			double num25 = Math.Max(220.0, num21 - num22);
			double num26 = Math.Max(220.0, num20 - num22);
			bool flag3 = HSeJYNqphn6 > 0.0;
			HtPoint3 start = (flag3 ? new HtPoint3(num18, wB6JYxr1nNI.Y, num21) : new HtPoint3(num19, wB6JYxr1nNI.Y, num20));
			HtPoint3 end = ((!flag3) ? new HtPoint3(num18, wB6JYxr1nNI.Y, num21) : new HtPoint3(num19, wB6JYxr1nNI.Y, num20));
			double num27 = (flag3 ? num25 : num26);
			double num28 = ((!flag3) ? num25 : num26);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:K1-KNEE:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Beam,
				Role = "Rafter",
				Mark = htPart_1.Mark,
				AssemblyId = htPart_1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = start,
				End = end,
				Anchor = HtSectionAnchor.TopCenter,
				RotationDegrees = 0.0,
				StartCutDxPerDz = 0.0,
				EndCutDxPerDz = 0.0,
				Section = new HtISection
				{
					Name = string.Format(CultureInfo.InvariantCulture, "KNEE-T-({0:0}-{1:0})x{2:0}x{3:0}x{4:0}", num27, num28, num5, num6, num7),
					Material = text,
					DepthStart = num27,
					DepthEnd = num28,
					TopFlangeWidthStart = num5,
					TopFlangeWidthEnd = num5,
					BottomFlangeWidthStart = 0.0,
					BottomFlangeWidthEnd = 0.0,
					WebThickness = num6,
					TopFlangeThickness = num7,
					BottomFlangeThickness = 0.0
				}
			});
			num24++;
			double num29 = num18 - HSeJYNqphn6 * 15.0;
			double num30 = num19 + HSeJYNqphn6 * num10;
			double num31 = Math.Abs(num30 - num29);
			for (int i = -1; i <= 1; i += 2)
			{
				double z2 = num23 + (double)i * (num8 * 0.5);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:EP-HORIZ:" + ((i >= 0) ? "RAF:" : "COL:") + yT7JYjoxDXx.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = ((i >= 0) ? "EP-1R" : "EP-1C"),
					AssemblyId = ((i >= 0) ? htPart_1.AssemblyId : yT7JYjoxDXx.AssemblyId),
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(num29, wB6JYxr1nNI.Y, z2),
					End = new HtPoint3(num30, wB6JYxr1nNI.Y, z2),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = new HtPoint3(0.0, 0.0, 1.0),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num8, num15, num31), text, num15, num8)
				});
				num24++;
			}
			double num32 = ((htConnectionComponent_0.CapPlateThicknessMm <= 1.0) ? 16.0 : htConnectionComponent_0.CapPlateThicknessMm);
			if (htConnectionComponent_0.IncludeCapPlate)
			{
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:CP-OUTER:" + yT7JYjoxDXx.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "CP-END",
					AssemblyId = htPart_1.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(num18 - HSeJYNqphn6 * (num32 * 0.5), wB6JYxr1nNI.Y, num22),
					End = new HtPoint3(num18 - HSeJYNqphn6 * (num32 * 0.5), wB6JYxr1nNI.Y, num21),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{2:0}x{0:0}x{1:0}", num15, num25, num32), text, num15, num32)
				});
				num24++;
			}
			double num33 = ((htConnectionComponent_0.StiffenerWidthMm <= 30.0) ? Math.Max(65.0, (num - num6 - 12.0) * 0.5) : htConnectionComponent_0.StiffenerWidthMm);
			for (int j = -1; j <= 1; j += 2)
			{
				double y = wB6JYxr1nNI.Y + (double)j * (num6 * 0.5 + num33 * 0.5);
				if (htConnectionComponent_0.IncludeTransverseStiffener)
				{
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = "C:ST-HORIZ:VERT:" + ((j >= 0) ? "B:" : "F:") + yT7JYjoxDXx.Id,
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-EAVE",
						AssemblyId = htPart_1.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = new HtPoint3(num19, y, num22),
						End = new HtPoint3(num19, y, num20 - num7),
						LocalU = new HtPoint3(0.0, 1.0, 0.0),
						LocalV = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num33, num4 - num7), text, num33, num9)
					});
					num24++;
				}
				if (htConnectionComponent_0.IncludeDiagonalStiffener)
				{
					V3 v = new V3(num18 + HSeJYNqphn6 * 14.0, y, num22);
					V3 v2 = new V3(num19 - HSeJYNqphn6 * (num9 * 0.5), y, num20 - num7);
					V3 v3_ = V3.Cross((v2 - v).Normalize(), V3.UnitY).Normalize();
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = "C:ST-HORIZ:DIAG:" + ((j >= 0) ? "B:" : "F:") + yT7JYjoxDXx.Id,
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-DIAG",
						AssemblyId = htPart_1.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = r34MQhyN2KH(v),
						End = r34MQhyN2KH(v2),
						LocalU = new HtPoint3(0.0, 1.0, 0.0),
						LocalV = r34MQhyN2KH(v3_),
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num33, (v2 - v).Length), text, num33, num9)
					});
					num24++;
				}
			}
			if (htConnectionComponent_0.IncludeHaunch)
			{
				double num34 = ((htConnectionComponent_0.HaunchDepthMm <= 1.0) ? Math.Max(60.0, num10 - 10.0) : htConnectionComponent_0.HaunchDepthMm);
				double num35 = ((!(htConnectionComponent_0.HaunchLengthMm <= 1.0)) ? Math.Min(htConnectionComponent_0.HaunchLengthMm, num10 - 8.0) : (num10 - 8.0));
				double num36 = ((htConnectionComponent_0.HaunchLengthMm <= 1.0) ? num10 : num35);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:ST-HORIZ:HAUNCH:" + yT7JYjoxDXx.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-HAUNCH",
					AssemblyId = yT7JYjoxDXx.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(num19, wB6JYxr1nNI.Y - num9 * 0.5, z),
					End = new HtPoint3(num19, wB6JYxr1nNI.Y + num9 * 0.5, z),
					LocalU = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
					LocalV = new HtPoint3(0.0, 0.0, 1.0),
					Outline2D = new List<HtPoint2>
					{
						new HtPoint2(0.0, 0.0),
						new HtPoint2(num35, 0.0),
						new HtPoint2(0.0, 0.0 - num34)
					},
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num34, num36), text, num36, num34)
				});
				num24++;
			}
			double num37 = (num18 + num19 + HSeJYNqphn6 * (num10 * 0.5)) * 0.5;
			List<double> list = TrLMQWvRwvi(htConnectionComponent_0, (num29 - num37) * HSeJYNqphn6, (num30 - num37) * HSeJYNqphn6);
			List<HtPoint2> list2 = ((list != null) ? nRHMQ8EdF2P(num14, num16, list) : TuAMQ53f4Mp(num14, num13, num16, Math.Max(180.0, num31 - 110.0)));
			capacity = list2.Count;
			double num38 = 2.0 * num8;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:BL-EAVE:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", capacity, num12),
				AssemblyId = htPart_1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(num37, wB6JYxr1nNI.Y, num23 - (num38 * 0.5 + num12 * 0.7)),
				End = new HtPoint3(num37, wB6JYxr1nNI.Y, num23 + (num38 * 0.5 + num12 * 1.35)),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
				BoltPoints2D = list2,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x100 ({2})", capacity, num12, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, num16, num31 - 100.0)
			});
			return num24 + 1;
		}
		if (string.Equals(a, "DiagonalMiter", StringComparison.OrdinalIgnoreCase))
		{
			double num39 = num21 - num4;
			V3 v3 = new V3(num19, wB6JYxr1nNI.Y, num39);
			V3 v4 = new V3(num18, wB6JYxr1nNI.Y, num21);
			V3 v5 = (v4 - v3).Normalize();
			V3 v6 = V3.Cross(V3.UnitY, v5).Normalize();
			if (!(v6.X * HSeJYNqphn6 >= 0.0))
			{
				v6 = -v6;
			}
			double length = (v4 - v3).Length;
			if (!flag)
			{
				yT7JYjoxDXx.Start = new HtPoint3(yT7JYjoxDXx.Start.X, yT7JYjoxDXx.Start.Y, num39);
			}
			else
			{
				yT7JYjoxDXx.End = new HtPoint3(yT7JYjoxDXx.End.X, yT7JYjoxDXx.End.Y, num39);
			}
			wB6JYxr1nNI = (flag ? yT7JYjoxDXx.End : yT7JYjoxDXx.Start);
			double num40 = (num18 - num19) / Math.Max(100.0, num4);
			V3 v3_2 = v4 + v6 * num8;
			if (flag2)
			{
				htPart_1.Start = r34MQhyN2KH(v3_2);
				htPart_1.StartCutDxPerDz = num40;
			}
			else
			{
				htPart_1.End = r34MQhyN2KH(v3_2);
				htPart_1.EndCutDxPerDz = num40;
			}
			V3 v7 = (v3 + v4) * 0.5;
			htConnectionComponent_0.Origin = r34MQhyN2KH(v7);
			int num41 = 0;
			V3 v8 = v3 - v6 * num8;
			V3 v9 = v4 - v6 * num8;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:COL-MITER-WEB:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Plate,
				Role = "Column",
				Mark = yT7JYjoxDXx.Mark,
				AssemblyId = yT7JYjoxDXx.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(num18, wB6JYxr1nNI.Y - num2 * 0.5, num39),
				End = new HtPoint3(num18, wB6JYxr1nNI.Y + num2 * 0.5, num39),
				LocalU = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
				LocalV = new HtPoint3(0.0, 0.0, 1.0),
				Outline2D = new List<HtPoint2>
				{
					new HtPoint2(0.0, 0.0),
					new HtPoint2(Math.Abs(v8.X - num18), 0.0),
					new HtPoint2(0.0, Math.Max(100.0, v9.Z - num39))
				},
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "WEB-MITER-{0:0}", TuPJY9DZ4JS), text, TuPJY9DZ4JS, num4)
			});
			num41 = 1;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:COL-MITER-FLG:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Plate,
				Role = "Column",
				Mark = yT7JYjoxDXx.Mark,
				AssemblyId = yT7JYjoxDXx.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(num18 + HSeJYNqphn6 * (num3 * 0.5), wB6JYxr1nNI.Y, num39),
				End = new HtPoint3(num18 + HSeJYNqphn6 * (num3 * 0.5), wB6JYxr1nNI.Y, v9.Z),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "FLG-{0:0}x{1:0}", num3, num), text, num, num3)
			});
			num41 = 2;
			for (int k = -1; k <= 1; k += 2)
			{
				V3 v10 = v6 * ((double)k * num8 * 0.5);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:EP-MITER:" + ((k >= 0) ? "RAF:" : "COL:") + yT7JYjoxDXx.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "EP-MITER",
					AssemblyId = ((k >= 0) ? htPart_1.AssemblyId : yT7JYjoxDXx.AssemblyId),
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v3 - v5 * 15.0 + v10),
					End = r34MQhyN2KH(v4 + v5 * 15.0 + v10),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = r34MQhyN2KH(v6),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num8, num15, length + 30.0), text, num15, num8)
				});
				num41++;
			}
			double num42 = length * 0.5 + 15.0;
			List<double> list3 = TrLMQWvRwvi(htConnectionComponent_0, num42, 0.0 - num42);
			List<HtPoint2> list4 = ((list3 != null) ? nRHMQ8EdF2P(num14, num16, list3) : TuAMQ53f4Mp(num14, num13, num16, Math.Max(180.0, length - 140.0)));
			capacity = list4.Count;
			double num43 = 2.0 * num8;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:BL-EAVE:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", capacity, num12),
				AssemblyId = htPart_1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v7 - v6 * (num43 * 0.5 + num12 * 0.7)),
				End = r34MQhyN2KH(v7 + v6 * (num43 * 0.5 + num12 * 1.35)),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = r34MQhyN2KH(v5),
				BoltPoints2D = list4,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x100 ({2})", capacity, num12, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, num16, length - 140.0)
			});
			return num41 + 1;
		}
		if (string.Equals(a, "PinnedSeat", StringComparison.OrdinalIgnoreCase))
		{
			double num44 = num20 - num4;
			double z3 = num44 - num8;
			if (!flag)
			{
				yT7JYjoxDXx.Start = new HtPoint3(yT7JYjoxDXx.Start.X, yT7JYjoxDXx.Start.Y, z3);
			}
			else
			{
				yT7JYjoxDXx.End = new HtPoint3(yT7JYjoxDXx.End.X, yT7JYjoxDXx.End.Y, z3);
			}
			wB6JYxr1nNI = ((!flag) ? yT7JYjoxDXx.Start : yT7JYjoxDXx.End);
			if (!flag2)
			{
				htPart_1.End = new HtPoint3(num19, wB6JYxr1nNI.Y, num20);
				htPart_1.EndCutDxPerDz = 0.0;
			}
			else
			{
				htPart_1.Start = new HtPoint3(num19, wB6JYxr1nNI.Y, num20);
				htPart_1.StartCutDxPerDz = 0.0;
			}
			double num45 = num18 + HSeJYNqphn6 * 80.0;
			double num46 = benM6beh2TD(num45);
			double num47 = Math.Max(200.0, num46 - num44);
			double num48 = Math.Max(200.0, num20 - num44);
			bool flag4 = HSeJYNqphn6 > 0.0;
			double num49 = (num18 + num19) * 0.5;
			htConnectionComponent_0.Origin = new HtPoint3(num49, wB6JYxr1nNI.Y, num44);
			int num50 = 0;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:K1-SEAT:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Beam,
				Role = "Rafter",
				Mark = htPart_1.Mark,
				AssemblyId = htPart_1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = (flag4 ? new HtPoint3(num45, wB6JYxr1nNI.Y, num46) : new HtPoint3(num19, wB6JYxr1nNI.Y, num20)),
				End = ((!flag4) ? new HtPoint3(num45, wB6JYxr1nNI.Y, num46) : new HtPoint3(num19, wB6JYxr1nNI.Y, num20)),
				Anchor = HtSectionAnchor.TopCenter,
				RotationDegrees = 0.0,
				StartCutDxPerDz = 0.0,
				EndCutDxPerDz = 0.0,
				Section = new HtISection
				{
					Name = string.Format(CultureInfo.InvariantCulture, "SEAT-I-({0:0}-{1:0})x{2:0}", num47, num48, num5),
					Material = text,
					DepthStart = (flag4 ? num47 : num48),
					DepthEnd = (flag4 ? num48 : num47),
					TopFlangeWidthStart = num5,
					TopFlangeWidthEnd = num5,
					BottomFlangeWidthStart = num5,
					BottomFlangeWidthEnd = num5,
					WebThickness = num6,
					TopFlangeThickness = num7,
					BottomFlangeThickness = num7
				}
			});
			num50++;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:PL-SEAT:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "PL-SEAT",
				AssemblyId = yT7JYjoxDXx.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(num18, wB6JYxr1nNI.Y, num44 - num8 * 0.5),
				End = new HtPoint3(num19, wB6JYxr1nNI.Y, num44 - num8 * 0.5),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = new HtPoint3(0.0, 0.0, 1.0),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num8, num15, TuPJY9DZ4JS), text, num15, num8)
			});
			num50++;
			if (htConnectionComponent_0.IncludeTransverseStiffener)
			{
				double num51 = Math.Max(65.0, (num5 - num6 - 10.0) * 0.5);
				for (int l = -1; l <= 1; l += 2)
				{
					double y2 = wB6JYxr1nNI.Y + (double)l * (num6 * 0.5 + num51 * 0.5);
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = "C:ST-SEAT:" + ((l >= 0) ? "B:" : "F:") + yT7JYjoxDXx.Id,
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-SEAT",
						AssemblyId = htPart_1.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = new HtPoint3(num49, y2, num44 + num7),
						End = new HtPoint3(num49, y2, benM6beh2TD(num49) - num7),
						LocalU = new HtPoint3(0.0, 1.0, 0.0),
						LocalV = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num51, benM6beh2TD(num49) - num44 - 2.0 * num7), text, num51, num9)
					});
					num50++;
				}
			}
			List<HtPoint2> boltPoints2D = TuAMQ53f4Mp(2, 2, num16, Math.Min(260.0, TuPJY9DZ4JS * 0.5));
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:BL-EAVE:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "AB-4M{0:0}", num12),
				AssemblyId = yT7JYjoxDXx.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(num49, wB6JYxr1nNI.Y, num44 - num8 - 220.0),
				End = new HtPoint3(num49, wB6JYxr1nNI.Y, num44 + num7 + num12 * 2.1),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
				BoltPoints2D = boltPoints2D,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "NEO-4xM{0:0} ({1})", num12, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, num16, 220.0)
			});
			return num50 + 1;
		}
		double num52 = ((!(htConnectionComponent_0.CapPlateThicknessMm <= 1.0)) ? htConnectionComponent_0.CapPlateThicknessMm : 16.0);
		double num53 = num20 - ((!htConnectionComponent_0.IncludeCapPlate) ? 0.0 : num52);
		if (!flag)
		{
			yT7JYjoxDXx.Start = new HtPoint3(yT7JYjoxDXx.Start.X, yT7JYjoxDXx.Start.Y, num53);
		}
		else
		{
			yT7JYjoxDXx.End = new HtPoint3(yT7JYjoxDXx.End.X, yT7JYjoxDXx.End.Y, num53);
		}
		wB6JYxr1nNI = (flag ? yT7JYjoxDXx.End : yT7JYjoxDXx.Start);
		double iFXJYexZpTC = htPoint.Z;
		double btKJYlBgVTq = Math.Max(500.0, num53 - iFXJYexZpTC);
		double num54 = (UKTM6hmZr0R(num53) - UKTM6hmZr0R(iFXJYexZpTC)) / btKJYlBgVTq;
		double num55 = UKTM6hmZr0R(num53) + HSeJYNqphn6 * num8;
		if (flag2)
		{
			htPart_1.Start = new HtPoint3(num55, wB6JYxr1nNI.Y, benM6beh2TD(num55));
			htPart_1.StartCutDxPerDz = num54;
		}
		else
		{
			htPart_1.End = new HtPoint3(num55, wB6JYxr1nNI.Y, benM6beh2TD(num55));
			htPart_1.EndCutDxPerDz = num54;
		}
		htConnectionComponent_0.Origin = new HtPoint3(UKTM6hmZr0R(num53), wB6JYxr1nNI.Y, num20);
		int num56 = 0;
		double num57 = Math.Max(0.0, htConnectionComponent_0.ChamferOuterMm);
		double num58 = Math.Max(0.0, htConnectionComponent_0.ChamferInnerMm);
		double num59 = benM6beh2TD(num55);
		SUKMQ2h1qOL(htPart_1, flag2, out var v3_3, out var v3_4);
		double x = v3_3.X;
		double z4 = v3_3.Z;
		double num60 = v3_4.Z / Math.Max(0.2, v3_4.X * HSeJYNqphn6);
		if (htConnectionComponent_0.IncludeCapPlate)
		{
			double num61 = TgRM6GU7Z8Z(num53) - HSeJYNqphn6 * 15.0;
			double num62 = UKTM6hmZr0R(num53);
			double num63 = Math.Abs(num62 - num61);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:CP-TOP:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "CP-TOP",
				AssemblyId = yT7JYjoxDXx.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(num61, wB6JYxr1nNI.Y, num53 + num52 * 0.5),
				End = new HtPoint3(num62, wB6JYxr1nNI.Y, num53 + num52 * 0.5),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = new HtPoint3(0.0, 0.0, 1.0),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num52, num15, num63), text, num15, num52)
			});
			num56++;
		}
		double num64 = z4 + num7 * 0.5;
		double num65 = z4 - ((!htConnectionComponent_0.IncludeHaunch) ? 25.0 : num10);
		double num66 = num59 + num11;
		V3 v11 = new V3(UKTM6hmZr0R(num65) + HSeJYNqphn6 * (num8 * 0.5), wB6JYxr1nNI.Y, num65);
		V3 v12 = new V3(UKTM6hmZr0R(num66) + HSeJYNqphn6 * (num8 * 0.5), wB6JYxr1nNI.Y, num66);
		V3 v13 = (v12 - v11).Normalize();
		V3 v14 = V3.Cross(V3.UnitY, v13).Normalize();
		if (v14.X * HSeJYNqphn6 < 0.0)
		{
			v14 = -v14;
		}
		double length2 = (v12 - v11).Length;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:EP-EAVE:" + yT7JYjoxDXx.Id,
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = "EP-1",
			AssemblyId = htPart_1.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v11),
			End = r34MQhyN2KH(v12),
			LocalU = new HtPoint3(0.0, 1.0, 0.0),
			LocalV = r34MQhyN2KH(v14),
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num8, num15, length2), text, num15, num8)
		});
		num56++;
		double num67 = TgRM6GU7Z8Z(num64) + HSeJYNqphn6 * num3;
		double num68 = UKTM6hmZr0R(num64) - HSeJYNqphn6 * num3;
		double num69 = ((htConnectionComponent_0.StiffenerWidthMm <= 30.0) ? Math.Max(65.0, (num - num2 - 12.0) * 0.5) : htConnectionComponent_0.StiffenerWidthMm);
		double num70 = Math.Max(80.0, Math.Abs(num68 - num67));
		double x2 = (num67 + num68) * 0.5;
		List<HtPoint2> collection = lDqMQrArubq(num70, num69, num57, num58);
		for (int m = -1; m <= 1; m += 2)
		{
			double y3 = wB6JYxr1nNI.Y + (double)m * (num2 * 0.5 + num69 * 0.5);
			if (htConnectionComponent_0.IncludeTransverseStiffener)
			{
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:ST-EAVE:BOT:" + ((m >= 0) ? "B:" : "F:") + yT7JYjoxDXx.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-EAVE",
					AssemblyId = yT7JYjoxDXx.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(x2, y3, num64 - num9 * 0.5),
					End = new HtPoint3(x2, y3, num64 + num9 * 0.5),
					LocalU = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
					LocalV = new HtPoint3(0.0, m, 0.0),
					Outline2D = new List<HtPoint2>(collection),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num69, num70), text, num70, num69)
				});
				num56++;
			}
			if (htConnectionComponent_0.IncludeDiagonalStiffener)
			{
				double num71 = num53 - 4.0;
				double num72 = num64 + num9 * 0.5 + 4.0;
				double x3 = TgRM6GU7Z8Z(num71) + HSeJYNqphn6 * num3;
				double x4 = UKTM6hmZr0R(num72) - HSeJYNqphn6 * num3;
				V3 v15 = new V3(x3, y3, num71);
				V3 v16 = new V3(x4, y3, num72);
				V3 v17 = (v16 - v15).Normalize();
				V3 v18 = V3.Cross(v17, V3.UnitY).Normalize();
				double num73 = num9 * 0.65 + Math.Min(12.0, num58 * 0.45);
				V3 v19 = v15 + v17 * num73;
				V3 v20 = v16 - v17 * num73;
				V3 v21 = (v19 + v20) * 0.5;
				double num74 = Math.Max(80.0, (v20 - v19).Length);
				List<HtPoint2> outline2D = lDqMQrArubq(num74, num69, num57, num58);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:ST-EAVE:DIAG:" + ((m >= 0) ? "B:" : "F:") + yT7JYjoxDXx.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-DIAG",
					AssemblyId = yT7JYjoxDXx.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v21 - v18 * (num9 * 0.5)),
					End = r34MQhyN2KH(v21 + v18 * (num9 * 0.5)),
					LocalU = r34MQhyN2KH(v17),
					LocalV = new HtPoint3(0.0, m, 0.0),
					Outline2D = outline2D,
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num69, num74), text, num74, num69)
				});
				num56++;
			}
			for (int n = 0; n < htConnectionComponent_0.ExtraStiffenerPairs; n++)
			{
				double num75 = ((!htConnectionComponent_0.IncludeDiagonalStiffener) ? (num64 + (num53 - num64) * (double)(n + 1) / (double)(htConnectionComponent_0.ExtraStiffenerPairs + 1)) : (z4 - (htConnectionComponent_0.IncludeHaunch ? Math.Max(60.0, num10 - 10.0) : 160.0) - (double)n * 200.0));
				double num76 = TgRM6GU7Z8Z(num75) + HSeJYNqphn6 * num3;
				double num77 = UKTM6hmZr0R(num75) - HSeJYNqphn6 * num3;
				double x5 = (num76 + num77) * 0.5;
				double num78 = Math.Max(80.0, Math.Abs(num77 - num76));
				List<HtPoint2> outline2D2 = lDqMQrArubq(num78, num69, num57, num58);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = string.Format(CultureInfo.InvariantCulture, "C:ST-EAVE:EX:{0}:{1}:{2}", n + 1, (m >= 0) ? "B" : "F", yT7JYjoxDXx.Id),
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-ADD",
					AssemblyId = yT7JYjoxDXx.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(x5, y3, num75 - num9 * 0.5),
					End = new HtPoint3(x5, y3, num75 + num9 * 0.5),
					LocalU = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
					LocalV = new HtPoint3(0.0, m, 0.0),
					Outline2D = outline2D2,
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num69, num78), text, num78, num69)
				});
				num56++;
			}
		}
		if (htConnectionComponent_0.IncludeHaunch)
		{
			double num79 = ((htConnectionComponent_0.HaunchDepthMm <= 1.0) ? Math.Max(60.0, num10 - 10.0) : Math.Min(htConnectionComponent_0.HaunchDepthMm, num10 - 5.0));
			double num80 = ((htConnectionComponent_0.HaunchLengthMm <= 1.0) ? 210.0 : htConnectionComponent_0.HaunchLengthMm);
			double num81 = num80 * num60;
			double x6 = (0.0 - num79) * num54 * HSeJYNqphn6;
			double num82 = Math.Max(0.0, Math.Min(num58, Math.Min(num80 * 0.25, num79 * 0.28)));
			double num83 = Math.Max(12.0, Math.Min(num79 * 0.45, (num57 <= 1.0) ? 16.0 : (num57 * 0.6)));
			List<HtPoint2> list5 = new List<HtPoint2>(6);
			if (num82 <= 1.0)
			{
				list5.Add(new HtPoint2(0.0, 0.0));
			}
			else
			{
				list5.Add(new HtPoint2(num82, num82 * num60));
			}
			list5.Add(new HtPoint2(num80, num81));
			list5.Add(new HtPoint2(num80, num81 - num83));
			list5.Add(new HtPoint2(x6, 0.0 - num79));
			if (num82 > 1.0)
			{
				list5.Add(new HtPoint2((0.0 - num82) * num54 * HSeJYNqphn6, 0.0 - num82));
			}
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:ST-HAUNCH:" + yT7JYjoxDXx.Id,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "ST-HAUNCH",
				AssemblyId = htPart_1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(x, wB6JYxr1nNI.Y - num9 * 0.5, z4),
				End = new HtPoint3(x, wB6JYxr1nNI.Y + num9 * 0.5, z4),
				LocalU = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
				LocalV = new HtPoint3(0.0, 0.0, 1.0),
				Outline2D = list5,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num79, num80), text, num80, num79)
			});
			num56++;
		}
		for (int num84 = 0; num84 < htConnectionComponent_0.ExtraPlateCount; num84++)
		{
			double num85 = ((num84 % 2 == 0) ? (-1.0) : 1.0);
			double y4 = wB6JYxr1nNI.Y + num85 * (num2 * 0.5 + 5.0);
			double x7 = (TgRM6GU7Z8Z(num64 + num4 * 0.5) + UKTM6hmZr0R(num64 + num4 * 0.5)) * 0.5;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = string.Format(CultureInfo.InvariantCulture, "C:PL-WEBADD:{0}:{1}", num84 + 1, yT7JYjoxDXx.Id),
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "PL-WEB",
				AssemblyId = yT7JYjoxDXx.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(x7, y4, num64 + 40.0),
				End = new HtPoint3(x7, y4, num53 - 40.0),
				LocalU = new HtPoint3(HSeJYNqphn6, 0.0, 0.0),
				LocalV = new HtPoint3(0.0, 1.0, 0.0),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL10x{0:0}x{1:0}", TuPJY9DZ4JS * 0.55, num4 - 80.0), text, TuPJY9DZ4JS * 0.55, 10.0)
			});
			num56++;
		}
		V3 v22 = (v11 + v12) * 0.5;
		double z5 = v22.Z;
		List<HtPoint2> list6 = new List<HtPoint2>(capacity);
		List<double> list7 = TrLMQWvRwvi(htConnectionComponent_0, length2 * 0.5, (0.0 - length2) * 0.5);
		int num86 = ((htConnectionComponent_0.IncludeHaunch && num10 >= 80.0 && num13 >= 3) ? (num13 - 1) : num13);
		double num87 = num64 + 62.0;
		double num88 = num20 - 62.0;
		if (list7 != null)
		{
			list6.AddRange(nRHMQ8EdF2P(num14, num16, list7));
		}
		for (int num89 = 0; num89 < ((list7 == null) ? num14 : 0); num89++)
		{
			double x8 = ((num14 != 1) ? (-0.5 * num16 + num16 * (double)num89 / (double)(num14 - 1)) : 0.0);
			for (int num90 = 0; num90 < num86; num90++)
			{
				double y5 = (((num86 != 1) ? (num87 + (num88 - num87) * (double)num90 / (double)(num86 - 1)) : ((num87 + num88) * 0.5)) - z5) / Math.Max(0.85, v13.Z);
				list6.Add(new HtPoint2(x8, y5));
			}
			if (num86 < num13)
			{
				double y6 = (num64 - num10 * 0.52 - z5) / Math.Max(0.85, v13.Z);
				list6.Add(new HtPoint2(x8, y6));
			}
		}
		capacity = list6.Count;
		V3 v23 = v22 - v14 * (num3 * 0.5);
		double num91 = num8 + num3;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:BL-EAVE:" + yT7JYjoxDXx.Id,
			Kind = HtPartKind.BoltGroup,
			Role = "BoltGroup",
			Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", capacity, num12),
			AssemblyId = htPart_1.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v23 - v14 * (num91 * 0.5 + num12 * 0.7)),
			End = r34MQhyN2KH(v23 + v14 * (num91 * 0.5 + num12 * 1.35)),
			LocalU = new HtPoint3(0.0, 1.0, 0.0),
			LocalV = r34MQhyN2KH(v13),
			BoltPoints2D = list6,
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x100 ({2})", capacity, num12, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, num16, length2 - 90.0)
		});
		return num56 + 1;
		double KPGM6BZAktO(double double_2)
		{
			double double_1 = mIsM6vFZqWP(double_2);
			return wB6JYxr1nNI.X + JkPJYmrObGO.X * bsqMQQj5inS(yT7JYjoxDXx.Anchor, double_1);
		}
		double TgRM6GU7Z8Z(double double_1)
		{
			return KPGM6BZAktO(double_1) - HSeJYNqphn6 * (mIsM6vFZqWP(double_1) * 0.5);
		}
		double UKTM6hmZr0R(double double_1)
		{
			return KPGM6BZAktO(double_1) + HSeJYNqphn6 * (mIsM6vFZqWP(double_1) * 0.5);
		}
		double benM6beh2TD(double num92)
		{
			return rgrJYCGHo50.Z + (num92 - rgrJYCGHo50.X) * RpXJYi4BDK7;
		}
		double mIsM6vFZqWP(double num93)
		{
			double num92 = Math.Max(0.0, Math.Min(1.0, (num93 - iFXJYexZpTC) / btKJYlBgVTq));
			return zMcJYMlGgXL + (TuPJY9DZ4JS - zMcJYMlGgXL) * num92;
		}
	}

	internal static List<double> ybFMQyWSEND(string? text)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split(new char[3] { ' ', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				int num = text2.IndexOf('*');
				int result = 1;
				if (num > 0)
				{
					if (!int.TryParse(text2.Substring(0, num), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
					{
						continue;
					}
					text2 = text2.Substring(num + 1);
				}
				if (double.TryParse(text2.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !(result2 <= 0.0))
				{
					for (int j = 0; j < Math.Max(1, Math.Min(50, result)); j++)
					{
						list.Add(result2);
					}
				}
			}
			return list;
		}
		return list;
	}

	internal static List<double>? xhnMQSFbR25(int int_0, double double_0, double double_1, double double_2, double double_3, string? string_2, double double_4, out string warning)
	{
		warning = string.Empty;
		bool flag = double_1 > 0.5;
		bool flag2 = double_2 > 0.5;
		List<double> list = ybFMQyWSEND(string_2);
		if (flag || flag2 || list.Count != 0)
		{
			double num = Math.Max(10.0, double_0) + 2.0;
			double num2 = Math.Max(40.0, Math.Round(2.0 * num / 5.0) * 5.0);
			double num3 = ((!flag) ? num2 : double_1);
			double num4 = ((!flag2) ? num2 : double_2);
			List<double> list2 = new List<double>();
			if (list.Count <= 0)
			{
				int num5 = Math.Max(1, int_0);
				if (flag2 || !(double_3 > 0.5) || num5 <= 1)
				{
					double num6 = double_4 - num4;
					if (num5 != 1)
					{
						for (int i = 0; i < num5; i++)
						{
							list2.Add(num3 + (num6 - num3) * (double)i / (double)(num5 - 1));
						}
					}
					else
					{
						list2.Add((num3 + num6) * 0.5);
					}
				}
				else
				{
					for (int j = 0; j < num5; j++)
					{
						list2.Add(num3 + (double)j * double_3);
					}
				}
			}
			else
			{
				double num7 = num3;
				list2.Add(num7);
				foreach (double item in list)
				{
					num7 += item;
					list2.Add(num7);
				}
			}
			List<string> list3 = new List<string>();
			double val = double_4 - list2[list2.Count - 1];
			if (!(list2[list2.Count - 1] <= double_4 - 1.0) || !(list2[0] >= 1.0))
			{
				list3.Add(string.Format(CultureInfo.InvariantCulture, "bu lông vượt ra ngoài bản (L = {0:0} mm, hàng cuối cách đầu {1:0} mm)", double_4, list2[list2.Count - 1]));
			}
			else if (Math.Min(num3, val) < 1.5 * num - 0.5)
			{
				list3.Add(string.Format(CultureInfo.InvariantCulture, "khoảng cách tới mép {0:0} mm < 1.5·d0 = {1:0} mm", Math.Min(num3, val), 1.5 * num));
			}
			for (int k = 1; k < list2.Count; k++)
			{
				if (!(list2[k] - list2[k - 1] >= 2.5 * num - 0.5))
				{
					list3.Add(string.Format(CultureInfo.InvariantCulture, "bước hàng {0:0} mm < 2.5·d0 = {1:0} mm", list2[k] - list2[k - 1], 2.5 * num));
					break;
				}
			}
			if (list3.Count > 0)
			{
				warning = "Bố trí bu lông: " + string.Join("; ", list3) + ".";
			}
			return list2;
		}
		return null;
	}

	private static List<double>? TrLMQWvRwvi(HtConnectionComponent htConnectionComponent_0, double double_0, double double_1)
	{
		double double_2 = Math.Abs(double_1 - double_0);
		double num = ((double_1 < double_0) ? (-1.0) : 1.0);
		List<double> list = xhnMQSFbR25(htConnectionComponent_0.BoltRows, htConnectionComponent_0.BoltDiameterMm, htConnectionComponent_0.BoltEdgeStartMm, htConnectionComponent_0.BoltEdgeEndMm, htConnectionComponent_0.BoltPitchMm, htConnectionComponent_0.BoltRowSpacing, double_2, out var warning);
		if (list != null)
		{
			if (!string.IsNullOrEmpty(warning))
			{
				LastLayoutWarning = htConnectionComponent_0.Name + ": " + warning;
			}
			if (ybFMQyWSEND(htConnectionComponent_0.BoltRowSpacing).Count > 0)
			{
				htConnectionComponent_0.BoltRows = list.Count;
			}
			List<double> list2 = new List<double>(list.Count);
			{
				foreach (double item in list)
				{
					list2.Add(double_0 + num * item);
				}
				return list2;
			}
		}
		return null;
	}

	private static List<HtPoint2> nRHMQ8EdF2P(int int_0, double double_0, List<double> list_0)
	{
		List<HtPoint2> list = new List<HtPoint2>(int_0 * list_0.Count);
		for (int i = 0; i < int_0; i++)
		{
			double x = ((int_0 > 1) ? (-0.5 * double_0 + double_0 * (double)i / (double)(int_0 - 1)) : 0.0);
			foreach (double item in list_0)
			{
				list.Add(new HtPoint2(x, item));
			}
		}
		return list;
	}

	private static List<HtPoint2> TuAMQ53f4Mp(int int_0, int int_1, double double_0, double double_1)
	{
		List<HtPoint2> list = new List<HtPoint2>(int_0 * int_1);
		for (int i = 0; i < int_0; i++)
		{
			double x = ((int_0 > 1) ? (-0.5 * double_0 + double_0 * (double)i / (double)(int_0 - 1)) : 0.0);
			for (int j = 0; j < int_1; j++)
			{
				double y = ((int_1 > 1) ? (-0.5 * double_1 + double_1 * (double)j / (double)(int_1 - 1)) : 0.0);
				list.Add(new HtPoint2(x, y));
			}
		}
		return list;
	}

	private static int rfpMQunyULC(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, HtPart htPart_1, bool bool_0)
	{
		HtPoint3 htPoint;
		double num;
		double num2;
		double num3;
		double num4;
		double num5;
		int num6;
		int num7;
		object obj;
		if (aYpM6L33vvr(htPart_0, htPart_1, out var htPoint3_, out var double_, out var double_2))
		{
			htPoint = ((!(htConnectionComponent_0.Origin.Z <= 100.0) && !(htConnectionComponent_0.Origin.DistanceTo(htPoint3_) > 180.0)) ? htConnectionComponent_0.Origin : htPoint3_);
			htConnectionComponent_0.Origin = new HtPoint3(htPoint.X, htPoint.Y, htPoint.Z);
			num = Math.Max(14.0, htConnectionComponent_0.EndPlateThicknessMm);
			num2 = Math.Max(8.0, htConnectionComponent_0.StiffenerThicknessMm);
			num3 = (htConnectionComponent_0.IncludeHaunch ? Math.Max(50.0, htConnectionComponent_0.ExtensionMm) : 20.0);
			num4 = Math.Max(15.0, htConnectionComponent_0.TopExtensionMm);
			num5 = Math.Max(16.0, htConnectionComponent_0.BoltDiameterMm);
			num6 = Math.Max(2, htConnectionComponent_0.BoltRows);
			num7 = Math.Max(2, htConnectionComponent_0.BoltCols);
			int num8 = num6 * num7;
			HtISection? section = htPart_0.Section;
			if (section != null)
			{
				obj = section.Material;
				if (obj != null)
				{
					goto IL_00fa;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Q355";
			goto IL_00fa;
		}
		return 0;
		IL_00fa:
		string string_ = (string)obj;
		HtPart htPart = (((htPart_0.Start.X + htPart_0.End.X) * 0.5 > (htPart_1.Start.X + htPart_1.End.X) * 0.5) ? htPart_1 : htPart_0);
		HtPart htPart2 = ((htPart != htPart_0) ? htPart_0 : htPart_1);
		double num9 = ((htConnectionComponent_0.EndPlateWidthMm <= 50.0) ? (double_2 + 24.0) : htConnectionComponent_0.EndPlateWidthMm);
		double double_3 = ((htConnectionComponent_0.BoltGaugeMm <= 40.0) ? (double_2 * 0.64) : htConnectionComponent_0.BoltGaugeMm);
		string text = (bool_0 ? "EP-APEX" : "EP-SPL");
		int num10 = 0;
		if (!bool_0)
		{
			V3 v = nbgMQwZOi59(htPart.End) - nbgMQwZOi59(htPart.Start);
			if (!(v.X >= 0.0))
			{
				v = -v;
			}
			if (!(Math.Abs(v.X) >= 10.0))
			{
				v = new V3(1000.0, 0.0, 100.0);
			}
			V3 v3_ = new V3(v.X, 0.0, v.Z);
			V3 v2 = v3_.Normalize();
			double num11 = v.Z / v.X;
			V3 v3 = new V3(0.0 - num11, 0.0, 1.0);
			V3 v4 = v3.Normalize();
			V3 v5 = nbgMQwZOi59(htPoint);
			RCSMQ7imlCY(htPart, v5, r34MQhyN2KH(v5 - v2 * num), 0.0 - num11);
			RCSMQ7imlCY(htPart2, v5, r34MQhyN2KH(v5 + v2 * num), 0.0 - num11);
			double num12 = double_ * v3.Length;
			double num13 = num4;
			double num14 = 0.0 - (num12 + num3);
			double num15 = num13 - num14;
			for (int i = -1; i <= 1; i += 2)
			{
				V3 v6 = v5 + v2 * ((double)i * num * 0.5);
				HtPart htPart3 = ((i >= 0) ? htPart2 : htPart);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:" + text + ":" + ((i >= 0) ? "R:" : "L:") + htPart_0.Id + ":" + htPart_1.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = text,
					AssemblyId = htPart3.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v6 + v4 * num14),
					End = r34MQhyN2KH(v6 + v4 * num13),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = r34MQhyN2KH(v2),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num, num9, num15), string_, num9, num)
				});
				num10++;
			}
			if (htConnectionComponent_0.IncludeCapPlate)
			{
				V3 v7 = v5 + v4 * (num13 + 6.0);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:CP-SPL:" + htPart_0.Id + ":" + htPart_1.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "CP-SPL",
					AssemblyId = htPart.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v7 - v2 * 160.0),
					End = r34MQhyN2KH(v7 + v2 * 160.0),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = r34MQhyN2KH(v4),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{1:0}x{0:0}x320", num9, (htConnectionComponent_0.CapPlateThicknessMm <= 1.0) ? 12.0 : htConnectionComponent_0.CapPlateThicknessMm), string_, num9, (htConnectionComponent_0.CapPlateThicknessMm <= 1.0) ? 12.0 : htConnectionComponent_0.CapPlateThicknessMm)
				});
				num10++;
			}
			if (htConnectionComponent_0.IncludeHaunch && num3 >= 45.0)
			{
				double num16 = Math.Max(45.0, num3 - 8.0);
				double num17 = 165.0;
				double num18 = Math.Max(0.0, Math.Min(htConnectionComponent_0.ChamferInnerMm, Math.Min(41.25, num16 * 0.28)));
				double num19 = Math.Max(12.0, Math.Min(num16 * 0.45, (htConnectionComponent_0.ChamferOuterMm <= 1.0) ? 14.0 : (htConnectionComponent_0.ChamferOuterMm * 0.55)));
				for (int j = -1; j <= 1; j += 2)
				{
					HtPart htPart4 = ((j >= 0) ? htPart2 : htPart);
					bool bool_1 = V3.Distance(nbgMQwZOi59(htPart4.Start), v5) <= V3.Distance(nbgMQwZOi59(htPart4.End), v5);
					SUKMQ2h1qOL(htPart4, bool_1, out var v3_2, out v3_);
					V3 v3_3 = v2 * j;
					List<HtPoint2> list = new List<HtPoint2>(5);
					if (!(num18 > 1.0))
					{
						list.Add(new HtPoint2(0.0, 0.0));
					}
					else
					{
						list.Add(new HtPoint2(num18, 0.0));
					}
					list.Add(new HtPoint2(num17, 0.0));
					list.Add(new HtPoint2(num17, 0.0 - num19));
					list.Add(new HtPoint2(0.0, 0.0 - num16));
					if (!(num18 <= 1.0))
					{
						list.Add(new HtPoint2(0.0, 0.0 - num18));
					}
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = "C:ST-APEX:" + ((j >= 0) ? "R:" : "L:") + htPart_0.Id,
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-SPL",
						AssemblyId = htPart4.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = r34MQhyN2KH(v3_2 - V3.UnitY * (num2 * 0.5)),
						End = r34MQhyN2KH(v3_2 + V3.UnitY * (num2 * 0.5)),
						LocalU = r34MQhyN2KH(v3_3),
						LocalV = r34MQhyN2KH(v4),
						Outline2D = list,
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num2, num16, num17), string_, num17, num16)
					});
					num10++;
				}
			}
			V3 v8 = v5 + v4 * ((num14 + num13) * 0.5);
			List<double> list2 = TrLMQWvRwvi(htConnectionComponent_0, num15 * 0.5, (0.0 - num15) * 0.5);
			List<HtPoint2> list3 = ((list2 != null) ? nRHMQ8EdF2P(num7, double_3, list2) : TuAMQ53f4Mp(num7, num6, double_3, Math.Max(140.0, num15 - 105.0)));
			int num8 = list3.Count;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:BL-SPL:" + htPart_0.Id + ":" + htPart_1.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", num8, num5),
				AssemblyId = htPart_0.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v8 - v2 * (num + num5 * 0.7)),
				End = r34MQhyN2KH(v8 + v2 * (num + num5 * 1.35)),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = r34MQhyN2KH(v4),
				BoltPoints2D = list3,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x90 ({2})", num8, num5, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, double_3, num15 - 105.0)
			});
			num10++;
		}
		else
		{
			ijdMQ1YicsV(htPart, htPoint.X - num, 0.0);
			ijdMQ1YicsV(htPart2, htPoint.X + num, 0.0);
			double num20 = htPoint.Z + num4;
			double num21 = htPoint.Z - double_ - num3;
			double num22 = num20 - num21;
			for (int k = -1; k <= 1; k += 2)
			{
				double x = htPoint.X + (double)k * (num * 0.5);
				HtPart htPart5 = ((k >= 0) ? htPart2 : htPart);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:" + text + ":" + ((k >= 0) ? "R:" : "L:") + htPart_0.Id + ":" + htPart_1.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = text,
					AssemblyId = htPart5.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(x, htPoint.Y, num21),
					End = new HtPoint3(x, htPoint.Y, num20),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = new HtPoint3(1.0, 0.0, 0.0),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num, num9, num22), string_, num9, num)
				});
				num10++;
			}
			if (htConnectionComponent_0.IncludeCapPlate)
			{
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:CP-SPL:" + htPart_0.Id + ":" + htPart_1.Id,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "CP-SPL",
					AssemblyId = htPart.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = new HtPoint3(htPoint.X - 160.0, htPoint.Y, num20 + 6.0),
					End = new HtPoint3(htPoint.X + 160.0, htPoint.Y, num20 + 6.0),
					LocalU = new HtPoint3(0.0, 1.0, 0.0),
					LocalV = new HtPoint3(0.0, 0.0, 1.0),
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{1:0}x{0:0}x320", num9, (htConnectionComponent_0.CapPlateThicknessMm <= 1.0) ? 12.0 : htConnectionComponent_0.CapPlateThicknessMm), string_, num9, (htConnectionComponent_0.CapPlateThicknessMm <= 1.0) ? 12.0 : htConnectionComponent_0.CapPlateThicknessMm)
				});
				num10++;
			}
			if (htConnectionComponent_0.IncludeHaunch && num3 >= 45.0)
			{
				double num23 = ((htConnectionComponent_0.HaunchDepthMm <= 1.0) ? Math.Max(45.0, num3 - 10.0) : Math.Min(htConnectionComponent_0.HaunchDepthMm, num3 - 5.0));
				double num24 = ((htConnectionComponent_0.HaunchLengthMm <= 1.0) ? 165.0 : htConnectionComponent_0.HaunchLengthMm);
				double num25 = Math.Max(0.0, Math.Min(htConnectionComponent_0.ChamferInnerMm, Math.Min(num24 * 0.25, num23 * 0.28)));
				double num26 = Math.Max(12.0, Math.Min(num23 * 0.45, (htConnectionComponent_0.ChamferOuterMm <= 1.0) ? 14.0 : (htConnectionComponent_0.ChamferOuterMm * 0.55)));
				for (int l = -1; l <= 1; l += 2)
				{
					HtPart htPart6 = ((l >= 0) ? htPart2 : htPart);
					bool bool_2 = Math.Abs(htPart6.Start.X - htPoint.X) <= Math.Abs(htPart6.End.X - htPoint.X);
					SUKMQ2h1qOL(htPart6, bool_2, out var v3_4, out var v3_5);
					double num27 = v3_5.Z / Math.Max(0.2, v3_5.X * (double)l);
					double num28 = num24 * num27;
					List<HtPoint2> list4 = new List<HtPoint2>(5);
					if (!(num25 > 1.0))
					{
						list4.Add(new HtPoint2(0.0, 0.0));
					}
					else
					{
						list4.Add(new HtPoint2(num25, num25 * num27));
					}
					list4.Add(new HtPoint2(num24, num28));
					list4.Add(new HtPoint2(num24, num28 - num26));
					list4.Add(new HtPoint2(0.0, 0.0 - num23));
					if (!(num25 <= 1.0))
					{
						list4.Add(new HtPoint2(0.0, 0.0 - num25));
					}
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = "C:ST-APEX:" + ((l >= 0) ? "R:" : "L:") + htPart_0.Id,
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-APEX",
						AssemblyId = htPart6.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = new HtPoint3(v3_4.X, htPoint.Y - num2 * 0.5, v3_4.Z),
						End = new HtPoint3(v3_4.X, htPoint.Y + num2 * 0.5, v3_4.Z),
						LocalU = new HtPoint3(l, 0.0, 0.0),
						LocalV = new HtPoint3(0.0, 0.0, 1.0),
						Outline2D = list4,
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num2, num23, num24), string_, num24, num23)
					});
					num10++;
				}
			}
			double z = (num21 + num20) * 0.5;
			List<double> list5 = TrLMQWvRwvi(htConnectionComponent_0, num22 * 0.5, (0.0 - num22) * 0.5);
			List<HtPoint2> list6 = ((list5 != null) ? nRHMQ8EdF2P(num7, double_3, list5) : TuAMQ53f4Mp(num7, num6, double_3, Math.Max(140.0, num22 - 105.0)));
			int num8 = list6.Count;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:BL-APEX:" + htPart_0.Id + ":" + htPart_1.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", num8, num5),
				AssemblyId = htPart_0.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = new HtPoint3(htPoint.X - num - num5 * 0.7, htPoint.Y, z),
				End = new HtPoint3(htPoint.X + num + num5 * 1.35, htPoint.Y, z),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = new HtPoint3(0.0, 0.0, 1.0),
				BoltPoints2D = list6,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x90 ({2})", num8, num5, htConnectionComponent_0.BoltGrade), htConnectionComponent_0.BoltGrade, double_3, num22 - 105.0)
			});
			num10++;
		}
		double double_4 = Math.Max(0.0, htConnectionComponent_0.ChamferOuterMm);
		double double_5 = Math.Max(0.0, htConnectionComponent_0.ChamferInnerMm);
		for (int m = 0; m < htConnectionComponent_0.ExtraStiffenerPairs; m++)
		{
			double num29 = num + 120.0 + (double)m * 160.0;
			double num30 = Math.Max(55.0, (double_2 - 8.0) * 0.45);
			for (int n = -1; n <= 1; n += 2)
			{
				HtPart htPart7 = ((n >= 0) ? htPart2 : htPart);
				double num31 = htPart7.Section?.TopFlangeThickness ?? 12.0;
				double num32 = htPart7.Section?.WebThickness ?? 8.0;
				double num33 = htPoint.X + (double)n * num29;
				double num34 = htPart7.End.X - htPart7.Start.X;
				double num35 = ((Math.Abs(num34) <= 10.0) ? 0.5 : Math.Max(0.0, Math.Min(1.0, (num33 - htPart7.Start.X) / num34)));
				double num36 = htPart7.Start.Z + (htPart7.End.Z - htPart7.Start.Z) * num35;
				double num37 = htPart7.Section?.DepthStart ?? double_;
				double num38 = htPart7.Section?.DepthEnd ?? double_;
				double num39 = num37 + (num38 - num37) * num35;
				double num40 = Math.Max(80.0, num39 - 2.0 * num31);
				double z2 = num36 - num39 * 0.5;
				List<HtPoint2> collection = lDqMQrArubq(num40, num30, double_4, double_5);
				for (int num41 = -1; num41 <= 1; num41 += 2)
				{
					double y = htPoint.Y + (double)num41 * (num32 * 0.5 + num30 * 0.5);
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = string.Format(CultureInfo.InvariantCulture, "C:ST-SPLEX:{0}:{1}:{2}:{3}", m + 1, (n >= 0) ? "R" : "L", (num41 >= 0) ? "B" : "F", htPart_0.Id),
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-ADD",
						AssemblyId = htPart7.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = new HtPoint3(num33 - num2 * 0.5, y, z2),
						End = new HtPoint3(num33 + num2 * 0.5, y, z2),
						LocalU = new HtPoint3(0.0, 0.0, 1.0),
						LocalV = new HtPoint3(0.0, num41, 0.0),
						Outline2D = new List<HtPoint2>(collection),
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num2, num30, num40), string_, num40, num30)
					});
					num10++;
				}
			}
		}
		return num10;
	}

	private static void ijdMQ1YicsV(HtPart htPart_0, double double_0, double double_1)
	{
		double num = htPart_0.End.X - htPart_0.Start.X;
		if (Math.Abs(num) >= 10.0)
		{
			double num2 = (htPart_0.End.Z - htPart_0.Start.Z) / num;
			if (Math.Abs(htPart_0.Start.X - double_0) > Math.Abs(htPart_0.End.X - double_0))
			{
				double z = htPart_0.End.Z + (double_0 - htPart_0.End.X) * num2;
				htPart_0.End = new HtPoint3(double_0, htPart_0.End.Y, z);
				htPart_0.EndCutDxPerDz = double_1;
			}
			else
			{
				double z2 = htPart_0.Start.Z + (double_0 - htPart_0.Start.X) * num2;
				htPart_0.Start = new HtPoint3(double_0, htPart_0.Start.Y, z2);
				htPart_0.StartCutDxPerDz = double_1;
			}
		}
	}

	private static void RCSMQ7imlCY(HtPart htPart_0, V3 v3_0, HtPoint3 htPoint3_0, double double_0)
	{
		if (V3.Distance(nbgMQwZOi59(htPart_0.Start), v3_0) > V3.Distance(nbgMQwZOi59(htPart_0.End), v3_0))
		{
			htPart_0.End = htPoint3_0;
			htPart_0.EndCutDxPerDz = double_0;
		}
		else
		{
			htPart_0.Start = htPoint3_0;
			htPart_0.StartCutDxPerDz = double_0;
		}
	}

	private static int ndHMQO1iGWk(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, HtPart? roofRaf)
	{
		bool flag = htPart_0.Start.Z <= htPart_0.End.Z;
		double num = htPart_0.Section?.DepthStart ?? 250.0;
		double num2 = htPart_0.Section?.TopFlangeWidthStart ?? 175.0;
		HtISection? section = htPart_0.Section;
		object obj;
		if (section == null)
		{
			obj = null;
		}
		else
		{
			obj = section.Material;
			if (obj != null)
			{
				goto IL_0060;
			}
		}
		obj = "Q355";
		goto IL_0060;
		IL_0060:
		string string_ = (string)obj;
		double num3 = 18.0;
		double num4 = Math.Max(12.0, htConnectionComponent_0.EndPlateThicknessMm);
		double num5 = Math.Max(8.0, htConnectionComponent_0.StiffenerThicknessMm);
		double num6 = Math.Max(16.0, htConnectionComponent_0.BoltDiameterMm);
		int num7 = Math.Max(4, htConnectionComponent_0.BoltRows * Math.Max(2, htConnectionComponent_0.BoltCols));
		if (flag)
		{
			htPart_0.Start = new HtPoint3(htPart_0.Start.X, htPart_0.Start.Y, num3);
		}
		else
		{
			htPart_0.End = new HtPoint3(htPart_0.End.X, htPart_0.End.Y, num3);
		}
		HtPoint3 htPoint3_ = ((!flag) ? htPart_0.End : htPart_0.Start);
		HtPoint3 htPoint = (flag ? htPart_0.End : htPart_0.Start);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		V3 width = partAxisFrame.Width;
		V3 depth = partAxisFrame.Depth;
		V3 v = nbgMQwZOi59(htPoint3_) + depth * bsqMQQj5inS(htPart_0.Anchor, num);
		V3 v2 = V3.UnitX;
		V3 v3 = V3.UnitZ;
		if (roofRaf != null && Math.Abs(roofRaf.End.X - roofRaf.Start.X) > 10.0)
		{
			double num8 = roofRaf.End.X - roofRaf.Start.X;
			double num9 = Math.Max(0.0, Math.Min(1.0, (htPoint.X - roofRaf.Start.X) / num8));
			double num10 = roofRaf.Start.Z + (roofRaf.End.Z - roofRaf.Start.Z) * num9;
			double num11 = roofRaf.Section?.DepthStart ?? 500.0;
			double num12 = roofRaf.Section?.DepthEnd ?? 500.0;
			double num13 = num11 + (num12 - num11) * num9;
			double num14 = roofRaf.Start.Z - num11;
			double num15 = roofRaf.End.Z - num12;
			v2 = new V3(num8, 0.0, num15 - num14).Normalize();
			if (!(v2.X >= 0.0))
			{
				v2 = -v2;
			}
			v3 = new V3(0.0 - v2.Z, 0.0, v2.X).Normalize();
			double z = num10 - num13 - num4;
			if (flag)
			{
				htPart_0.End = new HtPoint3(htPart_0.End.X, htPart_0.End.Y, z);
			}
			else
			{
				htPart_0.Start = new HtPoint3(htPart_0.Start.X, htPart_0.Start.Y, z);
			}
			htPoint = ((!flag) ? htPart_0.Start : htPart_0.End);
		}
		V3 v4 = nbgMQwZOi59(htPoint) + depth * bsqMQQj5inS(htPart_0.Anchor, num);
		htConnectionComponent_0.Origin = r34MQhyN2KH(v4);
		int num16 = 0;
		double num17 = num + 130.0;
		double num18 = num2 + 100.0;
		V3 v5 = new V3(v.X, v.Y, num3 * 0.5);
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:BP-GABLE:" + htPart_0.Id,
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = "BP-CDH",
			AssemblyId = htPart_0.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v5 - depth * (num17 * 0.5)),
			End = r34MQhyN2KH(v5 + depth * (num17 * 0.5)),
			LocalU = r34MQhyN2KH(width),
			LocalV = new HtPoint3(0.0, 0.0, 1.0),
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num3, num18, num17), string_, num18, num3)
		});
		num16 = 1;
		List<HtPoint2> boltPoints2D = TuAMQ53f4Mp(2, 2, num2 * 0.65, num * 0.72);
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:AB-GABLE:" + htPart_0.Id,
			Kind = HtPartKind.BoltGroup,
			Role = "BoltGroup",
			Mark = "AB-4M20",
			AssemblyId = htPart_0.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = new HtPoint3(v.X, v.Y, -300.0),
			End = new HtPoint3(v.X, v.Y, num3 + 4.0 + 42.0),
			LocalU = r34MQhyN2KH(width),
			LocalV = r34MQhyN2KH(depth),
			BoltPoints2D = boltPoints2D,
			Section = xuPMQl7VQtp("NEO-4xM20x380", "8.8", num2 * 0.65, num * 0.72)
		});
		num16 = 2;
		if (htConnectionComponent_0.IncludeCapPlate)
		{
			double num19 = Math.Max(num2, num) + 60.0;
			double num20 = Math.Max(num, 240.0) + 30.0;
			V3 v6 = v4 + v3 * (num4 * 0.5);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:TOP-GABLE:" + htPart_0.Id,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "PL-CDH",
				AssemblyId = htPart_0.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v6 - v2 * (num19 * 0.5)),
				End = r34MQhyN2KH(v6 + v2 * (num19 * 0.5)),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = r34MQhyN2KH(v3),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num4, num20, num19), string_, num20, num4)
			});
			num16++;
			if (htConnectionComponent_0.IncludeTransverseStiffener)
			{
				for (int i = -1; i <= 1; i += 2)
				{
					V3 v7 = v4 + depth * ((double)i * (num * 0.5 + 35.0));
					AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
					{
						Id = "C:ST-GABLE:" + ((i >= 0) ? "R:" : "L:") + htPart_0.Id,
						Kind = HtPartKind.Plate,
						Role = "Plate",
						Mark = "ST-CDH",
						AssemblyId = htPart_0.AssemblyId,
						SourceId = "GEN-PORTAL-CONN",
						Start = r34MQhyN2KH(v7 - V3.UnitZ * 150.0),
						End = r34MQhyN2KH(v7),
						LocalU = r34MQhyN2KH(depth),
						LocalV = r34MQhyN2KH(width),
						Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x70x150", num5), string_, 70.0, num5)
					});
					num16++;
				}
			}
			double num21 = roofRaf?.Section?.BottomFlangeThickness ?? 12.0;
			List<HtPoint2> boltPoints2D2 = TuAMQ53f4Mp(Math.Max(2, htConnectionComponent_0.BoltCols), Math.Max(2, htConnectionComponent_0.BoltRows), 130.0, num19 * 0.62);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:BL-GABLE:" + htPart_0.Id,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", num7, num6),
				AssemblyId = htPart_0.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v4 - v3 * (num6 * 0.7)),
				End = r34MQhyN2KH(v4 + v3 * (num4 + num21 + num6 * 1.35)),
				LocalU = new HtPoint3(0.0, 1.0, 0.0),
				LocalV = r34MQhyN2KH(v2),
				BoltPoints2D = boltPoints2D2,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x70 (8.8)", num7, num6), "8.8", 130.0, num19 * 0.62)
			});
			num16++;
		}
		return num16;
	}

	private static int psbMQqNluXq(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, HtPart htPart_1)
	{
		V3 v = new V3((htPart_0.Start.X + htPart_0.End.X + htPart_1.Start.X + htPart_1.End.X) * 0.25, (htPart_0.Start.Y + htPart_0.End.Y + htPart_1.Start.Y + htPart_1.End.Y) * 0.25, (htPart_0.Start.Z + htPart_0.End.Z + htPart_1.Start.Z + htPart_1.End.Z) * 0.25);
		htConnectionComponent_0.Origin = r34MQhyN2KH(v);
		double num = Math.Max(8.0, htConnectionComponent_0.EndPlateThicknessMm);
		double num2 = Math.Max(110.0, htConnectionComponent_0.ExtensionMm);
		double num3 = Math.Max(14.0, htConnectionComponent_0.BoltDiameterMm);
		bool flag = Math.Abs(htPart_0.Start.X - htPart_0.End.X) < 100.0;
		V3 v2 = (nbgMQwZOi59(htPart_0.End) - nbgMQwZOi59(htPart_0.Start)).Normalize();
		V3 v3 = (nbgMQwZOi59(htPart_1.End) - nbgMQwZOi59(htPart_1.Start)).Normalize();
		V3 v4 = V3.Cross(v2, v3);
		if (v4.Length >= 0.0001)
		{
			v4 = v4.Normalize();
		}
		else
		{
			v4 = ((!flag) ? V3.UnitZ : V3.UnitX);
		}
		V3 v5 = (((v2 + v3).Length <= 0.1) ? v2 : (v2 + v3).Normalize());
		V3 v3_ = V3.Cross(v4, v5).Normalize();
		double num4 = num2;
		double num5 = num2 * 0.85;
		double num6 = 32.0;
		int num7 = 0;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:GP-X:" + htPart_0.Id,
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = ((!flag) ? "GP-M" : "GP-C"),
			AssemblyId = htPart_0.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v - v4 * (num * 0.5)),
			End = r34MQhyN2KH(v + v4 * (num * 0.5)),
			LocalU = r34MQhyN2KH(v5),
			LocalV = r34MQhyN2KH(v3_),
			Outline2D = new List<HtPoint2>
			{
				new HtPoint2(0.0 - num4 + num6, 0.0 - num5),
				new HtPoint2(num4 - num6, 0.0 - num5),
				new HtPoint2(num4, 0.0 - num5 + num6),
				new HtPoint2(num4, num5 - num6),
				new HtPoint2(num4 - num6, num5),
				new HtPoint2(0.0 - num4 + num6, num5),
				new HtPoint2(0.0 - num4, num5 - num6),
				new HtPoint2(0.0 - num4, 0.0 - num5 + num6)
			},
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num, num5 * 2.0, num4 * 2.0), "Q355", num4 * 2.0, num5 * 2.0)
		});
		num7++;
		double num8 = num + 16.0;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:BL-GPX:" + htPart_0.Id,
			Kind = HtPartKind.BoltGroup,
			Role = "BoltGroup",
			Mark = string.Format(CultureInfo.InvariantCulture, "BL-4M{0:0}", num3),
			AssemblyId = htPart_0.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v - v4 * (num8 * 0.5 + num3 * 0.7)),
			End = r34MQhyN2KH(v + v4 * (num8 * 0.5 + num3 * 1.35)),
			LocalU = r34MQhyN2KH(v5),
			LocalV = r34MQhyN2KH(v3_),
			BoltPoints2D = new List<HtPoint2>
			{
				new HtPoint2((0.0 - num4) * 0.48, 0.0),
				new HtPoint2(num4 * 0.48, 0.0),
				new HtPoint2(0.0, (0.0 - num5) * 0.48),
				new HtPoint2(0.0, num5 * 0.48)
			},
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "4-M{0:0}x55 (8.8)", num3), "8.8", num4 * 0.96, num5 * 0.96)
		});
		num7++;
		(HtPart, V3, V3, string)[] array = new (HtPart, V3, V3, string)[4]
		{
			(htPart_0, QBwMQadAJtn(htPart_0, nbgMQwZOi59(htPart_0.Start), num), v2, "S1"),
			(htPart_0, QBwMQadAJtn(htPart_0, nbgMQwZOi59(htPart_0.End), num), -v2, "E1"),
			(htPart_1, QBwMQadAJtn(htPart_1, nbgMQwZOi59(htPart_1.Start), num), v3, "S2"),
			(htPart_1, QBwMQadAJtn(htPart_1, nbgMQwZOi59(htPart_1.End), num), -v3, "E2")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(HtPart, V3, V3, string) tuple = array[i];
			num7 += lDcMQkIZxj3(htSteelModel_0, htConnectionComponent_0, tuple.Item1, tuple.Item2, tuple.Item3, v4, "C:GP-END:" + tuple.Item4 + ":" + htPart_0.Id, "C:BL-GPEND:" + tuple.Item4 + ":" + htPart_0.Id, num, num3, flag);
		}
		return num7;
	}

	internal static bool i0yMQg7tyoc(HtISection? htISection_0)
	{
		object obj;
		if (htISection_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = htISection_0.Name;
			if (obj != null)
			{
				goto IL_000a;
			}
		}
		obj = string.Empty;
		goto IL_000a;
		IL_000a:
		string text = ((string)obj).Trim().ToUpperInvariant();
		if (text.Contains("-L"))
		{
			return true;
		}
		if (text.Length < 2 || text[0] != 'L')
		{
			return false;
		}
		return char.IsDigit(text[1]);
	}

	private static V3 QBwMQadAJtn(HtPart htPart_0, V3 v3_0, double double_0)
	{
		if (!htPart_0.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal) || !i0yMQg7tyoc(htPart_0.Section))
		{
			return v3_0;
		}
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		double num = Math.Max(25.0, htPart_0.Section.DepthStart) * 0.5;
		return v3_0 - partAxisFrame.Depth * (num + double_0 * 0.5);
	}

	private static double ftiMQKBVeRP(V3 v3_0, V3 v3_1, V3 v3_2)
	{
		V3 v = v3_2 - v3_1;
		double num = V3.Dot(v, v);
		double num2 = ((num >= 1E-09) ? Math.Max(0.0, Math.Min(1.0, V3.Dot(v3_0 - v3_1, v) / num)) : 0.0);
		return (v3_0 - (v3_1 + v * num2)).Length;
	}

	private static bool XZRMQE7cK64(HtSteelModel htSteelModel_0, object object_1, V3 v3_0, V3 v3_1, V3 v3_2, out V3 v3_3, out V3 v3_4, out double double_0, out HtPart? host)
	{
		v3_3 = v3_0;
		v3_4 = v3_1;
		double_0 = 0.0;
		host = null;
		double num = double.MaxValue;
		double num2 = 0.0;
		V3 v = v3_1;
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part == object_1 || part.Section == null || (part.Kind != HtPartKind.Column && part.Kind != HtPartKind.Beam) || Array.IndexOf(s47M66eVfAU, part.Role) < 0)
			{
				continue;
			}
			double num3 = Math.Max(Math.Max(part.Section.DepthStart, part.Section.DepthEnd), part.Section.TopFlangeWidthStart) + 450.0;
			if (ftiMQKBVeRP(v3_0, nbgMQwZOi59(part.Start), nbgMQwZOi59(part.End)) > num3)
			{
				continue;
			}
			PartSolid partSolid;
			try
			{
				partSolid = HtPartSolidBuilder.RUOMwCVryiR(part, bool_0: false);
			}
			catch
			{
				continue;
			}
			foreach (SolidFace face in partSolid.Faces)
			{
				if (face.Vertices.Count < 3)
				{
					continue;
				}
				V3 normal = face.Normal;
				if (!(normal.Length < 1E-06))
				{
					normal = normal.Normalize();
					double num4 = V3.Dot(v3_0 - face.Vertices[0], normal);
					if (!(num4 >= 0.0))
					{
						normal = -normal;
						num4 = 0.0 - num4;
					}
					double num5 = ((!string.Equals(part.Role, "TieStrut", StringComparison.OrdinalIgnoreCase)) ? 0.0 : 10000.0);
					if (!(num4 < 1.0) && !(num4 > 450.0) && !(num4 + num5 >= num) && !(Math.Abs(V3.Dot(normal, v3_2)) > 0.35) && !(V3.Dot(normal, v3_1) < 0.2) && omrMQ4VOkIt(v3_0 - normal * num4, face.Vertices, normal, 25.0))
					{
						num = num4 + num5;
						num2 = num4;
						v = normal;
						host = part;
					}
				}
			}
		}
		if (num != double.MaxValue)
		{
			V3 v2 = v - v3_2 * V3.Dot(v, v3_2);
			if (v2.Length >= 1E-06)
			{
				v3_4 = v2.Normalize();
				double_0 = num2 / Math.Max(0.2, V3.Dot(v3_4, v));
				v3_3 = v3_0 - v3_4 * double_0;
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool omrMQ4VOkIt(V3 v3_0, IList<V3> ilist_0, V3 v3_1, double double_0)
	{
		V3 v = ilist_0[1] - ilist_0[0];
		if (v.Length >= 1E-06)
		{
			v = v.Normalize();
			V3 b = V3.Cross(v3_1, v).Normalize();
			int count = ilist_0.Count;
			double num = V3.Dot(v3_0 - ilist_0[0], v);
			double num2 = V3.Dot(v3_0 - ilist_0[0], b);
			bool flag = false;
			double num3 = double.MaxValue;
			int num4 = 0;
			int index = count - 1;
			while (num4 < count)
			{
				double num5 = V3.Dot(ilist_0[num4] - ilist_0[0], v);
				double num6 = V3.Dot(ilist_0[num4] - ilist_0[0], b);
				double num7 = V3.Dot(ilist_0[index] - ilist_0[0], v);
				double num8 = V3.Dot(ilist_0[index] - ilist_0[0], b);
				if (num6 > num2 != num8 > num2 && num < (num7 - num5) * (num2 - num6) / (num8 - num6) + num5)
				{
					flag = !flag;
				}
				double num9 = num7 - num5;
				double num10 = num8 - num6;
				double num11 = num9 * num9 + num10 * num10;
				double num12 = ((!(num11 < 1E-09)) ? Math.Max(0.0, Math.Min(1.0, ((num - num5) * num9 + (num2 - num6) * num10) / num11)) : 0.0);
				double num13 = num5 + num9 * num12 - num;
				double num14 = num6 + num10 * num12 - num2;
				num3 = Math.Min(num3, Math.Sqrt(num13 * num13 + num14 * num14));
				index = num4++;
			}
			if (flag)
			{
				return true;
			}
			return num3 <= double_0;
		}
		return false;
	}

	private static List<HtPoint2> B4JMQo3wT3O(List<HtPoint2> list_0)
	{
		List<HtPoint2> list = (from t in list_0
			orderby t.X, t.Y
			select t).ToList();
		if (list.Count >= 3)
		{
			List<HtPoint2> list2 = new List<HtPoint2>();
			foreach (HtPoint2 item in list)
			{
				while (list2.Count >= 2 && LXLM6wcwKdQ(list2[list2.Count - 2], list2[list2.Count - 1], item) <= 0.0)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(item);
			}
			int num = list2.Count + 1;
			for (int num2 = list.Count - 2; num2 >= 0; num2--)
			{
				HtPoint2 htPoint = list[num2];
				while (list2.Count >= num && LXLM6wcwKdQ(list2[list2.Count - 2], list2[list2.Count - 1], htPoint) <= 0.0)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(htPoint);
			}
			list2.RemoveAt(list2.Count - 1);
			return list2;
		}
		return list;
	}

	private static int lDcMQkIZxj3(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, object object_1, V3 v3_0, V3 v3_1, V3 v3_2, string string_2, object object_2, double double_0, double double_1, bool bool_0)
	{
		return G5hMQAts1xw(htSteelModel_0, htConnectionComponent_0, new (HtPart, V3, V3, string)[1] { ((HtPart)object_1, v3_0, v3_1, (string)object_2) }, v3_2, string_2, double_0, double_1, bool_0);
	}

	private static int G5hMQAts1xw(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, object object_1, V3 v3_0, string string_2, double double_0, double double_1, bool bool_0)
	{
		double num = double_0 + 16.0;
		int num2 = 0;
		(HtPart, V3, V3, string) tuple = (((HtPart, V3, V3, string)[])object_1)[0];
		(HtPart, V3, V3, string)[] array;
		if (XZRMQE7cK64(htSteelModel_0, tuple.Item1, tuple.Item2, tuple.Item3, v3_0, out V3 v3_1, out V3 v3_2, out double _, out HtPart host) && host != null)
		{
			V3 v = V3.Cross(v3_0, v3_2).Normalize();
			List<HtPoint2> list = new List<HtPoint2>();
			array = ((HtPart, V3, V3, string)[])object_1;
			for (int i = 0; i < array.Length; i++)
			{
				(HtPart, V3, V3, string) tuple2 = array[i];
				V3 v2 = V3.Cross(v3_0, tuple2.Item3).Normalize();
				V3[] array2 = new V3[2]
				{
					tuple2.Item2 + tuple2.Item3 * 35.0,
					tuple2.Item2 + tuple2.Item3 * 95.0
				};
				foreach (V3 v3 in array2)
				{
					double[] array3 = new double[2] { -40.0, 40.0 };
					foreach (double num3 in array3)
					{
						double[] array4 = new double[2] { -38.0, 38.0 };
						foreach (double num4 in array4)
						{
							V3 v4 = v3 + tuple2.Item3 * num3 + v2 * num4;
							list.Add(new HtPoint2(Math.Max(0.0, V3.Dot(v4 - v3_1, v3_2)), V3.Dot(v4 - v3_1, v)));
						}
					}
				}
			}
			double num5 = list.Min((HtPoint2 t) => t.Y) - 15.0;
			double num6 = list.Max((HtPoint2 t) => t.Y) + 15.0;
			list.Add(new HtPoint2(0.0, num5));
			list.Add(new HtPoint2(0.0, num6));
			List<HtPoint2> list2 = B4JMQo3wT3O(list);
			double num7 = list2.Max((HtPoint2 t) => t.X);
			double num8 = num6 - num5;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = string_2,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = ((!bool_0) ? "GP-M1" : "GP-C1"),
				AssemblyId = host.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v3_1 - v3_0 * (double_0 * 0.5)),
				End = r34MQhyN2KH(v3_1 + v3_0 * (double_0 * 0.5)),
				LocalU = r34MQhyN2KH(v3_2),
				LocalV = r34MQhyN2KH(v),
				Outline2D = list2,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", double_0, num8, num7), "Q355", num7, num8)
			});
			num2++;
		}
		else
		{
			V3 v3_3 = V3.Cross(v3_0, tuple.Item3).Normalize();
			V3 v5 = tuple.Item2 + tuple.Item3 * 65.0;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = string_2,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = ((!bool_0) ? "GP-M1" : "GP-C1"),
				AssemblyId = tuple.Item1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v5 - v3_0 * (double_0 * 0.5)),
				End = r34MQhyN2KH(v5 + v3_0 * (double_0 * 0.5)),
				LocalU = r34MQhyN2KH(tuple.Item3),
				LocalV = r34MQhyN2KH(v3_3),
				Outline2D = lDqMQrArubq(170.0, 130.0, 28.0, 14.0),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x130x170", double_0), "Q355", 170.0, 130.0)
			});
			num2++;
		}
		array = ((HtPart, V3, V3, string)[])object_1;
		for (int i = 0; i < array.Length; i++)
		{
			(HtPart, V3, V3, string) tuple3 = array[i];
			V3 v3_4 = V3.Cross(v3_0, tuple3.Item3).Normalize();
			V3 v6 = tuple3.Item2 + tuple3.Item3 * 65.0;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = tuple3.Item4,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-2M{0:0}", double_1),
				AssemblyId = tuple3.Item1.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v6 - v3_0 * (num * 0.5 + double_1 * 0.7)),
				End = r34MQhyN2KH(v6 + v3_0 * (num * 0.5 + double_1 * 1.35)),
				LocalU = r34MQhyN2KH(tuple3.Item3),
				LocalV = r34MQhyN2KH(v3_4),
				BoltPoints2D = new List<HtPoint2>
				{
					new HtPoint2(-30.0, 0.0),
					new HtPoint2(30.0, 0.0)
				},
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "2-M{0:0}x55 (8.8)", double_1), "8.8", 80.0, 40.0)
			});
			num2++;
		}
		return num2;
	}

	private static int C7YMQF2UUuO(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0, HtPart htPart_1)
	{
		double double_ = Math.Max(8.0, htConnectionComponent_0.EndPlateThicknessMm);
		V3 v = QBwMQadAJtn(htPart_0, nbgMQwZOi59(htPart_0.Start), double_);
		V3 v2 = QBwMQadAJtn(htPart_0, nbgMQwZOi59(htPart_0.End), double_);
		V3 v3 = QBwMQadAJtn(htPart_1, nbgMQwZOi59(htPart_1.Start), double_);
		V3 v4 = QBwMQadAJtn(htPart_1, nbgMQwZOi59(htPart_1.End), double_);
		if (!((v - v3).Length >= (v2 - v4).Length))
		{
			V3 v5 = v;
			v = v2;
			v2 = v5;
			V3 v6 = v3;
			v3 = v4;
			v4 = v6;
		}
		V3 v3_ = (v2 + v4) * 0.5;
		V3 v7 = (v2 - v).Normalize();
		V3 v8 = (v4 - v3).Normalize();
		V3 v9 = V3.Cross(v7, v8);
		v9 = ((v9.Length >= 0.0001) ? v9.Normalize() : new V3(1.0, 0.0, 0.0));
		htConnectionComponent_0.Origin = r34MQhyN2KH(v3_);
		double double_2 = Math.Max(8.0, htConnectionComponent_0.EndPlateThicknessMm);
		double double_3 = Math.Max(14.0, htConnectionComponent_0.BoltDiameterMm);
		bool bool_ = Math.Abs(v9.Z) < 0.5;
		return 0 + lDcMQkIZxj3(htSteelModel_0, htConnectionComponent_0, htPart_0, v, v7, v9, "C:GP-K:S1:" + htPart_0.Id, "C:BL-GPK:S1:" + htPart_0.Id, double_2, double_3, bool_) + lDcMQkIZxj3(htSteelModel_0, htConnectionComponent_0, htPart_1, v3, v8, v9, "C:GP-K:S2:" + htPart_0.Id, "C:BL-GPK:S2:" + htPart_0.Id, double_2, double_3, bool_) + G5hMQAts1xw(htSteelModel_0, htConnectionComponent_0, new (HtPart, V3, V3, string)[2]
		{
			(htPart_0, v2, -v7, "C:BL-GPK:E1:" + htPart_0.Id),
			(htPart_1, v4, -v8, "C:BL-GPK:E2:" + htPart_0.Id)
		}, v9, "C:GP-K:APEX:" + htPart_0.Id, double_2, double_3, bool_);
	}

	private static int I0SMQYsuENK(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart htPart_0)
	{
		double double_ = Math.Max(8.0, htConnectionComponent_0.EndPlateThicknessMm);
		double double_2 = Math.Max(14.0, htConnectionComponent_0.BoltDiameterMm);
		V3 v = QBwMQadAJtn(htPart_0, nbgMQwZOi59(htPart_0.Start), double_);
		V3 v2 = QBwMQadAJtn(htPart_0, nbgMQwZOi59(htPart_0.End), double_);
		V3 v3 = (v2 - v).Normalize();
		htConnectionComponent_0.Origin = r34MQhyN2KH((v + v2) * 0.5);
		V3 v3_ = ((Math.Abs(v3.Y) >= 0.05) ? V3.Cross(v3, new V3(0.0, 1.0, 0.0)).Normalize() : new V3(0.0, 1.0, 0.0));
		if (i0yMQg7tyoc(htPart_0.Section) && htPart_0.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal))
		{
			v3_ = PartAxisFrame.Create(htPart_0).Depth;
		}
		bool bool_ = Math.Abs(v3_.Z) < 0.5;
		int num = 0;
		(V3, V3, string)[] array = new (V3, V3, string)[2]
		{
			(v, v3, "S"),
			(v2, -v3, "E")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(V3, V3, string) tuple = array[i];
			V3 item = tuple.Item1;
			V3 item2 = tuple.Item2;
			string item3 = tuple.Item3;
			num += lDcMQkIZxj3(htSteelModel_0, htConnectionComponent_0, htPart_0, item, item2, v3_, "C:GP-END1:" + item3 + ":" + htPart_0.Id, "C:BL-GPEND1:" + item3 + ":" + htPart_0.Id, double_, double_2, bool_);
		}
		return num;
	}

	internal static string? aAbMQdlXty2(HtSteelModel htSteelModel_0, HtPart htPart_0)
	{
		string text = "COMP:PEB:BRACE1:" + htPart_0.Id;
		R8TM6ePRu6I(htSteelModel_0, text);
		HtConnectionComponent htConnectionComponent = new HtConnectionComponent
		{
			Id = text,
			Kind = "BraceGusset",
			ComponentCode = "PEB_BRACE_GUSSET",
			Variant = "SingleEnds",
			Name = "Bản mã đầu giằng đơn (GP-1)",
			PrimaryPartId = htPart_0.Id,
			SecondaryPartId = string.Empty,
			Origin = htPart_0.Start,
			EndPlateThicknessMm = 10.0,
			StiffenerThicknessMm = 10.0,
			BoltDiameterMm = 16.0,
			BoltRows = 1,
			BoltCols = 2,
			BoltGrade = "8.8",
			ExtensionMm = 140.0
		};
		htSteelModel_0.Components.Add(htConnectionComponent);
		if (h6oMQPyig3h(htSteelModel_0, htConnectionComponent) > 0)
		{
			return text;
		}
		return null;
	}

	private static int cECMQpBhJPn(HtSteelModel htSteelModel_0)
	{
		int num = 0;
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) =>
		{
			if (p.Kind != HtPartKind.Column)
			{
				return false;
			}
			return string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase);
		}).ToList();
		List<HtPart> list_ = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Beam && string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase)).ToList();
		double double_ = ((list.Count <= 0) ? 16500.0 : list.Average((HtPart c) => c.Start.X));
		foreach (HtPart item in htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "TieStrut", StringComparison.OrdinalIgnoreCase) && !p.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal)).ToList())
		{
			double num2 = item.Section?.DepthStart ?? 150.0;
			double num3 = item.Section?.TopFlangeWidthStart ?? 100.0;
			HtConnectionComponent htConnectionComponent;
			object obj;
			HtPoint3 EsPJY3X7fhH;
			HtConnectionComponent htConnectionComponent2;
			for (int num4 = 0; num4 < 2; htConnectionComponent.PrimaryPartId = (string)obj, htConnectionComponent.SecondaryPartId = item.Id, htConnectionComponent.Origin = EsPJY3X7fhH, htConnectionComponent.EndPlateThicknessMm = 12.0, htConnectionComponent.EndPlateWidthMm = num3 + 30.0, htConnectionComponent.StiffenerThicknessMm = 8.0, htConnectionComponent.StiffenerWidthMm = 60.0, htConnectionComponent.IncludeTransverseStiffener = false, htConnectionComponent.BoltDiameterMm = 16.0, htConnectionComponent.BoltRows = 2, htConnectionComponent.BoltCols = 2, htConnectionComponent.BoltPitchMm = 90.0, htConnectionComponent.BoltGaugeMm = 70.0, htConnectionComponent.BoltGrade = "8.8", htConnectionComponent.ExtensionMm = num2 + 30.0, htConnectionComponent2 = htConnectionComponent, htSteelModel_0.Components.Add(htConnectionComponent2), num += h6oMQPyig3h(htSteelModel_0, htConnectionComponent2, double_), num4++)
			{
				EsPJY3X7fhH = ((num4 == 0) ? item.Start : item.End);
				string text = ((num4 != 0) ? "E" : "S");
				HtPart htPart = list.OrderBy((HtPart c) => Math.Abs(c.Start.X - EsPJY3X7fhH.X) + Math.Abs(c.Start.Y - EsPJY3X7fhH.Y)).FirstOrDefault((HtPart c) => !(Math.Abs(c.Start.X - EsPJY3X7fhH.X) > 450.0) && Math.Abs(c.Start.Y - EsPJY3X7fhH.Y) <= 450.0);
				htConnectionComponent = new HtConnectionComponent
				{
					Id = "COMP:PEB:STRUT:" + text + ":" + item.Id,
					Kind = "TieStrutConn",
					ComponentCode = "PEB_TIESTRUT_CONN",
					Variant = "Standard",
					Name = "Liên kết đầu thanh chống dọc (PL-TC)"
				};
				if (htPart != null)
				{
					obj = htPart.Id;
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = item.Id;
			}
		}
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase)).ToList();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		double double_2;
		foreach (HtPart item2 in list2)
		{
			double num5 = item2.Section?.DepthStart ?? 200.0;
			HtPoint3[] array = new HtPoint3[2] { item2.Start, item2.End };
			foreach (HtPoint3 htPoint in array)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0:0}_{1:0}", Math.Round(htPoint.X / 20.0), Math.Round(htPoint.Y / 20.0));
				if (!hashSet.Add(text2))
				{
					continue;
				}
				HtPart htPart2 = RTlM6UHH7dq(list_, htPoint);
				IrXMQcuqSo6(htSteelModel_0, "Purlin", htPoint, V3.UnitY, out var bool_, out double_2);
				HtConnectionComponent htConnectionComponent3 = new HtConnectionComponent
				{
					Id = "COMP:PEB:PUR:" + text2,
					Kind = "PurlinCleat",
					ComponentCode = "PEB_PURLIN_CLEAT",
					Variant = "AutoCZ",
					Name = "Con bọ xà gồ mái (PL-BXG)"
				};
				object obj2;
				if (htPart2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = htPart2.Id;
					if (obj2 != null)
					{
						goto IL_043b;
					}
				}
				obj2 = item2.Id;
				goto IL_043b;
				IL_043b:
				htConnectionComponent3.PrimaryPartId = (string)obj2;
				htConnectionComponent3.SecondaryPartId = item2.Id;
				htConnectionComponent3.Origin = htPoint;
				htConnectionComponent3.EndPlateThicknessMm = 6.0;
				htConnectionComponent3.EndPlateWidthMm = 130.0;
				htConnectionComponent3.StiffenerThicknessMm = 6.0;
				htConnectionComponent3.StiffenerWidthMm = 75.0;
				htConnectionComponent3.ChamferOuterMm = 14.0;
				htConnectionComponent3.IncludeTransverseStiffener = true;
				htConnectionComponent3.BoltDiameterMm = 12.0;
				htConnectionComponent3.BoltRows = (bool_ ? 1 : 2);
				htConnectionComponent3.BoltCols = 2;
				htConnectionComponent3.BoltPitchMm = 88.0;
				htConnectionComponent3.BoltGaugeMm = 56.0;
				htConnectionComponent3.BoltGrade = "8.8";
				htConnectionComponent3.ExtensionMm = num5 * 0.8;
				HtConnectionComponent htConnectionComponent4 = htConnectionComponent3;
				htSteelModel_0.Components.Add(htConnectionComponent4);
				num += h6oMQPyig3h(htSteelModel_0, htConnectionComponent4, double_);
			}
		}
		List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase)).ToList();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (HtPart item3 in list3)
		{
			bool flag = Math.Abs(item3.End.X - item3.Start.X) > Math.Abs(item3.End.Y - item3.Start.Y);
			V3 depth = PartAxisFrame.Create(item3).Depth;
			double num7 = Math.Max(40.0, item3.Section?.DepthStart ?? 200.0) * 0.5;
			HtPoint3[] array2 = new HtPoint3[2] { item3.Start, item3.End };
			foreach (HtPoint3 PRCJYR2aJU3 in array2)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "{0:0}_{1:0}_{2:0}", Math.Round(PRCJYR2aJU3.X / 25.0), Math.Round(PRCJYR2aJU3.Y / 25.0), Math.Round(PRCJYR2aJU3.Z / 25.0));
				if (!hashSet2.Add(text3))
				{
					continue;
				}
				V3 IFVJYJ19wVl = nbgMQwZOi59(PRCJYR2aJU3) - depth * num7;
				HtPart htPart3 = null;
				if (flag)
				{
					htPart3 = source.FirstOrDefault((HtPart gc) => !(Math.Abs(gc.Start.X - PRCJYR2aJU3.X) > 300.0) && Math.Abs(gc.Start.Y - IFVJYJ19wVl.Y) <= 350.0 && PRCJYR2aJU3.Z <= Math.Max(gc.Start.Z, gc.End.Z) + 150.0);
					if (htPart3 == null)
					{
						continue;
					}
				}
				else
				{
					htPart3 = list.FirstOrDefault((HtPart c) => !(Math.Abs(c.Start.X - IFVJYJ19wVl.X) > 450.0) && Math.Abs(c.Start.Y - PRCJYR2aJU3.Y) <= 450.0);
				}
				IrXMQcuqSo6(htSteelModel_0, "Girt", PRCJYR2aJU3, flag ? V3.UnitX : V3.UnitY, out var bool_2, out double_2);
				HtConnectionComponent htConnectionComponent5 = new HtConnectionComponent
				{
					Id = "COMP:PEB:GIRT:" + text3,
					Kind = "GirtCleat",
					ComponentCode = "PEB_GIRT_CLEAT",
					Variant = "AutoCZ",
					Name = (flag ? "Con bọ xà gồ đầu hồi (PL-BDH)" : "Con bọ xà gồ tường (PL-BV)")
				};
				object obj3;
				if (htPart3 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = htPart3.Id;
					if (obj3 != null)
					{
						goto IL_07d7;
					}
				}
				obj3 = item3.Id;
				goto IL_07d7;
				IL_07d7:
				htConnectionComponent5.PrimaryPartId = (string)obj3;
				htConnectionComponent5.SecondaryPartId = item3.Id;
				htConnectionComponent5.Origin = PRCJYR2aJU3;
				htConnectionComponent5.EndPlateThicknessMm = 6.0;
				htConnectionComponent5.EndPlateWidthMm = 130.0;
				htConnectionComponent5.StiffenerThicknessMm = 6.0;
				htConnectionComponent5.StiffenerWidthMm = 90.0;
				htConnectionComponent5.ChamferOuterMm = 14.0;
				htConnectionComponent5.IncludeTransverseStiffener = true;
				htConnectionComponent5.BoltDiameterMm = 12.0;
				htConnectionComponent5.BoltRows = (bool_2 ? 1 : 2);
				htConnectionComponent5.BoltCols = 2;
				htConnectionComponent5.BoltPitchMm = 60.0;
				htConnectionComponent5.BoltGaugeMm = 56.0;
				htConnectionComponent5.BoltGrade = "8.8";
				htConnectionComponent5.ExtensionMm = num7 + 65.0;
				HtConnectionComponent htConnectionComponent6 = htConnectionComponent5;
				htSteelModel_0.Components.Add(htConnectionComponent6);
				num += h6oMQPyig3h(htSteelModel_0, htConnectionComponent6, double_);
			}
		}
		foreach (HtPart item4 in htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase)).ToList())
		{
			bool flag2 = !(Math.Abs(item4.End.X - item4.Start.X) >= 10.0) && Math.Abs(item4.End.Z - item4.Start.Z) > 100.0;
			for (int num9 = 0; num9 < 2; num9++)
			{
				V3 XY8JYbYvTlS = ((num9 != 0) ? nbgMQwZOi59(item4.End) : nbgMQwZOi59(item4.Start));
				V3 v;
				V3 v2;
				V3 v3_;
				if (flag2)
				{
					v = V3.UnitZ;
					v2 = V3.UnitY;
					v3_ = V3.UnitX;
				}
				else
				{
					HtPart htPart4 = list2.OrderBy((HtPart pr) => Math.Abs(pr.Start.X - XY8JYbYvTlS.X)).FirstOrDefault();
					if (htPart4 == null)
					{
						v = (nbgMQwZOi59(item4.End) - nbgMQwZOi59(item4.Start)).Normalize();
						v2 = V3.UnitY;
						v3_ = V3.Cross(v, v2).Normalize();
					}
					else
					{
						PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart4);
						v = partAxisFrame.Width;
						v2 = partAxisFrame.Axis;
						v3_ = partAxisFrame.Depth;
					}
				}
				string text4 = ((num9 == 0) ? "S" : "E");
				HZaM6Pooipp(htSteelModel_0, new HtPart
				{
					Id = "C:SR-NUT:" + text4 + ":" + item4.Id,
					Kind = HtPartKind.BoltGroup,
					Role = "BoltGroup",
					Mark = "BL-TG",
					AssemblyId = item4.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(XY8JYbYvTlS - v * 16.0),
					End = r34MQhyN2KH(XY8JYbYvTlS + v * 18.0),
					LocalU = r34MQhyN2KH(v2),
					LocalV = r34MQhyN2KH(v3_),
					BoltPoints2D = new List<HtPoint2>
					{
						new HtPoint2(0.0, 0.0)
					},
					Section = xuPMQl7VQtp("2-ECU-M12", "8.8", 24.0, 24.0)
				});
				num++;
			}
		}
		return num;
	}

	private static int aoDMQtHMYKn(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart? primary, HtPart? secondary)
	{
		HtPart htPart;
		if (secondary != null && string.Equals(secondary.Role, "TieStrut", StringComparison.OrdinalIgnoreCase))
		{
			htPart = secondary;
		}
		else
		{
			htPart = ((primary != null && string.Equals(primary.Role, "TieStrut", StringComparison.OrdinalIgnoreCase)) ? primary : htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Role, "TieStrut", StringComparison.OrdinalIgnoreCase) && (!(p.Start.DistanceTo(htConnectionComponent_0.Origin) > 250.0) || p.End.DistanceTo(htConnectionComponent_0.Origin) <= 250.0)));
		}
		if (htPart == null)
		{
			return 0;
		}
		bool flag;
		HtPoint3 htPoint = ((!(flag = htPart.Start.DistanceTo(htConnectionComponent_0.Origin) <= htPart.End.DistanceTo(htConnectionComponent_0.Origin))) ? htPart.End : htPart.Start);
		htConnectionComponent_0.Origin = htPoint;
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart);
		V3 v = nbgMQwZOi59(htPoint);
		V3 v2 = (nbgMQwZOi59(flag ? htPart.End : htPart.Start) - v).Normalize();
		V3 width = partAxisFrame.Width;
		V3 depth = partAxisFrame.Depth;
		double num = htPart.Section?.DepthStart ?? 150.0;
		double num2 = htPart.Section?.TopFlangeWidthStart ?? 100.0;
		bool flag2 = string.Equals(htConnectionComponent_0.Variant, "Stiffened", StringComparison.OrdinalIgnoreCase);
		double num3 = Math.Max(6.0, (htConnectionComponent_0.EndPlateThicknessMm <= 0.0) ? 12.0 : htConnectionComponent_0.EndPlateThicknessMm);
		double num4 = ((htConnectionComponent_0.EndPlateWidthMm <= 40.0) ? (num2 + 30.0) : htConnectionComponent_0.EndPlateWidthMm);
		double num5 = ((htConnectionComponent_0.ExtensionMm <= 40.0) ? (num + 30.0) : htConnectionComponent_0.ExtensionMm);
		if (flag2)
		{
			num5 = Math.Max(num5, num + 140.0);
		}
		V3 v3 = v - v2 * (num3 * 0.5);
		string text = (htConnectionComponent_0.Id.StartsWith("COMP:PEB:STRUT:", StringComparison.Ordinal) ? htConnectionComponent_0.Id.Substring("COMP:PEB:STRUT:".Length) : htConnectionComponent_0.Id);
		int num6 = 0;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:STRUT-PL:" + text,
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = "PL-TC",
			AssemblyId = htPart.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v3 - depth * (num5 * 0.5)),
			End = r34MQhyN2KH(v3 + depth * (num5 * 0.5)),
			LocalU = r34MQhyN2KH(width),
			LocalV = r34MQhyN2KH(v2),
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num3, num4, num5), "Q355", num4, num3)
		});
		num6 = 1;
		if (flag2)
		{
			double num7 = Math.Max(6.0, (htConnectionComponent_0.StiffenerThicknessMm <= 0.0) ? 8.0 : htConnectionComponent_0.StiffenerThicknessMm);
			double num8 = Math.Max(60.0, (htConnectionComponent_0.StiffenerWidthMm <= 20.0) ? 90.0 : htConnectionComponent_0.StiffenerWidthMm);
			double num9 = (num5 - num) * 0.5;
			for (int num10 = -1; num10 <= 1; num10 += 2)
			{
				V3 v4 = v + depth * ((double)num10 * num * 0.5);
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:STRUT-ST:" + ((num10 <= 0) ? "B:" : "T:") + text,
					Kind = HtPartKind.Plate,
					Role = "Stiffener",
					Mark = "ST-TC",
					AssemblyId = htPart.AssemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v4 - width * (num7 * 0.5)),
					End = r34MQhyN2KH(v4 + width * (num7 * 0.5)),
					LocalU = r34MQhyN2KH(v2),
					LocalV = r34MQhyN2KH(depth * num10),
					Outline2D = new List<HtPoint2>
					{
						new HtPoint2(0.0, 0.0),
						new HtPoint2(num8, 0.0),
						new HtPoint2(0.0, num9)
					},
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num7, num8, num9), "Q355", num8, num9)
				});
				num6++;
			}
		}
		int int_ = Math.Max(1, htConnectionComponent_0.BoltRows);
		int int_2 = Math.Max(1, htConnectionComponent_0.BoltCols);
		double num11 = Math.Max(12.0, (htConnectionComponent_0.BoltDiameterMm <= 0.0) ? 16.0 : htConnectionComponent_0.BoltDiameterMm);
		double num12 = ((htConnectionComponent_0.BoltPitchMm <= 20.0) ? 90.0 : htConnectionComponent_0.BoltPitchMm);
		double double_ = ((htConnectionComponent_0.BoltGaugeMm <= 20.0) ? 70.0 : htConnectionComponent_0.BoltGaugeMm);
		if (flag2)
		{
			num12 = Math.Max(num12, num + 60.0);
		}
		string text2 = ((!string.IsNullOrWhiteSpace(htConnectionComponent_0.BoltGrade)) ? htConnectionComponent_0.BoltGrade : "8.8");
		List<HtPoint2> list = TuAMQ53f4Mp(int_2, int_, double_, num12);
		int count = list.Count;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:STRUT-BL:" + text,
			Kind = HtPartKind.BoltGroup,
			Role = "BoltGroup",
			Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", count, num11),
			AssemblyId = htPart.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v3 - v2 * 22.0),
			End = r34MQhyN2KH(v3 + v2 * 26.0),
			LocalU = r34MQhyN2KH(width),
			LocalV = r34MQhyN2KH(depth),
			BoltPoints2D = list,
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x55 ({2})", count, num11, text2), text2, double_, num12)
		});
		return num6 + 1;
	}

	private static int YF8MQziQYaD(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart? primary, HtPart? secondary, double double_0)
	{
		HtPart htPart;
		if (secondary != null && string.Equals(secondary.Role, "Purlin", StringComparison.OrdinalIgnoreCase))
		{
			htPart = secondary;
		}
		else
		{
			htPart = ((primary != null && string.Equals(primary.Role, "Purlin", StringComparison.OrdinalIgnoreCase)) ? primary : htSteelModel_0.Parts.FirstOrDefault((HtPart p) =>
			{
				if (!string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				return p.Start.DistanceTo(htConnectionComponent_0.Origin) <= 250.0 || p.End.DistanceTo(htConnectionComponent_0.Origin) <= 250.0;
			}));
		}
		if (htPart != null)
		{
			HtPoint3 htPoint = ((htPart.Start.DistanceTo(htConnectionComponent_0.Origin) > htPart.End.DistanceTo(htConnectionComponent_0.Origin)) ? htPart.End : htPart.Start);
			V3 v = nbgMQwZOi59(htPart.Start);
			V3 v2 = nbgMQwZOi59(htPart.End);
			V3 v3 = nbgMQwZOi59(htConnectionComponent_0.Origin);
			double length = (v2 - v).Length;
			if (!(length <= 1.0))
			{
				V3 v4 = (v2 - v) * (1.0 / length);
				double num = V3.Dot(v3 - v, v4);
				V3 v5 = v + v4 * num;
				if (num > 30.0 && num < length - 30.0 && (v5 - v3).Length < 60.0)
				{
					htPoint = r34MQhyN2KH(v5);
				}
			}
			htConnectionComponent_0.Origin = htPoint;
			HtISection htISection = htPart.Section ?? new HtISection();
			HtPartSolidBuilder.MemberProfileKind memberProfileKind = HtPartSolidBuilder.wl3MwNeRQkl(htPart, htISection);
			PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart);
			V3 v6 = ((memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection) ? (-partAxisFrame.Width) : partAxisFrame.Width);
			double num2 = ((htPoint.X > double_0) ? (-1.0) : 1.0);
			if (!string.Equals(htConnectionComponent_0.Variant, "UpslopeSide", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(htConnectionComponent_0.Variant, "DownslopeSide", StringComparison.OrdinalIgnoreCase) && v6.X * num2 > 0.05)
				{
					a5LM6nEbsmW(htSteelModel_0, htPart, htPoint);
					partAxisFrame = PartAxisFrame.Create(htPart);
					v6 = ((memberProfileKind == HtPartSolidBuilder.MemberProfileKind.ZSection) ? partAxisFrame.Width : (-partAxisFrame.Width));
				}
			}
			else if (v6.X * num2 < -0.05)
			{
				a5LM6nEbsmW(htSteelModel_0, htPart, htPoint);
				partAxisFrame = PartAxisFrame.Create(htPart);
				v6 = ((memberProfileKind == HtPartSolidBuilder.MemberProfileKind.ZSection) ? partAxisFrame.Width : (-partAxisFrame.Width));
			}
			V3 v7 = v6.Normalize();
			V3 v8 = partAxisFrame.Depth.Normalize();
			V3 v9 = partAxisFrame.Axis.Normalize();
			double num3 = Math.Max(80.0, (htISection.DepthStart <= 0.0) ? 200.0 : htISection.DepthStart);
			double num4 = Math.Max(24.0, (htISection.TopFlangeWidthStart <= 0.0) ? 68.0 : htISection.TopFlangeWidthStart);
			double num5 = num4 * 0.5;
			double num6 = Math.Min(num4 * 0.22, Math.Max(4.2, (htISection.WebThickness <= 0.0) ? 2.2 : htISection.WebThickness));
			double num7 = ((memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection) ? num5 : (num6 * 0.5));
			double num8 = ((memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection) ? (num5 - num6) : ((0.0 - num6) * 0.5));
			double num9 = Math.Max(4.0, (htConnectionComponent_0.EndPlateThicknessMm <= 0.0) ? 6.0 : htConnectionComponent_0.EndPlateThicknessMm);
			double num10 = ((htConnectionComponent_0.EndPlateWidthMm <= 30.0) ? 130.0 : htConnectionComponent_0.EndPlateWidthMm);
			double num11 = ((htConnectionComponent_0.ExtensionMm <= 50.0) ? (num3 * 0.8) : htConnectionComponent_0.ExtensionMm);
			double num12 = Math.Max(4.0, (htConnectionComponent_0.StiffenerThicknessMm <= 0.0) ? 6.0 : htConnectionComponent_0.StiffenerThicknessMm);
			double num13 = ((htConnectionComponent_0.StiffenerWidthMm <= 20.0) ? 75.0 : htConnectionComponent_0.StiffenerWidthMm);
			string text = (htConnectionComponent_0.Id.StartsWith("COMP:PEB:PUR:", StringComparison.Ordinal) ? htConnectionComponent_0.Id.Substring("COMP:PEB:PUR:".Length) : htConnectionComponent_0.Id);
			string assemblyId = ((primary != null && !string.IsNullOrEmpty(primary.AssemblyId)) ? primary.AssemblyId : htPart.AssemblyId);
			int num14 = 0;
			V3 v10 = nbgMQwZOi59(htPoint) + v7 * (num7 + num9 * 0.5);
			V3 v3_ = v10 + v8 * num11;
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:CLEAT-PUR:" + text,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "PL-BXG",
				AssemblyId = assemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v10),
				End = r34MQhyN2KH(v3_),
				LocalU = r34MQhyN2KH(v9),
				LocalV = r34MQhyN2KH(v7),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num9, num10, num11), "Q235", num10, num9)
			});
			num14 = 1;
			bool flag;
			if (flag = htConnectionComponent_0.IncludeTransverseStiffener && !string.Equals(htConnectionComponent_0.Variant, "AutoCZNoStiff", StringComparison.OrdinalIgnoreCase))
			{
				V3 v11 = nbgMQwZOi59(htPoint) + v7 * (num7 + num9);
				double num15 = Math.Max(40.0, num11 - 12.0);
				double num16 = ((htConnectionComponent_0.ChamferOuterMm <= 2.0) ? 14.0 : Math.Min(num15 * 0.45, htConnectionComponent_0.ChamferOuterMm));
				List<HtPoint2> outline2D = new List<HtPoint2>
				{
					new HtPoint2(0.0, 0.0),
					new HtPoint2(num13, 0.0),
					new HtPoint2(num13, num16),
					new HtPoint2(num16, num15),
					new HtPoint2(0.0, num15)
				};
				AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
				{
					Id = "C:CLEAT-PUR-ST:" + text,
					Kind = HtPartKind.Plate,
					Role = "Plate",
					Mark = "ST-BXG",
					AssemblyId = assemblyId,
					SourceId = "GEN-PORTAL-CONN",
					Start = r34MQhyN2KH(v11 - v9 * (num12 * 0.5)),
					End = r34MQhyN2KH(v11 + v9 * (num12 * 0.5)),
					LocalU = r34MQhyN2KH(v7),
					LocalV = r34MQhyN2KH(v8),
					Outline2D = outline2D,
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num12, num13, num15), "Q235", num13, num15)
				});
				num14++;
			}
			double num17 = Math.Max(10.0, (htConnectionComponent_0.BoltDiameterMm <= 0.0) ? 12.0 : htConnectionComponent_0.BoltDiameterMm);
			int num18 = Math.Max(1, htConnectionComponent_0.BoltRows);
			int num19 = Math.Max(1, htConnectionComponent_0.BoltCols);
			double num20 = ((htConnectionComponent_0.BoltPitchMm <= 15.0) ? 88.0 : htConnectionComponent_0.BoltPitchMm);
			double num21 = ((htConnectionComponent_0.BoltGaugeMm <= 15.0) ? 56.0 : htConnectionComponent_0.BoltGaugeMm);
			string text2 = (string.IsNullOrWhiteSpace(htConnectionComponent_0.BoltGrade) ? "8.8" : htConnectionComponent_0.BoltGrade);
			IrXMQcuqSo6(htSteelModel_0, "Purlin", htPoint, v9, out var _, out var double_1);
			List<HtPoint2> list = new List<HtPoint2>();
			double num22 = ((num18 != 1) ? 0.0 : (double_1 * ((!flag) ? 18.0 : 28.0)));
			for (int num23 = 0; num23 < num18; num23++)
			{
				double x = ((num18 != 1) ? (((double)num23 - (double)(num18 - 1) * 0.5) * num21) : num22);
				for (int num24 = 0; num24 < num19; num24++)
				{
					double y = ((num19 != 1) ? (((double)num24 - (double)(num19 - 1) * 0.5) * num20) : 0.0);
					list.Add(new HtPoint2(x, y));
				}
			}
			int count = list.Count;
			V3 v12 = nbgMQwZOi59(htPoint) + v8 * (num11 * 0.56);
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:CLEAT-PUR-BL:" + text,
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", count, num17),
				AssemblyId = htPart.AssemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v12 + v7 * (num8 - 8.5)),
				End = r34MQhyN2KH(v12 + v7 * (num7 + num9 + 16.5)),
				LocalU = r34MQhyN2KH(v9),
				LocalV = r34MQhyN2KH(v8),
				BoltPoints2D = list,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x35 ({2})", count, num17, text2), text2, 60.0, 96.0)
			});
			return num14 + 1;
		}
		return 0;
	}

	private static int aCyM6VJWl9y(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart? primary, HtPart? secondary)
	{
		HtPart htPart;
		if (secondary != null && string.Equals(secondary.Role, "Girt", StringComparison.OrdinalIgnoreCase))
		{
			htPart = secondary;
		}
		else
		{
			htPart = ((primary == null || !string.Equals(primary.Role, "Girt", StringComparison.OrdinalIgnoreCase)) ? htSteelModel_0.Parts.FirstOrDefault((HtPart p) =>
			{
				if (!string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				return p.Start.DistanceTo(htConnectionComponent_0.Origin) <= 250.0 || p.End.DistanceTo(htConnectionComponent_0.Origin) <= 250.0;
			}) : primary);
		}
		if (htPart == null)
		{
			return 0;
		}
		HtPoint3 htPoint = ((!(htPart.Start.DistanceTo(htConnectionComponent_0.Origin) > htPart.End.DistanceTo(htConnectionComponent_0.Origin))) ? htPart.Start : htPart.End);
		htConnectionComponent_0.Origin = htPoint;
		bool flag = Math.Abs(htPart.End.X - htPart.Start.X) > Math.Abs(htPart.End.Y - htPart.Start.Y);
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart g) => string.Equals(g.Role, "Girt", StringComparison.OrdinalIgnoreCase) && Math.Abs(g.End.Y - g.Start.Y) > Math.Abs(g.End.X - g.Start.X)).ToList();
		double num = ((list.Count <= 0) ? 0.0 : list.Min((HtPart g) => Math.Min(g.Start.Y, g.End.Y)));
		double num2 = ((list.Count <= 0) ? 34000.0 : list.Max((HtPart g) => Math.Max(g.Start.Y, g.End.Y)));
		HtISection htISection = htPart.Section ?? new HtISection();
		HtPartSolidBuilder.MemberProfileKind memberProfileKind = HtPartSolidBuilder.wl3MwNeRQkl(htPart, htISection);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart);
		V3 v = partAxisFrame.Depth;
		if (primary != null && primary != htPart)
		{
			V3 b = new V3(htPoint.X - primary.Start.X, htPoint.Y - primary.Start.Y, 0.0);
			if (b.Length > 10.0 && V3.Dot(v, b) < -10.0)
			{
				v = -v;
			}
		}
		v = v.Normalize();
		double num3 = ((V3.Dot(v, partAxisFrame.Depth) < 0.0) ? (-1.0) : 1.0);
		V3 v2 = ((memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection) ? (-partAxisFrame.Width) : ((num3 < 0.0) ? (-partAxisFrame.Width) : partAxisFrame.Width)).Normalize();
		if (string.Equals(htConnectionComponent_0.Variant, "TopSide", StringComparison.OrdinalIgnoreCase))
		{
			if (!(v2.Z >= -0.1))
			{
				a5LM6nEbsmW(htSteelModel_0, htPart, htPoint);
				partAxisFrame = PartAxisFrame.Create(htPart);
				num3 = ((V3.Dot(v, partAxisFrame.Depth) < 0.0) ? (-1.0) : 1.0);
				v2 = ((memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection) ? (-partAxisFrame.Width) : ((num3 < 0.0) ? (-partAxisFrame.Width) : partAxisFrame.Width)).Normalize();
			}
		}
		else if (string.Equals(htConnectionComponent_0.Variant, "BottomSide", StringComparison.OrdinalIgnoreCase) && v2.Z > 0.1)
		{
			a5LM6nEbsmW(htSteelModel_0, htPart, htPoint);
			partAxisFrame = PartAxisFrame.Create(htPart);
			num3 = ((V3.Dot(v, partAxisFrame.Depth) < 0.0) ? (-1.0) : 1.0);
			v2 = ((memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection) ? (-partAxisFrame.Width) : ((num3 < 0.0) ? (-partAxisFrame.Width) : partAxisFrame.Width)).Normalize();
		}
		double num4 = Math.Max(60.0, (htISection.DepthStart <= 0.0) ? 200.0 : htISection.DepthStart);
		double num5 = Math.Max(30.0, (htISection.TopFlangeWidthStart <= 0.0) ? 65.0 : htISection.TopFlangeWidthStart);
		double num6 = num4 * 0.5;
		double num7 = num5 * 0.5;
		double num8 = Math.Min(num5 * 0.22, Math.Max(4.2, (htISection.WebThickness <= 0.0) ? 2.0 : htISection.WebThickness));
		V3 v3;
		double num9;
		double val;
		if (!string.Equals(htConnectionComponent_0.Variant, "OppositeSide", StringComparison.OrdinalIgnoreCase))
		{
			if (memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection)
			{
				v3 = v2;
				num9 = num7;
				val = num7 - num8;
			}
			else
			{
				v3 = v2;
				num9 = num8 * 0.5;
				val = (0.0 - num8) * 0.5;
			}
		}
		else if (memberProfileKind != HtPartSolidBuilder.MemberProfileKind.ZSection)
		{
			v3 = partAxisFrame.Width.Normalize();
			num9 = 0.0 - (num7 - num8);
			val = 0.0 - num7;
		}
		else
		{
			v3 = -v2;
			num9 = num8 * 0.5;
			val = (0.0 - num8) * 0.5;
		}
		double num10 = Math.Max(4.0, (htConnectionComponent_0.EndPlateThicknessMm <= 0.0) ? 6.0 : htConnectionComponent_0.EndPlateThicknessMm);
		double num11 = ((htConnectionComponent_0.EndPlateWidthMm <= 30.0) ? 130.0 : htConnectionComponent_0.EndPlateWidthMm);
		double num12 = ((htConnectionComponent_0.ExtensionMm <= 50.0) ? (num6 + 65.0) : htConnectionComponent_0.ExtensionMm);
		double num13 = Math.Max(4.0, (htConnectionComponent_0.StiffenerThicknessMm <= 0.0) ? 6.0 : htConnectionComponent_0.StiffenerThicknessMm);
		double num14 = ((htConnectionComponent_0.StiffenerWidthMm <= 25.0) ? 90.0 : htConnectionComponent_0.StiffenerWidthMm);
		double num15 = num9 + num10 * 0.5;
		double num16 = num9 + num10;
		V3 v4 = nbgMQwZOi59(htPoint) + partAxisFrame.Depth * bsqMQQj5inS(htPart.Anchor, num4);
		V3 v5 = partAxisFrame.Axis.Normalize();
		V3 v6 = v4 - v * num6;
		if (!flag)
		{
			if (htPoint.Y > num + 100.0)
			{
				if (!(htPoint.Y < num2 - 100.0))
				{
					v6 -= v5 * (num11 * 0.5);
				}
			}
			else
			{
				v6 += v5 * (num11 * 0.5);
			}
		}
		V3 v7 = v6 + v3 * num15;
		V3 v3_ = v7 + v * num12;
		string mark = ((!flag) ? "PL-BV" : "PL-BDH");
		string text = (htConnectionComponent_0.Id.StartsWith("COMP:PEB:GIRT:", StringComparison.Ordinal) ? htConnectionComponent_0.Id.Substring("COMP:PEB:GIRT:".Length) : htConnectionComponent_0.Id);
		string assemblyId = ((primary == null || string.IsNullOrEmpty(primary.AssemblyId)) ? htPart.AssemblyId : primary.AssemblyId);
		int num17 = 0;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:CLEAT-GIRT:" + text,
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = mark,
			AssemblyId = assemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v7),
			End = r34MQhyN2KH(v3_),
			LocalU = r34MQhyN2KH(v5),
			LocalV = r34MQhyN2KH(v3),
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num10, num11, num12), "Q235", num11, num10)
		});
		num17 = 1;
		bool flag2;
		if (flag2 = htConnectionComponent_0.IncludeTransverseStiffener && !string.Equals(htConnectionComponent_0.Variant, "AutoCZNoStiff", StringComparison.OrdinalIgnoreCase) && !string.Equals(htConnectionComponent_0.Variant, "OppositeSide", StringComparison.OrdinalIgnoreCase))
		{
			V3 v8 = v6 + v3 * num16;
			double y = ((htConnectionComponent_0.ChamferOuterMm <= 2.0) ? 14.0 : Math.Min(num14 * 0.45, htConnectionComponent_0.ChamferOuterMm));
			List<HtPoint2> outline2D = new List<HtPoint2>
			{
				new HtPoint2(0.0, 0.0),
				new HtPoint2(num12 - 15.0, 0.0),
				new HtPoint2(num12 - 15.0, y),
				new HtPoint2(0.0, num14)
			};
			AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
			{
				Id = "C:CLEAT-GIRT-ST:" + text,
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = "ST-BV",
				AssemblyId = assemblyId,
				SourceId = "GEN-PORTAL-CONN",
				Start = r34MQhyN2KH(v8 - v5 * (num13 * 0.5)),
				End = r34MQhyN2KH(v8 + v5 * (num13 * 0.5)),
				LocalU = r34MQhyN2KH(v),
				LocalV = r34MQhyN2KH(v3),
				Outline2D = outline2D,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num13, num14, num12 - 15.0), "Q235", num12 - 15.0, num14)
			});
			num17++;
		}
		double num18 = Math.Max(10.0, (htConnectionComponent_0.BoltDiameterMm <= 0.0) ? 12.0 : htConnectionComponent_0.BoltDiameterMm);
		int num19 = Math.Max(1, htConnectionComponent_0.BoltRows);
		int num20 = Math.Max(1, htConnectionComponent_0.BoltCols);
		double num21 = ((htConnectionComponent_0.BoltPitchMm <= 15.0) ? 60.0 : htConnectionComponent_0.BoltPitchMm);
		double num22 = ((htConnectionComponent_0.BoltGaugeMm <= 15.0) ? 56.0 : htConnectionComponent_0.BoltGaugeMm);
		string text2 = ((!string.IsNullOrWhiteSpace(htConnectionComponent_0.BoltGrade)) ? htConnectionComponent_0.BoltGrade : "8.8");
		IrXMQcuqSo6(htSteelModel_0, "Girt", htPoint, v5, out var _, out var double_);
		List<HtPoint2> list2 = new List<HtPoint2>();
		double num23 = ((num19 == 1) ? (double_ * ((!flag2) ? 18.0 : 28.0)) : 0.0);
		for (int num24 = 0; num24 < num19; num24++)
		{
			double x = ((num19 != 1) ? (((double)num24 - (double)(num19 - 1) * 0.5) * num22) : num23);
			for (int num25 = 0; num25 < num20; num25++)
			{
				double y2 = ((num20 != 1) ? (((double)num25 - (double)(num20 - 1) * 0.5) * num21) : 0.0);
				list2.Add(new HtPoint2(x, y2));
			}
		}
		int count = list2.Count;
		V3 v9 = v6 + v * (num12 * 0.55);
		double num26 = Math.Min(val, num9) - 8.5;
		double num27 = Math.Max(num16, num9) + 16.5;
		AOyMQGxaPNv(htSteelModel_0, htConnectionComponent_0, new HtPart
		{
			Id = "C:CLEAT-GIRT-BL:" + text,
			Kind = HtPartKind.BoltGroup,
			Role = "BoltGroup",
			Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", count, num18),
			AssemblyId = htPart.AssemblyId,
			SourceId = "GEN-PORTAL-CONN",
			Start = r34MQhyN2KH(v9 + v3 * num26),
			End = r34MQhyN2KH(v9 + v3 * num27),
			LocalU = r34MQhyN2KH(v5),
			LocalV = r34MQhyN2KH(v),
			BoltPoints2D = list2,
			Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x35 ({2})", count, num18, text2), text2, 40.0, 70.0)
		});
		return num17 + 1;
	}

	private static void a5LM6nEbsmW(HtSteelModel htSteelModel_0, HtPart htPart_0, HtPoint3 htPoint3_0)
	{
		htPart_0.MirrorSection = !htPart_0.MirrorSection;
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part != htPart_0 && string.Equals(part.Role, htPart_0.Role, StringComparison.OrdinalIgnoreCase) && (!(part.Start.DistanceTo(htPoint3_0) > 260.0) || part.End.DistanceTo(htPoint3_0) <= 260.0))
			{
				part.MirrorSection = htPart_0.MirrorSection;
			}
		}
	}

	internal static List<string> tHcM6sE15ZD(HtSteelModel htSteelModel_0, HtPart htPart_0, IEnumerable<HtPoint3> ienumerable_0, List<HtPart> list_0, object object_1, HashSet<string> hashSet_0)
	{
		List<string> list = new List<string>();
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		double double_ = ((list2.Count <= 0) ? 16500.0 : list2.Average((HtPart c) => c.Start.X));
		double num = htPart_0.Section?.DepthStart ?? 200.0;
		foreach (HtPoint3 item in ienumerable_0)
		{
			HtPart htPart = RTlM6UHH7dq(list_0, item);
			if (htPart != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1:0}_{2:0}_{3:0}", object_1, Math.Round(item.X / 20.0), Math.Round(item.Y / 20.0), Math.Round(item.Z / 20.0));
				if (hashSet_0.Add(text))
				{
					IrXMQcuqSo6(htSteelModel_0, "Purlin", item, V3.UnitY, out var bool_, out var _);
					HtConnectionComponent htConnectionComponent = new HtConnectionComponent
					{
						Id = "COMP:PEB:PUR:" + text,
						Kind = "PurlinCleat",
						ComponentCode = "PEB_PURLIN_CLEAT",
						Variant = "AutoCZ",
						Name = "Con bọ xà gồ mái (PL-BXG)",
						PrimaryPartId = htPart.Id,
						SecondaryPartId = htPart_0.Id,
						Origin = item,
						EndPlateThicknessMm = 6.0,
						EndPlateWidthMm = 130.0,
						StiffenerThicknessMm = 6.0,
						StiffenerWidthMm = 75.0,
						ChamferOuterMm = 14.0,
						IncludeTransverseStiffener = true,
						BoltDiameterMm = 12.0,
						BoltRows = (bool_ ? 1 : 2),
						BoltCols = 2,
						BoltPitchMm = 88.0,
						BoltGaugeMm = 56.0,
						BoltGrade = "8.8",
						ExtensionMm = num * 0.8
					};
					htSteelModel_0.Components.Add(htConnectionComponent);
					h6oMQPyig3h(htSteelModel_0, htConnectionComponent, double_);
					list.Add(htConnectionComponent.Id);
				}
			}
		}
		return list;
	}

	internal static string? HklM6HD495l(HtSteelModel htSteelModel_0, HtPart htPart_0, HtPoint3 htPoint3_0, HtPart htPart_1, object object_1, HashSet<string> hashSet_0)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1:0}_{2:0}_{3:0}", object_1, Math.Round(htPoint3_0.X / 25.0), Math.Round(htPoint3_0.Y / 25.0), Math.Round(htPoint3_0.Z / 25.0));
		if (hashSet_0.Add(text))
		{
			bool flag = Math.Abs(htPart_0.End.X - htPart_0.Start.X) > Math.Abs(htPart_0.End.Y - htPart_0.Start.Y);
			double num = Math.Max(40.0, htPart_0.Section?.DepthStart ?? 200.0) * 0.5;
			IrXMQcuqSo6(htSteelModel_0, "Girt", htPoint3_0, (!flag) ? V3.UnitY : V3.UnitX, out var bool_, out var _);
			List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
			double double_2 = ((list.Count <= 0) ? 16500.0 : list.Average((HtPart c) => c.Start.X));
			HtConnectionComponent htConnectionComponent = new HtConnectionComponent
			{
				Id = "COMP:PEB:GIRT:" + text,
				Kind = "GirtCleat",
				ComponentCode = "PEB_GIRT_CLEAT",
				Variant = "AutoCZ",
				Name = ((!flag) ? "Con bọ xà gồ tường (PL-BV)" : "Con bọ xà gồ đầu hồi (PL-BDH)"),
				PrimaryPartId = htPart_1.Id,
				SecondaryPartId = htPart_0.Id,
				Origin = htPoint3_0,
				EndPlateThicknessMm = 6.0,
				EndPlateWidthMm = 130.0,
				StiffenerThicknessMm = 6.0,
				StiffenerWidthMm = 90.0,
				ChamferOuterMm = 14.0,
				IncludeTransverseStiffener = true,
				BoltDiameterMm = 12.0,
				BoltRows = (bool_ ? 1 : 2),
				BoltCols = 2,
				BoltPitchMm = 60.0,
				BoltGaugeMm = 56.0,
				BoltGrade = "8.8",
				ExtensionMm = num + 65.0
			};
			htSteelModel_0.Components.Add(htConnectionComponent);
			h6oMQPyig3h(htSteelModel_0, htConnectionComponent, double_2);
			return htConnectionComponent.Id;
		}
		return null;
	}

	private static HtPart? RTlM6UHH7dq(List<HtPart> list_0, HtPoint3 htPoint3_0)
	{
		foreach (HtPart item in list_0)
		{
			if (!(Math.Abs(item.Start.Y - htPoint3_0.Y) > 250.0))
			{
				double num = Math.Min(item.Start.X, item.End.X) - 100.0;
				double num2 = Math.Max(item.Start.X, item.End.X) + 100.0;
				if (htPoint3_0.X >= num && !(htPoint3_0.X > num2))
				{
					return item;
				}
			}
		}
		return null;
	}

	private static bool aYpM6L33vvr(HtPart htPart_0, HtPart htPart_1, out HtPoint3 htPoint3_0, out double double_0, out double double_1)
	{
		htPoint3_0 = new HtPoint3();
		double_0 = 480.0;
		double_1 = 240.0;
		(HtPoint3, double, double)[] array = new (HtPoint3, double, double)[2]
		{
			(htPart_0.Start, htPart_0.Section?.DepthStart ?? 480.0, htPart_0.Section?.TopFlangeWidthStart ?? 240.0),
			(htPart_0.End, htPart_0.Section?.DepthEnd ?? 480.0, htPart_0.Section?.TopFlangeWidthEnd ?? 240.0)
		};
		(HtPoint3, double, double)[] array2 = new (HtPoint3, double, double)[2]
		{
			(htPart_1.Start, htPart_1.Section?.DepthStart ?? 480.0, htPart_1.Section?.TopFlangeWidthStart ?? 240.0),
			(htPart_1.End, htPart_1.Section?.DepthEnd ?? 480.0, htPart_1.Section?.TopFlangeWidthEnd ?? 240.0)
		};
		(HtPoint3, double, double)[] array3 = array;
		for (int i = 0; i < array3.Length; i++)
		{
			(HtPoint3, double, double) tuple = array3[i];
			(HtPoint3, double, double)[] array4 = array2;
			for (int j = 0; j < array4.Length; j++)
			{
				(HtPoint3, double, double) tuple2 = array4[j];
				if (!(tuple.Item1.DistanceTo(tuple2.Item1) > 200.0))
				{
					htPoint3_0 = new HtPoint3((tuple.Item1.X + tuple2.Item1.X) * 0.5, (tuple.Item1.Y + tuple2.Item1.Y) * 0.5, (tuple.Item1.Z + tuple2.Item1.Z) * 0.5);
					double_0 = Math.Max(tuple.Item2, tuple2.Item2);
					double_1 = Math.Max(tuple.Item3, tuple2.Item3);
					return true;
				}
			}
		}
		return false;
	}

	public static int DycM6CWynwX(HtSteelModel model, string? string_2, string primaryPartId, string? string_3, string? string_4, ConnectionSample? connectionSample_0)
	{
		if (model == null || string.IsNullOrWhiteSpace(primaryPartId))
		{
			return 0;
		}
		HtPart YKFJY0xYGLZ = model.FindPart(primaryPartId);
		HtPart htPart = ((!string.IsNullOrWhiteSpace(string_3)) ? model.FindPart(string_3) : null);
		if (YKFJY0xYGLZ != null)
		{
			if (YKFJY0xYGLZ == htPart)
			{
				htPart = null;
			}
			string text = (string_2 ?? "AUTO").Trim();
			if (string.Equals(text, "AUTO", StringComparison.OrdinalIgnoreCase))
			{
				text = A3DM6iShsDO(YKFJY0xYGLZ, htPart);
			}
			if (!string.Equals(text, "GenericSample", StringComparison.OrdinalIgnoreCase) || connectionSample_0 == null)
			{
				if (htPart != null && YKFJY0xYGLZ.Kind != HtPartKind.Column && htPart.Kind == HtPartKind.Column && (string.Equals(text, "PEB_EAVE_MOMENT", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "PEB_GABLE_PIN", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "PEB_GIRT_CLEAT", StringComparison.OrdinalIgnoreCase)))
				{
					HtPart htPart2 = YKFJY0xYGLZ;
					YKFJY0xYGLZ = htPart;
					htPart = htPart2;
				}
				else if (htPart != null && string.Equals(text, "PEB_PURLIN_CLEAT", StringComparison.OrdinalIgnoreCase) && string.Equals(YKFJY0xYGLZ.Role, "Purlin", StringComparison.OrdinalIgnoreCase) && !string.Equals(htPart.Role, "Purlin", StringComparison.OrdinalIgnoreCase))
				{
					HtPart htPart3 = YKFJY0xYGLZ;
					YKFJY0xYGLZ = htPart;
					htPart = htPart3;
				}
				List<HtPart> list = model.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column).ToList();
				double double_;
				if (list.Count > 0)
				{
					double_ = list.Average((HtPart c) => c.Start.X);
				}
				else
				{
					double_ = ((model.Parts.Count > 0) ? model.Parts.Average((HtPart p) => (p.Start.X + p.End.X) * 0.5) : 16500.0);
				}
				HtPart htPart4;
				HtPart htPart5;
				HtPoint3 origin3;
				string id;
				object obj;
				HtPoint3 htPoint;
				HtConnectionComponent htConnectionComponent2;
				object obj2;
				HtConnectionComponent htConnectionComponent3;
				object obj3;
				HtConnectionComponent htConnectionComponent;
				string text2;
				switch (text.ToUpperInvariant())
				{
				default:
				{
					if (connectionSample_0 == null)
					{
						return 0;
					}
					List<string> list2 = new List<string> { YKFJY0xYGLZ.Id };
					if (htPart != null)
					{
						list2.Add(htPart.Id);
					}
					return wLUM6lR9f2F(model, list2, connectionSample_0);
				}
				case "PEB_RAFTER_SPLICE":
				case "APEXMOMENT":
				case "RAFTERSPLICE":
				case "PEB_APEX_SPLICE":
				{
					bool flag = text.IndexOf("APEX", StringComparison.OrdinalIgnoreCase) >= 0;
					if (htPart == null)
					{
						htPart = WZ4M693s8sU(model, YKFJY0xYGLZ, YKFJY0xYGLZ.End) ?? WZ4M693s8sU(model, YKFJY0xYGLZ, YKFJY0xYGLZ.Start);
					}
					if (htPart == null)
					{
						return 0;
					}
					if (!aYpM6L33vvr(YKFJY0xYGLZ, htPart, out var htPoint3_2, out var _, out var double_3) && !XjXM6cPU9G5(YKFJY0xYGLZ, htPart, out htPoint3_2, out double_3))
					{
						return 0;
					}
					text2 = ((!flag) ? "COMP:PEB:SPL:" : "COMP:PEB:APEX:") + YKFJY0xYGLZ.Id + ":" + htPart.Id;
					R8TM6ePRu6I(model, text2);
					htConnectionComponent = new HtConnectionComponent
					{
						Id = text2,
						Kind = (flag ? "ApexMoment" : "RafterSplice"),
						ComponentCode = ((!flag) ? "PEB_RAFTER_SPLICE" : "PEB_APEX_SPLICE"),
						Variant = (string.IsNullOrWhiteSpace(string_4) ? "ExtendedBoth" : string_4),
						Name = ((!flag) ? "Mối nối kèo (EP-SPL)" : "Đỉnh kèo 2 mái (EP-APEX)"),
						PrimaryPartId = YKFJY0xYGLZ.Id,
						SecondaryPartId = htPart.Id,
						Origin = htPoint3_2,
						EndPlateThicknessMm = 18.0,
						StiffenerThicknessMm = 10.0,
						IncludeCapPlate = true,
						IncludeHaunch = true,
						BoltDiameterMm = 22.0,
						BoltRows = 4,
						BoltCols = 2,
						BoltGrade = "10.9",
						ExtensionMm = 85.0,
						TopExtensionMm = 20.0
					};
					model.Components.Add(htConnectionComponent);
					return h6oMQPyig3h(model, htConnectionComponent, double_);
				}
				case "EAVEMOMENT":
				case "PEB_EAVE_MOMENT":
					if (htPart == null)
					{
						HtPoint3 htPoint3_ = ((YKFJY0xYGLZ.Start.Z > YKFJY0xYGLZ.End.Z) ? YKFJY0xYGLZ.Start : YKFJY0xYGLZ.End);
						htPart = WZ4M693s8sU(model, YKFJY0xYGLZ, htPoint3_);
					}
					if (htPart == null)
					{
						return 0;
					}
					text2 = "COMP:PEB:EAVE:" + YKFJY0xYGLZ.Id + ":" + htPart.Id;
					R8TM6ePRu6I(model, text2);
					R8TM6ePRu6I(model, "COMP:PEB:EAVE:" + YKFJY0xYGLZ.Id);
					if (nQ0MQfekwOf(YKFJY0xYGLZ, htPart))
					{
						HtPoint3 origin2 = ((YKFJY0xYGLZ.Start.Z > YKFJY0xYGLZ.End.Z) ? YKFJY0xYGLZ.Start : YKFJY0xYGLZ.End);
						string variant = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4 : "VerticalInner");
						htConnectionComponent = new HtConnectionComponent
						{
							Id = text2,
							Kind = "EaveMoment",
							ComponentCode = "PEB_EAVE_MOMENT",
							Variant = variant,
							Name = EOjMQ9QWJjo(variant),
							PrimaryPartId = YKFJY0xYGLZ.Id,
							SecondaryPartId = htPart.Id,
							Origin = origin2,
							EndPlateThicknessMm = 20.0,
							StiffenerThicknessMm = 10.0,
							IncludeCapPlate = true,
							IncludeHaunch = true,
							IncludeTransverseStiffener = true,
							IncludeDiagonalStiffener = true,
							BoltDiameterMm = 24.0,
							BoltRows = 5,
							BoltCols = 2,
							BoltGrade = "10.9",
							ExtensionMm = 110.0
						};
						model.Components.Add(htConnectionComponent);
						return h6oMQPyig3h(model, htConnectionComponent, double_);
					}
					return 0;
				case "PEB_TIESTRUT_CONN":
				case "TIESTRUTCONN":
					htPart4 = (string.Equals(YKFJY0xYGLZ.Role, "TieStrut", StringComparison.OrdinalIgnoreCase) ? YKFJY0xYGLZ : (htPart ?? YKFJY0xYGLZ));
					htPart5 = ((htPart4 != YKFJY0xYGLZ) ? YKFJY0xYGLZ : htPart);
					if (htPart5 == null)
					{
						origin3 = htPart4.Start;
					}
					else
					{
						origin3 = ((htPart4.Start.DistanceTo(htPart5.End) > htPart4.End.DistanceTo(htPart5.End)) ? htPart4.End : htPart4.Start);
					}
					id = htPart4.Id;
					if (htPart5 == null)
					{
						obj = null;
					}
					else
					{
						obj = htPart5.Id;
						if (obj != null)
						{
							goto IL_019c;
						}
					}
					obj = "S";
					goto IL_019c;
				case "BRACEGUSSET":
				case "PEB_BRACE_GUSSET":
					if (htPart == null)
					{
						HtPoint3 tRiJYf5Mvpd = new HtPoint3((YKFJY0xYGLZ.Start.X + YKFJY0xYGLZ.End.X) * 0.5, (YKFJY0xYGLZ.Start.Y + YKFJY0xYGLZ.End.Y) * 0.5, (YKFJY0xYGLZ.Start.Z + YKFJY0xYGLZ.End.Z) * 0.5);
						htPart = (from p in model.Parts
							where p != YKFJY0xYGLZ && string.Equals(p.Role, "Bracing", StringComparison.OrdinalIgnoreCase)
							orderby new HtPoint3((p.Start.X + p.End.X) * 0.5, (p.Start.Y + p.End.Y) * 0.5, (p.Start.Z + p.End.Z) * 0.5).DistanceTo(tRiJYf5Mvpd)
							select p).FirstOrDefault();
					}
					if (htPart != null)
					{
						HtPoint3 origin5 = new HtPoint3((YKFJY0xYGLZ.Start.X + YKFJY0xYGLZ.End.X + htPart.Start.X + htPart.End.X) * 0.25, (YKFJY0xYGLZ.Start.Y + YKFJY0xYGLZ.End.Y + htPart.Start.Y + htPart.End.Y) * 0.25, (YKFJY0xYGLZ.Start.Z + YKFJY0xYGLZ.End.Z + htPart.Start.Z + htPart.End.Z) * 0.25);
						text2 = "COMP:PEB:BRACE:" + YKFJY0xYGLZ.Id;
						R8TM6ePRu6I(model, text2);
						htConnectionComponent = new HtConnectionComponent
						{
							Id = text2,
							Kind = "BraceGusset",
							ComponentCode = "PEB_BRACE_GUSSET",
							Variant = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4 : "FullXBrace"),
							Name = "Bản mã giằng chữ X & đầu giằng (GP-X)",
							PrimaryPartId = YKFJY0xYGLZ.Id,
							SecondaryPartId = htPart.Id,
							Origin = origin5,
							EndPlateThicknessMm = 10.0,
							StiffenerThicknessMm = 10.0,
							IncludeCapPlate = true,
							IncludeTransverseStiffener = true,
							BoltDiameterMm = 16.0,
							BoltRows = 2,
							BoltCols = 2,
							BoltGrade = "8.8",
							ExtensionMm = 140.0
						};
						model.Components.Add(htConnectionComponent);
						return h6oMQPyig3h(model, htConnectionComponent, double_);
					}
					return 0;
				case "PURLINCLEAT":
				case "PEB_PURLIN_CLEAT":
					if (htPart != null)
					{
						HtPoint3 origin6 = ((htPart.Start.DistanceTo(YKFJY0xYGLZ.Start) > htPart.End.DistanceTo(YKFJY0xYGLZ.Start)) ? htPart.End : htPart.Start);
						text2 = "COMP:PEB:PURLIN:" + htPart.Id + ":" + YKFJY0xYGLZ.Id;
						R8TM6ePRu6I(model, text2);
						htConnectionComponent = new HtConnectionComponent
						{
							Id = text2,
							Kind = "PurlinCleat",
							ComponentCode = "PEB_PURLIN_CLEAT",
							Variant = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4 : "StiffenedCleat"),
							Name = "Con bọ xà gồ mái (PL-BXG)",
							PrimaryPartId = YKFJY0xYGLZ.Id,
							SecondaryPartId = htPart.Id,
							Origin = origin6,
							EndPlateThicknessMm = 8.0,
							StiffenerThicknessMm = 6.0,
							IncludeTransverseStiffener = true,
							BoltDiameterMm = 12.0,
							BoltRows = 2,
							BoltCols = 2,
							BoltGrade = "8.8",
							ExtensionMm = 140.0
						};
						model.Components.Add(htConnectionComponent);
						return h6oMQPyig3h(model, htConnectionComponent, double_);
					}
					return 0;
				case "PEB_GABLE_PIN":
				case "GABLEPIN":
					htPoint = ((YKFJY0xYGLZ.Start.Z > YKFJY0xYGLZ.End.Z) ? YKFJY0xYGLZ.Start : YKFJY0xYGLZ.End);
					if (htPart == null)
					{
						htPart = RTlM6UHH7dq(model.Parts.Where((HtPart p) => p.Kind == HtPartKind.Beam && p.Role == "Rafter").ToList(), htPoint);
					}
					text2 = "COMP:PEB:GABLE:" + YKFJY0xYGLZ.Id;
					R8TM6ePRu6I(model, text2);
					htConnectionComponent2 = new HtConnectionComponent
					{
						Id = text2,
						Kind = "GablePin",
						ComponentCode = "PEB_GABLE_PIN",
						Variant = (string.IsNullOrWhiteSpace(string_4) ? "PinPlate" : string_4),
						Name = "Liên kết cột đầu hồi / cột giữa (CP-G)",
						PrimaryPartId = YKFJY0xYGLZ.Id
					};
					if (htPart == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = htPart.Id;
						if (obj2 != null)
						{
							goto IL_0a21;
						}
					}
					obj2 = string.Empty;
					goto IL_0a21;
				case "PEB_GIRT_CLEAT":
				case "GIRTCLEAT":
				{
					if (htPart == null)
					{
						return 0;
					}
					HtPoint3 origin4 = ((!(htPart.Start.DistanceTo(YKFJY0xYGLZ.Start) > htPart.End.DistanceTo(YKFJY0xYGLZ.Start))) ? htPart.Start : htPart.End);
					text2 = "COMP:PEB:GIRT:" + htPart.Id + ":" + YKFJY0xYGLZ.Id;
					R8TM6ePRu6I(model, text2);
					htConnectionComponent = new HtConnectionComponent
					{
						Id = text2,
						Kind = "GirtCleat",
						ComponentCode = "PEB_GIRT_CLEAT",
						Variant = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4 : "StiffenedCleat"),
						Name = "Con bọ xà gồ vách (PL-BV)",
						PrimaryPartId = YKFJY0xYGLZ.Id,
						SecondaryPartId = htPart.Id,
						Origin = origin4,
						EndPlateThicknessMm = 8.0,
						StiffenerThicknessMm = 6.0,
						IncludeTransverseStiffener = true,
						BoltDiameterMm = 12.0,
						BoltRows = 2,
						BoltCols = 2,
						BoltGrade = "8.8",
						ExtensionMm = 140.0
					};
					model.Components.Add(htConnectionComponent);
					return h6oMQPyig3h(model, htConnectionComponent, double_);
				}
				case "PEB_BASE_PLATE":
				case "BASEPLATE":
					{
						text2 = "COMP:PEB:BP:" + YKFJY0xYGLZ.Id;
						R8TM6ePRu6I(model, text2);
						HtPoint3 origin = ((YKFJY0xYGLZ.Start.Z > YKFJY0xYGLZ.End.Z) ? YKFJY0xYGLZ.End : YKFJY0xYGLZ.Start);
						htConnectionComponent = new HtConnectionComponent
						{
							Id = text2,
							Kind = "BasePlate",
							ComponentCode = "PEB_BASE_PLATE",
							Variant = (string.IsNullOrWhiteSpace(string_4) ? "MomentStiffened" : string_4),
							Name = "Bản đế chân cột (BP-1)",
							PrimaryPartId = YKFJY0xYGLZ.Id,
							SecondaryPartId = string.Empty,
							Origin = origin,
							EndPlateThicknessMm = 20.0,
							StiffenerThicknessMm = 10.0,
							IncludeTransverseStiffener = true,
							IncludeWebStiffener = true,
							BoltDiameterMm = 24.0,
							BoltRows = 2,
							BoltCols = 2,
							BoltGrade = "8.8",
							ExtensionMm = 100.0
						};
						model.Components.Add(htConnectionComponent);
						return h6oMQPyig3h(model, htConnectionComponent, double_);
					}
					IL_0a21:
					htConnectionComponent2.SecondaryPartId = (string)obj2;
					htConnectionComponent2.Origin = htPoint;
					htConnectionComponent2.EndPlateThicknessMm = 16.0;
					htConnectionComponent2.StiffenerThicknessMm = 10.0;
					htConnectionComponent2.IncludeCapPlate = true;
					htConnectionComponent2.IncludeTransverseStiffener = true;
					htConnectionComponent2.BoltDiameterMm = 20.0;
					htConnectionComponent2.BoltRows = 2;
					htConnectionComponent2.BoltCols = 2;
					htConnectionComponent2.BoltGrade = "8.8";
					htConnectionComponent2.ExtensionMm = 80.0;
					htConnectionComponent = htConnectionComponent2;
					model.Components.Add(htConnectionComponent);
					return h6oMQPyig3h(model, htConnectionComponent, double_);
					IL_020d:
					htConnectionComponent3.PrimaryPartId = (string)obj3;
					htConnectionComponent3.SecondaryPartId = htPart4.Id;
					htConnectionComponent3.Origin = origin3;
					htConnectionComponent3.EndPlateThicknessMm = 12.0;
					htConnectionComponent3.StiffenerThicknessMm = 8.0;
					htConnectionComponent3.IncludeTransverseStiffener = true;
					htConnectionComponent3.BoltDiameterMm = 16.0;
					htConnectionComponent3.BoltRows = 2;
					htConnectionComponent3.BoltCols = 2;
					htConnectionComponent3.BoltGrade = "8.8";
					htConnectionComponent3.ExtensionMm = 60.0;
					htConnectionComponent = htConnectionComponent3;
					model.Components.Add(htConnectionComponent);
					return h6oMQPyig3h(model, htConnectionComponent, double_);
					IL_019c:
					text2 = "COMP:PEB:STRUT:" + id + ":" + (string?)obj;
					R8TM6ePRu6I(model, text2);
					htConnectionComponent3 = new HtConnectionComponent
					{
						Id = text2,
						Kind = "TieStrutConn",
						ComponentCode = "PEB_TIESTRUT_CONN",
						Variant = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4 : "EndPlate"),
						Name = "Liên kết đầu thanh chống dọc nhà (PL-TC)"
					};
					if (htPart5 != null)
					{
						obj3 = htPart5.Id;
						if (obj3 != null)
						{
							goto IL_020d;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = htPart4.Id;
					goto IL_020d;
				}
			}
			List<string> list3 = new List<string> { YKFJY0xYGLZ.Id };
			if (htPart != null)
			{
				list3.Add(htPart.Id);
			}
			return wLUM6lR9f2F(model, list3, connectionSample_0);
		}
		return 0;
	}

	private static string A3DM6iShsDO(HtPart htPart_0, HtPart? p2)
	{
		if (p2 == null)
		{
			if (htPart_0.Kind != HtPartKind.Column)
			{
				if (!string.Equals(htPart_0.Role, "Bracing", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(htPart_0.Role, "TieStrut", StringComparison.OrdinalIgnoreCase))
					{
						return "PEB_TIESTRUT_CONN";
					}
					return "PEB_BASE_PLATE";
				}
				return "PEB_BRACE_GUSSET";
			}
			return "PEB_BASE_PLATE";
		}
		if (string.Equals(htPart_0.Role, "Bracing", StringComparison.OrdinalIgnoreCase) && string.Equals(p2.Role, "Bracing", StringComparison.OrdinalIgnoreCase))
		{
			return "PEB_BRACE_GUSSET";
		}
		if (string.Equals(htPart_0.Role, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(p2.Role, "Purlin", StringComparison.OrdinalIgnoreCase))
		{
			return "PEB_PURLIN_CLEAT";
		}
		if (string.Equals(htPart_0.Role, "Girt", StringComparison.OrdinalIgnoreCase) || string.Equals(p2.Role, "Girt", StringComparison.OrdinalIgnoreCase))
		{
			return "PEB_GIRT_CLEAT";
		}
		if (string.Equals(htPart_0.Role, "TieStrut", StringComparison.OrdinalIgnoreCase) || string.Equals(p2.Role, "TieStrut", StringComparison.OrdinalIgnoreCase))
		{
			return "PEB_TIESTRUT_CONN";
		}
		if ((htPart_0.Kind == HtPartKind.Column || p2.Kind == HtPartKind.Column) & (htPart_0.Kind == HtPartKind.Beam || p2.Kind == HtPartKind.Beam))
		{
			if (string.Equals(((htPart_0.Kind != HtPartKind.Column) ? p2 : htPart_0).Role, "GableColumn", StringComparison.OrdinalIgnoreCase))
			{
				return "PEB_GABLE_PIN";
			}
			return "PEB_EAVE_MOMENT";
		}
		if (htPart_0.Kind != HtPartKind.Beam || p2.Kind != HtPartKind.Beam)
		{
			return "PEB_EAVE_MOMENT";
		}
		double num = htPart_0.End.Z - htPart_0.Start.Z;
		double num2 = htPart_0.End.X - htPart_0.Start.X;
		double num3 = p2.End.Z - p2.Start.Z;
		double num4 = p2.End.X - p2.Start.X;
		double num5 = ((Math.Abs(num2) <= 10.0) ? 0.0 : (num / num2));
		double num6 = ((Math.Abs(num4) <= 10.0) ? 0.0 : (num3 / num4));
		if (!(num5 * num6 < -0.0005))
		{
			return "PEB_RAFTER_SPLICE";
		}
		return "PEB_APEX_SPLICE";
	}

	private static void R8TM6ePRu6I(HtSteelModel htSteelModel_0, string string_2)
	{
		HtConnectionComponent htConnectionComponent = htSteelModel_0.Components.FirstOrDefault((HtConnectionComponent c) => string.Equals(c.Id, string_2, StringComparison.Ordinal));
		if (htConnectionComponent != null)
		{
			WwpMQZ69Pac(htSteelModel_0, htConnectionComponent);
			htSteelModel_0.Components.Remove(htConnectionComponent);
		}
	}

	public static int wLUM6lR9f2F(HtSteelModel htSteelModel_0, IReadOnlyCollection<string> ireadOnlyCollection_0, ConnectionSample connectionSample_0)
	{
		if (htSteelModel_0 == null || connectionSample_0 == null || ireadOnlyCollection_0 == null || ireadOnlyCollection_0.Count == 0)
		{
			return 0;
		}
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) =>
		{
			if (!ireadOnlyCollection_0.Contains(p.Id))
			{
				return false;
			}
			return p.Kind == HtPartKind.Beam || p.Kind == HtPartKind.Column;
		}).ToList();
		if (list.Count != 0)
		{
			double num = ((htSteelModel_0.Parts.Count <= 0) ? 16500.0 : htSteelModel_0.Parts.Average((HtPart p) => (p.Start.X + p.End.X) * 0.5));
			if (list.Count >= 2)
			{
				HtPart htPart = list[0];
				HtPart htPart2 = list[1];
				if (htPart.Kind != HtPartKind.Column && htPart2.Kind == HtPartKind.Column)
				{
					HtPart htPart3 = htPart;
					htPart = htPart2;
					htPart2 = htPart3;
				}
				if (XjXM6cPU9G5(htPart, htPart2, out var htPoint3_, out var double_))
				{
					double double_2 = ((htPoint3_.X > num) ? (-1.0) : 1.0);
					int result = nsuM6x6aaw4(htSteelModel_0, connectionSample_0, htPoint3_, double_, double_2, htPart.AssemblyId, "J:" + htPart.Id + ":" + htPart2.Id, htPart.Id, htPart2.Id);
					htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
					return result;
				}
			}
			bool flag = connectionSample_0.Category.IndexOf("Chân Cột", StringComparison.OrdinalIgnoreCase) >= 0 || connectionSample_0.Title.IndexOf("Chân cột", StringComparison.OrdinalIgnoreCase) >= 0 || connectionSample_0.Title.IndexOf("Bản đế", StringComparison.OrdinalIgnoreCase) >= 0;
			int num2 = 0;
			foreach (HtPart item in list)
			{
				string string_ = string.Empty;
				HtPoint3 htPoint;
				double double_3;
				if (item.Kind != HtPartKind.Column)
				{
					htPoint = item.Start;
					double_3 = item.Section?.DepthStart ?? 450.0;
					HtPart htPart4 = WZ4M693s8sU(htSteelModel_0, item, htPoint);
					if (htPart4 != null)
					{
						string_ = htPart4.Id;
					}
				}
				else
				{
					HtPoint3 htPoint2 = ((item.Start.Z > item.End.Z) ? item.End : item.Start);
					HtPoint3 htPoint3 = ((item.Start.Z > item.End.Z) ? item.Start : item.End);
					htPoint = ((!flag) ? htPoint3 : htPoint2);
					double_3 = (flag ? (item.Section?.DepthStart ?? 400.0) : (item.Section?.DepthEnd ?? 600.0));
					if (!flag)
					{
						HtPart htPart5 = WZ4M693s8sU(htSteelModel_0, item, htPoint);
						if (htPart5 != null)
						{
							string_ = htPart5.Id;
						}
					}
				}
				double double_4 = ((!(htPoint.X <= num)) ? (-1.0) : 1.0);
				num2 += nsuM6x6aaw4(htSteelModel_0, connectionSample_0, htPoint, double_3, double_4, item.AssemblyId, item.Id, item.Id, string_);
			}
			htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
			return num2;
		}
		return 0;
	}

	public static int E71M6MtwtZK(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, ConnectionSample connectionSample_0)
	{
		if (htSteelModel_0 == null || connectionSample_0 == null)
		{
			return 0;
		}
		HtPart htPart = null;
		double num = double.MaxValue;
		double num2 = 450.0;
		HtPoint3 htPoint = htPoint3_0;
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part.Kind != HtPartKind.Column && part.Kind != HtPartKind.Beam)
			{
				continue;
			}
			double num3 = part.Start.DistanceTo(htPoint3_0);
			if (!(num3 >= num))
			{
				num = num3;
				htPart = part;
				num2 = part.Section?.DepthStart ?? 450.0;
				if (num3 <= 900.0)
				{
					htPoint = part.Start;
				}
			}
			double num4 = part.End.DistanceTo(htPoint3_0);
			if (num4 < num)
			{
				num = num4;
				htPart = part;
				num2 = part.Section?.DepthEnd ?? 450.0;
				if (num4 <= 900.0)
				{
					htPoint = part.End;
				}
			}
		}
		HtPart htPart2 = ((htPart != null) ? WZ4M693s8sU(htSteelModel_0, htPart, htPoint) : null);
		if (htPart != null && htPart2 != null && htPart.Kind != HtPartKind.Column && htPart2.Kind == HtPartKind.Column)
		{
			HtPart htPart3 = htPart;
			htPart = htPart2;
			htPart2 = htPart3;
		}
		double num5 = ((htSteelModel_0.Parts.Count <= 0) ? 16500.0 : htSteelModel_0.Parts.Average((HtPart p) => (p.Start.X + p.End.X) * 0.5));
		double double_ = ((htPoint.X > num5) ? (-1.0) : 1.0);
		object obj;
		if (htPart != null)
		{
			obj = htPart.AssemblyId;
			if (obj != null)
			{
				goto IL_0014;
			}
		}
		else
		{
			obj = null;
		}
		HtAssembly? htAssembly = htSteelModel_0.Assemblies.FirstOrDefault();
		if (htAssembly == null)
		{
			obj = null;
		}
		else
		{
			obj = htAssembly.Id;
			if (obj != null)
			{
				goto IL_0014;
			}
		}
		obj = "A:USER";
		goto IL_0014;
		IL_0014:
		string object_ = (string)obj;
		string string_ = string.Format(CultureInfo.InvariantCulture, "PT:{0:0}_{1:0}_{2:0}", htPoint.X, htPoint.Y, htPoint.Z);
		HtPoint3 htPoint3_1 = htPoint;
		double double_2 = num2;
		object obj2;
		if (htPart != null)
		{
			obj2 = htPart.Id;
			if (obj2 != null)
			{
				goto IL_006d;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_006d;
		IL_006d:
		object obj3;
		if (htPart2 != null)
		{
			obj3 = htPart2.Id;
			if (obj3 != null)
			{
				goto IL_0289;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_0289;
		IL_0289:
		int result = nsuM6x6aaw4(htSteelModel_0, connectionSample_0, htPoint3_1, double_2, double_, object_, string_, (string)obj2, (string)obj3);
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
		return result;
	}

	private static HtPart? WZ4M693s8sU(HtSteelModel htSteelModel_0, object object_1, HtPoint3 htPoint3_0)
	{
		HtPart result = null;
		double num = 1200.0;
		foreach (HtPart part in htSteelModel_0.Parts)
		{
			if (part != object_1 && (part.Kind == HtPartKind.Column || part.Kind == HtPartKind.Beam))
			{
				double num2 = Math.Min(part.Start.DistanceTo(htPoint3_0), part.End.DistanceTo(htPoint3_0));
				if (num2 < num)
				{
					num = num2;
					result = part;
				}
			}
		}
		return result;
	}

	private static int nsuM6x6aaw4(HtSteelModel htSteelModel_0, ConnectionSample connectionSample_0, HtPoint3 htPoint3_0, double double_0, double double_1, object object_1, string string_2, string string_3 = "", string string_4 = "")
	{
		string n55JYqXV3mt = "COMP:USER:LK" + connectionSample_0.Code + ":" + string_2;
		string string_5 = "U:CONN:LK" + connectionSample_0.Code + ":" + string_2 + ":";
		PXTM6Topa5t(htSteelModel_0, string_5);
		htSteelModel_0.Components.RemoveAll((HtConnectionComponent c) => string.Equals(c.Id, n55JYqXV3mt, StringComparison.Ordinal));
		HtPart htPart_ = (string.IsNullOrEmpty(string_3) ? null : htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, string_3, StringComparison.Ordinal)));
		HtPart htPart_2 = (string.IsNullOrEmpty(string_4) ? null : htSteelModel_0.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, string_4, StringComparison.Ordinal)));
		ConnectionModel connectionModel = null;
		try
		{
			connectionModel = connectionSample_0.Factory?.Invoke();
		}
		catch
		{
			connectionModel = null;
		}
		o7dM6mCo11n(connectionModel, htPart_, htPart_2, htPoint3_0);
		a9EM6N8JMbG(htPart_, htPart_2, connectionModel, htPoint3_0, double_0, double_1, out var v3_, out var _, out var _, out var _);
		double endPlateThicknessMm = 16.0;
		double endPlateWidthMm = 0.0;
		double stiffenerThicknessMm = 10.0;
		double boltDiameterMm = 20.0;
		int boltRows = 4;
		int boltCols = 2;
		double boltPitchMm = 90.0;
		double boltGaugeMm = 110.0;
		string boltGrade = "10.9";
		if (connectionModel != null)
		{
			if (connectionModel.Plates.Count > 0)
			{
				PlatePart platePart = connectionModel.Plates[0];
				endPlateThicknessMm = Math.Max(6.0, platePart.Thickness);
				if (platePart.Outline != null && platePart.Outline.Count >= 3)
				{
					double val = platePart.Outline.Max((V2 pt) => pt.X) - platePart.Outline.Min((V2 pt) => pt.X);
					double val2 = platePart.Outline.Max((V2 pt) => pt.Y) - platePart.Outline.Min((V2 pt) => pt.Y);
					endPlateWidthMm = Math.Round(Math.Min(val, val2));
				}
			}
			if (connectionModel.Plates.Count > 1)
			{
				stiffenerThicknessMm = Math.Max(6.0, connectionModel.Plates[1].Thickness);
			}
			if (connectionModel.Bolts.Count > 0)
			{
				BoltGroup boltGroup = connectionModel.Bolts[0];
				boltDiameterMm = Math.Max(12.0, boltGroup.Diameter);
				boltGrade = (string.IsNullOrWhiteSpace(boltGroup.Grade) ? "10.9" : boltGroup.Grade);
				if (boltGroup.Points != null && boltGroup.Points.Count > 0)
				{
					List<double> list = (from x in boltGroup.Points.Select((V2 p) => Math.Round(p.X, 1)).Distinct()
						orderby x
						select x).ToList();
					List<double> list2 = (from y in boltGroup.Points.Select((V2 p) => Math.Round(p.Y, 1)).Distinct()
						orderby y
						select y).ToList();
					boltCols = Math.Max(1, list.Count);
					boltRows = Math.Max(1, list2.Count);
					if (list.Count > 1)
					{
						boltGaugeMm = Math.Round((list.Last() - list.First()) / (double)(list.Count - 1));
					}
					if (list2.Count > 1)
					{
						boltPitchMm = Math.Round((list2.Last() - list2.First()) / (double)(list2.Count - 1));
					}
				}
			}
		}
		HtConnectionComponent htConnectionComponent = new HtConnectionComponent
		{
			Id = n55JYqXV3mt,
			Kind = "GenericSample",
			ComponentCode = "LK" + connectionSample_0.Code,
			Variant = "Standard",
			Name = connectionSample_0.DisplayText,
			PrimaryPartId = string_3,
			SecondaryPartId = string_4,
			Origin = r34MQhyN2KH(v3_),
			EndPlateThicknessMm = endPlateThicknessMm,
			EndPlateWidthMm = endPlateWidthMm,
			StiffenerThicknessMm = stiffenerThicknessMm,
			IncludeCapPlate = true,
			IncludeHaunch = true,
			IncludeTransverseStiffener = true,
			IncludeWebStiffener = true,
			BoltDiameterMm = boltDiameterMm,
			BoltRows = boltRows,
			BoltCols = boltCols,
			BoltPitchMm = boltPitchMm,
			BoltGaugeMm = boltGaugeMm,
			BoltGrade = boltGrade,
			ExtensionMm = 100.0
		};
		htSteelModel_0.Components.Add(htConnectionComponent);
		double double_2 = ((htSteelModel_0.Parts.Count <= 0) ? 16500.0 : htSteelModel_0.Parts.Average((HtPart p) => (p.Start.X + p.End.X) * 0.5));
		return h6oMQPyig3h(htSteelModel_0, htConnectionComponent, double_2);
	}

	private static void o7dM6mCo11n(ConnectionModel? connectionModel_0, HtPart? htPart_0, HtPart? htPart_1, HtPoint3 origin)
	{
		if (connectionModel_0 == null || connectionModel_0.Members.Count == 0 || htPart_0?.Section == null)
		{
			return;
		}
		bool flag = htPart_0.Start.DistanceTo(origin) <= htPart_0.End.DistanceTo(origin);
		double h = (flag ? htPart_0.Section.DepthStart : htPart_0.Section.DepthEnd);
		double b = ((!flag) ? htPart_0.Section.TopFlangeWidthEnd : htPart_0.Section.TopFlangeWidthStart);
		double tw = Math.Max(4.0, htPart_0.Section.WebThickness);
		double tf = Math.Max(6.0, htPart_0.Section.TopFlangeThickness);
		MemberPart memberPart = connectionModel_0.Members[0];
		double h2 = memberPart.H;
		double b2 = memberPart.B;
		double tw2 = memberPart.Tw;
		double tf2 = memberPart.Tf;
		memberPart.H = h;
		memberPart.B = b;
		memberPart.Tw = tw;
		memberPart.Tf = tf;
		try
		{
			MemberFitHelper.DyATPCLZ59b(connectionModel_0, memberPart, h2, b2, tw2, tf2);
		}
		catch
		{
		}
		if (connectionModel_0.Members.Count <= 1 || htPart_1?.Section == null)
		{
			return;
		}
		bool flag2 = htPart_1.Start.DistanceTo(origin) <= htPart_1.End.DistanceTo(origin);
		double h3 = ((!flag2) ? htPart_1.Section.DepthEnd : htPart_1.Section.DepthStart);
		double b3 = (flag2 ? htPart_1.Section.TopFlangeWidthStart : htPart_1.Section.TopFlangeWidthEnd);
		double tw3 = Math.Max(4.0, htPart_1.Section.WebThickness);
		double tf3 = Math.Max(6.0, htPart_1.Section.TopFlangeThickness);
		MemberPart memberPart2 = connectionModel_0.Members[1];
		double h4 = memberPart2.H;
		double b4 = memberPart2.B;
		double tw4 = memberPart2.Tw;
		double tf4 = memberPart2.Tf;
		memberPart2.H = h3;
		memberPart2.B = b3;
		memberPart2.Tw = tw3;
		memberPart2.Tf = tf3;
		try
		{
			MemberFitHelper.DyATPCLZ59b(connectionModel_0, memberPart2, h4, b4, tw4, tf4);
		}
		catch
		{
		}
	}

	private static int FmiM6jQSsnr(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, HtPart? primaryPart, HtPart? secondaryPart, double double_0)
	{
		_003C_003Ec__DisplayClass74_0 CS_0024_003C_003E8__locals101 = new _003C_003Ec__DisplayClass74_0();
		CS_0024_003C_003E8__locals101.N9dJYoKeqD0 = htConnectionComponent_0;
		CS_0024_003C_003E8__locals101.jFPJY4l1iit = (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.ComponentCode ?? string.Empty).Trim();
		if (CS_0024_003C_003E8__locals101.jFPJY4l1iit.StartsWith("LK", StringComparison.OrdinalIgnoreCase))
		{
			CS_0024_003C_003E8__locals101.jFPJY4l1iit = CS_0024_003C_003E8__locals101.jFPJY4l1iit.Substring(2);
		}
		ConnectionSample uEjOUcTPvNugDkxJrtt5 = ConnectionSampleCatalog.Catalog.FirstOrDefault((ConnectionSample s) => string.Equals(s.Code, CS_0024_003C_003E8__locals101.jFPJY4l1iit, StringComparison.OrdinalIgnoreCase) || string.Equals("LK" + s.Code, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.ComponentCode, StringComparison.OrdinalIgnoreCase));
		ConnectionModel connectionModel = null;
		try
		{
			connectionModel = uEjOUcTPvNugDkxJrtt5?.Factory?.Invoke();
		}
		catch
		{
			connectionModel = null;
		}
		double num = primaryPart?.Section?.DepthStart ?? 450.0;
		double double_1 = ((CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Origin.X > double_0) ? (-1.0) : 1.0);
		object obj2;
		if (primaryPart != null)
		{
			obj2 = primaryPart.AssemblyId;
			if (obj2 != null)
			{
				goto IL_0108;
			}
		}
		else
		{
			obj2 = null;
		}
		if (secondaryPart != null)
		{
			obj2 = secondaryPart.AssemblyId;
			if (obj2 != null)
			{
				goto IL_0108;
			}
		}
		else
		{
			obj2 = null;
		}
		HtAssembly? htAssembly = htSteelModel_0.Assemblies.FirstOrDefault();
		if (htAssembly == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = htAssembly.Id;
			if (obj2 != null)
			{
				goto IL_0108;
			}
		}
		obj2 = "A:USER";
		goto IL_0108;
		IL_0108:
		string assemblyId = (string)obj2;
		string text = ((!CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Id.StartsWith("COMP:USER:", StringComparison.Ordinal)) ? ("U:CONN:" + CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Id + ":") : ("U:CONN:" + CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Id.Substring("COMP:USER:".Length) + ":"));
		o7dM6mCo11n(connectionModel, primaryPart, secondaryPart, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Origin);
		a9EM6N8JMbG(primaryPart, secondaryPart, connectionModel, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Origin, num, double_1, out var v3_, out CS_0024_003C_003E8__locals101.BkZJYk9g05J, out CS_0024_003C_003E8__locals101.Vg4JYAh3y3B, out CS_0024_003C_003E8__locals101.JrbJYFlVELg);
		CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Origin = r34MQhyN2KH(v3_);
		if (!string.Equals(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Variant, "FlipX", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Variant, "FlipZ", StringComparison.OrdinalIgnoreCase))
			{
				CS_0024_003C_003E8__locals101.JrbJYFlVELg = -CS_0024_003C_003E8__locals101.JrbJYFlVELg;
				CS_0024_003C_003E8__locals101.Vg4JYAh3y3B = -CS_0024_003C_003E8__locals101.Vg4JYAh3y3B;
			}
		}
		else
		{
			CS_0024_003C_003E8__locals101.BkZJYk9g05J = -CS_0024_003C_003E8__locals101.BkZJYk9g05J;
			CS_0024_003C_003E8__locals101.Vg4JYAh3y3B = -CS_0024_003C_003E8__locals101.Vg4JYAh3y3B;
		}
		string text2 = ((!string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.ComponentCode)) ? CS_0024_003C_003E8__locals101.N9dJYoKeqD0.ComponentCode : "LK01");
		int num2 = 0;
		if (connectionModel != null && connectionModel.Plates.Count + connectionModel.Bolts.Count > 0)
		{
			int num3 = 0;
			foreach (PlatePart plate in connectionModel.Plates)
			{
				if (plate.Outline == null || plate.Outline.Count < 3)
				{
					continue;
				}
				num3++;
				bool flag;
				if ((flag = num3 > 1 && connectionModel.Plates.Count > 1) && (!CS_0024_003C_003E8__locals101.N9dJYoKeqD0.IncludeTransverseStiffener || string.Equals(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.Variant, "NoStiffener", StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				double num4 = plate.Outline.Min((V2 pt) => pt.X);
				double num5 = plate.Outline.Max((V2 pt) => pt.X);
				double num6 = plate.Outline.Min((V2 pt) => pt.Y);
				double num7 = plate.Outline.Max((V2 pt) => pt.Y);
				double num8 = 0.5 * (num4 + num5);
				double num9 = 0.5 * (num6 + num7);
				double num10 = Math.Max(20.0, num5 - num4);
				double num11 = Math.Max(20.0, num7 - num6);
				double num12 = ((num3 != 1) ? Math.Max(4.0, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.StiffenerThicknessMm <= 0.0) ? plate.Thickness : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.StiffenerThicknessMm) : Math.Max(4.0, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateThicknessMm <= 0.0) ? plate.Thickness : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateThicknessMm));
				PartPlaneHelper.Fn4TPsYjE4Z(plate.Depth, num12, plate.Side, out var double_2, out var double_3);
				V3 v = CS_0024_003C_003E8__locals101.tbsJYEK0UY7(PartPlaneHelper.yRxTZtIs2jy(plate.Plane)).Normalize();
				V3 v2 = CS_0024_003C_003E8__locals101.tbsJYEK0UY7(PartPlaneHelper.hgkTZzDFgQu(plate.Plane)).Normalize();
				V3 v3 = CS_0024_003C_003E8__locals101.tbsJYEK0UY7(PartPlaneHelper.bT8TZpUt0cK(plate.Plane)).Normalize();
				V3 v4 = v3_ + v * num8 + v2 * num9;
				V3 v3_2 = v4 + v3 * double_2;
				V3 v3_3 = v4 + v3 * double_3;
				double num13 = ((num3 == 1 && CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateWidthMm > 30.0 && num10 <= num11 && !(num10 <= 10.0)) ? (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateWidthMm / num10) : 1.0);
				double num14 = ((num3 == 1 && CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateWidthMm > 30.0 && num11 < num10 && !(num11 <= 10.0)) ? (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateWidthMm / num11) : 1.0);
				List<HtPoint2> list = new List<HtPoint2>(plate.Outline.Count);
				foreach (V2 item in plate.Outline)
				{
					list.Add(new HtPoint2((item.X - num8) * num13, (item.Y - num9) * num14));
				}
				string string_ = ((!string.IsNullOrWhiteSpace(plate.Material)) ? plate.Material : "Q355");
				AOyMQGxaPNv(htSteelModel_0, CS_0024_003C_003E8__locals101.N9dJYoKeqD0, new HtPart
				{
					Id = text + "PL" + num3,
					Kind = HtPartKind.Plate,
					Role = (flag ? "Stiffener" : "Plate"),
					Mark = text2 + "-PL" + num3,
					AssemblyId = assemblyId,
					SourceId = "USER-CONN",
					Start = r34MQhyN2KH(v3_2),
					End = r34MQhyN2KH(v3_3),
					LocalU = r34MQhyN2KH(v),
					LocalV = r34MQhyN2KH(v2),
					Outline2D = list,
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0} ({3})", num12, Math.Min(num10 * num13, num11 * num14), Math.Max(num10 * num13, num11 * num14), plate.Name), string_, num10 * num13, num11 * num14)
				});
				num2++;
			}
			if (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.ExtraStiffenerPairs > 0)
			{
				double num15 = Math.Max(6.0, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.StiffenerThicknessMm <= 0.0) ? 10.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.StiffenerThicknessMm);
				double num16 = ((CS_0024_003C_003E8__locals101.N9dJYoKeqD0.StiffenerWidthMm <= 30.0) ? 95.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.StiffenerWidthMm);
				double num17 = Math.Max(120.0, num * 0.75);
				for (int num18 = 1; num18 <= CS_0024_003C_003E8__locals101.N9dJYoKeqD0.ExtraStiffenerPairs; num18++)
				{
					double num19 = (double)num18 * 120.0;
					for (int num20 = -1; num20 <= 1; num20 += 2)
					{
						string text3 = num18 + ((num20 >= 0) ? "R" : "L");
						V3 v5 = v3_ + CS_0024_003C_003E8__locals101.BkZJYk9g05J * num19 + CS_0024_003C_003E8__locals101.Vg4JYAh3y3B * ((double)num20 * (num16 * 0.5 + 6.0));
						AOyMQGxaPNv(htSteelModel_0, CS_0024_003C_003E8__locals101.N9dJYoKeqD0, new HtPart
						{
							Id = text + "EXST:" + text3,
							Kind = HtPartKind.Plate,
							Role = "Stiffener",
							Mark = text2 + "-ST" + text3,
							AssemblyId = assemblyId,
							SourceId = "USER-CONN",
							Start = r34MQhyN2KH(v5 - CS_0024_003C_003E8__locals101.JrbJYFlVELg * (num17 * 0.5)),
							End = r34MQhyN2KH(v5 + CS_0024_003C_003E8__locals101.JrbJYFlVELg * (num17 * 0.5)),
							LocalU = r34MQhyN2KH(CS_0024_003C_003E8__locals101.Vg4JYAh3y3B),
							LocalV = r34MQhyN2KH(CS_0024_003C_003E8__locals101.BkZJYk9g05J),
							Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num15, num16, num17), "Q355", num16, num15)
						});
						num2++;
					}
				}
			}
			int num21 = 0;
			foreach (BoltGroup bolt in connectionModel.Bolts)
			{
				num21++;
				double num22 = ((num21 == 1 && !(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltDiameterMm < 10.0)) ? CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltDiameterMm : Math.Max(12.0, bolt.Diameter));
				string text4 = ((!string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGrade)) ? CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGrade : (bolt.Grade ?? "10.9"));
				double num23 = ((bolt.Points == null || bolt.Points.Count <= 0) ? (-45.0) : bolt.Points.Min((V2 pt) => pt.X));
				double num24 = ((bolt.Points != null && bolt.Points.Count > 0) ? bolt.Points.Max((V2 pt) => pt.X) : 45.0);
				double num25 = ((bolt.Points == null || bolt.Points.Count <= 0) ? (-60.0) : bolt.Points.Min((V2 pt) => pt.Y));
				double num26 = ((bolt.Points == null || bolt.Points.Count <= 0) ? 60.0 : bolt.Points.Max((V2 pt) => pt.Y));
				double num27 = 0.5 * (num23 + num24);
				double num28 = 0.5 * (num25 + num26);
				List<HtPoint2> list2 = new List<HtPoint2>();
				int num29 = ((bolt.Points == null || bolt.Points.Count <= 0) ? 2 : bolt.Points.Select((V2 p) => Math.Round(p.Y, 1)).Distinct().Count());
				int num30 = ((bolt.Points != null && bolt.Points.Count > 0) ? bolt.Points.Select((V2 p) => Math.Round(p.X, 1)).Distinct().Count() : 2);
				if (num21 != 1 || (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltRows == num29 && CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltCols == num30) || CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltRows < 1 || CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltCols < 1)
				{
					if (bolt.Points == null || bolt.Points.Count <= 0)
					{
						list2 = TuAMQ53f4Mp(Math.Max(1, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltCols), Math.Max(1, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltRows), 90.0, 80.0);
					}
					else
					{
						foreach (V2 point in bolt.Points)
						{
							list2.Add(new HtPoint2(point.X - num27, point.Y - num28));
						}
					}
				}
				else
				{
					double double_4 = ((CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltPitchMm <= 20.0) ? 80.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltPitchMm);
					double double_5 = ((CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGaugeMm <= 20.0) ? 90.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGaugeMm);
					list2 = TuAMQ53f4Mp(CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltCols, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltRows, double_5, double_4);
				}
				int num31 = Math.Max(1, list2.Count);
				double double_6 = ((list2.Count <= 1) ? (num22 * 2.4) : Math.Max(num22 * 2.4, list2.Max((HtPoint2 p) => p.X) - list2.Min((HtPoint2 p) => p.X)));
				double double_7 = ((list2.Count <= 1) ? (num22 * 2.4) : Math.Max(num22 * 2.4, list2.Max((HtPoint2 p) => p.Y) - list2.Min((HtPoint2 p) => p.Y)));
				V3 v6 = CS_0024_003C_003E8__locals101.tbsJYEK0UY7(PartPlaneHelper.yRxTZtIs2jy(bolt.Plane)).Normalize();
				V3 v7 = CS_0024_003C_003E8__locals101.tbsJYEK0UY7(PartPlaneHelper.hgkTZzDFgQu(bolt.Plane)).Normalize();
				V3 v8 = CS_0024_003C_003E8__locals101.tbsJYEK0UY7(PartPlaneHelper.bT8TZpUt0cK(bolt.Plane)).Normalize();
				V3 v9 = v3_ + v6 * num27 + v7 * num28 + v8 * bolt.Depth;
				double num32 = 28.0;
				double num33 = ((!bolt.IsAnchorBolt) ? (num32 * 0.5 + num22 * 0.7) : Math.Max(220.0, bolt.AnchorEmbedLength));
				double num34 = ((!bolt.IsAnchorBolt) ? (num32 * 0.5 + num22 * 1.35) : (num32 * 0.5 + num22 * 2.1));
				V3 v3_4 = v9 - v8 * num33;
				V3 v3_5 = v9 + v8 * num34;
				string mark = ((!bolt.IsAnchorBolt) ? "BL-" : "AB-") + num31 + "M" + (int)Math.Round(num22);
				AOyMQGxaPNv(htSteelModel_0, CS_0024_003C_003E8__locals101.N9dJYoKeqD0, new HtPart
				{
					Id = text + "BL" + num21,
					Kind = HtPartKind.BoltGroup,
					Role = "BoltGroup",
					Mark = mark,
					AssemblyId = assemblyId,
					SourceId = "USER-CONN",
					Start = r34MQhyN2KH(v3_4),
					End = r34MQhyN2KH(v3_5),
					LocalU = r34MQhyN2KH(v6),
					LocalV = r34MQhyN2KH(v7),
					BoltPoints2D = list2,
					Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0} ({2})", num31, num22, text4), text4, double_6, double_7)
				});
				num2++;
			}
		}
		if (num2 == 0)
		{
			double num35 = Math.Max(6.0, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateThicknessMm <= 0.0) ? 20.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateThicknessMm);
			double num36 = ((CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateWidthMm <= 40.0) ? 240.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.EndPlateWidthMm);
			double num37 = Math.Max(12.0, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltDiameterMm <= 0.0) ? 24.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltDiameterMm);
			int int_ = Math.Max(1, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltRows);
			List<HtPoint2> list3 = TuAMQ53f4Mp(Math.Max(1, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltCols), int_, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGaugeMm <= 20.0) ? 120.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGaugeMm, (CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltPitchMm <= 20.0) ? 100.0 : CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltPitchMm);
			int count = list3.Count;
			AOyMQGxaPNv(htSteelModel_0, CS_0024_003C_003E8__locals101.N9dJYoKeqD0, new HtPart
			{
				Id = text + "PL1",
				Kind = HtPartKind.Plate,
				Role = "Plate",
				Mark = text2 + "-PL",
				AssemblyId = assemblyId,
				SourceId = "USER-CONN",
				Start = r34MQhyN2KH(v3_ - CS_0024_003C_003E8__locals101.JrbJYFlVELg * (num * 0.55)),
				End = r34MQhyN2KH(v3_ + CS_0024_003C_003E8__locals101.JrbJYFlVELg * (num * 0.55)),
				LocalU = r34MQhyN2KH(CS_0024_003C_003E8__locals101.Vg4JYAh3y3B),
				LocalV = r34MQhyN2KH(CS_0024_003C_003E8__locals101.BkZJYk9g05J),
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0} ({3})", num35, num36, num * 1.1, text2), "Q355", num36, num35)
			});
			AOyMQGxaPNv(htSteelModel_0, CS_0024_003C_003E8__locals101.N9dJYoKeqD0, new HtPart
			{
				Id = text + "BL1",
				Kind = HtPartKind.BoltGroup,
				Role = "BoltGroup",
				Mark = string.Format(CultureInfo.InvariantCulture, "BL-{0}M{1:0}", count, num37),
				AssemblyId = assemblyId,
				SourceId = "USER-CONN",
				Start = r34MQhyN2KH(v3_ - CS_0024_003C_003E8__locals101.BkZJYk9g05J * 48.0),
				End = r34MQhyN2KH(v3_ + CS_0024_003C_003E8__locals101.BkZJYk9g05J * 48.0),
				LocalU = r34MQhyN2KH(CS_0024_003C_003E8__locals101.Vg4JYAh3y3B),
				LocalV = r34MQhyN2KH(CS_0024_003C_003E8__locals101.JrbJYFlVELg),
				BoltPoints2D = list3,
				Section = xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "{0}-M{1:0}x90 ({2})", count, num37, CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGrade), CS_0024_003C_003E8__locals101.N9dJYoKeqD0.BoltGrade, 160.0, num * 0.72)
			});
			num2 = 2;
		}
		return num2;
	}

	private static void a9EM6N8JMbG(HtPart? htPart_0, HtPart? htPart_1, ConnectionModel? connectionModel_0, HtPoint3 rawOrigin, double double_0, double double_1, out V3 v3_0, out V3 v3_1, out V3 v3_2, out V3 v3_3)
	{
		v3_0 = nbgMQwZOi59(rawOrigin);
		v3_1 = new V3((double_1 < 0.0) ? (-1.0) : 1.0, 0.0, 0.0);
		v3_2 = new V3(0.0, (double_1 < 0.0) ? (-1.0) : 1.0, 0.0);
		v3_3 = V3.UnitZ;
		if (htPart_0 == null)
		{
			return;
		}
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		bool flag = htPart_0.Start.DistanceTo(rawOrigin) <= htPart_0.End.DistanceTo(rawOrigin);
		double double_2 = (flag ? (htPart_0.Section?.DepthStart ?? double_0) : (htPart_0.Section?.DepthEnd ?? double_0));
		HtPoint3 htPoint3_ = (flag ? htPart_0.Start : htPart_0.End);
		HtPoint3 htPoint3_2 = (flag ? htPart_0.End : htPart_0.Start);
		v3_0 = nbgMQwZOi59(htPoint3_) + partAxisFrame.Depth * bsqMQQj5inS(htPart_0.Anchor, double_2);
		if (htPart_0.Kind == HtPartKind.Column || !(Math.Abs(partAxisFrame.Axis.Z) < 0.85))
		{
			v3_3 = V3.UnitZ;
			V3 v = new V3(partAxisFrame.Depth.X, partAxisFrame.Depth.Y, 0.0);
			v = ((!(v.Length >= 0.0001)) ? V3.UnitX : v.Normalize());
			V3 v2 = new V3(partAxisFrame.Width.X, partAxisFrame.Width.Y, 0.0);
			v2 = ((!(v2.Length >= 0.0001)) ? V3.UnitY : v2.Normalize());
			if (htPart_1 == null)
			{
				v3_1 = ((v.X * double_1 < 0.0) ? (-v) : v);
			}
			else
			{
				HtPoint3 htPoint = ((htPart_1.Start.DistanceTo(rawOrigin) <= htPart_1.End.DistanceTo(rawOrigin)) ? htPart_1.End : htPart_1.Start);
				V3 v3 = new V3(htPoint.X - v3_0.X, htPoint.Y - v3_0.Y, 0.0);
				if (v3.Length <= 10.0)
				{
					v3_1 = ((v.X * double_1 < 0.0) ? (-v) : v);
				}
				else
				{
					V3 a = v3.Normalize();
					if (Math.Abs(V3.Dot(a, v)) < Math.Abs(V3.Dot(a, v2)))
					{
						v3_1 = ((V3.Dot(a, v2) < 0.0) ? (-v2) : v2);
					}
					else
					{
						v3_1 = ((V3.Dot(a, v) < 0.0) ? (-v) : v);
					}
				}
			}
			v3_2 = V3.Cross(v3_3, v3_1).Normalize();
			return;
		}
		V3 v4 = (nbgMQwZOi59(htPoint3_2) - nbgMQwZOi59(htPoint3_)).Normalize();
		if (!(v4.Length >= 0.0001))
		{
			v4 = partAxisFrame.Axis;
		}
		double num = 1.0;
		if (connectionModel_0 != null && connectionModel_0.Members.Count > 0)
		{
			MemberPart memberPart = connectionModel_0.Members[0];
			num = 0.5 * (memberPart.StartX + memberPart.EndX);
		}
		v3_1 = ((num >= -10.0) ? v4 : (-v4));
		v3_3 = partAxisFrame.Depth.Normalize();
		if (v3_3.Z < 0.0)
		{
			v3_3 = -v3_3;
		}
		v3_2 = V3.Cross(v3_3, v3_1);
		if (v3_2.Length >= 0.0001)
		{
			v3_2 = v3_2.Normalize();
		}
		else
		{
			v3_2 = V3.UnitY;
		}
		v3_3 = V3.Cross(v3_1, v3_2).Normalize();
	}

	private static bool XjXM6cPU9G5(HtPart htPart_0, HtPart htPart_1, out HtPoint3 htPoint3_0, out double double_0)
	{
		htPoint3_0 = new HtPoint3();
		double_0 = 500.0;
		HtPoint3[] array = new HtPoint3[2] { htPart_0.Start, htPart_0.End };
		HtPoint3[] array2 = new HtPoint3[2] { htPart_1.Start, htPart_1.End };
		double num = 1500.0;
		bool result = false;
		HtPoint3[] array3 = array;
		foreach (HtPoint3 htPoint in array3)
		{
			HtPoint3[] array4 = array2;
			foreach (HtPoint3 htPoint2 in array4)
			{
				double num2 = htPoint.DistanceTo(htPoint2);
				if (!(num2 >= num))
				{
					num = num2;
					htPoint3_0 = new HtPoint3((htPoint.X + htPoint2.X) * 0.5, (htPoint.Y + htPoint2.Y) * 0.5, (htPoint.Z + htPoint2.Z) * 0.5);
					double_0 = Math.Max(htPart_0.Section?.DepthStart ?? 450.0, htPart_1.Section?.DepthStart ?? 450.0);
					result = true;
				}
			}
		}
		return result;
	}

	private static void PXTM6Topa5t(HtSteelModel htSteelModel_0, string string_2)
	{
		HashSet<string> OKtJYzM6et2 = new HashSet<string>(from p in htSteelModel_0.Parts
			where p.Id.StartsWith(string_2, StringComparison.Ordinal)
			select p.Id, StringComparer.Ordinal);
		if (OKtJYzM6et2.Count == 0)
		{
			return;
		}
		htSteelModel_0.Parts.RemoveAll((HtPart p) => OKtJYzM6et2.Contains(p.Id));
		foreach (HtAssembly assembly in htSteelModel_0.Assemblies)
		{
			assembly.PartIds.RemoveAll((string id) => OKtJYzM6et2.Contains(id));
		}
	}

	public static int PBRM63s4hke(HtSteelModel htSteelModel_0)
	{
		if (htSteelModel_0 != null)
		{
			foreach (HtPart part in htSteelModel_0.Parts)
			{
				part.Holes = null;
			}
			HashSet<string> MP9JdHVeRjM = new HashSet<string>(from p in htSteelModel_0.Parts
				where p.Kind == HtPartKind.Plate || p.Kind == HtPartKind.BoltGroup
				select p.Id, StringComparer.Ordinal);
			htSteelModel_0.Components.Clear();
			if (MP9JdHVeRjM.Count != 0)
			{
				htSteelModel_0.Parts.RemoveAll((HtPart p) => MP9JdHVeRjM.Contains(p.Id));
				foreach (HtAssembly assembly in htSteelModel_0.Assemblies)
				{
					assembly.PartIds.RemoveAll((string id) => MP9JdHVeRjM.Contains(id));
				}
				htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
				return MP9JdHVeRjM.Count;
			}
			return 0;
		}
		return 0;
	}

	private static void YttM6ZD49yl(HtSteelModel htSteelModel_0, string string_2)
	{
		HashSet<string> CU6JdliFVaN = new HashSet<string>(from p in htSteelModel_0.Parts
			where string.Equals(p.SourceId, string_2, StringComparison.Ordinal)
			select p.Id, StringComparer.Ordinal);
		if (CU6JdliFVaN.Count == 0)
		{
			return;
		}
		htSteelModel_0.Parts.RemoveAll((HtPart p) => CU6JdliFVaN.Contains(p.Id));
		foreach (HtAssembly assembly in htSteelModel_0.Assemblies)
		{
			assembly.PartIds.RemoveAll((string id) => CU6JdliFVaN.Contains(id));
		}
	}

	private static void HZaM6Pooipp(HtSteelModel htSteelModel_0, HtPart htPart_0)
	{
		if (htPart_0.Kind != HtPartKind.BoltGroup)
		{
			htSteelModel_0.Parts.Add(htPart_0);
			HtAssembly htAssembly = htSteelModel_0.Assemblies.FirstOrDefault((HtAssembly a) => string.Equals(a.Id, htPart_0.AssemblyId, StringComparison.Ordinal));
			if (htAssembly != null && !htAssembly.PartIds.Contains(htPart_0.Id))
			{
				htAssembly.PartIds.Add(htPart_0.Id);
			}
		}
		else
		{
			htPart_0.AssemblyId = "SITE:BOLTS";
			htSteelModel_0.Parts.Add(htPart_0);
		}
	}

	private static HtPart? N2yM6RSY5n9(List<HtPart> list_0, HtPoint3 htPoint3_0, out bool bool_0)
	{
		bool_0 = true;
		HtPart result = null;
		double num = 1800.0;
		foreach (HtPart item in list_0)
		{
			double num2 = item.Start.DistanceTo(htPoint3_0);
			if (!(num2 >= num))
			{
				num = num2;
				result = item;
				bool_0 = true;
			}
			double num3 = item.End.DistanceTo(htPoint3_0);
			if (num3 < num)
			{
				num = num3;
				result = item;
				bool_0 = false;
			}
		}
		return result;
	}

	static SteelModelConnectionGenerator()
	{
		txNM6QtqtaF = string.Empty;
		s47M66eVfAU = new string[6] { "Column", "Rafter", "GableColumn", "TieStrut", "LeanToColumn", "LeanToRafter" };
	}

	[CompilerGenerated]
	internal static double LXLM6wcwKdQ(HtPoint2 htPoint2_0, HtPoint2 htPoint2_1, HtPoint2 htPoint2_2)
	{
		return (htPoint2_1.X - htPoint2_0.X) * (htPoint2_2.Y - htPoint2_0.Y) - (htPoint2_1.Y - htPoint2_0.Y) * (htPoint2_2.X - htPoint2_0.X);
	}

	internal static bool lP2tevQ5tdbdgYN4inPY()
	{
		return eNqL5lQ5pDtHEOcNyPaJ == null;
	}
}
