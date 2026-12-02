using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class EtabsE2kExporter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public CultureInfo OqMG26eg01e;

		public Dictionary<string, int> nxaG2rQHNUI;

		public int sclG2XBdjGT;

		public StringBuilder zyHG20elU72;

		public HashSet<string> SHlG22BOvu7;

		public HtFemEngine yI5G2fYfK8b;

		private static _003C_003Ec__DisplayClass2_0 QVle5rIp7y9kAZ4OJLtU;

		internal int q7VG2GP78AU(double x, double y, double z)
		{
			string key = string.Format(OqMG26eg01e, "{0:F4}_{1:F4}_{2:F4}", x, y, z);
			if (!nxaG2rQHNUI.TryGetValue(key, out var value))
			{
				value = sclG2XBdjGT++;
				nxaG2rQHNUI[key] = value;
				zyHG20elU72.AppendLine(string.Format(OqMG26eg01e, "  POINT  \"{0}\"  {1:0.###}  {2:0.###}  {3:0.###}", value, x, y, z));
			}
			return value;
		}

		internal string CHMG2hZc1oJ(string baseName)
		{
			if (!SHlG22BOvu7.Add(baseName))
			{
				int num = 2;
				while (!SHlG22BOvu7.Add($"{baseName}_{num}"))
				{
					num++;
				}
				return $"{baseName}_{num}";
			}
			return baseName;
		}

		internal double VUoG2wwC02C(string k)
		{
			return double.Parse(k.Split('_')[2], OqMG26eg01e);
		}

		internal string? YPDG2QeXY4A(int story, double z)
		{
			if (yI5G2fYfK8b.Diaphragms == null || yI5G2fYfK8b.Diaphragms.Count <= 0)
			{
				return "D1";
			}
			StoryDiaphragm storyDiaphragm2 = yI5G2fYfK8b.Diaphragms.FirstOrDefault((StoryDiaphragm d) => d != null && d.Story == story) ?? yI5G2fYfK8b.Diaphragms.FirstOrDefault((StoryDiaphragm d) => d != null && Math.Abs(d.Z - z) < 0.25);
			if (storyDiaphragm2 == null)
			{
				return null;
			}
			if (storyDiaphragm2.Mode == HtDiaphragmMode.None)
			{
				return null;
			}
			if (!string.IsNullOrWhiteSpace(storyDiaphragm2.Name))
			{
				return storyDiaphragm2.Name.Trim();
			}
			return "D1";
		}

		internal static bool RK3F5wIpORZQYbOHsluy()
		{
			return QVle5rIp7y9kAZ4OJLtU == null;
		}
	}

	private static object o953WB6pHt5EVwim7BMu;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void vBQNEONln0y([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid clsid, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object obj);

	public static string bNWNEqGAgcN(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals263 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals263.yI5G2fYfK8b = yju4XAN5B8vaWQyoLta7_0;
		CS_0024_003C_003E8__locals263.OqMG26eg01e = CultureInfo.InvariantCulture;
		CS_0024_003C_003E8__locals263.zyHG20elU72 = new StringBuilder();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ PROGRAM INFORMATION");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  PROGRAM  \"ETABS\"  VERSION \"22.0.0\"");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ CONTROLS");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  UNITS  \"KN\"  \"M\"  \"C\"");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ STORIES - STORY DATA");
		List<HtLevel> list = CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Levels.OrderByDescending((HtLevel l) => l.Elevation).ToList();
		if (list.Count <= 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  STORY  \"Story1\"  HEIGHT 3.42  ELEV 3.42");
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  STORY  \"Base\"  HEIGHT 0  ELEV 0");
		}
		else
		{
			for (int num = 0; num < list.Count; num++)
			{
				HtLevel htLevel = list[num];
				double num2 = ((num + 1 < list.Count) ? list[num + 1].Elevation : 0.0);
				double num3 = Math.Max(0.1, htLevel.Elevation - num2);
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  STORY  \"{0}\"  HEIGHT {1:0.###}  ELEV {2:0.###}", htLevel.Name, num3, htLevel.Elevation));
			}
			double elevation = list.Last().Elevation;
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  STORY  \"Base\"  HEIGHT 0  ELEV {0:0.###}", (elevation > 0.0) ? 0.0 : 0.0));
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ GRID SYSTEMS");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  GRID  \"G1\"  SYSTEMTYPE \"CARTESIAN\"  X 0  Y 0  ROTN 0");
		foreach (HtGridLine grid in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Grids)
		{
			if (EdVN4CA6pfS(grid))
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  GRIDLINES  \"G1\"  DIR \"X\"  ID \"{0}\"  ORD {1:0.###}", grid.Name, 0.5 * (grid.X1 + grid.X2)));
			}
			else
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  GRIDLINES  \"G1\"  DIR \"Y\"  ID \"{0}\"  ORD {1:0.###}", grid.Name, 0.5 * (grid.Y1 + grid.Y2)));
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ MATERIAL PROPERTIES");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MATERIAL  \"B20\"  TYPE \"CONCRETE\"  E 27500000  U 0.2  A 0.00001");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MATERIAL  \"B25\"  TYPE \"CONCRETE\"  E 30000000  U 0.2  A 0.00001");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MATERIAL  \"B30\"  TYPE \"CONCRETE\"  E 32500000  U 0.2  A 0.00001");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MATERIAL  \"B35\"  TYPE \"CONCRETE\"  E 34500000  U 0.2  A 0.00001");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ FRAME SECTIONS");
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (HtColumn column in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Columns)
		{
			string text = string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "C{0:0}x{1:0}", column.Width * 1000.0, column.Height * 1000.0);
			if (hashSet.Add(text))
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMESECTION  \"{0}\"  MATERIAL \"B25\"  SHAPE \"CONRECT\"  T {1:0.###}  W {2:0.###}", text, column.Height, column.Width));
			}
		}
		foreach (HtBeam item21 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Beams.Where((HtBeam htBeam) => !htBeam.IsNullSection))
		{
			string text2 = string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "B{0:0}x{1:0}", item21.Width * 1000.0, item21.Height * 1000.0);
			if (hashSet.Add(text2))
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMESECTION  \"{0}\"  MATERIAL \"B25\"  SHAPE \"CONRECT\"  T {1:0.###}  W {2:0.###}", text2, item21.Height, item21.Width));
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ SHELL PROPERTIES");
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (HtSlab slab in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Slabs)
		{
			if (!svIN4i4a6pf(slab))
			{
				string text3 = string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "S{0:0}", slab.Thickness * 1000.0);
				if (hashSet2.Add(text3))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  SHELLPROP  \"{0}\"  TYPE \"SLAB\"  MATERIAL \"B25\"  THICKNESS {1:0.###}", text3, slab.Thickness));
				}
			}
		}
		HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (HtWall wall2 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Walls)
		{
			double num4 = ((wall2.Thickness <= 0.0) ? 0.2 : wall2.Thickness);
			string text4 = (string.IsNullOrWhiteSpace(wall2.SectionName) ? string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "W{0:0}", num4 * 1000.0) : wall2.SectionName);
			if (hashSet3.Add(text4))
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  SHELLPROP  \"{0}\"  TYPE \"WALL\"  MATERIAL \"B25\"  THICKNESS {1:0.###}", text4, num4));
			}
		}
		if (hashSet2.Count == 0 && hashSet3.Count == 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  SHELLPROP  \"S100\"  TYPE \"SLAB\"  MATERIAL \"B25\"  THICKNESS 0.10");
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		HashSet<string> hashSet4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (HtWall wall3 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Walls)
		{
			if (!string.IsNullOrWhiteSpace(wall3.PierLabel))
			{
				hashSet4.Add(wall3.PierLabel.Trim());
			}
		}
		if (hashSet4.Count > 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ PIER NAMES");
			foreach (string item22 in hashSet4.OrderBy((string result) => result, StringComparer.OrdinalIgnoreCase))
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  PIER  \"{0}\"", item22));
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ POINT COORDINATES");
		CS_0024_003C_003E8__locals263.nxaG2rQHNUI = new Dictionary<string, int>();
		CS_0024_003C_003E8__locals263.sclG2XBdjGT = 1;
		Dictionary<int, bool[]> dictionary = new Dictionary<int, bool[]>();
		Dictionary<int, double[]> dictionary2 = new Dictionary<int, double[]>();
		List<(int, HtJointLoadAssignment)> list2 = new List<(int, HtJointLoadAssignment)>();
		foreach (HtNode node in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Nodes)
		{
			if (node == null)
			{
				continue;
			}
			bool flag = node.Restraints != null && node.Restraints.Length >= 6;
			bool flag2 = node.Springs != null && node.Springs.Length != 0 && node.Springs.Any((double v) => v > 0.0);
			bool flag3 = node.JointLoads != null && node.JointLoads.Count > 0;
			if (!flag && !flag2 && !flag3)
			{
				continue;
			}
			int num5 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(node.X, node.Y, node.Z);
			if (flag)
			{
				bool[] array = new bool[6];
				for (int num6 = 0; num6 < 6; num6++)
				{
					array[num6] = node.Restraints[num6];
				}
				dictionary[num5] = array;
			}
			if (flag2)
			{
				double[] array2 = new double[6];
				for (int num7 = 0; num7 < Math.Min(6, node.Springs.Length); num7++)
				{
					array2[num7] = node.Springs[num7];
				}
				dictionary2[num5] = array2;
			}
			if (!flag3)
			{
				continue;
			}
			foreach (HtJointLoadAssignment jointLoad in node.JointLoads)
			{
				if (jointLoad != null && !string.IsNullOrWhiteSpace(jointLoad.LoadCase))
				{
					list2.Add((num5, jointLoad));
				}
			}
		}
		CS_0024_003C_003E8__locals263.SHlG22BOvu7 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<(HtColumn, string, string, int, int, double)> list3 = new List<(HtColumn, string, string, int, int, double)>();
		int num8 = 1;
		foreach (HtColumn column2 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Columns)
		{
			if (column2.NBot != null && column2.NTop != null)
			{
				int item = CS_0024_003C_003E8__locals263.q7VG2GP78AU(column2.NBot.X, column2.NBot.Y, column2.NBot.Z);
				int item2 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(column2.NTop.X, column2.NTop.Y, column2.NTop.Z);
				string item3 = string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "C{0:0}x{1:0}", column2.Width * 1000.0, column2.Height * 1000.0);
				string baseName = ((!string.IsNullOrEmpty(column2.Name)) ? column2.Name : string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "C{0}", (column2.Id <= 0) ? num8++ : column2.Id));
				string item4 = CS_0024_003C_003E8__locals263.CHMG2hZc1oJ(baseName);
				double num9;
				for (num9 = column2.RotationDeg + 90.0; num9 >= 360.0; num9 -= 360.0)
				{
				}
				for (; num9 < 0.0; num9 += 360.0)
				{
				}
				list3.Add((column2, item4, item3, item, item2, num9));
			}
		}
		List<(HtBeam, string, string, int, int)> list4 = new List<(HtBeam, string, string, int, int)>();
		int num10 = 1;
		foreach (HtBeam item23 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Beams.Where((HtBeam htBeam) => !htBeam.IsNullSection))
		{
			if (item23.N1 != null && item23.N2 != null)
			{
				int item5 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(item23.N1.X, item23.N1.Y, item23.N1.Z);
				int item6 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(item23.N2.X, item23.N2.Y, item23.N2.Z);
				string item7 = string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "B{0:0}x{1:0}", item23.Width * 1000.0, item23.Height * 1000.0);
				string baseName2 = ((!string.IsNullOrEmpty(item23.Name)) ? item23.Name : string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "B{0}", (item23.Id <= 0) ? num10++ : item23.Id));
				string item8 = CS_0024_003C_003E8__locals263.CHMG2hZc1oJ(baseName2);
				list4.Add((item23, item8, item7, item5, item6));
			}
		}
		List<(string, string, List<int>, int, int, double)> list5 = new List<(string, string, List<int>, int, int, double)>();
		List<(HtWall, string, string, List<int>)> list6 = new List<(HtWall, string, string, List<int>)>();
		List<(string, List<int>)> list7 = new List<(string, List<int>)>();
		int num11 = 1;
		foreach (HtSlab s in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Slabs)
		{
			if (svIN4i4a6pf(s))
			{
				List<int> list8 = new List<int>();
				double num12 = CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? 3.42;
				if (s.Boundary == null || s.Boundary.Count < 3)
				{
					if (!(Math.Abs(s.X2 - s.X1) <= 0.0001) && Math.Abs(s.Y2 - s.Y1) > 0.0001)
					{
						list8.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X1, s.Y1, num12));
						list8.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X2, s.Y1, num12));
						list8.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X2, s.Y2, num12));
						list8.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X1, s.Y2, num12));
					}
				}
				else
				{
					foreach (HtVec item24 in s.Boundary)
					{
						list8.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(item24.X, item24.Y, (Math.Abs(item24.Z) <= 0.0001) ? num12 : item24.Z));
					}
				}
				if (list8.Count >= 3)
				{
					string item9 = ((!string.IsNullOrEmpty(s.Name)) ? s.Name : $"OP{num11++}");
					list7.Add((item9, list8));
				}
				continue;
			}
			string item10 = string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "S{0:0}", s.Thickness * 1000.0);
			double JtLG28EVbgW = CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? 3.42;
			List<int> list9 = new List<int>();
			if (s.Boundary != null && s.Boundary.Count >= 3)
			{
				foreach (HtVec item25 in s.Boundary)
				{
					list9.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(item25.X, item25.Y, (Math.Abs(item25.Z) <= 0.0001) ? JtLG28EVbgW : item25.Z));
				}
				JtLG28EVbgW = s.Boundary.Average((HtVec v) => (!(Math.Abs(v.Z) <= 0.0001)) ? v.Z : JtLG28EVbgW);
			}
			else if (Math.Abs(s.X2 - s.X1) > 0.0001 && Math.Abs(s.Y2 - s.Y1) > 0.0001)
			{
				list9.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X1, s.Y1, JtLG28EVbgW));
				list9.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X2, s.Y1, JtLG28EVbgW));
				list9.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X2, s.Y2, JtLG28EVbgW));
				list9.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(s.X1, s.Y2, JtLG28EVbgW));
			}
			if (list9.Count >= 3)
			{
				string item11 = ((!string.IsNullOrEmpty(s.Name)) ? s.Name : $"F{s.Id}");
				list5.Add((item11, item10, list9, s.Story, s.Id, JtLG28EVbgW));
			}
			if (s.Holes == null || s.Holes.Count <= 0)
			{
				continue;
			}
			double num13 = CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? 3.42;
			foreach (List<HtVec> hole in s.Holes)
			{
				if (hole == null || hole.Count < 3)
				{
					continue;
				}
				List<int> list10 = new List<int>();
				foreach (HtVec item26 in hole)
				{
					double z = ((Math.Abs(item26.Z) <= 0.0001) ? num13 : item26.Z);
					list10.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(item26.X, item26.Y, z));
				}
				if (list10.Count >= 3)
				{
					string item12 = $"OP_H{num11++}";
					list7.Add((item12, list10));
				}
			}
		}
		int num14 = 1;
		HashSet<string> hashSet5 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (HtWall wall4 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Walls)
		{
			if (wall4 == null || wall4.Length < 0.05 || wall4.Height < 0.05)
			{
				continue;
			}
			double num15 = Math.Min(wall4.ZBot, wall4.ZTop);
			double num16 = Math.Max(wall4.ZBot, wall4.ZTop);
			int item13 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X1, wall4.Y1, num15);
			int item14 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X2, wall4.Y2, num15);
			int item15 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X2, wall4.Y2, num16);
			int item16 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X1, wall4.Y1, num16);
			double num17 = ((wall4.Thickness <= 0.0) ? 0.2 : wall4.Thickness);
			string item17 = ((!string.IsNullOrWhiteSpace(wall4.SectionName)) ? wall4.SectionName : string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "W{0:0}", num17 * 1000.0));
			string text5 = (string.IsNullOrWhiteSpace(wall4.Name) ? $"W{num14++}" : wall4.Name);
			string text6 = ((!hashSet5.Add(text5)) ? $"{text5}_{num14++}" : text5);
			hashSet5.Add(text6);
			list6.Add((wall4, text6, item17, new List<int> { item13, item14, item15, item16 }));
			if (wall4.Openings == null || wall4.Openings.Count <= 0)
			{
				continue;
			}
			double length = wall4.Length;
			double num18 = (wall4.X2 - wall4.X1) / length;
			double num19 = (wall4.Y2 - wall4.Y1) / length;
			foreach (FemWallOpening opening in wall4.Openings)
			{
				if (opening == null)
				{
					continue;
				}
				List<int> list11 = new List<int>();
				if (opening.Boundary == null || opening.Boundary.Count < 3)
				{
					double num20 = Math.Max(0.02, Math.Min(length - 0.02, Math.Min(opening.X1, opening.X2)));
					double num21 = Math.Max(0.02, Math.Min(length - 0.02, Math.Max(opening.X1, opening.X2)));
					double num22 = Math.Min(opening.Z1, opening.Z2);
					double num23 = Math.Max(opening.Z1, opening.Z2);
					bool flag4 = !(num22 < num15 - 0.0001) && num23 <= num16 + 0.0001;
					double num24 = Math.Max(num15 + 0.02, Math.Min(num16 - 0.02, (!flag4) ? (num15 + num22) : num22));
					double num25 = Math.Max(num15 + 0.02, Math.Min(num16 - 0.02, flag4 ? num23 : (num15 + num23)));
					if (num21 - num20 > 0.05 && num25 - num24 > 0.05)
					{
						list11.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X1 + num18 * num20, wall4.Y1 + num19 * num20, num24));
						list11.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X1 + num18 * num21, wall4.Y1 + num19 * num21, num24));
						list11.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X1 + num18 * num21, wall4.Y1 + num19 * num21, num25));
						list11.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(wall4.X1 + num18 * num20, wall4.Y1 + num19 * num20, num25));
					}
				}
				else
				{
					foreach (HtVec item27 in opening.Boundary)
					{
						list11.Add(CS_0024_003C_003E8__locals263.q7VG2GP78AU(item27.X, item27.Y, item27.Z));
					}
				}
				if (list11.Count >= 3)
				{
					list7.Add(($"OP_W{num11++}", list11));
				}
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ POINT ASSIGNMENTS");
		double num26 = CS_0024_003C_003E8__locals263.nxaG2rQHNUI.Keys.Select((string k) => double.Parse(k.Split('_')[2], CS_0024_003C_003E8__locals263.OqMG26eg01e)).DefaultIfEmpty(0.0).Min();
		string[] array3 = new string[6] { "UX", "UY", "UZ", "RX", "RY", "RZ" };
		HashSet<int> hashSet6 = new HashSet<int>();
		foreach (KeyValuePair<int, bool[]> item28 in dictionary)
		{
			List<string> list12 = new List<string>();
			for (int num27 = 0; num27 < 6; num27++)
			{
				if (item28.Value[num27])
				{
					list12.Add("\"" + array3[num27] + "\"");
				}
			}
			if (list12.Count > 0)
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTASSIGN  \"{0}\"  RESTRAINT {1}", item28.Key, string.Join(" ", list12)));
			}
			hashSet6.Add(item28.Key);
		}
		foreach (KeyValuePair<int, double[]> item29 in dictionary2)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTASSIGN  \"{0}\"  SPRINGS  UX {1:0.###}  UY {2:0.###}  UZ {3:0.###}  RX {4:0.###}  RY {5:0.###}  RZ {6:0.###}", item29.Key, item29.Value[0], item29.Value[1], item29.Value[2], item29.Value[3], item29.Value[4], item29.Value[5]));
		}
		foreach (KeyValuePair<string, int> item30 in CS_0024_003C_003E8__locals263.nxaG2rQHNUI)
		{
			if (!hashSet6.Contains(item30.Value) && Math.Abs(double.Parse(item30.Key.Split('_')[2], CS_0024_003C_003E8__locals263.OqMG26eg01e) - num26) < 0.0001)
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTASSIGN  \"{0}\"  RESTRAINT \"UX\" \"UY\" \"UZ\" \"RX\" \"RY\" \"RZ\"", item30.Value));
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ LINE CONNECTIVITIES");
		foreach (var item31 in list3)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  LINE  \"{0}\"  TYPE \"COLUMN\"  POINT1 \"{1}\"  POINT2 \"{2}\"  SECTION \"{3}\"", item31.Item2, item31.Item4, item31.Item5, item31.Item3));
		}
		foreach (var item32 in list4)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  LINE  \"{0}\"  TYPE \"BEAM\"  POINT1 \"{1}\"  POINT2 \"{2}\"  SECTION \"{3}\"", item32.Item2, item32.Item4, item32.Item5, item32.Item3));
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		if (list3.Any(((HtColumn Col, string LineName, string Sec, int P1, int P2, double Rot) c) =>
		{
			if (!(Math.Abs(c.Rot) <= 0.001))
			{
				return true;
			}
			return c.Col.Releases != null && c.Col.Releases.Any((bool v) => v);
		}) || list4.Any(((HtBeam Beam, string LineName, string Sec, int P1, int P2) tuple) => tuple.Beam.Releases != null && tuple.Beam.Releases.Any((bool v) => v)))
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ LINE ASSIGNMENTS");
			foreach (var item33 in list3)
			{
				if (!(Math.Abs(item33.Item6) <= 0.001))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  LINEASSIGN  \"{0}\"  ANG {1:0.###}", item33.Item2, item33.Item6));
				}
				string text7 = U2AN4lbGpyJ(item33.Item1.Releases);
				if (!string.IsNullOrEmpty(text7))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  LINEASSIGN  \"{0}\"  RELEASE {1}", item33.Item2, text7));
				}
			}
			foreach (var item34 in list4)
			{
				string text8 = U2AN4lbGpyJ(item34.Item1.Releases);
				if (!string.IsNullOrEmpty(text8))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  LINEASSIGN  \"{0}\"  RELEASE {1}", item34.Item2, text8));
				}
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		}
		Dictionary<string, HtDiaphragmMode> dictionary3 = new Dictionary<string, HtDiaphragmMode>(StringComparer.OrdinalIgnoreCase);
		if (CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Diaphragms == null || CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Diaphragms.Count <= 0)
		{
			dictionary3["D1"] = HtDiaphragmMode.Rigid;
		}
		else
		{
			foreach (StoryDiaphragm diaphragm in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Diaphragms)
			{
				if (diaphragm != null && diaphragm.Mode != HtDiaphragmMode.None)
				{
					string key = ((!string.IsNullOrWhiteSpace(diaphragm.Name)) ? diaphragm.Name.Trim() : "D1");
					if (!dictionary3.ContainsKey(key))
					{
						dictionary3[key] = diaphragm.Mode;
					}
				}
			}
		}
		if (dictionary3.Count > 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ DIAPHRAGM NAMES");
			foreach (KeyValuePair<string, HtDiaphragmMode> item35 in dictionary3)
			{
				string arg = ((item35.Value != HtDiaphragmMode.SemiRigid) ? "RIGID" : "SEMIRIGID");
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  DIAPHRAGM  \"{0}\"  TYPE \"{1}\"", item35.Key, arg));
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ AREA CONNECTIVITIES");
		foreach (var item36 in list5)
		{
			string arg2 = string.Join(" ", item36.Item3.Select((int p) => $"\"{p}\""));
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREA  \"{0}\"  TYPE \"FLOOR\"  SECTION \"{1}\"  POINTS {2}", item36.Item1, item36.Item2, arg2));
		}
		foreach (var item37 in list6)
		{
			string arg3 = string.Join(" ", item37.Item4.Select((int p) => $"\"{p}\""));
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREA  \"{0}\"  TYPE \"WALL\"  SECTION \"{1}\"  POINTS {2}", item37.Item2, item37.Item3, arg3));
		}
		foreach (var item38 in list7)
		{
			string arg4 = string.Join(" ", item38.Item2.Select((int p) => $"\"{p}\""));
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREA  \"{0}\"  TYPE \"OPENING\"  SECTION \"None\"  POINTS {1}", item38.Item1, arg4));
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		if (list5.Count > 0 || list6.Count > 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ AREA ASSIGNMENTS");
			foreach (var item39 in list5)
			{
				string text9 = CS_0024_003C_003E8__locals263.YPDG2QeXY4A(item39.Item4, item39.Item6);
				if (!string.IsNullOrEmpty(text9))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREAASSIGN  \"{0}\"  DIAPHRAGM \"{1}\"", item39.Item1, text9));
				}
			}
			foreach (var item40 in list6)
			{
				if (!string.IsNullOrWhiteSpace(item40.Item1.PierLabel))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREAASSIGN  \"{0}\"  PIERNAME \"{1}\"", item40.Item2, item40.Item1.PierLabel.Trim()));
				}
				if (!string.IsNullOrWhiteSpace(item40.Item1.SpandrelLabel))
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREAASSIGN  \"{0}\"  SPANDRELNAME \"{1}\"", item40.Item2, item40.Item1.SpandrelLabel.Trim()));
				}
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ LOAD PATTERNS");
		List<HtRevitLoadCase> list13 = ((CS_0024_003C_003E8__locals263.yI5G2fYfK8b.RevitLoadCases.Count <= 0) ? new List<HtRevitLoadCase>
		{
			new HtRevitLoadCase
			{
				Name = "Dead",
				Nature = "Dead",
				SelfWeightMultiplier = 1.0
			},
			new HtRevitLoadCase
			{
				Name = "WALL",
				Nature = "Super Dead",
				SelfWeightMultiplier = 0.0
			},
			new HtRevitLoadCase
			{
				Name = "SDL",
				Nature = "Super Dead",
				SelfWeightMultiplier = 0.0
			},
			new HtRevitLoadCase
			{
				Name = "LL",
				Nature = "Live",
				SelfWeightMultiplier = 0.0
			}
		} : CS_0024_003C_003E8__locals263.yI5G2fYfK8b.RevitLoadCases);
		foreach (HtRevitLoadCase item41 in list13)
		{
			string text10 = (item41.Nature ?? item41.Name).ToUpperInvariant();
			string arg5 = "DEAD";
			if (text10.Contains("WIND") || text10.Contains("GIO") || (item41.Nature != null && item41.Nature.Equals("Wind", StringComparison.OrdinalIgnoreCase)))
			{
				arg5 = "WIND";
			}
			else if (text10.Contains("LIVE") || text10.Contains("LL"))
			{
				arg5 = "LIVE";
			}
			else if (text10.Contains("WALL") || text10.Contains("SDL") || text10.Contains("SUPER"))
			{
				arg5 = "SUPER DEAD";
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  LOADPATTERN  \"{0}\"  TYPE \"{1}\"  SELFWEIGHT {2:0.###}", item41.Name, arg5, item41.SelfWeightMultiplier));
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ FRAME LOADS - DISTRIBUTED");
		Dictionary<int, string> dictionary4 = new Dictionary<int, string>();
		foreach (var item42 in list4)
		{
			if (item42.Item1.Id > 0)
			{
				dictionary4[item42.Item1.Id] = item42.Item2;
			}
			string item18 = item42.Item2;
			HtBeam b = item42.Item1;
			HashSet<string> hashSet7 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (b.FrameLoads != null && b.FrameLoads.Count > 0)
			{
				foreach (HtFrameLoadAssignment frameLoad in b.FrameLoads)
				{
					if (frameLoad != null && !string.IsNullOrWhiteSpace(frameLoad.LoadCase) && frameLoad.Kind != HtFrameLoadKind.Point)
					{
						TaNN4mnp2OZ(CS_0024_003C_003E8__locals263.zyHG20elU72, CS_0024_003C_003E8__locals263.OqMG26eg01e, item18, frameLoad, b.L);
						hashSet7.Add(frameLoad.LoadCase);
					}
				}
			}
			if (b.PartialLoads != null && b.PartialLoads.Count > 0)
			{
				double num28 = Math.Max(0.1, b.L);
				foreach (HtBeamPartialLoad HkiG2aUMAbw in b.PartialLoads)
				{
					if (!hashSet7.Contains(HkiG2aUMAbw.LoadCase) || b.FrameLoads == null || !b.FrameLoads.Any((HtFrameLoadAssignment f) => f.LoadCase.Equals(HkiG2aUMAbw.LoadCase, StringComparison.OrdinalIgnoreCase)))
					{
						double num29 = Math.Max(0.0, Math.Min(1.0, HkiG2aUMAbw.StartOffset / num28));
						double num30 = Math.Max(0.0, Math.Min(1.0, (HkiG2aUMAbw.StartOffset + HkiG2aUMAbw.Length) / num28));
						if (num30 > num29 + 1E-06)
						{
							CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"GRAV\"  FDIR \"PROJ\"  DIST {2:0.####}  VAL {3:0.###}  DIST {4:0.####}  VAL {3:0.###}", item18, HkiG2aUMAbw.LoadCase, num29, HkiG2aUMAbw.Q, num30));
							hashSet7.Add(HkiG2aUMAbw.LoadCase);
						}
					}
				}
			}
			if (!(b.QWall <= 0.01) && !hashSet7.Contains("WALL"))
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"WALL\"  TYPE \"FORCE\"  DIR \"GRAV\"  FDIR \"PROJ\"  DIST 0  VAL {1:0.###}  DIST 1  VAL {1:0.###}", item18, b.QWall));
				hashSet7.Add("WALL");
			}
			foreach (KeyValuePair<string, double> caseLineLoad in b.CaseLineLoads)
			{
				if (hashSet7.Contains(caseLineLoad.Key) || !(Math.Abs(caseLineLoad.Value) > 0.01))
				{
					continue;
				}
				if (BnrN4eplSDQ(caseLineLoad.Key, out var double_, out var double_2))
				{
					if (Math.Abs(double_) <= 0.5)
					{
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"Y\"  DIST 0  VAL {2:0.###}  DIST 1  VAL {2:0.###}", item18, caseLineLoad.Key, caseLineLoad.Value * double_2));
					}
					else
					{
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"X\"  DIST 0  VAL {2:0.###}  DIST 1  VAL {2:0.###}", item18, caseLineLoad.Key, caseLineLoad.Value * double_));
					}
				}
				else
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"GRAV\"  FDIR \"PROJ\"  DIST 0  VAL {2:0.###}  DIST 1  VAL {2:0.###}", item18, caseLineLoad.Key, caseLineLoad.Value));
				}
				hashSet7.Add(caseLineLoad.Key);
			}
			if (CS_0024_003C_003E8__locals263.yI5G2fYfK8b.FemModel?.Loads == null)
			{
				continue;
			}
			foreach (FemFrameLoad item43 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.FemModel.Loads.Where((FemFrameLoad l) => l.PqZNSOVyZdB == b.Id && !l.lNJNSK8uVjR))
			{
				if (hashSet7.Contains(item43.Case))
				{
					continue;
				}
				if (Math.Abs(item43.Force.X) <= 0.01)
				{
					if (Math.Abs(item43.Force.Y) <= 0.01)
					{
						if (Math.Abs(item43.Force.Z) > 0.01)
						{
							CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"GRAV\"  FDIR \"PROJ\"  DIST 0  VAL {2:0.###}  DIST 1  VAL {3:0.###}", item18, item43.Case, 0.0 - item43.Force.Z, 0.0 - item43.GGQNSghhbA2.Z));
							hashSet7.Add(item43.Case);
						}
					}
					else
					{
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"Y\"  DIST 0  VAL {2:0.###}  DIST 1  VAL {3:0.###}", item18, item43.Case, item43.Force.Y, item43.GGQNSghhbA2.Y));
						hashSet7.Add(item43.Case);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"X\"  DIST 0  VAL {2:0.###}  DIST 1  VAL {3:0.###}", item18, item43.Case, item43.Force.X, item43.GGQNSghhbA2.X));
					hashSet7.Add(item43.Case);
				}
			}
		}
		foreach (var item44 in list3)
		{
			if (item44.Item1.FrameLoads == null || item44.Item1.FrameLoads.Count == 0)
			{
				continue;
			}
			foreach (HtFrameLoadAssignment frameLoad2 in item44.Item1.FrameLoads)
			{
				if (frameLoad2 != null && !string.IsNullOrWhiteSpace(frameLoad2.LoadCase) && frameLoad2.Kind != HtFrameLoadKind.Point)
				{
					TaNN4mnp2OZ(CS_0024_003C_003E8__locals263.zyHG20elU72, CS_0024_003C_003E8__locals263.OqMG26eg01e, item44.Item2, frameLoad2, item44.Item1.L);
				}
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		object obj;
		if (list4.Any(((HtBeam Beam, string LineName, string Sec, int P1, int P2) bp) =>
		{
			if (bp.Beam.PointLoads != null && bp.Beam.PointLoads.Count > 0)
			{
				return true;
			}
			return bp.Beam.FrameLoads != null && bp.Beam.FrameLoads.Any((HtFrameLoadAssignment fl) => fl.Kind == HtFrameLoadKind.Point);
		}) || list3.Any(((HtColumn Col, string LineName, string Sec, int P1, int P2, double Rot) cp) => cp.Col.FrameLoads != null && cp.Col.FrameLoads.Any((HtFrameLoadAssignment fl) => fl.Kind == HtFrameLoadKind.Point)))
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ FRAME LOADS - POINT");
			HtRevitLoadCase? htRevitLoadCase = list13.FirstOrDefault((HtRevitLoadCase c) => c.IsSelfWeight || c.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase));
			if (htRevitLoadCase != null)
			{
				obj = htRevitLoadCase.Name;
				if (obj != null)
				{
					goto IL_2bd3;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Dead";
			goto IL_2bd3;
		}
		goto IL_300a;
		IL_2bd3:
		string text11 = (string)obj;
		foreach (var item45 in list4)
		{
			HtBeam item19 = item45.Item1;
			double num31 = Math.Max(0.1, item19.L);
			if (item19.FrameLoads != null)
			{
				foreach (HtFrameLoadAssignment item46 in item19.FrameLoads.Where((HtFrameLoadAssignment f) => f != null && f.Kind == HtFrameLoadKind.Point && !string.IsNullOrWhiteSpace(f.LoadCase)))
				{
					double num32 = Math.Max(0.0, Math.Min(1.0, item46.IsRelative ? item46.Dist1 : (item46.Dist1 / num31)));
					double num33 = ((Math.Abs(item46.P) <= 1E-12) ? item46.Q1 : item46.P);
					if (!(Math.Abs(num33) < 1E-12))
					{
						string text12 = AgVN4MrKLD0(item46.CoordSys, out var string_);
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"{2}  DIR \"{3}\"  DIST {4:0.####}  VAL {5:0.###}", item45.Item2, item46.LoadCase, string_, text12, num32, num33));
					}
				}
			}
			if (item19.PointLoads == null)
			{
				continue;
			}
			foreach (HtPointLoad pointLoad in item19.PointLoads)
			{
				if (pointLoad != null && !(Math.Abs(pointLoad.P) < 1E-12))
				{
					double num34 = Math.Max(0.0, Math.Min(1.0, pointLoad.DistanceFromN1 / num31));
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"GRAV\"  DIST {2:0.####}  VAL {3:0.###}", item45.Item2, text11, num34, pointLoad.P));
				}
			}
		}
		foreach (var item47 in list3)
		{
			if (item47.Item1.FrameLoads == null)
			{
				continue;
			}
			double num35 = Math.Max(0.1, item47.Item1.L);
			foreach (HtFrameLoadAssignment item48 in item47.Item1.FrameLoads.Where((HtFrameLoadAssignment f) => f != null && f.Kind == HtFrameLoadKind.Point && !string.IsNullOrWhiteSpace(f.LoadCase)))
			{
				double num36 = Math.Max(0.0, Math.Min(1.0, (!item48.IsRelative) ? (item48.Dist1 / num35) : item48.Dist1));
				double num37 = ((Math.Abs(item48.P) <= 1E-12) ? item48.Q1 : item48.P);
				if (!(Math.Abs(num37) < 1E-12))
				{
					string text13 = AgVN4MrKLD0(item48.CoordSys, out var string_2);
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"{2}  DIR \"{3}\"  DIST {4:0.####}  VAL {5:0.###}", item47.Item2, item48.LoadCase, string_2, text13, num36, num37));
				}
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		goto IL_300a;
		IL_300a:
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ AREA LOADS - UNIFORM");
		Dictionary<int, string> dictionary5 = new Dictionary<int, string>();
		foreach (var item49 in list5)
		{
			dictionary5[item49.Item5] = item49.Item1;
		}
		Dictionary<int, string> dictionary6 = new Dictionary<int, string>();
		foreach (var item50 in list6)
		{
			if (item50.Item1.Id > 0)
			{
				dictionary6[item50.Item1.Id] = item50.Item2;
			}
		}
		int int_;
		string string_4;
		if (CS_0024_003C_003E8__locals263.yI5G2fYfK8b.FemModel?.matNWcob2df == null || CS_0024_003C_003E8__locals263.yI5G2fYfK8b.FemModel.matNWcob2df.Count <= 0)
		{
			foreach (HtSlab slab2 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Slabs)
			{
				if (svIN4i4a6pf(slab2))
				{
					continue;
				}
				string text14 = ((!string.IsNullOrEmpty(slab2.Name)) ? slab2.Name : $"F{slab2.Id}");
				if (slab2.CaseLoads.Count <= 0)
				{
					if (!(slab2.QDead <= 1E-06))
					{
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"SDL\"  TYPE \"FORCE\"  DIR \"GRAV\"  VAL {1:0.###}", text14, slab2.QDead));
					}
					if (slab2.QLive > 1E-06)
					{
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"LL\"  TYPE \"FORCE\"  DIR \"GRAV\"  VAL {1:0.###}", text14, slab2.QLive));
					}
					continue;
				}
				foreach (KeyValuePair<string, double> caseLoad in slab2.CaseLoads)
				{
					HtFrameLoadCoordSys htFrameLoadCoordSys_ = HtFrameLoadCoordSys.GravityZ;
					if (slab2.CaseLoadDirections != null && slab2.CaseLoadDirections.TryGetValue(caseLoad.Key, out var value))
					{
						htFrameLoadCoordSys_ = value;
					}
					mCON4xSrUwR(htFrameLoadCoordSys_, out var string_3, out int_, out string_4);
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"{2}\"  VAL {3:0.###}", text14, caseLoad.Key, string_3, caseLoad.Value));
				}
			}
			foreach (var item51 in list6)
			{
				foreach (KeyValuePair<string, double> caseLoad2 in item51.Item1.CaseLoads)
				{
					if (!(Math.Abs(caseLoad2.Value) < 1E-09))
					{
						HtFrameLoadCoordSys htFrameLoadCoordSys_2 = HtFrameLoadCoordSys.Local3;
						if (item51.Item1.CaseLoadDirections != null && item51.Item1.CaseLoadDirections.TryGetValue(caseLoad2.Key, out var value2))
						{
							htFrameLoadCoordSys_2 = value2;
						}
						mCON4xSrUwR(htFrameLoadCoordSys_2, out var string_5, out int_, out string_4);
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"{2}\"  VAL {3:0.###}", item51.Item2, caseLoad2.Key, string_5, caseLoad2.Value));
					}
				}
			}
		}
		else
		{
			Dictionary<int, HtSlab> dictionary7 = (from htSlab in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Slabs
				where htSlab.Id > 0 && !svIN4i4a6pf(htSlab)
				group htSlab by htSlab.Id).ToDictionary((IGrouping<int, HtSlab> g) => g.Key, (IGrouping<int, HtSlab> g) => g.First());
			foreach (FemPanelLoad IRpG2EpPbOq in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.FemModel.matNWcob2df)
			{
				FemPanel femPanel2 = CS_0024_003C_003E8__locals263.yI5G2fYfK8b.FemModel.Panels.FirstOrDefault((FemPanel p) => p.Id == IRpG2EpPbOq.PanelId);
				if (femPanel2 == null || !femPanel2.rv5NSyLgrw8 || femPanel2.Wall == null)
				{
					string text15;
					if (dictionary5.TryGetValue(IRpG2EpPbOq.PanelId, out var value3))
					{
						text15 = value3;
					}
					else
					{
						text15 = ((femPanel2 == null || string.IsNullOrEmpty(femPanel2.Name)) ? $"F{IRpG2EpPbOq.PanelId}" : femPanel2.Name);
					}
					if (!dictionary7.TryGetValue(IRpG2EpPbOq.PanelId, out var value4) || value4.CaseLoadDirections == null || !value4.CaseLoadDirections.TryGetValue(IRpG2EpPbOq.Case, out var value5) || !value4.CaseLoads.TryGetValue(IRpG2EpPbOq.Case, out var value6))
					{
						bool flag5 = false;
						if (!(Math.Abs(IRpG2EpPbOq.Force.X) <= 1E-06))
						{
							CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"X\"  VAL {2:0.###}", text15, IRpG2EpPbOq.Case, IRpG2EpPbOq.Force.X));
							flag5 = true;
						}
						if (!(Math.Abs(IRpG2EpPbOq.Force.Y) <= 1E-06))
						{
							CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"Y\"  VAL {2:0.###}", text15, IRpG2EpPbOq.Case, IRpG2EpPbOq.Force.Y));
							flag5 = true;
						}
						if (!flag5 || Math.Abs(IRpG2EpPbOq.Force.Z) > 1E-06)
						{
							CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"GRAV\"  VAL {2:0.###}", text15, IRpG2EpPbOq.Case, 0.0 - IRpG2EpPbOq.Force.Z));
						}
					}
					else if (Math.Abs(value6) > 1E-09)
					{
						mCON4xSrUwR(value5, out var string_6, out int_, out string_4);
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"{2}\"  VAL {3:0.###}", text15, IRpG2EpPbOq.Case, string_6, value6));
					}
					continue;
				}
				HtWall wall = femPanel2.Wall;
				string text16 = ((!dictionary6.TryGetValue(wall.Id, out var value7)) ? femPanel2.Name : value7);
				HtFrameLoadCoordSys htFrameLoadCoordSys = HtFrameLoadCoordSys.Local3;
				if (wall.CaseLoadDirections != null && wall.CaseLoadDirections.TryGetValue(IRpG2EpPbOq.Case, out var value8))
				{
					htFrameLoadCoordSys = value8;
				}
				if (htFrameLoadCoordSys == HtFrameLoadCoordSys.Local3 || !wall.CaseLoads.TryGetValue(IRpG2EpPbOq.Case, out var value9))
				{
					HtVec htVec = femPanel2.Uq3NS2pXvGq[0];
					HtVec htVec2 = femPanel2.Uq3NS2pXvGq[1];
					HtVec htVec3 = femPanel2.Uq3NS2pXvGq[2];
					HtVec b2 = (htVec2 - htVec).Cross(htVec3 - htVec).Unit();
					double num38 = IRpG2EpPbOq.Force.Dot(b2);
					if (Math.Abs(num38) > 1E-09)
					{
						CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"LOCAL 3\"  VAL {2:0.###}", text16, IRpG2EpPbOq.Case, num38));
					}
				}
				else if (Math.Abs(value9) > 1E-09)
				{
					mCON4xSrUwR(htFrameLoadCoordSys, out var string_7, out int_, out string_4);
					CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  AREALOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"{2}\"  VAL {3:0.###}", text16, IRpG2EpPbOq.Case, string_7, value9));
				}
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		HashSet<int> hashSet8 = new HashSet<int>();
		List<double> list14 = new List<double>();
		List<string> list15 = new List<string>();
		List<string> list16 = new List<string>();
		foreach (var item52 in list2)
		{
			HtJointLoadAssignment item20 = item52.Item2;
			list15.Add(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTLOAD  \"{0}\"  LOADPATTERN \"{1}\"  FX {2:0.###}  FY {3:0.###}  FZ {4:0.###}  MX {5:0.###}  MY {6:0.###}  MZ {7:0.###}", item52.Item1, item20.LoadCase, item20.Fx, item20.Fy, item20.Fz, item20.Mx, item20.My, item20.Mz));
		}
		if (CS_0024_003C_003E8__locals263.yI5G2fYfK8b.StoryDiaphragmLoads != null && CS_0024_003C_003E8__locals263.yI5G2fYfK8b.StoryDiaphragmLoads.Count > 0)
		{
			foreach (StoryDiaphragmLoad UmDG2oY9eac in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.StoryDiaphragmLoads)
			{
				if (UmDG2oY9eac == null || string.IsNullOrWhiteSpace(UmDG2oY9eac.LoadCase))
				{
					continue;
				}
				hashSet8.Add(UmDG2oY9eac.Story);
				list14.Add(UmDG2oY9eac.Z);
				if (!(Math.Abs(UmDG2oY9eac.Fx) >= 0.001) && Math.Abs(UmDG2oY9eac.Fy) < 0.001 && Math.Abs(UmDG2oY9eac.Mz) < 0.001)
				{
					continue;
				}
				double x = UmDG2oY9eac.X;
				double y = UmDG2oY9eac.Y;
				if (UmDG2oY9eac.UseAutoCenter)
				{
					StoryDiaphragm storyDiaphragm2 = CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Diaphragms.FirstOrDefault((StoryDiaphragm d) =>
					{
						if (d == null)
						{
							return false;
						}
						return d.Story == UmDG2oY9eac.Story || Math.Abs(d.Z - UmDG2oY9eac.Z) < 0.25;
					});
					if (storyDiaphragm2 != null)
					{
						x = storyDiaphragm2.MasterX;
						y = storyDiaphragm2.MasterY;
					}
				}
				int num39 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(x, y, UmDG2oY9eac.Z);
				string text17 = CS_0024_003C_003E8__locals263.YPDG2QeXY4A(UmDG2oY9eac.Story, UmDG2oY9eac.Z);
				if (!string.IsNullOrEmpty(text17))
				{
					list16.Add(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTASSIGN  \"{0}\"  DIAPHRAGM \"{1}\"", num39, text17));
				}
				list15.Add(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTLOAD  \"{0}\"  LOADPATTERN \"{1}\"  FX {2:0.###}  FY {3:0.###}  MZ {4:0.###}", num39, UmDG2oY9eac.LoadCase, UmDG2oY9eac.Fx, UmDG2oY9eac.Fy, UmDG2oY9eac.Mz));
			}
		}
		if (!CS_0024_003C_003E8__locals263.yI5G2fYfK8b.Beams.Any((HtBeam htBeam) =>
		{
			if (htBeam.CaseLineLoads.Keys.Any((string k) => BnrN4eplSDQ(k, out var _, out var _)))
			{
				return true;
			}
			return htBeam.FrameLoads != null && htBeam.FrameLoads.Any((HtFrameLoadAssignment fl) => BnrN4eplSDQ(fl.LoadCase, out var _, out var _));
		}) && CS_0024_003C_003E8__locals263.yI5G2fYfK8b.StoryMasses != null && CS_0024_003C_003E8__locals263.yI5G2fYfK8b.StoryMasses.Any((HtStoryMass htStoryMass) => !(Math.Abs(htStoryMass.Fx) <= 0.01) || Math.Abs(htStoryMass.Fy) > 0.01))
		{
			foreach (HtStoryMass s2 in CS_0024_003C_003E8__locals263.yI5G2fYfK8b.StoryMasses)
			{
				if (!hashSet8.Contains(s2.StoryIndex) && !list14.Any((double zSl) => Math.Abs(zSl - s2.Elevation) < 0.25))
				{
					int num40 = CS_0024_003C_003E8__locals263.q7VG2GP78AU(s2.Xcm, s2.Ycm, s2.Elevation);
					string text18 = CS_0024_003C_003E8__locals263.YPDG2QeXY4A(s2.StoryIndex, s2.Elevation);
					if (!string.IsNullOrEmpty(text18))
					{
						list16.Add(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTASSIGN  \"{0}\"  DIAPHRAGM \"{1}\"", num40, text18));
					}
					if (!(Math.Abs(s2.Fx) <= 0.01))
					{
						list15.Add(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTLOAD  \"{0}\"  LOADPATTERN \"WindX\"  FX {1:0.###}", num40, s2.Fx));
					}
					if (Math.Abs(s2.Fy) > 0.01)
					{
						list15.Add(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  POINTLOAD  \"{0}\"  LOADPATTERN \"WindY\"  FY {1:0.###}", num40, s2.Fy));
					}
				}
			}
		}
		if (list16.Count > 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ POINT DIAPHRAGM ASSIGNMENTS");
			foreach (string item53 in list16.Distinct())
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(item53);
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		}
		if (list15.Count > 0)
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ POINT LOADS - FORCE");
			foreach (string item54 in list15)
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(item54);
			}
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ MASS SOURCE");
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MASSSOURCE  \"MassSource\"  ISDEFAULT \"YES\"  ELEMENTS \"YES\"  MASSES \"NO\"  LOADS \"YES\"");
		HashSet<string> hashSet9 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (HtRevitLoadCase item55 in list13)
		{
			string text19 = (item55.Nature ?? item55.Name).ToUpperInvariant();
			if (!text19.Contains("WIND") && !text19.Contains("GIO") && (item55.Nature == null || !item55.Nature.Equals("Wind", StringComparison.OrdinalIgnoreCase)))
			{
				double num41 = ((!text19.Contains("LIVE") && !text19.Contains("LL")) ? 1.0 : 0.5);
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  MASSSOURCE  \"MassSource\"  LOAD \"{0}\"  SF {1:0.###}", item55.Name, num41));
				hashSet9.Add(item55.Name);
			}
		}
		if (!hashSet9.Contains("Dead"))
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MASSSOURCE  \"MassSource\"  LOAD \"Dead\"  SF 1.000");
		}
		if (!hashSet9.Contains("WALL"))
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MASSSOURCE  \"MassSource\"  LOAD \"WALL\"  SF 1.000");
		}
		if (!hashSet9.Contains("SDL"))
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MASSSOURCE  \"MassSource\"  LOAD \"SDL\"   SF 1.000");
		}
		if (!hashSet9.Contains("LL") && !hashSet9.Contains("LIVE"))
		{
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("  MASSSOURCE  \"MassSource\"  LOAD \"LL\"    SF 0.500");
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ LOAD COMBINATIONS");
		foreach (HtRevitLoadCombination item56 in (CS_0024_003C_003E8__locals263.yI5G2fYfK8b.RevitCombinations.Count <= 0) ? new List<HtRevitLoadCombination>
		{
			new HtRevitLoadCombination
			{
				Name = "UCOMBO1",
				Type = "Combination",
				Components = 
				{
					{ "Dead", 1.1 },
					{ "WALL", 1.2 },
					{ "SDL", 1.2 },
					{ "LL", 1.3 }
				}
			},
			new HtRevitLoadCombination
			{
				Name = "UCOMBO2",
				Type = "Combination",
				Components = 
				{
					{ "Dead", 1.0 },
					{ "WALL", 1.0 },
					{ "SDL", 1.0 },
					{ "LL", 1.0 }
				}
			}
		} : CS_0024_003C_003E8__locals263.yI5G2fYfK8b.RevitCombinations)
		{
			string arg6 = ((!string.Equals(item56.Type, "Envelope", StringComparison.OrdinalIgnoreCase)) ? "LINEAR ADD" : "ENVELOPE");
			CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  COMBO  \"{0}\"  TYPE \"{1}\"", item56.Name, arg6));
			foreach (KeyValuePair<string, double> component in item56.Components)
			{
				CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine(string.Format(CS_0024_003C_003E8__locals263.OqMG26eg01e, "  COMBO  \"{0}\"  LOAD \"{1}\"  SF {2:0.###}", item56.Name, component.Key, component.Value));
			}
		}
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine();
		CS_0024_003C_003E8__locals263.zyHG20elU72.AppendLine("$ END OF FILE");
		return CS_0024_003C_003E8__locals263.zyHG20elU72.ToString();
	}

	public static bool U7INEgihgkJ(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, out string string_1)
	{
		string_1 = string.Empty;
		try
		{
			string contents = bNWNEqGAgcN(yju4XAN5B8vaWQyoLta7_0);
			File.WriteAllText(string_0, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}
		catch (Exception ex)
		{
			string_1 = ex.Message;
			return false;
		}
	}

	public static bool UVCNEaeVjx1(HtFemEngine yju4XAN5B8vaWQyoLta7_0, out string string_0, string string_1 = "B25")
	{
		string_0 = string.Empty;
		try
		{
			vBQNEONln0y("CSI.ETABS.API.ETABSObject", out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var obj);
			if (obj == null)
			{
				string_0 = "Khong tim thay ETABS dang mo. Vui long khoi dong ETABS truoc khi xuat.";
				return false;
			}
			cSapModel sapModel = ((cOAPI)obj).SapModel;
			int value;
			int value2;
			int num2;
			int num3;
			int num4;
			Dictionary<int, string> dictionary;
			Dictionary<int, string> dictionary2;
			int num10;
			int num11;
			int num12;
			Dictionary<int, string> dictionary4;
			Dictionary<string, string> dictionary5;
			Dictionary<int, string> dictionary6;
			HashSet<string> hashSet4;
			string phLG2pv3xvU;
			int num29;
			List<HtRevitLoadCase> list2;
			object obj33;
			if (sapModel != null)
			{
				sapModel.SetPresentUnits(eUnits.kN_m_C);
				try
				{
					sapModel.SetModelIsLocked(Lockit: false);
				}
				catch
				{
				}
				value = urNNEACrOCs(sapModel, yju4XAN5B8vaWQyoLta7_0);
				value2 = EbNNEY5DPMY(sapModel, yju4XAN5B8vaWQyoLta7_0);
				string AwXG2dExSFN = ((!string.IsNullOrEmpty(string_1)) ? string_1 : "B25");
				double e = 30000000.0;
				if (yju4XAN5B8vaWQyoLta7_0.Columns.Count > 0 && yju4XAN5B8vaWQyoLta7_0.Columns[0].E > 1000000.0)
				{
					e = yju4XAN5B8vaWQyoLta7_0.Columns[0].E;
				}
				int NumberNames = 0;
				string[] MyName = null;
				bool flag = false;
				if (sapModel.PropMaterial.GetNameList(ref NumberNames, ref MyName) == 0 && NumberNames > 0 && MyName != null)
				{
					string text = MyName.FirstOrDefault((string m) => string.Equals(m, AwXG2dExSFN, StringComparison.OrdinalIgnoreCase));
					if (text != null)
					{
						AwXG2dExSFN = text;
						flag = true;
					}
					else
					{
						string text2 = MyName.FirstOrDefault((string m) => m.IndexOf("conc", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("4000", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("b2", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("c2", StringComparison.OrdinalIgnoreCase) >= 0);
						if (text2 != null)
						{
							AwXG2dExSFN = text2;
							flag = true;
						}
					}
				}
				if (!flag)
				{
					try
					{
						sapModel.PropMaterial.SetMaterial(AwXG2dExSFN, eMatType.Concrete);
						sapModel.PropMaterial.SetMPIsotropic(AwXG2dExSFN, e, 0.2, 1E-05);
						sapModel.PropMaterial.SetWeightAndMass(AwXG2dExSFN, 1, 25.0);
					}
					catch
					{
					}
				}
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "C{0:0}x{1:0}", column.Width * 1000.0, column.Height * 1000.0);
					if (hashSet.Add(text3))
					{
						sapModel.PropFrame.SetRectangle(text3, AwXG2dExSFN, column.Height, column.Width);
					}
				}
				foreach (HtBeam item3 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam htBeam) => !htBeam.IsNullSection))
				{
					string text4 = string.Format(CultureInfo.InvariantCulture, "B{0:0}x{1:0}", item3.Width * 1000.0, item3.Height * 1000.0);
					if (hashSet.Add(text4))
					{
						sapModel.PropFrame.SetRectangle(text4, AwXG2dExSFN, item3.Height, item3.Width);
					}
				}
				HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (HtSlab slab in yju4XAN5B8vaWQyoLta7_0.Slabs)
				{
					if (svIN4i4a6pf(slab))
					{
						continue;
					}
					string text5 = string.Format(CultureInfo.InvariantCulture, "S{0:0}", slab.Thickness * 1000.0);
					if (hashSet2.Add(text5))
					{
						try
						{
							sapModel.PropArea.SetSlab(text5, eSlabType.Slab, eShellType.ShellThin, AwXG2dExSFN, slab.Thickness);
						}
						catch
						{
						}
					}
				}
				if (hashSet2.Count == 0 && yju4XAN5B8vaWQyoLta7_0.Walls.Count == 0)
				{
					try
					{
						sapModel.PropArea.SetSlab("S100", eSlabType.Slab, eShellType.ShellThin, AwXG2dExSFN, 0.1);
					}
					catch
					{
					}
				}
				HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (HtWall wall2 in yju4XAN5B8vaWQyoLta7_0.Walls)
				{
					double num = ((wall2.Thickness <= 0.0) ? 0.2 : wall2.Thickness);
					string text6 = (string.IsNullOrWhiteSpace(wall2.SectionName) ? string.Format(CultureInfo.InvariantCulture, "W{0:0}", num * 1000.0) : wall2.SectionName);
					if (hashSet3.Add(text6))
					{
						uLaNEto1kjT(sapModel, text6, AwXG2dExSFN, num);
					}
					if (!string.IsNullOrWhiteSpace(wall2.PierLabel))
					{
						nhyNEzxWn3E(sapModel, wall2.PierLabel.Trim());
					}
				}
				num2 = 0;
				num3 = 0;
				num4 = 0;
				dictionary = new Dictionary<int, string>();
				List<string> list = new List<string>();
				dictionary2 = new Dictionary<int, string>();
				int NumberNames2 = 0;
				string[] MyName2 = null;
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				try
				{
					if (sapModel.FrameObj.GetNameList(ref NumberNames2, ref MyName2) == 0 && NumberNames2 > 0 && MyName2 != null)
					{
						string[] array = MyName2;
						foreach (string text7 in array)
						{
							string Point = "";
							string Point2 = "";
							if (sapModel.FrameObj.GetPoints(text7, ref Point, ref Point2) == 0)
							{
								double X = 0.0;
								double Y = 0.0;
								double Z = 0.0;
								double X2 = 0.0;
								double Y2 = 0.0;
								double Z2 = 0.0;
								sapModel.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
								sapModel.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
								string key = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}_{3:F2}_{4:F2}_{5:F2}", X, Y, Z, X2, Y2, Z2);
								string key2 = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}_{3:F2}_{4:F2}_{5:F2}", X2, Y2, Z2, X, Y, Z);
								dictionary3[key] = text7;
								dictionary3[key2] = text7;
							}
						}
					}
				}
				catch
				{
				}
				foreach (HtColumn column2 in yju4XAN5B8vaWQyoLta7_0.Columns)
				{
					if (column2.NBot == null || column2.NTop == null)
					{
						continue;
					}
					string propName = string.Format(CultureInfo.InvariantCulture, "C{0:0}x{1:0}", column2.Width * 1000.0, column2.Height * 1000.0);
					string Name = (string.IsNullOrEmpty(column2.Name) ? $"C{column2.Id}" : column2.Name);
					if (list.Contains(Name))
					{
						Name = $"{Name}_S{column2.Story}";
					}
					string key3 = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}_{3:F2}_{4:F2}_{5:F2}", column2.NBot.X, column2.NBot.Y, column2.NBot.Z, column2.NTop.X, column2.NTop.Y, column2.NTop.Z);
					bool flag2 = false;
					if (!dictionary3.TryGetValue(key3, out var value3) || string.IsNullOrEmpty(value3))
					{
						int num6 = sapModel.FrameObj.AddByCoord(column2.NBot.X, column2.NBot.Y, column2.NBot.Z, column2.NTop.X, column2.NTop.Y, column2.NTop.Z, ref Name, propName);
						if (num6 != 0)
						{
							num6 = sapModel.FrameObj.AddByCoord(column2.NBot.X, column2.NBot.Y, column2.NBot.Z, column2.NTop.X, column2.NTop.Y, column2.NTop.Z, ref Name, "None");
							if (num6 == 0)
							{
								try
								{
									sapModel.FrameObj.SetSection(Name, propName);
								}
								catch
								{
								}
							}
						}
						flag2 = num6 == 0;
					}
					else
					{
						Name = value3;
						try
						{
							sapModel.FrameObj.SetSection(Name, propName);
						}
						catch
						{
						}
						flag2 = true;
					}
					if (!flag2)
					{
						continue;
					}
					double num7;
					for (num7 = column2.RotationDeg + 90.0; num7 >= 360.0; num7 -= 360.0)
					{
					}
					for (; num7 < 0.0; num7 += 360.0)
					{
					}
					int num8 = -1;
					try
					{
						num8 = sapModel.FrameObj.SetLocalAxes(Name, num7);
					}
					catch
					{
						num8 = -1;
					}
					if (num8 != 0)
					{
						try
						{
							num8 = sapModel.FrameObj.SetLocalAxes(Name, num7);
						}
						catch
						{
							num8 = -1;
						}
					}
					if (num8 != 0)
					{
						try
						{
							Type type = sapModel.FrameObj.GetType();
							MethodInfo method = type.GetMethod("SetLocalAxes", new Type[2]
							{
								typeof(string),
								typeof(double)
							});
							if (!(method != null))
							{
								MethodInfo method2 = type.GetMethod("SetLocalAxes", new Type[3]
								{
									typeof(string),
									typeof(double),
									typeof(eItemType)
								});
								if (method2 != null)
								{
									num8 = (int)method2.Invoke(sapModel.FrameObj, new object[3]
									{
										Name,
										num7,
										eItemType.Objects
									});
								}
							}
							else
							{
								num8 = (int)method.Invoke(sapModel.FrameObj, new object[2] { Name, num7 });
							}
						}
						catch
						{
						}
					}
					if (num8 == 0)
					{
						num3++;
					}
					if (column2.Releases != null && column2.Releases.Any((bool v) => v))
					{
						j8KN4HpqlwF(sapModel, Name, column2.Releases);
					}
					num2++;
					dictionary[column2.Id] = Name;
					list.Add(Name);
				}
				foreach (HtBeam item4 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam htBeam) => !htBeam.IsNullSection))
				{
					if (item4.N1 == null || item4.N2 == null)
					{
						continue;
					}
					string propName2 = string.Format(CultureInfo.InvariantCulture, "B{0:0}x{1:0}", item4.Width * 1000.0, item4.Height * 1000.0);
					string Name2 = (string.IsNullOrEmpty(item4.Name) ? $"B{item4.Id}" : item4.Name);
					if (dictionary2.Values.Contains(Name2))
					{
						Name2 = $"{Name2}_S{item4.Story}";
					}
					string key4 = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}_{3:F2}_{4:F2}_{5:F2}", item4.N1.X, item4.N1.Y, item4.N1.Z, item4.N2.X, item4.N2.Y, item4.N2.Z);
					bool flag3 = false;
					if (!dictionary3.TryGetValue(key4, out var value4) || string.IsNullOrEmpty(value4))
					{
						int num9 = sapModel.FrameObj.AddByCoord(item4.N1.X, item4.N1.Y, item4.N1.Z, item4.N2.X, item4.N2.Y, item4.N2.Z, ref Name2, propName2);
						if (num9 != 0)
						{
							num9 = sapModel.FrameObj.AddByCoord(item4.N1.X, item4.N1.Y, item4.N1.Z, item4.N2.X, item4.N2.Y, item4.N2.Z, ref Name2, "None");
							if (num9 == 0)
							{
								try
								{
									sapModel.FrameObj.SetSection(Name2, propName2);
								}
								catch
								{
								}
							}
						}
						flag3 = num9 == 0;
					}
					else
					{
						Name2 = value4;
						try
						{
							sapModel.FrameObj.SetSection(Name2, propName2);
						}
						catch
						{
						}
						flag3 = true;
					}
					if (flag3)
					{
						num4++;
						dictionary2[item4.Id] = Name2;
						try
						{
							sapModel.FrameObj.SetAutoMesh(Name2, AutoMesh: true, AutoMeshAtPoints: true, AutoMeshAtLines: true, 0, 0.0);
						}
						catch
						{
						}
						try
						{
							sapModel.FrameObj.SetEndLengthOffset(Name2, AutoOffset: true, 0.0, 0.0, 0.5);
						}
						catch
						{
						}
						if (item4.Releases != null && item4.Releases.Any((bool v) => v))
						{
							j8KN4HpqlwF(sapModel, Name2, item4.Releases);
						}
					}
				}
				num10 = 0;
				num11 = 0;
				num12 = 0;
				dictionary4 = new Dictionary<int, string>();
				dictionary5 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				dictionary6 = new Dictionary<int, string>();
				hashSet4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				phLG2pv3xvU = "D1";
				if (yju4XAN5B8vaWQyoLta7_0.Diaphragms != null && yju4XAN5B8vaWQyoLta7_0.Diaphragms.Count > 0)
				{
					HashSet<string> hashSet5 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (StoryDiaphragm diaphragm in yju4XAN5B8vaWQyoLta7_0.Diaphragms)
					{
						if (diaphragm == null || diaphragm.Mode == HtDiaphragmMode.None)
						{
							continue;
						}
						string text8 = ((!string.IsNullOrWhiteSpace(diaphragm.Name)) ? diaphragm.Name.Trim() : "D1");
						if (hashSet5.Add(text8))
						{
							try
							{
								sapModel.Diaphragm.SetDiaphragm(text8, diaphragm.Mode == HtDiaphragmMode.SemiRigid);
							}
							catch
							{
							}
						}
					}
					StoryDiaphragm storyDiaphragm2 = yju4XAN5B8vaWQyoLta7_0.Diaphragms.FirstOrDefault((StoryDiaphragm d) => d != null && d.Mode != HtDiaphragmMode.None);
					if (storyDiaphragm2 != null && !string.IsNullOrWhiteSpace(storyDiaphragm2.Name))
					{
						phLG2pv3xvU = storyDiaphragm2.Name.Trim();
					}
				}
				else
				{
					try
					{
						sapModel.Diaphragm.SetDiaphragm(phLG2pv3xvU, SemiRigid: false);
					}
					catch
					{
					}
				}
				int num13 = 1;
				foreach (HtSlab s in yju4XAN5B8vaWQyoLta7_0.Slabs)
				{
					bool flag4 = svIN4i4a6pf(s);
					double sLlGfLIO8RF = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? 3.42;
					double[] X3;
					double[] Y3;
					double[] Z3;
					if (s.Boundary == null || s.Boundary.Count < 3)
					{
						X3 = new double[4] { s.X1, s.X2, s.X2, s.X1 };
						Y3 = new double[4] { s.Y1, s.Y1, s.Y2, s.Y2 };
						Z3 = new double[4] { sLlGfLIO8RF, sLlGfLIO8RF, sLlGfLIO8RF, sLlGfLIO8RF };
					}
					else
					{
						X3 = s.Boundary.Select((HtVec p) => p.X).ToArray();
						Y3 = s.Boundary.Select((HtVec p) => p.Y).ToArray();
						Z3 = s.Boundary.Select((HtVec p) => (!(Math.Abs(p.Z) <= 0.0001)) ? p.Z : sLlGfLIO8RF).ToArray();
					}
					if (!flag4)
					{
						string propName3 = string.Format(CultureInfo.InvariantCulture, "S{0:0}", s.Thickness * 1000.0);
						string Name3 = (string.IsNullOrEmpty(s.Name) ? $"F{s.Id}" : s.Name);
						int num14 = sapModel.AreaObj.AddByCoord(X3.Length, ref X3, ref Y3, ref Z3, ref Name3, propName3);
						if (num14 != 0)
						{
							num14 = sapModel.AreaObj.AddByCoord(X3.Length, ref X3, ref Y3, ref Z3, ref Name3, "None");
							if (num14 == 0)
							{
								sapModel.AreaObj.SetProperty(Name3, propName3);
							}
						}
						if (num14 != 0)
						{
							continue;
						}
						num10++;
						dictionary4[s.Id] = Name3;
						if (!string.IsNullOrEmpty(s.Name))
						{
							dictionary5[s.Name] = Name3;
						}
						try
						{
							sapModel.AreaObj.SetEdgeConstraint(Name3, ConstraintExists: true);
						}
						catch
						{
						}
						try
						{
							sapModel.AreaObj.SetAutoMesh(Name3, 2, 0, 0, 0.5, 0.5, PointOnEdgeFromLine: true, PointOnEdgeFromPoint: true, ExtendCookieCutLines: false, 0.0, 0.5, LocalAxesOnEdge: false, LocalAxesOnFace: false, RestraintsOnEdge: false, RestraintsOnFace: false, "", SubMesh: true, 0.5);
						}
						catch
						{
						}
						string text9 = K78G2YfN2YG(s.Story, (Z3.Length != 0) ? Z3[0] : sLlGfLIO8RF);
						if (!string.IsNullOrEmpty(text9))
						{
							try
							{
								sapModel.AreaObj.SetDiaphragm(Name3, text9);
							}
							catch
							{
							}
						}
						if (s.Holes == null || s.Holes.Count <= 0)
						{
							continue;
						}
						foreach (List<HtVec> hole in s.Holes)
						{
							if (hole == null || hole.Count < 3)
							{
								continue;
							}
							double[] X4 = hole.Select((HtVec p) => p.X).ToArray();
							double[] Y4 = hole.Select((HtVec p) => p.Y).ToArray();
							double[] Z4 = hole.Select((HtVec p) => (!(Math.Abs(p.Z) <= 0.0001)) ? p.Z : sLlGfLIO8RF).ToArray();
							string Name4 = $"OP_H{num13++}";
							if (sapModel.AreaObj.AddByCoord(X4.Length, ref X4, ref Y4, ref Z4, ref Name4, "None") == 0)
							{
								try
								{
									sapModel.AreaObj.SetOpening(Name4, IsOpening: true);
								}
								catch
								{
								}
								num12++;
								hashSet4.Add(Name4);
							}
						}
						continue;
					}
					string Name5 = (string.IsNullOrEmpty(s.Name) ? $"OP{num13++}" : s.Name);
					if (sapModel.AreaObj.AddByCoord(X3.Length, ref X3, ref Y3, ref Z3, ref Name5, "None") == 0)
					{
						try
						{
							sapModel.AreaObj.SetOpening(Name5, IsOpening: true);
						}
						catch
						{
						}
						num12++;
						hashSet4.Add(Name5);
					}
				}
				foreach (HtWall wall3 in yju4XAN5B8vaWQyoLta7_0.Walls)
				{
					if (wall3 == null || wall3.Length < 0.05 || wall3.Height < 0.05)
					{
						continue;
					}
					double num15 = Math.Min(wall3.ZBot, wall3.ZTop);
					double num16 = Math.Max(wall3.ZBot, wall3.ZTop);
					double num17 = ((wall3.Thickness <= 0.0) ? 0.2 : wall3.Thickness);
					string propName4 = ((!string.IsNullOrWhiteSpace(wall3.SectionName)) ? wall3.SectionName : string.Format(CultureInfo.InvariantCulture, "W{0:0}", num17 * 1000.0));
					string Name6 = ((!string.IsNullOrWhiteSpace(wall3.Name)) ? wall3.Name : $"W{wall3.Id}");
					double[] X5 = new double[4] { wall3.X1, wall3.X2, wall3.X2, wall3.X1 };
					double[] Y5 = new double[4] { wall3.Y1, wall3.Y2, wall3.Y2, wall3.Y1 };
					double[] Z5 = new double[4] { num15, num15, num16, num16 };
					int num18 = sapModel.AreaObj.AddByCoord(4, ref X5, ref Y5, ref Z5, ref Name6, propName4);
					if (num18 != 0)
					{
						num18 = sapModel.AreaObj.AddByCoord(4, ref X5, ref Y5, ref Z5, ref Name6, "None");
						if (num18 == 0)
						{
							sapModel.AreaObj.SetProperty(Name6, propName4);
						}
					}
					if (num18 != 0)
					{
						continue;
					}
					num11++;
					dictionary6[wall3.Id] = Name6;
					try
					{
						sapModel.AreaObj.SetEdgeConstraint(Name6, ConstraintExists: true);
					}
					catch
					{
					}
					try
					{
						sapModel.AreaObj.SetAutoMesh(Name6, 2, 0, 0, 0.5, 0.5, PointOnEdgeFromLine: true, PointOnEdgeFromPoint: true, ExtendCookieCutLines: false, 0.0, 0.5, LocalAxesOnEdge: false, LocalAxesOnFace: false, RestraintsOnEdge: false, RestraintsOnFace: false, "", SubMesh: true, 0.5);
					}
					catch
					{
					}
					if (!string.IsNullOrWhiteSpace(wall3.PierLabel))
					{
						JH0N4Vlrkae(sapModel, Name6, wall3.PierLabel.Trim());
					}
					if (!string.IsNullOrWhiteSpace(wall3.SpandrelLabel))
					{
						pkGN4n0P4nO(sapModel, Name6, wall3.SpandrelLabel.Trim());
					}
					if (wall3.Openings == null || wall3.Openings.Count <= 0)
					{
						continue;
					}
					double length = wall3.Length;
					double num19 = (wall3.X2 - wall3.X1) / length;
					double num20 = (wall3.Y2 - wall3.Y1) / length;
					foreach (FemWallOpening opening in wall3.Openings)
					{
						if (opening == null)
						{
							continue;
						}
						double[] X6;
						double[] Y6;
						double[] Z6;
						if (opening.Boundary == null || opening.Boundary.Count < 3)
						{
							double num21 = Math.Max(0.02, Math.Min(length - 0.02, Math.Min(opening.X1, opening.X2)));
							double num22 = Math.Max(0.02, Math.Min(length - 0.02, Math.Max(opening.X1, opening.X2)));
							double num23 = Math.Min(opening.Z1, opening.Z2);
							double num24 = Math.Max(opening.Z1, opening.Z2);
							bool flag5 = !(num23 < num15 - 0.0001) && num24 <= num16 + 0.0001;
							double num25 = Math.Max(num15 + 0.02, Math.Min(num16 - 0.02, (!flag5) ? (num15 + num23) : num23));
							double num26 = Math.Max(num15 + 0.02, Math.Min(num16 - 0.02, flag5 ? num24 : (num15 + num24)));
							if (num22 - num21 <= 0.05 || num26 - num25 <= 0.05)
							{
								continue;
							}
							X6 = new double[4]
							{
								wall3.X1 + num19 * num21,
								wall3.X1 + num19 * num22,
								wall3.X1 + num19 * num22,
								wall3.X1 + num19 * num21
							};
							Y6 = new double[4]
							{
								wall3.Y1 + num20 * num21,
								wall3.Y1 + num20 * num22,
								wall3.Y1 + num20 * num22,
								wall3.Y1 + num20 * num21
							};
							Z6 = new double[4] { num25, num25, num26, num26 };
						}
						else
						{
							X6 = opening.Boundary.Select((HtVec p) => p.X).ToArray();
							Y6 = opening.Boundary.Select((HtVec p) => p.Y).ToArray();
							Z6 = opening.Boundary.Select((HtVec p) => p.Z).ToArray();
						}
						string Name7 = $"OP_W{num13++}";
						if (sapModel.AreaObj.AddByCoord(X6.Length, ref X6, ref Y6, ref Z6, ref Name7, "None") == 0)
						{
							try
							{
								sapModel.AreaObj.SetOpening(Name7, IsOpening: true);
							}
							catch
							{
							}
							num12++;
							hashSet4.Add(Name7);
						}
					}
				}
				double num27 = double.MaxValue;
				foreach (HtColumn column3 in yju4XAN5B8vaWQyoLta7_0.Columns)
				{
					if (column3.NBot != null && column3.NBot.Z < num27)
					{
						num27 = column3.NBot.Z;
					}
				}
				foreach (HtWall wall4 in yju4XAN5B8vaWQyoLta7_0.Walls)
				{
					double num28 = Math.Min(wall4.ZBot, wall4.ZTop);
					if (num28 < num27)
					{
						num27 = num28;
					}
				}
				if (num27 == double.MaxValue)
				{
					num27 = 0.0;
				}
				num29 = 0;
				bool[] Value = new bool[6] { true, true, true, true, true, true };
				HashSet<string> hashSet6 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				HashSet<string> hashSet7 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (HtNode node in yju4XAN5B8vaWQyoLta7_0.Nodes)
				{
					if (node == null)
					{
						continue;
					}
					bool flag6 = node.Restraints != null && node.Restraints.Length >= 6;
					bool flag7 = node.Springs != null && node.Springs.Length != 0 && node.Springs.Any((double v) => v > 0.0);
					if (!flag6 && !flag7)
					{
						continue;
					}
					string Name8 = $"Nd_{node.Id}";
					try
					{
						if (sapModel.PointObj.AddCartesian(node.X, node.Y, node.Z, ref Name8, "Global") != 0)
						{
							continue;
						}
						string item = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}", node.X, node.Y, node.Z);
						hashSet7.Add(item);
						if (flag6)
						{
							bool[] Value2 = new bool[6];
							for (int num30 = 0; num30 < 6; num30++)
							{
								Value2[num30] = node.Restraints[num30];
							}
							if (sapModel.PointObj.SetRestraint(Name8, ref Value2) == 0)
							{
								hashSet6.Add(Name8);
								num29++;
							}
						}
						if (flag7)
						{
							double[] array2 = new double[6];
							for (int num31 = 0; num31 < Math.Min(6, node.Springs.Length); num31++)
							{
								array2[num31] = node.Springs[num31];
							}
							hs5N4sIftlb(sapModel, Name8, array2);
						}
					}
					catch
					{
					}
				}
				foreach (string item5 in list)
				{
					string Point3 = "";
					string Point4 = "";
					if (sapModel.FrameObj.GetPoints(item5, ref Point3, ref Point4) == 0)
					{
						double X7 = 0.0;
						double Y7 = 0.0;
						double Z7 = 0.0;
						double X8 = 0.0;
						double Y8 = 0.0;
						double Z8 = 0.0;
						sapModel.PointObj.GetCoordCartesian(Point3, ref X7, ref Y7, ref Z7);
						sapModel.PointObj.GetCoordCartesian(Point4, ref X8, ref Y8, ref Z8);
						string text10 = ((Z7 > Z8) ? Point4 : Point3);
						double num32 = ((Z7 > Z8) ? X8 : X7);
						double num33 = ((Z7 > Z8) ? Y8 : Y7);
						double num34 = Math.Min(Z7, Z8);
						string item2 = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}", num32, num33, num34);
						if (Math.Abs(num34 - num27) < 0.1 && !hashSet7.Contains(item2) && hashSet6.Add(text10) && sapModel.PointObj.SetRestraint(text10, ref Value) == 0)
						{
							num29++;
						}
					}
				}
				foreach (HtWall wall5 in yju4XAN5B8vaWQyoLta7_0.Walls)
				{
					if (!wall5.AutoRestrainBase)
					{
						continue;
					}
					double num35 = Math.Min(wall5.ZBot, wall5.ZTop);
					if (!(Math.Abs(num35 - num27) < 0.1))
					{
						continue;
					}
					(double, double)[] array3 = new (double, double)[2]
					{
						(wall5.X1, wall5.Y1),
						(wall5.X2, wall5.Y2)
					};
					for (int num5 = 0; num5 < array3.Length; num5++)
					{
						(double, double) tuple = array3[num5];
						string text11 = string.Format(CultureInfo.InvariantCulture, "{0:F2}_{1:F2}_{2:F2}", tuple.Item1, tuple.Item2, num35);
						if (hashSet7.Contains(text11))
						{
							continue;
						}
						string Name9 = $"WBase_{wall5.Id}_{text11}";
						try
						{
							if (sapModel.PointObj.AddCartesian(tuple.Item1, tuple.Item2, num35, ref Name9, "Global") == 0 && hashSet6.Add(Name9) && sapModel.PointObj.SetRestraint(Name9, ref Value) == 0)
							{
								num29++;
							}
						}
						catch
						{
						}
					}
				}
				list2 = ((yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count <= 0) ? new List<HtRevitLoadCase>
				{
					new HtRevitLoadCase
					{
						Name = "Dead",
						Nature = "Dead",
						SelfWeightMultiplier = 1.0
					},
					new HtRevitLoadCase
					{
						Name = "WALL",
						Nature = "SuperDead",
						SelfWeightMultiplier = 0.0
					},
					new HtRevitLoadCase
					{
						Name = "SDL",
						Nature = "SuperDead",
						SelfWeightMultiplier = 0.0
					},
					new HtRevitLoadCase
					{
						Name = "LL",
						Nature = "Live",
						SelfWeightMultiplier = 0.0
					}
				} : yju4XAN5B8vaWQyoLta7_0.RevitLoadCases);
				int NumberNames3 = 0;
				string[] MyName3 = null;
				sapModel.LoadPatterns.GetNameList(ref NumberNames3, ref MyName3);
				HashSet<string> hashSet8 = new HashSet<string>(MyName3 ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
				foreach (HtRevitLoadCase item6 in list2)
				{
					try
					{
						eLoadPatternType myType = eLoadPatternType.Other;
						string text12 = (item6.Nature ?? item6.Name).ToUpperInvariant();
						if (text12.Contains("DEAD") || text12.Contains("SW") || !(item6.SelfWeightMultiplier <= 0.5))
						{
							myType = eLoadPatternType.Dead;
						}
						else if (!text12.Contains("LIVE") && !text12.Contains("LL") && !text12.Contains("HT"))
						{
							if (!text12.Contains("WALL") && !text12.Contains("SDL"))
							{
								if (text12.Contains("WIND") || text12.Contains("GIO"))
								{
									myType = eLoadPatternType.Wind;
								}
							}
							else
							{
								myType = eLoadPatternType.SuperDead;
							}
						}
						else
						{
							myType = eLoadPatternType.Live;
						}
						if (!hashSet8.Contains(item6.Name))
						{
							sapModel.LoadPatterns.Add(item6.Name, myType, item6.SelfWeightMultiplier);
						}
						else
						{
							sapModel.LoadPatterns.SetSelfWTMultiplier(item6.Name, item6.SelfWeightMultiplier);
						}
					}
					catch
					{
					}
				}
				bool flag8 = list2.Any((HtRevitLoadCase c) => c.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase));
				bool flag9 = list2.Any((HtRevitLoadCase c) => c.Name.Equals("Live", StringComparison.OrdinalIgnoreCase));
				if (!flag8)
				{
					try
					{
						sapModel.LoadCases.Delete("Dead");
					}
					catch
					{
					}
					try
					{
						sapModel.LoadPatterns.Delete("Dead");
					}
					catch
					{
					}
				}
				if (!flag9)
				{
					try
					{
						sapModel.LoadCases.Delete("Live");
					}
					catch
					{
					}
					try
					{
						sapModel.LoadPatterns.Delete("Live");
					}
					catch
					{
					}
				}
				HtRevitLoadCase? htRevitLoadCase = list2.FirstOrDefault((HtRevitLoadCase c) => c.IsSelfWeight || c.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase));
				if (htRevitLoadCase == null)
				{
					obj33 = null;
				}
				else
				{
					obj33 = htRevitLoadCase.Name;
					if (obj33 != null)
					{
						goto IL_17c1;
					}
				}
				obj33 = "Dead";
				goto IL_17c1;
			}
			string_0 = "Khong ket noi duoc voi SapModel cua ETABS.";
			return false;
			IL_17c1:
			string object_ = (string)obj33;
			foreach (HtBeam b in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam htBeam) => !htBeam.IsNullSection))
			{
				string text13;
				if (dictionary2.TryGetValue(b.Id, out var value5))
				{
					text13 = value5;
				}
				else
				{
					text13 = (string.IsNullOrEmpty(b.Name) ? $"B{b.Id}" : b.Name);
				}
				HashSet<string> hashSet9 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				if (b.FrameLoads != null && b.FrameLoads.Count > 0)
				{
					foreach (HtFrameLoadAssignment frameLoad in b.FrameLoads)
					{
						if (frameLoad != null && !string.IsNullOrWhiteSpace(frameLoad.LoadCase))
						{
							pkeN4L9QNCM(sapModel, text13, frameLoad, b.L);
							hashSet9.Add(frameLoad.LoadCase);
						}
					}
				}
				if (b.PartialLoads != null && b.PartialLoads.Count > 0)
				{
					double num36 = Math.Max(0.1, b.L);
					foreach (HtBeamPartialLoad BfnGfMpX9mI in b.PartialLoads)
					{
						if (hashSet9.Contains(BfnGfMpX9mI.LoadCase) && b.FrameLoads != null && b.FrameLoads.Any((HtFrameLoadAssignment f) => f.LoadCase.Equals(BfnGfMpX9mI.LoadCase, StringComparison.OrdinalIgnoreCase)))
						{
							continue;
						}
						double num37 = Math.Max(0.0, Math.Min(1.0, BfnGfMpX9mI.StartOffset / num36));
						double num38 = Math.Max(0.0, Math.Min(1.0, (BfnGfMpX9mI.StartOffset + BfnGfMpX9mI.Length) / num36));
						if (!(num38 <= num37 + 1E-06))
						{
							try
							{
								sapModel.FrameObj.SetLoadDistributed(text13, BfnGfMpX9mI.LoadCase, 1, 10, num37, num38, BfnGfMpX9mI.Q, BfnGfMpX9mI.Q, "Global", RelDist: true, Replace: false);
								hashSet9.Add(BfnGfMpX9mI.LoadCase);
							}
							catch
							{
							}
						}
					}
				}
				if (b.QWall > 0.01 && !hashSet9.Contains("WALL"))
				{
					try
					{
						HtRevitLoadCase? htRevitLoadCase2 = list2.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals("WALL", StringComparison.OrdinalIgnoreCase));
						object obj35;
						if (htRevitLoadCase2 == null)
						{
							obj35 = null;
						}
						else
						{
							obj35 = htRevitLoadCase2.Name;
							if (obj35 != null)
							{
								goto IL_1da1;
							}
						}
						obj35 = "WALL";
						goto IL_1da1;
						IL_1da1:
						string text14 = (string)obj35;
						if (!hashSet9.Contains(text14))
						{
							sapModel.FrameObj.SetLoadDistributed(text13, text14, 1, 10, 0.0, 1.0, b.QWall, b.QWall, "Global", RelDist: true, Replace: false);
							hashSet9.Add(text14);
						}
					}
					catch
					{
					}
				}
				foreach (KeyValuePair<string, double> caseLineLoad in b.CaseLineLoads)
				{
					if (hashSet9.Contains(caseLineLoad.Key) || !(Math.Abs(caseLineLoad.Value) > 0.01))
					{
						continue;
					}
					try
					{
						int dir = 10;
						double num39 = caseLineLoad.Value;
						if (BnrN4eplSDQ(caseLineLoad.Key, out var double_, out var double_2))
						{
							if (Math.Abs(double_) <= 0.5)
							{
								dir = 5;
								num39 = caseLineLoad.Value * double_2;
							}
							else
							{
								dir = 4;
								num39 = caseLineLoad.Value * double_;
							}
						}
						sapModel.FrameObj.SetLoadDistributed(text13, caseLineLoad.Key, 1, dir, 0.0, 1.0, num39, num39, "Global", RelDist: true, Replace: false);
						hashSet9.Add(caseLineLoad.Key);
					}
					catch
					{
					}
				}
				if (b.PointLoads != null && b.PointLoads.Count > 0)
				{
					double num40 = Math.Max(0.1, b.L);
					foreach (HtPointLoad pointLoad in b.PointLoads)
					{
						if (pointLoad != null && !(Math.Abs(pointLoad.P) < 1E-12))
						{
							double double_3 = Math.Max(0.0, Math.Min(1.0, pointLoad.DistanceFromN1 / num40));
							pGMN4Ub43JK(sapModel, text13, object_, 10, double_3, pointLoad.P);
						}
					}
				}
				if (yju4XAN5B8vaWQyoLta7_0.FemModel?.Loads == null)
				{
					continue;
				}
				foreach (FemFrameLoad item7 in yju4XAN5B8vaWQyoLta7_0.FemModel.Loads.Where((FemFrameLoad l) => l.PqZNSOVyZdB == b.Id && !l.lNJNSK8uVjR))
				{
					if (hashSet9.Contains(item7.Case))
					{
						continue;
					}
					try
					{
						int dir2 = 10;
						double val = 0.0 - item7.Force.Z;
						double val2 = 0.0 - item7.GGQNSghhbA2.Z;
						if (Math.Abs(item7.Force.X) <= 0.01)
						{
							if (Math.Abs(item7.Force.Y) > 0.01)
							{
								dir2 = 5;
								val = item7.Force.Y;
								val2 = item7.GGQNSghhbA2.Y;
							}
						}
						else
						{
							dir2 = 4;
							val = item7.Force.X;
							val2 = item7.GGQNSghhbA2.X;
						}
						sapModel.FrameObj.SetLoadDistributed(text13, item7.Case, 1, dir2, 0.0, 1.0, val, val2, "Global", RelDist: true, Replace: false);
						hashSet9.Add(item7.Case);
					}
					catch
					{
					}
				}
			}
			foreach (HtColumn column4 in yju4XAN5B8vaWQyoLta7_0.Columns)
			{
				if (column4.FrameLoads == null || column4.FrameLoads.Count == 0)
				{
					continue;
				}
				string string_2;
				if (dictionary.TryGetValue(column4.Id, out var value6))
				{
					string_2 = value6;
				}
				else
				{
					string_2 = (string.IsNullOrEmpty(column4.Name) ? $"C{column4.Id}" : column4.Name);
				}
				foreach (HtFrameLoadAssignment frameLoad2 in column4.FrameLoads)
				{
					if (frameLoad2 != null && !string.IsNullOrWhiteSpace(frameLoad2.LoadCase))
					{
						pkeN4L9QNCM(sapModel, string_2, frameLoad2, column4.L);
					}
				}
			}
			object obj39;
			if (yju4XAN5B8vaWQyoLta7_0.FemModel?.matNWcob2df == null || yju4XAN5B8vaWQyoLta7_0.FemModel.matNWcob2df.Count <= 0)
			{
				HtRevitLoadCase? htRevitLoadCase3 = list2.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals("SDL", StringComparison.OrdinalIgnoreCase));
				if (htRevitLoadCase3 == null)
				{
					obj39 = null;
				}
				else
				{
					obj39 = htRevitLoadCase3.Name;
					if (obj39 != null)
					{
						goto IL_20e2;
					}
				}
				obj39 = "SDL";
				goto IL_20e2;
			}
			Dictionary<int, HtSlab> dictionary7 = (from htSlab in yju4XAN5B8vaWQyoLta7_0.Slabs
				where htSlab.Id > 0 && !svIN4i4a6pf(htSlab)
				group htSlab by htSlab.Id).ToDictionary((IGrouping<int, HtSlab> g) => g.Key, (IGrouping<int, HtSlab> g) => g.First());
			string string_3;
			foreach (FemPanelLoad YbiGfxul6Bs in yju4XAN5B8vaWQyoLta7_0.FemModel.matNWcob2df)
			{
				FemPanel femPanel2 = yju4XAN5B8vaWQyoLta7_0.FemModel.Panels.FirstOrDefault((FemPanel p) => p.Id == YbiGfxul6Bs.PanelId);
				if (femPanel2 == null || !femPanel2.rv5NSyLgrw8 || femPanel2.Wall == null)
				{
					string text15 = null;
					if (dictionary4.TryGetValue(YbiGfxul6Bs.PanelId, out var value7))
					{
						text15 = value7;
					}
					else
					{
						text15 = ((femPanel2 == null || !dictionary5.TryGetValue(femPanel2.Name, out var value8)) ? $"F{YbiGfxul6Bs.PanelId}" : value8);
					}
					if (hashSet4.Contains(text15))
					{
						continue;
					}
					if (dictionary7.TryGetValue(YbiGfxul6Bs.PanelId, out var value9) && value9.CaseLoadDirections != null && value9.CaseLoadDirections.TryGetValue(YbiGfxul6Bs.Case, out var value10) && value9.CaseLoads.TryGetValue(YbiGfxul6Bs.Case, out var value11))
					{
						if (Math.Abs(value11) > 1E-09)
						{
							mCON4xSrUwR(value10, out string_3, out var int_, out var string_4);
							try
							{
								sapModel.AreaObj.SetLoadUniform(text15, YbiGfxul6Bs.Case, value11, int_, Replace: false, string_4);
							}
							catch
							{
							}
						}
						continue;
					}
					try
					{
						bool flag10 = false;
						if (!(Math.Abs(YbiGfxul6Bs.Force.X) <= 1E-06))
						{
							sapModel.AreaObj.SetLoadUniform(text15, YbiGfxul6Bs.Case, YbiGfxul6Bs.Force.X, 4, Replace: false);
							flag10 = true;
						}
						if (!(Math.Abs(YbiGfxul6Bs.Force.Y) <= 1E-06))
						{
							sapModel.AreaObj.SetLoadUniform(text15, YbiGfxul6Bs.Case, YbiGfxul6Bs.Force.Y, 5, Replace: false);
							flag10 = true;
						}
						if (!flag10 || Math.Abs(YbiGfxul6Bs.Force.Z) > 1E-06)
						{
							sapModel.AreaObj.SetLoadUniform(text15, YbiGfxul6Bs.Case, 0.0 - YbiGfxul6Bs.Force.Z, 10, Replace: false);
						}
					}
					catch
					{
					}
					continue;
				}
				HtWall wall = femPanel2.Wall;
				string name = ((!dictionary6.TryGetValue(wall.Id, out var value12)) ? femPanel2.Name : value12);
				HtFrameLoadCoordSys htFrameLoadCoordSys = HtFrameLoadCoordSys.Local3;
				if (wall.CaseLoadDirections != null && wall.CaseLoadDirections.TryGetValue(YbiGfxul6Bs.Case, out var value13))
				{
					htFrameLoadCoordSys = value13;
				}
				if (htFrameLoadCoordSys == HtFrameLoadCoordSys.Local3 || !wall.CaseLoads.TryGetValue(YbiGfxul6Bs.Case, out var value14))
				{
					HtVec htVec = femPanel2.Uq3NS2pXvGq[0];
					HtVec htVec2 = femPanel2.Uq3NS2pXvGq[1];
					HtVec htVec3 = femPanel2.Uq3NS2pXvGq[2];
					HtVec b2 = (htVec2 - htVec).Cross(htVec3 - htVec).Unit();
					double value15 = YbiGfxul6Bs.Force.Dot(b2);
					if (Math.Abs(value15) > 1E-09)
					{
						try
						{
							sapModel.AreaObj.SetLoadUniform(name, YbiGfxul6Bs.Case, value15, 3, Replace: false, "Local");
						}
						catch
						{
						}
					}
				}
				else if (Math.Abs(value14) > 1E-09)
				{
					mCON4xSrUwR(htFrameLoadCoordSys, out string_3, out var int_2, out var string_5);
					try
					{
						sapModel.AreaObj.SetLoadUniform(name, YbiGfxul6Bs.Case, value14, int_2, Replace: false, string_5);
					}
					catch
					{
					}
				}
			}
			goto IL_240e;
			IL_2105:
			object obj44;
			string loadPat = (string)obj44;
			string loadPat2;
			foreach (HtSlab slab2 in yju4XAN5B8vaWQyoLta7_0.Slabs)
			{
				if (svIN4i4a6pf(slab2))
				{
					continue;
				}
				string text16;
				if (dictionary4.TryGetValue(slab2.Id, out var value16))
				{
					text16 = value16;
				}
				else
				{
					text16 = ((!string.IsNullOrEmpty(slab2.Name)) ? slab2.Name : $"F{slab2.Id}");
				}
				if (hashSet4.Contains(text16))
				{
					continue;
				}
				if (slab2.CaseLoads.Count <= 0)
				{
					try
					{
						if (!(slab2.QDead <= 1E-06))
						{
							sapModel.AreaObj.SetLoadUniform(text16, loadPat2, slab2.QDead, 10, Replace: false);
						}
						if (slab2.QLive > 1E-06)
						{
							sapModel.AreaObj.SetLoadUniform(text16, loadPat, slab2.QLive, 10, Replace: false);
						}
					}
					catch
					{
					}
					continue;
				}
				foreach (KeyValuePair<string, double> caseLoad in slab2.CaseLoads)
				{
					HtFrameLoadCoordSys htFrameLoadCoordSys_ = HtFrameLoadCoordSys.GravityZ;
					if (slab2.CaseLoadDirections != null && slab2.CaseLoadDirections.TryGetValue(caseLoad.Key, out var value17))
					{
						htFrameLoadCoordSys_ = value17;
					}
					mCON4xSrUwR(htFrameLoadCoordSys_, out string_3, out var int_3, out var string_6);
					try
					{
						sapModel.AreaObj.SetLoadUniform(text16, caseLoad.Key, caseLoad.Value, int_3, Replace: false, string_6);
					}
					catch
					{
					}
				}
			}
			foreach (HtWall wall6 in yju4XAN5B8vaWQyoLta7_0.Walls)
			{
				if (!dictionary6.TryGetValue(wall6.Id, out var value18))
				{
					continue;
				}
				foreach (KeyValuePair<string, double> caseLoad2 in wall6.CaseLoads)
				{
					if (!(Math.Abs(caseLoad2.Value) < 1E-09))
					{
						HtFrameLoadCoordSys htFrameLoadCoordSys_2 = HtFrameLoadCoordSys.Local3;
						if (wall6.CaseLoadDirections != null && wall6.CaseLoadDirections.TryGetValue(caseLoad2.Key, out var value19))
						{
							htFrameLoadCoordSys_2 = value19;
						}
						mCON4xSrUwR(htFrameLoadCoordSys_2, out string_3, out var int_4, out var string_7);
						try
						{
							sapModel.AreaObj.SetLoadUniform(value18, caseLoad2.Key, caseLoad2.Value, int_4, Replace: false, string_7);
						}
						catch
						{
						}
					}
				}
			}
			goto IL_240e;
			IL_240e:
			foreach (HtNode node2 in yju4XAN5B8vaWQyoLta7_0.Nodes)
			{
				if (node2 == null || node2.JointLoads == null || node2.JointLoads.Count == 0)
				{
					continue;
				}
				string Name10 = $"Nd_{node2.Id}";
				try
				{
					sapModel.PointObj.AddCartesian(node2.X, node2.Y, node2.Z, ref Name10, "Global");
					foreach (HtJointLoadAssignment jointLoad in node2.JointLoads)
					{
						if (jointLoad != null && !string.IsNullOrWhiteSpace(jointLoad.LoadCase))
						{
							double[] Value3 = new double[6] { jointLoad.Fx, jointLoad.Fy, jointLoad.Fz, jointLoad.Mx, jointLoad.My, jointLoad.Mz };
							sapModel.PointObj.SetLoadForce(Name10, jointLoad.LoadCase, ref Value3, Replace: false, "GLOBAL");
						}
					}
				}
				catch
				{
				}
			}
			HashSet<int> hashSet10 = new HashSet<int>();
			List<double> list3 = new List<double>();
			if (yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads != null && yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads.Count > 0)
			{
				int num41 = 1;
				foreach (StoryDiaphragmLoad WVwGfj7qECd in yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads)
				{
					if (WVwGfj7qECd == null || string.IsNullOrWhiteSpace(WVwGfj7qECd.LoadCase))
					{
						continue;
					}
					hashSet10.Add(WVwGfj7qECd.Story);
					list3.Add(WVwGfj7qECd.Z);
					if (!(Math.Abs(WVwGfj7qECd.Fx) >= 0.001) && Math.Abs(WVwGfj7qECd.Fy) < 0.001 && Math.Abs(WVwGfj7qECd.Mz) < 0.001)
					{
						continue;
					}
					double x = WVwGfj7qECd.X;
					double y = WVwGfj7qECd.Y;
					if (WVwGfj7qECd.UseAutoCenter)
					{
						StoryDiaphragm storyDiaphragm3 = yju4XAN5B8vaWQyoLta7_0.Diaphragms.FirstOrDefault((StoryDiaphragm d) => d != null && (d.Story == WVwGfj7qECd.Story || Math.Abs(d.Z - WVwGfj7qECd.Z) < 0.25));
						if (storyDiaphragm3 != null)
						{
							x = storyDiaphragm3.MasterX;
							y = storyDiaphragm3.MasterY;
						}
					}
					string Name11 = $"StoryLoadPt_S{WVwGfj7qECd.Story}_{num41++}";
					try
					{
						sapModel.PointObj.AddCartesian(x, y, WVwGfj7qECd.Z, ref Name11, "Global");
						string text17 = K78G2YfN2YG(WVwGfj7qECd.Story, WVwGfj7qECd.Z);
						if (!string.IsNullOrEmpty(text17))
						{
							try
							{
								sapModel.PointObj.SetDiaphragm(Name11, eDiaphragmOption.DefinedDiaphragm, text17);
							}
							catch
							{
							}
						}
						double[] Value4 = new double[6] { WVwGfj7qECd.Fx, WVwGfj7qECd.Fy, 0.0, 0.0, 0.0, WVwGfj7qECd.Mz };
						sapModel.PointObj.SetLoadForce(Name11, WVwGfj7qECd.LoadCase, ref Value4, Replace: false, "GLOBAL");
					}
					catch
					{
					}
				}
			}
			if (!yju4XAN5B8vaWQyoLta7_0.Beams.Any((HtBeam htBeam) => htBeam.CaseLineLoads.Keys.Any((string k) => BnrN4eplSDQ(k, out var _, out var _)) || (htBeam.FrameLoads != null && htBeam.FrameLoads.Any((HtFrameLoadAssignment fl) => BnrN4eplSDQ(fl.LoadCase, out var _, out var _)))) && yju4XAN5B8vaWQyoLta7_0.StoryMasses != null && yju4XAN5B8vaWQyoLta7_0.StoryMasses.Count > 0 && yju4XAN5B8vaWQyoLta7_0.StoryMasses.Any((HtStoryMass htStoryMass) => !(Math.Abs(htStoryMass.Fx) <= 0.01) || Math.Abs(htStoryMass.Fy) > 0.01))
			{
				foreach (HtStoryMass YDyGfc3fbwk in yju4XAN5B8vaWQyoLta7_0.StoryMasses)
				{
					if (hashSet10.Contains(YDyGfc3fbwk.StoryIndex) || list3.Any((double zSl) => Math.Abs(zSl - YDyGfc3fbwk.Elevation) < 0.25) || (!(Math.Abs(YDyGfc3fbwk.Fx) > 0.01) && Math.Abs(YDyGfc3fbwk.Fy) <= 0.01))
					{
						continue;
					}
					string Name12 = $"WindPt_S{YDyGfc3fbwk.StoryIndex}";
					sapModel.PointObj.AddCartesian(YDyGfc3fbwk.Xcm, YDyGfc3fbwk.Ycm, YDyGfc3fbwk.Elevation, ref Name12, "Global");
					string text18 = K78G2YfN2YG(YDyGfc3fbwk.StoryIndex, YDyGfc3fbwk.Elevation);
					if (!string.IsNullOrEmpty(text18))
					{
						try
						{
							sapModel.PointObj.SetDiaphragm(Name12, eDiaphragmOption.DefinedDiaphragm, text18);
						}
						catch
						{
						}
					}
					if (!(Math.Abs(YDyGfc3fbwk.Fx) <= 0.01))
					{
						double[] Value5 = new double[6] { YDyGfc3fbwk.Fx, 0.0, 0.0, 0.0, 0.0, 0.0 };
						sapModel.PointObj.SetLoadForce(Name12, "WindX", ref Value5, Replace: false, "GLOBAL");
					}
					if (Math.Abs(YDyGfc3fbwk.Fy) > 0.01)
					{
						double[] Value6 = new double[6] { 0.0, YDyGfc3fbwk.Fy, 0.0, 0.0, 0.0, 0.0 };
						sapModel.PointObj.SetLoadForce(Name12, "WindY", ref Value6, Replace: false, "GLOBAL");
					}
				}
			}
			foreach (HtRevitLoadCombination item8 in (yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Count <= 0) ? new List<HtRevitLoadCombination>
			{
				new HtRevitLoadCombination
				{
					Name = "UCOMBO1",
					Components = 
					{
						{ "Dead", 1.1 },
						{ "WALL", 1.2 },
						{ "SDL", 1.2 },
						{ "LL", 1.3 }
					}
				},
				new HtRevitLoadCombination
				{
					Name = "UCOMBO2",
					Components = 
					{
						{ "Dead", 1.0 },
						{ "WALL", 1.0 },
						{ "SDL", 1.0 },
						{ "LL", 1.0 }
					}
				}
			} : yju4XAN5B8vaWQyoLta7_0.RevitCombinations)
			{
				try
				{
					try
					{
						sapModel.RespCombo.Delete(item8.Name);
					}
					catch
					{
					}
					string type2 = item8.Type;
					int comboType = ((type2 != null && type2.IndexOf("Envelope", StringComparison.OrdinalIgnoreCase) >= 0) ? 1 : 0);
					sapModel.RespCombo.Add(item8.Name, comboType);
					eCNameType CNameType = eCNameType.LoadCase;
					foreach (KeyValuePair<string, double> component in item8.Components)
					{
						sapModel.RespCombo.SetCaseList(item8.Name, ref CNameType, component.Key, component.Value);
					}
				}
				catch
				{
				}
			}
			try
			{
				List<string> list4 = new List<string>();
				List<double> list5 = new List<double>();
				foreach (HtRevitLoadCase item9 in list2)
				{
					string text19 = item9.Name.ToUpperInvariant();
					if (text19.Contains("DEAD") || text19.Equals("D") || text19.Contains("TINH TAI") || text19.Contains("WALL") || text19.Contains("TUONG") || text19.Contains("SDL"))
					{
						if (!list4.Contains(item9.Name, StringComparer.OrdinalIgnoreCase))
						{
							list4.Add(item9.Name);
							list5.Add(1.0);
						}
					}
					else if ((text19.Contains("LIVE") || text19.Equals("L") || text19.Equals("LL") || text19.Contains("HOAT TAI")) && !list4.Contains(item9.Name, StringComparer.OrdinalIgnoreCase))
					{
						list4.Add(item9.Name);
						list5.Add(0.5);
					}
				}
				if (list4.Count > 0)
				{
					string[] LoadPat = list4.ToArray();
					double[] SF = list5.ToArray();
					int numberLoads = LoadPat.Length;
					if (sapModel.SourceMass.SetMassSource("MassSource", MassFromElements: true, MassFromMasses: true, MassFromLoads: true, IsDefault: true, numberLoads, ref LoadPat, ref SF) == 0)
					{
						try
						{
							sapModel.SourceMass.SetDefault("MassSource");
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				sapModel.View.RefreshView(0, Zoom: false);
			}
			catch
			{
			}
			string value20 = ((num3 <= 0) ? $"{num2} cot" : $"{num2} cot ({num3} cot xoay theo so do)");
			string_0 = $"Da xuat sang ETABS: {value} tang, {value2} luoi truc, {value20}, {num4} dam, {num10} san, {num11} vach, {num12} lo mo (Opening), Diaphragm {phLG2pv3xvU}, Mass Source (Dead/WALL/SDL=1.0, LL=0.5), {num29} nut ngam, day du tai trong & combo.";
			return true;
			IL_20e2:
			loadPat2 = (string)obj39;
			HtRevitLoadCase? htRevitLoadCase4 = list2.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals("LL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("LIVE", StringComparison.OrdinalIgnoreCase));
			if (htRevitLoadCase4 == null)
			{
				obj44 = null;
			}
			else
			{
				obj44 = htRevitLoadCase4.Name;
				if (obj44 != null)
				{
					goto IL_2105;
				}
			}
			obj44 = "LL";
			goto IL_2105;
			string? K78G2YfN2YG(int storyIdx, double zVal)
			{
				if (yju4XAN5B8vaWQyoLta7_0.Diaphragms == null || yju4XAN5B8vaWQyoLta7_0.Diaphragms.Count == 0)
				{
					return phLG2pv3xvU;
				}
				StoryDiaphragm storyDiaphragm4 = yju4XAN5B8vaWQyoLta7_0.Diaphragms.FirstOrDefault((StoryDiaphragm d) => d != null && d.Story == storyIdx) ?? yju4XAN5B8vaWQyoLta7_0.Diaphragms.FirstOrDefault((StoryDiaphragm d) => d != null && Math.Abs(d.Z - zVal) < 0.25);
				if (storyDiaphragm4 == null || storyDiaphragm4.Mode == HtDiaphragmMode.None)
				{
					return null;
				}
				if (string.IsNullOrWhiteSpace(storyDiaphragm4.Name))
				{
					return phLG2pv3xvU;
				}
				return storyDiaphragm4.Name.Trim();
			}
		}
		catch (Exception ex)
		{
			string_0 = "Loi ket noi ETABS: " + ex.Message;
			return false;
		}
	}

	public static bool CPiNEKCldOX(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<HtStoryMass> list_0, string string_0, string string_1, List<HtRevitLoadCombination>? userCombos, out string string_2)
	{
		string_2 = string.Empty;
		if (list_0 == null || list_0.Count == 0)
		{
			string_2 = "Chua co du lieu tai gio de day sang ETABS. Hay chay tinh gio truoc.";
			return false;
		}
		string o8QGf38JE7g = (string.IsNullOrWhiteSpace(string_0) ? "W_X" : string_0.Trim());
		string sn7GfZRhpI5 = (string.IsNullOrWhiteSpace(string_1) ? "W_Y" : string_1.Trim());
		try
		{
			vBQNEONln0y("CSI.ETABS.API.ETABSObject", out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var obj);
			if (obj != null)
			{
				cSapModel sapModel = ((cOAPI)obj).SapModel;
				if (sapModel != null)
				{
					sapModel.SetPresentUnits(eUnits.kN_m_C);
					int NumberNames = 0;
					string[] MyName = null;
					sapModel.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
					HashSet<string> hashSet = new HashSet<string>(MyName ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
					if (!hashSet.Contains(o8QGf38JE7g))
					{
						sapModel.LoadPatterns.Add(o8QGf38JE7g, eLoadPatternType.Wind);
					}
					if (!hashSet.Contains(sn7GfZRhpI5))
					{
						sapModel.LoadPatterns.Add(sn7GfZRhpI5, eLoadPatternType.Wind);
					}
					double BaseElevation = 0.0;
					int NumberStories = 0;
					string[] StoryNames = null;
					double[] StoryElevations = null;
					double[] StoryHeights = null;
					bool[] IsMasterStory = null;
					string[] SimilarToStory = null;
					bool[] SpliceAbove = null;
					double[] SpliceHeight = null;
					int[] color = null;
					sapModel.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
					Dictionary<string, string> dictionary = j2nNEolUOAN(sapModel);
					int NumberNames2 = 0;
					string[] MyName2 = null;
					try
					{
						sapModel.Diaphragm.GetNameList(ref NumberNames2, ref MyName2);
					}
					catch
					{
					}
					HashSet<string> hashSet2 = new HashSet<string>(MyName2 ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
					List<(string, string, double, double, double, double, double)> list = new List<(string, string, double, double, double, double, double)>();
					double num = 0.0;
					double num2 = 0.0;
					for (int i = 0; i < list_0.Count; i++)
					{
						HtStoryMass htStoryMass = list_0[i];
						double fx = htStoryMass.Fx;
						double fy = htStoryMass.Fy;
						double xcm = htStoryMass.Xcm;
						double ycm = htStoryMass.Ycm;
						double elevation = htStoryMass.Elevation;
						num += fx;
						num2 += fy;
						string text = zm9NE4995wr(htStoryMass, StoryNames, StoryElevations);
						string text2 = "D1";
						if (!dictionary.TryGetValue(text, out var value) || string.IsNullOrWhiteSpace(value))
						{
							if (!hashSet2.Contains("D_" + text))
							{
								if (!hashSet2.Contains($"D_Story{htStoryMass.StoryIndex}"))
								{
									if (!hashSet2.Contains("D1"))
									{
										text2 = $"D_Story{htStoryMass.StoryIndex}";
										try
										{
											sapModel.Diaphragm.SetDiaphragm(text2, SemiRigid: true);
											hashSet2.Add(text2);
										}
										catch
										{
										}
									}
									else
									{
										text2 = "D1";
									}
								}
								else
								{
									text2 = $"D_Story{htStoryMass.StoryIndex}";
								}
							}
							else
							{
								text2 = "D_" + text;
							}
						}
						else
						{
							text2 = value;
						}
						list.Add((text, text2, fx, fy, xcm, ycm, elevation));
					}
					try
					{
						int NumberNames3 = 0;
						string[] MyName3 = null;
						sapModel.PointObj.GetNameList(ref NumberNames3, ref MyName3);
						if (MyName3 != null && MyName3.Length != 0)
						{
							string[] array = MyName3;
							foreach (string text3 in array)
							{
								if (text3.StartsWith("WindPt_", StringComparison.OrdinalIgnoreCase))
								{
									try
									{
										sapModel.PointObj.DeleteSpecialPoint(text3);
									}
									catch
									{
									}
								}
							}
						}
					}
					catch
					{
					}
					bool flag = CxGNEkSl8MR(sapModel, o8QGf38JE7g, sn7GfZRhpI5, list);
					int num3 = 0;
					int num4 = 0;
					foreach (var item in list)
					{
						if (Math.Abs(item.Item3) > 0.001 && ((sapModel.LoadPatterns.AutoWind.SetUserLoad(o8QGf38JE7g, item.Item2, item.Item3, 0.0, 0.0, item.Item5, item.Item6) == 0) | flag))
						{
							num3++;
						}
						if (Math.Abs(item.Item4) > 0.001 && ((sapModel.LoadPatterns.AutoWind.SetUserLoad(sn7GfZRhpI5, item.Item2, 0.0, item.Item4, 0.0, item.Item5, item.Item6) == 0) | flag))
						{
							num4++;
						}
					}
					if (flag || num3 != 0 || num4 != 0)
					{
						int num5 = 0;
						List<HtRevitLoadCombination> list2 = ((userCombos != null && userCombos.Count > 0) ? userCombos : yju4XAN5B8vaWQyoLta7_0.RevitCombinations);
						if (list2 != null && list2.Count > 0)
						{
							foreach (HtRevitLoadCombination item2 in list2)
							{
								if (!item2.Components.Keys.Any((string k) => k.Equals(o8QGf38JE7g, StringComparison.OrdinalIgnoreCase) || k.Equals(sn7GfZRhpI5, StringComparison.OrdinalIgnoreCase) || k.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0))
								{
									continue;
								}
								try
								{
									try
									{
										sapModel.RespCombo.Delete(item2.Name);
									}
									catch
									{
									}
									string type = item2.Type;
									int comboType = ((type != null && type.IndexOf("Envelope", StringComparison.OrdinalIgnoreCase) >= 0) ? 1 : 0);
									sapModel.RespCombo.Add(item2.Name, comboType);
									eCNameType CNameType = eCNameType.LoadCase;
									foreach (KeyValuePair<string, double> component in item2.Components)
									{
										sapModel.RespCombo.SetCaseList(item2.Name, ref CNameType, component.Key, component.Value);
									}
									num5++;
								}
								catch
								{
								}
							}
						}
						try
						{
							sapModel.View.RefreshView(0, Zoom: false);
						}
						catch
						{
						}
						string_2 = $"Da day tai gio vao bang 'User Wind Loads on Diaphragms' ETABS: {list_0.Count} tang | Case X '{o8QGf38JE7g}': {num3} tang (ΣFx = {num:F1} kN) | Case Y '{sn7GfZRhpI5}': {num4} tang (ΣFy = {num2:F1} kN) | Dong bo {num5} to hop gio.";
						return true;
					}
					string_2 = "Khong the gan tai gio vao bang User Wind Loads cua ETABS. Hay kiem tra san da duoc gan Diaphragm trong ETABS chua.";
					return false;
				}
				string_2 = "Khong ket noi duoc voi SapModel cua ETABS.";
				return false;
			}
			string_2 = "Khong tim thay ETABS dang mo. Hay mo file ETABS tuong ung truoc khi day tai gio.";
			return false;
		}
		catch (Exception ex)
		{
			string_2 = "Loi day tai gio sang ETABS: " + ex.Message;
			return false;
		}
	}

	public static bool AEbNEEqvh6R(HtFemEngine yju4XAN5B8vaWQyoLta7_0, List<HtStoryMass> list_0, out string string_0)
	{
		return CPiNEKCldOX(yju4XAN5B8vaWQyoLta7_0, list_0, "W_X", "W_Y", null, out string_0);
	}

	private static string zm9NE4995wr(HtStoryMass htStoryMass_0, string[]? etabsStories, double[]? etabsElevs)
	{
		if (etabsStories == null || etabsStories.Length == 0)
		{
			if (!string.IsNullOrWhiteSpace(htStoryMass_0.StoryName))
			{
				return htStoryMass_0.StoryName;
			}
			return $"Story{htStoryMass_0.StoryIndex}";
		}
		for (int i = 0; i < etabsStories.Length; i++)
		{
			if (string.Equals(etabsStories[i], htStoryMass_0.StoryName, StringComparison.OrdinalIgnoreCase))
			{
				return etabsStories[i];
			}
		}
		string b = YoCNEdvkA82(htStoryMass_0.StoryName);
		for (int j = 0; j < etabsStories.Length; j++)
		{
			if (string.Equals(YoCNEdvkA82(etabsStories[j]), b, StringComparison.OrdinalIgnoreCase))
			{
				return etabsStories[j];
			}
		}
		if (etabsElevs != null && etabsElevs.Length == etabsStories.Length)
		{
			int num = -1;
			double num2 = double.MaxValue;
			for (int k = 0; k < etabsStories.Length; k++)
			{
				double num3 = Math.Abs(htStoryMass_0.Elevation - etabsElevs[k]);
				if (num3 < num2 && num3 < 0.25)
				{
					num2 = num3;
					num = k;
				}
			}
			if (num >= 0)
			{
				return etabsStories[num];
			}
		}
		if (htStoryMass_0.StoryIndex > 0 && htStoryMass_0.StoryIndex <= etabsStories.Length)
		{
			return etabsStories[htStoryMass_0.StoryIndex - 1];
		}
		return etabsStories[0];
	}

	private static Dictionary<string, string> j2nNEolUOAN(cSapModel cSapModel_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string[] array = new string[4] { "Diaphragm Center of Mass", "Diaphragm Centers of Rigidity", "Area Assignments - Diaphragms", "Joint Assignments - Diaphragms" };
		foreach (string tableKey in array)
		{
			try
			{
				string[] FieldKeyList = null;
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				if (cSapModel_0.DatabaseTables.GetTableForDisplayArray(tableKey, ref FieldKeyList, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords <= 0 || FieldsKeysIncluded == null)
				{
					continue;
				}
				int num = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Story", StringComparison.OrdinalIgnoreCase) || f.Equals("Level", StringComparison.OrdinalIgnoreCase));
				int num2 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Diaphragm", StringComparison.OrdinalIgnoreCase) || f.Equals("Diaph", StringComparison.OrdinalIgnoreCase) || f.Equals("DiaphName", StringComparison.OrdinalIgnoreCase));
				if (num < 0 || num2 < 0)
				{
					continue;
				}
				int num3 = FieldsKeysIncluded.Length;
				for (int num4 = 0; num4 < NumberRecords; num4++)
				{
					string text = TableData[num4 * num3 + num] ?? "";
					string text2 = TableData[num4 * num3 + num2] ?? "";
					if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && !dictionary.ContainsKey(text))
					{
						dictionary[text.Trim()] = text2.Trim();
					}
				}
				if (dictionary.Count <= 0)
				{
					continue;
				}
				break;
			}
			catch
			{
			}
		}
		return dictionary;
	}

	private static bool CxGNEkSl8MR(cSapModel cSapModel_0, string string_0, string string_1, List<(string, string, double, double, double, double, double)> list_0)
	{
		try
		{
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (cSapModel_0.DatabaseTables.GetTableForEditingArray("Load Pattern Definitions", "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) == 0 && FieldsKeysIncluded != null && NumberRecords > 0)
			{
				int num = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase) || f.Equals("LoadPattern", StringComparison.OrdinalIgnoreCase));
				int num2 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("AutoLoad", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Auto", StringComparison.OrdinalIgnoreCase) >= 0);
				if (num >= 0 && num2 >= 0)
				{
					int num3 = FieldsKeysIncluded.Length;
					for (int num4 = 0; num4 < NumberRecords; num4++)
					{
						string text = TableData[num4 * num3 + num];
						if (text.Equals(string_0, StringComparison.OrdinalIgnoreCase) || text.Equals(string_1, StringComparison.OrdinalIgnoreCase))
						{
							TableData[num4 * num3 + num2] = "User Loads";
						}
					}
					if (cSapModel_0.DatabaseTables.SetTableForEditingArray("Load Pattern Definitions", ref TableVersion, ref FieldsKeysIncluded, NumberRecords, ref TableData) == 0)
					{
						int NumFatalErrors = 0;
						int NumErrorMsgs = 0;
						int NumWarnMsgs = 0;
						int NumInfoMsgs = 0;
						string ImportLog = "";
						cSapModel_0.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
					}
				}
			}
			string tableKey = "Load Pattern Definitions - Auto Wind - User Loads";
			int TableVersion2 = 0;
			string[] FieldsKeysIncluded2 = null;
			int NumberRecords2 = 0;
			string[] TableData2 = null;
			if (cSapModel_0.DatabaseTables.GetTableForEditingArray(tableKey, "", ref TableVersion2, ref FieldsKeysIncluded2, ref NumberRecords2, ref TableData2) != 0 || FieldsKeysIncluded2 == null || FieldsKeysIncluded2.Length == 0)
			{
				int NumberFields = 0;
				string[] FieldName = null;
				string[] Description = null;
				string[] UnitsString = null;
				bool[] IsImportable = null;
				cSapModel_0.DatabaseTables.GetAllFieldsInTable(tableKey, ref TableVersion2, ref NumberFields, ref FieldsKeysIncluded2, ref FieldName, ref Description, ref UnitsString, ref IsImportable);
				if (FieldsKeysIncluded2 == null || FieldsKeysIncluded2.Length == 0)
				{
					FieldsKeysIncluded2 = new string[11]
					{
						"Name", "NumberSets", "Reversible", "SetNumber", "Story", "Diaphragm", "Fx", "Fy", "Mz", "X",
						"Y"
					};
				}
			}
			int num5 = FieldsKeysIncluded2.Length;
			int num6 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase));
			int num7 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("NumberSets", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Set", StringComparison.OrdinalIgnoreCase) >= 0);
			int num8 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Reversible", StringComparison.OrdinalIgnoreCase));
			int num9 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("SetNumber", StringComparison.OrdinalIgnoreCase));
			int num10 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Story", StringComparison.OrdinalIgnoreCase));
			int num11 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Diaphragm", StringComparison.OrdinalIgnoreCase) || f.Equals("Diaph", StringComparison.OrdinalIgnoreCase));
			int num12 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Fx", StringComparison.OrdinalIgnoreCase));
			int num13 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Fy", StringComparison.OrdinalIgnoreCase));
			int num14 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Mz", StringComparison.OrdinalIgnoreCase));
			int num15 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("X", StringComparison.OrdinalIgnoreCase) || f.IndexOf("XCoord", StringComparison.OrdinalIgnoreCase) >= 0);
			int num16 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Y", StringComparison.OrdinalIgnoreCase) || f.IndexOf("YCoord", StringComparison.OrdinalIgnoreCase) >= 0);
			if (num6 < 0 || num10 < 0 || num12 < 0 || num13 < 0)
			{
				return false;
			}
			List<string[]> list = new List<string[]>();
			if (NumberRecords2 > 0 && TableData2 != null)
			{
				for (int num17 = 0; num17 < NumberRecords2; num17++)
				{
					string text2 = TableData2[num17 * num5 + num6];
					if (!text2.Equals(string_0, StringComparison.OrdinalIgnoreCase) && !text2.Equals(string_1, StringComparison.OrdinalIgnoreCase))
					{
						string[] array = new string[num5];
						for (int num18 = 0; num18 < num5; num18++)
						{
							array[num18] = TableData2[num17 * num5 + num18] ?? "";
						}
						list.Add(array);
					}
				}
			}
			List<string[]> list2 = new List<string[]>();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (var item in list_0)
			{
				string[] array2 = new string[num5];
				for (int num19 = 0; num19 < num5; num19++)
				{
					array2[num19] = "";
				}
				if (num6 >= 0)
				{
					array2[num6] = string_0;
				}
				if (num7 >= 0)
				{
					array2[num7] = "1";
				}
				if (num8 >= 0)
				{
					array2[num8] = "Yes";
				}
				if (num9 >= 0)
				{
					array2[num9] = "1";
				}
				if (num10 >= 0)
				{
					array2[num10] = item.Item1;
				}
				if (num11 >= 0)
				{
					array2[num11] = item.Item2;
				}
				if (num12 >= 0)
				{
					array2[num12] = item.Item3.ToString("F4", invariantCulture);
				}
				if (num13 >= 0)
				{
					array2[num13] = "0";
				}
				if (num14 >= 0)
				{
					array2[num14] = "0";
				}
				if (num15 >= 0)
				{
					array2[num15] = item.Item5.ToString("F4", invariantCulture);
				}
				if (num16 >= 0)
				{
					array2[num16] = item.Item6.ToString("F4", invariantCulture);
				}
				list2.Add(array2);
			}
			foreach (var item2 in list_0)
			{
				string[] array3 = new string[num5];
				for (int num20 = 0; num20 < num5; num20++)
				{
					array3[num20] = "";
				}
				if (num6 >= 0)
				{
					array3[num6] = string_1;
				}
				if (num7 >= 0)
				{
					array3[num7] = "1";
				}
				if (num8 >= 0)
				{
					array3[num8] = "Yes";
				}
				if (num9 >= 0)
				{
					array3[num9] = "1";
				}
				if (num10 >= 0)
				{
					array3[num10] = item2.Item1;
				}
				if (num11 >= 0)
				{
					array3[num11] = item2.Item2;
				}
				if (num12 >= 0)
				{
					array3[num12] = "0";
				}
				if (num13 >= 0)
				{
					array3[num13] = item2.Item4.ToString("F4", invariantCulture);
				}
				if (num14 >= 0)
				{
					array3[num14] = "0";
				}
				if (num15 >= 0)
				{
					array3[num15] = item2.Item5.ToString("F4", invariantCulture);
				}
				if (num16 >= 0)
				{
					array3[num16] = item2.Item6.ToString("F4", invariantCulture);
				}
				list2.Add(array3);
			}
			int num21 = list.Count + list2.Count;
			string[] TableData3 = new string[num21 * num5];
			int num22 = 0;
			foreach (string[] item3 in list)
			{
				for (int num23 = 0; num23 < num5; num23++)
				{
					TableData3[num22++] = item3[num23];
				}
			}
			foreach (string[] item4 in list2)
			{
				for (int num24 = 0; num24 < num5; num24++)
				{
					TableData3[num22++] = item4[num24];
				}
			}
			if (cSapModel_0.DatabaseTables.SetTableForEditingArray(tableKey, ref TableVersion2, ref FieldsKeysIncluded2, num21, ref TableData3) == 0)
			{
				int NumFatalErrors2 = 0;
				int NumErrorMsgs2 = 0;
				int NumWarnMsgs2 = 0;
				int NumInfoMsgs2 = 0;
				string ImportLog2 = "";
				if (cSapModel_0.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors2, ref NumErrorMsgs2, ref NumWarnMsgs2, ref NumInfoMsgs2, ref ImportLog2) == 0 && NumFatalErrors2 == 0)
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static int urNNEACrOCs(cSapModel cSapModel_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		try
		{
			List<HtLevel> list = new List<HtLevel>();
			if (yju4XAN5B8vaWQyoLta7_0.Levels == null || yju4XAN5B8vaWQyoLta7_0.Levels.Count <= 0)
			{
				if (yju4XAN5B8vaWQyoLta7_0.Columns.Count > 0)
				{
					SortedSet<double> sortedSet = new SortedSet<double>();
					foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
					{
						if (column.NBot != null)
						{
							sortedSet.Add(Math.Round(column.NBot.Z, 3));
						}
						if (column.NTop != null)
						{
							sortedSet.Add(Math.Round(column.NTop.Z, 3));
						}
					}
					int num = 0;
					foreach (double item in sortedSet)
					{
						list.Add(new HtLevel
						{
							Id = num,
							Name = ((num != 0) ? $"Story{num}" : "Base"),
							Elevation = item,
							StoryIndex = num
						});
						num++;
					}
				}
			}
			else
			{
				list = yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => l.Elevation).ToList();
			}
			if (list.Count >= 2)
			{
				double elevation = list.First().Elevation;
				List<HtLevel> list2 = list.Skip(1).ToList();
				int count = list2.Count;
				string[] StoryNames = new string[count];
				double[] StoryHeights = new double[count];
				bool[] IsMasterStory = new bool[count];
				string[] SimilarToStory = new string[count];
				bool[] SpliceAbove = new bool[count];
				double[] SpliceHeight = new double[count];
				int[] color = new int[count];
				for (int num2 = 0; num2 < count; num2++)
				{
					StoryNames[num2] = YoCNEdvkA82(list2[num2].Name);
					if (num2 == 0)
					{
						StoryHeights[num2] = list2[num2].Elevation - elevation;
					}
					else
					{
						StoryHeights[num2] = list2[num2].Elevation - list2[num2 - 1].Elevation;
					}
					if (!(StoryHeights[num2] > 0.0))
					{
						StoryHeights[num2] = 0.1;
					}
					IsMasterStory[num2] = true;
					SimilarToStory[num2] = "";
					SpliceAbove[num2] = false;
					SpliceHeight[num2] = 0.0;
					color[num2] = 0;
				}
				int num3 = cSapModel_0.Story.SetStories_2(elevation, count, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				if (num3 != 0)
				{
					for (int num4 = 0; num4 < count; num4++)
					{
						SimilarToStory[num4] = "None";
					}
					num3 = cSapModel_0.Story.SetStories_2(elevation, count, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				}
				if (num3 == 0)
				{
					return count;
				}
				return HXMNEF76jxr(cSapModel_0, elevation, StoryNames, StoryHeights, IsMasterStory, SimilarToStory) ? count : 0;
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	private static bool HXMNEF76jxr(cSapModel cSapModel_0, double double_0, object object_1, object object_2, object object_3, object object_4)
	{
		try
		{
			string tableKey = "Story Definitions - Story Data";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (cSapModel_0.DatabaseTables.GetTableForEditingArray(tableKey, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
			{
				FieldsKeysIncluded = new string[9] { "Story", "Height", "Elevation", "MasterStory", "SimilarTo", "SpliceAbove", "SpliceHeight", "Color", "Tower" };
				TableVersion = 0;
			}
			int num = FieldsKeysIncluded.Length;
			int num2 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Story", StringComparison.OrdinalIgnoreCase) || f.Equals("Name", StringComparison.OrdinalIgnoreCase) || f.Equals("StoryName", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Story", StringComparison.OrdinalIgnoreCase) >= 0);
			int num3 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Height", StringComparison.OrdinalIgnoreCase));
			int num4 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Elevation", StringComparison.OrdinalIgnoreCase));
			int num5 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Master", StringComparison.OrdinalIgnoreCase) >= 0);
			int num6 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("Similar", StringComparison.OrdinalIgnoreCase) >= 0);
			int num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("SpliceAbove", StringComparison.OrdinalIgnoreCase) >= 0 || f.IndexOf("Splice", StringComparison.OrdinalIgnoreCase) >= 0);
			int num8 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.IndexOf("SpliceHeight", StringComparison.OrdinalIgnoreCase) >= 0);
			int num9 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Color", StringComparison.OrdinalIgnoreCase));
			int num10 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Tower", StringComparison.OrdinalIgnoreCase));
			if (num2 < 0 || num3 < 0)
			{
				return false;
			}
			int num11 = ((Array)object_1).Length;
			int num12 = num11 + 1;
			string[] TableData2 = new string[num12 * num];
			for (int num13 = 0; num13 < TableData2.Length; num13++)
			{
				TableData2[num13] = "";
			}
			double num14 = double_0;
			TableData2[num2] = "Base";
			TableData2[num3] = "0";
			if (num4 >= 0)
			{
				TableData2[num4] = num14.ToString("F4", CultureInfo.InvariantCulture);
			}
			if (num5 >= 0)
			{
				TableData2[num5] = "No";
			}
			if (num6 >= 0)
			{
				TableData2[num6] = "None";
			}
			if (num7 >= 0)
			{
				TableData2[num7] = "No";
			}
			if (num8 >= 0)
			{
				TableData2[num8] = "0";
			}
			if (num9 >= 0)
			{
				TableData2[num9] = "0";
			}
			if (num10 >= 0)
			{
				TableData2[num10] = "T1";
			}
			for (int num15 = 0; num15 < num11; num15++)
			{
				int num16 = num15 + 1;
				num14 += ((double[])object_2)[num15];
				TableData2[num16 * num + num2] = (string)((object[])object_1)[num15];
				TableData2[num16 * num + num3] = ((double[])object_2)[num15].ToString("F4", CultureInfo.InvariantCulture);
				if (num4 >= 0)
				{
					TableData2[num16 * num + num4] = num14.ToString("F4", CultureInfo.InvariantCulture);
				}
				if (num5 >= 0)
				{
					TableData2[num16 * num + num5] = ((((byte[])object_3)[num15] == 0) ? "No" : "Yes");
				}
				if (num6 >= 0)
				{
					ref string reference = ref TableData2[num16 * num + num6];
					object obj;
					if (((byte[])object_3)[num15] != 0)
					{
						obj = "None";
					}
					else
					{
						obj = (string.IsNullOrEmpty((string?)((object[])object_4)[num15]) ? "None" : ((object[])object_4)[num15]);
					}
					reference = (string)obj;
				}
				if (num7 >= 0)
				{
					TableData2[num16 * num + num7] = "No";
				}
				if (num8 >= 0)
				{
					TableData2[num16 * num + num8] = "0";
				}
				if (num9 >= 0)
				{
					TableData2[num16 * num + num9] = "0";
				}
				if (num10 >= 0)
				{
					TableData2[num16 * num + num10] = "T1";
				}
			}
			if (cSapModel_0.DatabaseTables.SetTableForEditingArray(tableKey, ref TableVersion, ref FieldsKeysIncluded, num12, ref TableData2) == 0)
			{
				int NumFatalErrors = 0;
				int NumErrorMsgs = 0;
				int NumWarnMsgs = 0;
				int NumInfoMsgs = 0;
				string ImportLog = "";
				return cSapModel_0.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog) == 0 && NumFatalErrors == 0 && NumErrorMsgs == 0;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static int EbNNEY5DPMY(cSapModel cSapModel_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		try
		{
			List<HtGridLine> list = new List<HtGridLine>();
			if (yju4XAN5B8vaWQyoLta7_0.Grids == null || yju4XAN5B8vaWQyoLta7_0.Grids.Count <= 0)
			{
				if (yju4XAN5B8vaWQyoLta7_0.Columns.Count > 0)
				{
					SortedSet<double> sortedSet = new SortedSet<double>();
					SortedSet<double> sortedSet2 = new SortedSet<double>();
					foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
					{
						if (column.NBot != null)
						{
							sortedSet.Add(Math.Round(column.NBot.X, 3));
							sortedSet2.Add(Math.Round(column.NBot.Y, 3));
						}
					}
					int num = 1;
					foreach (double item in sortedSet)
					{
						list.Add(new HtGridLine
						{
							Id = num,
							Name = num.ToString(),
							X1 = item,
							X2 = item,
							Y1 = ((sortedSet2.Count <= 0) ? (-1.0) : (sortedSet2.Min - 1.0)),
							Y2 = ((sortedSet2.Count <= 0) ? 1.0 : (sortedSet2.Max + 1.0)),
							Direction = "Y"
						});
						num++;
					}
					int num2 = 0;
					foreach (double item2 in sortedSet2)
					{
						char c = (char)(65 + num2 % 26);
						list.Add(new HtGridLine
						{
							Id = 100 + num2,
							Name = c.ToString(),
							X1 = ((sortedSet.Count <= 0) ? (-1.0) : (sortedSet.Min - 1.0)),
							X2 = ((sortedSet.Count <= 0) ? 1.0 : (sortedSet.Max + 1.0)),
							Y1 = item2,
							Y2 = item2,
							Direction = "X"
						});
						num2++;
					}
				}
			}
			else
			{
				list.AddRange(yju4XAN5B8vaWQyoLta7_0.Grids);
			}
			if (list.Count != 0)
			{
				List<HtGridLine> ac3G2BCLSPs = (from g in list.Where(EdVN4CA6pfS)
					orderby (g.X1 + g.X2) / 2.0
					select g).ToList();
				List<HtGridLine> list2 = (from g in list
					where !ac3G2BCLSPs.Contains(g)
					orderby (g.Y1 + g.Y2) / 2.0
					select g).ToList();
				string text = "G1";
				try
				{
					int NumberNames = 0;
					string[] MyName = null;
					if (cSapModel_0.GridSys.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && MyName.Length != 0)
					{
						text = MyName[0];
					}
				}
				catch
				{
				}
				try
				{
					cSapModel_0.GridSys.SetGridSys(text, 0.0, 0.0, 0.0);
				}
				catch
				{
				}
				string tableKey = "Grid Definitions - Grid Lines";
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				if (cSapModel_0.DatabaseTables.GetTableForEditingArray(tableKey, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
				{
					FieldsKeysIncluded = new string[6] { "Name", "LineType", "ID", "Ordinate", "Visible", "BubbleLoc" };
					NumberRecords = 0;
					TableData = new string[0];
					TableVersion = 0;
				}
				int num3 = FieldsKeysIncluded.Length;
				int num4 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase));
				int num5 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("LineType", StringComparison.OrdinalIgnoreCase) || f.Equals("Line Type", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0);
				int num6 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("ID", StringComparison.OrdinalIgnoreCase));
				int num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Ordinate", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Ordinate", StringComparison.OrdinalIgnoreCase) >= 0);
				int num8 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Visible", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Visible", StringComparison.OrdinalIgnoreCase) >= 0);
				int num9 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("BubbleLoc", StringComparison.OrdinalIgnoreCase) || f.Equals("Bubble Loc", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Bubble", StringComparison.OrdinalIgnoreCase) >= 0);
				List<string[]> list3 = new List<string[]>();
				if (NumberRecords > 0 && TableData != null && num4 >= 0)
				{
					for (int num10 = 0; num10 < NumberRecords; num10++)
					{
						int num11 = num10 * num3;
						if (num11 + num3 <= TableData.Length && !string.Equals(TableData[num11 + num4], text, StringComparison.OrdinalIgnoreCase))
						{
							string[] array = new string[num3];
							Array.Copy(TableData, num11, array, 0, num3);
							list3.Add(array);
						}
					}
				}
				int num12 = ac3G2BCLSPs.Count + list2.Count;
				int num13 = list3.Count + num12;
				string[] TableData2 = new string[num13 * num3];
				int num14 = 0;
				foreach (string[] item3 in list3)
				{
					Array.Copy(item3, 0, TableData2, num14, num3);
					num14 += num3;
				}
				foreach (HtGridLine item4 in ac3G2BCLSPs)
				{
					for (int num15 = 0; num15 < num3; num15++)
					{
						TableData2[num14 + num15] = "";
					}
					if (num4 >= 0)
					{
						TableData2[num14 + num4] = text;
					}
					if (num5 >= 0)
					{
						TableData2[num14 + num5] = "X (Cartesian)";
					}
					if (num6 >= 0)
					{
						TableData2[num14 + num6] = item4.Name;
					}
					double num16 = (item4.X1 + item4.X2) / 2.0;
					if (num7 >= 0)
					{
						TableData2[num14 + num7] = num16.ToString("F4", CultureInfo.InvariantCulture) + " m";
					}
					if (num8 >= 0)
					{
						TableData2[num14 + num8] = "Yes";
					}
					if (num9 >= 0)
					{
						TableData2[num14 + num9] = "End";
					}
					num14 += num3;
				}
				foreach (HtGridLine item5 in list2)
				{
					for (int num17 = 0; num17 < num3; num17++)
					{
						TableData2[num14 + num17] = "";
					}
					if (num4 >= 0)
					{
						TableData2[num14 + num4] = text;
					}
					if (num5 >= 0)
					{
						TableData2[num14 + num5] = "Y (Cartesian)";
					}
					if (num6 >= 0)
					{
						TableData2[num14 + num6] = item5.Name;
					}
					double num18 = (item5.Y1 + item5.Y2) / 2.0;
					if (num7 >= 0)
					{
						TableData2[num14 + num7] = num18.ToString("F4", CultureInfo.InvariantCulture) + " m";
					}
					if (num8 >= 0)
					{
						TableData2[num14 + num8] = "Yes";
					}
					if (num9 >= 0)
					{
						TableData2[num14 + num9] = "Start";
					}
					num14 += num3;
				}
				if (cSapModel_0.DatabaseTables.SetTableForEditingArray(tableKey, ref TableVersion, ref FieldsKeysIncluded, num13, ref TableData2) == 0)
				{
					int NumFatalErrors = 0;
					int NumErrorMsgs = 0;
					int NumWarnMsgs = 0;
					int NumInfoMsgs = 0;
					string ImportLog = "";
					if (cSapModel_0.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog) == 0 && NumFatalErrors == 0)
					{
						return num12;
					}
				}
				return 0;
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	private static string YoCNEdvkA82(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = qIXNEpP92rS(string_0);
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = text;
			foreach (char c in text2)
			{
				if (!char.IsLetterOrDigit(c) && c != '_' && c != '-')
				{
					if (char.IsWhiteSpace(c))
					{
						stringBuilder.Append(' ');
					}
					else
					{
						stringBuilder.Append('_');
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			string text3 = stringBuilder.ToString().Trim();
			while (text3.Contains("__"))
			{
				text3 = text3.Replace("__", "_");
			}
			while (text3.Contains("  "))
			{
				text3 = text3.Replace("  ", " ");
			}
			if (!string.IsNullOrEmpty(text3))
			{
				return text3;
			}
			return "STORY";
		}
		return "STORY";
	}

	private static string qIXNEpP92rS(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC).Replace("đ", "d")
				.Replace("Đ", "D");
		}
		return string_0;
	}

	private static void uLaNEto1kjT(cSapModel cSapModel_0, string string_0, string string_1, double double_0)
	{
		bool flag = false;
		try
		{
			cPropArea propArea = cSapModel_0.PropArea;
			foreach (MethodInfo item in (from m in propArea.GetType().GetMethods()
				where m.Name == "SetWall"
				orderby m.GetParameters().Length
				select m).ToList())
			{
				ParameterInfo[] parameters = item.GetParameters();
				if (parameters.Length >= 5 && parameters[0].ParameterType == typeof(string) && parameters[3].ParameterType == typeof(string) && parameters[4].ParameterType == typeof(double))
				{
					object[] array = new object[parameters.Length];
					array[0] = string_0;
					array[1] = (parameters[1].ParameterType.IsEnum ? Enum.ToObject(parameters[1].ParameterType, 1) : ((object)1));
					array[2] = (parameters[2].ParameterType.IsEnum ? ((object)eShellType.ShellThin) : ((object)1));
					array[3] = string_1;
					array[4] = double_0;
					for (int num = 5; num < parameters.Length; num++)
					{
						ref object reference = ref array[num];
						object obj;
						if (parameters[num].HasDefaultValue)
						{
							obj = parameters[num].DefaultValue;
						}
						else if (parameters[num].ParameterType == typeof(int))
						{
							obj = -1;
						}
						else
						{
							obj = ((!(parameters[num].ParameterType == typeof(string))) ? null : string.Empty);
						}
						reference = obj;
					}
					object obj2 = item.Invoke(propArea, array);
					if (obj2 is int && (int)obj2 == 0)
					{
						flag = true;
						break;
					}
				}
			}
		}
		catch
		{
		}
		if (!flag)
		{
			try
			{
				cSapModel_0.PropArea.SetSlab(string_0, eSlabType.Slab, eShellType.ShellThin, string_1, double_0);
			}
			catch
			{
			}
		}
	}

	private static void nhyNEzxWn3E(object object_1, object object_2)
	{
		try
		{
			object obj = object_1.GetType().GetProperty("PierLabel")?.GetValue(object_1, null);
			obj?.GetType().GetMethod("SetPier", new Type[1] { typeof(string) })?.Invoke(obj, new object[1] { object_2 });
		}
		catch
		{
		}
	}

	private static void JH0N4Vlrkae(cSapModel cSapModel_0, object object_1, object object_2)
	{
		try
		{
			cAreaObj areaObj = cSapModel_0.AreaObj;
			MethodInfo method = areaObj.GetType().GetMethod("SetPier", new Type[3]
			{
				typeof(string),
				typeof(string),
				typeof(eItemType)
			});
			if (!(method != null))
			{
				areaObj.GetType().GetMethod("SetPier", new Type[2]
				{
					typeof(string),
					typeof(string)
				})?.Invoke(areaObj, new object[2] { object_1, object_2 });
			}
			else
			{
				method.Invoke(areaObj, new object[3]
				{
					object_1,
					object_2,
					eItemType.Objects
				});
			}
		}
		catch
		{
		}
	}

	private static void pkGN4n0P4nO(cSapModel cSapModel_0, object object_1, object object_2)
	{
		try
		{
			cAreaObj areaObj = cSapModel_0.AreaObj;
			MethodInfo method = areaObj.GetType().GetMethod("SetSpandrel", new Type[3]
			{
				typeof(string),
				typeof(string),
				typeof(eItemType)
			});
			if (!(method != null))
			{
				areaObj.GetType().GetMethod("SetSpandrel", new Type[2]
				{
					typeof(string),
					typeof(string)
				})?.Invoke(areaObj, new object[2] { object_1, object_2 });
			}
			else
			{
				method.Invoke(areaObj, new object[3]
				{
					object_1,
					object_2,
					eItemType.Objects
				});
			}
		}
		catch
		{
		}
	}

	private static void hs5N4sIftlb(cSapModel cSapModel_0, object object_1, object object_2)
	{
		try
		{
			cPointObj pointObj = cSapModel_0.PointObj;
			foreach (MethodInfo item in (from m in pointObj.GetType().GetMethods()
				where m.Name == "SetSpring"
				orderby m.GetParameters().Length
				select m).ToList())
			{
				ParameterInfo[] parameters = item.GetParameters();
				if (parameters.Length != 2)
				{
					if (parameters.Length == 3)
					{
						item.Invoke(pointObj, new object[3]
						{
							object_1,
							object_2,
							eItemType.Objects
						});
						break;
					}
					continue;
				}
				item.Invoke(pointObj, new object[2] { object_1, object_2 });
				break;
			}
		}
		catch
		{
		}
	}

	private static void j8KN4HpqlwF(cSapModel cSapModel_0, object object_1, object object_2)
	{
		try
		{
			bool[] array = new bool[6];
			bool[] array2 = new bool[6];
			for (int i = 0; i < Math.Min(6, ((Array)object_2).Length); i++)
			{
				array[i] = ((byte[])object_2)[i] != 0;
			}
			for (int j = 0; j < Math.Min(6, Math.Max(0, ((Array)object_2).Length - 6)); j++)
			{
				array2[j] = ((byte[])object_2)[6 + j] != 0;
			}
			double[] array3 = new double[6];
			double[] array4 = new double[6];
			cFrameObj frameObj = cSapModel_0.FrameObj;
			foreach (MethodInfo item in (from m in frameObj.GetType().GetMethods()
				where m.Name == "SetReleases"
				orderby m.GetParameters().Length
				select m).ToList())
			{
				ParameterInfo[] parameters = item.GetParameters();
				if (parameters.Length != 5)
				{
					if (parameters.Length == 6)
					{
						item.Invoke(frameObj, new object[6]
						{
							object_1,
							array,
							array2,
							array3,
							array4,
							eItemType.Objects
						});
						break;
					}
					continue;
				}
				item.Invoke(frameObj, new object[5] { object_1, array, array2, array3, array4 });
				break;
			}
		}
		catch
		{
		}
	}

	private static void pGMN4Ub43JK(cSapModel cSapModel_0, object object_1, object object_2, int int_0, double double_0, double double_1, string string_0 = "Global")
	{
		try
		{
			cFrameObj frameObj = cSapModel_0.FrameObj;
			foreach (MethodInfo item in (from m in frameObj.GetType().GetMethods()
				where m.Name == "SetLoadPoint"
				orderby m.GetParameters().Length
				select m).ToList())
			{
				ParameterInfo[] parameters = item.GetParameters();
				if (parameters.Length != 9)
				{
					if (parameters.Length == 10)
					{
						item.Invoke(frameObj, new object[10]
						{
							object_1,
							object_2,
							1,
							int_0,
							double_0,
							double_1,
							string_0,
							true,
							false,
							eItemType.Objects
						});
						break;
					}
					continue;
				}
				item.Invoke(frameObj, new object[9] { object_1, object_2, 1, int_0, double_0, double_1, string_0, true, false });
				break;
			}
		}
		catch
		{
		}
	}

	private static void pkeN4L9QNCM(cSapModel cSapModel_0, string string_0, HtFrameLoadAssignment htFrameLoadAssignment_0, double double_0)
	{
		double num = Math.Max(0.1, double_0);
		int num2 = UnUN49PSBR3(htFrameLoadAssignment_0.CoordSys);
		string text = ((htFrameLoadAssignment_0.CoordSys != HtFrameLoadCoordSys.Local1 && htFrameLoadAssignment_0.CoordSys != HtFrameLoadCoordSys.Local2 && htFrameLoadAssignment_0.CoordSys != HtFrameLoadCoordSys.Local3) ? "Global" : "Local");
		if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Point)
		{
			double num3;
			double num4;
			if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Uniform && (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Trapezoidal || !(Math.Abs(htFrameLoadAssignment_0.Dist1) < 1E-09) || !(Math.Abs(htFrameLoadAssignment_0.Dist2) < 1E-09)))
			{
				num3 = Math.Max(0.0, Math.Min(1.0, htFrameLoadAssignment_0.IsRelative ? htFrameLoadAssignment_0.Dist1 : (htFrameLoadAssignment_0.Dist1 / num)));
				num4 = Math.Max(0.0, Math.Min(1.0, htFrameLoadAssignment_0.IsRelative ? htFrameLoadAssignment_0.Dist2 : (htFrameLoadAssignment_0.Dist2 / num)));
			}
			else
			{
				num3 = 0.0;
				num4 = 1.0;
			}
			if (num4 > num3 + 1E-06)
			{
				double q = htFrameLoadAssignment_0.Q1;
				double val;
				if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Uniform)
				{
					val = ((htFrameLoadAssignment_0.Kind == HtFrameLoadKind.Partial && !(Math.Abs(htFrameLoadAssignment_0.Q2) >= 1E-12)) ? htFrameLoadAssignment_0.Q1 : htFrameLoadAssignment_0.Q2);
				}
				else
				{
					val = htFrameLoadAssignment_0.Q1;
				}
				try
				{
					cSapModel_0.FrameObj.SetLoadDistributed(string_0, htFrameLoadAssignment_0.LoadCase, 1, num2, num3, num4, q, val, text, RelDist: true, Replace: false);
				}
				catch
				{
				}
			}
		}
		else
		{
			double double_1 = Math.Max(0.0, Math.Min(1.0, htFrameLoadAssignment_0.IsRelative ? htFrameLoadAssignment_0.Dist1 : (htFrameLoadAssignment_0.Dist1 / num)));
			double num5 = ((Math.Abs(htFrameLoadAssignment_0.P) <= 1E-12) ? htFrameLoadAssignment_0.Q1 : htFrameLoadAssignment_0.P);
			if (!(Math.Abs(num5) < 1E-12))
			{
				pGMN4Ub43JK(cSapModel_0, string_0, htFrameLoadAssignment_0.LoadCase, num2, double_1, num5, text);
			}
		}
	}

	private static bool EdVN4CA6pfS(HtGridLine htGridLine_0)
	{
		double num = Math.Abs(htGridLine_0.X2 - htGridLine_0.X1);
		double num2 = Math.Abs(htGridLine_0.Y2 - htGridLine_0.Y1);
		if (num >= 0.0001 || !(num2 > 0.0001))
		{
			if (num2 >= 0.0001 || !(num > 0.0001))
			{
				return string.Equals(htGridLine_0.Direction, "Y", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	private static bool svIN4i4a6pf(HtSlab? htSlab_0)
	{
		if (htSlab_0 != null)
		{
			if (!htSlab_0.IsPureOpening)
			{
				if (!htSlab_0.HasOpening)
				{
					return false;
				}
				if (!(htSlab_0.Thickness > 0.001))
				{
					return true;
				}
				return htSlab_0.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static bool BnrN4eplSDQ(string? string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim().ToUpperInvariant();
			if (text.StartsWith("WALL") || text.StartsWith("TUONG") || text.StartsWith("GRAV") || text.StartsWith("DEAD") || text.StartsWith("SDL"))
			{
				return false;
			}
			string text2 = text.Replace(" ", "").Replace("_", "").Replace("-", "")
				.Replace("+", "");
			double num = ((text.IndexOf("-", StringComparison.Ordinal) < 0 || text.IndexOf("+", StringComparison.Ordinal) >= 0) ? 1.0 : (-1.0));
			if (text2.StartsWith("WIND") || text2.StartsWith("GIO") || text2 == "WX" || text2 == "WY" || text.StartsWith("W_") || text.StartsWith("W-") || text.StartsWith("W+"))
			{
				bool flag = text2.EndsWith("X") || text2.IndexOf("WINDX", StringComparison.Ordinal) >= 0 || text2.IndexOf("GIOX", StringComparison.Ordinal) >= 0;
				bool flag2 = text2.EndsWith("Y") || text2.IndexOf("WINDY", StringComparison.Ordinal) >= 0 || text2.IndexOf("GIOY", StringComparison.Ordinal) >= 0;
				if (!flag && !flag2)
				{
					flag = text2.IndexOf("X", StringComparison.Ordinal) >= 0 && text2.IndexOf("Y", StringComparison.Ordinal) < 0;
					flag2 = text2.IndexOf("Y", StringComparison.Ordinal) >= 0 && text2.IndexOf("X", StringComparison.Ordinal) < 0;
				}
				if (!flag || flag2)
				{
					if (!flag2 || flag)
					{
						return false;
					}
					double_1 = num;
					return true;
				}
				double_0 = num;
				return true;
			}
			return false;
		}
		return false;
	}

	private static string U2AN4lbGpyJ(bool[]? releases)
	{
		if (releases == null || releases.Length == 0 || !releases.Any((bool v) => v))
		{
			return string.Empty;
		}
		string[] array = new string[6] { "PI", "V2I", "V3I", "TI", "M2I", "M3I" };
		string[] array2 = new string[6] { "PJ", "V2J", "V3J", "TJ", "M2J", "M3J" };
		List<string> list = new List<string>();
		for (int num = 0; num < 6 && num < releases.Length; num++)
		{
			if (releases[num])
			{
				list.Add("\"" + array[num] + "\"");
			}
		}
		for (int num2 = 0; num2 < 6 && 6 + num2 < releases.Length; num2++)
		{
			if (releases[6 + num2])
			{
				list.Add("\"" + array2[num2] + "\"");
			}
		}
		return string.Join(" ", list);
	}

	private static string AgVN4MrKLD0(HtFrameLoadCoordSys htFrameLoadCoordSys_0, out string string_0)
	{
		string_0 = string.Empty;
		switch (htFrameLoadCoordSys_0)
		{
		case HtFrameLoadCoordSys.ProjectedZ:
			string_0 = "  FDIR \"PROJ\"";
			return "GRAV";
		default:
			return "GRAV";
		case HtFrameLoadCoordSys.GlobalX:
			return "X";
		case HtFrameLoadCoordSys.GlobalY:
			return "Y";
		case HtFrameLoadCoordSys.GlobalZ:
			return "Z";
		case HtFrameLoadCoordSys.Local1:
			return "1";
		case HtFrameLoadCoordSys.Local2:
			return "2";
		case HtFrameLoadCoordSys.Local3:
			return "3";
		}
	}

	private static int UnUN49PSBR3(HtFrameLoadCoordSys htFrameLoadCoordSys_0)
	{
		return htFrameLoadCoordSys_0 switch
		{
			HtFrameLoadCoordSys.ProjectedZ => 11, 
			HtFrameLoadCoordSys.GlobalX => 4, 
			HtFrameLoadCoordSys.GlobalY => 5, 
			HtFrameLoadCoordSys.GlobalZ => 6, 
			HtFrameLoadCoordSys.Local1 => 1, 
			HtFrameLoadCoordSys.Local2 => 2, 
			HtFrameLoadCoordSys.Local3 => 3, 
			_ => 10, 
		};
	}

	private static void mCON4xSrUwR(HtFrameLoadCoordSys htFrameLoadCoordSys_0, out string string_0, out int int_0, out string string_1)
	{
		switch (htFrameLoadCoordSys_0)
		{
		case HtFrameLoadCoordSys.ProjectedZ:
			string_0 = "GRAV";
			int_0 = 11;
			string_1 = "Global";
			break;
		case HtFrameLoadCoordSys.Local3:
			string_0 = "LOCAL 3";
			int_0 = 3;
			string_1 = "Local";
			break;
		default:
			string_0 = "GRAV";
			int_0 = 10;
			string_1 = "Global";
			break;
		case HtFrameLoadCoordSys.Local1:
			string_0 = "LOCAL 1";
			int_0 = 1;
			string_1 = "Local";
			break;
		case HtFrameLoadCoordSys.GlobalZ:
			string_0 = "Z";
			int_0 = 6;
			string_1 = "Global";
			break;
		case HtFrameLoadCoordSys.GlobalY:
			string_0 = "Y";
			int_0 = 5;
			string_1 = "Global";
			break;
		case HtFrameLoadCoordSys.GlobalX:
			string_0 = "X";
			int_0 = 4;
			string_1 = "Global";
			break;
		case HtFrameLoadCoordSys.Local2:
			string_0 = "LOCAL 2";
			int_0 = 2;
			string_1 = "Local";
			break;
		}
	}

	private static void TaNN4mnp2OZ(StringBuilder stringBuilder_0, IFormatProvider iformatProvider_0, object object_1, HtFrameLoadAssignment htFrameLoadAssignment_0, double double_0)
	{
		double num = Math.Max(0.1, double_0);
		double num2;
		double num3;
		if (htFrameLoadAssignment_0.Kind == HtFrameLoadKind.Uniform || (htFrameLoadAssignment_0.Kind == HtFrameLoadKind.Trapezoidal && Math.Abs(htFrameLoadAssignment_0.Dist1) < 1E-09 && Math.Abs(htFrameLoadAssignment_0.Dist2) < 1E-09))
		{
			num2 = 0.0;
			num3 = 1.0;
		}
		else
		{
			num2 = Math.Max(0.0, Math.Min(1.0, (!htFrameLoadAssignment_0.IsRelative) ? (htFrameLoadAssignment_0.Dist1 / num) : htFrameLoadAssignment_0.Dist1));
			num3 = Math.Max(0.0, Math.Min(1.0, (!htFrameLoadAssignment_0.IsRelative) ? (htFrameLoadAssignment_0.Dist2 / num) : htFrameLoadAssignment_0.Dist2));
		}
		if (num3 > num2 + 1E-06)
		{
			double q = htFrameLoadAssignment_0.Q1;
			double num4;
			if (htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Uniform)
			{
				num4 = ((htFrameLoadAssignment_0.Kind != HtFrameLoadKind.Partial || !(Math.Abs(htFrameLoadAssignment_0.Q2) < 1E-12)) ? htFrameLoadAssignment_0.Q2 : htFrameLoadAssignment_0.Q1);
			}
			else
			{
				num4 = htFrameLoadAssignment_0.Q1;
			}
			if (Math.Abs(q) >= 1E-12 || !(Math.Abs(num4) < 1E-12))
			{
				string text = AgVN4MrKLD0(htFrameLoadAssignment_0.CoordSys, out var string_);
				stringBuilder_0.AppendLine(string.Format(iformatProvider_0, "  FRAMELOAD  \"{0}\"  PATTERN \"{1}\"  TYPE \"FORCE\"  DIR \"{2}\"{3}  DIST {4:0.####}  VAL {5:0.###}  DIST {6:0.####}  VAL {7:0.###}", object_1, htFrameLoadAssignment_0.LoadCase, text, string_, num2, q, num3, num4));
			}
		}
	}

	internal static bool y3XCX26pU2rP8tpQfg8i()
	{
		return o953WB6pHt5EVwim7BMu == null;
	}
}
