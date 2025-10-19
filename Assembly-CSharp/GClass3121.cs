using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001909 RID: 6409
public class GClass3121 : ISerializer<StashGridClass>
{
	// Token: 0x0600C792 RID: 51090 RVA: 0x00551CB4 File Offset: 0x0054FEB4
	public StashGridClass Deserialize()
	{
		return new StashGridClass(this._name, this._props.cellsH, this._props.cellsV, this._props.cellsH == 0, this._props.cellsV == 0, this._props.filters, null, -1);
	}

	// Token: 0x0600C793 RID: 51091 RVA: 0x001FB960 File Offset: 0x001F9B60
	public object Serialize(StashGridClass grid)
	{
		this._name = grid.ID;
		this._props = new GClass3121.GClass3122
		{
			cellsH = grid.GridWidth,
			cellsV = (grid.CanStretchVertically ? grid.GridHeight : -1)
		};
		return this;
	}

	// Token: 0x04009C7F RID: 40063
	public string _name;

	// Token: 0x04009C80 RID: 40064
	public GClass3121.GClass3122 _props;

	// Token: 0x02003103 RID: 12547
	public class GClass3122
	{
		// Token: 0x040109B9 RID: 68025
		public int cellsH;

		// Token: 0x040109BA RID: 68026
		public int cellsV;

		// Token: 0x040109BB RID: 68027
		public int maxCount;

		// Token: 0x040109BC RID: 68028
		public int maxWeight;

		// Token: 0x040109BD RID: 68029
		public ItemFilter[] filters;
	}
}
