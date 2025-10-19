using System;
using Audio.Vehicles;

// Token: 0x02000A56 RID: 2646
public class Class778 : Class774
{
	// Token: 0x17000C56 RID: 3158
	// (get) Token: 0x06005538 RID: 21816 RVA: 0x001B0F07 File Offset: 0x001AF107
	public override EVehicleMovementStatus Status
	{
		get
		{
			return EVehicleMovementStatus.Running;
		}
	}

	// Token: 0x06005539 RID: 21817 RVA: 0x001B0F0A File Offset: 0x001AF10A
	public Class778(VehicleMovementSoundContext context) : base(context)
	{
	}

	// Token: 0x0600553A RID: 21818 RVA: 0x001B0F13 File Offset: 0x001AF113
	public override EVehicleMovementStatus Run()
	{
		this.VehicleMovementSoundContext_0.method_3();
		return base.Run();
	}

	// Token: 0x0600553B RID: 21819 RVA: 0x001B0F26 File Offset: 0x001AF126
	public override void Update()
	{
		this.VehicleMovementSoundContext_0.method_4();
		this.VehicleMovementSoundContext_0.method_9();
		this.VehicleMovementSoundContext_0.method_6();
		base.Update();
	}

	// Token: 0x0600553C RID: 21820 RVA: 0x001B0F4F File Offset: 0x001AF14F
	public override void Exit()
	{
		this.VehicleMovementSoundContext_0.method_5();
		base.Exit();
	}
}
