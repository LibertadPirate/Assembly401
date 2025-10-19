using System;
using System.Collections.Generic;

// Token: 0x02000BAB RID: 2987
public class GClass1207 : GInterface114
{
	// Token: 0x17000D58 RID: 3416
	// (get) Token: 0x06005D3F RID: 23871 RVA: 0x001B66C1 File Offset: 0x001B48C1
	public int NumCells
	{
		get
		{
			return this.List_0.Length;
		}
	}

	// Token: 0x06005D40 RID: 23872 RVA: 0x001B66CB File Offset: 0x001B48CB
	public List<ushort> GetCellData(int index)
	{
		return this.List_0[index];
	}

	// Token: 0x06005D41 RID: 23873 RVA: 0x001B66D5 File Offset: 0x001B48D5
	public List<int> GetPixelData(int index)
	{
		return null;
	}

	// Token: 0x17000D59 RID: 3417
	// (get) Token: 0x06005D42 RID: 23874 RVA: 0x001B66D8 File Offset: 0x001B48D8
	public List<ushort>[] RawCells
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17000D5A RID: 3418
	// (get) Token: 0x06005D43 RID: 23875 RVA: 0x001B66E0 File Offset: 0x001B48E0
	public List<int>[] RawPixels
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06005D44 RID: 23876 RVA: 0x001B66E3 File Offset: 0x001B48E3
	public void DisposeAt(int cellIndex)
	{
		this.List_0[cellIndex].Clear();
		this.List_0[cellIndex] = null;
	}

	// Token: 0x06005D45 RID: 23877 RVA: 0x001B66FB File Offset: 0x001B48FB
	public GStruct109 GetSample(int cellIndex)
	{
		return new GStruct109(this.List_0[cellIndex], GStruct109.Empty);
	}

	// Token: 0x06005D46 RID: 23878 RVA: 0x003F57F8 File Offset: 0x003F39F8
	public GClass1207(int numCells)
	{
		this.List_0 = new List<ushort>[numCells];
		for (int i = 0; i < this.List_0.Length; i++)
		{
			this.List_0[i] = new List<ushort>();
		}
	}

	// Token: 0x06005D47 RID: 23879 RVA: 0x001B670F File Offset: 0x001B490F
	public void Dispose()
	{
		this.List_0 = null;
	}

	// Token: 0x06005D48 RID: 23880 RVA: 0x003F5838 File Offset: 0x003F3A38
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

	// Token: 0x040052E3 RID: 21219
	public static readonly List<int> EmptyPixelList = new List<int>();

	// Token: 0x040052E4 RID: 21220
	[NonSerialized]
	public List<ushort>[] List_0;
}
