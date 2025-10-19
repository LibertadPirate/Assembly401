using System;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B42 RID: 6978
public class GClass3529 : BaseInventoryOperationClass
{
	// Token: 0x0600D3BB RID: 54203 RVA: 0x002041B5 File Offset: 0x002023B5
	public GClass3529(ushort id, TraderControllerClass controller, Item item, EBodyPart bodyPart, int count) : base(id, controller)
	{
		this.Item_0 = item;
		this.EbodyPart_0 = bodyPart;
		this.Int_0 = count;
	}

	// Token: 0x0600D3BC RID: 54204 RVA: 0x002041D6 File Offset: 0x002023D6
	public override void ExecuteInternal(Callback callback)
	{
		callback.Succeed();
	}

	// Token: 0x0600D3BD RID: 54205 RVA: 0x002041DE File Offset: 0x002023DE
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException22(this);
	}

	// Token: 0x0600D3BE RID: 54206 RVA: 0x002041E6 File Offset: 0x002023E6
	public override void Dispose()
	{
	}

	// Token: 0x0600D3BF RID: 54207 RVA: 0x0056EFD8 File Offset: 0x0056D1D8
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3529.HealCommand
		{
			Item = this.Item_0.Id,
			ToOwner = BaseInventoryOperationClass.smethod_2(this.Item_0.Parent.GetOwner(), ownerId),
			Part = this.EbodyPart_0,
			Count = this.Int_0,
			Time = EFTDateTimeClass.UtcNowUnixInt
		};
	}

	// Token: 0x0400A380 RID: 41856
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A381 RID: 41857
	[NonSerialized]
	public EBodyPart EbodyPart_0;

	// Token: 0x0400A382 RID: 41858
	[NonSerialized]
	public int Int_0;

	// Token: 0x0200323E RID: 12862
	[Serializable]
	public class HealCommand : GClass3473
	{
		// Token: 0x04010E3E RID: 69182
		[JsonProperty("Action")]
		public string Action = "Heal";

		// Token: 0x04010E3F RID: 69183
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010E40 RID: 69184
		[JsonProperty("part")]
		public EBodyPart Part;

		// Token: 0x04010E41 RID: 69185
		[JsonProperty("count")]
		public int Count;

		// Token: 0x04010E42 RID: 69186
		[JsonProperty("time")]
		public int Time;
	}
}
