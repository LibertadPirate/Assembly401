using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000F26 RID: 3878
public class GClass1676
{
	// Token: 0x060078AE RID: 30894 RVA: 0x004623FC File Offset: 0x004605FC
	public static GClass1676 Create()
	{
		GClass1676 gclass = new GClass1676
		{
			String_0 = Environment.CommandLine,
			String_1 = Environment.GetCommandLineArgs(),
			Dictionary_0 = new Dictionary<string, string>()
		};
		foreach (string text in gclass.String_1)
		{
			if (text.StartsWith("-") && text.Contains("="))
			{
				int num = text.IndexOf('=');
				string text2 = text.Substring(1, num - 1);
				string text3 = text.Substring(num + 1);
				gclass.Dictionary_0.Add(text2, text3);
				Debug.Log("key:" + text2 + " value:" + text3);
			}
			else
			{
				Debug.Log("Skipped command line argument:" + text);
			}
		}
		return gclass;
	}

	// Token: 0x17001114 RID: 4372
	// (get) Token: 0x060078AF RID: 30895 RVA: 0x001C8FCE File Offset: 0x001C71CE
	// (set) Token: 0x060078B0 RID: 30896 RVA: 0x001C8FD6 File Offset: 0x001C71D6
	public string String_0 { get; set; }

	// Token: 0x17001115 RID: 4373
	// (get) Token: 0x060078B1 RID: 30897 RVA: 0x001C8FDF File Offset: 0x001C71DF
	// (set) Token: 0x060078B2 RID: 30898 RVA: 0x001C8FE7 File Offset: 0x001C71E7
	public string[] String_1 { get; set; }

	// Token: 0x17001116 RID: 4374
	// (get) Token: 0x060078B3 RID: 30899 RVA: 0x001C8FF0 File Offset: 0x001C71F0
	public IReadOnlyDictionary<string, string> ParsedArgs
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x060078B4 RID: 30900 RVA: 0x001C8FF8 File Offset: 0x001C71F8
	public string GetString(string argumentName)
	{
		return this.method_11<string>(argumentName, new GClass1676.Delegate6<string>(GClass1676.Class1090.class1090_0.method_0));
	}

	// Token: 0x060078B5 RID: 30901 RVA: 0x001C9020 File Offset: 0x001C7220
	public string GetString(string argumentName, string defaultValue)
	{
		return this.method_10<string>(argumentName, new GClass1676.Delegate6<string>(GClass1676.Class1090.class1090_0.method_1), defaultValue);
	}

	// Token: 0x060078B6 RID: 30902 RVA: 0x004624C4 File Offset: 0x004606C4
	public int method_0(string argumentName)
	{
		return this.method_9<int>(argumentName, new GClass1676.Delegate6<int>(int.Parse), null);
	}

	// Token: 0x060078B7 RID: 30903 RVA: 0x001C9049 File Offset: 0x001C7249
	public int method_1(string argumentName, int defaultValue)
	{
		return this.method_9<int>(argumentName, new GClass1676.Delegate6<int>(int.Parse), new int?(defaultValue));
	}

	// Token: 0x060078B8 RID: 30904 RVA: 0x004624F0 File Offset: 0x004606F0
	public ushort method_2(string argumentName)
	{
		return this.method_9<ushort>(argumentName, new GClass1676.Delegate6<ushort>(ushort.Parse), null);
	}

	// Token: 0x060078B9 RID: 30905 RVA: 0x001C9064 File Offset: 0x001C7264
	public ushort method_3(string argumentName, ushort defaultValue)
	{
		return this.method_9<ushort>(argumentName, new GClass1676.Delegate6<ushort>(ushort.Parse), new ushort?(defaultValue));
	}

	// Token: 0x060078BA RID: 30906 RVA: 0x0046251C File Offset: 0x0046071C
	public bool method_4(string argumentName)
	{
		return this.method_9<bool>(argumentName, new GClass1676.Delegate6<bool>(bool.Parse), null);
	}

	// Token: 0x060078BB RID: 30907 RVA: 0x001C907F File Offset: 0x001C727F
	public bool method_5(string argumentName, bool defaultValue)
	{
		return this.method_9<bool>(argumentName, new GClass1676.Delegate6<bool>(bool.Parse), new bool?(defaultValue));
	}

	// Token: 0x060078BC RID: 30908 RVA: 0x00462548 File Offset: 0x00460748
	public T method_6<T>(string argumentName) where T : struct
	{
		if (!typeof(T).IsEnum)
		{
			throw new Exception("Not enum type passed to GetEnumCustomArgument function");
		}
		return this.method_9<T>(argumentName, new GClass1676.Delegate6<T>(GClass1676.Class1091<T>.class1091_0.method_0), null);
	}

