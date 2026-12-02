using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamGroupItem : ObservableObject
{
	[CompilerGenerated]
	private SlopedBeamGroup t4eeN5bLapg;

	private bool aKYeNuZDvQ4;

	internal static object pdLRqjQxjDML3eAiGqpI;

	public SlopedBeamGroup Model
	{
		[CompilerGenerated]
		get
		{
			return t4eeN5bLapg;
		}
		[CompilerGenerated]
		set
		{
			t4eeN5bLapg = value;
		}
	}

	public string Name => Model.Name;

	public double Width => Model.Width;

	public double Height => Model.Height;

	public int SpanCount => Model.Spans.Count;

	public double TotalLength => Model.Spans.Sum((SlopedBeamSpan s) => s.ActualLength);

	public bool IsSelected
	{
		get
		{
			return aKYeNuZDvQ4;
		}
		set
		{
			aKYeNuZDvQ4 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool urK1TJQxNaMKNfQjQMGM()
	{
		return pdLRqjQxjDML3eAiGqpI == null;
	}
}
