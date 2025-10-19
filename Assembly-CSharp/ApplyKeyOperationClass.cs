using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B02 RID: 6914
public class ApplyKeyOperationClass : GClass3475<GClass3427>
{
	// Token: 0x0600D24B RID: 53835 RVA: 0x0056C5C8 File Offset: 0x0056A7C8
	public ApplyKeyOperationClass(ushort id, TraderControllerClass controller, GClass3427 applyKeyResult) : base(id, controller, applyKeyResult)
	{
		this.KeyComponent_0 = applyKeyResult.Key;
		this.ItemAddress_0 = this.KeyComponent_0.Item.Parent;
		this.LockableComponent_0 = applyKeyResult.Lockable;
		this.ItemAddress_1 = this.LockableComponent_0.Item.Parent;
	}

	// Token: 0x0600D24C RID: 53836 RVA: 0x0056C624 File Offset: 0x0056A824
	public override Task<IResult> ExecuteInternal()
	{
		ApplyKeyOperationClass.Struct908 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.ApplyKeyOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ApplyKeyOperationClass.Struct908>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D24D RID: 53837 RVA: 0x00202B5A File Offset: 0x00200D5A
	public override BaseDescriptorClass ToDescriptor()
	{
		return new ApplyKeyDescriptorClass
		{
			Operation = this,
			ItemId = this.KeyComponent_0.Item.Id,
			TargetItemId = this.LockableComponent_0.Item.Id
		};
	}

	// Token: 0x0600D24E RID: 53838 RVA: 0x0056C668 File Offset: 0x0056A868
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new ApplyKeyOperationClass.ApplyCommand
		{
			Item = this.KeyComponent_0.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(this.ItemAddress_0.GetOwner(), ownerId),
			ToOwner = BaseInventoryOperationClass.smethod_2(this.ItemAddress_1.GetOwner(), ownerId),
			Target = this.LockableComponent_0.Item.Id
		};
	}

	// Token: 0x0400A2BE RID: 41662
	[NonSerialized]
	public KeyComponent KeyComponent_0;

	// Token: 0x0400A2BF RID: 41663
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A2C0 RID: 41664
	[NonSerialized]
	public LockableComponent LockableComponent_0;

	// Token: 0x0400A2C1 RID: 41665
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x02003207 RID: 12807
	[Serializable]
	public class ApplyCommand : GClass3473
	{
		// Token: 0x04010D88 RID: 69000
		[JsonProperty("Action")]
		public string Action = "Apply";

		// Token: 0x04010D89 RID: 69001
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010D8A RID: 69002
		[JsonProperty("target")]
		public string Target;
	}
}
