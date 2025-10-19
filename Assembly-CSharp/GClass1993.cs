using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x020011F4 RID: 4596
public class GClass1993 : GClass1990
{
	// Token: 0x06009043 RID: 36931 RVA: 0x004AE108 File Offset: 0x004AC308
	public override GStruct152<BaseInventoryOperationClass> ToQuestOperation(Player player)
	{
		GClass1993.Class1456 @class = new GClass1993.Class1456();
		@class.gclass1993_0 = this;
		@class.player = player;
		if (!@class.player.IsInBufferZone)
		{
			return new GClass1522("Cant handover item. Player not in buffer zone");
		}
		QuestClass questClass = @class.player.AbstractQuestControllerClass.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
		if (questClass == null)
		{
			return new GClass1522(string.Format("Handover cant find quest with id {0}", this.QuestId));
		}
		Condition condition = questClass.GetCondition(this.ConditionId);
		ConditionItem condition2 = condition as ConditionItem;
		if (condition == null)
		{
			return new GClass1522(string.Format("Handover cant find condition {0}", this.ConditionId));
		}
		Item[] items;
		GStruct152<BaseInventoryOperationClass> result;
		try
		{
			items = this.ItemIds.Select(new Func<MongoID, Item>(@class.method_1)).ToArray<Item>();
			goto IL_E2;
		}
		catch (GException16)
		{
			result = new GClass1522("Quest handover cant find items");
		}
		return result;
		IL_E2:
		return new GClass3522(base.OperationId, questClass, items, condition2, @class.player.InventoryController, @class.player.AbstractQuestControllerClass);
	}

	// Token: 0x0400790E RID: 30990
	public MongoID[] ItemIds;

	// Token: 0x0400790F RID: 30991
	public MongoID ConditionId;

	// Token: 0x02002A78 RID: 10872
	[CompilerGenerated]
	public class Class1456
	{
		// Token: 0x06012A36 RID: 76342 RVA: 0x00242D0B File Offset: 0x00240F0B
		public bool method_0(QuestClass q)
		{
			return q.Id.Equals(this.gclass1993_0.QuestId);
		}

		// Token: 0x06012A37 RID: 76343 RVA: 0x00242D28 File Offset: 0x00240F28
		public Item method_1(MongoID id)
		{
			return this.player.InventoryController.FindItem<Item>(id);
		}

		// Token: 0x0400F151 RID: 61777
		public GClass1993 gclass1993_0;

		// Token: 0x0400F152 RID: 61778
		public Player player;
	}
}
