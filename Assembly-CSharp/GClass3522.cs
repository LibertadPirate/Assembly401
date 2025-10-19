using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02001B39 RID: 6969
public class GClass3522 : GClass3519
{
	// Token: 0x0600D385 RID: 54149 RVA: 0x00203E5C File Offset: 0x0020205C
	public GClass3522(ushort id, QuestClass quest, Item[] items, ConditionItem condition, TraderControllerClass itemController, AbstractQuestControllerClass questController) : base(id, itemController, questController, quest)
	{
		this.Item_0 = items;
		this.ConditionItem_0 = condition;
	}

	// Token: 0x0600D386 RID: 54150 RVA: 0x00203E79 File Offset: 0x00202079
	public override Task<IResult> ExecuteAsync()
	{
		return this.AbstractQuestControllerClass.HandoverItem(this.QuestClass, this.ConditionItem_0, this.Item_0, false);
	}

	// Token: 0x0600D387 RID: 54151 RVA: 0x0056EA10 File Offset: 0x0056CC10
	public override BaseDescriptorClass ToDescriptor()
	{
		GClass1993 gclass = new GClass1993();
		gclass.Operation = this;
		gclass.QuestId = this.QuestClass.Id;
		gclass.ConditionId = this.ConditionItem_0.id;
		gclass.ItemIds = this.Item_0.Select(new Func<Item, MongoID>(GClass3522.Class2510.class2510_0.method_0)).ToArray<MongoID>();
		return gclass;
	}

	// Token: 0x0600D388 RID: 54152 RVA: 0x00203E99 File Offset: 0x00202099
	public override void Dispose()
	{
	}

	// Token: 0x0400A366 RID: 41830
	[NonSerialized]
	public ConditionItem ConditionItem_0;

	// Token: 0x0400A367 RID: 41831
	[NonSerialized]
	public Item[] Item_0;

	// Token: 0x02003232 RID: 12850
	[CompilerGenerated]
	[Serializable]
	public class Class2510
	{
		// Token: 0x060143BC RID: 82876 RVA: 0x00254165 File Offset: 0x00252365
		public MongoID method_0(Item item)
		{
			return new MongoID(item.Id);
		}

		// Token: 0x04010E1A RID: 69146
		public static readonly GClass3522.Class2510 class2510_0 = new GClass3522.Class2510();

		// Token: 0x04010E1B RID: 69147
		public static Func<Item, MongoID> func_0;
	}
}
