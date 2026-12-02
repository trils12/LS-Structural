using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

internal static class TitleBlockMetricsCache
{
	private sealed class Q3aI7a36BSsPcNYo9eaE
	{
		[CompilerGenerated]
		private double AcG36GU2uwd;

		[CompilerGenerated]
		private double LhL36hLaa4o;

		[CompilerGenerated]
		private double dR836wR0YRx;

		[CompilerGenerated]
		private double Gmf36QcyJ7W;

		[CompilerGenerated]
		private double e07366fdtRu;

		[CompilerGenerated]
		private double AXM36r57SCA;

		[CompilerGenerated]
		private double[] lEK36XqJeAn = Array.Empty<double>();

		[CompilerGenerated]
		private DateTime lTt360wAXLu;

		private static object F1Ng0yroDSkL7pdBGfwO;

		public double W
		{
			[CompilerGenerated]
			get
			{
				return AcG36GU2uwd;
			}
			[CompilerGenerated]
			set
			{
				AcG36GU2uwd = value;
			}
		}

		public double H
		{
			[CompilerGenerated]
			get
			{
				return LhL36hLaa4o;
			}
			[CompilerGenerated]
			set
			{
				LhL36hLaa4o = value;
			}
		}

		public double MinX
		{
			[CompilerGenerated]
			get
			{
				return dR836wR0YRx;
			}
			[CompilerGenerated]
			set
			{
				dR836wR0YRx = value;
			}
		}

		public double MinY
		{
			[CompilerGenerated]
			get
			{
				return Gmf36QcyJ7W;
			}
			[CompilerGenerated]
			set
			{
				Gmf36QcyJ7W = value;
			}
		}

		public double MaxX
		{
			[CompilerGenerated]
			get
			{
				return e07366fdtRu;
			}
			[CompilerGenerated]
			set
			{
				e07366fdtRu = value;
			}
		}

		public double MaxY
		{
			[CompilerGenerated]
			get
			{
				return AXM36r57SCA;
			}
			[CompilerGenerated]
			set
			{
				AXM36r57SCA = value;
			}
		}

		public double[] Lines
		{
			[CompilerGenerated]
			get
			{
				return lEK36XqJeAn;
			}
			[CompilerGenerated]
			set
			{
				lEK36XqJeAn = value;
			}
		}

		public DateTime Stamp
		{
			[CompilerGenerated]
			get
			{
				return lTt360wAXLu;
			}
			[CompilerGenerated]
			set
			{
				lTt360wAXLu = value;
			}
		}

		internal static bool clscMGrobTokfTQvQHSw()
		{
			return F1Ng0yroDSkL7pdBGfwO == null;
		}
	}

	private static Dictionary<string, Q3aI7a36BSsPcNYo9eaE> xajs0H2LFT2;

	private static readonly object p4Rs0UqA6u7;

	internal static object sqqgxlwM0kIF8A60O9Q9;

	private static string CachePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Cache", "titleblock_metrics_v2.json");

	private static Dictionary<string, Q3aI7a36BSsPcNYo9eaE> Entries
	{
		get
		{
			if (xajs0H2LFT2 == null)
			{
				lock (p4Rs0UqA6u7)
				{
					if (xajs0H2LFT2 == null)
					{
						try
						{
							if (File.Exists(CachePath))
							{
								xajs0H2LFT2 = JsonConvert.DeserializeObject<Dictionary<string, Q3aI7a36BSsPcNYo9eaE>>(File.ReadAllText(CachePath));
							}
						}
						catch
						{
							xajs0H2LFT2 = null;
						}
						if (xajs0H2LFT2 == null)
						{
							xajs0H2LFT2 = new Dictionary<string, Q3aI7a36BSsPcNYo9eaE>(StringComparer.OrdinalIgnoreCase);
						}
						return xajs0H2LFT2;
					}
					return xajs0H2LFT2;
				}
			}
			return xajs0H2LFT2;
		}
	}

	private static string LKDs0nM2VmA(TitleBlockMetrics titleBlockMetrics_0)
	{
		return titleBlockMetrics_0.FamilyName + "|" + titleBlockMetrics_0.TypeName;
	}