	// Token: 0x060078BD RID: 30909 RVA: 0x004625A0 File Offset: 0x004607A0
	public T method_7<T>(string argumentName, T defaultValue) where T : struct
	{
		if (!typeof(T).IsEnum)
		{
			throw new Exception("Not enum type passed to GetEnumCustomArgument function");
		}
		return this.method_9<T>(argumentName, new GClass1676.Delegate6<T>(GClass1676.Class1092<T>.class1092_0.method_0), new T?(defaultValue));
	}

	// Token: 0x060078BE RID: 30910 RVA: 0x001C909A File Offset: 0x001C729A
	public bool method_8(string argumentName, out string value)
	{
		if (this.Dictionary_0.ContainsKey(argumentName))
		{
			value = this.Dictionary_0[argumentName];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x060078BF RID: 30911 RVA: 0x004625F8 File Offset: 0x004607F8
	public T method_9<T>(string argumentName, GClass1676.Delegate6<T> convertDelegate, T? defaultValue = null) where T : struct
	{
		string stringValue;
		if (this.method_8(argumentName, out stringValue))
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
				this.String_0,
				"]."
			}));
		}
		return defaultValue.Value;
	}

	// Token: 0x060078C0 RID: 30912 RVA: 0x00462660 File Offset: 0x00460860
	public T method_10<T>(string argumentName, GClass1676.Delegate6<T> convertDelegate, T defaultValue) where T : class
	{
		string stringValue;
		if (this.method_8(argumentName, out stringValue))
		{
			return convertDelegate(stringValue);
		}
		return defaultValue;
	}

	// Token: 0x060078C1 RID: 30913 RVA: 0x00462684 File Offset: 0x00460884
	public T method_11<T>(string argumentName, GClass1676.Delegate6<T> convertDelegate) where T : class
	{
		string stringValue;
		if (!this.method_8(argumentName, out stringValue))
		{
			throw new Exception(string.Concat(new string[]
			{
				"CommandLineReader - Can't retrieve any custom argument named [",
				argumentName,
				"] in the command line [",
				this.String_0,
				"]."
			}));
		}
		return convertDelegate(stringValue);
	}

	// Token: 0x0400660E RID: 26126
	[CompilerGenerated]
	[NonSerialized]
	public string String_0_1;

	// Token: 0x0400660F RID: 26127
	[CompilerGenerated]
	[NonSerialized]
	public string[] String_1_1;

	// Token: 0x04006610 RID: 26128
	[NonSerialized]
	public Dictionary<string, string> Dictionary_0;

	// Token: 0x02002886 RID: 10374
	// (Invoke) Token: 0x0601207F RID: 73855
	public delegate T Delegate6<out T>(string stringValue);

	// Token: 0x02002887 RID: 10375
	[CompilerGenerated]
	[Serializable]
	public class Class1090
	{
		// Token: 0x06012084 RID: 73860 RVA: 0x0023BFD1 File Offset: 0x0023A1D1
		public string method_0(string stringValue)
		{
			return stringValue;
		}

		// Token: 0x06012085 RID: 73861 RVA: 0x0023BFD4 File Offset: 0x0023A1D4
		public string method_1(string stringValue)
		{
			return stringValue;
		}

		// Token: 0x0400E8E4 RID: 59620
		public static readonly GClass1676.Class1090 class1090_0 = new GClass1676.Class1090();

		// Token: 0x0400E8E5 RID: 59621
		public static GClass1676.Delegate6<string> delegate6_0;

		// Token: 0x0400E8E6 RID: 59622
		public static GClass1676.Delegate6<string> delegate6_1;
	}

	// Token: 0x02002888 RID: 10376
	[CompilerGenerated]
	[Serializable]
	public class Class1091<TEnum> where TEnum : struct
	{
		// Token: 0x06012088 RID: 73864 RVA: 0x0023BFEB File Offset: 0x0023A1EB
		public TEnum method_0(string value)
		{
			return (TEnum)((object)Enum.Parse(typeof(TEnum), value, true));
		}

		// Token: 0x0400E8E7 RID: 59623
		public static readonly GClass1676.Class1091<TEnum> class1091_0 = new GClass1676.Class1091<TEnum>();

		// Token: 0x0400E8E8 RID: 59624
		public static GClass1676.Delegate6<TEnum> delegate6_0;
	}

	// Token: 0x02002889 RID: 10377
	[CompilerGenerated]
	[Serializable]
	public class Class1092<TEnum> where TEnum : struct
	{
		// Token: 0x0601208B RID: 73867 RVA: 0x0023C017 File Offset: 0x0023A217
		public TEnum method_0(string value)
		{
			return (TEnum)((object)Enum.Parse(typeof(TEnum), value, true));
		}

		// Token: 0x0400E8E9 RID: 59625
		public static readonly GClass1676.Class1092<TEnum> class1092_0 = new GClass1676.Class1092<TEnum>();

		// Token: 0x0400E8EA RID: 59626
		public static GClass1676.Delegate6<TEnum> delegate6_0;
	}
}
