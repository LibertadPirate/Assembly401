using System;
using Audio.Vehicles;

// Token: 0x02000A54 RID: 2644
public class Class776 : Class774
{
	// Token: 0x06005532 RID: 21810 RVA: 0x001B0EC9 File Offset: 0x001AF0C9
	public Class776(VehicleMovementSoundContext context) : base(context)
	{
	}

	// Token: 0x17000C54 RID: 3156
	// (get) Token: 0x06005533 RID: 21811 RVA: 0x001B0ED2 File Offset: 0x001AF0D2
	public override EVehicleMovementStatus Status
	{
		get
		{
			return EVehicleMovementStatus.Stopped;
		}
	}

	// Token: 0x06005534 RID: 21812 RVA: 0x001B0ED5 File Offset: 0x001AF0D5
	public override EVehicleMovementStatus Run()
	{
		this.VehicleMovementSoundContext_0.method_11();
		return base.Run();
	}
}
