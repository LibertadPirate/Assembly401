using System;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B41 RID: 6977
public class GClass3528 : BaseInventoryOperationClass
{
	// Token: 0x0600D3B6 RID: 54198 RVA: 0x0020418A File Offset: 0x0020238A
	public GClass3528(ushort id, TraderControllerClass controller, Item item, int count) : base(id, controller)
	{
		this.Item_0 = item;
		this.Int_0 = count;
	}

	// Token: 0x0600D3B7 RID: 54199 RVA: 0x002041A3 File Offset: 0x002023A3
	public override void ExecuteInternal(Callback callback)
	{
		callback.Succeed();
	}

	// Token: 0x0600D3B8 RID: 54200 RVA: 0x002041AB File Offset: 0x002023AB
	public override void Dispose()
	{
	}

	// Token: 0x0600D3B9 RID: 54201 RVA: 0x002041AD File Offset: 0x002023AD
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException22(this);
	}

	// Token: 0x0600D3BA RID: 54202 RVA: 0x0056EF80 File Offset: 0x0056D180
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3528.EatCommand
		{
			Item = this.Item_0.Id,
			ToOwner = BaseInventoryOperationClass.smethod_2(this.Item_0.Parent.GetOwner(), ownerId),
			Count = this.Int_0,
			Time = EFTDateTimeClass.UtcNowUnixInt
		};
	}

	// Token: 0x0400A37E RID: 41854
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A37F RID: 41855
	[NonSerialized]
	public int Int_0;

	// Token: 0x0200323D RID: 12861
	[Serializable]
	public class EatCommand : GClass3473
	{
		// Token: 0x04010E3A RID: 69178
		[JsonProperty("Action")]
		public string Action = "Eat";

		// Token: 0x04010E3B RID: 69179
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010E3C RID: 69180
		[JsonProperty("count")]
		public int Count;

		// Token: 0x04010E3D RID: 69181
		[JsonProperty("time")]
		public int Time;
	}
}
