using System;
using System.Collections.Generic;

// Token: 0x02000562 RID: 1378
public class GClass665<T>
{
	// Token: 0x1700079B RID: 1947
	// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x00194607 File Offset: 0x00192807
	public Dictionary<Type, T>.ValueCollection Values
	{
		get
		{
			return this.Dictionary_0.Values;
		}
	}

	// Token: 0x06002CA1 RID: 11425 RVA: 0x00194614 File Offset: 0x00192814
	public bool ContainsType(Type type)
	{
		return this.Dictionary_0.ContainsKey(type);
	}

	// Token: 0x06002CA2 RID: 11426 RVA: 0x00194622 File Offset: 0x00192822
	public void Add<GT>(Type type, GT t) where GT : T
	{
		this.Dictionary_0.Add(type, (T)((object)t));
	}

	// Token: 0x06002CA3 RID: 11427 RVA: 0x0019463B File Offset: 0x0019283B
	public void Add<GT>(GT t) where GT : T
	{
		this.Dictionary_0.Add(typeof(GT), (T)((object)t));
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x00327AA4 File Offset: 0x00325CA4
	public GT Get<GT>() where GT : T
	{
		T t;
		if (this.Dictionary_0.TryGetValue(typeof(GT), out t))
		{
			return (GT)((object)t);
		}
		return default(GT);
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x00327AE0 File Offset: 0x00325CE0
	public GT Get<GT>(Type type) where GT : T
	{
		T t;
		if (this.Dictionary_0.TryGetValue(type, out t))
		{
			return (GT)((object)t);
		}
		return default(GT);
	}

	// Token: 0x06002CA6 RID: 11430 RVA: 0x0019465D File Offset: 0x0019285D
	public bool Remove(Type t)
	{
		return this.Dictionary_0.Remove(t);
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x0019466B File Offset: 0x0019286B
	public bool Remove(T element)
	{
		return this.Dictionary_0.Remove(element.GetType());
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x00194685 File Offset: 0x00192885
	public void Clear()
	{
		this.Dictionary_0.Clear();
	}

	// Token: 0x040023C3 RID: 9155
	[NonSerialized]
	public Dictionary<Type, T> Dictionary_0 = new Dictionary<Type, T>();
}
