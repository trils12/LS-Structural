using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public static class Cad2dStateStorage
{
	private static readonly Guid Id;

	private static object yxX5virs9IL2tUEMtmAU;

	private static DataStorage Find(Document doc)
	{
		List<DataStorage> list = (from DataStorage s in new FilteredElementCollector(doc).OfClass(typeof(DataStorage))
			where s.GetEntitySchemaGuids().Contains(Id)
			select s).ToList();
		if (list.Count > 1)
		{
			throw new InvalidDataException("Co nhieu DataStorage CAD2D. Dung de tranh ghi de mapping.");
		}
		return list.SingleOrDefault();
	}

	public static CadProjectState JJacfD1RBMh(Document document_0)
	{
		DataStorage dataStorage = Find(document_0);
		if (dataStorage != null)
		{
			Schema schema = Schema.Lookup(Id);
			Entity entity = dataStorage.GetEntity(schema);
			if (entity.IsValid())
			{
				CadProjectState cadProjectState = JsonConvert.DeserializeObject<CadProjectState>(entity.Get<string>("Json"));
				if (cadProjectState == null || cadProjectState.Version != 1 || cadProjectState.Mappings == null || cadProjectState.Sources == null || cadProjectState.Settings == null)
				{
					throw new InvalidDataException("Khong doc duoc CAD2D mapping / schema version.");
				}
				return cadProjectState;
			}
			throw new InvalidDataException("CAD2D storage khong hop le.");
		}
		return new CadProjectState();
	}

	public static string BMPcfb2vh0N(Document document_0)
	{
		DataStorage dataStorage = Find(document_0);
		if (dataStorage == null)
		{
			return "";
		}
		return Cad2dNamingHelper.Text(dataStorage.GetEntity(Schema.Lookup(Id)).Get<string>("Json"));
	}

	public static void Save(Document doc, object state)
	{
		Schema schema = Schema.Lookup(Id);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(Id);
			schemaBuilder.SetSchemaName("HT_STRUCTURAL_CAD2D");
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.AddSimpleField("Json", typeof(string));
			schema = schemaBuilder.Finish();
		}
		DataStorage dataStorage = Find(doc) ?? DataStorage.Create(doc);
		dataStorage.Name = "HT_STRUCTURAL_CAD2D";
		Entity entity = new Entity(schema);
		entity.Set("Json", JsonConvert.SerializeObject(state));
		dataStorage.SetEntity(entity);
	}

	public static T Copy<T>(T value)
	{
		return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(value));
	}

	static Cad2dStateStorage()
	{
		Id = new Guid("C325725A-0E83-4219-9F59-0ACEE65B41CE");
	}

	internal static bool Q71LkGrsx9oNx6EKBap6()
	{
		return yxX5virs9IL2tUEMtmAU == null;
	}
}
