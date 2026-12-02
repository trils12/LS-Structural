using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

public class ConvertToVaryingSetViewModel : INotifyPropertyChanged
{
	public class EEge1fRYTNugNsGLaZhr
	{
		[CompilerGenerated]
		private string JKNRY3T8xyP;

		[CompilerGenerated]
		private double Q5BRYZwdQm1;

		internal static object vHg2WD20AHGyaLe7W8w8;

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return JKNRY3T8xyP;
			}
			[CompilerGenerated]
			set
			{
				JKNRY3T8xyP = value;
			}
		}

		public double ValueMm
		{
			[CompilerGenerated]
			get
			{
				return Q5BRYZwdQm1;
			}
			[CompilerGenerated]
			set
			{
				Q5BRYZwdQm1 = value;
			}
		}

		internal static bool sGUYu620Fy1bHk5Atu4K()
		{
			return vHg2WD20AHGyaLe7W8w8 == null;
		}
	}

	private double gYreUiyop0M;

	private double rZfeUevbgHG;

	private int ml6eUlD0QH4;

	private string qcYeUMtscGO;

	private string leBeU9gV1bI;

	private bool LLyeUxeImQ8;

	private bool cuaeUmifEEw = true;

	private double ELIeUjr9b3w;

	private double ijUeUNBJ78i;

	[CompilerGenerated]
	private readonly ObservableCollection<EEge1fRYTNugNsGLaZhr> JKQeUcn50BE = new ObservableCollection<EEge1fRYTNugNsGLaZhr>();

	internal static object YeixCSQl2rnrWfBH5n8K;

	public ObservableCollection<EEge1fRYTNugNsGLaZhr> SpacingList
	{
		[CompilerGenerated]
		get
		{
			return JKQeUcn50BE;
		}
	}

	public double Spacing
	{
		get
		{
			return gYreUiyop0M;
		}
		set
		{
			if (gYreUiyop0M != value)
			{
				gYreUiyop0M = value;
				PdBeUC3ISZF("Spacing");
				PdBeUC3ISZF("EstimatedBarCount");
			}
		}
	}

	public double DistributionLength
	{
		get
		{
			return rZfeUevbgHG;
		}
		set
		{
			if (rZfeUevbgHG != value)
			{
				rZfeUevbgHG = value;
				PdBeUC3ISZF("DistributionLength");
				PdBeUC3ISZF("EstimatedBarCount");
			}
		}
	}

	public int RebarCount
	{
		get
		{
			return ml6eUlD0QH4;
		}
		set
		{
			if (ml6eUlD0QH4 != value)
			{
				ml6eUlD0QH4 = value;
				PdBeUC3ISZF("RebarCount");
			}
		}
	}

	public int EstimatedBarCount
	{
		get
		{
			if (Spacing > 0.0)
			{
				return (int)(DistributionLength / Spacing) + 1;
			}
			return 0;
		}
	}

	public string BarTypeName
	{
		get
		{
			return qcYeUMtscGO;
		}
		set
		{
			if (qcYeUMtscGO != value)
			{
				qcYeUMtscGO = value;
				PdBeUC3ISZF("BarTypeName");
			}
		}
	}

	public string HostName
	{
		get
		{
			return leBeU9gV1bI;
		}
		set
		{
			if (leBeU9gV1bI != value)
			{
				leBeU9gV1bI = value;
				PdBeUC3ISZF("HostName");
			}
		}
	}

	public bool DialogResult
	{
		get
		{
			return LLyeUxeImQ8;
		}
		set
		{
			if (LLyeUxeImQ8 != value)
			{
				LLyeUxeImQ8 = value;
				PdBeUC3ISZF("DialogResult");
			}
		}
	}

	public bool UseShortestBar
	{
		get
		{
			return cuaeUmifEEw;
		}
		set
		{
			if (cuaeUmifEEw != value)
			{
				cuaeUmifEEw = value;
				PdBeUC3ISZF("UseShortestBar");
				PdBeUC3ISZF("UseLongestBar");
				PdBeUC3ISZF("SelectedTemplateLength");
			}
		}
	}

	public bool UseLongestBar
	{
		get
		{
			return !cuaeUmifEEw;
		}
		set
		{
			UseShortestBar = !value;
		}
	}

	public double ShortestBarLength
	{
		get
		{
			return ELIeUjr9b3w;
		}
		set
		{
			if (ELIeUjr9b3w != value)
			{
				ELIeUjr9b3w = value;
				PdBeUC3ISZF("ShortestBarLength");
				PdBeUC3ISZF("SelectedTemplateLength");
			}
		}
	}

	public double LongestBarLength
	{
		get
		{
			return ijUeUNBJ78i;
		}
		set
		{
			if (ijUeUNBJ78i != value)
			{
				ijUeUNBJ78i = value;
				PdBeUC3ISZF("LongestBarLength");
				PdBeUC3ISZF("SelectedTemplateLength");
			}
		}
	}

	public double SelectedTemplateLength
	{
		get
		{
			if (!UseShortestBar)
			{
				return LongestBarLength;
			}
			return ShortestBarLength;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void VYmeUL9KpwO(List<double> list_0)
	{
		SpacingList.Clear();
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		if (list_0.Count <= 10)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				double valueMm = list_0[i] * 304.8;
				SpacingList.Add(new EEge1fRYTNugNsGLaZhr
				{
					Label = $"#{i + 1} → #{i + 2}:",
					ValueMm = valueMm
				});
			}
			return;
		}
		double num = double.MaxValue;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (double item in list_0)
		{
			double num4 = item * 304.8;
			if (!(num4 >= num))
			{
				num = num4;
			}
			if (!(num4 <= num2))
			{
				num2 = num4;
			}
			num3 += num4;
		}
		SpacingList.Add(new EEge1fRYTNugNsGLaZhr
		{
			Label = "Nhỏ nhất:",
			ValueMm = num
		});
		SpacingList.Add(new EEge1fRYTNugNsGLaZhr
		{
			Label = "Lớn nhất:",
			ValueMm = num2
		});
		SpacingList.Add(new EEge1fRYTNugNsGLaZhr
		{
			Label = "Trung bình:",
			ValueMm = num3 / (double)list_0.Count
		});
	}

	protected void PdBeUC3ISZF([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool yuDQq5QlfRZcINC2ZZFe()
	{
		return YeixCSQl2rnrWfBH5n8K == null;
	}
}
