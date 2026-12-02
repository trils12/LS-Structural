using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Utility;

internal static class BeamStirrupSchemaStorage
{
	private static readonly Guid vMqsLM9uOgU;

	internal static object Yf7XVKwH7Ic6rHHXQqU1;

	private static Schema dw6sLCOBRct()
	{
		Schema schema = Schema.Lookup(vMqsLM9uOgU);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(vMqsLM9uOgU);
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetSchemaName("BeamStirrupDataSchema");
			schemaBuilder.SetDocumentation("Stores Beam Stirrup Spans Data");
			schemaBuilder.AddSimpleField("SpanDataJson", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	public static void gNFsLidoO5D(Element element_0, List<BeamStirrupSpan> list_0)
	{
		if (element_0 == null || list_0 == null)
		{
			return;
		}
		try
		{
			string value = JsonConvert.SerializeObject(list_0);
			Entity entity = new Entity(dw6sLCOBRct());
			entity.Set("SpanDataJson", value);
			element_0.SetEntity(entity);
		}
		catch (Exception)
		{
		}
	}

	public static List<BeamStirrupSpan> wuhsLe2uOKv(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = dw6sLCOBRct();
				Entity entity = element_0.GetEntity(schema);
				if (entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty))
				{
					string value = entity.Get<string>("SpanDataJson");
					if (!string.IsNullOrEmpty(value))
					{
						return JsonConvert.DeserializeObject<List<BeamStirrupSpan>>(value);
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}
		return null;
	}

	public static bool aYUsLlaOoOw(Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		Schema schema = dw6sLCOBRct();
		Entity entity = element_0.GetEntity(schema);
		if (entity.IsValid())
		{
			return !entity.Schema.GUID.Equals(Guid.Empty);
		}
		return false;
	}

	static BeamStirrupSchemaStorage()
	{
		vMqsLM9uOgU = new Guid("A7D9D3F8-23E1-4B52-8F9A-1C2D3E4F5A6B");
	}

	internal static bool aqwkvvwHOZCaZtxtQk1f()
	{
		return Yf7XVKwH7Ic6rHHXQqU1 == null;
	}
}
