using System;
using System.Collections.Generic;
using EFT.Interactive;
using JetBrains.Annotations;
using MultiFlare;
using UnityEngine;

// Token: 0x02000598 RID: 1432
public class ControlledLampGroup : ISyncAble
{
	// Token: 0x170007F6 RID: 2038
	// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x00195ABA File Offset: 0x00193CBA
	public ulong ID
	{
		get
		{
			return base.GetSceneId();
		}
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x0032DD9C File Offset: 0x0032BF9C
	public void Start()
	{
		this.method_2();
		if (this.bool_1)
		{
			return;
		}
		foreach (LampController lampController in this._lampControllers)
		{
			lampController.LampState = Turnable.EState.On;
			lampController.TurnLights(true, true);
			lampController.OnLampDestroy += this.method_1;
		}
		this.method_8(this._initialLightState);
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x00195AC2 File Offset: 0x00193CC2
	public void method_1()
	{
		this.method_8(this.bool_0);
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x0032DDFC File Offset: 0x0032BFFC
	public void method_2()
	{
		this.dictionary_0.Clear();
		this.dictionary_1.Clear();
		foreach (MeshRenderer meshRenderer in this._meshRenderers)
		{
			int instanceID = meshRenderer.GetInstanceID();
			if (!this.dictionary_0.ContainsKey(instanceID))
			{
				LampController componentInParent = meshRenderer.transform.GetComponentInParent<LampController>();
				List<ControlledLampGroup.Struct72> list = new List<ControlledLampGroup.Struct72>();
				foreach (Material sharedMaterial in meshRenderer.sharedMaterials)
				{
					this.method_3(list, sharedMaterial, componentInParent);
				}
				this.dictionary_0.Add(instanceID, list);
			}
		}
		foreach (Light light in this._lights)
		{
			this.dictionary_1[light.GetInstanceID()] = light.intensity;
		}
		foreach (BaseLight baseLight in this._baseLights)
		{
			this.dictionary_1[baseLight.GetInstanceID()] = baseLight.m_Intensity;
		}
		if (this._cullingAdvancedLightObjects == null)
		{
			this._cullingAdvancedLightObjects = Array.Empty<CullingAdvancedLightObject>();
		}
		if (this._cullingLightObjects == null)
		{
			this._cullingLightObjects = Array.Empty<CullingLightObject>();
		}
		if (this._lights == null)
		{
			this._lights = Array.Empty<Light>();
		}
		if (this._baseLights == null)
		{
			this._baseLights = Array.Empty<BaseLight>();
		}
		if (this._volumetricLights == null)
		{
			this._volumetricLights = Array.Empty<VolumetricLight>();
		}
		if (this._meshRenderers == null)
		{
			this._meshRenderers = Array.Empty<MeshRenderer>();
		}
		if (this._lampControllers == null)
		{
			this._lampControllers = Array.Empty<LampController>();
		}
		if (this._multiFlareLights == null)
		{
			this._multiFlareLights = Array.Empty<FlareLight>();
		}
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x0032DFA4 File Offset: 0x0032C1A4
	public void method_3(List<ControlledLampGroup.Struct72> materialEmissionInfos, Material sharedMaterial, LampController lampController)
	{
		bool flag = sharedMaterial.HasProperty(ControlledLampGroup.int_1);
		if (!sharedMaterial.HasProperty(ControlledLampGroup.int_2) && !flag)
		{
			return;
		}
		if (flag)
		{
			this.method_4(materialEmissionInfos, sharedMaterial, lampController);
			return;
		}
		this.method_5(materialEmissionInfos, sharedMaterial, lampController);
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x0032DFE4 File Offset: 0x0032C1E4
	public void method_4(List<ControlledLampGroup.Struct72> materialEmissionInfos, Material sharedMaterial, LampController lampController)
	{
		materialEmissionInfos.Add(new ControlledLampGroup.Struct72
		{
			InitialEmission = sharedMaterial.GetFloat(ControlledLampGroup.int_1),
			MaterialPropertyBlock = new MaterialPropertyBlock(),
			EmissionType = ControlledLampGroup.EMaterialEmissionType.EmissionVisibility,
			ParentLampController = lampController
		});
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x0032E030 File Offset: 0x0032C230
	public void method_5(List<ControlledLampGroup.Struct72> materialEmissionInfos, Material sharedMaterial, LampController lampController)
	{
		materialEmissionInfos.Add(new ControlledLampGroup.Struct72
		{
			InitialEmissionColor = sharedMaterial.GetColor(ControlledLampGroup.int_2),
			MaterialPropertyBlock = new MaterialPropertyBlock(),
			EmissionType = ControlledLampGroup.EMaterialEmissionType.EmissionColor,
			ParentLampController = lampController
		});
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x00195AD0 File Offset: 0x00193CD0
	public void ToggleState()
	{
		this.method_8(!this.bool_0);
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x00195AE1 File Offset: 0x00193CE1
	public void SetLightStateExternal(bool state)
	{
		this.method_8(state);
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x00195AEA File Offset: 0x00193CEA
	public void method_6(bool nextState)
	{
		this.method_7(nextState ? this._turnOnSFX : this._turnOffSFX);
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x0032E07C File Offset: 0x0032C27C
	public void method_7(AudioClip clip)
	{
		if (clip == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		if (this._sfxRootPosition != null)
		{
			position = this._sfxRootPosition.position;
		}
		float distance = CameraClass.Instance.Distance(position);
		BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position, clip, distance, BetterAudio.AudioSourceGroupType.PropagatedExclusive, this._soundRolloff, 1f, this._occlusionTest, null, true);
		if (betterSource == null)
		{
			return;
		}
		betterSource.SetBaseVolume(1f);
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x0032E100 File Offset: 0x0032C300
	public void method_8(bool state)
	{
		if (this.bool_0 != state)
		{
			this.method_6(state);
		}
		this.bool_0 = state;
		float num = state ? 1f : 0f;
		foreach (CullingAdvancedLightObject cullingAdvancedLightObject in this._cullingAdvancedLightObjects)
		{
			if (!(cullingAdvancedLightObject == null))
			{
				cullingAdvancedLightObject.IntensityMultiplier = num;
			}
		}
		foreach (FlareLight flareLight in this._multiFlareLights)
		{
			if (!(flareLight == null))
			{
				flareLight.SetAlpha(num);
			}
		}
		foreach (CullingLightObject cullingLightObject in this._cullingLightObjects)
		{
			if (!(cullingLightObject == null))
			{
				cullingLightObject.IntensityMultiplier = num;
			}
		}
		foreach (Light light in this._lights)
		{
			if (!(light == null))
			{
				float intensity = 0f;
				if (state)
				{
					this.dictionary_1.TryGetValue(light.GetInstanceID(), out intensity);
				}
				light.enabled = state;
				light.intensity = intensity;
			}
		}
		foreach (BaseLight baseLight in this._baseLights)
		{
			if (!(baseLight == null))
			{
				float intensity2 = 0f;
				if (state)
				{
					this.dictionary_1.TryGetValue(baseLight.GetInstanceID(), out intensity2);
				}
				baseLight.m_Intensity = intensity2;
			}
		}
		foreach (VolumetricLight volumetricLight in this._volumetricLights)
		{
			if (!(volumetricLight == null))
			{
				volumetricLight.enabled = state;
			}
		}
		foreach (MeshRenderer meshRenderer in this._meshRenderers)
		{
			int num2 = 0;
			List<ControlledLampGroup.Struct72> list;
			if (this.dictionary_0.TryGetValue(meshRenderer.GetInstanceID(), out list))
			{
				for (int j = 0; j < meshRenderer.sharedMaterials.Length; j++)
				{
					Material sharedMaterial = meshRenderer.sharedMaterials[j];
					if (list.Count <= num2)
					{
						break;
					}
					ControlledLampGroup.Struct72 @struct = list[num2];
					bool state2 = state;
					if (@struct.ParentLampController != null && @struct.ParentLampController.LampState == Turnable.EState.Destroyed)
					{
						state2 = false;
					}
					if (@struct.EmissionType == ControlledLampGroup.EMaterialEmissionType.EmissionVisibility)
					{
						this.method_9(meshRenderer, sharedMaterial, j, @struct, state2, ref num2);
					}
					else if (@struct.EmissionType == ControlledLampGroup.EMaterialEmissionType.EmissionColor)
					{
						this.method_10(meshRenderer, sharedMaterial, j, @struct, state2, ref num2);
					}
				}
			}
		}
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x0032E36C File Offset: 0x0032C56C
	public void method_9(MeshRenderer meshRenderer, Material sharedMaterial, int index, ControlledLampGroup.Struct72 materialInfo, bool state, ref int infoIndex)
	{
		if (!sharedMaterial.HasProperty(ControlledLampGroup.int_1))
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = materialInfo.MaterialPropertyBlock;
		float value = state ? materialInfo.InitialEmission : 0f;
		materialPropertyBlock.SetFloat(ControlledLampGroup.int_1, value);
		meshRenderer.SetPropertyBlock(materialPropertyBlock, index);
		infoIndex++;
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x0032E3C0 File Offset: 0x0032C5C0
	public void method_10(MeshRenderer meshRenderer, Material sharedMaterial, int index, ControlledLampGroup.Struct72 materialInfo, bool state, ref int infoIndex)
	{
		if (!sharedMaterial.HasProperty(ControlledLampGroup.int_2))
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = materialInfo.MaterialPropertyBlock;
		Color value = state ? materialInfo.InitialEmissionColor : this.color_0;
		materialPropertyBlock.SetColor(ControlledLampGroup.int_2, value);
		meshRenderer.SetPropertyBlock(materialPropertyBlock, index);
		infoIndex++;
	}

	// Token: 0x06002EB5 RID: 11957 RVA: 0x00195B03 File Offset: 0x00193D03
	public override void Serialize(GInterface131 writerStream)
	{
		writerStream.Write(this.bool_0);
	}

	// Token: 0x06002EB6 RID: 11958 RVA: 0x00195B11 File Offset: 0x00193D11
	public override void Deserialize(IDataReader readerStream)
	{
		this.bool_0 = readerStream.ReadBool();
		this.bool_1 = true;
		this.method_8(this.bool_0);
	}

	// Token: 0x040024DA RID: 9434
	[SerializeField]
	private LampController[] _lampControllers;

	// Token: 0x040024DB RID: 9435
	[SerializeField]
	private CullingAdvancedLightObject[] _cullingAdvancedLightObjects;

	// Token: 0x040024DC RID: 9436
	[SerializeField]
	private CullingLightObject[] _cullingLightObjects;

	// Token: 0x040024DD RID: 9437
	[SerializeField]
	private Light[] _lights;

	// Token: 0x040024DE RID: 9438
	[SerializeField]
	private MeshRenderer[] _meshRenderers;

	// Token: 0x040024DF RID: 9439
	[SerializeField]
	private VolumetricLight[] _volumetricLights;

	// Token: 0x040024E0 RID: 9440
	[SerializeField]
	private BaseLight[] _baseLights;

	// Token: 0x040024E1 RID: 9441
	[Tooltip("Drag root light object here")]
	[SerializeField]
	private GameObject _fillLightFrom;

	// Token: 0x040024E2 RID: 9442
	[SerializeField]
	private AudioClip _turnOnSFX;

	// Token: 0x040024E3 RID: 9443
	[SerializeField]
	private AudioClip _turnOffSFX;

	// Token: 0x040024E4 RID: 9444
	[SerializeField]
	private Transform _sfxRootPosition;

	// Token: 0x040024E5 RID: 9445
	[SerializeField]
	private int _soundRolloff = 20;

	// Token: 0x040024E6 RID: 9446
	[SerializeField]
	private EOcclusionTest _occlusionTest;

	// Token: 0x040024E7 RID: 9447
	[SerializeField]
	private FlareLight[] _multiFlareLights;

	// Token: 0x040024E8 RID: 9448
	[SerializeField]
	private bool _initialLightState;

	// Token: 0x040024E9 RID: 9449
	private bool bool_0;

	// Token: 0x040024EA RID: 9450
	private bool bool_1;

	// Token: 0x040024EB RID: 9451
	private static readonly int int_1 = Shader.PropertyToID("_EmissionVisibility");

	// Token: 0x040024EC RID: 9452
	private static readonly int int_2 = Shader.PropertyToID("_EmissionColor");

	// Token: 0x040024ED RID: 9453
	private readonly Dictionary<int, List<ControlledLampGroup.Struct72>> dictionary_0 = new Dictionary<int, List<ControlledLampGroup.Struct72>>();

	// Token: 0x040024EE RID: 9454
	private readonly Dictionary<int, float> dictionary_1 = new Dictionary<int, float>();

	// Token: 0x040024EF RID: 9455
	private Color color_0 = new Color(0f, 0f, 0f, 0f);

	// Token: 0x02002373 RID: 9075
	public enum EMaterialEmissionType
	{
		// Token: 0x0400D469 RID: 54377
		EmissionVisibility,
		// Token: 0x0400D46A RID: 54378
		EmissionColor
	}

	// Token: 0x02002374 RID: 9076
	public struct Struct72
	{
		// Token: 0x0400D46B RID: 54379
		public ControlledLampGroup.EMaterialEmissionType EmissionType;

		// Token: 0x0400D46C RID: 54380
		public Color InitialEmissionColor;

		// Token: 0x0400D46D RID: 54381
		public float InitialEmission;

		// Token: 0x0400D46E RID: 54382
		public MaterialPropertyBlock MaterialPropertyBlock;

		// Token: 0x0400D46F RID: 54383
		[CanBeNull]
		public LampController ParentLampController;
	}
}
