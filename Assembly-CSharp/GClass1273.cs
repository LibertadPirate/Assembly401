using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C5B RID: 3163
public class GClass1273<T> where T : GClass1258
{
	// Token: 0x060061BF RID: 25023 RVA: 0x001B9486 File Offset: 0x001B7686
	public GClass1273()
	{
		this.activeCellList = new List<T>();
		this.Dictionary_0 = new Dictionary<int, T>();
		this.List_0 = new List<T>();
	}

	// Token: 0x060061C0 RID: 25024 RVA: 0x001B94AF File Offset: 0x001B76AF
	public void AddCell(T cell)
	{
		this.Dictionary_0.Add(cell.CalculateHash(), cell);
		this.List_0.Add(cell);
	}

	// Token: 0x060061C1 RID: 25025 RVA: 0x001B94D4 File Offset: 0x001B76D4
	public bool GetCell(int hash, out T cell)
	{
		return this.Dictionary_0.TryGetValue(hash, out cell);
	}

	// Token: 0x060061C2 RID: 25026 RVA: 0x001B94E3 File Offset: 0x001B76E3
	public List<T> GetCellList()
	{
		return this.List_0;
	}

	// Token: 0x060061C3 RID: 25027 RVA: 0x001B94EB File Offset: 0x001B76EB
	public void GetCell(T cell)
	{
		this.Dictionary_0.Add(cell.CalculateHash(), cell);
		this.List_0.Add(cell);
	}

	// Token: 0x060061C4 RID: 25028 RVA: 0x001B9510 File Offset: 0x001B7710
	public bool IsActiveCellUpdateRequired(Vector3 position)
	{
		return this.CalculateActiveCells(position);
	}

	// Token: 0x060061C5 RID: 25029 RVA: 0x0040873C File Offset: 0x0040693C
	public bool CalculateActiveCells(Vector3 position)
	{
		bool result = false;
		foreach (T t in this.List_0)
		{
			if (t.cellBounds.Contains(position))
			{
				if (!t.isActive)
				{
					t.isActive = true;
					this.activeCellList.Add(t);
					result = true;
				}
			}
			else if (t.isActive)
			{
				t.isActive = false;
				GClass1274.ReleaseSPCell(t);
				this.activeCellList.Remove(t);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x04005747 RID: 22343
	public int cellRowAndCollumnCountPerTerrain;

	// Token: 0x04005748 RID: 22344
	public List<T> activeCellList;

	// Token: 0x04005749 RID: 22345
	[NonSerialized]
	public Dictionary<int, T> Dictionary_0;

	// Token: 0x0400574A RID: 22346
	[NonSerialized]
	public List<T> List_0;
}
