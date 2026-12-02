using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemModelEditHelper
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public HtFemEngine J15GmEOw51o;

		public double WRRGm4FvARr;

		public double a8vGmo2gp7Z;

		public double xOkGmkmZRpD;

		public double IQwGmAQbrlH;

		private static _003C_003Ec__DisplayClass19_0 bAePGIIWo9Yj7JPkFyIw;

		internal double cO8GmKgh3J6(double zVal)
		{
			if (J15GmEOw51o.Levels.Count != 0)
			{
				HtLevel htLevel = J15GmEOw51o.Levels.OrderBy((HtLevel l) => Math.Abs(l.Elevation - zVal)).First();
				if (!(Math.Abs(htLevel.Elevation - zVal) > 0.05))
				{
					return htLevel.Elevation;
				}
				return zVal;
			}
			return zVal;
		}

		internal static bool nn6pKQIWkPPkqsyaOsAc()
		{
			return bAePGIIWo9Yj7JPkFyIw == null;
		}
	}

	private static object ck9c5S6FVPfGx7cyCWA9;

	private static string F(double v)
	{
		return v.ToString("0.###", CultureInfo.InvariantCulture);
	}

	public static double mDWNyjNb8bM(HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0)
	{
		return yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_0)?.Elevation ?? ((double)int_0 * 3.42);
	}

	public static int fWhNyNQ510n(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, out bool bool_0)
	{
		bool_0 = false;
		if (yju4XAN5B8vaWQyoLta7_0.Levels.Count != 0)
		{
			HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => Math.Abs(l.Elevation - double_0)).First();
			if (Math.Abs(htLevel.Elevation - double_0) > 0.05)
			{
				return ((from l in yju4XAN5B8vaWQyoLta7_0.Levels
					where l.Elevation <= double_0
					orderby l.Elevation descending
					select l).FirstOrDefault() ?? yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => l.Elevation).First()).StoryIndex;
			}
			bool_0 = true;
			return htLevel.StoryIndex;
		}
		return (int)Math.Round(double_0 / 3.42);
	}

	public static HtNode? ewiNycSwZQ6(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2)
	{
		HtNode result = null;
		double num = double.MaxValue;
		foreach (HtNode node in yju4XAN5B8vaWQyoLta7_0.Nodes)
		{
			double num2 = Math.Abs(node.X - double_0);
			double num3 = Math.Abs(node.Y - double_1);
			double num4 = Math.Abs(node.Z - double_2);
			if (!(num2 > 0.02) && !(num3 > 0.02) && !(num4 > 0.05))
			{
				double num5 = num2 * num2 + num3 * num3 + num4 * num4;
				if (num5 < num)
				{
					num = num5;
					result = node;
				}
			}
		}
		return result;
	}

	public static HtNode? WE1NyTKSbyC(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, int int_0)
	{
		HtNode htNode = ewiNycSwZQ6(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, mDWNyjNb8bM(yju4XAN5B8vaWQyoLta7_0, int_0));
		if (htNode == null)
		{
			return (from n in yju4XAN5B8vaWQyoLta7_0.Nodes
				where n.Story == int_0 && Math.Abs(n.X - double_0) <= 0.02 && Math.Abs(n.Y - double_1) <= 0.02
				orderby (n.X - double_0) * (n.X - double_0) + (n.Y - double_1) * (n.Y - double_1)
				select n).FirstOrDefault();
		}
		return htNode;
	}

	private static HtNode gckNy3JPYKa(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2, int int_0)
	{
		HtNode htNode = new HtNode((yju4XAN5B8vaWQyoLta7_0.Nodes.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.Nodes.Max((HtNode n) => n.Id) + 1), Math.Round(double_0, 3), Math.Round(double_1, 3), Math.Round(double_2, 3), int_0, 0.0, 0.0);
		yju4XAN5B8vaWQyoLta7_0.Nodes.Add(htNode);
		return htNode;
	}

	public static HtNode R24NyZQWngx(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2, int? nullable_0 = null)
	{
		bool bool_;
		return ewiNycSwZQ6(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_2) ?? gckNy3JPYKa(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_2, nullable_0 ?? fWhNyNQ510n(yju4XAN5B8vaWQyoLta7_0, double_2, out bool_));
	}

	private static HtBeam? r1BNyP5YTBg(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtNode htNode_0, HtNode htNode_1)
	{
		return yju4XAN5B8vaWQyoLta7_0.Beams.FirstOrDefault((HtBeam x) =>
		{
			if ((x.N1 == htNode_0 && x.N2 == htNode_1) || (x.N1 == htNode_1 && x.N2 == htNode_0))
			{
				return true;
			}
			if (x.N1 == null || x.N2 == null)
			{
				return false;
			}
			if (x.N1.Id == htNode_0.Id && x.N2.Id == htNode_1.Id)
			{
				return true;
			}
			return x.N1.Id == htNode_1.Id && x.N2.Id == htNode_0.Id;
		});
	}

	private static string? Sf3NyRcgU3Y(HtSectionCatalogItem? htSectionCatalogItem_0, string what)
	{
		if (htSectionCatalogItem_0 == null)
		{
			return "Chua co tiet dien cho " + what + ".";
		}
		if (FemMaterialLibrary.IsSlab(htSectionCatalogItem_0) || FemMaterialLibrary.tDTNIhvDKXO(htSectionCatalogItem_0))
		{
			return $"'{htSectionCatalogItem_0.SectionName}' la tiet dien {(FemMaterialLibrary.IsSlab(htSectionCatalogItem_0) ? "san" : "vach")}, khong dung duoc cho {what}.";
		}
		return null;
	}

	private static string? I2iNyJsWJkC(HtSectionCatalogItem? htSectionCatalogItem_0)
	{
		if (htSectionCatalogItem_0 != null)
		{
			if (FemMaterialLibrary.tDTNIhvDKXO(htSectionCatalogItem_0) || FemMaterialLibrary.IsSlab(htSectionCatalogItem_0))
			{
				if (htSectionCatalogItem_0.DepthH > 10.0)
				{
					return null;
				}
				return "Chieu day vach " + F(htSectionCatalogItem_0.DepthH) + " mm khong hop le.";
			}
			return "'" + htSectionCatalogItem_0.SectionName + "' khong phai tiet dien vach / tam.";
		}
		return "Chua co tiet dien cho vach.";
	}

	public static FemModelEditResult cZ5NyDdXkoo(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtNode htNode_0, HtNode htNode_1, HtSectionCatalogItem htSectionCatalogItem_0, int? nullable_0 = null, string? name = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		string text = Sf3NyRcgU3Y(htSectionCatalogItem_0, "dầm");
		if (text == null)
		{
			if (htNode_0 == htNode_1 || htNode_0.Id == htNode_1.Id)
			{
				return femModelEditResult.Fail("Hai đầu dầm trùng nhau.");
			}
			double num = htNode_1.X - htNode_0.X;
			double num2 = htNode_1.Y - htNode_0.Y;
			double num3 = htNode_1.Z - htNode_0.Z;
			double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			if (num4 >= 0.1)
			{
				HtBeam htBeam = r1BNyP5YTBg(yju4XAN5B8vaWQyoLta7_0, htNode_0, htNode_1);
				if (htBeam == null)
				{
					int id = ((yju4XAN5B8vaWQyoLta7_0.Beams.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.Beams.Max((HtBeam b) => b.Id) + 1));
					HtBeam htBeam2 = new HtBeam
					{
						Id = id,
						Name = ((!string.IsNullOrWhiteSpace(name)) ? name.Trim() : ("B" + id.ToString(CultureInfo.InvariantCulture))),
						N1 = htNode_0,
						N2 = htNode_1,
						Story = (nullable_0 ?? Math.Max(htNode_0.Story, htNode_1.Story)),
						Dir = ((Math.Abs(num) < Math.Abs(num2)) ? "Y" : "X"),
						L = num4
					};
					yju4XAN5B8vaWQyoLta7_0.Beams.Add(htBeam2);
					FemMaterialLibrary.Assign(yju4XAN5B8vaWQyoLta7_0, htBeam2, htSectionCatalogItem_0);
					femModelEditResult.Beams.Add(htBeam2);
					return femModelEditResult;
				}
				return femModelEditResult.C1qNyUbHvpu("Đã có dầm " + htBeam.Name + " giữa 2 điểm này.");
			}
			return femModelEditResult.Fail($"Dầm quá ngắn ({F(num4)} m, tối thiểu {F(0.1)} m).");
		}
		return femModelEditResult.Fail(text);
	}

	public static HtBeam? LCqNybpXbi8(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2, double double_3, int int_0)
	{
		HtNode htNode = WE1NyTKSbyC(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, int_0);
		HtNode htNode2 = WE1NyTKSbyC(yju4XAN5B8vaWQyoLta7_0, double_2, double_3, int_0);
		if (htNode == null || htNode2 == null || htNode == htNode2)
		{
			return null;
		}
		return r1BNyP5YTBg(yju4XAN5B8vaWQyoLta7_0, htNode, htNode2);
	}

	public static FemModelEditResult EYpNyvtJVBY(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2, double double_3, int int_0, HtSectionCatalogItem htSectionCatalogItem_0, string? name = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		string text = Sf3NyRcgU3Y(htSectionCatalogItem_0, "dầm");
		if (text != null)
		{
			return femModelEditResult.Fail(text);
		}
		HtNode htNode = WE1NyTKSbyC(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, int_0);
		HtNode htNode2 = WE1NyTKSbyC(yju4XAN5B8vaWQyoLta7_0, double_2, double_3, int_0);
		if (htNode == null || htNode2 == null || htNode != htNode2)
		{
			double num = Math.Sqrt((double_2 - double_0) * (double_2 - double_0) + (double_3 - double_1) * (double_3 - double_1));
			if (!(num < 0.1))
			{
				if (htNode != null && htNode2 != null)
				{
					HtBeam htBeam = r1BNyP5YTBg(yju4XAN5B8vaWQyoLta7_0, htNode, htNode2);
					if (htBeam != null)
					{
						return femModelEditResult.C1qNyUbHvpu("Đã có dầm " + htBeam.Name + " giữa 2 điểm này.");
					}
				}
				double double_4 = mDWNyjNb8bM(yju4XAN5B8vaWQyoLta7_0, int_0);
				if (htNode == null)
				{
					htNode = gckNy3JPYKa(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_4, int_0);
				}
				if (htNode2 == null)
				{
					htNode2 = gckNy3JPYKa(yju4XAN5B8vaWQyoLta7_0, double_2, double_3, double_4, int_0);
				}
				return cZ5NyDdXkoo(yju4XAN5B8vaWQyoLta7_0, htNode, htNode2, htSectionCatalogItem_0, int_0, name);
			}
			return femModelEditResult.Fail($"Dầm quá ngắn ({F(num)} m, tối thiểu {F(0.1)} m).");
		}
		return femModelEditResult.Fail("Hai đầu dầm trùng nhau.");
	}

	public static FemModelEditResult AddBeam(HtFemEngine e, double x1, double y1, double z1, double x2, double y2, double z2, HtSectionCatalogItem section, string? name = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		string text = Sf3NyRcgU3Y(section, "dầm");
		if (text != null)
		{
			return femModelEditResult.Fail(text);
		}
		double num = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1) + (z2 - z1) * (z2 - z1));
		if (num < 0.1)
		{
			return femModelEditResult.Fail($"Dầm quá ngắn ({F(num)} m, tối thiểu {F(0.1)} m).");
		}
		HtNode htNode = ewiNycSwZQ6(e, x1, y1, z1);
		HtNode htNode2 = ewiNycSwZQ6(e, x2, y2, z2);
		if (htNode != null && htNode2 != null)
		{
			if (htNode == htNode2)
			{
				return femModelEditResult.Fail("Hai đầu dầm trùng nhau.");
			}
			HtBeam htBeam = r1BNyP5YTBg(e, htNode, htNode2);
			if (htBeam != null)
			{
				return femModelEditResult.C1qNyUbHvpu("Đã có dầm " + htBeam.Name + " giữa 2 điểm này.");
			}
		}
		int value = fWhNyNQ510n(e, Math.Max(z1, z2), out var bool_);
		if (!bool_ && e.Levels.Count > 0)
		{
			femModelEditResult.Warnings.Add($"Cao độ dầm z = {F(Math.Max(z1, z2))} m không trùng tầng nào — gán vào tầng có chỉ số {value}.");
		}
		bool bool_2;
		if (htNode == null)
		{
			htNode = gckNy3JPYKa(e, x1, y1, z1, fWhNyNQ510n(e, z1, out bool_2));
		}
		if (htNode2 == null)
		{
			htNode2 = gckNy3JPYKa(e, x2, y2, z2, fWhNyNQ510n(e, z2, out bool_2));
		}
		FemModelEditResult other = cZ5NyDdXkoo(e, htNode, htNode2, section, value, name);
		femModelEditResult.Merge(other);
		return femModelEditResult;
	}

	public static FemModelEditResult kDDNyBncNSE(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, HtSectionCatalogItem htSectionCatalogItem_0, string? name = null, int? nullable_0 = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		string text = Sf3NyRcgU3Y(htSectionCatalogItem_0, "dam 3D");
		if (text == null)
		{
			double num = Math.Sqrt((double_3 - double_0) * (double_3 - double_0) + (double_4 - double_1) * (double_4 - double_1) + (double_5 - double_2) * (double_5 - double_2));
			if (num >= 0.1)
			{
				HtNode htNode = ewiNycSwZQ6(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_2);
				HtNode htNode2 = ewiNycSwZQ6(yju4XAN5B8vaWQyoLta7_0, double_3, double_4, double_5);
				if (htNode != null && htNode2 != null)
				{
					if (htNode == htNode2 || htNode.Id == htNode2.Id)
					{
						return femModelEditResult.Fail("Hai dau dam trung nhau.");
					}
					HtBeam htBeam = r1BNyP5YTBg(yju4XAN5B8vaWQyoLta7_0, htNode, htNode2);
					if (htBeam != null)
					{
						return femModelEditResult.C1qNyUbHvpu("Da co dam " + htBeam.Name + " giua 2 diem nay.");
					}
				}
				htNode = R24NyZQWngx(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_2);
				htNode2 = R24NyZQWngx(yju4XAN5B8vaWQyoLta7_0, double_3, double_4, double_5);
				int value = nullable_0 ?? fWhNyNQ510n(yju4XAN5B8vaWQyoLta7_0, Math.Max(double_2, double_5), out var _);
				FemModelEditResult other = cZ5NyDdXkoo(yju4XAN5B8vaWQyoLta7_0, htNode, htNode2, htSectionCatalogItem_0, value, name);
				femModelEditResult.Merge(other);
				return femModelEditResult;
			}
			return femModelEditResult.Fail($"Dam 3D qua ngan ({F(num)} m, toi thieu {F(0.1)} m).");
		}
		return femModelEditResult.Fail(text);
	}

	public static FemModelEditResult AddWall(HtFemEngine e, double x1, double y1, double x2, double y2, double zBottom, double zTop, HtSectionCatalogItem section, string? pierLabel = null, string? spandrelLabel = null, bool autoRestrainBase = true, string? name = null)
	{
		_003C_003Ec__DisplayClass19_0 obj = new _003C_003Ec__DisplayClass19_0();
		obj.J15GmEOw51o = e;
		obj.WRRGm4FvARr = x1;
		obj.a8vGmo2gp7Z = y1;
		obj.xOkGmkmZRpD = x2;
		obj.IQwGmAQbrlH = y2;
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		string text = I2iNyJsWJkC(section);
		if (text != null)
		{
			return femModelEditResult.Fail(text);
		}
		double num = Math.Sqrt((obj.xOkGmkmZRpD - obj.WRRGm4FvARr) * (obj.xOkGmkmZRpD - obj.WRRGm4FvARr) + (obj.IQwGmAQbrlH - obj.a8vGmo2gp7Z) * (obj.IQwGmAQbrlH - obj.a8vGmo2gp7Z));
		if (!(num < 0.1))
		{
			if (!(zTop >= zBottom))
			{
				double num2 = zTop;
				zTop = zBottom;
				zBottom = num2;
				femModelEditResult.Warnings.Add("Cao do chan vach lon hon dinh vach - da doi cho.");
			}
			double num3 = obj.cO8GmKgh3J6(zBottom);
			double num4 = obj.cO8GmKgh3J6(zTop);
			if (num4 - num3 >= 0.1)
			{
				List<double> list = new List<double> { num3 };
				foreach (HtLevel item in obj.J15GmEOw51o.Levels.OrderBy((HtLevel l) => l.Elevation))
				{
					if (item.Elevation > num3 + 0.05 && item.Elevation < num4 - 0.05 && Math.Abs(item.Elevation - list[list.Count - 1]) >= 0.1)
					{
						list.Add(item.Elevation);
					}
				}
				if (Math.Abs(num4 - list[list.Count - 1]) < 0.1)
				{
					list[list.Count - 1] = num4;
				}
				else
				{
					list.Add(num4);
				}
				int num5 = list.Count - 1;
				int num6 = ((obj.J15GmEOw51o.Walls.Count <= 0) ? 1 : (obj.J15GmEOw51o.Walls.Max((HtWall w) => w.Id) + 1));
				string pierLabel2;
				if (string.IsNullOrWhiteSpace(pierLabel))
				{
					pierLabel2 = ((!string.IsNullOrWhiteSpace(name)) ? name.Trim() : ("P" + num6.ToString(CultureInfo.InvariantCulture)));
				}
				else
				{
					pierLabel2 = pierLabel.Trim();
				}
				string spandrelLabel2 = ((!string.IsNullOrWhiteSpace(spandrelLabel)) ? spandrelLabel.Trim() : string.Empty);
				for (int num7 = 0; num7 < num5; num7++)
				{
					_003C_003Ec__DisplayClass19_0 vvrGmzyx5DT = obj;
					double D5MGmpq1VQL = list[num7];
					double D0eGmtXXtVn = list[num7 + 1];
					if (!(D0eGmtXXtVn - D5MGmpq1VQL >= 0.1))
					{
						continue;
					}
					HtWall htWall = vvrGmzyx5DT.J15GmEOw51o.Walls.FirstOrDefault((HtWall w) => ((!(Math.Abs(w.X1 - vvrGmzyx5DT.WRRGm4FvARr) > 0.02) && Math.Abs(w.Y1 - vvrGmzyx5DT.a8vGmo2gp7Z) <= 0.02 && Math.Abs(w.X2 - vvrGmzyx5DT.xOkGmkmZRpD) <= 0.02 && !(Math.Abs(w.Y2 - vvrGmzyx5DT.IQwGmAQbrlH) > 0.02)) || (!(Math.Abs(w.X1 - vvrGmzyx5DT.xOkGmkmZRpD) > 0.02) && Math.Abs(w.Y1 - vvrGmzyx5DT.IQwGmAQbrlH) <= 0.02 && Math.Abs(w.X2 - vvrGmzyx5DT.WRRGm4FvARr) <= 0.02 && Math.Abs(w.Y2 - vvrGmzyx5DT.a8vGmo2gp7Z) <= 0.02)) && Math.Abs(Math.Min(w.ZBot, w.ZTop) - D5MGmpq1VQL) <= 0.05 && Math.Abs(Math.Max(w.ZBot, w.ZTop) - D0eGmtXXtVn) <= 0.05);
					if (htWall == null)
					{
						int num8 = fWhNyNQ510n(vvrGmzyx5DT.J15GmEOw51o, D0eGmtXXtVn, out var bool_);
						R24NyZQWngx(vvrGmzyx5DT.J15GmEOw51o, vvrGmzyx5DT.WRRGm4FvARr, vvrGmzyx5DT.a8vGmo2gp7Z, D5MGmpq1VQL, fWhNyNQ510n(vvrGmzyx5DT.J15GmEOw51o, D5MGmpq1VQL, out bool_));
						R24NyZQWngx(vvrGmzyx5DT.J15GmEOw51o, vvrGmzyx5DT.xOkGmkmZRpD, vvrGmzyx5DT.IQwGmAQbrlH, D5MGmpq1VQL, fWhNyNQ510n(vvrGmzyx5DT.J15GmEOw51o, D5MGmpq1VQL, out bool_));
						R24NyZQWngx(vvrGmzyx5DT.J15GmEOw51o, vvrGmzyx5DT.WRRGm4FvARr, vvrGmzyx5DT.a8vGmo2gp7Z, D0eGmtXXtVn, num8);
						R24NyZQWngx(vvrGmzyx5DT.J15GmEOw51o, vvrGmzyx5DT.xOkGmkmZRpD, vvrGmzyx5DT.IQwGmAQbrlH, D0eGmtXXtVn, num8);
						int id = ((vvrGmzyx5DT.J15GmEOw51o.Walls.Count <= 0) ? 1 : (vvrGmzyx5DT.J15GmEOw51o.Walls.Max((HtWall w) => w.Id) + 1));
						string name2;
						if (string.IsNullOrWhiteSpace(name))
						{
							name2 = "W" + id.ToString(CultureInfo.InvariantCulture);
						}
						else
						{
							name2 = ((num5 <= 1) ? name.Trim() : $"{name.Trim()}_S{num8}");
						}
						HtWall htWall2 = new HtWall
						{
							Id = id,
							Name = name2,
							PierLabel = pierLabel2,
							SpandrelLabel = spandrelLabel2,
							Story = num8,
							X1 = Math.Round(vvrGmzyx5DT.WRRGm4FvARr, 4),
							Y1 = Math.Round(vvrGmzyx5DT.a8vGmo2gp7Z, 4),
							X2 = Math.Round(vvrGmzyx5DT.xOkGmkmZRpD, 4),
							Y2 = Math.Round(vvrGmzyx5DT.IQwGmAQbrlH, 4),
							ZBot = Math.Round(D5MGmpq1VQL, 4),
							ZTop = Math.Round(D0eGmtXXtVn, 4),
							AutoRestrainBase = autoRestrainBase
						};
						FemMaterialLibrary.Assign(vvrGmzyx5DT.J15GmEOw51o, htWall2, section);
						vvrGmzyx5DT.J15GmEOw51o.Walls.Add(htWall2);
						femModelEditResult.Walls.Add(htWall2);
					}
					else
					{
						femModelEditResult.C1qNyUbHvpu($"Da co vach {htWall.Name} tu {F(D5MGmpq1VQL)} m den {F(D0eGmtXXtVn)} m.");
					}
				}
				return femModelEditResult;
			}
			return femModelEditResult.Fail($"Chieu cao vach qua nho ({F(num4 - num3)} m, toi thieu {F(0.1)} m).");
		}
		return femModelEditResult.Fail($"Vach qua ngan ({F(num)} m, toi thieu {F(0.1)} m).");
	}

	public static FemModelEditResult bP4NyGi2m06(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, double double_2, double double_3, HtSectionCatalogItem htSectionCatalogItem_0, double double_4 = 0.0, int? nullable_0 = null, string? name = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		string text = Sf3NyRcgU3Y(htSectionCatalogItem_0, "cột");
		if (text == null)
		{
			if (!(double_3 >= double_2))
			{
				double num = double_3;
				double_3 = double_2;
				double_2 = num;
				femModelEditResult.Warnings.Add("Cao độ chân cột lớn hơn đỉnh cột — đã đổi chỗ.");
			}
			double num2 = double_3 - double_2;
			if (num2 >= 0.1)
			{
				int num3;
				if (!nullable_0.HasValue)
				{
					num3 = fWhNyNQ510n(yju4XAN5B8vaWQyoLta7_0, double_3, out var bool_);
					if (!bool_ && yju4XAN5B8vaWQyoLta7_0.Levels.Count > 0)
					{
						femModelEditResult.Warnings.Add($"Đỉnh cột z = {F(double_3)} m không trùng tầng nào — gán vào tầng có chỉ số {num3}.");
					}
				}
				else
				{
					num3 = nullable_0.Value;
				}
				HtNode CBeGjnnuWdI = ewiNycSwZQ6(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_2);
				HtNode VH8GjstvRuC = ewiNycSwZQ6(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_3);
				HtColumn htColumn = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) =>
				{
					if (c.NBot == null || c.NTop == null)
					{
						return false;
					}
					if (CBeGjnnuWdI != null && VH8GjstvRuC != null && c.NBot == CBeGjnnuWdI && c.NTop == VH8GjstvRuC)
					{
						return true;
					}
					return !(Math.Abs(c.NTop.X - double_0) > 0.02) && Math.Abs(c.NTop.Y - double_1) <= 0.02 && Math.Abs(c.NTop.Z - double_3) <= 0.05 && Math.Abs(c.NBot.Z - double_2) <= 0.05;
				});
				if (htColumn == null)
				{
					if (CBeGjnnuWdI == null)
					{
						CBeGjnnuWdI = gckNy3JPYKa(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_2, (!nullable_0.HasValue) ? fWhNyNQ510n(yju4XAN5B8vaWQyoLta7_0, double_2, out var _) : (nullable_0.Value - 1));
					}
					if (VH8GjstvRuC == null)
					{
						VH8GjstvRuC = gckNy3JPYKa(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, double_3, num3);
					}
					int id = ((yju4XAN5B8vaWQyoLta7_0.Columns.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.Columns.Max((HtColumn c) => c.Id) + 1));
					HtColumn htColumn2 = new HtColumn
					{
						Id = id,
						Name = ((!string.IsNullOrWhiteSpace(name)) ? name.Trim() : ("C" + id.ToString(CultureInfo.InvariantCulture))),
						Story = num3,
						NBot = CBeGjnnuWdI,
						NTop = VH8GjstvRuC,
						L = num2,
						RotationDeg = double_4
					};
					yju4XAN5B8vaWQyoLta7_0.Columns.Add(htColumn2);
					FemMaterialLibrary.Assign(yju4XAN5B8vaWQyoLta7_0, htColumn2, htSectionCatalogItem_0);
					femModelEditResult.Columns.Add(htColumn2);
					return femModelEditResult;
				}
				return femModelEditResult.C1qNyUbHvpu($"Đã có cột {htColumn.Name} tại ({F(double_0)}, {F(double_1)}) từ {F(double_2)} m đến {F(double_3)} m.");
			}
			return femModelEditResult.Fail($"Cột quá ngắn ({F(num2)} m, tối thiểu {F(0.1)} m).");
		}
		return femModelEditResult.Fail(text);
	}

	public static FemModelEditResult mqMNyhOXkpl(HtFemEngine yju4XAN5B8vaWQyoLta7_0, double double_0, double double_1, int int_0, HtSectionCatalogItem htSectionCatalogItem_0, double double_2 = 0.0)
	{
		double num = mDWNyjNb8bM(yju4XAN5B8vaWQyoLta7_0, int_0);
		double num2 = mDWNyjNb8bM(yju4XAN5B8vaWQyoLta7_0, int_0 - 1);
		if (num - num2 >= 0.5)
		{
			if (!yju4XAN5B8vaWQyoLta7_0.Columns.Any((HtColumn c) => c.Story == int_0 && c.NTop != null && Math.Abs(c.NTop.X - double_0) < 0.05 && Math.Abs(c.NTop.Y - double_1) < 0.05))
			{
				return bP4NyGi2m06(yju4XAN5B8vaWQyoLta7_0, double_0, double_1, num2, num, htSectionCatalogItem_0, double_2, int_0);
			}
			return new FemModelEditResult().C1qNyUbHvpu($"Đã có cột tại ({F(double_0)}, {F(double_1)}) ở tầng có chỉ số {int_0}.");
		}
		return new FemModelEditResult().Fail($"Tầng có chỉ số {int_0} không có tầng bên dưới hợp lệ (chiều cao {F(num - num2)} m) — kiểm tra khai báo tầng.");
	}

	private static double oCwNywUGJkL(IList<HtVec> ilist_0)
	{
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			HtVec htVec = ilist_0[i];
			HtVec htVec2 = ilist_0[(i + 1) % ilist_0.Count];
			num += htVec.X * htVec2.Y - htVec2.X * htVec.Y;
		}
		return Math.Abs(num) / 2.0;
	}

	public static FemModelEditResult q9YNyQqpJMp(HtFemEngine yju4XAN5B8vaWQyoLta7_0, IList<HtVec> ilist_0, int int_0, HtSectionCatalogItem htSectionCatalogItem_0, double? nullable_0 = null, double? nullable_1 = null, string? name = null, double? nullable_2 = null)
	{
		FemModelEditResult femModelEditResult = new FemModelEditResult();
		if (htSectionCatalogItem_0 == null || !FemMaterialLibrary.IsSlab(htSectionCatalogItem_0))
		{
			return femModelEditResult.Fail("Sàn cần tiết diện loại sàn (chiều dày + vật liệu).");
		}
		if (htSectionCatalogItem_0.DepthH > 10.0)
		{
			if (ilist_0 == null || ilist_0.Count < 3)
			{
				return femModelEditResult.Fail("Sàn cần ít nhất 3 đỉnh.");
			}
			double g9BGjTy89nI = oCwNywUGJkL(ilist_0);
			if (g9BGjTy89nI >= 0.01)
			{
				double hR7Gj3foinK = nullable_2 ?? mDWNyjNb8bM(yju4XAN5B8vaWQyoLta7_0, int_0);
				double JWdGjxBSfP7 = ilist_0.Min((HtVec p) => p.X);
				double b7lGjmW10Nj = ilist_0.Max((HtVec p) => p.X);
				double UHrGjjPLiYZ = ilist_0.Min((HtVec p) => p.Y);
				double Ap7GjNi9FSn = ilist_0.Max((HtVec p) => p.Y);
				HtSlab htSlab = yju4XAN5B8vaWQyoLta7_0.Slabs.FirstOrDefault((HtSlab s) =>
				{
					if (s.Story != int_0 || !(s.Thickness > 0.01) || !(Math.Abs(s.X1 - JWdGjxBSfP7) <= 0.02) || !(Math.Abs(s.X2 - b7lGjmW10Nj) <= 0.02) || !(Math.Abs(s.Y1 - UHrGjjPLiYZ) <= 0.02) || !(Math.Abs(s.Y2 - Ap7GjNi9FSn) <= 0.02))
					{
						return false;
					}
					if (s.Boundary.Count == 0)
					{
						return ilist_0.Count == 4;
					}
					return s.Boundary.Count == ilist_0.Count && Math.Abs(oCwNywUGJkL(s.Boundary) - g9BGjTy89nI) <= 0.01;
				});
				if (htSlab == null)
				{
					int id = ((yju4XAN5B8vaWQyoLta7_0.Slabs.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.Slabs.Max((HtSlab s) => s.Id) + 1));
					HtSlab htSlab2 = new HtSlab
					{
						Id = id,
						Name = ((!string.IsNullOrWhiteSpace(name)) ? name.Trim() : ("S" + id.ToString(CultureInfo.InvariantCulture))),
						Story = int_0,
						Boundary = ilist_0.Select((HtVec p) => new HtVec(p.X, p.Y, hR7Gj3foinK)).ToList(),
						X1 = JWdGjxBSfP7,
						X2 = b7lGjmW10Nj,
						Y1 = UHrGjjPLiYZ,
						Y2 = Ap7GjNi9FSn
					};
					if (nullable_0.HasValue)
					{
						htSlab2.QDead = nullable_0.Value;
						htSlab2.CaseLoads["SDL"] = nullable_0.Value;
					}
					if (nullable_1.HasValue)
					{
						htSlab2.QLive = nullable_1.Value;
						htSlab2.CaseLoads["LIVE"] = nullable_1.Value;
					}
					yju4XAN5B8vaWQyoLta7_0.Slabs.Add(htSlab2);
					FemMaterialLibrary.Assign(yju4XAN5B8vaWQyoLta7_0, htSlab2, htSectionCatalogItem_0);
					femModelEditResult.Slabs.Add(htSlab2);
					return femModelEditResult;
				}
				return femModelEditResult.C1qNyUbHvpu($"Đã có sàn {htSlab.Name} trùng biên ở tầng có chỉ số {int_0}.");
			}
			return femModelEditResult.Fail("Diện tích sàn quá nhỏ (" + F(g9BGjTy89nI) + " m²) — kiểm tra thứ tự / tọa độ các đỉnh.");
		}
		return femModelEditResult.Fail("Chiều dày sàn " + F(htSectionCatalogItem_0.DepthH) + " mm không hợp lệ.");
	}

	internal static bool ca6mZW6Fn8YNVtVPWyDy()
	{
		return ck9c5S6FVPfGx7cyCWA9 == null;
	}
}
