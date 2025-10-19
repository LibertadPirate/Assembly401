using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B29 RID: 6953
public class GClass3497 : GClass3475<GClass3534>
{
	// Token: 0x0600D31C RID: 54044 RVA: 0x002038B6 File Offset: 0x00201AB6
	public GClass3497(ushort id, TraderControllerClass controller, GClass3534 tagResult) : base(id, controller, tagResult)
	{
		this.Item_0 = tagResult.Item;
		this.EitemPinLockState_0 = tagResult.State;
	}

	// Token: 0x0600D31D RID: 54045 RVA: 0x002038D9 File Offset: 0x00201AD9
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D31E RID: 54046 RVA: 0x002038E6 File Offset: 0x00201AE6
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException22(this);
	}

	// Token: 0x0600D31F RID: 54047 RVA: 0x002038EE File Offset: 0x00201AEE
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3497.Class2499(this.Item_0, this.EitemPinLockState_0, ownerId);
	}

	// Token: 0x0400A32D RID: 41773
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A32E RID: 41774
	[NonSerialized]
	public EItemPinLockState EitemPinLockState_0;

	// Token: 0x02003221 RID: 12833
	public class Class2499 : GClass3472
	{
		// Token: 0x1700329D RID: 12957
		// (get) Token: 0x0601439E RID: 82846 RVA: 0x00253FE7 File Offset: 0x002521E7
		[JsonProperty("Action")]
		public string Action
		{
			get
			{
				return "PinLock";
			}
		}

		// Token: 0x0601439F RID: 82847 RVA: 0x00253FEE File Offset: 0x002521EE
		public Class2499(Item item, EItemPinLockState state, string ownerId)
		{
			this.ItemId = item.Id;
			this.State = state;
			this.FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(item.Parent, item.OriginalAddress), ownerId);
		}

		// Token: 0x04010DDA RID: 69082
		[JsonProperty("Item")]
		public readonly MongoID ItemId;

		// Token: 0x04010DDB RID: 69083
		[JsonProperty("State")]
		public readonly EItemPinLockState State;
	}
}
