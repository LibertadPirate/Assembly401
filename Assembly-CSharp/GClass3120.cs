using System;
using System.Collections;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001908 RID: 6408
public class GClass3120 : IEnumerable<KeyValuePair<Item, LocationInGrid>>, IEnumerable
{
	// Token: 0x17002064 RID: 8292
	public LocationInGrid this[Item item]
	{
		get
		{
			return this.Dictionary_0[item];
		}
	}

	// Token: 0x17002065 RID: 8293
	// (get) Token: 0x0600C787 RID: 51079 RVA: 0x001FB8F3 File Offset: 0x001F9AF3
	public Dictionary<Item, LocationInGrid>.KeyCollection Keys
	{
		get
		{
			return this.Dictionary_0.Keys;
		}
	}

	// Token: 0x17002066 RID: 8294
	// (get) Token: 0x0600C788 RID: 51080 RVA: 0x001FB900 File Offset: 0x001F9B00
	public Dictionary<Item, LocationInGrid>.ValueCollection Values
	{
		get
		{
			return this.Dictionary_0.Values;
		}
	}

	// Token: 0x17002067 RID: 8295
	// (get) Token: 0x0600C789 RID: 51081 RVA: 0x001FB90D File Offset: 0x001F9B0D
	public int Count
	{
		get
		{
			return this.Dictionary_0.Count;
		}
	}

	// Token: 0x0600C78A RID: 51082 RVA: 0x00551B04 File Offset: 0x0054FD04
	public virtual void Add(Item item, StashGridClass grid, LocationInGrid location)
	{
		if (item.CurrentAddress != null)
		{
			throw new GException16(string.Format("Trying to add {0} to {1} when it is already in {2}", item, grid, item.Parent));
		}
		this.Dictionary_0[item] = location;
		this.List_0.Add(item);
		item.CurrentAddress = grid.CreateItemAddress(location);
	}

	// Token: 0x0600C78B RID: 51083 RVA: 0x00551B58 File Offset: 0x0054FD58
	public virtual void Remove(Item item, StashGridClass grid)
	{
		GClass3393 gclass = item.Parent as GClass3393;
		if (gclass == null || gclass.Grid != grid)
		{
			throw new GException16(string.Format("Trying to remove {0} from {1} when it really is in {2}", item, grid, item.Parent));
		}
		this.Dictionary_0.Remove(item);
		this.List_0.Remove(item);
		item.CurrentAddress = null;
	}

	// Token: 0x0600C78C RID: 51084 RVA: 0x001FB91A File Offset: 0x001F9B1A
	public bool ContainsKey(Item item)
	{
		return this.Dictionary_0.ContainsKey(item);
	}

	// Token: 0x0600C78D RID: 51085 RVA: 0x00551BB8 File Offset: 0x0054FDB8
	public bool TryFindItem(string itemId, out Item item)
	{
		foreach (Item item2 in this.List_0)
		{
			if (item2.Id == itemId)
			{
				item = item2;
				return true;
			}
			GClass3248 gclass = item2 as GClass3248;
			if (gclass != null && gclass.TryFindItem(itemId, out item))
			{
				return true;
			}
		}
		item = null;
		return false;
	}

	// Token: 0x0600C78E RID: 51086 RVA: 0x00551C38 File Offset: 0x0054FE38
	public bool TryFindItem(Func<Item, bool> predicate, out Item result)
	{
		result = null;
		foreach (Item item in this.List_0)
		{
			if (predicate(item))
			{
				result = item;
				return true;
			}
			GClass3248 gclass = item as GClass3248;
			if (gclass != null && gclass.TryFindItem(predicate, out result))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600C78F RID: 51087 RVA: 0x001FB928 File Offset: 0x001F9B28
	public IEnumerator<KeyValuePair<Item, LocationInGrid>> GetEnumerator()
	{
		return this.Dictionary_0.GetEnumerator();
	}

	// Token: 0x0600C790 RID: 51088 RVA: 0x001FB93A File Offset: 0x001F9B3A
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x04009C7D RID: 40061
	[NonSerialized]
	public Dictionary<Item, LocationInGrid> Dictionary_0 = new Dictionary<Item, LocationInGrid>();

	// Token: 0x04009C7E RID: 40062
	[NonSerialized]
	public List<Item> List_0 = new List<Item>();
}
