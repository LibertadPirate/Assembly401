using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Health
{
	// Token: 0x02002062 RID: 8290
	public class HealthParametersPanel : UIElement
	{
		// Token: 0x060101E7 RID: 66023 RVA: 0x00614CE4 File Offset: 0x00612EE4
		public void Show(GInterface381 baseHealthController, Inventory inventory, SkillManager skills)
		{
			base.ShowGameObject();
			this.ginterface381_0 = baseHealthController;
			this.ihealthController_0 = (baseHealthController as IHealthController);
			this.inventory_0 = inventory;
			this.skillManager_0 = skills;
			if (this.inventory_0 != null)
			{
				this.UI.BindEvent(this.inventory_0.OnWeightUpdated, new Action(this.method_1));
			}
			SkillManager skillManager = this.skillManager_0;
			if (((skillManager != null) ? skillManager.Strength : null) != null)
			{
				this.UI.BindEvent(this.skillManager_0.Strength.OnLevelUp, new Action(this.method_1));
			}
			if (this.ihealthController_0 != null)
			{
				this.ihealthController_0.EffectStartedEvent += this.method_2;
				this.ihealthController_0.EffectResidualEvent += this.method_2;
				this.UI.AddDisposable(new Action(this.method_3));
				this.UI.AddDisposable(new Action(this.method_4));
			}
			this.method_0();
		}

		// Token: 0x060101E8 RID: 66024 RVA: 0x00614DE8 File Offset: 0x00612FE8
		public void ShowSecondaryParameters(bool value)
		{
			if (this._temperature != null)
			{
				this._temperature.gameObject.SetActive(value);
			}
			if (this._poisoning != null)
			{
				this._poisoning.gameObject.SetActive(value);
			}
			if (this._radiation != null)
			{
				this._radiation.gameObject.SetActive(value);
			}
			if (this._bloodPressure != null)
			{
				this._bloodPressure.gameObject.SetActive(value);
			}
			if (this._energy != null)
			{
				this._energy.gameObject.SetActive(value);
			}
			if (this._hydration != null)
			{
				this._hydration.gameObject.SetActive(value);
			}
			if (this._weight != null)
			{
				this._weight.gameObject.SetActive(value);
			}
		}

		// Token: 0x060101E9 RID: 66025 RVA: 0x00614ED0 File Offset: 0x006130D0
		public void method_0()
		{
			ValueStruct bodyPartHealth = this.ginterface381_0.GetBodyPartHealth(EBodyPart.Common, true);
			this._overallHealth.SetParameterValue(bodyPartHealth, 10f, 0, false, this.ihealthController_0 == null);
			if (this.ihealthController_0 != null)
			{
				this._overallHealth.SetBuffValue(this.ihealthController_0.HealthRate, !bodyPartHealth.AtMaximum, true);
			}
			else
			{
				this._overallHealth.DisableBuff();
			}
			if (this._hydration != null)
			{
				this._hydration.SetParameterValue(this.ginterface381_0.Hydration, 10f, 0, false, this.ihealthController_0 == null);
				if (this.ihealthController_0 != null)
				{
					this._hydration.SetBuffValue(this.ihealthController_0.HydrationRate, !this.ginterface381_0.Hydration.AtMaximum, true);
				}
				else
				{
					this._hydration.DisableBuff();
				}
			}
			if (this._energy != null)
			{
				this._energy.SetParameterValue(this.ginterface381_0.Energy, 10f, 0, false, this.ihealthController_0 == null);
				if (this.ihealthController_0 != null)
				{
					this._energy.SetBuffValue(this.ihealthController_0.EnergyRate, !this.ginterface381_0.Energy.AtMaximum, true);
				}
				else
				{
					this._energy.DisableBuff();
				}
			}
			if (this._temperature != null)
			{
				this._temperature.SetParameterValue(this.ginterface381_0.Temperature, 10f, 1, false, this.ihealthController_0 == null);
				if (this.ihealthController_0 != null)
				{
					this._temperature.SetBuffValue(this.ihealthController_0.TemperatureRate, !this.ginterface381_0.Temperature.AtMaximum, false);
				}
				else
				{
					this._temperature.DisableBuff();
				}
			}
			if (this._poisoning != null)
			{
				this._poisoning.SetParameterValue(this.ginterface381_0.Poison, 100f, 0, true, this.ihealthController_0 == null);
			}
			if (this._radiation != null)
			{
				this._radiation.SetParameterValue(new ValueStruct
				{
					Current = 0f,
					Minimum = 0f,
					Maximum = 100f
				}, -1f, 0, false, false);
			}
		}

		// Token: 0x060101EA RID: 66026 RVA: 0x00615124 File Offset: 0x00613324
		public void Update()
		{
			if (this.ihealthController_0 == null)
			{
				return;
			}
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if ((utcNow - this.dateTime_0).TotalSeconds < 1.0)
			{
				return;
			}
			this.dateTime_0 = utcNow;
			this.method_0();
		}

		// Token: 0x060101EC RID: 66028 RVA: 0x00615170 File Offset: 0x00613370
		[CompilerGenerated]
		public void method_1()
		{
			float num = this.skillManager_0.StrengthBuffElite ? this.inventory_0.TotalWeightEliteSkill : this.inventory_0.TotalWeight;
			if (this._weight != null && this.ihealthController_0 != null)
			{
				float num2 = this.skillManager_0.CarryingWeightRelativeModifier * this.ihealthController_0.CarryingWeightRelativeModifier;
				float carryingWeightAbsoluteModifier = this.ihealthController_0.CarryingWeightAbsoluteModifier;
				float num3 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.LowerOverweightLimit * num2 + carryingWeightAbsoluteModifier;
				float num4 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.UpperOverweightLimit * num2 + carryingWeightAbsoluteModifier;
				this._weight.SetParameterValue(new ValueStruct
				{
					Current = num,
					Maximum = num4
				}, 0f, 1, false, false);
				this._weight.SetWarningColor(num > num3, num < num4);
			}
		}

		// Token: 0x060101ED RID: 66029 RVA: 0x00227300 File Offset: 0x00225500
		[CompilerGenerated]
		public void method_2(IEffect effect)
		{
			if (effect is GInterface375)
			{
				this.method_1();
			}
		}

		// Token: 0x060101EE RID: 66030 RVA: 0x00227310 File Offset: 0x00225510
		[CompilerGenerated]
		public void method_3()
		{
			this.ihealthController_0.EffectStartedEvent -= this.method_2;
		}

		// Token: 0x060101EF RID: 66031 RVA: 0x00227329 File Offset: 0x00225529
		[CompilerGenerated]
		public void method_4()
		{
			this.ihealthController_0.EffectResidualEvent -= this.method_2;
		}

		// Token: 0x0400C61D RID: 50717
		private const float float_0 = 1f;

		// Token: 0x0400C61E RID: 50718
		[SerializeField]
		private BuffableHealthParameterPanel _overallHealth;

		// Token: 0x0400C61F RID: 50719
		[SerializeField]
		private HealthParameterPanel _poisoning;

		// Token: 0x0400C620 RID: 50720
		[SerializeField]
		private HealthParameterPanel _radiation;

		// Token: 0x0400C621 RID: 50721
		[SerializeField]
		private HealthParameterPanel _bloodPressure;

		// Token: 0x0400C622 RID: 50722
		[SerializeField]
		private BuffableHealthParameterPanel _energy;

		// Token: 0x0400C623 RID: 50723
		[SerializeField]
		private BuffableHealthParameterPanel _hydration;

		// Token: 0x0400C624 RID: 50724
		[SerializeField]
		private BuffableHealthParameterPanel _temperature;

		// Token: 0x0400C625 RID: 50725
		[SerializeField]
		private HealthParameterPanel _weight;

		// Token: 0x0400C626 RID: 50726
		private GInterface381 ginterface381_0;

		// Token: 0x0400C627 RID: 50727
		[CanBeNull]
		private IHealthController ihealthController_0;

		// Token: 0x0400C628 RID: 50728
		private Inventory inventory_0;

		// Token: 0x0400C629 RID: 50729
		private SkillManager skillManager_0;

		// Token: 0x0400C62A RID: 50730
		private DateTime dateTime_0;
	}
}
