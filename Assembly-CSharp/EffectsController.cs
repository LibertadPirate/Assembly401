using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using DG.Tweening;
using EFT;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.Character.Data;
using EFT.EnvironmentEffect;
using EFT.HealthSystem;
using Systems.Effects;
using UnityEngine;
using UnityEngine.Audio;
using UnityStandardAssets.ImageEffects;

// Token: 0x020008DA RID: 2266
public class EffectsController : MonoBehaviour
{
	// Token: 0x17000ADC RID: 2780
	// (get) Token: 0x0600495E RID: 18782 RVA: 0x001A8A54 File Offset: 0x001A6C54
	// (set) Token: 0x0600495F RID: 18783 RVA: 0x001A8A5C File Offset: 0x001A6C5C
	public RainScreenDrops RainScreenDrops { get; set; }

	// Token: 0x17000ADD RID: 2781
	// (get) Token: 0x06004960 RID: 18784 RVA: 0x001A8A65 File Offset: 0x001A6C65
	// (set) Token: 0x06004961 RID: 18785 RVA: 0x001A8A6D File Offset: 0x001A6C6D
	public ScreenWater ScreenWater { get; set; }

	// Token: 0x06004962 RID: 18786 RVA: 0x0039F4E8 File Offset: 0x0039D6E8
	public void Awake()
	{
		this.method_3();
		this.action_0 = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.Sharpen.Bind(new Action<float>(this.method_10));
		PlayerCameraController.OnPlayerCameraControllerCreated += this.method_0;
		PlayerCameraController.OnPlayerCameraControllerDestroyed += this.method_2;
		this.action_1 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3546>(new Action<GClass3546>(this.method_14));
	}

	// Token: 0x06004963 RID: 18787 RVA: 0x0039F564 File Offset: 0x0039D764
	public void method_0(PlayerCameraController playerCameraController, Camera camera)
	{
		this.player_0 = playerCameraController.Player;
		foreach (IEffect effect in this.player_0.HealthController.GetAllActiveEffects(EBodyPart.Common))
		{
			foreach (EffectsController.Class633 @class in this.list_0)
			{
				EffectsController.Interface4 @interface = @class as EffectsController.Interface4;
				if (@interface != null)
				{
					@interface.ForceMaxValue(effect);
				}
				else
				{
					@class.AddEffect(effect);
				}
			}
		}
		this.player_0.HealthController.EffectStartedEvent += this.method_11;
		this.player_0.HealthController.EffectRemovedEvent += this.method_12;
		this.player_0.OnDamageReceived += this.method_7;
		this.player_0.HealthController.ApplyDamageEvent += this.method_6;
		this.player_0.HealthController.DiedEvent += this.method_9;
		this.player_0.HealthController.BurnEyesEvent += this.method_5;
		this.player_0.HealthController.StimulatorBuffEvent += this.method_13;
		this.player_0.OnGlassesChanged += this.method_4;
	}

	// Token: 0x06004964 RID: 18788 RVA: 0x0039F6F4 File Offset: 0x0039D8F4
	public void method_1(GClass3546 invokedEvent)
	{
		if (invokedEvent.PlayerProfileID == this.player_0.ProfileId)
		{
			this.eyeBurn_0.IsPaused = invokedEvent.IsPaused;
			if (this.eyeBurn_0.IsPaused)
			{
				this.eyeBurn_0.ClearEyeBurnRT();
			}
		}
	}

	// Token: 0x06004965 RID: 18789 RVA: 0x001A8A76 File Offset: 0x001A6C76
	public void method_2()
	{
		this.player_0 = null;
	}

	// Token: 0x06004966 RID: 18790 RVA: 0x0039F744 File Offset: 0x0039D944
	public void method_3()
	{
		EffectsCurveData component = this._effectsPrefab.GetComponent<EffectsCurveData>();
		if (component != null)
		{
			this.FastVineteFlicker = component.FastVineteFlicker;
		}
		else
		{
			Debug.LogError("Can't get EffectsController component");
		}
		this.RainScreenDrops = base.GetComponent<RainScreenDrops>();
		this.bloodOnScreen_0 = base.GetComponent<BloodOnScreen>();
		this.ScreenWater = base.GetComponent<ScreenWater>();
		this.FastVineteFlicker.postWrapMode = WrapMode.Loop;
		this.fastBlur_0 = base.GetComponent<FastBlur>();
		this.deathFade_0 = base.GetComponent<DeathFade>();
		if (this.deathFade_0 != null)
		{
			this.deathFade_0.enabled = false;
		}
		DepthOfField component2 = this._effectsPrefab.GetComponent<DepthOfField>();
		this.depthOfField_0 = (base.gameObject.GetComponent<DepthOfField>() ?? base.gameObject.AddComponentCopy(component2));
		this.depthOfField_0.aperture = component2.aperture;
		this.depthOfField_0.blurSampleCount = component2.blurSampleCount;
		this.depthOfField_0.blurType = component2.blurType;
		this.depthOfField_0.focalLength = component2.focalLength;
		this.depthOfField_0.focalSize = component2.focalSize;
		this.depthOfField_0.focalTransform = component2.focalTransform;
		this.depthOfField_0.foregroundOverlap = component2.foregroundOverlap;
		this.depthOfField_0.highResolution = component2.highResolution;
		this.depthOfField_0.maxBlurSize = component2.maxBlurSize;
		this.depthOfField_0.nearBlur = component2.nearBlur;
		CC_FastVignette component3 = this._effectsPrefab.GetComponent<CC_FastVignette>();
		this.cc_FastVignette_0 = (base.gameObject.GetComponent<CC_FastVignette>() ?? base.gameObject.AddComponentCopy(component3));
		this.cc_FastVignette_0.sharpness = component3.sharpness;
		this.cc_FastVignette_0.center = component3.center;
		this.cc_FastVignette_0.shader = component3.shader;
		this.float_6 = component3.darkness;
		this.cc_FastVignette_0.enabled = false;
		CC_DoubleVision component4 = this._effectsPrefab.GetComponent<CC_DoubleVision>();
		this.cc_DoubleVision_0 = (base.gameObject.GetComponent<CC_DoubleVision>() ?? base.gameObject.AddComponentCopy(component4));
		this.cc_DoubleVision_0.shader = component4.shader;
		this.cc_DoubleVision_0.enabled = false;
		this.cc_DoubleVision_0.displace = component4.displace;
		this.float_5 = component4.amount;
		CC_HueFocus component5 = this._effectsPrefab.GetComponent<CC_HueFocus>();
		this.cc_HueFocus_0 = (base.gameObject.GetComponent<CC_HueFocus>() ?? base.gameObject.AddComponentCopy(component5));
		this.cc_HueFocus_0.hue = component5.hue;
		this.cc_HueFocus_0.range = component5.range;
		this.cc_HueFocus_0.boost = component5.boost;
		this.cc_HueFocus_0.shader = component5.shader;
		this.cc_HueFocus_0.enabled = false;
		this.grenadeFlashScreenEffect_0 = base.gameObject.GetComponent<GrenadeFlashScreenEffect>();
		this.eyeBurn_0 = base.gameObject.GetComponent<EyeBurn>();
		CC_RadialBlur component6 = this._effectsPrefab.GetComponent<CC_RadialBlur>();
		this.cc_RadialBlur_0 = (base.gameObject.GetComponent<CC_RadialBlur>() ?? base.gameObject.AddComponentCopy(component6));
		this.cc_RadialBlur_0.shader = component6.shader;
		this.cc_RadialBlur_0.enabled = false;
		this.cc_RadialBlur_0.quality = component6.quality;
		this.cc_RadialBlur_0.center = component6.center;
		this.float_3 = component6.amount;
		CC_Blend cc_Blend = this._effectsPrefab.GetComponents<CC_Blend>()[0];
		this.cc_Blend_1 = base.gameObject.AddComponentCopy(cc_Blend);
		this.cc_Blend_1.shader = cc_Blend.shader;
		this.cc_Blend_1.enabled = false;
		this.float_4 = cc_Blend.amount;
		CC_Blend cc_Blend2 = this._effectsPrefab.GetComponents<CC_Blend>()[1];
		this.cc_Blend_0 = base.gameObject.AddComponentCopy(cc_Blend2);
		this.cc_Blend_0.shader = cc_Blend2.shader;
		this.cc_Blend_0.enabled = false;
		this.float_4 = cc_Blend2.amount;
		CC_Wiggle component7 = this._effectsPrefab.GetComponent<CC_Wiggle>();
		this.cc_Wiggle_0 = (base.gameObject.GetComponent<CC_Wiggle>() ?? base.gameObject.AddComponentCopy(component7));
		this.cc_Wiggle_0.shader = component7.shader;
		this.cc_Wiggle_0.enabled = false;
		this.float_7 = component7.scale;
		MotionBlur component8 = this._effectsPrefab.GetComponent<MotionBlur>();
		this.motionBlur_0 = (base.gameObject.GetComponent<MotionBlur>() ?? base.gameObject.AddComponentCopy(component8));
		this.motionBlur_0.shader = component8.shader;
		this.motionBlur_0.enabled = false;
		this.float_8 = component8.blurAmount;
		CC_Sharpen component9 = this._effectsPrefab.GetComponent<CC_Sharpen>();
		this.cc_Sharpen_0 = (base.gameObject.GetComponent<CC_Sharpen>() ?? base.gameObject.AddComponentCopy(component9));
		this.cc_Sharpen_0.shader = component9.shader;
		this.cc_Sharpen_0.enabled = false;
		this.float_9 = component9.strength;
		ChromaticAberration component10 = this._effectsPrefab.GetComponent<ChromaticAberration>();
		this.chromaticAberration_0 = (base.gameObject.GetComponent<ChromaticAberration>() ?? base.gameObject.AddComponentCopy(component10));
		ThermalVision component11 = this._effectsPrefab.GetComponent<ThermalVision>();
		this.thermalVision_0 = (base.gameObject.GetComponent<ThermalVision>() ?? base.gameObject.AddComponentCopy(component11));
		this.frostbiteEffect_0 = base.gameObject.GetComponent<FrostbiteEffect>();
		this.frostbiteEffect_0.enabled = false;
		this.class638_0 = new EffectsController.Class638(this, this.cc_Sharpen_0, this.float_9, 15f, new Type[]
		{
			typeof(GInterface350)
		});
		this.list_0.Clear();
		this.list_0.Add(this.class638_0);
		this.list_0.Add(new EffectsController.Class641(this, this.cc_Sharpen_0));
		this.list_0.Add(new EffectsController.Class640(this, this.cc_Sharpen_0, new Type[]
		{
			typeof(GInterface358)
		}));
		this.list_0.Add(new EffectsController.Class637(this, this.cc_RadialBlur_0, this.float_3, new Type[]
		{
			typeof(GInterface343),
			typeof(GInterface357),
			typeof(GInterface358)
		}));
		this.list_0.Add(new EffectsController.Class642(this, this.cc_Blend_0, this.float_4, new Type[]
		{
			typeof(GInterface356)
		}));
		this.list_0.Add(new EffectsController.Class634(this, this.cc_FastVignette_0, this.float_6, new Type[]
		{
			typeof(GInterface344),
			typeof(GInterface363)
		}));
		this.list_0.Add(new EffectsController.Class645(this, this.cc_Wiggle_0, this.float_7, new Type[]
		{
			typeof(GInterface352),
			typeof(GInterface356)
		}));
		this.list_0.Add(new EffectsController.Class646(this, this.motionBlur_0, this.float_8, new Type[]
		{
			typeof(GInterface352),
			typeof(GInterface356)
		}));
		this.list_0.Add(new EffectsController.Class635(this, this.cc_DoubleVision_0, this.float_5, new Type[]
		{
			typeof(GInterface352),
			typeof(GInterface360)
		}));
		this.list_0.Add(new EffectsController.Class647(this, base.gameObject.GetComponent<InfectionEffect>(), new Type[]
		{
			typeof(GInterface355)
		}));
		this.list_0.Add(new EffectsController.Class643(this, this.grenadeFlashScreenEffect_0, new Type[]
		{
			typeof(GInterface360)
		}));
		this.list_0.Add(new EffectsController.Class639(this, this.frostbiteEffect_0, new Type[]
		{
			typeof(GInterface372)
		}));
		base.gameObject.AddComponent<SSAAImpl>();
	}

