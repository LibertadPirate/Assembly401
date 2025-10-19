using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public class GClass299 : GClass177<GClass26>
{
	// Token: 0x06000A0E RID: 2574 RVA: 0x0017C414 File Offset: 0x0017A614
	public GClass299(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x0028F7E8 File Offset: 0x0028D9E8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.GetPlayer.Physical.Stamina.Current = 10000f;
		this.BotOwner_0.WeaponManager.Melee.SetDebugCombo(true);
		if (this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
		}
		this.method_0();
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x0028F85C File Offset: 0x0028DA5C
	public void method_0()
	{
		GClass299.Class120 @class = new GClass299.Class120();
		@class.gclass299_0 = this;
		if (this.Float_0 > Time.time)
		{
			return;
		}
		@class.weapons = this.BotOwner_0.WeaponManager;
		if (@class.weapons.IsMelee && @class.weapons.Melee.KnifeController != null)
		{
			this.Float_0 = float.MaxValue;
			IKnifeController knifeController = @class.weapons.Melee.KnifeController;
			knifeController.OnAttackEnd = (Action)Delegate.Combine(knifeController.OnAttackEnd, new Action(@class.method_1));
			IKnifeController knifeController2 = @class.weapons.Melee.KnifeController;
			knifeController2.ComboPlanning = (Action)Delegate.Combine(knifeController2.ComboPlanning, new Action(@class.method_0));
			@class.weapons.Melee.KnifeController.MakeKnifeKick();
		}
	}

	// Token: 0x0400085C RID: 2140
	[NonSerialized]
	public float Float_0;

	// Token: 0x02002223 RID: 8739
	[CompilerGenerated]
	public class Class120
	{
		// Token: 0x06010D8C RID: 69004 RVA: 0x00644740 File Offset: 0x00642940
		public void method_0()
		{
			IKnifeController knifeController = this.weapons.Melee.KnifeController;
			knifeController.ComboPlanning = (Action)Delegate.Remove(knifeController.ComboPlanning, new Action(this.method_0));
			if (UnityEngine.Random.Range(0, 100) > 50)
			{
				this.weapons.Melee.KnifeController.ContinueCombo();
				return;
			}
			this.weapons.Melee.KnifeController.BrakeCombo();
		}

		// Token: 0x06010D8D RID: 69005 RVA: 0x006447B8 File Offset: 0x006429B8
		public void method_1()
		{
			IKnifeController knifeController = this.weapons.Melee.KnifeController;
			knifeController.OnAttackEnd = (Action)Delegate.Remove(knifeController.OnAttackEnd, new Action(this.method_1));
			IKnifeController knifeController2 = this.weapons.Melee.KnifeController;
			knifeController2.ComboPlanning = (Action)Delegate.Remove(knifeController2.ComboPlanning, new Action(this.method_0));
			this.gclass299_0.Float_0 = Time.time + 2f;
		}

		// Token: 0x0400D009 RID: 53257
		public BotWeaponManager weapons;

		// Token: 0x0400D00A RID: 53258
		public GClass299 gclass299_0;
	}
}
