using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.HealthSystem;

// Token: 0x020003CE RID: 974
public abstract class GClass485 : GClass484
{
	// Token: 0x17000531 RID: 1329
	// (get) Token: 0x06001F65 RID: 8037 RVA: 0x0018BC6E File Offset: 0x00189E6E
	public bool HaveSmth2Use
	{
		get
		{
			return this.CurUsingMeds != null;
		}
	}

	// Token: 0x17000532 RID: 1330
	// (get) Token: 0x06001F66 RID: 8038 RVA: 0x0018BC79 File Offset: 0x00189E79
	// (set) Token: 0x06001F67 RID: 8039 RVA: 0x0018BC81 File Offset: 0x00189E81
	public MedsItemClass CurUsingMeds { get; set; }

	// Token: 0x06001F68 RID: 8040 RVA: 0x002F3D90 File Offset: 0x002F1F90
	public GClass485(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
		this.EbodyPart_0 = new EBodyPart[7];
		this.EbodyPart_0[0] = EBodyPart.Head;
		this.EbodyPart_0[1] = EBodyPart.Chest;
		this.EbodyPart_0[2] = EBodyPart.Stomach;
		this.EbodyPart_0[3] = EBodyPart.LeftArm;
		this.EbodyPart_0[4] = EBodyPart.RightArm;
		this.EbodyPart_0[5] = EBodyPart.LeftLeg;
		this.EbodyPart_0[6] = EBodyPart.RightLeg;
	}

	// Token: 0x040016A7 RID: 5799
	[NonSerialized]
	public IHealthController IhealthController_0;

	// Token: 0x040016A8 RID: 5800
	[NonSerialized]
	public EBodyPart? Nullable_0;

	// Token: 0x040016A9 RID: 5801
	[NonSerialized]
	public EBodyPart[] EbodyPart_0;

	// Token: 0x040016AA RID: 5802
	[CompilerGenerated]
	[NonSerialized]
	public MedsItemClass MedsItemClass;
}
