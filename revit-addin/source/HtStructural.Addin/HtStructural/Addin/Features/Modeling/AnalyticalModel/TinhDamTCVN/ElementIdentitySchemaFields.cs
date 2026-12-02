using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class ElementIdentitySchemaFields
{
	[CompilerGenerated]
	private readonly Schema tNTsPqkyFZ7;

	[CompilerGenerated]
	private readonly Field Bi5sPgmgdDX;

	[CompilerGenerated]
	private readonly Field CGAsPajLwZN;

	[CompilerGenerated]
	private readonly Field m0AsPKf4FNN;

	[CompilerGenerated]
	private readonly Field XT5sPEL5vpI;

	[CompilerGenerated]
	private readonly Field wRusP42jsc3;

	[CompilerGenerated]
	private readonly Field TV4sPoKBOrG;

	[CompilerGenerated]
	private readonly Field pXhsPkwkv9V;

	private static object h7hRVeweeq3MJeV3UiCU;

	public Schema Schema
	{
		[CompilerGenerated]
		get
		{
			return tNTsPqkyFZ7;
		}
	}

	public Field ObjectGuidField
	{
		[CompilerGenerated]
		get
		{
			return Bi5sPgmgdDX;
		}
	}

	public Field ParentGuidField
	{
		[CompilerGenerated]
		get
		{
			return CGAsPajLwZN;
		}
	}

	public Field DataVersionField
	{
		[CompilerGenerated]
		get
		{
			return m0AsPKf4FNN;
		}
	}

	public Field SourceModuleField
	{
		[CompilerGenerated]
		get
		{
			return XT5sPEL5vpI;
		}
	}

	public Field StatusField
	{
		[CompilerGenerated]
		get
		{
			return wRusP42jsc3;
		}
	}

	public Field CreatedEpochField
	{
		[CompilerGenerated]
		get
		{
			return TV4sPoKBOrG;
		}
	}

	public Field ModifiedEpochField
	{
		[CompilerGenerated]
		get
		{
			return pXhsPkwkv9V;
		}
	}

	public ElementIdentitySchemaFields(Schema schema_1)
	{
		tNTsPqkyFZ7 = schema_1 ?? throw new ArgumentNullException("schema");
		Bi5sPgmgdDX = schema_1.GetField("ObjectGuid");
		CGAsPajLwZN = schema_1.GetField("ParentGuid");
		m0AsPKf4FNN = schema_1.GetField("DataVersion");
		XT5sPEL5vpI = schema_1.GetField("SourceModule");
		wRusP42jsc3 = schema_1.GetField("Status");
		TV4sPoKBOrG = schema_1.GetField("CreatedEpoch");
		pXhsPkwkv9V = schema_1.GetField("ModifiedEpoch");
	}

	internal static bool qv3Zg3wel6WYmPXrdq7d()
	{
		return h7hRVeweeq3MJeV3UiCU == null;
	}
}
