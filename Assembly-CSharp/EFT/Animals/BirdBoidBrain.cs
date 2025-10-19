using System;
using System.Collections;
using UnityEngine;

namespace EFT.Animals
{
	// Token: 0x020020F4 RID: 8436
	[RequireComponent(typeof(Bird))]
	public class BirdBoidBrain : MonoBehaviour
	{
		// Token: 0x060107E5 RID: 67557 RVA: 0x0022B912 File Offset: 0x00229B12
		public void Init(BirdBoidsSpawner swarmBrain)
		{
			this._swarmBrain = swarmBrain;
		}

		// Token: 0x060107E6 RID: 67558 RVA: 0x0062EC2C File Offset: 0x0062CE2C
		public void Start()
		{
			this.TransformCache = base.transform;
			this._bird = base.GetComponent<Bird>();
			this._collider = base.gameObject.AddComponent<SphereCollider>();
			this._collider.isTrigger = true;
			this._layersMask = LayerMask.GetMask(new string[]
			{
				"Water"
			});
			base.gameObject.layer = LayerMask.NameToLayer("Water");
			base.StartCoroutine(this.CalculateVelocity());
			base.StartCoroutine(this.UpdateBirdDirection());
		}

		// Token: 0x060107E7 RID: 67559 RVA: 0x0062ECB8 File Offset: 0x0062CEB8
		public void Update()
		{
			Vector3 a = this.TransformCache.position - this._swarmBrain.TransformCache.position;
			if (a.sqrMagnitude > this._swarmBrain.SwarmSqrRadius)
			{
				this.Velocity -= a / (this._swarmBrain.SwarmSqrRadius / 2f);
			}
			this.TransformCache.position += this.Velocity * Time.deltaTime * this._swarmBrain.VelocityMult;
		}

		// Token: 0x060107E8 RID: 67560 RVA: 0x0022B91B File Offset: 0x00229B1B
		public IEnumerator CalculateVelocity()
		{
			BirdBoidBrain.Class3529 @class = new BirdBoidBrain.Class3529(0);
			@class.birdBoidBrain_0 = this;
			return @class;
		}

		// Token: 0x060107E9 RID: 67561 RVA: 0x0022B92A File Offset: 0x00229B2A
		public IEnumerator UpdateBirdDirection()
		{
			BirdBoidBrain.Class3530 @class = new BirdBoidBrain.Class3530(0);
			@class.birdBoidBrain_0 = this;
			return @class;
		}

		// Token: 0x0400CB16 RID: 51990
		protected const string _birdsLayer = "Water";

		// Token: 0x0400CB17 RID: 51991
		protected Bird _bird;

		// Token: 0x0400CB18 RID: 51992
		protected int _layersMask;

		// Token: 0x0400CB19 RID: 51993
		protected SphereCollider _collider;

		// Token: 0x0400CB1A RID: 51994
		protected Vector3 _cohesion;

		// Token: 0x0400CB1B RID: 51995
		protected Vector3 _separation;

		// Token: 0x0400CB1C RID: 51996
		protected Vector3 _alignment;

		// Token: 0x0400CB1D RID: 51997
		[HideInInspector]
		public Vector3 Velocity;

		// Token: 0x0400CB1E RID: 51998
		[HideInInspector]
		public Transform TransformCache;

		// Token: 0x0400CB1F RID: 51999
		protected BirdBoidsSpawner _swarmBrain;
	}
}
