using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public sealed class RevitToCadBridgeLabeledOption<T>
{
	[CompilerGenerated]
	private readonly T dxQevcmBkZu;

	[CompilerGenerated]
	private readonly string CsEevTwqwh0;

	public T Value
	{
		[CompilerGenerated]
		get
		{
			return dxQevcmBkZu;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return CsEevTwqwh0;
		}
	}

	public RevitToCadBridgeLabeledOption(T gparam_0, string string_0)
	{
		dxQevcmBkZu = gparam_0;
		CsEevTwqwh0 = string_0 ?? "";
	}

	public override string ToString()
	{
		return Label;
	}
}
