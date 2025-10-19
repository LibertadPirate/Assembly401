using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F2D RID: 3885
	public class RocketSettings : ThrowableSettings, GInterface165
	{
		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06007997 RID: 31127 RVA: 0x001C9553 File Offset: 0x001C7753
		// (set) Token: 0x06007998 RID: 31128 RVA: 0x001C955B File Offset: 0x001C775B
		public float StartSpeed
		{
			get
			{
				return this._startVelocity;
			}
			set
			{
				this._startVelocity = value;
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06007999 RID: 31129 RVA: 0x001C9564 File Offset: 0x001C7764
		// (set) Token: 0x0600799A RID: 31130 RVA: 0x001C956C File Offset: 0x001C776C
		public float Weight
		{
			get
			{
				return this._weight;
			}
			set
			{
				this._weight = value;
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x0600799B RID: 31131 RVA: 0x001C9575 File Offset: 0x001C7775
		// (set) Token: 0x0600799C RID: 31132 RVA: 0x001C957D File Offset: 0x001C777D
		public float Drag
		{
			get
			{
				return this._rigidbodyDrag;
			}
			set
			{
				this._rigidbodyDrag = value;
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x0600799D RID: 31133 RVA: 0x001C9586 File Offset: 0x001C7786
		public GameObject Ammo
		{
			get
			{
				return this._ammoObject;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x0600799E RID: 31134 RVA: 0x001C958E File Offset: 0x001C778E
		public ICollection<MeshRenderer> MeshRenderers
		{
			get
			{
				return this._meshRenderers;
			}
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x0600799F RID: 31135 RVA: 0x001C9596 File Offset: 0x001C7796
		public Collider SelfCollider
		{
			get
			{
				return this._selfCollider;
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060079A0 RID: 31136 RVA: 0x001C959E File Offset: 0x001C779E
		public Rigidbody Rigidbody
		{
			get
			{
				return this._rigidbody;
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x060079A1 RID: 31137 RVA: 0x001C95A6 File Offset: 0x001C77A6
		public Material ExplosionParticleMaterial
		{
			get
			{
				return this._explosionParticleMaterial;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x060079A2 RID: 31138 RVA: 0x001C95AE File Offset: 0x001C77AE
		public Gradient ThermalGradient
		{
			get
			{
				return this._thermalGradient;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x060079A3 RID: 31139 RVA: 0x001C95B6 File Offset: 0x001C77B6
		public Material ExplosionDebugMaterial
		{
			get
			{
				return this._explosionDebugMaterial;
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x060079A4 RID: 31140 RVA: 0x001C95BE File Offset: 0x001C77BE
		public GameObject DebugObject
		{
			get
			{
				return this._debugObject;
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x060079A5 RID: 31141 RVA: 0x001C95C6 File Offset: 0x001C77C6
		public SoundBank ExplosionSoundBank
		{
			get
			{
				return this._explosionSoundBank;
			}
		}

		// Token: 0x0400666B RID: 26219
		[SerializeField]
		private GameObject _ammoObject;

		// Token: 0x0400666C RID: 26220
		[SerializeField]
		private List<MeshRenderer> _meshRenderers = new List<MeshRenderer>();

		// Token: 0x0400666D RID: 26221
		[SerializeField]
		private float _weight;

		// Token: 0x0400666E RID: 26222
		[SerializeField]
		private float _startVelocity;

		// Token: 0x0400666F RID: 26223
		[SerializeField]
		private float _rigidbodyDrag;

		// Token: 0x04006670 RID: 26224
		[SerializeField]
		private float _collisionDrag;

		// Token: 0x04006671 RID: 26225
		[SerializeField]
		private Collider _selfCollider;

		// Token: 0x04006672 RID: 26226
		[SerializeField]
		private Rigidbody _rigidbody;

		// Token: 0x04006673 RID: 26227
		[SerializeField]
		private Material _explosionParticleMaterial;

		// Token: 0x04006674 RID: 26228
		[SerializeField]
		private Gradient _thermalGradient;

		// Token: 0x04006675 RID: 26229
		[SerializeField]
		private Material _explosionDebugMaterial;

		// Token: 0x04006676 RID: 26230
		[SerializeField]
		private GameObject _debugObject;

		// Token: 0x04006677 RID: 26231
		[Header("Sound")]
		[Space]
		[SerializeField]
		private SoundBank _explosionSoundBank;
	}
}
