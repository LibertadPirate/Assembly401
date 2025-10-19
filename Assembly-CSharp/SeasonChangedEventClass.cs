using System;
using System.Runtime.CompilerServices;

// Token: 0x02001BB3 RID: 7091
public class SeasonChangedEventClass : GClass3542
{
	// Token: 0x170024BC RID: 9404
	// (get) Token: 0x0600D723 RID: 55075 RVA: 0x00206851 File Offset: 0x00204A51
	// (set) Token: 0x0600D724 RID: 55076 RVA: 0x00206859 File Offset: 0x00204A59
	public ESeasonStatus SeasonStatus { get; set; }

	// Token: 0x0600D725 RID: 55077 RVA: 0x00206862 File Offset: 0x00204A62
	public void Invoke(ESeasonStatus newSeasonStatus)
	{
		this.SeasonStatus = newSeasonStatus;
		base.Invoke();
	}

	// Token: 0x0600D726 RID: 55078 RVA: 0x00206871 File Offset: 0x00204A71
	public override void Reset()
	{
		this.SeasonStatus = ESeasonStatus.Summer;
	}

	// Token: 0x0400A576 RID: 42358
	[CompilerGenerated]
	[NonSerialized]
	public ESeasonStatus EseasonStatus_0;
}
