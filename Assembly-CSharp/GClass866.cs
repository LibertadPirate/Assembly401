using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020006C7 RID: 1735
public abstract class GClass866<T> where T : struct, Enum
{
	// Token: 0x0600399A RID: 14746 RVA: 0x00350C0C File Offset: 0x0034EE0C
	static GClass866()
	{
		long num = 0L;
		foreach (!0 ! in GClass866<T>.Values)
		{
			long num2 = Convert.ToInt64(!);
			if (num2 < GClass866<T>.Long_0)
			{
				GClass866<T>.Long_0 = num2;
			}
			if (num2 > num)
			{
				num = num2;
			}
		}
		num -= GClass866<T>.Long_0;
		for (int i = 0; i < 8; i++)
		{
			GClass866<T>.ByteLength++;
			num >>= 8;
			if (num == 0L)
			{
				break;
			}
		}
		switch (GClass866<T>.TypeCode)
		{
		case TypeCode.Byte:
			GClass866<T>.Func_0 = GClass866<T>.smethod_5<byte>();
			return;
		case TypeCode.Int16:
			GClass866<T>.Func_1 = GClass866<T>.smethod_5<short>();
			return;
		case TypeCode.Int32:
			GClass866<T>.Func_2 = GClass866<T>.smethod_5<int>();
			return;
		case TypeCode.Int64:
			GClass866<T>.Func_3 = GClass866<T>.smethod_5<long>();
			return;
		}
		throw GClass866<T>.smethod_4();
	}

	// Token: 0x0600399B RID: 14747 RVA: 0x0019D868 File Offset: 0x0019BA68
	public unsafe static long ToSerializationValue(T enumValue)
	{
		return *Unsafe.As<T, long>(ref enumValue) - GClass866<T>.Long_0;
	}

	// Token: 0x0600399C RID: 14748 RVA: 0x0019D878 File Offset: 0x0019BA78
	public unsafe static T FromSerializationValue(long encryptedValue)
	{
		encryptedValue += GClass866<T>.Long_0;
		return *Unsafe.As<long, T>(ref encryptedValue);
	}

	// Token: 0x1700094E RID: 2382
	// (get) Token: 0x0600399D RID: 14749 RVA: 0x0019D891 File Offset: 0x0019BA91
	public static string[] String_0
	{
		get
		{
			string[] result;
			if ((result = GClass866<T>.String_1) == null)
			{
				result = (GClass866<T>.String_1 = GClass866<T>.Names.Select(new Func<string, string>(GClass866<T>.Class490.class490_0.method_0)).ToArray<string>());
			}
			return result;
		}
	}

	// Token: 0x1700094F RID: 2383
	// (get) Token: 0x0600399E RID: 14750 RVA: 0x0019D8D0 File Offset: 0x0019BAD0
	public static IReadOnlyDictionary<string, T> IReadOnlyDictionary_0
	{
		get
		{
			if (GClass866<T>.Dictionary_0 == null)
			{
				GClass866<T>.smethod_1();
			}
			return GClass866<T>.Dictionary_0;
		}
	}

	// Token: 0x17000950 RID: 2384
	// (get) Token: 0x0600399F RID: 14751 RVA: 0x0019D8E3 File Offset: 0x0019BAE3
	public static IReadOnlyDictionary<T, string> IReadOnlyDictionary_1
	{
		get
		{
			if (GClass866<T>.Dictionary_1 == null)
			{
				GClass866<T>.smethod_2();
			}
			return GClass866<T>.Dictionary_1;
		}
	}

