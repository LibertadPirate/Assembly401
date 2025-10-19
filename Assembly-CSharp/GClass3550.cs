using System;
using EFT.Interactive;

// Token: 0x02001B8F RID: 7055
public class GClass3550 : GClass3542
{
	// Token: 0x0600D65C RID: 54876 RVA: 0x00205E8F File Offset: 0x0020408F
	public void Invoke(Door door)
	{
		this.Door = door;
		base.Invoke();
	}

	// Token: 0x0600D65D RID: 54877 RVA: 0x00205E9E File Offset: 0x0020409E
	public override void Reset()
	{
		this.Door = null;
	}

	// Token: 0x0400A52C RID: 42284
	public Door Door;
}
