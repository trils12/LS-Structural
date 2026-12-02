using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.UI;

public class AutoOrthogonalViewModel : INotifyPropertyChanged
{
	private Document MXwjpBFejef;

	private double xbijpGkioi2 = 3.0;

	private int iX3jph1oUE0;

	[CompilerGenerated]
	private readonly ObservableCollection<OrthogonalMemberItem> PyUjpw9W7ci = new ObservableCollection<OrthogonalMemberItem>();

	private static object rf11lZ67us9JxiHl3f7S;

	public double ToleranceDegree
	{
		get
		{
			return xbijpGkioi2;
		}
		set
		{
			if (xbijpGkioi2 != value)
			{
				xbijpGkioi2 = value;
				QK2jpvg0AoL("ToleranceDegree");
				hsnjpDSPXYE();
			}
		}
	}

	public int SelectedPivotIndex
	{
		get
		{
			return iX3jph1oUE0;
		}
		set
		{
			if (iX3jph1oUE0 != value)
			{
				iX3jph1oUE0 = value;
				QK2jpvg0AoL("SelectedPivotIndex");
			}
		}
	}

	public ObservableCollection<OrthogonalMemberItem> Members
	{
		[CompilerGenerated]
		get
		{
			return PyUjpw9W7ci;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AutoOrthogonalViewModel(List<AnalyticalMember> list_0, Document document_1)
	{
		MXwjpBFejef = document_1;
		foreach (AnalyticalMember item in list_0)
		{
			Members.Add(new OrthogonalMemberItem(item, document_1));
		}
		hsnjpDSPXYE();
	}

	public void hsnjpDSPXYE()
	{
		foreach (OrthogonalMemberItem member in Members)
		{
			if (member.Member.GetCurve() is Line { Direction: var direction })
			{
				double num = Au8jpbpysHI(direction, XYZ.BasisX);
				double num2 = Au8jpbpysHI(direction, XYZ.BasisY);
				double num3 = Au8jpbpysHI(direction, XYZ.BasisZ);
				double num4 = Math.Min(num, Math.Min(num2, num3));
				if (num4 != num)
				{
					if (num4 != num2)
					{
						member.ClosestAxis = XYZ.BasisZ;
						member.ClosestAxisName = "Z";
						member.AngleDeviation = num3;
					}
					else
					{
						member.ClosestAxis = XYZ.BasisY;
						member.ClosestAxisName = "Y";
						member.AngleDeviation = num2;
					}
				}
				else
				{
					member.ClosestAxis = XYZ.BasisX;
					member.ClosestAxisName = "X";
					member.AngleDeviation = num;
				}
				double num5 = member.AngleDeviation * 180.0 / Math.PI;
				if (num5 >= 0.01)
				{
					if (num5 > ToleranceDegree)
					{
						member.StatusText = $"⚪ Lệch {num5:F2}° - Góc quá lớn (Bỏ qua)";
						member.IsWarning = false;
						member.IsSelected = false;
					}
					else
					{
						member.StatusText = $"\ud83d\udd34 Lệch {num5:F2}° so với trục {member.ClosestAxisName}";
						member.IsWarning = true;
						member.IsSelected = true;
					}
				}
				else
				{
					member.StatusText = "\ud83d\udfe2 Song song hoàn hảo với trục " + member.ClosestAxisName;
					member.IsWarning = false;
					member.IsSelected = false;
				}
			}
			else
			{
				member.StatusText = "Không phải đoạn thẳng";
				member.IsSelected = false;
				member.IsWarning = false;
			}
		}
	}

	private double Au8jpbpysHI(XYZ xyz_0, XYZ xyz_1)
	{
		double val = xyz_0.AngleTo(xyz_1);
		double val2 = xyz_0.AngleTo(-xyz_1);
		return Math.Min(val, val2);
	}

	protected void QK2jpvg0AoL([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool MR1RN2671Er2AxiXcEVs()
	{
		return rf11lZ67us9JxiHl3f7S == null;
	}
}
