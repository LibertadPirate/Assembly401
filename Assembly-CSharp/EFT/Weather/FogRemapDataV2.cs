using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001569 RID: 5481
	[CreateAssetMenu]
	public class FogRemapDataV2 : ScriptableObject
	{
		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x0600ADC1 RID: 44481 RVA: 0x001EB6DE File Offset: 0x001E98DE
		// (set) Token: 0x0600ADC2 RID: 44482 RVA: 0x001EB6E6 File Offset: 0x001E98E6
		public FogRemapRecordV2 Record
		{
			get
			{
				return this._record;
			}
			set
			{
				this._record = value;
				Action action = this.action_0;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x140002AC RID: 684
		// (add) Token: 0x0600ADC3 RID: 44483 RVA: 0x0050A598 File Offset: 0x00508798
		// (remove) Token: 0x0600ADC4 RID: 44484 RVA: 0x0050A5D0 File Offset: 0x005087D0
		public event Action OnChange
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600ADC5 RID: 44485 RVA: 0x0050A608 File Offset: 0x00508808
		public float RemapFogValue(float fog, float hour, out GStruct304 interpolatedParameters)
		{
			interpolatedParameters = default(GStruct304);
			interpolatedParameters.NewFogValue = this.Record.NewFogValue.Evaluate(fog);
			interpolatedParameters.MBOITFogHeighFalloffFactor = this.Record.MBOITFogHeighFalloffFactor.Evaluate(fog);
			interpolatedParameters.ColorMultiplier = this.Record.ColorMultiplier.Evaluate(fog / 0.255f);
			interpolatedParameters.DensityMultiplier = this.Record.DensityMultiplier.Evaluate(fog) * this.Record.DensityMultiplierFromTime.Evaluate(hour);
			interpolatedParameters.DensityPower = this.Record.DensityPower.Evaluate(fog) * this.Record.DensityPowerFromTime.Evaluate(hour);
			interpolatedParameters.DensityBias = this.Record.DensityBias.Evaluate(fog) * this.Record.DensityBiasFromTime.Evaluate(hour);
			interpolatedParameters.GreyscaleLerpFactor = this.Record.GreyscaleLerpFactor.Evaluate(hour);
			interpolatedParameters.SlicesDistribution = this.Record.SlicesDistribution.Evaluate(fog);
			interpolatedParameters.FogSoftParticleScale = this.Record.FogSoftParticleScale.Evaluate(fog);
			return interpolatedParameters.NewFogValue;
		}

		// Token: 0x04008C36 RID: 35894
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04008C37 RID: 35895
		[SerializeField]
		private FogRemapRecordV2 _record = new FogRemapRecordV2
		{
			Hour = 0f,
			OriginalFogValue = 0f,
			NewFogValue = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			ColorMultiplier = new Gradient(),
			DensityMultiplier = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			DensityPower = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			DensityBias = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			GreyscaleLerpFactor = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			SlicesDistribution = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			FogSoftParticleScale = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(1f, 1f)
			}),
			DensityMultiplierFromTime = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f),
				new Keyframe(24f, 1f)
			}),
			DensityPowerFromTime = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f),
				new Keyframe(24f, 1f)
			}),
			DensityBiasFromTime = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f),
				new Keyframe(24f, 1f)
			}),
			MBOITFogHeighFalloffFactor = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0.00102f, 0.1f),
				new Keyframe(0.04757f, 1f)
			})
		};
	}
}
