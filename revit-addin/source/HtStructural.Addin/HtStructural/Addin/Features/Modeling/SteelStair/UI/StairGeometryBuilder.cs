using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairGeometryBuilder
{
	private sealed class KLAJnfJZruUruq6V3mRT
	{
		[CompilerGenerated]
		private bool uYsJZX0QKJ2;

		[CompilerGenerated]
		private double KgbJZ0gJPmq;

		[CompilerGenerated]
		private int OR0JZ2rOK60;

		[CompilerGenerated]
		private int tudJZf9xxvF;

		[CompilerGenerated]
		private double aujJZI8JUd7;

		[CompilerGenerated]
		private bool oasJZym1sZs;

		[CompilerGenerated]
		private string DqrJZSC2Rwj = string.Empty;

		internal static object jkOoVs2kb99qUGUNUCsZ;

		public bool IsLeft
		{
			[CompilerGenerated]
			get
			{
				return uYsJZX0QKJ2;
			}
			[CompilerGenerated]
			set
			{
				uYsJZX0QKJ2 = value;
			}
		}

		public double ElevationMm
		{
			[CompilerGenerated]
			get
			{
				return KgbJZ0gJPmq;
			}
			[CompilerGenerated]
			set
			{
				KgbJZ0gJPmq = value;
			}
		}

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return OR0JZ2rOK60;
			}
			[CompilerGenerated]
			set
			{
				OR0JZ2rOK60 = value;
			}
		}

		public int RiserCountToNext
		{
			[CompilerGenerated]
			get
			{
				return tudJZf9xxvF;
			}
			[CompilerGenerated]
			set
			{
				tudJZf9xxvF = value;
			}
		}

		public double RiserHeightToNextMm
		{
			[CompilerGenerated]
			get
			{
				return aujJZI8JUd7;
			}
			[CompilerGenerated]
			set
			{
				aujJZI8JUd7 = value;
			}
		}

		public bool IsFloor
		{
			[CompilerGenerated]
			get
			{
				return oasJZym1sZs;
			}
			[CompilerGenerated]
			set
			{
				oasJZym1sZs = value;
			}
		}

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return DqrJZSC2Rwj;
			}
			[CompilerGenerated]
			set
			{
				DqrJZSC2Rwj = value;
			}
		}

		internal static bool smlKaJ2kvmFQvb8Bg44b()
		{
			return jkOoVs2kb99qUGUNUCsZ == null;
		}
	}

	private static object R4cy5dQPIX3VIICMsIbV;

	public static SteelStairGeometry tpXeAB1eYI9(SteelStairDesign steelStairDesign_0)
	{
		if (steelStairDesign_0 != null)
		{
			string text = steelStairDesign_0.Validate();
			if (!string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException(text);
			}
			List<SteelStairLevel> list = steelStairDesign_0.Levels.OrderBy((SteelStairLevel level) => level.ElevationMm).ToList();
			double elevationMm = list[0].ElevationMm;
			SteelStairGeometry steelStairGeometry = new SteelStairGeometry
			{
				TotalLengthMm = steelStairDesign_0.LandingDepthMm * 2.0 + steelStairDesign_0.FlightRunMm,
				TotalHeightMm = list[list.Count - 1].ElevationMm - elevationMm,
				TotalWidthMm = steelStairDesign_0.StairWidthMm * 2.0 + steelStairDesign_0.FlightGapMm
			};
			steelStairGeometry.BaseElevationMm = elevationMm;
			steelStairGeometry.FrameSideCentersY.AddRange(QyweAIj8UqU(steelStairDesign_0, steelStairGeometry));
			List<KLAJnfJZruUruq6V3mRT> ireadOnlyList_ = BpeeAGG8JS3(steelStairDesign_0, list, elevationMm);
			zjWeAhDLB5t(steelStairDesign_0, steelStairGeometry, ireadOnlyList_);
			YiaeAw3hM9x(steelStairDesign_0, steelStairGeometry);
			PI6eAQR1ev7(steelStairDesign_0, steelStairGeometry, ireadOnlyList_);
			FHCeA6O4VU4(steelStairDesign_0, steelStairGeometry, ireadOnlyList_);
			OZveAr4IJpx(steelStairDesign_0, steelStairGeometry, ireadOnlyList_);
			return steelStairGeometry;
		}
		throw new ArgumentNullException("design");
	}

	private static List<KLAJnfJZruUruq6V3mRT> BpeeAGG8JS3(SteelStairDesign steelStairDesign_0, IReadOnlyList<SteelStairLevel> ireadOnlyList_0, double double_0)
	{
		List<KLAJnfJZruUruq6V3mRT> list = new List<KLAJnfJZruUruq6V3mRT>();
		bool startOnLeft = steelStairDesign_0.StartOnLeft;
		for (int i = 0; i + 1 < ireadOnlyList_0.Count; i++)
		{
			double num = ireadOnlyList_0[i].ElevationMm - double_0;
			double num2 = ireadOnlyList_0[i + 1].ElevationMm - double_0;
			double num3 = num2 - num;
			int num4 = Math.Max(4, (int)Math.Round(num3 / steelStairDesign_0.PreferredRiserMm));
			int num5 = num4 / 2;
			int riserCountToNext = num4 - num5;
			double num6 = num3 / (double)num4;
			double elevationMm = num + (double)num5 * num6;
			if (i != 0)
			{
				KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT = list[list.Count - 1];
				kLAJnfJZruUruq6V3mRT.StoryIndex = i;
				kLAJnfJZruUruq6V3mRT.RiserCountToNext = num5;
				kLAJnfJZruUruq6V3mRT.RiserHeightToNextMm = num6;
			}
			else
			{
				list.Add(new KLAJnfJZruUruq6V3mRT
				{
					IsLeft = startOnLeft,
					ElevationMm = num,
					StoryIndex = i,
					RiserCountToNext = num5,
					RiserHeightToNextMm = num6,
					IsFloor = true,
					LevelName = (ireadOnlyList_0[i].Name ?? string.Empty)
				});
			}
			list.Add(new KLAJnfJZruUruq6V3mRT
			{
				IsLeft = !startOnLeft,
				ElevationMm = elevationMm,
				StoryIndex = i,
				RiserCountToNext = riserCountToNext,
				RiserHeightToNextMm = num6
			});
			list.Add(new KLAJnfJZruUruq6V3mRT
			{
				IsLeft = startOnLeft,
				ElevationMm = num2,
				StoryIndex = i,
				RiserCountToNext = 0,
				RiserHeightToNextMm = 0.0,
				IsFloor = true,
				LevelName = (ireadOnlyList_0[i + 1].Name ?? string.Empty)
			});
		}
		return list;
	}

	private static void zjWeAhDLB5t(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, IReadOnlyList<KLAJnfJZruUruq6V3mRT> ireadOnlyList_0)
	{
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT = ireadOnlyList_0[i];
			steelStairGeometry_0.Landings.Add(new StairLandingGeometry
			{
				StationIndex = i,
				StoryIndex = kLAJnfJZruUruq6V3mRT.StoryIndex,
				IsLeft = kLAJnfJZruUruq6V3mRT.IsLeft,
				IsFloorLevel = kLAJnfJZruUruq6V3mRT.IsFloor,
				IsGround = (i == 0),
				MinX = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : 0.0),
				MaxX = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? steelStairGeometry_0.TotalLengthMm : steelStairDesign_0.LandingDepthMm),
				MinY = 0.0,
				MaxY = steelStairGeometry_0.TotalWidthMm,
				TopZ = kLAJnfJZruUruq6V3mRT.ElevationMm,
				LevelName = (kLAJnfJZruUruq6V3mRT.LevelName ?? string.Empty)
			});
		}
	}

	private static void YiaeAw3hM9x(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0)
	{
		if (steelStairDesign_0.CreateColumns)
		{
			double totalLengthMm = steelStairGeometry_0.TotalLengthMm;
			double totalWidthMm = steelStairGeometry_0.TotalWidthMm;
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.Column, 0.0, 0.0, 0.0, 0.0, 0.0, steelStairGeometry_0.TotalHeightMm, 0, -1);
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.Column, 0.0, totalWidthMm, 0.0, 0.0, totalWidthMm, steelStairGeometry_0.TotalHeightMm, 0, -1);
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.Column, totalLengthMm, 0.0, 0.0, totalLengthMm, 0.0, steelStairGeometry_0.TotalHeightMm, 0, -1);
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.Column, totalLengthMm, totalWidthMm, 0.0, totalLengthMm, totalWidthMm, steelStairGeometry_0.TotalHeightMm, 0, -1);
		}
	}

	private static void PI6eAQR1ev7(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, IReadOnlyList<KLAJnfJZruUruq6V3mRT> ireadOnlyList_0)
	{
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT = ireadOnlyList_0[i];
			if (i != 0)
			{
				double num = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : 0.0);
				double num2 = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? steelStairGeometry_0.TotalLengthMm : steelStairDesign_0.LandingDepthMm);
				double elevationMm = kLAJnfJZruUruq6V3mRT.ElevationMm;
				CsVeAfGUu87(steelStairDesign_0, steelStairGeometry_0, ireadOnlyList_0, i, num, num2, elevationMm);
				ebkeA2H3cws(steelStairDesign_0, steelStairGeometry_0, ireadOnlyList_0, i, num, elevationMm);
				ebkeA2H3cws(steelStairDesign_0, steelStairGeometry_0, ireadOnlyList_0, i, num2, elevationMm);
				if (steelStairDesign_0.CreateTreadsAndLandings)
				{
					steelStairGeometry_0.Plates.Add(new StairPlateGeometry
					{
						Role = SteelStairPlateRole.Landing,
						MinX = num,
						MaxX = num2,
						MinY = 0.0,
						MaxY = steelStairGeometry_0.TotalWidthMm,
						TopZ = elevationMm,
						ThicknessMm = steelStairDesign_0.LandingPlateThicknessMm,
						StoryIndex = kLAJnfJZruUruq6V3mRT.StoryIndex,
						FlightIndex = -1,
						StepIndex = i
					});
				}
			}
		}
	}

	private static void FHCeA6O4VU4(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, IReadOnlyList<KLAJnfJZruUruq6V3mRT> ireadOnlyList_0)
	{
		for (int i = 0; i + 1 < ireadOnlyList_0.Count; i++)
		{
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT = ireadOnlyList_0[i];
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT2 = ireadOnlyList_0[i + 1];
			int num = Math.Max(2, kLAJnfJZruUruq6V3mRT.RiserCountToNext);
			int num2 = Math.Max(1, num - 1);
			double num3 = steelStairDesign_0.FlightRunMm / (double)num2;
			if (!(num3 >= 220.0) || !(num3 <= 400.0))
			{
				throw new InvalidOperationException($"Vế {i + 1} có mặt bậc thực tế {num3:N1} mm. Hãy điều chỉnh chiều dài vế hoặc cổ bậc mục tiêu.");
			}
			double num4 = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : steelStairDesign_0.LandingDepthMm);
			double num5 = ((!kLAJnfJZruUruq6V3mRT2.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : steelStairDesign_0.LandingDepthMm);
			int storyIndex = kLAJnfJZruUruq6V3mRT.StoryIndex;
			double num6 = MyGeA0ywTjX(steelStairDesign_0, i);
			double num7 = num6 + steelStairDesign_0.StringerInsetMm;
			double num8 = num6 + steelStairDesign_0.StairWidthMm - steelStairDesign_0.StringerInsetMm;
			double num9 = Math.Max(0.0, steelStairDesign_0.StringerProfile.SectionWidthMm / 2.0);
			gCoeAyZt4Q5(steelStairGeometry_0, kLAJnfJZruUruq6V3mRT, kLAJnfJZruUruq6V3mRT2, num4, num5, num7, storyIndex, i, "A", (i != 0) ? steelStairDesign_0.LandingBeamProfile.SectionHeightMm : 0.0);
			gCoeAyZt4Q5(steelStairGeometry_0, kLAJnfJZruUruq6V3mRT, kLAJnfJZruUruq6V3mRT2, num4, num5, num8, storyIndex, i, "B", (i != 0) ? steelStairDesign_0.LandingBeamProfile.SectionHeightMm : 0.0);
			steelStairGeometry_0.Flights.Add(new StairFlightGeometry
			{
				StoryIndex = storyIndex,
				FlightIndex = i,
				StartsAtBaseFoot = (i == 0),
				RiserCount = num,
				TreadCount = num2,
				ActualRiserMm = kLAJnfJZruUruq6V3mRT.RiserHeightToNextMm,
				ActualTreadMm = num3,
				StartX = num4,
				EndX = num5,
				LaneMinY = num6,
				LaneMaxY = num6 + steelStairDesign_0.StairWidthMm,
				StringerYA = num7,
				StringerYB = num8,
				BottomZ = kLAJnfJZruUruq6V3mRT.ElevationMm,
				TopZ = kLAJnfJZruUruq6V3mRT2.ElevationMm,
				FromLandingIndex = i,
				ToLandingIndex = i + 1
			});
			if (steelStairDesign_0.CreateTreadsAndLandings)
			{
				double num10 = ((num5 < num4) ? (-1.0) : 1.0);
				double num11 = Math.Max(20.0, num3 - steelStairDesign_0.TreadGapMm);
				for (int j = 1; j <= num2; j++)
				{
					double num12 = num4 + num10 * num3 * ((double)j - 0.5);
					double topZ = kLAJnfJZruUruq6V3mRT.ElevationMm + kLAJnfJZruUruq6V3mRT.RiserHeightToNextMm * (double)j;
					steelStairGeometry_0.Plates.Add(new StairPlateGeometry
					{
						Role = SteelStairPlateRole.Tread,
						MinX = num12 - num11 / 2.0,
						MaxX = num12 + num11 / 2.0,
						MinY = num7 + num9,
						MaxY = num8 - num9,
						TopZ = topZ,
						ThicknessMm = steelStairDesign_0.TreadPlateThicknessMm,
						StoryIndex = storyIndex,
						FlightIndex = i,
						StepIndex = j
					});
				}
			}
		}
	}

	private static void OZveAr4IJpx(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, IReadOnlyList<KLAJnfJZruUruq6V3mRT> ireadOnlyList_0)
	{
		if (!steelStairDesign_0.CreateRailing)
		{
			return;
		}
		for (int i = 1; i < ireadOnlyList_0.Count; i++)
		{
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT = ireadOnlyList_0[i];
			double num = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : 0.0);
			double num2 = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? steelStairGeometry_0.TotalLengthMm : steelStairDesign_0.LandingDepthMm);
			double double_ = ((!kLAJnfJZruUruq6V3mRT.IsLeft) ? num2 : num);
			List<double> list = QyweAIj8UqU(steelStairDesign_0, steelStairGeometry_0);
			double double_2 = list[0];
			double double_3 = list[list.Count - 1];
			tf1eAXfp4Md(steelStairGeometry_0, steelStairDesign_0, new SteelStairStairPoint3(double_, double_2, kLAJnfJZruUruq6V3mRT.ElevationMm), new SteelStairStairPoint3(double_, double_3, kLAJnfJZruUruq6V3mRT.ElevationMm), kLAJnfJZruUruq6V3mRT.StoryIndex, -1);
			tf1eAXfp4Md(steelStairGeometry_0, steelStairDesign_0, new SteelStairStairPoint3(num, double_2, kLAJnfJZruUruq6V3mRT.ElevationMm), new SteelStairStairPoint3(num2, double_2, kLAJnfJZruUruq6V3mRT.ElevationMm), kLAJnfJZruUruq6V3mRT.StoryIndex, -1);
			tf1eAXfp4Md(steelStairGeometry_0, steelStairDesign_0, new SteelStairStairPoint3(num, double_3, kLAJnfJZruUruq6V3mRT.ElevationMm), new SteelStairStairPoint3(num2, double_3, kLAJnfJZruUruq6V3mRT.ElevationMm), kLAJnfJZruUruq6V3mRT.StoryIndex, -1);
		}
		for (int j = 0; j + 1 < ireadOnlyList_0.Count; j++)
		{
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT2 = ireadOnlyList_0[j];
			KLAJnfJZruUruq6V3mRT kLAJnfJZruUruq6V3mRT3 = ireadOnlyList_0[j + 1];
			double double_4 = ((!kLAJnfJZruUruq6V3mRT2.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : steelStairDesign_0.LandingDepthMm);
			double double_5 = ((!kLAJnfJZruUruq6V3mRT3.IsLeft) ? (steelStairDesign_0.LandingDepthMm + steelStairDesign_0.FlightRunMm) : steelStairDesign_0.LandingDepthMm);
			double num3 = MyGeA0ywTjX(steelStairDesign_0, j);
			double double_6 = kLAJnfJZruUruq6V3mRT2.ElevationMm + kLAJnfJZruUruq6V3mRT2.RiserHeightToNextMm;
			double[] array = new double[2]
			{
				num3 + steelStairDesign_0.StringerInsetMm,
				num3 + steelStairDesign_0.StairWidthMm - steelStairDesign_0.StringerInsetMm
			};
			foreach (double double_7 in array)
			{
				tf1eAXfp4Md(steelStairGeometry_0, steelStairDesign_0, new SteelStairStairPoint3(double_4, double_7, double_6), new SteelStairStairPoint3(double_5, double_7, kLAJnfJZruUruq6V3mRT3.ElevationMm), kLAJnfJZruUruq6V3mRT2.StoryIndex, j);
			}
		}
	}

	private static void tf1eAXfp4Md(SteelStairGeometry steelStairGeometry_0, SteelStairDesign steelStairDesign_0, SteelStairStairPoint3 steelStairStairPoint3_0, SteelStairStairPoint3 steelStairStairPoint3_1, int int_0, int int_1)
	{
		double num = steelStairStairPoint3_1.X - steelStairStairPoint3_0.X;
		double num2 = steelStairStairPoint3_1.Y - steelStairStairPoint3_0.Y;
		double num3 = steelStairStairPoint3_1.Z - steelStairStairPoint3_0.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		int num5 = Math.Max(1, (int)Math.Ceiling(num4 / steelStairDesign_0.RailingPostSpacingMm));
		SteelStairStairPoint3 steelStairStairPoint32 = null;
		for (int i = 0; i <= num5; i++)
		{
			double num6 = (double)i / (double)num5;
			SteelStairStairPoint3 steelStairStairPoint33 = new SteelStairStairPoint3(steelStairStairPoint3_0.X + num * num6, steelStairStairPoint3_0.Y + num2 * num6, steelStairStairPoint3_0.Z + num3 * num6);
			SteelStairStairPoint3 steelStairStairPoint34 = new SteelStairStairPoint3(steelStairStairPoint33.X, steelStairStairPoint33.Y, steelStairStairPoint33.Z + steelStairDesign_0.RailingHeightMm);
			steelStairGeometry_0.RailingMembers.Add(new StairMemberLine
			{
				Role = SteelStairMemberRole.RailingPost,
				Start = steelStairStairPoint33,
				End = steelStairStairPoint34,
				StoryIndex = int_0,
				FlightIndex = int_1
			});
			if (steelStairStairPoint32 != null)
			{
				steelStairGeometry_0.RailingMembers.Add(new StairMemberLine
				{
					Role = SteelStairMemberRole.Handrail,
					Start = steelStairStairPoint32,
					End = steelStairStairPoint34,
					StoryIndex = int_0,
					FlightIndex = int_1
				});
			}
			steelStairStairPoint32 = steelStairStairPoint34;
		}
	}

	private static double MyGeA0ywTjX(SteelStairDesign steelStairDesign_0, int int_0)
	{
		if (int_0 % 2 == 0)
		{
			return 0.0;
		}
		return steelStairDesign_0.StairWidthMm + steelStairDesign_0.FlightGapMm;
	}

	private static void ebkeA2H3cws(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, IReadOnlyList<KLAJnfJZruUruq6V3mRT> ireadOnlyList_0, int int_0, double double_0, double double_1)
	{
		List<double> list = QyweAIj8UqU(steelStairDesign_0, steelStairGeometry_0);
		double num = Math.Max(0.0, steelStairDesign_0.LandingBeamProfile.SectionWidthMm / 2.0);
		double num2 = list[0] + num;
		double num3 = list[list.Count - 1] - num;
		if (num3 - num2 >= 5.0)
		{
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.LandingBeam, double_0, num2, double_1, double_0, num3, double_1, ireadOnlyList_0[int_0].StoryIndex, -1);
		}
	}

	private static void CsVeAfGUu87(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, IReadOnlyList<KLAJnfJZruUruq6V3mRT> ireadOnlyList_0, int int_0, double double_0, double double_1, double double_2)
	{
		List<double> list = QyweAIj8UqU(steelStairDesign_0, steelStairGeometry_0);
		for (int i = 0; i < list.Count; i++)
		{
			bool bool_ = i % 2 == 1;
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.LandingBeam, double_0, list[i], double_2, double_1, list[i], double_2, ireadOnlyList_0[int_0].StoryIndex, -1, "", -1, bool_);
		}
	}

	private static List<double> QyweAIj8UqU(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0)
	{
		return new List<double>
		{
			steelStairDesign_0.StringerInsetMm,
			steelStairDesign_0.StairWidthMm - steelStairDesign_0.StringerInsetMm,
			steelStairDesign_0.StairWidthMm + steelStairDesign_0.FlightGapMm + steelStairDesign_0.StringerInsetMm,
			steelStairGeometry_0.TotalWidthMm - steelStairDesign_0.StringerInsetMm
		};
	}

	private static void gCoeAyZt4Q5(SteelStairGeometry steelStairGeometry_0, KLAJnfJZruUruq6V3mRT klajnfJZruUruq6V3mRT_0, KLAJnfJZruUruq6V3mRT klajnfJZruUruq6V3mRT_1, double double_0, double double_1, double double_2, int int_0, int int_1, string string_0, double double_3)
	{
		double riserHeightToNextMm = klajnfJZruUruq6V3mRT_0.RiserHeightToNextMm;
		double_3 = Math.Max(0.0, double_3);
		string string_1 = $"SS-S{int_0}-F{int_1}-{string_0}";
		bool flag = double_1 < double_0;
		bool flag2 = string_0 == "B" != flag;
		List<SteelStairStairPoint3> list = new List<SteelStairStairPoint3>
		{
			new SteelStairStairPoint3(double_0, double_2, klajnfJZruUruq6V3mRT_0.ElevationMm - double_3),
			new SteelStairStairPoint3(double_0, double_2, klajnfJZruUruq6V3mRT_0.ElevationMm + riserHeightToNextMm),
			new SteelStairStairPoint3(double_1, double_2, klajnfJZruUruq6V3mRT_1.ElevationMm)
		};
		for (int i = 0; i + 1 < list.Count; i++)
		{
			bool bool_ = flag2;
			ge9eASygJLi(steelStairGeometry_0, SteelStairMemberRole.Stringer, list[i].X, list[i].Y, list[i].Z, list[i + 1].X, list[i + 1].Y, list[i + 1].Z, int_0, int_1, string_1, i, bool_);
		}
	}

	private static void ge9eASygJLi(SteelStairGeometry steelStairGeometry_0, SteelStairMemberRole steelStairMemberRole_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, int int_0, int int_1, string string_0 = "", int int_2 = -1, bool bool_0 = false)
	{
		steelStairGeometry_0.StructuralMembers.Add(new StairMemberLine
		{
			Role = steelStairMemberRole_0,
			Start = new SteelStairStairPoint3(double_0, double_1, double_2),
			End = new SteelStairStairPoint3(double_3, double_4, double_5),
			StoryIndex = int_0,
			FlightIndex = int_1,
			ContinuousPathId = string_0,
			SegmentIndex = int_2,
			MirrorSection = bool_0
		});
	}

	internal static bool xSxGw9QPymNBq7l4Ccl9()
	{
		return R4cy5dQPIX3VIICMsIbV == null;
	}
}
