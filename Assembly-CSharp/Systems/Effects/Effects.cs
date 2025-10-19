using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using DeferredDecals;
using EFT;
using EFT.Ballistics;
using EFT.EnvironmentEffect;
using EFT.Hideout.ShootingRange;
using EFT.Particles;
using UnityEngine;
using UnityEngine.Audio;

namespace Systems.Effects
{
	// Token: 0x02000994 RID: 2452
	public class Effects : MonoBehaviour
	{
		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06005050 RID: 20560 RVA: 0x001AD76B File Offset: 0x001AB96B
		public EffectsCommutator EffectsCommutator
		{
			get
			{
				return this.effectsCommutator_0;
			}
		}

		// Token: 0x06005051 RID: 20561 RVA: 0x001AD773 File Offset: 0x001AB973
		public void OnValidate()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.InitDictionaryAndNames();
		}

		// Token: 0x06005052 RID: 20562 RVA: 0x003C8018 File Offset: 0x003C6218
		public void Awake()
		{
			this.effectsCommutator_0 = base.GetComponent<EffectsCommutator>();
			this.list_0 = new List<Effects.GStruct73>(Effects.int_1);
			this.lightAllocationPoolClass = new LightAllocationPoolClass();
			this.lightAllocationPoolClass.Init();
			this.InitDictionaryAndNames();
			Dictionary<Emitter, List<Effects.Effect>> dictionary = new Dictionary<Emitter, List<Effects.Effect>>();
			foreach (Effects.Effect effect in this.EffectsArray)
			{
				foreach (Effects.Effect.ParticleSys particleSys in effect.Particles)
				{
					List<Effects.Effect> list;
					if (!dictionary.TryGetValue(particleSys.Particle, out list))
					{
						dictionary.Add(particleSys.Particle, list = new List<Effects.Effect>());
					}
					list.Add(effect);
				}
			}
			Singleton<BetterAudio>.Instance.PrecacheGag("Impact");
			Singleton<BetterAudio>.Instance.PrecacheGag("Grenade");
		}

		// Token: 0x06005053 RID: 20563 RVA: 0x003C80EC File Offset: 0x003C62EC
		public void InitDictionaryAndNames()
		{
			this.dictionary_0 = new Dictionary<MaterialType, Effects.Effect>(this.EffectsArray.Length, GClass866<MaterialType>.EqualityComparer);
			this.dictionary_1 = new Dictionary<string, Effects.Effect>(this.EffectsArray.Length);
			foreach (Effects.Effect effect in this.EffectsArray)
			{
				effect.DeferredDecals = this.DeferredDecals;
				effect.LightPool = this.lightAllocationPoolClass;
				foreach (MaterialType key in effect.MaterialTypes)
				{
					if (!this.dictionary_0.ContainsKey(key))
					{
						this.dictionary_0.Add(key, effect);
					}
				}
				this.dictionary_1.Add(effect.Name, effect);
			}
		}

		// Token: 0x06005054 RID: 20564 RVA: 0x001AD783 File Offset: 0x001AB983
		public void OnDestroy()
		{
			this.lightAllocationPoolClass.Destroy();
		}

		// Token: 0x06005055 RID: 20565 RVA: 0x003C81A4 File Offset: 0x003C63A4
		public void Update()
		{
			this.lightAllocationPoolClass.Update();
			if (this.list_0.Count == 0)
			{
				return;
			}
			int num = Mathf.Min(Effects.int_1, this.list_0.Count);
			for (int i = 0; i < num; i++)
			{
				Effects.GStruct73 gstruct = this.list_0[i];
				gstruct.Effect.Emit(gstruct.Position, gstruct.Normal, gstruct.HitCollider, gstruct.WithDecal, gstruct.Volume, gstruct.IsKnife, gstruct.IsHitPointVisible, gstruct.IsGrenade, gstruct.Pov);
			}
			this.list_0.Clear();
		}

