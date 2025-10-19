using System;
using EFT.InventoryLogic;

// Token: 0x02001A7E RID: 6782
public abstract class GClass3393 : ItemAddress
{
	// Token: 0x17002339 RID: 9017
	// (get) Token: 0x0600CF4D RID: 53069 RVA: 0x0020066F File Offset: 0x001FE86F
	public override string ContainerName
	{
		get
		{
			return this.Grid.ID;
		}
	}

	// Token: 0x0600CF4E RID: 53070 RVA: 0x005638A4 File Offset: 0x00561AA4
	public GClass3393(StashGridClass grid, LocationInGrid locationInGrid) : base(grid)
	{
		this.Grid = grid;
		this.LocationInGrid = locationInGrid;
		int hashCode = this.LocationInGrid.GetHashCode();
		this.Int_0 = 391 + grid.GetHashCode() * 23 + hashCode;
		this.Int_1 = 6047 + base.GetHashSum() + hashCode;
	}

	// Token: 0x0600CF4F RID: 53071 RVA: 0x0020067C File Offset: 0x001FE87C
	public override GStruct156<int> GetMaxAddCount(Item item)
	{
		return item.StackObjectsCount;
	}

	// Token: 0x0600CF50 RID: 53072 RVA: 0x00200689 File Offset: 0x001FE889
	public override GStruct154<GClass3414> Add(Item item, bool simulate)
	{
		return this.Grid.Add(item, this.LocationInGrid, simulate).Cast<GClass3415, GClass3414>();
	}

	// Token: 0x0600CF51 RID: 53073 RVA: 0x002006A3 File Offset: 0x001FE8A3
	public override GStruct154<GClass3414> AddWithoutRestrictions(Item item)
	{
		return this.Grid.AddItemWithoutRestrictions(item, this.LocationInGrid).Cast<GClass3415, GClass3414>();
	}

	// Token: 0x0600CF52 RID: 53074 RVA: 0x002006BC File Offset: 0x001FE8BC
	public override GStruct154<GClass3413> Remove(Item item, bool simulate)
	{
		return this.Grid.Remove(item, simulate);
	}

	// Token: 0x0600CF53 RID: 53075 RVA: 0x002006CB File Offset: 0x001FE8CB
	public override GStruct154<GClass3413> RemoveWithoutRestrictions(Item item)
	{
		return this.Grid.RemoveWithoutRestrictions(item);
	}

	// Token: 0x0600CF54 RID: 53076 RVA: 0x002006D9 File Offset: 0x001FE8D9
	public override GClass1950 ToDescriptor()
	{
		return new GClass1954(GClass2061.FromContainer(this.Container), this.LocationInGrid);
	}

	// Token: 0x0600CF55 RID: 53077 RVA: 0x002006F1 File Offset: 0x001FE8F1
	public override string ToString()
	{
		StashGridClass grid = this.Grid;
		string str = (grid != null) ? grid.ToString() : null;
		string str2 = " at ";
		LocationInGrid locationInGrid = this.LocationInGrid;
		return str + str2 + ((locationInGrid != null) ? locationInGrid.ToString() : null);
	}

	// Token: 0x0600CF56 RID: 53078 RVA: 0x00563900 File Offset: 0x00561B00
	public override bool Equals(object obj)
	{
		if (this != obj)
		{
			GClass3393 gclass = obj as GClass3393;
			return gclass != null && this.Container == gclass.Container && this.LocationInGrid == gclass.LocationInGrid;
		}
		return true;
	}

	// Token: 0x0600CF57 RID: 53079 RVA: 0x00200721 File Offset: 0x001FE921
	public override int GetHashCode()
	{
		return this.Int_0;
	}

	// Token: 0x0600CF58 RID: 53080 RVA: 0x00200729 File Offset: 0x001FE929
	public override int GetHashSum()
	{
		return this.Int_1;
	}

	// Token: 0x0400A15A RID: 41306
	public readonly LocationInGrid LocationInGrid;

	// Token: 0x0400A15B RID: 41307
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A15C RID: 41308
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400A15D RID: 41309
	public readonly StashGridClass Grid;
}
