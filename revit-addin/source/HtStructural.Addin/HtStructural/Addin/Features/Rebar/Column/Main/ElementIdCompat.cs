using System;
using System.Linq.Expressions;
using System.Reflection;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

internal static class ElementIdCompat
{
	private static readonly Func<long, ElementId> IlwnAolUVDe;

	private static object v6dXKgwVRU8qOTejoMnD;

	private static Func<long, ElementId> ODsnAqZkgD0()
	{
		try
		{
			ConstructorInfo wMR3VKwQ6xl = typeof(ElementId).GetConstructor(new Type[1] { typeof(long) });
			if (wMR3VKwQ6xl != null)
			{
				try
				{
					ParameterExpression parameterExpression = Expression.Parameter(typeof(long), "val");
					return Expression.Lambda<Func<long, ElementId>>(Expression.New(wMR3VKwQ6xl, parameterExpression), new ParameterExpression[1] { parameterExpression }).Compile();
				}
				catch
				{
					return (long val) => (ElementId)wMR3VKwQ6xl.Invoke(new object[1] { val });
				}
			}
			ConstructorInfo mla3VESZLo4 = typeof(ElementId).GetConstructor(new Type[1] { typeof(int) });
			if (mla3VESZLo4 != null)
			{
				try
				{
					ParameterExpression parameterExpression2 = Expression.Parameter(typeof(long), "val");
					UnaryExpression unaryExpression = Expression.Convert(parameterExpression2, typeof(int));
					return Expression.Lambda<Func<long, ElementId>>(Expression.New(mla3VESZLo4, unaryExpression), new ParameterExpression[1] { parameterExpression2 }).Compile();
				}
				catch
				{
					return (long val) => (ElementId)mla3VESZLo4.Invoke(new object[1] { checked((int)val) });
				}
			}
		}
		catch
		{
		}
		return (long val) => new ElementId(val);
	}

	public static int bqynAg4Pog4(this ElementId elementId_0)
	{
		if (!(elementId_0 == null))
		{
			return checked((int)elementId_0.Value);
		}
		return -1;
	}

	public static long HRlnAakAwKx(this ElementId elementId_0)
	{
		if (!(elementId_0 == null))
		{
			return elementId_0.Value;
		}
		return -1L;
	}

	public static ElementId pgWnAK5KghJ(long long_0)
	{
		return IlwnAolUVDe(long_0);
	}

	public static ElementId KSInAEUoaV8(int int_0)
	{
		return IlwnAolUVDe(int_0);
	}

	public static int XtDnA4tf2qx(this ScheduleFieldId scheduleFieldId_0)
	{
		if (!(scheduleFieldId_0 == null))
		{
			return scheduleFieldId_0.IntegerValue;
		}
		return -1;
	}

	static ElementIdCompat()
	{
		IlwnAolUVDe = ODsnAqZkgD0();
	}

	internal static bool e8hD0hwVJTcisvuomACE()
	{
		return v6dXKgwVRU8qOTejoMnD == null;
	}
}
