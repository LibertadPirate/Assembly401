using System;
using BezierSplineTools;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC0 RID: 7360
	public class CarExtraction : ExfiltrationSubscriber
	{
		// Token: 0x0600E0F4 RID: 57588 RVA: 0x00598C44 File Offset: 0x00596E44
		public override void Dispose()
		{
			if (this.Driver != null)
			{
				this.Driver.AudioSource.transform.parent = null;
				this.Driver.AudioSource.gameObject.SetActive(false);
			}
			base.Dispose();
			UnityEngine.Object.Destroy(base.gameObject);
			if (this.Driver != null)
			{
				this.Driver.enabled = false;
			}
		}

		// Token: 0x0600E0F5 RID: 57589 RVA: 0x00598CB8 File Offset: 0x00596EB8
		public override void Play(bool force = false)
		{
			if (force)
			{
				this.Dispose();
				return;
			}
			this.bool_0 = false;
			this.Driver.enabled = true;
			if (this.Driver.AudioSource.enabled)
			{
				this.Driver.AudioSource.PlayOneShot(this.Driver.OnStartSound);
			}
			this.float_1 = 45f;
		}

		// Token: 0x0600E0F6 RID: 57590 RVA: 0x00598D1C File Offset: 0x00596F1C
		public void Update()
		{
			if (this.bool_0)
			{
				return;
			}
			this.float_0 = this.Spline.ClosestTimeOnBezier(this.Driver.transform.position, this.float_0, 0.02f, this.float_0 + 0.041f);
			float num = this.float_0 + this.Step;
			if (num < 1f)
			{
				this.Driver.Steer(this.Spline.GetPoint(num));
			}
			else
			{
				this.Dispose();
			}
			this.float_1 -= Time.deltaTime;
			if (this.float_1 <= 0f)
			{
				this.Dispose();
			}
		}

		// Token: 0x0400A9E0 RID: 43488
		public BezierSpline Spline;

		// Token: 0x0400A9E1 RID: 43489
		public WheelDrive Driver;

		// Token: 0x0400A9E2 RID: 43490
		public float _previousT;

		// Token: 0x0400A9E3 RID: 43491
		public float Step = 0.1f;

		// Token: 0x0400A9E4 RID: 43492
		private float float_0;

		// Token: 0x0400A9E5 RID: 43493
		private float float_1;

		// Token: 0x0400A9E6 RID: 43494
		private const float float_2 = 45f;

		// Token: 0x0400A9E7 RID: 43495
		private bool bool_0 = true;
	}
}
