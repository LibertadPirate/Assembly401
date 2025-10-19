using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x020005CC RID: 1484
public class GClass706
{
	// Token: 0x06003088 RID: 12424 RVA: 0x00333EA0 File Offset: 0x003320A0
	public void SaveItem(string itemId, Dictionary<string, object> properties)
	{
		this.Dictionary_0[itemId] = properties.ToDictionary(new Func<KeyValuePair<string, object>, string>(GClass706.Class371.class371_0.method_0), new Func<KeyValuePair<string, object>, object>(GClass706.Class371.class371_0.method_1));
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x00333F00 File Offset: 0x00332100
	public Dictionary<string, object> GetDiff(string itemId, Dictionary<string, object> properties)
	{
		GClass706.Class372 @class = new GClass706.Class372();
		@class.oldProperties = this.Dictionary_0[itemId];
		return properties.Where(new Func<KeyValuePair<string, object>, bool>(@class.method_0)).ToDictionary(new Func<KeyValuePair<string, object>, string>(GClass706.Class371.class371_0.method_2), new Func<KeyValuePair<string, object>, object>(GClass706.Class371.class371_0.method_3));
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x00333F7C File Offset: 0x0033217C
	public static bool smethod_0(object a, object b)
	{
		string[] array = a as string[];
		string[] array2 = b as string[];
		if (array != null && array2 != null)
		{
			return GClass706.smethod_1(array, array2);
		}
		bool flag = a is Dictionary<string, object>;
		Dictionary<string, object> dictionary = b as Dictionary<string, object>;
		return (flag && dictionary != null) || a.Equals(b);
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x00333FC0 File Offset: 0x003321C0
	public static bool smethod_1(ICollection<string> left, ICollection<string> right)
	{
		if (!object.Equals(left.Count, right.Count))
		{
			return false;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string key in left)
		{
			dictionary[key] = 1;
		}
		foreach (string text in right)
		{
			if (!dictionary.ContainsKey(text))
			{
				return false;
			}
			Dictionary<string, int> dictionary2 = dictionary;
			string key2 = text;
			int num = dictionary2[key2];
			dictionary2[key2] = num - 1;
		}
		return dictionary.All(new Func<KeyValuePair<string, int>, bool>(GClass706.Class371.class371_0.method_4));
	}

	// Token: 0x04002658 RID: 9816
	[NonSerialized]
	public Dictionary<string, Dictionary<string, object>> Dictionary_0 = new Dictionary<string, Dictionary<string, object>>();

	// Token: 0x020023A3 RID: 9123
	[CompilerGenerated]
	[Serializable]
	public class Class371
	{
		// Token: 0x06011194 RID: 70036 RVA: 0x00231B42 File Offset: 0x0022FD42
		public string method_0(KeyValuePair<string, object> x)
		{
			return x.Key;
		}

		// Token: 0x06011195 RID: 70037 RVA: 0x00231B4B File Offset: 0x0022FD4B
		public object method_1(KeyValuePair<string, object> x)
		{
			return x.Value;
		}

		// Token: 0x06011196 RID: 70038 RVA: 0x00231B54 File Offset: 0x0022FD54
		public string method_2(KeyValuePair<string, object> x)
		{
			return x.Key;
		}

		// Token: 0x06011197 RID: 70039 RVA: 0x00231B5D File Offset: 0x0022FD5D
		public object method_3(KeyValuePair<string, object> x)
		{
			return x.Value;
		}

		// Token: 0x06011198 RID: 70040 RVA: 0x00231B66 File Offset: 0x0022FD66
		public bool method_4(KeyValuePair<string, int> kvp)
		{
			return kvp.Value == 0;
		}

		// Token: 0x0400D4DF RID: 54495
		public static readonly GClass706.Class371 class371_0 = new GClass706.Class371();

		// Token: 0x0400D4E0 RID: 54496
		public static Func<KeyValuePair<string, object>, string> func_0;

		// Token: 0x0400D4E1 RID: 54497
		public static Func<KeyValuePair<string, object>, object> func_1;

		// Token: 0x0400D4E2 RID: 54498
		public static Func<KeyValuePair<string, object>, string> func_2;

		// Token: 0x0400D4E3 RID: 54499
		public static Func<KeyValuePair<string, object>, object> func_3;

		// Token: 0x0400D4E4 RID: 54500
		public static Func<KeyValuePair<string, int>, bool> func_4;
	}

	// Token: 0x020023A4 RID: 9124
	[CompilerGenerated]
	public class Class372
	{
		// Token: 0x0601119A RID: 70042 RVA: 0x00231B7A File Offset: 0x0022FD7A
		public bool method_0(KeyValuePair<string, object> a)
		{
			return this.oldProperties.ContainsKey(a.Key) && !GClass706.smethod_0(this.oldProperties[a.Key], a.Value);
		}

		// Token: 0x0400D4E5 RID: 54501
		public Dictionary<string, object> oldProperties;
	}
}
