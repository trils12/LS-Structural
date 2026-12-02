using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamDetailingContext
{
	[CompilerGenerated]
	private Document nPTnJzrSGfU;

	[CompilerGenerated]
	private List<SlopedBeamSpan> obCnDVJnYKs = new List<SlopedBeamSpan>();

	[CompilerGenerated]
	private List<SlopedBeamGroup> x5jnDnyLn8X = new List<SlopedBeamGroup>();

	[CompilerGenerated]
	private BeamDetailingSettings QiNnDs76fwx;

	[CompilerGenerated]
	private ObservableCollection<RebarSetModel> YwKnDHpoBrU = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private List<SlopedBeamSupport> uPrnDUyS0xU = new List<SlopedBeamSupport>();

	internal static object jVU3T7ho5WkORrNBdt6r;

	public Document Doc
	{
		[CompilerGenerated]
		get
		{
			return nPTnJzrSGfU;
		}
		[CompilerGenerated]
		set
		{
			nPTnJzrSGfU = value;
		}
	}

	public List<SlopedBeamSpan> Spans
	{
		[CompilerGenerated]
		get
		{
			return obCnDVJnYKs;
		}
		[CompilerGenerated]
		set
		{
			obCnDVJnYKs = value;
		}
	}

	public List<SlopedBeamGroup> Groups
	{
		[CompilerGenerated]
		get
		{
			return x5jnDnyLn8X;
		}
		[CompilerGenerated]
		set
		{
			x5jnDnyLn8X = value;
		}
	}

	public BeamDetailingSettings Settings
	{
		[CompilerGenerated]
		get
		{
			return QiNnDs76fwx;
		}
		[CompilerGenerated]
		set
		{
			QiNnDs76fwx = value;
		}
	}

	public ObservableCollection<RebarSetModel> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return YwKnDHpoBrU;
		}
		[CompilerGenerated]
		set
		{
			YwKnDHpoBrU = value;
		}
	}

	public List<SlopedBeamSupport> Supports
	{
		[CompilerGenerated]
		get
		{
			return uPrnDUyS0xU;
		}
		[CompilerGenerated]
		set
		{
			uPrnDUyS0xU = value;
		}
	}

	internal static bool oTQR5ZhoumyMqx1QnBeZ()
	{
		return jVU3T7ho5WkORrNBdt6r == null;
	}
}
