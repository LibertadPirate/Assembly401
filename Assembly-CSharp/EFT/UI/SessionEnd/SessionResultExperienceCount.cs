using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FAF RID: 8111
	public class SessionResultExperienceCount : EftScreen<SessionResultExperienceCount.GClass3909, SessionResultExperienceCount>
	{
		// Token: 0x0600FA54 RID: 64084 RVA: 0x00220F94 File Offset: 0x0021F194
		public void Awake()
		{
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_4));
		}

		// Token: 0x0600FA55 RID: 64085 RVA: 0x00220FCE File Offset: 0x0021F1CE
		public override void Show(SessionResultExperienceCount.GClass3909 controller)
		{
			this.Show(controller.Profile, controller.IsOnline, controller.ExitStatus);
		}

		// Token: 0x0600FA56 RID: 64086 RVA: 0x005F8BC0 File Offset: 0x005F6DC0
		public void Show(Profile profile, bool isOnline, ExitStatus exitStatus)
		{
			this.ShowGameObject(false);
			GClass3856 gclass = new GClass3856();
			GClass3855 gclass2 = new GClass3855("StatsCombatExperience".Localized(null), EStatGroupId.BattleCategory)
			{
				{
					"StatsElimination".Localized(null) + " (" + profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.Kills).ToString() + ")",
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpKillBase)
				},
				{
					"StatsHeadshot".Localized(null) + " (" + profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.HeadShots).ToString() + ")",
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpKillBodyPartBonus)
				},
				{
					"StatsStreak".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpKillStreakBonus)
				},
				{
					"StatsCausedHeavyDamage".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpDamage)
				}
			};
			if (gclass2.Articles.Count > 0)
			{
				gclass.Sections.Add(gclass2);
			}
			GClass3855 gclass3 = new GClass3855("StatsExploring".Localized(null), EStatGroupId.CommonStats)
			{
				{
					"StatsEscape".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpExitStatus)
				},
				{
					"StatsExpTrigger".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpTrigger)
				}
			};
			if (gclass3.Articles.Count > 0)
			{
				gclass.Sections.Add(gclass3);
			}
			GClass3855 gclass4 = new GClass3855("StatsTreatment".Localized(null), EStatGroupId.HealthAndPhysicalCondition)
			{
				{
					"StatsHealed".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpHeal)
				},
				{
					"StatsEnergy".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpEnergy)
				},
				{
					"StatsHydration".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpHydration)
				}
			};
			if (gclass4.Articles.Count > 0)
			{
				gclass.Sections.Add(gclass4);
			}
			GClass3855 gclass5 = new GClass3855("StatsLooting".Localized(null), EStatGroupId.LootingCategory)
			{
				{
					"StatsItems".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpItemLooting)
				},
				{
					"StatsDoorsUnlocked".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpDoorUnlocked)
				},
				{
					"StatsDoorsBreached".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpDoorBreached)
				},
				{
					"StatsItems".Localized(null),
					profile.EftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.ExpStationaryContainer)
				}
			};
			if (gclass5.Articles.Count > 0)
			{
				gclass.Sections.Add(gclass5);
			}
			int experience = profile.Info.Experience;
			int totalSessionExperience = profile.EftStats.TotalSessionExperience;
			this._experiencePanel.Set(isOnline ? (experience - totalSessionExperience) : experience, totalSessionExperience);
			GClass3822<GClass3855, ExperienceSectionView> gclass6 = this.gclass3822_0;
			if (gclass6 != null)
			{
				gclass6.Dispose();
			}
			this.gclass3822_0 = this.UI.AddViewList<GClass3855, ExperienceSectionView>(gclass.Sections, this._sectionTemplate, this._sectionsContainer, new Action<GClass3855, ExperienceSectionView>(SessionResultExperienceCount.Class3246.class3246_0.method_0));
			this._sectionsScroller.SetActive(gclass.Sections.Count > 0);
			this._bonusIcon.sprite = this._bonusIcons[exitStatus];
			this._bonusHalo.sprite = this._bonusGlow[exitStatus];
			this._bonusTitle.text = ("ExpBonus" + exitStatus.ToString()).Localized(null);
			Color red = Color.red;
			switch (exitStatus)
			{
			case ExitStatus.Survived:
				red = new Color(0.48046875f, 0.6875f, 0.01953125f);
				break;
			case ExitStatus.Killed:
				red = new Color(0.671875f, 0.05859375f, 0.05859375f);
				break;
			case ExitStatus.Left:
				red = new Color(0.71484375f, 0.29296875f, 0.0625f);
				break;
			case ExitStatus.Runner:
				red = new Color(0.6796875f, 0.6796875f, 0.6796875f);
				break;
			case ExitStatus.MissingInAction:
				red = new Color(0.671875f, 0.05859375f, 0.05859375f);
				break;
			}
			int num;
			float multiplier = Singleton<BackendConfigSettingsClass>.Instance.Experience.MatchEnd.GetMultiplier(exitStatus, TransitControllerAbstractClass.IsTransit(profile.Id, out num) ? num : 0);
			double num2 = Singleton<BonusController>.Instance.Calculate(EBonusType.ExperienceRate, 1.0);
			int num3 = (int)((double)((float)totalSessionExperience / multiplier) / num2);
			this._bonusBack.color = red;
			this._bonusValue.text = ((totalSessionExperience > 0) ? string.Format("{0} * {1:0.##} * {3:0.##} = {2}", new object[]
			{
				num3,
				multiplier,
				totalSessionExperience,
				num2
			}) : "0");
			this._resultExperience.text = totalSessionExperience.ToThousandsString();
		}

		// Token: 0x0600FA57 RID: 64087 RVA: 0x00220FE8 File Offset: 0x0021F1E8
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FA59 RID: 64089 RVA: 0x0022101B File Offset: 0x0021F21B
		[CompilerGenerated]
		public void method_3()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FA5A RID: 64090 RVA: 0x00221028 File Offset: 0x0021F228
		[CompilerGenerated]
		public void method_4()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400C039 RID: 49209
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C03A RID: 49210
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C03B RID: 49211
		[SerializeField]
		private SessionExperiencePanel _experiencePanel;

		// Token: 0x0400C03C RID: 49212
		[SerializeField]
		private CustomTextMeshProUGUI _resultExperience;

		// Token: 0x0400C03D RID: 49213
		[SerializeField]
		private GameObject _sectionsScroller;

		// Token: 0x0400C03E RID: 49214
		[SerializeField]
		private Transform _sectionsContainer;

		// Token: 0x0400C03F RID: 49215
		[SerializeField]
		private ExperienceSectionView _sectionTemplate;

		// Token: 0x0400C040 RID: 49216
		[SerializeField]
		private SpriteMap _bonusGlow;

		// Token: 0x0400C041 RID: 49217
		[SerializeField]
		private SpriteMap _bonusIcons;

		// Token: 0x0400C042 RID: 49218
		[SerializeField]
		private CustomTextMeshProUGUI _bonusTitle;

		// Token: 0x0400C043 RID: 49219
		[SerializeField]
		private CustomTextMeshProUGUI _bonusValue;

		// Token: 0x0400C044 RID: 49220
		[SerializeField]
		private Image _bonusBack;

		// Token: 0x0400C045 RID: 49221
		[SerializeField]
		private Image _bonusIcon;

		// Token: 0x0400C046 RID: 49222
		[SerializeField]
		private Image _bonusHalo;

		// Token: 0x0400C047 RID: 49223
		private GClass3822<GClass3855, ExperienceSectionView> gclass3822_0;

		// Token: 0x020036DC RID: 14044
		public class GClass3909 : GClass3900<SessionResultExperienceCount.GClass3909, SessionResultExperienceCount>
		{
			// Token: 0x170034A7 RID: 13479
			// (get) Token: 0x060152D9 RID: 86745 RVA: 0x0025E226 File Offset: 0x0025C426
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.SessionExperience;
				}
			}

			// Token: 0x170034A8 RID: 13480
			// (get) Token: 0x060152DA RID: 86746 RVA: 0x0025E22A File Offset: 0x0025C42A
			public override bool MainEnvironment
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170034A9 RID: 13481
			// (get) Token: 0x060152DB RID: 86747 RVA: 0x0025E22D File Offset: 0x0025C42D
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034AA RID: 13482
			// (get) Token: 0x060152DC RID: 86748 RVA: 0x0025E230 File Offset: 0x0025C430
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034AB RID: 13483
			// (get) Token: 0x060152DD RID: 86749 RVA: 0x0025E233 File Offset: 0x0025C433
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060152DE RID: 86750 RVA: 0x0025E236 File Offset: 0x0025C436
			public GClass3909(Profile profile, bool isOnline, ExitStatus exitStatus)
			{
				this.Profile = profile;
				this.IsOnline = isOnline;
				this.ExitStatus = exitStatus;
			}

			// Token: 0x04011EBA RID: 73402
			public readonly Profile Profile;

			// Token: 0x04011EBB RID: 73403
			public readonly bool IsOnline;

			// Token: 0x04011EBC RID: 73404
			public readonly ExitStatus ExitStatus;
		}

		// Token: 0x020036DD RID: 14045
		[CompilerGenerated]
		[Serializable]
		public class Class3246
		{
			// Token: 0x060152E1 RID: 86753 RVA: 0x0025E267 File Offset: 0x0025C467
			public void method_0(GClass3855 section, ExperienceSectionView view)
			{
				view.Show(section);
			}

			// Token: 0x04011EBD RID: 73405
			public static readonly SessionResultExperienceCount.Class3246 class3246_0 = new SessionResultExperienceCount.Class3246();

			// Token: 0x04011EBE RID: 73406
			public static Action<GClass3855, ExperienceSectionView> action_0;
		}
	}
}
