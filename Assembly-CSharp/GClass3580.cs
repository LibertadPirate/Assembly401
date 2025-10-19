using System;
using CustomPlayerLoopSystem;

// Token: 0x02001B97 RID: 7063
public class GClass3580
{
	// Token: 0x0600D67D RID: 54909 RVA: 0x00205FE5 File Offset: 0x002041E5
	public GClass3580()
	{
		GlobalEventsApply.OnUpdate += this.method_0;
		GlobalEventsClear.OnUpdate += this.method_1;
	}

	// Token: 0x0600D67E RID: 54910 RVA: 0x0020600F File Offset: 0x0020420F
	public void method_0()
	{
		GlobalEventHandlerClass.Instance.ApplyEvents();
	}

	// Token: 0x0600D67F RID: 54911 RVA: 0x0020601B File Offset: 0x0020421B
	public void method_1()
	{
		GlobalEventHandlerClass.Instance.ClearEvents();
	}
}
