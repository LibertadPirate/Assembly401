using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000D0F RID: 3343
public abstract class GClass1365
{
	// Token: 0x060067D3 RID: 26579 RVA: 0x001BD561 File Offset: 0x001BB761
	public static int BitRequired(long min, long max)
	{
		if (min != max)
		{
			return (int)(GClass1365.Log2((uint)(max - min)) + 1U);
		}
		return 0;
	}

	// Token: 0x060067D4 RID: 26580 RVA: 0x001BD574 File Offset: 0x001BB774
	public static uint Log2(uint value)
	{
		uint num = value | value >> 1;
		uint num2 = num | num >> 2;
		uint num3 = num2 | num2 >> 4;
		uint num4 = num3 | num3 >> 8;
		return GClass1365.smethod_0((num4 | num4 >> 16) >> 1);
	}

	// Token: 0x060067D5 RID: 26581 RVA: 0x00427FC0 File Offset: 0x004261C0
	public static void CalculateDataForQuantizing(float min, float max, float res, out float delta, out int maxIntegerValue, out int bits)
	{
		delta = max - min;
		float f = delta / res;
		maxIntegerValue = Mathf.CeilToInt(f);
		bits = GClass1365.BitRequired(0L, (long)maxIntegerValue);
	}

	// Token: 0x060067D6 RID: 26582 RVA: 0x001BD593 File Offset: 0x001BB793
	public static float DequantizeUIntToFloat(uint integerValue, float min, int maxIntegerValue, float delta)
	{
		return integerValue / (float)maxIntegerValue * delta + min;
	}

	// Token: 0x060067D7 RID: 26583 RVA: 0x001BD59F File Offset: 0x001BB79F
	public static uint QuantizeFloatValue(float value, float min, float delta, int maxIntegerValue)
	{
		return (uint)Mathf.FloorToInt(Mathf.Clamp((value - min) / delta, 0f, 1f) * (float)maxIntegerValue + 0.5f);
	}

	// Token: 0x060067D8 RID: 26584 RVA: 0x00427FF8 File Offset: 0x004261F8
	public static uint smethod_0(uint x)
	{
		uint num = x - (x >> 1 & 1431655765U);
		uint num2 = (num >> 2 & 858993459U) + (num & 858993459U);
		uint num3 = (num2 >> 4) + num2 & 252645135U;
		uint num4 = num3 + (num3 >> 8);
		return num4 + (num4 >> 16) & 63U;
	}

	// Token: 0x02002778 RID: 10104
	public abstract class GClass1366<[Attribute1] T> where T : struct, ValueType, Enum
	{
		// Token: 0x06011C96 RID: 72854 RVA: 0x006732EC File Offset: 0x006714EC
		static GClass1366()
		{
			Type underlyingType = Enum.GetUnderlyingType(typeof(T));
			if (underlyingType == typeof(int))
			{
				GClass1365.GClass1366<T>.Func_0 = new Func<T, long>(GClass1365.Class913<T>.ToIntCaster);
				GClass1365.GClass1366<T>.Min = (long)GClass1365.Class913<T>.Min;
				GClass1365.GClass1366<T>.Max = (long)GClass1365.Class913<T>.Max;
				GClass1365.GClass1366<T>.Dictionary_0 = GClass1365.Class913<T>.IntToEnumTable.ToDictionary(new Func<KeyValuePair<int, T>, long>(GClass1365.GClass1366<T>.Class912.class912_0.method_0), new Func<KeyValuePair<int, T>, T>(GClass1365.GClass1366<T>.Class912.class912_0.method_1));
				return;
			}
			if (underlyingType == typeof(short))
			{
				GClass1365.GClass1366<T>.Func_0 = new Func<T, long>(GClass1365.Class917<T>.ToIntCaster);
				GClass1365.GClass1366<T>.Min = (long)GClass1365.Class917<T>.Min;
				GClass1365.GClass1366<T>.Max = (long)GClass1365.Class917<T>.Max;
				GClass1365.GClass1366<T>.Dictionary_0 = GClass1365.Class917<T>.IntToEnumTable.ToDictionary(new Func<KeyValuePair<short, T>, long>(GClass1365.GClass1366<T>.Class912.class912_0.method_2), new Func<KeyValuePair<short, T>, T>(GClass1365.GClass1366<T>.Class912.class912_0.method_3));
				return;
			}
			if (underlyingType == typeof(byte))
			{
				GClass1365.GClass1366<T>.Func_0 = new Func<T, long>(GClass1365.Class919<T>.ToIntCaster);
				GClass1365.GClass1366<T>.Min = (long)((ulong)GClass1365.Class919<T>.Min);
				GClass1365.GClass1366<T>.Max = (long)((ulong)GClass1365.Class919<T>.Max);
				GClass1365.GClass1366<T>.Dictionary_0 = GClass1365.Class919<T>.IntToEnumTable.ToDictionary(new Func<KeyValuePair<byte, T>, long>(GClass1365.GClass1366<T>.Class912.class912_0.method_4), new Func<KeyValuePair<byte, T>, T>(GClass1365.GClass1366<T>.Class912.class912_0.method_5));
				return;
			}
			if (!(underlyingType == typeof(long)))
			{
				throw new Exception(string.Format("type mismatch {0}", underlyingType));
			}
			GClass1365.GClass1366<T>.Func_0 = new Func<T, long>(GClass1365.GClass1366<T>.Class912.class912_0.method_6);
			GClass1365.GClass1366<T>.Min = GClass1365.Class915<T>.Min;
			GClass1365.GClass1366<T>.Max = GClass1365.Class915<T>.Max;
			GClass1365.GClass1366<T>.Dictionary_0 = GClass1365.Class915<T>.IntToEnumTable.ToDictionary(new Func<KeyValuePair<long, T>, long>(GClass1365.GClass1366<T>.Class912.class912_0.method_7), new Func<KeyValuePair<long, T>, T>(GClass1365.GClass1366<T>.Class912.class912_0.method_8));
		}

