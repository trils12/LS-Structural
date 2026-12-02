using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Beam.DucDamHaCote;

public class DucDamHaCoteViewModel : INotifyPropertyChanged
{
	private double EXDlw5lFG4H = 50.0;

	private double AW9lwuxYX86;

	private bool x99lw1jVb41 = true;

	private bool PCYlw701JIE;

	private string DSblwOfLjjR = "";

	private DucDamAction RLYlwqhWZbY;

	private int kO4lwgo8B16;

	private string rDrlwaQpIPy = "Tự động";

	internal static object imntJNQQKUY5lA8eB53P;

	public int SelectedBeamsCount
	{
		get
		{
			return kO4lwgo8B16;
		}
		set
		{
			if (kO4lwgo8B16 != value)
			{
				kO4lwgo8B16 = value;
				OnPropertyChanged("SelectedBeamsCount");
				OnPropertyChanged("BeamSummaryText");
			}
		}
	}

	public string SelectedLevelName
	{
		get
		{
			return rDrlwaQpIPy;
		}
		set
		{
			if (rDrlwaQpIPy != value)
			{
				rDrlwaQpIPy = value;
				OnPropertyChanged("SelectedLevelName");
				OnPropertyChanged("BeamSummaryText");
			}
		}
	}

	public string BeamSummaryText => $"Đã chọn {SelectedBeamsCount} dầm ({SelectedLevelName})";

	public double ChieuSauMm
	{
		get
		{
			return EXDlw5lFG4H;
		}
		set
		{
			if (Math.Abs(EXDlw5lFG4H - value) > 0.001)
			{
				EXDlw5lFG4H = value;
				OnPropertyChanged("ChieuSauMm");
			}
		}
	}

	public double MoRongBienMm
	{
		get
		{
			return AW9lwuxYX86;
		}
		set
		{
			if (Math.Abs(AW9lwuxYX86 - value) > 0.001)
			{
				AW9lwuxYX86 = value;
				OnPropertyChanged("MoRongBienMm");
			}
		}
	}

	public bool IsVoidMode
	{
		get
		{
			return x99lw1jVb41;
		}
		set
		{
			if (x99lw1jVb41 != value)
			{
				x99lw1jVb41 = value;
				if (value)
				{
					PCYlw701JIE = false;
				}
				OnPropertyChanged("IsVoidMode");
				OnPropertyChanged("IsByFaceMode");
			}
		}
	}

	public bool IsByFaceMode
	{
		get
		{
			return PCYlw701JIE;
		}
		set
		{
			if (PCYlw701JIE != value)
			{
				PCYlw701JIE = value;
				if (value)
				{
					x99lw1jVb41 = false;
				}
				OnPropertyChanged("IsByFaceMode");
				OnPropertyChanged("IsVoidMode");
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return DSblwOfLjjR;
		}
		set
		{
			DSblwOfLjjR = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public DucDamAction SelectedAction
	{
		get
		{
			return RLYlwqhWZbY;
		}
		set
		{
			RLYlwqhWZbY = value;
			OnPropertyChanged("SelectedAction");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public DucDamHaCoteViewModel()
	{
	}

	public DucDamHaCoteViewModel(int int_1, string string_2)
	{
		kO4lwgo8B16 = int_1;
		rDrlwaQpIPy = ((!string.IsNullOrEmpty(string_2)) ? string_2 : "Tự động");
	}

	public void I6ClwWqraXq(double double_2)
	{
		ChieuSauMm = double_2;
	}

	public DucDamHaCoteSettings LDhlw8r45F1()
	{
		return new DucDamHaCoteSettings
		{
			ChieuSauMm = ChieuSauMm,
			MoRongBienMm = MoRongBienMm,
			Mode = ((!IsVoidMode) ? DucDamMode.ByFace : DucDamMode.Void),
			Comments = "HT_HaCote_WC"
		};
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool gcsuRJQQE2oSOfZSrOwR()
	{
		return imntJNQQKUY5lA8eB53P == null;
	}
}
