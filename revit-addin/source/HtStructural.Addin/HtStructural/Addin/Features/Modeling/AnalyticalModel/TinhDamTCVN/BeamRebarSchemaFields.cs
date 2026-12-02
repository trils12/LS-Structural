using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class BeamRebarSchemaFields
{
	[CompilerGenerated]
	private readonly Schema w6PsRRA46oD;

	[CompilerGenerated]
	private readonly Field c2ksRJ0bv6a;

	[CompilerGenerated]
	private readonly Field M5jsRDcqdlg;

	[CompilerGenerated]
	private readonly Field IgOsRbQNYlI;

	[CompilerGenerated]
	private readonly Field ha0sRvPfXx3;

	[CompilerGenerated]
	private readonly Field TJysRBdgQqc;

	[CompilerGenerated]
	private readonly Field CPhsRG6QuLE;

	[CompilerGenerated]
	private readonly Field faasRhbox0e;

	internal static object OVSoAswePVBwBIAKAlXN;

	public Schema Schema
	{
		[CompilerGenerated]
		get
		{
			return w6PsRRA46oD;
		}
	}

	public Field BeamNameField
	{
		[CompilerGenerated]
		get
		{
			return c2ksRJ0bv6a;
		}
	}

	public Field GroupGuidField
	{
		[CompilerGenerated]
		get
		{
			return M5jsRDcqdlg;
		}
	}

	public Field SourceModuleField
	{
		[CompilerGenerated]
		get
		{
			return IgOsRbQNYlI;
		}
	}

	public Field StatusField
	{
		[CompilerGenerated]
		get
		{
			return ha0sRvPfXx3;
		}
	}

	public Field DataVersionField
	{
		[CompilerGenerated]
		get
		{
			return TJysRBdgQqc;
		}
	}

	public Field ConfigPayloadJsonField
	{
		[CompilerGenerated]
		get
		{
			return CPhsRG6QuLE;
		}
	}

	public Field LastUpdatedEpochField
	{
		[CompilerGenerated]
		get
		{
			return faasRhbox0e;
		}
	}

	public BeamRebarSchemaFields(Schema schema_1)
	{
		w6PsRRA46oD = schema_1 ?? throw new ArgumentNullException("schema");
		c2ksRJ0bv6a = schema_1.GetField("BeamName");
		M5jsRDcqdlg = schema_1.GetField("GroupGuid");
		IgOsRbQNYlI = schema_1.GetField("SourceModule");
		ha0sRvPfXx3 = schema_1.GetField("Status");
		TJysRBdgQqc = schema_1.GetField("DataVersion");
		CPhsRG6QuLE = schema_1.GetField("ConfigPayloadJson");
		faasRhbox0e = schema_1.GetField("LastUpdatedEpoch");
	}

	internal static bool WAlFppweRsoa1DAqgGlg()
	{
		return OVSoAswePVBwBIAKAlXN == null;
	}
}
