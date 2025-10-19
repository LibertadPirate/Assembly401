using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A7C RID: 2684
	[RequireComponent(typeof(AudioHighPassFilter))]
	public class SpatialHighPassFilter : AudioFilter
	{
		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06005632 RID: 22066 RVA: 0x001B1B08 File Offset: 0x001AFD08
		// (set) Token: 0x06005633 RID: 22067 RVA: 0x001B1B10 File Offset: 0x001AFD10
		public float CutoffFrequency { get; set; }

		// Token: 0x06005634 RID: 22068 RVA: 0x001B1B19 File Offset: 0x001AFD19
		public override void OnAwake()
		{
			if (this._filter == null)
			{
				this._filter = base.GetComponent<AudioHighPassFilter>();
			}
			base.OnAwake();
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x001B1B3B File Offset: 0x001AFD3B
		public override void SetActive(bool active)
		{
			if (this._isActive == active)
			{
				return;
			}
			this._filter.enabled = active;
			base.SetActive(active);
		}

		// Token: 0x06005636 RID: 22070 RVA: 0x001B1B5A File Offset: 0x001AFD5A
		public override void ResetFilter()
		{
			if (this._filter == null)
			{
				return;
			}
			this.float_5 = 10f;
			this._filter.cutoffFrequency = 10f;
			base.FilterLevel = 0f;
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x001B1B91 File Offset: 0x001AFD91
		public void SetFilterCurve(AnimationCurve filterCurve)
		{
			this.animationCurve_0 = filterCurve;
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x001B1B9A File Offset: 0x001AFD9A
		public void SetMaxCutoffFrequency(float frequency)
		{
			if (frequency <= 10f)
			{
				return;
			}
			this.float_5 = frequency;
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x001B1BAC File Offset: 0x001AFDAC
		public override void SetFilterParams(float value, bool applyImmediately = false, ESoundOcclusionType occlusionType = ESoundOcclusionType.FullOcclusion)
		{
			base.FilterLevel = value;
			if (applyImmediately)
			{
				this.CalculateFrequency(1f);
			}
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x001B1BC3 File Offset: 0x001AFDC3
		public override void SetResonance(float value)
		{
			if (!base.Initialized)
			{
				return;
			}
			this._filter.highpassResonanceQ = value;
		}

		// Token: 0x0600563B RID: 22075 RVA: 0x001B1BDA File Offset: 0x001AFDDA
		public bool method_0()
		{
			return Mathf.Abs(this._filter.cutoffFrequency - this.float_4) > 1f;
		}

		// Token: 0x0600563C RID: 22076 RVA: 0x003DE458 File Offset: 0x003DC658
		public override void CalculateFrequency(float time)
		{
			if (!base.Initialized)
			{
				return;
			}
			float b = Mathf.Clamp(this.animationCurve_0.Evaluate(base.FilterLevel), 10f, this.float_5);
			this.float_4 = Mathf.Lerp(this._filter.cutoffFrequency, b, time * 10f);
			if (!this.method_0())
			{
				return;
			}
			this._filter.cutoffFrequency = this.float_4;
			this.CutoffFrequency = this.float_4;
		}

		// Token: 0x04004BD4 RID: 19412
		private const float float_1 = 10f;

		// Token: 0x04004BD5 RID: 19413
		private const float float_2 = 10f;

		// Token: 0x04004BD6 RID: 19414
		private const float float_3 = 1f;

		// Token: 0x04004BD7 RID: 19415
		[SerializeField]
		private AudioHighPassFilter _filter;

		// Token: 0x04004BD8 RID: 19416
		private float float_4;

		// Token: 0x04004BD9 RID: 19417
		private AnimationCurve animationCurve_0 = new AnimationCurve();

		// Token: 0x04004BDA RID: 19418
		private float float_5;

		// Token: 0x04004BDB RID: 19419
		[CompilerGenerated]
		private float float_6;
	}
}
