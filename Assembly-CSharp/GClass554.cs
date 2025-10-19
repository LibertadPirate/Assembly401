using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003F7 RID: 1015
public class GClass554 : GInterface9, IPositionPoint
{
	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x06002128 RID: 8488 RVA: 0x0018CEE0 File Offset: 0x0018B0E0
	public Vector3 Position { get; }

	// Token: 0x06002129 RID: 8489 RVA: 0x0018CEE8 File Offset: 0x0018B0E8
	public GClass554(Vector3 target)
	{
		this.Position = target;
	}

	// Token: 0x0600212A RID: 8490 RVA: 0x002FB7A0 File Offset: 0x002F99A0
	public bool IsSame(GInterface9 point)
	{
		return (double)(point.Position - this.Position).sqrMagnitude < 0.04;
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x0018CEF7 File Offset: 0x0018B0F7
	public void BotCome(BotOwner owner)
	{
	}

	// Token: 0x04001792 RID: 6034
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;
}
