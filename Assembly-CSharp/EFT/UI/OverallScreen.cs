using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001EB8 RID: 7864
	public class OverallScreen : UIElement
	{
		// Token: 0x140003F4 RID: 1012
		// (add) Token: 0x0600F252 RID: 62034 RVA: 0x005DAC88 File Offset: 0x005D8E88
		// (remove) Token: 0x0600F253 RID: 62035 RVA: 0x005DACC0 File Offset: 0x005D8EC0
		public event Action OnBackButtonClick
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F254 RID: 62036 RVA: 0x005DACF8 File Offset: 0x005D8EF8
		public void Awake()
		{
			this._overallToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_1));
			this._pmcToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_2));
			this._scavToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_3));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_4));
		}

		// Token: 0x0600F255 RID: 62037 RVA: 0x005DAD84 File Offset: 0x005D8F84
		public void Show(Profile currentProfile, Profile[] allProfiles, SessionCountersClass overallAccountStats, [CanBeNull] InventoryController inventoryController, bool isInMatching)
		{
			ItemUiContext.Instance.CloseAllWindows();
			this.profile_0 = allProfiles;
			this.profile_1 = this.profile_0.First(new Func<Profile, bool>(OverallScreen.Class3038.class3038_0.method_0));
			this.profile_2 = this.profile_0.First(new Func<Profile, bool>(OverallScreen.Class3038.class3038_0.method_1));
			this.sessionCountersClass = overallAccountStats;
			this.OverallStatsPanel.Show(this.profile_1.EftStats.OverallCounters, this.profile_2.EftStats.OverallCounters, this.sessionCountersClass, this.profile_0[0].Info.RegistrationDate, this.profile_0[0].EftStats.TotalInGameTime, true);
			base.ShowGameObject();
			this.method_0(OverallStatsPanel.EStatType.Overall, true);
			this._overallToggle.Boolean_0 = true;
			this.PlayerModelWithStatsWindow.Show(currentProfile, inventoryController, isInMatching);
		}

		// Token: 0x0600F256 RID: 62038 RVA: 0x005DAE8C File Offset: 0x005D908C
		public void method_0(OverallStatsPanel.EStatType statType, bool value)
		{
			this.OverallStatsPanel.ToggleChangedHandler(statType, value);
			Profile profile;
			SessionCountersClass overallCounters;
			switch (statType)
			{
			case OverallStatsPanel.EStatType.Overall:
				profile = this.profile_1;
				overallCounters = this.sessionCountersClass;
				break;
			case OverallStatsPanel.EStatType.Pmc:
				profile = this.profile_1;
				overallCounters = this.profile_1.EftStats.OverallCounters;
				break;
			case OverallStatsPanel.EStatType.Scav:
				profile = this.profile_2;
				overallCounters = this.profile_2.EftStats.OverallCounters;
				break;
			default:
				throw new ArgumentOutOfRangeException("statType", statType, null);
			}
			this._statsSpawn.Dispose();
			this._statsSpawn.method_0(profile, overallCounters, StatisticsSpawn.EStatisticsType.Overall);
			this.UI.AddDisposable<StatisticsSpawn>(this._statsSpawn);
		}

		// Token: 0x0600F257 RID: 62039 RVA: 0x0021ADA7 File Offset: 0x00218FA7
		public override void Close()
		{
			this.PlayerModelWithStatsWindow.Close();
			this.OverallStatsPanel.Close();
			base.Close();
		}

		// Token: 0x0600F259 RID: 62041 RVA: 0x0021ADCD File Offset: 0x00218FCD
		[CompilerGenerated]
		public void method_1(bool value)
		{
			this.method_0(OverallStatsPanel.EStatType.Overall, value);
		}

		// Token: 0x0600F25A RID: 62042 RVA: 0x0021ADD7 File Offset: 0x00218FD7
		[CompilerGenerated]
		public void method_2(bool value)
		{
			this.method_0(OverallStatsPanel.EStatType.Pmc, value);
		}

		// Token: 0x0600F25B RID: 62043 RVA: 0x0021ADE1 File Offset: 0x00218FE1
		[CompilerGenerated]
		public void method_3(bool value)
		{
			this.method_0(OverallStatsPanel.EStatType.Scav, value);
		}

		// Token: 0x0600F25C RID: 62044 RVA: 0x0021ADEB File Offset: 0x00218FEB
		[CompilerGenerated]
		public void method_4()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400B913 RID: 47379
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B914 RID: 47380
		private Profile[] profile_0;

		// Token: 0x0400B915 RID: 47381
		private Profile profile_1;

		// Token: 0x0400B916 RID: 47382
		private Profile profile_2;

		// Token: 0x0400B917 RID: 47383
		private SessionCountersClass sessionCountersClass;

		// Token: 0x0400B918 RID: 47384
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B919 RID: 47385
		[SerializeField]
		private UIAnimatedToggleSpawner _overallToggle;

		// Token: 0x0400B91A RID: 47386
		[SerializeField]
		private UIAnimatedToggleSpawner _pmcToggle;

		// Token: 0x0400B91B RID: 47387
		[SerializeField]
		private UIAnimatedToggleSpawner _scavToggle;

		// Token: 0x0400B91C RID: 47388
		[SerializeField]
		private StatisticsSpawn _statsSpawn;

		// Token: 0x0400B91D RID: 47389
		public InventoryPlayerModelWithStatsWindow PlayerModelWithStatsWindow;

		// Token: 0x0400B91E RID: 47390
		public OverallStatsPanel OverallStatsPanel;

		// Token: 0x020035AB RID: 13739
		public class GClass3803 : GClass3800<OverallScreen>
		{
			// Token: 0x06014F50 RID: 85840 RVA: 0x0025B912 File Offset: 0x00259B12
			public GClass3803(OverallScreen overallTab, Profile currentProfile, Profile[] allProfiles, SessionCountersClass overallAccountStats, [CanBeNull] InventoryController inventoryController, bool isInMatching) : base(overallTab)
			{
				this.Profile_0 = currentProfile;
				this.Profile_1 = allProfiles;
				this.SessionCountersClass = overallAccountStats;
				this.InventoryController_0 = inventoryController;
				this.Bool_0 = isInMatching;
			}

			// Token: 0x06014F51 RID: 85841 RVA: 0x0025B941 File Offset: 0x00259B41
			public override void Show()
			{
				this.Gparam_0.Show(this.Profile_0, this.Profile_1, this.SessionCountersClass, this.InventoryController_0, this.Bool_0);
			}

			// Token: 0x04011ABB RID: 72379
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x04011ABC RID: 72380
			[NonSerialized]
			public Profile[] Profile_1;

			// Token: 0x04011ABD RID: 72381
			[NonSerialized]
			public SessionCountersClass SessionCountersClass;

			// Token: 0x04011ABE RID: 72382
			[CanBeNull]
			[NonSerialized]
			public InventoryController InventoryController_0;

			// Token: 0x04011ABF RID: 72383
			[NonSerialized]
			public bool Bool_0;
		}

		// Token: 0x020035AC RID: 13740
		[CompilerGenerated]
		[Serializable]
		public class Class3038
		{
			// Token: 0x06014F54 RID: 85844 RVA: 0x0025B980 File Offset: 0x00259B80
			public bool method_0(Profile value)
			{
				return value.Info.Side.CheckSide(EPlayerSideMask.Pmc);
			}

			// Token: 0x06014F55 RID: 85845 RVA: 0x0025B993 File Offset: 0x00259B93
			public bool method_1(Profile value)
			{
				return value.Info.Side.CheckSide(EPlayerSideMask.Savage);
			}

			// Token: 0x04011AC0 RID: 72384
			public static readonly OverallScreen.Class3038 class3038_0 = new OverallScreen.Class3038();

			// Token: 0x04011AC1 RID: 72385
			public static Func<Profile, bool> func_0;

			// Token: 0x04011AC2 RID: 72386
			public static Func<Profile, bool> func_1;
		}
	}
}
