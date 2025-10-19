using System;
using System.Collections.Generic;

// Token: 0x020004CE RID: 1230
public class GClass624<T, U, V>
{
	// Token: 0x1700070F RID: 1807
	// (get) Token: 0x06002931 RID: 10545 RVA: 0x00192009 File Offset: 0x00190209
	public int Count
	{
		get
		{
			return this.baseDictionary.Count;
		}
	}

	// Token: 0x06002932 RID: 10546 RVA: 0x0031B7A4 File Offset: 0x003199A4
	public string CountFull()
	{
		int num = 0;
		foreach (KeyValuePair<T, Dictionary<U, V>> keyValuePair in this.baseDictionary)
		{
			num += keyValuePair.Value.Count;
		}
		return string.Format("Count:{0} Sub:{1}", this.Count, num);
	}

	// Token: 0x06002933 RID: 10547 RVA: 0x0031B820 File Offset: 0x00319A20
	public void Add(T primary, U secondary, V val)
	{
		Dictionary<U, V> dictionary;
		if (!this.baseDictionary.TryGetValue(primary, out dictionary))
		{
			dictionary = new Dictionary<U, V>();
			this.baseDictionary.Add(primary, dictionary);
		}
		if (dictionary.ContainsKey(secondary))
		{
			dictionary[secondary] = val;
			return;
		}
		dictionary.Add(secondary, val);
	}

	// Token: 0x06002934 RID: 10548 RVA: 0x0031B86C File Offset: 0x00319A6C
	public V Get(T primary, U secondary)
	{
		Dictionary<U, V> dictionary;
		if (this.baseDictionary.TryGetValue(primary, out dictionary))
		{
			return dictionary[secondary];
		}
		return default(V);
	}

	// Token: 0x06002935 RID: 10549 RVA: 0x0031B89C File Offset: 0x00319A9C
	public void Set(T primary, U secondary, V val)
	{
		Dictionary<U, V> dictionary;
		if (!this.baseDictionary.TryGetValue(primary, out dictionary))
		{
			Dictionary<U, V> dictionary2 = new Dictionary<U, V>();
			this.baseDictionary.Add(primary, dictionary2);
			dictionary2.Add(secondary, val);
			return;
		}
		if (dictionary.ContainsKey(secondary))
		{
			dictionary[secondary] = val;
			return;
		}
		dictionary.Add(secondary, val);
	}

	// Token: 0x06002936 RID: 10550 RVA: 0x0031B8F0 File Offset: 0x00319AF0
	public Dictionary<U, V> TryGetAllValsByKey(T primary)
	{
		Dictionary<U, V> result;
		if (this.baseDictionary.TryGetValue(primary, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06002937 RID: 10551 RVA: 0x0031B910 File Offset: 0x00319B10
	public bool TryGet(T primary, U secondary, out V val)
	{
		Dictionary<U, V> dictionary;
		V v;
		if (this.baseDictionary.TryGetValue(primary, out dictionary) && dictionary.TryGetValue(secondary, out v))
		{
			val = v;
			return true;
		}
		val = default(V);
		return false;
	}

	// Token: 0x06002938 RID: 10552 RVA: 0x0031B94C File Offset: 0x00319B4C
	public bool ContainsKey(T primary, U secondary)
	{
		Dictionary<U, V> dictionary;
		return this.baseDictionary.TryGetValue(primary, out dictionary) && dictionary.ContainsKey(secondary);
	}

	// Token: 0x06002939 RID: 10553 RVA: 0x0031B974 File Offset: 0x00319B74
	public IEnumerable<GClass623<T, U, V>> GetAllVals()
	{
		List<GClass623<T, U, V>> list = new List<GClass623<T, U, V>>();
		foreach (KeyValuePair<T, Dictionary<U, V>> keyValuePair in this.baseDictionary)
		{
			foreach (KeyValuePair<U, V> keyValuePair2 in keyValuePair.Value)
			{
				list.Add(new GClass623<T, U, V>(keyValuePair.Key, keyValuePair2.Key, keyValuePair2.Value));
			}
		}
		return list;
	}

	// Token: 0x0600293A RID: 10554 RVA: 0x00192016 File Offset: 0x00190216
	public void Clear()
	{
		this.baseDictionary.Clear();
	}

	// Token: 0x0400209D RID: 8349
	public readonly Dictionary<T, Dictionary<U, V>> baseDictionary = new Dictionary<T, Dictionary<U, V>>();
}
