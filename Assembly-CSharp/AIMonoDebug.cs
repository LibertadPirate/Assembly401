using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001CE RID: 462
public class AIMonoDebug : MonoBehaviour
{
	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0017C96E File Offset: 0x0017AB6E
	public BotZoneGroupsDictionary ZoneGroups
	{
		get
		{
			return this.botsController_0.BotSpawner.Groups;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06000A86 RID: 2694 RVA: 0x0017C980 File Offset: 0x0017AB80
	// (set) Token: 0x06000A87 RID: 2695 RVA: 0x0017C988 File Offset: 0x0017AB88
	public bool IsInited { get; set; }

	// Token: 0x06000A88 RID: 2696 RVA: 0x0017C991 File Offset: 0x0017AB91
	public void Init(BotsController bController)
	{
		this.IsInited = true;
		this.botsController_0 = bController;
	}

	// Token: 0x040008BE RID: 2238
	private BotsController botsController_0;

	// Token: 0x040008BF RID: 2239
	[CompilerGenerated]
	private bool bool_0;
}
