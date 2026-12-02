using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class ProjectDataSchemaFields
{
	[CompilerGenerated]
	private readonly Schema NT3sPYQO8gq;

	[CompilerGenerated]
	private readonly Field ra5sPdDjgwJ;

	[CompilerGenerated]
	private readonly Field qZfsPpfQteY;

	[CompilerGenerated]
	private readonly Field fR0sPtW9fDi;

	[CompilerGenerated]
	private readonly Field JOHsPzQHyS6;

	private static object jItC0fwe9s9wNqghPUAB;

	public Schema Schema
	{
		[CompilerGenerated]
		get
		{
			return NT3sPYQO8gq;
		}
	}

	public Field ProjectGuidField
	{
		[CompilerGenerated]
		get
		{
			return ra5sPdDjgwJ;
		}
	}

	public Field ArchitectureVersionField
	{
		[CompilerGenerated]
		get
		{
			return qZfsPpfQteY;
		}
	}

	public Field ProjectSettingsJsonField
	{
		[CompilerGenerated]
		get
		{
			return fR0sPtW9fDi;
		}
	}

	public Field LastUpdatedEpochField
	{
		[CompilerGenerated]
		get
		{
			return JOHsPzQHyS6;
		}
	}

	public ProjectDataSchemaFields(Schema schema_1)
	{
		NT3sPYQO8gq = schema_1 ?? throw new ArgumentNullException("schema");
		ra5sPdDjgwJ = schema_1.GetField("HT_ProjectGuid");
		qZfsPpfQteY = schema_1.GetField("ArchitectureVersion");
		fR0sPtW9fDi = schema_1.GetField("ProjectSettingsJson");
		JOHsPzQHyS6 = schema_1.GetField("LastUpdatedEpoch");
	}

	internal static bool EbytuTwexwrAJOt43vgn()
	{
		return jItC0fwe9s9wNqghPUAB == null;
	}
}
