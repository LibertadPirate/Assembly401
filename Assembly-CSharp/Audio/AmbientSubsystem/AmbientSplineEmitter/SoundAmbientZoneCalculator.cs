using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter
{
	// Token: 0x02000B86 RID: 2950
	public class SoundAmbientZoneCalculator : BaseSplineEmitterCalculator
	{
		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06005C66 RID: 23654 RVA: 0x001B5EBC File Offset: 0x001B40BC
		public bool Boolean_0
		{
			get
			{
				return Mathf.Approximately(this.float_0, this.float_1);
			}
		}

		// Token: 0x06005C67 RID: 23655 RVA: 0x003F34BC File Offset: 0x003F16BC
		public override void Init(Transform target)
		{
			base.Init(target);
			this.nativeArray_0 = new NativeArray<Struct225>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.class822_0 = new Class822(this.Points, this.vector3_0, this.vector3_1, this.nativeArray_0, this._resolution, this._calculationRadius);
			this.bool_0 = true;
			this.bool_1 = true;
			this.bool_2 = true;
		}

		// Token: 0x06005C68 RID: 23656 RVA: 0x003F3524 File Offset: 0x003F1724
		public override void CalculatePoints()
		{
			base.CalculatePoints();
			this.vector3_0 = new Vector3[this._resolution];
			this.vector3_1 = new Vector3[this._resolution];
			for (int i = 0; i <= this._resolution; i++)
			{
				if (i > 0)
				{
					this.vector3_0[i - 1] = this.Points[i - 1];
					this.vector3_1[i - 1] = this.Points[i];
				}
			}
		}

		// Token: 0x06005C69 RID: 23657 RVA: 0x001B5ECF File Offset: 0x001B40CF
		public override void OnTick()
		{
			this.method_0();
			base.OnTick();
		}

		// Token: 0x06005C6A RID: 23658 RVA: 0x003F35A4 File Offset: 0x003F17A4
		public override void OnLateTick(float dt)
		{
			if (!this.bool_2)
			{
				return;
			}
			if (base.IsInRange())
			{
				if (!this.nativeArray_0.IsCreated)
				{
					return;
				}
				if (!(base.TargetPos != this.vector3_2) && !this.bool_0)
				{
					if (!this.Boolean_0)
					{
						this.method_1(this.float_1, dt);
					}
				}
				else
				{
					this.bool_1 = false;
					this.jobHandle_0.Complete();
					Struct225 @struct = this.nativeArray_0[0];
					if (!@struct.withinRange)
					{
						return;
					}
					this.struct225_0 = @struct;
					Vector3 vector = this.vector3_2 + this.struct225_0.averageDirection * (float)this.struct225_0.closestDistance;
					float value = this.method_5();
					this._splineEmitter.Translate(new Vector3(vector.x, this.struct225_0.closestPoint.y, vector.z));
					this._splineEmitter.ScaleMaxDistance(value);
					this.float_1 = this.method_4();
					if (this.bool_0)
					{
						dt = 1f;
					}
					this.method_1(this.float_1, dt);
					this.vector3_2 = base.TargetPos;
					this.nativeArray_0[0] = default(Struct225);
					this.bool_0 = false;
				}
			}
			else if (this.float_1 >= 1f && this.Boolean_0)
			{
				if (!this.bool_1)
				{
					this.method_7();
				}
			}
			else
			{
				this.float_1 = 1f;
				this.method_1(this.float_1, dt);
			}
			base.OnLateTick(dt);
		}

		// Token: 0x06005C6B RID: 23659 RVA: 0x003F373C File Offset: 0x003F193C
		public void method_0()
		{
			if (this.Initialized && base.IsInRange() && base.TargetPos != this.vector3_2)
			{
				this.jobHandle_0 = this.class822_0.Schedule(this.jobHandle_0, base.TargetPos);
			}
		}

		// Token: 0x06005C6C RID: 23660 RVA: 0x001B5EDD File Offset: 0x001B40DD
		public void method_1(float targetValue, float dt)
		{
			this.method_3(targetValue, dt);
			this.method_2(targetValue, dt);
		}

		// Token: 0x06005C6D RID: 23661 RVA: 0x003F378C File Offset: 0x003F198C
		public void method_2(float targetValue, float dt)
		{
			float value = Mathf.Lerp(this.float_0, targetValue, dt * this._blendSpeed);
			this._splineEmitter.UpdateSpread(value);
			this.float_0 = value;
		}

		// Token: 0x06005C6E RID: 23662 RVA: 0x003F37C4 File Offset: 0x003F19C4
		public void method_3(float targetValue, float dt)
		{
			float value = Mathf.Lerp(this.float_0, targetValue, dt * this._blendSpeed);
			if (this._spline.Loop && this.struct225_0.isInside)
			{
				this._splineEmitter.UpdateSpatialBlend(value);
				this.float_2 = value;
				return;
			}
			if (this.float_2 > 0f && this.float_2 < 1f)
			{
				float value2 = Mathf.Lerp(this.float_2, 1f, dt * this._blendSpeed);
				this._splineEmitter.UpdateSpatialBlend(value2);
				this.float_2 = value2;
			}
		}

		// Token: 0x06005C6F RID: 23663 RVA: 0x001B5EEF File Offset: 0x001B40EF
		public float method_4()
		{
			return (float)((!this._spline.Loop || !this.struct225_0.isInside) ? this.struct225_0.averageSpread : 0.0);
		}

		// Token: 0x06005C70 RID: 23664 RVA: 0x001B5F22 File Offset: 0x001B4122
		public float method_5()
		{
			if (this._spline.Loop && this.struct225_0.isInside)
			{
				return float.MaxValue;
			}
			return 0f;
		}

		// Token: 0x06005C71 RID: 23665 RVA: 0x001B5F49 File Offset: 0x001B4149
		public void method_6()
		{
			if (!this.nativeArray_0.IsCreated)
			{
				return;
			}
			this.class822_0.Dispose();
			this.nativeArray_0.Dispose();
		}

		// Token: 0x06005C72 RID: 23666 RVA: 0x003F385C File Offset: 0x003F1A5C
		public void method_7()
		{
			this.bool_1 = true;
			this.jobHandle_0.Complete();
			Vector3 position = this.Points[0];
			this._splineEmitter.Translate(position);
			this._splineEmitter.ScaleMaxDistance(0f);
			this._splineEmitter.UpdateSpatialBlend(1f);
			this._splineEmitter.UpdateSpread(1f);
			this.float_1 = 1f;
		}

		// Token: 0x06005C73 RID: 23667 RVA: 0x001B5F6F File Offset: 0x001B416F
		public override void OnDestroy()
		{
			this.jobHandle_0.Complete();
			this.method_6();
			base.OnDestroy();
		}

		// Token: 0x040051D3 RID: 20947
		[SerializeField]
		private float _blendSpeed = 3f;

		// Token: 0x040051D4 RID: 20948
		private Vector3[] vector3_0;

		// Token: 0x040051D5 RID: 20949
		private Vector3[] vector3_1;

		// Token: 0x040051D6 RID: 20950
		private NativeArray<Struct225> nativeArray_0;

		// Token: 0x040051D7 RID: 20951
		private Struct225 struct225_0;

		// Token: 0x040051D8 RID: 20952
		private JobHandle jobHandle_0;

		// Token: 0x040051D9 RID: 20953
		private Class822 class822_0;

		// Token: 0x040051DA RID: 20954
		private float float_0;

		// Token: 0x040051DB RID: 20955
		private float float_1;

		// Token: 0x040051DC RID: 20956
		private float float_2;

		// Token: 0x040051DD RID: 20957
		private bool bool_0;

		// Token: 0x040051DE RID: 20958
		private bool bool_1;

		// Token: 0x040051DF RID: 20959
		private Vector3 vector3_2;

		// Token: 0x040051E0 RID: 20960
		private bool bool_2;
	}
}
