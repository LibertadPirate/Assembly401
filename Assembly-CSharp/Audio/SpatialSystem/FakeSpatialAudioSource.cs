using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AA8 RID: 2728
	public class FakeSpatialAudioSource : BaseSpatialAudioSource
	{
		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060057BC RID: 22460 RVA: 0x001B2A50 File Offset: 0x001B0C50
		// (set) Token: 0x060057BD RID: 22461 RVA: 0x001B2A58 File Offset: 0x001B0C58
		public override bool EnableSpatialization { get; set; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060057BE RID: 22462 RVA: 0x001B2A61 File Offset: 0x001B0C61
		// (set) Token: 0x060057BF RID: 22463 RVA: 0x001B2A69 File Offset: 0x001B0C69
		public override float HrtfIntensity { get; set; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060057C0 RID: 22464 RVA: 0x001B2A72 File Offset: 0x001B0C72
		// (set) Token: 0x060057C1 RID: 22465 RVA: 0x001B2A7A File Offset: 0x001B0C7A
		public override float DirectivityIntensity { get; set; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060057C2 RID: 22466 RVA: 0x001B2A83 File Offset: 0x001B0C83
		// (set) Token: 0x060057C3 RID: 22467 RVA: 0x001B2A8B File Offset: 0x001B0C8B
		public override bool EnableReverb { get; set; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060057C4 RID: 22468 RVA: 0x001B2A94 File Offset: 0x001B0C94
		// (set) Token: 0x060057C5 RID: 22469 RVA: 0x001B2A9C File Offset: 0x001B0C9C
		public override bool EnableDirectSound { get; set; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060057C6 RID: 22470 RVA: 0x001B2AA5 File Offset: 0x001B0CA5
		// (set) Token: 0x060057C7 RID: 22471 RVA: 0x001B2AAD File Offset: 0x001B0CAD
		public override float ReverbSendDB { get; set; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060057C8 RID: 22472 RVA: 0x001B2AB6 File Offset: 0x001B0CB6
		// (set) Token: 0x060057C9 RID: 22473 RVA: 0x001B2ABE File Offset: 0x001B0CBE
		public override float EarlyReflectionsSendDB { get; set; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060057CA RID: 22474 RVA: 0x001B2AC7 File Offset: 0x001B0CC7
		// (set) Token: 0x060057CB RID: 22475 RVA: 0x001B2ACF File Offset: 0x001B0CCF
		public override float ReverbReach { get; set; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060057CC RID: 22476 RVA: 0x001B2AD8 File Offset: 0x001B0CD8
		// (set) Token: 0x060057CD RID: 22477 RVA: 0x001B2AE0 File Offset: 0x001B0CE0
		public override float VolumetricRadius { get; set; }

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060057CE RID: 22478 RVA: 0x001B2AE9 File Offset: 0x001B0CE9
		// (set) Token: 0x060057CF RID: 22479 RVA: 0x001B2AF1 File Offset: 0x001B0CF1
		public override bool DirectSoundEnabled { get; set; }

		// Token: 0x060057D0 RID: 22480 RVA: 0x001B2AFA File Offset: 0x001B0CFA
		public override void Awake()
		{
			base.Awake();
			Debug.LogWarning("FakeSpatialAudioSource::Awake");
		}

		// Token: 0x060057D1 RID: 22481 RVA: 0x001B2B0C File Offset: 0x001B0D0C
		public override void SetParameters(AudioGroupPreset preset)
		{
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x001B2B0E File Offset: 0x001B0D0E
		public override void UpdateParameters()
		{
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x001B2B10 File Offset: 0x001B0D10
		public override void ManualUpdate()
		{
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x001B2B12 File Offset: 0x001B0D12
		public override void SetActive(bool active)
		{
			base.enabled = active;
		}

		// Token: 0x04004D19 RID: 19737
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04004D1A RID: 19738
		[CompilerGenerated]
		private float float_0;

		// Token: 0x04004D1B RID: 19739
		[CompilerGenerated]
		private float float_1;

		// Token: 0x04004D1C RID: 19740
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x04004D1D RID: 19741
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x04004D1E RID: 19742
		[CompilerGenerated]
		private float float_2;

		// Token: 0x04004D1F RID: 19743
		[CompilerGenerated]
		private float float_3;

		// Token: 0x04004D20 RID: 19744
		[CompilerGenerated]
		private float float_4;

		// Token: 0x04004D21 RID: 19745
		[CompilerGenerated]
		private float float_5;

		// Token: 0x04004D22 RID: 19746
		[CompilerGenerated]
		private bool bool_3;
	}
}
