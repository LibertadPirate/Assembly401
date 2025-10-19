using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;

// Token: 0x020011EA RID: 4586
public class GClass2273
{
	// Token: 0x06008FFA RID: 36858 RVA: 0x004ACFD8 File Offset: 0x004AB1D8
	public GClass2273(GClass2638<int> itemsToPayData)
	{
		foreach (KeyValuePair<string, int> keyValuePair in itemsToPayData)
		{
			string text;
			int num;
			keyValuePair.Deconstruct(out text, out num);
			string key = text;
			int value = num;
			this.Dictionary_0.Add(key, value);
		}
	}

	// Token: 0x06008FFB RID: 36859 RVA: 0x004AD068 File Offset: 0x004AB268
	public Task<bool> TryToPay(IEnumerable<Item> availableItems, TraderControllerClass itemController)
	{
		GClass2273.Struct335 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass2273_0 = this;
		@struct.availableItems = availableItems;
		@struct.itemController = itemController;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2273.Struct335>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040078E4 RID: 30948
	[NonSerialized]
	public Dictionary<string, int> Dictionary_0 = new Dictionary<string, int>();

	// Token: 0x040078E5 RID: 30949
	[NonSerialized]
	public Dictionary<string, int> Dictionary_1 = new Dictionary<string, int>();

	// Token: 0x040078E6 RID: 30950
	[NonSerialized]
	public List<GStruct153> List_0 = new List<GStruct153>();
}
