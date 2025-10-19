using System;

// Token: 0x02000A6F RID: 2671
public class GClass1116 : GInterface83, IDisposable
{
	// Token: 0x060055E3 RID: 21987 RVA: 0x001B17C4 File Offset: 0x001AF9C4
	public void ManualUpdate(float dt = 0f)
	{
		this.OnUpdate(dt);
	}

	// Token: 0x060055E4 RID: 21988 RVA: 0x001B17CD File Offset: 0x001AF9CD
	public virtual void OnUpdate(float dt)
	{
	}

	// Token: 0x060055E5 RID: 21989 RVA: 0x001B17CF File Offset: 0x001AF9CF
	public virtual void Dispose()
	{
	}
}
