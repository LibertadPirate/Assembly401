using System;
using EFT;
using UnityEngine;

// Token: 0x020003D1 RID: 977
public class BotHealingBySomebody : GClass429
{
	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x06001F91 RID: 8081 RVA: 0x0018BD7F File Offset: 0x00189F7F
	// (set) Token: 0x06001F92 RID: 8082 RVA: 0x0018BD87 File Offset: 0x00189F87
	public float StartWaitHeal { get; set; }

	// Token: 0x06001F93 RID: 8083 RVA: 0x0018BD90 File Offset: 0x00189F90
	public BotHealingBySomebody(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x0018BD99 File Offset: 0x00189F99
	public void StartDoHeal()
	{
		this.HealInProcess = true;
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x0018BDA2 File Offset: 0x00189FA2
	public void StartWait()
	{
		this.StartWaitHeal = Time.time;
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x0018BDAF File Offset: 0x00189FAF
	public void ManualUpdate()
	{
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x0018BDB1 File Offset: 0x00189FB1
	public void method_0()
	{
		this.HealInProcess = false;
	}

	// Token: 0x040016BB RID: 5819
	[NonSerialized]
	public bool HealInProcess;
}
