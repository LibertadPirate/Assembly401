using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x020013EB RID: 5099
public abstract class GClass2447
{
	// Token: 0x17001863 RID: 6243
	// (get) Token: 0x0600A3F7 RID: 41975 RVA: 0x001E4D75 File Offset: 0x001E2F75
	// (set) Token: 0x0600A3F8 RID: 41976 RVA: 0x001E4D7D File Offset: 0x001E2F7D
	public InventoryController InventoryController_0 { get; set; }

	// Token: 0x17001864 RID: 6244
	// (get) Token: 0x0600A3F9 RID: 41977 RVA: 0x001E4D86 File Offset: 0x001E2F86
	// (set) Token: 0x0600A3FA RID: 41978 RVA: 0x001E4D8E File Offset: 0x001E2F8E
	public GClass1838 Slots { get; set; }

	// Token: 0x17001865 RID: 6245
	// (get) Token: 0x0600A3FB RID: 41979 RVA: 0x001E4D97 File Offset: 0x001E2F97
	// (set) Token: 0x0600A3FC RID: 41980 RVA: 0x001E4D9F File Offset: 0x001E2F9F
	public HideoutController Controller { get; set; }

	// Token: 0x17001866 RID: 6246
	// (get) Token: 0x0600A3FD RID: 41981 RVA: 0x004ED2F4 File Offset: 0x004EB4F4
	public GClass2449 DetailsGroup
	{
		get
		{
			GClass2449 result;
			if ((result = this.Gclass2449_0) == null)
			{
				result = (this.Gclass2449_0 = new GClass2449());
			}
			return result;
		}
	}

	// Token: 0x17001867 RID: 6247
	// (get) Token: 0x0600A3FE RID: 41982 RVA: 0x001E4DA8 File Offset: 0x001E2FA8
	// (set) Token: 0x0600A3FF RID: 41983 RVA: 0x001E4DB0 File Offset: 0x001E2FB0
	public AreaData Data { get; set; }

	// Token: 0x17001868 RID: 6248
	// (get) Token: 0x0600A400 RID: 41984 RVA: 0x004ED31C File Offset: 0x004EB51C
	public HideoutArea HideoutArea_0
	{
		get
		{
			if (this.HideoutArea_0_1 != null)
			{
				return this.HideoutArea_0_1;
			}
			if (this.Controller == null)
			{
				return null;
			}
			this.HideoutArea_0_1 = this.Controller.Areas[this.Data.Template.Type];
			return this.HideoutArea_0_1;
		}
	}

	// Token: 0x17001869 RID: 6249
	// (get) Token: 0x0600A401 RID: 41985 RVA: 0x001E4DB9 File Offset: 0x001E2FB9
	public virtual bool HasError
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600A402 RID: 41986 RVA: 0x001E4DBC File Offset: 0x001E2FBC
	public virtual void OnEnterLocation(Player player)
	{
	}

	// Token: 0x0600A403 RID: 41987 RVA: 0x001E4DBE File Offset: 0x001E2FBE
	public virtual void BehaviourUpdate()
	{
	}

	// Token: 0x0600A404 RID: 41988 RVA: 0x001E4DC0 File Offset: 0x001E2FC0
	public virtual void OnExitLocation()
	{
	}

	// Token: 0x0600A405 RID: 41989 RVA: 0x001E4DC2 File Offset: 0x001E2FC2
	public virtual void ConfigureBonusesCustom(ref RelatedBonuses relatedBonuses, ELevelType levelType)
	{
	}

	// Token: 0x0600A406 RID: 41990 RVA: 0x004ED37C File Offset: 0x004EB57C
	public virtual void Init(AreaData area, GClass2204 profileInfo, InventoryController inventoryController, ISession session)
	{
		this.ISession = session;
		this.InventoryController_0 = inventoryController;
		this.SkillManager_0 = this.ISession.Profile.Skills;
		this.SkillManager_0.OnSkillLevelChanged += this.method_8;
		this.Init(area);
	}

