using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemLoadToolExecutor
{
	public sealed class xLQybWP1EnXjgBBrdqUx
	{
		[CompilerGenerated]
		private HtBeam ebqP14a67iO;

		[CompilerGenerated]
		private double a80P1oCSRiU;

		[CompilerGenerated]
		private double ocWP1kiJ0t0;

		[CompilerGenerated]
		private string pIgP1ASppBX = string.Empty;

		internal static object sHSLG30yQXRHLssLAuxN;

		public HtBeam Beam
		{
			[CompilerGenerated]
			get
			{
				return ebqP14a67iO;
			}
			[CompilerGenerated]
			set
			{
				ebqP14a67iO = value;
			}
		}

		public double Nx
		{
			[CompilerGenerated]
			get
			{
				return a80P1oCSRiU;
			}
			[CompilerGenerated]
			set
			{
				a80P1oCSRiU = value;
			}
		}

		public double Ny
		{
			[CompilerGenerated]
			get
			{
				return ocWP1kiJ0t0;
			}
			[CompilerGenerated]
			set
			{
				ocWP1kiJ0t0 = value;
			}
		}

		public string Group
		{
			[CompilerGenerated]
			get
			{
				return pIgP1ASppBX;
			}
			[CompilerGenerated]
			set
			{
				pIgP1ASppBX = value;
			}
		}

		internal static bool RWRIIc0y6XVGmjqJVMCu()
		{
			return sHSLG30yQXRHLssLAuxN == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public int Id0P7spQbLA;

		public double J9UP7H1WZwW;

		public List<List<(double, double)>> hvhP7UnthvC;

		private static _003C_003Ec__DisplayClass19_0 YqOsY90y7I50G4cMDfDy;

		internal bool hpaP7VdE4Gb(HtBeam b)
		{
			if (b == null || b.IsNullSection || b.N1 == null || b.N2 == null)
			{
				return false;
			}
			if (b.Story == Id0P7spQbLA)
			{
				return true;
			}
			return Math.Abs(0.5 * (b.N1.Z + b.N2.Z) - J9UP7H1WZwW) < 0.25;
		}

		internal bool fZxP7nVToam(double x, double y)
		{
			for (int i = 0; i < hvhP7UnthvC.Count; i++)
			{
				if (kJnCUjcenoP(x, y, hvhP7UnthvC[i]))
				{
					return true;
				}
			}
			return false;
		}

		internal static bool xvaoU10yOPYZGftkARai()
		{
			return YqOsY90y7I50G4cMDfDy == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public HashSet<int> yIIPOh00OGd;

		public List<HtNode> C9sPOwFlULq;

		public string FBiPOQJOjud;

		public Predicate<HtJointLoadAssignment> t5GPO62rX5t;

		public Predicate<HtJointLoadAssignment> pavPOrk05T5;

		private static _003C_003Ec__DisplayClass27_0 wYOG900SMQsKqClnEeNQ;

		internal void r6QPOvxdTbW(HtNode? nd)
		{
			if (nd != null && yIIPOh00OGd.Add(nd.Id))
			{
				C9sPOwFlULq.Add(nd);
			}
		}

		internal bool AcVPOB4nwGI(HtJointLoadAssignment jl)
		{
			return jl.LoadCase.Equals(FBiPOQJOjud, StringComparison.OrdinalIgnoreCase);
		}

		internal bool ILFPOGG8CAZ(HtJointLoadAssignment jl)
		{
			return jl.LoadCase.Equals(FBiPOQJOjud, StringComparison.OrdinalIgnoreCase);
		}

		internal static bool mU6lr80S9C2pMJUiQbNG()
		{
			return wYOG900SMQsKqClnEeNQ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public bool YmcPqD1Npvy;

		public string G5VPqbIqMVW;

		public string W1jPqvEGEnO;

		public HtFemEngine xdAPqBHHOxO;

		public string QMUPqGFA63x;

		public HashSet<int> C5kPqhym1VB;

		public Predicate<HtFrameLoadAssignment> QXMPqwUGjD9;

		public Predicate<HtBeamPartialLoad> SlOPqQb4use;

		public Predicate<HtFrameLoadAssignment> uFGPq6ObsrF;

		public Predicate<HtJointLoadAssignment> fDfPqrUerUg;

		public Func<HtStoryMass, bool> XgAPqXEHuVY;

		internal static _003C_003Ec__DisplayClass37_0 OoHZqX0Sd8GngUHkU0KB;

		internal bool x3DPqjAGv83(string? c)
		{
			if (YmcPqD1Npvy)
			{
				if (!(W1jPqvEGEnO == "wind"))
				{
					if (W1jPqvEGEnO == "seismic")
					{
						if (string.Equals(c, "EQ_X", StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
						return string.Equals(c, "EQ_Y", StringComparison.OrdinalIgnoreCase);
					}
					return true;
				}
				return vVnCUG0MHN3(xdAPqBHHOxO, c);
			}
			return string.Equals(c, G5VPqbIqMVW, StringComparison.OrdinalIgnoreCase);
		}

		internal bool kZgPqNxaMMW(string? t)
		{
			if (string.IsNullOrEmpty(QMUPqGFA63x))
			{
				return true;
			}
			return string.Equals(t, QMUPqGFA63x, StringComparison.OrdinalIgnoreCase);
		}

		internal bool wXTPqcxTvO8(int st)
		{
			if (C5kPqhym1VB == null)
			{
				return true;
			}
			return C5kPqhym1VB.Contains(st);
		}

		internal bool GobPqT7su7O(HtFrameLoadAssignment fl)
		{
			if (x3DPqjAGv83(fl.LoadCase))
			{
				return kZgPqNxaMMW(fl.SourceTag);
			}
			return false;
		}

		internal bool AgkPq3Wu2C7(HtBeamPartialLoad pl)
		{
			return x3DPqjAGv83(pl.LoadCase);
		}

		internal bool sZdPqZFsnwu(HtFrameLoadAssignment fl)
		{
			if (!x3DPqjAGv83(fl.LoadCase))
			{
				return false;
			}
			return kZgPqNxaMMW(fl.SourceTag);
		}

		internal bool PBDPqP9siG4(HtJointLoadAssignment jl)
		{
			if (x3DPqjAGv83(jl.LoadCase))
			{
				return kZgPqNxaMMW(jl.SourceTag);
			}
			return false;
		}

		internal bool NgaPqR2bqXB(StoryDiaphragmLoad sl)
		{
			if (!wXTPqcxTvO8(sl.Story) || !x3DPqjAGv83(sl.LoadCase))
			{
				return false;
			}
			return kZgPqNxaMMW(sl.SourceTag);
		}

		internal bool kAYPqJUiJxJ(HtStoryMass s)
		{
			return wXTPqcxTvO8(s.StoryIndex);
		}

		internal static bool QVhciK0SpCJuROY6F1al()
		{
			return OoHZqX0Sd8GngUHkU0KB == null;
		}
	}

	internal static object COW0X9wgQ170kUm5EMNb;

	private static void Fail(McpToolResult result, string message)
	{
		result.Success = false;
		result.Error = message;
	}

	internal static void iYoCUHRZkF2(string string_0)
	{
		try
		{
			Application current = Application.Current;
			Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
			if (val != null && !val.CheckAccess())
			{
				val.Invoke((Action)(() =>
				{
					HTAnalysisViewModel.ActiveInstance?.y1dhwPJkOZZ(string_0);
				}));
			}
			else
			{
				HTAnalysisViewModel.ActiveInstance?.y1dhwPJkOZZ(string_0);
			}
		}
		catch
		{
		}
	}

	internal static void paZCUUrBLbT(HtFemEngine yju4XAN5B8vaWQyoLta7_0, bool bool_0 = true, bool bool_1 = false)
	{
		yju4XAN5B8vaWQyoLta7_0.WyaN5hvxMNv();
		yju4XAN5B8vaWQyoLta7_0.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		if (HTAnalysisViewModel.ActiveInstance == null)
		{
			HtAnalysisSession.T20N1I8wc0c();
			return;
		}
		try
		{
			Action action = () =>
			{
				HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
				if (activeInstance != null && activeInstance.Engine == yju4XAN5B8vaWQyoLta7_0)
				{
					if (bool_0)
					{
						activeInstance.DisplayLoadCases.Clear();
						foreach (HtRevitLoadCase revitLoadCase in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases)
						{
							activeInstance.DisplayLoadCases.Add(revitLoadCase);
						}
						activeInstance.DisplayLoadCombos.Clear();
						foreach (HtRevitLoadCombination revitCombination in yju4XAN5B8vaWQyoLta7_0.RevitCombinations)
						{
							activeInstance.DisplayLoadCombos.Add(revitCombination);
						}
					}
					if (bool_1)
					{
						activeInstance.jIuNpVTVa3L();
					}
					activeInstance.LuQNp6Z308o();
				}
			};
			Application current = Application.Current;
			Dispatcher val = ((current == null) ? null : ((DispatcherObject)current).Dispatcher);
			if (val == null || val.CheckAccess())
			{
				action();
			}
			else
			{
				val.InvokeAsync(action);
			}
		}
		catch
		{
			HtAnalysisSession.T20N1I8wc0c();
		}
	}

	private static string zdTCULwIyyH(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		string text2 = text.Trim().Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text2.Length);
		string text3 = text2;
		foreach (char c in text3)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				char c2 = ((c != 'đ' && c != 'Đ') ? char.ToLowerInvariant(c) : 'd');
				if (char.IsLetterOrDigit(c2))
				{
					stringBuilder.Append(c2);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static bool GaZCUCJLt2a(string? source, string string_0)
	{
		if (string.IsNullOrEmpty(source))
		{
			return false;
		}
		return source.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static bool afXCUigjnXh(HtSlab? htSlab_0)
	{
		if (htSlab_0 == null)
		{
			return false;
		}
		if (!htSlab_0.IsPureOpening)
		{
			if (htSlab_0.HasOpening)
			{
				if (!(htSlab_0.Thickness > 0.001))
				{
					return true;
				}
				return htSlab_0.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	internal static void Pk9CUeqwt4H(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		if (yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count <= 0)
		{
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 1,
				Name = "Dead",
				Nature = "Dead",
				IsSelfWeight = true,
				SelfWeightMultiplier = 1.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 2,
				Name = "WALL",
				Nature = "Dead",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 3,
				Name = "SDL",
				Nature = "Dead",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = 4,
				Name = "LIVE",
				Nature = "Live",
				IsSelfWeight = false,
				SelfWeightMultiplier = 0.0
			});
		}
	}

	internal static string PAqCUl32gsh(string? rawNature, string string_0, HtFrameLoadCoordSys? nullable_0 = null)
	{
		if (!string.IsNullOrWhiteSpace(rawNature))
		{
			string text = rawNature.Trim();
			if (text.Equals("Dead", StringComparison.OrdinalIgnoreCase) || text.Equals("SDL", StringComparison.OrdinalIgnoreCase) || text.Equals("SuperDead", StringComparison.OrdinalIgnoreCase) || text.Equals("Wall", StringComparison.OrdinalIgnoreCase))
			{
				return "Dead";
			}
			if (text.Equals("Live", StringComparison.OrdinalIgnoreCase) || text.Equals("RoofLive", StringComparison.OrdinalIgnoreCase))
			{
				return "Live";
			}
			if (text.Equals("Wind", StringComparison.OrdinalIgnoreCase) || text.Equals("Gio", StringComparison.OrdinalIgnoreCase))
			{
				return "Wind";
			}
			if (text.Equals("Seismic", StringComparison.OrdinalIgnoreCase) || text.Equals("Quake", StringComparison.OrdinalIgnoreCase) || text.Equals("Earthquake", StringComparison.OrdinalIgnoreCase))
			{
				return "Seismic";
			}
			if (text.Equals("Other", StringComparison.OrdinalIgnoreCase))
			{
				return "Other";
			}
		}
		string text2 = (string_0 ?? string.Empty).Trim().ToUpperInvariant().Replace(" ", "")
			.Replace("_", "");
		if (text2.StartsWith("EQ") || GaZCUCJLt2a(text2, "SEISMIC") || GaZCUCJLt2a(text2, "QUAKE") || GaZCUCJLt2a(text2, "DONGDAT"))
		{
			return "Seismic";
		}
		if (text2.StartsWith("WIND") || text2.StartsWith("GIO") || text2 == "WX" || text2 == "WY" || text2.StartsWith("WX+") || text2.StartsWith("WX-") || text2.StartsWith("WY+") || text2.StartsWith("WY-") || text2.StartsWith("W+") || text2.StartsWith("W-"))
		{
			return "Wind";
		}
		if (GaZCUCJLt2a(text2, "LIVE") || text2 == "LL" || text2.StartsWith("HT") || GaZCUCJLt2a(text2, "ROOFLIVE") || GaZCUCJLt2a(text2, "HOATTAI"))
		{
			return "Live";
		}
		switch (text2)
		{
		case "DEAD":
		case "SW":
		case "TLBT":
		case "SDL":
		case "WALL":
		case "TTG":
		case "TTS":
			return "Dead";
		default:
			if (!GaZCUCJLt2a(text2, "FINISH") && !GaZCUCJLt2a(text2, "PARTITION") && !GaZCUCJLt2a(text2, "TUONG") && !GaZCUCJLt2a(text2, "TINHTAI"))
			{
				if (!nullable_0.HasValue || (nullable_0.Value != HtFrameLoadCoordSys.GlobalX && nullable_0.Value != HtFrameLoadCoordSys.GlobalY) || (!text2.StartsWith("W") && !text2.StartsWith("G")))
				{
					return "Dead";
				}
				return "Wind";
			}
			goto case "DEAD";
		}
	}

	internal static HtRevitLoadCase lkXCUMOFu8j(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string? rawNature, double? nullable_0, out bool bool_0, HtFrameLoadCoordSys? nullable_1 = null)
	{
		Pk9CUeqwt4H(yju4XAN5B8vaWQyoLta7_0);
		string AY1P1YkAkTi = (string_0 ?? string.Empty).Trim();
		string text = PAqCUl32gsh(rawNature, AY1P1YkAkTi, nullable_1);
		HtRevitLoadCase htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals(AY1P1YkAkTi, StringComparison.OrdinalIgnoreCase));
		if (htRevitLoadCase == null)
		{
			bool_0 = true;
			bool flag = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase c) => c.IsSelfWeight || c.SelfWeightMultiplier > 1E-06);
			bool flag2 = AY1P1YkAkTi.Equals("DEAD", StringComparison.OrdinalIgnoreCase) || AY1P1YkAkTi.Equals("SW", StringComparison.OrdinalIgnoreCase) || AY1P1YkAkTi.Equals("TLBT", StringComparison.OrdinalIgnoreCase);
			double num;
			if (nullable_0.HasValue)
			{
				num = Math.Max(0.0, nullable_0.Value);
			}
			else
			{
				num = ((((text == "Dead") & flag2) && !flag) ? 1.0 : 0.0);
			}
			int id = ((yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Max((HtRevitLoadCase c) => c.Id) + 1));
			HtRevitLoadCase htRevitLoadCase2 = new HtRevitLoadCase
			{
				Id = id,
				Name = AY1P1YkAkTi,
				Nature = text
			};
			htRevitLoadCase2.IsSelfWeight = num > 1E-06;
			htRevitLoadCase2.SelfWeightMultiplier = num;
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(htRevitLoadCase2);
			return htRevitLoadCase2;
		}
		bool_0 = false;
		if (!string.IsNullOrWhiteSpace(rawNature) || string.IsNullOrWhiteSpace(htRevitLoadCase.Nature) || htRevitLoadCase.Nature.Equals("Other", StringComparison.OrdinalIgnoreCase))
		{
			htRevitLoadCase.Nature = text;
		}
		if (nullable_0.HasValue)
		{
			double num2 = Math.Max(0.0, nullable_0.Value);
			htRevitLoadCase.IsSelfWeight = num2 > 1E-06;
			htRevitLoadCase.SelfWeightMultiplier = num2;
		}
		return htRevitLoadCase;
	}

	internal static HtFrameLoadCoordSys Ux7CU9Hg2gq(string? string_0, HtFrameLoadCoordSys htFrameLoadCoordSys_0 = HtFrameLoadCoordSys.GravityZ)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			switch (string_0.Trim().ToLowerInvariant().Replace("-", "_")
				.Replace(" ", "_"))
			{
			default:
				return htFrameLoadCoordSys_0;
			case "axial":
			case "local_1":
			case "local1":
				return HtFrameLoadCoordSys.Local1;
			case "local_normal":
			case "local_3":
			case "normal":
			case "local3":
				return HtFrameLoadCoordSys.Local3;
			case "gravity_z":
			case "-z":
			case "gravity":
			case "grav":
				return HtFrameLoadCoordSys.GravityZ;
			case "projected":
			case "projected_z":
			case "proj_z":
				return HtFrameLoadCoordSys.ProjectedZ;
			case "y":
			case "fy":
			case "global_y":
				return HtFrameLoadCoordSys.GlobalY;
			case "x":
			case "fx":
			case "global_x":
				return HtFrameLoadCoordSys.GlobalX;
			case "z":
			case "+z":
			case "fz":
			case "global_z":
				return HtFrameLoadCoordSys.GlobalZ;
			case "local_2":
			case "local2":
				return HtFrameLoadCoordSys.Local2;
			}
		}
		return htFrameLoadCoordSys_0;
	}

	internal static HtFrameLoadKind TRACUx75TTM(string? string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return HtFrameLoadKind.Uniform;
		}
		switch (string_0.Trim().ToLowerInvariant())
		{
		case "trapezoidal":
		case "trap":
			return HtFrameLoadKind.Trapezoidal;
		case "point":
		case "concentrated":
			return HtFrameLoadKind.Point;
		default:
			return HtFrameLoadKind.Uniform;
		case "partial":
		case "segment":
			return HtFrameLoadKind.Partial;
		}
	}

	private static List<HtLevel>? hTcCUm5D6L9(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JObject? parameters, out bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		bool_0 = false;
		if (parameters != null)
		{
			JToken jToken = parameters["levels"] ?? parameters["level"];
			int? Xu6P1pCqfA2 = parameters.Value<int?>("story");
			if (jToken != null || Xu6P1pCqfA2.HasValue)
			{
				bool_0 = true;
				if (yju4XAN5B8vaWQyoLta7_0.Levels.Count != 0)
				{
					if (!Xu6P1pCqfA2.HasValue || jToken != null)
					{
						List<string> list = new List<string>();
						if (!(jToken is JArray jArray))
						{
							if (jToken != null)
							{
								string text = jToken.ToString().Trim();
								if (text.Length > 0)
								{
									list.Add(text);
								}
							}
						}
						else
						{
							foreach (JToken item in jArray)
							{
								object obj;
								if (item != null)
								{
									string text2 = item.ToString();
									if (text2 != null)
									{
										obj = text2.Trim();
										if (obj != null)
										{
											goto IL_020f;
										}
									}
									else
									{
										obj = null;
									}
								}
								else
								{
									obj = null;
								}
								obj = string.Empty;
								goto IL_020f;
								IL_020f:
								string text3 = (string)obj;
								if (text3.Length > 0)
								{
									list.Add(text3);
								}
							}
						}
						if (list.Count != 0)
						{
							if (!list.Any((string t) => t.Equals("all", StringComparison.OrdinalIgnoreCase)))
							{
								List<HtLevel> list2 = new List<HtLevel>();
								{
									foreach (string item2 in list)
									{
										HtLevel MEZP1zldAbb = FemGridHelper.YncNSCI2Lrq(yju4XAN5B8vaWQyoLta7_0, item2);
										if (MEZP1zldAbb != null)
										{
											if (list2.All((HtLevel x) => x.StoryIndex != MEZP1zldAbb.StoryIndex))
											{
												list2.Add(MEZP1zldAbb);
											}
											continue;
										}
										string_0 = "Khong tim thay tang '" + item2 + "'. " + FemGridHelper.QobNSiJ8nWk(yju4XAN5B8vaWQyoLta7_0);
										return null;
									}
									return list2;
								}
							}
							return FemGridHelper.wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0);
						}
						bool_0 = false;
						return null;
					}
					HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == Xu6P1pCqfA2.Value);
					if (htLevel != null)
					{
						return new List<HtLevel> { htLevel };
					}
					string_0 = $"Khong tim thay tang co story={Xu6P1pCqfA2.Value}. " + FemGridHelper.QobNSiJ8nWk(yju4XAN5B8vaWQyoLta7_0);
					return null;
				}
				string_0 = "Mo hinh chua co tang nao.";
				return null;
			}
			return null;
		}
		return null;
	}

	private static bool kJnCUjcenoP(double double_0, double double_1, List<(double, double)> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int count = list_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			double item = list_0[num].Item1;
			double item2 = list_0[num].Item2;
			double item3 = list_0[index].Item1;
			double item4 = list_0[index].Item2;
			double num2 = item3 - item;
			double num3 = item4 - item2;
			double num4 = num2 * num2 + num3 * num3;
			if (num4 > 1E-10)
			{
				double num5 = ((double_0 - item) * num2 + (double_1 - item2) * num3) / num4;
				if (num5 >= -0.0001 && num5 <= 1.0001)
				{
					double num6 = item + num5 * num2;
					double num7 = item2 + num5 * num3;
					if ((double_0 - num6) * (double_0 - num6) + (double_1 - num7) * (double_1 - num7) < 1E-06)
					{
						return true;
					}
				}
			}
			if (item2 > double_1 != item4 > double_1 && double_0 < (item3 - item) * (double_1 - item2) / (item4 - item2 + 1E-18) + item)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private static bool EoQCUN4ItQr(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8 = 0.05)
	{
		double num = double_6 - double_4;
		double num2 = double_7 - double_5;
		double num3 = double_2 * num2 - double_3 * num;
		if (Math.Abs(num3) >= 1E-09)
		{
			double num4 = double_4 - double_0;
			double num5 = double_5 - double_1;
			double num6 = (num4 * num2 - num5 * num) / num3;
			double num7 = (num4 * double_3 - num5 * double_2) / num3;
			if (num6 < double_8 || !(num7 >= -0.0001))
			{
				return false;
			}
			return num7 <= 1.0001;
		}
		return false;
	}

	private static string DPJCUcpoL0g(double double_0, double double_1)
	{
		if (Math.Abs(double_0) < Math.Abs(double_1))
		{
			if (!(double_1 >= 0.0))
			{
				return "Y_Minus";
			}
			return "Y_Plus";
		}
		if (double_0 >= 0.0)
		{
			return "X_Plus";
		}
		return "X_Minus";
	}

	internal static List<xLQybWP1EnXjgBBrdqUx> iMLCUTMIlv9(HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, double double_0)
	{
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass19_0();
		CS_0024_003C_003E8__locals13.Id0P7spQbLA = int_0;
		CS_0024_003C_003E8__locals13.J9UP7H1WZwW = double_0;
		List<xLQybWP1EnXjgBBrdqUx> list = new List<xLQybWP1EnXjgBBrdqUx>();
		List<HtBeam> list2 = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) =>
		{
			if (b == null || b.IsNullSection || b.N1 == null || b.N2 == null)
			{
				return false;
			}
			return b.Story == CS_0024_003C_003E8__locals13.Id0P7spQbLA || Math.Abs(0.5 * (b.N1.Z + b.N2.Z) - CS_0024_003C_003E8__locals13.J9UP7H1WZwW) < 0.25;
		}).ToList();
		if (list2.Count != 0)
		{
			CS_0024_003C_003E8__locals13.hvhP7UnthvC = new List<List<(double, double)>>();
			foreach (HtSlab slab in yju4XAN5B8vaWQyoLta7_0.Slabs)
			{
				if (afXCUigjnXh(slab) || slab.Thickness <= 0.001)
				{
					continue;
				}
				bool flag;
				if (!(flag = slab.Story == CS_0024_003C_003E8__locals13.Id0P7spQbLA) && slab.Boundary != null && slab.Boundary.Count > 0)
				{
					flag = Math.Abs(slab.Boundary.Average((HtVec p) => p.Z) - CS_0024_003C_003E8__locals13.J9UP7H1WZwW) < 0.25;
				}
				if (!flag)
				{
					continue;
				}
				if (slab.Boundary == null || slab.Boundary.Count < 3)
				{
					if (Math.Abs(slab.X2 - slab.X1) > 0.05 && Math.Abs(slab.Y2 - slab.Y1) > 0.05)
					{
						double item = Math.Min(slab.X1, slab.X2);
						double item2 = Math.Max(slab.X1, slab.X2);
						double item3 = Math.Min(slab.Y1, slab.Y2);
						double item4 = Math.Max(slab.Y1, slab.Y2);
						CS_0024_003C_003E8__locals13.hvhP7UnthvC.Add(new List<(double, double)>
						{
							(item, item3),
							(item2, item3),
							(item2, item4),
							(item, item4)
						});
					}
				}
				else
				{
					CS_0024_003C_003E8__locals13.hvhP7UnthvC.Add(slab.Boundary.Select((HtVec p) => (X: p.X, Y: p.Y)).ToList());
				}
			}
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = 0.0;
			double num6 = 0.0;
			int num7 = 0;
			foreach (HtBeam item5 in list2)
			{
				num = Math.Min(num, Math.Min(item5.N1.X, item5.N2.X));
				num2 = Math.Max(num2, Math.Max(item5.N1.X, item5.N2.X));
				num3 = Math.Min(num3, Math.Min(item5.N1.Y, item5.N2.Y));
				num4 = Math.Max(num4, Math.Max(item5.N1.Y, item5.N2.Y));
				num5 += item5.N1.X + item5.N2.X;
				num6 += item5.N1.Y + item5.N2.Y;
				num7 += 2;
			}
			double num8 = ((num7 <= 0) ? (0.5 * (num + num2)) : (num5 / (double)num7));
			double num9 = ((num7 <= 0) ? (0.5 * (num3 + num4)) : (num6 / (double)num7));
			double[] array = new double[3] { 0.25, 0.5, 0.75 };
			double[] array2 = new double[2] { 0.2, 0.45 };
			{
				foreach (HtBeam item6 in list2)
				{
					double x = item6.N1.X;
					double y = item6.N1.Y;
					double x2 = item6.N2.X;
					double y2 = item6.N2.Y;
					double num10 = x2 - x;
					double num11 = y2 - y;
					double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
					if (num12 < 0.1)
					{
						continue;
					}
					double num13 = num10 / num12;
					double num14 = num11 / num12;
					double num15 = 0.0 - num14;
					double num16 = num13;
					double num17 = num14;
					double num18 = 0.0 - num13;
					bool flag2 = false;
					double num19 = 0.0;
					double num20 = 0.0;
					if (CS_0024_003C_003E8__locals13.hvhP7UnthvC.Count > 0)
					{
						int num21 = 0;
						int num22 = 0;
						double[] array3 = array;
						foreach (double num24 in array3)
						{
							double num25 = x + num24 * num10;
							double num26 = y + num24 * num11;
							bool flag3 = false;
							bool flag4 = false;
							double[] array4 = array2;
							foreach (double num28 in array4)
							{
								if (CS_0024_003C_003E8__locals13.fZxP7nVToam(num25 + num28 * num15, num26 + num28 * num16))
								{
									flag3 = true;
								}
								if (CS_0024_003C_003E8__locals13.fZxP7nVToam(num25 + num28 * num17, num26 + num28 * num18))
								{
									flag4 = true;
								}
							}
							if (flag3)
							{
								num21++;
							}
							if (flag4)
							{
								num22++;
							}
						}
						if (num21 < 2 || num22 != 0)
						{
							if (num22 < 2 || num21 != 0)
							{
								if (num21 > 0 && num22 > 0)
								{
									flag2 = false;
								}
							}
							else
							{
								flag2 = true;
								num19 = num15;
								num20 = num16;
							}
						}
						else
						{
							flag2 = true;
							num19 = num17;
							num20 = num18;
						}
					}
					if (!flag2 && CS_0024_003C_003E8__locals13.hvhP7UnthvC.Count == 0)
					{
						int num29 = 0;
						int num30 = 0;
						int num31 = 0;
						int num32 = 0;
						double[] array3 = array;
						foreach (double num33 in array3)
						{
							double double_1 = x + num33 * num10;
							double double_2 = y + num33 * num11;
							bool flag5 = false;
							bool flag6 = false;
							foreach (HtBeam item7 in list2)
							{
								if (item7 != item6 && item7.N1 != null && item7.N2 != null)
								{
									if (!flag5 && EoQCUN4ItQr(double_1, double_2, num15, num16, item7.N1.X, item7.N1.Y, item7.N2.X, item7.N2.Y))
									{
										flag5 = true;
									}
									if (!flag6 && EoQCUN4ItQr(double_1, double_2, num17, num18, item7.N1.X, item7.N1.Y, item7.N2.X, item7.N2.Y))
									{
										flag6 = true;
									}
									if (flag5 & flag6)
									{
										break;
									}
								}
							}
							if (flag5)
							{
								num31++;
							}
							else
							{
								num29++;
							}
							if (flag6)
							{
								num32++;
							}
							else
							{
								num30++;
							}
						}
						if (num30 < 2 || num31 < 1)
						{
							if (num29 < 2 || num32 < 1)
							{
								if (num29 >= 2 && num30 >= 2)
								{
									double num34 = 0.5 * (x + x2);
									double num35 = 0.5 * (y + y2);
									if (!(Math.Abs(num34 - num) > 0.6) || Math.Abs(num34 - num2) <= 0.6 || Math.Abs(num35 - num3) <= 0.6 || Math.Abs(num35 - num4) <= 0.6)
									{
										double num36 = num34 - num8;
										double num37 = num35 - num9;
										if (num36 * num17 + num37 * num18 < num36 * num15 + num37 * num16)
										{
											num19 = num15;
											num20 = num16;
										}
										else
										{
											num19 = num17;
											num20 = num18;
										}
										flag2 = true;
									}
								}
							}
							else
							{
								flag2 = true;
								num19 = num15;
								num20 = num16;
							}
						}
						else
						{
							flag2 = true;
							num19 = num17;
							num20 = num18;
						}
					}
					if (flag2)
					{
						string text = (item6.WindBoundaryGroup = DPJCUcpoL0g(num19, num20));
						list.Add(new xLQybWP1EnXjgBBrdqUx
						{
							Beam = item6,
							Nx = num19,
							Ny = num20,
							Group = text
						});
					}
				}
				return list;
			}
		}
		return list;
	}

	internal static int ajiCU3h7es3(HtFemEngine yju4XAN5B8vaWQyoLta7_0, bool bool_0 = false)
	{
		if (bool_0 || !yju4XAN5B8vaWQyoLta7_0.Beams.Any((HtBeam b) => !string.IsNullOrEmpty(b.WindBoundaryGroup)))
		{
			foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
			{
				beam.WindBoundaryGroup = string.Empty;
			}
			int num = 0;
			List<HtLevel> list = FemGridHelper.wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0);
			if (list.Count <= 0)
			{
				foreach (int oKgP7CHspIZ in (from s in yju4XAN5B8vaWQyoLta7_0.Beams.Select((HtBeam b) => b.Story).Distinct()
					orderby s
					select s).ToList())
				{
					double double_ = (from b in yju4XAN5B8vaWQyoLta7_0.Beams
						where b.Story == oKgP7CHspIZ && b.N1 != null
						select b.N1.Z).DefaultIfEmpty((double)oKgP7CHspIZ * 3.6).Average();
					num += iMLCUTMIlv9(yju4XAN5B8vaWQyoLta7_0, oKgP7CHspIZ, double_).Count;
				}
			}
			else
			{
				foreach (HtLevel item in list)
				{
					List<xLQybWP1EnXjgBBrdqUx> list2 = iMLCUTMIlv9(yju4XAN5B8vaWQyoLta7_0, item.StoryIndex, item.Elevation);
					num += list2.Count;
				}
			}
			return num;
		}
		return Enumerable.Count(yju4XAN5B8vaWQyoLta7_0.Beams, (HtBeam b) => !string.IsNullOrEmpty(b.WindBoundaryGroup));
	}

	internal static void YGPCUZMCPuC(HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, double double_0, string? name = null)
	{
		StoryDiaphragm storyDiaphragm2 = yju4XAN5B8vaWQyoLta7_0.Diaphragms.FirstOrDefault((StoryDiaphragm d) =>
		{
			if (d == null)
			{
				return false;
			}
			return d.Story == int_0 || Math.Abs(d.Z - double_0) < 0.25;
		});
		if (storyDiaphragm2 != null)
		{
			if (storyDiaphragm2.Mode == HtDiaphragmMode.None)
			{
				storyDiaphragm2.Mode = HtDiaphragmMode.Rigid;
			}
			return;
		}
		yju4XAN5B8vaWQyoLta7_0.Diaphragms.Add(new StoryDiaphragm
		{
			Name = ((!string.IsNullOrWhiteSpace(name)) ? name : ("D" + Math.Max(1, int_0).ToString(CultureInfo.InvariantCulture))),
			Story = int_0,
			Z = double_0,
			Mode = HtDiaphragmMode.Rigid,
			AutoCenter = true
		});
	}

	[McpToolAttribute("fem_define_load_case", "Dinh nghia hoac cap nhat truong hop tai trong (Load Case / Pattern) trong mo hinh FEM 3D. Tu dong dong bo Self-Weight va phan loai Nature phuc vu to hop TCVN 2737:2023.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, vi du: 'DEAD', 'SDL', 'WALL', 'LIVE', 'ROOF_LIVE', 'WindX+', 'WindX-', 'WindY+', 'WindY-', 'EQ_X', 'EQ_Y'\" },\n                    \"nature\": { \"type\": \"string\", \"enum\": [\"Dead\", \"SDL\", \"Wall\", \"Live\", \"RoofLive\", \"Wind\", \"Seismic\", \"Other\"], \"description\": \"Ban chat tai trong phuc vu he so vuot tai va to hop TCVN\" },\n                    \"self_weight_multiplier\": { \"type\": \"number\", \"description\": \"He so trong luong ban than (mac dinh 1.0 cho DEAD/SW neu chua co case SW nao khac, nguoc lai 0.0)\" }\n                },\n                \"required\": [\"name\"]\n            }", RequiresTransaction = false)]
	public void iF5CUPStmrq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			string text = jobject_0?.Value<string>("name")?.Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				Fail(mcpToolResult_0, "Thieu tham so 'name' cua truong hop tai.");
				return;
			}
			string rawNature = jobject_0?.Value<string>("nature");
			double? nullable_ = jobject_0?.Value<double?>("self_weight_multiplier");
			iYoCUHRZkF2("MCP: define load case " + text);
			HtRevitLoadCase htRevitLoadCase = lkXCUMOFu8j(htFemEngine, text, rawNature, nullable_, out var bool_);
			paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"{(bool_ ? "Da tao moi" : "Da cap nhat")} truong hop tai '{htRevitLoadCase.Name}' (Nature={htRevitLoadCase.Nature}, SW={htRevitLoadCase.SelfWeightMultiplier:0.##}).",
				["created"] = bool_,
				["name"] = htRevitLoadCase.Name,
				["nature"] = htRevitLoadCase.Nature,
				["self_weight_multiplier"] = htRevitLoadCase.SelfWeightMultiplier,
				["total_load_cases"] = htFemEngine.RevitLoadCases.Count
			};
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_delete_load_case", "Xoa mot hoac nhieu truong hop tai trong khoi mo hinh FEM 3D, dong thoi don sach cac tai khung/dien/nut/tang thuoc case do va cap nhat cac to hop tai.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten truong hop tai can xoa\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach nhieu ten truong hop tai can xoa\" }\n                }\n            }", RequiresTransaction = false)]
	public void YMyCURuvGAI(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			HashSet<string> rlyP7jbUlZZ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string text = jobject_0?.Value<string>("name")?.Trim();
			if (!string.IsNullOrWhiteSpace(text))
			{
				rlyP7jbUlZZ.Add(text);
			}
			if (jobject_0?["names"] is JArray jArray)
			{
				foreach (JToken item in jArray)
				{
					object obj;
					if (item == null)
					{
						obj = null;
					}
					else
					{
						string text2 = item.ToString();
						if (text2 != null)
						{
							obj = text2.Trim();
							if (obj != null)
							{
								goto IL_0366;
							}
						}
						else
						{
							obj = null;
						}
					}
					obj = string.Empty;
					goto IL_0366;
					IL_0366:
					string text3 = (string)obj;
					if (text3.Length > 0)
					{
						rlyP7jbUlZZ.Add(text3);
					}
				}
			}
			if (rlyP7jbUlZZ.Count == 0)
			{
				Fail(mcpToolResult_0, "Can truyen 'name' hoac 'names' cua truong hop tai can xoa.");
				return;
			}
			iYoCUHRZkF2("MCP: delete load cases");
			int num = htFemEngine.RevitLoadCases.RemoveAll((HtRevitLoadCase c) => rlyP7jbUlZZ.Contains(c.Name));
			int num2 = caYCUJ2MXrj(htFemEngine, rlyP7jbUlZZ);
			HashSet<string> qWAP7N1vQld = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (HtRevitLoadCombination revitCombination in htFemEngine.RevitCombinations)
			{
				foreach (string item2 in revitCombination.Components.Keys.Where((string k) => rlyP7jbUlZZ.Contains(k)).ToList())
				{
					revitCombination.Components.Remove(item2);
				}
				if (!revitCombination.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase) && revitCombination.Components.Count == 0)
				{
					qWAP7N1vQld.Add(revitCombination.Name);
				}
			}
			if (qWAP7N1vQld.Count > 0)
			{
				htFemEngine.RevitCombinations.RemoveAll((HtRevitLoadCombination cb) => qWAP7N1vQld.Contains(cb.Name));
				foreach (HtRevitLoadCombination item3 in htFemEngine.RevitCombinations.Where((HtRevitLoadCombination cb) => cb.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)))
				{
					foreach (string item4 in item3.Components.Keys.Where((string k) => qWAP7N1vQld.Contains(k)).ToList())
					{
						item3.Components.Remove(item4);
					}
				}
				htFemEngine.RevitCombinations.RemoveAll((HtRevitLoadCombination cb) => cb.Components.Count == 0);
			}
			paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da xoa {num} truong hop tai va don {num2} ban ghi tai trong lien quan.",
				["deleted_cases_count"] = num,
				["cleaned_assignments"] = num2,
				["remaining_load_cases"] = new JArray(htFemEngine.RevitLoadCases.Select((HtRevitLoadCase c) => c.Name))
			};
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	private static int caYCUJ2MXrj(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HashSet<string> hashSet_0)
	{
		int num = 0;
		foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			num += beam.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => hashSet_0.Contains(fl.LoadCase));
			num += beam.PartialLoads.RemoveAll((HtBeamPartialLoad pl) => hashSet_0.Contains(pl.LoadCase));
			foreach (string item in beam.CaseLineLoads.Keys.Where((string k) => hashSet_0.Contains(k)).ToList())
			{
				beam.CaseLineLoads.Remove(item);
				num++;
			}
			if (hashSet_0.Contains("WALL") || hashSet_0.Contains("TTG"))
			{
				beam.QWall = 0.0;
			}
			if (hashSet_0.Contains("DEAD") || hashSet_0.Contains("Dead"))
			{
				beam.PointLoads.Clear();
			}
		}
		foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			num += column.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => hashSet_0.Contains(fl.LoadCase));
		}
		foreach (HtSlab slab in yju4XAN5B8vaWQyoLta7_0.Slabs)
		{
			foreach (string item2 in slab.CaseLoads.Keys.Where((string k) => hashSet_0.Contains(k)).ToList())
			{
				slab.CaseLoads.Remove(item2);
				slab.CaseLoadDirections.Remove(item2);
				num++;
			}
			if (hashSet_0.Contains("SDL") || hashSet_0.Contains("TTS"))
			{
				slab.QDead = 0.0;
			}
			if (hashSet_0.Contains("LIVE") || hashSet_0.Contains("LL"))
			{
				slab.QLive = 0.0;
			}
		}
		foreach (HtWall wall in yju4XAN5B8vaWQyoLta7_0.Walls)
		{
			foreach (string item3 in wall.CaseLoads.Keys.Where((string k) => hashSet_0.Contains(k)).ToList())
			{
				wall.CaseLoads.Remove(item3);
				wall.CaseLoadDirections.Remove(item3);
				num++;
			}
		}
		foreach (FemLoadArea noneArea in yju4XAN5B8vaWQyoLta7_0.NoneAreas)
		{
			foreach (string item4 in noneArea.CaseLoads.Keys.Where((string k) => hashSet_0.Contains(k)).ToList())
			{
				noneArea.CaseLoads.Remove(item4);
				num++;
			}
		}
		foreach (HtNode node in yju4XAN5B8vaWQyoLta7_0.Nodes)
		{
			num += node.JointLoads.RemoveAll((HtJointLoadAssignment jl) => hashSet_0.Contains(jl.LoadCase));
		}
		return num + yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => hashSet_0.Contains(sl.LoadCase));
	}

	[McpToolAttribute("fem_assign_frame_loads", "Gan tai trong thanh (dam hoac cot) hang loat voi bo loc chinh xac: tai phan bo deu (uniform), hinh thang (trapezoidal), mot phan (partial), hoac tap trung (point) theo bat ky huong Global/Local va Load Case nao.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"target_type\": { \"type\": \"string\", \"enum\": [\"beam\", \"column\"], \"description\": \"Loai phan tu thanh: 'beam' (mac dinh) hoac 'column'\" },\n                    \"ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach ID chinh xac cua dam/cot\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten chinh xac, vi du ['B1', 'B2']\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten tang hoac cao do, hoac ['all']\" },\n                    \"direction_axis\": { \"type\": \"string\", \"enum\": [\"X\", \"Y\"], \"description\": \"Loc dam chay doc phuong 'X' hoac 'Y'\" },\n                    \"perimeter_only\": { \"type\": \"boolean\", \"description\": \"true: chi chon cac dam bien bao ngoai chu vi tang\" },\n                    \"wind_group\": { \"type\": \"string\", \"enum\": [\"X_Minus\", \"X_Plus\", \"Y_Minus\", \"Y_Plus\"], \"description\": \"Loc dam bien theo mat don/hut gio cu the\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Loc theo ten tiet dien hien tai, vi du 'D220x400'\" },\n                    \"all\": { \"type\": \"boolean\", \"description\": \"true: ap dung cho toan bo phan tu cua target_type\" },\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai, vi du 'WALL', 'SDL', 'WindX+', 'LIVE' (tu dong tao neu chua co)\" },\n                    \"nature\": { \"type\": \"string\", \"enum\": [\"Dead\", \"SDL\", \"Wall\", \"Live\", \"RoofLive\", \"Wind\", \"Seismic\", \"Other\"], \"description\": \"Ban chat Load Case neu tao moi\" },\n                    \"load_type\": { \"type\": \"string\", \"enum\": [\"uniform\", \"trapezoidal\", \"partial\", \"point\"], \"description\": \"Dang tai: 'uniform' (mac dinh), 'trapezoidal', 'partial', 'point'\" },\n                    \"coord_sys\": { \"type\": \"string\", \"enum\": [\"gravity_z\", \"global_x\", \"global_y\", \"global_z\", \"local_1\", \"local_2\", \"local_3\", \"projected_z\"], \"description\": \"Phuong tac dung luc, mac dinh 'gravity_z' (-Z)\" },\n                    \"q\": { \"type\": \"number\", \"description\": \"Cuong do tai phan bo (kN/m) cho uniform hoac partial\" },\n                    \"q1\": { \"type\": \"number\", \"description\": \"Cuong do dau doan (kN/m) cho trapezoidal / partial\" },\n                    \"q2\": { \"type\": \"number\", \"description\": \"Cuong do cuoi doan (kN/m) cho trapezoidal / partial\" },\n                    \"p\": { \"type\": \"number\", \"description\": \"Luc tap trung P (kN) cho load_type = 'point'\" },\n                    \"d1\": { \"type\": \"number\", \"description\": \"Vi tri bat dau (m tinh tu N1, hoac ty le 0..1 neu is_relative = true)\" },\n                    \"d2\": { \"type\": \"number\", \"description\": \"Vi tri ket thuc (m tinh tu N1, hoac ty le 0..1 neu is_relative = true)\" },\n                    \"is_relative\": { \"type\": \"boolean\", \"description\": \"true: d1, d2 la ty le chieu dai thanh [0..1]; false (mac dinh): don vi met\" },\n                    \"replace_mode\": { \"type\": \"string\", \"enum\": [\"replace\", \"add\", \"delete\"], \"description\": \"'replace' (mac dinh, ghi de tai cung case), 'add' (cong don), 'delete' (xoa tai cua case nay)\" }\n                },\n                \"required\": [\"load_case\"]\n            }", RequiresTransaction = false)]
	public void J36CUDgHKvp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("target_type");
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "beam";
			goto IL_001b;
			IL_0072:
			object obj2;
			string text = ((string)obj2).Trim().ToLowerInvariant();
			HtFrameLoadKind htFrameLoadKind = TRACUx75TTM(jobject_0?.Value<string>("load_type"));
			HtFrameLoadCoordSys htFrameLoadCoordSys = Ux7CU9Hg2gq(jobject_0?.Value<string>("coord_sys"));
			bool valueOrDefault = jobject_0?.Value<bool?>("is_relative") == true;
			double? num = jobject_0?.Value<double?>("q");
			double num2 = jobject_0?.Value<double?>("q1") ?? num.GetValueOrDefault();
			double num3 = jobject_0?.Value<double?>("q2") ?? ((htFrameLoadKind != HtFrameLoadKind.Trapezoidal) ? (num ?? num2) : num2);
			double num4 = jobject_0?.Value<double?>("p") ?? num ?? num2;
			double valueOrDefault2 = (jobject_0?.Value<double?>("d1")).GetValueOrDefault();
			double? num5 = jobject_0?.Value<double?>("d2");
			if (text != "delete")
			{
				if (htFrameLoadKind == HtFrameLoadKind.Point && !(Math.Abs(num4) >= 1E-12))
				{
					Fail(mcpToolResult_0, "load_type='point' can gia tri luc 'p' (kN) khac 0.");
					return;
				}
				if (htFrameLoadKind != HtFrameLoadKind.Point && Math.Abs(num2) < 1E-12 && Math.Abs(num3) < 1E-12)
				{
					Fail(mcpToolResult_0, "Can truyen gia tri cuong do tai 'q' hoac 'q1'/'q2' (kN/m) khac 0 (hoac dung replace_mode='delete' de xoa).");
					return;
				}
			}
			JArray obj3 = jobject_0?["ids"] as JArray;
			List<int> list = ((obj3 != null) ? obj3.Select((JToken v) => v.Value<int>()).ToList() : null);
			HashSet<int> UFNP7oWWr4h = ((list != null) ? new HashSet<int>(list) : null);
			JArray obj4 = jobject_0?["names"] as JArray;
			List<string> R6wP7kyYxqi = ((obj4 != null) ? (from v in obj4
				select v.ToString().Trim() into s
				where s.Length > 0
				select s).ToList() : null);
			string VvcP7FlPUo2 = jobject_0?.Value<string>("section")?.Trim();
			string VQEP7YiIppc = jobject_0?.Value<string>("direction_axis")?.Trim().ToUpperInvariant();
			bool flag = jobject_0?.Value<bool?>("perimeter_only").GetValueOrDefault() ?? false;
			string zi0P7dmQwAC = jobject_0?.Value<string>("wind_group")?.Trim();
			bool flag2 = jobject_0?.Value<bool?>("all").GetValueOrDefault() ?? false;
			List<HtLevel> list2 = hTcCUm5D6L9(htFemEngine, jobject_0, out var bool_, out var string_);
			if (bool_ && list2 == null)
			{
				Fail(mcpToolResult_0, string_);
				return;
			}
			HashSet<int> wIjP7AIX29H = ((list2 != null) ? new HashSet<int>(list2.Select((HtLevel l) => l.StoryIndex)) : null);
			string REfP7pRUOD0;
			string text2;
			if (((((flag2 || (UFNP7oWWr4h != null && UFNP7oWWr4h.Count > 0) || (R6wP7kyYxqi != null && R6wP7kyYxqi.Count > 0)) | bool_) || !string.IsNullOrEmpty(VvcP7FlPUo2) || !string.IsNullOrEmpty(VQEP7YiIppc)) | flag) || !string.IsNullOrEmpty(zi0P7dmQwAC))
			{
				if (text != "delete")
				{
					lkXCUMOFu8j(htFemEngine, REfP7pRUOD0, jobject_0?.Value<string>("nature"), null, out var _, htFrameLoadCoordSys);
				}
				iYoCUHRZkF2("MCP: assign frame loads " + REfP7pRUOD0);
				int num6 = 0;
				if (text2 == "beam")
				{
					if (flag || !string.IsNullOrEmpty(zi0P7dmQwAC))
					{
						ajiCU3h7es3(htFemEngine);
					}
					IEnumerable<HtBeam> source = htFemEngine.Beams.Where((HtBeam b) => b != null);
					if (UFNP7oWWr4h != null && UFNP7oWWr4h.Count > 0)
					{
						source = source.Where((HtBeam b) => UFNP7oWWr4h.Contains(b.Id));
					}
					if (R6wP7kyYxqi != null && R6wP7kyYxqi.Count > 0)
					{
						source = source.Where((HtBeam b) => R6wP7kyYxqi.Contains(b.Name, StringComparer.OrdinalIgnoreCase));
					}
					if (wIjP7AIX29H != null)
					{
						source = source.Where((HtBeam b) => wIjP7AIX29H.Contains(b.Story));
					}
					if (!string.IsNullOrEmpty(VvcP7FlPUo2))
					{
						source = source.Where((HtBeam b) =>
						{
							HtSectionCatalogItem? sectionItem = b.SectionItem;
							object obj5;
							if (sectionItem != null)
							{
								obj5 = sectionItem.SectionName;
								if (obj5 != null)
								{
									goto IL_001c;
								}
							}
							else
							{
								obj5 = null;
							}
							obj5 = b.SectionName;
							goto IL_001c;
							IL_001c:
							return string.Equals((string?)obj5, VvcP7FlPUo2, StringComparison.OrdinalIgnoreCase);
						});
					}
					if (!string.IsNullOrEmpty(VQEP7YiIppc))
					{
						source = source.Where((HtBeam b) => string.Equals(b.Dir, VQEP7YiIppc, StringComparison.OrdinalIgnoreCase));
					}
					if (flag)
					{
						source = source.Where((HtBeam b) => !string.IsNullOrEmpty(b.WindBoundaryGroup));
					}
					if (!string.IsNullOrEmpty(zi0P7dmQwAC))
					{
						source = source.Where((HtBeam b) => string.Equals(b.WindBoundaryGroup, zi0P7dmQwAC, StringComparison.OrdinalIgnoreCase));
					}
					List<HtBeam> list3 = source.ToList();
					bool flag3 = REfP7pRUOD0.Equals("WALL", StringComparison.OrdinalIgnoreCase) && htFrameLoadCoordSys == HtFrameLoadCoordSys.GravityZ;
					foreach (HtBeam item in list3)
					{
						double num7 = Math.Max(0.1, item.L);
						double dist = valueOrDefault2;
						double dist2 = num5 ?? (valueOrDefault ? 1.0 : num7);
						if (htFrameLoadKind == HtFrameLoadKind.Uniform)
						{
							dist = 0.0;
							dist2 = 1.0;
						}
						if (!(text == "delete"))
						{
							if (text == "replace")
							{
								item.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase));
								item.PartialLoads.RemoveAll((HtBeamPartialLoad pl) => pl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase));
								item.CaseLineLoads.Remove(REfP7pRUOD0);
								if (flag3)
								{
									item.QWall = 0.0;
								}
							}
							item.FrameLoads.Add(new HtFrameLoadAssignment
							{
								LoadCase = REfP7pRUOD0,
								Kind = htFrameLoadKind,
								CoordSys = htFrameLoadCoordSys,
								Q1 = num2,
								Q2 = num3,
								P = num4,
								Dist1 = dist,
								Dist2 = dist2,
								IsRelative = (htFrameLoadKind == HtFrameLoadKind.Uniform || valueOrDefault),
								SourceTag = "MCP"
							});
							if (!flag3 || htFrameLoadKind != HtFrameLoadKind.Uniform)
							{
								if (htFrameLoadKind == HtFrameLoadKind.Uniform && (htFrameLoadCoordSys == HtFrameLoadCoordSys.GravityZ || htFrameLoadCoordSys == HtFrameLoadCoordSys.GlobalX || htFrameLoadCoordSys == HtFrameLoadCoordSys.GlobalY))
								{
									double value = item.FrameLoads.Where((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase) && fl.Kind == HtFrameLoadKind.Uniform).Sum((HtFrameLoadAssignment fl) => fl.Q1);
									item.CaseLineLoads[REfP7pRUOD0] = value;
								}
							}
							else
							{
								double value2 = (item.QWall = item.FrameLoads.Where((HtFrameLoadAssignment fl) => fl.LoadCase.Equals("WALL", StringComparison.OrdinalIgnoreCase) && fl.CoordSys == HtFrameLoadCoordSys.GravityZ && fl.Kind == HtFrameLoadKind.Uniform).Sum((HtFrameLoadAssignment fl) => fl.Q1));
								item.CaseLineLoads["WALL"] = value2;
							}
							num6++;
						}
						else
						{
							item.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase));
							item.PartialLoads.RemoveAll((HtBeamPartialLoad pl) => pl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase));
							item.CaseLineLoads.Remove(REfP7pRUOD0);
							if (flag3)
							{
								item.QWall = 0.0;
							}
							num6++;
						}
					}
				}
				else
				{
					if (!(text2 == "column"))
					{
						Fail(mcpToolResult_0, "target_type phai la 'beam' hoac 'column'.");
						return;
					}
					IEnumerable<HtColumn> source2 = htFemEngine.Columns.Where((HtColumn c) => c != null);
					if (UFNP7oWWr4h != null && UFNP7oWWr4h.Count > 0)
					{
						source2 = source2.Where((HtColumn c) => UFNP7oWWr4h.Contains(c.Id));
					}
					if (R6wP7kyYxqi != null && R6wP7kyYxqi.Count > 0)
					{
						source2 = source2.Where((HtColumn c) => R6wP7kyYxqi.Contains(c.Name, StringComparer.OrdinalIgnoreCase));
					}
					if (wIjP7AIX29H != null)
					{
						source2 = source2.Where((HtColumn c) => wIjP7AIX29H.Contains(c.Story));
					}
					if (!string.IsNullOrEmpty(VvcP7FlPUo2))
					{
						source2 = source2.Where((HtColumn c) =>
						{
							HtSectionCatalogItem? sectionItem = c.SectionItem;
							object obj5;
							if (sectionItem == null)
							{
								obj5 = null;
							}
							else
							{
								obj5 = sectionItem.SectionName;
								if (obj5 != null)
								{
									goto IL_001c;
								}
							}
							obj5 = c.SectionName;
							goto IL_001c;
							IL_001c:
							return string.Equals((string?)obj5, VvcP7FlPUo2, StringComparison.OrdinalIgnoreCase);
						});
					}
					foreach (HtColumn item2 in source2.ToList())
					{
						double num9 = Math.Max(0.1, item2.L);
						double dist3 = valueOrDefault2;
						double dist4 = num5 ?? ((!valueOrDefault) ? num9 : 1.0);
						if (htFrameLoadKind == HtFrameLoadKind.Uniform)
						{
							dist3 = 0.0;
							dist4 = 1.0;
						}
						if (!(text == "delete"))
						{
							if (text == "replace")
							{
								item2.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase));
							}
							item2.FrameLoads.Add(new HtFrameLoadAssignment
							{
								LoadCase = REfP7pRUOD0,
								Kind = htFrameLoadKind,
								CoordSys = htFrameLoadCoordSys,
								Q1 = num2,
								Q2 = num3,
								P = num4,
								Dist1 = dist3,
								Dist2 = dist4,
								IsRelative = (htFrameLoadKind == HtFrameLoadKind.Uniform || valueOrDefault),
								SourceTag = "MCP"
							});
							num6++;
						}
						else
						{
							item2.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(REfP7pRUOD0, StringComparison.OrdinalIgnoreCase));
							num6++;
						}
					}
				}
				paZCUUrBLbT(htFemEngine, bool_0: true, flag || !string.IsNullOrEmpty(zi0P7dmQwAC));
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = ((text == "delete") ? $"Da xoa tai case '{REfP7pRUOD0}' tren {num6} {text2}." : $"Da gan tai {htFrameLoadKind} ({htFrameLoadCoordSys}) vao case '{REfP7pRUOD0}' cho {num6} {text2}."),
					["updated_count"] = num6,
					["target_type"] = text2,
					["load_case"] = REfP7pRUOD0,
					["load_type"] = htFrameLoadKind.ToString(),
					["coord_sys"] = htFrameLoadCoordSys.ToString(),
					["replace_mode"] = text
				};
			}
			else
			{
				Fail(mcpToolResult_0, "Chua chi dinh bo loc phan tu: hay truyen ids, names, levels, direction_axis, perimeter_only, wind_group, section, hoac all = true.");
			}
			return;
			IL_001b:
			text2 = ((string)obj).Trim().ToLowerInvariant();
			REfP7pRUOD0 = jobject_0?.Value<string>("load_case")?.Trim();
			if (!string.IsNullOrWhiteSpace(REfP7pRUOD0))
			{
				if (jobject_0 != null)
				{
					obj2 = jobject_0.Value<string>("replace_mode");
					if (obj2 != null)
					{
						goto IL_0072;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "replace";
				goto IL_0072;
			}
			Fail(mcpToolResult_0, "Thieu tham so 'load_case'.");
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_assign_area_loads", "Gan tai trong phan bo deu tren dien tich (kN/m2) hang loat cho San (slab), Vach cung (wall), hoac Tam ao truyen tai (none_area) voi bat ky Load Case va phuong tac dung nao.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"target_type\": { \"type\": \"string\", \"enum\": [\"slab\", \"wall\", \"none_area\"], \"description\": \"Loai phan tu tam: 'slab' (mac dinh), 'wall', hoac 'none_area'\" },\n                    \"ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach ID chinh xac\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten chinh xac\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten tang hoac cao do, hoac ['all']\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Loc theo ten tiet dien san/vach\" },\n                    \"pier_label\": { \"type\": \"string\", \"description\": \"Loc vach theo ten Pier (khi target_type = 'wall')\" },\n                    \"all\": { \"type\": \"boolean\", \"description\": \"true: tat ca phan tu thuoc target_type\" },\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten Load Case, vi du: 'SDL', 'FINISH', 'PARTITION', 'LIVE', 'ROOF_LIVE', 'WATER', 'WIND_UPLIFT'\" },\n                    \"nature\": { \"type\": \"string\", \"enum\": [\"Dead\", \"SDL\", \"Wall\", \"Live\", \"RoofLive\", \"Wind\", \"Seismic\", \"Other\"], \"description\": \"Ban chat Load Case neu tao moi\" },\n                    \"q\": { \"type\": \"number\", \"description\": \"Cuong do tai dien tich (kN/m2)\" },\n                    \"coord_sys\": { \"type\": \"string\", \"enum\": [\"gravity_z\", \"local_normal\", \"global_x\", \"global_y\", \"global_z\", \"projected_z\"], \"description\": \"Huong tai: 'gravity_z' (mac dinh cho san), 'local_normal' (vuong goc mat vach/mai)\" },\n                    \"distribution_mode\": { \"type\": \"string\", \"enum\": [\"FemShell\", \"Tributary\"], \"description\": \"Tuy chon cap nhat phuong thuc truyen tai san toan mo hinh\" },\n                    \"none_area_distribution\": { \"type\": \"string\", \"enum\": [\"OneWay\", \"TwoWay\"], \"description\": \"Phuong thuc truyen tai cho none_area\" },\n                    \"one_way_direction\": { \"type\": \"array\", \"items\": { \"type\": \"number\" }, \"description\": \"Vector phuong truyen One-Way [dx, dy, dz] cho none_area\" },\n                    \"replace_mode\": { \"type\": \"string\", \"enum\": [\"replace\", \"add\", \"delete\"], \"description\": \"'replace' (mac dinh), 'add', hoac 'delete'\" }\n                },\n                \"required\": [\"load_case\"]\n            }", RequiresTransaction = false)]
	public void b9RCUbOEfpK(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("target_type");
				if (obj != null)
				{
					goto IL_0029;
				}
			}
			else
			{
				obj = null;
			}
			obj = "slab";
			goto IL_0029;
			IL_0061:
			object obj2;
			string text = ((string)obj2).Trim().ToLowerInvariant();
			double valueOrDefault = (jobject_0?.Value<double?>("q")).GetValueOrDefault();
			string text2;
			string text4;
			if (!(text != "delete") || !(Math.Abs(valueOrDefault) < 1E-12))
			{
				HtFrameLoadCoordSys htFrameLoadCoordSys_ = ((text2 == "wall") ? HtFrameLoadCoordSys.Local3 : HtFrameLoadCoordSys.GravityZ);
				HtFrameLoadCoordSys htFrameLoadCoordSys = Ux7CU9Hg2gq(jobject_0?.Value<string>("coord_sys"), htFrameLoadCoordSys_);
				string text3 = jobject_0?.Value<string>("distribution_mode")?.Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					htFemEngine.SlabDistributionMode = (text3.Equals("Tributary", StringComparison.OrdinalIgnoreCase) ? HtSlabDistributionMode.Tributary : HtSlabDistributionMode.FemShell);
				}
				JArray obj3 = jobject_0?["ids"] as JArray;
				List<int> list = ((obj3 == null) ? null : obj3.Select((JToken v) => v.Value<int>()).ToList());
				HashSet<int> rxnPOc8QDVa = ((list == null) ? null : new HashSet<int>(list));
				JArray obj4 = jobject_0?["names"] as JArray;
				List<string> kFXPOTwxo2i = ((obj4 == null) ? null : (from v in obj4
					select v.ToString().Trim() into s
					where s.Length > 0
					select s).ToList());
				string pSrPOZaGVgF = jobject_0?.Value<string>("section")?.Trim();
				string a3SPOPYqhdQ = jobject_0?.Value<string>("pier_label")?.Trim();
				bool flag = jobject_0?.Value<bool?>("all").GetValueOrDefault() ?? false;
				List<HtLevel> list2 = hTcCUm5D6L9(htFemEngine, jobject_0, out var bool_, out var string_);
				if (!bool_ || list2 != null)
				{
					HashSet<int> VxAPO3swjGu = ((list2 == null) ? null : new HashSet<int>(list2.Select((HtLevel l) => l.StoryIndex)));
					if (!((flag || (rxnPOc8QDVa != null && rxnPOc8QDVa.Count > 0) || (kFXPOTwxo2i != null && kFXPOTwxo2i.Count > 0)) | bool_) && string.IsNullOrEmpty(pSrPOZaGVgF) && string.IsNullOrEmpty(a3SPOPYqhdQ))
					{
						Fail(mcpToolResult_0, "Chua chi dinh bo loc phan tu: dung ids, names, levels, section, pier_label, hoac all = true.");
						return;
					}
					if (text != "delete")
					{
						lkXCUMOFu8j(htFemEngine, text4, jobject_0?.Value<string>("nature"), null, out var _, htFrameLoadCoordSys);
					}
					iYoCUHRZkF2("MCP: assign area loads " + text4);
					int num = 0;
					switch (text2)
					{
					case "none_area":
					{
						IEnumerable<FemLoadArea> source3 = htFemEngine.NoneAreas.Where((FemLoadArea na) => na != null);
						if (rxnPOc8QDVa != null && rxnPOc8QDVa.Count > 0)
						{
							source3 = source3.Where((FemLoadArea na) => rxnPOc8QDVa.Contains(na.Id));
						}
						if (kFXPOTwxo2i != null && kFXPOTwxo2i.Count > 0)
						{
							source3 = source3.Where((FemLoadArea na) => kFXPOTwxo2i.Contains(na.Name, StringComparer.OrdinalIgnoreCase));
						}
						if (list2 != null && list2.Count > 0)
						{
							List<double> gWYPOJOZgfU = list2.Select((HtLevel l) => l.Elevation).ToList();
							source3 = source3.Where((FemLoadArea na) => na.Boundary != null && na.Boundary.Count > 0 && gWYPOJOZgfU.Any((double zt) => Math.Abs(na.Boundary.Average((HtVec p) => p.Z) - zt) < 0.35));
						}
						string text5 = jobject_0?.Value<string>("none_area_distribution")?.Trim();
						HtVec? htVec = null;
						if (jobject_0?["one_way_direction"] is JArray { Count: >=2 } jArray)
						{
							double x = jArray[0].Value<double>();
							double y = jArray[1].Value<double>();
							double z = ((jArray.Count >= 3) ? jArray[2].Value<double>() : 0.0);
							HtVec htVec2 = new HtVec(x, y, z);
							if (htVec2.Length > 1E-06)
							{
								htVec = htVec2.Unit();
							}
						}
						foreach (FemLoadArea item in source3.ToList())
						{
							if (!(text == "delete"))
							{
								double value4 = ((text == "add" && item.CaseLoads.TryGetValue(text4, out var value5)) ? (value5 + valueOrDefault) : valueOrDefault);
								item.CaseLoads[text4] = value4;
								if (jobject_0?["coord_sys"] != null)
								{
									item.IsNormalLoad = htFrameLoadCoordSys == HtFrameLoadCoordSys.Local3;
								}
								if (!string.IsNullOrEmpty(text5))
								{
									item.DistributionType = text5;
								}
								if (htVec.HasValue)
								{
									item.OneWayDirection = htVec.Value;
								}
							}
							else
							{
								item.CaseLoads.Remove(text4);
							}
							num++;
						}
						goto IL_04f3;
					}
					default:
						Fail(mcpToolResult_0, "target_type phai la 'slab', 'wall', hoac 'none_area'.");
						break;
					case "wall":
					{
						IEnumerable<HtWall> source2 = htFemEngine.Walls.Where((HtWall w) => w != null);
						if (rxnPOc8QDVa != null && rxnPOc8QDVa.Count > 0)
						{
							source2 = source2.Where((HtWall w) => rxnPOc8QDVa.Contains(w.Id));
						}
						if (kFXPOTwxo2i != null && kFXPOTwxo2i.Count > 0)
						{
							source2 = source2.Where((HtWall w) => kFXPOTwxo2i.Contains(w.Name, StringComparer.OrdinalIgnoreCase));
						}
						if (VxAPO3swjGu != null)
						{
							source2 = source2.Where((HtWall w) => VxAPO3swjGu.Contains(w.Story));
						}
						if (!string.IsNullOrEmpty(pSrPOZaGVgF))
						{
							source2 = source2.Where((HtWall w) =>
							{
								HtSectionCatalogItem? sectionItem = w.SectionItem;
								object obj5;
								if (sectionItem == null)
								{
									obj5 = null;
								}
								else
								{
									obj5 = sectionItem.SectionName;
									if (obj5 != null)
									{
										goto IL_001c;
									}
								}
								obj5 = w.SectionName;
								goto IL_001c;
								IL_001c:
								return string.Equals((string?)obj5, pSrPOZaGVgF, StringComparison.OrdinalIgnoreCase);
							});
						}
						if (!string.IsNullOrEmpty(a3SPOPYqhdQ))
						{
							source2 = source2.Where((HtWall w) => string.Equals(w.PierLabel, a3SPOPYqhdQ, StringComparison.OrdinalIgnoreCase));
						}
						foreach (HtWall item2 in source2.ToList())
						{
							if (!(text == "delete"))
							{
								double value2 = ((text == "add" && item2.CaseLoads.TryGetValue(text4, out var value3)) ? (value3 + valueOrDefault) : valueOrDefault);
								item2.CaseLoads[text4] = value2;
								item2.CaseLoadDirections[text4] = htFrameLoadCoordSys;
							}
							else
							{
								item2.CaseLoads.Remove(text4);
								item2.CaseLoadDirections.Remove(text4);
							}
							num++;
						}
						goto IL_04f3;
					}
					case "slab":
						{
							IEnumerable<HtSlab> source = htFemEngine.Slabs.Where((HtSlab s) => !afXCUigjnXh(s));
							if (rxnPOc8QDVa != null && rxnPOc8QDVa.Count > 0)
							{
								source = source.Where((HtSlab s) => rxnPOc8QDVa.Contains(s.Id));
							}
							if (kFXPOTwxo2i != null && kFXPOTwxo2i.Count > 0)
							{
								source = source.Where((HtSlab s) => kFXPOTwxo2i.Contains(s.Name, StringComparer.OrdinalIgnoreCase));
							}
							if (VxAPO3swjGu != null)
							{
								source = source.Where((HtSlab s) => VxAPO3swjGu.Contains(s.Story));
							}
							if (!string.IsNullOrEmpty(pSrPOZaGVgF))
							{
								source = source.Where((HtSlab s) =>
								{
									HtSectionCatalogItem? sectionItem = s.SectionItem;
									object obj5;
									if (sectionItem == null)
									{
										obj5 = null;
									}
									else
									{
										obj5 = sectionItem.SectionName;
										if (obj5 != null)
										{
											goto IL_001c;
										}
									}
									obj5 = s.SectionName;
									goto IL_001c;
									IL_001c:
									return string.Equals((string?)obj5, pSrPOZaGVgF, StringComparison.OrdinalIgnoreCase);
								});
							}
							foreach (HtSlab item3 in source.ToList())
							{
								if (text == "delete")
								{
									item3.CaseLoads.Remove(text4);
									item3.CaseLoadDirections.Remove(text4);
									if (text4.Equals("SDL", StringComparison.OrdinalIgnoreCase))
									{
										item3.QDead = 0.0;
									}
									if (text4.Equals("LIVE", StringComparison.OrdinalIgnoreCase) || text4.Equals("LL", StringComparison.OrdinalIgnoreCase))
									{
										item3.QLive = 0.0;
									}
									num++;
									continue;
								}
								if (item3.CaseLoads.Count == 0)
								{
									if (item3.QDead > 1E-06)
									{
										item3.CaseLoads["SDL"] = item3.QDead;
									}
									if (!(item3.QLive <= 1E-06))
									{
										item3.CaseLoads["LIVE"] = item3.QLive;
									}
								}
								double num2 = valueOrDefault;
								if (text == "add" && item3.CaseLoads.TryGetValue(text4, out var value))
								{
									num2 = value + valueOrDefault;
								}
								item3.CaseLoads[text4] = num2;
								item3.CaseLoadDirections[text4] = htFrameLoadCoordSys;
								if (htFrameLoadCoordSys == HtFrameLoadCoordSys.GravityZ)
								{
									if (text4.Equals("SDL", StringComparison.OrdinalIgnoreCase))
									{
										item3.QDead = num2;
									}
									else if (text4.Equals("LIVE", StringComparison.OrdinalIgnoreCase) || text4.Equals("LL", StringComparison.OrdinalIgnoreCase))
									{
										item3.QLive = num2;
									}
								}
								num++;
							}
							goto IL_04f3;
						}
						IL_04f3:
						paZCUUrBLbT(htFemEngine);
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data = new JObject
						{
							["message"] = ((text == "delete") ? $"Da xoa tai dien case '{text4}' tren {num} {text2}." : $"Da gan tai dien q = {valueOrDefault:0.###} kN/m2 (case '{text4}', {htFrameLoadCoordSys}) cho {num} {text2} (SlabMode={htFemEngine.SlabDistributionMode})."),
							["updated_count"] = num,
							["target_type"] = text2,
							["load_case"] = text4,
							["q_kpa"] = valueOrDefault,
							["coord_sys"] = htFrameLoadCoordSys.ToString(),
							["slab_distribution_mode"] = htFemEngine.SlabDistributionMode.ToString()
						};
						break;
					}
				}
				else
				{
					Fail(mcpToolResult_0, string_);
				}
			}
			else
			{
				Fail(mcpToolResult_0, "Can truyen gia tri 'q' (kN/m2) khac 0 (hoac dung replace_mode='delete').");
			}
			return;
			IL_0029:
			text2 = ((string)obj).Trim().ToLowerInvariant();
			text4 = jobject_0?.Value<string>("load_case")?.Trim();
			if (!string.IsNullOrWhiteSpace(text4))
			{
				if (jobject_0 != null)
				{
					obj2 = jobject_0.Value<string>("replace_mode");
					if (obj2 != null)
					{
						goto IL_0061;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "replace";
				goto IL_0061;
			}
			Fail(mcpToolResult_0, "Thieu tham so 'load_case'.");
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_assign_joint_loads", "Gan tai trong tap trung tai nut (Fx, Fy, Fz, Mx, My, Mz) luu tru ben vung tren HtNode.JointLoads, chon nut theo giao truc ('A-1' + levels), node_ids, hoac toa do points.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"at\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach giao diem truc, vi du ['A-1', 'B-2'] (ket hop voi levels)\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang ap dung cho giao truc 'at', vi du ['Tang 2', 'Tang 3'] hoac ['all']\" },\n                    \"node_ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach ID nut chinh xac\" },\n                    \"points\": {\n                        \"type\": \"array\",\n                        \"items\": {\n                            \"type\": \"object\",\n                            \"properties\": {\n                                \"x\": { \"type\": \"number\" },\n                                \"y\": { \"type\": \"number\" },\n                                \"z\": { \"type\": \"number\" }\n                            },\n                            \"required\": [\"x\", \"y\", \"z\"]\n                        },\n                        \"description\": \"Danh sach toa do nut 3D (m)\"\n                    },\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten truong hop tai\" },\n                    \"nature\": { \"type\": \"string\", \"enum\": [\"Dead\", \"SDL\", \"Wall\", \"Live\", \"RoofLive\", \"Wind\", \"Seismic\", \"Other\"], \"description\": \"Ban chat Load Case neu tao moi\" },\n                    \"fx\": { \"type\": \"number\", \"description\": \"Luc theo truc X (kN)\" },\n                    \"fy\": { \"type\": \"number\", \"description\": \"Luc theo truc Y (kN)\" },\n                    \"fz\": { \"type\": \"number\", \"description\": \"Luc theo truc Z (kN, am la huong xuong)\" },\n                    \"mx\": { \"type\": \"number\", \"description\": \"Mo men quanh truc X (kNm)\" },\n                    \"my\": { \"type\": \"number\", \"description\": \"Mo men quanh truc Y (kNm)\" },\n                    \"mz\": { \"type\": \"number\", \"description\": \"Mo men quanh truc Z (kNm)\" },\n                    \"replace_mode\": { \"type\": \"string\", \"enum\": [\"replace\", \"add\", \"delete\"], \"description\": \"'replace' (mac dinh), 'add', hoac 'delete'\" }\n                },\n                \"required\": [\"load_case\"]\n            }", RequiresTransaction = false)]
	public void YQ0CUv5GAjC(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals21 = new _003C_003Ec__DisplayClass27_0();
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			CS_0024_003C_003E8__locals21.FBiPOQJOjud = jobject_0?.Value<string>("load_case")?.Trim();
			object obj;
			if (!string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals21.FBiPOQJOjud))
			{
				if (jobject_0 != null)
				{
					obj = jobject_0.Value<string>("replace_mode");
					if (obj != null)
					{
						goto IL_005c;
					}
				}
				else
				{
					obj = null;
				}
				obj = "replace";
				goto IL_005c;
			}
			Fail(mcpToolResult_0, "Thieu tham so 'load_case'.");
			return;
			IL_005c:
			string text = ((string)obj).Trim().ToLowerInvariant();
			double valueOrDefault = (jobject_0?.Value<double?>("fx")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("fy")).GetValueOrDefault();
			double valueOrDefault3 = (jobject_0?.Value<double?>("fz")).GetValueOrDefault();
			double valueOrDefault4 = (jobject_0?.Value<double?>("mx")).GetValueOrDefault();
			double valueOrDefault5 = (jobject_0?.Value<double?>("my")).GetValueOrDefault();
			double valueOrDefault6 = (jobject_0?.Value<double?>("mz")).GetValueOrDefault();
			if (!(text != "delete") || !(Math.Abs(valueOrDefault) < 1E-12) || !(Math.Abs(valueOrDefault2) < 1E-12) || !(Math.Abs(valueOrDefault3) < 1E-12) || !(Math.Abs(valueOrDefault4) < 1E-12) || !(Math.Abs(valueOrDefault5) < 1E-12) || !(Math.Abs(valueOrDefault6) < 1E-12))
			{
				CS_0024_003C_003E8__locals21.C9sPOwFlULq = new List<HtNode>();
				CS_0024_003C_003E8__locals21.yIIPOh00OGd = new HashSet<int>();
				if (jobject_0?["node_ids"] is JArray jArray)
				{
					foreach (JToken item in jArray)
					{
						int A6gPO0giZ16 = item.Value<int>();
						HtNode htNode = htFemEngine.Nodes.FirstOrDefault((HtNode n) => n.Id == A6gPO0giZ16);
						if (htNode != null)
						{
							CS_0024_003C_003E8__locals21.r6QPOvxdTbW(htNode);
							continue;
						}
						Fail(mcpToolResult_0, $"Khong tim thay nut co Id = {A6gPO0giZ16}.");
						return;
					}
				}
				if (jobject_0?["at"] is JArray { Count: >0 } jArray2)
				{
					List<HtLevel> list = hTcCUm5D6L9(htFemEngine, jobject_0, out var bool_, out var string_);
					if (bool_ && list == null)
					{
						Fail(mcpToolResult_0, string_);
						return;
					}
					if (list == null || list.Count == 0)
					{
						list = (from l in FemGridHelper.wZVNSLFFZ1x(htFemEngine)
							where l.StoryIndex >= 1
							select l).ToList();
						if (list.Count == 0)
						{
							list = FemGridHelper.wZVNSLFFZ1x(htFemEngine);
						}
					}
					foreach (JToken item2 in jArray2)
					{
						object obj2;
						if (item2 == null)
						{
							obj2 = null;
						}
						else
						{
							string text2 = item2.ToString();
							if (text2 != null)
							{
								obj2 = text2.Trim();
								if (obj2 != null)
								{
									goto IL_0547;
								}
							}
							else
							{
								obj2 = null;
							}
						}
						obj2 = string.Empty;
						goto IL_0547;
						IL_0547:
						string reference = (string)obj2;
						if (!FemGridHelper.ep6NSVkt6l9(htFemEngine, reference, out var double_, out var double_2, out var string_2))
						{
							Fail(mcpToolResult_0, string_2);
							return;
						}
						foreach (HtLevel item3 in list)
						{
							HtNode nd = FemModelEditHelper.WE1NyTKSbyC(htFemEngine, double_, double_2, item3.StoryIndex) ?? FemModelEditHelper.R24NyZQWngx(htFemEngine, double_, double_2, item3.Elevation, item3.StoryIndex);
							CS_0024_003C_003E8__locals21.r6QPOvxdTbW(nd);
						}
					}
				}
				if (jobject_0?["points"] is JArray { Count: >0 } jArray3)
				{
					foreach (JToken item4 in jArray3)
					{
						if (item4 is JObject jObject)
						{
							double valueOrDefault7 = jObject.Value<double?>("x").GetValueOrDefault();
							double valueOrDefault8 = jObject.Value<double?>("y").GetValueOrDefault();
							double valueOrDefault9 = jObject.Value<double?>("z").GetValueOrDefault();
							HtNode nd2 = FemModelEditHelper.R24NyZQWngx(htFemEngine, valueOrDefault7, valueOrDefault8, valueOrDefault9);
							CS_0024_003C_003E8__locals21.r6QPOvxdTbW(nd2);
						}
					}
				}
				if (CS_0024_003C_003E8__locals21.C9sPOwFlULq.Count == 0)
				{
					Fail(mcpToolResult_0, "Chua chon nut nao: hay truyen 'node_ids', 'at' (kem 'levels'), hoac 'points'.");
					return;
				}
				if (text != "delete")
				{
					lkXCUMOFu8j(htFemEngine, CS_0024_003C_003E8__locals21.FBiPOQJOjud, jobject_0?.Value<string>("nature"), null, out var _);
				}
				iYoCUHRZkF2("MCP: assign joint loads " + CS_0024_003C_003E8__locals21.FBiPOQJOjud);
				foreach (HtNode item5 in CS_0024_003C_003E8__locals21.C9sPOwFlULq)
				{
					if (!(text == "delete"))
					{
						if (text == "replace")
						{
							item5.JointLoads.RemoveAll((HtJointLoadAssignment jl) => jl.LoadCase.Equals(CS_0024_003C_003E8__locals21.FBiPOQJOjud, StringComparison.OrdinalIgnoreCase));
						}
						item5.JointLoads.Add(new HtJointLoadAssignment
						{
							LoadCase = CS_0024_003C_003E8__locals21.FBiPOQJOjud,
							Fx = valueOrDefault,
							Fy = valueOrDefault2,
							Fz = valueOrDefault3,
							Mx = valueOrDefault4,
							My = valueOrDefault5,
							Mz = valueOrDefault6,
							SourceTag = "MCP"
						});
					}
					else
					{
						item5.JointLoads.RemoveAll((HtJointLoadAssignment jl) => jl.LoadCase.Equals(CS_0024_003C_003E8__locals21.FBiPOQJOjud, StringComparison.OrdinalIgnoreCase));
					}
				}
				paZCUUrBLbT(htFemEngine);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = ((text == "delete") ? $"Da xoa tai nut case '{CS_0024_003C_003E8__locals21.FBiPOQJOjud}' tren {CS_0024_003C_003E8__locals21.C9sPOwFlULq.Count} nut." : $"Da gan tai nut (Fx={valueOrDefault:0.##}, Fy={valueOrDefault2:0.##}, Fz={valueOrDefault3:0.##}, Mx={valueOrDefault4:0.##}, My={valueOrDefault5:0.##}, Mz={valueOrDefault6:0.##}) vao case '{CS_0024_003C_003E8__locals21.FBiPOQJOjud}' cho {CS_0024_003C_003E8__locals21.C9sPOwFlULq.Count} nut."),
					["updated_nodes"] = CS_0024_003C_003E8__locals21.C9sPOwFlULq.Count,
					["node_ids"] = new JArray(CS_0024_003C_003E8__locals21.C9sPOwFlULq.Select((HtNode n) => n.Id)),
					["load_case"] = CS_0024_003C_003E8__locals21.FBiPOQJOjud
				};
			}
			else
			{
				Fail(mcpToolResult_0, "Can truyen it nhat mot thanh phan luc/momen (fx, fy, fz, mx, my, mz) khac 0.");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	internal static (WindPressureZone, WindTerrainCategory, double, string) bSuCUBKv9u2(string? string_0, string? string_1, string? string_2, double? nullable_0, string? string_3)
	{
		string v6qPOfwtWYm = (string_3 ?? "B").Trim().ToUpperInvariant();
		if (v6qPOfwtWYm == "D")
		{
			v6qPOfwtWYm = "C";
		}
		WindTerrainCategory item = WindTerrainCalculator.Terrains.FirstOrDefault((WindTerrainCategory t) => t.TerrainName.Equals(v6qPOfwtWYm, StringComparison.OrdinalIgnoreCase)) ?? WindTerrainCalculator.Terrains[1];
		double num = 44.0;
		string item2 = "Vung II (W0 = 0.95 kPa)";
		WindPressureZone eRSxH9NPZ4RrclHMwmk10 = WindTerrainCalculator.WindZones[1];
		if (string.IsNullOrWhiteSpace(string_1))
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				string W9JPO1FAd5i = string_0.Trim().ToUpperInvariant().Replace("VUNG", "")
					.Trim();
				if (!(W9JPO1FAd5i == "1"))
				{
					if (!(W9JPO1FAd5i == "2"))
					{
						if (!(W9JPO1FAd5i == "3"))
						{
							if (!(W9JPO1FAd5i == "4"))
							{
								if (W9JPO1FAd5i == "5")
								{
									W9JPO1FAd5i = "V";
								}
							}
							else
							{
								W9JPO1FAd5i = "IV";
							}
						}
						else
						{
							W9JPO1FAd5i = "III";
						}
					}
					else
					{
						W9JPO1FAd5i = "II";
					}
				}
				else
				{
					W9JPO1FAd5i = "I";
				}
				WindPressureZone eRSxH9NPZ4RrclHMwmk11 = WindTerrainCalculator.WindZones.FirstOrDefault((WindPressureZone z) => z.ZoneName.Equals(W9JPO1FAd5i, StringComparison.OrdinalIgnoreCase));
				if (eRSxH9NPZ4RrclHMwmk11 != null)
				{
					eRSxH9NPZ4RrclHMwmk10 = eRSxH9NPZ4RrclHMwmk11;
					if (W9JPO1FAd5i == "I")
					{
						num = 36.0;
					}
					else if (W9JPO1FAd5i == "II")
					{
						num = 44.0;
					}
					else if (W9JPO1FAd5i == "III")
					{
						num = 50.0;
					}
					else
					{
						num = ((!(W9JPO1FAd5i == "IV")) ? 61.0 : 55.0);
					}
					item2 = $"Vung {eRSxH9NPZ4RrclHMwmk10.ZoneName} (W0={eRSxH9NPZ4RrclHMwmk10.W0:0.00} kPa, V3s50={num:0} m/s)";
				}
			}
		}
		else
		{
			string KQOPOyD0Dyp = zdTCULwIyyH(string_1);
			WindProvince windProvince = WindZoneDatabase.Provinces.FirstOrDefault((WindProvince p) => GaZCUCJLt2a(zdTCULwIyyH(p.Name), KQOPOyD0Dyp) || GaZCUCJLt2a(KQOPOyD0Dyp, zdTCULwIyyH(p.Name)));
			if (windProvince != null && windProvince.Locations.Count > 0)
			{
				WindLocationInfo WjvPOWVM2rT = null;
				if (!string.IsNullOrWhiteSpace(string_2))
				{
					string R97PO5mx4IV = zdTCULwIyyH(string_2);
					WjvPOWVM2rT = windProvince.Locations.FirstOrDefault((WindLocationInfo l) => GaZCUCJLt2a(zdTCULwIyyH(l.Name), R97PO5mx4IV));
				}
				if (WjvPOWVM2rT == null)
				{
					WjvPOWVM2rT = windProvince.Locations[0];
				}
				double num2 = (double)WjvPOWVM2rT.Wo / 100.0;
				eRSxH9NPZ4RrclHMwmk10 = WindTerrainCalculator.WindZones.FirstOrDefault((WindPressureZone z) => z.ZoneName.Equals(WjvPOWVM2rT.Zone, StringComparison.OrdinalIgnoreCase)) ?? new WindPressureZone
				{
					ZoneName = WjvPOWVM2rT.Zone,
					W0 = num2,
					W3s10 = 0.852 * num2
				};
				num = WjvPOWVM2rT.V3s50;
				item2 = $"{windProvince.Name} - Vung {eRSxH9NPZ4RrclHMwmk10.ZoneName} (W0={eRSxH9NPZ4RrclHMwmk10.W0:0.00} kPa, V3s50={num:0} m/s)";
			}
		}
		if (nullable_0.HasValue && nullable_0.Value > 0.0)
		{
			double num3 = ((nullable_0.Value <= 10.0) ? nullable_0.Value : (nullable_0.Value / 100.0));
			eRSxH9NPZ4RrclHMwmk10 = new WindPressureZone
			{
				ZoneName = eRSxH9NPZ4RrclHMwmk10.ZoneName,
				W0 = num3,
				W3s10 = 0.852 * num3,
				V0 = Math.Sqrt(num3 * 1600.0)
			};
			num = Math.Round(Math.Sqrt(num3 * 1000.0 / 0.000613 / 1000.0 * 1.0));
			if (!(num >= 25.0) || num > 80.0)
			{
				num = Math.Sqrt(num3 / 0.00049);
			}
			item2 = $"Custom W0={num3:0.000} kPa";
		}
		return (eRSxH9NPZ4RrclHMwmk10, item, num, item2);
	}

	private static bool vVnCUG0MHN3(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string? caseName)
	{
		if (string.IsNullOrWhiteSpace(caseName))
		{
			return false;
		}
		HtRevitLoadCase htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals(caseName, StringComparison.OrdinalIgnoreCase));
		if (htRevitLoadCase == null || !string.Equals(htRevitLoadCase.Nature, "Wind", StringComparison.OrdinalIgnoreCase))
		{
			string text = caseName.Trim().ToUpperInvariant().Replace(" ", "")
				.Replace("_", "");
			if (text.StartsWith("WIND") || text.StartsWith("GIO") || text == "WX" || text == "WY" || text.StartsWith("WX+") || text.StartsWith("WX-") || text.StartsWith("WY+"))
			{
				return true;
			}
			return text.StartsWith("WY-");
		}
		return true;
	}

	internal static void t41CUhj0f2o(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
		{
			beam.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => string.Equals(fl.SourceTag, "AutoWindPerimeter", StringComparison.OrdinalIgnoreCase) || vVnCUG0MHN3(yju4XAN5B8vaWQyoLta7_0, fl.LoadCase));
			foreach (string item in beam.CaseLineLoads.Keys.Where((string k) => vVnCUG0MHN3(yju4XAN5B8vaWQyoLta7_0, k)).ToList())
			{
				beam.CaseLineLoads.Remove(item);
			}
		}
		foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
		{
			column.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => string.Equals(fl.SourceTag, "AutoWindPerimeter", StringComparison.OrdinalIgnoreCase) || vVnCUG0MHN3(yju4XAN5B8vaWQyoLta7_0, fl.LoadCase));
		}
		yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => string.Equals(sl.SourceTag, "AutoWindDiaphragm", StringComparison.OrdinalIgnoreCase) || vVnCUG0MHN3(yju4XAN5B8vaWQyoLta7_0, sl.LoadCase));
		if (yju4XAN5B8vaWQyoLta7_0.StoryMasses != null)
		{
			foreach (HtStoryMass storyMass in yju4XAN5B8vaWQyoLta7_0.StoryMasses)
			{
				storyMass.Fx = 0.0;
				storyMass.Fy = 0.0;
			}
		}
		if (yju4XAN5B8vaWQyoLta7_0.FemModel?.Loads != null)
		{
			yju4XAN5B8vaWQyoLta7_0.FemModel.Loads.RemoveAll((FemFrameLoad ld) => ld.lNJNSK8uVjR && vVnCUG0MHN3(yju4XAN5B8vaWQyoLta7_0, ld.Case));
		}
	}

	[McpToolAttribute("fem_assign_wind_tcvn", "Tinh toan va gan tai trong gio TCVN 2737:2023 tu dong trong 1 lenh theo 1 trong 2 phuong an: 'perimeter_beams' (gan tai phan bo don/hut gio len dam bien 4 phuong WindX+, WindX-, WindY+, WindY-) hoac 'diaphragm_center' (gan luc Fx, Fy va mo men xoan lech tam ngau nhien Mz = +-e*F vao tam cung tang).", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"assign_mode\": { \"type\": \"string\", \"enum\": [\"perimeter_beams\", \"diaphragm_center\"], \"description\": \"Phuong an gan gio: 'perimeter_beams' (vao dam bien) hoac 'diaphragm_center' (vao tam cung tang CM/CR)\" },\n                    \"wind_region\": { \"type\": \"string\", \"enum\": [\"I\", \"II\", \"III\", \"IV\", \"V\"], \"description\": \"Vung gio QCVN 02:2022 / TCVN 2737:2023 (mac dinh 'II' neu khong truyen province/w0_kpa)\" },\n                    \"province\": { \"type\": \"string\", \"description\": \"Ten Tinh/Thanh pho tra tu dong W0 va V3s,50 theo QCVN 02:2022, vi du 'Ha Noi', 'Ho Chi Minh', 'Da Nang'\" },\n                    \"district\": { \"type\": \"string\", \"description\": \"Ten Quan/Huyen chi tiet (tuy chon)\" },\n                    \"w0_kpa\": { \"type\": \"number\", \"description\": \"Ap luc gio co so W0 ghi de (kN/m2, vi du 0.95)\" },\n                    \"terrain\": { \"type\": \"string\", \"enum\": [\"A\", \"B\", \"C\", \"D\"], \"description\": \"Dang dia hinh don gio, mac dinh 'B'\" },\n                    \"base_elevation_m\": { \"type\": \"number\", \"description\": \"Cao do mat dat tu nhien moc 0.00 tinh gio (m), mac dinh 0.0; cac tang <= moc nay khong nhan gio\" },\n                    \"parapet_height_m\": { \"type\": \"number\", \"description\": \"Chieu cao tuong chan mai / lan can mai cong them cho tang dinh (m), mac dinh 0.0\" },\n                    \"eccentricity_ratio\": { \"type\": \"number\", \"description\": \"Ty le lech tam ngau nhien e/b theo TCVN 2737:2023 Dieu 10.2.9 khi gan 'diaphragm_center' (mac dinh 0.10)\" },\n                    \"use_table_f4_ce\": { \"type\": \"boolean\", \"description\": \"true (mac dinh): tra ceD va ceE theo Bang F.4 (h/d); false: dung co dinh ceD=+0.8, ceE=-0.5\" },\n                    \"gf_mode\": { \"type\": \"string\", \"enum\": [\"auto_modal\", \"rigid_085\", \"custom\"], \"description\": \"Cach tinh he so giat Gf: 'auto_modal' (tu giai Modal lay T1X, T1Y), 'rigid_085' (co dinh 0.85), hoac 'custom'\" },\n                    \"gf_value\": { \"type\": \"number\", \"description\": \"Gia tri Gf tuy bien khi gf_mode = 'custom'\" },\n                    \"reduction_factor_x\": { \"type\": \"number\", \"description\": \"He so giam tai gio phuong X (nha xay chen), mac dinh 1.0\" },\n                    \"reduction_factor_y\": { \"type\": \"number\", \"description\": \"He so giam tai gio phuong Y (nha xay chen), mac dinh 1.0\" },\n                    \"auto_create_diaphragm\": { \"type\": \"boolean\", \"description\": \"true (mac dinh): tu dong khai bao tam cung Rigid Diaphragm cho cac tang khi gan 'diaphragm_center'\" },\n                    \"split_eccentric_cases\": { \"type\": \"boolean\", \"description\": \"true: tach thanh 8 case gio lech tam +-Mz (WindX+e1/e2...); false (mac dinh): 4 case WindX+, WindX-, WindY+, WindY-\" }\n                },\n                \"required\": [\"assign_mode\"]\n            }", RequiresTransaction = false)]
	public void ND6CUwJfBmg(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("assign_mode");
				if (obj != null)
				{
					goto IL_001a;
				}
			}
			obj = string.Empty;
			goto IL_001a;
			IL_0b3e:
			object obj2;
			string text = ((string)obj2).Trim().ToLowerInvariant();
			double? num = jobject_0?.Value<double?>("gf_value");
			double num2 = Math.Max(0.05, jobject_0?.Value<double?>("reduction_factor_x") ?? 1.0);
			double num3 = Math.Max(0.05, jobject_0?.Value<double?>("reduction_factor_y") ?? 1.0);
			bool flag = jobject_0?.Value<bool?>("auto_create_diaphragm") ?? true;
			bool valueOrDefault = jobject_0?.Value<bool?>("split_eccentric_cases") == true;
			var (eRSxH9NPZ4RrclHMwmk10, windTerrainCategory, num4, text2) = bSuCUBKv9u2(jobject_0?.Value<string>("wind_region"), jobject_0?.Value<string>("province"), jobject_0?.Value<string>("district"), jobject_0?.Value<double?>("w0_kpa"), jobject_0?.Value<string>("terrain"));
			List<HtStoryMass> list = (htFemEngine.StoryMasses = ModalAnalysisCalculator.vy7NuWTQ0GL(htFemEngine));
			double rDlPOY1uqG1;
			List<HtStoryMass> list3 = (from sm in list
				where sm.Elevation > rDlPOY1uqG1 + 0.1
				orderby sm.Elevation
				select sm).ToList();
			if (list3.Count == 0)
			{
				Fail(mcpToolResult_0, $"Khong co tang nao cao hon base_elevation_m = {rDlPOY1uqG1:0.##}m de nhan tai gio.");
				return;
			}
			double num5 = 0.0;
			double num6 = 0.0;
			if (text == "auto_modal")
			{
				ModalAnalysisResult modalAnalysisResult = (htFemEngine.ModalResult = ModalAnalysisCalculator.WStNu8M1nbE(list, htFemEngine));
				num5 = modalAnalysisResult.T1X;
				num6 = modalAnalysisResult.T1Y;
			}
			List<WindStoryItem> list4 = new List<WindStoryItem>();
			foreach (HtStoryMass item in list3)
			{
				list4.Add(new WindStoryItem
				{
					StoryName = item.StoryName,
					Elevation = Math.Max(0.1, item.Elevation - rDlPOY1uqG1),
					StoryHeight = item.StoryHeight,
					Bx = Math.Max(0.5, item.Bx),
					By = Math.Max(0.5, item.By),
					CenterX = item.Xcm,
					CenterY = item.Ycm,
					IsIncluded = true
				});
			}
			bool bool_ = text == "rigid_085" || (!(num5 > 1.0) && num6 <= 1.0);
			double double_;
			(WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) value = new WindLoadCalculator().qsfNPCuZURj(eRSxH9NPZ4RrclHMwmk10, windTerrainCategory, list4, bool_0: false, bool_, num5, num6, 1.0, 1.0, (!(text == "rigid_085")) ? num4 : 0.0, 0.02, double_);
			htFemEngine.WindResult = value;
			double num7 = 0.852 * eRSxH9NPZ4RrclHMwmk10.W0;
			double num8;
			if (text == "custom" && num.HasValue && !(num.Value <= 0.0))
			{
				num8 = num.Value;
			}
			else
			{
				num8 = ((text == "rigid_085") ? 0.85 : value.Item1.Gf);
			}
			double num9;
			if (text == "custom" && num.HasValue && !(num.Value <= 0.0))
			{
				num9 = num.Value;
			}
			else
			{
				num9 = ((text == "rigid_085") ? 0.85 : value.Item2.Gf);
			}
			bool flag2;
			double num10 = ((!flag2) ? 0.8 : Math.Abs(value.Item5.CeD));
			double value2 = (flag2 ? (0.0 - Math.Abs(value.Item5.CeE)) : (-0.5));
			double num11 = (flag2 ? Math.Abs(value.Item6.CeD) : 0.8);
			double value3 = (flag2 ? (0.0 - Math.Abs(value.Item6.CeE)) : (-0.5));
			double value4 = num10 + Math.Abs(value2);
			double value5 = num11 + Math.Abs(value3);
			string text3;
			iYoCUHRZkF2("MCP: assign TCVN wind (" + text3 + ")");
			t41CUhj0f2o(htFemEngine);
			List<string> list5 = new List<string>();
			double num12;
			if (!((text3 == "diaphragm_center") & valueOrDefault) || num12 <= 1E-06)
			{
				list5.AddRange(new string[4] { "WindX+", "WindX-", "WindY+", "WindY-" });
				htFemEngine.RevitLoadCases.RemoveAll((HtRevitLoadCase c) => c.Name.StartsWith("WindX+e", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("WindX-e", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("WindY+e", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("WindY-e", StringComparison.OrdinalIgnoreCase));
			}
			else
			{
				list5.AddRange(new string[8] { "WindX+e1", "WindX+e2", "WindX-e1", "WindX-e2", "WindY+e1", "WindY+e2", "WindY-e1", "WindY-e2" });
				htFemEngine.RevitLoadCases.RemoveAll((HtRevitLoadCase c) => c.Name.Equals("WindX+", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("WindX-", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("WindY+", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("WindY-", StringComparison.OrdinalIgnoreCase));
			}
			htFemEngine.RevitLoadCases.RemoveAll((HtRevitLoadCase c) => c.Name.Equals("WINDX", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("WINDY", StringComparison.OrdinalIgnoreCase));
			foreach (string item2 in list5)
			{
				lkXCUMOFu8j(htFemEngine, item2, "Wind", 0.0, out var _);
			}
			JArray jArray = new JArray();
			List<string> list6 = new List<string>();
			int num13 = 0;
			double num14 = 0.0;
			double num15 = 0.0;
			string text4;
			object obj3;
			HtStoryMass Oq4POpReuDh;
			double tributaryH;
			double ze;
			double ze2;
			double kze;
			double kze2;
			double num17;
			double num18;
			double num19;
			double num20;
			double num21;
			double num22;
			double value6;
			double value7;
			double num24;
			double num25;
			int num23;
			for (int num16 = 0; num16 < list3.Count; text4 = (string)obj3, jArray.Add(new JObject
			{
				["story"] = Oq4POpReuDh.StoryIndex,
				["level_name"] = text4,
				["z_m"] = Math.Round(Oq4POpReuDh.Elevation, 3),
				["h_trib_m"] = Math.Round(tributaryH, 3),
				["bx_m"] = Math.Round(Oq4POpReuDh.Bx, 2),
				["by_m"] = Math.Round(Oq4POpReuDh.By, 2),
				["ze_m"] = Math.Round(ze, 2),
				["ze_y_m"] = Math.Round(ze2, 2),
				["k_ze"] = Math.Round(kze, 4),
				["k_ze_y"] = Math.Round(kze2, 4),
				["gf"] = Math.Round(num8, 4),
				["gf_y"] = Math.Round(num9, 4),
				["ce_d"] = Math.Round(num10, 3),
				["ce_e"] = Math.Round(value2, 3),
				["ce_d_y"] = Math.Round(num11, 3),
				["ce_e_y"] = Math.Round(value3, 3),
				["wk_windward_kpa"] = Math.Round(num17, 4),
				["wk_leeward_kpa"] = Math.Round(num18, 4),
				["wk_windward_y_kpa"] = Math.Round(num19, 4),
				["wk_leeward_y_kpa"] = Math.Round(num20, 4),
				["fk_x_kn"] = Math.Round(num21, 2),
				["fk_y_kn"] = Math.Round(num22, 2),
				["ftt_x_kn"] = Math.Round(value6, 2),
				["ftt_y_kn"] = Math.Round(value7, 2),
				["mz_x_knm"] = num24,
				["mz_y_knm"] = num25,
				["assigned_count"] = num23
			}), num16++)
			{
				Oq4POpReuDh = list3[num16];
				WindStoryLoadResult windStoryLoadResult2 = value.Item1.FloorResults[num16];
				WindStoryLoadResult windStoryLoadResult3 = value.Item2.FloorResults[num16];
				tributaryH = windStoryLoadResult2.TributaryH;
				ze = windStoryLoadResult2.Ze;
				ze2 = windStoryLoadResult3.Ze;
				kze = windStoryLoadResult2.Kze;
				kze2 = windStoryLoadResult3.Kze;
				num17 = num7 * kze * num10 * num8 * num2;
				num18 = num7 * kze * Math.Abs(value2) * num8 * num2;
				num19 = num7 * kze2 * num11 * num9 * num3;
				num20 = num7 * kze2 * Math.Abs(value3) * num9 * num3;
				num21 = (num17 + num18) * tributaryH * Math.Max(0.5, Oq4POpReuDh.By);
				num22 = (num19 + num20) * tributaryH * Math.Max(0.5, Oq4POpReuDh.Bx);
				value6 = 2.1 * num21;
				value7 = 2.1 * num22;
				Oq4POpReuDh.Kze = Math.Round(kze, 4);
				Oq4POpReuDh.FkX = Math.Round(num21, 2);
				Oq4POpReuDh.FttX = Math.Round(value6, 2);
				Oq4POpReuDh.FkY = Math.Round(num22, 2);
				Oq4POpReuDh.FttY = Math.Round(value7, 2);
				num14 += num21;
				num15 += num22;
				num23 = 0;
				num24 = 0.0;
				num25 = 0.0;
				if (text3 == "perimeter_beams")
				{
					Oq4POpReuDh.Fx = 0.0;
					Oq4POpReuDh.Fy = 0.0;
					List<xLQybWP1EnXjgBBrdqUx> list7 = iMLCUTMIlv9(htFemEngine, Oq4POpReuDh.StoryIndex, Oq4POpReuDh.Elevation);
					if (list7.Count == 0)
					{
						list6.Add($"Tang '{Oq4POpReuDh.StoryName}' (Z={Oq4POpReuDh.Elevation:0.##}m) khong tim thay dam bien nao; hay kiem tra dam hoac dung assign_mode='diaphragm_center'.");
					}
					foreach (xLQybWP1EnXjgBBrdqUx item3 in list7)
					{
						HtBeam beam = item3.Beam;
						double nx = item3.Nx;
						double ny = item3.Ny;
						if (!(Math.Abs(nx) <= 0.05))
						{
							double num26 = Math.Abs(nx);
							double value8 = ((nx >= 0.0) ? num18 : num17) * tributaryH * num26;
							double value9 = 0.0 - ((nx <= 0.0) ? num18 : num17) * tributaryH * num26;
							RgDCUQYnwEl(beam, "WindX+", HtFrameLoadCoordSys.GlobalX, Math.Round(value8, 4));
							RgDCUQYnwEl(beam, "WindX-", HtFrameLoadCoordSys.GlobalX, Math.Round(value9, 4));
							num23 += 2;
						}
						if (Math.Abs(ny) > 0.05)
						{
							double num27 = Math.Abs(ny);
							double value10 = ((ny >= 0.0) ? num20 : num19) * tributaryH * num27;
							double value11 = 0.0 - ((ny <= 0.0) ? num20 : num19) * tributaryH * num27;
							RgDCUQYnwEl(beam, "WindY+", HtFrameLoadCoordSys.GlobalY, Math.Round(value10, 4));
							RgDCUQYnwEl(beam, "WindY-", HtFrameLoadCoordSys.GlobalY, Math.Round(value11, 4));
							num23 += 2;
						}
					}
				}
				else
				{
					Oq4POpReuDh.Fx = Oq4POpReuDh.FkX;
					Oq4POpReuDh.Fy = Oq4POpReuDh.FkY;
					if (flag)
					{
						YGPCUZMCPuC(htFemEngine, Oq4POpReuDh.StoryIndex, Oq4POpReuDh.Elevation);
					}
					double num28 = num12 * Math.Max(0.5, Oq4POpReuDh.By);
					double num29 = num12 * Math.Max(0.5, Oq4POpReuDh.Bx);
					num24 = Math.Round(num21 * num28, 2);
					num25 = Math.Round(num22 * num29, 2);
					if (!valueOrDefault || !(num12 > 1E-06))
					{
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindX+", num21, 0.0, num24, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindX-", 0.0 - num21, 0.0, 0.0 - num24, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindY+", 0.0, num22, 0.0 - num25, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindY-", 0.0, 0.0 - num22, num25, num12);
						num23 = 4;
					}
					else
					{
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindX+e1", num21, 0.0, num24, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindX+e2", num21, 0.0, 0.0 - num24, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindX-e1", 0.0 - num21, 0.0, 0.0 - num24, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindX-e2", 0.0 - num21, 0.0, num24, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindY+e1", 0.0, num22, 0.0 - num25, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindY+e2", 0.0, num22, num25, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindY-e1", 0.0, 0.0 - num22, num25, num12);
						F2YCU61Z1So(htFemEngine, Oq4POpReuDh, "WindY-e2", 0.0, 0.0 - num22, 0.0 - num25, num12);
						num23 = 8;
					}
				}
				num13 += num23;
				HtLevel? htLevel = htFemEngine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == Oq4POpReuDh.StoryIndex);
				if (htLevel != null)
				{
					obj3 = htLevel.Name;
					if (obj3 != null)
					{
						continue;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = Oq4POpReuDh.StoryName;
			}
			paZCUUrBLbT(htFemEngine, bool_0: true, text3 == "perimeter_beams");
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Da tinh va gan tai gio TCVN 2737:2023 ({text3}) cho {list3.Count} tang ({text2}, Dia hinh {windTerrainCategory.TerrainName}): Tong Fk_X = {num14:F1} kN, Fk_Y = {num15:F1} kN (He so vuot tai gamma_f = 2.1 se nhan trong to hop ULS).",
				["assign_mode"] = text3,
				["location"] = text2,
				["w0_kpa"] = eRSxH9NPZ4RrclHMwmk10.W0,
				["w3s10_kpa"] = Math.Round(num7, 4),
				["terrain"] = windTerrainCategory.TerrainName,
				["t1_x_sec"] = Math.Round(num5, 4),
				["t1_y_sec"] = Math.Round(num6, 4),
				["gf_x"] = Math.Round(num8, 4),
				["gf_y"] = Math.Round(num9, 4),
				["c_total_x"] = Math.Round(value4, 3),
				["c_total_y"] = Math.Round(value5, 3),
				["eccentricity_ratio"] = ((!(text3 == "diaphragm_center")) ? 0.0 : num12),
				["wind_load_cases"] = new JArray(list5),
				["total_fk_x_kn"] = Math.Round(num14, 2),
				["total_fk_y_kn"] = Math.Round(num15, 2),
				["total_ftt_x_kn"] = Math.Round(num14 * 2.1, 2),
				["total_ftt_y_kn"] = Math.Round(num15 * 2.1, 2),
				["total_assigned_items"] = num13,
				["stories"] = jArray,
				["warnings"] = new JArray(list6)
			};
			return;
			IL_001a:
			text3 = ((string)obj).Trim().ToLowerInvariant();
			if (!(text3 != "perimeter_beams") || !(text3 != "diaphragm_center"))
			{
				if (htFemEngine.Levels.Count == 0 || (htFemEngine.Columns.Count == 0 && htFemEngine.Walls.Count == 0 && htFemEngine.Beams.Count == 0))
				{
					Fail(mcpToolResult_0, "Mo hinh chua co ket cau hoac tang de tinh gio. Hay dung khung truoc bang fem_build_model hoac fem_define_grids_and_levels.");
					return;
				}
				rDlPOY1uqG1 = (jobject_0?.Value<double?>("base_elevation_m")).GetValueOrDefault();
				double_ = Math.Max(0.0, (jobject_0?.Value<double?>("parapet_height_m")).GetValueOrDefault());
				num12 = Math.Max(0.0, jobject_0?.Value<double?>("eccentricity_ratio") ?? 0.1);
				flag2 = jobject_0?.Value<bool?>("use_table_f4_ce") ?? true;
				if (jobject_0 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = jobject_0.Value<string>("gf_mode");
					if (obj2 != null)
					{
						goto IL_0b3e;
					}
				}
				obj2 = "auto_modal";
				goto IL_0b3e;
			}
			Fail(mcpToolResult_0, "Tham so 'assign_mode' phai la 'perimeter_beams' hoac 'diaphragm_center'.");
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	private static void RgDCUQYnwEl(HtBeam htBeam_0, string string_0, HtFrameLoadCoordSys htFrameLoadCoordSys_0, double double_0)
	{
		if (Math.Abs(double_0) >= 1E-06)
		{
			htBeam_0.FrameLoads.Add(new HtFrameLoadAssignment
			{
				LoadCase = string_0,
				Kind = HtFrameLoadKind.Uniform,
				CoordSys = htFrameLoadCoordSys_0,
				Q1 = double_0,
				Q2 = double_0,
				Dist1 = 0.0,
				Dist2 = 1.0,
				IsRelative = true,
				SourceTag = "AutoWindPerimeter"
			});
			htBeam_0.CaseLineLoads[string_0] = double_0;
		}
	}

	private static void F2YCU61Z1So(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtStoryMass htStoryMass_0, string string_0, double double_0, double double_1, double double_2, double double_3)
	{
		yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads.Add(new StoryDiaphragmLoad
		{
			Story = htStoryMass_0.StoryIndex,
			Z = htStoryMass_0.Elevation,
			LoadCase = string_0,
			Fx = Math.Round(double_0, 3),
			Fy = Math.Round(double_1, 3),
			Mz = Math.Round(double_2, 3),
			X = htStoryMass_0.Xcm,
			Y = htStoryMass_0.Ycm,
			UseAutoCenter = true,
			EccentricityRatio = double_3,
			SourceTag = "AutoWindDiaphragm"
		});
	}

	[McpToolAttribute("fem_assign_story_diaphragm_loads", "Gan bang luc ngang va mo men xoan theo tang (Fx, Fy, Mz) kieu ETABS User Loads on Diaphragms vao engine.StoryDiaphragmLoads.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"loads\": {\n                        \"type\": \"array\",\n                        \"items\": {\n                            \"type\": \"object\",\n                            \"properties\": {\n                                \"level\": { \"type\": \"string\", \"description\": \"Ten tang hoac cao do, vi du 'Tang 2' hoac '3.6'\" },\n                                \"load_case\": { \"type\": \"string\", \"description\": \"Ten Load Case, vi du 'WindX+', 'EQ_X'\" },\n                                \"fx\": { \"type\": \"number\", \"description\": \"Luc ngang phuong X (kN)\" },\n                                \"fy\": { \"type\": \"number\", \"description\": \"Luc ngang phuong Y (kN)\" },\n                                \"mz\": { \"type\": \"number\", \"description\": \"Mo men xoan quanh truc Z (kNm); neu bo trong va eccentricity_ratio > 0 se tu tinh\" },\n                                \"x\": { \"type\": \"number\", \"description\": \"Toa do X diem dat luc (m); bo trong = tam tu dong cua tang\" },\n                                \"y\": { \"type\": \"number\", \"description\": \"Toa do Y diem dat luc (m); bo trong = tam tu dong cua tang\" },\n                                \"eccentricity_ratio\": { \"type\": \"number\", \"description\": \"Ty le lech tam ngau nhien e/B (vi du 0.10 cho gio, 0.05 cho dong dat)\" }\n                            },\n                            \"required\": [\"level\", \"load_case\"]\n                        },\n                        \"description\": \"Danh sach cac dong tai trong tang\"\n                    },\n                    \"nature\": { \"type\": \"string\", \"enum\": [\"Wind\", \"Seismic\", \"Other\"], \"description\": \"Ban chat Load Case neu tao moi\" },\n                    \"auto_create_diaphragm\": { \"type\": \"boolean\", \"description\": \"true (mac dinh): tu dong tao Rigid Diaphragm tai cac tang duoc gan\" },\n                    \"replace_mode\": { \"type\": \"string\", \"enum\": [\"replace\", \"add\", \"delete\"], \"description\": \"'replace' (mac dinh), 'add', hoac 'delete'\" }\n                },\n                \"required\": [\"loads\"]\n            }", RequiresTransaction = false)]
	public void ikJCUrnjpdx(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			if (!(jobject_0?["loads"] is JArray { Count: not 0 } jArray))
			{
				Fail(mcpToolResult_0, "Can truyen mang 'loads' chua it nhat 1 dong tai trong tang.");
				return;
			}
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("replace_mode");
				if (obj != null)
				{
					goto IL_053e;
				}
			}
			obj = "replace";
			goto IL_053e;
			IL_053e:
			string text = ((string)obj).Trim().ToLowerInvariant();
			bool flag = jobject_0?.Value<bool?>("auto_create_diaphragm") ?? true;
			string rawNature = jobject_0?.Value<string>("nature");
			if (htFemEngine.StoryMasses == null || htFemEngine.StoryMasses.Count == 0)
			{
				htFemEngine.StoryMasses = ModalAnalysisCalculator.vy7NuWTQ0GL(htFemEngine);
			}
			iYoCUHRZkF2("MCP: assign story diaphragm loads");
			int num = 0;
			foreach (JToken item in jArray)
			{
				if (!(item is JObject jObject))
				{
					continue;
				}
				string text2 = jObject.Value<string>("level")?.Trim();
				string mVNPqsFpS9Z = jObject.Value<string>("load_case")?.Trim();
				if (string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(mVNPqsFpS9Z))
				{
					Fail(mcpToolResult_0, "Moi phan tu trong 'loads' phai co 'level' va 'load_case'.");
					return;
				}
				HtLevel JJLPqnoUYrl = FemGridHelper.YncNSCI2Lrq(htFemEngine, text2);
				if (JJLPqnoUYrl != null)
				{
					if (!(text == "delete"))
					{
						lkXCUMOFu8j(htFemEngine, mVNPqsFpS9Z, rawNature, 0.0, out var _);
						if (text == "replace")
						{
							htFemEngine.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => sl.Story == JJLPqnoUYrl.StoryIndex && sl.LoadCase.Equals(mVNPqsFpS9Z, StringComparison.OrdinalIgnoreCase));
						}
						double valueOrDefault = jObject.Value<double?>("fx").GetValueOrDefault();
						double valueOrDefault2 = jObject.Value<double?>("fy").GetValueOrDefault();
						double valueOrDefault3 = jObject.Value<double?>("eccentricity_ratio").GetValueOrDefault();
						double? num2 = jObject.Value<double?>("mz");
						double? num3 = jObject.Value<double?>("x");
						double? num4 = jObject.Value<double?>("y");
						HtStoryMass htStoryMass = htFemEngine.StoryMasses?.FirstOrDefault((HtStoryMass s) => s.StoryIndex == JJLPqnoUYrl.StoryIndex);
						double num5 = ((htStoryMass == null || htStoryMass.Bx <= 0.5) ? 10.0 : htStoryMass.Bx);
						double num6 = ((htStoryMass != null && !(htStoryMass.By <= 0.5)) ? htStoryMass.By : 10.0);
						double mz = num2 ?? ((Math.Abs(valueOrDefault3) <= 1E-06) ? 0.0 : (valueOrDefault * valueOrDefault3 * num6 - valueOrDefault2 * valueOrDefault3 * num5));
						bool useAutoCenter = !num3.HasValue || !num4.HasValue;
						if (flag)
						{
							YGPCUZMCPuC(htFemEngine, JJLPqnoUYrl.StoryIndex, JJLPqnoUYrl.Elevation);
						}
						htFemEngine.StoryDiaphragmLoads.Add(new StoryDiaphragmLoad
						{
							Story = JJLPqnoUYrl.StoryIndex,
							Z = JJLPqnoUYrl.Elevation,
							LoadCase = mVNPqsFpS9Z,
							Fx = valueOrDefault,
							Fy = valueOrDefault2,
							Mz = mz,
							X = (num3 ?? htStoryMass?.Xcm ?? 0.0),
							Y = (num4 ?? htStoryMass?.Ycm ?? 0.0),
							UseAutoCenter = useAutoCenter,
							EccentricityRatio = valueOrDefault3,
							SourceTag = "MCP"
						});
						num++;
					}
					else
					{
						htFemEngine.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => sl.Story == JJLPqnoUYrl.StoryIndex && sl.LoadCase.Equals(mVNPqsFpS9Z, StringComparison.OrdinalIgnoreCase));
						num++;
					}
					continue;
				}
				Fail(mcpToolResult_0, "Khong tim thay tang '" + text2 + "'. " + FemGridHelper.QobNSiJ8nWk(htFemEngine));
				return;
			}
			paZCUUrBLbT(htFemEngine);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = ((text == "delete") ? $"Da xoa {num} muc tai trong tam tang." : $"Da gan {num} muc tai trong tam tang (StoryDiaphragmLoads)."),
				["applied_count"] = num,
				["total_story_loads"] = htFemEngine.StoryDiaphragmLoads.Count
			};
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_assign_seismic_tcvn", "Tinh toan va gan tai trong dong dat theo TCVN 9386 (Phuong phap tinh luc ngang tuong duong ELF hoac Pho phan ung Modal RSA) vao hai truong hop tai EQ_X va EQ_Y kem mo men xoan ngau nhien e_a = 0.05*L.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"ag_r\": { \"type\": \"number\", \"description\": \"Gia toc nen tham chieu dinh a_gR tren nen loai A (don vi g, vi du 0.08 cho Ha Noi, 0.07 cho TP.HCM)\" },\n                    \"province\": { \"type\": \"string\", \"description\": \"Ten Tinh/Thanh pho de tra tu dong a_gR va loai pho (1 hoac 2) theo QCVN 02:2022 / TCVN 9386\" },\n                    \"district\": { \"type\": \"string\", \"description\": \"Ten Quan/Huyen chi tiet (tuy chon)\" },\n                    \"soil_type\": { \"type\": \"string\", \"enum\": [\"A\", \"B\", \"C\", \"D\", \"E\"], \"description\": \"Loai nen dat theo Bang 3.1 TCVN 9386, mac dinh 'C'\" },\n                    \"spectrum_type\": { \"type\": \"integer\", \"description\": \"Loai pho phan ung (1 hoac 2), mac dinh tu dong theo tinh hoac 1\" },\n                    \"q_behavior\": { \"type\": \"number\", \"description\": \"He so ung xu ket cau q, mac dinh 3.0\" },\n                    \"importance_gamma_i\": { \"type\": \"number\", \"description\": \"He so tam quan trong gamma_I (0.8, 1.0, 1.2, 1.4), mac dinh 1.0\" },\n                    \"damping_percent\": { \"type\": \"number\", \"description\": \"Do can nhot (%), mac dinh 5.0\" },\n                    \"eccentricity_ratio\": { \"type\": \"number\", \"description\": \"Ty le lech tam ngau nhien e_ai / L_i theo TCVN 9386, mac dinh 0.05\" },\n                    \"base_elevation_m\": { \"type\": \"number\", \"description\": \"Cao do nganh mong / mat dat (m), mac dinh 0.0\" },\n                    \"method\": { \"type\": \"string\", \"enum\": [\"ELF\", \"ModalRSA\"], \"description\": \"Phuong phap tinh: 'ELF' (tinh luc ngang tuong duong, mac dinh) hoac 'ModalRSA' (to hop SRSS cac mode)\" },\n                    \"auto_create_diaphragm\": { \"type\": \"boolean\", \"description\": \"true (mac dinh): tu dong tao Rigid Diaphragm tai cac tang\" }\n                }\n            }", RequiresTransaction = false)]
	public void ck6CUXnc6HX(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			if (htFemEngine.Levels.Count == 0 || (htFemEngine.Columns.Count == 0 && htFemEngine.Walls.Count == 0))
			{
				Fail(mcpToolResult_0, "Mo hinh chua co tang hoac cot/vach de tinh khoi luong va do cung khang chan.");
				return;
			}
			string text = jobject_0?.Value<string>("province")?.Trim();
			string text2 = jobject_0?.Value<string>("district")?.Trim();
			double? num = jobject_0?.Value<double?>("ag_r");
			double num2 = num ?? 0.08;
			int num3 = (jobject_0?.Value<int?>("spectrum_type")).GetValueOrDefault();
			string text3 = $"a_gR = {num2:0.0000}g";
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (num3 != 1 && num3 != 2)
				{
					num3 = SeismicReferenceData.rQaxlplQ79f(text);
				}
				string hcoPqlQlbZO = zdTCULwIyyH(text);
				SeismicProvince seismicProvince2 = SeismicReferenceData.Provinces.FirstOrDefault((SeismicProvince p) => GaZCUCJLt2a(zdTCULwIyyH(p.Name), hcoPqlQlbZO) || GaZCUCJLt2a(hcoPqlQlbZO, zdTCULwIyyH(p.Name)));
				if (seismicProvince2 != null && seismicProvince2.Locations.Count > 0)
				{
					SeismicLocation seismicLocation2 = null;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string jffPq9tM1rT = zdTCULwIyyH(text2);
						seismicLocation2 = seismicProvince2.Locations.FirstOrDefault((SeismicLocation l) => GaZCUCJLt2a(zdTCULwIyyH(l.Name), jffPq9tM1rT));
					}
					if (seismicLocation2 == null)
					{
						seismicLocation2 = seismicProvince2.Locations[0];
					}
					if (!num.HasValue)
					{
						num2 = seismicLocation2.AgR;
					}
					text3 = $"{seismicProvince2.Name} ({seismicLocation2.Name}, a_gR={num2:0.0000}g, Pho loai {num3})";
				}
			}
			if (num3 != 1 && num3 != 2)
			{
				num3 = 1;
			}
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("soil_type");
				if (obj != null)
				{
					goto IL_011b;
				}
			}
			else
			{
				obj = null;
			}
			obj = "C";
			goto IL_011b;
			IL_011b:
			string Q41PqC0rUS5 = ((string)obj).Trim().ToUpperInvariant();
			SeismicGroundType[] array = SeismicReferenceData.b0Ixlde6Opi(num3);
			SeismicGroundType seismicGroundType = array.FirstOrDefault((SeismicGroundType g) => g.Name.Equals(Q41PqC0rUS5, StringComparison.OrdinalIgnoreCase)) ?? array[2];
			double num4 = Math.Max(1.5, jobject_0?.Value<double?>("q_behavior") ?? 3.0);
			double gammaI = Math.Max(0.5, jobject_0?.Value<double?>("importance_gamma_i") ?? 1.0);
			double dampingPercent = Math.Max(0.5, jobject_0?.Value<double?>("damping_percent") ?? 5.0);
			double num5 = Math.Max(0.0, jobject_0?.Value<double?>("eccentricity_ratio") ?? 0.05);
			double edcPqi3bIIL = (jobject_0?.Value<double?>("base_elevation_m")).GetValueOrDefault();
			object obj2;
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("method");
				if (obj2 != null)
				{
					goto IL_0247;
				}
			}
			obj2 = "ELF";
			goto IL_0247;
			IL_0247:
			string text4 = ((string)obj2).Trim();
			bool flag = jobject_0?.Value<bool?>("auto_create_diaphragm") ?? true;
			List<HtStoryMass> list = (htFemEngine.StoryMasses = ModalAnalysisCalculator.vy7NuWTQ0GL(htFemEngine, 1.0, 0.3));
			ModalAnalysisResult modalAnalysisResult = (htFemEngine.ModalResult = ModalAnalysisCalculator.WStNu8M1nbE(list, htFemEngine));
			List<HtStoryMass> list3 = (from m in list
				where m.Elevation > edcPqi3bIIL + 0.1
				orderby m.Elevation
				select m).ToList();
			if (list3.Count != 0)
			{
				double double_ = list3[list3.Count - 1].Elevation - edcPqi3bIIL;
				double num6 = ((htFemEngine.Walls.Count <= 0) ? 0.075 : 0.05);
				double num7 = ((modalAnalysisResult.T1X <= 0.02) ? SeismicLoadCalculator.rNHxMloRhBQ(num6, double_) : modalAnalysisResult.T1X);
				double num8 = ((modalAnalysisResult.T1Y <= 0.02) ? SeismicLoadCalculator.rNHxMloRhBQ(num6, double_) : modalAnalysisResult.T1Y);
				SeismicDesignParameters seismicDesignParameters = new SeismicDesignParameters
				{
					AgR = num2,
					GammaI = gammaI,
					SpectrumType = num3,
					Ground = seismicGroundType,
					Q = num4,
					Beta = 0.2,
					DampingPercent = dampingPercent,
					Ct = num6,
					UseModalPeriod = true,
					T1X = num7,
					T1Y = num8,
					TorsionEccRatio = num5
				};
				List<SeismicStoryItem> list_ = list3.Select((HtStoryMass sm) => new SeismicStoryItem
				{
					StoryName = sm.StoryName,
					Elevation = Math.Max(0.1, sm.Elevation - edcPqi3bIIL),
					StoryHeight = sm.StoryHeight,
					Mass = Math.Max(0.1, sm.TotalMass),
					Lx = Math.Max(0.5, sm.Bx),
					Ly = Math.Max(0.5, sm.By),
					CenterX = sm.Xcm,
					CenterY = sm.Ycm,
					IsIncluded = true
				}).ToList();
				SeismicLoadCalculator seismicLoadCalculator2 = new SeismicLoadCalculator();
				EquivalentLateralForceResult equivalentLateralForceResult2 = seismicLoadCalculator2.ms4xMx0RTqh(seismicDesignParameters, list_, "X", num7);
				EquivalentLateralForceResult equivalentLateralForceResult3 = seismicLoadCalculator2.ms4xMx0RTqh(seismicDesignParameters, list_, "Y", num8);
				List<SrssStoryResult> list4 = equivalentLateralForceResult2.Stories;
				List<SrssStoryResult> list5 = equivalentLateralForceResult3.Stories;
				double value = equivalentLateralForceResult2.Fb;
				double value2 = equivalentLateralForceResult3.Fb;
				if (text4.Equals("ModalRSA", StringComparison.OrdinalIgnoreCase) && modalAnalysisResult.Modes != null && modalAnalysisResult.Modes.Count > 0)
				{
					ModalResponseSpectrumResult modalResponseSpectrumResult = seismicLoadCalculator2.hllxMmQmBvx(seismicDesignParameters, list_, modalAnalysisResult.Modes);
					if (modalResponseSpectrumResult.SrssStoriesX.Count == list3.Count && modalResponseSpectrumResult.SrssStoriesY.Count == list3.Count)
					{
						list4 = modalResponseSpectrumResult.SrssStoriesX.OrderBy((SrssStoryResult s) => s.Z).ToList();
						list5 = modalResponseSpectrumResult.SrssStoriesY.OrderBy((SrssStoryResult s) => s.Z).ToList();
						value = list4.Sum((SrssStoryResult s) => s.Fi);
						value2 = list5.Sum((SrssStoryResult s) => s.Fi);
					}
				}
				iYoCUHRZkF2("MCP: assign TCVN 9386 seismic");
				lkXCUMOFu8j(htFemEngine, "EQ_X", "Seismic", 0.0, out var bool_);
				lkXCUMOFu8j(htFemEngine, "EQ_Y", "Seismic", 0.0, out bool_);
				htFemEngine.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => string.Equals(sl.SourceTag, "AutoSeismic", StringComparison.OrdinalIgnoreCase) || sl.LoadCase.Equals("EQ_X", StringComparison.OrdinalIgnoreCase) || sl.LoadCase.Equals("EQ_Y", StringComparison.OrdinalIgnoreCase));
				JArray jArray = new JArray();
				for (int num9 = 0; num9 < list3.Count; num9++)
				{
					HtStoryMass htStoryMass = list3[num9];
					SrssStoryResult srssStoryResult = list4[num9];
					SrssStoryResult srssStoryResult2 = list5[num9];
					double value3 = srssStoryResult.Fi * num5 * Math.Max(0.5, htStoryMass.By);
					double num10 = srssStoryResult2.Fi * num5 * Math.Max(0.5, htStoryMass.Bx);
					if (flag)
					{
						YGPCUZMCPuC(htFemEngine, htStoryMass.StoryIndex, htStoryMass.Elevation);
					}
					htFemEngine.StoryDiaphragmLoads.Add(new StoryDiaphragmLoad
					{
						Story = htStoryMass.StoryIndex,
						Z = htStoryMass.Elevation,
						LoadCase = "EQ_X",
						Fx = Math.Round(srssStoryResult.Fi, 3),
						Fy = 0.0,
						Mz = Math.Round(value3, 3),
						X = htStoryMass.Xcm,
						Y = htStoryMass.Ycm,
						UseAutoCenter = true,
						EccentricityRatio = num5,
						SourceTag = "AutoSeismic"
					});
					htFemEngine.StoryDiaphragmLoads.Add(new StoryDiaphragmLoad
					{
						Story = htStoryMass.StoryIndex,
						Z = htStoryMass.Elevation,
						LoadCase = "EQ_Y",
						Fx = 0.0,
						Fy = Math.Round(srssStoryResult2.Fi, 3),
						Mz = Math.Round(0.0 - num10, 3),
						X = htStoryMass.Xcm,
						Y = htStoryMass.Ycm,
						UseAutoCenter = true,
						EccentricityRatio = num5,
						SourceTag = "AutoSeismic"
					});
					jArray.Add(new JObject
					{
						["story"] = htStoryMass.StoryIndex,
						["story_name"] = htStoryMass.StoryName,
						["z_m"] = Math.Round(htStoryMass.Elevation, 3),
						["mass_ton"] = Math.Round(htStoryMass.TotalMass, 2),
						["fi_x_kn"] = Math.Round(srssStoryResult.Fi, 2),
						["mz_x_knm"] = Math.Round(value3, 2),
						["fi_y_kn"] = Math.Round(srssStoryResult2.Fi, 2),
						["mz_y_knm"] = Math.Round(0.0 - num10, 2)
					});
				}
				paZCUUrBLbT(htFemEngine);
				double ag = seismicDesignParameters.Ag;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da tinh va gan tai dong dat TCVN 9386 ({text4}, {text3}, Nen {seismicGroundType.Name}, q={num4:0.##}): T1x={num7:F3}s, T1y={num8:F3}s, Fb_x={value:F1} kN, Fb_y={value2:F1} kN vao EQ_X va EQ_Y.",
					["method"] = text4,
					["location"] = text3,
					["ag_r_g"] = num2,
					["ag_design_g"] = Math.Round(ag, 4),
					["soil_type"] = seismicGroundType.Name,
					["spectrum_type"] = num3,
					["q_behavior"] = num4,
					["t1_x_sec"] = Math.Round(num7, 4),
					["t1_y_sec"] = Math.Round(num8, 4),
					["sd_x_g"] = Math.Round(equivalentLateralForceResult2.SdT1_g, 4),
					["sd_y_g"] = Math.Round(equivalentLateralForceResult3.SdT1_g, 4),
					["total_mass_ton"] = Math.Round(equivalentLateralForceResult2.TotalMass, 2),
					["fb_x_kn"] = Math.Round(value, 2),
					["fb_y_kn"] = Math.Round(value2, 2),
					["load_cases"] = new JArray("EQ_X", "EQ_Y"),
					["stories"] = jArray
				};
			}
			else
			{
				Fail(mcpToolResult_0, $"Khong co tang nao cao hon base_elevation_m = {edcPqi3bIIL:0.##}m.");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_get_assigned_loads", "Doc toan bo tai trong dang gan tren mo hinh FEM 3D (Dam, Cot, San, Vach, NoneArea, Nut, va Tam cung tang) kem thong ke theo tung Load Case.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Loc theo ten Load Case cu the (bo trong = tat ca)\" },\n                    \"target_type\": { \"type\": \"string\", \"enum\": [\"all\", \"beam\", \"column\", \"slab\", \"wall\", \"none_area\", \"joint\", \"story_diaphragm\"], \"description\": \"Loc theo nhom doi tuong, mac dinh 'all'\" },\n                    \"level\": { \"type\": \"string\", \"description\": \"Loc theo tang cu the (tuy chon)\" },\n                    \"limit\": { \"type\": \"integer\", \"description\": \"So ban ghi chi tiet toi da moi nhom, mac dinh 150\" }\n                }\n            }", RequiresTransaction = false)]
	public void XEACU0KoMgP(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			string ytyPqxJboTY = jobject_0?.Value<string>("load_case")?.Trim();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("target_type");
				if (obj != null)
				{
					goto IL_002d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "all";
			goto IL_002d;
			IL_002d:
			string text = ((string)obj).Trim().ToLowerInvariant();
			int num = Math.Max(10, Math.Min(1000, jobject_0?.Value<int?>("limit") ?? 150));
			int? Oi1PqmypX0V = null;
			string text2 = jobject_0?.Value<string>("level")?.Trim();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				HtLevel htLevel = FemGridHelper.YncNSCI2Lrq(htFemEngine, text2);
				if (htLevel == null)
				{
					Fail(mcpToolResult_0, "Khong tim thay tang '" + text2 + "'. " + FemGridHelper.QobNSiJ8nWk(htFemEngine));
					return;
				}
				Oi1PqmypX0V = htLevel.StoryIndex;
			}
			JArray jArray = new JArray();
			int num2 = 0;
			if (text == "all" || text == "beam")
			{
				foreach (HtBeam beam in htFemEngine.Beams)
				{
					if (beam == null || !ymNCUSudIPs(beam.Story))
					{
						continue;
					}
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (HtFrameLoadAssignment frameLoad in beam.FrameLoads)
					{
						hashSet.Add(frameLoad.LoadCase);
						if (MaJCUyx0uUp(frameLoad.LoadCase))
						{
							num2++;
							if (jArray.Count < num)
							{
								jArray.Add(new JObject
								{
									["beam_id"] = beam.Id,
									["beam_name"] = beam.Name,
									["story"] = beam.Story,
									["wind_group"] = beam.WindBoundaryGroup,
									["load_case"] = frameLoad.LoadCase,
									["kind"] = frameLoad.Kind.ToString(),
									["coord_sys"] = frameLoad.CoordSys.ToString(),
									["q1"] = Math.Round(frameLoad.Q1, 4),
									["q2"] = Math.Round(frameLoad.Q2, 4),
									["p"] = Math.Round(frameLoad.P, 4),
									["d1"] = Math.Round(frameLoad.Dist1, 3),
									["d2"] = Math.Round(frameLoad.Dist2, 3),
									["is_relative"] = frameLoad.IsRelative,
									["source_tag"] = frameLoad.SourceTag
								});
							}
						}
					}
					foreach (HtBeamPartialLoad partialLoad in beam.PartialLoads)
					{
						if (!hashSet.Contains(partialLoad.LoadCase) && MaJCUyx0uUp(partialLoad.LoadCase))
						{
							num2++;
							if (jArray.Count < num)
							{
								jArray.Add(new JObject
								{
									["beam_id"] = beam.Id,
									["beam_name"] = beam.Name,
									["story"] = beam.Story,
									["load_case"] = partialLoad.LoadCase,
									["kind"] = "Partial",
									["coord_sys"] = "GravityZ",
									["q1"] = Math.Round(partialLoad.Q, 4),
									["d1"] = Math.Round(partialLoad.StartOffset, 3),
									["d2"] = Math.Round(partialLoad.StartOffset + partialLoad.Length, 3),
									["is_relative"] = false
								});
							}
						}
					}
					foreach (KeyValuePair<string, double> caseLineLoad in beam.CaseLineLoads)
					{
						if (!hashSet.Contains(caseLineLoad.Key) && MaJCUyx0uUp(caseLineLoad.Key))
						{
							num2++;
							if (jArray.Count < num)
							{
								jArray.Add(new JObject
								{
									["beam_id"] = beam.Id,
									["beam_name"] = beam.Name,
									["story"] = beam.Story,
									["load_case"] = caseLineLoad.Key,
									["kind"] = "Uniform",
									["q1"] = Math.Round(caseLineLoad.Value, 4)
								});
							}
						}
					}
					if (beam.QWall > 0.001 && !hashSet.Contains("WALL") && !beam.CaseLineLoads.ContainsKey("WALL") && MaJCUyx0uUp("WALL"))
					{
						num2++;
						if (jArray.Count < num)
						{
							jArray.Add(new JObject
							{
								["beam_id"] = beam.Id,
								["beam_name"] = beam.Name,
								["story"] = beam.Story,
								["load_case"] = "WALL",
								["kind"] = "Uniform",
								["coord_sys"] = "GravityZ",
								["q1"] = Math.Round(beam.QWall, 4)
							});
						}
					}
				}
			}
			JArray jArray2 = new JArray();
			int num3 = 0;
			if (text == "all" || text == "column")
			{
				foreach (HtColumn column in htFemEngine.Columns)
				{
					if (column == null || !ymNCUSudIPs(column.Story))
					{
						continue;
					}
					foreach (HtFrameLoadAssignment frameLoad2 in column.FrameLoads)
					{
						if (MaJCUyx0uUp(frameLoad2.LoadCase))
						{
							num3++;
							if (jArray2.Count < num)
							{
								jArray2.Add(new JObject
								{
									["column_id"] = column.Id,
									["column_name"] = column.Name,
									["story"] = column.Story,
									["load_case"] = frameLoad2.LoadCase,
									["kind"] = frameLoad2.Kind.ToString(),
									["coord_sys"] = frameLoad2.CoordSys.ToString(),
									["q1"] = Math.Round(frameLoad2.Q1, 4),
									["q2"] = Math.Round(frameLoad2.Q2, 4),
									["p"] = Math.Round(frameLoad2.P, 4)
								});
							}
						}
					}
				}
			}
			JArray jArray3 = new JArray();
			int num4 = 0;
			if (text == "all" || text == "slab")
			{
				foreach (HtSlab slab in htFemEngine.Slabs)
				{
					if (afXCUigjnXh(slab) || !ymNCUSudIPs(slab.Story))
					{
						continue;
					}
					if (slab.CaseLoads.Count <= 0)
					{
						if (slab.QDead > 1E-06 && MaJCUyx0uUp("SDL"))
						{
							num4++;
							if (jArray3.Count < num)
							{
								jArray3.Add(new JObject
								{
									["slab_id"] = slab.Id,
									["slab_name"] = slab.Name,
									["story"] = slab.Story,
									["load_case"] = "SDL",
									["q_kpa"] = Math.Round(slab.QDead, 4),
									["coord_sys"] = "GravityZ"
								});
							}
						}
						if (slab.QLive > 1E-06 && MaJCUyx0uUp("LIVE"))
						{
							num4++;
							if (jArray3.Count < num)
							{
								jArray3.Add(new JObject
								{
									["slab_id"] = slab.Id,
									["slab_name"] = slab.Name,
									["story"] = slab.Story,
									["load_case"] = "LIVE",
									["q_kpa"] = Math.Round(slab.QLive, 4),
									["coord_sys"] = "GravityZ"
								});
							}
						}
						continue;
					}
					foreach (KeyValuePair<string, double> caseLoad in slab.CaseLoads)
					{
						if (MaJCUyx0uUp(caseLoad.Key))
						{
							num4++;
							if (jArray3.Count < num)
							{
								HtFrameLoadCoordSys htFrameLoadCoordSys = (slab.CaseLoadDirections.TryGetValue(caseLoad.Key, out var value) ? value : HtFrameLoadCoordSys.GravityZ);
								jArray3.Add(new JObject
								{
									["slab_id"] = slab.Id,
									["slab_name"] = slab.Name,
									["story"] = slab.Story,
									["load_case"] = caseLoad.Key,
									["q_kpa"] = Math.Round(caseLoad.Value, 4),
									["coord_sys"] = htFrameLoadCoordSys.ToString()
								});
							}
						}
					}
				}
			}
			JArray jArray4 = new JArray();
			int num5 = 0;
			if (text == "all" || text == "wall")
			{
				foreach (HtWall wall in htFemEngine.Walls)
				{
					if (wall == null || !ymNCUSudIPs(wall.Story))
					{
						continue;
					}
					foreach (KeyValuePair<string, double> caseLoad2 in wall.CaseLoads)
					{
						if (MaJCUyx0uUp(caseLoad2.Key))
						{
							num5++;
							if (jArray4.Count < num)
							{
								HtFrameLoadCoordSys htFrameLoadCoordSys2 = (wall.CaseLoadDirections.TryGetValue(caseLoad2.Key, out var value2) ? value2 : HtFrameLoadCoordSys.Local3);
								jArray4.Add(new JObject
								{
									["wall_id"] = wall.Id,
									["wall_name"] = wall.Name,
									["pier_label"] = wall.PierLabel,
									["story"] = wall.Story,
									["load_case"] = caseLoad2.Key,
									["q_kpa"] = Math.Round(caseLoad2.Value, 4),
									["coord_sys"] = htFrameLoadCoordSys2.ToString()
								});
							}
						}
					}
				}
			}
			JArray jArray5 = new JArray();
			int num6 = 0;
			if (text == "all" || text == "none_area")
			{
				foreach (FemLoadArea noneArea in htFemEngine.NoneAreas)
				{
					if (noneArea == null)
					{
						continue;
					}
					foreach (KeyValuePair<string, double> caseLoad3 in noneArea.CaseLoads)
					{
						if (MaJCUyx0uUp(caseLoad3.Key))
						{
							num6++;
							if (jArray5.Count < num)
							{
								jArray5.Add(new JObject
								{
									["none_area_id"] = noneArea.Id,
									["name"] = noneArea.Name,
									["distribution_type"] = noneArea.DistributionType,
									["is_normal_load"] = noneArea.IsNormalLoad,
									["load_case"] = caseLoad3.Key,
									["q_kpa"] = Math.Round(caseLoad3.Value, 4)
								});
							}
						}
					}
				}
			}
			JArray jArray6 = new JArray();
			int num7 = 0;
			if (text == "all" || text == "joint")
			{
				foreach (HtNode node in htFemEngine.Nodes)
				{
					if (node == null || !ymNCUSudIPs(node.Story))
					{
						continue;
					}
					foreach (HtJointLoadAssignment jointLoad in node.JointLoads)
					{
						if (MaJCUyx0uUp(jointLoad.LoadCase))
						{
							num7++;
							if (jArray6.Count < num)
							{
								jArray6.Add(new JObject
								{
									["node_id"] = node.Id,
									["story"] = node.Story,
									["x"] = node.X,
									["y"] = node.Y,
									["z"] = node.Z,
									["load_case"] = jointLoad.LoadCase,
									["fx"] = jointLoad.Fx,
									["fy"] = jointLoad.Fy,
									["fz"] = jointLoad.Fz,
									["mx"] = jointLoad.Mx,
									["my"] = jointLoad.My,
									["mz"] = jointLoad.Mz
								});
							}
						}
					}
				}
			}
			JArray jArray7 = new JArray();
			int num8 = 0;
			if (text == "all" || text == "story_diaphragm")
			{
				foreach (StoryDiaphragmLoad storyDiaphragmLoad in htFemEngine.StoryDiaphragmLoads)
				{
					if (storyDiaphragmLoad != null && ymNCUSudIPs(storyDiaphragmLoad.Story) && MaJCUyx0uUp(storyDiaphragmLoad.LoadCase))
					{
						num8++;
						if (jArray7.Count < num)
						{
							jArray7.Add(new JObject
							{
								["story"] = storyDiaphragmLoad.Story,
								["z_m"] = storyDiaphragmLoad.Z,
								["load_case"] = storyDiaphragmLoad.LoadCase,
								["fx"] = storyDiaphragmLoad.Fx,
								["fy"] = storyDiaphragmLoad.Fy,
								["mz"] = storyDiaphragmLoad.Mz,
								["x"] = Math.Round(storyDiaphragmLoad.X, 3),
								["y"] = Math.Round(storyDiaphragmLoad.Y, 3),
								["use_auto_center"] = storyDiaphragmLoad.UseAutoCenter,
								["eccentricity_ratio"] = storyDiaphragmLoad.EccentricityRatio,
								["source_tag"] = storyDiaphragmLoad.SourceTag
							});
						}
					}
				}
			}
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = $"Tong hop tai trong: {num2} tai dam, {num3} tai cot, {num4} tai san, {num5} tai vach, {num6} tam ao, {num7} tai nut, {num8} tai tam tang.",
				["slab_distribution_mode"] = htFemEngine.SlabDistributionMode.ToString(),
				["load_cases"] = new JArray(htFemEngine.RevitLoadCases.Select((HtRevitLoadCase c) => new JObject
				{
					["name"] = c.Name,
					["nature"] = c.Nature,
					["self_weight_multiplier"] = c.SelfWeightMultiplier
				})),
				["counts"] = new JObject
				{
					["beam_loads"] = num2,
					["column_loads"] = num3,
					["slab_loads"] = num4,
					["wall_loads"] = num5,
					["none_area_loads"] = num6,
					["joint_loads"] = num7,
					["story_diaphragm_loads"] = num8
				},
				["beam_loads"] = jArray,
				["column_loads"] = jArray2,
				["slab_loads"] = jArray3,
				["wall_loads"] = jArray4,
				["none_area_loads"] = jArray5,
				["joint_loads"] = jArray6,
				["story_diaphragm_loads"] = jArray7
			};
			bool MaJCUyx0uUp(string? string_0)
			{
				if (!string.IsNullOrEmpty(ytyPqxJboTY))
				{
					return string.Equals(string_0, ytyPqxJboTY, StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			bool ymNCUSudIPs(int int_0)
			{
				if (Oi1PqmypX0V.HasValue)
				{
					return int_0 == Oi1PqmypX0V.Value;
				}
				return true;
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_clear_loads", "Xoa tai trong co chon loc theo Load Case, loai phan tu (beam, column, slab, wall, none_area, joint, story_diaphragm, wind, seismic, all), source_tag, hoac tang.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"load_case\": { \"type\": \"string\", \"description\": \"Ten Load Case can xoa tai, hoac 'all' (mac dinh 'all')\" },\n                    \"target_type\": { \"type\": \"string\", \"enum\": [\"all\", \"beam\", \"column\", \"slab\", \"wall\", \"none_area\", \"joint\", \"story_diaphragm\", \"wind\", \"seismic\"], \"description\": \"Nhom tai trong can xoa, mac dinh 'all'\" },\n                    \"source_tag\": { \"type\": \"string\", \"description\": \"Loc theo nhan nguon tao tai, vi du 'AutoWindPerimeter', 'AutoWindDiaphragm', 'AutoSeismic'\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Gioi han xoa tren cac tang chi dinh (tuy chon)\" }\n                }\n            }", RequiresTransaction = false)]
	public void q5bCU2ajOJk(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals95 = new _003C_003Ec__DisplayClass37_0();
			CS_0024_003C_003E8__locals95.xdAPqBHHOxO = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("load_case");
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			obj = "all";
			goto IL_0021;
			IL_0065:
			object obj2;
			CS_0024_003C_003E8__locals95.W1jPqvEGEnO = ((string)obj2).Trim().ToLowerInvariant();
			CS_0024_003C_003E8__locals95.QMUPqGFA63x = jobject_0?.Value<string>("source_tag")?.Trim();
			List<HtLevel> list = hTcCUm5D6L9(CS_0024_003C_003E8__locals95.xdAPqBHHOxO, jobject_0, out var bool_, out var string_);
			if (bool_ && list == null)
			{
				Fail(mcpToolResult_0, string_);
				return;
			}
			CS_0024_003C_003E8__locals95.C5kPqhym1VB = ((list == null) ? null : new HashSet<int>(list.Select((HtLevel l) => l.StoryIndex)));
			iYoCUHRZkF2("MCP: clear loads");
			if (!((CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind") & CS_0024_003C_003E8__locals95.YmcPqD1Npvy) || CS_0024_003C_003E8__locals95.C5kPqhym1VB != null || !string.IsNullOrEmpty(CS_0024_003C_003E8__locals95.QMUPqGFA63x))
			{
				int num = 0;
				if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "beam" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind")
				{
					foreach (HtBeam beam in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.Beams)
					{
						if (beam == null || !CS_0024_003C_003E8__locals95.wXTPqcxTvO8(beam.Story))
						{
							continue;
						}
						num += beam.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => CS_0024_003C_003E8__locals95.x3DPqjAGv83(fl.LoadCase) && CS_0024_003C_003E8__locals95.kZgPqNxaMMW(fl.SourceTag));
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals95.QMUPqGFA63x))
						{
							continue;
						}
						num += beam.PartialLoads.RemoveAll((HtBeamPartialLoad pl) => CS_0024_003C_003E8__locals95.x3DPqjAGv83(pl.LoadCase));
						foreach (string item in beam.CaseLineLoads.Keys.Where((string? c) =>
						{
							if (!CS_0024_003C_003E8__locals95.YmcPqD1Npvy)
							{
								return string.Equals(c, CS_0024_003C_003E8__locals95.G5VPqbIqMVW, StringComparison.OrdinalIgnoreCase);
							}
							if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind")
							{
								return vVnCUG0MHN3(CS_0024_003C_003E8__locals95.xdAPqBHHOxO, c);
							}
							return !(CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "seismic") || string.Equals(c, "EQ_X", StringComparison.OrdinalIgnoreCase) || string.Equals(c, "EQ_Y", StringComparison.OrdinalIgnoreCase);
						}).ToList())
						{
							beam.CaseLineLoads.Remove(item);
							num++;
						}
						if (CS_0024_003C_003E8__locals95.YmcPqD1Npvy && CS_0024_003C_003E8__locals95.W1jPqvEGEnO != "wind")
						{
							beam.PointLoads.Clear();
							beam.QWall = 0.0;
						}
						else if (CS_0024_003C_003E8__locals95.G5VPqbIqMVW.Equals("WALL", StringComparison.OrdinalIgnoreCase))
						{
							beam.QWall = 0.0;
						}
					}
				}
				if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "column" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind")
				{
					foreach (HtColumn column in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.Columns)
					{
						if (column != null && CS_0024_003C_003E8__locals95.wXTPqcxTvO8(column.Story))
						{
							num += column.FrameLoads.RemoveAll((HtFrameLoadAssignment fl) => CS_0024_003C_003E8__locals95.x3DPqjAGv83(fl.LoadCase) && CS_0024_003C_003E8__locals95.kZgPqNxaMMW(fl.SourceTag));
						}
					}
				}
				if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals95.QMUPqGFA63x) && (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "slab"))
				{
					foreach (HtSlab slab in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.Slabs)
					{
						if (slab == null || !CS_0024_003C_003E8__locals95.wXTPqcxTvO8(slab.Story))
						{
							continue;
						}
						foreach (string item2 in slab.CaseLoads.Keys.Where((string? c) =>
						{
							if (!CS_0024_003C_003E8__locals95.YmcPqD1Npvy)
							{
								return string.Equals(c, CS_0024_003C_003E8__locals95.G5VPqbIqMVW, StringComparison.OrdinalIgnoreCase);
							}
							if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind")
							{
								return vVnCUG0MHN3(CS_0024_003C_003E8__locals95.xdAPqBHHOxO, c);
							}
							return !(CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "seismic") || string.Equals(c, "EQ_X", StringComparison.OrdinalIgnoreCase) || string.Equals(c, "EQ_Y", StringComparison.OrdinalIgnoreCase);
						}).ToList())
						{
							slab.CaseLoads.Remove(item2);
							slab.CaseLoadDirections.Remove(item2);
							num++;
						}
						if (CS_0024_003C_003E8__locals95.YmcPqD1Npvy || CS_0024_003C_003E8__locals95.G5VPqbIqMVW.Equals("SDL", StringComparison.OrdinalIgnoreCase))
						{
							slab.QDead = 0.0;
						}
						if (CS_0024_003C_003E8__locals95.YmcPqD1Npvy || CS_0024_003C_003E8__locals95.G5VPqbIqMVW.Equals("LIVE", StringComparison.OrdinalIgnoreCase) || CS_0024_003C_003E8__locals95.G5VPqbIqMVW.Equals("LL", StringComparison.OrdinalIgnoreCase))
						{
							slab.QLive = 0.0;
						}
					}
				}
				if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals95.QMUPqGFA63x) && (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wall"))
				{
					foreach (HtWall wall in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.Walls)
					{
						if (wall == null || !CS_0024_003C_003E8__locals95.wXTPqcxTvO8(wall.Story))
						{
							continue;
						}
						foreach (string item3 in wall.CaseLoads.Keys.Where((string? c) =>
						{
							if (!CS_0024_003C_003E8__locals95.YmcPqD1Npvy)
							{
								return string.Equals(c, CS_0024_003C_003E8__locals95.G5VPqbIqMVW, StringComparison.OrdinalIgnoreCase);
							}
							if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind")
							{
								return vVnCUG0MHN3(CS_0024_003C_003E8__locals95.xdAPqBHHOxO, c);
							}
							return !(CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "seismic") || string.Equals(c, "EQ_X", StringComparison.OrdinalIgnoreCase) || string.Equals(c, "EQ_Y", StringComparison.OrdinalIgnoreCase);
						}).ToList())
						{
							wall.CaseLoads.Remove(item3);
							wall.CaseLoadDirections.Remove(item3);
							num++;
						}
					}
				}
				if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals95.QMUPqGFA63x) && (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "none_area"))
				{
					foreach (FemLoadArea noneArea in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.NoneAreas)
					{
						if (noneArea == null)
						{
							continue;
						}
						foreach (string item4 in noneArea.CaseLoads.Keys.Where((string? c) =>
						{
							if (!CS_0024_003C_003E8__locals95.YmcPqD1Npvy)
							{
								return string.Equals(c, CS_0024_003C_003E8__locals95.G5VPqbIqMVW, StringComparison.OrdinalIgnoreCase);
							}
							if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind")
							{
								return vVnCUG0MHN3(CS_0024_003C_003E8__locals95.xdAPqBHHOxO, c);
							}
							return !(CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "seismic") || string.Equals(c, "EQ_X", StringComparison.OrdinalIgnoreCase) || string.Equals(c, "EQ_Y", StringComparison.OrdinalIgnoreCase);
						}).ToList())
						{
							noneArea.CaseLoads.Remove(item4);
							num++;
						}
					}
				}
				if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "joint")
				{
					foreach (HtNode node in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.Nodes)
					{
						if (node != null && CS_0024_003C_003E8__locals95.wXTPqcxTvO8(node.Story))
						{
							num += node.JointLoads.RemoveAll((HtJointLoadAssignment jl) => CS_0024_003C_003E8__locals95.x3DPqjAGv83(jl.LoadCase) && CS_0024_003C_003E8__locals95.kZgPqNxaMMW(jl.SourceTag));
						}
					}
				}
				if (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "story_diaphragm" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "seismic")
				{
					num += CS_0024_003C_003E8__locals95.xdAPqBHHOxO.StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad sl) => CS_0024_003C_003E8__locals95.wXTPqcxTvO8(sl.Story) && CS_0024_003C_003E8__locals95.x3DPqjAGv83(sl.LoadCase) && CS_0024_003C_003E8__locals95.kZgPqNxaMMW(sl.SourceTag));
					if (CS_0024_003C_003E8__locals95.xdAPqBHHOxO.StoryMasses != null && (CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "all" || CS_0024_003C_003E8__locals95.W1jPqvEGEnO == "wind"))
					{
						foreach (HtStoryMass item5 in CS_0024_003C_003E8__locals95.xdAPqBHHOxO.StoryMasses.Where((HtStoryMass s) => CS_0024_003C_003E8__locals95.wXTPqcxTvO8(s.StoryIndex)))
						{
							item5.Fx = 0.0;
							item5.Fy = 0.0;
						}
					}
				}
				paZCUUrBLbT(CS_0024_003C_003E8__locals95.xdAPqBHHOxO);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"Da xoa {num} ban ghi tai trong (target_type={CS_0024_003C_003E8__locals95.W1jPqvEGEnO}, load_case={CS_0024_003C_003E8__locals95.G5VPqbIqMVW}).",
					["cleared_count"] = num
				};
			}
			else
			{
				t41CUhj0f2o(CS_0024_003C_003E8__locals95.xdAPqBHHOxO);
				paZCUUrBLbT(CS_0024_003C_003E8__locals95.xdAPqBHHOxO, bool_0: true, bool_1: true);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject { ["message"] = "Da xoa toan bo tai trong gio tren dam bien va tam tang." };
			}
			return;
			IL_0021:
			CS_0024_003C_003E8__locals95.G5VPqbIqMVW = ((string)obj).Trim();
			CS_0024_003C_003E8__locals95.YmcPqD1Npvy = CS_0024_003C_003E8__locals95.G5VPqbIqMVW.Equals("all", StringComparison.OrdinalIgnoreCase) || CS_0024_003C_003E8__locals95.G5VPqbIqMVW.Length == 0;
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("target_type");
				if (obj2 != null)
				{
					goto IL_0065;
				}
			}
			obj2 = "all";
			goto IL_0065;
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	internal static List<HtRevitLoadCombination> pPFCUfauWmR(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0 = "C2", bool bool_0 = true, bool bool_1 = true, bool? nullable_0 = null)
	{
		Pk9CUeqwt4H(yju4XAN5B8vaWQyoLta7_0);
		TcvnLoadCombinationStandard tcvnLoadCombinationStandard2 = new TcvnLoadCombinationStandard();
		List<LoadCaseMapping> AYVPq2fNyv8 = new List<LoadCaseMapping>();
		bool flag = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase htRevitLoadCase) => htRevitLoadCase.Name.IndexOf("+", StringComparison.Ordinal) >= 0 || htRevitLoadCase.Name.IndexOf("-", StringComparison.Ordinal) >= 0);
		foreach (HtRevitLoadCase c in yju4XAN5B8vaWQyoLta7_0.RevitLoadCases)
		{
			if (flag && (c.Name.Equals("WINDX", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("WINDY", StringComparison.OrdinalIgnoreCase)))
			{
				bool flag2 = yju4XAN5B8vaWQyoLta7_0.StoryDiaphragmLoads.Any((StoryDiaphragmLoad sl) => sl.LoadCase.Equals(c.Name, StringComparison.OrdinalIgnoreCase));
				bool flag3 = yju4XAN5B8vaWQyoLta7_0.Beams.Any((HtBeam b) => b.FrameLoads.Any((HtFrameLoadAssignment fl) => fl.LoadCase.Equals(c.Name, StringComparison.OrdinalIgnoreCase)) || b.CaseLineLoads.ContainsKey(c.Name));
				if (!flag2 && !flag3)
				{
					continue;
				}
			}
			string ETiPq8g2ZuG = tcvnLoadCombinationStandard2.TvThhuZ2Us5(c.Name, c.Nature);
			if (c.IsSelfWeight || c.SelfWeightMultiplier > 1E-06 || c.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("SW", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("TLBT", StringComparison.OrdinalIgnoreCase))
			{
				ETiPq8g2ZuG = "SW";
			}
			else if (c.Name.Equals("WALL", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("SDL", StringComparison.OrdinalIgnoreCase) || GaZCUCJLt2a(c.Name, "TUONG") || GaZCUCJLt2a(c.Name, "FINISH") || GaZCUCJLt2a(c.Name, "PARTITION") || GaZCUCJLt2a(c.Name, "TTS") || GaZCUCJLt2a(c.Name, "TTG"))
			{
				ETiPq8g2ZuG = "TTG";
			}
			else if (ETiPq8g2ZuG == "NONE")
			{
				string text = c.Nature ?? string.Empty;
				if (!text.Equals("Dead", StringComparison.OrdinalIgnoreCase))
				{
					if (text.Equals("Live", StringComparison.OrdinalIgnoreCase))
					{
						ETiPq8g2ZuG = "HT_AL";
					}
				}
				else
				{
					ETiPq8g2ZuG = "TTG";
				}
			}
			LoadCategoryDefinition categoryDef = tcvnLoadCombinationStandard2.Categories.FirstOrDefault((LoadCategoryDefinition cat) => cat.Key == ETiPq8g2ZuG) ?? tcvnLoadCombinationStandard2.Categories[0];
			AYVPq2fNyv8.Add(new LoadCaseMapping
			{
				Name = c.Name,
				Nature = c.Nature,
				CategoryDef = categoryDef
			});
		}
		bool flag4 = AYVPq2fNyv8.Any((LoadCaseMapping m) => m.LoadCategory == "EQ_X" || m.LoadCategory == "EQ_Y");
		bool flag5 = nullable_0 ?? flag4;
		string text2 = (string_0 ?? "C2").Trim().ToUpperInvariant();
		if (text2 != "C1" && text2 != "C2" && text2 != "C3")
		{
			text2 = "C2";
		}
		ComboGroupSelection comboGroupSelection = new ComboGroupSelection
		{
			EnabledGroups = { "UCOMBO" }
		};
		if (bool_0)
		{
			comboGroupSelection.EnabledGroups.Add("SCOMBO");
			comboGroupSelection.EnabledGroups.Add("SERV");
		}
		if (flag5)
		{
			comboGroupSelection.EnabledGroups.Add("SPECIAL");
		}
		string[] array = new string[4] { "W_X", "W_XX", "W_Y", "W_YY" };
		bool flag6;
		List<LoadCombinationDefinition> list = ((!(flag6 = array.Any((string wk) => Enumerable.Count(AYVPq2fNyv8, (LoadCaseMapping m) => m.LoadCategory == wk) > 1))) ? tcvnLoadCombinationStandard2.Generate(AYVPq2fNyv8, text2, comboGroupSelection).ToList() : muACUICdH68(tcvnLoadCombinationStandard2, AYVPq2fNyv8, text2, comboGroupSelection, array));
		List<HtRevitLoadCombination> list2 = new List<HtRevitLoadCombination>();
		int num = 1;
		int num2 = 1;
		int num3 = 1;
		foreach (LoadCombinationDefinition item in list)
		{
			bool flag7 = item.State == LoadCombinationState.Serviceability || item.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || item.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || item.Name.StartsWith("SERV", StringComparison.OrdinalIgnoreCase);
			string text3 = item.Name;
			if (flag6)
			{
				if (!text3.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase))
				{
					if (text3.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase))
					{
						text3 = "SCOMBO" + num3++;
					}
				}
				else
				{
					text3 = "UCOMBO" + num2++;
				}
			}
			HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
			{
				Id = num++,
				Name = text3,
				Type = ((item.Type != LoadCombinationType.Envelope) ? "Combination" : "Envelope"),
				State = ((!flag7) ? "ULS" : "SLS")
			};
			foreach (LoadCombinationComponent component in item.Components)
			{
				if (!htRevitLoadCombination.Components.TryGetValue(component.LoadCaseName, out var value))
				{
					htRevitLoadCombination.Components[component.LoadCaseName] = Math.Round(component.Factor, 4);
				}
				else
				{
					htRevitLoadCombination.Components[component.LoadCaseName] = Math.Round(value + component.Factor, 4);
				}
			}
			if (htRevitLoadCombination.Components.Count > 0)
			{
				list2.Add(htRevitLoadCombination);
			}
		}
		if (bool_1)
		{
			List<HtRevitLoadCombination> list3 = list2.Where((HtRevitLoadCombination htRevitLoadCombination4) => htRevitLoadCombination4.State == "ULS" && !htRevitLoadCombination4.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			List<HtRevitLoadCombination> list4 = list2.Where((HtRevitLoadCombination htRevitLoadCombination4) => htRevitLoadCombination4.State == "SLS" && !htRevitLoadCombination4.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			if (list3.Count > 0)
			{
				HtRevitLoadCombination htRevitLoadCombination2 = new HtRevitLoadCombination
				{
					Id = num++,
					Name = "BAO_ULS",
					Type = "Envelope",
					State = "ULS"
				};
				foreach (HtRevitLoadCombination item2 in list3)
				{
					htRevitLoadCombination2.Components[item2.Name] = 1.0;
				}
				list2.Add(htRevitLoadCombination2);
			}
			if (list4.Count > 0)
			{
				HtRevitLoadCombination htRevitLoadCombination3 = new HtRevitLoadCombination
				{
					Id = num++,
					Name = "BAO_SLS",
					Type = "Envelope",
					State = "SLS"
				};
				foreach (HtRevitLoadCombination item3 in list4)
				{
					htRevitLoadCombination3.Components[item3.Name] = 1.0;
				}
				list2.Add(htRevitLoadCombination3);
			}
		}
		yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Clear();
		yju4XAN5B8vaWQyoLta7_0.RevitCombinations.AddRange(list2);
		paZCUUrBLbT(yju4XAN5B8vaWQyoLta7_0);
		return list2;
	}

	private static List<LoadCombinationDefinition> muACUICdH68(TcvnLoadCombinationStandard tcvnLoadCombinationStandard_0, List<LoadCaseMapping> list_0, string string_0, ComboGroupSelection comboGroupSelection_0, string[] string_1)
	{
		List<LoadCaseMapping> list = list_0.Where((LoadCaseMapping m) => !Enumerable.Contains(string_1, m.LoadCategory)).ToList();
		List<LoadCombinationDefinition> list2 = new List<LoadCombinationDefinition>(tcvnLoadCombinationStandard_0.Generate(list, string_0, comboGroupSelection_0).ToList());
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (LoadCombinationDefinition item in list2)
		{
			hashSet.Add(qssCUWpxdF0(item));
		}
		bool flag = list_0.Any((LoadCaseMapping m) => m.LoadCategory == "W_X") && list_0.Any((LoadCaseMapping m) => m.LoadCategory == "W_XX");
		bool flag2 = list_0.Any((LoadCaseMapping m) => m.LoadCategory == "W_Y") && list_0.Any((LoadCaseMapping m) => m.LoadCategory == "W_YY");
		LoadCategoryDefinition categoryDef = tcvnLoadCombinationStandard_0.Categories.First((LoadCategoryDefinition c) => c.Key == "W_XX");
		LoadCategoryDefinition categoryDef2 = tcvnLoadCombinationStandard_0.Categories.First((LoadCategoryDefinition c) => c.Key == "W_X");
		LoadCategoryDefinition categoryDef3 = tcvnLoadCombinationStandard_0.Categories.First((LoadCategoryDefinition c) => c.Key == "W_YY");
		LoadCategoryDefinition categoryDef4 = tcvnLoadCombinationStandard_0.Categories.First((LoadCategoryDefinition c) => c.Key == "W_Y");
		foreach (LoadCaseMapping item2 in list_0.Where((LoadCaseMapping m) => Enumerable.Contains(string_1, m.LoadCategory)))
		{
			List<LoadCaseMapping> list3 = new List<LoadCaseMapping>(list) { item2 };
			string gRRPqaskVhX = "__SENTINEL_OPPO__";
			if (!flag || !(item2.LoadCategory == "W_X"))
			{
				if (!flag || !(item2.LoadCategory == "W_XX"))
				{
					if (!flag2 || !(item2.LoadCategory == "W_Y"))
					{
						if (flag2 && item2.LoadCategory == "W_YY")
						{
							list3.Add(new LoadCaseMapping
							{
								Name = gRRPqaskVhX,
								Nature = "Wind",
								CategoryDef = categoryDef4
							});
						}
					}
					else
					{
						list3.Add(new LoadCaseMapping
						{
							Name = gRRPqaskVhX,
							Nature = "Wind",
							CategoryDef = categoryDef3
						});
					}
				}
				else
				{
					list3.Add(new LoadCaseMapping
					{
						Name = gRRPqaskVhX,
						Nature = "Wind",
						CategoryDef = categoryDef2
					});
				}
			}
			else
			{
				list3.Add(new LoadCaseMapping
				{
					Name = gRRPqaskVhX,
					Nature = "Wind",
					CategoryDef = categoryDef
				});
			}
			foreach (LoadCombinationDefinition item3 in tcvnLoadCombinationStandard_0.Generate(list3, string_0, comboGroupSelection_0))
			{
				if (!item3.Components.Any((LoadCombinationComponent c) => c.LoadCaseName == gRRPqaskVhX) && hashSet.Add(qssCUWpxdF0(item3)))
				{
					list2.Add(item3);
				}
			}
		}
		return list2;
	}

	[CompilerGenerated]
	internal static string qssCUWpxdF0(LoadCombinationDefinition loadCombinationDefinition_0)
	{
		IEnumerable<string> values = from c in loadCombinationDefinition_0.Components.OrderBy((LoadCombinationComponent c) => c.LoadCaseName, StringComparer.OrdinalIgnoreCase)
			select $"{c.LoadCaseName}:{c.Factor:0.###}";
		return loadCombinationDefinition_0.State.ToString() + "|" + string.Join(",", values);
	}

	internal static bool l1dceuwg69tZwH7GacD8()
	{
		return COW0X9wgQ170kUm5EMNb == null;
	}
}
