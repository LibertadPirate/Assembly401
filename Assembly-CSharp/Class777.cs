using System;
using Audio.Vehicles;

// Token: 0x02000A55 RID: 2645
public class Class777 : Class774
{
	// Token: 0x17000C55 RID: 3157
	// (get) Token: 0x06005535 RID: 21813 RVA: 0x001B0EE8 File Offset: 0x001AF0E8
	public override EVehicleMovementStatus Status
	{
		get
		{
			return EVehicleMovementStatus.Idle;
		}
	}

	// Token: 0x06005536 RID: 21814 RVA: 0x001B0EEB File Offset: 0x001AF0EB
	public Class777(VehicleMovementSoundContext context) : base(context)
	{
	}

	// Token: 0x06005537 RID: 21815 RVA: 0x001B0EF4 File Offset: 0x001AF0F4
	public override void Update()
	{
		this.VehicleMovementSoundContext_0.method_9();
		base.Update();
	}
}
