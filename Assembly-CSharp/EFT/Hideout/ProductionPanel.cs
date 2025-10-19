using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013D4 RID: 5076
	public class ProductionPanel : AbstractPanel<bool>
	{
		// Token: 0x0600A335 RID: 41781 RVA: 0x001E46D1 File Offset: 0x001E28D1
		public override Task Show(RelatedData relatedData, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session)
		{
			this.gclass2439_0 = ((RelatedProduction)relatedData).Data;
			return base.Show(relatedData, stage, levelType, areaData, inventoryController, session);
		}

		// Token: 0x0600A336 RID: 41782 RVA: 0x004EB980 File Offset: 0x004E9B80
		public override Task ShowContents()
		{
			ProductionPanel.Struct651 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.productionPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProductionPanel.Struct651>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A337 RID: 41783 RVA: 0x001E46F3 File Offset: 0x001E28F3
		public void method_1(ICompleteItemsStorage storage)
		{
			this.method_12();
		}

		// Token: 0x0600A338 RID: 41784 RVA: 0x004EB9C4 File Offset: 0x004E9BC4
		public Task<bool> method_2(ItemUiContext itemUiContext, ProduceView template, bool availableSearch, GClass2431 itemsProducerBase)
		{
			ProductionPanel.Struct652 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.productionPanel_0 = this;
			@struct.itemUiContext = itemUiContext;
			@struct.template = template;
			@struct.availableSearch = availableSearch;
			@struct.itemsProducerBase = itemsProducerBase;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProductionPanel.Struct652>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A339 RID: 41785 RVA: 0x004EBA28 File Offset: 0x004E9C28
		public void method_3(ItemUiContext itemUiContext, GClass2434 permanentProducer)
		{
			GClass2440 gclass = this.gclass2439_0.FirstOrDefault(new Func<ProductionBuildAbstractClass, bool>(ProductionPanel.Class1942.class1942_0.method_5)) as GClass2440;
			if (gclass == null)
			{
				throw new NullReferenceException("Production scheme is null");
			}
			this._header.gameObject.SetActive(true);
			this.dictionary_0 = new Dictionary<ProductionBuildAbstractClass, GInterface251>
			{
				{
					gclass,
					this._permanentViewTemplate
				}
			};
			this._permanentViewTemplate.Show(itemUiContext, base.InventoryController, gclass, permanentProducer, new Action<string>(this.method_9));
			this.UI.AddDisposable(new Action(this.method_17));
		}

		// Token: 0x0600A33A RID: 41786 RVA: 0x004EBAD4 File Offset: 0x004E9CD4
		public Task<bool> method_4(ItemUiContext itemUiContext, GClass2436 scavProducer)
		{
			ProductionPanel.Struct653 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.productionPanel_0 = this;
			@struct.itemUiContext = itemUiContext;
			@struct.scavProducer = scavProducer;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProductionPanel.Struct653>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A33B RID: 41787 RVA: 0x004EBB28 File Offset: 0x004E9D28
		public void method_5(ItemUiContext itemUiContext, GClass2435 bitcoinProducer)
		{
			GClass2440 gclass = this.gclass2439_0.FirstOrDefault<ProductionBuildAbstractClass>() as GClass2440;
			if (gclass == null)
			{
				throw new NullReferenceException("Farming scheme is null");
			}
			this._header.gameObject.SetActive(false);
			this.dictionary_0 = new Dictionary<ProductionBuildAbstractClass, GInterface251>
			{
				{
					gclass,
					this._farmingViewTemplate
				}
			};
			this._farmingViewTemplate.Show(itemUiContext, base.InventoryController, gclass, bitcoinProducer, new Action<string>(this.method_9));
			this.UI.AddDisposable(new Action(this.method_18));
		}

		// Token: 0x0600A33C RID: 41788 RVA: 0x001E46FB File Offset: 0x001E28FB
		public void method_6(bool obj)
		{
			this.method_12();
		}

		// Token: 0x0600A33D RID: 41789 RVA: 0x001E4703 File Offset: 0x001E2903
		public void method_7()
		{
			this.method_12();
		}

		// Token: 0x0600A33E RID: 41790 RVA: 0x001E470B File Offset: 0x001E290B
		public void method_8(Item item)
		{
			ProductionPanel.Class1947 @class = new ProductionPanel.Class1947();
			@class.productionPanel_0 = this;
			@class.item = item;
			@class.method_0().HandleExceptions();
		}

		// Token: 0x0600A33F RID: 41791 RVA: 0x004EBBB4 File Offset: 0x004E9DB4
		public void method_9(string schemeId)
		{
			foreach (GClass2431 gclass in this.list_0)
			{
				gclass.GetItems(schemeId);
			}
			this.method_14();
			this.method_12();
		}

		// Token: 0x0600A340 RID: 41792 RVA: 0x004EBC14 File Offset: 0x004E9E14
		public IEnumerable<GClass2440> method_10(bool includeContinuous)
		{
			IEnumerable<GClass2440> enumerable = this.gclass2439_0.OfType<GClass2440>().Where(new Func<GClass2440, bool>(ProductionPanel.Class1942.class1942_0.method_8)).OrderBy(new Func<GClass2440, int>(this.method_19)).ThenBy(new Func<GClass2440, int>(ProductionPanel.Class1942.class1942_0.method_9)).ThenBy(new Func<GClass2440, int>(ProductionPanel.Class1942.class1942_0.method_10));
			if (!includeContinuous)
			{
				enumerable = enumerable.Where(new Func<GClass2440, bool>(ProductionPanel.Class1942.class1942_0.method_11));
			}
			return enumerable;
		}

		// Token: 0x0600A341 RID: 41793 RVA: 0x001E472A File Offset: 0x001E292A
		public void method_11(GClass2431 producer, Item[] items, GClass2438 _)
		{
			this.method_14();
			this.method_12();
		}

		// Token: 0x0600A342 RID: 41794 RVA: 0x001E4738 File Offset: 0x001E2938
		public void method_12()
		{
			this.method_20().HandleExceptions();
		}

		// Token: 0x0600A343 RID: 41795 RVA: 0x004EBCD4 File Offset: 0x004E9ED4
		public void method_13(string schemeId)
		{
			ProductionPanel.Class1949 @class = new ProductionPanel.Class1949();
			@class.schemeId = schemeId;
			ProductionBuildAbstractClass productionBuildAbstractClass = this.gclass2439_0.FirstOrDefault(new Func<ProductionBuildAbstractClass, bool>(@class.method_0));
			if (productionBuildAbstractClass != null)
			{
				foreach (GClass2431 gclass in this.list_0)
				{
					if (gclass.Schemes.ContainsKey(@class.schemeId))
					{
						gclass.StartProducing(productionBuildAbstractClass);
						break;
					}
				}
			}
			this.method_14();
			this.method_12();
		}

		// Token: 0x0600A344 RID: 41796 RVA: 0x001E4745 File Offset: 0x001E2945
		public override void SetInfo()
		{
		}

		// Token: 0x0600A345 RID: 41797 RVA: 0x004EBD74 File Offset: 0x004E9F74
		public override void Close()
		{
			Singleton<HideoutClass>.Instance.EnergyController.OnEnergyGenerationChanged -= this.method_6;
			if (!this.list_0.IsNullOrEmpty<GClass2431>())
			{
				foreach (GClass2431 gclass in this.list_0)
				{
					gclass.OnProductionComplete -= this.method_11;
					gclass.OnDataChanged -= this.method_7;
					gclass.OnItemChanged -= this.method_8;
					gclass.OnProduceStatusChanged -= this.method_12;
				}
			}
			base.Close();
		}

		// Token: 0x0600A346 RID: 41798 RVA: 0x004EBE38 File Offset: 0x004EA038
		public void method_14()
		{
			if (this.gclass3820_0 == null)
			{
				return;
			}
			IEnumerable<GClass2440> orderedItems = this.method_10(true);
			this.gclass3820_0.UpdateOrder(orderedItems);
		}

		// Token: 0x0600A347 RID: 41799 RVA: 0x001E4747 File Offset: 0x001E2947
		public void method_15(GClass2440 scheme)
		{
			this.method_14();
		}

		// Token: 0x0600A348 RID: 41800 RVA: 0x004EBE64 File Offset: 0x004EA064
		public void method_16(string value)
		{
			ProductionPanel.Class1950 @class = new ProductionPanel.Class1950();
			@class.value = value;
			if (!@class.value.IsNullOrEmpty())
			{
				this.gclass3820_0.FilterBy(new Func<GClass2440, bool>(@class.method_0));
				return;
			}
			this.gclass3820_0.FilterBy(null);
		}

		// Token: 0x0600A34A RID: 41802 RVA: 0x001E4757 File Offset: 0x001E2957
		[CompilerGenerated]
		public void method_17()
		{
			this._permanentViewTemplate.Close();
		}

		// Token: 0x0600A34B RID: 41803 RVA: 0x001E4764 File Offset: 0x001E2964
		[CompilerGenerated]
		public void method_18()
		{
			this._farmingViewTemplate.Close();
		}

		// Token: 0x0600A34C RID: 41804 RVA: 0x004EBEB0 File Offset: 0x004EA0B0
		[CompilerGenerated]
		public int method_19(GClass2440 scheme)
		{
			ProductionPanel.Class1948 @class = new ProductionPanel.Class1948();
			@class.scheme = scheme;
			if (this.list_0.Any(new Func<GClass2431, bool>(@class.method_0)))
			{
				return 0;
			}
			if (!this.list_0.Any(new Func<GClass2431, bool>(@class.method_1)))
			{
				return 2;
			}
			return 1;
		}

		// Token: 0x0600A34D RID: 41805 RVA: 0x004EBF04 File Offset: 0x004EA104
		[CompilerGenerated]
		public Task method_20()
		{
			ProductionPanel.Struct649 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.productionPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProductionPanel.Struct649>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A34E RID: 41806 RVA: 0x001E4771 File Offset: 0x001E2971
		[CompilerGenerated]
		public bool method_21()
		{
			return this.dictionary_0 != null || this == null;
		}

		// Token: 0x04008493 RID: 33939
		[SerializeField]
		private ProduceView _produceViewTemplate;

		// Token: 0x04008494 RID: 33940
		[SerializeField]
		private FarmingView _farmingViewTemplate;

		// Token: 0x04008495 RID: 33941
		[SerializeField]
		private PermanentProductionView _permanentViewTemplate;

		// Token: 0x04008496 RID: 33942
		[SerializeField]
		private ScavCaseView _scavCaseTemplate;

		// Token: 0x04008497 RID: 33943
		[SerializeField]
		private ProduceView _decryptionProductionView;

		// Token: 0x04008498 RID: 33944
		[SerializeField]
		private RectTransform _container;

		// Token: 0x04008499 RID: 33945
		[SerializeField]
		private TextMeshProUGUI _header;

		// Token: 0x0400849A RID: 33946
		[SerializeField]
		private ValidationInputField _searchInputField;

		// Token: 0x0400849B RID: 33947
		private List<GClass2431> list_0;

		// Token: 0x0400849C RID: 33948
		private ProductionBuildAbstractClass[] gclass2439_0;

		// Token: 0x0400849D RID: 33949
		private Dictionary<ProductionBuildAbstractClass, GInterface251> dictionary_0;

		// Token: 0x0400849E RID: 33950
		private GClass3820<GClass2440, ProduceView> gclass3820_0;

		// Token: 0x02002DA1 RID: 11681
		[CompilerGenerated]
		[Serializable]
		public class Class1942
		{
			// Token: 0x06013438 RID: 78904 RVA: 0x0024932A File Offset: 0x0024752A
			public bool method_0(GClass2431 p)
			{
				return p is GClass2433;
			}

			// Token: 0x06013439 RID: 78905 RVA: 0x00249335 File Offset: 0x00247535
			public bool method_1(ProductionBuildAbstractClass s)
			{
				return s.continuous;
			}

			// Token: 0x0601343A RID: 78906 RVA: 0x0024933D File Offset: 0x0024753D
			public bool method_2(ProductionBuildAbstractClass s)
			{
				return !s.continuous;
			}

			// Token: 0x0601343B RID: 78907 RVA: 0x00249348 File Offset: 0x00247548
			public ProductionBuildAbstractClass method_3(KeyValuePair<GClass2440, ProduceView> view)
			{
				return view.Key;
			}

			// Token: 0x0601343C RID: 78908 RVA: 0x00249351 File Offset: 0x00247551
			public GInterface251 method_4(KeyValuePair<GClass2440, ProduceView> view)
			{
				return view.Value;
			}

			// Token: 0x0601343D RID: 78909 RVA: 0x0024935A File Offset: 0x0024755A
			public bool method_5(ProductionBuildAbstractClass s)
			{
				return s.continuous;
			}

			// Token: 0x0601343E RID: 78910 RVA: 0x00249362 File Offset: 0x00247562
			public ProductionBuildAbstractClass method_6(KeyValuePair<GClass2441, ScavCaseView> view)
			{
				return view.Key;
			}

			// Token: 0x0601343F RID: 78911 RVA: 0x0024936B File Offset: 0x0024756B
			public GInterface251 method_7(KeyValuePair<GClass2441, ScavCaseView> view)
			{
				return view.Value;
			}

			// Token: 0x06013440 RID: 78912 RVA: 0x00249374 File Offset: 0x00247574
			public bool method_8(GClass2440 scheme)
			{
				return !scheme.locked;
			}

			// Token: 0x06013441 RID: 78913 RVA: 0x0024937F File Offset: 0x0024757F
			public int method_9(GClass2440 scheme)
			{
				return scheme.FavoriteIndex;
			}

			// Token: 0x06013442 RID: 78914 RVA: 0x00249387 File Offset: 0x00247587
			public int method_10(GClass2440 scheme)
			{
				return scheme.Level;
			}

			// Token: 0x06013443 RID: 78915 RVA: 0x0024938F File Offset: 0x0024758F
			public bool method_11(GClass2440 s)
			{
				return !s.continuous;
			}

			// Token: 0x0400FE6D RID: 65133
			public static readonly ProductionPanel.Class1942 class1942_0 = new ProductionPanel.Class1942();

			// Token: 0x0400FE6E RID: 65134
			public static Func<GClass2431, bool> func_0;

			// Token: 0x0400FE6F RID: 65135
			public static Func<ProductionBuildAbstractClass, bool> func_1;

			// Token: 0x0400FE70 RID: 65136
			public static Func<ProductionBuildAbstractClass, bool> func_2;

			// Token: 0x0400FE71 RID: 65137
			public static Func<KeyValuePair<GClass2440, ProduceView>, ProductionBuildAbstractClass> func_3;

			// Token: 0x0400FE72 RID: 65138
			public static Func<KeyValuePair<GClass2440, ProduceView>, GInterface251> func_4;

			// Token: 0x0400FE73 RID: 65139
			public static Func<ProductionBuildAbstractClass, bool> func_5;

			// Token: 0x0400FE74 RID: 65140
			public static Func<KeyValuePair<GClass2441, ScavCaseView>, ProductionBuildAbstractClass> func_6;

			// Token: 0x0400FE75 RID: 65141
			public static Func<KeyValuePair<GClass2441, ScavCaseView>, GInterface251> func_7;

			// Token: 0x0400FE76 RID: 65142
			public static Func<GClass2440, bool> func_8;

			// Token: 0x0400FE77 RID: 65143
			public static Func<GClass2440, int> func_9;

			// Token: 0x0400FE78 RID: 65144
			public static Func<GClass2440, int> func_10;

			// Token: 0x0400FE79 RID: 65145
			public static Func<GClass2440, bool> func_11;
		}

		// Token: 0x02002DA2 RID: 11682
		[CompilerGenerated]
		public class Class1943
		{
			// Token: 0x06013445 RID: 78917 RVA: 0x002493A2 File Offset: 0x002475A2
			public void method_0()
			{
				this.producer.CompleteItemsStorage.OnCompleteItemsCountChanged -= this.productionPanel_0.method_1;
			}

			// Token: 0x0400FE7A RID: 65146
			public GClass2431 producer;

			// Token: 0x0400FE7B RID: 65147
			public ProductionPanel productionPanel_0;
		}

		// Token: 0x02002DA3 RID: 11683
		[CompilerGenerated]
		public class Class1944
		{
			// Token: 0x06013447 RID: 78919 RVA: 0x002493CD File Offset: 0x002475CD
			public ProduceView method_0(GClass2440 arg)
			{
				return this.template;
			}

			// Token: 0x06013448 RID: 78920 RVA: 0x002493D5 File Offset: 0x002475D5
			public Transform method_1(GClass2440 arg)
			{
				return this.productionPanel_0._container;
			}

			// Token: 0x06013449 RID: 78921 RVA: 0x006BC260 File Offset: 0x006BA460
			public void method_2(GClass2440 scheme, ProduceView view)
			{
				ProductionPanel.Class1945 @class = new ProductionPanel.Class1945();
				@class.class1944_0 = this;
				@class.view = view;
				@class.view.Show(this.itemUiContext, this.productionPanel_0.InventoryController, scheme, this.itemsProducerBase, new Action<string>(this.productionPanel_0.method_13), new Action<string>(this.productionPanel_0.method_9), this.availableSearch);
				@class.view.OnUpdateFavoriteSchemesList += this.productionPanel_0.method_15;
				@class.view.AddDisposable(new Action(@class.method_0));
			}

			// Token: 0x0400FE7C RID: 65148
			public ProduceView template;

			// Token: 0x0400FE7D RID: 65149
			public ProductionPanel productionPanel_0;

			// Token: 0x0400FE7E RID: 65150
			public ItemUiContext itemUiContext;

			// Token: 0x0400FE7F RID: 65151
			public GClass2431 itemsProducerBase;

			// Token: 0x0400FE80 RID: 65152
			public bool availableSearch;
		}

		// Token: 0x02002DA4 RID: 11684
		[CompilerGenerated]
		public class Class1945
		{
			// Token: 0x0601344B RID: 78923 RVA: 0x002493EA File Offset: 0x002475EA
			public void method_0()
			{
				this.view.OnUpdateFavoriteSchemesList -= this.class1944_0.productionPanel_0.method_15;
			}

			// Token: 0x0400FE81 RID: 65153
			public ProduceView view;

			// Token: 0x0400FE82 RID: 65154
			public ProductionPanel.Class1944 class1944_0;
		}

		// Token: 0x02002DA5 RID: 11685
		[CompilerGenerated]
		public class Class1946
		{
			// Token: 0x0601344D RID: 78925 RVA: 0x00249415 File Offset: 0x00247615
			public ScavCaseView method_0(GClass2441 arg)
			{
				return this.productionPanel_0._scavCaseTemplate;
			}

			// Token: 0x0601344E RID: 78926 RVA: 0x00249422 File Offset: 0x00247622
			public Transform method_1(GClass2441 arg)
			{
				return this.productionPanel_0._container;
			}

			// Token: 0x0601344F RID: 78927 RVA: 0x006BC300 File Offset: 0x006BA500
			public void method_2(GClass2441 scheme, ScavCaseView view)
			{
				view.Show(this.itemUiContext, this.productionPanel_0.InventoryController, scheme, this.scavProducer, new Action<string>(this.productionPanel_0.method_13), new Action<string>(this.productionPanel_0.method_9));
			}

			// Token: 0x0400FE83 RID: 65155
			public ProductionPanel productionPanel_0;

			// Token: 0x0400FE84 RID: 65156
			public ItemUiContext itemUiContext;

			// Token: 0x0400FE85 RID: 65157
			public GClass2436 scavProducer;
		}

		// Token: 0x02002DA6 RID: 11686
		[CompilerGenerated]
		public class Class1947
		{
			// Token: 0x06013451 RID: 78929 RVA: 0x006BC350 File Offset: 0x006BA550
			public Task method_0()
			{
				ProductionPanel.Class1947.Struct650 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class1947_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<ProductionPanel.Class1947.Struct650>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06013452 RID: 78930 RVA: 0x00249437 File Offset: 0x00247637
			public bool method_1()
			{
				return this.productionPanel_0.dictionary_0 != null || this.productionPanel_0 == null;
			}

			// Token: 0x06013453 RID: 78931 RVA: 0x00249454 File Offset: 0x00247654
			public bool method_2(ItemRequirement x)
			{
				return x.TemplateId != this.item.TemplateId;
			}

			// Token: 0x0400FE86 RID: 65158
			public ProductionPanel productionPanel_0;

			// Token: 0x0400FE87 RID: 65159
			public Item item;

			// Token: 0x0400FE88 RID: 65160
			public Func<ItemRequirement, bool> func_0;

			// Token: 0x02003A86 RID: 14982
			[StructLayout(LayoutKind.Auto)]
			public struct Struct650 : IAsyncStateMachine
			{
				// Token: 0x060160ED RID: 90349 RVA: 0x00737C3C File Offset: 0x00735E3C
				public void MoveNext()
				{
					int num = this.int_0;
					ProductionPanel.Class1947 @class = this.class1947_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num != 0)
						{
							taskAwaiter_ = TasksExtensions.WaitUntil(new Func<bool>(@class.method_1), default(CancellationToken)).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								int num2 = 0;
								num = 0;
								this.int_0 = num2;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, ProductionPanel.Class1947.Struct650>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter);
							int num3 = -1;
							num = -1;
							this.int_0 = num3;
						}
						taskAwaiter_.GetResult();
						if (!(@class.productionPanel_0 == null) && @class.productionPanel_0.dictionary_0 != null)
						{
							Dictionary<ProductionBuildAbstractClass, GInterface251>.Enumerator enumerator = @class.productionPanel_0.dictionary_0.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									KeyValuePair<ProductionBuildAbstractClass, GInterface251> keyValuePair = enumerator.Current;
									ProductionBuildAbstractClass productionBuildAbstractClass;
									GInterface251 ginterface;
									keyValuePair.Deconstruct(out productionBuildAbstractClass, out ginterface);
									ProductionBuildAbstractClass productionBuildAbstractClass2 = productionBuildAbstractClass;
									GInterface251 ginterface2 = ginterface;
									IEnumerable<ItemRequirement> requiredItems = productionBuildAbstractClass2.RequiredItems;
									Func<ItemRequirement, bool> predicate;
									if ((predicate = @class.func_0) == null)
									{
										predicate = (@class.func_0 = new Func<ItemRequirement, bool>(@class.method_2));
									}
									if (!requiredItems.All(predicate))
									{
										ginterface2.UpdateView();
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator).Dispose();
								}
							}
						}
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x060160EE RID: 90350 RVA: 0x0026928D File Offset: 0x0026748D
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012B60 RID: 76640
				public int int_0;

				// Token: 0x04012B61 RID: 76641
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012B62 RID: 76642
				public ProductionPanel.Class1947 class1947_0;

				// Token: 0x04012B63 RID: 76643
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}

		// Token: 0x02002DA7 RID: 11687
		[CompilerGenerated]
		public class Class1948
		{
			// Token: 0x06013455 RID: 78933 RVA: 0x00249479 File Offset: 0x00247679
			public bool method_0(GClass2431 p)
			{
				return p.CompleteItemsStorage.GetItemsCount(this.scheme._id) > 0;
			}

			// Token: 0x06013456 RID: 78934 RVA: 0x00249494 File Offset: 0x00247694
			public bool method_1(GClass2431 p)
			{
				return p.ProducingItems.ContainsKey(this.scheme._id);
			}

			// Token: 0x0400FE89 RID: 65161
			public GClass2440 scheme;
		}

		// Token: 0x02002DA8 RID: 11688
		[CompilerGenerated]
		public class Class1949
		{
			// Token: 0x06013458 RID: 78936 RVA: 0x002494B4 File Offset: 0x002476B4
			public bool method_0(ProductionBuildAbstractClass x)
			{
				return x._id == this.schemeId;
			}

			// Token: 0x0400FE8A RID: 65162
			public string schemeId;
		}

		// Token: 0x02002DA9 RID: 11689
		[CompilerGenerated]
		public class Class1950
		{
			// Token: 0x0601345A RID: 78938 RVA: 0x002494CF File Offset: 0x002476CF
			public bool method_0(GClass2440 scheme)
			{
				return scheme.endProduct.LocalizedName().IndexOf(this.value, StringComparison.InvariantCultureIgnoreCase) >= 0;
			}

			// Token: 0x0400FE8B RID: 65163
			public string value;
		}
	}
}
