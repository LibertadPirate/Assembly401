using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B20 RID: 2848
	public class AmbientSoundPlayerGroup : MonoBehaviour
	{
		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06005A5B RID: 23131 RVA: 0x001B4747 File Offset: 0x001B2947
		public bool IsPlaying
		{
			get
			{
				return this._soundPlayers.Any(new Func<BaseAmbientSoundPlayer, bool>(AmbientSoundPlayerGroup.Class814.class814_0.method_0));
			}
		}

		// Token: 0x06005A5C RID: 23132 RVA: 0x001B4773 File Offset: 0x001B2973
		public void Awake()
		{
			if (this._soundPlayers.Count == 0)
			{
				this._soundPlayers = base.GetComponentsInChildren<BaseAmbientSoundPlayer>().ToList<BaseAmbientSoundPlayer>();
			}
		}

		// Token: 0x06005A5D RID: 23133 RVA: 0x001B4793 File Offset: 0x001B2993
		public void Start()
		{
			this.method_0();
		}

		// Token: 0x06005A5E RID: 23134 RVA: 0x003EE7E8 File Offset: 0x003EC9E8
		public void method_0()
		{
			foreach (BaseAmbientSoundPlayer baseAmbientSoundPlayer in this._soundPlayers)
			{
				baseAmbientSoundPlayer.SetMixerGroup(this._outputMixerGroup);
			}
		}

		// Token: 0x06005A5F RID: 23135 RVA: 0x003EE840 File Offset: 0x003ECA40
		public void Play()
		{
			foreach (BaseAmbientSoundPlayer baseAmbientSoundPlayer in this._soundPlayers)
			{
				baseAmbientSoundPlayer.Play();
			}
		}

		// Token: 0x06005A60 RID: 23136 RVA: 0x003EE894 File Offset: 0x003ECA94
		public void Stop(bool force = false)
		{
			foreach (BaseAmbientSoundPlayer baseAmbientSoundPlayer in this._soundPlayers)
			{
				baseAmbientSoundPlayer.Stop(true);
			}
		}

		// Token: 0x04005006 RID: 20486
		[SerializeField]
		private AudioMixerGroup _outputMixerGroup;

		// Token: 0x04005007 RID: 20487
		[SerializeField]
		private List<BaseAmbientSoundPlayer> _soundPlayers = new List<BaseAmbientSoundPlayer>();

		// Token: 0x020026C2 RID: 9922
		[CompilerGenerated]
		[Serializable]
		public class Class814
		{
			// Token: 0x06011A8C RID: 72332 RVA: 0x00237C3B File Offset: 0x00235E3B
			public bool method_0(BaseAmbientSoundPlayer x)
			{
				return x.IsPlaying;
			}

			// Token: 0x0400E205 RID: 57861
			public static readonly AmbientSoundPlayerGroup.Class814 class814_0 = new AmbientSoundPlayerGroup.Class814();

			// Token: 0x0400E206 RID: 57862
			public static Func<BaseAmbientSoundPlayer, bool> func_0;
		}
	}
}
