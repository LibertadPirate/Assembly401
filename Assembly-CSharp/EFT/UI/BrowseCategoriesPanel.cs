using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F08 RID: 7944
	public class BrowseCategoriesPanel : UIElement
	{
		// Token: 0x140003FA RID: 1018
		// (add) Token: 0x0600F449 RID: 62537 RVA: 0x005E3AFC File Offset: 0x005E1CFC
		// (remove) Token: 0x0600F44A RID: 62538 RVA: 0x005E3B34 File Offset: 0x005E1D34
		public event Action Event_0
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

		// Token: 0x140003FB RID: 1019
		// (add) Token: 0x0600F44B RID: 62539 RVA: 0x005E3B6C File Offset: 0x005E1D6C
		// (remove) Token: 0x0600F44C RID: 62540 RVA: 0x005E3BA4 File Offset: 0x005E1DA4
		public event Action OnFiltered
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002919 RID: 10521
		// (get) Token: 0x0600F44D RID: 62541 RVA: 0x0021C68A File Offset: 0x0021A88A
		public virtual string FilterString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700291A RID: 10522
		// (get) Token: 0x0600F44E RID: 62542 RVA: 0x0021C691 File Offset: 0x0021A891
		// (set) Token: 0x0600F44F RID: 62543 RVA: 0x0021C699 File Offset: 0x0021A899
		public GClass1625 FilteredNodes { get; set; }

		// Token: 0x1700291B RID: 10523
		// (get) Token: 0x0600F450 RID: 62544 RVA: 0x0021C6A2 File Offset: 0x0021A8A2
		// (set) Token: 0x0600F451 RID: 62545 RVA: 0x0021C6AA File Offset: 0x0021A8AA
		public SimpleContextMenu ContextMenu { get; set; }

		// Token: 0x1700291C RID: 10524
		// (get) Token: 0x0600F452 RID: 62546 RVA: 0x0021C6B3 File Offset: 0x0021A8B3
		// (set) Token: 0x0600F453 RID: 62547 RVA: 0x0021C6BB File Offset: 0x0021A8BB
		public RagFairClass Ragfair { get; set; }

		// Token: 0x1700291D RID: 10525
		// (get) Token: 0x0600F454 RID: 62548 RVA: 0x0021C6C4 File Offset: 0x0021A8C4
		// (set) Token: 0x0600F455 RID: 62549 RVA: 0x0021C6CC File Offset: 0x0021A8CC
		public HandbookClass Handbook { get; set; }

		// Token: 0x1700291E RID: 10526
		// (get) Token: 0x0600F456 RID: 62550 RVA: 0x0021C6D5 File Offset: 0x0021A8D5
		public virtual bool DisplayLoadingStatus
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700291F RID: 10527
		// (get) Token: 0x0600F457 RID: 62551 RVA: 0x0021C6D8 File Offset: 0x0021A8D8
		// (set) Token: 0x0600F458 RID: 62552 RVA: 0x0021C6E0 File Offset: 0x0021A8E0
		public GClass1625 GClass1625_0 { get; set; }

		// Token: 0x17002920 RID: 10528
		// (get) Token: 0x0600F459 RID: 62553 RVA: 0x0021C6E9 File Offset: 0x0021A8E9
		// (set) Token: 0x0600F45A RID: 62554 RVA: 0x0021C6F1 File Offset: 0x0021A8F1
		public EViewListType EViewListType_0 { get; set; }

		// Token: 0x17002921 RID: 10529
		// (get) Token: 0x0600F45B RID: 62555 RVA: 0x0021C6FA File Offset: 0x0021A8FA
		// (set) Token: 0x0600F45C RID: 62556 RVA: 0x0021C702 File Offset: 0x0021A902
		public EWindowType WindowType { get; set; }

		// Token: 0x0600F45D RID: 62557 RVA: 0x0021C70B File Offset: 0x0021A90B
		public virtual void Awake()
		{
			this.SearchInputField.onValueChanged.AddListener(new UnityAction<string>(this.method_2));
		}

		// Token: 0x0600F45E RID: 62558 RVA: 0x005E3BDC File Offset: 0x005E1DDC
		public void Show(RagFairClass ragfair, HandbookClass handbook, GClass1625 nodes, GClass1625 filteredNodes, [CanBeNull] SimpleContextMenu contextMenu, EViewListType viewListType, EWindowType windowType, Action<NodeBaseView, string> onSelection)
		{
			this.Ragfair = ragfair;
			this.Handbook = handbook;
			this.GClass1625_0 = nodes;
			this.FilteredNodes = filteredNodes;
			this.ContextMenu = contextMenu;
			this.EViewListType_0 = viewListType;
			this.WindowType = windowType;
			this.OnSelection = onSelection;
			if (this._loader != null)
			{
				this._loader.SetActive(false);
			}
			base.ShowGameObject();
		}

		// Token: 0x0600F45F RID: 62559 RVA: 0x005E3C48 File Offset: 0x005E1E48
		[CanBeNull]
		public NodeBaseView GetNode(string id)
		{
			NodeBaseView nodeBaseView;
			if (this.ViewNodes.TryGetValue(id, out nodeBaseView) && nodeBaseView.gameObject.activeSelf)
			{
				return nodeBaseView;
			}
			return this.method_0(id, this.ViewNodes.Values);
		}

		// Token: 0x0600F460 RID: 62560 RVA: 0x005E3C88 File Offset: 0x005E1E88
		[CanBeNull]
		public NodeBaseView method_0(string id, [CanBeNull] IEnumerable<NodeBaseView> selection)
		{
			BrowseCategoriesPanel.Class3101 @class = new BrowseCategoriesPanel.Class3101();
			@class.id = id;
			if (selection == null)
			{
				return null;
			}
			CategoryView categoryView = selection.Where(new Func<NodeBaseView, bool>(BrowseCategoriesPanel.Class3100.class3100_0.method_0)).FirstOrDefault(new Func<NodeBaseView, bool>(@class.method_0)) as CategoryView;
			if (categoryView == null)
			{
				return null;
			}
			IEnumerable<NodeBaseView> selection2 = categoryView.OpenCategory();
			NodeBaseView nodeBaseView;
			if (this.ViewNodes.TryGetValue(@class.id, out nodeBaseView) && nodeBaseView.gameObject.activeSelf)
			{
				return nodeBaseView;
			}
			return this.method_0(@class.id, selection2);
		}

		// Token: 0x0600F461 RID: 62561 RVA: 0x005E3D28 File Offset: 0x005E1F28
		[CanBeNull]
		public NodeBaseView SelectNode(string id)
		{
			NodeBaseView node = this.GetNode(id);
			if (node != null)
			{
				node.SelectView();
			}
			return node;
		}

		// Token: 0x0600F462 RID: 62562 RVA: 0x005E3D50 File Offset: 0x005E1F50
		public Task Filter(string value)
		{
			BrowseCategoriesPanel.Struct1135 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.browseCategoriesPanel_0 = this;
			@struct.value = value;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BrowseCategoriesPanel.Struct1135>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F463 RID: 62563 RVA: 0x0021C729 File Offset: 0x0021A929
		public void method_1(bool status)
		{
			if (!this.DisplayLoadingStatus)
			{
				return;
			}
			this._loader.SetActive(status);
			this._searchIcon.SetActive(!status);
		}

		// Token: 0x0600F464 RID: 62564 RVA: 0x0021C74F File Offset: 0x0021A94F
		public virtual void FilterHandler()
		{
			this.FilteredNodes.Clear();
			this.ViewNodes.Clear();
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600F465 RID: 62565 RVA: 0x0021C777 File Offset: 0x0021A977
		public virtual bool Allowed(EntityNodeClass node)
		{
			return true;
		}

		// Token: 0x0600F466 RID: 62566 RVA: 0x005E3D9C File Offset: 0x005E1F9C
		public override void Close()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.SearchInputField.text = string.Empty;
			GClass1625 filteredNodes = this.FilteredNodes;
			if (filteredNodes != null)
			{
				filteredNodes.Clear();
			}
			this.ViewNodes.Clear();
			base.Close();
		}

		// Token: 0x0600F468 RID: 62568 RVA: 0x005E3DEC File Offset: 0x005E1FEC
		[CompilerGenerated]
		public void method_2(string arg)
		{
			BrowseCategoriesPanel.Struct1134 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.browseCategoriesPanel_0 = this;
			@struct.arg = arg;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<BrowseCategoriesPanel.Struct1134>(ref @struct);
		}

		// Token: 0x0400BB1A RID: 47898
		protected const string QUEST_CATEGORY_ID = "5b619f1a86f77450a702a6f3";

		// Token: 0x0400BB1B RID: 47899
		private const int int_0 = 3;

		// Token: 0x0400BB1C RID: 47900
		private const float float_0 = 1f;

		// Token: 0x0400BB1D RID: 47901
		private const int int_1 = 10;

		// Token: 0x0400BB1E RID: 47902
		[SerializeField]
		protected TMP_InputField SearchInputField;

		// Token: 0x0400BB1F RID: 47903
		[SerializeField]
		protected CombinedView CombinedCategoryView;

		// Token: 0x0400BB20 RID: 47904
		[SerializeField]
		protected RectTransform CategoryViewsContainer;

		// Token: 0x0400BB21 RID: 47905
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400BB22 RID: 47906
		[SerializeField]
		private GameObject _searchIcon;

		// Token: 0x0400BB23 RID: 47907
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400BB24 RID: 47908
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x0400BB25 RID: 47909
		[CompilerGenerated]
		private GClass1625 gclass1625_0;

		// Token: 0x0400BB26 RID: 47910
		[CompilerGenerated]
		private SimpleContextMenu simpleContextMenu_0;

		// Token: 0x0400BB27 RID: 47911
		[CompilerGenerated]
		private RagFairClass ragFairClass;

		// Token: 0x0400BB28 RID: 47912
		[CompilerGenerated]
		private HandbookClass handbookClass;

		// Token: 0x0400BB29 RID: 47913
		[CompilerGenerated]
		private GClass1625 gclass1625_1;

		// Token: 0x0400BB2A RID: 47914
		[CompilerGenerated]
		private EViewListType eviewListType_0;

		// Token: 0x0400BB2B RID: 47915
		[CompilerGenerated]
		private EWindowType ewindowType_0;

		// Token: 0x0400BB2C RID: 47916
		protected readonly Dictionary<string, NodeBaseView> ViewNodes = new Dictionary<string, NodeBaseView>();

		// Token: 0x0400BB2D RID: 47917
		protected GClass3821<EntityNodeClass, CombinedView> ViewList;

		// Token: 0x0400BB2E RID: 47918
		protected Action<NodeBaseView, string> OnSelection;

		// Token: 0x0400BB2F RID: 47919
		private bool bool_0;

		// Token: 0x0400BB30 RID: 47920
		private string string_0;

		// Token: 0x0400BB31 RID: 47921
		private bool bool_1;

		// Token: 0x020035FC RID: 13820
		[CompilerGenerated]
		[Serializable]
		public class Class3100
		{
			// Token: 0x0601501A RID: 86042 RVA: 0x0025C3C0 File Offset: 0x0025A5C0
			public bool method_0(NodeBaseView nodeView)
			{
				return nodeView.Node != null;
			}

			// Token: 0x0601501B RID: 86043 RVA: 0x0025C3CB File Offset: 0x0025A5CB
			public IEnumerable<EntityNodeClass> method_1(EntityNodeClass y)
			{
				return y.Children;
			}

			// Token: 0x0601501C RID: 86044 RVA: 0x0025C3D3 File Offset: 0x0025A5D3
			public IEnumerable<EntityNodeClass> method_2(EntityNodeClass x)
			{
				return x.Children;
			}

			// Token: 0x04011BC1 RID: 72641
			public static readonly BrowseCategoriesPanel.Class3100 class3100_0 = new BrowseCategoriesPanel.Class3100();

			// Token: 0x04011BC2 RID: 72642
			public static Func<NodeBaseView, bool> func_0;

			// Token: 0x04011BC3 RID: 72643
			public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_1;

			// Token: 0x04011BC4 RID: 72644
			public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_2;
		}

		// Token: 0x020035FD RID: 13821
		[CompilerGenerated]
		public class Class3101
		{
			// Token: 0x0601501E RID: 86046 RVA: 0x007064F8 File Offset: 0x007046F8
			public bool method_0(NodeBaseView nodeView)
			{
				IEnumerable<EntityNodeClass> source = nodeView.Node.Children.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(BrowseCategoriesPanel.Class3100.class3100_0.method_1));
				Func<EntityNodeClass, bool> predicate;
				if ((predicate = this.func_0) == null)
				{
					predicate = (this.func_0 = new Func<EntityNodeClass, bool>(this.method_1));
				}
				return source.Any(predicate);
			}

			// Token: 0x0601501F RID: 86047 RVA: 0x0025C3E3 File Offset: 0x0025A5E3
			public bool method_1(EntityNodeClass childNode)
			{
				return childNode.Data.Id == this.id;
			}

			// Token: 0x04011BC5 RID: 72645
			public string id;

			// Token: 0x04011BC6 RID: 72646
			public Func<EntityNodeClass, bool> func_0;
		}

		// Token: 0x020035FE RID: 13822
		[CompilerGenerated]
		public class Class3102
		{
			// Token: 0x06015021 RID: 86049 RVA: 0x0025C403 File Offset: 0x0025A603
			public void method_0()
			{
				this.browseCategoriesPanel_0.Event_0 -= this.method_0;
				this.searchCanceled = true;
				this.browseCategoriesPanel_0.bool_1 = false;
				this.browseCategoriesPanel_0.method_1(false);
			}

			// Token: 0x06015022 RID: 86050 RVA: 0x0025C43B File Offset: 0x0025A63B
			public bool method_1(EntityNodeClass x)
			{
				return this.browseCategoriesPanel_0.Allowed(x) && x.Data.Name.Localized(null).IndexOf(this.value, StringComparison.OrdinalIgnoreCase) >= 0;
			}

			// Token: 0x06015023 RID: 86051 RVA: 0x0025C470 File Offset: 0x0025A670
			public EntityNodeClass method_2(EntityNodeClass x)
			{
				return x.CreateDummy(this.browseCategoriesPanel_0.EViewListType_0 == EViewListType.Handbook);
			}

			// Token: 0x06015024 RID: 86052 RVA: 0x0025C486 File Offset: 0x0025A686
			public bool method_3(EntityNodeClass node)
			{
				return !this.browseCategoriesPanel_0.FilteredNodes.ContainsKey(node.Data.Id);
			}

			// Token: 0x04011BC7 RID: 72647
			public BrowseCategoriesPanel browseCategoriesPanel_0;

			// Token: 0x04011BC8 RID: 72648
			public bool searchCanceled;

			// Token: 0x04011BC9 RID: 72649
			public string value;

			// Token: 0x04011BCA RID: 72650
			public Func<EntityNodeClass, bool> func_0;
		}
	}
}
