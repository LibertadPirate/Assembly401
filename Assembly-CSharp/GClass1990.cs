using System;
using EFT;

// Token: 0x020011F1 RID: 4593
public abstract class GClass1990 : BaseDescriptorClass
{
	// Token: 0x0600903A RID: 36922 RVA: 0x004ADF94 File Offset: 0x004AC194
	public sealed override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		Player player2 = player as Player;
		if (player2 == null)
		{
			throw new Exception(string.Concat(new string[]
			{
				"QuestOperations require real players. Current player: ",
				player.GetType().Name,
				", ProfileId: ",
				player.ProfileId,
				", Name: ",
				player.Profile.Nickname
			}));
		}
		return this.ToQuestOperation(player2);
	}

	// Token: 0x0600903B RID: 36923
	public abstract GStruct152<BaseInventoryOperationClass> ToQuestOperation(Player player);

	// Token: 0x0600903C RID: 36924 RVA: 0x001D8874 File Offset: 0x001D6A74
	public GClass1990()
	{
	}

	// Token: 0x0400790D RID: 30989
	public MongoID QuestId;
}
