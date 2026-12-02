using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class SteelStairSessionSerializer
{
	internal static object h8oTkeQPAAgyvqM0ZloF;

	private static JsonSerializerSettings Settings(bool indented)
	{
		return new JsonSerializerSettings
		{
			ObjectCreationHandling = ObjectCreationHandling.Replace,
			NullValueHandling = NullValueHandling.Ignore,
			MissingMemberHandling = MissingMemberHandling.Ignore,
			Formatting = (indented ? Formatting.Indented : Formatting.None)
		};
	}

	public static string PjkeFk9d4kA(object object_1, bool bool_0)
	{
		return JsonConvert.SerializeObject(object_1, Settings(bool_0));
	}

	public static SteelStairDesign yjoeFANmHsJ(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			return V2NeFtFKLgD(JsonConvert.DeserializeObject<SteelStairDesign>(string_0, Settings(indented: false)));
		}
		return null;
	}

	public static SteelStairDesign ERweFF476lg(object object_1)
	{
		if (object_1 != null)
		{
			return yjoeFANmHsJ(PjkeFk9d4kA(object_1, bool_0: false));
		}
		return null;
	}

	public static string xwleFYkgF0y(object object_1)
	{
		if (object_1 == null)
		{
			return null;
		}
		JObject jObject = JObject.FromObject(object_1, JsonSerializer.Create(Settings(indented: false)));
		jObject.Remove("SavedAtUtc");
		return jObject.ToString(Formatting.None);
	}

	public static void WhSeFdijMXY(string string_0, SteelStairDesign steelStairDesign_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			throw new ArgumentNullException("path");
		}
		SteelStairSessionFile value = new SteelStairSessionFile
		{
			SavedAtUtc = DateTime.UtcNow,
			Design = steelStairDesign_0
		};
		File.WriteAllText(string_0, JsonConvert.SerializeObject(value, Settings(indented: true)), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static SteelStairDesign VWgeFp2Gs1E(string string_0)
	{
		JObject jObject = JObject.Parse(File.ReadAllText(string_0, Encoding.UTF8));
		JToken jToken = jObject["Design"];
		SteelStairDesign steelStairDesign_ = ((jToken == null) ? jObject.ToObject<SteelStairDesign>(JsonSerializer.Create(Settings(indented: false))) : jToken.ToObject<SteelStairDesign>(JsonSerializer.Create(Settings(indented: false))));
		steelStairDesign_ = V2NeFtFKLgD(steelStairDesign_);
		if (steelStairDesign_ == null || steelStairDesign_.Levels == null)
		{
			throw new InvalidDataException("File không phải phiên thiết kế cầu thang thép HtStructural.");
		}
		return steelStairDesign_;
	}

	private static SteelStairDesign V2NeFtFKLgD(SteelStairDesign steelStairDesign_0)
	{
		if (steelStairDesign_0 != null)
		{
			if (string.IsNullOrWhiteSpace(steelStairDesign_0.DesignId))
			{
				steelStairDesign_0.DesignId = Guid.NewGuid().ToString("N");
			}
			if (steelStairDesign_0.Levels == null)
			{
				steelStairDesign_0.Levels = new List<SteelStairLevel>();
			}
			if (steelStairDesign_0.Construction == null)
			{
				steelStairDesign_0.Construction = new SteelStairConstructionSettings();
			}
			if (steelStairDesign_0.Drawing == null)
			{
				steelStairDesign_0.Drawing = new SteelStairDrawingSettings();
			}
			if (steelStairDesign_0.ViewEdits == null)
			{
				steelStairDesign_0.ViewEdits = new List<StairViewEdit>();
			}
			if (steelStairDesign_0.Placement == null)
			{
				steelStairDesign_0.Placement = new SteelStairPlacementInfo();
			}
			if (steelStairDesign_0.ColumnProfile == null)
			{
				steelStairDesign_0.ColumnProfile = new SteelStairProfileReference();
			}
			if (steelStairDesign_0.LandingBeamProfile == null)
			{
				steelStairDesign_0.LandingBeamProfile = new SteelStairProfileReference();
			}
			if (steelStairDesign_0.StringerProfile == null)
			{
				steelStairDesign_0.StringerProfile = new SteelStairProfileReference();
			}
			{
				foreach (StairViewEdit viewEdit in steelStairDesign_0.ViewEdits)
				{
					if (viewEdit.Overrides == null)
					{
						viewEdit.Overrides = new List<StairAnnotationOverride>();
					}
					if (viewEdit.Manual == null)
					{
						viewEdit.Manual = new List<StairManualAnnotation>();
					}
				}
				return steelStairDesign_0;
			}
		}
		return null;
	}

	internal static bool diOjwVQPFG0HVkfcHvgG()
	{
		return h8oTkeQPAAgyvqM0ZloF == null;
	}
}