	// Token: 0x0600A407 RID: 41991 RVA: 0x001E4DC4 File Offset: 0x001E2FC4
	public virtual void ReleaseSubscriptions()
	{
		this.SkillManager_0.OnSkillLevelChanged -= this.method_8;
	}

	// Token: 0x0600A408 RID: 41992 RVA: 0x004ED3CC File Offset: 0x004EB5CC
	public void ShowNotification(EHideoutNotificationType eventType, Item item = null)
	{
		GClass2558 notification;
		if (item == null)
		{
			notification = new GClass2559(eventType, this.Data.Template, new Action(this.method_3));
		}
		else
		{
			EWishlistGroup? wishlistGroup = null;
			EWishlistGroup value;
			if (GClass2067.IsNotificationsEnableInMenu() && this.ISession.Profile.WishlistManager.IsInWishlist(item.TemplateId, true, out value) && this.InventoryController_0.Examined(item))
			{
				wishlistGroup = new EWishlistGroup?(value);
			}
			notification = new GClass2560(eventType, this.Data.Template, item.TemplateId, wishlistGroup, new Action(this.method_3));
		}
		this.method_2(notification, eventType);
	}

	// Token: 0x0600A409 RID: 41993 RVA: 0x004ED478 File Offset: 0x004EB678
	public void PlaySound(EAreaActivityType soundType)
	{
		AudioClip sound = this.Data.CurrentStage.Sounds.GetSound(soundType);
		if (sound != null)
		{
			Singleton<GUISounds>.Instance.PlaySound(sound, false, false, 1f);
		}
	}

	// Token: 0x0600A40A RID: 41994 RVA: 0x004ED4B8 File Offset: 0x004EB6B8
	public virtual void Init(AreaData data)
	{
		this.BonusController_0 = Singleton<BonusController>.Instance;
		this.List_0 = new List<SkillBonusAbstractClass>();
		this.Data = data;
		if (!this.Data.Enabled)
		{
			return;
		}
		this.Data.LevelUpdated.Bind(new Action<bool>(this.method_10), false);
		this.Data.StatusUpdated.Bind(new Action(this.method_0));
		this.Data.LightStatusChanged.Subscribe(new Action<ELightStatus>(this.method_5));
		this.Data.ProductionStateChanged.Subscribe(new Action<bool>(this.method_4));
		this.Data.ImprovementsUpdated.Subscribe(new Action(this.method_6));
	}

	// Token: 0x0600A40B RID: 41995 RVA: 0x001E4DDD File Offset: 0x001E2FDD
	public virtual void LevelUpdatedHandler()
	{
	}

	// Token: 0x0600A40C RID: 41996 RVA: 0x004ED584 File Offset: 0x004EB784
	public void method_0()
	{
		EHideoutNotificationType ehideoutNotificationType = EHideoutNotificationType.None;
		if (!this.Data.DisplayNotification)
		{
			return;
		}
		switch (this.Data.Status)
		{
		case EAreaStatus.ReadyToConstruct:
			ehideoutNotificationType = EHideoutNotificationType.ReadyToConstruct;
			break;
		case EAreaStatus.ReadyToInstallConstruct:
			ehideoutNotificationType = EHideoutNotificationType.ReadyToInstall;
			break;
		case EAreaStatus.ReadyToUpgrade:
			ehideoutNotificationType = EHideoutNotificationType.ReadyToUpgrade;
			break;
		case EAreaStatus.ReadyToInstallUpgrade:
			ehideoutNotificationType = EHideoutNotificationType.ReadyToInstall;
			break;
		}
		if (ehideoutNotificationType != EHideoutNotificationType.None)
		{
			this.method_1(ehideoutNotificationType);
		}
	}

	// Token: 0x0600A40D RID: 41997 RVA: 0x004ED5EC File Offset: 0x004EB7EC
	public void method_1(EHideoutNotificationType eventType)
	{
		if (this.Gclass2559_0 == null)
		{
			this.Gclass2559_0 = new GClass2559(eventType, this.Data.Template, new Action(this.method_3));
		}
		else
		{
			this.Gclass2559_0.Hide();
			this.Gclass2559_0.Init(eventType, new Action(this.method_3));
		}
		this.method_2(this.Gclass2559_0, eventType);
	}

