using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x0200149C RID: 5276
	public class PaperTarget : MonoBehaviour
	{
		// Token: 0x14000287 RID: 647
		// (add) Token: 0x0600A90F RID: 43279 RVA: 0x004FAC7C File Offset: 0x004F8E7C
		// (remove) Token: 0x0600A910 RID: 43280 RVA: 0x004FACB4 File Offset: 0x004F8EB4
		public event Action<TargetColliderType, int> OnHitTarget
		{
			[CompilerGenerated]
			add
			{
				Action<TargetColliderType, int> action = this.action_0;
				Action<TargetColliderType, int> action2;
				do
				{
					action2 = action;
					Action<TargetColliderType, int> value2 = (Action<TargetColliderType, int>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<TargetColliderType, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<TargetColliderType, int> action = this.action_0;
				Action<TargetColliderType, int> action2;
				do
				{
					action2 = action;
					Action<TargetColliderType, int> value2 = (Action<TargetColliderType, int>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<TargetColliderType, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600A911 RID: 43281 RVA: 0x004FACEC File Offset: 0x004F8EEC
		public void OnEnable()
		{
			HideoutTargetBallisticCollider[] colliders = this._colliders;
			for (int i = 0; i < colliders.Length; i++)
			{
				colliders[i].OnHitTarget += this.method_0;
			}
		}

		// Token: 0x0600A912 RID: 43282 RVA: 0x004FAD24 File Offset: 0x004F8F24
		public void OnDisable()
		{
			HideoutTargetBallisticCollider[] colliders = this._colliders;
			for (int i = 0; i < colliders.Length; i++)
			{
				colliders[i].OnHitTarget -= this.method_0;
			}
		}

		// Token: 0x0600A913 RID: 43283 RVA: 0x001E88F5 File Offset: 0x001E6AF5
		public void method_0(TargetColliderType targetColliderType, int segmentTarget)
		{
			Action<TargetColliderType, int> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(targetColliderType, segmentTarget);
		}

		// Token: 0x0600A914 RID: 43284 RVA: 0x001E8909 File Offset: 0x001E6B09
		public void Replace()
		{
			this._decal.Clear();
		}

		// Token: 0x040088A0 RID: 34976
		[SerializeField]
		private DecalSystem _decal;

		// Token: 0x040088A1 RID: 34977
		[SerializeField]
		private HideoutTargetBallisticCollider[] _colliders;

		// Token: 0x040088A2 RID: 34978
		[CompilerGenerated]
		private Action<TargetColliderType, int> action_0;
	}
}
