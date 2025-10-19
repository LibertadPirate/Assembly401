using System;
using System.Collections;
using UnityEngine;

namespace EFT.Animals
{
	// Token: 0x020020F5 RID: 8437
	public class BirdBoidsSpawner : MonoBehaviour
	{
		// Token: 0x060107EB RID: 67563 RVA: 0x0022B941 File Offset: 0x00229B41
		public void Awake()
		{
			this.TransformCache = base.transform;
			this.Spawn();
		}

		// Token: 0x060107EC RID: 67564 RVA: 0x0022B955 File Offset: 0x00229B55
		public void Spawn()
		{
			if (this._count > 0)
			{
				this.Spawn(this._count);
			}
		}

		// Token: 0x060107ED RID: 67565 RVA: 0x0022B96C File Offset: 0x00229B6C
		public void Spawn(int count)
		{
			base.StartCoroutine(this.method_0(count));
		}

		// Token: 0x060107EE RID: 67566 RVA: 0x0022B97C File Offset: 0x00229B7C
		public IEnumerator method_0(int count)
		{
			BirdBoidsSpawner.Class3531 @class = new BirdBoidsSpawner.Class3531(0);
			@class.birdBoidsSpawner_0 = this;
			@class.count = count;
			return @class;
		}

		// Token: 0x0400CB20 RID: 52000
		[Header("Spawn")]
		[SerializeField]
		private GameObject[] _birdsPrefabs;

		// Token: 0x0400CB21 RID: 52001
		[SerializeField]
		private int _count;

		// Token: 0x0400CB22 RID: 52002
		[SerializeField]
		private float _spawnDelay = 5f;

		// Token: 0x0400CB23 RID: 52003
		[SerializeField]
		private float _spawnRadius = 10f;

		// Token: 0x0400CB24 RID: 52004
		[Header("Boids:")]
		[Header("Behaviour")]
		public float BaseSpeed = 6f;

		// Token: 0x0400CB25 RID: 52005
		public float CohesionRadius = 20f;

		// Token: 0x0400CB26 RID: 52006
		public float SeparationMaxSqrDistance = 25f;

		// Token: 0x0400CB27 RID: 52007
		public int MinBoidsForCohesion = 2;

		// Token: 0x0400CB28 RID: 52008
		public int MaxBoidsForCohesion = 5;

		// Token: 0x0400CB29 RID: 52009
		[Header("Update")]
		public float CalculationVelocityInterval = 1f;

		// Token: 0x0400CB2A RID: 52010
		public float UpdateDirectionInterval = 0.1f;

		// Token: 0x0400CB2B RID: 52011
		[Header("Mults")]
		public float VelocityMult = 1f;

		// Token: 0x0400CB2C RID: 52012
		public float SeparationMult = 1f;

		// Token: 0x0400CB2D RID: 52013
		public float CohesionMult = 1f;

		// Token: 0x0400CB2E RID: 52014
		public float AlignmentMult = 1f;

		// Token: 0x0400CB2F RID: 52015
		[Header("Swarm Center")]
		public float SwarmSqrRadius = 400f;

		// Token: 0x0400CB30 RID: 52016
		[HideInInspector]
		public Transform TransformCache;
	}
}
