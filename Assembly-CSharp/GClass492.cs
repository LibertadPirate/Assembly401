using System;
using EFT;
using UnityEngine;

// Token: 0x020003DA RID: 986
public class GClass492 : GClass429
{
	// Token: 0x17000542 RID: 1346
	// (get) Token: 0x06001FCF RID: 8143 RVA: 0x0018C03E File Offset: 0x0018A23E
	public Vector3 TotalOffset
	{
		get
		{
			return this.Vector3_0;
		}
	}

	// Token: 0x17000543 RID: 1347
	// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x0018C046 File Offset: 0x0018A246
	public Vector3 NotLinkedOffset
	{
		get
		{
			return this.Vector3_1;
		}
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x0018C04E File Offset: 0x0018A24E
	public GClass492(BotOwner owner) : base(owner)
	{
		this.Vector3_0 = Vector3.zero;
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x002F520C File Offset: 0x002F340C
	public void ManualUpdate()
	{
		if (this.BotOwner_0.Mover.CurrentState == EBotMoverState.NearDoor)
		{
			return;
		}
		NavGraphVoxelSimple curVoxel = this.BotOwner_0.VoxelesPersonalData.CurVoxel;
		if (!this.BotOwner_0.HealthController.IsAlive)
		{
			return;
		}
		this.method_0();
		foreach (BotOwner botOwner in curVoxel.BotsInside)
		{
			if (botOwner.Id != this.BotOwner_0.Id && botOwner.Mover.CurrentState != EBotMoverState.NearDoor && botOwner.HealthController.IsAlive)
			{
				Vector3 vector = botOwner.Mover.PositionOnWay - this.BotOwner_0.Mover.PositionOnWay;
				if (Mathf.Abs(vector.y) < 0.5f)
				{
					vector.y = 0f;
					float magnitude = vector.magnitude;
					if (magnitude < 2.52f)
					{
						this.Float_0 = Time.time + 0.15f;
						if ((botOwner.Position - this.BotOwner_0.Position).magnitude < 2.1f && magnitude < 2.1f && vector.sqrMagnitude > 0f)
						{
							Vector3 vector2 = GClass855.NormalizeFastSelf(vector);
							if (GClass855.IsAngLessNormalized(this.BotOwner_0.Mover.NormDirCurPoint, vector2, 0.9848077f))
							{
								vector2 = GClass855.Rotate90(vector2, GClass855.SideTurn.right);
							}
							if (botOwner.Mover.HasPathAndNoComplete && this.BotOwner_0.Mover.HasPathAndNoComplete)
							{
								botOwner.Mover.LocalAvoidance.method_1(vector2);
								this.BotOwner_0.Mover.LocalAvoidance.method_1(-vector2);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x002F5408 File Offset: 0x002F3608
	public void method_0()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.Float_0 > Time.time)
		{
			return;
		}
		float magnitude = this.Vector3_0.magnitude;
		this.Bool_0 = (magnitude > 0.0001f);
		if (this.Bool_0)
		{
			float num = Mathf.Clamp(Time.deltaTime, 0f, 0.05f);
			this.Vector3_1 = GClass855.NormalizeFastSelf(this.Vector3_0) * Mathf.Clamp(magnitude - num * 0.9f, 0f, magnitude);
		}
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x002F5490 File Offset: 0x002F3690
	public void method_1(Vector3 dir)
	{
		this.Bool_0 = true;
		float d = Mathf.Clamp(Time.deltaTime, 0f, 0.05f);
		this.Vector3_1 = this.Vector3_0 + dir * d * 1.2f;
		float magnitude = this.Vector3_1.magnitude;
		if (magnitude > 1E-05f)
		{
			this.Vector3_1 = GClass855.NormalizeFastSelf(this.Vector3_1) * Mathf.Clamp(magnitude, 0f, 0.3f);
		}
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x0018C062 File Offset: 0x0018A262
	public void UpdateTotal(float coef)
	{
		this.Vector3_0 = this.Vector3_1 * coef;
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x0018C076 File Offset: 0x0018A276
	public void DropOffset()
	{
		this.Vector3_0 = Vector3.zero;
		this.Vector3_1 = Vector3.zero;
	}

	// Token: 0x040016DF RID: 5855
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040016E0 RID: 5856
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x040016E1 RID: 5857
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040016E2 RID: 5858
	[NonSerialized]
	public float Float_0;

	// Token: 0x040016E3 RID: 5859
	[NonSerialized]
	public const float Float_1 = 0.9f;

	// Token: 0x040016E4 RID: 5860
	[NonSerialized]
	public const float Float_2 = 1.2f;

	// Token: 0x040016E5 RID: 5861
	[NonSerialized]
	public const float Float_3 = 0.3f;

	// Token: 0x040016E6 RID: 5862
	[NonSerialized]
	public const float Float_4 = 2.1f;

	// Token: 0x040016E7 RID: 5863
	[NonSerialized]
	public const float Float_5 = 2.52f;

	// Token: 0x040016E8 RID: 5864
	[NonSerialized]
	public bool Bool_1;
}
