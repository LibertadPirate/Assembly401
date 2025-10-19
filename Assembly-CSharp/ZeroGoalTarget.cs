using System;
using UnityEngine;

// Token: 0x02000292 RID: 658
public class ZeroGoalTarget
{
	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x060011BF RID: 4543 RVA: 0x001817E4 File Offset: 0x0017F9E4
	// (set) Token: 0x060011C0 RID: 4544 RVA: 0x001817EC File Offset: 0x0017F9EC
	public float CreatedTime { get; set; }

	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x060011C1 RID: 4545 RVA: 0x001817F5 File Offset: 0x0017F9F5
	// (set) Token: 0x060011C2 RID: 4546 RVA: 0x001817FD File Offset: 0x0017F9FD
	public float ExpireTime { get; set; }

	// Token: 0x060011C3 RID: 4547 RVA: 0x00181806 File Offset: 0x0017FA06
	public ZeroGoalTarget()
	{
		this.CreatedTime = Time.time;
		this.ExpireTime = Time.time + 30f;
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0018182A File Offset: 0x0017FA2A
	public bool IsExpire()
	{
		return Time.time > this.ExpireTime;
	}
}
