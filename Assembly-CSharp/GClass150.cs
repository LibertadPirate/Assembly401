using System;
using EFT;

// Token: 0x02000354 RID: 852
public abstract class GClass150 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001B46 RID: 6982 RVA: 0x002DDED4 File Offset: 0x002DC0D4
	public static int? GetPlaceId(BotOwner owner)
	{
		if (owner.BotFollower.HaveBoss && owner.BotFollower.BossToFollow.IsAlive)
		{
			BotOwner botOwner = owner.BotFollower.BossToFollow.Player().AIData.BotOwner;
			int? result;
			if (botOwner.Memory.CurCustomCoverPoint != null)
			{
				result = new int?(botOwner.Memory.CurCustomCoverPoint.PlaceId);
			}
			else
			{
				AIPlaceInfo placeInfo = botOwner.AIData.PlaceInfo;
				result = ((placeInfo != null) ? new int?(placeInfo.AreaId) : null);
			}
			return result;
		}
		if (owner.AIData.PlaceInfo != null)
		{
			return new int?(owner.AIData.PlaceInfo.AreaId);
		}
		return null;
	}

	// Token: 0x06001B47 RID: 6983 RVA: 0x002DDF9C File Offset: 0x002DC19C
	public static void UpdatePlaceInfo(BotOwner owner, CoverSearchData data)
	{
		if (owner.BotFollower.HaveBoss)
		{
			BotOwner botOwner = owner.BotFollower.BossToFollow.Player().AIData.BotOwner;
			int? placeInfo;
			if (botOwner.Memory.CurCustomCoverPoint != null)
			{
				placeInfo = new int?(botOwner.Memory.CurCustomCoverPoint.PlaceId);
			}
			else
			{
				placeInfo = new int?(botOwner.AIData.PlaceInfo.AreaId);
			}
			data.PlaceInfo = placeInfo;
			return;
		}
		if (owner.AIData.PlaceInfo != null)
		{
			data.PlaceInfo = new int?(owner.AIData.PlaceInfo.AreaId);
		}
	}

	// Token: 0x06001B48 RID: 6984 RVA: 0x00188E81 File Offset: 0x00187081
	public GClass150(BotOwner bot, int priority) : base(bot, priority)
	{
	}
}
