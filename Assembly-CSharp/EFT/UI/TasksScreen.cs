using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EDE RID: 7902
	public class TasksScreen : UIElement
	{
		// Token: 0x140003F5 RID: 1013
		// (add) Token: 0x0600F309 RID: 62217 RVA: 0x005DE220 File Offset: 0x005DC420
		// (remove) Token: 0x0600F30A RID: 62218 RVA: 0x005DE258 File Offset: 0x005DC458
		public event Action OnBackButtonClick;

		// Token: 0x170028FF RID: 10495
		// (get) Token: 0x0600F30B RID: 62219 RVA: 0x0021B634 File Offset: 0x00219834
		public bool SelectedItemInRaidStash
		{
			get
			{
				return this._selectedItemView != null && this._inventoryController.Inventory.QuestRaidItems.Grid.Contains(this._selectedItemView.Item);
			}
		}

		// Token: 0x17002900 RID: 10496
		// (get) Token: 0x0600F30C RID: 62220 RVA: 0x0021B66B File Offset: 0x0021986B
		public string RaidQuestWarningText
		{
			get
			{
				if (GClass2340.InRaid)
				{
					return "You need to survive and exit from the location to save and move these items to a special stash for quest items.".Localized(null);
				}
				return "These items will be lost if you do not survive in the next raid. You can move them to a special stash for quest items.".Localized(null);
			}
		}

		// Token: 0x0600F30D RID: 62221 RVA: 0x005DE290 File Offset: 0x005DC490
		public void Awake()
		{
			this._defaultQuestsToggleSpawner.SpawnedObject.onValueChanged.AddListener(delegate(bool arg)
			{
				if (!arg)
				{
					return;
				}
				if (this._questsAdditionalFilter == new Func<QuestClass, bool>(TasksScreen.IsRegularQuest))
				{
					return;
				}
				this._questsAdditionalFilter = new Func<QuestClass, bool>(TasksScreen.IsRegularQuest);
				this._tasksPanel.ShowQuests(this._questsAdditionalFilter);
			});
			this._dailyQuestsToggleSpawner.SpawnedObject.onValueChanged.AddListener(delegate(bool arg)
			{
				if (!arg)
				{
					return;
				}
				if (this._questsAdditionalFilter == new Func<QuestClass, bool>(TasksScreen.IsDailyQuest))
				{
					return;
				}
				this._questsAdditionalFilter = new Func<QuestClass, bool>(TasksScreen.IsDailyQuest);
				this._tasksPanel.ShowQuests(this._questsAdditionalFilter);
			});
			this._notesToggleSpawner.SpawnedObject.onValueChanged.AddListener(delegate(bool arg)
			{
				this._notesPart.SetActive(arg);
				this._questItemsPart.SetActive(!arg);
			});
			this._questItemsToggleSpawner.SpawnedObject.onValueChanged.AddListener(delegate(bool arg)
			{
				this._questItemsPart.SetActive(arg);
				this._notesPart.SetActive(!arg);
			});
			this._backButton.OnClick.AddListener(delegate()
			{
				Action onBackButtonClick = this.OnBackButtonClick;
				if (onBackButtonClick == null)
				{
					return;
				}
				onBackButtonClick();
			});
			this._addNoteButton.OnClick.AddListener(new UnityAction(this.StartAddNote));
			HoverTrigger orAddComponent = this._warningImage.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += delegate(PointerEventData arg)
			{
				this._tooltip.Show(this.RaidQuestWarningText, null, 0f, null);
			};
			orAddComponent.OnHoverEnd += delegate(PointerEventData arg)
			{
				this._tooltip.Close();
			};
			this._transferButtonSpawner.OnClick.AddListener(delegate()
			{
				Item item = this._selectedItemView.Item;
				GClass3393 to = this.SelectedItemInRaidStash ? this._inventoryController.Inventory.QuestStashItems.Grid.FindLocationForItem(item) : this._inventoryController.Inventory.QuestRaidItems.Grid.FindLocationForItem(item);
				this._inventoryController.TryRunNetworkTransaction(InteractionsHandlerClass.Move(item, to, this._inventoryController, true), null);
				this.QuestItemSelectedHandler(null);
			});
			this._searchField.onValueChanged.AddListener(new UnityAction<string>(this.OnSearchTextChanged));
		}

		// Token: 0x0600F30E RID: 62222 RVA: 0x005DE3C4 File Offset: 0x005DC5C4
		public void Show(InventoryController inventoryController, AbstractQuestControllerClass questController, ISession session, NotesManagerClass notesManager, bool isInventoryBlocked)
		{
			ItemUiContext instance = ItemUiContext.Instance;
			this._tooltip = instance.Tooltip;
			this._inventoryController = inventoryController;
			this._inventoryController.StopProcesses();
			instance.CloseAllWindows();
			this._notesManager = notesManager;
			if (this._inventoryBlocker != null)
			{
				this._inventoryBlocker.gameObject.SetActive(isInventoryBlocked);
			}
			this._questRaidItem = this._inventoryController.Inventory.QuestRaidItems;
			this._questStashItem = this._inventoryController.Inventory.QuestStashItems;
			this._questController = questController;
			this._session = session;
			this._questsAdditionalFilter = new Func<QuestClass, bool>(TasksScreen.IsRegularQuest);
			base.ShowGameObject();
			this.CleanNotes();
			this.CreateNotes();
			TasksScreen.OnQuestItemSelected = (Action<QuestItemView>)Delegate.Combine(TasksScreen.OnQuestItemSelected, new Action<QuestItemView>(this.QuestItemSelectedHandler));
			this.QuestItemSelectedHandler(null);
			this._tasksPanel.Show(this._inventoryController, this._questController, this._session, this._questsAdditionalFilter);
			if (this._questRaidItem != null)
			{
				this._questRaidGrid.Show(this._questRaidItem.Grids[0], new GClass3453(this._questRaidItem, EItemViewType.Quest), this._inventoryController, instance, null, false);
			}
			if (this._questStashItem != null)
			{
				this._questStashGrid.Show(this._questStashItem.Grids[0], new GClass3453(this._questStashItem, EItemViewType.Quest), this._inventoryController, instance, null, false);
			}
			this._questItemsToggleSpawner.Boolean_0 = true;
			this._defaultQuestsToggleSpawner.Boolean_0 = true;
			this._transferCanvasGroup.SetUnlockStatus(!GClass2340.InRaid, true);
			this.UI.AddDisposable(this._notesManager.TransactionInProcess.Bind(delegate(bool newValue)
			{
				this._notesIsBusySpinner.SetActive(newValue);
				this._notesCanvasGroup.alpha = (newValue ? 0.6f : 1f);
				this._notesCanvasGroup.interactable = !newValue;
				this._addNoteButton.Interactable = (!newValue && this._notesManager.Notes.Count < 50);
				this._notesCounter.text = this._notesManager.Notes.Count.ToString() + "/" + 50.ToString();
			}));
		}

		// Token: 0x0600F30F RID: 62223 RVA: 0x005DE58C File Offset: 0x005DC78C
		public void QuestItemSelectedHandler([CanBeNull] QuestItemView itemView)
		{
			if (this._selectedItemView != null)
			{
				this._selectedItemView.SetSelectedStatus(false);
			}
			this._selectedItemView = itemView;
			if (this._selectedItemView != null)
			{
				this._selectedItemView.SetSelectedStatus(true);
			}
			this._transferButtonSpawner.gameObject.SetActive(this._selectedItemView != null);
			this._transferIcon.gameObject.SetActive(this._selectedItemView != null);
			if (this._selectedItemView != null)
			{
				this._transferIcon.sprite = (this.SelectedItemInRaidStash ? this._downTransferSprite : this._upTransferSprite);
			}
		}

		// Token: 0x0600F310 RID: 62224 RVA: 0x005DE63C File Offset: 0x005DC83C
		public void CreateNotes()
		{
			foreach (GClass3107 note in this._notesManager.Notes)
			{
				this.CreateNote(note);
			}
		}

		// Token: 0x0600F311 RID: 62225 RVA: 0x005DE690 File Offset: 0x005DC890
		public void CleanNotes()
		{
			foreach (JournalNote journalNote in this._notes)
			{
				UnityEngine.Object.Destroy(journalNote.gameObject);
			}
			this._notes.Clear();
		}

		// Token: 0x0600F312 RID: 62226 RVA: 0x0021B68B File Offset: 0x0021988B
		public void StartAddNote()
		{
			this._noteWindow.Show(new Action<string>(this.method_0), delegate
			{
				this._noteWindow.Hide();
			});
		}

		// Token: 0x0600F313 RID: 62227 RVA: 0x005DE6F4 File Offset: 0x005DC8F4
		public void CreateNote(GClass3107 note)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._noteTemplate.gameObject, this._notesContent, false);
			gameObject.transform.SetAsFirstSibling();
			JournalNote component = gameObject.GetComponent<JournalNote>();
			component.Init(new Action<GClass3107>(this.StartEditNote), new Action<GClass3107>(this.DestroyNote));
			component.Show(note);
			this._notes.Add(component);
		}

		// Token: 0x0600F314 RID: 62228 RVA: 0x005DE75C File Offset: 0x005DC95C
		[CanBeNull]
		public JournalNote GetNoteView(GClass3107 note)
		{
			return this._notes.FirstOrDefault((JournalNote journalNote) => journalNote.Note == note);
		}

		// Token: 0x0600F315 RID: 62229 RVA: 0x005DE790 File Offset: 0x005DC990
		public void StartEditNote(GClass3107 note)
		{
			TasksScreen.Class3076 @class = new TasksScreen.Class3076();
			@class.tasksScreen_0 = this;
			@class.note = note;
			this._noteWindow.Show(new Action<string>(@class.method_0), delegate
			{
				@class.tasksScreen_0._noteWindow.Hide();
			});
			this._noteWindow.FillData(@class.note);
		}

		// Token: 0x0600F316 RID: 62230 RVA: 0x005DE7E8 File Offset: 0x005DC9E8
		public void DestroyNote(GClass3107 note)
		{
			TasksScreen.<DestroyNote>d__62 <DestroyNote>d__;
			<DestroyNote>d__.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			<DestroyNote>d__.tasksScreen_0 = this;
			<DestroyNote>d__.note = note;
			<DestroyNote>d__.int_0 = -1;
			<DestroyNote>d__.asyncVoidMethodBuilder_0.Start<TasksScreen.<DestroyNote>d__62>(ref <DestroyNote>d__);
		}

		// Token: 0x0600F317 RID: 62231 RVA: 0x005DE828 File Offset: 0x005DCA28
		public void OnSearchTextChanged(string newText)
		{
			foreach (JournalNote journalNote in this._notes)
			{
				journalNote.gameObject.SetActive(string.IsNullOrEmpty(newText) || journalNote.Note.Text.IndexOf(newText, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			TMP_Text notesCounter = this._notesCounter;
			string text;
			if (!string.IsNullOrEmpty(newText))
			{
				text = this._notes.Count((JournalNote x) => x.isActiveAndEnabled).ToString() + "/" + this._notes.Count.ToString();
			}
			else
			{
				text = this._notes.Count.ToString() + "/" + 50.ToString();
			}
			notesCounter.text = text;
		}

		// Token: 0x0600F318 RID: 62232 RVA: 0x005DE930 File Offset: 0x005DCB30
		public override void Close()
		{
			if (this._questRaidItem != null)
			{
				this._questRaidGrid.Close();
			}
			if (this._questStashItem != null)
			{
				this._questStashGrid.Close();
			}
			TasksScreen.OnQuestItemSelected = (Action<QuestItemView>)Delegate.Remove(TasksScreen.OnQuestItemSelected, new Action<QuestItemView>(this.QuestItemSelectedHandler));
			this.QuestItemSelectedHandler(null);
			this._tasksPanel.Close();
			this._tooltip.Close();
			base.Close();
		}

		// Token: 0x0600F319 RID: 62233 RVA: 0x0021B6B0 File Offset: 0x002198B0
		public static bool IsRegularQuest(QuestClass quest)
		{
			return !(quest is GClass3996);
		}

		// Token: 0x0600F31A RID: 62234 RVA: 0x0021B6BE File Offset: 0x002198BE
		public static bool IsDailyQuest(QuestClass quest)
		{
			return quest is GClass3996;
		}

		// Token: 0x0600F326 RID: 62246 RVA: 0x005DEBA4 File Offset: 0x005DCDA4
		[CompilerGenerated]
		public void method_0(string text)
		{
			TasksScreen.Struct1122 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.tasksScreen_0 = this;
			@struct.text = text;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TasksScreen.Struct1122>(ref @struct);
		}

		// Token: 0x0400B9F2 RID: 47602
		[SerializeField]
		private UIAnimatedToggleSpawner _defaultQuestsToggleSpawner;

		// Token: 0x0400B9F3 RID: 47603
		[SerializeField]
		private UIAnimatedToggleSpawner _dailyQuestsToggleSpawner;

		// Token: 0x0400B9F4 RID: 47604
		[SerializeField]
		private UIAnimatedToggleSpawner _notesToggleSpawner;

		// Token: 0x0400B9F5 RID: 47605
		[SerializeField]
		private UIAnimatedToggleSpawner _questItemsToggleSpawner;

		// Token: 0x0400B9F6 RID: 47606
		[SerializeField]
		private GameObject _inventoryBlocker;

		// Token: 0x0400B9F7 RID: 47607
		[SerializeField]
		private GameObject _notesPart;

		// Token: 0x0400B9F8 RID: 47608
		[SerializeField]
		private GameObject _questItemsPart;

		// Token: 0x0400B9F9 RID: 47609
		[SerializeField]
		private TasksPanel _tasksPanel;

		// Token: 0x0400B9FA RID: 47610
		[SerializeField]
		private NoteWindow _noteWindow;

		// Token: 0x0400B9FB RID: 47611
		[SerializeField]
		private GameObject _notesIsBusySpinner;

		// Token: 0x0400B9FC RID: 47612
		[SerializeField]
		private CanvasGroup _notesCanvasGroup;

		// Token: 0x0400B9FD RID: 47613
		[SerializeField]
		private JournalNote _noteTemplate;

		// Token: 0x0400B9FE RID: 47614
		[SerializeField]
		private RectTransform _notesContent;

		// Token: 0x0400B9FF RID: 47615
		[SerializeField]
		private DefaultUIButton _addNoteButton;

		// Token: 0x0400BA00 RID: 47616
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400BA01 RID: 47617
		[SerializeField]
		[Space]
		private GridView _questRaidGrid;

		// Token: 0x0400BA02 RID: 47618
		[SerializeField]
		private GridView _questStashGrid;

		// Token: 0x0400BA03 RID: 47619
		[SerializeField]
		private CanvasGroup _transferCanvasGroup;

		// Token: 0x0400BA04 RID: 47620
		[SerializeField]
		private DefaultUIButton _transferButtonSpawner;

		// Token: 0x0400BA05 RID: 47621
		[SerializeField]
		private Image _transferIcon;

		// Token: 0x0400BA06 RID: 47622
		[SerializeField]
		private Sprite _downTransferSprite;

		// Token: 0x0400BA07 RID: 47623
		[SerializeField]
		private Sprite _upTransferSprite;

		// Token: 0x0400BA08 RID: 47624
		[SerializeField]
		private Image _warningImage;

		// Token: 0x0400BA09 RID: 47625
		[SerializeField]
		private GameObject _noActiveTasksObject;

		// Token: 0x0400BA0A RID: 47626
		[SerializeField]
		private TextMeshProUGUI _notesCounter;

		// Token: 0x0400BA0B RID: 47627
		[SerializeField]
		private TMP_InputField _searchField;

		// Token: 0x0400BA0C RID: 47628
		private EQuestsSortType _sortType;

		// Token: 0x0400BA0D RID: 47629
		private bool _sortAscend;

		// Token: 0x0400BA0F RID: 47631
		private SimpleTooltip _tooltip;

		// Token: 0x0400BA10 RID: 47632
		public static Action<QuestItemView> OnQuestItemSelected;

		// Token: 0x0400BA11 RID: 47633
		private QuestItemView _selectedItemView;

		// Token: 0x0400BA12 RID: 47634
		private InventoryController _inventoryController;

		// Token: 0x0400BA13 RID: 47635
		private NotesManagerClass _notesManager;

		// Token: 0x0400BA14 RID: 47636
		private readonly List<JournalNote> _notes = new List<JournalNote>();

		// Token: 0x0400BA15 RID: 47637
		private CompoundItem _questRaidItem;

		// Token: 0x0400BA16 RID: 47638
		private CompoundItem _questStashItem;

		// Token: 0x0400BA17 RID: 47639
		private string _currentLocationId;

		// Token: 0x0400BA18 RID: 47640
		private ISession _session;

		// Token: 0x0400BA19 RID: 47641
		private AbstractQuestControllerClass _questController;

		// Token: 0x0400BA1A RID: 47642
		private Func<QuestClass, bool> _questsAdditionalFilter;

		// Token: 0x0400BA1B RID: 47643
		private GClass3797 _questProgressComparer;

		// Token: 0x0400BA1C RID: 47644
		private GClass3796 _questStatusComparer;

		// Token: 0x0400BA1D RID: 47645
		private GClass3795 _questLocationComparer;

		// Token: 0x0400BA1E RID: 47646
		private Dictionary<string, LocationSettingsClass.Location> _locations;

		// Token: 0x0400BA1F RID: 47647
		private GClass3822<QuestClass, NotesTask> _questsViewList;

		// Token: 0x020035D0 RID: 13776
		public class TasksTabController : GClass3800<TasksScreen>
		{
			// Token: 0x06014FAD RID: 85933 RVA: 0x0025BE4F File Offset: 0x0025A04F
			public TasksTabController(TasksScreen tasksTab, InventoryController inventoryController, AbstractQuestControllerClass questController, ISession session, NotesManagerClass notesManager, bool isInventoryBlocked) : base(tasksTab)
			{
				this.InventoryController = inventoryController;
				this.QuestController = questController;
				this.Session = session;
				this.NotesManager = notesManager;
				this.IsInventoryBlocked = isInventoryBlocked;
			}

			// Token: 0x06014FAE RID: 85934 RVA: 0x0025BE7E File Offset: 0x0025A07E
			public override void Show()
			{
				this.Gparam_0.Show(this.InventoryController, this.QuestController, this.Session, this.NotesManager, this.IsInventoryBlocked);
			}

			// Token: 0x04011B1C RID: 72476
			[NonSerialized]
			public InventoryController InventoryController;

			// Token: 0x04011B1D RID: 72477
			[NonSerialized]
			public AbstractQuestControllerClass QuestController;

			// Token: 0x04011B1E RID: 72478
			[NonSerialized]
			public ISession Session;

			// Token: 0x04011B1F RID: 72479
			[NonSerialized]
			public NotesManagerClass NotesManager;

			// Token: 0x04011B20 RID: 72480
			[NonSerialized]
			public bool IsInventoryBlocked;
		}

		// Token: 0x020035D2 RID: 13778
		[CompilerGenerated]
		[Serializable]
		public class Class3074
		{
			// Token: 0x06014FB3 RID: 85939 RVA: 0x0025BECB File Offset: 0x0025A0CB
			public bool <OnSearchTextChanged>b__63_0(JournalNote x)
			{
				return x.isActiveAndEnabled;
			}

			// Token: 0x04011B28 RID: 72488
			public static readonly TasksScreen.Class3074 class3074_0 = new TasksScreen.Class3074();

			// Token: 0x04011B29 RID: 72489
			public static Func<JournalNote, bool> func_0;
		}

		// Token: 0x020035D3 RID: 13779
		[CompilerGenerated]
		public class Class3075
		{
			// Token: 0x06014FB5 RID: 85941 RVA: 0x0025BEDB File Offset: 0x0025A0DB
			public bool <GetNoteView>b__0(JournalNote journalNote)
			{
				return journalNote.Note == this.note;
			}

			// Token: 0x04011B2A RID: 72490
			public GClass3107 note;
		}

		// Token: 0x020035D4 RID: 13780
		[CompilerGenerated]
		public class Class3076
		{
			// Token: 0x06014FB7 RID: 85943 RVA: 0x0025BEF3 File Offset: 0x0025A0F3
			public void <StartEditNote>b__0()
			{
				this.tasksScreen_0._noteWindow.Hide();
			}

			// Token: 0x06014FB8 RID: 85944 RVA: 0x0070483C File Offset: 0x00702A3C
			public void method_0(string text)
			{
				TasksScreen.Class3076.Struct1123 @struct;
				@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
				@struct.class3076_0 = this;
				@struct.text = text;
				@struct.int_0 = -1;
				@struct.asyncVoidMethodBuilder_0.Start<TasksScreen.Class3076.Struct1123>(ref @struct);
			}

			// Token: 0x04011B2B RID: 72491
			public TasksScreen tasksScreen_0;

			// Token: 0x04011B2C RID: 72492
			public GClass3107 note;

			// Token: 0x02003AD5 RID: 15061
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1123 : IAsyncStateMachine
			{
				// Token: 0x060161EE RID: 90606 RVA: 0x0073BBC8 File Offset: 0x00739DC8
				public void MoveNext()
				{
					int num = this.int_0;
					TasksScreen.Class3076 @class = this.class3076_0;
					try
					{
						if (num != 0)
						{
							@class.tasksScreen_0._noteWindow.Hide();
							if (string.IsNullOrEmpty(this.text))
							{
								@class.tasksScreen_0.DestroyNote(@class.note);
								goto IL_16A;
							}
							this.Gclass1491_0 = new GClass1491<NotesManagerClass>(@class.tasksScreen_0._notesManager);
						}
						try
						{
							TaskAwaiter<IResult> taskAwaiter_;
							if (num != 0)
							{
								@class.note.Text = this.text;
								int index = @class.tasksScreen_0._notesManager.Notes.IndexOf(@class.note);
								taskAwaiter_ = @class.tasksScreen_0._inventoryController.TryRunNetworkTransaction(@class.tasksScreen_0._notesManager.EditNote(index, @class.note, true), null).GetAwaiter();
								if (!taskAwaiter_.IsCompleted)
								{
									int num2 = 0;
									num = 0;
									this.int_0 = num2;
									this.TaskAwaiter_0 = taskAwaiter_;
									this.asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<IResult>, TasksScreen.Class3076.Struct1123>(ref taskAwaiter_, ref this);
									return;
								}
							}
							else
							{
								taskAwaiter_ = this.TaskAwaiter_0;
								this.TaskAwaiter_0 = default(TaskAwaiter<IResult>);
								int num3 = -1;
								num = -1;
								this.int_0 = num3;
							}
							taskAwaiter_.GetResult();
							@class.tasksScreen_0.GetNoteView(@class.note).Show(@class.note);
						}
						finally
						{
							if (num < 0 && this.Gclass1491_0 != null)
							{
								((IDisposable)this.Gclass1491_0).Dispose();
							}
						}
						this.Gclass1491_0 = null;
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncVoidMethodBuilder_0.SetException(exception);
						return;
					}
					IL_16A:
					this.int_0 = -2;
					this.asyncVoidMethodBuilder_0.SetResult();
				}

				// Token: 0x060161EF RID: 90607 RVA: 0x00269D0A File Offset: 0x00267F0A
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012C99 RID: 76953
				public int int_0;

				// Token: 0x04012C9A RID: 76954
				public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

				// Token: 0x04012C9B RID: 76955
				public TasksScreen.Class3076 class3076_0;

				// Token: 0x04012C9C RID: 76956
				public string text;

				// Token: 0x04012C9D RID: 76957
				[NonSerialized]
				public GClass1491<NotesManagerClass> Gclass1491_0;

				// Token: 0x04012C9E RID: 76958
				[NonSerialized]
				public TaskAwaiter<IResult> TaskAwaiter_0;
			}
		}
	}
}
