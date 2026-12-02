using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class HtSchemaRegistry
{
	private static readonly object erLsR1dH4aZ;

	private static ElementIdentitySchemaFields AFCsR7pFN8W;

	private static ProjectDataSchemaFields OiusROcCljP;

	private static ColumnDesignSchemaFields pJqsRqrahQW;

	private static ColumnRebarSchemaFields fuSsRg640El;

	private static BeamRebarSchemaFields LovsRalnKW6;

	private static FemSessionSchemaFields dmRsRK1fKfh;

	internal static object HHk9wUweBFFqfp5PsBbB;

	public static ElementIdentitySchemaFields UlbsRy4BicQ()
	{
		if (AFCsR7pFN8W == null)
		{
			lock (erLsR1dH4aZ)
			{
				if (AFCsR7pFN8W == null)
				{
					AFCsR7pFN8W = new ElementIdentitySchemaFields(Schema.Lookup(HtSchemaGuids.z5KsRpTGm4Q) ?? ElementIdentitySchemaBuilder.aGcsD5P0UfC());
				}
			}
			return AFCsR7pFN8W;
		}
		return AFCsR7pFN8W;
	}

	public static ProjectDataSchemaFields UVbsRStM5DX()
	{
		if (OiusROcCljP == null)
		{
			lock (erLsR1dH4aZ)
			{
				if (OiusROcCljP == null)
				{
					OiusROcCljP = new ProjectDataSchemaFields(Schema.Lookup(HtSchemaGuids.dOlsRtRDIom) ?? ProjectDataSchemaBuilder.HATsD7NXjov());
				}
			}
			return OiusROcCljP;
		}
		return OiusROcCljP;
	}

	public static ColumnDesignSchemaFields NghsRWNjl1j()
	{
		if (pJqsRqrahQW == null)
		{
			lock (erLsR1dH4aZ)
			{
				if (pJqsRqrahQW == null)
				{
					pJqsRqrahQW = new ColumnDesignSchemaFields(Schema.Lookup(HtSchemaGuids.pcGsJVCUFCW) ?? ColumnDesignSchemaBuilder.vk3sDg6y0Nb());
				}
			}
			return pJqsRqrahQW;
		}
		return pJqsRqrahQW;
	}

	public static ColumnRebarSchemaFields u5HsR8akykb()
	{
		if (fuSsRg640El == null)
		{
			lock (erLsR1dH4aZ)
			{
				if (fuSsRg640El == null)
				{
					fuSsRg640El = new ColumnRebarSchemaFields(Schema.Lookup(HtSchemaGuids.djfsJn1F45a) ?? ColumnRebarSchemaBuilder.WAqsDEyuZef());
				}
			}
			return fuSsRg640El;
		}
		return fuSsRg640El;
	}

	public static BeamRebarSchemaFields gc8sR5Plh5B()
	{
		if (LovsRalnKW6 == null)
		{
			lock (erLsR1dH4aZ)
			{
				if (LovsRalnKW6 == null)
				{
					LovsRalnKW6 = new BeamRebarSchemaFields(Schema.Lookup(HtSchemaGuids.tWEsJsJKii0) ?? BeamRebarSchemaBuilder.GSysDSW9Xb3());
				}
			}
			return LovsRalnKW6;
		}
		return LovsRalnKW6;
	}

	public static FemSessionSchemaFields a7ssRuLja8A()
	{
		if (dmRsRK1fKfh != null)
		{
			return dmRsRK1fKfh;
		}
		lock (erLsR1dH4aZ)
		{
			if (dmRsRK1fKfh == null)
			{
				dmRsRK1fKfh = new FemSessionSchemaFields(Schema.Lookup(HtSchemaGuids.lbusJHkrbH9) ?? FemSessionSchemaBuilder.SursDkRrps4());
			}
		}
		return dmRsRK1fKfh;
	}

	static HtSchemaRegistry()
	{
		erLsR1dH4aZ = new object();
	}

	internal static bool oGiYJeweGIrtrvcCLL99()
	{
		return HHk9wUweBFFqfp5PsBbB == null;
	}
}
