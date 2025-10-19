using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter
{
	// Token: 0x02000B8F RID: 2959
	public class SplineTriggerChecker : BaseSplineEmitterCalculator
	{
		// Token: 0x06005CD2 RID: 23762 RVA: 0x003F46D0 File Offset: 0x003F28D0
		public override void Init(Transform target)
		{
			if (this._cachedTriggers.Count == 0)
			{
				Debug.LogError("No cached triggers found!");
				return;
			}
			this.dictionary_0.Clear();
			foreach (SplineTriggerAbstract splineTriggerAbstract in this._cachedTriggers)
			{
				this.dictionary_0[splineTriggerAbstract.GetInstanceID()] = splineTriggerAbstract;
			}
			this.float_0 = this._checkMaxRadius * this._checkMaxRadius;
			this.method_0();
			base.Init(target);
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x003F4774 File Offset: 0x003F2974
		public void method_0()
		{
			this.method_1();
			this.nativeArray_0 = new NativeArray<Vector3>(this._cachedTriggers.Count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			for (int i = 0; i < this._cachedTriggers.Count; i++)
			{
				SplineTriggerAbstract splineTriggerAbstract = this._cachedTriggers[i];
				this.nativeArray_0[i] = splineTriggerAbstract.transform.position;
			}
			this.nativeArray_1 = new NativeArray<int>(this.dictionary_0.Keys.ToArray<int>(), Allocator.Persistent);
			this.nativeParallelHashSet_0 = new NativeParallelHashSet<int>(this._cachedTriggers.Count, Allocator.Persistent);
		}

		// Token: 0x06005CD4 RID: 23764 RVA: 0x003F4814 File Offset: 0x003F2A14
		public void method_1()
		{
			this.jobHandle_0.Complete();
			if (this.nativeArray_0.IsCreated)
			{
				this.nativeArray_0.Dispose();
			}
			if (this.nativeArray_1.IsCreated)
			{
				this.nativeArray_1.Dispose();
			}
			if (this.nativeArray_1.IsCreated)
			{
				this.nativeParallelHashSet_0.Dispose();
			}
		}

		// Token: 0x06005CD5 RID: 23765 RVA: 0x003F4874 File Offset: 0x003F2A74
		public override void Tick()
		{
			if (!this.Initialized)
			{
				return;
			}
			base.Tick();
			if (Time.realtimeSinceStartup > this.float_1)
			{
				if (!base.IsInRange() || !this.method_2())
				{
					return;
				}
				SplineTriggerChecker.Struct231 jobData = new SplineTriggerChecker.Struct231
				{
					sqrDetectionMaxRadius = this.float_0,
					emitterPosition = base.EmitterPos,
					triggerPositions = this.nativeArray_0,
					triggerIDs = this.nativeArray_1,
					validTriggerIDs = this.nativeParallelHashSet_0.AsParallelWriter()
				};
				this.jobHandle_0 = jobData.Schedule(this._cachedTriggers.Count, 16, default(JobHandle));
			}
		}

		// Token: 0x06005CD6 RID: 23766 RVA: 0x003F4928 File Offset: 0x003F2B28
		public override void LateTick(float dt = 1f)
		{
			if (!this.Initialized)
			{
				return;
			}
			base.LateTick(dt);
			if (Time.realtimeSinceStartup > this.float_1)
			{
				this.jobHandle_0.Complete();
				this.float_1 = Time.realtimeSinceStartup + this._checkCooldown;
				if (!base.IsInRange())
				{
					this.nativeParallelHashSet_0.Clear();
					return;
				}
				if (!this.method_2())
				{
					return;
				}
				foreach (int key in this.nativeParallelHashSet_0)
				{
					SplineTriggerAbstract splineTriggerAbstract;
					if (this.dictionary_0.TryGetValue(key, out splineTriggerAbstract))
					{
						splineTriggerAbstract.PushTrigger();
					}
				}
			}
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x001B632B File Offset: 0x001B452B
		public bool method_2()
		{
			int num = GClass940.IsPositionIdentical(base.EmitterPos, this.vector3_0, this._checkPositionDiff) ? 1 : 0;
			this.vector3_0 = base.EmitterPos;
			return num == 0;
		}

		// Token: 0x06005CD8 RID: 23768 RVA: 0x001B6353 File Offset: 0x001B4553
		public override void OnDestroy()
		{
			this.method_1();
			base.OnDestroy();
		}

		// Token: 0x04005200 RID: 20992
		[SerializeField]
		private float _checkCooldown = 0.1f;

		// Token: 0x04005201 RID: 20993
		[SerializeField]
		private float _checkMaxRadius = 5f;

		// Token: 0x04005202 RID: 20994
		[SerializeField]
		private float _checkPositionDiff = 0.1f;

		// Token: 0x04005203 RID: 20995
		[SerializeField]
		private List<SplineTriggerAbstract> _cachedTriggers = new List<SplineTriggerAbstract>();

		// Token: 0x04005204 RID: 20996
		private readonly Dictionary<int, SplineTriggerAbstract> dictionary_0 = new Dictionary<int, SplineTriggerAbstract>();

		// Token: 0x04005205 RID: 20997
		private float float_0;

		// Token: 0x04005206 RID: 20998
		private float float_1;

		// Token: 0x04005207 RID: 20999
		private Vector3 vector3_0;

		// Token: 0x04005208 RID: 21000
		private JobHandle jobHandle_0;

		// Token: 0x04005209 RID: 21001
		private Vector3 vector3_1;

		// Token: 0x0400520A RID: 21002
		private NativeArray<Vector3> nativeArray_0;

		// Token: 0x0400520B RID: 21003
		private NativeArray<int> nativeArray_1;

		// Token: 0x0400520C RID: 21004
		private NativeParallelHashSet<int> nativeParallelHashSet_0;

		// Token: 0x020026DA RID: 9946
		[BurstCompile]
		public struct Struct231 : IJobParallelFor
		{
			// Token: 0x06011AC9 RID: 72393 RVA: 0x0066D714 File Offset: 0x0066B914
			public void Execute(int index)
			{
				if (math.lengthsq(this.emitterPosition - this.triggerPositions[index]) > this.sqrDetectionMaxRadius)
				{
					return;
				}
				this.validTriggerIDs.Add(this.triggerIDs[index]);
			}

			// Token: 0x0400E24F RID: 57935
			[ReadOnly]
			public float sqrDetectionMaxRadius;

			// Token: 0x0400E250 RID: 57936
			[ReadOnly]
			public Vector3 emitterPosition;

			// Token: 0x0400E251 RID: 57937
			[ReadOnly]
			public NativeArray<Vector3> triggerPositions;

			// Token: 0x0400E252 RID: 57938
			[ReadOnly]
			public NativeArray<int> triggerIDs;

			// Token: 0x0400E253 RID: 57939
			public NativeParallelHashSet<int>.ParallelWriter validTriggerIDs;
		}
	}
}
