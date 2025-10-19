using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Visual;
using JetBrains.Annotations;
using MultiFlare;
using Systems.Effects;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive
{
	// Token: 0x02001CD8 RID: 7384
	[ExecuteInEditMode]
	[GAttribute8(20500)]
	public class LampController : Turnable, GInterface467, GInterface31
	{
		// Token: 0x0600E1CF RID: 57807 RVA: 0x0059B4E8 File Offset: 0x005996E8
		public void TryToBlowUp(IExplosiveItem grenade, in Vector3 grenadePosition)
		{
			Vector3 position = base.transform.position;
			float num = Vector3.Distance(position, grenadePosition);
			float strength = Mathf.InverseLerp(grenade.MaxExplosionDistance * 2f, grenade.MinExplosionDistance / 2f, num);
			this.method_6(strength, this.NetId ^ this.NetId << (int)(num * 10f));
			if (num > grenade.MinExplosionDistance * 2f)
			{
				return;
			}
			RaycastHit raycastHit;
			if (Physics.Linecast(grenadePosition, position, out raycastHit, LayerMaskClass.GrenadeObstaclesColliderMask) && !raycastHit.transform.IsChildOf(base.transform))
			{
				return;
			}
			this.BallisticCollider.ApplyHit(new DamageInfoStruct
			{
				DamageType = EDamageType.Explosion,
				HitPoint = grenadePosition
			}, ShotIdStruct.EMPTY_SHOT_ID);
		}

		// Token: 0x140003B1 RID: 945
		// (add) Token: 0x0600E1D0 RID: 57808 RVA: 0x0059B5BC File Offset: 0x005997BC
		// (remove) Token: 0x0600E1D1 RID: 57809 RVA: 0x0059B5F4 File Offset: 0x005997F4
		public event Action OnLampDestroy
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

		// Token: 0x170026E7 RID: 9959
		// (get) Token: 0x0600E1D2 RID: 57810 RVA: 0x0020E3AE File Offset: 0x0020C5AE
		// (set) Token: 0x0600E1D3 RID: 57811 RVA: 0x0020E3B6 File Offset: 0x0020C5B6
		public bool Enabled
		{
			get
			{
				return this.bool_3;
			}
			set
			{
				this.bool_3 = value;
				this.Switch(this.estate_0);
			}
		}

		// Token: 0x0600E1D4 RID: 57812 RVA: 0x0059B62C File Offset: 0x0059982C
		public void Awake()
		{
			this.int_2 = LampController.int_1;
			LampController.int_1 = (LampController.int_1 + 1) % 20;
			this._materialsWithEmission = this._materialsWithEmission.Where(new Func<MaterialEmission, bool>(LampController.Class2679.class2679_0.method_0)).ToArray<MaterialEmission>();
			MaterialEmission[] materialsWithEmission = this._materialsWithEmission;
			for (int i = 0; i < materialsWithEmission.Length; i++)
			{
				materialsWithEmission[i].Init();
			}
			MaterialColor[] legacyMaterialsWithEmission = this._legacyMaterialsWithEmission;
			for (int i = 0; i < legacyMaterialsWithEmission.Length; i++)
			{
				legacyMaterialsWithEmission[i].Init();
			}
			if (!Application.isPlaying)
			{
				return;
			}
			this.bool_4 = true;
			base.RegisterForNetwork();
			this.configurableJointSpawner_0 = base.GetComponentInChildren<ConfigurableJointSpawner>();
			this.rigidbodySpawner_0 = base.GetComponentInChildren<RigidbodySpawner>();
			Vector3 position = base.transform.position;
			this.int_4 = (int)Mathf.Repeat(position.x + position.y * 10f + position.z * 100f, 1000f);
			this.class2678_0 = new LampController.Class2678(this.int_4);
			this.float_9 = new float[this.Lights.Length];
			this.float_10 = new float[this.AreaAndTubeLights.Length];
			this.list_0 = new List<CullingLightObject>();
			this.list_1 = new List<CullingAdvancedLightObject>();
			this.list_2 = new List<VolumetricLight>();
			this.flicker_0 = base.gameObject.GetComponentsInChildren<Flicker>();
			this.ginterface145_0 = ((this.AudioSource == null) ? new GClass1494(base.gameObject, this.Rolloff) : new GClass1495(this.AudioSource, base.gameObject, this.Rolloff));
			this.ginterface145_0.SetPitch(this.int_4, this.PitchRandom);
			for (int j = 0; j < this.Lights.Length; j++)
			{
				this.float_9[j] = this.Lights[j].intensity;
				CullingLightObject component = this.Lights[j].GetComponent<CullingLightObject>();
				if (component != null)
				{
					this.list_0.Add(component);
				}
				SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
				if ((instance != null) ? instance.Graphics.Settings.VolumetricLight : null)
				{
					VolumetricLight component2 = this.Lights[j].GetComponent<VolumetricLight>();
					if (component2 != null)
					{
						this.list_2.Add(component2);
					}
				}
			}
			for (int k = 0; k < this.AreaAndTubeLights.Length; k++)
			{
				this.float_10[k] = this.AreaAndTubeLights[k].m_Intensity;
				CullingAdvancedLightObject component3 = this.AreaAndTubeLights[k].GetComponent<CullingAdvancedLightObject>();
				if (component3 != null)
				{
					this.list_1.Add(component3);
				}
			}
			this.color_0 = new Color[this.CustomLights.Length];
			for (int l = 0; l < this.CustomLights.Length; l++)
			{
				this.color_0[l] = this.CustomLights[l].Color;
			}
			this.method_7(this.LampState == Turnable.EState.TurningOn || this.LampState == Turnable.EState.On);
		}

		// Token: 0x0600E1D5 RID: 57813 RVA: 0x0059B944 File Offset: 0x00599B44
		public void Start()
		{
			for (int i = this.list_2.Count - 1; i >= 0; i--)
			{
				if (this.list_2[i] == null)
				{
					this.list_2.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600E1D6 RID: 57814 RVA: 0x0059B98C File Offset: 0x00599B8C
		public void OnDisable()
		{
			GClass862.UnregisterInSystem<LampController>(this);
			foreach (FlareLight flareLight in this.MultiFlareLights)
			{
				if (flareLight != null)
				{
					flareLight.enabled = false;
				}
			}
		}

		// Token: 0x0600E1D7 RID: 57815 RVA: 0x0059B9C8 File Offset: 0x00599BC8
		public void OnEnable()
		{
			GClass862.RegisterInSystem<LampController>(this);
			if (Application.isPlaying)
			{
				this.TurnLights(this.bool_0, true);
				return;
			}
			foreach (FlareLight flareLight in this.MultiFlareLights)
			{
				if (flareLight != null)
				{
					flareLight.enabled = (this.LampState == Turnable.EState.TurningOn || this.LampState == Turnable.EState.On || this.LampState == Turnable.EState.ConstantFlickering);
				}
			}
		}

		// Token: 0x0600E1D8 RID: 57816 RVA: 0x0020E3CB File Offset: 0x0020C5CB
		public void method_1(bool turnOn)
		{
			if (this.Enabled)
			{
				if (!turnOn && this.LampState == Turnable.EState.On)
				{
					this.Switch(Turnable.EState.Off);
					return;
				}
				if (turnOn && this.LampState == Turnable.EState.Off)
				{
					this.Switch(Turnable.EState.On);
				}
			}
		}

		// Token: 0x0600E1D9 RID: 57817 RVA: 0x0059BA38 File Offset: 0x00599C38
		public void method_2()
		{
			if (!this.isTimeOfDayDependant)
			{
				return;
			}
			if (!GClass4.IsAvailable)
			{
				return;
			}
			if (!this.isCertainInterval)
			{
				this.method_1(!GClass4.Instance.IsDay);
				return;
			}
			float hour = GClass4.Instance.Cycle.Hour;
			if ((hour <= Mathf.Abs(this.MinMaxAmount1.y) && hour >= Mathf.Abs(this.MinMaxAmount1.x)) || (hour <= Mathf.Abs(this.MinMaxAmount2.y) && hour >= Mathf.Abs(this.MinMaxAmount2.x)))
			{
				this.method_1(true);
				return;
			}
			this.method_1(false);
		}

		// Token: 0x0600E1DA RID: 57818 RVA: 0x0059BAE0 File Offset: 0x00599CE0
		public void method_3()
		{
			if (this.configurableJointSpawner_0 == null || this.rigidbodySpawner_0 == null)
			{
				return;
			}
			this.rigidbody_0 = this.rigidbodySpawner_0.Create();
			EFTPhysicsClass.GClass745.SupportRigidbody(this.rigidbody_0, 0f, null);
			this.rigidbody_0.maxDepenetrationVelocity = 10f;
			this.rigidbody_0.isKinematic = false;
			ConfigurableJoint configurableJoint = this.configurableJointSpawner_0.Create() as ConfigurableJoint;
			if (configurableJoint == null)
			{
				throw new Exception("Configurable is not a ConfigurableJoint");
			}
			configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
			configurableJoint.enablePreprocessing = false;
			this.float_14 = 30f;
		}

		// Token: 0x0600E1DB RID: 57819 RVA: 0x0020E3FC File Offset: 0x0020C5FC
		public void method_4()
		{
			this.configurableJointSpawner_0.Remove();
			this.rigidbodySpawner_0.Remove();
			this.rigidbody_0 = null;
		}

		// Token: 0x0600E1DC RID: 57820 RVA: 0x0059BB88 File Offset: 0x00599D88
		public void method_5()
		{
			if (this.rigidbody_0 == null)
			{
				return;
			}
			this.float_14 -= Time.deltaTime;
			if (this.float_14 <= 0f || this.rigidbody_0.IsSleeping())
			{
				this.method_4();
			}
		}

		// Token: 0x0600E1DD RID: 57821 RVA: 0x0059BBD8 File Offset: 0x00599DD8
		public void method_6(float strength, int randomSeed)
		{
			this.StartFlickering(strength);
			float num = this.JointBreakProbability * strength;
			if (!this.bool_2 && num > 0f && GClass2608.Range(randomSeed, 0f, 1f) <= num)
			{
				this.method_3();
				this.bool_2 = true;
			}
		}

		// Token: 0x0600E1DE RID: 57822 RVA: 0x0059BC28 File Offset: 0x00599E28
		public void StartFlickering(float strength)
		{
			this.float_3 = this.TurnedOnFlickering;
			this.float_4 = strength * this.IntactTime / 2f + this.IntactTime / 2f;
			this.float_5 = 0f;
			this.float_1 = (this.TurnedOnFlickering = 8f * (0.5f + strength));
		}

		// Token: 0x0600E1DF RID: 57823 RVA: 0x0059BC8C File Offset: 0x00599E8C
		public override void Switch(Turnable.EState switchTo)
		{
			this.estate_0 = switchTo;
			if (!this.bool_3 && (switchTo == Turnable.EState.On || switchTo == Turnable.EState.TurningOn || switchTo == Turnable.EState.ConstantFlickering))
			{
				switchTo = Turnable.EState.Off;
			}
			switch (switchTo)
			{
			case Turnable.EState.TurningOn:
			case Turnable.EState.TurningOff:
				break;
			case Turnable.EState.On:
				if (!base.gameObject.activeSelf)
				{
					base.gameObject.SmartEnable();
				}
				this.float_11 = UnityEngine.Random.Range(this.TurnedOnLengthMinMax.x, this.TurnedOnLengthMinMax.y);
				this.float_11 = Mathf.Max(0.1f, this.float_11);
				this.float_6 = Time.time + this.float_11;
				this.LampState = Turnable.EState.TurningOn;
				this.method_10(this.TurnedOnClipStart, false);
				return;
			case Turnable.EState.Off:
				this.TurnLights(false, true);
				this.float_12 = UnityEngine.Random.Range(this.TurnedOffLengthMinMax.x, this.TurnedOffLengthMinMax.y);
				this.float_12 = Mathf.Max(0.1f, this.float_12);
				this.float_6 = Time.time + this.float_12;
				this.LampState = Turnable.EState.TurningOff;
				return;
			case Turnable.EState.Destroyed:
			{
				this.LampState = Turnable.EState.Destroyed;
				this.TurnLights(false, true);
				if (Singleton<Effects>.Instantiated)
				{
					Singleton<Effects>.Instance.Emit(this.DestroyEffect, (this.DestroyEffectPivot == null) ? base.transform.position : this.DestroyEffectPivot.position, (this.DestroyEffectPivot == null) ? base.transform.TransformDirection(this.EffectDirection) : this.DestroyEffectPivot.TransformDirection(this.EffectDirection));
				}
				this.method_11();
				this.method_12();
				this.method_8();
				Action action = this.action_0;
				if (action == null)
				{
					return;
				}
				action();
				return;
			}
			case Turnable.EState.ConstantFlickering:
				this.TurnLights(true, false);
				this.LampState = Turnable.EState.ConstantFlickering;
				if (this.FlickeringClipLoop != null)
				{
					this.method_10(this.FlickeringClipLoop, true);
					return;
				}
				break;
			case Turnable.EState.SmoothOff:
				this.float_12 = UnityEngine.Random.Range(this.TurnedOffLengthMinMax.x, this.TurnedOffLengthMinMax.y);
				this.float_12 = Mathf.Max(0.1f, this.float_12);
				this.float_6 = Time.time + this.float_12;
				this.LampState = Turnable.EState.TurningOff;
				return;
			default:
				this.float_12 = 0f;
				this.float_6 = Time.time;
				break;
			}
		}

		// Token: 0x0600E1E0 RID: 57824 RVA: 0x0020E41B File Offset: 0x0020C61B
		public void TurnOn()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600E1E1 RID: 57825 RVA: 0x0020E422 File Offset: 0x0020C622
		public void TurnOff()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600E1E2 RID: 57826 RVA: 0x0020E429 File Offset: 0x0020C629
		public void method_7(bool on)
		{
			this.float_6 = float.MaxValue;
			this.LampState = (on ? Turnable.EState.On : Turnable.EState.Off);
			this.Switch(this.LampState);
			this.float_6 = Time.time;
		}

		// Token: 0x0600E1E3 RID: 57827 RVA: 0x0059BEE4 File Offset: 0x0059A0E4
		public void method_8()
		{
			Flicker[] array = this.flicker_0;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.Destroy(array[i]);
			}
			this.flicker_0 = new Flicker[0];
			foreach (VolumetricLight obj in this.list_2)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.list_2.Clear();
			foreach (CullingLightObject obj2 in this.list_0)
			{
				UnityEngine.Object.Destroy(obj2);
			}
			this.list_0.Clear();
			foreach (CullingAdvancedLightObject obj3 in this.list_1)
			{
				UnityEngine.Object.Destroy(obj3);
			}
			this.list_1.Clear();
			Light[] lights = this.Lights;
			for (int i = 0; i < lights.Length; i++)
			{
				UnityEngine.Object.Destroy(lights[i]);
			}
			this.Lights = new Light[0];
			BaseLight[] areaAndTubeLights = this.AreaAndTubeLights;
			for (int i = 0; i < areaAndTubeLights.Length; i++)
			{
				UnityEngine.Object.Destroy(areaAndTubeLights[i]);
			}
			this.AreaAndTubeLights = new BaseLight[0];
			AdvancedLight[] customLights = this.CustomLights;
			for (int i = 0; i < customLights.Length; i++)
			{
				UnityEngine.Object.Destroy(customLights[i]);
			}
			this.CustomLights = new AdvancedLight[0];
			this.color_0 = new Color[0];
		}

		// Token: 0x0600E1E4 RID: 57828 RVA: 0x0059C090 File Offset: 0x0059A290
		public bool method_9()
		{
			switch (this.LampState)
			{
			case Turnable.EState.TurningOn:
				if (this.TurningOnFlickering > 0f)
				{
					return true;
				}
				break;
			case Turnable.EState.TurningOff:
				if (this.TurningOffFlickering > 0f)
				{
					return true;
				}
				break;
			case Turnable.EState.ConstantFlickering:
			case Turnable.EState.SmoothOff:
				return true;
			}
			return false;
		}

		// Token: 0x0600E1E5 RID: 57829 RVA: 0x0059C0E8 File Offset: 0x0059A2E8
		public void ManualUpdate()
		{
			this.int_3 = (this.int_3 + 1) % 20;
			if (this.int_3 != this.int_2 && !this.method_9())
			{
				return;
			}
			float num = 0f;
			float num2 = 1f;
			bool flag = this.bool_0;
			this.method_5();
			this.method_2();
			float time = Time.time;
			switch (this.LampState)
			{
			case Turnable.EState.TurningOn:
			{
				if (this.Blinking)
				{
					if (this.class2678_0.IsBlink(time, this.BlinkingFreq, this.Randomness))
					{
						flag = true;
						this.float_7 = time + this.SingleBlinkLength;
					}
					else if (time > this.float_7)
					{
						flag = false;
						this.float_7 = float.MaxValue;
					}
				}
				else
				{
					flag = true;
				}
				num = this.TurningOnFlickering;
				float num3 = (this.float_11 > 0f) ? Mathf.Clamp01((this.float_6 - time) / this.float_11) : 0f;
				num2 = Mathf.Pow(1f - num3, this.FadeInPower);
				if (this.float_6 < time)
				{
					this.LampState = Turnable.EState.On;
					this.float_6 = float.MaxValue;
					this.method_10(this.TurnedOnClipLoop, true);
					flag = true;
				}
				break;
			}
			case Turnable.EState.TurningOff:
				num = this.TurningOffFlickering;
				num2 = Mathf.Pow((this.float_6 - time) / this.float_12, this.FadeOutPower);
				if (this.float_6 < time)
				{
					this.LampState = Turnable.EState.Off;
					this.float_6 = float.MaxValue;
					if (this.TurnOffClip != null)
					{
						this.method_10(this.TurnOffClip, false);
					}
					else
					{
						this.method_11();
					}
					flag = false;
				}
				break;
			case Turnable.EState.On:
				if (this.float_5 < 1f)
				{
					this.TurnedOnFlickering = Mathf.Lerp(this.float_1, this.float_3, this.float_5);
					this.float_5 += Time.deltaTime / this.float_4;
				}
				else
				{
					this.TurnedOnFlickering = this.float_3;
				}
				if (Application.isPlaying && this.ginterface145_0.IsLoop && !this.ginterface145_0.IsPlaying)
				{
					this.ginterface145_0.ContinuePlay();
				}
				num = this.TurnedOnFlickering;
				break;
			case Turnable.EState.Off:
			case Turnable.EState.ConstantFlickering:
				break;
			case Turnable.EState.Destroyed:
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (this.LampState == Turnable.EState.ConstantFlickering)
			{
				num2 = (this._useCurve ? this._animationCurve.Evaluate(time * this.FlickeringFreq) : Mathf.PerlinNoise(time * this.FlickeringFreq, (float)this.int_4));
				num2 /= 1.5f;
			}
			else if (num > 0f)
			{
				num2 += (Mathf.PerlinNoise(time * this.FlickeringFreq, (float)this.int_4) - 0.5f) * num;
			}
			this.TurnLights(flag, false);
			if (flag)
			{
				this.method_13(num2);
			}
			if (this.bool_0 && this.bool_2 && this.float_13 < Time.time)
			{
				if (Singleton<Effects>.Instantiated)
				{
					Singleton<Effects>.Instance.Emit(this.SparksEffect, (this.SparksEmmiterTransform == null) ? base.transform.position : this.SparksEmmiterTransform.position, Vector3.down);
				}
				this.float_13 = Time.time + UnityEngine.Random.Range(this.SparksFreq.x, this.SparksFreq.y);
			}
		}

		// Token: 0x0600E1E6 RID: 57830 RVA: 0x0059C42C File Offset: 0x0059A62C
		public void method_10([CanBeNull] AudioClip clip, bool loop = false)
		{
			float volume = UnityEngine.Random.Range(this.FlickVolume.x, this.FlickVolume.y);
			GInterface145 ginterface = this.ginterface145_0;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Play(clip, volume, loop);
		}

		// Token: 0x0600E1E7 RID: 57831 RVA: 0x0020E45A File Offset: 0x0020C65A
		public void method_11()
		{
			GInterface145 ginterface = this.ginterface145_0;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Stop();
		}

		// Token: 0x0600E1E8 RID: 57832 RVA: 0x0020E46C File Offset: 0x0020C66C
		public void method_12()
		{
			GInterface145 ginterface = this.ginterface145_0;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Release();
		}

		// Token: 0x0600E1E9 RID: 57833 RVA: 0x0059C468 File Offset: 0x0059A668
		public void TurnLights(bool on, bool force = false)
		{
			if (on == this.bool_0 && !force)
			{
				return;
			}
			this.bool_0 = on;
			FlareLight[] multiFlareLights = this.MultiFlareLights;
			for (int i = 0; i < multiFlareLights.Length; i++)
			{
				multiFlareLights[i].enabled = on;
			}
			Light[] lights = this.Lights;
			for (int i = 0; i < lights.Length; i++)
			{
				lights[i].enabled = on;
			}
			foreach (VolumetricLight volumetricLight in this.list_2)
			{
				volumetricLight.enabled = on;
			}
			foreach (CullingLightObject cullingLightObject in this.list_0)
			{
				if (!(cullingLightObject == null))
				{
					cullingLightObject.Switch(on);
				}
			}
			BaseLight[] areaAndTubeLights = this.AreaAndTubeLights;
			for (int i = 0; i < areaAndTubeLights.Length; i++)
			{
				areaAndTubeLights[i].enabled = on;
			}
			AdvancedLight[] customLights = this.CustomLights;
			for (int i = 0; i < customLights.Length; i++)
			{
				customLights[i].enabled = on;
			}
			if (Application.isPlaying)
			{
				MaterialEmission[] materialsWithEmission = this._materialsWithEmission;
				for (int i = 0; i < materialsWithEmission.Length; i++)
				{
					materialsWithEmission[i].TurnLights(on);
				}
				MaterialColor[] legacyMaterialsWithEmission = this._legacyMaterialsWithEmission;
				for (int i = 0; i < legacyMaterialsWithEmission.Length; i++)
				{
					legacyMaterialsWithEmission[i].TurnLights(on);
				}
			}
			GameObject[] array = this.OnObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			array = this.OffObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			array = this.DestroyedObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			array = ((this.LampState == Turnable.EState.Destroyed) ? this.DestroyedObjects : (this.bool_0 ? this.OnObjects : this.OffObjects));
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
		}

		// Token: 0x0600E1EA RID: 57834 RVA: 0x0059C68C File Offset: 0x0059A88C
		public void method_13(float intensity)
		{
			if (Math.Abs(intensity - this.float_8) < Mathf.Epsilon)
			{
				return;
			}
			if (!this.bool_1)
			{
				this.bool_1 = (intensity < this.FlickLowTreshold);
			}
			else if (intensity > this.FlickHighTreshold)
			{
				this.bool_1 = false;
				if (this.TurnOnClips.Length != 0)
				{
					AudioClip clip = this.TurnOnClips[UnityEngine.Random.Range(0, this.TurnOnClips.Length)];
					this.method_10(clip, false);
				}
			}
			if (!this.bool_4)
			{
				return;
			}
			this.float_8 = intensity;
			for (int i = 0; i < this.Lights.Length; i++)
			{
				this.Lights[i].intensity = this.float_9[i] * intensity;
			}
			for (int j = 0; j < this.AreaAndTubeLights.Length; j++)
			{
				this.AreaAndTubeLights[j].m_Intensity = this.float_10[j] * intensity;
			}
			foreach (CullingLightObject cullingLightObject in this.list_0)
			{
				cullingLightObject.IntensityMultiplier = intensity;
			}
			foreach (CullingAdvancedLightObject cullingAdvancedLightObject in this.list_1)
			{
				cullingAdvancedLightObject.IntensityMultiplier = intensity;
			}
			foreach (VolumetricLight volumetricLight in this.list_2)
			{
				volumetricLight.CheckIntensity();
			}
			for (int k = 0; k < this.CustomLights.Length; k++)
			{
				this.CustomLights[k].Color = this.color_0[k] * intensity;
			}
			if (!Application.isPlaying)
			{
				return;
			}
			MaterialEmission[] materialsWithEmission = this._materialsWithEmission;
			for (int l = 0; l < materialsWithEmission.Length; l++)
			{
				materialsWithEmission[l].SetIntensity(intensity);
			}
			MaterialColor[] legacyMaterialsWithEmission = this._legacyMaterialsWithEmission;
			for (int l = 0; l < legacyMaterialsWithEmission.Length; l++)
			{
				legacyMaterialsWithEmission[l].SetIntensity(intensity);
			}
		}

		// Token: 0x0400AA6B RID: 43627
		private const float float_0 = 30f;

		// Token: 0x0400AA6C RID: 43628
		private const int int_0 = 20;

		// Token: 0x0400AA6D RID: 43629
		private static int int_1;

		// Token: 0x0400AA6E RID: 43630
		private int int_2;

		// Token: 0x0400AA6F RID: 43631
		private int int_3;

		// Token: 0x0400AA70 RID: 43632
		[GAttribute27]
		[SerializeField]
		private AnimationCurve _animationCurve;

		// Token: 0x0400AA71 RID: 43633
		[GAttribute27]
		[SerializeField]
		private bool _useCurve;

		// Token: 0x0400AA72 RID: 43634
		[Header("Lists")]
		public Light[] Lights = new Light[0];

		// Token: 0x0400AA73 RID: 43635
		public BaseLight[] AreaAndTubeLights = new BaseLight[0];

		// Token: 0x0400AA74 RID: 43636
		public AdvancedLight[] CustomLights = new AdvancedLight[0];

		// Token: 0x0400AA75 RID: 43637
		[SerializeField]
		private FlareLight[] MultiFlareLights = new FlareLight[0];

		// Token: 0x0400AA76 RID: 43638
		[FormerlySerializedAs("_materialEmissions")]
		[SerializeField]
		private MaterialEmission[] _materialsWithEmission = Array.Empty<MaterialEmission>();

		// Token: 0x0400AA77 RID: 43639
		[FormerlySerializedAs("Materials")]
		[SerializeField]
		private MaterialColor[] _legacyMaterialsWithEmission;

		// Token: 0x0400AA78 RID: 43640
		[SerializeField]
		private GameObject[] OnObjects;

		// Token: 0x0400AA79 RID: 43641
		[SerializeField]
		private GameObject[] OffObjects;

		// Token: 0x0400AA7A RID: 43642
		[SerializeField]
		private GameObject[] DestroyedObjects;

		// Token: 0x0400AA7B RID: 43643
		[Header("Working Interval (hours)")]
		public bool isTimeOfDayDependant;

		// Token: 0x0400AA7C RID: 43644
		public bool isCertainInterval;

		// Token: 0x0400AA7D RID: 43645
		[GAttribute6(0f, 12f, -1f)]
		public Vector2 MinMaxAmount1 = new Vector2(0f, 7f);

		// Token: 0x0400AA7E RID: 43646
		[GAttribute6(12f, 24f, -1f)]
		public Vector2 MinMaxAmount2 = new Vector2(22f, 24f);

		// Token: 0x0400AA7F RID: 43647
		[Header("Audio")]
		[SerializeField]
		private AudioSource AudioSource;

		// Token: 0x0400AA80 RID: 43648
		public int Rolloff = 60;

		// Token: 0x0400AA81 RID: 43649
		[SerializeField]
		private AudioClip TurnOffClip;

		// Token: 0x0400AA82 RID: 43650
		[SerializeField]
		private AudioClip TurnedOnClipStart;

		// Token: 0x0400AA83 RID: 43651
		[SerializeField]
		private AudioClip TurnedOnClipLoop;

		// Token: 0x0400AA84 RID: 43652
		[SerializeField]
		private AudioClip FlickeringClipLoop;

		// Token: 0x0400AA85 RID: 43653
		[SerializeField]
		private float PitchRandom;

		// Token: 0x0400AA86 RID: 43654
		[GAttribute27]
		[SerializeField]
		private Vector2 TurnedOnLengthMinMax;

		// Token: 0x0400AA87 RID: 43655
		[GAttribute27]
		[SerializeField]
		private Vector2 TurnedOffLengthMinMax;

		// Token: 0x0400AA88 RID: 43656
		[GAttribute27]
		[SerializeField]
		private float FadeInPower;

		// Token: 0x0400AA89 RID: 43657
		[GAttribute27]
		[SerializeField]
		private float FadeOutPower;

		// Token: 0x0400AA8A RID: 43658
		[GAttribute27]
		[SerializeField]
		private bool Blinking;

		// Token: 0x0400AA8B RID: 43659
		[GAttribute27]
		[SerializeField]
		private float BlinkingFreq;

		// Token: 0x0400AA8C RID: 43660
		[GAttribute27]
		[SerializeField]
		private float SingleBlinkLength;

		// Token: 0x0400AA8D RID: 43661
		[GAttribute27]
		[Range(0f, 1f)]
		[SerializeField]
		private float Randomness;

		// Token: 0x0400AA8E RID: 43662
		[GAttribute27]
		public float FlickeringFreq;

		// Token: 0x0400AA8F RID: 43663
		[GAttribute27]
		[SerializeField]
		private float TurningOnFlickering;

		// Token: 0x0400AA90 RID: 43664
		[GAttribute27]
		[SerializeField]
		private float TurningOffFlickering;

		// Token: 0x0400AA91 RID: 43665
		[GAttribute27]
		[SerializeField]
		private float TurnedOnFlickering;

		// Token: 0x0400AA92 RID: 43666
		[SerializeField]
		private AudioClip[] TurnOnClips;

		// Token: 0x0400AA93 RID: 43667
		[SerializeField]
		private float FlickHighTreshold = 0.8f;

		// Token: 0x0400AA94 RID: 43668
		[SerializeField]
		private float FlickLowTreshold = 0.35f;

		// Token: 0x0400AA95 RID: 43669
		[SerializeField]
		private Vector2 FlickVolume = new Vector2(0.3f, 0.7f);

		// Token: 0x0400AA96 RID: 43670
		[Header("Damage")]
		[SerializeField]
		private string SparksEffect = "Glass";

		// Token: 0x0400AA97 RID: 43671
		[GAttribute27]
		[SerializeField]
		private Vector2 SparksFreq = new Vector2(2f, 3f);

		// Token: 0x0400AA98 RID: 43672
		[SerializeField]
		private string DestroyEffect = "Lamp";

		// Token: 0x0400AA99 RID: 43673
		[GAttribute27]
		[SerializeField]
		private float IntactTime;

		// Token: 0x0400AA9A RID: 43674
		[Range(0f, 1f)]
		[SerializeField]
		private float JointBreakProbability;

		// Token: 0x0400AA9B RID: 43675
		[SerializeField]
		private Transform SparksEmmiterTransform;

		// Token: 0x0400AA9C RID: 43676
		[SerializeField]
		private Transform DestroyEffectPivot;

		// Token: 0x0400AA9D RID: 43677
		[SerializeField]
		private Vector3 EffectDirection;

		// Token: 0x0400AA9E RID: 43678
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400AA9F RID: 43679
		private int int_4;

		// Token: 0x0400AAA0 RID: 43680
		private bool bool_0;

		// Token: 0x0400AAA1 RID: 43681
		private bool bool_1 = true;

		// Token: 0x0400AAA2 RID: 43682
		private float float_1;

		// Token: 0x0400AAA3 RID: 43683
		private float float_2;

		// Token: 0x0400AAA4 RID: 43684
		private float float_3;

		// Token: 0x0400AAA5 RID: 43685
		private float float_4;

		// Token: 0x0400AAA6 RID: 43686
		private float float_5;

		// Token: 0x0400AAA7 RID: 43687
		private float float_6;

		// Token: 0x0400AAA8 RID: 43688
		private float float_7;

		// Token: 0x0400AAA9 RID: 43689
		private LampController.Class2678 class2678_0;

		// Token: 0x0400AAAA RID: 43690
		private float float_8 = -1f;

		// Token: 0x0400AAAB RID: 43691
		private float[] float_9;

		// Token: 0x0400AAAC RID: 43692
		private float[] float_10;

		// Token: 0x0400AAAD RID: 43693
		private Color[] color_0;

		// Token: 0x0400AAAE RID: 43694
		private Flicker[] flicker_0 = new Flicker[0];

		// Token: 0x0400AAAF RID: 43695
		private List<CullingLightObject> list_0 = new List<CullingLightObject>();

		// Token: 0x0400AAB0 RID: 43696
		private List<CullingAdvancedLightObject> list_1 = new List<CullingAdvancedLightObject>();

		// Token: 0x0400AAB1 RID: 43697
		private List<VolumetricLight> list_2 = new List<VolumetricLight>();

		// Token: 0x0400AAB2 RID: 43698
		private float float_11;

		// Token: 0x0400AAB3 RID: 43699
		private float float_12;

		// Token: 0x0400AAB4 RID: 43700
		private RigidbodySpawner rigidbodySpawner_0;

		// Token: 0x0400AAB5 RID: 43701
		private ConfigurableJointSpawner configurableJointSpawner_0;

		// Token: 0x0400AAB6 RID: 43702
		private Rigidbody rigidbody_0;

		// Token: 0x0400AAB7 RID: 43703
		private bool bool_2;

		// Token: 0x0400AAB8 RID: 43704
		private float float_13;

		// Token: 0x0400AAB9 RID: 43705
		private float float_14;

		// Token: 0x0400AABA RID: 43706
		private Turnable.EState estate_0;

		// Token: 0x0400AABB RID: 43707
		private bool bool_3 = true;

		// Token: 0x0400AABC RID: 43708
		private bool bool_4;

		// Token: 0x0400AABD RID: 43709
		private GInterface145 ginterface145_0;

		// Token: 0x0400AABE RID: 43710
		private const float float_15 = 0.1f;

		// Token: 0x02003351 RID: 13137
		public class Class2678
		{
			// Token: 0x060147C6 RID: 83910 RVA: 0x002567E0 File Offset: 0x002549E0
			public Class2678(int seed)
			{
				this.Int_0 = seed;
			}

			// Token: 0x060147C7 RID: 83911 RVA: 0x006EFF90 File Offset: 0x006EE190
			public bool IsBlink(float time, float bandWidth, float randomness)
			{
				time *= bandWidth;
				int num = (int)time;
				float num2 = time - (float)num;
				if (this.Int_1 != num)
				{
					this.Int_1 = num;
					this.Float_0 = (float)(GClass2608.RandomizeInt(num ^ this.Int_0) & 255) * 0.003921569f;
					this.Float_0 = 0.5f + (this.Float_0 - 0.5f) * randomness;
				}
				if (num2 <= this.Float_0)
				{
					return false;
				}
				this.Float_0 = float.MaxValue;
				return true;
			}

			// Token: 0x04011253 RID: 70227
			[NonSerialized]
			public int Int_0;

			// Token: 0x04011254 RID: 70228
			[NonSerialized]
			public int Int_1 = -1;

			// Token: 0x04011255 RID: 70229
			[NonSerialized]
			public float Float_0;
		}

		// Token: 0x02003352 RID: 13138
		[CompilerGenerated]
		[Serializable]
		public class Class2679
		{
			// Token: 0x060147CA RID: 83914 RVA: 0x0025680A File Offset: 0x00254A0A
			public bool method_0(MaterialEmission mat)
			{
				return mat != null;
			}

			// Token: 0x04011256 RID: 70230
			public static readonly LampController.Class2679 class2679_0 = new LampController.Class2679();

			// Token: 0x04011257 RID: 70231
			public static Func<MaterialEmission, bool> func_0;
		}
	}
}
