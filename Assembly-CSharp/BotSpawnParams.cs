using System;

// Token: 0x0200057F RID: 1407
public class BotSpawnParams
{
	// Token: 0x170007C9 RID: 1993
	// (get) Token: 0x06002DA8 RID: 11688 RVA: 0x00195342 File Offset: 0x00193542
	// (set) Token: 0x06002DA9 RID: 11689 RVA: 0x0019534A File Offset: 0x0019354A
	public SpawnTriggerType TriggerType { get; set; }

	// Token: 0x170007CA RID: 1994
	// (get) Token: 0x06002DAA RID: 11690 RVA: 0x00195353 File Offset: 0x00193553
	// (set) Token: 0x06002DAB RID: 11691 RVA: 0x0019535B File Offset: 0x0019355B
	public ShallBeGroupParams ShallBeGroup { get; set; }

	// Token: 0x06002DAC RID: 11692 RVA: 0x0032B538 File Offset: 0x00329738
	public string DebugInfo()
	{
		return string.Format("TriggerType:{0}   ID: {1}   ShallBeGroup:{2}", this.TriggerType.ToString(), this.Id_spawn, this.ShallBeGroup);
	}

	// Token: 0x04002471 RID: 9329
	public string Id_spawn;
}
