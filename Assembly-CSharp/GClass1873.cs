using System;
using EFT;

// Token: 0x02000FE5 RID: 4069
public abstract class GClass1873
{
	// Token: 0x06007DFA RID: 32250 RVA: 0x001CC180 File Offset: 0x001CA380
	public static bool IsRunned(this GameStatus status)
	{
		return status == GameStatus.Runned || status.IsStarted();
	}

	// Token: 0x06007DFB RID: 32251 RVA: 0x001CC18E File Offset: 0x001CA38E
	public static bool NotStopped(this GameStatus status)
	{
		return status.IsRunned() || status == GameStatus.SoftStopping;
	}

	// Token: 0x06007DFC RID: 32252 RVA: 0x001CC19E File Offset: 0x001CA39E
	public static bool IsStarted(this GameStatus status)
	{
		return status == GameStatus.Starting || status == GameStatus.Started;
	}
}
