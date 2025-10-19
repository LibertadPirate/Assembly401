using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x02001876 RID: 6262
public class GClass3010 : ActiveHealthController
{
	// Token: 0x17001F4B RID: 8011
	// (get) Token: 0x0600C41A RID: 50202 RVA: 0x001F95AC File Offset: 0x001F77AC
	// (set) Token: 0x0600C41B RID: 50203 RVA: 0x001F95B4 File Offset: 0x001F77B4
	public override float StaminaCoeff
	{
		get
		{
			return base.StaminaCoeff;
		}
		set
		{
			base.StaminaCoeff = value;
		}
	}

	// Token: 0x0600C41C RID: 50204 RVA: 0x00548E10 File Offset: 0x00547010
	public GClass3010(Profile.ProfileHealthClass healthInfo, Player player, InventoryController inventoryController, SkillManager skillManager, bool aiHealth) : base(player, healthInfo, inventoryController, skillManager)
	{
		if (aiHealth)
		{
			this.Start();
			return;
		}
		base.AddEffect<ActiveHealthController.Existence>(EBodyPart.Head, null, null, null, null, null);
		base.TryApplyStartupBuff();
	}

	// Token: 0x0600C41D RID: 50205 RVA: 0x001F95BD File Offset: 0x001F77BD
	public void Start()
	{
		if (this.Bool_2)
		{
			return;
		}
		base.UpdateTime = EFTDateTimeClass.UtcNowUnixInt;
		this.Bool_2 = true;
	}

	// Token: 0x0600C41E RID: 50206 RVA: 0x001F95DA File Offset: 0x001F77DA
	public override void ManualEffectUpdate(ActiveHealthController.GClass3008 effect, float deltaTime)
	{
		if (this.Bool_2)
		{
			base.ManualEffectUpdate(effect, deltaTime);
		}
	}

	// Token: 0x0600C41F RID: 50207 RVA: 0x00548E68 File Offset: 0x00547068
	public override bool ApplyItem(Item item, GStruct382<EBodyPart> bodyParts, float? amount = null)
	{
		for (int i = 0; i < bodyParts.Length; i++)
		{
			if (!this.CanApplyItem(item, bodyParts[i]))
			{
				return false;
			}
		}
		int randomAnimationVariant = item.GetRandomAnimationVariant();
		MedsItemClass medsItemClass = item as MedsItemClass;
		if (medsItemClass != null)
		{
			this.Player.SetInHands(medsItemClass, bodyParts, randomAnimationVariant, new Callback<GInterface203>(GClass3010.Class2267.class2267_0.method_0));
			return true;
		}
		FoodDrinkItemClass foodDrinkItemClass = item as FoodDrinkItemClass;
		if (foodDrinkItemClass == null)
		{
			throw new ArgumentException("Item is neither Meds nor Food.");
		}
		float amount2 = amount ?? (foodDrinkItemClass.FoodDrinkComponent.HpPercent / foodDrinkItemClass.FoodDrinkComponent.MaxResource);
		this.Player.SetInHands(foodDrinkItemClass, amount2, randomAnimationVariant, new Callback<GInterface203>(GClass3010.Class2267.class2267_0.method_1));
		return true;
	}

	// Token: 0x0600C420 RID: 50208 RVA: 0x001F95EC File Offset: 0x001F77EC
	public override bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null)
	{
		return this.ApplyItem(item, new GStruct382<EBodyPart>(bodyPart), amount);
	}

	// Token: 0x0600C421 RID: 50209 RVA: 0x001F95FC File Offset: 0x001F77FC
	public override void CancelApplyingItem()
	{
		base.RemoveMedEffect();
	}

	// Token: 0x04009AD4 RID: 39636
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x020030C0 RID: 12480
	[CompilerGenerated]
	[Serializable]
	public class Class2267
	{
		// Token: 0x06013D7F RID: 81279 RVA: 0x0024F845 File Offset: 0x0024DA45
		public void method_0(Result<GInterface203> hands)
		{
		}

		// Token: 0x06013D80 RID: 81280 RVA: 0x0024F847 File Offset: 0x0024DA47
		public void method_1(Result<GInterface203> hands)
		{
		}

		// Token: 0x040108DB RID: 67803
		public static readonly GClass3010.Class2267 class2267_0 = new GClass3010.Class2267();

		// Token: 0x040108DC RID: 67804
		public static Callback<GInterface203> callback_0;

		// Token: 0x040108DD RID: 67805
		public static Callback<GInterface203> callback_1;
	}
}
