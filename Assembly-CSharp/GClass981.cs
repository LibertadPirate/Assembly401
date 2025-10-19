using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000907 RID: 2311
public abstract class GClass981
{
	// Token: 0x06004ACC RID: 19148 RVA: 0x003AAFB8 File Offset: 0x003A91B8
	public static void Toggle(ref bool value, string name)
	{
		GUILayout.BeginHorizontal(new GUIStyle("box"), Array.Empty<GUILayoutOption>());
		GUILayout.Label(name + " : ", Array.Empty<GUILayoutOption>());
		value = GUILayout.Toggle(value, "", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x06004ACD RID: 19149 RVA: 0x001A983A File Offset: 0x001A7A3A
	public static T[] FindObjectsOfType<T>()
	{
		return GClass870.FindUnityObjectsOfType(typeof(T)) as T[];
	}

	// Token: 0x06004ACE RID: 19150 RVA: 0x003AB00C File Offset: 0x003A920C
	public static T[] GetInterfaces<T>(this GameObject gameObject)
	{
		if (!typeof(T).IsInterface)
		{
			throw new SystemException("Specified type is not an interface!");
		}
		return gameObject.GetComponents<MonoBehaviour>().Where(new Func<MonoBehaviour, bool>(GClass981.Class660<T>.class660_0.method_0)).Select(new Func<MonoBehaviour, MonoBehaviour>(GClass981.Class660<T>.class660_0.method_2)).ToArray<MonoBehaviour>() as T[];
	}

	// Token: 0x06004ACF RID: 19151 RVA: 0x003AB090 File Offset: 0x003A9290
	public static List<Vector3> DedupCollectionWithRandom(List<Vector3> input)
	{
		HashSet<Vector3> hashSet = new HashSet<Vector3>();
		foreach (Vector3 vector in input)
		{
			if (!hashSet.Contains(vector))
			{
				hashSet.Add(vector + UnityEngine.Random.insideUnitSphere * 0.0001f);
			}
		}
		return new List<Vector3>(hashSet);
	}

	// Token: 0x06004AD0 RID: 19152 RVA: 0x003AB10C File Offset: 0x003A930C
	public static List<Vector3> DedupCollectionWithRandom(List<Vector3> input, IEqualityComparer<Vector3> comparer)
	{
		HashSet<Vector3> hashSet = new HashSet<Vector3>(comparer);
		foreach (Vector3 vector in input)
		{
			if (!hashSet.Contains(vector))
			{
				hashSet.Add(vector + UnityEngine.Random.insideUnitSphere * 0.0001f);
			}
		}
		return new List<Vector3>(hashSet);
	}

	// Token: 0x06004AD1 RID: 19153 RVA: 0x003AB188 File Offset: 0x003A9388
	public static List<T> DedupCollection<T>(IEnumerable<T> input)
	{
		HashSet<T> hashSet = new HashSet<T>();
		foreach (T item in input)
		{
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
			}
		}
		return new List<T>(hashSet);
	}

	// Token: 0x020025AA RID: 9642
	[CompilerGenerated]
	[Serializable]
	public class Class660<T>
	{
		// Token: 0x0601178A RID: 71562 RVA: 0x002358DE File Offset: 0x00233ADE
		public bool method_0(MonoBehaviour a)
		{
			return a.GetType().GetInterfaces().Any(new Func<Type, bool>(GClass981.Class660<T>.class660_0.method_1));
		}

		// Token: 0x0601178B RID: 71563 RVA: 0x0023590F File Offset: 0x00233B0F
		public bool method_1(Type k)
		{
			return k == typeof(T);
		}

		// Token: 0x0601178C RID: 71564 RVA: 0x00235921 File Offset: 0x00233B21
		public MonoBehaviour method_2(MonoBehaviour a)
		{
			return a;
		}

		// Token: 0x0400DDAF RID: 56751
		public static readonly GClass981.Class660<T> class660_0 = new GClass981.Class660<T>();

		// Token: 0x0400DDB0 RID: 56752
		public static Func<Type, bool> func_0;

		// Token: 0x0400DDB1 RID: 56753
		public static Func<MonoBehaviour, bool> func_1;

		// Token: 0x0400DDB2 RID: 56754
		public static Func<MonoBehaviour, MonoBehaviour> func_2;
	}
}
