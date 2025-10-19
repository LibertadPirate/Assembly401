using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001797 RID: 6039
public class FirearmHandsControllerClass : GClass2963
{
	// Token: 0x0600BE64 RID: 48740 RVA: 0x001F6497 File Offset: 0x001F4697
	public static FirearmHandsControllerClass CreateInstance(GameObject gameObject, HandsControllerClass handsController)
	{
		FirearmHandsControllerClass firearmHandsControllerClass = new FirearmHandsControllerClass(handsController, gameObject.AddComponent<FirearmAnimationHandsController>());
		firearmHandsControllerClass.method_0(handsController.CurrentWeaponPrefab, handsController.Weapon);
		return firearmHandsControllerClass;
	}

	// Token: 0x0600BE65 RID: 48741 RVA: 0x001F64B7 File Offset: 0x001F46B7
	public FirearmHandsControllerClass(HandsControllerClass handsController, FirearmAnimationHandsController handsAnimationController) : base(handsAnimationController)
	{
		this.HandsControllerClass = handsController;
		this.FirearmAnimationHandsController_0 = handsAnimationController;
	}

	// Token: 0x0600BE66 RID: 48742 RVA: 0x005359F0 File Offset: 0x00533BF0
	public void method_0(WeaponPrefab weaponPrefab, Weapon weapon)
	{
		this.Weapon_0 = weapon;
		this.WeaponPrefab_0 = weaponPrefab;
		this.WeaponManagerClass_1 = (weaponPrefab.ObjectInHands as WeaponManagerClass);
		this.Transform_0 = weaponPrefab.Hierarchy.GetTransform(ECharacterWeaponBones.Weapon_root);
		this.method_2();
		this.UpdateTacticalComboVisualControllers();
		this.method_1();
	}

	// Token: 0x0600BE67 RID: 48743 RVA: 0x00535A40 File Offset: 0x00533C40
	public void method_1()
	{
		this.LauncherItemClass = this.Weapon_0.GetUnderbarrelWeapon();
		if (this.LauncherItemClass == null)
		{
			return;
		}
		this.WeaponPrefab_1 = this.HandsControllerClass.CurrentWeaponPrefab._objectInstance.GetComponentInChildren<WeaponPrefab>();
		if (this.WeaponPrefab_1 == null)
		{
			return;
		}
		this.WeaponManagerClass = (this.WeaponPrefab_1.ObjectInHands as WeaponManagerClass);
		this.BifacialTransform_0.Original = TransformHelperClass.FindTransformRecursive(this.WeaponPrefab_1.transform, "fireport", false);
	}

	// Token: 0x0600BE68 RID: 48744 RVA: 0x00535AC8 File Offset: 0x00533CC8
	public void method_2()
	{
		for (int i = 0; i < this.Weapon_0.Chambers.Length; i++)
		{
			AmmoItemClass ammoItemClass = this.Weapon_0.Chambers[i].ContainedItem as AmmoItemClass;
			if (ammoItemClass != null)
			{
				this.WeaponManagerClass_1.SetRoundIntoWeapon(ammoItemClass, i);
			}
		}
		CylinderMagazineItemClass cylinderMagazineItemClass = this.Weapon_0.GetCurrentMagazine() as CylinderMagazineItemClass;
		if (cylinderMagazineItemClass == null)
		{
			return;
		}
		for (int j = 0; j < cylinderMagazineItemClass.Camoras.Length; j++)
		{
			Slot slot = cylinderMagazineItemClass.Camoras[j];
			if (((slot != null) ? slot.ContainedItem : null) != null)
			{
				this.WeaponManagerClass_1.SetRoundIntoWeapon((AmmoItemClass)slot.ContainedItem, j);
			}
		}
	}

	// Token: 0x0600BE69 RID: 48745 RVA: 0x00535B70 File Offset: 0x00533D70
	public void UpdateTacticalComboVisualControllers()
	{
		this.TacticalComboVisualController_0 = this.Transform_0.GetComponentsInChildrenActiveIgnoreFirstLevel<TacticalComboVisualController>().ToArray();
		this.Dictionary_0.Clear();
		TacticalComboVisualController[] tacticalComboVisualController_ = this.TacticalComboVisualController_0;
		for (int i = 0; i < tacticalComboVisualController_.Length; i++)
		{
			LightComponent lightMod = tacticalComboVisualController_[i].LightMod;
			if (lightMod != null)
			{
				this.Dictionary_0[lightMod.Item.Id] = lightMod;
			}
		}
		this.SightModVisualControllers_0 = this.Transform_0.GetComponentsInChildrenActiveIgnoreFirstLevel<SightModVisualControllers>().ToArray();
		this.Dictionary_1.Clear();
		SightModVisualControllers[] sightModVisualControllers_ = this.SightModVisualControllers_0;
		for (int i = 0; i < sightModVisualControllers_.Length; i++)
		{
			SightComponent sightMod = sightModVisualControllers_[i].SightMod;
			if (sightMod != null)
			{
				this.Dictionary_1[sightMod.Item.Id] = sightMod;
			}
		}
	}

