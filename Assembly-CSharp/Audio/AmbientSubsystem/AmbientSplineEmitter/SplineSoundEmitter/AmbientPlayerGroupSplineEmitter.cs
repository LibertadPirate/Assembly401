using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter
{
	// Token: 0x02000B8B RID: 2955
	public class AmbientPlayerGroupSplineEmitter : AbstractSplineMappedEmitter
	{
		// Token: 0x1400011E RID: 286
		// (add) Token: 0x06005CB4 RID: 23732 RVA: 0x003F4144 File Offset: 0x003F2344
		// (remove) Token: 0x06005CB5 RID: 23733 RVA: 0x003F417C File Offset: 0x003F237C
		public override event Action StartEmit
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

		// Token: 0x1400011F RID: 287
		// (add) Token: 0x06005CB6 RID: 23734 RVA: 0x003F41B4 File Offset: 0x003F23B4
		// (remove) Token: 0x06005CB7 RID: 23735 RVA: 0x003F41EC File Offset: 0x003F23EC
		public override event Action Emitted
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000120 RID: 288
		// (add) Token: 0x06005CB8 RID: 23736 RVA: 0x003F4224 File Offset: 0x003F2424
		// (remove) Token: 0x06005CB9 RID: 23737 RVA: 0x003F425C File Offset: 0x003F245C
		public override event Action Stopped
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06005CBA RID: 23738 RVA: 0x003F4294 File Offset: 0x003F2494
		public override void OnAwake()
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.soundPlayer.Played += this.method_0;
				soundPlayerConfig.soundPlayer.Stopped += this.method_1;
				soundPlayerConfig.soundPlayer.StartPlay += this.method_2;
			}
			base.OnAwake();
		}

		// Token: 0x06005CBB RID: 23739 RVA: 0x001B6280 File Offset: 0x001B4480
		public void method_0()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005CBC RID: 23740 RVA: 0x001B6292 File Offset: 0x001B4492
		public void method_1()
		{
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005CBD RID: 23741 RVA: 0x001B62A4 File Offset: 0x001B44A4
		public void method_2()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06005CBE RID: 23742 RVA: 0x001B62B6 File Offset: 0x001B44B6
		// (set) Token: 0x06005CBF RID: 23743 RVA: 0x001B62BE File Offset: 0x001B44BE
		public override Vector3 EmitterPosition { get; set; }

		// Token: 0x06005CC0 RID: 23744 RVA: 0x003F432C File Offset: 0x003F252C
		public override void Translate(Vector3 newPos)
		{
			this.EmitterPosition = newPos;
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.soundPlayer.transform.position = newPos;
			}
		}

		// Token: 0x06005CC1 RID: 23745 RVA: 0x003F4390 File Offset: 0x003F2590
		public override void SetSpreadRange(Vector2 spreadRange)
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.spreadRange = spreadRange;
			}
		}

		// Token: 0x06005CC2 RID: 23746 RVA: 0x003F43E4 File Offset: 0x003F25E4
		public override void UpdateSpread(float value)
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				value = Mathf.Clamp(value, soundPlayerConfig.spreadRange.x, soundPlayerConfig.spreadRange.y);
				soundPlayerConfig.soundPlayer.UpdateSpread(value);
			}
		}

		// Token: 0x06005CC3 RID: 23747 RVA: 0x003F4460 File Offset: 0x003F2660
		public override void UpdateSpatialBlend(float value)
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.soundPlayer.UpdateSpatialBlend(value);
			}
		}

		// Token: 0x06005CC4 RID: 23748 RVA: 0x003F44B8 File Offset: 0x003F26B8
		public override void ScaleMaxDistance(float value)
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.soundPlayer.ScaleMaxDistance(value);
			}
		}

		// Token: 0x06005CC5 RID: 23749 RVA: 0x003F4510 File Offset: 0x003F2710
		public override void FadeOut(float fadeOutSec)
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.soundPlayer.FadeOut(fadeOutSec);
			}
		}

		// Token: 0x06005CC6 RID: 23750 RVA: 0x003F4568 File Offset: 0x003F2768
		public override void FadeIn(float fadeInSec)
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				soundPlayerConfig.soundPlayer.FadeIn(fadeInSec);
			}
		}

		// Token: 0x06005CC7 RID: 23751 RVA: 0x003F45C0 File Offset: 0x003F27C0
		public override void OnDestroy()
		{
			foreach (AmbientPlayerGroupSplineEmitter.SoundPlayerConfig soundPlayerConfig in this._configs)
			{
				if (!(((soundPlayerConfig != null) ? soundPlayerConfig.soundPlayer : null) == null))
				{
					soundPlayerConfig.soundPlayer.Played -= this.method_0;
					soundPlayerConfig.soundPlayer.Stopped -= this.method_1;
					soundPlayerConfig.soundPlayer.StartPlay -= this.method_2;
				}
			}
			base.OnDestroy();
		}

		// Token: 0x040051F5 RID: 20981
		[SerializeField]
		private List<AmbientPlayerGroupSplineEmitter.SoundPlayerConfig> _configs;

		// Token: 0x040051F6 RID: 20982
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x040051F7 RID: 20983
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x040051F8 RID: 20984
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x040051F9 RID: 20985
		[CompilerGenerated]
		private Vector3 vector3_0;

		// Token: 0x020026D9 RID: 9945
		[Serializable]
		public class SoundPlayerConfig
		{
			// Token: 0x0400E24D RID: 57933
			public BaseAmbientSoundPlayer soundPlayer;

			// Token: 0x0400E24E RID: 57934
			public Vector2 spreadRange = new Vector2(0f, 1f);
		}
	}
}
