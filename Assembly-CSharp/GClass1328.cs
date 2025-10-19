using System;
using System.IO;

// Token: 0x02000CD2 RID: 3282
public class GClass1328
{
	// Token: 0x06006598 RID: 26008 RVA: 0x001BC0A3 File Offset: 0x001BA2A3
	public static TFastAnimatorBehavior Create<TFastAnimatorBehavior>(GClass1312 state) where TFastAnimatorBehavior : GClass1328, new()
	{
		TFastAnimatorBehavior tfastAnimatorBehavior = Activator.CreateInstance<TFastAnimatorBehavior>();
		tfastAnimatorBehavior.Gclass1312_0 = state;
		return tfastAnimatorBehavior;
	}

	// Token: 0x17000E33 RID: 3635
	// (get) Token: 0x06006599 RID: 26009 RVA: 0x001BC0B6 File Offset: 0x001BA2B6
	public GClass1312 AbstractState
	{
		get
		{
			return this.Gclass1312_0;
		}
	}

	// Token: 0x0600659B RID: 26011 RVA: 0x001BC0C6 File Offset: 0x001BA2C6
	public virtual GClass1328 Clone()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600659C RID: 26012 RVA: 0x001BC0CD File Offset: 0x001BA2CD
	public virtual void Serialize(BinaryWriter writer)
	{
	}

	// Token: 0x0600659D RID: 26013 RVA: 0x001BC0CF File Offset: 0x001BA2CF
	public virtual void Deserialize(BinaryReader reader)
	{
	}

	// Token: 0x0600659E RID: 26014 RVA: 0x001BC0D1 File Offset: 0x001BA2D1
	public virtual void ResetCache()
	{
	}

	// Token: 0x0600659F RID: 26015 RVA: 0x001BC0D3 File Offset: 0x001BA2D3
	public virtual void OnStateEnter(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
	}

	// Token: 0x060065A0 RID: 26016 RVA: 0x001BC0D5 File Offset: 0x001BA2D5
	public virtual void OnStateUpdate(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
	}

	// Token: 0x060065A1 RID: 26017 RVA: 0x001BC0D7 File Offset: 0x001BA2D7
	public virtual void OnStateExit(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
	}

	// Token: 0x060065A2 RID: 26018 RVA: 0x001BC0D9 File Offset: 0x001BA2D9
	public virtual void OnStateMove(FastAnimatorProcessorClass fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
	{
	}

	// Token: 0x0400597E RID: 22910
	[NonSerialized]
	public GClass1312 Gclass1312_0;
}
