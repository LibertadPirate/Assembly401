using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020011F2 RID: 4594
public class GClass1991 : GClass1990
{
	// Token: 0x0600903D RID: 36925 RVA: 0x004AE000 File Offset: 0x004AC200
	public override GStruct152<BaseInventoryOperationClass> ToQuestOperation(Player player)
	{
		if (!player.IsInBufferZone)
		{
			return new GClass1522("Cant accept quest. Player not in buffer zone");
		}
		QuestClass questClass = player.AbstractQuestControllerClass.Quests.FirstOrDefault(new Func<QuestClass, bool>(this.method_0));
		if (questClass == null)
		{
			return new GClass1522(string.Format("Accept quest cant find quest with id {0}", this.QuestId));
		}
		return new GClass3520(base.OperationId, player.InventoryController, player.AbstractQuestControllerClass, questClass);
	}

	// Token: 0x0600903F RID: 36927 RVA: 0x001D8884 File Offset: 0x001D6A84
	[CompilerGenerated]
	public bool method_0(QuestClass q)
	{
		return q.Id.Equals(this.QuestId);
	}
}
