using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.Airdrop;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015C7 RID: 5575
public class AirdropLogicClass : ISynchronizableObject
{
	// Token: 0x0600B03E RID: 45118 RVA: 0x001ED44E File Offset: 0x001EB64E
	public AirdropLogicClass(bool offlineServerLogic)
	{
		if (offlineServerLogic)
		{
			this.OfflineServerLogic = new OfflineAirdropServerLogicClass();
		}
		this.offlineMode = offlineServerLogic;
	}

	// Token: 0x17001AFC RID: 6908
	// (get) Token: 0x0600B03F RID: 45119 RVA: 0x001ED476 File Offset: 0x001EB676
	public Transform Transform_0
	{
		get
		{
			return this.AirdropSynchronizableObject_0.transform;
		}
	}

	// Token: 0x17001AFD RID: 6909
	// (get) Token: 0x0600B040 RID: 45120 RVA: 0x001ED483 File Offset: 0x001EB683
	public EFTHardSettings EFTHardSettings_0
	{
		get
		{
			return EFTHardSettings.Instance;
		}
	}

	// Token: 0x17001AFE RID: 6910
	// (get) Token: 0x0600B041 RID: 45121 RVA: 0x00513A94 File Offset: 0x00511C94
	// (set) Token: 0x0600B042 RID: 45122 RVA: 0x001ED48A File Offset: 0x001EB68A
	public BetterSource BetterSource_0
	{
		get
		{
			if (this.BetterSource_0_1 == null)
			{
				BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
				this.BetterSource_0_1 = instance.GetSource(BetterAudio.AudioSourceGroupType.Nonspatial, true, true);
				this.BetterSource_0_1.SetMixerGroup(instance.CommonAmbientOutEffectsMixer);
				this.BetterSource_0_1.StartTrackingPosition(this.Transform_0, Vector3.up);
			}
			return this.BetterSource_0_1;
		}
		set
		{
			this.BetterSource_0_1 = value;
		}
	}

	// Token: 0x0600B043 RID: 45123 RVA: 0x00513AF4 File Offset: 0x00511CF4
	public void Init(int objectID, Vector3 position, Vector3 rotation)
	{
		this.AirdropSynchronizableObject_0.gameObject.SetActive(true);
		this.AirdropSynchronizableObject_0.ObjectId = objectID;
		this.Transform_0.position = position;
		this.Transform_0.rotation = Quaternion.Euler(rotation);
		this.AirdropSynchronizableObject_0.IsInited = true;
		this.Bool_0 = false;
		this.Material_0.SetFloat(AirdropLogicClass.Int_0, 1f);
		this.GameObject_0.SetActive(false);
		this.EairdropFallingStage_0 = EAirdropFallingStage.None;
		this.EairdropFallingStage_1 = EAirdropFallingStage.None;
		this.method_12(this.AirdropSynchronizableObject_0.AirdropType);
		if (this.offlineMode)
		{
			this.OfflineServerLogic.Init(objectID, position, rotation);
		}
	}