	public static bool rmRs0srgtU6(TitleBlockMetrics titleBlockMetrics_0)
	{
		if (titleBlockMetrics_0 == null)
		{
			return false;
		}
		Q3aI7a36BSsPcNYo9eaE value;
		lock (p4Rs0UqA6u7)
		{
			if (!Entries.TryGetValue(LKDs0nM2VmA(titleBlockMetrics_0), out value) || value == null)
			{
				return false;
			}
		}
		if (!(value.W < 50.0) && !(value.H < 50.0))
		{
			titleBlockMetrics_0.WidthMm = value.W;
			titleBlockMetrics_0.HeightMm = value.H;
			titleBlockMetrics_0.DefaultInnerMinXRatio = value.MinX;
			titleBlockMetrics_0.DefaultInnerMinYRatio = value.MinY;
			titleBlockMetrics_0.DefaultInnerMaxXRatio = value.MaxX;
			titleBlockMetrics_0.DefaultInnerMaxYRatio = value.MaxY;
			if (!titleBlockMetrics_0.HasCustomPickedRegion)
			{
				titleBlockMetrics_0.InnerMinXRatio = value.MinX;
				titleBlockMetrics_0.InnerMinYRatio = value.MinY;
				titleBlockMetrics_0.InnerMaxXRatio = value.MaxX;
				titleBlockMetrics_0.InnerMaxYRatio = value.MaxY;
			}
			titleBlockMetrics_0.InnerWidthMm = Math.Round(titleBlockMetrics_0.WidthMm * (titleBlockMetrics_0.InnerMaxXRatio - titleBlockMetrics_0.InnerMinXRatio), 0);
			titleBlockMetrics_0.InnerHeightMm = Math.Round(titleBlockMetrics_0.HeightMm * (titleBlockMetrics_0.InnerMaxYRatio - titleBlockMetrics_0.InnerMinYRatio), 0);
			titleBlockMetrics_0.PreviewLinesMm.Clear();
			double[] array = value.Lines ?? Array.Empty<double>();
			for (int i = 0; i + 3 < array.Length; i += 4)
			{
				titleBlockMetrics_0.PreviewLinesMm.Add((array[i], array[i + 1], array[i + 2], array[i + 3]));
			}
			return true;
		}
		return false;
	}

	public static void Store(TitleBlockMetrics item)
	{
		if (item == null || item.WidthMm < 50.0 || item.HeightMm < 50.0)
		{
			return;
		}
		try
		{
			double[] array = new double[item.PreviewLinesMm.Count * 4];
			for (int i = 0; i < item.PreviewLinesMm.Count; i++)
			{
				(double, double, double, double) tuple = item.PreviewLinesMm[i];
				array[i * 4] = Math.Round(tuple.Item1, 2);
				array[i * 4 + 1] = Math.Round(tuple.Item2, 2);
				array[i * 4 + 2] = Math.Round(tuple.Item3, 2);
				array[i * 4 + 3] = Math.Round(tuple.Item4, 2);
			}
			lock (p4Rs0UqA6u7)
			{
				Entries[LKDs0nM2VmA(item)] = new Q3aI7a36BSsPcNYo9eaE
				{
					W = item.WidthMm,
					H = item.HeightMm,
					MinX = item.DefaultInnerMinXRatio,
					MinY = item.DefaultInnerMinYRatio,
					MaxX = item.DefaultInnerMaxXRatio,
					MaxY = item.DefaultInnerMaxYRatio,
					Lines = array,
					Stamp = DateTime.Now
				};
				Directory.CreateDirectory(Path.GetDirectoryName(CachePath));
				File.WriteAllText(CachePath, JsonConvert.SerializeObject(Entries));
			}
		}
		catch
		{
		}
	}

	static TitleBlockMetricsCache()
	{
		p4Rs0UqA6u7 = new object();
	}

	internal static bool XUUJWewM25qSwv7H62k0()
	{
		return sqqgxlwM0kIF8A60O9Q9 == null;
	}
}
