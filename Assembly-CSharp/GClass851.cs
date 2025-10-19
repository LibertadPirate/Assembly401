using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020006B1 RID: 1713
public abstract class GClass851
{
	// Token: 0x060038A1 RID: 14497 RVA: 0x0019C7E5 File Offset: 0x0019A9E5
	public static T Log_DEBUG<T>(this T obj, Func<T, object> log, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, log(obj));
		return obj;
	}

	// Token: 0x060038A2 RID: 14498 RVA: 0x0019C7FA File Offset: 0x0019A9FA
	public static T Log_DEBUG<T>(this T obj, string format, Func<T, object> log, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, string.Format(format, log(obj)));
		return obj;
	}

	// Token: 0x060038A3 RID: 14499 RVA: 0x0019C815 File Offset: 0x0019AA15
	public static T Log_DEBUG<T>(this T obj, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, obj);
		return obj;
	}

	// Token: 0x060038A4 RID: 14500 RVA: 0x0019C829 File Offset: 0x0019AA29
	public static T Log_DEBUG<T>(this T obj, string format, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, string.Format(format, obj));
		return obj;
	}

	// Token: 0x060038A5 RID: 14501 RVA: 0x0019C843 File Offset: 0x0019AA43
	public static IEnumerable<T> LogList<T>(this IEnumerable<T> list, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, list.EnumerableToString("\n"));
		return list;
	}

	// Token: 0x060038A6 RID: 14502 RVA: 0x0019C85C File Offset: 0x0019AA5C
	public static IEnumerable<T> LogList<T>(this IEnumerable<T> list, string format, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, string.Format(format, list.EnumerableToString("\n")));
		return list;
	}

	// Token: 0x060038A7 RID: 14503 RVA: 0x0019C87B File Offset: 0x0019AA7B
	public static IEnumerable<T> LogList<T>(this IEnumerable<T> list, string format, Func<T, object> log, LogType logType = LogType.Log)
	{
		Debug.unityLogger.Log(logType, string.Format(format, list.EnumerableToString("\n", log)));
		return list;
	}

	// Token: 0x060038A8 RID: 14504 RVA: 0x0019C89B File Offset: 0x0019AA9B
	public static string EnumerableToString<T>(this IEnumerable<T> list, string separator)
	{
		if (list == null)
		{
			return "NULL";
		}
		return string.Join(separator, list.Select(new Func<T, string>(GClass851.Class464<T>.class464_0.method_0)).ToArray<string>());
	}

	// Token: 0x060038A9 RID: 14505 RVA: 0x0034E840 File Offset: 0x0034CA40
	public static string EnumerableToString<T>(this IEnumerable<T> list, string separator, Func<T, object> log)
	{
		GClass851.Class465<T> @class = new GClass851.Class465<T>();
		@class.log = log;
		if (list == null)
		{
			return "NULL";
		}
		return string.Join(separator, list.Select(new Func<T, string>(@class.method_0)).ToArray<string>());
	}

	// Token: 0x060038AA RID: 14506 RVA: 0x0034E880 File Offset: 0x0034CA80
	public static string EnumerableToString<T>(this IEnumerable<T> list, string separator, string elementFormat)
	{
		GClass851.Class466<T> @class = new GClass851.Class466<T>();
		@class.elementFormat = elementFormat;
		return list.EnumerableToString(separator, new Func<T, object>(@class.method_0));
	}

	// Token: 0x060038AB RID: 14507 RVA: 0x0019C8D6 File Offset: 0x0019AAD6
	public static string GetAllParams<T>(this IEnumerable<T> enumerable, string separator = ", ")
	{
		return string.Join(separator, enumerable.Select(new Func<T, string>(GClass851.Class463<T>.class463_0.method_0)).ToArray<string>());
	}

	// Token: 0x02002414 RID: 9236
	[CompilerGenerated]
	[Serializable]
	public class Class463<T>
	{
		// Token: 0x06011328 RID: 70440 RVA: 0x00232DC5 File Offset: 0x00230FC5
		public string method_0(T x)
		{
			return x.ToString();
		}

		// Token: 0x0400D668 RID: 54888
		public static readonly GClass851.Class463<T> class463_0 = new GClass851.Class463<T>();

		// Token: 0x0400D669 RID: 54889
		public static Func<T, string> func_0;
	}

	// Token: 0x02002415 RID: 9237
	[CompilerGenerated]
	[Serializable]
	public class Class464<T>
	{
		// Token: 0x0601132B RID: 70443 RVA: 0x00232DE8 File Offset: 0x00230FE8
		public string method_0(T x)
		{
			return x.ToString();
		}

		// Token: 0x0400D66A RID: 54890
		public static readonly GClass851.Class464<T> class464_0 = new GClass851.Class464<T>();

		// Token: 0x0400D66B RID: 54891
		public static Func<T, string> func_0;
	}

	// Token: 0x02002416 RID: 9238
	[CompilerGenerated]
	public class Class465<T>
	{
		// Token: 0x0601132D RID: 70445 RVA: 0x00232DFF File Offset: 0x00230FFF
		public string method_0(T x)
		{
			return this.log(x).ToString();
		}

		// Token: 0x0400D66C RID: 54892
		public Func<T, object> log;
	}

	// Token: 0x02002417 RID: 9239
	[CompilerGenerated]
	public class Class466<T>
	{
		// Token: 0x0601132F RID: 70447 RVA: 0x00232E1A File Offset: 0x0023101A
		public object method_0(T arg)
		{
			return string.Format(this.elementFormat, arg);
		}

		// Token: 0x0400D66D RID: 54893
		public string elementFormat;
	}
}
