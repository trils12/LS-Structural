using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class LoadComboData : INotifyPropertyChanged
{
	private string SxPmrc50TWu = "C2";

	private double cGFmrTkNu8J = 1.0;

	private double jWZmr3EFrMN = 1.0;

	[CompilerGenerated]
	private ObservableCollection<LoadCaseItem> XvMmrZBkJA5 = new ObservableCollection<LoadCaseItem>();

	private DataTable VismrPjUFQl = new DataTable();

	private DataTable d5imrRjCQfx = new DataTable();

	[CompilerGenerated]
	private string oDmmrJ8Oqey = "ENVULS";

	[CompilerGenerated]
	private string m9amrDqhxiE = "ENVSLS";

	private static object AfJI2S6vDJsbp0dMnv0V;

	public string CapCongTrinh
	{
		get
		{
			return SxPmrc50TWu;
		}
		set
		{
			SxPmrc50TWu = value ?? "C2";
			QGMmrjQk0eM("CapCongTrinh");
		}
	}

	public double GammaNUls
	{
		get
		{
			return cGFmrTkNu8J;
		}
		set
		{
			cGFmrTkNu8J = value;
			QGMmrjQk0eM("GammaNUls");
		}
	}

	public double GammaNSls
	{
		get
		{
			return jWZmr3EFrMN;
		}
		set
		{
			jWZmr3EFrMN = value;
			QGMmrjQk0eM("GammaNSls");
		}
	}

	public ObservableCollection<LoadCaseItem> LoadCases
	{
		[CompilerGenerated]
		get
		{
			return XvMmrZBkJA5;
		}
		[CompilerGenerated]
		set
		{
			XvMmrZBkJA5 = value;
		}
	}

	public DataTable UlsTable
	{
		get
		{
			return VismrPjUFQl;
		}
		set
		{
			VismrPjUFQl = value;
			QGMmrjQk0eM("UlsTable");
		}
	}

	public DataTable SlsTable
	{
		get
		{
			return d5imrRjCQfx;
		}
		set
		{
			d5imrRjCQfx = value;
			QGMmrjQk0eM("SlsTable");
		}
	}

	public string EnvUlsName
	{
		[CompilerGenerated]
		get
		{
			return oDmmrJ8Oqey;
		}
		[CompilerGenerated]
		set
		{
			oDmmrJ8Oqey = value;
		}
	}

	public string EnvSlsName
	{
		[CompilerGenerated]
		get
		{
			return m9amrDqhxiE;
		}
		[CompilerGenerated]
		set
		{
			m9amrDqhxiE = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LoadComboData()
	{
		LoadCases.CollectionChanged += CLSmrmBfQeG;
	}

	private void CLSmrmBfQeG(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (LoadCaseItem newItem in e.NewItems)
			{
				newItem.c3FmrMLM8QS = (string string_3, string string_4) =>
				{
					bool flag3 = false;
					if (string.IsNullOrEmpty(string_3) || string.IsNullOrEmpty(string_4))
					{
						if (string.IsNullOrEmpty(string_3) && !string.IsNullOrEmpty(string_4))
						{
							if (VismrPjUFQl != null && !VismrPjUFQl.Columns.Contains(string_4))
							{
								int ordinal3 = (VismrPjUFQl.Columns.Contains("Ghi chú") ? VismrPjUFQl.Columns.IndexOf("Ghi chú") : VismrPjUFQl.Columns.Count);
								VismrPjUFQl.Columns.Add(string_4, typeof(string)).SetOrdinal(ordinal3);
								flag3 = true;
							}
							if (d5imrRjCQfx != null && !d5imrRjCQfx.Columns.Contains(string_4))
							{
								int ordinal4 = (d5imrRjCQfx.Columns.Contains("Ghi chú") ? d5imrRjCQfx.Columns.IndexOf("Ghi chú") : d5imrRjCQfx.Columns.Count);
								d5imrRjCQfx.Columns.Add(string_4, typeof(string)).SetOrdinal(ordinal4);
								flag3 = true;
							}
						}
					}
					else
					{
						if (VismrPjUFQl != null && VismrPjUFQl.Columns.Contains(string_3))
						{
							VismrPjUFQl.Columns[string_3].ColumnName = string_4;
							flag3 = true;
						}
						if (d5imrRjCQfx != null && d5imrRjCQfx.Columns.Contains(string_3))
						{
							d5imrRjCQfx.Columns[string_3].ColumnName = string_4;
							flag3 = true;
						}
					}
					if (flag3)
					{
						DataTable vismrPjUFQl3 = VismrPjUFQl;
						UlsTable = null;
						UlsTable = vismrPjUFQl3;
						DataTable slsTable3 = d5imrRjCQfx;
						SlsTable = null;
						SlsTable = slsTable3;
					}
				};
				if (!string.IsNullOrEmpty(newItem.CaseName))
				{
					bool flag = false;
					string caseName = newItem.CaseName;
					if (VismrPjUFQl != null && !VismrPjUFQl.Columns.Contains(caseName))
					{
						int ordinal = (VismrPjUFQl.Columns.Contains("Ghi chú") ? VismrPjUFQl.Columns.IndexOf("Ghi chú") : VismrPjUFQl.Columns.Count);
						VismrPjUFQl.Columns.Add(caseName, typeof(string)).SetOrdinal(ordinal);
						flag = true;
					}
					if (d5imrRjCQfx != null && !d5imrRjCQfx.Columns.Contains(caseName))
					{
						int ordinal2 = (d5imrRjCQfx.Columns.Contains("Ghi chú") ? d5imrRjCQfx.Columns.IndexOf("Ghi chú") : d5imrRjCQfx.Columns.Count);
						d5imrRjCQfx.Columns.Add(caseName, typeof(string)).SetOrdinal(ordinal2);
						flag = true;
					}
					if (flag)
					{
						DataTable vismrPjUFQl = VismrPjUFQl;
						UlsTable = null;
						UlsTable = vismrPjUFQl;
						DataTable slsTable = d5imrRjCQfx;
						SlsTable = null;
						SlsTable = slsTable;
					}
				}
			}
		}
		if (e.OldItems == null)
		{
			return;
		}
		foreach (LoadCaseItem oldItem in e.OldItems)
		{
			string caseName2 = oldItem.CaseName;
			if (!string.IsNullOrEmpty(caseName2))
			{
				bool flag2 = false;
				if (VismrPjUFQl != null && VismrPjUFQl.Columns.Contains(caseName2))
				{
					VismrPjUFQl.Columns.Remove(caseName2);
					flag2 = true;
				}
				if (d5imrRjCQfx != null && d5imrRjCQfx.Columns.Contains(caseName2))
				{
					d5imrRjCQfx.Columns.Remove(caseName2);
					flag2 = true;
				}
				if (flag2)
				{
					DataTable vismrPjUFQl2 = VismrPjUFQl;
					UlsTable = null;
					UlsTable = vismrPjUFQl2;
					DataTable slsTable2 = d5imrRjCQfx;
					SlsTable = null;
					SlsTable = slsTable2;
				}
			}
		}
	}

	protected void QGMmrjQk0eM([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	[CompilerGenerated]
	private void U6gmrNSDidq(string string_3, string string_4)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(string_3) || string.IsNullOrEmpty(string_4))
		{
			if (string.IsNullOrEmpty(string_3) && !string.IsNullOrEmpty(string_4))
			{
				if (VismrPjUFQl != null && !VismrPjUFQl.Columns.Contains(string_4))
				{
					int ordinal = (VismrPjUFQl.Columns.Contains("Ghi chú") ? VismrPjUFQl.Columns.IndexOf("Ghi chú") : VismrPjUFQl.Columns.Count);
					VismrPjUFQl.Columns.Add(string_4, typeof(string)).SetOrdinal(ordinal);
					flag = true;
				}
				if (d5imrRjCQfx != null && !d5imrRjCQfx.Columns.Contains(string_4))
				{
					int ordinal2 = (d5imrRjCQfx.Columns.Contains("Ghi chú") ? d5imrRjCQfx.Columns.IndexOf("Ghi chú") : d5imrRjCQfx.Columns.Count);
					d5imrRjCQfx.Columns.Add(string_4, typeof(string)).SetOrdinal(ordinal2);
					flag = true;
				}
			}
		}
		else
		{
			if (VismrPjUFQl != null && VismrPjUFQl.Columns.Contains(string_3))
			{
				VismrPjUFQl.Columns[string_3].ColumnName = string_4;
				flag = true;
			}
			if (d5imrRjCQfx != null && d5imrRjCQfx.Columns.Contains(string_3))
			{
				d5imrRjCQfx.Columns[string_3].ColumnName = string_4;
				flag = true;
			}
		}
		if (flag)
		{
			DataTable vismrPjUFQl = VismrPjUFQl;
			UlsTable = null;
			UlsTable = vismrPjUFQl;
			DataTable slsTable = d5imrRjCQfx;
			SlsTable = null;
			SlsTable = slsTable;
		}
	}

	internal static bool PWxw1N6vbYdGTskYCv6c()
	{
		return AfJI2S6vDJsbp0dMnv0V == null;
	}
}