	// Token: 0x0600A40E RID: 41998 RVA: 0x001E4DDF File Offset: 0x001E2FDF
	public void method_2(GClass2558 notification, EHideoutNotificationType eventType)
	{
		if (!GClass2447.CanShowReadyNotifications && (eventType == EHideoutNotificationType.ReadyToConstruct || eventType == EHideoutNotificationType.ReadyToInstall || eventType == EHideoutNotificationType.ReadyToUpgrade))
		{
			return;
		}
		notification.Show();
	}

	// Token: 0x0600A40F RID: 41999 RVA: 0x001E4DFB File Offset: 0x001E2FFB
	public void method_3()
	{
		if (this.Controller != null && !this.Data.Selected)
		{
			this.Controller.Select(this.Data, true);
		}
	}

	// Token: 0x0600A410 RID: 42000 RVA: 0x001E4E2A File Offset: 0x001E302A
	public void method_4(bool active)
	{
		this.method_9();
	}

	// Token: 0x0600A411 RID: 42001 RVA: 0x001E4E32 File Offset: 0x001E3032
	public void method_5(ELightStatus lightStatus)
	{
		this.method_9();
	}

	// Token: 0x0600A412 RID: 42002 RVA: 0x001E4E3A File Offset: 0x001E303A
	public void method_6()
	{
		this.method_9();
	}

	// Token: 0x0600A413 RID: 42003 RVA: 0x001E4E42 File Offset: 0x001E3042
	public void method_7()
	{
		this.method_9();
		this.LevelUpdatedHandler();
	}

	// Token: 0x0600A414 RID: 42004 RVA: 0x001E4E50 File Offset: 0x001E3050
	public void method_8(AbstractSkillClass skill)
	{
		if (skill.Id == ESkillId.HideoutManagement || skill.Id == ESkillId.Crafting)
		{
			this.method_9();
		}
	}

	// Token: 0x0600A415 RID: 42005 RVA: 0x004ED658 File Offset: 0x004EB858
	public void method_9()
	{
		if (this.Data.Enabled && !this.Data.IsGuestData)
		{
			int currentLevel = this.Data.CurrentLevel;
			Dictionary<int, Stage> stages = this.Data.Template.Stages;
			List<SkillBonusAbstractClass> list = new List<SkillBonusAbstractClass>();
			ProfileBonusesClass descriptor = new ProfileBonusesClass
			{
				BonusType = EBonusType.AdditionalSlots,
				Id = MongoID.Generate(true)
			};
			this.Slots = new GClass1838(descriptor);
			for (int i = 0; i <= currentLevel; i++)
			{
				IEnumerable<SkillBonusAbstractClass> enumerable = stages[i].Bonuses.Data;
				if (i == currentLevel)
				{
					IEnumerable<SkillBonusAbstractClass> second = stages[i].Improvements.Where(new Func<GClass2427, bool>(GClass2447.Class1956.class1956_0.method_0)).Select(new Func<GClass2427, SkillBonusAbstractClass[]>(GClass2447.Class1956.class1956_0.method_1)).Flatten<SkillBonusAbstractClass>();
					enumerable = enumerable.Concat(second);
				}
				foreach (SkillBonusAbstractClass skillBonusAbstractClass in enumerable)
				{
					if ((skillBonusAbstractClass.Passive || this.Data.LightStatus == ELightStatus.Working) && (!skillBonusAbstractClass.Production || this.Data.HasActiveProduction))
					{
						list.Add(skillBonusAbstractClass);
						GClass1838 gclass = skillBonusAbstractClass as GClass1838;
						if (gclass != null)
						{
							this.Slots.Add(gclass);
						}
					}
				}
			}
			BackendConfigSettingsClass.GClass1754.GClass1756 gclass2;
			if (this.SkillManager_0.HideoutExtraSlots.Value && this.SkillManager_0.Settings.HideoutManagement.EliteSlots.TryGetValue(this.Data.Template.Type, out gclass2))
			{
				this.Slots.Add(gclass2);
				List<GClass2431> areaProducers = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(this.Data);
				if (!areaProducers.IsNullOrEmpty<GClass2431>())
				{
					foreach (GClass2431 gclass3 in areaProducers)
					{
						if (gclass3 != null)
						{
							gclass3.SetAdditionalProductionLimit(gclass2.Container);
						}
					}
				}
			}
			GInterface253 ginterface = this as GInterface253;
			if (ginterface != null)
			{
				GClass2418 resourceConsumer = ginterface.ResourceConsumer;
				if (resourceConsumer != null)
				{
					resourceConsumer.UpdateSlotsData(this.Slots);
				}
			}
			foreach (SkillBonusAbstractClass skillBonusAbstractClass2 in list)
			{
				if (!this.List_0.Remove(skillBonusAbstractClass2))
				{
					this.BonusController_0.AddBonus(skillBonusAbstractClass2, false);
				}
			}
			foreach (SkillBonusAbstractClass bonus in this.List_0)
			{
				this.BonusController_0.RemoveBonus(bonus, false);
			}
			this.List_0 = list;
			return;
		}
	}

