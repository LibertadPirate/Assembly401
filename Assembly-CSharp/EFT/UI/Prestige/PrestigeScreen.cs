using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.Screens;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FCF RID: 8143
	[UsedImplicitly]
	public class PrestigeScreen : UIElement
	{
		// Token: 0x0600FB01 RID: 64257 RVA: 0x005FA130 File Offset: 0x005F8330
		public void Show(Profile profile, AbstractPrestigeControllerClass prestigeController, InventoryController inventoryController, ISession session)
		{
			ItemUiContext.Instance.CloseAllWindows();
			this._profile = profile;
			this._prestigeController = prestigeController;
			this._inventoryController = inventoryController;
			this._session = session;
			GClass1791 prestigeSettings = Singleton<BackendConfigSettingsClass>.Instance.PrestigeSettings;
			this._rewardDetails.Close();
			this.CreateLevels(prestigeSettings);
			this.UI.SubscribeEvent(this._obtainPrestige.OnClick, new Action(this.ObtainPrestigeHandler));
			this.UI.AddDisposable<CompositeDisposableClass>(this._levelDisposable);
			this.UI.AddDisposable(delegate()
			{
				this._currentPrestige = null;
			});
			base.ShowGameObject();
			this.SelectNextPrestige();
		}

		// Token: 0x0600FB02 RID: 64258 RVA: 0x005FA1D8 File Offset: 0x005F83D8
		public void SelectNextPrestige()
		{
			GClass1791 prestigeSettings = Singleton<BackendConfigSettingsClass>.Instance.PrestigeSettings;
			using (IEnumerator<GClass2661> enumerator = prestigeSettings.Templates.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass2661 template = enumerator.Current;
					if (!this._profile.PrestigeData.Any((GClass2660 data) => data.TemplateId == template.Id))
					{
						this._nextPrestige = template;
						this.SelectPrestige(this._nextPrestige);
						return;
					}
				}
			}
			this.SelectPrestige(prestigeSettings.Templates.Last<GClass2661>());
		}

		// Token: 0x0600FB03 RID: 64259 RVA: 0x005FA280 File Offset: 0x005F8480
		public void CreateLevels(GClass1791 settings)
		{
			this._levelViews.Clear();
			using (IEnumerator<GClass2661> enumerator = settings.Templates.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PrestigeScreen.Class3257 @class = new PrestigeScreen.Class3257();
					@class.prestigeScreen_0 = this;
					@class.prestigeTemplate = enumerator.Current;
					PrestigeLevelView levelView = this._levelViewsPool.Any<PrestigeLevelView>() ? this._levelViewsPool.Dequeue() : UnityEngine.Object.Instantiate<PrestigeLevelView>(this._levelViewTemplate, this._levelViewsContainer, false);
					this._levelViews[@class.prestigeTemplate] = levelView;
					this.UI.SubscribeEvent(levelView.OnClick, new Action(@class.method_0));
					this.UI.AddDisposable(delegate()
					{
						levelView.Close();
						@class.prestigeScreen_0._levelViews.Remove(@class.prestigeTemplate);
						@class.prestigeScreen_0._levelViewsPool.Enqueue(levelView);
					});
					levelView.Show(@class.prestigeTemplate, this._session);
				}
			}
		}

		// Token: 0x0600FB04 RID: 64260 RVA: 0x005FA3A0 File Offset: 0x005F85A0
		public void SelectPrestige(GClass2661 prestige)
		{
			PrestigeScreen.Class3259 @class = new PrestigeScreen.Class3259();
			@class.prestigeScreen_0 = this;
			if (this._currentPrestige == prestige)
			{
				return;
			}
			@class.prestigeLevel = this._prestigeController.ConditionalBook.GetConditional(prestige.Id);
			this._levelDisposable.Dispose();
			this._levelDisposable.AddDisposable<PrestigeRewardDetailsView>(this._rewardDetails);
			bool firstPass = this._currentPrestige == null;
			this._currentPrestige = prestige;
			@class.prestigeLevel.OnStatusChanged += @class.method_0;
			this._levelDisposable.AddDisposable(delegate()
			{
				@class.prestigeLevel.OnStatusChanged -= base.method_0;
			});
			this.ShowLevels(prestige, firstPass);
			this.ShowConditions(@class.prestigeLevel);
			this.ShowRewards(prestige);
			this.UpdateClaimButton(@class.prestigeLevel);
		}

		// Token: 0x0600FB05 RID: 64261 RVA: 0x005FA468 File Offset: 0x005F8668
		public void UpdateClaimButton(GClass3994 prestige)
		{
			bool flag = false;
			if (prestige.QuestStatus == EQuestStatus.Success)
			{
				this._obtainErrorField.text = "Prestige/Levels/AlreadyClaimed".Localized(null);
			}
			else if (prestige.Template != this._nextPrestige)
			{
				this._obtainErrorField.text = "Prestige/Levels/PreviousNotClaimed".Localized(null);
			}
			else if (prestige.QuestStatus != EQuestStatus.AvailableForFinish)
			{
				this._obtainErrorField.text = "Prestige/Levels/ConditionsNotReady".Localized(null);
			}
			else if (!this._prestigeController.CanUpgrade)
			{
				this._obtainErrorField.text = "Prestige/Levels/NotAvailableInRaid".Localized(null);
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				prestige.IsCompletionViewed = true;
			}
			this._obtainPrestige.gameObject.SetActive(flag);
		}

		// Token: 0x0600FB06 RID: 64262 RVA: 0x005FA524 File Offset: 0x005F8724
		public void ShowLevels(GClass2661 prestige, bool firstPass)
		{
			foreach (KeyValuePair<GClass2661, PrestigeLevelView> keyValuePair in this._levelViews)
			{
				GClass2661 gclass;
				PrestigeLevelView prestigeLevelView;
				keyValuePair.Deconstruct(out gclass, out prestigeLevelView);
				GClass2661 gclass2 = gclass;
				PrestigeLevelView prestigeLevelView2 = prestigeLevelView;
				prestigeLevelView2.SetCurrentLevel(prestige);
				if (gclass2 == prestige)
				{
					if (firstPass)
					{
						this._levelHighlight.parent = prestigeLevelView2.transform;
						this._levelHighlight.localPosition = Vector3.zero;
					}
					else
					{
						this._levelHighlight.parent = this._levelViewsContainer;
						TweenerCore<Vector3, Vector3, VectorOptions> tween = this._levelHighlight.DOMove(prestigeLevelView2.transform.position, 0.5f, false).SetEase(Ease.OutQuad);
						this._levelDisposable.AddDisposable(delegate()
						{
							DOTween.Kill(tween, false);
						});
					}
					this._levelHighlight.SetAsFirstSibling();
				}
			}
		}

		// Token: 0x0600FB07 RID: 64263 RVA: 0x005FA620 File Offset: 0x005F8820
		public void ShowConditions(GClass3994 prestige)
		{
			prestige.Template.GetAndAssignImage(this._session, this._levelIcon, true, base.CancellationToken);
			foreach (IEnumerable<Condition> conditions in prestige.Template.SortedConditions.Values)
			{
				PrestigeConditionView conditionView = this._conditionViewsPool.Any<PrestigeConditionView>() ? this._conditionViewsPool.Dequeue() : UnityEngine.Object.Instantiate<PrestigeConditionView>(this._conditionsViewTemplate, this._conditionViewsContainer, false);
				this._levelDisposable.AddDisposable(delegate()
				{
					conditionView.Close();
					this._conditionViewsPool.Enqueue(conditionView);
				});
				conditionView.Show(prestige, conditions);
			}
		}

		// Token: 0x0600FB08 RID: 64264 RVA: 0x005FA6F4 File Offset: 0x005F88F4
		public void ShowRewards(GClass2661 prestige)
		{
			using (IEnumerator<GClass4050> enumerator = prestige.Rewards.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PrestigeScreen.Class3262 @class = new PrestigeScreen.Class3262();
					@class.prestigeScreen_0 = this;
					@class.reward = enumerator.Current;
					PrestigeRewardView rewardView = this._rewardViewsPool.Any<PrestigeRewardView>() ? this._rewardViewsPool.Dequeue() : UnityEngine.Object.Instantiate<PrestigeRewardView>(this._rewardViewTemplate, this._rewardViewsContainer.transform, false);
					this._levelDisposable.SubscribeEvent(rewardView.OnClick, new Action(@class.method_0));
					this._levelDisposable.AddDisposable(delegate()
					{
						@class.prestigeScreen_0._currentReward = null;
						@class.prestigeScreen_0._rewardViews.Clear();
						rewardView.Close();
						@class.prestigeScreen_0._rewardViewsPool.Enqueue(rewardView);
					});
					this._rewardViews.Add(rewardView);
					rewardView.transform.SetAsLastSibling();
					rewardView.Show(@class.reward, this._session, this._rewardViewsContainer);
					if (@class.reward.IsBigImage)
					{
						GameObject spacer = new GameObject("Spacer", new Type[]
						{
							typeof(RectTransform)
						});
						this._levelDisposable.AddDisposable(delegate()
						{
							UnityEngine.Object.Destroy(spacer);
						});
						spacer.transform.parent = this._rewardViewsContainer.transform;
					}
					if (this._currentReward == null)
					{
						@class.method_0();
					}
				}
			}
		}

		// Token: 0x0600FB09 RID: 64265 RVA: 0x002218FD File Offset: 0x0021FAFD
		public void ObtainPrestigeHandler()
		{
			new ObtainPrestigeScreen.GClass3908(this._inventoryController, this._session).ShowScreen(EScreenState.Queued);
		}

		// Token: 0x0400C0EB RID: 49387
		private const float HIGHLIGHT_ANIMATION_DURATION = 0.5f;

		// Token: 0x0400C0EC RID: 49388
		[SerializeField]
		private TMP_Text _obtainErrorField;

		// Token: 0x0400C0ED RID: 49389
		[SerializeField]
		private DefaultUiButtonNewStyle _obtainPrestige;

		// Token: 0x0400C0EE RID: 49390
		[SerializeField]
		private Image _levelIcon;

		// Token: 0x0400C0EF RID: 49391
		[SerializeField]
		private Transform _levelHighlight;

		// Token: 0x0400C0F0 RID: 49392
		[SerializeField]
		private RectTransform _levelViewsContainer;

		// Token: 0x0400C0F1 RID: 49393
		[SerializeField]
		private PrestigeLevelView _levelViewTemplate;

		// Token: 0x0400C0F2 RID: 49394
		private readonly Dictionary<GClass2661, PrestigeLevelView> _levelViews = new Dictionary<GClass2661, PrestigeLevelView>();

		// Token: 0x0400C0F3 RID: 49395
		private readonly Queue<PrestigeLevelView> _levelViewsPool = new Queue<PrestigeLevelView>();

		// Token: 0x0400C0F4 RID: 49396
		[SerializeField]
		private Transform _conditionViewsContainer;

		// Token: 0x0400C0F5 RID: 49397
		[SerializeField]
		private PrestigeConditionView _conditionsViewTemplate;

		// Token: 0x0400C0F6 RID: 49398
		private readonly Queue<PrestigeConditionView> _conditionViewsPool = new Queue<PrestigeConditionView>();

		// Token: 0x0400C0F7 RID: 49399
		private readonly CompositeDisposableClass _levelDisposable = new CompositeDisposableClass();

		// Token: 0x0400C0F8 RID: 49400
		[SerializeField]
		private GridLayoutGroup _rewardViewsContainer;

		// Token: 0x0400C0F9 RID: 49401
		[SerializeField]
		private PrestigeRewardView _rewardViewTemplate;

		// Token: 0x0400C0FA RID: 49402
		private readonly List<PrestigeRewardView> _rewardViews = new List<PrestigeRewardView>();

		// Token: 0x0400C0FB RID: 49403
		private readonly Queue<PrestigeRewardView> _rewardViewsPool = new Queue<PrestigeRewardView>();

		// Token: 0x0400C0FC RID: 49404
		[SerializeField]
		private PrestigeRewardDetailsView _rewardDetails;

		// Token: 0x0400C0FD RID: 49405
		private Profile _profile;

		// Token: 0x0400C0FE RID: 49406
		private AbstractPrestigeControllerClass _prestigeController;

		// Token: 0x0400C0FF RID: 49407
		private InventoryController _inventoryController;

		// Token: 0x0400C100 RID: 49408
		private ISession _session;

		// Token: 0x0400C101 RID: 49409
		[CanBeNull]
		private GClass2661 _nextPrestige;

		// Token: 0x0400C102 RID: 49410
		private GClass2661 _currentPrestige;

		// Token: 0x0400C103 RID: 49411
		private GClass4050 _currentReward;

		// Token: 0x020036F2 RID: 14066
		public class InventoryPrestigeTabController : GClass3800<PrestigeScreen>
		{
			// Token: 0x06015353 RID: 86867 RVA: 0x0025E693 File Offset: 0x0025C893
			public InventoryPrestigeTabController(Profile profile, AbstractPrestigeControllerClass prestigeController, InventoryController inventoryController, ISession session, PrestigeScreen prestigeScreen) : base(prestigeScreen)
			{
				this.Profile = profile;
				this.PrestigeController = prestigeController;
				this.InventoryController = inventoryController;
				this.Session = session;
			}

			// Token: 0x06015354 RID: 86868 RVA: 0x0025E6BA File Offset: 0x0025C8BA
			public override void Show()
			{
				this.Gparam_0.Show(this.Profile, this.PrestigeController, this.InventoryController, this.Session);
			}

			// Token: 0x04011EFF RID: 73471
			[NonSerialized]
			public Profile Profile;

			// Token: 0x04011F00 RID: 73472
			[NonSerialized]
			public AbstractPrestigeControllerClass PrestigeController;

			// Token: 0x04011F01 RID: 73473
			[NonSerialized]
			public InventoryController InventoryController;

			// Token: 0x04011F02 RID: 73474
			[NonSerialized]
			public ISession Session;
		}

		// Token: 0x020036F3 RID: 14067
		[CompilerGenerated]
		public class Class3256
		{
			// Token: 0x06015356 RID: 86870 RVA: 0x0025E6E7 File Offset: 0x0025C8E7
			public bool <SelectNextPrestige>b__0(GClass2660 data)
			{
				return data.TemplateId == this.template.Id;
			}

			// Token: 0x04011F03 RID: 73475
			public GClass2661 template;
		}

		// Token: 0x020036F4 RID: 14068
		[CompilerGenerated]
		public class Class3257
		{
			// Token: 0x06015358 RID: 86872 RVA: 0x0025E707 File Offset: 0x0025C907
			public void method_0()
			{
				this.prestigeScreen_0.SelectPrestige(this.prestigeTemplate);
			}

			// Token: 0x04011F04 RID: 73476
			public GClass2661 prestigeTemplate;

			// Token: 0x04011F05 RID: 73477
			public PrestigeScreen prestigeScreen_0;
		}

		// Token: 0x020036F5 RID: 14069
		[CompilerGenerated]
		public class Class3258
		{
			// Token: 0x0601535A RID: 86874 RVA: 0x0070E3CC File Offset: 0x0070C5CC
			public void <CreateLevels>b__0()
			{
				this.levelView.Close();
				this.class3257_0.prestigeScreen_0._levelViews.Remove(this.class3257_0.prestigeTemplate);
				this.class3257_0.prestigeScreen_0._levelViewsPool.Enqueue(this.levelView);
			}

			// Token: 0x04011F06 RID: 73478
			public PrestigeLevelView levelView;

			// Token: 0x04011F07 RID: 73479
			public PrestigeScreen.Class3257 class3257_0;
		}

		// Token: 0x020036F6 RID: 14070
		[CompilerGenerated]
		public class Class3259
		{
			// Token: 0x0601535C RID: 86876 RVA: 0x0025E72A File Offset: 0x0025C92A
			public void <SelectPrestige>b__0()
			{
				this.prestigeLevel.OnStatusChanged -= this.method_0;
			}

			// Token: 0x0601535D RID: 86877 RVA: 0x0025E743 File Offset: 0x0025C943
			public void method_0(GClass3994 changedPrestige, bool _)
			{
				this.prestigeScreen_0.UpdateClaimButton(changedPrestige);
			}

			// Token: 0x04011F08 RID: 73480
			public GClass3994 prestigeLevel;

			// Token: 0x04011F09 RID: 73481
			public PrestigeScreen prestigeScreen_0;
		}

		// Token: 0x020036F7 RID: 14071
		[CompilerGenerated]
		public class Class3260
		{
			// Token: 0x0601535F RID: 86879 RVA: 0x0025E759 File Offset: 0x0025C959
			public void <ShowLevels>b__0()
			{
				DOTween.Kill(this.tween, false);
			}

			// Token: 0x04011F0A RID: 73482
			public TweenerCore<Vector3, Vector3, VectorOptions> tween;
		}

		// Token: 0x020036F8 RID: 14072
		[CompilerGenerated]
		public class Class3261
		{
			// Token: 0x06015361 RID: 86881 RVA: 0x0025E770 File Offset: 0x0025C970
			public void <ShowConditions>b__0()
			{
				this.conditionView.Close();
				this.prestigeScreen_0._conditionViewsPool.Enqueue(this.conditionView);
			}

			// Token: 0x04011F0B RID: 73483
			public PrestigeConditionView conditionView;

			// Token: 0x04011F0C RID: 73484
			public PrestigeScreen prestigeScreen_0;
		}

		// Token: 0x020036F9 RID: 14073
		[CompilerGenerated]
		public class Class3262
		{
			// Token: 0x06015363 RID: 86883 RVA: 0x0070E420 File Offset: 0x0070C620
			public void method_0()
			{
				if (this.prestigeScreen_0._currentReward == this.reward)
				{
					return;
				}
				this.prestigeScreen_0._currentReward = this.reward;
				this.prestigeScreen_0._rewardDetails.Show(this.reward, this.prestigeScreen_0._session);
				foreach (PrestigeRewardView prestigeRewardView in this.prestigeScreen_0._rewardViews)
				{
					prestigeRewardView.SetCurrentReward(this.reward);
				}
			}

			// Token: 0x04011F0D RID: 73485
			public GClass4050 reward;

			// Token: 0x04011F0E RID: 73486
			public PrestigeScreen prestigeScreen_0;
		}

		// Token: 0x020036FA RID: 14074
		[CompilerGenerated]
		public class Class3263
		{
			// Token: 0x06015365 RID: 86885 RVA: 0x0070E4C4 File Offset: 0x0070C6C4
			public void <ShowRewards>b__0()
			{
				this.class3262_0.prestigeScreen_0._currentReward = null;
				this.class3262_0.prestigeScreen_0._rewardViews.Clear();
				this.rewardView.Close();
				this.class3262_0.prestigeScreen_0._rewardViewsPool.Enqueue(this.rewardView);
			}

			// Token: 0x04011F0F RID: 73487
			public PrestigeRewardView rewardView;

			// Token: 0x04011F10 RID: 73488
			public PrestigeScreen.Class3262 class3262_0;
		}

		// Token: 0x020036FB RID: 14075
		[CompilerGenerated]
		public class Class3264
		{
			// Token: 0x06015367 RID: 86887 RVA: 0x0025E7AB File Offset: 0x0025C9AB
			public void <ShowRewards>b__2()
			{
				UnityEngine.Object.Destroy(this.spacer);
			}

			// Token: 0x04011F11 RID: 73489
			public GameObject spacer;
		}
	}
}
