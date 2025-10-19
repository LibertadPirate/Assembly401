using System;
using Audio.Vehicles;

// Token: 0x02000A53 RID: 2643
public class Class775 : Class774
{
	// Token: 0x0600552F RID: 21807 RVA: 0x001B0EA4 File Offset: 0x001AF0A4
	public Class775(VehicleMovementSoundContext context) : base(context)
	{
	}

	// Token: 0x17000C53 RID: 3155
	// (get) Token: 0x06005530 RID: 21808 RVA: 0x001B0EAD File Offset: 0x001AF0AD
	public override EVehicleMovementStatus Status
	{
		get
		{
			return EVehicleMovementStatus.Started;
		}
	}

	// Token: 0x06005531 RID: 21809 RVA: 0x001B0EB0 File Offset: 0x001AF0B0
	public override EVehicleMovementStatus Run()
	{
		this.VehicleMovementSoundContext_0.method_2();
		return this.VehicleMovementSoundContext_0.method_7(EVehicleMovementStatus.Idle);
	}
}
