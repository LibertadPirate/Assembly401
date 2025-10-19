using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020011F3 RID: 4595
public class GClass1992 : GClass1990
{
	// Token: 0x06009040 RID: 36928 RVA: 0x004AE084 File Offset: 0x004AC284
	public override GStruct152<BaseInventoryOperationClass> ToQuestOperation(Player player)
	{
		if (!player.IsInBufferZone)
		{
			return new GClass1522("Cant finish quest. Player not in buffer zone");
		}
		QuestClass questClass = player.AbstractQuestControllerClass.Quests.FirstOrDefault(new Func<QuestClass, bool>(this.method_0));
		if (questClass == null)
		{
			return new GClass1522(string.Format("Accept quest cant find quest with id {0}", this.QuestId));
		}
		return new GClass3521(base.OperationId, player.InventoryController, player.AbstractQuestControllerClass, questClass);
	}

	// Token: 0x06009042 RID: 36930 RVA: 0x001D88A4 File Offset: 0x001D6AA4
	[CompilerGenerated]
	public bool method_0(QuestClass q)
	{
		return q.Id.Equals(this.QuestId);
	}
}
