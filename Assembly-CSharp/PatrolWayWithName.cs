using System;
using EFT;

// Token: 0x02000502 RID: 1282
public class PatrolWayWithName : PatrolWay
{
	// Token: 0x06002A64 RID: 10852 RVA: 0x00192D18 File Offset: 0x00190F18
	public override bool Suitable(BotOwner bot, IGetProfileData data)
	{
		return bot.PatrollingData.PointChooser.IsWaySuitableByNameId(this.NameId);
	}

	// Token: 0x06002A65 RID: 10853 RVA: 0x00192D30 File Offset: 0x00190F30
	public override string SuitableData()
	{
		return "NameId:" + this.NameId;
	}

	// Token: 0x040021CF RID: 8655
	public string NameId;
}