	// Token: 0x0600B044 RID: 45124 RVA: 0x00513BA4 File Offset: 0x00511DA4
	public void InitStaticObject()
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.InitStaticObject();
		}
		this.AirdropSynchronizableObject_0.gameObject.SetActive(true);
		this.Vector3_0 = this.Transform_0.position;
		this.Quaternion_0 = this.Transform_0.rotation;
		this.AirdropSynchronizableObject_0.IsInited = true;
		this.AirdropSynchronizableObject_0.IsStatic = true;
		this.GameObject_0.SetActive(false);
		this.GameObject_1.SetActive(true);
		this.GameObject_1.GetComponentInChildren<ParticleSystem>().Stop();
		this.EairdropFallingStage_1 = EAirdropFallingStage.Landed;
		this.EairdropFallingStage_0 = EAirdropFallingStage.Landed;
		this.method_12(this.AirdropSynchronizableObject_0.AirdropType);
	}

	// Token: 0x0600B045 RID: 45125 RVA: 0x00513C58 File Offset: 0x00511E58
	public void SetSyncObject(SynchronizableObject syncObject)
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.SetSyncObject(syncObject);
		}
		this.AirdropSynchronizableObject_0 = (syncObject as AirdropSynchronizableObject);
		this.SynchronizableObjectType_0 = syncObject.Type;
		this.GameObject_0 = this.AirdropSynchronizableObject_0.Parachute;
		Renderer componentInChildren = this.GameObject_0.GetComponentInChildren<Renderer>();
		this.Material_0 = componentInChildren.material;
		Renderer[] componentsInChildren = this.GameObject_0.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sharedMaterial = this.Material_0;
		}
		this.Dictionary_0 = new Dictionary<BaseBallistic.ESurfaceSound, AirdropSurfaceSet>();
		foreach (AirdropSurfaceSet airdropSurfaceSet in Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/prefabs/airdrop/airdropsounds.bundle", null).Sets)
		{
			if (!this.Dictionary_0.ContainsKey(airdropSurfaceSet.Surface))
			{
				this.Dictionary_0.Add(airdropSurfaceSet.Surface, airdropSurfaceSet);
			}
			else
			{
				Debug.LogError(airdropSurfaceSet.Surface.ToString() + " surface sounds are duplicated");
			}
		}
		this.GameObject_1 = this.AirdropSynchronizableObject_0.AirdropFlare;
		this.GameObject_2 = this.AirdropSynchronizableObject_0.AirdropDust;
		this.List_0 = this.AirdropSynchronizableObject_0.GetComponentsInChildren<Collider>().ToList<Collider>();
		componentsInChildren = this.AirdropSynchronizableObject_0.GetComponentsInChildren<MeshRenderer>();
		this.Renderer_0 = componentsInChildren;
		this.SkinnedMeshRenderer_0 = this.AirdropSynchronizableObject_0.GetComponentsInChildren<SkinnedMeshRenderer>();
	}

	// Token: 0x0600B046 RID: 45126 RVA: 0x00513DC0 File Offset: 0x00511FC0
	public void ManualUpdate(float deltaTime)
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.ManualUpdate(deltaTime);
			this.OfflineServerLogic.UpdateOfflineClientLogic(this);
		}
		this.Transform_0.position = Vector3.Lerp(this.Transform_0.position, this.Vector3_0, deltaTime * EFTHardSettings.Instance.DeltaTimeModificator);
		this.Transform_0.rotation = Quaternion.Lerp(this.Transform_0.rotation, this.Quaternion_0, deltaTime * EFTHardSettings.Instance.DeltaTimeModificator);
		switch (this.EairdropFallingStage_0)
		{
		case EAirdropFallingStage.ParachuteStartOpen:
			this.method_4();
			if (!this.GameObject_0.activeSelf)
			{
				this.GameObject_0.SetActive(true);
				this.GameObject_0.GetComponent<Animator>().SetBool("collision", false);
			}
			if (this.Coroutine_0 == null)
			{
				this.Coroutine_0 = this.AirdropSynchronizableObject_0.StartCoroutine(this.method_10());
			}
			break;
		case EAirdropFallingStage.ParachuteEndOpen:
			this.method_4();
			break;
		case EAirdropFallingStage.Contact:
			this.method_3();
			break;
		case EAirdropFallingStage.Landed:
			if (this.EairdropFallingStage_1 != this.EairdropFallingStage_0 && !this.GameObject_2.activeSelf)
			{
				this.GameObject_2.SetActive(true);
				this.GameObject_2.GetComponent<ParticleSystem>().Play();
				this.method_15();
				this.method_0();
				this.method_3();
			}
			break;
		}
		if (this.Bool_1 && !this.GameObject_1.activeSelf)
		{
			this.GameObject_1.SetActive(true);
			this.GameObject_1.GetComponentInChildren<ParticleSystem>().Play();
		}
		else if (!this.Bool_1)
		{
			this.GameObject_1.GetComponentInChildren<ParticleSystem>().Stop();
		}
		if (this.BetterSource_0_1 != null && this.BetterSource_0.PlayBackState != BetterSource.EPlayBackState.Playing)
		{
			if (this.Bool_1)
			{
				this.method_1();
				return;
			}
			this.method_6();
		}
	}

	// Token: 0x0600B047 RID: 45127 RVA: 0x00513F98 File Offset: 0x00512198
	public void method_0()
	{
		this.BetterSource_0.Stop(0f);
		AudioClip clip = this.AirdropSurfaceSet_0.LandingSoundBank.PickSingleClip(this.AirdropSurfaceSet_0.LandingSoundBank.GetRandomClipIndex(2));
		TaggedClip clip2 = new TaggedClip
		{
			Clip = clip,
			Falloff = (int)this.AirdropSurfaceSet_0.LandingSoundBank.Rolloff,
			Volume = this.AirdropSurfaceSet_0.LandingSoundBank.BaseVolume
		};
		this.method_5(clip2, false, true);
	}

	// Token: 0x0600B048 RID: 45128 RVA: 0x0051401C File Offset: 0x0051221C
	public void method_1()
	{
		if (this.AirdropSynchronizableObject_0.FlareSound == null)
		{
			return;
		}
		this.BetterSource_0.Stop(0f);
		this.BetterSource_0.StopTrackingPosition();
		this.BetterSource_0.Position = this.GameObject_1.transform.position;
		this.method_5(this.AirdropSynchronizableObject_0.FlareSound, true, false);
	}

	// Token: 0x0600B049 RID: 45129 RVA: 0x001ED493 File Offset: 0x001EB693
	public IEnumerator method_2()
	{
		AirdropLogicClass.Class2135 @class = new AirdropLogicClass.Class2135(0);
		@class.AirdropLogicClass = this;
		return @class;
	}

	// Token: 0x0600B04A RID: 45130 RVA: 0x001ED4A2 File Offset: 0x001EB6A2
	public void method_3()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.GameObject_0.GetComponent<Animator>().SetBool("collision", true);
		this.AirdropSynchronizableObject_0.StartCoroutine(this.method_9());
		this.Bool_0 = true;
	}

	// Token: 0x0600B04B RID: 45131 RVA: 0x001ED4DC File Offset: 0x001EB6DC
	public void method_4()
	{
		if (this.BetterSource_0.PlayBackState != BetterSource.EPlayBackState.Playing)
		{
			this.method_5(this.AirdropSynchronizableObject_0.SqueakClip, true, false);
		}
	}

	// Token: 0x0600B04C RID: 45132 RVA: 0x00514080 File Offset: 0x00512280
	public void method_5(TaggedClip clip, bool looped = false, bool oneShot = false)
	{
		if (this.BetterSource_0.PlayBackState == BetterSource.EPlayBackState.Playing)
		{
			return;
		}
		if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			EOcclusionTest occlusionTest = looped ? EOcclusionTest.ContinuousPropagated : EOcclusionTest.OneShotPropagation;
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.AirdropSynchronizableObject_0.gameObject, this.BetterSource_0, occlusionTest, 30000f, default(Vector3), false);
		}
		this.BetterSource_0.SetSpatialBlend(1f);
		this.BetterSource_0.SetRolloff((float)clip.Falloff);
		this.BetterSource_0.Loop = looped;
		this.BetterSource_0.Play(clip.Clip, null, 1f, clip.Volume, false, oneShot && !looped);
	}

	// Token: 0x0600B04D RID: 45133 RVA: 0x0051412C File Offset: 0x0051232C
	public void method_6()
	{
		if (this.BetterSource_0_1 == null)
		{
			return;
		}
		this.BetterSource_0_1.Stop(0f);
		this.BetterSource_0_1.Loop = false;
		this.BetterSource_0_1.StopTrackingPosition();
		this.BetterSource_0_1.Release();
		this.BetterSource_0_1 = null;
	}

	// Token: 0x0600B04E RID: 45134 RVA: 0x00514184 File Offset: 0x00512384
	public bool method_7(Vector3 point, float distance, out RaycastHit raycastHit, LayerMask mask)
	{
		RaycastHit[] array = Physics.RaycastAll(point + Vector3.up * 0.5f, Vector3.down, distance, mask);
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (Vector3.Distance(point, array[i].point) > Vector3.Distance(point, array[i + 1].point))
				{
					flag = true;
					ref RaycastHit ptr = ref array[i];
					RaycastHit[] array2 = array;
					int num = i + 1;
					RaycastHit raycastHit2 = array[i + 1];
					RaycastHit raycastHit3 = array[i];
					ptr = raycastHit2;
					array2[num] = raycastHit3;
				}
			}
		}
		foreach (RaycastHit raycastHit4 in array)
		{
			if (!this.List_0.Contains(raycastHit4.collider))
			{
				raycastHit = raycastHit4;
				return true;
			}
		}
		raycastHit = default(RaycastHit);
		return false;
	}

	// Token: 0x0600B04F RID: 45135 RVA: 0x00514278 File Offset: 0x00512478
	public bool method_8(Vector3 point, float distance)
	{
		RaycastHit[] array = Physics.RaycastAll(point, Vector3.down, distance, LayerMaskClass.TerrainLowPoly);
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (Vector3.Distance(point, array[i].point) > Vector3.Distance(point, array[i + 1].point))
				{
					flag = true;
					ref RaycastHit ptr = ref array[i];
					RaycastHit[] array2 = array;
					int num = i + 1;
					RaycastHit raycastHit = array[i + 1];
					RaycastHit raycastHit2 = array[i];
					ptr = raycastHit;
					array2[num] = raycastHit2;
				}
			}
		}
		foreach (RaycastHit raycastHit3 in array)
		{
			if (!this.List_0.Contains(raycastHit3.collider))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600B050 RID: 45136 RVA: 0x001ED4FE File Offset: 0x001EB6FE
	public IEnumerator method_9()
	{
		AirdropLogicClass.Class2134 @class = new AirdropLogicClass.Class2134(0);
		@class.AirdropLogicClass = this;
		return @class;
	}

	// Token: 0x0600B051 RID: 45137 RVA: 0x001ED50D File Offset: 0x001EB70D
	public IEnumerator method_10()
	{
		AirdropLogicClass.Class2133 @class = new AirdropLogicClass.Class2133(0);
		@class.AirdropLogicClass = this;
		return @class;
	}

	// Token: 0x0600B052 RID: 45138 RVA: 0x001ED51C File Offset: 0x001EB71C
	public void method_11()
	{
		if (this.Coroutine_0 != null)
		{
			this.AirdropSynchronizableObject_0.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
		}
	}

	// Token: 0x0600B053 RID: 45139 RVA: 0x0051434C File Offset: 0x0051254C
	public void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet)
	{
		if (this.AirdropSynchronizableObject_0.ObjectId != packet.ObjectId)
		{
			Debug.LogError(string.Format("Error! Try to update object with id {0} by packet with object Id {1}", this.AirdropSynchronizableObject_0.ObjectId, packet.ObjectId));
			return;
		}
		this.Vector3_0 = packet.Position;
		this.Quaternion_0 = Quaternion.Euler(packet.Rotation);
		this.EairdropFallingStage_0 = packet.PacketData.AirdropDataPacket.FallingStage;
		this.Bool_1 = packet.PacketData.AirdropDataPacket.SignalFire;
		if (this.AirdropSynchronizableObject_0.AirdropType != packet.PacketData.AirdropDataPacket.AirdropType)
		{
			this.method_12(packet.PacketData.AirdropDataPacket.AirdropType);
		}
		if (this.EairdropFallingStage_1 == EAirdropFallingStage.None)
		{
			this.EairdropFallingStage_1 = packet.PacketData.AirdropDataPacket.FallingStage;
			if (this.EairdropFallingStage_1 == EAirdropFallingStage.Landed)
			{
				this.method_14();
			}
		}
	}

	// Token: 0x0600B054 RID: 45140 RVA: 0x00514444 File Offset: 0x00512644
	public void method_12(EAirdropType airdropContainerType)
	{
		this.AirdropSynchronizableObject_0.AirdropType = airdropContainerType;
		switch (airdropContainerType)
		{
		case EAirdropType.Common:
			this.method_13(this.AirdropSynchronizableObject_0, null);
			return;
		case EAirdropType.Supply:
			this.method_13(this.AirdropSynchronizableObject_0, this.AirdropSynchronizableObject_0.SupplyDecal);
			return;
		case EAirdropType.Medical:
			this.method_13(this.AirdropSynchronizableObject_0, this.AirdropSynchronizableObject_0.MedicineDecal);
			return;
		case EAirdropType.Weapon:
			this.method_13(this.AirdropSynchronizableObject_0, this.AirdropSynchronizableObject_0.GunDecal);
			return;
		default:
			Debug.LogError(string.Format("Unknown type of loot container. Type {0}", airdropContainerType));
			return;
		}
	}

	// Token: 0x0600B055 RID: 45141 RVA: 0x005144E0 File Offset: 0x005126E0
	public void method_13(AirdropSynchronizableObject container, Material material)
	{
		foreach (MeshRenderer meshRenderer in container.DecalRenderers)
		{
			meshRenderer.gameObject.SetActive(material != null);
			meshRenderer.material = material;
		}
	}

	// Token: 0x0600B056 RID: 45142 RVA: 0x001ED53E File Offset: 0x001EB73E
	public void method_14()
	{
		this.GameObject_1.SetActive(true);
		if (this.Bool_1)
		{
			this.GameObject_1.GetComponentInChildren<ParticleSystem>().Play();
		}
	}

	// Token: 0x0600B057 RID: 45143 RVA: 0x00514520 File Offset: 0x00512720
	public void TakeFromPool()
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.TakeFromPool();
		}
		this.AirdropSynchronizableObject_0.IsActive = true;
		this.GameObject_2.SetActive(false);
		this.GameObject_1.SetActive(false);
		Renderer[] renderer_ = this.Renderer_0;
		for (int i = 0; i < renderer_.Length; i++)
		{
			renderer_[i].enabled = true;
		}
		SkinnedMeshRenderer[] skinnedMeshRenderer_ = this.SkinnedMeshRenderer_0;
		for (int i = 0; i < skinnedMeshRenderer_.Length; i++)
		{
			skinnedMeshRenderer_[i].enabled = true;
		}
		this.AirdropSynchronizableObject_0.ApplyAirdropViewType(Singleton<BackendConfigSettingsClass>.Instance.Airdrop.AirdropViewType);
	}

	// Token: 0x0600B058 RID: 45144 RVA: 0x005145BC File Offset: 0x005127BC
	public void ReturnToPool()
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.ReturnToPool();
		}
		this.method_6();
		this.AirdropSynchronizableObject_0.IsActive = false;
		this.AirdropSynchronizableObject_0.IsInited = false;
		this.AirdropSynchronizableObject_0.IsStatic = false;
		this.GameObject_2.SetActive(false);
		this.GameObject_1.GetComponentInChildren<ParticleSystem>().Stop();
		this.GameObject_1.SetActive(false);
		this.GameObject_0.GetComponent<Animator>().SetBool("collision", false);
		Renderer[] renderer_ = this.Renderer_0;
		for (int i = 0; i < renderer_.Length; i++)
		{
			renderer_[i].enabled = false;
		}
		SkinnedMeshRenderer[] skinnedMeshRenderer_ = this.SkinnedMeshRenderer_0;
		for (int i = 0; i < skinnedMeshRenderer_.Length; i++)
		{
			skinnedMeshRenderer_[i].enabled = false;
		}
		this.AirdropSynchronizableObject_0.gameObject.SetActive(false);
	}

	// Token: 0x0600B059 RID: 45145 RVA: 0x001ED564 File Offset: 0x001EB764
	public void CollisionEnter(Collider collider)
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.CollisionEnter(collider);
		}
	}

	// Token: 0x0600B05A RID: 45146 RVA: 0x00514694 File Offset: 0x00512894
	public void method_15()
	{
		new Ray(this.Transform_0.position + Vector3.up * 0.5f, Vector3.down);
		float num = 2f;
		RaycastHit raycastHit_;
		if (!this.method_7(this.Transform_0.position + Vector3.up * 0.5f, num, out raycastHit_, LayerMaskClass.AudioControllerStepLayerMask))
		{
			Debug.LogError(string.Format("Raycast to ground returns no hit. Raycast from position {0} on distance {1}. Choose Concrete sound landing set", this.Transform_0.position + Vector3.up * 0.5f, num));
			this.AirdropSurfaceSet_0 = this.Dictionary_0[BaseBallistic.ESurfaceSound.Concrete];
			this.EsurfaceSound_0 = BaseBallistic.ESurfaceSound.Concrete;
			return;
		}
		this.Bool_2 = true;
		this.RaycastHit_0 = raycastHit_;
		BaseBallistic component = raycastHit_.collider.GetComponent<BaseBallistic>();
		if (component != null)
		{
			BaseBallistic.ESurfaceSound surfaceSound = component.GetSurfaceSound(raycastHit_.point);
			if (this.Dictionary_0.ContainsKey(surfaceSound))
			{
				this.AirdropSurfaceSet_0 = this.Dictionary_0[surfaceSound];
				this.EsurfaceSound_0 = surfaceSound;
				return;
			}
		}
		this.AirdropSurfaceSet_0 = this.Dictionary_0[BaseBallistic.ESurfaceSound.Concrete];
		this.EsurfaceSound_0 = BaseBallistic.ESurfaceSound.Concrete;
	}

	// Token: 0x04008ECB RID: 36555
	public OfflineAirdropServerLogicClass OfflineServerLogic;

	// Token: 0x04008ECC RID: 36556
	public bool offlineMode;

	// Token: 0x04008ECD RID: 36557
	[NonSerialized]
	public const string String_0 = "collision";

	// Token: 0x04008ECE RID: 36558
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_Crossfade");

	// Token: 0x04008ECF RID: 36559
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04008ED0 RID: 36560
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x04008ED1 RID: 36561
	[NonSerialized]
	public SynchronizableObjectType SynchronizableObjectType_0;

	// Token: 0x04008ED2 RID: 36562
	[NonSerialized]
	public EAirdropFallingStage EairdropFallingStage_0;

	// Token: 0x04008ED3 RID: 36563
	[NonSerialized]
	public EAirdropFallingStage EairdropFallingStage_1;

	// Token: 0x04008ED4 RID: 36564
	[NonSerialized]
	public AirdropSynchronizableObject AirdropSynchronizableObject_0;

	// Token: 0x04008ED5 RID: 36565
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008ED6 RID: 36566
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04008ED7 RID: 36567
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04008ED8 RID: 36568
	[NonSerialized]
	public GameObject GameObject_1;

	// Token: 0x04008ED9 RID: 36569
	[NonSerialized]
	public GameObject GameObject_2;

	// Token: 0x04008EDA RID: 36570
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008EDB RID: 36571
	[NonSerialized]
	public List<Collider> List_0 = new List<Collider>();

	// Token: 0x04008EDC RID: 36572
	[NonSerialized]
	public BaseBallistic.ESurfaceSound EsurfaceSound_0;

	// Token: 0x04008EDD RID: 36573
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008EDE RID: 36574
	[NonSerialized]
	public RaycastHit RaycastHit_0;

	// Token: 0x04008EDF RID: 36575
	[NonSerialized]
	public AirdropSurfaceSet AirdropSurfaceSet_0;

	// Token: 0x04008EE0 RID: 36576
	[NonSerialized]
	public Dictionary<BaseBallistic.ESurfaceSound, AirdropSurfaceSet> Dictionary_0;

	// Token: 0x04008EE1 RID: 36577
	[NonSerialized]
	public BetterSource BetterSource_0_1;

	// Token: 0x04008EE2 RID: 36578
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x04008EE3 RID: 36579
	[NonSerialized]
	public Renderer[] Renderer_0;

	// Token: 0x04008EE4 RID: 36580
	[NonSerialized]
	public SkinnedMeshRenderer[] SkinnedMeshRenderer_0;
}
