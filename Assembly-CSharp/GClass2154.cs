using System;
using EFT.Interactive;

// Token: 0x02001768 RID: 5992
public class GClass2154 : GClass2146
{
	// Token: 0x0600BC78 RID: 48248 RVA: 0x001F4CAD File Offset: 0x001F2EAD
	public GClass2154(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC79 RID: 48249 RVA: 0x001F4CB6 File Offset: 0x001F2EB6
	public override void OnStateEnter(float stateInfoNormalizedTime)
	{
		base.OnStateEnter(stateInfoNormalizedTime);
		this.Bool_0 = false;
	}

	// Token: 0x0600BC7A RID: 48250 RVA: 0x001F4CC6 File Offset: 0x001F2EC6
	public override void OnStateMove(float normalizedTime)
	{
		base.OnStateMove(normalizedTime);
		if (normalizedTime > 0.45f)
		{
			this.method_0();
		}
	}

	// Token: 0x0600BC7B RID: 48251 RVA: 0x0052F0B8 File Offset: 0x0052D2B8
	public void method_0()
	{
		try
		{
			if (!this.Bool_0)
			{
				this.Bool_0 = true;
				Door door = (Door)this.Ginterface319_0.InteractionDoor;
				door.LockForInteraction();
				if (this.Ginterface319_0.InteractionDoorResult)
				{
					door.KickOpen(this.Ginterface319_0.BodyPosition, false);
				}
				else
				{
					door.FailBreach(this.Ginterface319_0.BodyPosition);
				}
			}
		}
		catch
		{
		}
	}

	// Token: 0x0600BC7C RID: 48252 RVA: 0x001F4CDD File Offset: 0x001F2EDD
	public override void OnStateExit(float normalizedTime)
	{
		this.method_2();
		base.OnStateExit(normalizedTime);
	}

	// Token: 0x0600BC7D RID: 48253 RVA: 0x001F4CEC File Offset: 0x001F2EEC
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command != EPlayerState.BreachDoor && command != EPlayerState.Approach)
		{
			this.method_1();
		}
		return model;
	}

	// Token: 0x0600BC7E RID: 48254 RVA: 0x001F4CFF File Offset: 0x001F2EFF
	public void method_1()
	{
		this.method_0();
		this.method_2();
	}

	// Token: 0x0600BC7F RID: 48255 RVA: 0x001F4D0D File Offset: 0x001F2F0D
	public void method_2()
	{
		this.Ginterface319_0.EnableApproached(false);
		this.Ginterface319_0.EnableKick(false);
		this.Ginterface319_0.EnableKickSucceed(false);
	}

	// Token: 0x040096AE RID: 38574
	[NonSerialized]
	public const float Float_1 = 0.45f;

	// Token: 0x040096AF RID: 38575
	[NonSerialized]
	public bool Bool_0;
}