	// Token: 0x06004967 RID: 18791 RVA: 0x0039FF68 File Offset: 0x0039E168
	public void method_4(VisorsItemClass glasses, bool isActive)
	{
		if (this.RainScreenDrops)
		{
			this.RainScreenDrops.ChangeGlassesState(isActive);
		}
		if (this.bloodOnScreen_0)
		{
			this.bloodOnScreen_0.ChangeGlassesState(isActive);
		}
		if (this.ScreenWater)
		{
			this.ScreenWater.ChangeGlassesState(isActive);
		}
	}

	// Token: 0x06004968 RID: 18792 RVA: 0x001A8A7F File Offset: 0x001A6C7F
	public void SetDoFFocalDistance(int fov, float minFov, float maxFov)
	{
		this.depthOfField_0.focalLength = 5.2f - Mathf.InverseLerp(minFov, maxFov, (float)fov) * (minFov / (maxFov - minFov));
	}

	// Token: 0x06004969 RID: 18793 RVA: 0x001A8AA1 File Offset: 0x001A6CA1
	public void method_5(Vector3 position, float str, float time)
	{
		this.eyeBurn_0.enabled = true;
		this.eyeBurn_0.Burn(position, str, this.player_0.MovementContext.PreviousRotation - this.player_0.MovementContext.Rotation);
	}

