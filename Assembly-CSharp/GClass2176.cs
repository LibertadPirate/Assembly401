using System;
using System.Runtime.CompilerServices;

// Token: 0x0200115A RID: 4442
public class GClass2176 : GClass2175
{
	// Token: 0x17001560 RID: 5472
	// (get) Token: 0x06008C72 RID: 35954 RVA: 0x001D5F6E File Offset: 0x001D416E
	// (set) Token: 0x06008C73 RID: 35955 RVA: 0x001D5F76 File Offset: 0x001D4176
	public float ScheduledSpeed { get; set; } = -1f;

	// Token: 0x06008C74 RID: 35956 RVA: 0x001D5F7F File Offset: 0x001D417F
	public GClass2176(GClass2175.Config config, int maxStrengthLevel, float cooldownTime) : base(config, maxStrengthLevel)
	{
		this.Float_1 = cooldownTime;
	}

	// Token: 0x06008C75 RID: 35957 RVA: 0x0049FE80 File Offset: 0x0049E080
	public override void Update(EPlayerState state, int strengthLevel, float walkSpeedLimit)
	{
		float num = base.method_1(state, strengthLevel, walkSpeedLimit);
		if (num < base.Speed)
		{
			if (this.ScheduledSpeed < 0f)
			{
				this.Float_2 = this.Float_1;
			}
			this.ScheduledSpeed = num;
			return;
		}
		this.method_2(num);
	}

	// Token: 0x06008C76 RID: 35958 RVA: 0x001D5F9B File Offset: 0x001D419B
	public void method_2(float speed)
	{
		base.Speed = speed;
		this.ScheduledSpeed = -1f;
	}

	// Token: 0x06008C77 RID: 35959 RVA: 0x001D5FAF File Offset: 0x001D41AF
	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		if (this.ScheduledSpeed < 0f)
		{
			return;
		}
		this.Float_2 -= deltaTime;
		if (this.Float_2 <= 0f)
		{
			this.method_2(this.ScheduledSpeed);
		}
	}

	// Token: 0x040073F7 RID: 29687
	[NonSerialized]
	public float Float_1;

	// Token: 0x040073F8 RID: 29688
	[NonSerialized]
	public float Float_2;

	// Token: 0x040073F9 RID: 29689
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;
}
