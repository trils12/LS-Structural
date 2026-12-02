using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public static class ModelEtabsDataStorage
{
	private static readonly Guid fZamqpOSEb8;

	internal static object MIVxut6wSFcbYXWAmT5k;

	private static Schema p4Umqq5ATQp()
	{
		Schema schema = Schema.Lookup(fZamqpOSEb8);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(fZamqpOSEb8);
		schemaBuilder.SetSchemaName("HtStructural_ModelEtabs_Schema");
		schemaBuilder.SetDocumentation("Luu tru thong so mo hinh ModelEtabs trong file Revit project");
		schemaBuilder.AddSimpleField("StructuralModel3DData", typeof(string));
		return schemaBuilder.Finish();
	}

	public static bool WXvmqgkUsMU(Document document_0, object object_1)
	{
		if (document_0 == null || object_1 == null)
		{
			return false;
		}
		try
		{
			string s = CDWmqkVF2sn((StructuralModel3D)object_1);
			string value = Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
			Schema schema = p4Umqq5ATQp();
			Field field = schema.GetField("StructuralModel3DData");
			DataStorage dataStorage = VPJmqKgO41X(document_0, schema);
			using (Transaction transaction = new Transaction(document_0, "Save ModelEtabs Data"))
			{
				transaction.Start();
				if (dataStorage == null)
				{
					dataStorage = DataStorage.Create(document_0);
					dataStorage.Name = "ModelEtabs_DataStorage";
				}
				Entity entity = new Entity(schema);
				entity.Set(field, value);
				dataStorage.SetEntity(entity);
				transaction.Commit();
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static StructuralModel3D WCimqa4OYoJ(Document document_0)
	{
		if (document_0 == null)
		{
			return null;
		}
		try
		{
			Schema schema = Schema.Lookup(fZamqpOSEb8);
			if (schema == null)
			{
				return null;
			}
			DataStorage dataStorage = VPJmqKgO41X(document_0, schema);
			if (dataStorage != null)
			{
				Entity entity = dataStorage.GetEntity(schema);
				if (entity.IsValid())
				{
					Field field = schema.GetField("StructuralModel3DData");
					string text = entity.Get<string>(field);
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					byte[] bytes = Convert.FromBase64String(text);
					return YTxmqYyrUqG<StructuralModel3D>(Encoding.UTF8.GetString(bytes));
				}
				return null;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static DataStorage VPJmqKgO41X(Document document_0, Schema schema_0)
	{
		foreach (Element item in new FilteredElementCollector(document_0).OfClass(typeof(DataStorage)).ToElements())
		{
			if (item is DataStorage dataStorage && dataStorage.GetEntity(schema_0).IsValid())
			{
				return dataStorage;
			}
		}
		return null;
	}

	public static bool lrXmqEbm14v(string string_0, object object_1)
	{
		string path;
		if (!Path.IsPathRooted(string_0))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "ModelEtabsTemplates");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			path = Path.Combine(text, string_0 + ".modeletabs");
		}
		else
		{
			path = string_0;
		}
		string contents = CDWmqkVF2sn((StructuralModel3D)object_1);
		File.WriteAllText(path, contents, Encoding.UTF8);
		return true;
	}

	public static List<string> Gqimq4Yvq2P()
	{
		List<string> list = new List<string>();
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "ModelEtabsTemplates");
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.modeletabs");
				foreach (string path2 in files)
				{
					list.Add(Path.GetFileNameWithoutExtension(path2));
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static StructuralModel3D HbqmqoIL4W7(string string_0)
	{
		string path = ((!Path.IsPathRooted(string_0)) ? Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "ModelEtabsTemplates"), string_0 + ".modeletabs") : string_0);
		if (!File.Exists(path))
		{
			return null;
		}
		return YTxmqYyrUqG<StructuralModel3D>(File.ReadAllText(path, Encoding.UTF8));
	}

	private static string CDWmqkVF2sn<T>(T gparam_0)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, gparam_0);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	private static T YTxmqYyrUqG<T>(string string_0)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(string_0));
		return (T)dataContractJsonSerializer.ReadObject(stream);
	}

	static ModelEtabsDataStorage()
	{
		fZamqpOSEb8 = new Guid("4A7E21B9-8F30-4C92-A1E4-99D8F211A5C1");
	}

	internal static bool XbLAgi6wW7jYrtnSfr9w()
	{
		return MIVxut6wSFcbYXWAmT5k == null;
	}
}
