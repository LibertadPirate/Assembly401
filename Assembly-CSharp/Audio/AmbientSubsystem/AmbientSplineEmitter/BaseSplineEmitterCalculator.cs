using System;
using BezierSplineTools;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter
{
	// Token: 0x02000B84 RID: 2948
	public class BaseSplineEmitterCalculator : MonoBehaviour, GInterface109
	{
		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06005C58 RID: 23640 RVA: 0x001B5E35 File Offset: 0x001B4035
		public Vector3 TargetPos
		{
			get
			{
				return this.transform_0.position;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06005C59 RID: 23641 RVA: 0x001B5E42 File Offset: 0x001B4042
		public Vector3 EmitterPos
		{
			get
			{
				return this._splineEmitter.EmitterPosition;
			}
		}

		// Token: 0x06005C5A RID: 23642 RVA: 0x003F33C0 File Offset: 0x003F15C0
		public virtual void Init(Transform target)
		{
			if (this._spline == null)
			{
				Debug.LogError("For correct work you need to set Spline Object");
				return;
			}
			this.CalculatePoints();
			double num = (double)this._calculationRadius + this.double_0 + 1.0;
			this.double_1 = num * num;
			this.transform_0 = target;
			this.transform_1 = this._splineEmitter.transform;
			this.Initialized = true;
		}

		// Token: 0x06005C5B RID: 23643 RVA: 0x001B5E4F File Offset: 0x001B404F
		public virtual void Tick()
		{
			if (!this.Initialized)
			{
				return;
			}
			this.OnTick();
		}

		// Token: 0x06005C5C RID: 23644 RVA: 0x001B5E60 File Offset: 0x001B4060
		public virtual void LateTick(float dt = 1f)
		{
			if (!this.Initialized)
			{
				return;
			}
			this.OnLateTick(dt);
		}

		// Token: 0x06005C5D RID: 23645 RVA: 0x001B5E72 File Offset: 0x001B4072
		public virtual void OnTick()
		{
		}

		// Token: 0x06005C5E RID: 23646 RVA: 0x001B5E74 File Offset: 0x001B4074
		public virtual void OnLateTick(float dt)
		{
		}

		// Token: 0x06005C5F RID: 23647 RVA: 0x003F3430 File Offset: 0x003F1630
		public virtual void CalculatePoints()
		{
			this.Points = new Vector3[this._resolution + 1];
			for (int i = 0; i <= this._resolution; i++)
			{
				this.Points[i] = this._spline.GetPoint((float)i / (float)this._resolution);
				double num = (double)Vector3.Distance(this._spline.gameObject.transform.position, this.Points[i]);
				if (num > this.double_0)
				{
					this.double_0 = num;
				}
			}
		}

		// Token: 0x06005C60 RID: 23648 RVA: 0x001B5E76 File Offset: 0x001B4076
		public bool IsInRange()
		{
			return (double)Vector3.SqrMagnitude(this.TargetPos - this.transform_1.position) <= this.double_1;
		}

		// Token: 0x06005C61 RID: 23649 RVA: 0x001B5E9F File Offset: 0x001B409F
		public virtual void OnDestroy()
		{
		}

		// Token: 0x040051C7 RID: 20935
		protected const float MIN_SPREAD_VALUE = 0f;

		// Token: 0x040051C8 RID: 20936
		protected const float MAX_SPREAD_VALUE = 1f;

		// Token: 0x040051C9 RID: 20937
		[SerializeField]
		protected AbstractSplineMappedEmitter _splineEmitter;

		// Token: 0x040051CA RID: 20938
		[SerializeField]
		protected BezierSpline _spline;

		// Token: 0x040051CB RID: 20939
		[Range(2f, 100f)]
		[SerializeField]
		protected int _resolution = 10;

		// Token: 0x040051CC RID: 20940
		[Range(0f, 1000f)]
		[SerializeField]
		protected float _calculationRadius = 20f;

		// Token: 0x040051CD RID: 20941
		protected Vector3[] Points;

		// Token: 0x040051CE RID: 20942
		protected bool Initialized;

		// Token: 0x040051CF RID: 20943
		private Transform transform_0;

		// Token: 0x040051D0 RID: 20944
		private Transform transform_1;

		// Token: 0x040051D1 RID: 20945
		private double double_0;

		// Token: 0x040051D2 RID: 20946
		private double double_1;
	}
}
