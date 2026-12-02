using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public sealed class ColumnDesignSchemaFields
{
	[CompilerGenerated]
	private readonly Schema KGrsRsalfF0;

	[CompilerGenerated]
	private readonly Field KrNsRH10HTI;

	[CompilerGenerated]
	private readonly Field fg8sRUsHsuv;

	[CompilerGenerated]
	private readonly Field lXUsRLwCmLo;

	[CompilerGenerated]
	private readonly Field BiXsRCCaVIj;

	[CompilerGenerated]
	private readonly Field xwWsRiReXdH;

	[CompilerGenerated]
	private readonly Field I7PsReiKD3F;

	[CompilerGenerated]
	private readonly Field CcbsRlqx6d4;

	[CompilerGenerated]
	private readonly Field HYEsRMtOijI;

	[CompilerGenerated]
	private readonly Field UmdsR93M3Rq;

	internal static object kwLjMqwej7Tkxk7xaegA;

	public Schema Schema
	{
		[CompilerGenerated]
		get
		{
			return KGrsRsalfF0;
		}
	}

	public Field EtabsStoryField
	{
		[CompilerGenerated]
		get
		{
			return KrNsRH10HTI;
		}
	}

	public Field EtabsLabelField
	{
		[CompilerGenerated]
		get
		{
			return fg8sRUsHsuv;
		}
	}

	public Field QuantityBField
	{
		[CompilerGenerated]
		get
		{
			return lXUsRLwCmLo;
		}
	}

	public Field QuantityHField
	{
		[CompilerGenerated]
		get
		{
			return BiXsRCCaVIj;
		}
	}

	public Field RebarDiameterField
	{
		[CompilerGenerated]
		get
		{
			return xwWsRiReXdH;
		}
	}

	public Field StirrupDiameterField
	{
		[CompilerGenerated]
		get
		{
			return I7PsReiKD3F;
		}
	}

	public Field StatusField
	{
		[CompilerGenerated]
		get
		{
			return CcbsRlqx6d4;
		}
	}

	public Field ConfigPayloadJsonField
	{
		[CompilerGenerated]
		get
		{
			return HYEsRMtOijI;
		}
	}

	public Field CalculatedEpochField
	{
		[CompilerGenerated]
		get
		{
			return UmdsR93M3Rq;
		}
	}

	public ColumnDesignSchemaFields(Schema schema_1)
	{
		KGrsRsalfF0 = schema_1 ?? throw new ArgumentNullException("schema");
		KrNsRH10HTI = schema_1.GetField("EtabsStory");
		fg8sRUsHsuv = schema_1.GetField("EtabsLabel");
		lXUsRLwCmLo = schema_1.GetField("QuantityB");
		BiXsRCCaVIj = schema_1.GetField("QuantityH");
		xwWsRiReXdH = schema_1.GetField("RebarDiameter");
		I7PsReiKD3F = schema_1.GetField("StirrupDiameter");
		CcbsRlqx6d4 = schema_1.GetField("Status");
		HYEsRMtOijI = schema_1.GetField("ConfigPayloadJson");
		UmdsR93M3Rq = schema_1.GetField("CalculatedEpoch");
	}

	internal static bool zqv5bvweNu2vxWFwAhmc()
	{
		return kwLjMqwej7Tkxk7xaegA == null;
	}
}
