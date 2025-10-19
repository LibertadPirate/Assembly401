using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

// Token: 0x02001B54 RID: 6996
public class GClass1625 : GClass1624<string, EntityNodeClass>
{
	// Token: 0x0600D453 RID: 54355 RVA: 0x00571120 File Offset: 0x0056F320
	public GClass1625(IDictionary<string, EntityNodeClass> nodes)
	{
		this.Clear();
		foreach (EntityNodeClass entityNodeClass in nodes.Values.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(GClass1625.Class2526.class2526_0.method_0)).Distinct<EntityNodeClass>().Where(new Func<EntityNodeClass, bool>(this.method_1)))
		{
			this.Dictionary_1.Add(entityNodeClass.Data.Id, entityNodeClass);
		}
		this.AddRange(nodes);
	}

	// Token: 0x17002451 RID: 9297
	[CanBeNull]
	public override EntityNodeClass this[string index]
	{
		get
		{
			EntityNodeClass result;
			this.Dictionary_1.TryGetValue(index, out result);
			return result;
		}
		set
		{
			this.Dictionary_1[index] = value;
			base[index] = value;
		}
	}

	// Token: 0x0600D456 RID: 54358 RVA: 0x0020487E File Offset: 0x00202A7E
	public override bool Remove(string existingItem)
	{
		this.RemoveVirtual(existingItem);
		return base.Remove(existingItem);
	}

	// Token: 0x0600D457 RID: 54359 RVA: 0x0020488E File Offset: 0x00202A8E
	public override void Add(string key, EntityNodeClass value)
	{
		this.AddVirtual(key, value);
		base.Add(key, value);
	}

	// Token: 0x0600D458 RID: 54360 RVA: 0x002048A0 File Offset: 0x00202AA0
	public void AddVirtual(string key, EntityNodeClass value)
	{
		if (!this.Dictionary_1.ContainsKey(key))
		{
			this.Dictionary_1.Add(key, value);
		}
	}

	// Token: 0x0600D459 RID: 54361 RVA: 0x002048BD File Offset: 0x00202ABD
	public void RemoveVirtual(string existingItem)
	{
		this.Dictionary_1.Remove(existingItem);
	}

	// Token: 0x0600D45A RID: 54362 RVA: 0x005711F8 File Offset: 0x0056F3F8
	public override void AddRange(IDictionary<string, EntityNodeClass> dict)
	{
		foreach (KeyValuePair<string, EntityNodeClass> keyValuePair in dict.Where(new Func<KeyValuePair<string, EntityNodeClass>, bool>(this.method_2)))
		{
			this.Dictionary_1.Add(keyValuePair.Key, keyValuePair.Value);
		}
		base.AddRange(dict);
	}

	// Token: 0x0600D45B RID: 54363 RVA: 0x002048CC File Offset: 0x00202ACC
	public override void Clear()
	{
		this.Dictionary_1.Clear();
		base.Clear();
	}

	// Token: 0x0600D45C RID: 54364 RVA: 0x002048DF File Offset: 0x00202ADF
	[CompilerGenerated]
	public bool method_1(EntityNodeClass x)
	{
		return !this.Dictionary_1.ContainsKey(x.Data.Id);
	}

	// Token: 0x0600D45D RID: 54365 RVA: 0x002048FA File Offset: 0x00202AFA
	[CompilerGenerated]
	public bool method_2(KeyValuePair<string, EntityNodeClass> item)
	{
		return !this.Dictionary_1.ContainsKey(item.Key);
	}

	// Token: 0x0400A3DC RID: 41948
	[NonSerialized]
	public Dictionary<string, EntityNodeClass> Dictionary_1 = new Dictionary<string, EntityNodeClass>();

	// Token: 0x0200324D RID: 12877
	[CompilerGenerated]
	[Serializable]
	public class Class2526
	{
		// Token: 0x0601441F RID: 82975 RVA: 0x0025461D File Offset: 0x0025281D
		public IEnumerable<EntityNodeClass> method_0(EntityNodeClass x)
		{
			return x.Children;
		}

		// Token: 0x04010E89 RID: 69257
		public static readonly GClass1625.Class2526 class2526_0 = new GClass1625.Class2526();

		// Token: 0x04010E8A RID: 69258
		public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_0;
	}
}
