using System;
using System.Globalization;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Persistence;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftJsonSerializer
{
	private readonly JsonSerializerSettings lIxldpt9Nts = new JsonSerializerSettings
	{
		Culture = CultureInfo.InvariantCulture,
		DateFormatHandling = DateFormatHandling.IsoDateFormat,
		DateTimeZoneHandling = DateTimeZoneHandling.Utc,
		Formatting = Formatting.Indented,
		MissingMemberHandling = MissingMemberHandling.Error,
		NullValueHandling = NullValueHandling.Ignore,
		Converters = { (JsonConverter)new StringEnumConverter() }
	};

	private static object bLr7T0Qf17px415CYwVb;

	public string pFFldYYBlTN(DraftDocument draftDocument_0, DateTime dateTime_0)
	{
		return JsonConvert.SerializeObject(DraftDocumentMapper.Sx4ldIDZD5c(draftDocument_0, dateTime_0), lIxldpt9Nts);
	}

	public DraftDocument gQLlddFUiGH(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			throw new ArgumentException("Noi dung draft khong duoc rong.", "json");
		}
		return DraftDocumentMapper.aT6ldyx0yXP(JsonConvert.DeserializeObject<DraftDocumentDto>(string_0, lIxldpt9Nts) ?? throw new JsonSerializationException("Khong doc duoc noi dung draft."));
	}

	internal static bool So7hiKQf76VWqdGcvqSN()
	{
		return bLr7T0Qf17px415CYwVb == null;
	}
}
