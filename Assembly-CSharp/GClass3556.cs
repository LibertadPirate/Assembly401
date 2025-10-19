using System;
using System.Runtime.CompilerServices;

// Token: 0x02001B9E RID: 7070
public class GClass3556 : GClass3542
{
	// Token: 0x1700249C RID: 9372
	// (get) Token: 0x0600D6AC RID: 54956 RVA: 0x00206296 File Offset: 0x00204496
	// (set) Token: 0x0600D6AD RID: 54957 RVA: 0x0020629E File Offset: 0x0020449E
	public bool InsideZone { get; set; }

	// Token: 0x0600D6AE RID: 54958 RVA: 0x002062A7 File Offset: 0x002044A7
	public void Invoke(bool insideZone)
	{
		this.InsideZone = insideZone;
		base.Invoke();
	}

	// Token: 0x0600D6AF RID: 54959 RVA: 0x002062B6 File Offset: 0x002044B6
	public override void Reset()
	{
		this.InsideZone = false;
	}

	// Token: 0x0400A546 RID: 42310
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
