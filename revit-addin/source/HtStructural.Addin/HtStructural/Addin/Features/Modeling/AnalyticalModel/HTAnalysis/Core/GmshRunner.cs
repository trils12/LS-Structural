using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class GmshRunner
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public HtVec pkdG3PU7iRW;

		public HtVec[] VseG3RIAmH1;

		public FemPanel AbEG3JhtlEb;

		public List<List<HtVec>> V3WG3DxCGOh;

		public Func<FemPanel, bool> PF9G3bBSXdy;

		public Func<FemPanel, bool> LPxG3vF961U;

		public Func<FemSupport, HtVec> IXpG3BJk9n5;

		internal static _003C_003Ec__DisplayClass4_0 XAIaaiIu1gai6lQyByo3;

		internal HtVec BhKG3cDrRuK(HtVec v)
		{
			return new HtVec((v - pkdG3PU7iRW).Dot(VseG3RIAmH1[0]), (v - pkdG3PU7iRW).Dot(VseG3RIAmH1[1]));
		}

		internal bool ElkG3TuWs7I(FemPanel p)
		{
			return p != AbEG3JhtlEb;
		}

		internal bool JOwG33SbJXT(FemPanel p)
		{
			return p != AbEG3JhtlEb;
		}

		internal HtVec BcHG3Z0mgKd(FemSupport sp)
		{
			return BhKG3cDrRuK(sp.S16NStV6GDI[0]);
		}

		internal static bool d4OISkIu7meYFL6CynYj()
		{
			return XAIaaiIu1gai6lQyByo3 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_1
	{
		public double uPkG32UMMUR;

		public int w1kG3fw5Ind;

		public StringBuilder xabG3IIaMcZ;

		public double wVRG3yEiH26;

		public double cJLG3SIQ9eH;

		public int O9tG3WSRujo;

		public List<int> aEMG38FGy6o;

		public List<HtVec> iQxG35Q3BLO;

		public List<int> ywHG3u9EvWf;

		public List<HtVec> fcqG31tudrp;

		public _003C_003Ec__DisplayClass4_0 x2YG37nGW13;

		public Func<FemSupport, bool> nnpG3OsXyKL;

		public Func<FemSupport, bool> PpxG3qYTewd;

		private static _003C_003Ec__DisplayClass4_1 KRleDqIuqLu12o7lKy2h;

		internal bool J3YG3GW2Dno(HtVec v)
		{
			return Math.Abs((v - x2YG37nGW13.pkdG3PU7iRW).Dot(x2YG37nGW13.VseG3RIAmH1[2])) < uPkG32UMMUR;
		}

		internal bool wSbG3hBOtfi(FemSupport sp)
		{
			if (sp.Kind != 0 || sp.S16NStV6GDI.Count <= 0)
			{
				return false;
			}
			return J3YG3GW2Dno(sp.S16NStV6GDI[0]);
		}

		internal List<int> eebG3wmpykM(int startPt, int endPt, HtVec pa, HtVec pb)
		{
			List<int> ze3G3gffNh0 = new List<int>();
			double length = (pb - pa).Length;
			if (cJLG3SIQ9eH <= 0.0 || !(length > 4.0 * cJLG3SIQ9eH + 2.0 * wVRG3yEiH26))
			{
				KsPG3QNoI2i(startPt, endPt, length);
			}
			else
			{
				HtVec htVec = (pb - pa) / length;
				int num = O9tG3WSRujo++;
				int num2 = O9tG3WSRujo++;
				HtVec htVec2 = pa + htVec * (2.0 * cJLG3SIQ9eH);
				HtVec htVec3 = pb - htVec * (2.0 * cJLG3SIQ9eH);
				xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num, htVec2.X, htVec2.Y));
				xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num2, htVec3.X, htVec3.Y));
				int num3 = w1kG3fw5Ind++;
				ze3G3gffNh0.Add(num3);
				xabG3IIaMcZ.AppendLine($"Line({num3}) = {{{startPt}, {num}}};");
				xabG3IIaMcZ.AppendLine($"Transfinite Curve {{{num3}}} = 2 Using Progression 1;");
				KsPG3QNoI2i(num, num2, length - 4.0 * cJLG3SIQ9eH);
				int num4 = w1kG3fw5Ind++;
				ze3G3gffNh0.Add(num4);
				xabG3IIaMcZ.AppendLine($"Line({num4}) = {{{num2}, {endPt}}};");
				xabG3IIaMcZ.AppendLine($"Transfinite Curve {{{num4}}} = 2 Using Progression 1;");
			}
			aEMG38FGy6o.AddRange(ze3G3gffNh0);
			return ze3G3gffNh0;
			void KsPG3QNoI2i(int a, int b, double len)
			{
				int num5 = w1kG3fw5Ind++;
				ze3G3gffNh0.Add(num5);
				xabG3IIaMcZ.AppendLine($"Line({num5}) = {{{a}, {b}}};");
				int num6 = Math.Max(2, 2 * (int)Math.Max(1.0, Math.Round(len / (2.0 * wVRG3yEiH26))));
				xabG3IIaMcZ.AppendLine($"Transfinite Curve {{{num5}}} = {num6 / 2 + 1} Using Progression 1;");
			}
		}

		internal bool W7fG3652uCi(HtVec q)
		{
			if (!FemShellMeshBuilder.P59N8nUXeaX(q, iQxG35Q3BLO, 0.0001))
			{
				return false;
			}
			return !x2YG37nGW13.V3WG3DxCGOh.Any((List<HtVec> h) => FemShellMeshBuilder.P59N8nUXeaX(q, h, 0.0001, bool_0: false));
		}

		internal int tZQG3rG1JuM(HtVec q)
		{
			int num = 0;
			while (true)
			{
				if (num < iQxG35Q3BLO.Count)
				{
					if (!((iQxG35Q3BLO[num] - q).Length >= 0.003))
					{
						break;
					}
					num++;
					continue;
				}
				if (!(FArN8bXccLa(q, iQxG35Q3BLO) < 0.05) && !x2YG37nGW13.V3WG3DxCGOh.Any((List<HtVec> h) => FArN8bXccLa(q, h) < 0.05))
				{
					if (!fcqG31tudrp.Any((HtVec ep) => (ep - q).Length < 0.003))
					{
						int num2 = O9tG3WSRujo++;
						xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num2, q.X, q.Y));
						return num2;
					}
					return -1;
				}
				return -1;
			}
			return ywHG3u9EvWf[num];
		}

		internal bool vgHG3XryMRQ(HtVec pt2D)
		{
			if (!FemShellMeshBuilder.P59N8nUXeaX(pt2D, iQxG35Q3BLO, 0.0001))
			{
				return false;
			}
			if (!(FArN8bXccLa(pt2D, iQxG35Q3BLO) < 0.15))
			{
				foreach (List<HtVec> item in x2YG37nGW13.V3WG3DxCGOh)
				{
					if (!FemShellMeshBuilder.P59N8nUXeaX(pt2D, item, 0.0001, bool_0: false))
					{
						if (!(FArN8bXccLa(pt2D, item) >= 0.15))
						{
							return false;
						}
						continue;
					}
					return false;
				}
				if (!fcqG31tudrp.Any((HtVec ep) => (ep - pt2D).Length < 0.15))
				{
					return true;
				}
				return false;
			}
			return false;
		}

		internal bool bmQG30d0opg(FemSupport sp)
		{
			if (sp.Kind == 0 && sp.S16NStV6GDI.Count > 0)
			{
				return J3YG3GW2Dno(sp.S16NStV6GDI[0]);
			}
			return false;
		}

		internal static bool paJTxYIugfyGtoVutQF8()
		{
			return KRleDqIuqLu12o7lKy2h == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Dictionary<int, HtVec> TvsG3pYb0Ok;

		public HtVec HULG3tUmUfA;

		public HtVec[] SrgG3zq5B7x;

		public FemSolverModel m;

		public FemPanel jTDGZVDYC4q;

		public List<FemElement> elements;

		public double eB9GZnC6toU;

		public Func<int, HtVec> Y4mGZstouFW;

		public Func<int, HtVec> IVBGZHxaX5Z;

		public Func<HtVec, HtVec> WVxGZUojrdE;

		public Func<HtVec, int> NhpGZL480rc;

		internal static _003C_003Ec__DisplayClass7_0 c4FF5TI1VficpZ8JlphR;

		internal HtVec UYYG3kFNwN3(int id)
		{
			return TvsG3pYb0Ok[id];
		}

		internal HtVec KLfG3AbCtYD(int id)
		{
			return TvsG3pYb0Ok[id];
		}

		internal void IamG3FTCMw2(HtVec q0, HtVec q1, HtVec q2, HtVec q3)
		{
			HtVec[] array = new HtVec[4] { q0, q1, q2, q3 };
			if (!(FemShellMeshBuilder.Area(array) >= 0.0))
			{
				Array.Reverse(array);
			}
			HtVec[] source = array.Select((HtVec htVec) => HULG3tUmUfA + SrgG3zq5B7x[0] * htVec.X + SrgG3zq5B7x[1] * htVec.Y).ToArray();
			try
			{
				int[] array2 = source.Select((HtVec p) => m.AddNode(p)).ToArray();
				if (array2.Distinct().Count() == 4)
				{
					FemElement item = FemElementFactory.Shell(m, jTDGZVDYC4q, array2, SrgG3zq5B7x);
					elements.Add(item);
					eB9GZnC6toU += Math.Abs(FemShellMeshBuilder.Area(array));
				}
			}
			catch
			{
			}
		}

		internal HtVec BW4G3Y0O1YF(HtVec q)
		{
			return HULG3tUmUfA + SrgG3zq5B7x[0] * q.X + SrgG3zq5B7x[1] * q.Y;
		}

		internal int vIGG3d9X4be(HtVec q)
		{
			return m.AddNode(q);
		}

		internal static bool bBpsgeI1n4Y4aZZTLMOB()
		{
			return c4FF5TI1VficpZ8JlphR == null;
		}
	}

	private static string? U7iN8hQnDee;

	private static readonly Dictionary<string, string[]> OgwN8wIfDaQ;

	private static bool LJ1N8Qr7vsF;

	private static object XNH1At6FkWQfW9MtsC5I;

	public static bool H2LN8Jqg9Zi(out string string_1)
	{
		if (LJ1N8Qr7vsF && !string.IsNullOrEmpty(U7iN8hQnDee) && File.Exists(U7iN8hQnDee))
		{
			string_1 = U7iN8hQnDee;
			return true;
		}
		List<string> list = new List<string>();
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (!string.IsNullOrEmpty(location))
			{
				string text = Path.GetDirectoryName(location) ?? "";
				list.Add(Path.Combine(text, "Resources", "Bin", "Gmsh", "gmsh.exe"));
				list.Add(Path.Combine(text, "Bin", "Gmsh", "gmsh.exe"));
				list.Add(Path.Combine(text, "Gmsh", "gmsh.exe"));
			}
		}
		catch
		{
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		list.Add(Path.Combine(folderPath, "HtStructural", "Bin", "Gmsh", "gmsh.exe"));
		list.Add(Path.Combine(folderPath, "HtStructural", "Gmsh", "gmsh.exe"));
		try
		{
			string path = Path.Combine(folderPath, "HtStructural");
			if (Directory.Exists(path))
			{
				foreach (string item in from d in Directory.GetDirectories(path)
					orderby d descending
					select d)
				{
					list.Add(Path.Combine(item, "Resources", "Bin", "Gmsh", "gmsh.exe"));
				}
			}
		}
		catch
		{
		}
		list.Add("C:\\Tools\\Gmsh\\gmsh.exe");
		list.Add("C:\\Gmsh\\gmsh.exe");
		list.Add("C:\\Program Files\\Gmsh\\gmsh.exe");
		string environmentVariable = Environment.GetEnvironmentVariable("PATH");
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			string[] array = environmentVariable.Split(new char[1] { Path.PathSeparator }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				try
				{
					string text3 = Path.Combine(text2.Trim(), "gmsh.exe");
					if (File.Exists(text3))
					{
						list.Add(text3);
					}
				}
				catch
				{
				}
			}
		}
		foreach (string item2 in list)
		{
			try
			{
				if (!File.Exists(item2))
				{
					continue;
				}
				U7iN8hQnDee = item2;
				LJ1N8Qr7vsF = true;
				string_1 = item2;
				return true;
			}
			catch
			{
			}
		}
		LJ1N8Qr7vsF = true;
		U7iN8hQnDee = null;
		string_1 = string.Empty;
		return false;
	}

	public static List<FemElement>? AEmN8DZbSiB(object object_1, FemPanel femPanel_0, List<HtVec> list_0, List<List<HtVec>> list_1, HtVec htVec_0, HtVec[] htVec_1, double double_0, out double double_1)
	{
		_003C_003Ec__DisplayClass4_0 obj = new _003C_003Ec__DisplayClass4_0();
		obj.pkdG3PU7iRW = htVec_0;
		obj.VseG3RIAmH1 = htVec_1;
		obj.AbEG3JhtlEb = femPanel_0;
		obj.V3WG3DxCGOh = list_1;
		double_1 = 0.0;
		if (H2LN8Jqg9Zi(out var string_))
		{
			string text = Path.Combine(Path.GetTempPath(), "HtGmsh_" + Guid.NewGuid().ToString("N"));
			string text2 = Path.Combine(text, "panel.geo");
			string text3 = Path.Combine(text, "panel.msh");
			try
			{
				_003C_003Ec__DisplayClass4_1 CS_0024_003C_003E8__locals139 = new _003C_003Ec__DisplayClass4_1();
				CS_0024_003C_003E8__locals139.x2YG37nGW13 = obj;
				Directory.CreateDirectory(text);
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ = new StringBuilder();
				CS_0024_003C_003E8__locals139.wVRG3yEiH26 = Math.Max(0.1, double_0);
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("// Gmsh geometry script auto-generated by HtStructural");
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "cl = {0:F4};", 2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26));
				CS_0024_003C_003E8__locals139.O9tG3WSRujo = 1;
				CS_0024_003C_003E8__locals139.w1kG3fw5Ind = 1;
				int num = 1;
				CS_0024_003C_003E8__locals139.uPkG32UMMUR = 0.05;
				List<HtVec> list = new List<HtVec>();
				foreach (FemSupport item2 in ((FemSolverModel)object_1).Supports.Where((FemSupport sp) => sp.Kind == 0 && sp.S16NStV6GDI.Count > 0 && CS_0024_003C_003E8__locals139.J3YG3GW2Dno(sp.S16NStV6GDI[0])))
				{
					list.Add(CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(item2.S16NStV6GDI[0]));
				}
				foreach (FemMember member in ((FemSolverModel)object_1).Members)
				{
					HtVec p = ((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P;
					HtVec p2 = ((FemSolverModel)object_1).Nodes[member.End].P;
					if (CS_0024_003C_003E8__locals139.J3YG3GW2Dno(p))
					{
						list.Add(CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(p));
					}
					if (CS_0024_003C_003E8__locals139.J3YG3GW2Dno(p2))
					{
						list.Add(CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(p2));
					}
				}
				foreach (FemPanel item3 in ((FemSolverModel)object_1).Panels.Where((FemPanel femPanel2) => femPanel2 != CS_0024_003C_003E8__locals139.x2YG37nGW13.AbEG3JhtlEb))
				{
					foreach (HtVec item4 in item3.Uq3NS2pXvGq.Concat(item3.Ux9NSfne4ph.SelectMany((List<HtVec> h) => h)))
					{
						if (CS_0024_003C_003E8__locals139.J3YG3GW2Dno(item4))
						{
							list.Add(CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(item4));
						}
					}
				}
				List<HtVec> list2 = new List<HtVec>();
				foreach (FemMember member2 in ((FemSolverModel)object_1).Members)
				{
					HtVec p3 = ((FemSolverModel)object_1).Nodes[member2.p8INSwraEM3].P;
					HtVec p4 = ((FemSolverModel)object_1).Nodes[member2.End].P;
					double num2 = Math.Abs((p3 - CS_0024_003C_003E8__locals139.x2YG37nGW13.pkdG3PU7iRW).Dot(CS_0024_003C_003E8__locals139.x2YG37nGW13.VseG3RIAmH1[2]));
					double num3 = Math.Abs((p4 - CS_0024_003C_003E8__locals139.x2YG37nGW13.pkdG3PU7iRW).Dot(CS_0024_003C_003E8__locals139.x2YG37nGW13.VseG3RIAmH1[2]));
					if (num2 < 0.05 != num3 < 0.05)
					{
						HtVec item = CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK((num2 >= 0.05) ? p4 : p3);
						list.Add(item);
						list2.Add(item);
					}
				}
				CS_0024_003C_003E8__locals139.iQxG35Q3BLO = XRlN8vo7jD2(list_0, list, 0.03, 0.08);
				CS_0024_003C_003E8__locals139.ywHG3u9EvWf = new List<int>();
				for (int num4 = 0; num4 < CS_0024_003C_003E8__locals139.iQxG35Q3BLO.Count; num4++)
				{
					int num5 = CS_0024_003C_003E8__locals139.O9tG3WSRujo++;
					CS_0024_003C_003E8__locals139.ywHG3u9EvWf.Add(num5);
					CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num5, CS_0024_003C_003E8__locals139.iQxG35Q3BLO[num4].X, CS_0024_003C_003E8__locals139.iQxG35Q3BLO[num4].Y));
				}
				CS_0024_003C_003E8__locals139.cJLG3SIQ9eH = ((!string.Equals(((FemSolverModel)object_1).MeshMethod, "Gmsh", StringComparison.OrdinalIgnoreCase)) ? 0.0 : FemShellMeshBuilder.qu5N8CVf3qE(double_0));
				CS_0024_003C_003E8__locals139.aEMG38FGy6o = new List<int>();
				List<int> list3 = new List<int>();
				for (int num6 = 0; num6 < CS_0024_003C_003E8__locals139.ywHG3u9EvWf.Count; num6++)
				{
					int startPt = CS_0024_003C_003E8__locals139.ywHG3u9EvWf[num6];
					int endPt = CS_0024_003C_003E8__locals139.ywHG3u9EvWf[(num6 + 1) % CS_0024_003C_003E8__locals139.ywHG3u9EvWf.Count];
					list3.AddRange(CS_0024_003C_003E8__locals139.eebG3wmpykM(startPt, endPt, CS_0024_003C_003E8__locals139.iQxG35Q3BLO[num6], CS_0024_003C_003E8__locals139.iQxG35Q3BLO[(num6 + 1) % CS_0024_003C_003E8__locals139.iQxG35Q3BLO.Count]));
				}
				int num7 = num++;
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format("Line Loop({0}) = {{{1}}};", num7, string.Join(", ", list3)));
				List<int> list4 = new List<int> { num7 };
				foreach (List<HtVec> item5 in CS_0024_003C_003E8__locals139.x2YG37nGW13.V3WG3DxCGOh)
				{
					if (item5.Count >= 3)
					{
						List<int> list5 = new List<int>();
						for (int num8 = 0; num8 < item5.Count; num8++)
						{
							int num9 = CS_0024_003C_003E8__locals139.O9tG3WSRujo++;
							list5.Add(num9);
							CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num9, item5[num8].X, item5[num8].Y));
						}
						List<int> list6 = new List<int>();
						for (int num10 = 0; num10 < list5.Count; num10++)
						{
							int num11 = CS_0024_003C_003E8__locals139.w1kG3fw5Ind++;
							list6.Add(num11);
							int num12 = list5[num10];
							int num13 = list5[(num10 + 1) % list5.Count];
							CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine($"Line({num11}) = {{{num12}, {num13}}};");
							double length = (item5[(num10 + 1) % item5.Count] - item5[num10]).Length;
							int num14 = Math.Max(2, 2 * (int)Math.Max(1.0, Math.Round(length / (2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26))));
							CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine($"Transfinite Curve {{{num11}}} = {num14 / 2 + 1} Using Progression 1;");
						}
						int num15 = num++;
						list4.Add(num15);
						CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format("Line Loop({0}) = {{{1}}};", num15, string.Join(", ", list6)));
					}
				}
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format("Plane Surface(1) = {{{0}}};", string.Join(", ", list4)));
				CS_0024_003C_003E8__locals139.fcqG31tudrp = new List<HtVec>();
				HashSet<string> hashSet = new HashSet<string>();
				foreach (FemPanel item6 in ((FemSolverModel)object_1).Panels.Where((FemPanel femPanel2) => femPanel2 != CS_0024_003C_003E8__locals139.x2YG37nGW13.AbEG3JhtlEb))
				{
					for (int num16 = 0; num16 < item6.Uq3NS2pXvGq.Count; num16++)
					{
						HtVec v = item6.Uq3NS2pXvGq[num16];
						HtVec v2 = item6.Uq3NS2pXvGq[(num16 + 1) % item6.Uq3NS2pXvGq.Count];
						if (!CS_0024_003C_003E8__locals139.J3YG3GW2Dno(v) || !CS_0024_003C_003E8__locals139.J3YG3GW2Dno(v2))
						{
							continue;
						}
						HtVec htVec = CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(v);
						HtVec htVec2 = CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(v2);
						double length2 = (htVec2 - htVec).Length;
						if (length2 < 0.1)
						{
							continue;
						}
						HtVec htVec3 = (htVec + htVec2) * 0.5;
						if (!CS_0024_003C_003E8__locals139.W7fG3652uCi(htVec) || !CS_0024_003C_003E8__locals139.W7fG3652uCi(htVec2) || !CS_0024_003C_003E8__locals139.W7fG3652uCi(htVec3) || FArN8bXccLa(htVec3, CS_0024_003C_003E8__locals139.iQxG35Q3BLO) < 0.05)
						{
							continue;
						}
						string text4 = FormattableString.Invariant($"{htVec.X:F3},{htVec.Y:F3}");
						string text5 = FormattableString.Invariant($"{htVec2.X:F3},{htVec2.Y:F3}");
						if (!hashSet.Add((string.CompareOrdinal(text4, text5) >= 0) ? (text5 + "|" + text4) : (text4 + "|" + text5)))
						{
							continue;
						}
						int num17 = CS_0024_003C_003E8__locals139.tZQG3rG1JuM(htVec);
						if (num17 < 0)
						{
							continue;
						}
						int num18 = CS_0024_003C_003E8__locals139.tZQG3rG1JuM(htVec2);
						if (num18 < 0)
						{
							continue;
						}
						List<int> values = CS_0024_003C_003E8__locals139.eebG3wmpykM(num17, num18, htVec, htVec2);
						CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format("Line{{{0}}} In Surface{{1}};", string.Join(", ", values)));
						if (CS_0024_003C_003E8__locals139.cJLG3SIQ9eH <= 0.0 || !(length2 > 4.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH + 2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26))
						{
							int num19 = Math.Max(2, 2 * (int)Math.Max(1.0, Math.Round(length2 / (2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26))));
							for (int num20 = 0; num20 <= num19; num20++)
							{
								CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec + (htVec2 - htVec) * ((double)num20 / (double)num19));
							}
							continue;
						}
						HtVec htVec4 = (htVec2 - htVec) / length2;
						HtVec htVec5 = htVec + htVec4 * (2.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH);
						HtVec htVec6 = htVec2 - htVec4 * (2.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH);
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec);
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec + htVec4 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH);
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec5);
						int num21 = Math.Max(2, 2 * (int)Math.Max(1.0, Math.Round((length2 - 4.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH) / (2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26))));
						for (int num22 = 1; num22 < num21; num22++)
						{
							CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec5 + (htVec6 - htVec5) * ((double)num22 / (double)num21));
						}
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec6);
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec2 - htVec4 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH);
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec2);
					}
				}
				foreach (HtVec item7 in (from sp in ((FemSolverModel)object_1).Supports
					where sp.Kind == 0 && sp.S16NStV6GDI.Count > 0 && CS_0024_003C_003E8__locals139.J3YG3GW2Dno(sp.S16NStV6GDI[0])
					select CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(sp.S16NStV6GDI[0])).Concat(list2))
				{
					if (CS_0024_003C_003E8__locals139.vgHG3XryMRQ(item7))
					{
						CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(item7);
						int num23 = CS_0024_003C_003E8__locals139.O9tG3WSRujo++;
						CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num23, item7.X, item7.Y));
						CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine($"Point{{{num23}}} In Surface{{1}};");
					}
				}
				foreach (FemMember member3 in ((FemSolverModel)object_1).Members)
				{
					HtVec p5 = ((FemSolverModel)object_1).Nodes[member3.p8INSwraEM3].P;
					HtVec p6 = ((FemSolverModel)object_1).Nodes[member3.End].P;
					if (Math.Abs((p5 - CS_0024_003C_003E8__locals139.x2YG37nGW13.pkdG3PU7iRW).Dot(CS_0024_003C_003E8__locals139.x2YG37nGW13.VseG3RIAmH1[2])) > 0.45 || Math.Abs((p6 - CS_0024_003C_003E8__locals139.x2YG37nGW13.pkdG3PU7iRW).Dot(CS_0024_003C_003E8__locals139.x2YG37nGW13.VseG3RIAmH1[2])) > 0.45)
					{
						continue;
					}
					HtVec htVec7 = CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(p5);
					HtVec htVec8 = CS_0024_003C_003E8__locals139.x2YG37nGW13.BhKG3cDrRuK(p6);
					double length3 = (htVec8 - htVec7).Length;
					if (!(length3 >= 0.1))
					{
						continue;
					}
					int num24 = Math.Max(2, 2 * (int)Math.Max(1.0, Math.Round(length3 / (2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26))));
					for (int num25 = 0; num25 <= num24; num25++)
					{
						HtVec htVec9 = htVec7 + (htVec8 - htVec7) * ((double)num25 / (double)num24);
						if (CS_0024_003C_003E8__locals139.vgHG3XryMRQ(htVec9))
						{
							CS_0024_003C_003E8__locals139.fcqG31tudrp.Add(htVec9);
							int num26 = CS_0024_003C_003E8__locals139.O9tG3WSRujo++;
							CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Point({0}) = {{{1:F4}, {2:F4}, 0, cl}};", num26, htVec9.X, htVec9.Y));
							CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine($"Point{{{num26}}} In Surface{{1}};");
						}
					}
				}
				if (!(CS_0024_003C_003E8__locals139.cJLG3SIQ9eH <= 0.0) && CS_0024_003C_003E8__locals139.aEMG38FGy6o.Count > 0)
				{
					CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format("Field[1] = Distance; Field[1].CurvesList = {{{0}}}; Field[1].Sampling = 60;", string.Join(", ", CS_0024_003C_003E8__locals139.aEMG38FGy6o)));
					CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Field[2] = Threshold; Field[2].InField = 1; Field[2].SizeMin = {0:F4}; Field[2].SizeMax = {1:F4}; Field[2].DistMin = {2:F4}; Field[2].DistMax = {3:F4};", 2.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH, 2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26, CS_0024_003C_003E8__locals139.cJLG3SIQ9eH, 2.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH + 2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26));
					CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Background Field = 2;");
					CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.MeshSizeExtendFromBoundary = 0;");
				}
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Mesh.MeshSizeMin = {0:F4};", (CS_0024_003C_003E8__locals139.cJLG3SIQ9eH <= 0.0) ? Math.Max(0.1, 2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26 * 0.65) : (2.0 * CS_0024_003C_003E8__locals139.cJLG3SIQ9eH * 0.9)));
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine(string.Format(CultureInfo.InvariantCulture, "Mesh.MeshSizeMax = {0:F4};", Math.Max(0.2, 2.0 * CS_0024_003C_003E8__locals139.wVRG3yEiH26 * 1.25)));
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.Algorithm = 8; // Frontal-Delaunay for quads");
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.RecombineAll = 1; // Tu dong gop tam giac thanh tu giac");
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.RecombinationAlgorithm = 1; // Blossom recombination");
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.Smoothing = 25; // Lam tron luoi tu giac");
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.ElementOrder = 1;");
				CS_0024_003C_003E8__locals139.xabG3IIaMcZ.AppendLine("Mesh.SubdivisionAlgorithm = 1; // Chia moi phan tu thanh tu giac (all-quad) -> luoi lien tuc, khong nut treo");
				string text6 = CS_0024_003C_003E8__locals139.xabG3IIaMcZ.ToString();
				string[] value;
				lock (OgwN8wIfDaQ)
				{
					OgwN8wIfDaQ.TryGetValue(text6, out value);
				}
				if (value == null)
				{
					File.WriteAllText(text2, text6, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					using (Process process = Process.Start(new ProcessStartInfo
					{
						FileName = string_,
						Arguments = $"\"{text2}\" -2 -v 0 -format msh2 -o \"{text3}\"",
						CreateNoWindow = true,
						UseShellExecute = false,
						RedirectStandardOutput = false,
						RedirectStandardError = false
					}))
					{
						if (process == null)
						{
							return null;
						}
						if (!process.WaitForExit(6000))
						{
							try
							{
								process.Kill();
							}
							catch
							{
							}
							return null;
						}
						if (process.ExitCode != 0 || !File.Exists(text3))
						{
							return null;
						}
					}
					string[] array = File.ReadAllLines(text3);
					lock (OgwN8wIfDaQ)
					{
						if (OgwN8wIfDaQ.Count > 2000)
						{
							OgwN8wIfDaQ.Clear();
						}
						OgwN8wIfDaQ[text6] = array;
					}
					return H81N8Bq5HXH((FemSolverModel)object_1, CS_0024_003C_003E8__locals139.x2YG37nGW13.AbEG3JhtlEb, array, CS_0024_003C_003E8__locals139.iQxG35Q3BLO, CS_0024_003C_003E8__locals139.x2YG37nGW13.V3WG3DxCGOh, CS_0024_003C_003E8__locals139.fcqG31tudrp, CS_0024_003C_003E8__locals139.x2YG37nGW13.pkdG3PU7iRW, CS_0024_003C_003E8__locals139.x2YG37nGW13.VseG3RIAmH1, out double_1);
				}
				return H81N8Bq5HXH((FemSolverModel)object_1, CS_0024_003C_003E8__locals139.x2YG37nGW13.AbEG3JhtlEb, value, CS_0024_003C_003E8__locals139.iQxG35Q3BLO, CS_0024_003C_003E8__locals139.x2YG37nGW13.V3WG3DxCGOh, CS_0024_003C_003E8__locals139.fcqG31tudrp, CS_0024_003C_003E8__locals139.x2YG37nGW13.pkdG3PU7iRW, CS_0024_003C_003E8__locals139.x2YG37nGW13.VseG3RIAmH1, out double_1);
			}
			catch
			{
				return null;
			}
			finally
			{
				try
				{
					if (Directory.Exists(text))
					{
						Directory.Delete(text, recursive: true);
					}
				}
				catch
				{
				}
			}
		}
		return null;
	}

	private static double FArN8bXccLa(HtVec htVec_0, List<HtVec> list_0)
	{
		double num = double.MaxValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			HtVec htVec = list_0[i];
			HtVec htVec2 = list_0[(i + 1) % list_0.Count] - htVec;
			double num2 = htVec2.X * htVec2.X + htVec2.Y * htVec2.Y;
			double num3 = ((num2 <= 1E-12) ? 0.0 : Math.Max(0.0, Math.Min(1.0, ((htVec_0.X - htVec.X) * htVec2.X + (htVec_0.Y - htVec.Y) * htVec2.Y) / num2)));
			HtVec htVec3 = new HtVec(htVec.X + num3 * htVec2.X, htVec.Y + num3 * htVec2.Y);
			double length = (htVec_0 - htVec3).Length;
			if (!(length >= num))
			{
				num = length;
			}
		}
		return num;
	}

	private static List<HtVec> XRlN8vo7jD2(List<HtVec> list_0, List<HtVec> list_1, double double_0, double double_1)
	{
		if (list_0.Count < 3 || list_1.Count == 0)
		{
			return list_0;
		}
		List<HtVec> list = new List<HtVec>();
		for (int i = 0; i < list_0.Count; i++)
		{
			HtVec htVec = list_0[i];
			HtVec htVec2 = list_0[(i + 1) % list_0.Count];
			list.Add(htVec);
			HtVec htVec3 = htVec2 - htVec;
			double length = htVec3.Length;
			if (!(length >= double_1 * 2.0))
			{
				continue;
			}
			List<(double, HtVec)> list2 = new List<(double, HtVec)>();
			foreach (HtVec item in list_1)
			{
				double num = ((item.X - htVec.X) * htVec3.X + (item.Y - htVec.Y) * htVec3.Y) / (length * length);
				if (!(num <= double_1 / length) && !(num >= 1.0 - double_1 / length))
				{
					HtVec htVec4 = new HtVec(htVec.X + num * htVec3.X, htVec.Y + num * htVec3.Y);
					if ((item - htVec4).Length <= double_0)
					{
						list2.Add((num, htVec4));
					}
				}
			}
			list2.Sort(((double t, HtVec pt) x, (double t, HtVec pt) y) => x.t.CompareTo(y.t));
			HtVec htVec5 = htVec;
			foreach (var item2 in list2)
			{
				if ((item2.Item2 - htVec5).Length >= double_1 && (item2.Item2 - htVec2).Length >= double_1)
				{
					list.Add(item2.Item2);
					htVec5 = item2.Item2;
				}
			}
		}
		return list;
	}

	private static List<FemElement>? H81N8Bq5HXH(FemSolverModel femSolverModel_0, FemPanel femPanel_0, object object_1, List<HtVec> list_0, List<List<HtVec>> list_1, List<HtVec> list_2, HtVec htVec_0, HtVec[] htVec_1, out double double_0)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals55 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals55.HULG3tUmUfA = htVec_0;
		CS_0024_003C_003E8__locals55.SrgG3zq5B7x = htVec_1;
		CS_0024_003C_003E8__locals55.m = femSolverModel_0;
		CS_0024_003C_003E8__locals55.jTDGZVDYC4q = femPanel_0;
		CS_0024_003C_003E8__locals55.eB9GZnC6toU = 0.0;
		CS_0024_003C_003E8__locals55.TvsG3pYb0Ok = new Dictionary<int, HtVec>();
		List<int[]> list = new List<int[]>();
		List<int[]> list2 = new List<int[]>();
		CS_0024_003C_003E8__locals55.elements = new List<FemElement>();
		for (int i = 0; i < ((Array)object_1).Length; i++)
		{
			string text = ((string)((object[])object_1)[i]).Trim();
			if (!(text == "$Nodes"))
			{
				if (!(text == "$Elements"))
				{
					continue;
				}
				i++;
				if (i >= ((Array)object_1).Length || !int.TryParse(((string)((object[])object_1)[i]).Trim(), out var result))
				{
					break;
				}
				i++;
				int num = 0;
				while (num < result && i < ((Array)object_1).Length)
				{
					string[] array = ((string)((object[])object_1)[i]).Trim().Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length >= 4)
					{
						int num2 = int.Parse(array[1]);
						int num3 = int.Parse(array[2]);
						int num4 = 3 + num3;
						if (num2 != 3 || array.Length < num4 + 4)
						{
							if (num2 == 2 && array.Length >= num4 + 3)
							{
								int num5 = int.Parse(array[num4]);
								int num6 = int.Parse(array[num4 + 1]);
								int num7 = int.Parse(array[num4 + 2]);
								if (CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num5) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num6) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num7))
								{
									list2.Add(new int[3] { num5, num6, num7 });
								}
							}
						}
						else
						{
							int num8 = int.Parse(array[num4]);
							int num9 = int.Parse(array[num4 + 1]);
							int num10 = int.Parse(array[num4 + 2]);
							int num11 = int.Parse(array[num4 + 3]);
							if (CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num8) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num9) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num10) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.ContainsKey(num11))
							{
								list.Add(new int[4] { num8, num9, num10, num11 });
							}
						}
					}
					num++;
					i++;
				}
				continue;
			}
			i++;
			if (i >= ((Array)object_1).Length || !int.TryParse(((string)((object[])object_1)[i]).Trim(), out var result2))
			{
				break;
			}
			i++;
			int num12 = 0;
			while (num12 < result2 && i < ((Array)object_1).Length)
			{
				string[] array2 = ((string)((object[])object_1)[i]).Trim().Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length >= 4 && int.TryParse(array2[0], out var result3) && double.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result4) && double.TryParse(array2[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result5))
				{
					CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[result3] = new HtVec(result4, result5);
				}
				num12++;
				i++;
			}
		}
		if (list2.Count > 0)
		{
			bool[] array3 = new bool[list2.Count];
			for (int j = 0; j < list2.Count; j++)
			{
				if (array3[j])
				{
					continue;
				}
				int[] array4 = list2[j];
				int num13 = -1;
				int[] array5 = null;
				for (int k = j + 1; k < list2.Count; k++)
				{
					if (array3[k])
					{
						continue;
					}
					int[] array6 = list2[k];
					List<int> OadGZejXAgp = array4.Intersect(array6).ToList();
					if (OadGZejXAgp.Count != 2)
					{
						continue;
					}
					int num14 = array4.First((int x) => !OadGZejXAgp.Contains(x));
					int num15 = array6.First((int x) => !OadGZejXAgp.Contains(x));
					int[] array7 = new int[4]
					{
						num14,
						OadGZejXAgp[0],
						num15,
						OadGZejXAgp[1]
					};
					HtVec[] array8 = array7.Select((int id) => CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[id]).ToArray();
					if (!(FemShellMeshBuilder.Area(array8) >= 0.0))
					{
						array7 = new int[4]
						{
							num14,
							OadGZejXAgp[1],
							num15,
							OadGZejXAgp[0]
						};
						array8 = array7.Select((int id) => CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[id]).ToArray();
					}
					if (BHCN8GycIqj(array8))
					{
						num13 = k;
						array5 = array7;
						break;
					}
				}
				if (num13 >= 0 && array5 != null)
				{
					array3[j] = true;
					array3[num13] = true;
					list.Add(array5);
				}
			}
			List<int[]> list3 = new List<int[]>();
			for (int num16 = 0; num16 < list2.Count; num16++)
			{
				if (!array3[num16])
				{
					list3.Add(list2[num16]);
				}
			}
			list2 = list3;
		}
		if (CS_0024_003C_003E8__locals55.m.foFNWhv6yxI && list.Count > 0)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (KeyValuePair<int, HtVec> item3 in CS_0024_003C_003E8__locals55.TvsG3pYb0Ok)
			{
				HtVec HGVGZ9uAkQb = item3.Value;
				if (!(FArN8bXccLa(HGVGZ9uAkQb, list_0) >= 0.02) || list_1.Any((List<HtVec> h) => FArN8bXccLa(HGVGZ9uAkQb, h) < 0.02) || list_2.Any((HtVec ep) => (ep - HGVGZ9uAkQb).Length < 0.02))
				{
					hashSet.Add(item3.Key);
				}
			}
			foreach (int[] item4 in list2)
			{
				foreach (int item in item4)
				{
					hashSet.Add(item);
				}
			}
			Dictionary<int, HashSet<int>> dictionary = new Dictionary<int, HashSet<int>>();
			foreach (int[] item5 in list)
			{
				for (int num18 = 0; num18 < 4; num18++)
				{
					int num19 = item5[num18];
					int num20 = item5[(num18 + 1) % 4];
					if (!dictionary.TryGetValue(num19, out var value))
					{
						value = (dictionary[num19] = new HashSet<int>());
					}
					if (!dictionary.TryGetValue(num20, out var value2))
					{
						value2 = (dictionary[num20] = new HashSet<int>());
					}
					value.Add(num20);
					value2.Add(num19);
				}
			}
			Dictionary<int, List<int[]>> dictionary2 = new Dictionary<int, List<int[]>>();
			foreach (int[] item6 in list)
			{
				for (int num21 = 0; num21 < 4; num21++)
				{
					if (!dictionary2.TryGetValue(item6[num21], out var value3))
					{
						value3 = new List<int[]>();
						dictionary2[item6[num21]] = value3;
					}
					value3.Add(item6);
				}
			}
			for (int num22 = 0; num22 < 5; num22++)
			{
				foreach (int item7 in CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.Keys.ToList())
				{
					if (hashSet.Contains(item7) || !dictionary.TryGetValue(item7, out var value4) || value4.Count < 2)
					{
						continue;
					}
					HtVec htVec = default;
					foreach (int item8 in value4)
					{
						htVec += CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item8];
					}
					htVec /= (double)value4.Count;
					HtVec htVec2 = CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item7];
					HtVec value5 = htVec2 * 0.45 + htVec * 0.55;
					CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item7] = value5;
					bool flag = true;
					if (dictionary2.TryGetValue(item7, out var value6))
					{
						foreach (int[] item9 in value6)
						{
							if (!BHCN8GycIqj(new HtVec[4]
							{
								CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item9[0]],
								CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item9[1]],
								CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item9[2]],
								CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item9[3]]
							}))
							{
								flag = false;
								break;
							}
						}
					}
					if (!flag)
					{
						CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[item7] = htVec2;
					}
				}
			}
		}
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, HtVec> item10 in CS_0024_003C_003E8__locals55.TvsG3pYb0Ok)
		{
			HtVec p = CS_0024_003C_003E8__locals55.HULG3tUmUfA + CS_0024_003C_003E8__locals55.SrgG3zq5B7x[0] * item10.Value.X + CS_0024_003C_003E8__locals55.SrgG3zq5B7x[1] * item10.Value.Y;
			dictionary3[item10.Key] = CS_0024_003C_003E8__locals55.m.AddNode(p);
		}
		foreach (int[] item11 in list)
		{
			int num23 = item11[0];
			int num24 = item11[1];
			int num25 = item11[2];
			int num26 = item11[3];
			HtVec[] array9 = new HtVec[4]
			{
				CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num23],
				CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num24],
				CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num25],
				CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num26]
			};
			if (!(FemShellMeshBuilder.Area(array9) >= 0.0))
			{
				int num27 = num24;
				num24 = num26;
				num26 = num27;
				array9 = new HtVec[4]
				{
					CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num23],
					CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num24],
					CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num25],
					CS_0024_003C_003E8__locals55.TvsG3pYb0Ok[num26]
				};
			}
			int num28 = 0;
			for (int num29 = 1; num29 < 4; num29++)
			{
				if (!(array9[num29].Y >= array9[num28].Y - 0.0001) || (Math.Abs(array9[num29].Y - array9[num28].Y) <= 0.0001 && array9[num29].X < array9[num28].X))
				{
					num28 = num29;
				}
			}
			int[] array10 = new int[4] { num23, num24, num25, num26 };
			int num30 = dictionary3[array10[num28]];
			int num31 = dictionary3[array10[(num28 + 1) % 4]];
			int num32 = dictionary3[array10[(num28 + 2) % 4]];
			int num33 = dictionary3[array10[(num28 + 3) % 4]];
			int[] array11 = new int[4] { num30, num31, num32, num33 };
			if (array11.Distinct().Count() == 4)
			{
				try
				{
					double num34 = Math.Abs(FemShellMeshBuilder.Area(array9));
					FemElement item2 = FemElementFactory.Shell(CS_0024_003C_003E8__locals55.m, CS_0024_003C_003E8__locals55.jTDGZVDYC4q, array11, CS_0024_003C_003E8__locals55.SrgG3zq5B7x);
					CS_0024_003C_003E8__locals55.elements.Add(item2);
					CS_0024_003C_003E8__locals55.eB9GZnC6toU += num34;
				}
				catch
				{
				}
			}
		}
		foreach (int[] item12 in list2)
		{
			int key = item12[0];
			int key2 = item12[1];
			int key3 = item12[2];
			if (CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.TryGetValue(key, out var value7) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.TryGetValue(key2, out var value8) && CS_0024_003C_003E8__locals55.TvsG3pYb0Ok.TryGetValue(key3, out var value9))
			{
				HtVec q = (value7 + value8 + value9) / 3.0;
				HtVec htVec3 = (value7 + value8) * 0.5;
				HtVec htVec4 = (value8 + value9) * 0.5;
				HtVec htVec5 = (value9 + value7) * 0.5;
				CS_0024_003C_003E8__locals55.IamG3FTCMw2(value7, htVec3, q, htVec5);
				CS_0024_003C_003E8__locals55.IamG3FTCMw2(value8, htVec4, q, htVec3);
				CS_0024_003C_003E8__locals55.IamG3FTCMw2(value9, htVec5, q, htVec4);
			}
		}
		double_0 = CS_0024_003C_003E8__locals55.eB9GZnC6toU;
		if (CS_0024_003C_003E8__locals55.elements.Count > 0)
		{
			return CS_0024_003C_003E8__locals55.elements;
		}
		return null;
	}

	private static bool BHCN8GycIqj(object object_1)
	{
		if (((Array)object_1).Length == 4)
		{
			if (FemShellMeshBuilder.Area((IList<HtVec>)object_1) > 1E-06)
			{
				for (int i = 0; i < 4; i++)
				{
					HtVec htVec = ((HtVec[])object_1)[i];
					HtVec htVec2 = ((HtVec[])object_1)[(i + 1) % 4];
					HtVec htVec3 = ((HtVec[])object_1)[(i + 2) % 4];
					if (!((htVec2.X - htVec.X) * (htVec3.Y - htVec2.Y) - (htVec2.Y - htVec.Y) * (htVec3.X - htVec2.X) > 1E-07))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		return false;
	}

	static GmshRunner()
	{
		OgwN8wIfDaQ = new Dictionary<string, string[]>(StringComparer.Ordinal);
	}

	internal static bool pB9K5q6FAyme3wUD7srb()
	{
		return XNH1At6FkWQfW9MtsC5I == null;
	}
}
