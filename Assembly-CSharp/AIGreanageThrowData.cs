using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000464 RID: 1124
public class AIGreanageThrowData
{
	// Token: 0x060024D6 RID: 9430 RVA: 0x0018F5BA File Offset: 0x0018D7BA
	public AIGreanageThrowData()
	{
		this.CanThrow = false;
	}

	// Token: 0x060024D7 RID: 9431 RVA: 0x0018F5C9 File Offset: 0x0018D7C9
	public AIGreanageThrowData(GameObject hitsObject)
	{
		this.HitsObject = hitsObject;
		this.CanThrow = false;
	}

	// Token: 0x060024D8 RID: 9432 RVA: 0x0030AF30 File Offset: 0x00309130
	public AIGreanageThrowData(float ang, float force, Vector3 dir, Vector3 from, Vector3 trg, bool alwaysGood, ThrowWeapType? grenadeType = null)
	{
		this.GrenadeType = grenadeType;
		this.AlwaysGood = alwaysGood;
		this.Target = trg;
		this.Position = from;
		this.Ang = ang;
		this.Force = force;
		this.Direction = GClass855.RotateVectorOnAngToZ(dir, this.Ang);
		this.CanThrow = true;
		this.CreatedTime = Time.time;
	}

	// Token: 0x060024D9 RID: 9433 RVA: 0x0018F5DF File Offset: 0x0018D7DF
	public bool IsUpToDate()
	{
		return this.AlwaysGood || Time.time - this.CreatedTime < 1f;
	}

	// Token: 0x04001A04 RID: 6660
	public bool CanThrow;

	// Token: 0x04001A05 RID: 6661
	public float Ang;

	// Token: 0x04001A06 RID: 6662
	public float Force;

	// Token: 0x04001A07 RID: 6663
	public Vector3 Direction;

	// Token: 0x04001A08 RID: 6664
	public Vector3 Target;

	// Token: 0x04001A09 RID: 6665
	public Vector3 Position;

	// Token: 0x04001A0A RID: 6666
	public bool ThrowComplete;

	// Token: 0x04001A0B RID: 6667
	public GameObject HitsObject;

	// Token: 0x04001A0C RID: 6668
	public ThrowWeapType? GrenadeType;

	// Token: 0x04001A0D RID: 6669
	[NonSerialized]
	public bool AlwaysGood;

	// Token: 0x04001A0E RID: 6670
	[NonSerialized]
	public float CreatedTime;
}
