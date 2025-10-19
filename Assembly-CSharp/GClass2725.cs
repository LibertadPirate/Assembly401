using System;
using AnimationEventSystem;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.ItemInHandSubsystem;
using UnityEngine;

// Token: 0x02001679 RID: 5753
public class GClass2725 : ILeftHandController
{
	// Token: 0x0600B667 RID: 46695 RVA: 0x001F022B File Offset: 0x001EE42B
	public GClass2725(IAnimator animator, ILeftHandInteractionEvents events, Transform handBone)
	{
		this.Ianimator_0 = animator;
		this.IleftHandInteractionEvents_0 = events;
		this.Transform_0 = handBone;
		this.method_2();
	}

	// Token: 0x17001CF8 RID: 7416
	// (get) Token: 0x0600B668 RID: 46696 RVA: 0x001F024E File Offset: 0x001EE44E
	public bool IsUsing
	{
		get
		{
			return this.Bool_0 || this.Bool_1;
		}
	}

	// Token: 0x17001CF9 RID: 7417
	// (get) Token: 0x0600B669 RID: 46697 RVA: 0x001F0260 File Offset: 0x001EE460
	public bool InAction
	{
		get
		{
			return this.Bool_1;
		}
	}

	// Token: 0x0600B66A RID: 46698 RVA: 0x001F0268 File Offset: 0x001EE468
	public void ToggleHand(Item item)
	{
		if (this.Bool_0)
		{
			this.method_0(false);
			this.Bool_0 = false;
			return;
		}
		this.Item_0 = item;
		this.Bool_0 = true;
		this.method_0(true);
	}

	// Token: 0x0600B66B RID: 46699 RVA: 0x001F0296 File Offset: 0x001EE496
	public void RemoveItem(float speed = 1f)
	{
		if (this.Bool_0)
		{
			this.method_1(speed);
			this.method_0(false);
			this.Bool_0 = false;
			return;
		}
	}

	// Token: 0x0600B66C RID: 46700 RVA: 0x001F02B6 File Offset: 0x001EE4B6
	public void method_0(bool value)
	{
		this.Ianimator_0.SetBool(PlayerAnimator.USE_LEFT_HAND_BOOL_HASH, value);
	}

	// Token: 0x0600B66D RID: 46701 RVA: 0x001F02C9 File Offset: 0x001EE4C9
	public void method_1(float speed)
	{
		this.Ianimator_0.SetFloat(PlayerAnimator.REMOVE_LEFT_HAND_SPEED_FLOAT_HASH, speed);
	}

	// Token: 0x0600B66E RID: 46702 RVA: 0x005225CC File Offset: 0x005207CC
	public void method_2()
	{
		this.IleftHandInteractionEvents_0.OnTakeEvent += this.method_4;
		this.IleftHandInteractionEvents_0.OnRemoveEvent += this.method_5;
		this.IleftHandInteractionEvents_0.OnActionStartedEvent += this.method_6;
		this.IleftHandInteractionEvents_0.OnActionEndedEvent += this.method_7;
	}

	// Token: 0x0600B66F RID: 46703 RVA: 0x00522638 File Offset: 0x00520838
	public void method_3()
	{
		this.IleftHandInteractionEvents_0.OnTakeEvent -= this.method_4;
		this.IleftHandInteractionEvents_0.OnRemoveEvent -= this.method_5;
		this.IleftHandInteractionEvents_0.OnActionStartedEvent -= this.method_6;
		this.IleftHandInteractionEvents_0.OnActionEndedEvent -= this.method_7;
	}

	// Token: 0x0600B670 RID: 46704 RVA: 0x001F02DC File Offset: 0x001EE4DC
	public void method_4(IAnimatorEventParameter param)
	{
		this.method_8(this.Item_0);
		this.method_9();
	}

	// Token: 0x0600B671 RID: 46705 RVA: 0x001F02F0 File Offset: 0x001EE4F0
	public void method_5(IAnimatorEventParameter param)
	{
		this.method_10();
	}

	// Token: 0x0600B672 RID: 46706 RVA: 0x001F02F8 File Offset: 0x001EE4F8
	public void method_6(IAnimatorEventParameter param)
	{
		this.Bool_1 = true;
	}

	// Token: 0x0600B673 RID: 46707 RVA: 0x001F0301 File Offset: 0x001EE501
	public void method_7(IAnimatorEventParameter param)
	{
		this.Bool_1 = false;
	}

	// Token: 0x0600B674 RID: 46708 RVA: 0x001F030A File Offset: 0x001EE50A
	public void method_8(Item item)
	{
		this.Transform_1 = Singleton<PoolManagerClass>.Instance.CreateFromPool<Transform>(new ResourceKey
		{
			path = item.Prefab.path
		});
	}

	// Token: 0x0600B675 RID: 46709 RVA: 0x005226A4 File Offset: 0x005208A4
	public void method_9()
	{
		if (this.Transform_1 == null)
		{
			return;
		}
		this.Transform_1.transform.SetParent(this.Transform_0);
		this.Transform_1.gameObject.SetActive(true);
		this.Transform_1.localPosition = Vector3.zero;
		this.Transform_1.localRotation = Quaternion.identity;
	}

	// Token: 0x0600B676 RID: 46710 RVA: 0x001F0332 File Offset: 0x001EE532
	public void method_10()
	{
		if (this.Transform_1 == null)
		{
			return;
		}
		AssetPoolObject.ReturnToPool(this.Transform_1.gameObject, true);
		this.Transform_1 = null;
	}

	// Token: 0x0600B677 RID: 46711 RVA: 0x001F035B File Offset: 0x001EE55B
	public void Dispose()
	{
		this.method_3();
	}

	// Token: 0x0400928F RID: 37519
	[NonSerialized]
	public IAnimator Ianimator_0;

	// Token: 0x04009290 RID: 37520
	[NonSerialized]
	public ILeftHandInteractionEvents IleftHandInteractionEvents_0;

	// Token: 0x04009291 RID: 37521
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04009292 RID: 37522
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009293 RID: 37523
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x04009294 RID: 37524
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009295 RID: 37525
	[NonSerialized]
	public bool Bool_1;
}