		// Token: 0x06005056 RID: 20566 RVA: 0x003C8248 File Offset: 0x003C6448
		public void AddEffectEmit(Effects.Effect effect, Vector3 position, Vector3 normal, BallisticCollider hitCollider, bool withDecal = true, float volume = 1f, bool isKnife = false, bool isHitPointVisible = true, bool isGrenade = false, EPointOfView pov = EPointOfView.ThirdPerson)
		{
			Effects.GStruct73 item = new Effects.GStruct73
			{
				Effect = effect,
				Position = position,
				Normal = normal,
				HitCollider = hitCollider,
				WithDecal = withDecal,
				Volume = volume,
				IsKnife = isKnife,
				IsHitPointVisible = isHitPointVisible,
				IsGrenade = isGrenade,
				Pov = pov
			};
			this.list_0.Add(item);
		}

		// Token: 0x06005057 RID: 20567 RVA: 0x001AD790 File Offset: 0x001AB990
		public void PlayerMeshesHit(List<BodyRendererDataStruct> renderers, Vector3 point, Vector3 direction)
		{
			if (this.UseDecalPainter && this.TexDecals != null)
			{
				this.TexDecals.DrawDecal(renderers, point, direction);
			}
		}

		// Token: 0x06005058 RID: 20568 RVA: 0x001AD7B6 File Offset: 0x001AB9B6
		public void EmitBloodOnEnvironment(Vector3 position, Vector3 normal)
		{
			if (this.DeferredDecals != null)
			{
				this.DeferredDecals.EmitBloodOnEnvironment(position, normal);
			}
		}

		// Token: 0x06005059 RID: 20569 RVA: 0x001AD7D3 File Offset: 0x001AB9D3
		public void EmitBleeding(Vector3 position, Vector3 normal)
		{
			if (this.DeferredDecals != null)
			{
				this.DeferredDecals.EmitBleeding(position, normal);
			}
		}

		// Token: 0x0600505A RID: 20570 RVA: 0x003C82C4 File Offset: 0x003C64C4
		public void Emit(MaterialType material, BallisticCollider hitCollider, Vector3 position, Vector3 normal, float volume = 1f, bool isKnife = false, bool isHitPointVisible = true, EPointOfView pov = EPointOfView.ThirdPerson)
		{
			Effects.Effect effect;
			if (this.dictionary_0.TryGetValue(material, out effect))
			{
				this.AddEffectEmit(effect, position, normal, hitCollider, true, volume, isKnife, isHitPointVisible, false, pov);
			}
		}

		// Token: 0x0600505B RID: 20571 RVA: 0x003C82F8 File Offset: 0x003C64F8
		public void PrewarmEmit(MaterialType material, BallisticCollider hitCollider, Vector3 position, Vector3 normal, float volume = 1f, bool isKnife = false, bool isHitPointVisible = true, EPointOfView pov = EPointOfView.ThirdPerson)
		{
			Effects.Effect effect;
			if (this.dictionary_0.TryGetValue(material, out effect))
			{
				effect.Emit(position, normal, hitCollider, true, volume, isKnife, isHitPointVisible, false, pov);
			}
		}

