using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using JetBrains.Annotations;
using Microsoft.CSharp.RuntimeBinder;
using UnityEngine;

// Token: 0x020006BB RID: 1723
public abstract class GClass856
{
	// Token: 0x06003916 RID: 14614 RVA: 0x0034F8D0 File Offset: 0x0034DAD0
	static GClass856()
	{
		GClass856.Random_0 = new System.Random((int)EFTDateTimeClass.Now.Ticks);
	}

	// Token: 0x06003917 RID: 14615 RVA: 0x0019D002 File Offset: 0x0019B202
	public static long smethod_0(long value, long min, long max)
	{
		if (value < min)
		{
			return min;
		}
		if (value <= max)
		{
			return value;
		}
		return max;
	}

	// Token: 0x06003918 RID: 14616 RVA: 0x0019D011 File Offset: 0x0019B211
	public static string ToTimeString(this int seconds)
	{
		return GClass856.smethod_1((float)seconds);
	}

	// Token: 0x06003919 RID: 14617 RVA: 0x0019D01A File Offset: 0x0019B21A
	public static string ToTimeString(this float seconds)
	{
		return GClass856.smethod_1(seconds);
	}

	// Token: 0x0600391A RID: 14618 RVA: 0x0034F9B4 File Offset: 0x0034DBB4
	public static string smethod_1(float seconds)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)seconds);
		return string.Format("{0:D2}:{1:D2}:{2:D2}", (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
	}

	// Token: 0x0600391B RID: 14619 RVA: 0x0019D022 File Offset: 0x0019B222
	public static int RandomInclude(int a, int b)
	{
		b++;
		if (a > b)
		{
			return GClass856.Random_0.Next(b, a);
		}
		return GClass856.Random_0.Next(a, b);
	}

	// Token: 0x0600391C RID: 14620 RVA: 0x0019D048 File Offset: 0x0019B248
	public static int RandomSing()
	{
		if (GClass856.Random(0f, 100f) < 50f)
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x0600391D RID: 14621 RVA: 0x0034F9F8 File Offset: 0x0034DBF8
	public static float Random(float a, float b)
	{
		float num = (float)GClass856.Random_0.NextDouble();
		return a + (b - a) * num;
	}

	// Token: 0x0600391E RID: 14622 RVA: 0x0019D063 File Offset: 0x0019B263
	public static bool IsTrue100(float v)
	{
		return GClass856.Random(0f, 100f) < v;
	}

	// Token: 0x0600391F RID: 14623 RVA: 0x0019D077 File Offset: 0x0019B277
	public static bool IsTrue01(float v)
	{
		return GClass856.Random(0f, 1f) < v;
	}

	// Token: 0x06003920 RID: 14624 RVA: 0x0019D08B File Offset: 0x0019B28B
	public static Vector3 RandomHorizontal(float min, float max)
	{
		return new Vector3(GClass856.Random(min, max), 0f, GClass856.Random(min, max));
	}

	// Token: 0x06003921 RID: 14625 RVA: 0x0019D0A5 File Offset: 0x0019B2A5
	public static bool RandomBool(float chanceInPercent = 50f)
	{
		return GClass856.IsTrue100(chanceInPercent);
	}

	// Token: 0x06003922 RID: 14626 RVA: 0x0019D0AD File Offset: 0x0019B2AD
	public static T ParseEnum<T>(this string value)
	{
		return (T)((object)Enum.Parse(typeof(T), value, true));
	}

	// Token: 0x06003923 RID: 14627 RVA: 0x0019D0C5 File Offset: 0x0019B2C5
	public static List<T> Shuffle<T>(this List<T> l)
	{
		return l.OrderBy(new Func<T, float>(GClass856.Class479<T>.class479_0.method_0)).ToList<T>();
	}

	// Token: 0x06003924 RID: 14628 RVA: 0x0034FA18 File Offset: 0x0034DC18
	public static bool InBounds(Vector3 pos, BoxCollider[] colliders)
	{
		foreach (BoxCollider box in colliders)
		{
			if (GClass369.PointInOABB(pos, box))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003925 RID: 14629 RVA: 0x0034FA44 File Offset: 0x0034DC44
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float SqrDistance(this Vector3 a, Vector3 b)
	{
		Vector3 vector = new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
		return vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
	}

	// Token: 0x06003926 RID: 14630 RVA: 0x0019D0F1 File Offset: 0x0019B2F1
	public static Vector3 RotateAroundPivot(this Vector3 Point, Vector3 Pivot, Quaternion Angle)
	{
		return Angle * (Point - Pivot) + Pivot;
	}

	// Token: 0x06003927 RID: 14631 RVA: 0x0019D106 File Offset: 0x0019B306
	public static Vector3 RotateAroundPivot(this Vector3 Point, Vector3 Pivot, Vector3 Euler)
	{
		return Point.RotateAroundPivot(Pivot, Quaternion.Euler(Euler));
	}

	// Token: 0x06003928 RID: 14632 RVA: 0x0019D115 File Offset: 0x0019B315
	public static void RotateAroundPivot(this Transform Me, Vector3 Pivot, Quaternion Angle)
	{
		Me.position = Me.position.RotateAroundPivot(Pivot, Angle);
	}

	// Token: 0x06003929 RID: 14633 RVA: 0x0019D12A File Offset: 0x0019B32A
	public static void RotateAroundPivot(this Transform Me, Vector3 Pivot, Vector3 Euler)
	{
		Me.position = Me.position.RotateAroundPivot(Pivot, Quaternion.Euler(Euler));
	}

	// Token: 0x0600392A RID: 14634 RVA: 0x0034FAA8 File Offset: 0x0034DCA8
	public static float NextFloat(this System.Random random, int min, int max)
	{
		float num = (float)(random.NextDouble() * 2.0 - 1.0);
		double num2 = Math.Pow(2.0, (double)random.Next(min, max));
		return (float)((double)num * num2);
	}

	// Token: 0x0600392B RID: 14635 RVA: 0x0019D144 File Offset: 0x0019B344
	public static void SetUnlockStatus(this CanvasGroup group, bool value, bool setRaycast = true)
	{
		group.alpha = (value ? 1f : 0.3f);
		group.interactable = value;
		if (setRaycast)
		{
			group.blocksRaycasts = value;
		}
	}

	// Token: 0x0600392C RID: 14636 RVA: 0x0019D16C File Offset: 0x0019B36C
	public static string SubstringIfNecessary(this string @string, int count)
	{
		if (string.IsNullOrEmpty(@string))
		{
			return string.Empty;
		}
		if (@string.Length <= count)
		{
			return @string;
		}
		return @string.Substring(0, count - 2) + "...";
	}

	// Token: 0x0600392D RID: 14637 RVA: 0x0019D19B File Offset: 0x0019B39B
	public static string Prefix(this float value)
	{
		if (!value.Positive())
		{
			return string.Empty;
		}
		return "+";
	}

	// Token: 0x0600392E RID: 14638 RVA: 0x0019D1B0 File Offset: 0x0019B3B0
	public static string LevelFormat(this int level)
	{
		if (level <= 10)
		{
			return "0" + level.ToString();
		}
		return level.ToString();
	}

	// Token: 0x0600392F RID: 14639 RVA: 0x0019D1D0 File Offset: 0x0019B3D0
	public static string WithPrefix(this float value, string ending = "")
	{
		return value.Prefix() + value.ToString(CultureInfo.InvariantCulture) + ending;
	}

	// Token: 0x06003930 RID: 14640 RVA: 0x0034FAEC File Offset: 0x0034DCEC
	public static string ColoredWithPrefix(this float value, bool positive, string ending = "")
	{
		string text = value.WithPrefix(ending);
		if (!value.IsZero())
		{
			Color32 c = positive ? GClass856.Color32_0 : GClass856.Color32_1;
			text = string.Concat(new string[]
			{
				"<color=#",
				ColorUtility.ToHtmlStringRGBA(c),
				">",
				text,
				"</color>"
			});
		}
		return text;
	}

	// Token: 0x06003931 RID: 14641 RVA: 0x0019D1EA File Offset: 0x0019B3EA
	public static string SubstringIfNecessary(this int @int)
	{
		if (@int <= 99)
		{
			return @int.ToString();
		}
		return "> 99";
	}

	// Token: 0x06003932 RID: 14642 RVA: 0x0019D1FE File Offset: 0x0019B3FE
	public static string RemoveAllNewLines(this string @string)
	{
		return @string.Replace('\n', '\0');
	}

	// Token: 0x06003933 RID: 14643 RVA: 0x0019D209 File Offset: 0x0019B409
	public static void ForceAddValue<T, W>(this Dictionary<T, W> d, T k, W v)
	{
		if (d.ContainsKey(k))
		{
			d[k] = v;
			return;
		}
		d.Add(k, v);
	}

	// Token: 0x06003934 RID: 14644 RVA: 0x0034FB50 File Offset: 0x0034DD50
	public static TValue GetValueByClosestKey<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key) where TKey : IComparable<TKey>
	{
		GClass856.Class481<TKey, TValue> @class = new GClass856.Class481<TKey, TValue>();
		@class.key = key;
		if (dictionary == null || dictionary.Count == 0)
		{
			return default(TValue);
		}
		TValue result;
		if (dictionary.TryGetValue(@class.key, out result))
		{
			return result;
		}
		TKey tkey = dictionary.Keys.Where(new Func<TKey, bool>(@class.method_0)).Max<TKey>();
		TKey tkey2 = dictionary.Keys.Where(new Func<TKey, bool>(@class.method_1)).Min<TKey>();
		if (GClass856.Class483<TKey, TValue>.callSite_2 == null)
		{
			GClass856.Class483<TKey, TValue>.callSite_2 = CallSite<Func<CallSite, object, double>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(double), typeof(GClass856)));
		}
		Func<CallSite, object, double> target = GClass856.Class483<TKey, TValue>.callSite_2.Target;
		CallSite callSite_ = GClass856.Class483<TKey, TValue>.callSite_2;
		if (GClass856.Class483<TKey, TValue>.callSite_1 == null)
		{
			GClass856.Class483<TKey, TValue>.callSite_1 = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "Abs", null, typeof(GClass856), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, Type, object, object> target2 = GClass856.Class483<TKey, TValue>.callSite_1.Target;
		CallSite callSite_2 = GClass856.Class483<TKey, TValue>.callSite_1;
		Type typeFromHandle = typeof(Math);
		if (GClass856.Class483<TKey, TValue>.callSite_0 == null)
		{
			GClass856.Class483<TKey, TValue>.callSite_0 = CallSite<Func<CallSite, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Subtract, typeof(GClass856), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		double num = target(callSite_, target2(callSite_2, typeFromHandle, GClass856.Class483<TKey, TValue>.callSite_0.Target(GClass856.Class483<TKey, TValue>.callSite_0, @class.key, tkey)));
		if (GClass856.Class483<TKey, TValue>.callSite_5 == null)
		{
			GClass856.Class483<TKey, TValue>.callSite_5 = CallSite<Func<CallSite, object, double>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(double), typeof(GClass856)));
		}
		Func<CallSite, object, double> target3 = GClass856.Class483<TKey, TValue>.callSite_5.Target;
		CallSite callSite_3 = GClass856.Class483<TKey, TValue>.callSite_5;
		if (GClass856.Class483<TKey, TValue>.callSite_4 == null)
		{
			GClass856.Class483<TKey, TValue>.callSite_4 = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "Abs", null, typeof(GClass856), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, Type, object, object> target4 = GClass856.Class483<TKey, TValue>.callSite_4.Target;
		CallSite callSite_4 = GClass856.Class483<TKey, TValue>.callSite_4;
		Type typeFromHandle2 = typeof(Math);
		if (GClass856.Class483<TKey, TValue>.callSite_3 == null)
		{
			GClass856.Class483<TKey, TValue>.callSite_3 = CallSite<Func<CallSite, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Subtract, typeof(GClass856), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		double num2 = target3(callSite_3, target4(callSite_4, typeFromHandle2, GClass856.Class483<TKey, TValue>.callSite_3.Target(GClass856.Class483<TKey, TValue>.callSite_3, tkey2, @class.key)));
		if (num <= num2)
		{
			return dictionary[tkey];
		}
		return dictionary[tkey2];
	}

	// Token: 0x06003935 RID: 14645 RVA: 0x0034FDF0 File Offset: 0x0034DFF0
	public static bool TryGetKey<TKey, TValue>(this IDictionary<TKey, TValue> instance, TValue value, out TKey key)
	{
		foreach (KeyValuePair<TKey, TValue> keyValuePair in instance)
		{
			TValue value2 = keyValuePair.Value;
			if (value2.Equals(value))
			{
				key = keyValuePair.Key;
				return true;
			}
		}
		key = default(TKey);
		return false;
	}

	// Token: 0x06003936 RID: 14646 RVA: 0x0019D225 File Offset: 0x0019B425
	public static IEnumerable<T> Randomize<T>(this IEnumerable<T> source)
	{
		return source.OrderBy(new Func<T, int>(GClass856.Class480<T>.class480_0.method_0));
	}

	// Token: 0x06003937 RID: 14647 RVA: 0x0034FE6C File Offset: 0x0034E06C
	public static IEnumerable<T> Shift<T>(this IEnumerable<T> source, int offset)
	{
		GClass856.Class482<T> @class = new GClass856.Class482<T>();
		@class.offset = offset;
		@class.index = 0;
		@class.length = source.Count<T>();
		@class.offset %= @class.length;
		return source.OrderBy(new Func<T, int>(@class.method_0));
	}

	// Token: 0x06003938 RID: 14648 RVA: 0x0019D24C File Offset: 0x0019B44C
	public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
	{
		GClass856.Class484<TSource, TKey> @class = new GClass856.Class484<TSource, TKey>(-2);
		@class.ienumerable_1 = source;
		@class.func_1 = keySelector;
		return @class;
	}

	// Token: 0x06003939 RID: 14649 RVA: 0x0034FEC0 File Offset: 0x0034E0C0
	public static List<T> ApplyFilter<T>(this List<T> list, Func<T, bool> predicate)
	{
		if (list == null)
		{
			return null;
		}
		int i = 0;
		while (i < list.Count)
		{
			T arg = list[i];
			if (predicate(arg))
			{
				i++;
			}
			else
			{
				list.RemoveAt(i);
			}
		}
		return list;
	}

	// Token: 0x0600393A RID: 14650 RVA: 0x0034FF00 File Offset: 0x0034E100
	public static List<T> ApplyFilter<T>(this List<T> list, int maxCount, Func<T, bool> predicate)
	{
		if (list == null)
		{
			return null;
		}
		int num = 0;
		int i = 0;
		while (i < list.Count)
		{
			T arg = list[i];
			bool flag = false;
			if (num < maxCount)
			{
				flag = predicate(arg);
			}
			if (flag)
			{
				num++;
				i++;
			}
			else
			{
				list.RemoveAt(i);
			}
		}
		return list;
	}

	// Token: 0x0600393B RID: 14651 RVA: 0x0034FF4C File Offset: 0x0034E14C
	[CanBeNull]
	public static T RandomElement<T>(this IReadOnlyList<T> list)
	{
		if (list.Count == 0)
		{
			return default(T);
		}
		int index = GClass856.Random_0.Next(0, list.Count);
		return list[index];
	}

	// Token: 0x0600393C RID: 14652 RVA: 0x0034FF84 File Offset: 0x0034E184
	public static IList<T> RandomElement<T>(this IReadOnlyList<T> list, int count)
	{
		List<T> list2 = new List<T>();
		if (list.Count == 0)
		{
			return list2;
		}
		if (list.Count > count)
		{
			list2 = list.ToList<T>();
			int num = list2.Count - count;
			for (int i = 0; i < num; i++)
			{
				T item = list2.RandomElement<T>();
				list2.Remove(item);
			}
			return list2;
		}
		if (list.Count == count)
		{
			return list.ToList<T>();
		}
		Debug.LogError("not implemented yet");
		return list.ToList<T>();
	}

	// Token: 0x0600393D RID: 14653 RVA: 0x0034FFF8 File Offset: 0x0034E1F8
	public static IList<T> RandomElement<T>(this IReadOnlyList<T> list, Func<T, bool> condition, int count)
	{
		List<T> list2 = new List<T>();
		if (list.Count == 0)
		{
			return list2;
		}
		if (list.Count > count)
		{
			list2 = list.ToList<T>();
			int num = list2.Count - count;
			for (int i = 0; i < num; i++)
			{
				T item = list2.Where(condition).RandomElement<T>();
				list2.Remove(item);
			}
			return list2;
		}
		if (list.Count == count)
		{
			return list.ToList<T>();
		}
		Debug.LogError("not implemented yet");
		return list.ToList<T>();
	}

	// Token: 0x0600393E RID: 14654 RVA: 0x00350074 File Offset: 0x0034E274
	public static IList<T> ShakeElements<T>(this IReadOnlyList<T> list, int count)
	{
		List<T> list2 = new List<T>();
		System.Random random = new System.Random();
		for (int i = 0; i < count; i++)
		{
			int num = random.Next(list2.Count + 1);
			if (num == list2.Count)
			{
				list2.Add(list[i]);
			}
			else
			{
				list2.Add(list2[num]);
				list2[num] = list[i];
			}
		}
		return list2;
	}

	// Token: 0x0600393F RID: 14655 RVA: 0x0019D263 File Offset: 0x0019B463
	public static IList<T> ShakeElements<T>(this List<T> list)
	{
		return list.ShakeElements(list.Count);
	}

	// Token: 0x06003940 RID: 14656 RVA: 0x0019D271 File Offset: 0x0019B471
	public static Vector3 Rotate90(Vector3 n, GClass856.ESideTurn side)
	{
		if (side == GClass856.ESideTurn.Left)
		{
			return new Vector3(-n.z, n.y, n.x);
		}
		return new Vector3(n.z, n.y, -n.x);
	}

	// Token: 0x06003941 RID: 14657 RVA: 0x0019D2A7 File Offset: 0x0019B4A7
	public static Vector3 Rotate90(Vector3 n, int side)
	{
		if (side != 1)
		{
			return new Vector3(n.z, n.y, -n.x);
		}
		return new Vector3(-n.z, n.y, n.x);
	}

	// Token: 0x06003942 RID: 14658 RVA: 0x0019D2DE File Offset: 0x0019B4DE
	[CanBeNull]
	public static T RandomElement<T>(this IEnumerable<T> list)
	{
		return list.ToList<T>().RandomElement<T>();
	}

	// Token: 0x06003943 RID: 14659 RVA: 0x0019D2EB File Offset: 0x0019B4EB
	public static void ForceAddValue<T>(this List<T> l, T v)
	{
		if (!l.Contains(v))
		{
			l.Add(v);
		}
	}

	// Token: 0x06003944 RID: 14660 RVA: 0x0019D2FD File Offset: 0x0019B4FD
	public static string SplitCurrencyNumber(this int number, string delimiter = " ")
	{
		return ((float)number).SplitCurrencyNumber(delimiter);
	}

	// Token: 0x06003945 RID: 14661 RVA: 0x003500DC File Offset: 0x0034E2DC
	public static string SplitCurrencyNumber(this float number, string delimiter = " ")
	{
		NumberFormatInfo provider = new NumberFormatInfo
		{
			NumberGroupSeparator = delimiter
		};
		return number.ToString("N0", provider);
	}

	// Token: 0x06003946 RID: 14662 RVA: 0x00350104 File Offset: 0x0034E304
	public static string SplitNumber(long number, string delimiter = " ", int count = 3)
	{
		StringBuilder stringBuilder = new StringBuilder(number.ToString());
		if (stringBuilder.Length > count)
		{
			for (int i = stringBuilder.Length - count; i > 0; i -= count)
			{
				stringBuilder = stringBuilder.Insert(i, delimiter);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06003947 RID: 14663 RVA: 0x0035014C File Offset: 0x0034E34C
	public static void SearchTransform<T>(Transform transform, List<T> findObjects) where T : Behaviour
	{
		if (transform == null)
		{
			return;
		}
		T component = transform.gameObject.GetComponent<T>();
		if (component != null)
		{
			findObjects.Add(component);
		}
		foreach (object obj in transform)
		{
			GClass856.SearchTransform<T>((Transform)obj, findObjects);
		}
	}

	// Token: 0x06003948 RID: 14664 RVA: 0x0019D307 File Offset: 0x0019B507
	public static float GreateRandom(float val)
	{
		return val * GClass856.Random(0.8f, 1.2f);
	}

	// Token: 0x06003949 RID: 14665 RVA: 0x0019D31A File Offset: 0x0019B51A
	public static float GreateRandom(float val, float fraction)
	{
		return val * GClass856.Random(1f - fraction, 1f + fraction);
	}

	// Token: 0x0600394A RID: 14666 RVA: 0x0019D331 File Offset: 0x0019B531
	public static float GreateRandom(int val)
	{
		return (float)((int)((float)val * GClass856.Random(0.8f, 1.2f)));
	}

	// Token: 0x0600394B RID: 14667 RVA: 0x003501CC File Offset: 0x0034E3CC
	public static Delegate CreateDelegate(this MethodInfo methodInfo, object target)
	{
		bool flag = methodInfo.ReturnType.Equals(typeof(void));
		IEnumerable<Type> enumerable = methodInfo.GetParameters().Select(new Func<ParameterInfo, Type>(GClass856.Class478.class478_0.method_0));
		Func<Type[], Type> func;
		if (flag)
		{
			func = new Func<Type[], Type>(Expression.GetActionType);
		}
		else
		{
			func = new Func<Type[], Type>(Expression.GetFuncType);
			enumerable = enumerable.Concat(new Type[]
			{
				methodInfo.ReturnType
			});
		}
		if (methodInfo.IsStatic)
		{
			return Delegate.CreateDelegate(func(enumerable.ToArray<Type>()), methodInfo);
		}
		return Delegate.CreateDelegate(func(enumerable.ToArray<Type>()), target, methodInfo.Name);
	}

	// Token: 0x0600394C RID: 14668 RVA: 0x00350280 File Offset: 0x0034E480
	public static int ParseToInt(this string str)
	{
		if (str == "∞")
		{
			return 0;
		}
		int result = 0;
		if (!int.TryParse(str, out result))
		{
			return 0;
		}
		return result;
	}

	// Token: 0x0600394D RID: 14669 RVA: 0x0019D347 File Offset: 0x0019B547
	public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> kvp, out TKey key, out TValue value)
	{
		key = kvp.Key;
		value = kvp.Value;
	}

	// Token: 0x0600394E RID: 14670 RVA: 0x003502AC File Offset: 0x0034E4AC
	public static bool StartsWith(this string test, IEnumerable<string> variations)
	{
		foreach (string value in variations)
		{
			if (test.StartsWith(value, StringComparison.InvariantCulture))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600394F RID: 14671 RVA: 0x00350300 File Offset: 0x0034E500
	public static void ExecuteForEach<TKey, TValue>([NotNull] this IReadOnlyDictionary<TKey, TValue> dictionary, [NotNull] Action<TKey, TValue> action)
	{
		foreach (KeyValuePair<TKey, TValue> keyValuePair in dictionary)
		{
			TKey tkey;
			TValue tvalue;
			keyValuePair.Deconstruct(out tkey, out tvalue);
			TKey arg = tkey;
			TValue arg2 = tvalue;
			action(arg, arg2);
		}
	}

	// Token: 0x06003950 RID: 14672 RVA: 0x0035035C File Offset: 0x0034E55C
	public static void ExecuteForEach<T>([NotNull] this IEnumerable<T> collection, [NotNull] Action<T> action)
	{
		foreach (T obj in collection)
		{
			action(obj);
		}
	}

	// Token: 0x06003951 RID: 14673 RVA: 0x0019D363 File Offset: 0x0019B563
	public static bool IsNullOrEmpty<T>(this IEnumerable<T> collection)
	{
		return collection == null || !collection.Any<T>();
	}

	// Token: 0x06003952 RID: 14674 RVA: 0x003503A8 File Offset: 0x0034E5A8
	public static void SetCount<T>(this List<T> list, int count)
	{
		int count2 = list.Count;
		int num = count - count2;
		if (num == 0)
		{
			return;
		}
		if (num > 0)
		{
			if (list.Capacity < count)
			{
				list.Capacity = count;
			}
			for (int i = 0; i < num; i++)
			{
				list.Add(default(T));
			}
			return;
		}
		num = -num;
		list.RemoveRange(count2 - num, num);
	}

	// Token: 0x06003953 RID: 14675 RVA: 0x00350404 File Offset: 0x0034E604
	public static bool IsEqual(this Vector3 a, Vector3 b, float sqrThreshold)
	{
		return (a - b).sqrMagnitude <= sqrThreshold;
	}

	// Token: 0x06003954 RID: 14676 RVA: 0x0019D373 File Offset: 0x0019B573
	public static string GetSymbol(this EEnemyPartVisibleType type)
	{
		return GClass856.Dictionary_0.GetValueOrDefault(type, "??");
	}

	// Token: 0x06003955 RID: 14677 RVA: 0x0019D385 File Offset: 0x0019B585
	public static string GetSymbol(this BodyPartType type)
	{
		return GClass856.Dictionary_1.GetValueOrDefault(type, "??");
	}

	// Token: 0x04002C9F RID: 11423
	[NonSerialized]
	public static System.Random Random_0;

	// Token: 0x04002CA0 RID: 11424
	[NonSerialized]
	public static Color32 Color32_0 = new Color32(84, 193, byte.MaxValue, byte.MaxValue);

	// Token: 0x04002CA1 RID: 11425
	[NonSerialized]
	public static Color32 Color32_1 = new Color32(196, 0, 0, byte.MaxValue);

	// Token: 0x04002CA2 RID: 11426
	[NonSerialized]
	public static Dictionary<EEnemyPartVisibleType, string> Dictionary_0 = new Dictionary<EEnemyPartVisibleType, string>
	{
		{
			EEnemyPartVisibleType.NotVisible,
			"NV"
		},
		{
			EEnemyPartVisibleType.GreenSence,
			"GS"
		},
		{
			EEnemyPartVisibleType.Sence,
			"SC"
		},
		{
			EEnemyPartVisibleType.Visible,
			"VS"
		}
	};

	// Token: 0x04002CA3 RID: 11427
	[NonSerialized]
	public static Dictionary<BodyPartType, string> Dictionary_1 = new Dictionary<BodyPartType, string>
	{
		{
			BodyPartType.head,
			"HEAD"
		},
		{
			BodyPartType.body,
			"BODY"
		},
		{
			BodyPartType.leftArm,
			"LARM"
		},
		{
			BodyPartType.rightArm,
			"RARM"
		},
		{
			BodyPartType.leftLeg,
			"LLEG"
		},
		{
			BodyPartType.rightLeg,
			"RLEG"
		}
	};

	// Token: 0x02002426 RID: 9254
	public enum ESideTurn
	{
		// Token: 0x0400D6A2 RID: 54946
		Left,
		// Token: 0x0400D6A3 RID: 54947
		Right
	}

	// Token: 0x02002427 RID: 9255
	[CompilerGenerated]
	[Serializable]
	public class Class478
	{
		// Token: 0x06011364 RID: 70500 RVA: 0x0023300B File Offset: 0x0023120B
		public Type method_0(ParameterInfo p)
		{
			return p.ParameterType;
		}

		// Token: 0x0400D6A4 RID: 54948
		public static readonly GClass856.Class478 class478_0 = new GClass856.Class478();

		// Token: 0x0400D6A5 RID: 54949
		public static Func<ParameterInfo, Type> func_0;
	}

	// Token: 0x02002428 RID: 9256
	[CompilerGenerated]
	[Serializable]
	public class Class479<T>
	{
		// Token: 0x06011367 RID: 70503 RVA: 0x00233027 File Offset: 0x00231227
		public float method_0(T x)
		{
			return GClass856.Random(0f, 5f);
		}

		// Token: 0x0400D6A6 RID: 54950
		public static readonly GClass856.Class479<T> class479_0 = new GClass856.Class479<T>();

		// Token: 0x0400D6A7 RID: 54951
		public static Func<T, float> func_0;
	}

	// Token: 0x02002429 RID: 9257
	[CompilerGenerated]
	[Serializable]
	public class Class480<T>
	{
		// Token: 0x0601136A RID: 70506 RVA: 0x0023304C File Offset: 0x0023124C
		public int method_0(T item)
		{
			return GClass856.Random_0.Next(0, 1000);
		}

		// Token: 0x0400D6A8 RID: 54952
		public static readonly GClass856.Class480<T> class480_0 = new GClass856.Class480<T>();

		// Token: 0x0400D6A9 RID: 54953
		public static Func<T, int> func_0;
	}

	// Token: 0x0200242A RID: 9258
	[CompilerGenerated]
	public class Class481<T, U> where T : IComparable<T>
	{
		// Token: 0x0601136C RID: 70508 RVA: 0x00233066 File Offset: 0x00231266
		public bool method_0(T k)
		{
			return k.CompareTo(this.key) < 0;
		}

		// Token: 0x0601136D RID: 70509 RVA: 0x0023307E File Offset: 0x0023127E
		public bool method_1(T k)
		{
			return k.CompareTo(this.key) > 0;
		}

		// Token: 0x0400D6AA RID: 54954
		public T key;
	}

	// Token: 0x0200242B RID: 9259
	[CompilerGenerated]
	public class Class482<T>
	{
		// Token: 0x0601136F RID: 70511 RVA: 0x00653858 File Offset: 0x00651A58
		public int method_0(T item)
		{
			int num = this.offset + this.index;
			int num2 = this.index + 1;
			this.index = num2;
			if (num >= this.length)
			{
				num -= this.length;
			}
			else if (num < 0)
			{
				num += this.length;
			}
			return num;
		}

		// Token: 0x0400D6AB RID: 54955
		public int offset;

		// Token: 0x0400D6AC RID: 54956
		public int index;

		// Token: 0x0400D6AD RID: 54957
		public int length;
	}

	// Token: 0x0200242C RID: 9260
	[CompilerGenerated]
	public abstract class Class483<T, U> where T : IComparable<T>
	{
		// Token: 0x0400D6AE RID: 54958
		public static CallSite<Func<CallSite, object, object, object>> callSite_0;

		// Token: 0x0400D6AF RID: 54959
		public static CallSite<Func<CallSite, Type, object, object>> callSite_1;

		// Token: 0x0400D6B0 RID: 54960
		public static CallSite<Func<CallSite, object, double>> callSite_2;

		// Token: 0x0400D6B1 RID: 54961
		public static CallSite<Func<CallSite, object, object, object>> callSite_3;

		// Token: 0x0400D6B2 RID: 54962
		public static CallSite<Func<CallSite, Type, object, object>> callSite_4;

		// Token: 0x0400D6B3 RID: 54963
		public static CallSite<Func<CallSite, object, double>> callSite_5;
	}
}
