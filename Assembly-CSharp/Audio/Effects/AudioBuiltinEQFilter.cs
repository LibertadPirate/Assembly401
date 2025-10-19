using System;
using UnityEngine;

namespace Audio.Effects
{
	// Token: 0x02000A72 RID: 2674
	[RequireComponent(typeof(AudioHighPassFilter), typeof(AudioLowPassFilter))]
	public class AudioBuiltinEQFilter : AudioEQFilterBase
	{
		// Token: 0x060055EC RID: 21996 RVA: 0x001B1800 File Offset: 0x001AFA00
		public override void InitializeComponents()
		{
			if (this._highPassFilter == null)
			{
				this._highPassFilter = base.GetComponent<AudioHighPassFilter>();
			}
			if (this._lowPassFilter == null)
			{
				this._lowPassFilter = base.GetComponent<AudioLowPassFilter>();
			}
		}

		// Token: 0x060055ED RID: 21997 RVA: 0x001B1836 File Offset: 0x001AFA36
		public override void ApplyHighPass(float frequency, float q)
		{
			this._highPassFilter.cutoffFrequency = frequency;
			this._highPassFilter.highpassResonanceQ = q;
		}

		// Token: 0x060055EE RID: 21998 RVA: 0x001B1850 File Offset: 0x001AFA50
		public override void ApplyLowPass(float frequency, float q)
		{
			this._lowPassFilter.cutoffFrequency = frequency;
			this._lowPassFilter.lowpassResonanceQ = q;
		}

		// Token: 0x060055EF RID: 21999 RVA: 0x001B186A File Offset: 0x001AFA6A
		public override void OnHighPassEnabled(bool targetState)
		{
			this._highPassFilter.enabled = targetState;
			if (targetState)
			{
				this.ApplyHighPass(this._currentHpf, this._currentHpfQ);
			}
		}

		// Token: 0x060055F0 RID: 22000 RVA: 0x001B188D File Offset: 0x001AFA8D
		public override void OnLowPassEnabled(bool targetState)
		{
			this._lowPassFilter.enabled = targetState;
			if (targetState)
			{
				this.ApplyLowPass(this._currentLpf, this._currentLpfQ);
			}
		}

		// Token: 0x060055F1 RID: 22001 RVA: 0x001B18B0 File Offset: 0x001AFAB0
		public override void OnSetActive(bool active)
		{
			this._lowPassFilter.enabled = active;
			this._highPassFilter.enabled = active;
			base.enabled = active;
		}

		// Token: 0x04004BA6 RID: 19366
		[SerializeField]
		private AudioHighPassFilter _highPassFilter;

		// Token: 0x04004BA7 RID: 19367
		[SerializeField]
		private AudioLowPassFilter _lowPassFilter;
	}
}
