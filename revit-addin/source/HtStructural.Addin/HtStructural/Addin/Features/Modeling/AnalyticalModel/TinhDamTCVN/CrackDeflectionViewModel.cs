using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class CrackDeflectionViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ObservableCollection<CrackCheckRow> ThMj0lE9yim;

	[CompilerGenerated]
	private Action<double, double, bool> Swtj0MEFNtr;

	private string GbBj09Zn7Mj = "";

	private string hIJj0xtaM3Z = "";

	private double gy6j0m82xWO = 30.0;

	private double Lxtj0jiZqdp = 30.0;

	private double qJUj0NvyFW8 = 200.0;

	private double yJLj0cEPkZr = 400.0;

	private string f19j0TXI8nx = "5.08";

	private double TQGj03lH0gV = 5.08;

	private double rlxj0ZFEN1U = 1.0;

	private string bAvj0P5xdPF = "D-1";

	private string Qeyj0R8WlBS = "200";

	private bool xr9j0JpOAHd = true;

	private double Ypvj0DRHlCL = 8.0;

	private double HpYj0bbJ4nP;

	private double KQAj0vDJObj;

	private string aM7j0BToqhx = "(CHƯA TÍNH)";

	private string kYrj0GYW5w6 = "#888888";

	private string neAj0hyTJik = "Chưa có dữ liệu tính toán.";

	private string Yvqj0wF4GY0 = "";

	[CompilerGenerated]
	private readonly ICommand tSUj0QP6J74;

	internal static object Jx5VdU6Wp7FGr5BJSp3X;

	public ObservableCollection<CrackCheckRow> Points
	{
		[CompilerGenerated]
		get
		{
			return ThMj0lE9yim;
		}
		[CompilerGenerated]
		set
		{
			ThMj0lE9yim = value;
		}
	}

	public Action<double, double, bool> OnCalculated
	{
		[CompilerGenerated]
		get
		{
			return Swtj0MEFNtr;
		}
		[CompilerGenerated]
		set
		{
			Swtj0MEFNtr = value;
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return GbBj09Zn7Mj;
		}
		set
		{
			GbBj09Zn7Mj = value;
			eBcj0UwRus4("ConcreteGrade");
		}
	}

	public string RebarGrade
	{
		get
		{
			return hIJj0xtaM3Z;
		}
		set
		{
			hIJj0xtaM3Z = value;
			eBcj0UwRus4("RebarGrade");
		}
	}

	public double abv
	{
		get
		{
			return gy6j0m82xWO;
		}
		set
		{
			gy6j0m82xWO = value;
			eBcj0UwRus4("abv");
		}
	}

	public double a_prime_bv
	{
		get
		{
			return Lxtj0jiZqdp;
		}
		set
		{
			Lxtj0jiZqdp = value;
			eBcj0UwRus4("a_prime_bv");
		}
	}

	public double b
	{
		get
		{
			return qJUj0NvyFW8;
		}
		set
		{
			qJUj0NvyFW8 = value;
			eBcj0UwRus4("b");
		}
	}

	public double h
	{
		get
		{
			return yJLj0cEPkZr;
		}
		set
		{
			yJLj0cEPkZr = value;
			eBcj0UwRus4("h");
		}
	}

	public string LText
	{
		get
		{
			return f19j0TXI8nx;
		}
		set
		{
			f19j0TXI8nx = value;
			eBcj0UwRus4("LText");
			if (double.TryParse(value.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				TQGj03lH0gV = result;
				zq6j0C691JQ();
			}
		}
	}

	public double L
	{
		get
		{
			return TQGj03lH0gV;
		}
		set
		{
			TQGj03lH0gV = value;
			f19j0TXI8nx = value.ToString(CultureInfo.InvariantCulture);
			eBcj0UwRus4("LText");
			zq6j0C691JQ();
		}
	}

	public int HumidityIndex
	{
		get
		{
			return (int)rlxj0ZFEN1U;
		}
		set
		{
			rlxj0ZFEN1U = value;
			eBcj0UwRus4("HumidityIndex");
		}
	}

	public string BeamName
	{
		get
		{
			return bAvj0P5xdPF;
		}
		set
		{
			bAvj0P5xdPF = value;
			eBcj0UwRus4("BeamName");
		}
	}

	public string LimitText
	{
		get
		{
			return Qeyj0R8WlBS;
		}
		set
		{
			Qeyj0R8WlBS = value;
			eBcj0UwRus4("LimitText");
		}
	}

	public bool AutoLimit
	{
		get
		{
			return xr9j0JpOAHd;
		}
		set
		{
			xr9j0JpOAHd = value;
			eBcj0UwRus4("AutoLimit");
			zq6j0C691JQ();
		}
	}

	public double StirrupDiam
	{
		get
		{
			return Ypvj0DRHlCL;
		}
		set
		{
			Ypvj0DRHlCL = value;
			eBcj0UwRus4("StirrupDiam");
		}
	}

	public double f_calc
	{
		get
		{
			return HpYj0bbJ4nP;
		}
		set
		{
			HpYj0bbJ4nP = value;
			eBcj0UwRus4("f_calc");
		}
	}

	public double f_limit_val
	{
		get
		{
			return KQAj0vDJObj;
		}
		set
		{
			KQAj0vDJObj = value;
			eBcj0UwRus4("f_limit_val");
		}
	}

	public string ResultStatus
	{
		get
		{
			return aM7j0BToqhx;
		}
		set
		{
			aM7j0BToqhx = value;
			eBcj0UwRus4("ResultStatus");
		}
	}

	public string ResultColor
	{
		get
		{
			return kYrj0GYW5w6;
		}
		set
		{
			kYrj0GYW5w6 = value;
			eBcj0UwRus4("ResultColor");
		}
	}

	public string DetailedLog
	{
		get
		{
			return neAj0hyTJik;
		}
		set
		{
			neAj0hyTJik = value;
			eBcj0UwRus4("DetailedLog");
		}
	}

	public string ConclusionText
	{
		get
		{
			return Yvqj0wF4GY0;
		}
		set
		{
			Yvqj0wF4GY0 = value;
			eBcj0UwRus4("ConclusionText");
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return tSUj0QP6J74;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void eBcj0UwRus4([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public double bAQj0LZn0uu(string string_9, double double_9)
	{
		double result = double_9 + StirrupDiam + 10.0;
		if (!string.IsNullOrWhiteSpace(string_9))
		{
			try
			{
				string[] array = string_9.ToLower().Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				if (array.Length != 0)
				{
					string[] array2 = array[0].Trim().Split('d');
					if (array2.Length == 2 && int.TryParse(array2[0], out var result2) && int.TryParse(array2[1], out var result3))
					{
						num3 = (double)result2 * Math.PI * Math.Pow(result3, 2.0) / 4.0;
						num = double_9 + StirrupDiam + (double)result3 / 2.0;
					}
				}
				if (array.Length > 1)
				{
					string[] array3 = array[1].Trim().Split('d');
					if (array3.Length == 2 && int.TryParse(array3[0], out var result4) && int.TryParse(array3[1], out var result5))
					{
						num4 = (double)result4 * Math.PI * Math.Pow(result5, 2.0) / 4.0;
						double num5 = 0.0;
						if (!(num3 <= 0.0))
						{
							int.TryParse(array[0].Trim().Split('d')[1], out var result6);
							num5 = result6;
						}
						double val = Math.Max(num5, result5);
						double num6 = Math.Max(30.0, val);
						num2 = num + num5 / 2.0 + num6 + (double)result5 / 2.0;
					}
				}
				if (!(num3 + num4 <= 0.0))
				{
					return Math.Round((num3 * num + num4 * num2) / (num3 + num4), 1);
				}
			}
			catch
			{
			}
			return result;
		}
		return result;
	}

	public CrackDeflectionViewModel()
	{
		Points = new ObservableCollection<CrackCheckRow>();
		for (int i = 0; i < 7; i++)
		{
			Points.Add(new CrackCheckRow());
		}
		Points[3].BotRebar = "2D16";
		tSUj0QP6J74 = new RelayCommand(vZ5j0euEDI5);
		zq6j0C691JQ();
	}

	private void zq6j0C691JQ()
	{
		if (AutoLimit)
		{
			double num = L * 1000.0;
			double num2 = TinhDamTCVNBeamDeflectionCalculator.aXijw0Hm6Ti(num);
			if (num2 > 0.0)
			{
				LimitText = Math.Round(num / num2, 0).ToString();
			}
		}
	}

	private double RC4j0isAbBn(string string_9)
	{
		if (string.IsNullOrWhiteSpace(string_9))
		{
			return 0.0;
		}
		double num = 0.0;
		string[] array = string_9.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim().ToUpper();
			if (text.Contains("D"))
			{
				string[] array2 = text.Split('D');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result) && double.TryParse(array2[1], out var result2))
				{
					num += (double)result * Math.PI * result2 * result2 / 4.0;
				}
			}
		}
		return num;
	}

	private void vZ5j0euEDI5(object object_1)
	{
		try
		{
			DeflectionInput deflectionInput = new DeflectionInput();
			deflectionInput.b = b;
			deflectionInput.h = h;
			deflectionInput.L = L * 1000.0;
			if (Enum.TryParse<ConcreteGrade>(ConcreteGrade, out var result))
			{
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(result);
				deflectionInput.Rb = concrete.Rb;
				deflectionInput.Rbt_ser = concrete.RbtSer;
				deflectionInput.Eb = concrete.Eb;
				deflectionInput.Rb_ser = concrete.Rbn;
			}
			else
			{
				deflectionInput.Rb = 13.0;
				deflectionInput.Rbt_ser = 1.45;
				deflectionInput.Eb = 28500.0;
				deflectionInput.Rb_ser = 16.5;
			}
			deflectionInput.Es = 200000.0;
			deflectionInput.PhiB_short = 0.176;
			if (HumidityIndex == 0)
			{
				deflectionInput.PhiB = 3.4;
			}
			else if (HumidityIndex != 1)
			{
				deflectionInput.PhiB = 2.0;
			}
			else
			{
				deflectionInput.PhiB = 2.8;
			}
			deflectionInput.NSections = 6;
			deflectionInput.M_nh = new double[7];
			deflectionInput.M_dh = new double[7];
			deflectionInput.X_pos = new double[7];
			deflectionInput.Rebar = new SectionRebarArea[7];
			double num = deflectionInput.L / 6.0;
			for (int i = 0; i < 7; i++)
			{
				deflectionInput.X_pos[i] = (double)i * num;
				deflectionInput.M_nh[i] = Points[i].M1;
				deflectionInput.M_dh[i] = Points[i].M2;
				bool flag = deflectionInput.M_nh[i] < 0.0;
				deflectionInput.Rebar[i] = new SectionRebarArea
				{
					As_compress = (flag ? RC4j0isAbBn(Points[i].BotRebar) : RC4j0isAbBn(Points[i].TopRebar)),
					As_tension = (flag ? RC4j0isAbBn(Points[i].TopRebar) : RC4j0isAbBn(Points[i].BotRebar)),
					a = ((!flag) ? bAQj0LZn0uu(Points[i].BotRebar, abv) : bAQj0LZn0uu(Points[i].TopRebar, a_prime_bv)),
					a_prime = ((!flag) ? bAQj0LZn0uu(Points[i].TopRebar, a_prime_bv) : bAQj0LZn0uu(Points[i].BotRebar, abv))
				};
			}
			DeflectionResult rX5HZKjhddnLFD5y5nb3 = TinhDamTCVNBeamDeflectionCalculator.Calculate(deflectionInput);
			for (int j = 0; j < 7; j++)
			{
				if (rX5HZKjhddnLFD5y5nb3.Sections != null && rX5HZKjhddnLFD5y5nb3.Sections.Length > j)
				{
					Points[j].M_crc = Math.Round(rX5HZKjhddnLFD5y5nb3.Sections[j].Mcrc, 2);
					Points[j].I_red = rX5HZKjhddnLFD5y5nb3.Sections[j].I_red;
					Points[j].Curvature = rX5HZKjhddnLFD5y5nb3.Sections[j].Curvature;
					Points[j].IsCracked = rX5HZKjhddnLFD5y5nb3.Sections[j].IsCracked;
					Points[j].Curvature_1 = rX5HZKjhddnLFD5y5nb3.Sections[j].Curvature_1;
					Points[j].Curvature_2 = rX5HZKjhddnLFD5y5nb3.Sections[j].Curvature_2;
					Points[j].Curvature_3 = rX5HZKjhddnLFD5y5nb3.Sections[j].Curvature_3;
					Points[j].AsTensionVal = deflectionInput.Rebar[j].As_tension;
					Points[j].AsCompressVal = deflectionInput.Rebar[j].As_compress;
					Points[j].h0 = deflectionInput.h - deflectionInput.Rebar[j].a;
					Points[j].Ic = rX5HZKjhddnLFD5y5nb3.Sections[j].I_red_nxt;
					Points[j].D_short = rX5HZKjhddnLFD5y5nb3.Sections[j].D1;
					Points[j].D_long = rX5HZKjhddnLFD5y5nb3.Sections[j].D3;
				}
			}
			f_calc = Math.Round(rX5HZKjhddnLFD5y5nb3.Deflection, 2);
			if (!double.TryParse(LimitText, out var result2) || !(result2 > 0.0))
			{
				f_limit_val = rX5HZKjhddnLFD5y5nb3.DeflectionLimit;
			}
			else
			{
				f_limit_val = Math.Round(deflectionInput.L / result2, 2);
				rX5HZKjhddnLFD5y5nb3.IsOk = f_calc <= f_limit_val;
			}
			if (rX5HZKjhddnLFD5y5nb3.IsOk)
			{
				ResultStatus = "(OK)";
				ResultColor = "#4CAF50";
			}
			else
			{
				ResultStatus = "(NG)";
				ResultColor = "#F44336";
			}
			DetailedLog = rX5HZKjhddnLFD5y5nb3.DetailedLog;
			ConclusionText = $"Ket luan: Do vong lon nhat f = {f_calc:F1} mm <= [fu] = {f_limit_val:F1} mm => {(rX5HZKjhddnLFD5y5nb3.IsOk ? "DAT (OK)" : "KHONG DAT (NG)")}";
			OnCalculated?.Invoke(f_calc, f_limit_val, rX5HZKjhddnLFD5y5nb3.IsOk);
		}
		catch (Exception ex)
		{
			DetailedLog = "Lỗi tính toán: " + ex.Message;
			ResultStatus = "(ERR)";
			ResultColor = "#F44336";
			ConclusionText = "Loi tinh toan!";
		}
	}

	internal static bool TBE4PN6WtHKKZM9lJHCf()
	{
		return Jx5VdU6Wp7FGr5BJSp3X == null;
	}
}
