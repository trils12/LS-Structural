using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Text;

public class TextReplacementResult
{
	[CompilerGenerated]
	private readonly string tP9bXvW4a9;

	[CompilerGenerated]
	private readonly string CBLb0SdJ5M;

	[CompilerGenerated]
	private readonly string unkb2ixvlA;

	[CompilerGenerated]
	private readonly ElementId oKAbftbRZC;

	internal static object Y7ajIAh5u55gkaMSJgRb;

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return tP9bXvW4a9;
		}
	}

	public string Original
	{
		[CompilerGenerated]
		get
		{
			return CBLb0SdJ5M;
		}
	}

	public string Replacement
	{
		[CompilerGenerated]
		get
		{
			return unkb2ixvlA;
		}
	}

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return oKAbftbRZC;
		}
	}

	public TextReplacementResult(string string_3, string string_4, string string_5, ElementId elementId_1)
	{
		tP9bXvW4a9 = string_3;
		CBLb0SdJ5M = string_4;
		unkb2ixvlA = string_5;
		oKAbftbRZC = elementId_1;
	}

	internal static bool mqV0Pph51kKptAoxjxhX()
	{
		return Y7ajIAh5u55gkaMSJgRb == null;
	}
}
