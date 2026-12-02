using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class PartEditOperations
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public HashSet<string> RsEJkpf0KLW;

		public HashSet<string> yROJktZZLnU;

		public HashSet<string> HsCJkzWkBxW;

		public bool FiFJAVbDeUM;

		public double kNQJAnbdsWv;

		internal static _003C_003Ec__DisplayClass35_0 MRQ0WSfb2nhfDLPdbY5v;

		internal bool W7SJkFHegPF(HtPart p)
		{
			if (!RsEJkpf0KLW.Contains(p.Id))
			{
				return false;
			}
			return !yROJktZZLnU.Contains(p.Id);
		}

		internal bool uyIJkYJScH0(HtConnectionComponent c)
		{
			if (string.IsNullOrEmpty(c.PrimaryPartId) || !HsCJkzWkBxW.Contains(c.PrimaryPartId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(c.SecondaryPartId))
			{
				return true;
			}
			return HsCJkzWkBxW.Contains(c.SecondaryPartId);
		}

		internal HtPoint3 GNqJkdyO3YH(HtPoint3 pt)
		{
			if (FiFJAVbDeUM)
			{
				return new HtPoint3(Math.Round(2.0 * kNQJAnbdsWv - pt.X, 2), pt.Y, pt.Z);
			}
			return new HtPoint3(pt.X, Math.Round(2.0 * kNQJAnbdsWv - pt.Y, 2), pt.Z);
		}

		internal static bool xu80ACfbfba3WZFLCYCb()
		{
			return MRQ0WSfb2nhfDLPdbY5v == null;
		}
	}

	internal static object QPy2LlQ58p9EkuCYP3SO;

	public static int Move(HtSteelModel model, IEnumerable<string> partIds, double dx, double dy, double dz)
	{
		int num = 0;
		foreach (HtPart item in Find(model, partIds))
		{
			GysMhquJKoV(model, item);
			item.Start = Offset(item.Start, dx, dy, dz);
			item.End = Offset(item.End, dx, dy, dz);
			num++;
		}
		OD8MhKCKpCg(model);
		return num;
	}

	public static List<string> Copy(HtSteelModel model, IEnumerable<string> partIds, double dx, double dy, double dz, int copies)
	{
		if (copies < 1)
		{
			copies = 1;
		}
		HashSet<string> hashSet = new HashSet<string>(partIds ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
		if (hashSet.Count != 0)
		{
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
			foreach (HtConnectionComponent component in model.Components)
			{
				foreach (string partId in component.PartIds)
				{
					hashSet2.Add(partId);
				}
			}
			HashSet<string> rLjJkwScGwC = new HashSet<string>(StringComparer.Ordinal);
			foreach (string item in hashSet)
			{
				if (!hashSet2.Contains(item))
				{
					rLjJkwScGwC.Add(item);
				}
			}
			List<HtPart> list = ((rLjJkwScGwC.Count <= 0) ? Find(model, hashSet).ToList() : model.Parts.Where((HtPart p) => rLjJkwScGwC.Contains(p.Id)).ToList());
			List<HtConnectionComponent> list2 = new List<HtConnectionComponent>();
			if (rLjJkwScGwC.Count > 0)
			{
				foreach (HtConnectionComponent component2 in model.Components)
				{
					if ((!string.IsNullOrEmpty(component2.PrimaryPartId) && rLjJkwScGwC.Contains(component2.PrimaryPartId)) & (string.IsNullOrEmpty(component2.SecondaryPartId) || rLjJkwScGwC.Contains(component2.SecondaryPartId)))
					{
						list2.Add(component2);
					}
				}
			}
			List<HtPart> list3 = model.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column).ToList();
			double num;
			if (list3.Count > 0)
			{
				num = list3.Average((HtPart c) => c.Start.X);
			}
			else
			{
				num = ((model.Parts.Count <= 0) ? 16500.0 : model.Parts.Average((HtPart p) => (p.Start.X + p.End.X) * 0.5));
			}
			List<string> list4 = new List<string>();
			for (int num2 = 1; num2 <= copies; num2++)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
				foreach (HtPart item2 in list)
				{
					HtPart htPart = ywLMhgfBRxG(item2);
					HtPart htPart2 = htPart;
					string string_;
					if (item2.Kind == HtPartKind.Column)
					{
						string_ = "U:COL";
					}
					else
					{
						string_ = ((item2.Kind != HtPartKind.Plate) ? "U:BM" : "U:PL");
					}
					htPart2.Id = mGPMhaUtvCx(string_);
					htPart.SourceId = string.Empty;
					htPart.AssemblyId = "A:" + htPart.Id;
					htPart.Holes = null;
					htPart.Start = Offset(item2.Start, dx * (double)num2, dy * (double)num2, dz * (double)num2);
					htPart.End = Offset(item2.End, dx * (double)num2, dy * (double)num2, dz * (double)num2);
					model.Parts.Add(htPart);
					model.Assemblies.Add(new HtAssembly
					{
						Id = htPart.AssemblyId,
						Mark = htPart.Mark,
						MainPartId = htPart.Id,
						PartIds = new List<string> { htPart.Id }
					});
					dictionary[item2.Id] = htPart.Id;
					list4.Add(htPart.Id);
				}
				foreach (HtConnectionComponent item3 in list2)
				{
					if (!dictionary.TryGetValue(item3.PrimaryPartId, out var value) || string.IsNullOrEmpty(value))
					{
						continue;
					}
					string secondaryPartId = string.Empty;
					if (!string.IsNullOrEmpty(item3.SecondaryPartId))
					{
						if (!dictionary.TryGetValue(item3.SecondaryPartId, out var value2) || string.IsNullOrEmpty(value2))
						{
							continue;
						}
						secondaryPartId = value2;
					}
					HtConnectionComponent htConnectionComponent = LPoMhUqhRGq(item3);
					htConnectionComponent.Id = "COMP:COPY:" + Guid.NewGuid().ToString("N").Substring(0, 10);
					htConnectionComponent.PrimaryPartId = value;
					htConnectionComponent.SecondaryPartId = secondaryPartId;
					htConnectionComponent.Origin = Offset(item3.Origin, dx * (double)num2, dy * (double)num2, dz * (double)num2);
					htConnectionComponent.PartIds = new List<string>();
					model.Components.Add(htConnectionComponent);
					SteelModelConnectionGenerator.h6oMQPyig3h(model, htConnectionComponent, num + dx * (double)num2);
					list4.AddRange(htConnectionComponent.PartIds);
				}
			}
			OD8MhKCKpCg(model);
			return list4;
		}
		return new List<string>();
	}

	private static HtConnectionComponent LPoMhUqhRGq(object object_1)
	{
		return JsonConvert.DeserializeObject<HtConnectionComponent>(JsonConvert.SerializeObject(object_1)) ?? new HtConnectionComponent();
	}

	public static int Delete(HtSteelModel model, IEnumerable<string> partIds)
	{
		HashSet<string> fQ3JAQOMTK4 = new HashSet<string>(partIds, StringComparer.Ordinal);
		foreach (HtPart item in model.Parts.Where((HtPart p) => fQ3JAQOMTK4.Contains(p.Id)).ToList())
		{
			GysMhquJKoV(model, item);
		}
		int result = model.Parts.RemoveAll((HtPart p) => fQ3JAQOMTK4.Contains(p.Id));
		foreach (HtAssembly assembly in model.Assemblies)
		{
			assembly.PartIds.RemoveAll(fQ3JAQOMTK4.Contains);
		}
		model.Assemblies.RemoveAll((HtAssembly a) => fQ3JAQOMTK4.Contains(a.MainPartId) || a.PartIds.Count == 0);
		OD8MhKCKpCg(model);
		return result;
	}

	public static int Extend(HtSteelModel model, IEnumerable<string> partIds, double dStartMm, double dEndMm)
	{
		int num = 0;
		foreach (HtPart item in Find(model, partIds))
		{
			if (M9SMhexQLg7(item, out var double_, out var double_2, out var double_3, out var double_4))
			{
				if (!(double_4 + dStartMm + dEndMm >= 50.0))
				{
					throw new InvalidOperationException("Chiều dài thanh sau khi kéo/thu phải >= 50 mm (" + item.Mark + ").");
				}
				GysMhquJKoV(model, item);
				item.Start = new HtPoint3(item.Start.X - double_ * dStartMm, item.Start.Y - double_2 * dStartMm, item.Start.Z - double_3 * dStartMm);
				item.End = new HtPoint3(item.End.X + double_ * dEndMm, item.End.Y + double_2 * dEndMm, item.End.Z + double_3 * dEndMm);
				num++;
			}
		}
		if (num > 0)
		{
			OD8MhKCKpCg(model);
		}
		return num;
	}

	public static int uTSMhL3YQtX(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0, HtPoint3 htPoint3_0)
	{
		int num = 0;
		foreach (HtPart item in Find(htSteelModel_0, ienumerable_0))
		{
			if (!M9SMhexQLg7(item, out var double_, out var double_2, out var double_3, out var double_4))
			{
				continue;
			}
			double num2 = (htPoint3_0.X - item.Start.X) * double_ + (htPoint3_0.Y - item.Start.Y) * double_2 + (htPoint3_0.Z - item.Start.Z) * double_3;
			if (!(Math.Abs(num2) <= Math.Abs(num2 - double_4)))
			{
				if (!(num2 >= 50.0))
				{
					throw new InvalidOperationException("Chiều dài thanh còn lại phải >= 50 mm (" + item.Mark + ").");
				}
				GysMhquJKoV(htSteelModel_0, item);
				item.End = new HtPoint3(item.Start.X + double_ * num2, item.Start.Y + double_2 * num2, item.Start.Z + double_3 * num2);
			}
			else
			{
				if (!(double_4 - num2 >= 50.0))
				{
					throw new InvalidOperationException("Chiều dài thanh còn lại phải >= 50 mm (" + item.Mark + ").");
				}
				GysMhquJKoV(htSteelModel_0, item);
				item.Start = new HtPoint3(item.Start.X + double_ * num2, item.Start.Y + double_2 * num2, item.Start.Z + double_3 * num2);
			}
			num++;
		}
		if (num > 0)
		{
			OD8MhKCKpCg(htSteelModel_0);
		}
		return num;
	}

	public static List<string> SgVMhCDeVpl(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0, double double_0)
	{
		if (!(double_0 > 0.02) || !(double_0 < 0.98))
		{
			throw new ArgumentOutOfRangeException("ratio", "Tỷ lệ cắt phải nằm trong khoảng (0.02, 0.98).");
		}
		List<HtPart> list = Find(htSteelModel_0, ienumerable_0).ToList();
		List<string> list2 = new List<string>();
		foreach (HtPart item in list)
		{
			if (item.LengthMm * Math.Min(double_0, 1.0 - double_0) >= 50.0)
			{
				list2.Add(kFYMhis0iM3(htSteelModel_0, item, double_0));
				continue;
			}
			throw new InvalidOperationException("Đoạn sau khi cắt phải >= 50 mm (" + item.Mark + ").");
		}
		if (list2.Count > 0)
		{
			OD8MhKCKpCg(htSteelModel_0);
		}
		return list2;
	}

	public static List<string> SplitAtPoint(HtSteelModel model, IEnumerable<string> partIds, HtPoint3 splitPoint)
	{
		List<HtPart> list = Find(model, partIds).ToList();
		List<string> list2 = new List<string>();
		foreach (HtPart item in list)
		{
			if (M9SMhexQLg7(item, out var double_, out var double_2, out var double_3, out var double_4))
			{
				double num = (splitPoint.X - item.Start.X) * double_ + (splitPoint.Y - item.Start.Y) * double_2 + (splitPoint.Z - item.Start.Z) * double_3;
				if (!(num < 50.0) && !(double_4 - num < 50.0))
				{
					double double_5 = num / double_4;
					list2.Add(kFYMhis0iM3(model, item, double_5));
				}
			}
		}
		if (list2.Count == 0)
		{
			throw new InvalidOperationException("Điểm cắt nằm ngoài phạm vi thanh (cần cách hai đầu >= 50 mm).");
		}
		OD8MhKCKpCg(model);
		return list2;
	}

	private static string kFYMhis0iM3(HtSteelModel htSteelModel_0, HtPart htPart_0, double double_0)
	{
		GysMhquJKoV(htSteelModel_0, htPart_0);
		HtPoint3 htPoint = new HtPoint3(B3KMhls7MBY(htPart_0.Start.X, htPart_0.End.X, double_0), B3KMhls7MBY(htPart_0.Start.Y, htPart_0.End.Y, double_0), B3KMhls7MBY(htPart_0.Start.Z, htPart_0.End.Z, double_0));
		HtPart htPart = ywLMhgfBRxG(htPart_0);
		htPart.Id = mGPMhaUtvCx("U");
		htPart.SourceId = string.Empty;
		htPart.AssemblyId = "A:" + htPart.Id;
		htPart.Start = new HtPoint3(htPoint.X, htPoint.Y, htPoint.Z);
		htPart.End = new HtPoint3(htPart_0.End.X, htPart_0.End.Y, htPart_0.End.Z);
		htPart_0.End = htPoint;
		if (htPart_0.Section != null && htPart.Section != null)
		{
			double num = Math.Round(B3KMhls7MBY(htPart_0.Section.DepthStart, htPart_0.Section.DepthEnd, double_0), 2);
			double num2 = Math.Round(B3KMhls7MBY(htPart_0.Section.TopFlangeWidthStart, htPart_0.Section.TopFlangeWidthEnd, double_0), 2);
			double num3 = Math.Round(B3KMhls7MBY(htPart_0.Section.BottomFlangeWidthStart, htPart_0.Section.BottomFlangeWidthEnd, double_0), 2);
			htPart_0.Section.DepthEnd = num;
			htPart_0.Section.TopFlangeWidthEnd = num2;
			htPart_0.Section.BottomFlangeWidthEnd = num3;
			htPart_0.Section.Name = ProfileName(htPart_0.Section);
			htPart.Section.DepthStart = num;
			htPart.Section.TopFlangeWidthStart = num2;
			htPart.Section.BottomFlangeWidthStart = num3;
			htPart.Section.Name = ProfileName(htPart.Section);
		}
		htSteelModel_0.Parts.Add(htPart);
		htSteelModel_0.Assemblies.Add(new HtAssembly
		{
			Id = htPart.AssemblyId,
			Mark = htPart.Mark,
			MainPartId = htPart.Id,
			PartIds = new List<string> { htPart.Id }
		});
		return htPart.Id;
	}

	private static bool M9SMhexQLg7(HtPart htPart_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double num = htPart_0.End.X - htPart_0.Start.X;
		double num2 = htPart_0.End.Y - htPart_0.Start.Y;
		double num3 = htPart_0.End.Z - htPart_0.Start.Z;
		double_3 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (double_3 >= 0.001)
		{
			double_0 = num / double_3;
			double_1 = num2 / double_3;
			double_2 = num3 / double_3;
			return true;
		}
		double num4 = 0.0;
		double_2 = 0.0;
		double num5 = num4;
		num4 = 0.0;
		double_1 = num5;
		double_0 = num4;
		return false;
	}

	private static double B3KMhls7MBY(double double_0, double double_1, double double_2)
	{
		return double_0 + (double_1 - double_0) * double_2;
	}

	public static int GwtMhMUTpkr(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0, PartEditRequest partEditRequest_0)
	{
		if (partEditRequest_0 == null || partEditRequest_0.IsEmpty)
		{
			return 0;
		}
		int num = 0;
		foreach (HtPart item in Find(htSteelModel_0, ienumerable_0))
		{
			GysMhquJKoV(htSteelModel_0, item);
			if (!string.IsNullOrWhiteSpace(partEditRequest_0.Role))
			{
				item.Role = partEditRequest_0.Role.Trim();
				if (string.Equals(item.Role, "Column", StringComparison.OrdinalIgnoreCase) || string.Equals(item.Role, "GableColumn", StringComparison.OrdinalIgnoreCase) || string.Equals(item.Role, "MezzanineColumn", StringComparison.OrdinalIgnoreCase))
				{
					item.Kind = HtPartKind.Column;
				}
				else if (item.Kind != HtPartKind.Plate && item.Kind != HtPartKind.BoltGroup)
				{
					item.Kind = HtPartKind.Beam;
				}
			}
			if (partEditRequest_0.Mark != null)
			{
				item.Mark = partEditRequest_0.Mark.Trim();
			}
			if (partEditRequest_0.RotationDegrees.HasValue)
			{
				item.RotationDegrees = partEditRequest_0.RotationDegrees.Value;
			}
			if (partEditRequest_0.Anchor.HasValue)
			{
				item.Anchor = partEditRequest_0.Anchor.Value;
			}
			if (partEditRequest_0.StartX.HasValue || partEditRequest_0.StartY.HasValue || partEditRequest_0.StartZ.HasValue || partEditRequest_0.EndX.HasValue || partEditRequest_0.EndY.HasValue || partEditRequest_0.EndZ.HasValue)
			{
				HtPoint3 htPoint = new HtPoint3(partEditRequest_0.StartX ?? item.Start.X, partEditRequest_0.StartY ?? item.Start.Y, partEditRequest_0.StartZ ?? item.Start.Z);
				HtPoint3 htPoint2 = new HtPoint3(partEditRequest_0.EndX ?? item.End.X, partEditRequest_0.EndY ?? item.End.Y, partEditRequest_0.EndZ ?? item.End.Z);
				if (!(htPoint.DistanceTo(htPoint2) >= 20.0))
				{
					throw new InvalidOperationException("Khoảng cách giữa Điểm đầu và Điểm cuối phải >= 20 mm (" + item.Mark + ").");
				}
				item.Start = htPoint;
				item.End = htPoint2;
			}
			if (item.Section != null)
			{
				HtISection section = item.Section;
				if (partEditRequest_0.Material != null)
				{
					section.Material = partEditRequest_0.Material.Trim();
				}
				if (partEditRequest_0.DepthStart.HasValue)
				{
					section.DepthStart = S6SMhEFFQRF(partEditRequest_0.DepthStart.Value, "H đầu");
				}
				if (partEditRequest_0.DepthEnd.HasValue)
				{
					section.DepthEnd = S6SMhEFFQRF(partEditRequest_0.DepthEnd.Value, "H cuối");
				}
				if (partEditRequest_0.FlangeWidth.HasValue)
				{
					double num2 = S6SMhEFFQRF(partEditRequest_0.FlangeWidth.Value, "B cánh");
					double num3 = (section.BottomFlangeWidthEnd = num2);
					double num5 = (section.BottomFlangeWidthStart = num3);
					double topFlangeWidthStart = (section.TopFlangeWidthEnd = num5);
					section.TopFlangeWidthStart = topFlangeWidthStart;
				}
				if (partEditRequest_0.WebThickness.HasValue)
				{
					section.WebThickness = S6SMhEFFQRF(partEditRequest_0.WebThickness.Value, "tw");
				}
				if (partEditRequest_0.FlangeThickness.HasValue)
				{
					double topFlangeWidthStart = (section.BottomFlangeThickness = S6SMhEFFQRF(partEditRequest_0.FlangeThickness.Value, "tf"));
					section.TopFlangeThickness = topFlangeWidthStart;
				}
				section.Name = partEditRequest_0.ProfileName ?? ProfileName(section);
				if (section.TopFlangeThickness + section.BottomFlangeThickness >= Math.Min(section.DepthStart, section.DepthEnd))
				{
					throw new InvalidOperationException("Tổng chiều dày cánh phải nhỏ hơn chiều cao tiết diện (" + item.Mark + ").");
				}
			}
			num++;
		}
		OD8MhKCKpCg(htSteelModel_0);
		return num;
	}

	public static string ProfileName(HtISection s)
	{
		string text = (s.Name ?? string.Empty).Trim();
		string text2 = text.ToUpperInvariant();
		if (text2.StartsWith("TG-D", StringComparison.Ordinal) || text2.StartsWith("D", StringComparison.Ordinal))
		{
			return "TG-D" + N(Math.Min(s.DepthStart, s.TopFlangeWidthStart));
		}
		if (!text2.Contains("-C") || text2.StartsWith("CT-", StringComparison.Ordinal) || text2.StartsWith("CSL-", StringComparison.Ordinal) || text2.StartsWith("CMP-", StringComparison.Ordinal))
		{
			if (text2.Contains("-Z") || text2.StartsWith("Z", StringComparison.Ordinal))
			{
				return "XG-Z" + N(s.DepthStart) + "x" + N(s.TopFlangeWidthStart) + "x20x" + N(s.WebThickness);
			}
			if (text2.Contains("-L") || text2.StartsWith("L", StringComparison.Ordinal))
			{
				string text3;
				if (text2.StartsWith("GC-", StringComparison.Ordinal))
				{
					text3 = "GC-L";
				}
				else
				{
					text3 = ((!text2.StartsWith("GM-", StringComparison.Ordinal)) ? "L" : "GM-L");
				}
				return text3 + N(s.DepthStart) + "x" + N(s.TopFlangeWidthStart) + "x" + N(s.WebThickness);
			}
			string text4 = "I-";
			int num = text.IndexOf("-I-", StringComparison.OrdinalIgnoreCase);
			if (num <= 0)
			{
				if (!text2.StartsWith("CDH-H", StringComparison.Ordinal))
				{
					if (text2.StartsWith("TC-H", StringComparison.Ordinal))
					{
						text4 = "TC-H";
					}
				}
				else
				{
					text4 = "CDH-H";
				}
			}
			else
			{
				text4 = text.Substring(0, num + 3);
			}
			string text5 = ((Math.Abs(s.DepthStart - s.DepthEnd) >= 0.5) ? ("(" + N(s.DepthStart) + "-" + N(s.DepthEnd) + ")") : N(s.DepthStart));
			return text4 + text5 + "x" + N(s.TopFlangeWidthStart) + "x" + N(s.WebThickness) + "x" + N(s.TopFlangeThickness);
		}
		return "XG-C" + N(s.DepthStart) + "x" + N(s.TopFlangeWidthStart) + "x20x" + N(s.WebThickness);
	}

	public static string gPrMh9hwo4P(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, double double_0, HtISection? section = null, string string_0 = "C-U")
	{
		double num = Math.Max(500.0, double_0);
		HtPart htPart = new HtPart
		{
			Id = mGPMhaUtvCx("U:COL"),
			Kind = HtPartKind.Column,
			Role = "Column",
			Mark = (string.IsNullOrWhiteSpace(string_0) ? "C-U" : string_0.Trim()),
			SourceId = string.Empty,
			Start = new HtPoint3(htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z),
			End = new HtPoint3(htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z + num),
			Anchor = HtSectionAnchor.Center,
			RotationDegrees = 0.0,
			Section = (section ?? new HtISection
			{
				Name = "I-400x200x8x12",
				Material = "Q355",
				DepthStart = 400.0,
				DepthEnd = 400.0,
				TopFlangeWidthStart = 200.0,
				TopFlangeWidthEnd = 200.0,
				BottomFlangeWidthStart = 200.0,
				BottomFlangeWidthEnd = 200.0,
				WebThickness = 8.0,
				TopFlangeThickness = 12.0,
				BottomFlangeThickness = 12.0
			})
		};
		htPart.AssemblyId = "A:" + htPart.Id;
		htSteelModel_0.Parts.Add(htPart);
		htSteelModel_0.Assemblies.Add(new HtAssembly
		{
			Id = htPart.AssemblyId,
			Mark = htPart.Mark,
			MainPartId = htPart.Id,
			PartIds = new List<string> { htPart.Id }
		});
		OD8MhKCKpCg(htSteelModel_0);
		return htPart.Id;
	}

	public static string LFWMhxapsVR(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtISection? section = null, string string_0 = "Rafter", string string_1 = "B-U")
	{
		if (!(htPoint3_0.DistanceTo(htPoint3_1) >= 50.0))
		{
			throw new InvalidOperationException("Chiều dài dầm/kèo vẽ mới phải >= 50 mm.");
		}
		HtPart htPart = new HtPart
		{
			Id = mGPMhaUtvCx("U:BM"),
			Kind = HtPartKind.Beam,
			Role = (string.IsNullOrWhiteSpace(string_0) ? "Rafter" : string_0.Trim()),
			Mark = (string.IsNullOrWhiteSpace(string_1) ? "B-U" : string_1.Trim()),
			SourceId = string.Empty,
			Start = htPoint3_0,
			End = htPoint3_1,
			Anchor = HtSectionAnchor.TopCenter,
			RotationDegrees = 0.0,
			Section = (section ?? new HtISection
			{
				Name = "I-400x200x8x12",
				Material = "Q355",
				DepthStart = 400.0,
				DepthEnd = 400.0,
				TopFlangeWidthStart = 200.0,
				TopFlangeWidthEnd = 200.0,
				BottomFlangeWidthStart = 200.0,
				BottomFlangeWidthEnd = 200.0,
				WebThickness = 8.0,
				TopFlangeThickness = 12.0,
				BottomFlangeThickness = 12.0
			})
		};
		htPart.AssemblyId = "A:" + htPart.Id;
		htSteelModel_0.Parts.Add(htPart);
		htSteelModel_0.Assemblies.Add(new HtAssembly
		{
			Id = htPart.AssemblyId,
			Mark = htPart.Mark,
			MainPartId = htPart.Id,
			PartIds = new List<string> { htPart.Id }
		});
		OD8MhKCKpCg(htSteelModel_0);
		return htPart.Id;
	}

	public static string mx3Mhmmnjc6(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, double double_0 = 260.0, double double_1 = 16.0, string string_0 = "PL-U")
	{
		if (!(htPoint3_0.DistanceTo(htPoint3_1) >= 20.0))
		{
			htPoint3_1 = new HtPoint3(htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z + 320.0);
		}
		double num = Math.Round(htPoint3_0.DistanceTo(htPoint3_1), 0);
		HtPart htPart = new HtPart
		{
			Id = mGPMhaUtvCx("U:PL"),
			Kind = HtPartKind.Plate,
			Role = "Plate",
			Mark = (string.IsNullOrWhiteSpace(string_0) ? "PL-U" : string_0.Trim()),
			SourceId = string.Empty,
			Start = htPoint3_0,
			End = htPoint3_1,
			Anchor = HtSectionAnchor.Center,
			Section = SteelModelConnectionGenerator.xuPMQl7VQtp(string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", double_1, double_0, num), "Q355", double_0, double_1)
		};
		htPart.AssemblyId = "A:" + htPart.Id;
		htSteelModel_0.Parts.Add(htPart);
		htSteelModel_0.Assemblies.Add(new HtAssembly
		{
			Id = htPart.AssemblyId,
			Mark = htPart.Mark,
			MainPartId = htPart.Id,
			PartIds = new List<string> { htPart.Id }
		});
		OD8MhKCKpCg(htSteelModel_0);
		return htPart.Id;
	}

	public static List<double> Y1RMhjqCh5R(string? spacingText, double double_0 = 33000.0)
	{
		List<double> list = new List<double>();
		string text = (spacingText ?? string.Empty).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(new char[4] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			double num = 0.0;
			bool flag = false;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text2 = array2[i].Trim();
				int num2 = text2.IndexOf('*');
				if (num2 < 0)
				{
					num2 = text2.IndexOf('x');
				}
				if (num2 < 0)
				{
					num2 = text2.IndexOf('X');
				}
				if (num2 <= 0 || num2 >= text2.Length - 1)
				{
					if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						continue;
					}
					if (list.Count != 0)
					{
						if (Math.Abs(result) > 0.5)
						{
							num += result;
							list.Add(Math.Round(num, 1));
						}
					}
					else if (Math.Abs(result) >= 0.5)
					{
						list.Add(0.0);
						num = result;
						list.Add(Math.Round(num, 1));
						flag = true;
					}
					else
					{
						list.Add(0.0);
						num = 0.0;
						flag = true;
					}
					continue;
				}
				string s = text2.Substring(0, num2).Trim();
				string s2 = text2.Substring(num2 + 1).Trim();
				if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && double.TryParse(s2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && result2 > 0 && Math.Abs(result3) > 1.0)
				{
					if (!flag && list.Count == 0)
					{
						list.Add(0.0);
						flag = true;
					}
					int num3 = Math.Min(100, result2);
					for (int j = 0; j < num3; j++)
					{
						num += result3;
						list.Add(Math.Round(num, 1));
					}
				}
			}
			if (list.Count != 0)
			{
				if (list.Count == 1)
				{
					list.Add(list[0] + double_0);
				}
			}
			else
			{
				list.Add(0.0);
				list.Add(double_0);
			}
			return list;
		}
		list.Add(0.0);
		list.Add(double_0);
		return list;
	}

	public static List<double> oSDMhNMXV46(string? elevationText)
	{
		List<double> list = new List<double>();
		string text = (elevationText ?? string.Empty).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(new char[4] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				if (double.TryParse(array[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					double B4ZJkGsmfwc = Math.Round(result, 1);
					if (!list.Any((double existing) => Math.Abs(existing - B4ZJkGsmfwc) < 1.0))
					{
						list.Add(B4ZJkGsmfwc);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(0.0);
			list.Add(8000.0);
		}
		list.Sort();
		return list;
	}

	public static void ucqMhc2K9l6(HtSteelModel model, string? string_0, string? string_1, string? string_2, object? object_1, string? string_3, object? object_2, bool bool_0)
	{
		if (model != null)
		{
			if (bool_0)
			{
				model.Parts.Clear();
				model.Assemblies.Clear();
				model.Components.Clear();
				model.DetachedPartIds.Clear();
			}
			List<double> list = Y1RMhjqCh5R(string_0, 24000.0);
			List<double> list2 = Y1RMhjqCh5R(string_2, 24000.0);
			List<double> list3 = oSDMhNMXV46(string_3);
			string[] array = (string_1 ?? string.Empty).Split(new char[4] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = ((string)(object_1 ?? string.Empty)).Split(new char[4] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array3 = ((string)(object_2 ?? string.Empty)).Split(new char[3] { '|', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			double num = list.Min();
			double num2 = list.Max();
			double num3 = list2.Min();
			double num4 = list2.Max();
			double num5 = 1800.0;
			model.Grids.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				string name = ((i < array.Length && !string.IsNullOrWhiteSpace(array[i])) ? array[i].Trim() : XiYMh3GxTFb(i));
				double x = list[i];
				model.Grids.Add(new HtGridLine
				{
					Name = name,
					Start = new HtPoint3(x, num3 - num5, 0.0),
					End = new HtPoint3(x, num4 + num5, 0.0)
				});
			}
			for (int j = 0; j < list2.Count; j++)
			{
				string name2 = ((j < array2.Length && !string.IsNullOrWhiteSpace(array2[j])) ? array2[j].Trim() : (j + 1).ToString(CultureInfo.InvariantCulture));
				double y = list2[j];
				model.Grids.Add(new HtGridLine
				{
					Name = name2,
					Start = new HtPoint3(num - num5, y, 0.0),
					End = new HtPoint3(num2 + num5, y, 0.0)
				});
			}
			model.Levels.Clear();
			for (int k = 0; k < list3.Count; k++)
			{
				double num6 = list3[k];
				string text = FkFMhTipfc3(num6);
				string title = ((k < array3.Length && !string.IsNullOrWhiteSpace(array3[k])) ? array3[k].Trim() : ("Cao trình " + text));
				model.Levels.Add(new HtLevel
				{
					Name = text,
					Title = title,
					ElevationMm = num6,
					BottomOffsetMm = -600.0,
					TopOffsetMm = 900.0
				});
			}
			OD8MhKCKpCg(model);
		}
	}

	public static string FkFMhTipfc3(double double_0)
	{
		if (Math.Abs(double_0) >= 0.5)
		{
			double num = double_0 / 1000.0;
			return ((num < 0.0) ? "" : "+") + num.ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	private static string XiYMh3GxTFb(int int_0)
	{
		char reference;
		if (int_0 < 26)
		{
			reference = (char)(65 + int_0);
			return reference.ToString();
		}
		int num = int_0 / 26 - 1;
		int num2 = int_0 % 26;
		reference = (char)(65 + num);
		return string.Concat(new ReadOnlySpan<char>(in reference), new ReadOnlySpan<char>((char)(65 + num2)));
	}

	public static void FUIMhZu4ZTW(HtSteelModel htSteelModel_0, out string string_0, out string string_1, out string string_2, out string string_3, out string string_4, out string string_5)
	{
		List<HtGridLine> source = (from g in htSteelModel_0.Grids
			where !(Math.Abs(g.End.X - g.Start.X) >= 1.0) && Math.Abs(g.End.Y - g.Start.Y) > 1.0
			orderby g.Start.X
			select g).ToList();
		List<HtGridLine> source2 = (from g in htSteelModel_0.Grids
			where !(Math.Abs(g.End.Y - g.Start.Y) >= 1.0) && Math.Abs(g.End.X - g.Start.X) > 1.0
			orderby g.Start.Y
			select g).ToList();
		string_0 = ldxMhPnyyKu(source.Select((HtGridLine g) => g.Start.X).ToList());
		string_1 = string.Join(" ", source.Select((HtGridLine g) => g.Name));
		string_2 = ldxMhPnyyKu(source2.Select((HtGridLine g) => g.Start.Y).ToList());
		string_3 = string.Join(" ", source2.Select((HtGridLine g) => g.Name));
		List<HtLevel> list = htSteelModel_0.Levels.OrderBy((HtLevel l) => l.ElevationMm).ToList();
		if (list.Count <= 0)
		{
			string_4 = "0 8000 9650";
			string_5 = "Mặt móng | Đỉnh cột | Đỉnh mái";
			return;
		}
		string_4 = string.Join(" ", list.Select((HtLevel l) => Math.Round(l.ElevationMm, 0).ToString("0", CultureInfo.InvariantCulture)));
		string_5 = string.Join(" | ", list.Select((HtLevel l) => string.IsNullOrWhiteSpace(l.Title) ? l.Name : l.Title));
	}

	private static string ldxMhPnyyKu(List<double> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "0 24000";
		}
		List<string> list = new List<string> { Math.Round(list_0[0], 0).ToString("0", CultureInfo.InvariantCulture) };
		int j;
		for (int i = 1; i < list_0.Count; i += j)
		{
			double num = Math.Round(list_0[i] - list_0[i - 1], 0);
			for (j = 1; i + j < list_0.Count && Math.Abs(Math.Round(list_0[i + j] - list_0[i + j - 1], 0) - num) <= 1.0; j++)
			{
			}
			if (j < 2)
			{
				list.Add(num.ToString("0", CultureInfo.InvariantCulture));
			}
			else
			{
				list.Add(j.ToString(CultureInfo.InvariantCulture) + "*" + num.ToString("0", CultureInfo.InvariantCulture));
			}
		}
		return string.Join(" ", list);
	}

	public static double E4FMhR5g3gR(HtSteelModel htSteelModel_0)
	{
		if (htSteelModel_0 == null)
		{
			return 16500.0;
		}
		List<double> list = Aw6Mhu6NJ4C(htSteelModel_0);
		if (list.Count >= 2)
		{
			return 0.5 * (list[0] + list[list.Count - 1]);
		}
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column).ToList();
		if (list2.Count < 2)
		{
			return 16500.0;
		}
		return 0.5 * (list2.Min((HtPart c) => c.Start.X) + list2.Max((HtPart c) => c.Start.X));
	}

	public static void b9DMhJ2cyg8(HtSteelModel htSteelModel_0, double double_0, string string_0, ref double double_1, ref HtSectionAnchor htSectionAnchor_0, bool bool_0 = false)
	{
		string a = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Column");
		if (!string.Equals(a, "GableColumn", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(a, "Column", StringComparison.OrdinalIgnoreCase))
			{
				double num = E4FMhR5g3gR(htSteelModel_0);
				bool flag = double_0 <= num + 100.0;
				if (bool_0 || !(Math.Abs(double_1) >= 1.0) || Math.Abs(Math.Abs(double_1) - 90.0) < 1.0)
				{
					double_1 = (flag ? (-90.0) : 90.0);
				}
				if (bool_0 || htSectionAnchor_0 == HtSectionAnchor.Center)
				{
					htSectionAnchor_0 = HtSectionAnchor.BottomCenter;
				}
			}
		}
		else
		{
			if (bool_0 || Math.Abs(Math.Abs(double_1) - 90.0) < 1.0)
			{
				double_1 = 0.0;
			}
			if (bool_0)
			{
				htSectionAnchor_0 = HtSectionAnchor.Center;
			}
		}
	}

	public static int wdfMhDAxgIf(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0)
	{
		if (htSteelModel_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (HtPart item in Find(htSteelModel_0, ienumerable_0))
		{
			if (item.Kind == HtPartKind.Column || item.Kind == HtPartKind.Beam)
			{
				GysMhquJKoV(htSteelModel_0, item);
				double num2 = item.RotationDegrees + 90.0;
				if (!(num2 <= 180.0))
				{
					num2 -= 360.0;
				}
				if (!(Math.Abs(num2 - 180.0) >= 1.0) && item.Kind == HtPartKind.Column)
				{
					num2 = -90.0;
				}
				item.RotationDegrees = Math.Round(num2, 1);
				num++;
			}
		}
		if (num > 0)
		{
			OD8MhKCKpCg(htSteelModel_0);
		}
		return num;
	}

	public static int huUMhbKMxY9(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0)
	{
		if (htSteelModel_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (HtPart item in Find(htSteelModel_0, ienumerable_0))
		{
			if (item.Kind == HtPartKind.Column)
			{
				GysMhquJKoV(htSteelModel_0, item);
				double double_ = item.RotationDegrees;
				HtSectionAnchor htSectionAnchor_ = item.Anchor;
				b9DMhJ2cyg8(htSteelModel_0, item.Start.X, item.Role, ref double_, ref htSectionAnchor_, bool_0: true);
				item.RotationDegrees = double_;
				item.Anchor = htSectionAnchor_;
				num++;
			}
		}
		if (num > 0)
		{
			OD8MhKCKpCg(htSteelModel_0);
		}
		return num;
	}

	public static string ECDMhvB5PJQ(HtSteelModel htSteelModel_0, double double_0, double double_1, double double_2, double double_3, HtISection htISection_0, string string_0 = "Column", string string_1 = "C1", double double_4 = 0.0, HtSectionAnchor htSectionAnchor_0 = HtSectionAnchor.Center, double double_5 = 0.0, double double_6 = 0.0, bool bool_0 = true)
	{
		double num = Math.Min(double_2, double_3);
		double num2 = Math.Max(double_2, double_3);
		if (!(num2 - num >= 200.0))
		{
			if (!bool_0)
			{
				throw new InvalidOperationException("Chiều cao cột phải >= 200 mm (Z đỉnh − Z chân).");
			}
			num2 = num + 6000.0;
		}
		string text = (string.IsNullOrWhiteSpace(string_0) ? "Column" : string_0.Trim());
		if (bool_0)
		{
			b9DMhJ2cyg8(htSteelModel_0, double_0 + double_5, text, ref double_4, ref htSectionAnchor_0);
		}
		HtISection section = Sk1MhORQkHX(htISection_0);
		HtPart htPart = new HtPart
		{
			Id = mGPMhaUtvCx("U:COL"),
			Kind = HtPartKind.Column,
			Role = text,
			Mark = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.Trim() : "C1"),
			SourceId = string.Empty,
			Start = new HtPoint3(double_0 + double_5, double_1 + double_6, num),
			End = new HtPoint3(double_0 + double_5, double_1 + double_6, num2),
			Anchor = htSectionAnchor_0,
			RotationDegrees = double_4,
			Section = section
		};
		htPart.AssemblyId = "A:" + htPart.Id;
		htSteelModel_0.Parts.Add(htPart);
		htSteelModel_0.Assemblies.Add(new HtAssembly
		{
			Id = htPart.AssemblyId,
			Mark = htPart.Mark,
			MainPartId = htPart.Id,
			PartIds = new List<string> { htPart.Id }
		});
		OD8MhKCKpCg(htSteelModel_0);
		return htPart.Id;
	}

	public static string rC4MhBLd3SS(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtISection htISection_0, string string_0 = "Rafter", string string_1 = "K1", double double_0 = 0.0, HtSectionAnchor htSectionAnchor_0 = HtSectionAnchor.TopCenter, double double_1 = 0.0, double double_2 = 0.0, double double_3 = 0.0)
	{
		HtPoint3 htPoint = new HtPoint3(htPoint3_0.X + double_1, htPoint3_0.Y + double_2, htPoint3_0.Z + double_3);
		HtPoint3 htPoint2 = new HtPoint3(htPoint3_1.X + double_1, htPoint3_1.Y + double_2, htPoint3_1.Z + double_3);
		if (htPoint.DistanceTo(htPoint2) >= 50.0)
		{
			string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Rafter");
			HtPartKind htPartKind = ((string.Equals(text, "Column", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "GableColumn", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "MezzanineColumn", StringComparison.OrdinalIgnoreCase)) ? HtPartKind.Column : HtPartKind.Beam);
			HtISection section = Sk1MhORQkHX(htISection_0);
			HtPart htPart = new HtPart
			{
				Id = mGPMhaUtvCx((htPartKind != HtPartKind.Column) ? "U:BM" : "U:COL"),
				Kind = htPartKind,
				Role = text,
				Mark = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.Trim() : "B1"),
				SourceId = string.Empty,
				Start = htPoint,
				End = htPoint2,
				Anchor = htSectionAnchor_0,
				RotationDegrees = double_0,
				Section = section
			};
			htPart.AssemblyId = "A:" + htPart.Id;
			htSteelModel_0.Parts.Add(htPart);
			htSteelModel_0.Assemblies.Add(new HtAssembly
			{
				Id = htPart.AssemblyId,
				Mark = htPart.Mark,
				MainPartId = htPart.Id,
				PartIds = new List<string> { htPart.Id }
			});
			OD8MhKCKpCg(htSteelModel_0);
			return htPart.Id;
		}
		throw new InvalidOperationException("Chiều dài thanh thép dựng mới phải >= 50 mm.");
	}

	public static List<string> p3NMhGccvQ2(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, double double_0, bool bool_0, HtISection htISection_0, string string_0 = "K", string string_1 = "Tapered3", int int_0 = 0, double double_1 = 28.0, double double_2 = 0.0, HtPart? colLeftHint = null, HtPart? colRightHint = null)
	{
		List<string> list = new List<string>();
		if (htPoint3_0.DistanceTo(htPoint3_1) >= 1000.0)
		{
			string a = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.Trim() : "Tapered3");
			int num = ((int_0 > 0) ? Math.Max(1, Math.Min(3, int_0)) : ((!bool_0) ? 1 : 2));
			HtPoint3 UoCJk22L9i0 = htPoint3_0;
			HtPoint3 iikJkI6nqla = htPoint3_1;
			HtPart ufbJkf9sd7L = colLeftHint;
			HtPart htPart = colRightHint;
			if (!string.Equals(a, "Direct2Pt", StringComparison.OrdinalIgnoreCase))
			{
				if (Math.Abs(iikJkI6nqla.X - UoCJk22L9i0.X) < Math.Abs(iikJkI6nqla.Y - UoCJk22L9i0.Y))
				{
					if (UoCJk22L9i0.Y > iikJkI6nqla.Y)
					{
						HtPoint3 htPoint = UoCJk22L9i0;
						UoCJk22L9i0 = iikJkI6nqla;
						iikJkI6nqla = htPoint;
						HtPart htPart2 = ufbJkf9sd7L;
						ufbJkf9sd7L = htPart;
						htPart = htPart2;
					}
				}
				else if (UoCJk22L9i0.X > iikJkI6nqla.X)
				{
					HtPoint3 htPoint2 = UoCJk22L9i0;
					UoCJk22L9i0 = iikJkI6nqla;
					iikJkI6nqla = htPoint2;
					HtPart htPart3 = ufbJkf9sd7L;
					ufbJkf9sd7L = htPart;
					htPart = htPart3;
				}
			}
			double num2 = iikJkI6nqla.X - UoCJk22L9i0.X;
			double num3 = iikJkI6nqla.Y - UoCJk22L9i0.Y;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			double num5 = ((num4 <= 0.0001) ? 1.0 : (num2 / num4));
			double num6 = ((num4 <= 0.0001) ? 0.0 : (num3 / num4));
			if (htSteelModel_0 != null)
			{
				if (ufbJkf9sd7L == null)
				{
					ufbJkf9sd7L = (from p in htSteelModel_0.Parts
						where p.Kind == HtPartKind.Column
						orderby Math.Sqrt((p.Start.X - UoCJk22L9i0.X) * (p.Start.X - UoCJk22L9i0.X) + (p.Start.Y - UoCJk22L9i0.Y) * (p.Start.Y - UoCJk22L9i0.Y))
						select p).FirstOrDefault((HtPart p) => Math.Sqrt((p.Start.X - UoCJk22L9i0.X) * (p.Start.X - UoCJk22L9i0.X) + (p.Start.Y - UoCJk22L9i0.Y) * (p.Start.Y - UoCJk22L9i0.Y)) <= 900.0);
				}
				if (htPart == null)
				{
					htPart = (from p in htSteelModel_0.Parts
						where p.Kind == HtPartKind.Column && p != ufbJkf9sd7L
						orderby Math.Sqrt((p.Start.X - iikJkI6nqla.X) * (p.Start.X - iikJkI6nqla.X) + (p.Start.Y - iikJkI6nqla.Y) * (p.Start.Y - iikJkI6nqla.Y))
						select p).FirstOrDefault((HtPart p) => Math.Sqrt((p.Start.X - iikJkI6nqla.X) * (p.Start.X - iikJkI6nqla.X) + (p.Start.Y - iikJkI6nqla.Y) * (p.Start.Y - iikJkI6nqla.Y)) <= 900.0);
				}
			}
			double num7 = 0.0;
			double num8 = 0.0;
			if (!string.Equals(a, "Direct2Pt", StringComparison.OrdinalIgnoreCase))
			{
				if (ufbJkf9sd7L != null)
				{
					PartAxisFrame partAxisFrame = PartAxisFrame.Create(ufbJkf9sd7L);
					double num9 = Math.Abs(partAxisFrame.Depth.X * num5 + partAxisFrame.Depth.Y * num6);
					double num10 = ((!(ufbJkf9sd7L.Start.Z > ufbJkf9sd7L.End.Z)) ? (ufbJkf9sd7L.Section?.DepthEnd ?? 750.0) : (ufbJkf9sd7L.Section?.DepthStart ?? 750.0));
					if (num9 >= 0.707)
					{
						if (ufbJkf9sd7L.Anchor == HtSectionAnchor.BottomCenter)
						{
							num7 = num10;
						}
						else
						{
							num7 = ((ufbJkf9sd7L.Anchor != HtSectionAnchor.Center) ? 0.0 : (num10 * 0.5));
						}
					}
				}
				if (htPart != null)
				{
					PartAxisFrame partAxisFrame2 = PartAxisFrame.Create(htPart);
					double num11 = Math.Abs(partAxisFrame2.Depth.X * num5 + partAxisFrame2.Depth.Y * num6);
					double num12 = ((!(htPart.Start.Z > htPart.End.Z)) ? (htPart.Section?.DepthEnd ?? 750.0) : (htPart.Section?.DepthStart ?? 750.0));
					if (num11 >= 0.707)
					{
						if (htPart.Anchor == HtSectionAnchor.BottomCenter)
						{
							num8 = num12;
						}
						else
						{
							num8 = ((htPart.Anchor != HtSectionAnchor.Center) ? 0.0 : (num12 * 0.5));
						}
					}
				}
			}
			HtPoint3 htPoint3 = new HtPoint3(Math.Round(UoCJk22L9i0.X + num5 * num7, 1), Math.Round(UoCJk22L9i0.Y + num6 * num7, 1), UoCJk22L9i0.Z);
			HtPoint3 htPoint4 = new HtPoint3(Math.Round(iikJkI6nqla.X - num5 * num8, 1), Math.Round(iikJkI6nqla.Y - num6 * num8, 1), iikJkI6nqla.Z);
			double num13 = Math.Max(0.0, double_0) / 100.0;
			double num14 = Math.Max(200.0, htISection_0.DepthStart);
			double num15 = Math.Max(180.0, (htISection_0.DepthEnd <= 100.0) ? (Math.Round(num14 * 0.6 / 10.0) * 10.0) : htISection_0.DepthEnd);
			double num16 = ((double_2 <= 100.0) ? Math.Max(num15, Math.Round(num15 * 1.3333 / 50.0) * 50.0) : double_2);
			if (!string.Equals(a, "UniformI", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(a, "HaunchOnly", StringComparison.OrdinalIgnoreCase))
				{
					num16 = num15;
				}
			}
			else
			{
				num15 = num14;
				num16 = num14;
			}
			double num17 = Math.Max(120.0, htISection_0.TopFlangeWidthStart);
			double num18 = Math.Max(5.0, htISection_0.WebThickness);
			double num19 = Math.Max(8.0, htISection_0.TopFlangeThickness);
			string string_2 = ((!string.IsNullOrWhiteSpace(htISection_0.Material)) ? htISection_0.Material : "Q355");
			string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "K");
			double num20 = Math.Max(0.15, Math.Min(0.75, double_1 / 100.0));
			if (string.Equals(a, "SingleSlope", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Direct2Pt", StringComparison.OrdinalIgnoreCase))
			{
				HtPoint3 htPoint5 = htPoint3;
				HtPoint3 htPoint6 = htPoint4;
				if (string.Equals(a, "SingleSlope", StringComparison.OrdinalIgnoreCase))
				{
					double num21 = Math.Max(500.0, num4 - num7 - num8);
					double z = ((Math.Abs(iikJkI6nqla.Z - UoCJk22L9i0.Z) <= 100.0) ? Math.Round(UoCJk22L9i0.Z + num21 * num13, 1) : iikJkI6nqla.Z);
					htPoint6 = new HtPoint3(htPoint4.X, htPoint4.Y, z);
					if (htPart != null && Math.Abs(iikJkI6nqla.Z - UoCJk22L9i0.Z) <= 100.0)
					{
						if (htPart.Start.Z > htPart.End.Z)
						{
							htPart.Start = new HtPoint3(htPart.Start.X, htPart.Start.Y, z);
						}
						else
						{
							htPart.End = new HtPoint3(htPart.End.X, htPart.End.Y, z);
						}
					}
				}
				if (num == 1 || !(num4 >= 6000.0))
				{
					double num22 = ((!string.Equals(a, "UniformI", StringComparison.OrdinalIgnoreCase)) ? num15 : num14);
					HtISection htISection_1 = BroMh78v835(text + "1-I-" + ((Math.Abs(num14 - num22) >= 1.0) ? ("(" + N(num14) + "-" + N(num22) + ")") : N(num14)) + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num14, num22, num17, num18, num19);
					list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint5, htPoint6, htISection_1, "Rafter", text + "1"));
				}
				else if (num != 2)
				{
					double double_3 = Math.Min(0.85, num20 + (1.0 - num20) * 0.5);
					HtPoint3 htPoint7 = new HtPoint3(B3KMhls7MBY(htPoint5.X, htPoint6.X, num20), B3KMhls7MBY(htPoint5.Y, htPoint6.Y, num20), B3KMhls7MBY(htPoint5.Z, htPoint6.Z, num20));
					HtPoint3 htPoint8 = new HtPoint3(B3KMhls7MBY(htPoint5.X, htPoint6.X, double_3), B3KMhls7MBY(htPoint5.Y, htPoint6.Y, double_3), B3KMhls7MBY(htPoint5.Z, htPoint6.Z, double_3));
					HtISection htISection_2 = BroMh78v835(text + "1-I-(" + N(num14) + "-" + N(num15) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num14, num15, num17, num18, num19);
					HtISection htISection_3 = BroMh78v835(text + "2-I-" + N(num15) + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num15, num17, num18, num19);
					HtISection htISection_4 = BroMh78v835(text + "3-I-(" + N(num15) + "-" + N(num16) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num16, num17, num18, num19);
					list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint5, htPoint7, htISection_2, "Rafter", text + "1"));
					list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint7, htPoint8, htISection_3, "Rafter", text + "2"));
					list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint8, htPoint6, htISection_4, "Rafter", text + "3"));
				}
				else
				{
					HtPoint3 htPoint9 = new HtPoint3(B3KMhls7MBY(htPoint5.X, htPoint6.X, num20), B3KMhls7MBY(htPoint5.Y, htPoint6.Y, num20), B3KMhls7MBY(htPoint5.Z, htPoint6.Z, num20));
					HtISection htISection_5 = BroMh78v835(text + "1-I-(" + N(num14) + "-" + N(num15) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num14, num15, num17, num18, num19);
					HtISection htISection_6 = BroMh78v835(text + "2-I-(" + N(num15) + "-" + N(num16) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num16, num17, num18, num19);
					list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint5, htPoint9, htISection_5, "Rafter", text + "1"));
					list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint9, htPoint6, htISection_6, "Rafter", text + "2"));
				}
				return list;
			}
			double num23 = num4 * 0.5;
			double num24 = 0.5 * (num7 + num8);
			double num25 = Math.Max(500.0, num23 - num24);
			double z2 = Math.Round(0.5 * (UoCJk22L9i0.Z + iikJkI6nqla.Z) + num25 * num13, 1);
			HtPoint3 htPoint10 = new HtPoint3(0.5 * (UoCJk22L9i0.X + iikJkI6nqla.X), 0.5 * (UoCJk22L9i0.Y + iikJkI6nqla.Y), z2);
			if (num == 1 || !(num4 >= 8000.0))
			{
				double num26 = ((!string.Equals(a, "UniformI", StringComparison.OrdinalIgnoreCase)) ? num15 : num14);
				string text2 = ((Math.Abs(num14 - num26) >= 1.0) ? ("(" + N(num14) + "-" + N(num26) + ")") : N(num14));
				string text3 = ((Math.Abs(num14 - num26) >= 1.0) ? ("(" + N(num26) + "-" + N(num14) + ")") : N(num14));
				HtISection htISection_7 = BroMh78v835(text + "1-I-" + text2 + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num14, num26, num17, num18, num19);
				HtISection htISection_8 = BroMh78v835(text + "1-I-" + text3 + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num26, num14, num17, num18, num19);
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint3, htPoint10, htISection_7, "Rafter", text + "1"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint10, htPoint4, htISection_8, "Rafter", text + "1"));
			}
			else if (num != 2)
			{
				double num27 = Math.Max(0.18, Math.Min(0.45, num20));
				double double_4 = Math.Min(0.82, num27 + (1.0 - num27) * 0.52);
				HtPoint3 htPoint11 = new HtPoint3(Math.Round(B3KMhls7MBY(htPoint3.X, htPoint10.X, num27), 1), Math.Round(B3KMhls7MBY(htPoint3.Y, htPoint10.Y, num27), 1), Math.Round(B3KMhls7MBY(htPoint3.Z, htPoint10.Z, num27), 1));
				HtPoint3 htPoint12 = new HtPoint3(Math.Round(B3KMhls7MBY(htPoint3.X, htPoint10.X, double_4), 1), Math.Round(B3KMhls7MBY(htPoint3.Y, htPoint10.Y, double_4), 1), Math.Round(B3KMhls7MBY(htPoint3.Z, htPoint10.Z, double_4), 1));
				HtPoint3 htPoint13 = new HtPoint3(Math.Round(B3KMhls7MBY(htPoint4.X, htPoint10.X, num27), 1), Math.Round(B3KMhls7MBY(htPoint4.Y, htPoint10.Y, num27), 1), Math.Round(B3KMhls7MBY(htPoint4.Z, htPoint10.Z, num27), 1));
				HtPoint3 htPoint14 = new HtPoint3(Math.Round(B3KMhls7MBY(htPoint4.X, htPoint10.X, double_4), 1), Math.Round(B3KMhls7MBY(htPoint4.Y, htPoint10.Y, double_4), 1), Math.Round(B3KMhls7MBY(htPoint4.Z, htPoint10.Z, double_4), 1));
				HtISection htISection_9 = BroMh78v835(text + "1-I-(" + N(num14) + "-" + N(num15) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num14, num15, num17, num18, num19);
				HtISection s = BroMh78v835(text + "2-I-" + N(num15) + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num15, num17, num18, num19);
				HtISection htISection_10 = BroMh78v835(text + "3-I-(" + N(num15) + "-" + N(num16) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num16, num17, num18, num19);
				HtISection htISection_11 = BroMh78v835(text + "3-I-(" + N(num16) + "-" + N(num15) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num16, num15, num17, num18, num19);
				HtISection htISection_12 = BroMh78v835(text + "1-I-(" + N(num15) + "-" + N(num14) + ")x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num14, num17, num18, num19);
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint3, htPoint11, htISection_9, "Rafter", text + "1"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint11, htPoint12, Sk1MhORQkHX(s), "Rafter", text + "2"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint12, htPoint10, htISection_10, "Rafter", text + "3"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint10, htPoint14, htISection_11, "Rafter", text + "3"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint14, htPoint13, Sk1MhORQkHX(s), "Rafter", text + "2"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint13, htPoint4, htISection_12, "Rafter", text + "1"));
			}
			else
			{
				double num28 = Math.Max(num7 + 1200.0, Math.Round(num23 * num20 / 50.0) * 50.0);
				double double_5 = Math.Max(0.15, Math.Min(0.8, (num28 - num7) / Math.Max(1.0, num23 - num7)));
				double double_6 = Math.Max(0.15, Math.Min(0.8, (num28 - num8) / Math.Max(1.0, num23 - num8)));
				HtPoint3 htPoint15 = new HtPoint3(Math.Round(B3KMhls7MBY(htPoint3.X, htPoint10.X, double_5), 1), Math.Round(B3KMhls7MBY(htPoint3.Y, htPoint10.Y, double_5), 1), Math.Round(B3KMhls7MBY(htPoint3.Z, htPoint10.Z, double_5), 1));
				HtPoint3 htPoint16 = new HtPoint3(Math.Round(B3KMhls7MBY(htPoint4.X, htPoint10.X, double_6), 1), Math.Round(B3KMhls7MBY(htPoint4.Y, htPoint10.Y, double_6), 1), Math.Round(B3KMhls7MBY(htPoint4.Z, htPoint10.Z, double_6), 1));
				string text4 = ((Math.Abs(num14 - num15) >= 1.0) ? ("(" + N(num14) + "-" + N(num15) + ")") : N(num14));
				string text5 = ((Math.Abs(num15 - num16) >= 1.0) ? ("(" + N(num15) + "-" + N(num16) + ")") : N(num15));
				string text6 = ((Math.Abs(num16 - num15) >= 1.0) ? ("(" + N(num16) + "-" + N(num15) + ")") : N(num15));
				string text7 = ((Math.Abs(num15 - num14) >= 1.0) ? ("(" + N(num15) + "-" + N(num14) + ")") : N(num14));
				HtISection htISection_13 = BroMh78v835(text + "1-I-" + text4 + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num14, num15, num17, num18, num19);
				HtISection htISection_14 = BroMh78v835(text + "2-I-" + text5 + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num16, num17, num18, num19);
				HtISection htISection_15 = BroMh78v835(text + "2-I-" + text6 + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num16, num15, num17, num18, num19);
				HtISection htISection_16 = BroMh78v835(text + "1-I-" + text7 + "x" + N(num17) + "x" + N(num18) + "x" + N(num19), string_2, num15, num14, num17, num18, num19);
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint3, htPoint15, htISection_13, "Rafter", text + "1"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint15, htPoint10, htISection_14, "Rafter", text + "2"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint10, htPoint16, htISection_15, "Rafter", text + "2"));
				list.Add(rC4MhBLd3SS(htSteelModel_0, htPoint16, htPoint4, htISection_16, "Rafter", text + "1"));
			}
			return list;
		}
		throw new InvalidOperationException("Khoảng cách nhịp giữa 2 đầu kèo phải >= 1000 mm.");
	}

	public static List<string> wm4MhhvZT9T(HtSteelModel htSteelModel_0, HtPart htPart_0, HtPart htPart_1, double double_0, double double_1, double double_2, HtISection htISection_0, string string_0 = "Purlin", string string_1 = "XG1")
	{
		if (htPart_0 == null || htPart_1 == null || htPart_0 == htPart_1)
		{
			throw new InvalidOperationException("Cần chọn 2 thanh kèo hoặc 2 cột khác nhau để rải dãy xà gồ.");
		}
		double num = Math.Max(250.0, double_0);
		double num2 = Math.Max(0.0, double_1);
		double num3 = Math.Max(0.0, double_2);
		HtPoint3 start = htPart_0.Start;
		HtPoint3 end = htPart_0.End;
		HtPoint3 htPoint = htPart_1.Start;
		HtPoint3 htPoint2 = htPart_1.End;
		if (!((end.X - start.X) * (htPoint2.X - htPoint.X) + (end.Y - start.Y) * (htPoint2.Y - htPoint.Y) + (end.Z - start.Z) * (htPoint2.Z - htPoint.Z) >= 0.0))
		{
			HtPoint3 htPoint3 = htPoint;
			htPoint = htPoint2;
			htPoint2 = htPoint3;
		}
		double num4 = start.DistanceTo(end);
		if (num4 >= 300.0)
		{
			bool flag;
			string string_2 = (((flag = htPart_0.Kind == HtPartKind.Column && htPart_1.Kind == HtPartKind.Column) && string.Equals(string_0, "Purlin", StringComparison.OrdinalIgnoreCase)) ? "Girt" : string_0);
			string string_3 = ((flag && string.Equals(string_1, "XG-M", StringComparison.OrdinalIgnoreCase)) ? "XG-V" : string_1);
			double num5 = Math.Max(100.0, htISection_0.DepthStart);
			double num6 = Math.Max(num2, num4 - num3);
			List<double> list = new List<double>();
			for (double num7 = num2; num7 <= num6 + 1.0; num7 += num)
			{
				list.Add(Math.Min(num7, num6));
			}
			if (list.Count == 0 || Math.Abs(list[list.Count - 1] - num6) > 150.0)
			{
				list.Add(num6);
			}
			double num8 = end.X - start.X;
			double y = end.Z - start.Z;
			double num9 = Math.Sqrt(num8 * num8 + (end.Y - start.Y) * (end.Y - start.Y));
			double value = ((num9 <= 10.0) ? 0.0 : (Math.Atan2(y, num9) * (180.0 / Math.PI)));
			List<string> list2 = new List<string>();
			{
				foreach (double item2 in list)
				{
					double double_3 = Math.Max(0.0, Math.Min(1.0, item2 / num4));
					HtPoint3 htPoint4 = new HtPoint3(B3KMhls7MBY(start.X, end.X, double_3), B3KMhls7MBY(start.Y, end.Y, double_3), B3KMhls7MBY(start.Z, end.Z, double_3));
					HtPoint3 htPoint5 = new HtPoint3(B3KMhls7MBY(htPoint.X, htPoint2.X, double_3), B3KMhls7MBY(htPoint.Y, htPoint2.Y, double_3), B3KMhls7MBY(htPoint.Z, htPoint2.Z, double_3));
					if (htPoint4.DistanceTo(htPoint5) < 100.0)
					{
						continue;
					}
					double double_4 = 0.0;
					double double_5 = 0.0;
					double double_6 = 0.0;
					double num10 = 0.0;
					if (!flag)
					{
						double num11 = ((htPart_0.Section == null) ? 450.0 : B3KMhls7MBY(htPart_0.Section.DepthStart, htPart_0.Section.DepthEnd, double_3));
						double_6 = ((htPart_0.Anchor != HtSectionAnchor.Center) ? 0.0 : (num11 * 0.5)) + num5 * 0.5;
						num10 = Math.Round(value, 2);
					}
					else
					{
						double num12 = ((htPart_0.Section == null) ? 400.0 : B3KMhls7MBY(htPart_0.Section.DepthStart, htPart_0.Section.DepthEnd, double_3));
						double num13 = ((htPart_0.Anchor != HtSectionAnchor.Center) ? 0.0 : (num12 * 0.5)) + num5 * 0.5;
						if (Math.Abs(htPoint5.Y - htPoint4.Y) < Math.Abs(htPoint5.X - htPoint4.X))
						{
							double_5 = ((htPoint4.Y > 1000.0) ? 1.0 : (-1.0)) * num13;
						}
						else
						{
							double_4 = ((htPoint4.X > 1000.0) ? 1.0 : (-1.0)) * num13;
						}
						num10 = 90.0;
					}
					string item = rC4MhBLd3SS(htSteelModel_0, htPoint4, htPoint5, htISection_0, string_2, string_3, num10, HtSectionAnchor.Center, double_4, double_5, double_6);
					list2.Add(item);
				}
				return list2;
			}
		}
		throw new InvalidOperationException("Thanh chuẩn quá ngắn để rải xà gồ.");
	}

	public static List<string> pkJMhwNe8Is(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtISection htISection_0, string string_0 = "Bracing", string string_1 = "GM1", bool bool_0 = true)
	{
		if (htPoint3_0.DistanceTo(htPoint3_1) >= 500.0)
		{
			double num = Math.Abs(htPoint3_1.X - htPoint3_0.X);
			double num2 = Math.Abs(htPoint3_1.Y - htPoint3_0.Y);
			HtPoint3 htPoint3_2;
			HtPoint3 htPoint3_3;
			if (Math.Abs(htPoint3_1.Z - htPoint3_0.Z) <= Math.Min(num, num2) || (num >= 400.0 && !(num2 < 400.0)))
			{
				htPoint3_2 = new HtPoint3(htPoint3_0.X, htPoint3_1.Y, htPoint3_0.Z);
				htPoint3_3 = new HtPoint3(htPoint3_1.X, htPoint3_0.Y, htPoint3_1.Z);
			}
			else
			{
				htPoint3_2 = new HtPoint3(htPoint3_0.X, htPoint3_0.Y, htPoint3_1.Z);
				htPoint3_3 = new HtPoint3(htPoint3_1.X, htPoint3_1.Y, htPoint3_0.Z);
			}
			string text = rC4MhBLd3SS(htSteelModel_0, htPoint3_0, htPoint3_1, htISection_0, string_0, string_1, 0.0, HtSectionAnchor.Center);
			string text2 = rC4MhBLd3SS(htSteelModel_0, htPoint3_2, htPoint3_3, htISection_0, string_0, string_1, 0.0, HtSectionAnchor.Center);
			if (bool_0)
			{
				SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_BRACE_GUSSET", text, text2, "FullXBrace", null);
			}
			return new List<string> { text, text2 };
		}
		throw new InvalidOperationException("Khoảng cách đường chéo ô giằng chữ X phải >= 500 mm.");
	}

	public static List<string> MKlMhQEHgWj(HtSteelModel htSteelModel_0, double double_0, double double_1, HtISection htISection_0, bool bool_0, bool bool_1, string string_0 = "VerticalInner", string string_1 = "C", double double_2 = 0.0, HtSectionAnchor htSectionAnchor_0 = HtSectionAnchor.Center)
	{
		if (htSteelModel_0 != null)
		{
			List<double> list = Aw6Mhu6NJ4C(htSteelModel_0);
			List<double> list2 = IIqMh16wM8L(htSteelModel_0);
			if (list.Count == 0 || list2.Count == 0)
			{
				throw new InvalidOperationException("Chưa có hệ lưới trục X/Y. Hãy nhấn 'Cập nhật Lưới' trước khi rải cột.");
			}
			List<double> list3 = ((bool_0 && list.Count >= 2) ? new List<double>
			{
				list[0],
				list[list.Count - 1]
			} : list);
			List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column).ToList();
			List<string> list4 = new List<string>();
			int num = 0;
			foreach (double GNDJkyYbDsQ in list2)
			{
				foreach (double x in list3)
				{
					if (!source.Any((HtPart c) => !(Math.Abs(c.Start.X - x) >= 250.0) && Math.Abs(c.Start.Y - GNDJkyYbDsQ) < 250.0))
					{
						num++;
						string string_2 = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.Trim() : "C1");
						string text = ECDMhvB5PJQ(htSteelModel_0, x, GNDJkyYbDsQ, double_0, double_1, htISection_0, "Column", string_2, double_2, htSectionAnchor_0);
						list4.Add(text);
						if (bool_1)
						{
							SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_BASE_PLATE", text, null, string_0, null);
						}
					}
				}
			}
			if (list4.Count > 0)
			{
				OD8MhKCKpCg(htSteelModel_0);
			}
			return list4;
		}
		return new List<string>();
	}

	public static List<string> scAMh687vxb(HtSteelModel htSteelModel_0, double double_0, double double_1, double double_2, HtISection htISection_0, bool bool_0 = true)
	{
		if (htSteelModel_0 != null)
		{
			List<double> list = Aw6Mhu6NJ4C(htSteelModel_0);
			List<double> list2 = IIqMh16wM8L(htSteelModel_0);
			if (list.Count < 2 || list2.Count == 0)
			{
				throw new InvalidOperationException("Cần ít nhất 2 trục X và 1 trục Y để dựng cột đầu hồi.");
			}
			double num = list[0];
			double num2 = list[list.Count - 1];
			double num3 = num2 - num;
			if (num3 >= 3000.0)
			{
				List<double> list3 = new List<double>();
				for (int i = 1; i < list.Count - 1; i++)
				{
					double num4 = list[i];
					if (!(num4 - num <= 1500.0) && num2 - num4 > 1500.0)
					{
						list3.Add(num4);
					}
				}
				if (list3.Count == 0 || (list3.Count == 1 && num3 >= 16000.0))
				{
					list3.Clear();
					int num5 = Math.Max(3, (int)Math.Round(num3 / 6500.0));
					if (num5 % 2 != 0 && num3 >= 18000.0)
					{
						num5++;
					}
					for (int j = 1; j < num5; j++)
					{
						list3.Add(Math.Round(num + num3 * (double)j / (double)num5, 1));
					}
				}
				List<double> list4 = ((list2.Count < 2) ? new List<double> { list2[0] } : new List<double>
				{
					list2[0],
					list2[list2.Count - 1]
				});
				List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Beam && string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase)).ToList();
				List<HtPart> source2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column).ToList();
				double num6 = 0.5 * (num + num2);
				double num7 = Math.Max(0.0, double_2) / 100.0;
				List<string> list5 = new List<string>();
				foreach (double gGoJk8WhvOp in list4)
				{
					foreach (double x in list3)
					{
						if (!source2.Any((HtPart c) => !(Math.Abs(c.Start.X - x) >= 250.0) && Math.Abs(c.Start.Y - gGoJk8WhvOp) < 250.0))
						{
							HtPart htPart = source.FirstOrDefault((HtPart r) => !(Math.Abs(0.5 * (r.Start.Y + r.End.Y) - gGoJk8WhvOp) >= 350.0) && x >= Math.Min(r.Start.X, r.End.X) - 100.0 && x <= Math.Max(r.Start.X, r.End.X) + 100.0);
							double val = double_1 + (num3 * 0.5 - Math.Abs(x - num6)) * num7 - 380.0;
							if (htPart != null)
							{
								double num8 = htPart.End.X - htPart.Start.X;
								double double_3 = ((Math.Abs(num8) <= 10.0) ? 0.5 : Math.Max(0.0, Math.Min(1.0, (x - htPart.Start.X) / num8)));
								double num9 = B3KMhls7MBY(htPart.Start.Z, htPart.End.Z, double_3);
								double num10 = ((htPart.Section == null) ? 450.0 : B3KMhls7MBY(htPart.Section.DepthStart, htPart.Section.DepthEnd, double_3));
								double num11;
								if (htPart.Anchor == HtSectionAnchor.TopCenter)
								{
									num11 = num10;
								}
								else
								{
									num11 = ((htPart.Anchor != HtSectionAnchor.Center) ? 0.0 : (num10 * 0.5));
								}
								val = Math.Round(num9 - num11, 1);
							}
							string text = ECDMhvB5PJQ(htSteelModel_0, x, gGoJk8WhvOp, double_0, Math.Max(double_0 + 1500.0, val), htISection_0, "GableColumn", "CDH1");
							list5.Add(text);
							if (bool_0)
							{
								SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_BASE_PLATE", text, null, "PinnedBase", null);
								SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_GABLE_PIN", text, htPart?.Id, "GablePin", null);
							}
						}
					}
				}
				if (list5.Count > 0)
				{
					OD8MhKCKpCg(htSteelModel_0);
				}
				return list5;
			}
			throw new InvalidOperationException("Nhịp khung quá nhỏ để chia cột đầu hồi.");
		}
		return new List<string>();
	}

	public static List<string> VktMhrf6WPR(HtSteelModel htSteelModel_0, IEnumerable<string>? selectedPartIds, out int int_0)
	{
		int_0 = 0;
		if (htSteelModel_0 != null)
		{
			List<double> list = IIqMh16wM8L(htSteelModel_0);
			if (list.Count >= 2)
			{
				HashSet<string> LoOJkaV8T5O = new HashSet<string>(selectedPartIds ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
				List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) =>
				{
					if (!LoOJkaV8T5O.Contains(p.Id))
					{
						return false;
					}
					return p.Kind == HtPartKind.Column || p.Kind == HtPartKind.Beam;
				}).ToList();
				if (list2.Count == 0)
				{
					foreach (double zj9Jko5OZCp in list)
					{
						List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => (p.Kind == HtPartKind.Column || string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase)) && !(Math.Abs(p.Start.Y - zj9Jko5OZCp) >= 400.0) && Math.Abs(p.End.Y - zj9Jko5OZCp) < 400.0).ToList();
						if (list3.Count > 0)
						{
							list2 = list3;
							break;
						}
					}
				}
				if (list2.Count != 0)
				{
					double omWJkKUc0TA = list2.Average((HtPart p) => 0.5 * (p.Start.Y + p.End.Y));
					double wavJkEt2woQ = list.OrderBy((double y) => Math.Abs(y - omWJkKUc0TA)).First();
					if (!(Math.Abs(wavJkEt2woQ - omWJkKUc0TA) <= 1200.0))
					{
						wavJkEt2woQ = omWJkKUc0TA;
					}
					if (list2.All((HtPart p) => !(Math.Abs(p.Start.Y - wavJkEt2woQ) >= 400.0) && Math.Abs(p.End.Y - wavJkEt2woQ) < 400.0))
					{
						List<HtPart> list4 = htSteelModel_0.Parts.Where((HtPart p) => (p.Kind == HtPartKind.Column || string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase)) && !(Math.Abs(p.Start.Y - wavJkEt2woQ) >= 400.0) && Math.Abs(p.End.Y - wavJkEt2woQ) < 400.0).ToList();
						if (list4.Count > list2.Count)
						{
							list2 = list4;
						}
					}
					List<string> partIds = list2.Select((HtPart p) => p.Id).ToList();
					List<string> list5 = new List<string>();
					{
						foreach (double V57JkAgx5Xj in list)
						{
							double num = V57JkAgx5Xj - wavJkEt2woQ;
							if (!(Math.Abs(num) < 250.0) && Enumerable.Count(htSteelModel_0.Parts, (HtPart p) => (p.Kind == HtPartKind.Column || string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase)) && !(Math.Abs(p.Start.Y - V57JkAgx5Xj) >= 300.0) && Math.Abs(p.End.Y - V57JkAgx5Xj) < 300.0) < list2.Count)
							{
								List<string> list6 = Copy(htSteelModel_0, partIds, 0.0, num, 0.0, 1);
								if (list6.Count > 0)
								{
									int_0++;
									list5.AddRange(list6);
								}
							}
						}
						return list5;
					}
				}
				throw new InvalidOperationException("Hãy dựng ít nhất 1 Cột/Kèo tại 1 trục hoặc chọn cụm cấu kiện trước khi rải ra các trục Y.");
			}
			throw new InvalidOperationException("Cần ít nhất 2 trục lưới Y để rải nhân bản khung dọc nhà.");
		}
		return new List<string>();
	}

	public static List<string> TUwMhX7VJRl(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0, bool bool_0 = true, bool bool_1 = true)
	{
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals20 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals20.FiFJAVbDeUM = bool_0;
		if (htSteelModel_0 != null)
		{
			CS_0024_003C_003E8__locals20.RsEJkpf0KLW = new HashSet<string>(ienumerable_0 ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
			if (CS_0024_003C_003E8__locals20.RsEJkpf0KLW.Count != 0)
			{
				List<double> list = Aw6Mhu6NJ4C(htSteelModel_0);
				List<double> list2 = IIqMh16wM8L(htSteelModel_0);
				ref double reference = ref CS_0024_003C_003E8__locals20.kNQJAnbdsWv;
				double num;
				if (CS_0024_003C_003E8__locals20.FiFJAVbDeUM)
				{
					num = ((list.Count < 2) ? 16500.0 : (0.5 * (list[0] + list[list.Count - 1])));
				}
				else
				{
					num = ((list2.Count < 2) ? 17000.0 : (0.5 * (list2[0] + list2[list2.Count - 1])));
				}
				reference = num;
				CS_0024_003C_003E8__locals20.yROJktZZLnU = new HashSet<string>(StringComparer.Ordinal);
				foreach (HtConnectionComponent component in htSteelModel_0.Components)
				{
					foreach (string partId in component.PartIds)
					{
						CS_0024_003C_003E8__locals20.yROJktZZLnU.Add(partId);
					}
				}
				List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => CS_0024_003C_003E8__locals20.RsEJkpf0KLW.Contains(p.Id) && !CS_0024_003C_003E8__locals20.yROJktZZLnU.Contains(p.Id)).ToList();
				if (list3.Count == 0)
				{
					list3 = Find(htSteelModel_0, CS_0024_003C_003E8__locals20.RsEJkpf0KLW).ToList();
				}
				CS_0024_003C_003E8__locals20.HsCJkzWkBxW = new HashSet<string>(list3.Select((HtPart p) => p.Id), StringComparer.Ordinal);
				List<HtConnectionComponent> list4 = htSteelModel_0.Components.Where((HtConnectionComponent c) =>
				{
					if (string.IsNullOrEmpty(c.PrimaryPartId) || !CS_0024_003C_003E8__locals20.HsCJkzWkBxW.Contains(c.PrimaryPartId))
					{
						return false;
					}
					return string.IsNullOrEmpty(c.SecondaryPartId) || CS_0024_003C_003E8__locals20.HsCJkzWkBxW.Contains(c.SecondaryPartId);
				}).ToList();
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
				List<string> list5 = new List<string>();
				foreach (HtPart item in list3)
				{
					HtPart htPart = ywLMhgfBRxG(item);
					HtPart htPart2 = htPart;
					string string_;
					if (item.Kind == HtPartKind.Column)
					{
						string_ = "U:COL";
					}
					else
					{
						string_ = ((item.Kind != HtPartKind.Plate) ? "U:BM" : "U:PL");
					}
					htPart2.Id = mGPMhaUtvCx(string_);
					htPart.SourceId = string.Empty;
					htPart.AssemblyId = "A:" + htPart.Id;
					htPart.Holes = null;
					htPart.Start = CS_0024_003C_003E8__locals20.GNqJkdyO3YH(item.Start);
					htPart.End = CS_0024_003C_003E8__locals20.GNqJkdyO3YH(item.End);
					if (CS_0024_003C_003E8__locals20.FiFJAVbDeUM)
					{
						htPart.StartCutDxPerDz = 0.0 - item.StartCutDxPerDz;
						htPart.EndCutDxPerDz = 0.0 - item.EndCutDxPerDz;
					}
					htSteelModel_0.Parts.Add(htPart);
					htSteelModel_0.Assemblies.Add(new HtAssembly
					{
						Id = htPart.AssemblyId,
						Mark = htPart.Mark,
						MainPartId = htPart.Id,
						PartIds = new List<string> { htPart.Id }
					});
					dictionary[item.Id] = htPart.Id;
					list5.Add(htPart.Id);
				}
				if (bool_1)
				{
					double double_;
					if (CS_0024_003C_003E8__locals20.FiFJAVbDeUM)
					{
						double_ = CS_0024_003C_003E8__locals20.kNQJAnbdsWv;
					}
					else
					{
						double_ = ((list.Count < 2) ? 16500.0 : (0.5 * (list[0] + list[list.Count - 1])));
					}
					foreach (HtConnectionComponent item2 in list4)
					{
						if (!dictionary.TryGetValue(item2.PrimaryPartId, out var value) || string.IsNullOrEmpty(value))
						{
							continue;
						}
						string secondaryPartId = string.Empty;
						if (!string.IsNullOrEmpty(item2.SecondaryPartId))
						{
							if (!dictionary.TryGetValue(item2.SecondaryPartId, out var value2) || string.IsNullOrEmpty(value2))
							{
								continue;
							}
							secondaryPartId = value2;
						}
						HtConnectionComponent htConnectionComponent = LPoMhUqhRGq(item2);
						htConnectionComponent.Id = "COMP:MIRROR:" + Guid.NewGuid().ToString("N").Substring(0, 10);
						htConnectionComponent.PrimaryPartId = value;
						htConnectionComponent.SecondaryPartId = secondaryPartId;
						htConnectionComponent.Origin = CS_0024_003C_003E8__locals20.GNqJkdyO3YH(item2.Origin);
						htConnectionComponent.PartIds = new List<string>();
						htSteelModel_0.Components.Add(htConnectionComponent);
						SteelModelConnectionGenerator.h6oMQPyig3h(htSteelModel_0, htConnectionComponent, double_);
						list5.AddRange(htConnectionComponent.PartIds);
					}
					if (CS_0024_003C_003E8__locals20.FiFJAVbDeUM)
					{
						foreach (HtPart item3 in list3.Where((HtPart p) => string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase)))
						{
							if (dictionary.TryGetValue(item3.Id, out var value3))
							{
								HtPart htPart3 = htSteelModel_0.FindPart(value3);
								if (htPart3 != null && Math.Min(Math.Min(item3.Start.DistanceTo(htPart3.Start), item3.Start.DistanceTo(htPart3.End)), Math.Min(item3.End.DistanceTo(htPart3.Start), item3.End.DistanceTo(htPart3.End))) <= 250.0)
								{
									SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_APEX_SPLICE", item3.Id, htPart3.Id, "VerticalStiffened", null);
								}
							}
						}
					}
				}
				OD8MhKCKpCg(htSteelModel_0);
				return list5;
			}
			throw new InvalidOperationException("Hãy chọn ít nhất 1 cấu kiện (Cột / Kèo / Dầm / Vai cẩu) để lấy đối xứng.");
		}
		return new List<string>();
	}

	public static string iemMh0MglTY(HtSteelModel htSteelModel_0, string string_0, string string_1)
	{
		if (htSteelModel_0 != null)
		{
			HtPart htPart = htSteelModel_0.FindPart(string_0);
			HtPart htPart2 = htSteelModel_0.FindPart(string_1);
			if (htPart == null || htPart2 == null || htPart == htPart2)
			{
				throw new InvalidOperationException("Cần chọn 2 thanh thép khác nhau (Thanh cần cắt/kéo -> Thanh biên làm mốc).");
			}
			if (!M9SMhexQLg7(htPart, out var double_, out var double_2, out var double_3, out var double_4) || !M9SMhexQLg7(htPart2, out var double_5, out var double_6, out var double_7, out var _))
			{
				throw new InvalidOperationException("Không xác định được trục hình học của thanh.");
			}
			double num = htPart.Start.X - htPart2.Start.X;
			double num2 = htPart.Start.Y - htPart2.Start.Y;
			double num3 = htPart.Start.Z - htPart2.Start.Z;
			double num4 = double_ * double_5 + double_2 * double_6 + double_3 * double_7;
			double num5 = double_ * num + double_2 * num2 + double_3 * num3;
			double num6 = double_5 * num + double_6 * num2 + double_7 * num3;
			double num7 = 1.0 - num4 * num4;
			if (Math.Abs(num7) >= 0.0001)
			{
				double num8 = (num4 * num6 - num5) / num7;
				HtPoint3 htPoint = new HtPoint3(Math.Round(htPart.Start.X + double_ * num8, 1), Math.Round(htPart.Start.Y + double_2 * num8, 1), Math.Round(htPart.Start.Z + double_3 * num8, 1));
				bool flag;
				if (((flag = Math.Abs(num8) <= Math.Abs(num8 - double_4)) ? (double_4 - num8) : num8) >= 60.0)
				{
					GysMhquJKoV(htSteelModel_0, htPart);
					if (!flag)
					{
						htPart.End = htPoint;
					}
					else
					{
						htPart.Start = htPoint;
					}
					SteelModelConnectionGenerator.vp6MQTr8koW(htSteelModel_0, new string[2] { htPart.Id, htPart2.Id });
					OD8MhKCKpCg(htSteelModel_0);
					return string.Format(CultureInfo.InvariantCulture, "Đã {0} đầu [{1}] khớp tới [{2}] tại ({3:0}, {4:0}, {5:0}) · L mới = {6:N0} mm.", flag ? ((num8 >= 0.0) ? "cắt ngắn" : "kéo dài") : ((num8 <= double_4) ? "cắt ngắn" : "kéo dài"), htPart.Mark, htPart2.Mark, htPoint.X, htPoint.Y, htPoint.Z, htPart.LengthMm);
				}
				throw new InvalidOperationException("Chiều dài thanh còn lại sau khi cắt/kéo quá ngắn (< 60 mm).");
			}
			throw new InvalidOperationException("Hai thanh đang song song với nhau nên không thể tìm giao điểm cắt/kéo.");
		}
		throw new ArgumentNullException("model");
	}

	public static int E0DMh26XJ9o(HtSteelModel htSteelModel_0, IEnumerable<string> ienumerable_0)
	{
		if (htSteelModel_0 == null || ienumerable_0 == null)
		{
			return 0;
		}
		List<HtPart> list = (from p in Find(htSteelModel_0, ienumerable_0)
			where p.Kind == HtPartKind.Column || p.Kind == HtPartKind.Beam
			select p).ToList();
		if (list.Count != 0)
		{
			foreach (HtPart item in list)
			{
				GysMhquJKoV(htSteelModel_0, item);
				if (item.Section == null || !(Math.Abs(item.Section.DepthStart - item.Section.DepthEnd) > 0.5))
				{
					HtPoint3 start = item.Start;
					item.Start = item.End;
					item.End = start;
					continue;
				}
				double depthStart = item.Section.DepthStart;
				item.Section.DepthStart = item.Section.DepthEnd;
				item.Section.DepthEnd = depthStart;
				double topFlangeWidthStart = item.Section.TopFlangeWidthStart;
				item.Section.TopFlangeWidthStart = item.Section.TopFlangeWidthEnd;
				item.Section.TopFlangeWidthEnd = topFlangeWidthStart;
				double bottomFlangeWidthStart = item.Section.BottomFlangeWidthStart;
				item.Section.BottomFlangeWidthStart = item.Section.BottomFlangeWidthEnd;
				item.Section.BottomFlangeWidthEnd = bottomFlangeWidthStart;
				item.Section.Name = ProfileName(item.Section);
			}
			SteelModelConnectionGenerator.vp6MQTr8koW(htSteelModel_0, list.Select((HtPart t) => t.Id));
			OD8MhKCKpCg(htSteelModel_0);
			return list.Count;
		}
		return 0;
	}

	public static List<string> r8wMhfVYI25(HtSteelModel htSteelModel_0, HtISection htISection_0, HtISection htISection_1, bool bool_0, out int int_0, out int int_1)
	{
		int_0 = 0;
		int_1 = 0;
		if (htSteelModel_0 != null)
		{
			List<double> list = Aw6Mhu6NJ4C(htSteelModel_0);
			List<double> list2 = IIqMh16wM8L(htSteelModel_0);
			if (list.Count < 2 || list2.Count < 2)
			{
				throw new InvalidOperationException("Cần ít nhất 2 trục X và 2 trục Y để rải thanh chống dọc và ty giằng.");
			}
			double num = list[0];
			double num2 = list[list.Count - 1];
			double uD5JAUp0wyV = 0.5 * (num + num2);
			List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && p.Role == "Column").ToList();
			List<HtPart> list4 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Beam && p.Role == "Rafter").ToList();
			double num3 = ((list3.Count <= 0) ? 8000.0 : list3.Max((HtPart c) => Math.Max(c.Start.Z, c.End.Z)));
			double num4 = ((list4.Count <= 0) ? (num3 + (num2 - num) * 0.05) : list4.Max((HtPart r) => Math.Max(r.Start.Z, r.End.Z)));
			List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "TieStrut", StringComparison.OrdinalIgnoreCase)).ToList();
			List<string> list5 = new List<string>();
			(double, double, string)[] array = new (double, double, string)[3]
			{
				(num, num3 - 120.0, "TC1"),
				(num2, num3 - 120.0, "TC1"),
				(uD5JAUp0wyV, num4 - 150.0, "TC2")
			};
			for (int num5 = 0; num5 < list2.Count - 1; num5++)
			{
				double k0JJACUbdLR = list2[num5];
				double HH1JAitMrjU = list2[num5 + 1];
				if (!(HH1JAitMrjU - k0JJACUbdLR >= 500.0))
				{
					continue;
				}
				(double, double, string)[] array2 = array;
				for (int num6 = 0; num6 < array2.Length; num6++)
				{
					(double, double, string) O2YJAMONfdS = array2[num6];
					if (source.Any((HtPart s) => !(Math.Abs(0.5 * (s.Start.X + s.End.X) - O2YJAMONfdS.Item1) >= 350.0) && Math.Abs(0.5 * (s.Start.Y + s.End.Y) - 0.5 * (k0JJACUbdLR + HH1JAitMrjU)) < 400.0))
					{
						continue;
					}
					string text = rC4MhBLd3SS(htSteelModel_0, new HtPoint3(O2YJAMONfdS.Item1, k0JJACUbdLR, O2YJAMONfdS.Item2), new HtPoint3(O2YJAMONfdS.Item1, HH1JAitMrjU, O2YJAMONfdS.Item2), htISection_0, "TieStrut", O2YJAMONfdS.Item3, 0.0, HtSectionAnchor.Center);
					list5.Add(text);
					int_0++;
					if (bool_0)
					{
						HtPart htPart = list3.FirstOrDefault((HtPart c) => !(Math.Abs(c.Start.X - O2YJAMONfdS.Item1) >= 350.0) && Math.Abs(c.Start.Y - k0JJACUbdLR) < 350.0);
						if (htPart != null)
						{
							SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_TIESTRUT_CONN", htPart.Id, text, "EndPlate", null);
						}
					}
				}
			}
			List<HtPart> list6 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase)).ToList();
			if (list6.Count == 0 && list4.Count >= 2)
			{
				HtISection htISection_2 = BroMh78v835("XG-Z200x65x20x2.0", htISection_0.Material ?? "Q355", 200.0, 200.0, 65.0, 2.0, 2.0);
				for (int num7 = 0; num7 < list2.Count - 1; num7++)
				{
					double UrDJAjkxtnC = list2[num7];
					double w3FJANE1rAw = list2[num7 + 1];
					List<HtPart> list7 = (from r in list4
						where !(Math.Abs(r.Start.Y - UrDJAjkxtnC) >= 350.0) && Math.Abs(r.End.Y - UrDJAjkxtnC) < 350.0
						orderby Math.Min(r.Start.X, r.End.X)
						select r).ToList();
					List<HtPart> list8 = (from r in list4
						where !(Math.Abs(r.Start.Y - w3FJANE1rAw) >= 350.0) && Math.Abs(r.End.Y - w3FJANE1rAw) < 350.0
						orderby Math.Min(r.Start.X, r.End.X)
						select r).ToList();
					int num8 = Math.Min(list7.Count, list8.Count);
					for (int num9 = 0; num9 < num8; num9++)
					{
						List<string> collection = wm4MhhvZT9T(htSteelModel_0, list7[num9], list8[num9], 1350.0, 250.0, 250.0, htISection_2, "Purlin", "XG-M");
						list5.AddRange(collection);
					}
				}
				list6 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase)).ToList();
			}
			List<HtPart> source2 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase)).ToList();
			IEnumerable<IGrouping<string, HtPart>> enumerable = list6.GroupBy((HtPart p) =>
			{
				double num11 = Math.Round(0.5 * (p.Start.Y + p.End.Y) / 200.0) * 200.0;
				return string.Concat(p.Role + ":" + ((0.5 * (p.Start.X + p.End.X) > uD5JAUp0wyV + 100.0) ? "R" : "L"), ":", num11.ToString("0", CultureInfo.InvariantCulture));
			});
			double[] array3 = new double[2]
			{
				1.0 / 3.0,
				2.0 / 3.0
			};
			foreach (IGrouping<string, HtPart> item2 in enumerable)
			{
				List<HtPart> list9 = item2.OrderBy((HtPart p) => string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase) ? (0.5 * (p.Start.Z + p.End.Z)) : Math.Abs(0.5 * (p.Start.X + p.End.X) - uD5JAUp0wyV)).ToList();
				if (list9.Count < 2)
				{
					continue;
				}
				for (int num10 = 0; num10 < list9.Count - 1; num10++)
				{
					HtPart htPart2 = list9[num10];
					HtPart htPart3 = list9[num10 + 1];
					HtPoint3 htPoint = ((htPart2.Start.Y > htPart2.End.Y) ? htPart2.End : htPart2.Start);
					HtPoint3 htPoint2 = ((htPart2.Start.Y > htPart2.End.Y) ? htPart2.Start : htPart2.End);
					HtPoint3 htPoint3 = ((htPart3.Start.Y > htPart3.End.Y) ? htPart3.End : htPart3.Start);
					HtPoint3 htPoint4 = ((htPart3.Start.Y > htPart3.End.Y) ? htPart3.Start : htPart3.End);
					double[] array4 = array3;
					foreach (double double_ in array4)
					{
						HtPoint3 htPoint5 = new HtPoint3(B3KMhls7MBY(htPoint.X, htPoint2.X, double_), B3KMhls7MBY(htPoint.Y, htPoint2.Y, double_), B3KMhls7MBY(htPoint.Z, htPoint2.Z, double_));
						HtPoint3 htPoint6 = new HtPoint3(B3KMhls7MBY(htPoint3.X, htPoint4.X, double_), B3KMhls7MBY(htPoint3.Y, htPoint4.Y, double_), B3KMhls7MBY(htPoint3.Z, htPoint4.Z, double_));
						if (htPoint5.DistanceTo(htPoint6) >= 120.0 && !(htPoint5.DistanceTo(htPoint6) > 3500.0))
						{
							HtPoint3 sGmJATGIKL2 = new HtPoint3(0.5 * (htPoint5.X + htPoint6.X), 0.5 * (htPoint5.Y + htPoint6.Y), 0.5 * (htPoint5.Z + htPoint6.Z));
							if (!source2.Any((HtPart sr) => new HtPoint3(0.5 * (sr.Start.X + sr.End.X), 0.5 * (sr.Start.Y + sr.End.Y), 0.5 * (sr.Start.Z + sr.End.Z)).DistanceTo(sGmJATGIKL2) < 150.0))
							{
								string item = rC4MhBLd3SS(htSteelModel_0, htPoint5, htPoint6, htISection_1, "SagRod", "TG1", 0.0, HtSectionAnchor.Center);
								list5.Add(item);
								int_1++;
							}
						}
					}
				}
			}
			if (list5.Count > 0)
			{
				OD8MhKCKpCg(htSteelModel_0);
			}
			return list5;
		}
		return new List<string>();
	}

	public static List<string> i84MhIwHarL(HtSteelModel htSteelModel_0, IEnumerable<string>? selectedPartIds, double double_0, double double_1, HtISection htISection_0, HtISection htISection_1, bool bool_0 = true)
	{
		if (htSteelModel_0 != null)
		{
			HashSet<string> Nb6JAZ5h3qo = new HashSet<string>(selectedPartIds ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
			List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => Nb6JAZ5h3qo.Contains(p.Id) && p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
			if (list.Count < 2)
			{
				list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
			}
			if (list.Count != 0)
			{
				List<double> list2 = Aw6Mhu6NJ4C(htSteelModel_0);
				double num = ((list2.Count < 2) ? list.Average((HtPart c) => c.Start.X) : (0.5 * (list2[0] + list2[list2.Count - 1])));
				double val = ((double_0 <= 1000.0) ? 5200.0 : double_0);
				double num2 = Math.Max(450.0, double_1);
				List<string> list3 = new List<string>();
				List<(double, double, double)> list4 = new List<(double, double, double)>();
				foreach (HtPart PYvJARAy1o1 in list)
				{
					double num3 = Math.Max(PYvJARAy1o1.Start.Z, PYvJARAy1o1.End.Z);
					double num4 = Math.Min(PYvJARAy1o1.Start.Z, PYvJARAy1o1.End.Z);
					double lOHJAJZaWME = Math.Min(num3 - 900.0, Math.Max(num4 + 1800.0, val));
					double num5 = ((PYvJARAy1o1.Start.X > num) ? (-1.0) : 1.0);
					double double_2 = ((num3 - num4 <= 100.0) ? 0.65 : ((lOHJAJZaWME - num4) / (num3 - num4)));
					double num6 = ((PYvJARAy1o1.Section == null) ? 550.0 : B3KMhls7MBY(PYvJARAy1o1.Section.DepthStart, PYvJARAy1o1.Section.DepthEnd, double_2));
					double orXJADhQyRj = PYvJARAy1o1.Start.X + num5 * ((PYvJARAy1o1.Anchor != HtSectionAnchor.Center) ? 0.0 : (num6 * 0.5));
					double x = orXJADhQyRj + num5 * num2;
					if (!htSteelModel_0.Parts.Any((HtPart p) => string.Equals(p.Mark, "VC1", StringComparison.OrdinalIgnoreCase) && !(Math.Abs(p.Start.Y - PYvJARAy1o1.Start.Y) >= 250.0) && Math.Abs(p.Start.Z - lOHJAJZaWME) < 350.0 && Math.Abs(p.Start.X - orXJADhQyRj) < 400.0))
					{
						HtISection htISection_2 = BroMh78v835("VC-I-(450-260)x220x8x12", htISection_0.Material ?? "Q355", 450.0, 260.0, Math.Max(180.0, htISection_0.TopFlangeWidthStart), Math.Max(8.0, htISection_0.WebThickness), Math.Max(12.0, htISection_0.TopFlangeThickness));
						string item = rC4MhBLd3SS(htSteelModel_0, new HtPoint3(orXJADhQyRj, PYvJARAy1o1.Start.Y, lOHJAJZaWME), new HtPoint3(x, PYvJARAy1o1.Start.Y, lOHJAJZaWME), htISection_2, "CraneBeam", "VC1");
						list3.Add(item);
					}
					double item2 = orXJADhQyRj + num5 * (num2 * 0.72);
					list4.Add((item2, PYvJARAy1o1.Start.Y, lOHJAJZaWME));
				}
				if (bool_0 && list4.Count >= 2)
				{
					double num7 = Math.Max(300.0, htISection_1.DepthStart);
					foreach (IGrouping<double, (double, double, double)> item4 in list4.GroupBy(((double XSeat, double Y, double ZTop) s) => Math.Round(s.XSeat / 500.0) * 500.0))
					{
						List<(double, double, double)> list5 = item4.OrderBy(((double XSeat, double Y, double ZTop) s) => s.Y).ToList();
						for (int num8 = 0; num8 < list5.Count - 1; num8++)
						{
							(double, double, double) RnWJAvdFlce = list5[num8];
							(double, double, double) YGSJABGurxx = list5[num8 + 1];
							if (YGSJABGurxx.Item2 - RnWJAvdFlce.Item2 >= 500.0 && !htSteelModel_0.Parts.Any((HtPart p) => string.Equals(p.Role, "CraneBeam", StringComparison.OrdinalIgnoreCase) && string.Equals(p.Mark, "DCT1", StringComparison.OrdinalIgnoreCase) && Math.Abs(0.5 * (p.Start.X + p.End.X) - RnWJAvdFlce.Item1) < 400.0 && Math.Abs(0.5 * (p.Start.Y + p.End.Y) - 0.5 * (RnWJAvdFlce.Item2 + YGSJABGurxx.Item2)) < 400.0))
							{
								string item3 = rC4MhBLd3SS(htSteelModel_0, new HtPoint3(RnWJAvdFlce.Item1, RnWJAvdFlce.Item2, RnWJAvdFlce.Item3 + num7), new HtPoint3(YGSJABGurxx.Item1, YGSJABGurxx.Item2, YGSJABGurxx.Item3 + num7), htISection_1, "CraneBeam", "DCT1");
								list3.Add(item3);
							}
						}
					}
				}
				if (list3.Count > 0)
				{
					OD8MhKCKpCg(htSteelModel_0);
				}
				return list3;
			}
			throw new InvalidOperationException("Chưa có Cột chính nào trong mô hình để gắn Vai cẩu và Dầm cầu trục.");
		}
		return new List<string>();
	}

	public static HtConstructionLine qqAMhy72GAm(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, double double_0 = 600.0, string? label = null)
	{
		if (htSteelModel_0 == null)
		{
			throw new ArgumentNullException("model");
		}
		double num = htPoint3_1.X - htPoint3_0.X;
		double num2 = htPoint3_1.Y - htPoint3_0.Y;
		double num3 = htPoint3_1.Z - htPoint3_0.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (num4 >= 1.0)
		{
			double num5 = num / num4;
			double num6 = num2 / num4;
			double num7 = num3 / num4;
			double num8 = Math.Max(0.0, double_0);
			HtPoint3 start = new HtPoint3(Math.Round(htPoint3_0.X - num5 * num8, 1), Math.Round(htPoint3_0.Y - num6 * num8, 1), Math.Round(htPoint3_0.Z - num7 * num8, 1));
			HtPoint3 end = new HtPoint3(Math.Round(htPoint3_1.X + num5 * num8, 1), Math.Round(htPoint3_1.Y + num6 * num8, 1), Math.Round(htPoint3_1.Z + num7 * num8, 1));
			int num9 = Enumerable.Count(htSteelModel_0.ConstructionLines, (HtConstructionLine c) => string.Equals(c.Kind, "Line", StringComparison.OrdinalIgnoreCase)) + 1;
			HtConstructionLine htConstructionLine = new HtConstructionLine
			{
				Id = mGPMhaUtvCx("CL"),
				Kind = "Line",
				Start = start,
				End = end,
				Label = (string.IsNullOrWhiteSpace(label) ? ("TC-" + num9.ToString(CultureInfo.InvariantCulture)) : label.Trim())
			};
			htSteelModel_0.ConstructionLines.Add(htConstructionLine);
			OD8MhKCKpCg(htSteelModel_0);
			return htConstructionLine;
		}
		throw new InvalidOperationException("Hai điểm đường tham chiếu trùng nhau.");
	}

	public static HtConstructionLine MnbMhSPxD33(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtPoint3 htPoint3_2, double double_0, string? label = null)
	{
		if (htSteelModel_0 == null)
		{
			throw new ArgumentNullException("model");
		}
		double num = htPoint3_1.X - htPoint3_0.X;
		double num2 = htPoint3_1.Y - htPoint3_0.Y;
		double num3 = htPoint3_1.Z - htPoint3_0.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (!(num4 >= 1.0))
		{
			throw new InvalidOperationException("Đoạn chuẩn để offset quá ngắn.");
		}
		num /= num4;
		num2 /= num4;
		num3 /= num4;
		double num5 = htPoint3_2.X - htPoint3_0.X;
		double num6 = htPoint3_2.Y - htPoint3_0.Y;
		double num7 = htPoint3_2.Z - htPoint3_0.Z;
		double num8 = num5 * num + num6 * num2 + num7 * num3;
		double num9 = num5 - num8 * num;
		double num10 = num6 - num8 * num2;
		double num11 = num7 - num8 * num3;
		double num12 = Math.Sqrt(num9 * num9 + num10 * num10 + num11 * num11);
		if (num12 < 0.001)
		{
			if (Math.Abs(num3) >= 0.9)
			{
				num9 = 1.0;
				num10 = 0.0;
				num11 = 0.0;
				num12 = 1.0;
			}
			else
			{
				num9 = 0.0;
				num10 = 0.0;
				num11 = 1.0;
				num12 = 1.0;
			}
		}
		num9 /= num12;
		num10 /= num12;
		num11 /= num12;
		double num13 = ((Math.Abs(double_0) <= 0.5) ? num12 : Math.Abs(double_0));
		HtPoint3 htPoint3_3 = new HtPoint3(Math.Round(htPoint3_0.X + num9 * num13, 1), Math.Round(htPoint3_0.Y + num10 * num13, 1), Math.Round(htPoint3_0.Z + num11 * num13, 1));
		HtPoint3 htPoint3_4 = new HtPoint3(Math.Round(htPoint3_1.X + num9 * num13, 1), Math.Round(htPoint3_1.Y + num10 * num13, 1), Math.Round(htPoint3_1.Z + num11 * num13, 1));
		string label2 = ((!string.IsNullOrWhiteSpace(label)) ? label : string.Format(CultureInfo.InvariantCulture, "TC+{0:0}", num13));
		return qqAMhy72GAm(htSteelModel_0, htPoint3_3, htPoint3_4, 400.0, label2);
	}

	public static HtConstructionLine jP3MhWV49wy(HtSteelModel htSteelModel_0, HtPoint3 htPoint3_0, double double_0, HtPoint3 htPoint3_1, string? label = null)
	{
		if (htSteelModel_0 == null)
		{
			throw new ArgumentNullException("model");
		}
		double num = Math.Max(50.0, Math.Round(double_0, 1));
		int num2 = Enumerable.Count(htSteelModel_0.ConstructionLines, (HtConstructionLine c) => string.Equals(c.Kind, "Circle", StringComparison.OrdinalIgnoreCase)) + 1;
		HtConstructionLine htConstructionLine = new HtConstructionLine
		{
			Id = mGPMhaUtvCx("CC"),
			Kind = "Circle",
			Start = htPoint3_0,
			End = new HtPoint3(htPoint3_0.X + num, htPoint3_0.Y, htPoint3_0.Z),
			RadiusMm = num,
			Normal = htPoint3_1,
			Label = ((!string.IsNullOrWhiteSpace(label)) ? label.Trim() : string.Format(CultureInfo.InvariantCulture, "R={0:0} (C{1})", num, num2))
		};
		htSteelModel_0.ConstructionLines.Add(htConstructionLine);
		OD8MhKCKpCg(htSteelModel_0);
		return htConstructionLine;
	}

	public static bool qIgMh85fcn2(HtSteelModel htSteelModel_0, string string_0)
	{
		if (htSteelModel_0 == null || string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		int num = htSteelModel_0.ConstructionLines.RemoveAll((HtConstructionLine c) => string.Equals(c.Id, string_0, StringComparison.Ordinal));
		if (num > 0)
		{
			OD8MhKCKpCg(htSteelModel_0);
		}
		return num > 0;
	}

	public static int XU8Mh5u2EYy(HtSteelModel htSteelModel_0)
	{
		if (htSteelModel_0 != null)
		{
			int count = htSteelModel_0.ConstructionLines.Count;
			htSteelModel_0.ConstructionLines.Clear();
			if (count > 0)
			{
				OD8MhKCKpCg(htSteelModel_0);
			}
			return count;
		}
		return 0;
	}

	private static List<double> Aw6Mhu6NJ4C(HtSteelModel htSteelModel_0)
	{
		return (from x in (from g in htSteelModel_0.Grids
				where !(Math.Abs(g.End.X - g.Start.X) >= 10.0) && Math.Abs(g.End.Y - g.Start.Y) > 100.0
				select Math.Round(g.Start.X, 1)).Distinct()
			orderby x
			select x).ToList();
	}

	private static List<double> IIqMh16wM8L(HtSteelModel htSteelModel_0)
	{
		return (from y in (from g in htSteelModel_0.Grids
				where !(Math.Abs(g.End.Y - g.Start.Y) >= 10.0) && Math.Abs(g.End.X - g.Start.X) > 100.0
				select Math.Round(g.Start.Y, 1)).Distinct()
			orderby y
			select y).ToList();
	}

	public static HtISection BroMh78v835(string string_0, string string_1, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		return new HtISection
		{
			Name = string_0,
			Material = string_1,
			DepthStart = double_0,
			DepthEnd = double_1,
			TopFlangeWidthStart = double_2,
			TopFlangeWidthEnd = double_2,
			BottomFlangeWidthStart = double_2,
			BottomFlangeWidthEnd = double_2,
			WebThickness = double_3,
			TopFlangeThickness = double_4,
			BottomFlangeThickness = double_4
		};
	}

	private static HtISection Sk1MhORQkHX(HtISection? s)
	{
		if (s == null)
		{
			return BroMh78v835("I-400x200x8x12", "Q355", 400.0, 400.0, 200.0, 8.0, 12.0);
		}
		return new HtISection
		{
			Name = s.Name,
			Material = s.Material,
			DepthStart = s.DepthStart,
			DepthEnd = s.DepthEnd,
			TopFlangeWidthStart = s.TopFlangeWidthStart,
			TopFlangeWidthEnd = s.TopFlangeWidthEnd,
			BottomFlangeWidthStart = s.BottomFlangeWidthStart,
			BottomFlangeWidthEnd = s.BottomFlangeWidthEnd,
			WebThickness = s.WebThickness,
			TopFlangeThickness = s.TopFlangeThickness,
			BottomFlangeThickness = s.BottomFlangeThickness
		};
	}

	private static IEnumerable<HtPart> Find(HtSteelModel model, IEnumerable<string> partIds)
	{
		HashSet<string> FvOJA2yYkQD = new HashSet<string>(partIds ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
		return model.Parts.Where((HtPart p) => FvOJA2yYkQD.Contains(p.Id));
	}

	private static void GysMhquJKoV(HtSteelModel htSteelModel_0, HtPart htPart_0)
	{
		if (!string.IsNullOrEmpty(htPart_0.SourceId))
		{
			htPart_0.SourceId = string.Empty;
			if (!htSteelModel_0.DetachedPartIds.Contains(htPart_0.Id))
			{
				htSteelModel_0.DetachedPartIds.Add(htPart_0.Id);
			}
		}
	}

	private static HtPoint3 Offset(HtPoint3 p, double dx, double dy, double dz)
	{
		return new HtPoint3(p.X + dx, p.Y + dy, p.Z + dz);
	}

	private static HtPart ywLMhgfBRxG(HtPart htPart_0)
	{
		return JsonConvert.DeserializeObject<HtPart>(JsonConvert.SerializeObject(htPart_0)) ?? throw new InvalidOperationException("Không sao chép được part " + htPart_0.Id);
	}

	private static string mGPMhaUtvCx(string string_0)
	{
		return string_0 + ":" + Guid.NewGuid().ToString("N").Substring(0, 12);
	}

	private static void OD8MhKCKpCg(HtSteelModel htSteelModel_0)
	{
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
	}

	private static double S6SMhEFFQRF(double double_0, string string_0)
	{
		if (double.IsNaN(double_0) || double_0 <= 0.0)
		{
			throw new ArgumentOutOfRangeException(string_0, string_0 + " phải lớn hơn 0.");
		}
		return double_0;
	}

	private static string N(double v)
	{
		return v.ToString("0.#", CultureInfo.InvariantCulture);
	}

	internal static bool i1rFYPQ55JgrsF2srYyL()
	{
		return QPy2LlQ58p9EkuCYP3SO == null;
	}
}
