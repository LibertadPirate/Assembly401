using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B13 RID: 6931
public class ExamineOperationClass : BaseInventoryOperationClass
{
	// Token: 0x0600D28B RID: 53899 RVA: 0x0056CDB8 File Offset: 0x0056AFB8
	public ExamineOperationClass(ushort id, TraderControllerClass controller, IInventoryProfileInfo profile, Item item) : base(id, controller)
	{
		this.Item_0 = item;
		this.IinventoryProfileInfo_0 = profile;
		this.ExamineTime = item.ExamineTime / (1f + profile.SkillsInfo.AttentionExamineValue);
		this.GeventArgs6_0 = new GEventArgs6(this.Item_0, this.ExamineTime, CommandStatus.Begin, controller);
		this.TraderControllerClass.RaiseExamineEvent(this.GeventArgs6_0);
	}

	// Token: 0x0600D28C RID: 53900 RVA: 0x0020309E File Offset: 0x0020129E
	public void FakeExecute(Callback callback)
	{
		this.TraderControllerClass.RunOperation(this, callback).HandleExceptions();
		this.TraderControllerClass.CallPlayerExamineEvent(this.GeventArgs6_0);
	}

	// Token: 0x0600D28D RID: 53901 RVA: 0x002030C3 File Offset: 0x002012C3
	public override void ExecuteInternal(Callback callback)
	{
		this.IinventoryProfileInfo_0.LearnInEncyclopedia(this.Item_0.TemplateId);
		this.IinventoryProfileInfo_0.Experience += this.Item_0.ExamineExperience;
		callback.Succeed();
	}

	// Token: 0x0600D28E RID: 53902 RVA: 0x002030FE File Offset: 0x002012FE
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1968
		{
			Operation = this,
			ItemId = this.Item_0.Id
		};
	}

	// Token: 0x0600D28F RID: 53903 RVA: 0x0056CE28 File Offset: 0x0056B028
	public override void Dispose()
	{
		this.GeventArgs6_0 = new GEventArgs6(this.Item_0, this.ExamineTime, base.CommandStatus_0, this.TraderControllerClass);
		this.TraderControllerClass.CallPlayerExamineEvent(this.GeventArgs6_0);
		this.TraderControllerClass.RaiseExamineEvent(this.GeventArgs6_0);
	}

	// Token: 0x0600D290 RID: 53904 RVA: 0x0056CE7C File Offset: 0x0056B07C
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		MongoID mongoId = this.Item_0.TemplateId;
		IItemOwner itemOwner = BaseInventoryOperationClass.smethod_1(this.Item_0.CurrentAddress, this.Item_0.OriginalAddress);
		if (itemOwner.OwnerType.IsPersonalizedOwner())
		{
			mongoId = this.Item_0.Id;
		}
		OwnerInfo fromOwner = BaseInventoryOperationClass.smethod_2(itemOwner, ownerId);
		return new ExamineOperationClass.ExamineCommand
		{
			FromOwner = fromOwner,
			Item = mongoId,
			ItemTemplate = this.Item_0.TemplateId
		};
	}

	// Token: 0x0400A2EA RID: 41706
	public readonly float ExamineTime;

	// Token: 0x0400A2EB RID: 41707
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2EC RID: 41708
	[NonSerialized]
	public IInventoryProfileInfo IinventoryProfileInfo_0;

	// Token: 0x0400A2ED RID: 41709
	[NonSerialized]
	public GEventArgs6 GeventArgs6_0;

	// Token: 0x02003211 RID: 12817
	[Serializable]
	public class ExamineCommand : GClass3472
	{
		// Token: 0x1700329A RID: 12954
		// (get) Token: 0x0601437F RID: 82815 RVA: 0x00253E4A File Offset: 0x0025204A
		// (set) Token: 0x06014380 RID: 82816 RVA: 0x00253E52 File Offset: 0x00252052
		[JsonIgnore]
		public string ItemTemplate { get; set; }

		// Token: 0x04010DA7 RID: 69031
		[JsonProperty("Action")]
		public string Action = "Examine";

		// Token: 0x04010DA8 RID: 69032
		[JsonProperty("item")]
		public string Item;
	}
}