		// Token: 0x06011C97 RID: 72855 RVA: 0x00239223 File Offset: 0x00237423
		public static T ToEnum(long i)
		{
			return GClass1365.GClass1366<T>.Dictionary_0[i];
		}

		// Token: 0x06011C98 RID: 72856 RVA: 0x00239230 File Offset: 0x00237430
		public static long ToInt(T e)
		{
			return GClass1365.GClass1366<T>.Func_0(e);
		}

		// Token: 0x0400E4F3 RID: 58611
		public static readonly long Min;

		// Token: 0x0400E4F4 RID: 58612
		public static readonly long Max;

		// Token: 0x0400E4F5 RID: 58613
		[NonSerialized]
		public static Func<T, long> Func_0;

		// Token: 0x0400E4F6 RID: 58614
		[NonSerialized]
		public static Dictionary<long, T> Dictionary_0;

		// Token: 0x02003964 RID: 14692
		[CompilerGenerated]
		[Serializable]
		public class Class912
		{
			// Token: 0x06015A78 RID: 88696 RVA: 0x00263C5C File Offset: 0x00261E5C
			public long method_0(KeyValuePair<int, TEnum> x)
			{
				return (long)x.Key;
			}

			// Token: 0x06015A79 RID: 88697 RVA: 0x00263C66 File Offset: 0x00261E66
			public TEnum method_1(KeyValuePair<int, TEnum> x)
			{
				return x.Value;
			}

			// Token: 0x06015A7A RID: 88698 RVA: 0x00263C6F File Offset: 0x00261E6F
			public long method_2(KeyValuePair<short, TEnum> x)
			{
				return (long)x.Key;
			}

			// Token: 0x06015A7B RID: 88699 RVA: 0x00263C79 File Offset: 0x00261E79
			public TEnum method_3(KeyValuePair<short, TEnum> x)
			{
				return x.Value;
			}

			// Token: 0x06015A7C RID: 88700 RVA: 0x00263C82 File Offset: 0x00261E82
			public long method_4(KeyValuePair<byte, TEnum> x)
			{
				return (long)((ulong)x.Key);
			}

			// Token: 0x06015A7D RID: 88701 RVA: 0x00263C8C File Offset: 0x00261E8C
			public TEnum method_5(KeyValuePair<byte, TEnum> x)
			{
				return x.Value;
			}

			// Token: 0x06015A7E RID: 88702 RVA: 0x00263C95 File Offset: 0x00261E95
			public long method_6(TEnum @enum)
			{
				return (long)((int)GClass1365.Class915<TEnum>.ToIntCaster(@enum));
			}

			// Token: 0x06015A7F RID: 88703 RVA: 0x00263C9F File Offset: 0x00261E9F
			public long method_7(KeyValuePair<long, TEnum> x)
			{
				return x.Key;
			}

			// Token: 0x06015A80 RID: 88704 RVA: 0x00263CA8 File Offset: 0x00261EA8
			public TEnum method_8(KeyValuePair<long, TEnum> x)
			{
				return x.Value;
			}

			// Token: 0x04012751 RID: 75601
			public static readonly GClass1365.GClass1366<TEnum>.Class912 class912_0 = new GClass1365.GClass1366<TEnum>.Class912();
		}
	}

