using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class ColumnRebarSchemaFields
{
	[CompilerGenerated]
	private readonly Schema jdUsRjP72wX;

	[CompilerGenerated]
	private readonly Field LaxsRNsCWlN;

	[CompilerGenerated]
	private readonly Field eStsRctiRYy;

	[CompilerGenerated]
	private readonly Field khGsRTYRv6D;

	[CompilerGenerated]
	private readonly Field evnsR3TmbbA;

	private static object doMF4TweTaihFy7DpqTv;

	public Schema Schema
	{
		[CompilerGenerated]
		get
		{
			return jdUsRjP72wX;
		}
	}

	public Field DetailingStatusField
	{
		[CompilerGenerated]
		get
		{
			return LaxsRNsCWlN;
		}
	}

	public Field ConfigPayloadJsonField
	{
		[CompilerGenerated]
		get
		{
			return eStsRctiRYy;
		}
	}

	public Field RebarIdsJsonField
	{
		[CompilerGenerated]
		get
		{
			return khGsRTYRv6D;
		}
	}

	public Field LastUpdatedEpochField
	{
		[CompilerGenerated]
		get
		{
			return evnsR3TmbbA;
		}
	}

	public ColumnRebarSchemaFields(Schema schema_1)
	{
		jdUsRjP72wX = schema_1 ?? throw new ArgumentNullException("schema");
		LaxsRNsCWlN = schema_1.GetField("DetailingStatus");
		eStsRctiRYy = schema_1.GetField("ConfigPayloadJson");
		khGsRTYRv6D = schema_1.GetField("RebarIdsJson");
		evnsR3TmbbA = schema_1.GetField("LastUpdatedEpoch");
	}

	internal static bool pcvHsAwe35g1YwkEUX7m()
	{
		return doMF4TweTaihFy7DpqTv == null;
	}
}
