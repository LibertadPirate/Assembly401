using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000BA9 RID: 2985
public class GClass1205 : GInterface112
{
	// Token: 0x06005D31 RID: 23857 RVA: 0x001B6617 File Offset: 0x001B4817
	public GClass1205()
	{
		this.HashSet_0 = new HashSet<ushort>();
	}

	// Token: 0x06005D32 RID: 23858 RVA: 0x001B662A File Offset: 0x001B482A
	public GClass1205(List<ushort> indices, List<int> pixels) : this()
	{
		this.HashSet_0.UnionWith(indices);
	}

	// Token: 0x06005D33 RID: 23859 RVA: 0x001B663E File Offset: 0x001B483E
	public GClass1205(GStruct109 result) : this()
	{
		this.HashSet_0.UnionWith(result.Indices);
	}

	// Token: 0x17000D57 RID: 3415
	// (get) Token: 0x06005D34 RID: 23860 RVA: 0x001B6657 File Offset: 0x001B4857
	public int Count
	{
		get
		{
			return this.HashSet_0.Count;
		}
	}

	// Token: 0x06005D35 RID: 23861 RVA: 0x001B6664 File Offset: 0x001B4864
	public void Clear()
	{
		this.HashSet_0.Clear();
	}

	// Token: 0x06005D36 RID: 23862 RVA: 0x001B6671 File Offset: 0x001B4871
	public bool ContainsIndex(ushort index)
	{
		return this.HashSet_0.Contains(index);
	}

	// Token: 0x06005D37 RID: 23863 RVA: 0x001B667F File Offset: 0x001B487F
	public int GetNumPixels(ushort index)
	{
		return 0;
	}

	// Token: 0x06005D38 RID: 23864 RVA: 0x001B6682 File Offset: 0x001B4882
	public ushort[] ToIndexArray()
	{
		return this.HashSet_0.ToArray<ushort>();
	}

	// Token: 0x06005D39 RID: 23865 RVA: 0x003F5794 File Offset: 0x003F3994
	public List<KeyValuePair<ushort, int>> ToSamplesArray()
	{
		List<KeyValuePair<ushort, int>> list = new List<KeyValuePair<ushort, int>>();
		foreach (ushort key in this.HashSet_0)
		{
			list.Add(new KeyValuePair<ushort, int>(key, 0));
		}
		return list;
	}

	// Token: 0x06005D3A RID: 23866 RVA: 0x001B668F File Offset: 0x001B488F
	public void UnionWith(GStruct109 result)
	{
		this.HashSet_0.UnionWith(result.Indices);
	}

	// Token: 0x040052E2 RID: 21218
	[NonSerialized]
	public HashSet<ushort> HashSet_0;
}
