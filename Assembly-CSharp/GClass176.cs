using System;

// Token: 0x020000EE RID: 238
public abstract class GClass176<T> : BotNodeAbstractClass where T : GClass26
{
	// Token: 0x0600065A RID: 1626 RVA: 0x00179B6B File Offset: 0x00177D6B
	public GClass176()
	{
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x00179B73 File Offset: 0x00177D73
	public virtual void Awake()
	{
	}

	// Token: 0x0600065C RID: 1628
	public abstract void UpdateNodeByBrain(T data);

	// Token: 0x0600065D RID: 1629 RVA: 0x00179B75 File Offset: 0x00177D75
	public override void UpdateNodeByMain(GClass26 lastResultData)
	{
		this.UpdateNodeByBrain(lastResultData as T);
	}
}
