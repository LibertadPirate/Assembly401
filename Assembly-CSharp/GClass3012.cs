using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x02001877 RID: 6263
public class GClass3012 : NetworkHealthControllerAbstractClass
{
	// Token: 0x17001F4C RID: 8012
	// (get) Token: 0x0600C422 RID: 50210 RVA: 0x001F9604 File Offset: 0x001F7804
	public override Player Player
	{
		get
		{
			return this.ClientPlayer_0;
		}
	}

	// Token: 0x17001F4D RID: 8013
	// (get) Token: 0x0600C423 RID: 50211 RVA: 0x001F960C File Offset: 0x001F780C
	// (set) Token: 0x0600C424 RID: 50212 RVA: 0x001F9614 File Offset: 0x001F7814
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

	// Token: 0x0600C425 RID: 50213 RVA: 0x001F961D File Offset: 0x001F781D
	public GClass3012(byte[] serializedState, ClientPlayer player, InventoryController inventoryController, SkillManager skillManager) : base(serializedState, inventoryController, skillManager)
	{
		this.ClientPlayer_0 = player;
	}

	// Token: 0x0600C426 RID: 50214 RVA: 0x00548F54 File Offset: 0x00547154
	public override bool ApplyItem(Item item, GStruct382<EBodyPart> bodyParts, float? amount = null)
	{
		for (int i = 0; i < bodyParts.Length; i++)
		{
			if (!this.CanApplyItem(item, bodyParts[i]))
			{
				return false;
			}
		}
		foreach (KeyValuePair<string, ObservedPlayerView> keyValuePair in Singleton<GameWorld>.Instance.allObservedPlayersByID)
		{
			if (keyValuePair.Value.ObservedPlayerController.HealthController.HaveMedEffectWithID(item.Id))
			{
				return false;
			}
		}
		MedsItemClass medsItemClass = item as MedsItemClass;
		FoodDrinkItemClass foodDrinkItemClass = item as FoodDrinkItemClass;
		int randomAnimationVariant = item.GetRandomAnimationVariant();
		if (medsItemClass != null)
		{
			this.ClientPlayer_0.SetInHands(medsItemClass, bodyParts, randomAnimationVariant, new Callback<GInterface203>(GClass3012.Class2268.class2268_0.method_0));
		}
		else if (foodDrinkItemClass != null)
		{
			float amount2 = amount ?? (foodDrinkItemClass.FoodDrinkComponent.HpPercent / foodDrinkItemClass.FoodDrinkComponent.MaxResource);
			this.ClientPlayer_0.SetInHands(foodDrinkItemClass, amount2, randomAnimationVariant, new Callback<GInterface203>(GClass3012.Class2268.class2268_0.method_1));
		}
		return true;
	}

	// Token: 0x0600C427 RID: 50215 RVA: 0x001F9630 File Offset: 0x001F7830
	public override bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null)
	{
		return this.ApplyItem(item, new GStruct382<EBodyPart>(bodyPart), amount);
	}

	// Token: 0x0600C428 RID: 50216 RVA: 0x001F9640 File Offset: 0x001F7840
	public override void CancelApplyingItem()
	{
		this.ClientPlayer_0.WriteCancelApplyingItemPacket();
	}

	// Token: 0x0600C429 RID: 50217 RVA: 0x005490A0 File Offset: 0x005472A0
	public void PauseAllEffects()
	{
		GClass3012.Class2269 @class = new GClass3012.Class2269();
		@class.gclass3012_0 = this;
		@class.pausedEffects = new List<NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass>();
		@class.pausedEffectsInfo = new List<PausedEffectsStruct>();
		for (int i = this.List_1.Count - 1; i >= 0; i--)
		{
			@class.pausedEffects.Add(this.List_1[i]);
			PausedEffectsStruct item = this.Gclass835_0.Withdraw();
			item.SaveInfo(this.List_1[i].Id, this.List_1[i].HealthController, this.List_1[i].Type, this.List_1[i].BodyPart, this.List_1[i].Strength, this.List_1[i].CurrentStrength, this.List_1[i].DelayTime, this.List_1[i].StateTime, this.List_1[i].WorkStateTime, this.List_1[i].BuildUpTime, this.List_1[i].ResidueTime, this.List_1[i].State);
			base.method_0(this.List_1[i]);
			this.List_1[i].ForceRemove();
			@class.pausedEffectsInfo.Add(item);
		}
		this.Action_2 = new Action(@class.method_0);
	}

	// Token: 0x04009AD5 RID: 39637
	[NonSerialized]
	public ClientPlayer ClientPlayer_0;

	// Token: 0x020030C1 RID: 12481
	[CompilerGenerated]
	[Serializable]
	public class Class2268
	{
		// Token: 0x06013D83 RID: 81283 RVA: 0x0024F85D File Offset: 0x0024DA5D
		public void method_0(Result<GInterface203> hands)
		{
		}

		// Token: 0x06013D84 RID: 81284 RVA: 0x0024F85F File Offset: 0x0024DA5F
		public void method_1(Result<GInterface203> hands)
		{
		}

		// Token: 0x040108DE RID: 67806
		public static readonly GClass3012.Class2268 class2268_0 = new GClass3012.Class2268();

		// Token: 0x040108DF RID: 67807
		public static Callback<GInterface203> callback_0;

		// Token: 0x040108E0 RID: 67808
		public static Callback<GInterface203> callback_1;
	}

	// Token: 0x020030C2 RID: 12482
	[CompilerGenerated]
	public class Class2269
	{
		// Token: 0x06013D86 RID: 81286 RVA: 0x006DCE10 File Offset: 0x006DB010
		public void method_0()
		{
			for (int i = this.pausedEffects.Count - 1; i >= 0; i--)
			{
				this.pausedEffects[i].SetEffectInfo(this.pausedEffectsInfo[i].ID, this.pausedEffectsInfo[i].HealthController, this.pausedEffectsInfo[i].Type, this.pausedEffectsInfo[i].BodyPart, this.pausedEffectsInfo[i].Strength, this.pausedEffectsInfo[i].CurrentStrength, this.pausedEffectsInfo[i].DelayTime, this.pausedEffectsInfo[i].StateTime, this.pausedEffectsInfo[i].WorkStateTime, this.pausedEffectsInfo[i].BuildUpTime, this.pausedEffectsInfo[i].ResidueStateTime, this.pausedEffectsInfo[i].State);
				this.gclass3012_0.AddEffectToList(this.pausedEffects[i]);
				this.pausedEffects[i].UnPauseEffect();
				this.gclass3012_0.Gclass835_0.Return(this.pausedEffectsInfo[i]);
			}
		}

		// Token: 0x040108E1 RID: 67809
		public List<NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass> pausedEffects;

		// Token: 0x040108E2 RID: 67810
		public List<PausedEffectsStruct> pausedEffectsInfo;

		// Token: 0x040108E3 RID: 67811
		public GClass3012 gclass3012_0;
	}
}
