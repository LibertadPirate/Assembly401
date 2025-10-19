using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.Interactive
{
	// Token: 0x02001CF7 RID: 7415
	public class TreeInteractive : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
	{
		// Token: 0x1700271C RID: 10012
		// (get) Token: 0x0600E2ED RID: 58093 RVA: 0x0020EF69 File Offset: 0x0020D169
		public string Description { get; } = "TreeInteractive";

		// Token: 0x0600E2EE RID: 58094 RVA: 0x0059FAB8 File Offset: 0x0059DCB8
		public void OnTriggerEnter(Collider col)
		{
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(col);
			float num = CameraClass.Instance.Distance(col.transform.position);
			if (alivePlayerBridgeByCollider != null && !(this._soundBank == null) && num <= this._soundBank.Rolloff && !this.dictionary_0.ContainsKey(col) && !this.dictionary_1.ContainsKey(col))
			{
				AbstractGame instance = Singleton<AbstractGame>.Instance;
				if (instance == null || instance.GameTimer.Status != GameTimerClass.EGameTimerStatus.Unknown)
				{
					this.dictionary_1.Add(col, alivePlayerBridgeByCollider);
					BetterSource source = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(this._soundBank, false);
					if (source == null)
					{
						return;
					}
					IAIData aidata = alivePlayerBridgeByCollider.AIData;
					if (aidata != null)
					{
						aidata.EnterTree(this);
					}
					this.dictionary_0[col] = source;
					this.float_1 = 0f;
					return;
				}
			}
		}

		// Token: 0x0600E2EF RID: 58095 RVA: 0x0059FB9C File Offset: 0x0059DD9C
		public void OnTriggerExit(Collider col)
		{
			if (!this.dictionary_0.ContainsKey(col))
			{
				return;
			}
			BetterSource betterSource = this.dictionary_0[col];
			if (!betterSource.VolumeFadeOut(1f, new Action(betterSource.Release)))
			{
				betterSource.Release();
			}
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider != null && playerByCollider.AIData != null)
			{
				playerByCollider.AIData.ExitTree(this);
			}
			this.dictionary_0.Remove(col);
			this.dictionary_1.Remove(col);
		}

		// Token: 0x0600E2F0 RID: 58096 RVA: 0x0059FC28 File Offset: 0x0059DE28
		public void OnTriggerStay(Collider col, Collider triggerCollider)
		{
			if (!this.dictionary_0.ContainsKey(col))
			{
				return;
			}
			IPlayerOwner playerOwner = this.dictionary_1[col];
			IAIData aidata = playerOwner.AIData;
			if (aidata != null)
			{
				aidata.StayInTree(this, col, triggerCollider);
			}
			if (CameraClass.Instance.Distance(col.transform.position) > this._soundBank.Rolloff * playerOwner.SoundRadius)
			{
				return;
			}
			BetterSource betterSource = this.dictionary_0[col];
			Vector3 velocity = playerOwner.Velocity;
			float value = Mathf.Abs(playerOwner.AverageRotationSpeed);
			float num = Mathf.Max(Mathf.InverseLerp(-0.33f, 4.5f, velocity.magnitude), Mathf.InverseLerp(45f, 540f, value));
			float num2 = num - this.float_1;
			this.float_1 = ((num2 > 0f) ? num : Mathf.Clamp(this.float_1 - 0.0233f, num, 1f));
			bool forceStereo = playerOwner.iPlayer.IsYourPlayer && Vector3.Distance(col.transform.position, base.transform.position) < 0.1f;
			Vector3 soundPosition = col.bounds.ClosestPoint(base.transform.position);
			if ((!betterSource.source1.isPlaying || num2 > 0.5f) && num > 0.1f)
			{
				this.method_0(soundPosition, betterSource, playerOwner, forceStereo);
			}
		}

		// Token: 0x0600E2F1 RID: 58097 RVA: 0x0059FD90 File Offset: 0x0059DF90
		public void method_0(Vector3 soundPosition, BetterSource source, IPlayerOwner player, bool forceStereo = false)
		{
			source.SetActive(true);
			source.Position = soundPosition;
			AudioMixerGroup envNatureSoundsGroup = MonoBehaviourSingleton<BetterAudio>.Instance.EnvNatureSoundsGroup;
			source.SetMixerGroup(envNatureSoundsGroup);
			if (player.iPlayer.IsYourPlayer)
			{
				source.source1.spatialBlend = 0.7f;
			}
			else
			{
				if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(player.iPlayer, source, false);
				}
				source.source1.spatialBlend = 1f;
				this.float_1 = source.source1.volume;
				if (this.float_1 == 0f || source.OcclusionVolumeFactor <= 0f)
				{
					return;
				}
			}
			float num = this.float_1;
			float num2 = 1f - player.BotSoundCoef;
			num *= num2 * this._soundBank.RandomVolume;
			source.SetRolloff(this._soundBank.Rolloff * player.SoundRadius);
			source.SetPitch(1f + UnityEngine.Random.Range(-0.1f, 0.1f));
			this._soundBank.PlayOn(source, EnvironmentType.Outdoor, 0f, num, forceStereo, false);
		}

		// Token: 0x1700271D RID: 10013
		// (get) Token: 0x0600E2F3 RID: 58099 RVA: 0x0020EFA5 File Offset: 0x0020D1A5
		// (set) Token: 0x0600E2F4 RID: 58100 RVA: 0x0020EFAD File Offset: 0x0020D1AD
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400AB76 RID: 43894
		[SerializeField]
		public SoundBank _soundBank;

		// Token: 0x0400AB77 RID: 43895
		private Dictionary<Collider, BetterSource> dictionary_0 = new Dictionary<Collider, BetterSource>();

		// Token: 0x0400AB78 RID: 43896
		private const float float_0 = 1f;

		// Token: 0x0400AB79 RID: 43897
		private Dictionary<Collider, IPlayerOwner> dictionary_1 = new Dictionary<Collider, IPlayerOwner>();

		// Token: 0x0400AB7A RID: 43898
		private float float_1 = 1f;

		// Token: 0x0400AB7B RID: 43899
		private const float float_2 = -0.33f;

		// Token: 0x0400AB7C RID: 43900
		private const float float_3 = 4.5f;

		// Token: 0x0400AB7D RID: 43901
		private const float float_4 = 0.1f;

		// Token: 0x0400AB7E RID: 43902
		private const float float_5 = 0.0233f;

		// Token: 0x0400AB7F RID: 43903
		private const float float_6 = 0.5f;

		// Token: 0x0400AB80 RID: 43904
		private float float_7;

		// Token: 0x0400AB81 RID: 43905
		[CompilerGenerated]
		private readonly string string_0;
	}
}
