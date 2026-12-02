using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal static class WarehouseOwnershipStorage
{
	private static readonly Guid i3VMIEavxvN;

	private static object R8CgJZQ1I4LP5rsySWXZ;

	public static void CoqMIgp9gBX(Element element_0, object object_1, object object_2, object object_3, object object_4)
	{
		if (element_0 == null)
		{
			throw new ArgumentNullException("element");
		}
		Schema schema = U3PMIKplkRV();
		Entity entity = new Entity(schema);
		entity.Set(schema.GetField("ProjectId"), (string)object_1);
		entity.Set(schema.GetField("ElementKey"), (string)object_2);
		entity.Set(schema.GetField("Signature"), (string)object_3);
		entity.Set(schema.GetField("Kind"), (string)object_4);
		element_0.SetEntity(entity);
	}

	public static WarehouseOwnershipData? OLWMIao6HxO(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		Schema schema = Schema.Lookup(i3VMIEavxvN);
		if (schema != null)
		{
			Entity entity = element_0.GetEntity(schema);
			if (entity.IsValid())
			{
				return new WarehouseOwnershipData(entity.Get<string>(schema.GetField("ProjectId")), entity.Get<string>(schema.GetField("ElementKey")), entity.Get<string>(schema.GetField("Signature")), entity.Get<string>(schema.GetField("Kind")));
			}
			return null;
		}
		return null;
	}

	private static Schema U3PMIKplkRV()
	{
		Schema schema = Schema.Lookup(i3VMIEavxvN);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(i3VMIEavxvN);
		schemaBuilder.SetSchemaName("HtSteelWarehouseOwnership");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
		schemaBuilder.AddSimpleField("ProjectId", typeof(string));
		schemaBuilder.AddSimpleField("ElementKey", typeof(string));
		schemaBuilder.AddSimpleField("Signature", typeof(string));
		schemaBuilder.AddSimpleField("Kind", typeof(string));
		return schemaBuilder.Finish();
	}

	static WarehouseOwnershipStorage()
	{
		i3VMIEavxvN = new Guid("B534A609-CA79-44B5-BC51-C202A94948FD");
	}

	internal static bool DHSsbxQ1y5BxdRcJ3P7j()
	{
		return R8CgJZQ1I4LP5rsySWXZ == null;
	}
}
