using System;
using System.Collections;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200111D RID: 4381
	public class BeltDetachablePart : MonoBehaviour
	{
		// Token: 0x06008896 RID: 34966 RVA: 0x004955B8 File Offset: 0x004937B8
		public void Spawn()
		{
			EFTPhysicsClass.GClass745.SupportRigidbody(this._rigidbody, 1f, null);
			this._rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
			this._rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			Vector3 a = this.method_0(this._spawnDirection);
			this._rigidbody.AddForceAtPosition(a * this._forceInSpawn, base.transform.position);
		}

		// Token: 0x06008897 RID: 34967 RVA: 0x001D2EFF File Offset: 0x001D10FF
		public void OnCollisionEnter(Collision other)
		{
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			this.ienumerator_0 = this.method_1();
			base.StartCoroutine(this.ienumerator_0);
		}

		// Token: 0x06008898 RID: 34968 RVA: 0x00495620 File Offset: 0x00493820
		public Vector3 method_0(EAmmoBeltSpawnDirection spawnDirection)
		{
			switch (spawnDirection)
			{
			case EAmmoBeltSpawnDirection.Right:
				return base.transform.right;
			case EAmmoBeltSpawnDirection.Left:
				return -base.transform.right;
			case EAmmoBeltSpawnDirection.Forward:
				return base.transform.forward;
			case EAmmoBeltSpawnDirection.Backward:
				return -base.transform.forward;
			case EAmmoBeltSpawnDirection.Up:
				return base.transform.up;
			case EAmmoBeltSpawnDirection.Down:
				return -base.transform.up;
			default:
				return base.transform.right;
			}
		}

		// Token: 0x06008899 RID: 34969 RVA: 0x001D2F2A File Offset: 0x001D112A
		public IEnumerator method_1()
		{
			BeltDetachablePart.Class1391 @class = new BeltDetachablePart.Class1391(0);
			@class.beltDetachablePart_0 = this;
			return @class;
		}

		// Token: 0x0600889A RID: 34970 RVA: 0x001D2F39 File Offset: 0x001D1139
		public void OnDestroy()
		{
			if (this.ienumerator_0 != null)
			{
				base.StopCoroutine(this.ienumerator_0);
			}
		}

		// Token: 0x040071C0 RID: 29120
		[SerializeField]
		private Rigidbody _rigidbody;

		// Token: 0x040071C1 RID: 29121
		[SerializeField]
		private EAmmoBeltSpawnDirection _spawnDirection;

		// Token: 0x040071C2 RID: 29122
		[SerializeField]
		private float _beltLifetime = 3f;

		// Token: 0x040071C3 RID: 29123
		[SerializeField]
		private float _forceInSpawn = 2f;

		// Token: 0x040071C4 RID: 29124
		private IEnumerator ienumerator_0;

		// Token: 0x040071C5 RID: 29125
		private bool bool_0;
	}
}
