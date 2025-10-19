using System;
using System.Collections.Generic;

// Token: 0x02000BC1 RID: 3009
public class GClass1219 : GInterface114
{
	// Token: 0x17000D74 RID: 3444
	// (get) Token: 0x06005DD4 RID: 24020 RVA: 0x001B6B04 File Offset: 0x001B4D04
	public int NumCells
	{
		get
		{
			return this.List_0.Length;
		}
	}

	// Token: 0x06005DD5 RID: 24021 RVA: 0x001B6B0E File Offset: 0x001B4D0E
	public List<ushort> GetCellData(int index)
	{
		return this.List_0[index];
	}

	// Token: 0x06005DD6 RID: 24022 RVA: 0x001B6B18 File Offset: 0x001B4D18
	public List<int> GetPixelData(int index)
	{
		return this.List_1[index];
	}

	// Token: 0x17000D75 RID: 3445
	// (get) Token: 0x06005DD7 RID: 24023 RVA: 0x001B6B22 File Offset: 0x001B4D22
	public List<ushort>[] RawCells
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17000D76 RID: 3446
	// (get) Token: 0x06005DD8 RID: 24024 RVA: 0x001B6B2A File Offset: 0x001B4D2A
	public List<int>[] RawPixels
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x06005DD9 RID: 24025 RVA: 0x001B6B32 File Offset: 0x001B4D32
	public void DisposeAt(int cellIndex)
	{
		this.List_0[cellIndex].Clear();
		this.List_0[cellIndex] = null;
		this.List_1[cellIndex].Clear();
		this.List_1[cellIndex] = null;
	}

	// Token: 0x06005DDA RID: 24026 RVA: 0x001B6B60 File Offset: 0x001B4D60
	public GStruct109 GetSample(int cellIndex)
	{
		return new GStruct109(this.List_0[cellIndex], this.List_1[cellIndex]);
	}

	// Token: 0x06005DDB RID: 24027 RVA: 0x003F69F8 File Offset: 0x003F4BF8
	public GClass1219(int numCells)
	{
		this.List_0 = new List<ushort>[numCells];
		this.List_1 = new List<int>[numCells];
		for (int i = 0; i < this.List_0.Length; i++)
		{
			this.List_0[i] = new List<ushort>();
			this.List_1[i] = new List<int>();
		}
	}

	// Token: 0x06005DDC RID: 24028 RVA: 0x001B6B77 File Offset: 0x001B4D77
	public void Dispose()
	{
		this.List_1 = null;
		this.List_0 = null;
	}

	// Token: 0x06005DDD RID: 24029 RVA: 0x003F6A50 File Offset: 0x003F4C50
	public void Remap(GDelegate38 remapDelegate)
	{
		if (remapDelegate == null)
		{
			throw new ArgumentNullException("Remap delegate is null");
		}
		foreach (List<ushort> list in this.List_0)
		{
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					list[j] = remapDelegate(list[j]);
				}
			}
		}
	}

	// Token: 0x04005335 RID: 21301
	[NonSerialized]
	public List<ushort>[] List_0;

	// Token: 0x04005336 RID: 21302
	[NonSerialized]
	public List<int>[] List_1;
}