	// Token: 0x0600496A RID: 18794 RVA: 0x0039FFC0 File Offset: 0x0039E1C0
	public void method_6(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
	{
		if (!damageInfo.DamageType.IsBleeding())
		{
			return;
		}
		Vector3 vector = UnityEngine.Random.insideUnitSphere / 3f;
		vector += EFTHardSettings.Instance.BleedingCenters[(int)bodyPart];
		Vector3 direction = new Vector3(vector.x, 0f, vector.z);
		this.bloodOnScreen_0.HitBleeding(direction, (damageInfo.DamageType & EDamageType.HeavyBleeding) > (EDamageType)0);
	}

	// Token: 0x0600496B RID: 18795 RVA: 0x003A0038 File Offset: 0x0039E238
	public void method_7(float damage, EBodyPart bodyPart, EDamageType type, float damageReducedByArmor, MaterialType special = MaterialType.None)
	{
		if (base.enabled && base.gameObject.activeInHierarchy)
		{
			if (EffectsController.materialType_0.Contains(special))
			{
				this.method_8(special);
			}
			if (!type.IsSelfInflicted())
			{
				if (type != EDamageType.Undefined)
				{
					Vector3 vector = UnityEngine.Random.insideUnitSphere;
					Vector3 normalized = new Vector3(vector.x, 0f, vector.z);
					normalized = base.transform.InverseTransformDirection(normalized).normalized;
					float num = damage + damageReducedByArmor;
					float strength = Mathf.Sqrt(num) / 11.5f;
					float hands = 0.05f;
					float camera = 0.4f;
					switch (bodyPart)
					{
					case EBodyPart.Head:
						hands = 0.1f;
						camera = 1.3f;
						break;
					case EBodyPart.LeftArm:
					case EBodyPart.RightArm:
						hands = 0.15f;
						camera = 0.5f;
						break;
					case EBodyPart.LeftLeg:
					case EBodyPart.RightLeg:
						camera = 0.3f;
						break;
					}
					this.player_0.ProceduralWeaponAnimation.ForceReact.AddForce(strength, hands, camera);
					float power = this.player_0.MovementContext.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? num : ((bodyPart == EBodyPart.Head) ? (num * 6f) : (num * 3f));
					this.fastBlur_0.enabled = true;
					this.fastBlur_0.Hit(power);
					if (type == EDamageType.Fall)
					{
						return;
					}
					if (damage >= 0.1f)
					{
						this.bloodOnScreen_0.Hit(normalized);
						if (bodyPart == EBodyPart.Head)
						{
							vector = UnityEngine.Random.insideUnitSphere / 1.5f;
							vector += EFTHardSettings.Instance.BleedingCenters[(int)bodyPart];
							normalized = new Vector3(vector.x, 0f, vector.z);
							this.bloodOnScreen_0.Hit(normalized);
						}
					}
					return;
				}
			}
			return;
		}
	}

	// Token: 0x0600496C RID: 18796 RVA: 0x003A01F0 File Offset: 0x0039E3F0
	public void method_8(MaterialType specialMaterialType)
	{
		if (!Singleton<Effects>.Instantiated)
		{
			return;
		}
		AudioMixerGroup mixerGroup = null;
		if (MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			mixerGroup = (this.player_0.PointOfView.IsFirstPerson() ? MonoBehaviourSingleton<BetterAudio>.Instance.ClientPlayerSpeechMixer : MonoBehaviourSingleton<BetterAudio>.Instance.ObservedPlayerSpeechMixer);
		}
		Singleton<Effects>.Instance.EmitPlayerSoundOnly(specialMaterialType, this.player_0, 1f, mixerGroup);
	}

	// Token: 0x0600496D RID: 18797 RVA: 0x003A0250 File Offset: 0x0039E450
	public void method_9(EDamageType damageType)
	{
		if (base.enabled && base.gameObject.activeInHierarchy)
		{
			this.deathFade_0.enabled = true;
			this.deathFade_0.EnableEffect();
			this.fastBlur_0.enabled = true;
			this.fastBlur_0.Die();
			return;
		}
	}

	// Token: 0x0600496E RID: 18798 RVA: 0x003A02A4 File Offset: 0x0039E4A4
	public void OnDisable()
	{
		foreach (EffectsController.Class633 @class in this.list_0)
		{
			@class.ActiveEffects.Clear();
		}
	}

	// Token: 0x0600496F RID: 18799 RVA: 0x003A02FC File Offset: 0x0039E4FC
	public void OnDestroy()
	{
		PlayerCameraController.OnPlayerCameraControllerCreated -= this.method_0;
		PlayerCameraController.OnPlayerCameraControllerDestroyed -= this.method_2;
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		this.action_0 = null;
		Action action2 = this.action_1;
		if (action2 != null)
		{
			action2();
		}
		this.action_1 = null;
		if (this.player_0 == null)
		{
			return;
		}
		this.player_0.HealthController.EffectStartedEvent -= this.method_11;
		this.player_0.HealthController.EffectRemovedEvent -= this.method_12;
		this.player_0.OnDamageReceived -= this.method_7;
		this.player_0.HealthController.ApplyDamageEvent -= this.method_6;
		this.player_0.HealthController.DiedEvent -= this.method_9;
		this.player_0.HealthController.BurnEyesEvent -= this.method_5;
		this.player_0.HealthController.StimulatorBuffEvent -= this.method_13;
		this.player_0.OnGlassesChanged -= this.method_4;
		this.player_0 = null;
	}

	// Token: 0x06004970 RID: 18800 RVA: 0x001A8AE1 File Offset: 0x001A6CE1
	public void method_10(float value)
	{
		EffectsController.Class638 @class = this.class638_0;
		if (@class == null)
		{
			return;
		}
		@class.ChangeDefaultSharpenValue(value);
	}

	// Token: 0x06004971 RID: 18801 RVA: 0x003A0448 File Offset: 0x0039E648
	public void method_11(IEffect effect)
	{
		foreach (EffectsController.Class633 @class in this.list_0)
		{
			@class.AddEffect(effect);
		}
	}

	// Token: 0x06004972 RID: 18802 RVA: 0x003A049C File Offset: 0x0039E69C
	public void method_12(IEffect effect)
	{
		foreach (EffectsController.Class633 @class in this.list_0)
		{
			@class.DeleteEffect(effect);
		}
	}

	// Token: 0x06004973 RID: 18803 RVA: 0x003A04F0 File Offset: 0x0039E6F0
	public void method_13(IPlayerBuff buff)
	{
		foreach (EffectsController.Class633 @class in this.list_0)
		{
			@class.StimulatorBuff(buff);
		}
	}

	// Token: 0x06004974 RID: 18804 RVA: 0x003A0544 File Offset: 0x0039E744
	public void Update()
	{
		for (int i = 0; i < this.list_0.Count; i++)
		{
			if (this.list_0[i].Enabled)
			{
				this.list_0[i].UpdateAmount();
			}
		}
	}

	// Token: 0x06004977 RID: 18807 RVA: 0x001A8B1F File Offset: 0x001A6D1F
	[CompilerGenerated]
	public void method_14(GClass3546 invokedEvent)
	{
		this.method_1(invokedEvent);
	}

	// Token: 0x04003F25 RID: 16165
	private const float float_0 = 5.2f;

	// Token: 0x04003F26 RID: 16166
	private const float float_1 = 15f;

	// Token: 0x04003F27 RID: 16167
	private const float float_2 = 11.5f;

	// Token: 0x04003F28 RID: 16168
	[SerializeField]
	private GameObject _effectsPrefab;

	// Token: 0x04003F29 RID: 16169
	[SerializeField]
	public AnimationCurve FastVineteFlicker;

	// Token: 0x04003F2A RID: 16170
	[CompilerGenerated]
	private RainScreenDrops rainScreenDrops_0;

	// Token: 0x04003F2B RID: 16171
	[CompilerGenerated]
	private ScreenWater screenWater_0;

	// Token: 0x04003F2C RID: 16172
	private CC_FastVignette cc_FastVignette_0;

	// Token: 0x04003F2D RID: 16173
	private CC_DoubleVision cc_DoubleVision_0;

	// Token: 0x04003F2E RID: 16174
	private CC_HueFocus cc_HueFocus_0;

	// Token: 0x04003F2F RID: 16175
	private CC_RadialBlur cc_RadialBlur_0;

	// Token: 0x04003F30 RID: 16176
	private CC_Sharpen cc_Sharpen_0;

	// Token: 0x04003F31 RID: 16177
	private CC_Blend cc_Blend_0;

	// Token: 0x04003F32 RID: 16178
	private CC_Blend cc_Blend_1;

	// Token: 0x04003F33 RID: 16179
	private CC_Wiggle cc_Wiggle_0;

	// Token: 0x04003F34 RID: 16180
	private MotionBlur motionBlur_0;

	// Token: 0x04003F35 RID: 16181
	private BloodOnScreen bloodOnScreen_0;

	// Token: 0x04003F36 RID: 16182
	private GrenadeFlashScreenEffect grenadeFlashScreenEffect_0;

	// Token: 0x04003F37 RID: 16183
	private EyeBurn eyeBurn_0;

	// Token: 0x04003F38 RID: 16184
	private FastBlur fastBlur_0;

	// Token: 0x04003F39 RID: 16185
	private DepthOfField depthOfField_0;

	// Token: 0x04003F3A RID: 16186
	private readonly List<EffectsController.Class633> list_0 = new List<EffectsController.Class633>();

	// Token: 0x04003F3B RID: 16187
	private EffectsController.Class638 class638_0;

	// Token: 0x04003F3C RID: 16188
	private ChromaticAberration chromaticAberration_0;

	// Token: 0x04003F3D RID: 16189
	private ThermalVision thermalVision_0;

	// Token: 0x04003F3E RID: 16190
	private FrostbiteEffect frostbiteEffect_0;

	// Token: 0x04003F3F RID: 16191
	private float float_3;

	// Token: 0x04003F40 RID: 16192
	private float float_4;

	// Token: 0x04003F41 RID: 16193
	private float float_5;

	// Token: 0x04003F42 RID: 16194
	private float float_6;

	// Token: 0x04003F43 RID: 16195
	private float float_7;

	// Token: 0x04003F44 RID: 16196
	private float float_8;

	// Token: 0x04003F45 RID: 16197
	private float float_9;

	// Token: 0x04003F46 RID: 16198
	private DeathFade deathFade_0;

	// Token: 0x04003F47 RID: 16199
	private Player player_0;

	// Token: 0x04003F48 RID: 16200
	private Action action_0;

	// Token: 0x04003F49 RID: 16201
	private Action action_1;

	// Token: 0x04003F4A RID: 16202
	private static readonly MaterialType[] materialType_0 = new MaterialType[]
	{
		MaterialType.GlassVisor,
		MaterialType.Helmet,
		MaterialType.HelmetRicochet
	};

	// Token: 0x02002587 RID: 9607
	public abstract class Class633
	{
		// Token: 0x0601170C RID: 71436 RVA: 0x00235278 File Offset: 0x00233478
		public virtual void AddEffect(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.Toggle(true);
		}

		// Token: 0x0601170D RID: 71437 RVA: 0x002352A1 File Offset: 0x002334A1
		public virtual void DeleteEffect(IEffect effect)
		{
			if (!this.ActiveEffects.Remove(effect))
			{
				return;
			}
			if (this.ActiveEffects.Count == 0)
			{
				this.UpdateAmount();
				this.Toggle(false);
			}
		}

		// Token: 0x0601170E RID: 71438 RVA: 0x002352CC File Offset: 0x002334CC
		public virtual void StimulatorBuff(IPlayerBuff buff)
		{
		}

		// Token: 0x0601170F RID: 71439 RVA: 0x00661CA8 File Offset: 0x0065FEA8
		public virtual float vmethod_0()
		{
			float num = 0f;
			foreach (IEffect effect in this.ActiveEffects)
			{
				num += effect.CurrentStrength;
			}
			return num;
		}

		// Token: 0x06011710 RID: 71440 RVA: 0x002352CE File Offset: 0x002334CE
		public virtual void Toggle(bool value)
		{
			this.Enabled = value;
		}

		// Token: 0x06011711 RID: 71441
		public abstract void UpdateAmount();

		// Token: 0x06011712 RID: 71442 RVA: 0x002352D7 File Offset: 0x002334D7
		public Class633()
		{
		}

		// Token: 0x0400DD1E RID: 56606
		public List<IEffect> ActiveEffects = new List<IEffect>();

		// Token: 0x0400DD1F RID: 56607
		public Type[] ValidTypes;

		// Token: 0x0400DD20 RID: 56608
		public float MaxEffectValue;

		// Token: 0x0400DD21 RID: 56609
		public bool Enabled;

		// Token: 0x0400DD22 RID: 56610
		[NonSerialized]
		public EffectsController EffectsController_0;
	}

	// Token: 0x02002588 RID: 9608
	public interface Interface4
	{
		// Token: 0x06011713 RID: 71443
		void ForceMaxValue(IEffect effect);
	}

	// Token: 0x02002589 RID: 9609
	public class Class634 : EffectsController.Class633
	{
		// Token: 0x06011714 RID: 71444 RVA: 0x002352EA File Offset: 0x002334EA
		public Class634(EffectsController effectsController, CC_FastVignette cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_FastVignette_0 = cameraEffect;
			this.ValidTypes = types;
		}

		// Token: 0x06011715 RID: 71445 RVA: 0x00661D08 File Offset: 0x0065FF08
		public override void UpdateAmount()
		{
			float value = this.vmethod_0();
			this.Cc_FastVignette_0.darkness = Mathf.Clamp01(value) * this.MaxEffectValue * this.EffectsController_0.FastVineteFlicker.Evaluate(Time.realtimeSinceStartup);
		}

		// Token: 0x06011716 RID: 71446 RVA: 0x0023530F File Offset: 0x0023350F
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.Cc_FastVignette_0.enabled = value;
		}

		// Token: 0x0400DD23 RID: 56611
		[NonSerialized]
		public CC_FastVignette Cc_FastVignette_0;
	}

