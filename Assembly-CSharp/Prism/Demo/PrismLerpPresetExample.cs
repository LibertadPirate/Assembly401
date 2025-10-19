using System;
using Prism.Utils;
using UnityEngine;

namespace Prism.Demo
{
	// Token: 0x02000B99 RID: 2969
	public class PrismLerpPresetExample : MonoBehaviour
	{
		// Token: 0x06005D14 RID: 23828 RVA: 0x001B6471 File Offset: 0x001B4671
		public void Start()
		{
			this.prismEffects_0 = Camera.main.GetComponent<PrismEffects>();
			if (!this.prismEffects_0)
			{
				Debug.LogWarning("Main camera had no PRISM on it! Can't initialize demo script.");
				base.enabled = false;
			}
		}

		// Token: 0x06005D15 RID: 23829 RVA: 0x003F51AC File Offset: 0x003F33AC
		public void Update()
		{
			this.t = Vector3.Distance(base.transform.position, Camera.main.transform.position);
			this.t = this.cameraDistanceCurve.Evaluate(this.t);
			this.prismEffects_0.LerpToPreset(this.target, this.t);
		}

		// Token: 0x04005244 RID: 21060
		private PrismEffects prismEffects_0;

		// Token: 0x04005245 RID: 21061
		[Header("NOTE: This is an example script, you should only have one per scene")]
		[Header("This script lerps a PRISM preset based on distance to the camera")]
		public float maxDistance = 500f;

		// Token: 0x04005246 RID: 21062
		public float t;

		// Token: 0x04005247 RID: 21063
		[Tooltip("The Prism-Preset to lerp TO")]
		public PrismPreset target;

		// Token: 0x04005248 RID: 21064
		public AnimationCurve cameraDistanceCurve;
	}
}
