using System;
using UnityEngine;

namespace EFT.Ballistics
{
	// Token: 0x02001D3A RID: 7482
	public class BallisticColliderComposer : BallisticCollider
	{
		// Token: 0x0600E4FD RID: 58621 RVA: 0x005A6F5C File Offset: 0x005A515C
		public void SubscribeHitAction(Action<DamageInfoStruct> onHitAction)
		{
			if (this._ballisticColliders == null)
			{
				return;
			}
			foreach (BallisticCollider ballisticCollider in this._ballisticColliders)
			{
				if (!(ballisticCollider == null))
				{
					ballisticCollider.NetId = this.NetId;
					ballisticCollider.HitType = this.HitType;
					ballisticCollider.OnHitAction += onHitAction;
				}
			}
		}

		// Token: 0x0600E4FE RID: 58622 RVA: 0x005A6FB4 File Offset: 0x005A51B4
		public override void UnsubscribeHitAction()
		{
			if (this._ballisticColliders == null)
			{
				return;
			}
			foreach (BallisticCollider ballisticCollider in this._ballisticColliders)
			{
				if (!(ballisticCollider == null))
				{
					ballisticCollider.UnsubscribeHitAction();
				}
			}
		}

		// Token: 0x0400ACE3 RID: 44259
		[SerializeField]
		private BallisticCollider[] _ballisticColliders;
	}
}
