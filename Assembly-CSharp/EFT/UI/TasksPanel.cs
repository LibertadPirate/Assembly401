using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EDC RID: 7900
	public class TasksPanel : UIElement
	{
		// Token: 0x0600F2FB RID: 62203 RVA: 0x005DDCD8 File Offset: 0x005DBED8
		public void Show(InventoryController inventoryController, AbstractQuestControllerClass questController, ISession session, Func<QuestClass, bool> questsAdditionalFilter)
		{
			base.ShowGameObject();
			this.gclass3794_0 = new GClass3794(questController);
			this.abstractQuestControllerClass = questController;
			this.inventoryController_0 = inventoryController;
			this.iSession = session;
			this.profile_0 = session.Profile;
			this.UI.AddDisposable<AddViewListClass>(this.addViewListClass);
			this.string_0 = (TasksPanel.smethod_0() ? Singleton<AbstractGame>.Instance.LocationObjectId : null);
			this.dictionary_1 = this.iSession.LocationSettings.locations;
			this.gclass3797_0 = new GClass3797(false);
			this.gclass3796_0 = new GClass3796(false);
			this.gclass3795_0 = new GClass3795(this.string_0, this.dictionary_1, false);
			if (string.IsNullOrEmpty(this.string_0))
			{
				this.equestsSortType_0 = EQuestsSortType.Status;
				this.bool_0 = true;
			}
			else
			{
				this.equestsSortType_0 = EQuestsSortType.Location;
				this.bool_0 = false;
			}
			this._questsSortPanel.OnSort += this.method_3;
			this.UI.AddDisposable(new Action(this.method_4));
			this.gclass3794_0.OnFavoriteQuestAddedOrRemoved += this.method_2;
			this.UI.AddDisposable(new Action(this.method_5));
			this.ShowQuests(questsAdditionalFilter);
		}

		// Token: 0x0600F2FC RID: 62204 RVA: 0x005DDE1C File Offset: 0x005DC01C
		public void ShowQuests(Func<QuestClass, bool> questsAdditionalFilter)
		{
			TasksPanel.Class3070 @class = new TasksPanel.Class3070();
			@class.tasksPanel_0 = this;
			this.addViewListClass.Dispose();
			List<QuestClass> list = this.abstractQuestControllerClass.Quests.Where(new Func<QuestClass, bool>(TasksPanel.Class3069.class3069_0.method_0)).Where(questsAdditionalFilter).Where(new Func<QuestClass, bool>(@class.method_0)).ToList<QuestClass>();
			if (!list.Any<QuestClass>())
			{
				this._noActiveTasksObject.SetActive(true);
				return;
			}
			this._noActiveTasksObject.SetActive(false);
			foreach (QuestClass questClass in list)
			{
				LocationSettingsClass.Location location;
				bool flag = this.dictionary_1.TryGetValue(questClass.Template.LocationId, out location);
				bool value = (string.IsNullOrEmpty(this.string_0) || !flag || questClass.Template.LocationId == this.string_0 || (((location != null) ? location.Id : null) == "Sandbox" && this.dictionary_1[this.string_0].Id == "Sandbox_high")) && questClass.Template.PlayerGroup == this.profile_0.Side.ToPlayerGroup();
				if (!this.dictionary_0.ContainsKey(questClass))
				{
					this.dictionary_0.Add(questClass, value);
				}
			}
			@class.description = this._notesTaskDescription.InstantiatePrefab(this._notesTaskDescriptionTemplate);
			if (this.gclass3822_0 != null)
			{
				this.gclass3822_0.Dispose();
				this.gclass3822_0 = null;
			}
			this.gclass3822_0 = this.addViewListClass.AddViewList<QuestClass, NotesTask>(list, this._notesTaskTemplate, this._notesTaskContent, new Action<QuestClass, NotesTask>(@class.method_1));
			this._questsSortPanel.Show(this.equestsSortType_0, this.bool_0);
		}

		// Token: 0x0600F2FD RID: 62205 RVA: 0x005DE024 File Offset: 0x005DC224
		public void method_0()
		{
			TasksPanel.Class3072 @class = new TasksPanel.Class3072();
			@class.tasksPanel_0 = this;
			List<QuestClass> keys = this.gclass3822_0.Keys;
			int num = 0;
			foreach (QuestClass questClass in keys)
			{
				if (this.gclass3794_0.IsFavorite(questClass.Id))
				{
					num++;
				}
			}
			int num2 = keys.Count - num;
			bool flag = num > 0 && num2 > 0;
			this._favoriteQuestSeparator.gameObject.SetActive(false);
			if (!flag)
			{
				return;
			}
			@class.targetIndex = num + 1;
			this.WaitOneFrame(new Action(@class.method_0));
		}

		// Token: 0x0600F2FE RID: 62206 RVA: 0x005DE0E8 File Offset: 0x005DC2E8
		public void method_1(RectTransform rectTransform)
		{
			TasksPanel.Class3073 @class = new TasksPanel.Class3073();
			@class.tasksPanel_0 = this;
			@class.rectTransform = rectTransform;
			this.WaitOneFrame(new Action(@class.method_0));
		}

		// Token: 0x0600F2FF RID: 62207 RVA: 0x0021B57C File Offset: 0x0021977C
		public void method_2()
		{
			this.method_3(this.equestsSortType_0, this.bool_0);
		}

		// Token: 0x0600F300 RID: 62208 RVA: 0x005DE11C File Offset: 0x005DC31C
		public void method_3(EQuestsSortType sortType, bool sortDirection)
		{
			this.equestsSortType_0 = sortType;
			this.bool_0 = sortDirection;
			IComparer<QuestClass> comparer;
			switch (this.equestsSortType_0)
			{
			case EQuestsSortType.Trader:
				comparer = new GClass3798(EQuestsSortType.Trader, false);
				break;
			case EQuestsSortType.Type:
				comparer = new GClass3798(EQuestsSortType.Type, false);
				break;
			case EQuestsSortType.Task:
				comparer = new GClass3798(EQuestsSortType.Task, false);
				break;
			case EQuestsSortType.Location:
				comparer = this.gclass3795_0;
				break;
			case EQuestsSortType.Status:
				comparer = this.gclass3796_0;
				break;
			case EQuestsSortType.Progress:
				comparer = this.gclass3797_0;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			List<QuestClass> list = this.gclass3822_0.Keys;
			list.Sort(comparer);
			if (this.bool_0)
			{
				list.Reverse();
			}
			list = list.OrderByDescending(new Func<QuestClass, bool>(this.method_6)).ThenBy(new Func<QuestClass, bool>(this.method_7)).ToList<QuestClass>();
			this.gclass3822_0.UpdateOrder(list);
			this.method_0();
		}

		// Token: 0x0600F301 RID: 62209 RVA: 0x0021B590 File Offset: 0x00219790
		public override void Close()
		{
			this._questsSortPanel.Close();
			this.dictionary_0.Clear();
			base.Close();
		}

		// Token: 0x0600F302 RID: 62210 RVA: 0x005DE1F8 File Offset: 0x005DC3F8
		public static bool smethod_0()
		{
			AbstractGame instance = Singleton<AbstractGame>.Instance;
			return instance is Interface13 || instance is LocalGame;
		}

		// Token: 0x0600F303 RID: 62211 RVA: 0x0021B5AE File Offset: 0x002197AE
		public static bool smethod_1(AbstractQuestControllerClass questController, QuestClass quest)
		{
			return !TasksPanel.smethod_0() || questController.IsQuestForCurrentProfile(quest);
		}

		// Token: 0x0600F305 RID: 62213 RVA: 0x0021B5DE File Offset: 0x002197DE
		[CompilerGenerated]
		public void method_4()
		{
			this._questsSortPanel.OnSort -= this.method_3;
		}

		// Token: 0x0600F306 RID: 62214 RVA: 0x0021B5F7 File Offset: 0x002197F7
		[CompilerGenerated]
		public void method_5()
		{
			this.gclass3794_0.OnFavoriteQuestAddedOrRemoved -= this.method_2;
		}

		// Token: 0x0600F307 RID: 62215 RVA: 0x0021B610 File Offset: 0x00219810
		[CompilerGenerated]
		public bool method_6(QuestClass quest)
		{
			return this.gclass3794_0.IsFavorite(quest.Id);
		}

		// Token: 0x0600F308 RID: 62216 RVA: 0x0021B623 File Offset: 0x00219823
		[CompilerGenerated]
		public bool method_7(QuestClass quest)
		{
			return !this.dictionary_0[quest];
		}

		// Token: 0x0400B9D3 RID: 47571
		[SerializeField]
		private NotesTask _notesTaskTemplate;

		// Token: 0x0400B9D4 RID: 47572
		[SerializeField]
		private GameObject _notesTaskDescriptionTemplate;

		// Token: 0x0400B9D5 RID: 47573
		[SerializeField]
		private GameObject _notesTaskDescription;

		// Token: 0x0400B9D6 RID: 47574
		[SerializeField]
		private QuestsSortPanel _questsSortPanel;

		// Token: 0x0400B9D7 RID: 47575
		[SerializeField]
		private RectTransform _notesTaskContent;

		// Token: 0x0400B9D8 RID: 47576
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x0400B9D9 RID: 47577
		[SerializeField]
		private GameObject _noActiveTasksObject;

		// Token: 0x0400B9DA RID: 47578
		[SerializeField]
		private Transform _favoriteQuestSeparator;

		// Token: 0x0400B9DB RID: 47579
		private EQuestsSortType equestsSortType_0;

		// Token: 0x0400B9DC RID: 47580
		private bool bool_0;

		// Token: 0x0400B9DD RID: 47581
		private readonly Dictionary<QuestClass, bool> dictionary_0 = new Dictionary<QuestClass, bool>();

		// Token: 0x0400B9DE RID: 47582
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B9DF RID: 47583
		private string string_0;

		// Token: 0x0400B9E0 RID: 47584
		private ISession iSession;

		// Token: 0x0400B9E1 RID: 47585
		private Profile profile_0;

		// Token: 0x0400B9E2 RID: 47586
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400B9E3 RID: 47587
		private readonly AddViewListClass addViewListClass = new AddViewListClass();

		// Token: 0x0400B9E4 RID: 47588
		private GClass3797 gclass3797_0;

		// Token: 0x0400B9E5 RID: 47589
		private GClass3796 gclass3796_0;

		// Token: 0x0400B9E6 RID: 47590
		private GClass3795 gclass3795_0;

		// Token: 0x0400B9E7 RID: 47591
		private Dictionary<string, LocationSettingsClass.Location> dictionary_1;

		// Token: 0x0400B9E8 RID: 47592
		private GClass3822<QuestClass, NotesTask> gclass3822_0;

		// Token: 0x0400B9E9 RID: 47593
		private InventoryController inventoryController_0;

		// Token: 0x0400B9EA RID: 47594
		private GClass3794 gclass3794_0;

		// Token: 0x020035CB RID: 13771
		[CompilerGenerated]
		[Serializable]
		public class Class3069
		{
			// Token: 0x06014FA3 RID: 85923 RVA: 0x0025BDA2 File Offset: 0x00259FA2
			public bool method_0(QuestClass x)
			{
				return x.Template != null && (x.QuestStatus == EQuestStatus.Started || x.QuestStatus == EQuestStatus.AvailableForFinish || x.QuestStatus == EQuestStatus.MarkedAsFailed);
			}

			// Token: 0x04011B12 RID: 72466
			public static readonly TasksPanel.Class3069 class3069_0 = new TasksPanel.Class3069();

			// Token: 0x04011B13 RID: 72467
			public static Func<QuestClass, bool> func_0;
		}

		// Token: 0x020035CC RID: 13772
		[CompilerGenerated]
		public class Class3070
		{
			// Token: 0x06014FA5 RID: 85925 RVA: 0x0025BDD3 File Offset: 0x00259FD3
			public bool method_0(QuestClass quest)
			{
				return TasksPanel.smethod_1(this.tasksPanel_0.abstractQuestControllerClass, quest);
			}

			// Token: 0x06014FA6 RID: 85926 RVA: 0x007045E4 File Offset: 0x007027E4
			public void method_1(QuestClass quest, NotesTask view)
			{
				TasksPanel.Class3071 @class = new TasksPanel.Class3071();
				@class.class3070_0 = this;
				@class.view = view;
				@class.view.Show(quest, this.tasksPanel_0.iSession, this.tasksPanel_0.inventoryController_0, this.tasksPanel_0.abstractQuestControllerClass, this.description, this.tasksPanel_0.gclass3794_0, this.tasksPanel_0.dictionary_0[quest]);
				@class.view.OnSelected += this.tasksPanel_0.method_1;
				this.tasksPanel_0.addViewListClass.AddDisposable(new Action(@class.method_0));
			}

			// Token: 0x04011B14 RID: 72468
			public TasksPanel tasksPanel_0;

			// Token: 0x04011B15 RID: 72469
			public NotesTaskDescriptionShort description;
		}

		// Token: 0x020035CD RID: 13773
		[CompilerGenerated]
		public class Class3071
		{
			// Token: 0x06014FA8 RID: 85928 RVA: 0x0025BDEE File Offset: 0x00259FEE
			public void method_0()
			{
				this.view.OnSelected -= this.class3070_0.tasksPanel_0.method_1;
			}

			// Token: 0x04011B16 RID: 72470
			public NotesTask view;

			// Token: 0x04011B17 RID: 72471
			public TasksPanel.Class3070 class3070_0;
		}

		// Token: 0x020035CE RID: 13774
		[CompilerGenerated]
		public class Class3072
		{
			// Token: 0x06014FAA RID: 85930 RVA: 0x0025BE19 File Offset: 0x0025A019
			public void method_0()
			{
				this.tasksPanel_0._favoriteQuestSeparator.gameObject.SetActive(true);
				this.tasksPanel_0._favoriteQuestSeparator.SetSiblingIndex(this.targetIndex);
			}

			// Token: 0x04011B18 RID: 72472
			public TasksPanel tasksPanel_0;

			// Token: 0x04011B19 RID: 72473
			public int targetIndex;
		}

		// Token: 0x020035CF RID: 13775
		[CompilerGenerated]
		public class Class3073
		{
			// Token: 0x06014FAC RID: 85932 RVA: 0x0070468C File Offset: 0x0070288C
			public void method_0()
			{
				this.tasksPanel_0._scrollRect.KeepChildInScrollViewPort(this.rectTransform, EMoveDirection.None, default(Vector2));
			}

			// Token: 0x04011B1A RID: 72474
			public TasksPanel tasksPanel_0;

			// Token: 0x04011B1B RID: 72475
			public RectTransform rectTransform;
		}
	}
}
