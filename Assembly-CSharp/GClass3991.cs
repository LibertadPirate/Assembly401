using System;
using System.Collections;
using System.Collections.Generic;
using EFT;

// Token: 0x02002116 RID: 8470
public class GClass3991 : IReadOnlyDictionary<MongoID, float>, IEnumerable<KeyValuePair<MongoID, float>>, IEnumerable, IReadOnlyCollection<KeyValuePair<MongoID, float>>
{
	// Token: 0x17002BC9 RID: 11209
	// (get) Token: 0x060108BB RID: 67771 RVA: 0x0022C3F2 File Offset: 0x0022A5F2
	public static GClass3991 Instance
	{
		get
		{
			return GClass3991.Lazy_0.Value;
		}
	}

	// Token: 0x17002BCA RID: 11210
	// (get) Token: 0x060108BC RID: 67772 RVA: 0x0022C3FE File Offset: 0x0022A5FE
	public int Count
	{
		get
		{
			return this.Data.Count;
		}
	}

	// Token: 0x17002BCB RID: 11211
	// (get) Token: 0x060108BD RID: 67773 RVA: 0x0022C40B File Offset: 0x0022A60B
	public IEnumerable<MongoID> Keys
	{
		get
		{
			return this.Data.Keys;
		}
	}

	// Token: 0x17002BCC RID: 11212
	// (get) Token: 0x060108BE RID: 67774 RVA: 0x0022C418 File Offset: 0x0022A618
	public IEnumerable<float> Values
	{
		get
		{
			return this.Data.Values;
		}
	}

	// Token: 0x17002BCD RID: 11213
	public float this[MongoID key]
	{
		get
		{
			return this.Data[key];
		}
	}

	// Token: 0x060108C0 RID: 67776 RVA: 0x0022C433 File Offset: 0x0022A633
	public IEnumerator<KeyValuePair<MongoID, float>> GetEnumerator()
	{
		return this.Data.GetEnumerator();
	}

	// Token: 0x060108C1 RID: 67777 RVA: 0x0022C445 File Offset: 0x0022A645
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060108C2 RID: 67778 RVA: 0x0022C44D File Offset: 0x0022A64D
	public bool ContainsKey(MongoID key)
	{
		return this.Data.ContainsKey(key);
	}

	// Token: 0x060108C3 RID: 67779 RVA: 0x0022C45B File Offset: 0x0022A65B
	public bool TryGetValue(MongoID key, out float value)
	{
		return this.Data.TryGetValue(key, out value);
	}

	// Token: 0x0400CBB4 RID: 52148
	[NonSerialized]
	public static Lazy<GClass3991> Lazy_0 = new Lazy<GClass3991>();

	// Token: 0x0400CBB5 RID: 52149
	public Dictionary<MongoID, float> Data = new Dictionary<MongoID, float>();
}
