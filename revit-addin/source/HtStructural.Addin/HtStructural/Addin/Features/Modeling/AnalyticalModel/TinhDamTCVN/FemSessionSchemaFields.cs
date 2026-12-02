using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class FemSessionSchemaFields
{
	[CompilerGenerated]
	private readonly Schema hYRsR6xqbbg;

	[CompilerGenerated]
	private readonly Field Mj8sRrtDRt7;

	[CompilerGenerated]
	private readonly Field qmKsRXc64iv;

	[CompilerGenerated]
	private readonly Field qyfsR0N3soa;

	[CompilerGenerated]
	private readonly Field MU6sR2surmR;

	internal static object VLeqYMweDhEqQnLyP62B;

	public Schema Schema
	{
		[CompilerGenerated]
		get
		{
			return hYRsR6xqbbg;
		}
	}

	public Field SessionTitleField
	{
		[CompilerGenerated]
		get
		{
			return Mj8sRrtDRt7;
		}
	}

	public Field ArchitectureVersionField
	{
		[CompilerGenerated]
		get
		{
			return qmKsRXc64iv;
		}
	}

	public Field SessionPayloadJsonField
	{
		[CompilerGenerated]
		get
		{
			return qyfsR0N3soa;
		}
	}

	public Field LastUpdatedEpochField
	{
		[CompilerGenerated]
		get
		{
			return MU6sR2surmR;
		}
	}

	public FemSessionSchemaFields(Schema schema_1)
	{
		hYRsR6xqbbg = schema_1 ?? throw new ArgumentNullException("schema");
		Mj8sRrtDRt7 = schema_1.GetField("SessionTitle");
		qmKsRXc64iv = schema_1.GetField("ArchitectureVersion");
		qyfsR0N3soa = schema_1.GetField("SessionPayloadJson");
		MU6sR2surmR = schema_1.GetField("LastUpdatedEpoch");
	}

	internal static bool u5tQaZweb8Zqb95P8rv4()
	{
		return VLeqYMweDhEqQnLyP62B == null;
	}
}
