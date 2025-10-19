using System;
using System.Collections.Generic;
using EFT;

// Token: 0x0200028F RID: 655
public class KhorovodBotGameEvent : GClass429
{
	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x060011A3 RID: 4515 RVA: 0x0018164F File Offset: 0x0017F84F
	public ChristmasTreePoI ChristmasTree { get; }

	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00181657 File Offset: 0x0017F857
	// (set) Token: 0x060011A5 RID: 4517 RVA: 0x0018165F File Offset: 0x0017F85F
	public bool IsActive { get; set; }

	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x060011A6 RID: 4518 RVA: 0x00181668 File Offset: 0x0017F868
	// (set) Token: 0x060011A7 RID: 4519 RVA: 0x00181670 File Offset: 0x0017F870
	public bool InKhorovod { get; set; }

	// Token: 0x060011A8 RID: 4520 RVA: 0x002AF440 File Offset: 0x002AD640
	public KhorovodBotGameEvent(BotOwner owner) : base(owner)
	{
		foreach (AIPlaceInfo aiplaceInfo in this.BotOwner_0.BotsController.CoversData.AIPlaceInfoHolder.Places)
		{
			this.ChristmasTree = (aiplaceInfo.InfoLogicAllEnemy as ChristmasTreePoI);
			if (this.ChristmasTree != null && this.ChristmasTree.gameObject.activeInHierarchy)
			{
				this.IsActive = true;
				break;
			}
		}
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x002AF4E4 File Offset: 0x002AD6E4
	public void OnEnterKhorovod()
	{
		if (!this.InKhorovod)
		{
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				keyValuePair.Value.SetIgnoreState(true);
			}
			this.InKhorovod = true;
		}
	}
}
