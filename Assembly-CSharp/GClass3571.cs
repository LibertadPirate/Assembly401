using System;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem.Data;

// Token: 0x02001BB4 RID: 7092
public class GClass3571 : GClass3542
{
	// Token: 0x170024BD RID: 9405
	// (get) Token: 0x0600D728 RID: 55080 RVA: 0x00206882 File Offset: 0x00204A82
	// (set) Token: 0x0600D729 RID: 55081 RVA: 0x0020688A File Offset: 0x00204A8A
	public EDayTimeBlendState DayTimeBlendState { get; set; }

	// Token: 0x0600D72A RID: 55082 RVA: 0x00206893 File Offset: 0x00204A93
	public void Invoke(EDayTimeBlendState state)
	{
		this.DayTimeBlendState = state;
		base.Invoke();
	}

	// Token: 0x0600D72B RID: 55083 RVA: 0x002068A2 File Offset: 0x00204AA2
	public override void Reset()
	{
		this.DayTimeBlendState = EDayTimeBlendState.None;
	}

	// Token: 0x0400A577 RID: 42359
	[CompilerGenerated]
	[NonSerialized]
	public EDayTimeBlendState EdayTimeBlendState_0;
}