	// Token: 0x0600BE6A RID: 48746 RVA: 0x00535C34 File Offset: 0x00533E34
	public void method_3()
	{
		TacticalComboVisualController[] tacticalComboVisualController_ = this.TacticalComboVisualController_0;
		for (int i = 0; i < tacticalComboVisualController_.Length; i++)
		{
			tacticalComboVisualController_[i].UpdateBeams(false);
		}
	}

	// Token: 0x0600BE6B RID: 48747 RVA: 0x00535C60 File Offset: 0x00533E60
	public void DisableLightsState()
	{
		foreach (KeyValuePair<string, LightComponent> keyValuePair in this.Dictionary_0)
		{
			string text;
			LightComponent lightComponent;
			keyValuePair.Deconstruct(out text, out lightComponent);
			LightComponent lightComponent2 = lightComponent;
			lightComponent2.IsActive = false;
			lightComponent2.SelectedMode = 0;
		}
		this.method_3();
	}

	// Token: 0x0600BE6C RID: 48748 RVA: 0x00535CCC File Offset: 0x00533ECC
	public void method_4()
	{
		SightModVisualControllers[] sightModVisualControllers_ = this.SightModVisualControllers_0;
		for (int i = 0; i < sightModVisualControllers_.Length; i++)
		{
			sightModVisualControllers_[i].UpdateSightMode(false);
		}
	}

	// Token: 0x0600BE6D RID: 48749 RVA: 0x001F64EF File Offset: 0x001F46EF
	public void method_5()
	{
		this.HandsControllerClass.BundleAnimationBones.ProceduralWeaponAnimation.ObservedCalibration();
	}

	// Token: 0x0600BE6E RID: 48750 RVA: 0x00535CF8 File Offset: 0x00533EF8
	public override Task Execute(ICommandMessage command)
	{
		GClass2886 gclass = command as GClass2886;
		if (gclass != null)
		{
			return this.method_11(gclass);
		}
		GClass2883 gclass2 = command as GClass2883;
		if (gclass2 != null)
		{
			return this.method_12(gclass2);
		}
		GClass2862 gclass3 = command as GClass2862;
		if (gclass3 != null)
		{
			return this.method_14(gclass3);
		}
		GClass2857 gclass4 = command as GClass2857;
		if (gclass4 != null)
		{
			return this.method_15(gclass4);
		}
		GClass2809 gclass5 = command as GClass2809;
		if (gclass5 != null)
		{
			return this.method_19(gclass5);
		}
		GClass2876 gclass6 = command as GClass2876;
		if (gclass6 != null)
		{
			return this.method_20(gclass6);
		}
		GClass2884 gclass7 = command as GClass2884;
		if (gclass7 != null)
		{
			return this.method_13(gclass7);
		}
		GClass2874 gclass8 = command as GClass2874;
		if (gclass8 != null)
		{
			return this.method_23(gclass8);
		}
		GClass2867 gclass9 = command as GClass2867;
		if (gclass9 != null)
		{
			return this.method_24(gclass9);
		}
		GClass2866 gclass10 = command as GClass2866;
		if (gclass10 != null)
		{
			return this.method_28(gclass10);
		}
		GClass2870 gclass11 = command as GClass2870;
		if (gclass11 != null)
		{
			return this.method_31(gclass11);
		}
		GClass2880 gclass12 = command as GClass2880;
		if (gclass12 != null)
		{
			return this.method_32(gclass12);
		}
		GClass2860 gclass13 = command as GClass2860;
		if (gclass13 != null)
		{
			return this.method_27(gclass13);
		}
		GClass2859 gclass14 = command as GClass2859;
		if (gclass14 != null)
		{
			return this.method_30(gclass14);
		}
		GClass2877 gclass15 = command as GClass2877;
		if (gclass15 != null)
		{
			return this.method_36(gclass15);
		}
		GClass2875 gclass16 = command as GClass2875;
		if (gclass16 != null)
		{
			return this.method_37(gclass16);
		}
		GClass2881 gclass17 = command as GClass2881;
		if (gclass17 != null)
		{
			return this.method_38(gclass17);
		}
		GClass2858 gclass18 = command as GClass2858;
		if (gclass18 != null)
		{
			return this.method_39(gclass18);
		}
		GClass2887 gclass19 = command as GClass2887;
		if (gclass19 != null)
		{
			return this.method_40(gclass19);
		}
		GClass2863 gclass20 = command as GClass2863;
		if (gclass20 != null)
		{
			return this.method_33(gclass20);
		}
		GClass2842 gclass21 = command as GClass2842;
		if (gclass21 != null)
		{
			return this.method_34(gclass21);
		}
		GClass2828 gclass22 = command as GClass2828;
		if (gclass22 != null)
		{
			return this.method_35(gclass22);
		}
		GClass2812 gclass23 = command as GClass2812;
		if (gclass23 != null)
		{
			return this.method_41(gclass23);
		}
		GClass2864 gclass24 = command as GClass2864;
		if (gclass24 != null)
		{
			return this.method_42(gclass24);
		}
		GClass2872 gclass25 = command as GClass2872;
		if (gclass25 != null)
		{
			return this.method_43(gclass25);
		}
		GClass2869 gclass26 = command as GClass2869;
		if (gclass26 != null)
		{
			return this.method_18(gclass26);
		}
		GClass2889 gclass27 = command as GClass2889;
		if (gclass27 != null)
		{
			return this.method_8(gclass27);
		}
		GClass2891 gclass28 = command as GClass2891;
		if (gclass28 != null)
		{
			return this.method_7(gclass28);
		}
		GClass2890 gclass29 = command as GClass2890;
		if (gclass29 != null)
		{
			return this.method_6(gclass29);
		}
		GClass2868 gclass30 = command as GClass2868;
		if (gclass30 != null)
		{
			return this.method_25(gclass30);
		}
		GClass2861 gclass31 = command as GClass2861;
		if (gclass31 != null)
		{
			return this.method_26(gclass31);
		}
		GClass2878 gclass32 = command as GClass2878;
		if (gclass32 != null)
		{
			return this.method_21(gclass32);
		}
		GClass2885 gclass33 = command as GClass2885;
		if (gclass33 != null)
		{
			return this.method_22(gclass33);
		}
		GClass2879 gclass34 = command as GClass2879;
		if (gclass34 != null)
		{
			return this.method_10(gclass34);
		}
		GClass2855 gclass35 = command as GClass2855;
		if (gclass35 != null)
		{
			return this.method_29(gclass35);
		}
		return Task.CompletedTask;
	}

