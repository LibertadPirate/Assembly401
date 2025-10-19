using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003AE RID: 942
public class GClass472 : BotEnemiesController
{
	// Token: 0x06001E23 RID: 7715 RVA: 0x0018AEFE File Offset: 0x001890FE
	public GClass472([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x0018AF07 File Offset: 0x00189107
	public override EnemyInfo AddNew(BotsGroup botsGroup, IPlayer enemy, BotSettingsClass groupInfo)
	{
		return new GClass540(botsGroup, enemy, this.BotOwner_0, groupInfo);
	}
}