	// Token: 0x0600A416 RID: 42006 RVA: 0x001E4E6C File Offset: 0x001E306C
	public GClass2447()
	{
	}

	// Token: 0x0600A417 RID: 42007 RVA: 0x001E4E74 File Offset: 0x001E3074
	[CompilerGenerated]
	public void method_10(bool silent)
	{
		this.method_7();
	}

	// Token: 0x04008507 RID: 34055
	public static bool CanShowReadyNotifications;

	// Token: 0x04008508 RID: 34056
	[NonSerialized]
	public BonusController BonusController_0;

	// Token: 0x04008509 RID: 34057
	[NonSerialized]
	public ISession ISession;

	// Token: 0x0400850A RID: 34058
	[NonSerialized]
	public SkillManager SkillManager_0;

	// Token: 0x0400850B RID: 34059
	[NonSerialized]
	public List<SkillBonusAbstractClass> List_0;

	// Token: 0x0400850C RID: 34060
	[NonSerialized]
	public HideoutArea HideoutArea_0_1;

	// Token: 0x0400850D RID: 34061
	[NonSerialized]
	public GClass2559 Gclass2559_0;

	// Token: 0x0400850E RID: 34062
	[NonSerialized]
	public GClass2449 Gclass2449_0;

	// Token: 0x0400850F RID: 34063
	[CompilerGenerated]
	[NonSerialized]
	public InventoryController InventoryController_0_1;

	// Token: 0x04008510 RID: 34064
	[CompilerGenerated]
	[NonSerialized]
	public GClass1838 Gclass1838_0;

	// Token: 0x04008511 RID: 34065
	[CompilerGenerated]
	[NonSerialized]
	public HideoutController HideoutController_0;

	// Token: 0x04008512 RID: 34066
	[CompilerGenerated]
	[NonSerialized]
	public AreaData AreaData_0;

	// Token: 0x02002DB9 RID: 11705
	[CompilerGenerated]
	[Serializable]
	public class Class1956
	{
		// Token: 0x06013480 RID: 78976 RVA: 0x002496AC File Offset: 0x002478AC
		public bool method_0(GClass2427 improvement)
		{
			return improvement.Completed;
		}

		// Token: 0x06013481 RID: 78977 RVA: 0x002496B4 File Offset: 0x002478B4
		public SkillBonusAbstractClass[] method_1(GClass2427 improvement)
		{
			return improvement.Bonuses;
		}

		// Token: 0x0400FECA RID: 65226
		public static readonly GClass2447.Class1956 class1956_0 = new GClass2447.Class1956();

		// Token: 0x0400FECB RID: 65227
		public static Func<GClass2427, bool> func_0;

		// Token: 0x0400FECC RID: 65228
		public static Func<GClass2427, SkillBonusAbstractClass[]> func_1;
	}
}
