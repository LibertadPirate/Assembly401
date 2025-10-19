using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02001599 RID: 5529
[JsonConverter(typeof(GClass2635))]
public class QuestDictionaryClass<T> : GInterface276, IReadOnlyList<T>, IEnumerable<!0>, IEnumerable, IReadOnlyCollection<T> where T : IConvertible
{
	// Token: 0x17001AC7 RID: 6855
	// (get) Token: 0x0600AEE5 RID: 44773 RVA: 0x001EC639 File Offset: 0x001EA839
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x17001AC8 RID: 6856
	// (get) Token: 0x0600AEE6 RID: 44774 RVA: 0x001EC646 File Offset: 0x001EA846
	public int Length
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x17001AC9 RID: 6857
	public T this[int index]
	{
		get
		{
			return this.List_0[index];
		}
	}

	// Token: 0x0600AEE8 RID: 44776 RVA: 0x0050DB54 File Offset: 0x0050BD54
	public void Deserialize(JArray jArray)
	{
		foreach (JObject jobject in jArray.Children<JObject>())
		{
			T item = jobject.Properties().First<JProperty>().Value.ToObject<T>();
			this.List_0.Add(item);
		}
	}

	// Token: 0x0600AEE9 RID: 44777 RVA: 0x001EC661 File Offset: 0x001EA861
	public IEnumerator<T> GetEnumerator()
	{
		return this.List_0.GetEnumerator();
	}

	// Token: 0x0600AEEA RID: 44778 RVA: 0x001EC673 File Offset: 0x001EA873
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x04008D9B RID: 36251
	[NonSerialized]
	public List<T> List_0 = new List<T>();
}