		// Token: 0x0600505C RID: 20572 RVA: 0x003C832C File Offset: 0x003C652C
		public void TestEmit(int id, Vector3 position, Vector3 normal)
		{
			this.EffectsArray[id].Emit(position, normal, null, true, 1f, false, true, false, EPointOfView.ThirdPerson);
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x003C8354 File Offset: 0x003C6554
		public void Emit(string ename, Vector3 position, Vector3 normal)
		{
			if (this.dictionary_1.ContainsKey(ename))
			{
				this.AddEffectEmit(this.dictionary_1[ename], position, normal, null, true, 1f, false, true, false, EPointOfView.ThirdPerson);
			}
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x003C8390 File Offset: 0x003C6590
		public GrenadeEmission GetEmissionEffect(string key)
		{
			Effects.EmissionEffect emissionEffect = this.EmissionEffects.FirstOrDefault((Effects.EmissionEffect x) => x.Key == key);
			if (emissionEffect != null)
			{
				return emissionEffect.GetEffect();
			}
			return null;
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x003C83D0 File Offset: 0x003C65D0
		public void DisposeEmissionEffect(GrenadeEmission emission)
		{
			Effects.EmissionEffect emissionEffect = this.EmissionEffects.FirstOrDefault((Effects.EmissionEffect x) => x.Key == emission.PoolName);
			if (emissionEffect != null)
			{
				emissionEffect.Dispose(emission);
				return;
			}
			UnityEngine.Object.Destroy(emission.gameObject);
		}

		// Token: 0x06005060 RID: 20576 RVA: 0x003C8424 File Offset: 0x003C6624
		public void EmitPlayerSoundOnly(MaterialType material, IPlayer player, float volumeMult = 1f, AudioMixerGroup mixerGroup = null)
		{
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			Effects.Effect effect;
			if (!this.dictionary_0.TryGetValue(material, out effect) || instance == null)
			{
				return;
			}
			if (player.IsYourPlayer && effect.SoundFP != null)
			{
				AudioClip clip = effect.SoundFP.PickSingleClip(0);
				instance.PlayNonspatial(clip, BetterAudio.AudioSourceGroupType.Nonspatial, 0f, effect.SoundFP.RandomVolume * volumeMult, mixerGroup);
				return;
			}
			if (effect.Sound != null)
			{
				AudioClip clip2 = effect.Sound.PickSingleClip(0);
				BetterSource source;
				if (instance.TryPlayAtPoint(out source, player.Position, clip2, BetterAudio.AudioSourceGroupType.Character, (int)effect.Sound.Rolloff, effect.Sound.RandomVolume * volumeMult, EOcclusionTest.None, mixerGroup, true, true, true, true) && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(player, source, false);
				}
			}
		}

		// Token: 0x06005061 RID: 20577 RVA: 0x003C84FC File Offset: 0x003C66FC
		public void EmitGrenade(string ename, Vector3 position, Vector3 normal, float volume = 1f)
		{
			if (this.dictionary_1.ContainsKey(ename))
			{
				this.AddEffectEmit(this.dictionary_1[ename], position, normal, null, true, volume, false, true, true, EPointOfView.ThirdPerson);
			}
		}

		// Token: 0x06005062 RID: 20578 RVA: 0x003C8534 File Offset: 0x003C6734
		public void ClearEffects(MaterialType materialType)
		{
			Effects.Effect effect;
			if (this.dictionary_0.TryGetValue(materialType, out effect))
			{
				effect.Clear();
			}
		}

		// Token: 0x06005063 RID: 20579 RVA: 0x003C8558 File Offset: 0x003C6758
		public Effects.Effect Get(MaterialType id)
		{
			Effects.Effect result;
			if (!this.dictionary_0.TryGetValue(id, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x06005064 RID: 20580 RVA: 0x003C8578 File Offset: 0x003C6778
		public void ClearDecal()
		{
			this.TexDecals.Clear();
			foreach (Effects.Effect effect in this.dictionary_0.Values)
			{
				effect.Clear();
			}
		}

		// Token: 0x06005065 RID: 20581 RVA: 0x003C85DC File Offset: 0x003C67DC
		public void CacheEffects()
		{
			Effects.EmissionEffect[] emissionEffects = this.EmissionEffects;
			for (int i = 0; i < emissionEffects.Length; i++)
			{
				emissionEffects[i].InstantiateNewEffect();
			}
		}

		// Token: 0x06005066 RID: 20582 RVA: 0x003C8608 File Offset: 0x003C6808
		public void TryAddToMBOITParticleManager(MuzzleParticleContainer[] containers)
		{
			if (!WindowsManager.InstanceIsActive())
			{
				return;
			}
			GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
			if (particlesManager == null)
			{
				return;
			}
			if (containers != null && containers.Length != 0)
			{
				for (int i = 0; i < containers.Length; i++)
				{
					foreach (MuzzleParticleContainer.GStruct68 gstruct in containers[i].MuzzleParticleData)
					{
						if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(gstruct.Renderer))
						{
							particlesManager.AddParticleSystem(gstruct.System, true);
						}
					}
				}
				return;
			}
		}

		// Token: 0x06005067 RID: 20583 RVA: 0x003C8688 File Offset: 0x003C6888
		public void TryRemoveFromMBOITParticleManager(MuzzleParticleContainer[] containers)
		{
			if (!WindowsManager.InstanceIsActive())
			{
				return;
			}
			GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
			if (particlesManager == null)
			{
				return;
			}
			if (containers != null && containers.Length != 0)
			{
				for (int i = 0; i < containers.Length; i++)
				{
					foreach (MuzzleParticleContainer.GStruct68 gstruct in containers[i].MuzzleParticleData)
					{
						if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(gstruct.Renderer))
						{
							particlesManager.RemoveParticleSystem(gstruct.System);
						}
					}
				}
				return;
			}
		}

		// Token: 0x06005068 RID: 20584 RVA: 0x003C8704 File Offset: 0x003C6904
		public void UpdateMBOITIndoorAttenuation()
		{
			if (!EnvironmentManager.Instance)
			{
				return;
			}
			MuzzleParticleContainer[] commonSystems = this.MuzzleEffect.CommonSystems;
			if (commonSystems != null && commonSystems.Length != 0)
			{
				foreach (MuzzleParticleContainer muzzleParticleContainer in commonSystems)
				{
					EnvironmentType environmentByPos = EnvironmentManager.Instance.GetEnvironmentByPos(muzzleParticleContainer.transform.position);
					this.UpdateMBOITIndoorAttenuation(environmentByPos == EnvironmentType.Indoor, muzzleParticleContainer);
				}
				return;
			}
		}

		// Token: 0x06005069 RID: 20585 RVA: 0x003C876C File Offset: 0x003C696C
		public void UpdateMBOITIndoorAttenuation(bool indoor, MuzzleParticleContainer container)
		{
			if ((indoor && this.float_0 >= 1f) | (!indoor && this.float_0 <= 0f))
			{
				return;
			}
			float num = Time.deltaTime;
			num = (indoor ? num : (-num));
			this.float_0 += num;
			this.float_0 = Mathf.Clamp01(this.float_0);
			foreach (MuzzleParticleContainer.GStruct68 gstruct in container.MuzzleParticleData)
			{
				gstruct.Material.SetFloat(Effects.int_0, this.float_0);
				if (WindowsManager.InstanceIsActive())
				{
					GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
					if (particlesManager != null)
					{
						particlesManager.UpdateParticleSystemMaterial(gstruct.System, gstruct.Material);
					}
				}
			}
		}

		// Token: 0x040046F9 RID: 18169
		private static readonly int int_0 = Shader.PropertyToID("_Indoor");

		// Token: 0x040046FA RID: 18170
		private static readonly int int_1 = 10;

		// Token: 0x040046FB RID: 18171
		public DeferredDecalRenderer DeferredDecals;

		// Token: 0x040046FC RID: 18172
		public bool UseDecalPainter;

		// Token: 0x040046FD RID: 18173
		public TextureDecalsPainter TexDecals;

		// Token: 0x040046FE RID: 18174
		public Effects.MuzzleEffectContainer MuzzleEffect;

		// Token: 0x040046FF RID: 18175
		public SoundBank[] AdditionalSoundEffects;

		// Token: 0x04004700 RID: 18176
		public Effects.Effect[] EffectsArray;

		// Token: 0x04004701 RID: 18177
		public Effects.EmissionEffect[] EmissionEffects;

		// Token: 0x04004702 RID: 18178
		private EffectsCommutator effectsCommutator_0;

		// Token: 0x04004703 RID: 18179
		private LightAllocationPoolClass lightAllocationPoolClass;

		// Token: 0x04004704 RID: 18180
		private float float_0;

		// Token: 0x04004705 RID: 18181
		private Dictionary<MaterialType, Effects.Effect> dictionary_0;

		// Token: 0x04004706 RID: 18182
		private Dictionary<string, Effects.Effect> dictionary_1;

		// Token: 0x04004707 RID: 18183
		private List<Effects.GStruct73> list_0 = new List<Effects.GStruct73>(Effects.int_1);

		// Token: 0x020025FF RID: 9727
		[Serializable]
		public struct MuzzleEffectContainer
		{
			// Token: 0x0400DED7 RID: 57047
			public SimpleSparksRenderer Spark;

			// Token: 0x0400DED8 RID: 57048
			public ParticleSystem Fume;

			// Token: 0x0400DED9 RID: 57049
			public ParticleSystem Heat;

			// Token: 0x0400DEDA RID: 57050
			public ParticleSystem HeatHaze;

			// Token: 0x0400DEDB RID: 57051
			public MuzzleParticleContainer[] CommonSystems;
		}

		// Token: 0x02002600 RID: 9728
		[Serializable]
		public class EmissionEffect
		{
			// Token: 0x0601186D RID: 71789 RVA: 0x006669E4 File Offset: 0x00664BE4
			public GrenadeEmission GetEffect()
			{
				if (this.Instance == null)
				{
					return null;
				}
				if (this.Cache.Count < 1)
				{
					this.InstantiateNewEffect();
				}
				GrenadeEmission grenadeEmission = this.Cache[0];
				this.Cache.RemoveAt(0);
				grenadeEmission.gameObject.SetActive(true);
				return grenadeEmission;
			}

			// Token: 0x0601186E RID: 71790 RVA: 0x002365FC File Offset: 0x002347FC
			public void Dispose(GrenadeEmission e)
			{
				this.Cache.Add(e);
				e.Clear();
				e.gameObject.SetActive(false);
			}

			// Token: 0x0601186F RID: 71791 RVA: 0x00666A3C File Offset: 0x00664C3C
			public void InstantiateNewEffect()
			{
				if (this.Cache == null)
				{
					this.Cache = new List<GrenadeEmission>(3);
				}
				GrenadeEmission grenadeEmission = UnityEngine.Object.Instantiate<GrenadeEmission>(this.Instance);
				grenadeEmission.transform.parent = Singleton<Effects>.Instance.transform;
				grenadeEmission.gameObject.SetActive(false);
				grenadeEmission.PoolName = this.Key;
				this.Cache.Add(grenadeEmission);
			}

			// Token: 0x0400DEDC RID: 57052
			public string Key;

			// Token: 0x0400DEDD RID: 57053
			public GrenadeEmission Instance;

			// Token: 0x0400DEDE RID: 57054
			[NonSerialized]
			public List<GrenadeEmission> Cache;
		}

		// Token: 0x02002601 RID: 9729
		public struct GStruct73
		{
			// Token: 0x0400DEDF RID: 57055
			public Effects.Effect Effect;

			// Token: 0x0400DEE0 RID: 57056
			public Vector3 Position;

			// Token: 0x0400DEE1 RID: 57057
			public Vector3 Normal;

			// Token: 0x0400DEE2 RID: 57058
			public BallisticCollider HitCollider;

			// Token: 0x0400DEE3 RID: 57059
			public bool WithDecal;

			// Token: 0x0400DEE4 RID: 57060
			public float Volume;

			// Token: 0x0400DEE5 RID: 57061
			public bool IsKnife;

			// Token: 0x0400DEE6 RID: 57062
			public bool IsHitPointVisible;

			// Token: 0x0400DEE7 RID: 57063
			public bool IsGrenade;

			// Token: 0x0400DEE8 RID: 57064
			public EPointOfView Pov;
		}

		// Token: 0x02002602 RID: 9730
		[Serializable]
		public class Effect
		{
			// Token: 0x06011871 RID: 71793 RVA: 0x00666AA4 File Offset: 0x00664CA4
			public void Emit(Vector3 position, Vector3 normal, BallisticCollider hitCollider, bool withDecal = true, float volume = 1f, bool isKnife = false, bool isHitPointVisible = true, bool isGrenade = false, EPointOfView pov = EPointOfView.ThirdPerson)
			{
				if (withDecal && !isKnife && !(hitCollider is HideoutTargetBallisticCollider))
				{
					if ((!this.UseDeferredDecals || (this.UseDeferredDecals && !EFTHardSettings.Instance.DEFERRED_DECALS_ENABLED)) && this.Decal != null)
					{
						this.Decal.Add(position, normal);
					}
					if (this.UseDeferredDecals && this.DeferredDecals != null && (this.MaterialTypes.Length != 0 || isGrenade) && EFTHardSettings.Instance.DEFERRED_DECALS_ENABLED)
					{
						this.DeferredDecals.DrawDecal(position, normal, hitCollider, isGrenade);
					}
				}
				float num = CameraClass.Instance.Distance(position);
				Vector3 position2 = position + normal * 0.05f;
				if (isHitPointVisible && pov == EPointOfView.ThirdPerson)
				{
					if (this.BasicParticleSystemMediator != null)
					{
						this.BasicParticleSystemMediator.Emit(position, Quaternion.LookRotation(normal));
					}
					for (int i = 0; i < this.Particles.Length; i++)
					{
						this.Particles[i].Emit(position + normal * this.ParticlesShift, normal, num);
					}
					if (this.Light && num < this.LightMaxDist)
					{
						this.LightPool.Add(position2, this.LightColor, this.LightRange, this.LightIntensity, this.LightTime, this.WithShadows);
					}
				}
				this.PlaySound(position2, num, volume, pov.IsFirstPerson(), isKnife);
			}

			// Token: 0x06011872 RID: 71794 RVA: 0x00666C10 File Offset: 0x00664E10
			public void PlaySound(Vector3 position, float distance, float volume, bool isFirstPerson, bool isMeleeWeapon = false)
			{
				if (volume <= 0f)
				{
					return;
				}
				BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
				if (isFirstPerson && this.SoundFP != null)
				{
					AudioClip clip = this.SoundFP.PickSingleClip(0);
					instance.PlayNonspatial(clip, BetterAudio.AudioSourceGroupType.Nonspatial, 0f, this.SoundFP.RandomVolume, null);
					return;
				}
				if (this.Sound != null)
				{
					EnvironmentType env = EnvironmentType.Outdoor;
					if (this.Sound.HasEnvironment)
					{
						EnvironmentManager instance2 = EnvironmentManager.Instance;
						env = ((instance2 == null) ? EnvironmentType.Outdoor : instance2.GetEnvironmentByPos(position));
					}
					if (this.Sound.Physical)
					{
						instance.PlayAtPointDistant(position, this.Sound, distance, volume, Mathf.Clamp(0.2f, 0.9f, distance / 30f), env, EOcclusionTest.OneShotPropagation, null, false);
						return;
					}
					if (this.Sound.AllowLimitedPlay || isMeleeWeapon)
					{
						BetterSource betterSource;
						instance.LimitedPlay(out betterSource, position, this.Sound, distance, this.ImpactsGagRadius, 0.3f, volume, -1f, env, EOcclusionTest.OneShotPropagation, "Impact", false, false);
						return;
					}
					instance.PlayAtPoint(position, this.Sound, distance, volume, -1f, env, EOcclusionTest.OneShotFullOcclusion, false, false);
				}
			}

			// Token: 0x06011873 RID: 71795 RVA: 0x00236624 File Offset: 0x00234824
			public void Clear()
			{
				this.DeferredDecals.Clear();
				DecalSystem decal = this.Decal;
				if (decal == null)
				{
					return;
				}
				decal.Clear();
			}

			// Token: 0x0400DEE9 RID: 57065
			public string Name;

			// Token: 0x0400DEEA RID: 57066
			public MaterialType[] MaterialTypes;

			// Token: 0x0400DEEB RID: 57067
			public BasicParticleSystemMediator BasicParticleSystemMediator;

			// Token: 0x0400DEEC RID: 57068
			public Effects.Effect.ParticleSys[] Particles = new Effects.Effect.ParticleSys[0];

			// Token: 0x0400DEED RID: 57069
			public SoundBank Sound;

			// Token: 0x0400DEEE RID: 57070
			public SoundBank SoundFP;

			// Token: 0x0400DEEF RID: 57071
			public DecalSystem Decal;

			// Token: 0x0400DEF0 RID: 57072
			public bool Flash;

			// Token: 0x0400DEF1 RID: 57073
			public int FlareID;

			// Token: 0x0400DEF2 RID: 57074
			public float FlashMaxDist = 50f;

			// Token: 0x0400DEF3 RID: 57075
			public float FlashTime = 0.07f;

			// Token: 0x0400DEF4 RID: 57076
			public bool Light;

			// Token: 0x0400DEF5 RID: 57077
			public Color LightColor = new Color(1f, 0.83f, 0.45f, 1f);

			// Token: 0x0400DEF6 RID: 57078
			public float LightMaxDist = 50f;

			// Token: 0x0400DEF7 RID: 57079
			public float LightRange = 1.5f;

			// Token: 0x0400DEF8 RID: 57080
			public float LightIntensity = 5f;

			// Token: 0x0400DEF9 RID: 57081
			public float LightTime = 0.1f;

			// Token: 0x0400DEFA RID: 57082
			public float ParticlesShift;

			// Token: 0x0400DEFB RID: 57083
			public bool WithShadows;

			// Token: 0x0400DEFC RID: 57084
			public bool Wind;

			// Token: 0x0400DEFD RID: 57085
			public float WindIntensity = 1f;

			// Token: 0x0400DEFE RID: 57086
			public float WindRadius = 20f;

			// Token: 0x0400DEFF RID: 57087
			public float WindTime = 1f;

			// Token: 0x0400DF00 RID: 57088
			public float WindMaxDist = 200f;

			// Token: 0x0400DF01 RID: 57089
			public const string CHOKE_IMPACT_KEY = "Impact";

			// Token: 0x0400DF02 RID: 57090
			public const string CHOKE_GRENADE_KEY = "Grenade";

			// Token: 0x0400DF03 RID: 57091
			public bool UseDeferredDecals;

			// Token: 0x0400DF04 RID: 57092
			[HideInInspector]
			public DeferredDecalRenderer DeferredDecals;

			// Token: 0x0400DF05 RID: 57093
			public LightAllocationPoolClass LightPool;

			// Token: 0x0400DF06 RID: 57094
			[NonSerialized]
			public Vector2 ImpactsGagRadius = new Vector2(1f, 3f);

			// Token: 0x02003952 RID: 14674
			[Serializable]
			public class ParticleSys
			{
				// Token: 0x06015A52 RID: 88658 RVA: 0x007228D8 File Offset: 0x00720AD8
				public void Emit(Vector3 position, Vector3 normal, float distance)
				{
					if (distance < this.Distance.x || distance > this.Distance.y)
					{
						return;
					}
					switch (this.RandomType)
					{
					case Effects.Effect.ParticleSys.Type.Forward:
					{
						int num = (this.RandomCountRange < 1) ? this.MinCount : GClass2608.Int(this.MinCount, this.RandomCountRange);
						for (int i = 0; i < num; i++)
						{
							Vector3 vel = this.UseRandomScale ? Vector3.Scale(normal, this.RandomScale) : normal;
							this.Particle.Emit(position, vel);
						}
						return;
					}
					case Effects.Effect.ParticleSys.Type.Cone:
					{
						int num2 = (this.RandomCountRange < 1) ? this.MinCount : GClass2608.Int(this.MinCount, this.RandomCountRange);
						for (int j = 0; j < num2; j++)
						{
							Vector3 vector = normal + GClass2608.VectorNormalized();
							vector = (this.UseRandomScale ? Vector3.Scale(vector, this.RandomScale) : vector);
							this.Particle.Emit(position, vector);
						}
						return;
					}
					case Effects.Effect.ParticleSys.Type.Hemisphere:
					{
						int num3 = (this.RandomCountRange < 1) ? this.MinCount : GClass2608.Int(this.MinCount, this.RandomCountRange);
						for (int k = 0; k < num3; k++)
						{
							Vector3 vector2 = GClass2608.VectorHemisphere();
							vector2 = (this.UseRandomScale ? Vector3.Scale(vector2, this.RandomScale) : vector2);
							this.Particle.Emit(position, vector2);
						}
						return;
					}
					case Effects.Effect.ParticleSys.Type.Circle:
					{
						int num4 = (this.RandomCountRange < 1) ? this.MinCount : GClass2608.Int(this.MinCount, this.RandomCountRange);
						for (int l = 0; l < num4; l++)
						{
							Vector3 vector3 = GClass2608.VectorCircle();
							vector3 = (this.UseRandomScale ? Vector3.Scale(vector3, this.RandomScale) : vector3);
							Vector3 pos = position;
							pos.y += 0.3f;
							this.Particle.Emit(pos, vector3);
						}
						return;
					}
					case Effects.Effect.ParticleSys.Type.ConeNormalized:
					{
						int num5 = (this.RandomCountRange < 1) ? this.MinCount : GClass2608.Int(this.MinCount, this.RandomCountRange);
						for (int m = 0; m < num5; m++)
						{
							Vector3 vector4 = Vector3.Normalize(normal + GClass2608.VectorHemisphere());
							vector4 = (this.UseRandomScale ? Vector3.Scale(vector4, this.RandomScale) : vector4);
							this.Particle.Emit(position, vector4);
						}
						return;
					}
					case Effects.Effect.ParticleSys.Type.Cone60:
					{
						int num6 = (this.RandomCountRange < 1) ? this.MinCount : GClass2608.Int(this.MinCount, this.RandomCountRange);
						for (int n = 0; n < num6; n++)
						{
							Vector3 vector5 = GClass2608.Cone60();
							vector5 = (this.UseRandomScale ? Vector3.Scale(vector5, this.RandomScale) : vector5);
							this.Particle.Emit(position, vector5);
						}
						return;
					}
					default:
						return;
					}
				}

				// Token: 0x04012716 RID: 75542
				public Emitter Particle;

				// Token: 0x04012717 RID: 75543
				public Vector2 Distance;

				// Token: 0x04012718 RID: 75544
				public Effects.Effect.ParticleSys.Type RandomType;

				// Token: 0x04012719 RID: 75545
				public int MinCount;

				// Token: 0x0401271A RID: 75546
				public int RandomCountRange;

				// Token: 0x0401271B RID: 75547
				public bool UseRandomScale;

				// Token: 0x0401271C RID: 75548
				public Vector3 RandomScale;

				// Token: 0x02003AFB RID: 15099
				public enum Type
				{
					// Token: 0x04012D58 RID: 77144
					Forward,
					// Token: 0x04012D59 RID: 77145
					Cone,
					// Token: 0x04012D5A RID: 77146
					Hemisphere,
					// Token: 0x04012D5B RID: 77147
					Circle,
					// Token: 0x04012D5C RID: 77148
					ConeNormalized,
					// Token: 0x04012D5D RID: 77149
					Cone60
				}
			}
		}

		// Token: 0x02002603 RID: 9731
		[CompilerGenerated]
		public class Class710
		{
			// Token: 0x06011876 RID: 71798 RVA: 0x00236649 File Offset: 0x00234849
			public bool <GetEmissionEffect>b__0(Effects.EmissionEffect x)
			{
				return x.Key == this.key;
			}

			// Token: 0x0400DF07 RID: 57095
			public string key;
		}

		// Token: 0x02002604 RID: 9732
		[CompilerGenerated]
		public class Class711
		{
			// Token: 0x06011878 RID: 71800 RVA: 0x00236664 File Offset: 0x00234864
			public bool <DisposeEmissionEffect>b__0(Effects.EmissionEffect x)
			{
				return x.Key == this.emission.PoolName;
			}

			// Token: 0x0400DF08 RID: 57096
			public GrenadeEmission emission;
		}
	}
}