	// Token: 0x0600BE6F RID: 48751 RVA: 0x00535FE0 File Offset: 0x005341E0
	public Task method_6(GClass2890 command)
	{
		FirearmHandsControllerClass.Struct827 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct827>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE70 RID: 48752 RVA: 0x0053602C File Offset: 0x0053422C
	public Task method_7(GClass2891 command)
	{
		FirearmHandsControllerClass.Struct828 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct828>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE71 RID: 48753 RVA: 0x00536078 File Offset: 0x00534278
	public Task method_8(GClass2889 command)
	{
		FirearmHandsControllerClass.Struct829 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct829>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE72 RID: 48754 RVA: 0x005360C4 File Offset: 0x005342C4
	public void method_9(bool val)
	{
		this.WeaponPrefab_1.Animator.enabled = val;
		if (val)
		{
			this.WeaponPrefab_1.FirearmsAnimator.AddEventsConsumer(this.FirearmAnimationHandsController_0);
			this.FirearmAnimationHandsController_0.SetHandsAnimator(this.WeaponPrefab_1.FirearmsAnimator);
			this.FirearmAnimationHandsController_0.AnimationEventsEmitter = this.WeaponPrefab_1.AnimationEventsEmitter;
			this.WeaponPrefab_1.FirearmsAnimator.SetActiveParam(true, true);
			return;
		}
		this.WeaponPrefab_1.FirearmsAnimator.RemoveEventsConsumer(this.FirearmAnimationHandsController_0);
		this.FirearmAnimationHandsController_0.SetHandsAnimator(this.WeaponPrefab_0.FirearmsAnimator);
		this.FirearmAnimationHandsController_0.AnimationEventsEmitter = this.WeaponPrefab_0.AnimationEventsEmitter;
	}

	// Token: 0x0600BE73 RID: 48755 RVA: 0x0053617C File Offset: 0x0053437C
	public Task method_10(GClass2879 command)
	{
		FirearmHandsControllerClass.Struct830 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct830>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE74 RID: 48756 RVA: 0x005361C8 File Offset: 0x005343C8
	public Task method_11(GClass2886 command)
	{
		FirearmHandsControllerClass.Struct831 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct831>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE75 RID: 48757 RVA: 0x00536214 File Offset: 0x00534414
	public Task method_12(GClass2883 command)
	{
		FirearmHandsControllerClass.Struct832 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct832>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE76 RID: 48758 RVA: 0x00536260 File Offset: 0x00534460
	public Task method_13(GClass2884 command)
	{
		FirearmHandsControllerClass.Struct833 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct833>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE77 RID: 48759 RVA: 0x005362AC File Offset: 0x005344AC
	public Task method_14(GClass2862 command)
	{
		FirearmHandsControllerClass.Struct834 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct834>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE78 RID: 48760 RVA: 0x005362F8 File Offset: 0x005344F8
	public Task method_15(GClass2857 command)
	{
		FirearmHandsControllerClass.Struct835 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct835>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE79 RID: 48761 RVA: 0x001F6506 File Offset: 0x001F4706
	public void method_16(Weapon.EFireMode fireMode)
	{
		if (fireMode == Weapon.EFireMode.single)
		{
			base.FirearmsAnimator.HammerArmed();
			base.FirearmsAnimator.SetDoubleAction(0f);
			this.Weapon_0.CylinderHammerClosed = false;
		}
	}

	// Token: 0x0600BE7A RID: 48762 RVA: 0x001F6533 File Offset: 0x001F4733
	public void method_17(Weapon.EFireMode fireMode)
	{
		if (this.Weapon_0 is RevolverItemClass)
		{
			this.method_16(fireMode);
		}
		this.Weapon_0.FireMode.SetFireMode(fireMode);
		base.FirearmsAnimator.SetFireMode(fireMode, false);
	}

	// Token: 0x0600BE7B RID: 48763 RVA: 0x00536344 File Offset: 0x00534544
	public Task method_18(GClass2869 command)
	{
		FirearmHandsControllerClass.Struct836 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct836>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE7C RID: 48764 RVA: 0x00536390 File Offset: 0x00534590
	public Task method_19(GClass2809 command)
	{
		FirearmHandsControllerClass.Struct837 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct837>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE7D RID: 48765 RVA: 0x005363DC File Offset: 0x005345DC
	public Task method_20(GClass2876 command)
	{
		FirearmHandsControllerClass.Struct838 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct838>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE7E RID: 48766 RVA: 0x00536428 File Offset: 0x00534628
	public Task method_21(GClass2878 command)
	{
		FirearmHandsControllerClass.Struct839 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct839>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE7F RID: 48767 RVA: 0x00536474 File Offset: 0x00534674
	public Task method_22(GClass2885 command)
	{
		FirearmHandsControllerClass.Struct840 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct840>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE80 RID: 48768 RVA: 0x005364C0 File Offset: 0x005346C0
	public Task method_23(GClass2874 command)
	{
		FirearmHandsControllerClass.Struct841 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct841>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE81 RID: 48769 RVA: 0x0053650C File Offset: 0x0053470C
	public Task method_24(GClass2867 command)
	{
		FirearmHandsControllerClass.Struct842 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct842>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE82 RID: 48770 RVA: 0x00536558 File Offset: 0x00534758
	public Task method_25(GClass2868 command)
	{
		FirearmHandsControllerClass.Struct843 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct843>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE83 RID: 48771 RVA: 0x005365A4 File Offset: 0x005347A4
	public Task method_26(GClass2861 command)
	{
		FirearmHandsControllerClass.Struct844 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct844>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE84 RID: 48772 RVA: 0x005365F0 File Offset: 0x005347F0
	public Task method_27(GClass2860 command)
	{
		FirearmHandsControllerClass.Struct845 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct845>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE85 RID: 48773 RVA: 0x0053663C File Offset: 0x0053483C
	public Task method_28(GClass2866 command)
	{
		FirearmHandsControllerClass.Struct846 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct846>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE86 RID: 48774 RVA: 0x00536688 File Offset: 0x00534888
	public Task method_29(GClass2855 command)
	{
		FirearmHandsControllerClass.Struct847 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct847>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE87 RID: 48775 RVA: 0x005366D4 File Offset: 0x005348D4
	public Task method_30(GClass2859 command)
	{
		FirearmHandsControllerClass.Struct848 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct848>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE88 RID: 48776 RVA: 0x00536720 File Offset: 0x00534920
	public Task method_31(GClass2870 command)
	{
		FirearmHandsControllerClass.Struct849 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct849>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE89 RID: 48777 RVA: 0x0053676C File Offset: 0x0053496C
	public Task method_32(GClass2880 command)
	{
		FirearmHandsControllerClass.Struct850 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct850>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE8A RID: 48778 RVA: 0x005367B8 File Offset: 0x005349B8
	public Task method_33(GClass2863 command)
	{
		FirearmHandsControllerClass.Struct851 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct851>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE8B RID: 48779 RVA: 0x00536804 File Offset: 0x00534A04
	public Task method_34(GClass2842 command)
	{
		FirearmHandsControllerClass.Struct852 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct852>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE8C RID: 48780 RVA: 0x00536850 File Offset: 0x00534A50
	public Task method_35(GClass2828 command)
	{
		FirearmHandsControllerClass.Struct853 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct853>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE8D RID: 48781 RVA: 0x0053689C File Offset: 0x00534A9C
	public Task method_36(GClass2877 command)
	{
		FirearmHandsControllerClass.Struct854 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct854>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE8E RID: 48782 RVA: 0x005368E8 File Offset: 0x00534AE8
	public Task method_37(GClass2875 command)
	{
		FirearmHandsControllerClass.Struct855 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct855>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE8F RID: 48783 RVA: 0x00536934 File Offset: 0x00534B34
	public Task method_38(GClass2881 command)
	{
		FirearmHandsControllerClass.Struct856 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct856>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE90 RID: 48784 RVA: 0x00536978 File Offset: 0x00534B78
	public Task method_39(GClass2858 command)
	{
		this.FirearmAnimationHandsController_0.HandsAnimator.SetCamoraIndex(command.CamoraIndex);
		this.FirearmAnimationHandsController_0.HandsAnimator.SetDoubleAction(Convert.ToSingle(command.HammerClosed));
		this.Weapon_0.CylinderHammerClosed = command.HammerClosed;
		base.FirearmsAnimator.SetHammerArmed(!this.Weapon_0.CylinderHammerClosed);
		return Task.CompletedTask;
	}

	// Token: 0x0600BE91 RID: 48785 RVA: 0x005369E8 File Offset: 0x00534BE8
	public Task method_40(GClass2887 command)
	{
		FirearmHandsControllerClass.Struct857 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct857>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE92 RID: 48786 RVA: 0x00536A34 File Offset: 0x00534C34
	public Task method_41(GClass2812 command)
	{
		FirearmHandsControllerClass.Struct858 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct858>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE93 RID: 48787 RVA: 0x00536A80 File Offset: 0x00534C80
	public Task method_42(GClass2864 command)
	{
		FirearmHandsControllerClass.Struct859 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct859>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE94 RID: 48788 RVA: 0x00536ACC File Offset: 0x00534CCC
	public Task method_43(GClass2872 command)
	{
		FirearmHandsControllerClass.Struct860 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.FirearmHandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FirearmHandsControllerClass.Struct860>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE95 RID: 48789 RVA: 0x001F6567 File Offset: 0x001F4767
	public override void Destroy()
	{
		base.FirearmsAnimator.SetBoltCatch(false);
		base.Destroy();
	}

	// Token: 0x0600BE96 RID: 48790 RVA: 0x001F657B File Offset: 0x001F477B
	[CompilerGenerated]
	public void method_44(Task _)
	{
		this.WeaponManagerClass.RemoveShellInWeapon(0);
		this.WeaponManagerClass.DestroyPatronInWeapon(0);
	}

	// Token: 0x0600BE97 RID: 48791 RVA: 0x001F6596 File Offset: 0x001F4796
	[CompilerGenerated]
	public void method_45(Task _)
	{
		this.WeaponManagerClass_1.StartSpawnShell(this.HandsControllerClass.PlayerView.Velocity * 0.66f, 0);
	}

	// Token: 0x040097C3 RID: 38851
	[NonSerialized]
	public FirearmAnimationHandsController FirearmAnimationHandsController_0;

	// Token: 0x040097C4 RID: 38852
	[NonSerialized]
	public new HandsControllerClass HandsControllerClass;

	// Token: 0x040097C5 RID: 38853
	[NonSerialized]
	public Dictionary<string, LightComponent> Dictionary_0 = new Dictionary<string, LightComponent>();

	// Token: 0x040097C6 RID: 38854
	[NonSerialized]
	public Dictionary<string, SightComponent> Dictionary_1 = new Dictionary<string, SightComponent>();

	// Token: 0x040097C7 RID: 38855
	[NonSerialized]
	public TacticalComboVisualController[] TacticalComboVisualController_0;

	// Token: 0x040097C8 RID: 38856
	[NonSerialized]
	public SightModVisualControllers[] SightModVisualControllers_0;

	// Token: 0x040097C9 RID: 38857
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040097CA RID: 38858
	[NonSerialized]
	public Weapon Weapon_0;

	// Token: 0x040097CB RID: 38859
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_0;

	// Token: 0x040097CC RID: 38860
	[NonSerialized]
	public LauncherItemClass LauncherItemClass;

	// Token: 0x040097CD RID: 38861
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_1;

	// Token: 0x040097CE RID: 38862
	[NonSerialized]
	public BifacialTransform BifacialTransform_0 = new BifacialTransform();

	// Token: 0x040097CF RID: 38863
	[NonSerialized]
	public WeaponManagerClass WeaponManagerClass;

	// Token: 0x040097D0 RID: 38864
	[NonSerialized]
	public WeaponManagerClass WeaponManagerClass_1;

	// Token: 0x02002F63 RID: 12131
	[CompilerGenerated]
	public class Class2175
	{
		// Token: 0x060138FE RID: 80126 RVA: 0x0024C6D4 File Offset: 0x0024A8D4
		public void method_0(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass.StartSpawnShell(this.FirearmHandsControllerClass.HandsControllerClass.PlayerView.Velocity * 0.66f, 0);
		}

		// Token: 0x060138FF RID: 80127 RVA: 0x006CFD7C File Offset: 0x006CDF7C
		public void method_1(Task _)
		{
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(new MongoID?(this.command.AmmoToLoad));
			this.FirearmHandsControllerClass.WeaponManagerClass.SetRoundIntoWeapon(ammo, 0);
		}

		// Token: 0x0401055E RID: 66910
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x0401055F RID: 66911
		public GClass2891 command;
	}

	// Token: 0x02002F64 RID: 12132
	[CompilerGenerated]
	public class Class2176
	{
		// Token: 0x06013901 RID: 80129 RVA: 0x0024C70E File Offset: 0x0024A90E
		public void method_0(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.StartSpawnAllShells(this.FirearmHandsControllerClass.HandsControllerClass.PlayerView.Velocity * 0.66f);
		}

		// Token: 0x06013902 RID: 80130 RVA: 0x006CFDB4 File Offset: 0x006CDFB4
		public void method_1(Task _)
		{
			for (int i = 0; i < this.command.AmmoToLoad.Length; i++)
			{
				if (this.command.AmmoToLoad[i] != null)
				{
					this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(HandsControllerClass.CreateAmmo(new MongoID?(this.command.AmmoToLoad[i].Value)), i);
				}
			}
		}

		// Token: 0x04010560 RID: 66912
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010561 RID: 66913
		public GClass2879 command;
	}

	// Token: 0x02002F65 RID: 12133
	[CompilerGenerated]
	public class Class2177
	{
		// Token: 0x06013904 RID: 80132 RVA: 0x006CFE24 File Offset: 0x006CE024
		public void method_0(Task _)
		{
			if (this.ammoToUnload != null)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.DestroyPatronInWeapon(0);
				return;
			}
			if (this.shellToUnload != null)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.StartSpawnShell(this.FirearmHandsControllerClass.HandsControllerClass.PlayerView.Velocity, 0);
			}
		}

		// Token: 0x06013905 RID: 80133 RVA: 0x006CFE7C File Offset: 0x006CE07C
		public void method_1(Task _)
		{
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(new MongoID?(this.command.AmmoToLoad));
			this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(ammo, 0);
		}

		// Token: 0x04010562 RID: 66914
		public AmmoItemClass ammoToUnload;

		// Token: 0x04010563 RID: 66915
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010564 RID: 66916
		public AmmoItemClass shellToUnload;

		// Token: 0x04010565 RID: 66917
		public GClass2886 command;
	}

	// Token: 0x02002F66 RID: 12134
	[CompilerGenerated]
	public class Class2178
	{
		// Token: 0x06013907 RID: 80135 RVA: 0x0024C74F File Offset: 0x0024A94F
		public bool method_0(Slot s)
		{
			return s.FullId == this.command.SlotModeID;
		}

		// Token: 0x06013908 RID: 80136 RVA: 0x006CFEB4 File Offset: 0x006CE0B4
		public void method_1(Task _)
		{
			this.FirearmHandsControllerClass.HandsControllerClass.SetupMod(this.slot, this.item, this.FirearmHandsControllerClass.HandsControllerClass.PlayerView);
			MagazineItemClass magazineItemClass = this.item as MagazineItemClass;
			if (magazineItemClass != null && magazineItemClass.IsMagazineWithBelt)
			{
				this.FirearmHandsControllerClass.WeaponPrefab_0.UpdateAnimatorHierarchy();
				this.FirearmHandsControllerClass.FirearmsAnimator.SetBipod(this.FirearmHandsControllerClass.HandsControllerClass.BundleAnimationBones.ProceduralWeaponAnimation.IsBipodUsed);
			}
		}

		// Token: 0x06013909 RID: 80137 RVA: 0x0024C767 File Offset: 0x0024A967
		public void method_2(Task _)
		{
			this.removeItem();
		}

		// Token: 0x04010566 RID: 66918
		public GClass2876 command;

		// Token: 0x04010567 RID: 66919
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010568 RID: 66920
		public Slot slot;

		// Token: 0x04010569 RID: 66921
		public Item item;

		// Token: 0x0401056A RID: 66922
		public Action removeItem;
	}

	// Token: 0x02002F67 RID: 12135
	[CompilerGenerated]
	public class Class2179
	{
		// Token: 0x0601390B RID: 80139 RVA: 0x0024C77C File Offset: 0x0024A97C
		public void method_0(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.RemoveShellInWeapon(0);
		}

		// Token: 0x0601390C RID: 80140 RVA: 0x0024C78F File Offset: 0x0024A98F
		public void method_1(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.DestroyPatronInWeapon(0);
		}

		// Token: 0x0601390D RID: 80141 RVA: 0x0024C7A3 File Offset: 0x0024A9A3
		public void method_2(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(this.ammoToLoad, 0);
		}

		// Token: 0x0401056B RID: 66923
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x0401056C RID: 66924
		public AmmoItemClass ammoToLoad;
	}

	// Token: 0x02002F68 RID: 12136
	[CompilerGenerated]
	public class Class2180
	{
		// Token: 0x0601390F RID: 80143 RVA: 0x006CFF40 File Offset: 0x006CE140
		public void method_0(Task _)
		{
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(new MongoID?(this.command.AmmoTemplate));
			this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(ammo, this.command.ChamberIndex);
		}

		// Token: 0x06013910 RID: 80144 RVA: 0x0024C7C4 File Offset: 0x0024A9C4
		public void method_1(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.RemoveAllShells();
		}

		// Token: 0x0401056D RID: 66925
		public GClass2867 command;

		// Token: 0x0401056E RID: 66926
		public FirearmHandsControllerClass FirearmHandsControllerClass;
	}

	// Token: 0x02002F69 RID: 12137
	[CompilerGenerated]
	public class Class2181
	{
		// Token: 0x06013912 RID: 80146 RVA: 0x0024C7DE File Offset: 0x0024A9DE
		public void method_0(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass.StartSpawnShell(this.FirearmHandsControllerClass.HandsControllerClass.PlayerView.Velocity * 0.66f, 0);
		}

		// Token: 0x06013913 RID: 80147 RVA: 0x006CFF80 File Offset: 0x006CE180
		public void method_1(Task _)
		{
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(new MongoID?(this.command.AmmoToLoad));
			this.FirearmHandsControllerClass.WeaponManagerClass.SetRoundIntoWeapon(ammo, 0);
		}

		// Token: 0x0401056F RID: 66927
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010570 RID: 66928
		public GClass2868 command;
	}

	// Token: 0x02002F6A RID: 12138
	[CompilerGenerated]
	public class Class2182
	{
		// Token: 0x06013915 RID: 80149 RVA: 0x006CFFB8 File Offset: 0x006CE1B8
		public void method_0(Task _)
		{
			if (this.FirearmHandsControllerClass.WeaponManagerClass_1.HasPatronInWeapon(this.command.ChamberIndex))
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.RemoveShellInWeapon(0);
				this.FirearmHandsControllerClass.WeaponManagerClass_1.DestroyPatronInWeapon(this.command.ChamberIndex);
			}
		}

		// Token: 0x04010571 RID: 66929
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010572 RID: 66930
		public GClass2860 command;
	}

	// Token: 0x02002F6B RID: 12139
	[CompilerGenerated]
	public class Class2183
	{
		// Token: 0x06013917 RID: 80151 RVA: 0x006D0010 File Offset: 0x006CE210
		public void method_0(Task _)
		{
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(new MongoID?(this.command.AmmoToLoad));
			this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(ammo, this.command.CamoraIndex);
		}

		// Token: 0x04010573 RID: 66931
		public GClass2866 command;

		// Token: 0x04010574 RID: 66932
		public FirearmHandsControllerClass FirearmHandsControllerClass;
	}

	// Token: 0x02002F6C RID: 12140
	[CompilerGenerated]
	public class Class2184
	{
		// Token: 0x06013919 RID: 80153 RVA: 0x0024C828 File Offset: 0x0024AA28
		public void method_0(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.DestroyPatronInWeapon(this.command.CamoraIndex);
		}

		// Token: 0x04010575 RID: 66933
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010576 RID: 66934
		public GClass2859 command;
	}

	// Token: 0x02002F6D RID: 12141
	[CompilerGenerated]
	public class Class2185
	{
		// Token: 0x0601391B RID: 80155 RVA: 0x006D0050 File Offset: 0x006CE250
		public void method_0(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.StartSpawnShell(this.FirearmHandsControllerClass.HandsControllerClass.PlayerView.Velocity * 0.66f, 0);
			if (this.command.MalfunctionedAmmo == null)
			{
				return;
			}
			AmmoItemClass ammoItemClass = HandsControllerClass.CreateAmmo(this.command.MalfunctionedAmmo);
			if (ammoItemClass != null)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(ammoItemClass, 0);
				this.FirearmHandsControllerClass.WeaponManagerClass_1.MoveAmmoFromChamberToShellPort(false, 0);
			}
		}

		// Token: 0x0601391C RID: 80156 RVA: 0x0024C84E File Offset: 0x0024AA4E
		public void method_1(Task _)
		{
			this.FirearmHandsControllerClass.WeaponManagerClass_1.SetupPatronInWeaponForJam(0);
		}

		// Token: 0x04010577 RID: 66935
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x04010578 RID: 66936
		public GClass2870 command;
	}

	// Token: 0x02002F6E RID: 12142
	[CompilerGenerated]
	public class Class2186
	{
		// Token: 0x0601391E RID: 80158 RVA: 0x006D00D8 File Offset: 0x006CE2D8
		public void method_0(Task _)
		{
			if (this.command.MalfunctionState == Weapon.EMalfunctionState.Jam)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.SetupPatronInWeaponForJam(0);
				return;
			}
			if (this.command.MalfunctionState == Weapon.EMalfunctionState.Feed)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.RemoveShellInWeapon(0);
			}
			if (this.command.AmmoToFire == null)
			{
				return;
			}
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(this.command.AmmoToFire);
			this.FirearmHandsControllerClass.WeaponManagerClass_1.CreatePatronInShellPort(ammo, 0);
		}

		// Token: 0x0601391F RID: 80159 RVA: 0x006D015C File Offset: 0x006CE35C
		public void method_1(Task _)
		{
			switch (this.command.MalfunctionState)
			{
			case Weapon.EMalfunctionState.Misfire:
			case Weapon.EMalfunctionState.HardSlide:
			case Weapon.EMalfunctionState.SoftSlide:
				this.FirearmHandsControllerClass.WeaponManagerClass_1.StartSpawnMisfiredCartridge(this.FirearmHandsControllerClass.HandsControllerClass.PlayerView.Velocity);
				break;
			case Weapon.EMalfunctionState.Jam:
				this.FirearmHandsControllerClass.WeaponManagerClass_1.SpawnShellAfterJam(0);
				return;
			case Weapon.EMalfunctionState.Feed:
				break;
			default:
				return;
			}
		}

		// Token: 0x06013920 RID: 80160 RVA: 0x006D01CC File Offset: 0x006CE3CC
		public void method_2(Task _)
		{
			if (this.command.AmmoToLoadAfterRepair == null)
			{
				return;
			}
			if (this.command.MalfunctionState == Weapon.EMalfunctionState.Feed)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.RemoveAllShells();
			}
			AmmoItemClass ammo = HandsControllerClass.CreateAmmo(this.command.AmmoToLoadAfterRepair);
			this.FirearmHandsControllerClass.WeaponManagerClass_1.SetRoundIntoWeapon(ammo, 0);
		}

		// Token: 0x06013921 RID: 80161 RVA: 0x0024C869 File Offset: 0x0024AA69
		public void method_3(Task _)
		{
			if (this.command.AmmoToLoadAfterRepair != null)
			{
				this.FirearmHandsControllerClass.WeaponManagerClass_1.DestroyPatronInWeapon(0);
			}
		}

		// Token: 0x04010579 RID: 66937
		public GClass2880 command;

		// Token: 0x0401057A RID: 66938
		public FirearmHandsControllerClass FirearmHandsControllerClass;
	}

	// Token: 0x02002F6F RID: 12143
	[CompilerGenerated]
	public class Class2187
	{
		// Token: 0x06013923 RID: 80163 RVA: 0x0024C897 File Offset: 0x0024AA97
		public bool method_0(Slot s)
		{
			return s.FullId == this.command.SlotModeID;
		}

		// Token: 0x06013924 RID: 80164 RVA: 0x006D0230 File Offset: 0x006CE430
		public void method_1(Task _)
		{
			this.FirearmHandsControllerClass.HandsControllerClass.SetupMod(this.slot, this.item, this.FirearmHandsControllerClass.HandsControllerClass.PlayerView);
			MagazineItemClass magazineItemClass = this.item as MagazineItemClass;
			if (magazineItemClass != null && magazineItemClass.IsMagazineWithBelt)
			{
				this.FirearmHandsControllerClass.WeaponPrefab_0.UpdateAnimatorHierarchy();
				this.FirearmHandsControllerClass.FirearmsAnimator.SetBipod(this.FirearmHandsControllerClass.HandsControllerClass.BundleAnimationBones.ProceduralWeaponAnimation.IsBipodUsed);
			}
		}

		// Token: 0x0401057B RID: 66939
		public GClass2864 command;

		// Token: 0x0401057C RID: 66940
		public FirearmHandsControllerClass FirearmHandsControllerClass;

		// Token: 0x0401057D RID: 66941
		public Slot slot;

		// Token: 0x0401057E RID: 66942
		public Item item;
	}

	// Token: 0x02002F70 RID: 12144
	[CompilerGenerated]
	public class Class2188
	{
		// Token: 0x06013926 RID: 80166 RVA: 0x0024C8B7 File Offset: 0x0024AAB7
		public bool method_0(Slot s)
		{
			return s.FullId == this.command.SlotModeID;
		}

		// Token: 0x06013927 RID: 80167 RVA: 0x0024C8CF File Offset: 0x0024AACF
		public void method_1(Task _)
		{
			this.removeItem();
		}

		// Token: 0x0401057F RID: 66943
		public GClass2872 command;

		// Token: 0x04010580 RID: 66944
		public Action removeItem;
	}
}