	// Token: 0x060039A0 RID: 14752 RVA: 0x00350D84 File Offset: 0x0034EF84
	public static int IndexOf(T value)
	{
		for (int i = 0; i < GClass866<T>.Count; i++)
		{
			if (GClass866<T>.EqualityComparer.Equals(value, GClass866<T>.Values[i]))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060039A1 RID: 14753 RVA: 0x00350DBC File Offset: 0x0034EFBC
	public static byte GetByteFromValue(T value)
	{
		switch (GClass866<T>.TypeCode)
		{
		case TypeCode.Byte:
			return GClass866<T>.Func_0(value);
		case TypeCode.Int16:
			return (byte)GClass866<T>.Func_1(value);
		case TypeCode.Int32:
			return (byte)GClass866<T>.Func_2(value);
		case TypeCode.Int64:
			return (byte)GClass866<T>.Func_3(value);
		}
		throw GClass866<T>.smethod_4();
	}

	// Token: 0x060039A2 RID: 14754 RVA: 0x00350E2C File Offset: 0x0034F02C
	public static short GetShortFromValue(T value)
	{
		switch (GClass866<T>.TypeCode)
		{
		case TypeCode.Byte:
			return (short)GClass866<T>.Func_0(value);
		case TypeCode.Int16:
			return GClass866<T>.Func_1(value);
		case TypeCode.Int32:
			return (short)GClass866<T>.Func_2(value);
		case TypeCode.Int64:
			return (short)GClass866<T>.Func_3(value);
		}
		throw GClass866<T>.smethod_4();
	}

	// Token: 0x060039A3 RID: 14755 RVA: 0x00350E98 File Offset: 0x0034F098
	public static int GetIntFromValue(T value)
	{
		switch (GClass866<T>.TypeCode)
		{
		case TypeCode.Byte:
			return (int)GClass866<T>.Func_0(value);
		case TypeCode.Int16:
			return (int)GClass866<T>.Func_1(value);
		case TypeCode.Int32:
			return GClass866<T>.Func_2(value);
		case TypeCode.Int64:
			return (int)GClass866<T>.Func_3(value);
		}
		throw GClass866<T>.smethod_4();
	}

	// Token: 0x060039A4 RID: 14756 RVA: 0x00350F04 File Offset: 0x0034F104
	public static long GetLongFromValue(T value)
	{
		switch (GClass866<T>.TypeCode)
		{
		case TypeCode.Byte:
			return (long)((ulong)GClass866<T>.Func_0(value));
		case TypeCode.Int16:
			return (long)GClass866<T>.Func_1(value);
		case TypeCode.Int32:
			return (long)GClass866<T>.Func_2(value);
		case TypeCode.Int64:
			return GClass866<T>.Func_3(value);
		}
		throw GClass866<T>.smethod_4();
	}

	// Token: 0x060039A5 RID: 14757 RVA: 0x0019D8F6 File Offset: 0x0019BAF6
	public static T GetValue(int integer)
	{
		return (T)((object)integer);
	}

	// Token: 0x060039A6 RID: 14758 RVA: 0x0019D903 File Offset: 0x0019BB03
	public static Dictionary<T, TValue> GetDictWith<TValue>()
	{
		return new Dictionary<T, TValue>(GClass866<T>.Count, GClass866<T>.EqualityComparer);
	}

	// Token: 0x060039A7 RID: 14759 RVA: 0x00350F74 File Offset: 0x0034F174
	public static bool TryDeserializeValue(string name, out T value)
	{
		if (GClass866<T>.IReadOnlyDictionary_0.TryGetValue(name, out value))
		{
			return true;
		}
		for (int i = 0; i < GClass866<T>.Count; i++)
		{
			if (GClass866<T>.Names[i] == name)
			{
				value = GClass866<T>.Values[i];
				return true;
			}
		}
		Debug.LogError(string.Concat(new string[]
		{
			"Enum \"",
			typeof(T).Name,
			"\" does not contain any value named \"",
			name,
			"\"."
		}));
		value = default(T);
		return false;
	}

	// Token: 0x060039A8 RID: 14760 RVA: 0x00351010 File Offset: 0x0034F210
	public static string GetName(T value)
	{
		int num = GClass866<T>.IndexOf(value);
		if (num >= 0)
		{
			return GClass866<T>.Names[num];
		}
		return value.ToString();
	}

	// Token: 0x060039A9 RID: 14761 RVA: 0x00351044 File Offset: 0x0034F244
	public static string GetLocalizationKey(T value)
	{
		GClass866<T>.smethod_3();
		int num = GClass866<T>.IndexOf(value);
		if (num >= 0)
		{
			return GClass866<T>.String_0_1[num];
		}
		string text = value.ToString();
		Debug.LogError("Attempt to localize undefined " + GClass866<T>.Type.Name + " " + text);
		return text;
	}

	// Token: 0x060039AA RID: 14762 RVA: 0x00351098 File Offset: 0x0034F298
	public static IReadOnlyList<string> GetLocalizedNames()
	{
		GClass866<T>.smethod_3();
		string[] array = new string[GClass866<T>.Count];
		for (int i = 0; i < GClass866<T>.String_0_1.Length; i++)
		{
			array[i] = GClass866<T>.String_0_1[i].Localized(null);
		}
		return array;
	}

	// Token: 0x060039AB RID: 14763 RVA: 0x0019D914 File Offset: 0x0019BB14
	public static string SerializeValue(T value)
	{
		return GClass866<T>.IReadOnlyDictionary_1[value];
	}

	// Token: 0x060039AC RID: 14764 RVA: 0x003510D8 File Offset: 0x0034F2D8
	public static bool HasFlag(T value, T flag)
	{
		long longFromValue = GClass866<T>.GetLongFromValue(value);
		long longFromValue2 = GClass866<T>.GetLongFromValue(flag);
		return (longFromValue & longFromValue2) == longFromValue2;
	}

	// Token: 0x060039AD RID: 14765 RVA: 0x003510F8 File Offset: 0x0034F2F8
	public static void AddFlag(ref T currentFlags, T flagToAdd)
	{
		int intFromValue = GClass866<T>.GetIntFromValue(currentFlags);
		int intFromValue2 = GClass866<T>.GetIntFromValue(flagToAdd);
		currentFlags = GClass866<T>.GetValue(intFromValue | intFromValue2);
	}

	// Token: 0x060039AE RID: 14766 RVA: 0x00351128 File Offset: 0x0034F328
	public static void RemoveFlag(ref T currentFlags, T flagToRemove)
	{
		int intFromValue = GClass866<T>.GetIntFromValue(currentFlags);
		int intFromValue2 = GClass866<T>.GetIntFromValue(flagToRemove);
		currentFlags = GClass866<T>.GetValue(intFromValue & ~intFromValue2);
	}

	// Token: 0x060039AF RID: 14767 RVA: 0x00351158 File Offset: 0x0034F358
	public static bool IsDefined(T value)
	{
		foreach (T y in GClass866<T>.Values)
		{
			if (GClass866<T>.EqualityComparer.Equals(value, y))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060039B0 RID: 14768 RVA: 0x0019D921 File Offset: 0x0019BB21
	[CanBeNull]
	public static U smethod_0<U>([NotNull] string name)
	{
		return (U)((object)GClass866<T>.Type.GetMember(name).First<MemberInfo>().GetCustomAttributes(typeof(U), false).FirstOrDefault<object>());
	}

	// Token: 0x060039B1 RID: 14769 RVA: 0x003511B4 File Offset: 0x0034F3B4
	public static void smethod_1()
	{
		int i = 0;
		GClass866<T>.Dictionary_0 = new Dictionary<string, T>(GClass866<T>.Count);
		try
		{
			for (i = 0; i < GClass866<T>.Count; i++)
			{
				GClass866<T>.Dictionary_0.Add(GClass866<T>.String_0[i], GClass866<T>.Values[i]);
			}
		}
		catch
		{
			throw new Exception(string.Concat(new string[]
			{
				"Enum \"",
				typeof(T).Name,
				"\"(",
				GClass866<T>.String_0[i],
				") has equal serialization names."
			}));
		}
	}

	// Token: 0x060039B2 RID: 14770 RVA: 0x00351258 File Offset: 0x0034F458
	public static void smethod_2()
	{
		int i = 0;
		GClass866<T>.Dictionary_1 = GClass866<T>.GetDictWith<string>();
		try
		{
			for (i = 0; i < GClass866<T>.Count; i++)
			{
				GClass866<T>.Dictionary_1.Add(GClass866<T>.Values[i], GClass866<T>.String_0[i]);
			}
		}
		catch
		{
			throw new Exception(string.Concat(new string[]
			{
				"Enum \"",
				typeof(T).Name,
				"\"(",
				GClass866<T>.Names[i],
				") has values with equal hashes."
			}));
		}
	}

	// Token: 0x060039B3 RID: 14771 RVA: 0x0019D94D File Offset: 0x0019BB4D
	public static void smethod_3()
	{
		if (GClass866<T>.String_0_1 == null)
		{
			GClass866<T>.String_0_1 = GClass866<T>.Names.Select(new Func<string, string>(GClass866<T>.Class490.class490_0.method_1)).ToArray<string>();
		}
	}

	// Token: 0x060039B4 RID: 14772 RVA: 0x0019D989 File Offset: 0x0019BB89
	public static ArgumentException smethod_4()
	{
		return new ArgumentException("EnumHelper can work correct only with Byte/Int16/Int32-based enums, " + string.Format("{0} is based on {1}", GClass866<T>.Type.Name, GClass866<T>.TypeCode));
	}

	// Token: 0x060039B5 RID: 14773 RVA: 0x0019D9B8 File Offset: 0x0019BBB8
	public static bool TryGetValueByName(string name, out T value)
	{
		return GClass866<T>.IReadOnlyDictionary_0.TryGetValue(name, out value);
	}

	// Token: 0x060039B6 RID: 14774 RVA: 0x003512FC File Offset: 0x0034F4FC
	[CompilerGenerated]
	public static Func<T, U> smethod_5<U>()
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(T), null);
		return Expression.Lambda<Func<T, U>>(Expression.ConvertChecked(parameterExpression, typeof(U)), new ParameterExpression[]
		{
			parameterExpression
		}).Compile();
	}

	// Token: 0x04002E1A RID: 11802
	public static readonly Type Type = typeof(T);

	// Token: 0x04002E1B RID: 11803
	public static readonly ReadOnlyCollection<T> Values = Array.AsReadOnly<T>((T[])Enum.GetValues(typeof(T)));

	// Token: 0x04002E1C RID: 11804
	public static readonly ReadOnlyCollection<string> Names = Array.AsReadOnly<string>(Enum.GetNames(typeof(T)));

	// Token: 0x04002E1D RID: 11805
	public static readonly int Count = GClass866<T>.Values.Count;

	// Token: 0x04002E1E RID: 11806
	public static readonly TypeCode TypeCode = Convert.GetTypeCode(default(T));

	// Token: 0x04002E1F RID: 11807
	public static readonly IComparer<T> Comparer = new GClass866<T>.Class488();

	// Token: 0x04002E20 RID: 11808
	public static readonly IEqualityComparer<T> EqualityComparer = new GClass866<T>.Class489();

	// Token: 0x04002E21 RID: 11809
	[NonSerialized]
	public static string[] String_0_1;

	// Token: 0x04002E22 RID: 11810
	[NonSerialized]
	public static string[] String_1;

	// Token: 0x04002E23 RID: 11811
	[NonSerialized]
	public static Dictionary<string, T> Dictionary_0;

	// Token: 0x04002E24 RID: 11812
	[NonSerialized]
	public static Dictionary<T, string> Dictionary_1;

	// Token: 0x04002E25 RID: 11813
	[NonSerialized]
	public static Func<T, byte> Func_0;

	// Token: 0x04002E26 RID: 11814
	[NonSerialized]
	public static Func<T, short> Func_1;

	// Token: 0x04002E27 RID: 11815
	[NonSerialized]
	public static Func<T, int> Func_2;

	// Token: 0x04002E28 RID: 11816
	[NonSerialized]
	public static Func<T, long> Func_3;

	// Token: 0x04002E29 RID: 11817
	public static readonly int ByteLength;

	// Token: 0x04002E2A RID: 11818
	[NonSerialized]
	public static long Long_0;

	// Token: 0x02002432 RID: 9266
	public class Class488 : IComparer<T>
	{
		// Token: 0x06011380 RID: 70528 RVA: 0x006539F8 File Offset: 0x00651BF8
		public int Compare(T x, T y)
		{
			return GClass866<T>.GetLongFromValue(x).CompareTo(GClass866<T>.GetLongFromValue(y));
		}
	}

	// Token: 0x02002433 RID: 9267
	public class Class489 : IEqualityComparer<T>
	{
		// Token: 0x06011382 RID: 70530 RVA: 0x00233175 File Offset: 0x00231375
		public bool Equals(T x, T y)
		{
			return GClass866<T>.GetLongFromValue(x) == GClass866<T>.GetLongFromValue(y);
		}

		// Token: 0x06011383 RID: 70531 RVA: 0x00653A1C File Offset: 0x00651C1C
		public int GetHashCode(T obj)
		{
			return GClass866<T>.GetLongFromValue(obj).GetHashCode();
		}
	}

	// Token: 0x02002434 RID: 9268
	[CompilerGenerated]
	[Serializable]
	public class Class490
	{
		// Token: 0x06011387 RID: 70535 RVA: 0x002331A1 File Offset: 0x002313A1
		public string method_0(string originalName)
		{
			GAttribute24 gattribute = GClass866<T>.smethod_0<GAttribute24>(originalName);
			string result;
			if (gattribute != null)
			{
				if ((result = gattribute.Name) != null)
				{
					return result;
				}
			}
			result = originalName;
			return result;
		}

		// Token: 0x06011388 RID: 70536 RVA: 0x002331BA File Offset: 0x002313BA
		public string method_1(string name)
		{
			return GClass866<T>.Type.Name + "/" + name;
		}

		// Token: 0x0400D6C2 RID: 54978
		public static readonly GClass866<T>.Class490 class490_0 = new GClass866<T>.Class490();

		// Token: 0x0400D6C3 RID: 54979
		public static Func<string, string> func_0;

		// Token: 0x0400D6C4 RID: 54980
		public static Func<string, string> func_1;
	}
}
