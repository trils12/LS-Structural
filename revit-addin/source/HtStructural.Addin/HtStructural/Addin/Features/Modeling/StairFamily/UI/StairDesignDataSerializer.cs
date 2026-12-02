using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class StairDesignDataSerializer
{
	private sealed class StairDesignPayload
	{
		private static object zDCIIryBy1Neluhfu8Bu;

		[JsonProperty("Version")]
		public int Version { get; set; }

		[JsonProperty("DesignId")]
		public string DesignId { get; set; }

		[JsonProperty("Preset")]
		public StairPreset Preset { get; set; }

		[JsonProperty("InputMode")]
		public StairInputMode InputMode { get; set; }

		[JsonProperty("FlightCount")]
		public int FlightCount { get; set; }

		[JsonProperty("FloorToFloorMm")]
		public double FloorToFloorMm { get; set; }

		[JsonProperty("StairWidthMm")]
		public double StairWidthMm { get; set; }

		[JsonProperty("PreferredRiserMm")]
		public double PreferredRiserMm { get; set; }

		[JsonProperty("TreadMm")]
		public double TreadMm { get; set; }

		[JsonProperty("LandingDepthMm")]
		public double LandingDepthMm { get; set; }

		[JsonProperty("WaistThicknessMm")]
		public double WaistThicknessMm { get; set; }

		[JsonProperty("IsZigzag")]
		public bool IsZigzag { get; set; }

		[JsonProperty("ZigzagThicknessMm")]
		public double ZigzagThicknessMm { get; set; }

		[JsonProperty("MortarThicknessMm")]
		public double MortarThicknessMm { get; set; }

		[JsonProperty("FlightGapMm")]
		public double FlightGapMm { get; set; }

		[JsonProperty("PlanRotationDeg")]
		public double PlanRotationDeg { get; set; }

		[JsonProperty("PlanMirrored")]
		public bool PlanMirrored { get; set; }

		[JsonProperty("TreadFinishMm")]
		public double TreadFinishMm { get; set; }

		[JsonProperty("RiserFinishMm")]
		public double RiserFinishMm { get; set; }

		[JsonProperty("NosingLengthMm")]
		public double NosingLengthMm { get; set; }

		[JsonProperty("LandingBeamWidthMm")]
		public double LandingBeamWidthMm { get; set; }

		[JsonProperty("LandingBeamHeightMm")]
		public double LandingBeamHeightMm { get; set; }

		[JsonProperty("LandingBeams")]
		public List<StairLandingBeam> LandingBeams { get; set; }

		[JsonProperty("WinderStepCount")]
		public int WinderStepCount { get; set; }

		[JsonProperty("FirstWinderStepCount")]
		public int FirstWinderStepCount { get; set; }

		[JsonProperty("SecondWinderStepCount")]
		public int SecondWinderStepCount { get; set; }

		[JsonProperty("CustomRisersFlight1")]
		public int CustomRisersFlight1 { get; set; }

		[JsonProperty("CustomRisersFlight2")]
		public int CustomRisersFlight2 { get; set; }

		[JsonProperty("CustomRisersFlight3")]
		public int CustomRisersFlight3 { get; set; }

		[JsonProperty("CustomLengthFlight1Mm")]
		public double CustomLengthFlight1Mm { get; set; }

		[JsonProperty("CustomLengthFlight2Mm")]
		public double CustomLengthFlight2Mm { get; set; }

		[JsonProperty("CustomLengthFlight3Mm")]
		public double CustomLengthFlight3Mm { get; set; }

		[JsonProperty("TypeName")]
		public string TypeName { get; set; }

		[JsonProperty("ImportedPlan")]
		public StairImportedPlan ImportedPlan { get; set; }

		[JsonProperty("Rebar2D")]
		public Stair2DRebarConfig Rebar2D { get; set; }

		public StairLayout ToLayout()
		{
			int num = Math.Max(2, WinderStepCount);
			int num2 = ((FirstWinderStepCount <= 0) ? (num / 2) : FirstWinderStepCount);
			int val = ((SecondWinderStepCount <= 0) ? (num - num2) : SecondWinderStepCount);
			return new StairLayout
			{
				Preset = Preset,
				InputMode = InputMode,
				FlightCount = FlightCount,
				FloorToFloorMm = FloorToFloorMm,
				StairWidthMm = StairWidthMm,
				PreferredRiserMm = PreferredRiserMm,
				TreadMm = TreadMm,
				LandingDepthMm = LandingDepthMm,
				WaistThicknessMm = WaistThicknessMm,
				IsZigzag = IsZigzag,
				ZigzagThicknessMm = ((ZigzagThicknessMm <= 0.0) ? 100.0 : ZigzagThicknessMm),
				MortarThicknessMm = MortarThicknessMm,
				FlightGapMm = FlightGapMm,
				PlanRotationDeg = PlanRotationDeg,
				PlanMirrored = PlanMirrored,
				TreadFinishMm = TreadFinishMm,
				RiserFinishMm = RiserFinishMm,
				NosingLengthMm = NosingLengthMm,
				LandingBeamWidthMm = ((LandingBeamWidthMm <= 0.0) ? 200.0 : LandingBeamWidthMm),
				LandingBeamHeightMm = ((LandingBeamHeightMm <= 0.0) ? 300.0 : LandingBeamHeightMm),
				LandingBeams = (LandingBeams ?? new List<StairLandingBeam>()),
				WinderStepCount = ((WinderStepCount <= 0) ? 6 : WinderStepCount),
				FirstWinderStepCount = Math.Max(1, num2),
				SecondWinderStepCount = Math.Max(1, val),
				CustomRisersFlight1 = CustomRisersFlight1,
				CustomRisersFlight2 = CustomRisersFlight2,
				CustomRisersFlight3 = CustomRisersFlight3,
				CustomLengthFlight1Mm = CustomLengthFlight1Mm,
				CustomLengthFlight2Mm = CustomLengthFlight2Mm,
				CustomLengthFlight3Mm = CustomLengthFlight3Mm,
				TypeNameOverride = (TypeName ?? string.Empty),
				ImportedPlan = ImportedPlan,
				Rebar2D = (Rebar2D ?? new Stair2DRebarConfig())
			};
		}

		internal static bool pPmhFZyBSX6ljRVqj5Zx()
		{
			return zDCIIryBy1Neluhfu8Bu == null;
		}
	}

	private static readonly JsonSerializerSettings g2Pc4yA531L;

	private static object mrp3UdrUnmNkAcd0a293;

	public static string zX3c4rrXUHh(StairLayout stairLayout_0)
	{
		if (stairLayout_0 != null)
		{
			if (string.IsNullOrWhiteSpace(stairLayout_0.DesignId))
			{
				stairLayout_0.DesignId = Guid.NewGuid().ToString("D");
			}
			return stairLayout_0.DesignId;
		}
		throw new ArgumentNullException("layout");
	}

	public static string Rrgc4X58D15(StairLayout stairLayout_0)
	{
		zX3c4rrXUHh(stairLayout_0);
		return JsonConvert.SerializeObject(new StairDesignPayload
		{
			Version = 16,
			DesignId = stairLayout_0.DesignId,
			Preset = stairLayout_0.Preset,
			InputMode = stairLayout_0.InputMode,
			FlightCount = stairLayout_0.FlightCount,
			FloorToFloorMm = stairLayout_0.FloorToFloorMm,
			StairWidthMm = stairLayout_0.StairWidthMm,
			PreferredRiserMm = stairLayout_0.PreferredRiserMm,
			TreadMm = stairLayout_0.TreadMm,
			LandingDepthMm = stairLayout_0.LandingDepthMm,
			WaistThicknessMm = stairLayout_0.WaistThicknessMm,
			IsZigzag = stairLayout_0.IsZigzag,
			ZigzagThicknessMm = stairLayout_0.ZigzagThicknessMm,
			MortarThicknessMm = stairLayout_0.MortarThicknessMm,
			FlightGapMm = stairLayout_0.FlightGapMm,
			PlanRotationDeg = stairLayout_0.PlanRotationDeg,
			PlanMirrored = stairLayout_0.PlanMirrored,
			TreadFinishMm = stairLayout_0.TreadFinishMm,
			RiserFinishMm = stairLayout_0.RiserFinishMm,
			NosingLengthMm = stairLayout_0.NosingLengthMm,
			LandingBeamWidthMm = stairLayout_0.LandingBeamWidthMm,
			LandingBeamHeightMm = stairLayout_0.LandingBeamHeightMm,
			LandingBeams = stairLayout_0.LandingBeams,
			WinderStepCount = ((stairLayout_0.Preset != StairPreset.ThreeFlightUWinder) ? stairLayout_0.WinderStepCount : (stairLayout_0.FirstWinderStepCount + stairLayout_0.SecondWinderStepCount)),
			FirstWinderStepCount = stairLayout_0.FirstWinderStepCount,
			SecondWinderStepCount = stairLayout_0.SecondWinderStepCount,
			CustomRisersFlight1 = stairLayout_0.CustomRisersFlight1,
			CustomRisersFlight2 = stairLayout_0.CustomRisersFlight2,
			CustomRisersFlight3 = stairLayout_0.CustomRisersFlight3,
			CustomLengthFlight1Mm = stairLayout_0.CustomLengthFlight1Mm,
			CustomLengthFlight2Mm = stairLayout_0.CustomLengthFlight2Mm,
			CustomLengthFlight3Mm = stairLayout_0.CustomLengthFlight3Mm,
			TypeName = stairLayout_0.TypeNameOverride,
			ImportedPlan = stairLayout_0.ImportedPlan,
			Rebar2D = (stairLayout_0.Rebar2D ?? new Stair2DRebarConfig())
		}, g2Pc4yA531L);
	}

	public static bool jQEc40UXqlH(object object_1, out StairLayout stairLayout_0, out string string_0)
	{
		stairLayout_0 = null;
		string_0 = string.Empty;
		if (object_1 == null)
		{
			string_0 = "Doi tuong duoc chon khong co Family Type hop le.";
			return false;
		}
		string value = ((Element)object_1).LookupParameter("HT_Stair_DesignData")?.AsString();
		if (!string.IsNullOrWhiteSpace(value))
		{
			try
			{
				StairDesignPayload stairDesignPayload = JsonConvert.DeserializeObject<StairDesignPayload>(value, g2Pc4yA531L);
				StairLayout obj;
				object obj2;
				if (stairDesignPayload != null)
				{
					stairLayout_0 = stairDesignPayload.ToLayout();
					obj = stairLayout_0;
					if (!string.IsNullOrWhiteSpace(stairDesignPayload.DesignId))
					{
						obj2 = stairDesignPayload.DesignId;
					}
					else
					{
						Parameter parameter = ((Element)object_1).LookupParameter("HT_Stair_DesignId");
						if (parameter != null)
						{
							obj2 = parameter.AsString();
							if (obj2 != null)
							{
								goto IL_0049;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = string.Empty;
					}
					goto IL_0049;
				}
				throw new InvalidOperationException("Du lieu rong.");
				IL_009c:
				object obj3;
				object obj4;
				((StairLayout)obj3).SourceFamilyName = (string)obj4;
				stairLayout_0.SourceTypeName = ((Element)object_1).Name;
				stairLayout_0.TypeNameOverride = ((Element)object_1).Name;
				string_0 = $"Da nap du lieu thiet ke tu Family '{stairLayout_0.SourceFamilyName}', Type '{stairLayout_0.SourceTypeName}'.";
				return true;
				IL_0049:
				obj.DesignId = (string)obj2;
				obj3 = stairLayout_0;
				Family family = ((FamilySymbol)object_1).Family;
				if (family != null)
				{
					obj4 = family.Name;
					if (obj4 != null)
					{
						goto IL_009c;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = string.Empty;
				goto IL_009c;
			}
			catch (Exception ex)
			{
				string_0 = "Du lieu HT_Stair_DesignData khong doc duoc: " + ex.Message;
				return false;
			}
		}
		stairLayout_0 = BKjc42OAiyy(object_1);
		if (stairLayout_0 == null)
		{
			string_0 = "Family duoc chon khong co du lieu HT Stair.";
			return false;
		}
		string_0 = "Da nap cac tham so co san cua Family cu. Hay kiem tra lai phuong thuc chia bac va so bac tung ve.";
		return true;
	}

	private static StairLayout BKjc42OAiyy(object object_1)
	{
		Parameter parameter = ((Element)object_1).LookupParameter("HT_Stair_Width");
		Parameter parameter2 = ((Element)object_1).LookupParameter("HT_Floor_To_Floor");
		object obj;
		if (parameter != null && parameter2 != null)
		{
			Family family = ((FamilySymbol)object_1).Family;
			if (family == null)
			{
				obj = null;
			}
			else
			{
				obj = family.Name;
				if (obj != null)
				{
					goto IL_003a;
				}
			}
			obj = string.Empty;
			goto IL_003a;
		}
		return null;
		IL_01e7:
		StairLayout stairLayout2;
		object obj2;
		stairLayout2.SourceFamilyName = (string)obj2;
		stairLayout2.SourceTypeName = ((Element)object_1).Name;
		Parameter parameter3 = ((Element)object_1).LookupParameter("HT_Stair_DesignId");
		object obj3;
		if (parameter3 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = parameter3.AsString();
			if (obj3 != null)
			{
				goto IL_0210;
			}
		}
		obj3 = string.Empty;
		goto IL_0210;
		IL_0210:
		stairLayout2.DesignId = (string)obj3;
		return stairLayout2;
		IL_003a:
		StairPreset stairPreset = dvIc4IqSh7w((string)obj);
		stairLayout2 = new StairLayout
		{
			Preset = stairPreset,
			FlightCount = ((stairPreset == StairPreset.Straight) ? 1 : ((stairPreset != StairPreset.ThreeFlightU && stairPreset != StairPreset.ThreeFlightUWinder) ? 2 : 3)),
			InputMode = StairInputMode.ByPreferredRiser,
			StairWidthMm = HP7c4fDpUvU(parameter, 1200.0),
			FloorToFloorMm = HP7c4fDpUvU(parameter2, 3600.0),
			PreferredRiserMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Riser_Height"), 160.0),
			TreadMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Tread_Depth"), 300.0),
			LandingDepthMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Landing_Depth"), 1200.0),
			WaistThicknessMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Waist_Thickness"), 150.0),
			IsZigzag = false,
			ZigzagThicknessMm = 100.0,
			MortarThicknessMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Mortar_Thickness"), 20.0),
			FlightGapMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Flight_Gap"), 100.0),
			TreadFinishMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Tread_Finish"), 0.0),
			RiserFinishMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Riser_Finish"), 0.0),
			NosingLengthMm = HP7c4fDpUvU(((Element)object_1).LookupParameter("HT_Nosing_Length"), 0.0),
			TypeNameOverride = ((Element)object_1).Name
		};
		Family family2 = ((FamilySymbol)object_1).Family;
		if (family2 != null)
		{
			obj2 = family2.Name;
			if (obj2 != null)
			{
				goto IL_01e7;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_01e7;
	}

	private static double HP7c4fDpUvU(Parameter parameter_0, double double_0)
	{
		if (parameter_0 != null && parameter_0.StorageType == StorageType.Double)
		{
			return UnitUtils.ConvertFromInternalUnits(parameter_0.AsDouble(), UnitTypeId.Millimeters);
		}
		return double_0;
	}

	private static StairPreset dvIc4IqSh7w(string string_0)
	{
		if (string_0.IndexOf("DetailPlan", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return StairPreset.CustomDetailPlan;
		}
		if (string_0.IndexOf("ThreeFlightUWinder", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (string_0.IndexOf("ThreeFlightU", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (string_0.IndexOf("LShapeWinder", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (string_0.IndexOf("LShape", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (string_0.IndexOf("UShape", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return StairPreset.UShape;
						}
						return StairPreset.Straight;
					}
					return StairPreset.LShape;
				}
				return StairPreset.LShapeWinder;
			}
			return StairPreset.ThreeFlightU;
		}
		return StairPreset.ThreeFlightUWinder;
	}

	static StairDesignDataSerializer()
	{
		g2Pc4yA531L = new JsonSerializerSettings
		{
			Formatting = Formatting.None,
			NullValueHandling = NullValueHandling.Ignore
		};
	}

	internal static bool rRPHYdrUsWV57oTc66K8()
	{
		return mrp3UdrUnmNkAcd0a293 == null;
	}
}
