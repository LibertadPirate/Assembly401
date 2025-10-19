using System;
using Audio.Vehicles;

// Token: 0x02000A52 RID: 2642
public abstract class Class774
{
	// Token: 0x17000C51 RID: 3153
	// (get) Token: 0x06005529 RID: 21801
	public abstract EVehicleMovementStatus Status { get; }

	// Token: 0x17000C52 RID: 3154
	// (get) Token: 0x0600552A RID: 21802 RVA: 0x001B0E74 File Offset: 0x001AF074
	public bool IsCurrent
	{
		get
		{
			return this.Status == this.VehicleMovementSoundContext_0.CurrentStatus;
		}
	}

	// Token: 0x0600552B RID: 21803 RVA: 0x001B0E89 File Offset: 0x001AF089
	public Class774(VehicleMovementSoundContext context)
	{
		this.VehicleMovementSoundContext_0 = context;
	}

	// Token: 0x0600552C RID: 21804 RVA: 0x001B0E98 File Offset: 0x001AF098
	public virtual EVehicleMovementStatus Run()
	{
		return this.Status;
	}

	// Token: 0x0600552D RID: 21805 RVA: 0x001B0EA0 File Offset: 0x001AF0A0
	public virtual void Update()
	{
	}

	// Token: 0x0600552E RID: 21806 RVA: 0x001B0EA2 File Offset: 0x001AF0A2
	public virtual void Exit()
	{
	}

	// Token: 0x04004B2B RID: 19243
	[NonSerialized]
	public VehicleMovementSoundContext VehicleMovementSoundContext_0;
}
