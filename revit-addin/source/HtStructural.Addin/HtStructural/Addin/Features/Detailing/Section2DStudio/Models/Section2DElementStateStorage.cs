using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Services;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public static class Section2DElementStateStorage
{
	private static readonly Guid xR1Cb74ZLWp;

	private static readonly Dictionary<string, Dictionary<string, Section2DElementStateDto>> pSoCbOEmEGs;

	internal static object Cpw87mw4cwVlsmi4vJUQ;

	public static string DMnCb2FwxDW(Document document_0)
	{
		if (document_0 == null)
		{
			return "SampleDoc";
		}
		string text = (string.IsNullOrWhiteSpace(document_0.PathName) ? (document_0.Title ?? "UntitledDoc") : document_0.PathName);
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (c == ':' || c == '\\' || c == '/' || Enumerable.Contains(invalidFileNameChars, c))
			{
				stringBuilder.Append('_');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		string text3 = stringBuilder.ToString();
		if (text3.Length > 90)
		{
			text3 = text3.Substring(text3.Length - 90);
		}
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		return "DefaultDoc";
	}

	public static string mGqCbfT7pPV(Section2DElementItem section2DElementItem_0)
	{
		if (section2DElementItem_0 == null)
		{
			return "";
		}
		return $"{(int)section2DElementItem_0.Category}_{section2DElementItem_0.Mark?.Trim()}_{section2DElementItem_0.LevelName?.Trim()}";
	}

	private static string RvpCbIix2gO(string string_0)
	{
		string text = Path.Combine(Section2DPresetStorage.d0ACvMSdWdP(), "ElementCache");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, string_0 + ".json");
	}

	private static Dictionary<string, Section2DElementStateDto> QaFCbyIojup(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			string_0 = "SampleDoc";
		}
		if (!pSoCbOEmEGs.TryGetValue(string_0, out var value) || value == null)
		{
			Dictionary<string, Section2DElementStateDto> dictionary = new Dictionary<string, Section2DElementStateDto>(StringComparer.OrdinalIgnoreCase);
			try
			{
				string path = RvpCbIix2gO(string_0);
				if (File.Exists(path))
				{
					Dictionary<string, Section2DElementStateDto> dictionary2 = JsonConvert.DeserializeObject<Dictionary<string, Section2DElementStateDto>>(File.ReadAllText(path, Encoding.UTF8));
					if (dictionary2 != null)
					{
						foreach (KeyValuePair<string, Section2DElementStateDto> item in dictionary2)
						{
							dictionary[item.Key] = item.Value;
						}
					}
				}
			}
			catch
			{
			}
			pSoCbOEmEGs[string_0] = dictionary;
			return dictionary;
		}
		return value;
	}

	public static Section2DElementStateDto CIKCbSy4JJt(Section2DElementItem section2DElementItem_0)
	{
		Section2DElementStateDto section2DElementStateDto = new Section2DElementStateDto
		{
			Category = section2DElementItem_0.Category,
			FoundationSubType = section2DElementItem_0.FoundationSubType,
			Mark = (section2DElementItem_0.Mark ?? ""),
			LevelName = (section2DElementItem_0.LevelName ?? ""),
			WidthMm = section2DElementItem_0.WidthMm,
			HeightMm = section2DElementItem_0.HeightMm,
			LengthMm = section2DElementItem_0.LengthMm,
			SlabLeftThickMm = section2DElementItem_0.SlabLeftThickMm,
			SlabRightThickMm = section2DElementItem_0.SlabRightThickMm,
			BaseHeightH1Mm = section2DElementItem_0.BaseHeightH1Mm,
			ChamferHeightH2Mm = section2DElementItem_0.ChamferHeightH2Mm,
			ColWidthMm = section2DElementItem_0.ColWidthMm,
			ColDepthMm = section2DElementItem_0.ColDepthMm,
			GridAxisName = (section2DElementItem_0.GridAxisName ?? "1"),
			SupportLeftMm = section2DElementItem_0.SupportLeftMm,
			SupportRightMm = section2DElementItem_0.SupportRightMm
		};
		Section2DRebarSpec rebarSpec = section2DElementItem_0.RebarSpec;
		object obj;
		if (rebarSpec == null)
		{
			obj = null;
		}
		else
		{
			obj = rebarSpec.Clone();
			if (obj != null)
			{
				goto IL_00f0;
			}
		}
		obj = new Section2DRebarSpec();
		goto IL_00f0;
		IL_00f0:
		section2DElementStateDto.RebarSpec = (Section2DRebarSpec)obj;
		section2DElementStateDto.CreatedViewIdValues = ((section2DElementItem_0.CreatedViewIds != null) ? ((IEnumerable<ElementId>)section2DElementItem_0.CreatedViewIds).Select((Func<ElementId, long>)((ElementId x) => x.bqynAg4Pog4())).ToList() : new List<long>());
		section2DElementStateDto.StatusText = section2DElementItem_0.StatusText ?? "";
		section2DElementStateDto.UpdatedAtIso = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);
		return section2DElementStateDto;
	}

	public static void raACbW2kA3W(string string_0, Section2DElementItem section2DElementItem_0)
	{
		if (section2DElementItem_0 == null)
		{
			return;
		}
		try
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string_0 = "SampleDoc";
			}
			Dictionary<string, Section2DElementStateDto> dictionary = QaFCbyIojup(string_0);
			Section2DElementStateDto value = CIKCbSy4JJt(section2DElementItem_0);
			string text = mGqCbfT7pPV(section2DElementItem_0);
			if (!string.IsNullOrWhiteSpace(text))
			{
				dictionary[text] = value;
			}
			if (section2DElementItem_0.ElementIds != null)
			{
				foreach (ElementId elementId in section2DElementItem_0.ElementIds)
				{
					if (elementId != null && elementId != ElementId.InvalidElementId)
					{
						dictionary[$"ID_{elementId.bqynAg4Pog4()}"] = value;
					}
				}
			}
			string path = RvpCbIix2gO(string_0);
			string contents = JsonConvert.SerializeObject(dictionary, Formatting.Indented);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	private static Schema Th0Cb8n4tSw()
	{
		Schema schema = Schema.Lookup(xR1Cb74ZLWp);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(xR1Cb74ZLWp);
			schemaBuilder.SetSchemaName("HT_Section2DElementState_V1");
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetVendorId("HTST");
			schemaBuilder.SetDocumentation("HtStructural Section2DStudio element rebar and section state");
			schemaBuilder.AddSimpleField("JsonPayload", typeof(string));
			schemaBuilder.AddSimpleField("UpdatedAt", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	public static int fbpCb5dO2ya(Document document_0, IEnumerable<Section2DElementItem> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			string string_ = DMnCb2FwxDW(document_0);
			int tR4RCZnsFbe = 0;
			foreach (Section2DElementItem item in ienumerable_0)
			{
				raACbW2kA3W(string_, item);
			}
			if (document_0 != null)
			{
				try
				{
					Schema f89RCPL7XwJ = Th0Cb8n4tSw();
					Action action = () =>
					{
						foreach (Section2DElementItem item2 in ienumerable_0)
						{
							if (item2 != null && item2.ElementIds != null)
							{
								Section2DElementStateDto section2DElementStateDto = CIKCbSy4JJt(item2);
								string value = JsonConvert.SerializeObject(section2DElementStateDto);
								foreach (ElementId elementId in item2.ElementIds)
								{
									Element element = document_0.GetElement(elementId);
									if (element != null)
									{
										try
										{
											Entity entity = new Entity(f89RCPL7XwJ);
											entity.Set(f89RCPL7XwJ.GetField("JsonPayload"), value);
											entity.Set(f89RCPL7XwJ.GetField("UpdatedAt"), section2DElementStateDto.UpdatedAtIso);
											element.SetEntity(entity);
											tR4RCZnsFbe++;
										}
										catch
										{
										}
									}
								}
							}
						}
					};
					if (!document_0.IsModifiable)
					{
						using Transaction transaction = new Transaction(document_0, "HT - Luu thong so Section 2D Studio");
						transaction.Start();
						action();
						transaction.Commit();
					}
					else
					{
						action();
					}
				}
				catch
				{
				}
				return tR4RCZnsFbe;
			}
			return 0;
		}
		return 0;
	}

	public static bool WSoCbuNsfBl(Document document_0, Element element_0, Section2DElementItem section2DElementItem_0)
	{
		if (section2DElementItem_0 != null)
		{
			Section2DElementStateDto section2DElementStateDto = null;
			Section2DElementStateDto value = null;
			if (element_0 != null)
			{
				try
				{
					Schema schema = Schema.Lookup(xR1Cb74ZLWp);
					if (schema != null)
					{
						Entity entity = element_0.GetEntity(schema);
						if (entity != null && entity.IsValid())
						{
							string value2 = entity.Get<string>(schema.GetField("JsonPayload"));
							if (!string.IsNullOrWhiteSpace(value2))
							{
								section2DElementStateDto = JsonConvert.DeserializeObject<Section2DElementStateDto>(value2);
							}
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				Dictionary<string, Section2DElementStateDto> dictionary = QaFCbyIojup(DMnCb2FwxDW(document_0));
				if (element_0 != null)
				{
					string key = $"ID_{element_0.Id.bqynAg4Pog4()}";
					dictionary.TryGetValue(key, out value);
				}
				if (value == null)
				{
					string text = mGqCbfT7pPV(section2DElementItem_0);
					if (!string.IsNullOrWhiteSpace(text))
					{
						dictionary.TryGetValue(text, out value);
					}
				}
			}
			catch
			{
			}
			Section2DElementStateDto section2DElementStateDto2 = section2DElementStateDto ?? value;
			if (section2DElementStateDto != null && value != null)
			{
				section2DElementStateDto2 = ((string.CompareOrdinal(value.UpdatedAtIso ?? "", section2DElementStateDto.UpdatedAtIso ?? "") >= 0) ? value : section2DElementStateDto);
			}
			if (section2DElementStateDto2 == null)
			{
				return false;
			}
			nKMCb1T2G8m(section2DElementStateDto2, section2DElementItem_0, document_0);
			return true;
		}
		return false;
	}

	private static void nKMCb1T2G8m(Section2DElementStateDto section2DElementStateDto_0, Section2DElementItem section2DElementItem_0, Document document_0)
	{
		if (section2DElementStateDto_0 == null || section2DElementItem_0 == null)
		{
			return;
		}
		section2DElementItem_0.FoundationSubType = section2DElementStateDto_0.FoundationSubType;
		if (section2DElementStateDto_0.SlabLeftThickMm > 0.0)
		{
			section2DElementItem_0.SlabLeftThickMm = section2DElementStateDto_0.SlabLeftThickMm;
		}
		if (!(section2DElementStateDto_0.SlabRightThickMm <= 0.0))
		{
			section2DElementItem_0.SlabRightThickMm = section2DElementStateDto_0.SlabRightThickMm;
		}
		if (!(section2DElementStateDto_0.BaseHeightH1Mm <= 0.0))
		{
			section2DElementItem_0.BaseHeightH1Mm = section2DElementStateDto_0.BaseHeightH1Mm;
		}
		if (!(section2DElementStateDto_0.ChamferHeightH2Mm < 0.0))
		{
			section2DElementItem_0.ChamferHeightH2Mm = section2DElementStateDto_0.ChamferHeightH2Mm;
		}
		if (!(section2DElementStateDto_0.ColWidthMm <= 0.0))
		{
			section2DElementItem_0.ColWidthMm = section2DElementStateDto_0.ColWidthMm;
		}
		if (!(section2DElementStateDto_0.ColDepthMm <= 0.0))
		{
			section2DElementItem_0.ColDepthMm = section2DElementStateDto_0.ColDepthMm;
		}
		if (!string.IsNullOrWhiteSpace(section2DElementStateDto_0.GridAxisName))
		{
			section2DElementItem_0.GridAxisName = section2DElementStateDto_0.GridAxisName;
		}
		if (!(section2DElementStateDto_0.SupportLeftMm < 0.0))
		{
			section2DElementItem_0.SupportLeftMm = section2DElementStateDto_0.SupportLeftMm;
		}
		if (!(section2DElementStateDto_0.SupportRightMm < 0.0))
		{
			section2DElementItem_0.SupportRightMm = section2DElementStateDto_0.SupportRightMm;
		}
		if (section2DElementStateDto_0.RebarSpec != null)
		{
			section2DElementItem_0.RebarSpec = section2DElementStateDto_0.RebarSpec.Clone();
		}
		if (section2DElementStateDto_0.CreatedViewIdValues != null && section2DElementStateDto_0.CreatedViewIdValues.Count > 0 && document_0 != null)
		{
			List<ElementId> list = new List<ElementId>();
			foreach (long createdViewIdValue in section2DElementStateDto_0.CreatedViewIdValues)
			{
				ElementId elementId = ElementIdCompat.pgWnAK5KghJ(createdViewIdValue);
				if (document_0.GetElement(elementId) is View)
				{
					list.Add(elementId);
				}
			}
			if (list.Count > 0)
			{
				section2DElementItem_0.CreatedViewIds = list;
				section2DElementItem_0.StatusText = $"Đã tạo ({list.Count} View) • Đã lưu";
				return;
			}
		}
		section2DElementItem_0.StatusText = "Đã nạp cấu hình lưu";
	}

	static Section2DElementStateStorage()
	{
		xR1Cb74ZLWp = new Guid("8A4E92D1-6C3B-4F81-9B12-7E5C1D202701");
		pSoCbOEmEGs = new Dictionary<string, Dictionary<string, Section2DElementStateDto>>(StringComparer.OrdinalIgnoreCase);
	}

	internal static bool xFZMPEw4TdMFxFCUjyG1()
	{
		return Cpw87mw4cwVlsmi4vJUQ == null;
	}
}
