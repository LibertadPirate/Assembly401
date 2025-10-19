using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Animations;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200110E RID: 4366
public class WeaponManagerClass : GClass2086, GInterface210
{
	// Token: 0x140001D8 RID: 472
	// (add) Token: 0x060087D2 RID: 34770 RVA: 0x00491F04 File Offset: 0x00490104
	// (remove) Token: 0x060087D3 RID: 34771 RVA: 0x00491F3C File Offset: 0x0049013C
	public event Action<ESmoothScopeState> OnSmoothScopeStateChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ESmoothScopeState> action = this.action_0;
			Action<ESmoothScopeState> action2;
			do
			{
				action2 = action;
				Action<ESmoothScopeState> value2 = (Action<ESmoothScopeState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ESmoothScopeState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ESmoothScopeState> action = this.action_0;
			Action<ESmoothScopeState> action2;
			do
			{
				action2 = action;
				Action<ESmoothScopeState> value2 = (Action<ESmoothScopeState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ESmoothScopeState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001D9 RID: 473
	// (add) Token: 0x060087D4 RID: 34772 RVA: 0x00491F74 File Offset: 0x00490174
	// (remove) Token: 0x060087D5 RID: 34773 RVA: 0x00491FAC File Offset: 0x004901AC
	public event Action<float> OnSmoothSensetivityChange
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_1;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_1;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001497 RID: 5271
	// (get) Token: 0x060087D6 RID: 34774 RVA: 0x001D2641 File Offset: 0x001D0841
	public static WeaponSounds WeaponSounds_0
	{
		get
		{
			return Singleton<BetterAudio>.Instance.MiscCollisionSounds;
		}
	}

	// Token: 0x17001498 RID: 5272
	// (get) Token: 0x060087D7 RID: 34775 RVA: 0x001D264D File Offset: 0x001D084D
	// (set) Token: 0x060087D8 RID: 34776 RVA: 0x001D2655 File Offset: 0x001D0855
	public Player Player { get; set; }

	// Token: 0x17001499 RID: 5273
	// (get) Token: 0x060087D9 RID: 34777 RVA: 0x001D265E File Offset: 0x001D085E
	public FirearmsEffects FirearmsEffects
	{
		get
		{
			return this.FirearmsEffects_0;
		}
	}

	// Token: 0x060087DA RID: 34778 RVA: 0x001D2666 File Offset: 0x001D0866
	public GameObject[] MuzzleTransforms()
	{
		if (!(this.FirearmsEffects_0 != null))
		{
			return Array.Empty<GameObject>();
		}
		return this.FirearmsEffects_0.Jets;
	}

	// Token: 0x1700149A RID: 5274
	// (get) Token: 0x060087DB RID: 34779 RVA: 0x001D2687 File Offset: 0x001D0887
	public BipodViewController BipodViewController
	{
		get
		{
			return this.BipodViewController_0;
		}
	}

	// Token: 0x060087DC RID: 34780 RVA: 0x00491FE4 File Offset: 0x004901E4
	public override void OnCreatePoolObject(AssetPoolObject assetPoolObject)
	{
		base.OnCreatePoolObject(assetPoolObject);
		this.Bool_3 = this.WeaponPrefab_0.IsUnderbarrelWeaponPrefab;
		this.Transform_1 = (this.Bool_3 ? this.WeaponPrefab_0.transform : this.WeaponPrefab_0.Hierarchy.GetTransform(ECharacterWeaponBones.Weapon_root));
		this.FirearmsEffects_0 = this.WeaponPrefab_0.gameObject.AddComponent<FirearmsEffects>();
		this.FirearmsEffects_0.Init(this.Transform_1);
		this.List_0.AddRange(this.WeaponPrefab_0.gameObject.GetComponentsInChildren<SightView>());
		this.Int_0 = TransformHelperClass.smethod_4(this.Transform_1, "patron_in_weapon", false, Array.Empty<string>()).Count;
		this.Bool_2 = (this.Int_0 > 1);
		this.method_1();
		this.method_2();
		GClass985.CreateRainCondensators(this.Transform_1.GetChild(0).gameObject, false, false);
		this.ShellExtractionData_0 = this.WeaponPrefab_0.GetComponent<ShellExtractionData>();
	}

	// Token: 0x060087DD RID: 34781 RVA: 0x004920E0 File Offset: 0x004902E0
	public override void AfterGetFromPoolInit(ProceduralWeaponAnimation proceduralWeaponAnimation, GClass768 containerCollectionView, bool isYourPlayer)
	{
		base.AfterGetFromPoolInit(proceduralWeaponAnimation, containerCollectionView, isYourPlayer);
		if (this.Bool_0)
		{
			this.List_3 = this.Transform_1.GetChild(0).gameObject.GetComponentsInChildren<RainCondensator>().ToList<RainCondensator>();
			this.List_3.SetEnabled(true);
		}
		this.method_12();
	}

	// Token: 0x060087DE RID: 34782 RVA: 0x00492134 File Offset: 0x00490334
	public void InitStreamingAnimators()
	{
		Dictionary<EFT.InventoryLogic.IContainer, GClass768.GClass769>.ValueCollection values = this.Gclass768_0.ContainerBones.Values;
		foreach (KeyValuePair<Transform, GInterface280> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.ClearData();
		}
		this.Dictionary_0.Clear();
		foreach (GClass768.GClass769 gclass in values)
		{
			GInterface280 ginterface;
			if (gclass.ItemView != null && gclass.ItemView.TryGetComponent<GInterface280>(out ginterface))
			{
				this.Dictionary_0.Add(gclass.ItemView, ginterface);
				ginterface.SetDonorAnimator(this.Player.HandsAnimator.Animator);
				if (ginterface.EventBehaviours != null)
				{
					foreach (GInterface137 behaviour in ginterface.EventBehaviours)
					{
						this.WeaponPrefab_0.AnimationEventsEmitter.SubscribeToAnimatorEvent(behaviour);
					}
				}
			}
		}
	}

	// Token: 0x060087DF RID: 34783 RVA: 0x00492270 File Offset: 0x00490470
	public override void OnReturnToPool(AssetPoolObject assetPoolObject)
	{
		base.OnReturnToPool(assetPoolObject);
		this.Player = null;
		List<RainCondensator> list_ = this.List_3;
		if (list_ != null)
		{
			list_.SetEnabled(false);
		}
		this.List_3 = null;
		for (int i = 0; i < this.AmmoPoolObject_1.Length; i++)
		{
			if (this.AmmoPoolObject_1[i] != null)
			{
				AssetPoolObject.ReturnToPool(this.AmmoPoolObject_1[i].gameObject, true);
				this.AmmoPoolObject_1[i] = null;
			}
		}
		for (int j = 0; j < this.AmmoPoolObject_0.Length; j++)
		{
			this.DestroyPatronInWeapon(j);
		}
		this.ValidateScopeSmoothZoomUpdate(false);
	}

	// Token: 0x060087E0 RID: 34784 RVA: 0x001D268F File Offset: 0x001D088F
	public void SetFireport(BifacialTransform fireport)
	{
		this.BifacialTransform_0 = fireport;
		this.method_0();
	}

	// Token: 0x060087E1 RID: 34785 RVA: 0x00492308 File Offset: 0x00490508
	public void method_0()
	{
		if (this.BifacialTransform_0 == null)
		{
			return;
		}
		GClass768.GClass769 gclass = this.Gclass768_0.GetBonesWhereSlot<Slot>(new Func<Slot, bool>(WeaponManagerClass.Class1382.class1382_0.method_0)).FirstOrDefault<GClass768.GClass769>();
		((gclass == null) ? new List<Transform>() : TransformHelperClass.smethod_4(gclass.Bone, "muzzleflash", true, Array.Empty<string>())).Add(this.BifacialTransform_0.Original);
	}

	// Token: 0x060087E2 RID: 34786 RVA: 0x00492380 File Offset: 0x00490580
	public void method_1()
	{
		if (this.Bool_2)
		{
			List<Transform> childs = new List<Transform>();
			this.List_1.AddRange(TransformHelperClass.FindChildsByNameRecNoneAlloc(this.Transform_1, "shellport", childs, false));
		}
		else if (this.Bool_3)
		{
			Transform item = TransformHelperClass.FindTransformRecursive(this.WeaponPrefab_0.transform, "shellport", false) ?? TransformHelperClass.FindTransformRecursive(this.WeaponPrefab_0.transform, "patron_in_weapon", false);
			this.List_1.Add(item);
		}
		else
		{
			this.List_1.Add(TransformHelperClass.FindActiveTransformRecursive(this.Transform_1, "shellport"));
		}
		this.Vector3_0 = this.List_1[0].localPosition;
	}

	// Token: 0x060087E3 RID: 34787 RVA: 0x00492434 File Offset: 0x00490634
	public void method_2()
	{
		List<Transform> list = TransformHelperClass.smethod_4(this.Transform_1, "patron_in_weapon", false, Array.Empty<string>());
		bool flag;
		if (!(flag = (this.Transform_0 == null)))
		{
			foreach (Transform value in list)
			{
				flag |= !this.Transform_0.Contains(value);
			}
		}
		if (flag)
		{
			this.Transform_0 = list.ToArray();
			this.AmmoPoolObject_0 = new AmmoPoolObject[this.Transform_0.Length];
			this.AmmoPoolObject_1 = (this.Bool_2 ? new AmmoPoolObject[this.Int_0] : new AmmoPoolObject[1]);
			for (int i = 0; i < this.Transform_0.Length; i++)
			{
				Transform transform = this.Transform_0[i];
				if (transform.childCount > 0)
				{
					AssetPoolObject.ReturnToPool(transform.GetChild(0).gameObject, true);
				}
			}
			if (this.Transform_0 == null)
			{
				Debug.LogError("Cant find patron_in_weapon");
			}
		}
	}

	// Token: 0x060087E4 RID: 34788 RVA: 0x001D269E File Offset: 0x001D089E
	public bool method_3()
	{
		return CameraClass.Instance.Distance(this.WeaponPrefab_0.transform.position) < EFTHardSettings.Instance.PATRONS_MANIPULATIONS_VISIBLE_DISTANCE || this.Bool_2;
	}

	// Token: 0x060087E5 RID: 34789 RVA: 0x001D26CE File Offset: 0x001D08CE
	public bool method_4()
	{
		return CameraClass.Instance.Distance(this.WeaponPrefab_0.transform.position) < EFTHardSettings.Instance.FLYING_SHELLS_VISIBLE_DISTANCE;
	}

	// Token: 0x060087E6 RID: 34790 RVA: 0x0049254C File Offset: 0x0049074C
	public void SetRoundIntoWeapon(AmmoItemClass ammo, int chamberNumber = 0)
	{
		if (this.AmmoPoolObject_0[chamberNumber] != null)
		{
			Debug.LogWarning("Already have an ammo in chamber");
			this.DestroyPatronInWeapon(chamberNumber);
		}
		Transform transform = this.Transform_0[chamberNumber];
		if (transform.childCount > 0)
		{
			AssetPoolObject.ReturnToPool(transform.GetChild(0).gameObject, true);
		}
		AmmoPoolObject ammoPoolObject = WeaponManagerClass.smethod_0(ammo, this.Player);
		ammoPoolObject.SetUsed(ammo.IsUsed);
		WeaponManagerClass.ParentShellToTransform(ammoPoolObject.gameObject, transform);
		this.AmmoPoolObject_0[chamberNumber] = ammoPoolObject;
	}

	// Token: 0x060087E7 RID: 34791 RVA: 0x001D26F6 File Offset: 0x001D08F6
	public bool HasPatronInWeapon(int chamberNumber = 0)
	{
		return this.AmmoPoolObject_0[chamberNumber] != null;
	}

	// Token: 0x060087E8 RID: 34792 RVA: 0x001D2706 File Offset: 0x001D0906
	public bool HasShellInWeapon(int chamberNumber = 0)
	{
		return this.AmmoPoolObject_1 != null;
	}

	// Token: 0x060087E9 RID: 34793 RVA: 0x001D2711 File Offset: 0x001D0911
	public bool DestroyPatronInWeapon(int chamberNumber = 0)
	{
		if (this.AmmoPoolObject_0[chamberNumber] == null)
		{
			return false;
		}
		AssetPoolObject.ReturnToPool(this.AmmoPoolObject_0[chamberNumber].gameObject, true);
		this.AmmoPoolObject_0[chamberNumber] = null;
		return true;
	}

	// Token: 0x060087EA RID: 34794 RVA: 0x004925D0 File Offset: 0x004907D0
	public void DestroyAllPatronsInWeapon()
	{
		for (int i = 0; i < this.AmmoPoolObject_0.Length; i++)
		{
			if (!(this.AmmoPoolObject_0[i] == null))
			{
				AssetPoolObject.ReturnToPool(this.AmmoPoolObject_0[i].gameObject, true);
				this.AmmoPoolObject_0[i] = null;
			}
		}
	}

	// Token: 0x060087EB RID: 34795 RVA: 0x0049261C File Offset: 0x0049081C
	public void MoveAmmoFromChamberToShellPort(bool ammoIsUsed, int chamberIndex = 0)
	{
		AmmoPoolObject ammoPoolObject = this.AmmoPoolObject_0[chamberIndex];
		this.AmmoPoolObject_0[chamberIndex] = null;
		if (ammoPoolObject == null)
		{
			return;
		}
		this.SetPatronInShellPort(ammoPoolObject, chamberIndex);
		if (this.method_3())
		{
			ammoPoolObject.SetUsed(ammoIsUsed);
		}
	}

	// Token: 0x060087EC RID: 34796 RVA: 0x001D2742 File Offset: 0x001D0942
	public void CreatePatronInShellPort(AmmoItemClass ammo, int chamberIndex = 0)
	{
		if (!this.method_3())
		{
			return;
		}
		this.SetPatronInShellPort(WeaponManagerClass.smethod_0(ammo, this.Player), chamberIndex);
	}

	// Token: 0x060087ED RID: 34797 RVA: 0x0049265C File Offset: 0x0049085C
	public void SetPatronInShellPort(AmmoPoolObject ammoObject, int shellTransformIndex = 0)
	{
		if (this.AmmoPoolObject_1[shellTransformIndex] != null)
		{
			AssetPoolObject.ReturnToPool(this.AmmoPoolObject_1[shellTransformIndex].gameObject, true);
		}
		ammoObject.SetUsed(true);
		this.AmmoPoolObject_1[shellTransformIndex] = ammoObject;
		WeaponManagerClass.ParentShellToTransform(ammoObject.gameObject, this.List_1[shellTransformIndex]);
	}

	// Token: 0x060087EE RID: 34798 RVA: 0x004926B4 File Offset: 0x004908B4
	public void RemoveAllShells()
	{
		for (int i = 0; i < this.AmmoPoolObject_1.Length; i++)
		{
			this.method_5(i);
		}
	}

	// Token: 0x060087EF RID: 34799 RVA: 0x001D2760 File Offset: 0x001D0960
	public void RemoveShellInWeapon(int shellIndex = 0)
	{
		if (!this.method_3())
		{
			return;
		}
		this.method_5(shellIndex);
	}

	// Token: 0x060087F0 RID: 34800 RVA: 0x001D2772 File Offset: 0x001D0972
	public void method_5(int shellIndex = 0)
	{
		if (this.AmmoPoolObject_1[shellIndex] == null)
		{
			return;
		}
		AssetPoolObject.ReturnToPool(this.AmmoPoolObject_1[shellIndex].gameObject, true);
		this.AmmoPoolObject_1[shellIndex] = null;
	}

	// Token: 0x060087F1 RID: 34801 RVA: 0x001D27A1 File Offset: 0x001D09A1
	public void RemovePatronInWeapon(int chamberIndex = 0)
	{
		if (!this.method_3())
		{
			return;
		}
		this.DestroyPatronInWeapon(chamberIndex);
	}

	// Token: 0x060087F2 RID: 34802 RVA: 0x001D27B4 File Offset: 0x001D09B4
	public void SetupPatronInWeaponForJam(int chamberNumber = 0)
	{
		if (this.AmmoPoolObject_0[chamberNumber] != null)
		{
			this.AmmoPoolObject_0[chamberNumber].SetUsed(true);
		}
	}

	// Token: 0x060087F3 RID: 34803 RVA: 0x001D27D4 File Offset: 0x001D09D4
	public void SetVisiblePatronInWeapon(bool visible, int chamberNumber = 0)
	{
		if (this.Transform_0[chamberNumber] != null)
		{
			this.Transform_0[chamberNumber].gameObject.SetActive(visible);
		}
	}

	// Token: 0x060087F4 RID: 34804 RVA: 0x004926DC File Offset: 0x004908DC
	public void ThrowPatronAsLoot(Item patron, IPlayer player, string source)
	{
		if (patron == null)
		{
			Debug.LogError("Thrown patron is null. Source: " + source);
			return;
		}
		Vector3 angularVelocity = this.ShellExtractionData_0.PatronExtractionVector();
		Vector3 b = this.ShellExtractionData_0.PatronExtractionAdditionalForce();
		Vector3 vector = (this.List_1[0].localPosition - this.Vector3_0) * this.ShellExtractionData_0.PatronExtractionForceMultiplier() + b;
		vector = this.List_1[0].TransformVector(vector);
		Vector3 position = this.List_1[0].position;
		Quaternion quaternion = this.List_1[0].rotation;
		quaternion *= Quaternion.Euler(90f, 0f, 0f);
		Singleton<GameWorld>.Instance.ThrowItem(patron, player, position, quaternion, vector, angularVelocity, false, false, 0f);
	}

	// Token: 0x060087F5 RID: 34805 RVA: 0x001D27F9 File Offset: 0x001D09F9
	public void InvokeShellCollision(Vector3 position, BaseBallistic.ESurfaceSound material, ECaliber caliber)
	{
		this.method_11(position, material, caliber);
	}

	// Token: 0x060087F6 RID: 34806 RVA: 0x001D2804 File Offset: 0x001D0A04
	public IEnumerator method_6(Vector3 playerVelocity, int shellPortIndex = 0)
	{
		WeaponManagerClass.Class1386 @class = new WeaponManagerClass.Class1386(0);
		@class.WeaponManagerClass = this;
		@class.playerVelocity = playerVelocity;
		@class.shellPortIndex = shellPortIndex;
		return @class;
	}

	// Token: 0x060087F7 RID: 34807 RVA: 0x001D2821 File Offset: 0x001D0A21
	public IEnumerator method_7(Vector3 playerVelocity)
	{
		WeaponManagerClass.Class1384 @class = new WeaponManagerClass.Class1384(0);
		@class.WeaponManagerClass = this;
		@class.playerVelocity = playerVelocity;
		return @class;
	}

	// Token: 0x060087F8 RID: 34808 RVA: 0x001D2837 File Offset: 0x001D0A37
	public IEnumerator method_8(Vector3 playerVelocity)
	{
		WeaponManagerClass.Class1385 @class = new WeaponManagerClass.Class1385(0);
		@class.WeaponManagerClass = this;
		@class.playerVelocity = playerVelocity;
		return @class;
	}

	// Token: 0x060087F9 RID: 34809 RVA: 0x001D284D File Offset: 0x001D0A4D
	public void StartSpawnShell(Vector3 playerVelocity, int shellPortIndex = 0)
	{
		if (!this.method_4())
		{
			return;
		}
		this.WeaponPrefab_0.StartCoroutine(this.method_6(playerVelocity, shellPortIndex));
	}

	// Token: 0x060087FA RID: 34810 RVA: 0x001D286C File Offset: 0x001D0A6C
	public void StartSpawnAllShells(Vector3 playerVelocity)
	{
		if (!this.method_4())
		{
			return;
		}
		this.WeaponPrefab_0.StartCoroutine(this.method_7(playerVelocity));
	}

	// Token: 0x060087FB RID: 34811 RVA: 0x001D288A File Offset: 0x001D0A8A
	public void StartSpawnMisfiredCartridge(Vector3 playerVelocity)
	{
		if (!this.method_4())
		{
			return;
		}
		this.WeaponPrefab_0.StartCoroutine(this.method_8(playerVelocity));
	}

	// Token: 0x060087FC RID: 34812 RVA: 0x004927B8 File Offset: 0x004909B8
	public AmmoPoolObject method_9(Vector3 playerVelocity, AmmoPoolObject shell)
	{
		AmmoPoolObject ammoPoolObject = Singleton<GameWorld>.Instance.SpawnShellInTheWorld(ref shell);
		ammoPoolObject.transform.parent = null;
		Vector3 shotRotationVector = this.ShellExtractionData_0.GetShotRotationVector();
		Vector3 shotAdditionalForce = this.ShellExtractionData_0.GetShotAdditionalForce();
		Vector3 force = (this.List_1[0].localPosition - this.Vector3_0) * this.ShellExtractionData_0.GetShotShellForceMultiplier() + shotAdditionalForce;
		this.method_10(force, shotRotationVector, ammoPoolObject, playerVelocity);
		ammoPoolObject.StartAutoDestroyCountDown(1f);
		return ammoPoolObject;
	}

	// Token: 0x060087FD RID: 34813 RVA: 0x00492840 File Offset: 0x00490A40
	public void SpawnShellAfterJam(int chamberNumber = 0)
	{
		if (this.method_4() && (chamberNumber >= this.AmmoPoolObject_1.Length || !(this.AmmoPoolObject_1[chamberNumber] == null)))
		{
			AmmoPoolObject ammoPoolObject = Singleton<GameWorld>.Instance.SpawnShellInTheWorld(ref this.AmmoPoolObject_1[chamberNumber]);
			ammoPoolObject.transform.parent = null;
			Vector3 jamRotationVector = this.ShellExtractionData_0.GetJamRotationVector();
			Vector3 jamAdditionalForce = this.ShellExtractionData_0.GetJamAdditionalForce();
			Vector3 force = (this.List_1[chamberNumber].localPosition - this.Vector3_0) * this.ShellExtractionData_0.GetJamShellForceMultiplier() + jamAdditionalForce;
			this.method_10(force, jamRotationVector, ammoPoolObject, Vector3.zero);
			ammoPoolObject.SetUsed(true);
			ammoPoolObject.StartAutoDestroyCountDown(3f);
			return;
		}
	}

	// Token: 0x060087FE RID: 34814 RVA: 0x001D28A8 File Offset: 0x001D0AA8
	public void method_10(Vector3 force, Vector3 torque, AmmoPoolObject shell, Vector3 parentForce)
	{
		shell.EnablePhysics(force, torque, parentForce, this.List_1[0].transform.forward);
		shell.gameObject.layer = LayerMaskClass.ShellsLayer;
		shell.Shell.CollisionListener = this;
	}

	// Token: 0x060087FF RID: 34815 RVA: 0x00492908 File Offset: 0x00490B08
	public void method_11(Vector3 position, BaseBallistic.ESurfaceSound material, ECaliber caliber)
	{
		SoundBank soundBank = null;
		switch (material)
		{
		case BaseBallistic.ESurfaceSound.Concrete:
		case BaseBallistic.ESurfaceSound.Asphalt:
			soundBank = ((caliber == ECaliber.Shell9Mm) ? WeaponManagerClass.WeaponSounds_0.Shell9mmConcrete : ((caliber == ECaliber.Shell556Mm) ? WeaponManagerClass.WeaponSounds_0.Shell556mmConcrete : ((caliber == ECaliber.Shell12Cal) ? WeaponManagerClass.WeaponSounds_0.Shell12calConcrete : ((caliber == ECaliber.ShellHeavy) ? WeaponManagerClass.WeaponSounds_0.ShellHeavyConcrete : null))));
			break;
		case BaseBallistic.ESurfaceSound.Metal:
			soundBank = ((caliber == ECaliber.Shell9Mm) ? WeaponManagerClass.WeaponSounds_0.Shell9mmMetal : ((caliber == ECaliber.Shell556Mm) ? WeaponManagerClass.WeaponSounds_0.Shell556mmMetal : ((caliber == ECaliber.Shell12Cal) ? WeaponManagerClass.WeaponSounds_0.Shell12calMetal : ((caliber == ECaliber.ShellHeavy) ? WeaponManagerClass.WeaponSounds_0.ShellHeavyMetal : null))));
			break;
		case BaseBallistic.ESurfaceSound.Wood:
			soundBank = ((caliber == ECaliber.Shell9Mm) ? WeaponManagerClass.WeaponSounds_0.Shell9mmWood : ((caliber == ECaliber.Shell556Mm) ? WeaponManagerClass.WeaponSounds_0.Shell556mmWood : ((caliber == ECaliber.Shell12Cal) ? WeaponManagerClass.WeaponSounds_0.Shell12calWood : ((caliber == ECaliber.ShellHeavy) ? WeaponManagerClass.WeaponSounds_0.ShellHeavyWood : null))));
			break;
		case BaseBallistic.ESurfaceSound.Soil:
		case BaseBallistic.ESurfaceSound.Gravel:
			soundBank = ((caliber == ECaliber.Shell9Mm) ? WeaponManagerClass.WeaponSounds_0.Shell9mmSoil : ((caliber == ECaliber.Shell556Mm) ? WeaponManagerClass.WeaponSounds_0.Shell556mmSoil : ((caliber == ECaliber.Shell12Cal) ? WeaponManagerClass.WeaponSounds_0.Shell12calSoil : ((caliber == ECaliber.ShellHeavy) ? WeaponManagerClass.WeaponSounds_0.ShellHeavySoil : null))));
			break;
		case BaseBallistic.ESurfaceSound.Grass:
			soundBank = ((caliber == ECaliber.Shell9Mm) ? WeaponManagerClass.WeaponSounds_0.Shell9mmSoil : ((caliber == ECaliber.Shell556Mm) ? WeaponManagerClass.WeaponSounds_0.Shell556mmSoil : ((caliber == ECaliber.Shell12Cal) ? WeaponManagerClass.WeaponSounds_0.Shell12calSoil : ((caliber == ECaliber.ShellHeavy) ? WeaponManagerClass.WeaponSounds_0.ShellHeavySoil : null))));
			break;
		case BaseBallistic.ESurfaceSound.Glass:
			break;
		default:
			if (material == BaseBallistic.ESurfaceSound.Plastic)
			{
				soundBank = ((caliber == ECaliber.Shell9Mm) ? WeaponManagerClass.WeaponSounds_0.Shell9mmPlastic : ((caliber == ECaliber.Shell556Mm) ? WeaponManagerClass.WeaponSounds_0.Shell556mmPlastic : ((caliber == ECaliber.Shell12Cal) ? WeaponManagerClass.WeaponSounds_0.Shell12calPlastic : ((caliber == ECaliber.ShellHeavy) ? WeaponManagerClass.WeaponSounds_0.ShellHeavyPlastic : null))));
			}
			break;
		}
		if (soundBank == null)
		{
			return;
		}
		Vector3 position2 = position + Vector3.up / 4f;
		EOcclusionTest occlusionTest = (!(this.Player != null) || !this.Player.IsYourPlayer) ? EOcclusionTest.OneShotPropagation : EOcclusionTest.None;
		MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position2, soundBank, (int)soundBank.SourceType, CameraClass.Instance.Distance(position), 1f, -1f, EnvironmentType.Outdoor, occlusionTest, false, false, false);
	}

	// Token: 0x06008800 RID: 34816 RVA: 0x00492B50 File Offset: 0x00490D50
	public static AmmoPoolObject smethod_0(Item ammo, IPlayer player)
	{
		GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(ammo, Player.GetVisibleToCamera(player), player, true);
		AmmoPoolObject component = gameObject.GetComponent<AmmoPoolObject>();
		if (component == null)
		{
			string str = "Error: gameobject ";
			GameObject gameObject2 = gameObject;
			throw new Exception(str + ((gameObject2 != null) ? gameObject2.ToString() : null) + " doesn't have AmmoPoolObject component");
		}
		return component;
	}

	// Token: 0x06008801 RID: 34817 RVA: 0x00492BA4 File Offset: 0x00490DA4
	public static void ParentShellToTransform(GameObject shell, Transform shellParent)
	{
		shell.transform.position = shellParent.position;
		shell.transform.rotation = shellParent.rotation;
		shell.transform.localRotation *= Quaternion.Euler(90f, 0f, 0f);
		shell.transform.SetParent(shellParent, true);
		shell.transform.localScale = Vector3.one;
		shell.SetActive(true);
	}

	// Token: 0x06008802 RID: 34818 RVA: 0x001D28E6 File Offset: 0x001D0AE6
	public void PlayShotEffects(bool isVisible, float sqrCameraDistance)
	{
		this.FirearmsEffects_0.StartFireEffects(isVisible, sqrCameraDistance);
	}

	// Token: 0x06008803 RID: 34819 RVA: 0x001D28F5 File Offset: 0x001D0AF5
	public void PlayLauncherEffects()
	{
		this.FirearmsEffects_0.StartLauncherEffects();
	}

	// Token: 0x06008804 RID: 34820 RVA: 0x00492C24 File Offset: 0x00490E24
	public void UpdateScopes(bool isAdd)
	{
		foreach (SightView sightView in this.List_0)
		{
			if (isAdd)
			{
				sightView.Close();
			}
			else
			{
				sightView.Open();
			}
		}
	}

	// Token: 0x06008805 RID: 34821 RVA: 0x00492C84 File Offset: 0x00490E84
	public override void SetPointOfView(EPointOfView pointOfView)
	{
		base.SetPointOfView(pointOfView);
		if (null != this.FirearmsEffects_0)
		{
			this.FirearmsEffects_0.enabled = true;
		}
		else
		{
			string str = "No effects for ";
			Transform transform = this.WeaponPrefab_0.transform;
			Debug.LogWarning(str + ((transform != null) ? transform.ToString() : null));
		}
		TacticalComboVisualController[] tacticalComboVisualController_ = this.TacticalComboVisualController_0;
		for (int i = 0; i < tacticalComboVisualController_.Length; i++)
		{
			tacticalComboVisualController_[i].SetPointOfView(pointOfView);
		}
	}

	// Token: 0x06008806 RID: 34822 RVA: 0x00492CF8 File Offset: 0x00490EF8
	public void SetupMod(Slot slot, GameObject modObject)
	{
		GClass768.GClass769 viewForSlot = this.Gclass768_0.GetViewForSlot(slot);
		viewForSlot.InsertItem(slot.ContainedItem, modObject);
		this.Gclass768_0.AddChildBones(modObject.transform);
		TransformHelperClass.SetLayersRecursively(modObject, LayerMask.NameToLayer("Player"), new string[]
		{
			"Shells"
		});
		this.method_1();
		this.method_2();
		if (this.Bool_0)
		{
			RainCondensator[] componentsInChildren = modObject.GetComponentsInChildren<RainCondensator>(true);
			componentsInChildren.SetEnabled(true);
			this.List_3.AddRange(componentsInChildren);
		}
		GInterface280 ginterface;
		if (modObject.TryGetComponent<GInterface280>(out ginterface))
		{
			ginterface.SetDonorAnimator(this.Player.HandsAnimator.Animator);
			this.Dictionary_0.Add(viewForSlot.ItemView, ginterface);
			if (ginterface.EventBehaviours != null)
			{
				foreach (GInterface137 behaviour in ginterface.EventBehaviours)
				{
					this.WeaponPrefab_0.AnimationEventsEmitter.SubscribeToAnimatorEvent(behaviour);
				}
			}
		}
		this.SetPointOfView(this.EpointOfView_0);
		if (slot.ID == EWeaponModType.mod_scope.ToString())
		{
			this.UpdateScopes(true);
		}
		this.method_12();
		this.method_0();
		if (slot.ID != EWeaponModType.mod_magazine.ToString())
		{
			base.ProceduralWeaponAnimation.FindAimTransforms();
		}
		if (slot.ID == EWeaponModType.mod_muzzle.ToString() || slot.ID == EWeaponModType.mod_tactical.ToString() || slot.ID == EWeaponModType.mod_muzzle_001.ToString())
		{
			this.FirearmsEffects_0.UpdateMuzzle();
		}
		if (slot.ID == EWeaponModType.mod_bipod.ToString())
		{
			base.ProceduralWeaponAnimation.FindBipodMountingPoint();
			base.ProceduralWeaponAnimation.UpdateBipodData();
		}
	}

	// Token: 0x06008807 RID: 34823 RVA: 0x00492EF0 File Offset: 0x004910F0
	public void RemoveMod(Slot slot)
	{
		GClass3248 gclass = slot.ContainedItem as GClass3248;
		if (gclass != null)
		{
			this.Gclass768_0.RemoveBones(gclass.GetAllItemsFromCollection().Concat(new Item[]
			{
				slot.ContainedItem
			}).OfType<GClass3248>().SelectMany(new Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>>(WeaponManagerClass.Class1382.class1382_0.method_1)));
		}
		GClass768.GClass769 viewForSlot = this.Gclass768_0.GetViewForSlot(slot);
		int index = viewForSlot.Bone.childCount - 1;
		Transform child = viewForSlot.Bone.GetChild(index);
		GInterface280 ginterface;
		if (this.Dictionary_0.TryGetValue(viewForSlot.ItemView, out ginterface))
		{
			ginterface.ClearData();
			this.Dictionary_0.Remove(viewForSlot.ItemView);
			if (ginterface.EventBehaviours != null)
			{
				foreach (GInterface137 behaviour in ginterface.EventBehaviours)
				{
					this.WeaponPrefab_0.AnimationEventsEmitter.UnsubscribeToAnimatorEvent(behaviour);
				}
			}
		}
		if (this.Bool_0)
		{
			WeaponManagerClass.Class1383 @class = new WeaponManagerClass.Class1383();
			@class.rainCondensators = child.gameObject.GetComponentsInChildren<RainCondensator>();
			@class.rainCondensators.SetEnabled(false);
			this.List_3.RemoveAll(new Predicate<RainCondensator>(@class.method_0));
		}
		viewForSlot.RemoveItem();
		AssetPoolObject.ReturnToPool(child.gameObject, true);
		if (slot.ID == EWeaponModType.mod_scope.ToString())
		{
			this.UpdateScopes(false);
		}
		else if (slot.ID == EWeaponModType.mod_muzzle.ToString() || slot.ID == EWeaponModType.mod_tactical.ToString() || slot.ID == EWeaponModType.mod_muzzle_001.ToString())
		{
			this.FirearmsEffects_0.UpdateMuzzle();
		}
		this.method_12();
		this.method_0();
	}

	// Token: 0x06008808 RID: 34824 RVA: 0x001D2902 File Offset: 0x001D0B02
	public void SetAiming(bool aim)
	{
		base.ProceduralWeaponAnimation.IsAiming = aim;
		this.ValidateScopeSmoothZoomUpdate(!aim);
	}

	// Token: 0x06008809 RID: 34825 RVA: 0x004930E4 File Offset: 0x004912E4
	public void method_12()
	{
		SightModVisualControllers[] sightModVisualControllers_ = this.SightModVisualControllers_0;
		for (int i = 0; i < sightModVisualControllers_.Length; i++)
		{
			ScopeZoomHandler scopeZoomHandler;
			if (sightModVisualControllers_[i].TryGetZoomHandler(out scopeZoomHandler))
			{
				scopeZoomHandler.OnSmoothSensetivityChange -= this.action_1;
				scopeZoomHandler.OnSmoothScopeStateChanged -= this.action_0;
			}
		}
		this.TacticalComboVisualController_0 = this.Transform_1.GetComponentsInChildrenActiveIgnoreFirstLevel<TacticalComboVisualController>().ToArray();
		this.SightModVisualControllers_0 = this.Transform_1.GetComponentsInChildrenActiveIgnoreFirstLevel<SightModVisualControllers>().ToArray();
		this.LauncherViauslController_0 = this.Transform_1.GetComponentsInChildrenActiveIgnoreFirstLevel<LauncherViauslController>().ToArray();
		this.BipodViewController_0 = this.Transform_1.GetComponentsInChildrenActiveIgnoreFirstLevel<BipodViewController>().FirstOrDefault<BipodViewController>();
		foreach (SightModVisualControllers sightModVisualControllers in this.SightModVisualControllers_0)
		{
			ScopeZoomHandler scopeZoomHandler2;
			if (sightModVisualControllers.TryGetZoomHandler(out scopeZoomHandler2))
			{
				scopeZoomHandler2.OnSmoothSensetivityChange += this.action_1;
				scopeZoomHandler2.OnSmoothScopeStateChanged += this.action_0;
				scopeZoomHandler2.Init(sightModVisualControllers.SightMod);
				scopeZoomHandler2.SetUpdateEnable(true);
			}
		}
	}

	// Token: 0x0600880A RID: 34826 RVA: 0x001D291A File Offset: 0x001D0B1A
	public Transform GetModTransform(EWeaponModType modType)
	{
		return TransformHelperClass.FindTransformRecursive(this.WeaponPrefab_0.Hierarchy.GetTransform(ECharacterWeaponBones.Weapon_root), modType.ToString(), false).GetChild(0).transform;
	}

	// Token: 0x0600880B RID: 34827 RVA: 0x004931D4 File Offset: 0x004913D4
	public void UpdateBeams()
	{
		TacticalComboVisualController[] tacticalComboVisualController_ = this.TacticalComboVisualController_0;
		for (int i = 0; i < tacticalComboVisualController_.Length; i++)
		{
			tacticalComboVisualController_[i].UpdateBeams(this.Player != null && this.Player.IsYourPlayer);
		}
	}

	// Token: 0x0600880C RID: 34828 RVA: 0x0049321C File Offset: 0x0049141C
	public void ValidateScopeSmoothZoomUpdate(bool enableUpdate)
	{
		SightModVisualControllers[] sightModVisualControllers_ = this.SightModVisualControllers_0;
		for (int i = 0; i < sightModVisualControllers_.Length; i++)
		{
			ScopeZoomHandler scopeZoomHandler;
			if (sightModVisualControllers_[i].TryGetZoomHandler(out scopeZoomHandler))
			{
				scopeZoomHandler.SetUpdateEnable(enableUpdate);
			}
		}
	}

	// Token: 0x0600880D RID: 34829 RVA: 0x00493254 File Offset: 0x00491454
	public void UpdateScopesMode()
	{
		foreach (SightModVisualControllers sightModVisualControllers in this.SightModVisualControllers_0)
		{
			sightModVisualControllers.UpdateSightMode(false);
			sightModVisualControllers.ForceChangeScopeState();
		}
		LauncherViauslController[] launcherViauslController_ = this.LauncherViauslController_0;
		for (int i = 0; i < launcherViauslController_.Length; i++)
		{
			launcherViauslController_[i].UpdateSightMode();
		}
		base.ProceduralWeaponAnimation.OnScopesModeUpdated();
	}

	// Token: 0x0600880E RID: 34830 RVA: 0x001D294B File Offset: 0x001D0B4B
	public void OpticCalibrationSwitchUp()
	{
		base.ProceduralWeaponAnimation.OpticCalibrationSwitchUp();
	}

	// Token: 0x0600880F RID: 34831 RVA: 0x001D2958 File Offset: 0x001D0B58
	public void OpticCalibrationSwitchDown()
	{
		base.ProceduralWeaponAnimation.OpticCalibrationSwitchDown();
	}

	// Token: 0x06008810 RID: 34832 RVA: 0x001D2965 File Offset: 0x001D0B65
	public override void OnWeaponInit()
	{
		base.OnWeaponInit();
		this.FirearmsEffects_0.UpdateMuzzle();
	}

	// Token: 0x06008811 RID: 34833 RVA: 0x004932B0 File Offset: 0x004914B0
	public void ModFinallyRemoved(Slot slot)
	{
		if (slot.ID != EWeaponModType.mod_magazine.ToString())
		{
			base.ProceduralWeaponAnimation.FindAimTransforms();
		}
	}

	// Token: 0x0400713B RID: 28987
	[CompilerGenerated]
	private Action<ESmoothScopeState> action_0;

	// Token: 0x0400713C RID: 28988
	[CompilerGenerated]
	private Action<float> action_1;

	// Token: 0x0400713D RID: 28989
	public const string SHELLPORT_TRANSFORM_NAME = "shellport";

	// Token: 0x0400713E RID: 28990
	public const string PATRON_IN_WEAPON_TRANSFORM_NAME = "patron_in_weapon";

	// Token: 0x0400713F RID: 28991
	[NonSerialized]
	public FirearmsEffects FirearmsEffects_0;

	// Token: 0x04007140 RID: 28992
	[NonSerialized]
	public List<SightView> List_0 = new List<SightView>();

	// Token: 0x04007141 RID: 28993
	[NonSerialized]
	public List<Transform> List_1 = new List<Transform>();

	// Token: 0x04007142 RID: 28994
	[NonSerialized]
	public Transform[] Transform_0;

	// Token: 0x04007143 RID: 28995
	[NonSerialized]
	public AmmoPoolObject[] AmmoPoolObject_0;

	// Token: 0x04007144 RID: 28996
	[NonSerialized]
	public TacticalComboVisualController[] TacticalComboVisualController_0;

	// Token: 0x04007145 RID: 28997
	[NonSerialized]
	public SightModVisualControllers[] SightModVisualControllers_0 = Array.Empty<SightModVisualControllers>();

	// Token: 0x04007146 RID: 28998
	[NonSerialized]
	public LauncherViauslController[] LauncherViauslController_0;

	// Token: 0x04007147 RID: 28999
	[NonSerialized]
	public BipodViewController BipodViewController_0;

	// Token: 0x04007148 RID: 29000
	[NonSerialized]
	public List<AmmoPoolObject> List_2 = new List<AmmoPoolObject>();

	// Token: 0x04007149 RID: 29001
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x0400714A RID: 29002
	[NonSerialized]
	public WaitForEndOfFrame WaitForEndOfFrame_0 = new WaitForEndOfFrame();

	// Token: 0x0400714B RID: 29003
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400714C RID: 29004
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400714D RID: 29005
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400714E RID: 29006
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400714F RID: 29007
	[NonSerialized]
	public AmmoPoolObject[] AmmoPoolObject_1;

	// Token: 0x04007150 RID: 29008
	[NonSerialized]
	public List<RainCondensator> List_3;

	// Token: 0x04007151 RID: 29009
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x04007152 RID: 29010
	[CompilerGenerated]
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04007153 RID: 29011
	[NonSerialized]
	public ShellExtractionData ShellExtractionData_0;

	// Token: 0x04007154 RID: 29012
	[NonSerialized]
	public Dictionary<Transform, GInterface280> Dictionary_0 = new Dictionary<Transform, GInterface280>();

	// Token: 0x02002A08 RID: 10760
	[CompilerGenerated]
	[Serializable]
	public class Class1382
	{
		// Token: 0x06012865 RID: 75877 RVA: 0x0024199B File Offset: 0x0023FB9B
		public bool method_0(Slot slot)
		{
			return slot.ContainedItem != null && slot.ContainedItem.GetItemComponent<MuzzleComponent>() != null;
		}

		// Token: 0x06012866 RID: 75878 RVA: 0x002419B5 File Offset: 0x0023FBB5
		public IEnumerable<EFT.InventoryLogic.IContainer> method_1(GClass3248 x)
		{
			return x.Containers;
		}

		// Token: 0x0400EF56 RID: 61270
		public static readonly WeaponManagerClass.Class1382 class1382_0 = new WeaponManagerClass.Class1382();

		// Token: 0x0400EF57 RID: 61271
		public static Func<Slot, bool> func_0;

		// Token: 0x0400EF58 RID: 61272
		public static Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>> func_1;
	}

	// Token: 0x02002A09 RID: 10761
	[CompilerGenerated]
	public class Class1383
	{
		// Token: 0x06012868 RID: 75880 RVA: 0x002419C5 File Offset: 0x0023FBC5
		public bool method_0(RainCondensator x)
		{
			return this.rainCondensators.Contains(x);
		}

		// Token: 0x0400EF59 RID: 61273
		public RainCondensator[] rainCondensators;
	}
}
