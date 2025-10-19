using System;
using EFT;

// Token: 0x02001B8C RID: 7052
public class GClass3547 : GClass3542
{
	// Token: 0x0600D653 RID: 54867 RVA: 0x00205E28 File Offset: 0x00204028
	public void Invoke(Player player)
	{
		this.Player = player;
		base.Invoke();
	}

	// Token: 0x0600D654 RID: 54868 RVA: 0x00205E37 File Offset: 0x00204037
	public override void Reset()
	{
		this.Player = null;
	}

	// Token: 0x0400A529 RID: 42281
	public Player Player;
}
