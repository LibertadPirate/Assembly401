using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000BC0 RID: 3008
public class GClass1218 : GInterface112
{
	// Token: 0x17000D73 RID: 3443
	// (get) Token: 0x06005DCA RID: 24010 RVA: 0x001B6AB7 File Offset: 0x001B4CB7
	public int Count
	{
		get
		{
			return this.Dictionary_0.Count;
		}
	}

	// Token: 0x06005DCB RID: 24011 RVA: 0x001B6AC4 File Offset: 0x001B4CC4
	public GClass1218()
	{
		this.Dictionary_0 = new Dictionary<ushort, int>();
	}

	// Token: 0x06005DCC RID: 24012 RVA: 0x003F686C File Offset: 0x003F4A6C
	public GClass1218(List<ushort> indices, List<int> pixels) : this()
	{
		for (int i = 0; i < indices.Count; i++)
		{
			this.Dictionary_0[indices[i]] = pixels[i];
		}
	}

	// Token: 0x06005DCD RID: 24013 RVA: 0x001B6AD7 File Offset: 0x001B4CD7
	public bool ContainsIndex(ushort index)
	{
		return this.Dictionary_0.ContainsKey(index);
	}

	// Token: 0x06005DCE RID: 24014 RVA: 0x003F68AC File Offset: 0x003F4AAC
	public int GetNumPixels(ushort index)
	{
		int result = 0;
		this.Dictionary_0.TryGetValue(index, out result);
		return result;
	}

	// Token: 0x06005DCF RID: 24015 RVA: 0x003F68CC File Offset: 0x003F4ACC
	public GClass1218(GStruct109 result) : this()
	{
		for (int i = 0; i < result.Indices.Count; i++)
		{
			this.Dictionary_0[result.Indices[i]] = result.Pixels[i];
		}
	}

	// Token: 0x06005DD0 RID: 24016 RVA: 0x003F6918 File Offset: 0x003F4B18
	public void UnionWith(GStruct109 result)
	{
		for (int i = 0; i < result.Indices.Count; i++)
		{
			ushort key = result.Indices[i];
			if (this.Dictionary_0.ContainsKey(key))
			{
				this.Dictionary_0[key] = Mathf.Max(this.Dictionary_0[key], result.Pixels[i]);
			}
			else
			{
				this.Dictionary_0[key] = result.Pixels[i];
			}
		}
	}

	// Token: 0x06005DD1 RID: 24017 RVA: 0x001B6AE5 File Offset: 0x001B4CE5
	public ushort[] ToIndexArray()
	{
		return this.Dictionary_0.Keys.ToArray<ushort>();
	}

	// Token: 0x06005DD2 RID: 24018 RVA: 0x003F699C File Offset: 0x003F4B9C
	public List<KeyValuePair<ushort, int>> ToSamplesArray()
	{
		List<KeyValuePair<ushort, int>> list = new List<KeyValuePair<ushort, int>>();
		foreach (KeyValuePair<ushort, int> item in this.Dictionary_0)
		{
			list.Add(item);
		}
		return list;
	}

	// Token: 0x06005DD3 RID: 24019 RVA: 0x001B6AF7 File Offset: 0x001B4CF7
	public void Clear()
	{
		this.Dictionary_0.Clear();
	}

	// Token: 0x04005334 RID: 21300
	[NonSerialized]
	public Dictionary<ushort, int> Dictionary_0;
}
