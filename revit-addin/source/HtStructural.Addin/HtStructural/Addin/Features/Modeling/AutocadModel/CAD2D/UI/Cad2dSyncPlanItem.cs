using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dSyncPlanItem
{
	[CompilerGenerated]
	private CadFrame nSfcfrQ2LRf;

	[CompilerGenerated]
	private CadViewMapping cIWcfXWTT9V;

	[CompilerGenerated]
	private string O2Lcf0De4VO;

	[CompilerGenerated]
	private string C9qcf2HU6Qh = "";

	[CompilerGenerated]
	private bool Cstcff4aire;

	internal static object iyhqWersTB7aUo0RC1ve;

	public CadFrame Frame
	{
		[CompilerGenerated]
		get
		{
			return nSfcfrQ2LRf;
		}
		[CompilerGenerated]
		set
		{
			nSfcfrQ2LRf = value;
		}
	}

	public CadViewMapping Mapping
	{
		[CompilerGenerated]
		get
		{
			return cIWcfXWTT9V;
		}
		[CompilerGenerated]
		set
		{
			cIWcfXWTT9V = value;
		}
	}

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return O2Lcf0De4VO;
		}
		[CompilerGenerated]
		set
		{
			O2Lcf0De4VO = value;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return C9qcf2HU6Qh;
		}
		[CompilerGenerated]
		set
		{
			C9qcf2HU6Qh = value;
		}
	}

	public bool NeedsExport
	{
		[CompilerGenerated]
		get
		{
			return Cstcff4aire;
		}
		[CompilerGenerated]
		set
		{
			Cstcff4aire = value;
		}
	}

	public bool CanSync
	{
		get
		{
			if (Status == "NEW" || Status == "CHANGED")
			{
				return true;
			}
			return Status == "UNCHANGED";
		}
	}

	internal static bool GZwnAbrs3reqIl1ALcXh()
	{
		return iyhqWersTB7aUo0RC1ve == null;
	}
}
