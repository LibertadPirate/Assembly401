using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001481 RID: 5249
	public class HideoutTargetBallisticCollider : BallisticCollider
	{
		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x0600A82C RID: 43052 RVA: 0x001E7DC5 File Offset: 0x001E5FC5
		public Vector3 Vector3_0
		{
			get
			{
				return base.transform.rotation * this._direction;
			}
		}

		// Token: 0x14000286 RID: 646
		// (add) Token: 0x0600A82D RID: 43053 RVA: 0x004F8B6C File Offset: 0x004F6D6C
		// (remove) Token: 0x0600A82E RID: 43054 RVA: 0x004F8BA4 File Offset: 0x004F6DA4
		public event Action<TargetColliderType, int> OnHitTarget
		{
			[CompilerGenerated]
			add
			{
				Action<TargetColliderType, int> action = this.action_1;
				Action<TargetColliderType, int> action2;
				do
				{
					action2 = action;
					Action<TargetColliderType, int> value2 = (Action<TargetColliderType, int>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<TargetColliderType, int>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<TargetColliderType, int> action = this.action_1;
				Action<TargetColliderType, int> action2;
				do
				{
					action2 = action;
					Action<TargetColliderType, int> value2 = (Action<TargetColliderType, int>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<TargetColliderType, int>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600A82F RID: 43055 RVA: 0x004F8BDC File Offset: 0x004F6DDC
		public override ShotInfoClass ApplyHit(DamageInfoStruct damageInfo, ShotIdStruct shotID)
		{
			base.ApplyHit(damageInfo, shotID);
			Vector3 b = damageInfo.HitNormal * 0.001f;
			Vector3 position = damageInfo.HitPoint + b;
			this._decal.Add(position, damageInfo.HitNormal);
			this.list_0.Add(this.method_0(Vector3.Distance(base.transform.position, damageInfo.HitPoint)));
			return null;
		}

		// Token: 0x0600A830 RID: 43056 RVA: 0x001E7DDD File Offset: 0x001E5FDD
		public void FixedUpdate()
		{
			if (this.list_0.Count > 0)
			{
				Action<TargetColliderType, int> action = this.action_1;
				if (action != null)
				{
					action(this._targetType, this.list_0.Min());
				}
				this.list_0.Clear();
			}
		}

		// Token: 0x0600A831 RID: 43057 RVA: 0x004F8C4C File Offset: 0x004F6E4C
		public int method_0(float distance)
		{
			if (this._targetType == TargetColliderType.None)
			{
				return int.MaxValue;
			}
			for (int i = 0; i < this._sizes.Length; i++)
			{
				if (distance < this._sizes[i])
				{
					return i;
				}
			}
			return int.MaxValue;
		}

		// Token: 0x0600A832 RID: 43058 RVA: 0x001E7E1A File Offset: 0x001E601A
		public void OnDrawGizmos()
		{
			if (this._targetType == TargetColliderType.None)
			{
				return;
			}
			this.DrawGizmosCircles(base.transform.position);
		}

		// Token: 0x0600A833 RID: 43059 RVA: 0x004F8C8C File Offset: 0x004F6E8C
		public void DrawGizmosCircles(Vector3 pos)
		{
			Gizmos.color = Color.red;
			foreach (float num in this._sizes)
			{
				this.DrawGizmosCircle(pos, this.Vector3_0, num, 32);
			}
		}

		// Token: 0x0600A834 RID: 43060 RVA: 0x004F8CD0 File Offset: 0x004F6ED0
		public void DrawGizmosCircle(Vector3 pos, Vector3 normal, float radius, int numSegments)
		{
			Vector3 rhs = (normal.x < normal.z) ? new Vector3(1f, 0f, 0f) : new Vector3(0f, 0f, 1f);
			Vector3 normalized = Vector3.Cross(normal, rhs).normalized;
			Vector3 normalized2 = Vector3.Cross(normalized, normal).normalized;
			Vector3 from = pos + normalized * radius;
			float num = 6.2831855f / (float)numSegments;
			for (int i = 0; i < numSegments; i++)
			{
				float f = (i == numSegments - 1) ? 0f : ((float)(i + 1) * num);
				Vector3 vector = new Vector3(Mathf.Sin(f) * base.transform.localScale.x, 0f, Mathf.Cos(f) * base.transform.localScale.z) * radius;
				Vector3 vector2 = pos + normalized2 * vector.x + normalized * vector.z;
				Gizmos.DrawLine(from, vector2);
				from = vector2;
			}
		}

		// Token: 0x04008814 RID: 34836
		[Space]
		[SerializeField]
		private DecalSystem _decal;

		// Token: 0x04008815 RID: 34837
		[Space]
		[SerializeField]
		private TargetColliderType _targetType;

		// Token: 0x04008816 RID: 34838
		[SerializeField]
		private float[] _sizes;

		// Token: 0x04008817 RID: 34839
		[Space]
		[SerializeField]
		private Vector3 _direction = Vector3.forward;

		// Token: 0x04008818 RID: 34840
		private const float float_0 = 0.001f;

		// Token: 0x04008819 RID: 34841
		public const int MISS_SHOT_TARGET = 2147483647;

		// Token: 0x0400881A RID: 34842
		public const int PERFECT_SHOT_TARGET = 0;

		// Token: 0x0400881B RID: 34843
		[CompilerGenerated]
		private Action<TargetColliderType, int> action_1;

		// Token: 0x0400881C RID: 34844
		private List<int> list_0 = new List<int>();
	}
}
