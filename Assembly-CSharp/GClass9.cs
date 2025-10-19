using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020000D4 RID: 212
public class GClass9
{
	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06000580 RID: 1408 RVA: 0x0017919D File Offset: 0x0017739D
	public static Dictionary<string, string> CustomArguments { get; } = GClass9.smethod_4();

	// Token: 0x06000581 RID: 1409 RVA: 0x001791A4 File Offset: 0x001773A4
	public static string[] GetCommandLineArgs()
	{
		return Environment.GetCommandLineArgs();
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x0027DE0C File Offset: 0x0027C00C
	public static string GetCommandLine()
	{
		string[] commandLineArgs = GClass9.GetCommandLineArgs();
		if (commandLineArgs.Length != 0)
		{
			return string.Join(" ", commandLineArgs);
		}
		Debug.LogError("CommandLineReader.cs - GetCommandLine() - Can't find any command line arguments!");
		return "";
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x001791AB File Offset: 0x001773AB
	public static string GetString(string argumentName)
	{
		return GClass9.smethod_3<string>(argumentName, new GClass9.Delegate0<string>(GClass9.Class93.class93_0.method_0));
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x001791D2 File Offset: 0x001773D2
	public static string GetString(string argumentName, string defaultValue)
	{
		return GClass9.smethod_2<string>(argumentName, new GClass9.Delegate0<string>(GClass9.Class93.class93_0.method_1), defaultValue);
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x0027DE40 File Offset: 0x0027C040
	public static int GetInt(string argumentName)
	{
		return GClass9.smethod_1<int>(argumentName, new GClass9.Delegate0<int>(int.Parse), null);
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x001791FA File Offset: 0x001773FA
	public static int GetInt(string argumentName, int defaultValue)
	{
		return GClass9.smethod_1<int>(argumentName, new GClass9.Delegate0<int>(int.Parse), new int?(defaultValue));
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x0027DE68 File Offset: 0x0027C068
	public static bool GetBool(string argumentName)
	{
		return GClass9.smethod_1<bool>(argumentName, new GClass9.Delegate0<bool>(bool.Parse), null);
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x00179214 File Offset: 0x00177414
	public static bool GetBool(string argumentName, bool defaultValue)
	{
		return GClass9.smethod_1<bool>(argumentName, new GClass9.Delegate0<bool>(bool.Parse), new bool?(defaultValue));
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x0027DE90 File Offset: 0x0027C090
	public static TEnum GetEnum<TEnum>(string argumentName) where TEnum : struct
	{
		if (!typeof(TEnum).IsEnum)
		{
			throw new Exception("Not enum type passed to GetEnumCustomArgument function");
		}
		return GClass9.smethod_1<TEnum>(argumentName, new GClass9.Delegate0<TEnum>(GClass9.Class94<TEnum>.class94_0.method_0), null);
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x0027DEE8 File Offset: 0x0027C0E8
	public static TEnum GetEnum<TEnum>(string argumentName, TEnum defaultValue) where TEnum : struct
	{
		if (!typeof(TEnum).IsEnum)
		{
			throw new Exception("Not enum type passed to GetEnumCustomArgument function");
		}
		return GClass9.smethod_1<TEnum>(argumentName, new GClass9.Delegate0<TEnum>(GClass9.Class95<TEnum>.class95_0.method_0), new TEnum?(defaultValue));
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x0017922E File Offset: 0x0017742E
	public static bool smethod_0(string argumentName, out string value)
	{
		return GClass9.CustomArguments.TryGetValue(argumentName, out value);
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x0027DF3C File Offset: 0x0027C13C
	public static T smethod_1<T>(string argumentName, GClass9.Delegate0<T> convertDelegate, T? defaultValue = null) where T : struct
	{
		string stringValue;
		if (GClass9.smethod_0(argumentName, out stringValue))
		{
			return convertDelegate(stringValue);
		}
		if (defaultValue == null)
		{
			throw new Exception(string.Concat(new string[]
			{
				"CommandLineReader - Can't retrieve any custom argument named [",
				argumentName,
				"] in the command line [",
				GClass9.GetCommandLine(),
				"]."
			}));
		}
		return defaultValue.Value;
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x0027DFA0 File Offset: 0x0027C1A0
	public static T smethod_2<T>(string argumentName, GClass9.Delegate0<T> convertDelegate, T defaultValue) where T : class
	{
		string stringValue;
		if (GClass9.smethod_0(argumentName, out stringValue))
		{
			return convertDelegate(stringValue);
		}
		return defaultValue;
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x0027DFC0 File Offset: 0x0027C1C0
	public static T smethod_3<T>(string argumentName, GClass9.Delegate0<T> convertDelegate) where T : class
	{
		string stringValue;
		if (!GClass9.smethod_0(argumentName, out stringValue))
		{
			throw new Exception(string.Concat(new string[]
			{
				"CommandLineReader - Can't retrieve any custom argument named [",
				argumentName,
				"] in the command line [",
				GClass9.GetCommandLine(),
				"]."
			}));
		}
		return convertDelegate(stringValue);
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x0027E014 File Offset: 0x0027C214
	public static Dictionary<string, string> smethod_4()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] commandLineArgs = GClass9.GetCommandLineArgs();
		if (!commandLineArgs.Any(new Func<string, bool>(GClass9.Class93.class93_0.method_2)))
		{
			return dictionary;
		}
		string text;
		Dictionary<string, string> result;
		try
		{
			text = commandLineArgs.Single(new Func<string, bool>(GClass9.Class93.class93_0.method_3));
			goto IL_7A;
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("CommandLineReader.cs - GetCustomArguments() - Can't retrieve any custom arguments in the command line [{0}]. Exception: {1}", commandLineArgs, arg));
			result = dictionary;
		}
		return result;
		IL_7A:
		string[] array = text.Replace("-CustomArgs:", string.Empty).Split(GClass9.Char_0, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text2 in array)
		{
			Debug.LogFormat("custom arg string '{0}'", new object[]
			{
				text2
			});
		}
		foreach (string text3 in array)
		{
			string[] array3 = text3.Split('=', StringSplitOptions.None);
			if (array3.Length == 2)
			{
				dictionary.Add(array3[0], array3[1]);
			}
			else
			{
				Debug.LogWarning("CommandLineReader.cs - GetCustomArguments() - The custom argument [" + text3 + "] seem to be malformed.");
			}
		}
		return dictionary;
	}

	// Token: 0x04000587 RID: 1415
	[NonSerialized]
	public const string String_0 = "-CustomArgs:";

	// Token: 0x04000588 RID: 1416
	[NonSerialized]
	public static char[] Char_0 = new char[]
	{
		';'
	};

	// Token: 0x04000589 RID: 1417
	[CompilerGenerated]
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_0;

	// Token: 0x020021FF RID: 8703
	// (Invoke) Token: 0x06010CF9 RID: 68857
	public delegate T Delegate0<T>(string stringValue);

	// Token: 0x02002200 RID: 8704
	[CompilerGenerated]
	[Serializable]
	public class Class93
	{
		// Token: 0x06010CFE RID: 68862 RVA: 0x0022EB4E File Offset: 0x0022CD4E
		public string method_0(string stringValue)
		{
			return stringValue;
		}

		// Token: 0x06010CFF RID: 68863 RVA: 0x0022EB51 File Offset: 0x0022CD51
		public string method_1(string stringValue)
		{
			return stringValue;
		}

		// Token: 0x06010D00 RID: 68864 RVA: 0x0022EB54 File Offset: 0x0022CD54
		public bool method_2(string str)
		{
			return str.Contains("-CustomArgs:");
		}

		// Token: 0x06010D01 RID: 68865 RVA: 0x0022EB61 File Offset: 0x0022CD61
		public bool method_3(string row)
		{
			return row.Contains("-CustomArgs:");
		}

		// Token: 0x0400CF9A RID: 53146
		public static readonly GClass9.Class93 class93_0 = new GClass9.Class93();

		// Token: 0x0400CF9B RID: 53147
		public static GClass9.Delegate0<string> delegate0_0;

		// Token: 0x0400CF9C RID: 53148
		public static GClass9.Delegate0<string> delegate0_1;

		// Token: 0x0400CF9D RID: 53149
		public static Func<string, bool> func_0;

		// Token: 0x0400CF9E RID: 53150
		public static Func<string, bool> func_1;
	}

	// Token: 0x02002201 RID: 8705
	[CompilerGenerated]
	[Serializable]
	public class Class94<TEnum> where TEnum : struct
	{
		// Token: 0x06010D04 RID: 68868 RVA: 0x0022EB82 File Offset: 0x0022CD82
		public TEnum method_0(string value)
		{
			return (TEnum)((object)Enum.Parse(typeof(TEnum), value, true));
		}

		// Token: 0x0400CF9F RID: 53151
		public static readonly GClass9.Class94<TEnum> class94_0 = new GClass9.Class94<TEnum>();

		// Token: 0x0400CFA0 RID: 53152
		public static GClass9.Delegate0<TEnum> delegate0_0;
	}

	// Token: 0x02002202 RID: 8706
	[CompilerGenerated]
	[Serializable]
	public class Class95<TEnum> where TEnum : struct
	{
		// Token: 0x06010D07 RID: 68871 RVA: 0x0022EBAE File Offset: 0x0022CDAE
		public TEnum method_0(string value)
		{
			return (TEnum)((object)Enum.Parse(typeof(TEnum), value, true));
		}

		// Token: 0x0400CFA1 RID: 53153
		public static readonly GClass9.Class95<TEnum> class95_0 = new GClass9.Class95<TEnum>();

		// Token: 0x0400CFA2 RID: 53154
		public static GClass9.Delegate0<TEnum> delegate0_0;
	}
}
