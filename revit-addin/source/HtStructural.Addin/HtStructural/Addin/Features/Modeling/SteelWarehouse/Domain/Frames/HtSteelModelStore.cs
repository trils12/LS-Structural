using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class HtSteelModelStore
{
	private static readonly Guid yN4MHNOrV72;

	internal static object BIffH1QSFhJ2JsFfR93i;

	public static void Save(Document document, HtSteelModel model, out int storedBytes)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		if (model == null)
		{
			throw new ArgumentNullException("model");
		}
		if (document.IsModifiable)
		{
			Schema schema = fW0MHxf87ST();
			DataStorage? obj = Find(document, model.ProjectId) ?? DataStorage.Create(document);
			string text = eXMMHmNdt9d(model.ToJson());
			storedBytes = text.Length;
			Entity entity = new Entity(schema);
			entity.Set(schema.GetField("ProjectId"), model.ProjectId);
			entity.Set(schema.GetField("SchemaVersion"), model.SchemaVersion);
			entity.Set(schema.GetField("PayloadGzipBase64"), text);
			obj.SetEntity(entity);
			return;
		}
		throw new InvalidOperationException("Luu mo hinh HT Steel phai chay trong Transaction cua caller.");
	}

	public static HtSteelModel? Load(Document document, string projectId)
	{
		DataStorage dataStorage = Find(document, projectId);
		if (dataStorage == null)
		{
			return null;
		}
		Schema schema = Schema.Lookup(yN4MHNOrV72);
		Entity entity = dataStorage.GetEntity(schema);
		if (!entity.IsValid())
		{
			return null;
		}
		return HtSteelModel.FromJson(mxiMHjOaT1G(entity.Get<string>(schema.GetField("PayloadGzipBase64"))));
	}

	public static HtSteelModel? RTsMH9mqlGF(Document document, string? string_0 = null)
	{
		if (document == null)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			HtSteelModel htSteelModel = Load(document, string_0);
			if (htSteelModel != null)
			{
				return htSteelModel;
			}
		}
		Schema schema = Schema.Lookup(yN4MHNOrV72);
		if (schema != null)
		{
			Field field = schema.GetField("PayloadGzipBase64");
			foreach (DataStorage item in new FilteredElementCollector(document).OfClass(typeof(DataStorage)).Cast<DataStorage>())
			{
				Entity entity = item.GetEntity(schema);
				if (entity.IsValid())
				{
					string text = entity.Get<string>(field);
					if (!string.IsNullOrWhiteSpace(text))
					{
						return HtSteelModel.FromJson(mxiMHjOaT1G(text));
					}
				}
			}
			return null;
		}
		return null;
	}

	public static int Delete(Document document, string projectId)
	{
		if (document.IsModifiable)
		{
			DataStorage dataStorage = Find(document, projectId);
			if (dataStorage != null)
			{
				document.Delete(dataStorage.Id);
				return 1;
			}
			return 0;
		}
		throw new InvalidOperationException("Xoa mo hinh HT Steel phai chay trong Transaction.");
	}

	private static DataStorage? Find(Document document, string projectId)
	{
		Schema EDWJuKDAY2u = Schema.Lookup(yN4MHNOrV72);
		if (EDWJuKDAY2u == null)
		{
			return null;
		}
		Field CTKJuEybk3M = EDWJuKDAY2u.GetField("ProjectId");
		return new FilteredElementCollector(document).OfClass(typeof(DataStorage)).Cast<DataStorage>().FirstOrDefault((DataStorage item) =>
		{
			Entity entity = item.GetEntity(EDWJuKDAY2u);
			return entity.IsValid() && string.Equals(entity.Get<string>(CTKJuEybk3M), projectId, StringComparison.Ordinal);
		});
	}

	private static Schema fW0MHxf87ST()
	{
		Schema schema = Schema.Lookup(yN4MHNOrV72);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(yN4MHNOrV72);
			schemaBuilder.SetSchemaName("HtSteelModelStore");
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.AddSimpleField("ProjectId", typeof(string));
			schemaBuilder.AddSimpleField("SchemaVersion", typeof(int));
			schemaBuilder.AddSimpleField("PayloadGzipBase64", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	private static string eXMMHmNdt9d(string string_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(string_0);
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
		{
			gZipStream.Write(bytes, 0, bytes.Length);
		}
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	private static string mxiMHjOaT1G(string string_0)
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String(string_0));
		using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
		using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	static HtSteelModelStore()
	{
		yN4MHNOrV72 = new Guid("6E0C2B71-4C5D-4F0B-9E3A-2D7A51C8B9F4");
	}

	internal static bool w69K3DQSYkbaYchuDbOx()
	{
		return BIffH1QSFhJ2JsFfR93i == null;
	}
}