	// Token: 0x02002779 RID: 10105
	public abstract class Class913<[Attribute1] T> where T : struct, ValueType, Enum
	{
		// Token: 0x06011C99 RID: 72857 RVA: 0x006734C0 File Offset: 0x006716C0
		public unsafe static long ToIntCaster(T arg)
		{
			int* ptr = (int*)(&arg);
			return (long)(*ptr);
		}

		// Token: 0x17002E62 RID: 11874
		// (get) Token: 0x06011C9A RID: 72858 RVA: 0x0023923D File Offset: 0x0023743D
		public static int Min
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<int>().Min();
			}
		}

		// Token: 0x17002E63 RID: 11875
		// (get) Token: 0x06011C9B RID: 72859 RVA: 0x00239258 File Offset: 0x00237458
		public static int Max
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<int>().Max();
			}
		}

		// Token: 0x17002E64 RID: 11876
		// (get) Token: 0x06011C9C RID: 72860 RVA: 0x006734D4 File Offset: 0x006716D4
		public static Dictionary<int, T> IntToEnumTable
		{
			get
			{
				return ((T[])Enum.GetValues(typeof(T))).ToDictionary(new Func<T, int>(GClass1365.Class913<T>.Class914.class914_0.method_0), new Func<T, T>(GClass1365.Class913<T>.Class914.class914_0.method_1));
			}
		}

		// Token: 0x02003965 RID: 14693
		[CompilerGenerated]
		[Serializable]
		public class Class914
		{
			// Token: 0x06015A83 RID: 88707 RVA: 0x00263CC5 File Offset: 0x00261EC5
			public int method_0(TEnum x)
			{
				return (int)((object)x);
			}

			// Token: 0x06015A84 RID: 88708 RVA: 0x00263CD2 File Offset: 0x00261ED2
			public TEnum method_1(TEnum x)
			{
				return x;
			}

			// Token: 0x04012752 RID: 75602
			public static readonly GClass1365.Class913<TEnum>.Class914 class914_0 = new GClass1365.Class913<TEnum>.Class914();

			// Token: 0x04012753 RID: 75603
			public static Func<TEnum, int> func_0;

			// Token: 0x04012754 RID: 75604
			public static Func<TEnum, TEnum> func_1;
		}
	}

	// Token: 0x0200277A RID: 10106
	public abstract class Class915<[Attribute1] T> where T : struct, ValueType, Enum
	{
		// Token: 0x06011C9D RID: 72861 RVA: 0x00673538 File Offset: 0x00671738
		public unsafe static long ToIntCaster(T arg)
		{
			long* ptr = (long*)(&arg);
			return *ptr;
		}

		// Token: 0x17002E65 RID: 11877
		// (get) Token: 0x06011C9E RID: 72862 RVA: 0x00239273 File Offset: 0x00237473
		public static long Min
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<long>().Min();
			}
		}

		// Token: 0x17002E66 RID: 11878
		// (get) Token: 0x06011C9F RID: 72863 RVA: 0x0023928E File Offset: 0x0023748E
		public static long Max
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<long>().Max();
			}
		}

		// Token: 0x17002E67 RID: 11879
		// (get) Token: 0x06011CA0 RID: 72864 RVA: 0x0067354C File Offset: 0x0067174C
		public static Dictionary<long, T> IntToEnumTable
		{
			get
			{
				return ((T[])Enum.GetValues(typeof(T))).ToDictionary(new Func<T, long>(GClass1365.Class915<T>.Class916.class916_0.method_0), new Func<T, T>(GClass1365.Class915<T>.Class916.class916_0.method_1));
			}
		}

		// Token: 0x02003966 RID: 14694
		[CompilerGenerated]
		[Serializable]
		public class Class916
		{
			// Token: 0x06015A87 RID: 88711 RVA: 0x00263CE9 File Offset: 0x00261EE9
			public long method_0(TEnum x)
			{
				return (long)((object)x);
			}

			// Token: 0x06015A88 RID: 88712 RVA: 0x00263CF6 File Offset: 0x00261EF6
			public TEnum method_1(TEnum x)
			{
				return x;
			}

			// Token: 0x04012755 RID: 75605
			public static readonly GClass1365.Class915<TEnum>.Class916 class916_0 = new GClass1365.Class915<TEnum>.Class916();

			// Token: 0x04012756 RID: 75606
			public static Func<TEnum, long> func_0;

			// Token: 0x04012757 RID: 75607
			public static Func<TEnum, TEnum> func_1;
		}
	}

	// Token: 0x0200277B RID: 10107
	public abstract class Class917<[Attribute1] T> where T : struct, ValueType, Enum
	{
		// Token: 0x06011CA1 RID: 72865 RVA: 0x006735B0 File Offset: 0x006717B0
		public unsafe static long ToIntCaster(T arg)
		{
			short* ptr = (short*)(&arg);
			return (long)(*ptr);
		}

		// Token: 0x17002E68 RID: 11880
		// (get) Token: 0x06011CA2 RID: 72866 RVA: 0x002392A9 File Offset: 0x002374A9
		public static short Min
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<short>().Min<short>();
			}
		}

		// Token: 0x17002E69 RID: 11881
		// (get) Token: 0x06011CA3 RID: 72867 RVA: 0x002392C4 File Offset: 0x002374C4
		public static short Max
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<short>().Max<short>();
			}
		}

		// Token: 0x17002E6A RID: 11882
		// (get) Token: 0x06011CA4 RID: 72868 RVA: 0x006735C4 File Offset: 0x006717C4
		public static Dictionary<short, T> IntToEnumTable
		{
			get
			{
				return ((T[])Enum.GetValues(typeof(T))).ToDictionary(new Func<T, short>(GClass1365.Class917<T>.Class918.class918_0.method_0), new Func<T, T>(GClass1365.Class917<T>.Class918.class918_0.method_1));
			}
		}

		// Token: 0x02003967 RID: 14695
		[CompilerGenerated]
		[Serializable]
		public class Class918
		{
			// Token: 0x06015A8B RID: 88715 RVA: 0x00263D0D File Offset: 0x00261F0D
			public short method_0(TEnum x)
			{
				return (short)((object)x);
			}

			// Token: 0x06015A8C RID: 88716 RVA: 0x00263D1A File Offset: 0x00261F1A
			public TEnum method_1(TEnum x)
			{
				return x;
			}

			// Token: 0x04012758 RID: 75608
			public static readonly GClass1365.Class917<TEnum>.Class918 class918_0 = new GClass1365.Class917<TEnum>.Class918();

			// Token: 0x04012759 RID: 75609
			public static Func<TEnum, short> func_0;

			// Token: 0x0401275A RID: 75610
			public static Func<TEnum, TEnum> func_1;
		}
	}

	// Token: 0x0200277C RID: 10108
	public abstract class Class919<[Attribute1] T> where T : struct, ValueType, Enum
	{
		// Token: 0x06011CA5 RID: 72869 RVA: 0x00673628 File Offset: 0x00671828
		public unsafe static long ToIntCaster(T arg)
		{
			byte* ptr = (byte*)(&arg);
			return (long)((ulong)(*ptr));
		}

		// Token: 0x17002E6B RID: 11883
		// (get) Token: 0x06011CA6 RID: 72870 RVA: 0x002392DF File Offset: 0x002374DF
		public static byte Min
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<byte>().Min<byte>();
			}
		}

		// Token: 0x17002E6C RID: 11884
		// (get) Token: 0x06011CA7 RID: 72871 RVA: 0x002392FA File Offset: 0x002374FA
		public static byte Max
		{
			get
			{
				return Enum.GetValues(typeof(T)).Cast<byte>().Max<byte>();
			}
		}

		// Token: 0x17002E6D RID: 11885
		// (get) Token: 0x06011CA8 RID: 72872 RVA: 0x0067363C File Offset: 0x0067183C
		public static Dictionary<byte, T> IntToEnumTable
		{
			get
			{
				return ((T[])Enum.GetValues(typeof(T))).ToDictionary(new Func<T, byte>(GClass1365.Class919<T>.Class920.class920_0.method_0), new Func<T, T>(GClass1365.Class919<T>.Class920.class920_0.method_1));
			}
		}

		// Token: 0x02003968 RID: 14696
		[CompilerGenerated]
		[Serializable]
		public class Class920
		{
			// Token: 0x06015A8F RID: 88719 RVA: 0x00263D31 File Offset: 0x00261F31
			public byte method_0(TEnum x)
			{
				return (byte)((object)x);
			}

			// Token: 0x06015A90 RID: 88720 RVA: 0x00263D3E File Offset: 0x00261F3E
			public TEnum method_1(TEnum x)
			{
				return x;
			}

			// Token: 0x0401275B RID: 75611
			public static readonly GClass1365.Class919<TEnum>.Class920 class920_0 = new GClass1365.Class919<TEnum>.Class920();

			// Token: 0x0401275C RID: 75612
			public static Func<TEnum, byte> func_0;

			// Token: 0x0401275D RID: 75613
			public static Func<TEnum, TEnum> func_1;
		}
	}
}
