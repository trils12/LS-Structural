using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

public class BeamTypeWrapper
{
	[CompilerGenerated]
	private readonly FamilySymbol E8enTFlBx7Q;

	private static object G0jayvhKYU6yDvWAh1IB;

	public FamilySymbol FamilySymbol
	{
		[CompilerGenerated]
		get
		{
			return E8enTFlBx7Q;
		}
	}

	public string Name => FamilySymbol.FamilyName + " : " + FamilySymbol.Name;

	public BeamTypeWrapper(FamilySymbol familySymbol_1)
	{
		E8enTFlBx7Q = familySymbol_1;
	}

	internal static bool WRKZ39hKdXMgBa5SNgtb()
	{
		return G0jayvhKYU6yDvWAh1IB == null;
	}
}