	// Token: 0x0200258A RID: 9610
	public class Class635 : EffectsController.Class633
	{
		// Token: 0x06011717 RID: 71447 RVA: 0x00235324 File Offset: 0x00233524
		public Class635(EffectsController effectsController, CC_DoubleVision cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_DoubleVision_0 = cameraEffect;
			this.ValidTypes = types;
		}

		// Token: 0x06011718 RID: 71448 RVA: 0x00661D4C File Offset: 0x0065FF4C
		public override void UpdateAmount()
		{
			float value = this.vmethod_0();
			this.Cc_DoubleVision_0.amount = Mathf.Clamp01(value) * this.MaxEffectValue;
		}

		// Token: 0x06011719 RID: 71449 RVA: 0x00235349 File Offset: 0x00233549
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.Cc_DoubleVision_0.enabled = value;
		}

		// Token: 0x0400DD24 RID: 56612
		[NonSerialized]
		public CC_DoubleVision Cc_DoubleVision_0;
	}

	// Token: 0x0200258B RID: 9611
	public class Class636 : EffectsController.Class633
	{
		// Token: 0x0601171A RID: 71450 RVA: 0x0023535E File Offset: 0x0023355E
		public Class636(EffectsController effectsController, CC_HueFocus cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_HueFocus_0 = cameraEffect;
			this.ValidTypes = types;
		}

		// Token: 0x0601171B RID: 71451 RVA: 0x00661D78 File Offset: 0x0065FF78
		public override void UpdateAmount()
		{
			float value = this.vmethod_0();
			this.Cc_HueFocus_0.amount = Mathf.Clamp01(value) * this.MaxEffectValue;
		}

		// Token: 0x0601171C RID: 71452 RVA: 0x00235383 File Offset: 0x00233583
		public override void Toggle(bool value)
		{
			this.Cc_HueFocus_0.enabled = value;
		}

		// Token: 0x0400DD25 RID: 56613
		[NonSerialized]
		public CC_HueFocus Cc_HueFocus_0;
	}

	// Token: 0x0200258C RID: 9612
	public class Class637 : EffectsController.Class633
	{
		// Token: 0x0601171D RID: 71453 RVA: 0x00235391 File Offset: 0x00233591
		public Class637(EffectsController effectsController, CC_RadialBlur cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_RadialBlur_0 = cameraEffect;
			this.ValidTypes = types;
		}

		// Token: 0x0601171E RID: 71454 RVA: 0x00661DA4 File Offset: 0x0065FFA4
		public override void UpdateAmount()
		{
			bool flag = false;
			foreach (IEffect effect in this.ActiveEffects)
			{
				if ((effect is GInterface358 || effect is GInterface372) && effect.State != EEffectState.Residued)
				{
					flag = false;
					break;
				}
				if (effect is GInterface357 && effect.State != EEffectState.Residued)
				{
					flag = true;
				}
			}
			float num = this.vmethod_0();
			num = Mathf.Clamp01(num);
			if (flag)
			{
				num += (Mathf.Cos(Time.time * 7f) + Mathf.Sin(Time.time * 3f)) * 0.2f;
			}
			else
			{
				num = Mathf.Lerp(this.Cc_RadialBlur_0.amount / this.MaxEffectValue, num, 0.15f);
			}
			this.Cc_RadialBlur_0.amount = num * this.MaxEffectValue * this.Float_0;
		}

		// Token: 0x0601171F RID: 71455 RVA: 0x00661E9C File Offset: 0x0066009C
		public override float vmethod_0()
		{
			foreach (IEffect effect in this.ActiveEffects)
			{
				if ((effect is GInterface358 || effect is GInterface372) && effect.State != EEffectState.Residued)
				{
					return 0f;
				}
			}
			return base.vmethod_0();
		}

		// Token: 0x06011720 RID: 71456 RVA: 0x002353C1 File Offset: 0x002335C1
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.Cc_RadialBlur_0.enabled = value;
			this.Float_0 = 1f - this.EffectsController_0.player_0.Skills.StressPain;
		}

		// Token: 0x0400DD26 RID: 56614
		[NonSerialized]
		public CC_RadialBlur Cc_RadialBlur_0;

		// Token: 0x0400DD27 RID: 56615
		[NonSerialized]
		public float Float_0 = 1f;
	}

	// Token: 0x0200258D RID: 9613
	public class Class638 : EffectsController.Class633
	{
		// Token: 0x06011721 RID: 71457 RVA: 0x002353FC File Offset: 0x002335FC
		public Class638(EffectsController effectsController, CC_Sharpen cameraEffect, float maxEffectValue, float durationTime, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_Sharpen_0 = cameraEffect;
			this.ValidTypes = types;
			this.UpdateAmount();
		}

		// Token: 0x06011722 RID: 71458 RVA: 0x00661F14 File Offset: 0x00660114
		public override void UpdateAmount()
		{
			float value = this.vmethod_0();
			this.Cc_Sharpen_0.strength = this.Float_0 + Mathf.Clamp(value, 0f, 2f) * (this.MaxEffectValue - this.Float_0);
			this.Cc_Sharpen_0.enabled = ((double)this.Cc_Sharpen_0.strength >= 0.1 || (this.Cc_Sharpen_0.strength == 0f && this.Cc_Sharpen_0.DoDesaturate));
		}

		// Token: 0x06011723 RID: 71459 RVA: 0x00235427 File Offset: 0x00233627
		public void ChangeDefaultSharpenValue(float defaultValue)
		{
			this.Float_0 = defaultValue;
			this.UpdateAmount();
		}

		// Token: 0x0400DD28 RID: 56616
		[NonSerialized]
		public CC_Sharpen Cc_Sharpen_0;

		// Token: 0x0400DD29 RID: 56617
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400DD2A RID: 56618
		[NonSerialized]
		public bool Bool_0;
	}

	// Token: 0x0200258E RID: 9614
	public class Class639 : EffectsController.Class633
	{
		// Token: 0x06011724 RID: 71460 RVA: 0x00661FA0 File Offset: 0x006601A0
		public Class639(EffectsController controller, FrostbiteEffect effect, params Type[] types)
		{
			this.ValidTypes = types;
			this.EffectsController_0 = controller;
			this.FrostbiteEffect_0 = effect;
			if (this.FrostbiteEffect_0 != null)
			{
				this.FrostbiteEffect_0.enabled = false;
				this.FrostbiteEffect_0.Radius = 1f;
			}
			this.Toggle(false);
		}

		// Token: 0x06011725 RID: 71461 RVA: 0x00235436 File Offset: 0x00233636
		public override void AddEffect(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.Toggle(true);
			this.FrostbiteEffect_0.enabled = true;
			this.method_0();
		}

		// Token: 0x06011726 RID: 71462 RVA: 0x00661FFC File Offset: 0x006601FC
		public override void DeleteEffect(IEffect effect)
		{
			int num = this.ActiveEffects.IndexOf(effect);
			if (num == -1)
			{
				return;
			}
			this.ActiveEffects.RemoveAt(num);
			this.Bool_0 = true;
			this.method_0();
		}

		// Token: 0x06011727 RID: 71463 RVA: 0x00235471 File Offset: 0x00233671
		public void method_0()
		{
			if (this.FrostbiteEffect_0 == null)
			{
				return;
			}
			this.MaxEffectValue = ((this.ActiveEffects.Count > 0) ? 0.325f : 1f);
		}

		// Token: 0x06011728 RID: 71464 RVA: 0x00662034 File Offset: 0x00660234
		public override void UpdateAmount()
		{
			if (this.FrostbiteEffect_0 == null)
			{
				return;
			}
			float maxDelta = this.FrostbiteEffect_0.Speed * Time.deltaTime;
			this.FrostbiteEffect_0.Radius = Mathf.MoveTowards(this.FrostbiteEffect_0.Radius, this.MaxEffectValue, maxDelta);
			if (this.Bool_0 && this.FrostbiteEffect_0.Radius >= 1f)
			{
				this.Bool_0 = false;
				this.FrostbiteEffect_0.Radius = 1f;
				this.Toggle(false);
				this.FrostbiteEffect_0.enabled = false;
			}
		}

		// Token: 0x0400DD2B RID: 56619
		[NonSerialized]
		public const float Float_0 = 0.325f;

		// Token: 0x0400DD2C RID: 56620
		[NonSerialized]
		public const float Float_1 = 1f;

		// Token: 0x0400DD2D RID: 56621
		[NonSerialized]
		public FrostbiteEffect FrostbiteEffect_0;

		// Token: 0x0400DD2E RID: 56622
		[NonSerialized]
		public bool Bool_0;
	}

	// Token: 0x0200258F RID: 9615
	public class Class640 : EffectsController.Class633
	{
		// Token: 0x06011729 RID: 71465 RVA: 0x002354A2 File Offset: 0x002336A2
		public Class640(EffectsController effectsController, CC_Sharpen cameraEffect, params Type[] types)
		{
			this.ValidTypes = types;
			this.EffectsController_0 = effectsController;
			this.Cc_Sharpen_0 = cameraEffect;
			this.method_0();
		}

		// Token: 0x0601172A RID: 71466 RVA: 0x002354D0 File Offset: 0x002336D0
		public override void AddEffect(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.Toggle(true);
			this.method_0();
		}

		// Token: 0x0601172B RID: 71467 RVA: 0x006620C8 File Offset: 0x006602C8
		public override void DeleteEffect(IEffect effect)
		{
			int num = this.ActiveEffects.IndexOf(effect);
			if (num == -1)
			{
				return;
			}
			this.ActiveEffects.RemoveAt(num);
			this.Bool_0 = true;
			this.method_0();
		}

		// Token: 0x0601172C RID: 71468 RVA: 0x00662100 File Offset: 0x00660300
		public void method_0()
		{
			if (this.Cc_Sharpen_0 == null)
			{
				return;
			}
			this.MaxEffectValue = ((this.ActiveEffects.Count > 0) ? 1f : 0f);
			bool flag = !this.Cc_Sharpen_0.FailedToGetDesaturate && this.Cc_Sharpen_0.DesaturateEffectSettingsProvider;
			this.Float_3 = (flag ? this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.MinMaxRadius.x : this.Cc_Sharpen_0.MinMaxRadius.x);
			this.Float_4 = (flag ? this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.MinMaxRadius.y : this.Cc_Sharpen_0.MinMaxRadius.y);
			this.Float_2 = ((this.ActiveEffects.Count > 0) ? this.Float_3 : this.Float_4);
		}

		// Token: 0x0601172D RID: 71469 RVA: 0x006621E0 File Offset: 0x006603E0
		public override void UpdateAmount()
		{
			if (this.Cc_Sharpen_0 == null)
			{
				return;
			}
			bool flag;
			float num = (flag = (!this.Cc_Sharpen_0.FailedToGetDesaturate && this.Cc_Sharpen_0.DesaturateEffectSettingsProvider)) ? this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.Radius : this.Cc_Sharpen_0.Radius;
			float num2 = flag ? this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.MaskDesaturate : this.Cc_Sharpen_0.MaskDesaturate;
			this.method_2(flag);
			if (!this.Bool_0)
			{
				this.method_1(flag);
				return;
			}
			if (num >= this.Float_4)
			{
				this.method_1(flag);
				if (num2 <= 0f)
				{
					if (flag)
					{
						this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.Radius = this.Float_4;
					}
					this.Cc_Sharpen_0.Radius = this.Float_4;
					this.Bool_0 = false;
					this.Toggle(false);
				}
			}
		}

		// Token: 0x0601172E RID: 71470 RVA: 0x006622C8 File Offset: 0x006604C8
		public void method_1(bool desaturateProvider)
		{
			if (desaturateProvider)
			{
				this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.MaskDesaturate = Mathf.MoveTowards(this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.MaskDesaturate, this.MaxEffectValue, Time.deltaTime * 0.5f);
			}
			this.Cc_Sharpen_0.MaskDesaturate = Mathf.MoveTowards(this.Cc_Sharpen_0.MaskDesaturate, this.MaxEffectValue, Time.deltaTime * 0.5f);
		}

		// Token: 0x0601172F RID: 71471 RVA: 0x0066233C File Offset: 0x0066053C
		public void method_2(bool desaturateProvider)
		{
			if (desaturateProvider)
			{
				this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.Radius = Mathf.MoveTowards(this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.Radius, this.Float_2, Time.deltaTime * 0.2f);
			}
			this.Cc_Sharpen_0.Radius = Mathf.MoveTowards(this.Cc_Sharpen_0.Radius, this.Float_2, Time.deltaTime * 0.2f);
		}

		// Token: 0x0400DD2F RID: 56623
		[NonSerialized]
		public const float Float_0 = 1f;

		// Token: 0x0400DD30 RID: 56624
		[NonSerialized]
		public const float Float_1 = 0f;

		// Token: 0x0400DD31 RID: 56625
		[NonSerialized]
		public CC_Sharpen Cc_Sharpen_0;

		// Token: 0x0400DD32 RID: 56626
		[NonSerialized]
		public float Float_2 = 1f;

		// Token: 0x0400DD33 RID: 56627
		[NonSerialized]
		public float Float_3;

		// Token: 0x0400DD34 RID: 56628
		[NonSerialized]
		public float Float_4;

		// Token: 0x0400DD35 RID: 56629
		[NonSerialized]
		public bool Bool_0;
	}

	// Token: 0x02002590 RID: 9616
	public class Class641 : EffectsController.Class633
	{
		// Token: 0x06011730 RID: 71472 RVA: 0x006623B0 File Offset: 0x006605B0
		public static bool smethod_0(IEffect effect)
		{
			GInterface376 ginterface = effect as GInterface376;
			return (ginterface != null && ginterface.MedItem is MedKitItemClass) || effect is GInterface344;
		}

		// Token: 0x06011731 RID: 71473 RVA: 0x002354FF File Offset: 0x002336FF
		public Class641(EffectsController effectsController, CC_Sharpen cameraEffect)
		{
			this.EffectsController_0 = effectsController;
			this.Cc_Sharpen_0 = cameraEffect;
			this.method_0();
			this.Enabled = true;
		}

		// Token: 0x06011732 RID: 71474 RVA: 0x00235522 File Offset: 0x00233722
		public override void AddEffect(IEffect effect)
		{
			if (!EffectsController.Class641.smethod_0(effect))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.method_0();
		}

		// Token: 0x06011733 RID: 71475 RVA: 0x006623E8 File Offset: 0x006605E8
		public override void DeleteEffect(IEffect effect)
		{
			int num = this.ActiveEffects.IndexOf(effect);
			if (num == -1)
			{
				return;
			}
			this.ActiveEffects.RemoveAt(num);
			this.method_0();
		}

		// Token: 0x06011734 RID: 71476 RVA: 0x0066241C File Offset: 0x0066061C
		public void method_0()
		{
			float maxEffectValue;
			if (this.ActiveEffects.Count <= 0)
			{
				maxEffectValue = 0f;
			}
			else
			{
				maxEffectValue = this.ActiveEffects.Max(new Func<IEffect, float>(EffectsController.Class641.Class648.class648_0.method_0));
			}
			this.MaxEffectValue = maxEffectValue;
		}

		// Token: 0x06011735 RID: 71477 RVA: 0x0023553F File Offset: 0x0023373F
		public override void UpdateAmount()
		{
			this.method_1();
		}

		// Token: 0x06011736 RID: 71478 RVA: 0x00662470 File Offset: 0x00660670
		public void method_1()
		{
			if (this.Cc_Sharpen_0.FailedToGetDesaturate)
			{
				this.Cc_Sharpen_0.HealthDesaturate = Mathf.MoveTowards(this.Cc_Sharpen_0.HealthDesaturate, this.MaxEffectValue, Time.deltaTime * 0.1f);
				return;
			}
			if (this.Cc_Sharpen_0.DesaturateEffectSettingsProvider)
			{
				this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.HealthDesaturate = Mathf.MoveTowards(this.Cc_Sharpen_0.DesaturateEffectSettingsProvider.HealthDesaturate, this.MaxEffectValue, Time.deltaTime * 0.1f);
			}
		}

		// Token: 0x0400DD36 RID: 56630
		[NonSerialized]
		public static Dictionary<Type, float> Dictionary_0 = new Dictionary<Type, float>
		{
			{
				typeof(GInterface376),
				-0.15f
			},
			{
				typeof(GInterface344),
				0.15f
			},
			{
				typeof(GInterface357),
				0.3f
			}
		};

		// Token: 0x0400DD37 RID: 56631
		[NonSerialized]
		public const float Float_0 = 0f;

		// Token: 0x0400DD38 RID: 56632
		[NonSerialized]
		public CC_Sharpen Cc_Sharpen_0;

		// Token: 0x02003949 RID: 14665
		[CompilerGenerated]
		[Serializable]
		public class Class648
		{
			// Token: 0x06015A3E RID: 88638 RVA: 0x002639CA File Offset: 0x00261BCA
			public float method_0(IEffect x)
			{
				return EffectsController.Class641.Dictionary_0[x.Type];
			}

			// Token: 0x040126E1 RID: 75489
			public static readonly EffectsController.Class641.Class648 class648_0 = new EffectsController.Class641.Class648();

			// Token: 0x040126E2 RID: 75490
			public static Func<IEffect, float> func_0;
		}
	}

	// Token: 0x02002591 RID: 9617
	public class Class642 : EffectsController.Class633
	{
		// Token: 0x06011738 RID: 71480 RVA: 0x00235547 File Offset: 0x00233747
		public Class642(EffectsController effectsController, CC_Blend cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_Blend_0 = cameraEffect;
			this.ValidTypes = types;
		}

		// Token: 0x06011739 RID: 71481 RVA: 0x00662558 File Offset: 0x00660758
		public override void AddEffect(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			if (this.ActiveEffects.Count == 0)
			{
				this.Float_0 = Time.time;
				this.Float_1 = Time.time + 10f;
			}
			this.ActiveEffects.Add(effect);
			this.Toggle(true);
			this.Bool_0 = false;
		}

		// Token: 0x0601173A RID: 71482 RVA: 0x006625BC File Offset: 0x006607BC
		public override void DeleteEffect(IEffect effect)
		{
			int num = this.ActiveEffects.IndexOf(effect);
			if (num == -1)
			{
				return;
			}
			this.ActiveEffects.RemoveAt(num);
			if (this.ActiveEffects.Count == 0)
			{
				this.Float_0 = Time.time;
				this.Float_1 = Time.time + 10f;
				this.Bool_0 = true;
			}
		}

		// Token: 0x0601173B RID: 71483 RVA: 0x00662618 File Offset: 0x00660818
		public override void UpdateAmount()
		{
			this.Float_2 = (this.Bool_0 ? Mathf.InverseLerp(this.Float_1, this.Float_0, Time.time) : Mathf.InverseLerp(this.Float_0, this.Float_1, Time.time));
			this.Cc_Blend_0.amount = this.Float_2 * this.MaxEffectValue;
			if (this.Float_2 <= 0f && this.ActiveEffects.Count < 1)
			{
				this.Toggle(false);
			}
		}

		// Token: 0x0601173C RID: 71484 RVA: 0x0023556C File Offset: 0x0023376C
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.Cc_Blend_0.enabled = value;
			this.Cc_Blend_0.amount = 0f;
		}

		// Token: 0x0400DD39 RID: 56633
		[NonSerialized]
		public CC_Blend Cc_Blend_0;

		// Token: 0x0400DD3A RID: 56634
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400DD3B RID: 56635
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400DD3C RID: 56636
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400DD3D RID: 56637
		[NonSerialized]
		public float Float_2;
	}

	// Token: 0x02002592 RID: 9618
	public class Class643 : EffectsController.Class633
	{
		// Token: 0x0601173D RID: 71485 RVA: 0x00235591 File Offset: 0x00233791
		public Class643(EffectsController effectsController, GrenadeFlashScreenEffect screenScreenEffect, params Type[] types)
		{
			this.ValidTypes = types;
			this.EffectsController_0 = effectsController;
			this.GrenadeFlashScreenEffect_0 = screenScreenEffect;
		}

		// Token: 0x0601173E RID: 71486 RVA: 0x0066269C File Offset: 0x0066089C
		public override void AddEffect(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.Toggle(true);
			if (EnvironmentManager.Instance.Environment == EnvironmentType.Indoor)
			{
				this.List_0.Add(effect);
			}
			this.GrenadeFlashScreenEffect_0.Explode(effect.Strength);
		}

		// Token: 0x0601173F RID: 71487 RVA: 0x006626FC File Offset: 0x006608FC
		public override void DeleteEffect(IEffect effect)
		{
			int num = this.ActiveEffects.IndexOf(effect);
			if (num == -1)
			{
				return;
			}
			this.ActiveEffects.RemoveAt(num);
			if (this.ActiveEffects.Count == 0)
			{
				this.Toggle(false);
			}
			this.List_0.Remove(effect);
		}

		// Token: 0x06011740 RID: 71488 RVA: 0x002355B9 File Offset: 0x002337B9
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.GrenadeFlashScreenEffect_0.enabled = value;
		}

		// Token: 0x06011741 RID: 71489 RVA: 0x002355CE File Offset: 0x002337CE
		public override void UpdateAmount()
		{
			this.GrenadeFlashScreenEffect_0.EffectStrength = (float)Math.Sqrt((double)this.ActiveEffects.Max(new Func<IEffect, float>(this.method_0)));
		}

		// Token: 0x06011742 RID: 71490 RVA: 0x002355F9 File Offset: 0x002337F9
		[CompilerGenerated]
		public float method_0(IEffect e)
		{
			if (!this.List_0.Contains(e))
			{
				return e.CurrentStrength;
			}
			return Mathf.Clamp01(e.CurrentStrength * 1.25f);
		}

		// Token: 0x0400DD3E RID: 56638
		[NonSerialized]
		public GrenadeFlashScreenEffect GrenadeFlashScreenEffect_0;

		// Token: 0x0400DD3F RID: 56639
		[NonSerialized]
		public List<IEffect> List_0 = new List<IEffect>();
	}

	// Token: 0x02002593 RID: 9619
	public class Class644 : EffectsController.Class633
	{
		// Token: 0x06011743 RID: 71491 RVA: 0x00662748 File Offset: 0x00660948
		public override void UpdateAmount()
		{
			float num = this.vmethod_0();
			CameraClass.Instance.Camera.fieldOfView = CameraClass.Instance.Fov + num * num * num + (Mathf.Cos(Time.time * this.Float_0) + Mathf.Cos(Time.time * this.Float_1)) * (Mathf.Clamp01(num - 1.5f) / 3f);
		}

		// Token: 0x06011744 RID: 71492 RVA: 0x00235621 File Offset: 0x00233821
		public Class644(EffectsController effectsController, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.ValidTypes = types;
		}

		// Token: 0x06011745 RID: 71493 RVA: 0x0023564D File Offset: 0x0023384D
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			if (!value)
			{
				CameraClass.Instance.Camera.fieldOfView = CameraClass.Instance.Fov;
			}
		}

		// Token: 0x0400DD40 RID: 56640
		[NonSerialized]
		public float Float_0 = 17f;

		// Token: 0x0400DD41 RID: 56641
		[NonSerialized]
		public float Float_1 = 5f;

		// Token: 0x0400DD42 RID: 56642
		[NonSerialized]
		public float Float_2;
	}

	// Token: 0x02002594 RID: 9620
	public class Class645 : EffectsController.Class633
	{
		// Token: 0x06011746 RID: 71494 RVA: 0x006627B4 File Offset: 0x006609B4
		public Class645(EffectsController effectsController, CC_Wiggle cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.Cc_Wiggle_0 = cameraEffect;
			this.ValidTypes = types;
			this.List_0 = new List<IPlayerBuff>();
		}

		// Token: 0x06011747 RID: 71495 RVA: 0x00662884 File Offset: 0x00660A84
		public override void AddEffect(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.Toggle(true);
			this.Float_0 = 0f;
			this.Float_1 = 0f;
			this.method_0();
			this.Cc_Wiggle_0.str = 1f;
		}

		// Token: 0x06011748 RID: 71496 RVA: 0x006628E4 File Offset: 0x00660AE4
		public override void DeleteEffect(IEffect effect)
		{
			int num = this.ActiveEffects.IndexOf(effect);
			if (num == -1)
			{
				return;
			}
			this.ActiveEffects.RemoveAt(num);
			this.method_0();
		}

		// Token: 0x06011749 RID: 71497 RVA: 0x00662918 File Offset: 0x00660B18
		public override void StimulatorBuff(IPlayerBuff buff)
		{
			if (buff.Settings.BuffType != EStimulatorBuffType.ContusionWiggle)
			{
				return;
			}
			if (buff.Active)
			{
				this.List_0.Add(buff);
			}
			else
			{
				this.List_0.Remove(buff);
			}
			this.Toggle(this.ActiveEffects.Count > 0 || this.List_0.Count > 0);
			this.method_0();
		}

		// Token: 0x0601174A RID: 71498 RVA: 0x00662984 File Offset: 0x00660B84
		public void method_0()
		{
			this.Float_0 = 0f;
			this.Float_1 = 0f;
			if (this.ActiveEffects.Any(new Func<IEffect, bool>(EffectsController.Class645.Class649.class649_0.method_0)))
			{
				this.Float_0 = this.Dictionary_0[typeof(GInterface350)];
				this.Float_1 = this.Dictionary_1[typeof(GInterface350)];
			}
			else if (this.ActiveEffects.Count > 0)
			{
				this.Float_0 = this.ActiveEffects.Max(new Func<IEffect, float>(this.method_1));
				this.Float_1 = this.ActiveEffects.Max(new Func<IEffect, float>(this.method_2));
			}
			if (this.List_0.Count > 0)
			{
				this.Float_0 = Mathf.Max(this.Float_0, this.List_0.Max(new Func<IPlayerBuff, float>(EffectsController.Class645.Class649.class649_0.method_1)) * this.Dictionary_0[typeof(GInterface352)]);
				this.Float_1 = Mathf.Max(this.Float_1, this.List_0.Max(new Func<IPlayerBuff, float>(EffectsController.Class645.Class649.class649_0.method_2)) * this.Dictionary_1[typeof(GInterface352)]);
			}
		}

		// Token: 0x0601174B RID: 71499 RVA: 0x00662B08 File Offset: 0x00660D08
		public override void UpdateAmount()
		{
			float value = this.vmethod_0();
			this.Cc_Wiggle_0.speed = Mathf.Clamp01(value) * this.Float_0;
			this.Cc_Wiggle_0.scale = Mathf.Clamp01(value) * this.Float_1;
			if (this.ActiveEffects.Count + this.List_0.Count == 0)
			{
				this.Cc_Wiggle_0.str = Mathf.Lerp(this.Cc_Wiggle_0.str, 0f, Time.deltaTime);
				if (this.Cc_Wiggle_0.str < 0.01f)
				{
					this.Toggle(false);
				}
			}
		}

		// Token: 0x0601174C RID: 71500 RVA: 0x00235672 File Offset: 0x00233872
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.Cc_Wiggle_0.enabled = value;
		}

		// Token: 0x0601174D RID: 71501 RVA: 0x00235687 File Offset: 0x00233887
		public override float vmethod_0()
		{
			return base.vmethod_0() + this.List_0.Sum(new Func<IPlayerBuff, float>(EffectsController.Class645.Class649.class649_0.method_3));
		}

		// Token: 0x0601174E RID: 71502 RVA: 0x002356BA File Offset: 0x002338BA
		[CompilerGenerated]
		public float method_1(IEffect e)
		{
			return this.Dictionary_0[e.Type];
		}

		// Token: 0x0601174F RID: 71503 RVA: 0x002356CD File Offset: 0x002338CD
		[CompilerGenerated]
		public float method_2(IEffect e)
		{
			return this.Dictionary_1[e.Type];
		}

		// Token: 0x0400DD43 RID: 56643
		[NonSerialized]
		public CC_Wiggle Cc_Wiggle_0;

		// Token: 0x0400DD44 RID: 56644
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400DD45 RID: 56645
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400DD46 RID: 56646
		[NonSerialized]
		public List<IPlayerBuff> List_0;

		// Token: 0x0400DD47 RID: 56647
		[NonSerialized]
		public Dictionary<Type, float> Dictionary_0 = new Dictionary<Type, float>
		{
			{
				typeof(GInterface352),
				0.8f
			},
			{
				typeof(GInterface356),
				0.4f
			},
			{
				typeof(GInterface350),
				4f
			}
		};

		// Token: 0x0400DD48 RID: 56648
		[NonSerialized]
		public Dictionary<Type, float> Dictionary_1 = new Dictionary<Type, float>
		{
			{
				typeof(GInterface352),
				8f
			},
			{
				typeof(GInterface356),
				5f
			},
			{
				typeof(GInterface350),
				1.5f
			}
		};

		// Token: 0x0200394A RID: 14666
		[CompilerGenerated]
		[Serializable]
		public class Class649
		{
			// Token: 0x06015A41 RID: 88641 RVA: 0x002639F0 File Offset: 0x00261BF0
			public bool method_0(IEffect e)
			{
				return e is GInterface350;
			}

			// Token: 0x06015A42 RID: 88642 RVA: 0x002639FB File Offset: 0x00261BFB
			public float method_1(IPlayerBuff b)
			{
				return b.Value;
			}

			// Token: 0x06015A43 RID: 88643 RVA: 0x00263A03 File Offset: 0x00261C03
			public float method_2(IPlayerBuff b)
			{
				return b.Value;
			}

			// Token: 0x06015A44 RID: 88644 RVA: 0x00263A0B File Offset: 0x00261C0B
			public float method_3(IPlayerBuff buff)
			{
				return buff.Value;
			}

			// Token: 0x040126E3 RID: 75491
			public static readonly EffectsController.Class645.Class649 class649_0 = new EffectsController.Class645.Class649();

			// Token: 0x040126E4 RID: 75492
			public static Func<IEffect, bool> func_0;

			// Token: 0x040126E5 RID: 75493
			public static Func<IPlayerBuff, float> func_1;

			// Token: 0x040126E6 RID: 75494
			public static Func<IPlayerBuff, float> func_2;

			// Token: 0x040126E7 RID: 75495
			public static Func<IPlayerBuff, float> func_3;
		}
	}

	// Token: 0x02002595 RID: 9621
	public class Class646 : EffectsController.Class633
	{
		// Token: 0x06011750 RID: 71504 RVA: 0x00662BA4 File Offset: 0x00660DA4
		public Class646(EffectsController effectsController, MotionBlur cameraEffect, float maxEffectValue, params Type[] types)
		{
			this.EffectsController_0 = effectsController;
			this.MaxEffectValue = maxEffectValue;
			this.MotionBlur_0 = cameraEffect;
			this.ValidTypes = types;
			this.List_0 = new List<IPlayerBuff>();
		}

		// Token: 0x06011751 RID: 71505 RVA: 0x002356E0 File Offset: 0x002338E0
		public override float vmethod_0()
		{
			return base.vmethod_0() + this.List_0.Sum(new Func<IPlayerBuff, float>(EffectsController.Class646.Class650.class650_0.method_0));
		}

		// Token: 0x06011752 RID: 71506 RVA: 0x00662C2C File Offset: 0x00660E2C
		public override void UpdateAmount()
		{
			float value = this.vmethod_0();
			this.MaxEffectValue = Mathf.Lerp(this.MaxEffectValue, this.Float_0, Time.deltaTime);
			this.MotionBlur_0.blurAmount = Mathf.Clamp01(value) * this.MaxEffectValue;
		}

		// Token: 0x06011753 RID: 71507 RVA: 0x00235713 File Offset: 0x00233913
		public override void AddEffect(IEffect effect)
		{
			base.AddEffect(effect);
			this.method_0();
		}

		// Token: 0x06011754 RID: 71508 RVA: 0x00235722 File Offset: 0x00233922
		public override void DeleteEffect(IEffect effect)
		{
			base.DeleteEffect(effect);
			this.method_0();
		}

		// Token: 0x06011755 RID: 71509 RVA: 0x00662C74 File Offset: 0x00660E74
		public override void StimulatorBuff(IPlayerBuff buff)
		{
			if (buff.Settings.BuffType != EStimulatorBuffType.ContusionBlur)
			{
				return;
			}
			if (buff.Active)
			{
				this.List_0.Add(buff);
			}
			else
			{
				this.List_0.Remove(buff);
			}
			this.Toggle(this.ActiveEffects.Count > 0 || this.List_0.Count > 0);
			this.method_0();
		}

		// Token: 0x06011756 RID: 71510 RVA: 0x00662CE0 File Offset: 0x00660EE0
		public void method_0()
		{
			this.Float_0 = 0f;
			foreach (IEffect effect in this.ActiveEffects)
			{
				if (this.Float_0 <= this.Dictionary_0[effect.Type])
				{
					this.Float_0 = this.Dictionary_0[effect.Type];
				}
			}
			if (this.List_0.Count > 0)
			{
				this.Float_0 = Mathf.Max(this.Float_0, this.List_0.Max(new Func<IPlayerBuff, float>(EffectsController.Class646.Class650.class650_0.method_1)) * this.Dictionary_0[typeof(GInterface352)]);
			}
		}

		// Token: 0x06011757 RID: 71511 RVA: 0x00235731 File Offset: 0x00233931
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.MotionBlur_0.enabled = value;
		}

		// Token: 0x0400DD49 RID: 56649
		[NonSerialized]
		public MotionBlur MotionBlur_0;

		// Token: 0x0400DD4A RID: 56650
		[NonSerialized]
		public Dictionary<Type, float> Dictionary_0 = new Dictionary<Type, float>
		{
			{
				typeof(GInterface352),
				0.8f
			},
			{
				typeof(GInterface356),
				0.3f
			},
			{
				typeof(GInterface350),
				1.4f
			}
		};

		// Token: 0x0400DD4B RID: 56651
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400DD4C RID: 56652
		[NonSerialized]
		public List<IPlayerBuff> List_0;

		// Token: 0x0200394B RID: 14667
		[CompilerGenerated]
		[Serializable]
		public class Class650
		{
			// Token: 0x06015A47 RID: 88647 RVA: 0x00263A27 File Offset: 0x00261C27
			public float method_0(IPlayerBuff buff)
			{
				return buff.Value;
			}

			// Token: 0x06015A48 RID: 88648 RVA: 0x00263A2F File Offset: 0x00261C2F
			public float method_1(IPlayerBuff b)
			{
				return b.Value;
			}

			// Token: 0x040126E8 RID: 75496
			public static readonly EffectsController.Class646.Class650 class650_0 = new EffectsController.Class646.Class650();

			// Token: 0x040126E9 RID: 75497
			public static Func<IPlayerBuff, float> func_0;

			// Token: 0x040126EA RID: 75498
			public static Func<IPlayerBuff, float> func_1;
		}
	}

	// Token: 0x02002596 RID: 9622
	public class Class647 : EffectsController.Class633, EffectsController.Interface4
	{
		// Token: 0x06011758 RID: 71512 RVA: 0x00662DC8 File Offset: 0x00660FC8
		public Class647(EffectsController effectsController, InfectionEffect cameraEffect, params Type[] types)
		{
			this.InfectionEffect_0 = cameraEffect;
			this.EffectsController_0 = effectsController;
			this.ValidTypes = types;
			GClass3019.ZombieInfectionSettings zombieInfection = Singleton<BackendConfigSettingsClass>.Instance.Health.Effects.ZombieInfection;
			this.Float_0 = zombieInfection.float_0;
			this.Float_1 = zombieInfection.HearingDebuffPercentage;
			this.FirstPersonPlayerHearingSettings_0 = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/prefabs/character/firstpersonplayerhearingsettings.bundle", null);
		}

		// Token: 0x06011759 RID: 71513 RVA: 0x00662E34 File Offset: 0x00661034
		public override void UpdateAmount()
		{
			if (this.Bool_0)
			{
				return;
			}
			this.Float_2 += Time.deltaTime;
			if (this.Float_2 >= this.Float_0)
			{
				this.Float_2 = this.Float_0;
				this.Bool_0 = true;
			}
			this.InfectionEffect_0.EffectValue = this.Float_2 / this.Float_0;
		}

		// Token: 0x0601175A RID: 71514 RVA: 0x00662E98 File Offset: 0x00661098
		public override void Toggle(bool value)
		{
			base.Toggle(value);
			this.InfectionEffect_0.EffectValue = 0f;
			this.Float_2 = 0f;
			this.Bool_0 = false;
			if (value)
			{
				this.SetHearingDebuff(this.Float_1, this.Float_0);
				return;
			}
			this.ResetHearingDebuff();
		}

		// Token: 0x0601175B RID: 71515 RVA: 0x00662EEC File Offset: 0x006610EC
		public void ForceMaxValue(IEffect effect)
		{
			if (!this.ValidTypes.Contains(effect.Type))
			{
				return;
			}
			this.ActiveEffects.Add(effect);
			this.InfectionEffect_0.EffectValue = 1f;
			this.Bool_0 = true;
			this.ResetHearingDebuff();
			this.SetHearingDebuff(this.Float_1, 1f);
			base.Toggle(true);
		}

		// Token: 0x0601175C RID: 71516 RVA: 0x00662F50 File Offset: 0x00661150
		public void SetHearingDebuff(float debuffPercentage, float fadeTime = 1f)
		{
			GClass1174 gclass;
			if (!GClass3670.TryGetData<GClass1174>(out gclass))
			{
				return;
			}
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			if (instance == null)
			{
				return;
			}
			float value = 1f - debuffPercentage;
			float volumeDB = this.FirstPersonPlayerHearingSettings_0.GetVolumeDB(value);
			float lowpassFreq = this.FirstPersonPlayerHearingSettings_0.GetLowpassFreq(value);
			float reverbLevel = this.FirstPersonPlayerHearingSettings_0.GetReverbLevel(value);
			AudioMixer audioMixer = instance.WorldMixer.audioMixer;
			audioMixer.DOKill(false);
			audioMixer.DOSetFloat(gclass.WorldMixerVolume, volumeDB, fadeTime);
			audioMixer.DOSetFloat(gclass.WorldMixerLowpassFreq, lowpassFreq, fadeTime);
			audioMixer.DOSetFloat(gclass.WorldMixerReverbLevel, reverbLevel, fadeTime);
		}

		// Token: 0x0601175D RID: 71517 RVA: 0x00235746 File Offset: 0x00233946
		public void ResetHearingDebuff()
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				return;
			}
			MonoBehaviourSingleton<BetterAudio>.Instance.ResetWorldMixerValues();
		}

		// Token: 0x0400DD4D RID: 56653
		[NonSerialized]
		public InfectionEffect InfectionEffect_0;

		// Token: 0x0400DD4E RID: 56654
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400DD4F RID: 56655
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400DD50 RID: 56656
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400DD51 RID: 56657
		[NonSerialized]
		public float Float_2;

		// Token: 0x0400DD52 RID: 56658
		[NonSerialized]
		public FirstPersonPlayerHearingSettings FirstPersonPlayerHearingSettings_0;
	}
}
