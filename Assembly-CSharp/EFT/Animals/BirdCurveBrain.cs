using System;
using BezierSplineTools;
using UnityEngine;

namespace EFT.Animals
{
	// Token: 0x020020F6 RID: 8438
	[RequireComponent(typeof(Bird))]
	public class BirdCurveBrain : UpdateInEditorSystemComponent<BirdCurveBrain>
	{
		// Token: 0x060107F0 RID: 67568 RVA: 0x0022B992 File Offset: 0x00229B92
		public void Awake()
		{
			if (this._spline != null)
			{
				this.Init(this._spline);
			}
		}

		// Token: 0x060107F1 RID: 67569 RVA: 0x0062EE00 File Offset: 0x0062D000
		public void RecalculateSpeed(Vector3 direction)
		{
			Vector3 a = direction * this._baseSpeed;
			this._currentSpeed = (a + this._gForce * this._gForceMult).magnitude;
			this._currentDuration = this._splineLength / this._currentSpeed;
		}

		// Token: 0x060107F2 RID: 67570 RVA: 0x0062EE54 File Offset: 0x0062D054
		public override void ManualUpdate(float deltaTime)
		{
			this._currentSplineTime += deltaTime / this._currentDuration;
			if (this._currentSplineTime > 1f)
			{
				this._currentSplineTime = 1f;
			}
			Vector3 pointWithCurvesLengthCache = this._spline.GetPointWithCurvesLengthCache(this._currentSplineTime);
			Vector3 directionWithCurvesLengthCache = this._spline.GetDirectionWithCurvesLengthCache(this._currentSplineTime);
			this._bird.transform.position = pointWithCurvesLengthCache;
			this._bird.SetDirection(directionWithCurvesLengthCache, this._currentSpeed);
			if (this._currentSplineTime >= 1f)
			{
				this._currentSplineTime = 0f;
			}
			this.RecalculateSpeed(directionWithCurvesLengthCache);
		}

		// Token: 0x060107F3 RID: 67571 RVA: 0x0062EEF4 File Offset: 0x0062D0F4
		public void Init(BezierSpline spline)
		{
			this._spline = spline;
			this._bird = base.GetComponent<Bird>();
			this._spline.CreateCurvesLengthCache(0.1f);
			this._splineLength = this._spline.GetLengthFromChache();
			this.RecalculateSpeed(Vector3.forward);
		}

		// Token: 0x0400CB31 RID: 52017
		[SerializeField]
		protected BezierSpline _spline;

		// Token: 0x0400CB32 RID: 52018
		[SerializeField]
		protected float _baseSpeed = 6f;

		// Token: 0x0400CB33 RID: 52019
		[SerializeField]
		protected float _gForceMult = 0.1f;

		// Token: 0x0400CB34 RID: 52020
		protected Vector3 _gForce = new Vector3(0f, -9.8f, 0f);

		// Token: 0x0400CB35 RID: 52021
		protected Bird _bird;

		// Token: 0x0400CB36 RID: 52022
		protected float _splineLength;

		// Token: 0x0400CB37 RID: 52023
		protected float _currentSpeed;

		// Token: 0x0400CB38 RID: 52024
		protected float _currentDuration;

		// Token: 0x0400CB39 RID: 52025
		protected float _currentSplineTime;
	}
}
