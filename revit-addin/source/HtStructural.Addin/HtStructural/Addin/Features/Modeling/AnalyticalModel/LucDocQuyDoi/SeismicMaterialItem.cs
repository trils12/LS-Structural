using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class SeismicMaterialItem : SeismicObservableBase
{
	private bool n9wNNjsgan7;

	[CompilerGenerated]
	private double? xQ2NNNNvNtT;

	[CompilerGenerated]
	private string Y7MNNcpvhOc = "";

	[CompilerGenerated]
	private string YbTNNTOwv2N = "";

	private string MYnNN3pok76 = "EN 1992";

	private string A07NNZ91V3G = "";

	private string UDRNNPfRsd6 = "";

	private double xiNNNRT4wd4;

	private double dVBNNJde4sj = 1.0;

	private double YTJNNDOGX5h = 1.5;

	private double ljXNNbdZ7yh;

	[CompilerGenerated]
	private string w9kNNvffrXy = "";

	internal static object L1HgoP6KxG8W3CGekTtd;

	public double? SourceFc
	{
		[CompilerGenerated]
		get
		{
			return xQ2NNNNvNtT;
		}
		[CompilerGenerated]
		set
		{
			xQ2NNNNvNtT = value;
		}
	}

	public string SourceInfo
	{
		[CompilerGenerated]
		get
		{
			return Y7MNNcpvhOc;
		}
		[CompilerGenerated]
		set
		{
			Y7MNNcpvhOc = value;
		}
	}

	public string SourceError
	{
		[CompilerGenerated]
		get
		{
			return YbTNNTOwv2N;
		}
		[CompilerGenerated]
		set
		{
			YbTNNTOwv2N = value;
		}
	}

	public bool HasSource => !string.IsNullOrEmpty(SourceInfo);

	public bool Manual => !UseSource;

	public bool UseSource
	{
		get
		{
			return n9wNNjsgan7;
		}
		set
		{
			if (n9wNNjsgan7 != value)
			{
				if (!value)
				{
					xiNNNRT4wd4 = Fck;
					MYnNN3pok76 = Mode;
					UDRNNPfRsd6 = Grade;
					A07NNZ91V3G = Note;
				}
				n9wNNjsgan7 = value;
				string[] array = new string[8] { "UseSource", "Manual", "Fck", "Mode", "Grade", "Note", "Strength", "Description" };
				foreach (string name in array)
				{
					N2ANjgoa0ni(name);
				}
			}
		}
	}

	public string Material
	{
		[CompilerGenerated]
		get
		{
			return w9kNNvffrXy;
		}
		[CompilerGenerated]
		set
		{
			w9kNNvffrXy = value;
		}
	}

	public string Mode
	{
		get
		{
			if (!UseSource)
			{
				return MYnNN3pok76;
			}
			return "EN 1992";
		}
		set
		{
			if (!(value == Mode))
			{
				UseSource = false;
				Set(ref MYnNN3pok76, value, "Mode");
				VAhNNmBS9GN(value);
				bs7NN9fsoiu();
			}
		}
	}

	public string Grade
	{
		get
		{
			if (UseSource)
			{
				return Material + " (fc tu ETABS)";
			}
			if (string.IsNullOrWhiteSpace(UDRNNPfRsd6))
			{
				VAhNNmBS9GN(Mode);
			}
			if (string.IsNullOrWhiteSpace(UDRNNPfRsd6))
			{
				return Material;
			}
			return UDRNNPfRsd6;
		}
		set
		{
			if (!(value == Grade))
			{
				UseSource = false;
				Set(ref UDRNNPfRsd6, value, "Grade");
			}
		}
	}

	public double Fck
	{
		get
		{
			if (UseSource)
			{
				return SourceFc.GetValueOrDefault();
			}
			return xiNNNRT4wd4;
		}
		set
		{
			if (value != Fck)
			{
				UseSource = false;
				Set(ref xiNNNRT4wd4, value, "Fck");
				bs7NN9fsoiu();
			}
		}
	}

	public double Alpha
	{
		get
		{
			return dVBNNJde4sj;
		}
		set
		{
			Set(ref dVBNNJde4sj, value, "Alpha");
			bs7NN9fsoiu();
		}
	}

	public double Gamma
	{
		get
		{
			return YTJNNDOGX5h;
		}
		set
		{
			Set(ref YTJNNDOGX5h, value, "Gamma");
			bs7NN9fsoiu();
		}
	}

	public double Direct
	{
		get
		{
			if (ljXNNbdZ7yh <= 0.0 && !UseSource)
			{
				VAhNNmBS9GN(Mode);
			}
			return ljXNNbdZ7yh;
		}
		set
		{
			if (value != Direct)
			{
				UseSource = false;
				Set(ref ljXNNbdZ7yh, value, "Direct");
				bs7NN9fsoiu();
			}
		}
	}

	public string Note
	{
		get
		{
			if (!UseSource)
			{
				if (string.IsNullOrWhiteSpace(A07NNZ91V3G))
				{
					VAhNNmBS9GN(Mode);
				}
				if (string.IsNullOrWhiteSpace(A07NNZ91V3G))
				{
					if (Mode == "TCVN 5574 (Rb)")
					{
						return "TCVN 5574:2018 Bang 6";
					}
					return "Chi dinh truc tiep";
				}
				return A07NNZ91V3G;
			}
			return SourceInfo;
		}
		set
		{
			if (!(value == Note))
			{
				UseSource = false;
				Set(ref A07NNZ91V3G, value, "Note");
			}
		}
	}

	public double Strength
	{
		get
		{
			if (!(Mode == "EN 1992"))
			{
				if (!(Direct > 0.0))
				{
					VAhNNmBS9GN(Mode);
				}
				if (!(Direct <= 0.0))
				{
					return Direct;
				}
				return 14.5;
			}
			return Alpha * Fck / Gamma;
		}
	}

	public string Description
	{
		get
		{
			if (Mode == "EN 1992")
			{
				return $"{(UseSource ? "Dung nguon" : "Chi dinh trong tool")}; {Grade}; fcd = {Alpha:G10} × {Fck:G10} / {Gamma:G10} = {Strength:G10} MPa; {Note}; fc nguon = {SourceFc:G10} MPa";
			}
			return $"Chi dinh trong tool; {Grade}; {((!(Mode == "TCVN 5574 (Rb)")) ? "fcd" : "Rb")} = {Direct:G10} MPa; {Note}; fc nguon = {SourceFc:G10} MPa";
		}
	}

	private void bs7NN9fsoiu()
	{
		N2ANjgoa0ni("Strength");
		N2ANjgoa0ni("Description");
	}

	public static (string, double) rbUNNxKTJkV(string string_6, double? nullable_1)
	{
		string text = (string_6 ?? "").ToUpperInvariant();
		if (!text.Contains("B60"))
		{
			if (!text.Contains("B55"))
			{
				if (!text.Contains("B50"))
				{
					if (!text.Contains("B45"))
					{
						if (!text.Contains("B40"))
						{
							if (!text.Contains("B35"))
							{
								if (!text.Contains("B30"))
								{
									if (!text.Contains("B25"))
									{
										if (text.Contains("B22.5") || text.Contains("B22,5"))
										{
											return ("B22.5", 13.0);
										}
										if (!text.Contains("B20"))
										{
											if (!text.Contains("B15"))
											{
												if (text.Contains("M600") || text.Contains("M-600"))
												{
													return ("B45 (M600)", 25.0);
												}
												if (text.Contains("M500") || text.Contains("M-500"))
												{
													return ("B40 (M500)", 22.0);
												}
												if (text.Contains("M450") || text.Contains("M-450"))
												{
													return ("B35 (M450)", 19.5);
												}
												if (text.Contains("M400") || text.Contains("M-400"))
												{
													return ("B30 (M400)", 17.0);
												}
												if (text.Contains("M350") || text.Contains("M-350"))
												{
													return ("B25 (M350)", 14.5);
												}
												if (text.Contains("M300") || text.Contains("M-300"))
												{
													return ("B22.5 (M300)", 13.0);
												}
												if (text.Contains("M250") || text.Contains("M-250"))
												{
													return ("B20 (M250)", 11.5);
												}
												if (text.Contains("M200") || text.Contains("M-200"))
												{
													return ("B15 (M200)", 8.5);
												}
												if (!nullable_1.HasValue || !(nullable_1.Value > 0.0))
												{
													return ("B25", 14.5);
												}
												double value = nullable_1.Value;
												if (value < 55.0)
												{
													if (value < 50.0)
													{
														if (value < 45.0)
														{
															if (value < 40.0)
															{
																if (value < 35.0)
																{
																	if (value < 30.0)
																	{
																		if (value < 25.0)
																		{
																			if (value < 20.0)
																			{
																				if (value < 15.0)
																				{
																					return ("B15", 8.5);
																				}
																				return ("B20", 11.5);
																			}
																			return ("B25", 14.5);
																		}
																		return ("B30", 17.0);
																	}
																	return ("B35", 19.5);
																}
																return ("B40", 22.0);
															}
															return ("B45", 25.0);
														}
														return ("B50", 27.5);
													}
													return ("B55", 30.0);
												}
												return ("B60", 33.0);
											}
											return ("B15", 8.5);
										}
										return ("B20", 11.5);
									}
									return ("B25", 14.5);
								}
								return ("B30", 17.0);
							}
							return ("B35", 19.5);
						}
						return ("B40", 22.0);
					}
					return ("B45", 25.0);
				}
				return ("B50", 27.5);
			}
			return ("B55", 30.0);
		}
		return ("B60", 33.0);
	}

	public void VAhNNmBS9GN(string string_6)
	{
		if (!(string_6 == "TCVN 5574 (Rb)"))
		{
			if (string_6 == "fcd trực tiếp")
			{
				UDRNNPfRsd6 = (string.IsNullOrWhiteSpace(Material) ? "Be tong thiet ke" : Material);
				double num = ((SourceFc.HasValue && SourceFc.Value > 0.0) ? Math.Round(SourceFc.Value * 0.85 / 1.5, 3) : 14.5);
				if (!(ljXNNbdZ7yh > 0.0))
				{
					ljXNNbdZ7yh = num;
				}
				if (string.IsNullOrWhiteSpace(A07NNZ91V3G))
				{
					A07NNZ91V3G = "Chi dinh fcd truc tiep";
				}
			}
		}
		else
		{
			(string, double) tuple = rbUNNxKTJkV(Material, SourceFc);
			string item = tuple.Item1;
			double item2 = tuple.Item2;
			UDRNNPfRsd6 = item;
			ljXNNbdZ7yh = item2;
			A07NNZ91V3G = "TCVN 5574:2018 Bang 6";
		}
	}

	internal static bool tutKNy6KmJCRyaXcxnxV()
	{
		return L1HgoP6KxG8W3CGekTtd == null;
	}
}
