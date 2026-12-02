using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

public sealed class CadUnderlayOptions : INotifyPropertyChanged
{
	private bool Q9sltfvOJoT = true;

	private double FbfltIAXDiQ = 0.7;

	private bool G9SltyJB6RT = true;

	private bool PcYltSvBlOi;

	private bool r8YltWhPf9y = true;

	private bool gA1lt8UGwr7 = true;

	private bool MC9lt5qYm2M = true;

	private string lXTltuTADfR = string.Empty;

	private static object n2nQc2QI5QRMxLaFqNWi;

	public bool ShowCadUnderlay
	{
		get
		{
			return Q9sltfvOJoT;
		}
		set
		{
			if (Q9sltfvOJoT != value)
			{
				Q9sltfvOJoT = value;
				eUVlt2R666e("ShowCadUnderlay");
			}
		}
	}

	public double Opacity
	{
		get
		{
			return FbfltIAXDiQ;
		}
		set
		{
			if (Math.Abs(FbfltIAXDiQ - value) > 0.001)
			{
				FbfltIAXDiQ = Math.Max(0.1, Math.Min(1.0, value));
				eUVlt2R666e("Opacity");
			}
		}
	}

	public bool ShowText
	{
		get
		{
			return G9SltyJB6RT;
		}
		set
		{
			if (G9SltyJB6RT != value)
			{
				G9SltyJB6RT = value;
				eUVlt2R666e("ShowText");
			}
		}
	}

	public bool ShowHatch
	{
		get
		{
			return PcYltSvBlOi;
		}
		set
		{
			if (PcYltSvBlOi != value)
			{
				PcYltSvBlOi = value;
				eUVlt2R666e("ShowHatch");
			}
		}
	}

	public bool SnapToCad
	{
		get
		{
			return r8YltWhPf9y;
		}
		set
		{
			if (r8YltWhPf9y != value)
			{
				r8YltWhPf9y = value;
				eUVlt2R666e("SnapToCad");
			}
		}
	}

	public bool UseCadColors
	{
		get
		{
			return gA1lt8UGwr7;
		}
		set
		{
			if (gA1lt8UGwr7 != value)
			{
				gA1lt8UGwr7 = value;
				eUVlt2R666e("UseCadColors");
			}
		}
	}

	public bool ShowScopeBox
	{
		get
		{
			return MC9lt5qYm2M;
		}
		set
		{
			if (MC9lt5qYm2M != value)
			{
				MC9lt5qYm2M = value;
				eUVlt2R666e("ShowScopeBox");
			}
		}
	}

	public string LayerFilterText
	{
		get
		{
			return lXTltuTADfR;
		}
		set
		{
			if (lXTltuTADfR != value)
			{
				lXTltuTADfR = value ?? string.Empty;
				eUVlt2R666e("LayerFilterText");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void eUVlt2R666e([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool kOAEhsQIu0t7IW6Zihja()
	{
		return n2nQc2QI5QRMxLaFqNWi == null;
	}
}
