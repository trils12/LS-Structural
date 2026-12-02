using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class GridRowItem : INotifyPropertyChanged
{
	private string fwrlX2EZCHZ = string.Empty;

	private double KXelXf6fpii;

	private double umOlXIP8gwp;

	[CompilerGenerated]
	private readonly DraftEntityId AhnlXy9nfNn;

	[CompilerGenerated]
	private readonly GridAxis xFplXSeBSTG;

	[CompilerGenerated]
	private readonly bool s6vlXWLsq9C;

	internal static object kguaeiQrMG2Ms3MTfXc9;

	public DraftEntityId Id
	{
		[CompilerGenerated]
		get
		{
			return AhnlXy9nfNn;
		}
	}

	public GridAxis Axis
	{
		[CompilerGenerated]
		get
		{
			return xFplXSeBSTG;
		}
	}

	public bool IsFirst
	{
		[CompilerGenerated]
		get
		{
			return s6vlXWLsq9C;
		}
	}

	public string Name
	{
		get
		{
			return fwrlX2EZCHZ;
		}
		set
		{
			if (fwrlX2EZCHZ != value)
			{
				fwrlX2EZCHZ = value;
				cUBlX0iGkpq("Name");
			}
		}
	}

	public double SpacingMm
	{
		get
		{
			return KXelXf6fpii;
		}
		set
		{
			if (Math.Abs(KXelXf6fpii - value) > 0.001)
			{
				KXelXf6fpii = value;
				cUBlX0iGkpq("SpacingMm");
			}
		}
	}

	public double PositionMm
	{
		get
		{
			return umOlXIP8gwp;
		}
		set
		{
			if (Math.Abs(umOlXIP8gwp - value) > 0.001)
			{
				umOlXIP8gwp = value;
				cUBlX0iGkpq("PositionMm");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public GridRowItem(DraftEntityId draftEntityId_1, GridAxis gridAxis_1, string string_1, double double_2, double double_3, bool bool_1)
	{
		AhnlXy9nfNn = draftEntityId_1;
		xFplXSeBSTG = gridAxis_1;
		fwrlX2EZCHZ = string_1;
		KXelXf6fpii = double_2;
		umOlXIP8gwp = double_3;
		s6vlXWLsq9C = bool_1;
	}

	private void cUBlX0iGkpq([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool NXGZQwQr9hYlKQeVHWpp()
	{
		return kguaeiQrMG2Ms3MTfXc9 == null;
	}
}
