using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A7D RID: 2685
	[RequireComponent(typeof(AudioLowPassFilter))]
	public class SpatialLowPassFilter : AudioFilter
	{
		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600563E RID: 22078 RVA: 0x001B1C0D File Offset: 0x001AFE0D
		// (set) Token: 0x0600563F RID: 22079 RVA: 0x001B1C15 File Offset: 0x001AFE15
		public float CutoffFrequency { get; set; }

		// Token: 0x06005640 RID: 22080 RVA: 0x001B1C1E File Offset: 0x001AFE1E
		public override void OnAwake()
		{
			if (this._filter == null)
			{
				this._filter = base.GetComponent<AudioLowPassFilter>();
			}
			base.OnAwake();
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x001B1C40 File Offset: 0x001AFE40
		public override void SetActive(bool active)
		{
			if (this._isActive == active)
			{
				return;
			}
			this._filter.enabled = active;
			base.SetActive(active);
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x001B1C5F File Offset: 0x001AFE5F
		public void SetOcclusionCurves(AnimationCurve obstructionCurve, AnimationCurve propagationCurve)
		{
			this.animationCurve_0 = obstructionCurve;
			this.animationCurve_1 = propagationCurve;
			this.animationCurve_2 = propagationCurve;
		}

		// Token: 0x06005643 RID: 22083 RVA: 0x001B1C76 File Offset: 0x001AFE76
		public override void ResetFilter()
		{
			if (this._filter == null)
			{
				return;
			}
			this.float_4 = 22000f;
			this._filter.cutoffFrequency = 22000f;
			base.FilterLevel = 0f;
		}

		// Token: 0x06005644 RID: 22084 RVA: 0x001B1CA7 File Offset: 0x001AFEA7
		public override void SetFilterParams(float value, bool applyImmediately = false, ESoundOcclusionType occlusionType = ESoundOcclusionType.FullOcclusion)
		{
			base.FilterLevel = value;
			this.animationCurve_2 = ((occlusionType == ESoundOcclusionType.Obstruction) ? this.animationCurve_0 : this.animationCurve_1);
			if (applyImmediately)
			{
				this.CalculateFrequency(1f);
			}
		}

		// Token: 0x06005645 RID: 22085 RVA: 0x001B1CD6 File Offset: 0x001AFED6
		public override void SetResonance(float value)
		{
			if (!base.Initialized)
			{
				return;
			}
			this._filter.lowpassResonanceQ = value;
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x001B1CED File Offset: 0x001AFEED
		public bool method_0()
		{
			return Mathf.Abs(this._filter.cutoffFrequency - this.float_6) > 10f;
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x001B1D0D File Offset: 0x001AFF0D
		public void SetHighestFrequency(float frequency)
		{
			this.float_4 = frequency;
		}

		// Token: 0x06005648 RID: 22088 RVA: 0x001B1D16 File Offset: 0x001AFF16
		public void SetLowerFrequency(float frequency)
		{
			if (frequency >= this.float_4)
			{
				return;
			}
			this.float_5 = frequency;
		}

		// Token: 0x06005649 RID: 22089 RVA: 0x003DE4D4 File Offset: 0x003DC6D4
		public override void CalculateFrequency(float time)
		{
			if (!base.Initialized)
			{
				return;
			}
			float b = Mathf.Clamp(this.animationCurve_2.Evaluate(base.FilterLevel), this.float_5, this.float_4);
			this.float_6 = Mathf.Lerp(this._filter.cutoffFrequency, b, time * 10f);
			if (!this.method_0())
			{
				return;
			}
			this._filter.cutoffFrequency = this.float_6;
			this.CutoffFrequency = this.float_6;
		}

		// Token: 0x04004BDC RID: 19420
		private const float float_1 = 10f;

		// Token: 0x04004BDD RID: 19421
		private const float float_2 = 10f;

		// Token: 0x04004BDE RID: 19422
		private const float float_3 = 22000f;

		// Token: 0x04004BDF RID: 19423
		[SerializeField]
		private AudioLowPassFilter _filter;

		// Token: 0x04004BE0 RID: 19424
		private float float_4 = 22000f;

		// Token: 0x04004BE1 RID: 19425
		private float float_5 = 5000f;

		// Token: 0x04004BE2 RID: 19426
		private AnimationCurve animationCurve_0 = new AnimationCurve();

		// Token: 0x04004BE3 RID: 19427
		private AnimationCurve animationCurve_1 = new AnimationCurve();

		// Token: 0x04004BE4 RID: 19428
		private AnimationCurve animationCurve_2 = new AnimationCurve();

		// Token: 0x04004BE5 RID: 19429
		private float float_6;

		// Token: 0x04004BE6 RID: 19430
		[CompilerGenerated]
		private float float_7;
	}
}
