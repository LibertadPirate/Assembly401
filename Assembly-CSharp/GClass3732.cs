using System;
using EFT.Ballistics;

// Token: 0x02001D3B RID: 7483
public class GClass3732 : IDisposable
{
	// Token: 0x0600E500 RID: 58624 RVA: 0x00210491 File Offset: 0x0020E691
	public GClass3732(BallisticColliderComposer collider, Action<DamageInfoStruct> damageCallback)
	{
		if (!(collider == null) && damageCallback != null)
		{
			this.BallisticColliderComposer_0 = collider;
			this.BallisticColliderComposer_0.SubscribeHitAction(damageCallback);
			return;
		}
	}

	// Token: 0x0600E501 RID: 58625 RVA: 0x002104B9 File Offset: 0x0020E6B9
	public void Dispose()
	{
		if (this.BallisticColliderComposer_0 == null)
		{
			return;
		}
		this.BallisticColliderComposer_0.UnsubscribeHitAction();
	}

	// Token: 0x0400ACE4 RID: 44260
	[NonSerialized]
	public BallisticColliderComposer BallisticColliderComposer_0;
}
