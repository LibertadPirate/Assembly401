using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200207F RID: 8319
	public class HandoverRagfairMoneyWindow : BaseMessageWindow
	{
		// Token: 0x17002AE7 RID: 10983
		// (get) Token: 0x0601038D RID: 66445 RVA: 0x00228658 File Offset: 0x00226858
		public TimeSpan TimeSpan_0
		{
			get
			{
				return this.dateTime_0 - EFTDateTimeClass.UtcNow;
			}
		}

		// Token: 0x0601038E RID: 66446 RVA: 0x0022866A File Offset: 0x0022686A
		public override void Awake()
		{
			base.Awake();
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_9));
			this._allItemsButton.onClick.AddListener(new UnityAction(this.method_11));
		}

		// Token: 0x0601038F RID: 66447 RVA: 0x0061C414 File Offset: 0x0061A614
		public GClass3834 Show(Inventory inventory, bool displayInputField, Dictionary<GInterface234, int> goods, Action<CustomizationClass> acceptAction, bool canShowCloseButton, GClass937 autoExchange)
		{
			this.Goods = goods;
			this.inventory_0 = inventory;
			this.gclass937_0 = autoExchange;
			this.ememberCategory_0 = (this.Goods.Any(new Func<KeyValuePair<GInterface234, int>, bool>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_2)) ? EMemberCategory.Default : EMemberCategory.Trader);
			this.dateTime_0 = this.Goods.Min(new Func<KeyValuePair<GInterface234, int>, DateTime>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_3));
			this.customizationClass = new CustomizationClass();
			this.action_0 = acceptAction;
			this.bool_1 = canShowCloseButton;
			this.item_0 = inventory.Stash.GetAllItemsFromCollection().ToArray<Item>();
			this.method_4(this.item_0);
			int num = this.Goods.Min(new Func<KeyValuePair<GInterface234, int>, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_4));
			if (displayInputField)
			{
				int num2 = 1;
				int value = this.Goods.First<KeyValuePair<GInterface234, int>>().Value;
				if (this.Goods.Count == 1 && value > 1)
				{
					num2 = Mathf.Clamp(value, 0, num);
				}
				this._inputField.text = num2.ToString();
			}
			this._maxCountLabel.text = string.Format(" / {0}", num);
			if (this.ememberCategory_0 != EMemberCategory.Trader)
			{
				this.method_8();
				this.ienumerator_0 = this.StartBehaviourTimer(1f, true, new Action(this.method_8));
			}
			this._countPanel.gameObject.SetActive(!this.Goods.Any(new Func<KeyValuePair<GInterface234, int>, bool>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_5)) && displayInputField);
			return base.WindowContext;
		}

		// Token: 0x06010390 RID: 66448 RVA: 0x0061C5D8 File Offset: 0x0061A7D8
		public void method_3(Item[] playerItems, out Dictionary<ECurrencyType, int> neededAmount)
		{
			Dictionary<GInterface234, GClass2364> dictionary = GClass3750.RecalculateReferences(playerItems, this.Goods, null);
			neededAmount = new Dictionary<ECurrencyType, int>
			{
				{
					ECurrencyType.RUB,
					0
				},
				{
					ECurrencyType.EUR,
					0
				},
				{
					ECurrencyType.USD,
					0
				},
				{
					ECurrencyType.GP,
					0
				}
			};
			foreach (KeyValuePair<GInterface234, int> keyValuePair in this.Goods)
			{
				GInterface234 ginterface;
				int num;
				keyValuePair.Deconstruct(out ginterface, out num);
				GInterface234 ginterface2 = ginterface;
				int num2 = num;
				int count = ginterface2.SellInOnePiece ? ginterface2.CurrentItemCount : num2;
				List<GClass2358> itemReferences = dictionary[ginterface2].ItemReferences;
				Dictionary<Item, int> itemsToHandover = dictionary[ginterface2].ItemsToHandover;
				foreach (GClass2358 gclass in itemReferences)
				{
					HandoverRagfairMoneyWindow.Class3434 @class = new HandoverRagfairMoneyWindow.Class3434();
					@class.moneyType = GClass3130.GetCurrencyTypeById(gclass.TemplateId);
					int num3 = itemReferences.Where(new Func<GClass2358, bool>(@class.method_0)).Sum(new Func<GClass2358, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_6));
					Dictionary<ECurrencyType, int> dictionary2 = neededAmount;
					ECurrencyType moneyType = @class.moneyType;
					dictionary2[moneyType] += num3;
				}
				List<GClass2358> list = new List<GClass2358>();
				using (Dictionary<Item, int>.Enumerator enumerator3 = itemsToHandover.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						HandoverRagfairMoneyWindow.Class3435 class2 = new HandoverRagfairMoneyWindow.Class3435();
						KeyValuePair<Item, int> keyValuePair2 = enumerator3.Current;
						Item item;
						keyValuePair2.Deconstruct(out item, out num);
						class2.item = item;
						int b = num;
						int num4 = list.Sum(new Func<GClass2358, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_7));
						int num5 = Mathf.RoundToInt((float)Mathf.Min(itemReferences.Where(new Func<GClass2358, bool>(class2.method_0)).Sum(new Func<GClass2358, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_8)) - num4, b));
						if (num5 <= 0)
						{
							break;
						}
						GClass2358 item2 = new GClass2358
						{
							Id = class2.item.Id,
							TemplateId = class2.item.TemplateId,
							ExistingCount = num5
						};
						list.Add(item2);
					}
				}
				this.customizationClass.Add(new GClass2362(ginterface2, count, list.ToList<GClass2358>()));
			}
		}

		// Token: 0x06010391 RID: 66449 RVA: 0x002286AA File Offset: 0x002268AA
		public void method_4(Item[] playerItems)
		{
			this.method_5(playerItems);
			this.method_6();
		}

		// Token: 0x06010392 RID: 66450 RVA: 0x0061C8BC File Offset: 0x0061AABC
		public void method_5(Item[] playerItems)
		{
			this.customizationClass.Clear();
			this.method_3(playerItems, out this.dictionary_0);
			this.dictionary_1 = new Dictionary<ECurrencyType, int>
			{
				{
					ECurrencyType.RUB,
					0
				},
				{
					ECurrencyType.EUR,
					0
				},
				{
					ECurrencyType.USD,
					0
				},
				{
					ECurrencyType.GP,
					0
				}
			};
			using (Dictionary<ECurrencyType, GClass3130.GClass3131>.Enumerator enumerator = GClass3130.CurrencyIndex.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					HandoverRagfairMoneyWindow.Class3436 @class = new HandoverRagfairMoneyWindow.Class3436();
					KeyValuePair<ECurrencyType, GClass3130.GClass3131> keyValuePair = enumerator.Current;
					ECurrencyType ecurrencyType;
					GClass3130.GClass3131 currencyData;
					keyValuePair.Deconstruct(out ecurrencyType, out currencyData);
					ECurrencyType ecurrencyType2 = ecurrencyType;
					@class.currencyData = currencyData;
					Dictionary<ECurrencyType, int> dictionary = this.dictionary_1;
					ecurrencyType = ecurrencyType2;
					dictionary[ecurrencyType] += playerItems.OfType<MoneyItemClass>().Where(new Func<MoneyItemClass, bool>(@class.method_0)).Where(new Func<MoneyItemClass, bool>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_9)).Sum(new Func<MoneyItemClass, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_10));
				}
			}
		}

		// Token: 0x06010393 RID: 66451 RVA: 0x0061C9E4 File Offset: 0x0061ABE4
		public void method_6()
		{
			HandoverRagfairMoneyWindow.Class3437 @class = new HandoverRagfairMoneyWindow.Class3437();
			@class.handoverRagfairMoneyWindow_0 = this;
			string message;
			if (this.Goods.Count == 1)
			{
				ECurrencyType ecurrencyType;
				int num;
				this.dictionary_0.FirstOrDefault(new Func<KeyValuePair<ECurrencyType, int>, bool>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_11)).Deconstruct(out ecurrencyType, out num);
				ECurrencyType moneyType = ecurrencyType;
				int number = num;
				string arg = "\n" + this.Goods.FirstOrDefault<KeyValuePair<GInterface234, int>>().Key.Item.ShortName.Localized(null);
				string str = "<b>";
				num = this.customizationClass.Sum(new Func<GClass2362, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_12));
				string arg2 = str + num.ToString() + "</b>";
				string arg3 = "\n" + number.FormatSeparate(" ") + this.method_7(moneyType);
				message = string.Format("ragfair/Are you sure you want to buy {0} ({1}) for {2}?".Localized(null), arg, arg2, arg3);
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<ECurrencyType, int> keyValuePair in this.dictionary_0)
				{
					ECurrencyType ecurrencyType;
					int num;
					keyValuePair.Deconstruct(out ecurrencyType, out num);
					ECurrencyType moneyType2 = ecurrencyType;
					int num2 = num;
					if (num2 > 0)
					{
						string value = num2.FormatSeparate(" ") + " " + this.method_7(moneyType2) + " ";
						stringBuilder.Append(value);
					}
				}
				message = string.Format("Are you sure you want to buy selected items for {0}?".Localized(null), string.Format("\n{0}", stringBuilder));
			}
			@class.context = base.Show("ragfair/Item purchase".Localized(null), message, this.bool_1, 0f);
			@class.resultActionDelegate = new Action(@class.method_0);
			@class.context.OnAccept += @class.resultActionDelegate;
			@class.context.OnClose += @class.method_2;
		}

		// Token: 0x06010394 RID: 66452 RVA: 0x002286B9 File Offset: 0x002268B9
		public string method_7(ECurrencyType moneyType)
		{
			switch (moneyType)
			{
			case ECurrencyType.RUB:
				return "<sprite=0>";
			case ECurrencyType.USD:
				return "<sprite=2>";
			case ECurrencyType.EUR:
				return "<sprite=1>";
			case ECurrencyType.GP:
				return "<sprite=3>";
			default:
				return string.Empty;
			}
		}

		// Token: 0x06010395 RID: 66453 RVA: 0x0061CC04 File Offset: 0x0061AE04
		public void method_8()
		{
			if (this.TimeSpan_0.TotalSeconds <= 0.0)
			{
				this.Close();
			}
		}

		// Token: 0x06010396 RID: 66454 RVA: 0x002286EE File Offset: 0x002268EE
		public override void Close()
		{
			if (this.ememberCategory_0 != EMemberCategory.Trader)
			{
				this.StopBehaviourTimer(ref this.ienumerator_0);
			}
			base.Close();
		}

		// Token: 0x06010398 RID: 66456 RVA: 0x0022871E File Offset: 0x0022691E
		[CompilerGenerated]
		public void method_9(string arg)
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			GClass942.RagfairValidation(arg, this._inputField, ref this.Goods, new Action<bool>(this.SetAcceptActive), new Action(this.method_10));
		}

		// Token: 0x06010399 RID: 66457 RVA: 0x00228759 File Offset: 0x00226959
		[CompilerGenerated]
		public void method_10()
		{
			this.method_4(this.item_0);
		}

		// Token: 0x0601039A RID: 66458 RVA: 0x0061CC30 File Offset: 0x0061AE30
		[CompilerGenerated]
		public void method_11()
		{
			HandoverRagfairMoneyWindow.Class3433 @class = new HandoverRagfairMoneyWindow.Class3433();
			@class.newCount = this.Goods.Min(new Func<KeyValuePair<GInterface234, int>, int>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_0));
			Dictionary<GInterface234, int> goods = this.Goods.ToDictionary(new Func<KeyValuePair<GInterface234, int>, GInterface234>(HandoverRagfairMoneyWindow.Class3432.class3432_0.method_1), new Func<KeyValuePair<GInterface234, int>, int>(@class.method_0));
			this.Goods = goods;
			this._inputField.text = @class.newCount.ToString("0");
		}

		// Token: 0x0400C737 RID: 50999
		private const string string_3 = "ragfair/You don't have enough money for the transaction";

		// Token: 0x0400C738 RID: 51000
		private const string string_4 = "ragfair/Are you sure you want to buy {0} ({1}) for {2}?";

		// Token: 0x0400C739 RID: 51001
		private const string string_5 = "Are you sure you want to buy selected items for {0}?";

		// Token: 0x0400C73A RID: 51002
		private const string string_6 = "ragfair/Item purchase";

		// Token: 0x0400C73B RID: 51003
		[SerializeField]
		private GameObject _countPanel;

		// Token: 0x0400C73C RID: 51004
		[SerializeField]
		private MessageWindow _notEnoughMoneyWindow;

		// Token: 0x0400C73D RID: 51005
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x0400C73E RID: 51006
		[SerializeField]
		private CustomTextMeshProUGUI _maxCountLabel;

		// Token: 0x0400C73F RID: 51007
		[SerializeField]
		private Button _allItemsButton;

		// Token: 0x0400C740 RID: 51008
		[NonSerialized]
		public Dictionary<GInterface234, int> Goods;

		// Token: 0x0400C741 RID: 51009
		private CustomizationClass customizationClass = new CustomizationClass();

		// Token: 0x0400C742 RID: 51010
		private Item[] item_0;

		// Token: 0x0400C743 RID: 51011
		private Action<CustomizationClass> action_0;

		// Token: 0x0400C744 RID: 51012
		private DateTime dateTime_0;

		// Token: 0x0400C745 RID: 51013
		private EMemberCategory ememberCategory_0;

		// Token: 0x0400C746 RID: 51014
		private IEnumerator ienumerator_0;

		// Token: 0x0400C747 RID: 51015
		private bool bool_1;

		// Token: 0x0400C748 RID: 51016
		private GClass937 gclass937_0;

		// Token: 0x0400C749 RID: 51017
		private Inventory inventory_0;

		// Token: 0x0400C74A RID: 51018
		private Dictionary<ECurrencyType, int> dictionary_0;

		// Token: 0x0400C74B RID: 51019
		private Dictionary<ECurrencyType, int> dictionary_1;

		// Token: 0x020037E0 RID: 14304
		[CompilerGenerated]
		[Serializable]
		public class Class3432
		{
			// Token: 0x0601562E RID: 87598 RVA: 0x00260AEF File Offset: 0x0025ECEF
			public int method_0(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.CurrentItemCount;
			}

			// Token: 0x0601562F RID: 87599 RVA: 0x00260AFD File Offset: 0x0025ECFD
			public GInterface234 method_1(KeyValuePair<GInterface234, int> offer)
			{
				return offer.Key;
			}

			// Token: 0x06015630 RID: 87600 RVA: 0x00260B06 File Offset: 0x0025ED06
			public bool method_2(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.MemberType != EMemberCategory.Trader;
			}

			// Token: 0x06015631 RID: 87601 RVA: 0x00260B1A File Offset: 0x0025ED1A
			public DateTime method_3(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.EndTime;
			}

			// Token: 0x06015632 RID: 87602 RVA: 0x00260B28 File Offset: 0x0025ED28
			public int method_4(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.CurrentItemCount;
			}

			// Token: 0x06015633 RID: 87603 RVA: 0x00260B36 File Offset: 0x0025ED36
			public bool method_5(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.SellInOnePiece;
			}

			// Token: 0x06015634 RID: 87604 RVA: 0x00260B44 File Offset: 0x0025ED44
			public int method_6(GClass2358 x)
			{
				return x.RequiredCount;
			}

			// Token: 0x06015635 RID: 87605 RVA: 0x00260B4C File Offset: 0x0025ED4C
			public int method_7(GClass2358 y)
			{
				return y.ExistingCount;
			}

			// Token: 0x06015636 RID: 87606 RVA: 0x00260B54 File Offset: 0x0025ED54
			public int method_8(GClass2358 y)
			{
				return y.RequiredCount;
			}

			// Token: 0x06015637 RID: 87607 RVA: 0x00260B5C File Offset: 0x0025ED5C
			public bool method_9(MoneyItemClass item)
			{
				return item.PinLockState != EItemPinLockState.Locked;
			}

			// Token: 0x06015638 RID: 87608 RVA: 0x00260B6A File Offset: 0x0025ED6A
			public int method_10(MoneyItemClass x)
			{
				return x.StackObjectsCount;
			}

			// Token: 0x06015639 RID: 87609 RVA: 0x00260B72 File Offset: 0x0025ED72
			public bool method_11(KeyValuePair<ECurrencyType, int> x)
			{
				return x.Value > 0;
			}

			// Token: 0x0601563A RID: 87610 RVA: 0x00260B7E File Offset: 0x0025ED7E
			public int method_12(GClass2362 x)
			{
				return x.Count;
			}

			// Token: 0x0401220C RID: 74252
			public static readonly HandoverRagfairMoneyWindow.Class3432 class3432_0 = new HandoverRagfairMoneyWindow.Class3432();

			// Token: 0x0401220D RID: 74253
			public static Func<KeyValuePair<GInterface234, int>, int> func_0;

			// Token: 0x0401220E RID: 74254
			public static Func<KeyValuePair<GInterface234, int>, GInterface234> func_1;

			// Token: 0x0401220F RID: 74255
			public static Func<KeyValuePair<GInterface234, int>, bool> func_2;

			// Token: 0x04012210 RID: 74256
			public static Func<KeyValuePair<GInterface234, int>, DateTime> func_3;

			// Token: 0x04012211 RID: 74257
			public static Func<KeyValuePair<GInterface234, int>, int> func_4;

			// Token: 0x04012212 RID: 74258
			public static Func<KeyValuePair<GInterface234, int>, bool> func_5;

			// Token: 0x04012213 RID: 74259
			public static Func<GClass2358, int> func_6;

			// Token: 0x04012214 RID: 74260
			public static Func<GClass2358, int> func_7;

			// Token: 0x04012215 RID: 74261
			public static Func<GClass2358, int> func_8;

			// Token: 0x04012216 RID: 74262
			public static Func<MoneyItemClass, bool> func_9;

			// Token: 0x04012217 RID: 74263
			public static Func<MoneyItemClass, int> func_10;

			// Token: 0x04012218 RID: 74264
			public static Func<KeyValuePair<ECurrencyType, int>, bool> func_11;

			// Token: 0x04012219 RID: 74265
			public static Func<GClass2362, int> func_12;
		}

		// Token: 0x020037E1 RID: 14305
		[CompilerGenerated]
		public class Class3433
		{
			// Token: 0x0601563C RID: 87612 RVA: 0x00260B8E File Offset: 0x0025ED8E
			public int method_0(KeyValuePair<GInterface234, int> offer)
			{
				return this.newCount;
			}

			// Token: 0x0401221A RID: 74266
			public int newCount;
		}

		// Token: 0x020037E2 RID: 14306
		[CompilerGenerated]
		public class Class3434
		{
			// Token: 0x0601563E RID: 87614 RVA: 0x00260B9E File Offset: 0x0025ED9E
			public bool method_0(GClass2358 x)
			{
				return GClass3130.GetCurrencyTypeById(x.TemplateId) == this.moneyType;
			}

			// Token: 0x0401221B RID: 74267
			public ECurrencyType moneyType;
		}

		// Token: 0x020037E3 RID: 14307
		[CompilerGenerated]
		public class Class3435
		{
			// Token: 0x06015640 RID: 87616 RVA: 0x00260BC0 File Offset: 0x0025EDC0
			public bool method_0(GClass2358 x)
			{
				return x.TemplateId == this.item.TemplateId;
			}

			// Token: 0x0401221C RID: 74268
			public Item item;
		}

		// Token: 0x020037E4 RID: 14308
		[CompilerGenerated]
		public class Class3436
		{
			// Token: 0x06015642 RID: 87618 RVA: 0x00260BE5 File Offset: 0x0025EDE5
			public bool method_0(MoneyItemClass item)
			{
				return item.TemplateId == this.currencyData.Id;
			}

			// Token: 0x0401221D RID: 74269
			public GClass3130.GClass3131 currencyData;
		}

		// Token: 0x020037E5 RID: 14309
		[CompilerGenerated]
		public class Class3437
		{
			// Token: 0x06015644 RID: 87620 RVA: 0x00260C05 File Offset: 0x0025EE05
			public void method_0()
			{
				this.method_1();
			}

			// Token: 0x06015645 RID: 87621 RVA: 0x007143E4 File Offset: 0x007125E4
			public Task method_1()
			{
				HandoverRagfairMoneyWindow.Class3437.Struct1239 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class3437_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<HandoverRagfairMoneyWindow.Class3437.Struct1239>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06015646 RID: 87622 RVA: 0x00260C0E File Offset: 0x0025EE0E
			public void method_2()
			{
				this.context.OnAccept -= this.resultActionDelegate;
				this.context.OnClose -= this.method_2;
			}

			// Token: 0x0401221E RID: 74270
			public HandoverRagfairMoneyWindow handoverRagfairMoneyWindow_0;

			// Token: 0x0401221F RID: 74271
			public GClass3834 context;

			// Token: 0x04012220 RID: 74272
			public Action resultActionDelegate;

			// Token: 0x02003AEE RID: 15086
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1239 : IAsyncStateMachine
			{
				// Token: 0x06016225 RID: 90661 RVA: 0x0073D184 File Offset: 0x0073B384
				public void MoveNext()
				{
					int num = this.int_0;
					HandoverRagfairMoneyWindow.Class3437 @class = this.class3437_0;
					try
					{
						try
						{
							TaskAwaiter<bool> taskAwaiter_;
							if (num != 0)
							{
								if (num == 1)
								{
									taskAwaiter_ = this.TaskAwaiter_0;
									this.TaskAwaiter_0 = default(TaskAwaiter<bool>);
									int num2 = -1;
									num = -1;
									this.int_0 = num2;
									goto IL_1B4;
								}
								this.Bool_0 = true;
								IEnumerator enumerator = Enum.GetValues(typeof(ECurrencyType)).GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										ECurrencyType key = (ECurrencyType)obj;
										int num3 = @class.handoverRagfairMoneyWindow_0.dictionary_0[key];
										if (num3 > 0 && @class.handoverRagfairMoneyWindow_0.dictionary_1[key] < num3)
										{
											this.Bool_0 = false;
											break;
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										IDisposable disposable = enumerator as IDisposable;
										if (disposable != null)
										{
											disposable.Dispose();
										}
									}
								}
								if (!@class.handoverRagfairMoneyWindow_0.gclass937_0.CanPurchaseWithAutoExchange(@class.handoverRagfairMoneyWindow_0.dictionary_0, out this.Gstruct62_0))
								{
									goto IL_1FF;
								}
								taskAwaiter_ = @class.handoverRagfairMoneyWindow_0.gclass937_0.ApproveAutoExchange(this.Gstruct62_0).GetAwaiter();
								if (!taskAwaiter_.IsCompleted)
								{
									int num4 = 0;
									num = 0;
									this.int_0 = num4;
									this.TaskAwaiter_0 = taskAwaiter_;
									this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<bool>, HandoverRagfairMoneyWindow.Class3437.Struct1239>(ref taskAwaiter_, ref this);
									return;
								}
							}
							else
							{
								taskAwaiter_ = this.TaskAwaiter_0;
								this.TaskAwaiter_0 = default(TaskAwaiter<bool>);
								int num5 = -1;
								num = -1;
								this.int_0 = num5;
							}
							if (!taskAwaiter_.GetResult())
							{
								goto IL_1FF;
							}
							taskAwaiter_ = @class.handoverRagfairMoneyWindow_0.gclass937_0.ExchangeCurrency(this.Gstruct62_0.CurrencyToAutoExchange, this.Gstruct62_0.AmountToAutoExchange).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								int num6 = 1;
								num = 1;
								this.int_0 = num6;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<bool>, HandoverRagfairMoneyWindow.Class3437.Struct1239>(ref taskAwaiter_, ref this);
								return;
							}
							IL_1B4:
							if (taskAwaiter_.GetResult())
							{
								this.Bool_0 = true;
								@class.handoverRagfairMoneyWindow_0.item_0 = @class.handoverRagfairMoneyWindow_0.inventory_0.Stash.GetAllItemsFromCollection().ToArray<Item>();
								@class.handoverRagfairMoneyWindow_0.method_5(@class.handoverRagfairMoneyWindow_0.item_0);
							}
							IL_1FF:
							if (!this.Bool_0)
							{
								@class.handoverRagfairMoneyWindow_0._notEnoughMoneyWindow.Show("ragfair/Not enough money".Localized(null), "ragfair/You don't have enough money for the transaction".Localized(null), false, 0f);
							}
							else
							{
								@class.handoverRagfairMoneyWindow_0.action_0(new CustomizationClass(@class.handoverRagfairMoneyWindow_0.customizationClass));
							}
							this.Gstruct62_0 = default(GClass937.GStruct62);
						}
						catch (Exception arg)
						{
							UnityEngine.Debug.LogError(string.Format("Error in ResultAction: {0}", arg));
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

				// Token: 0x06016226 RID: 90662 RVA: 0x00269EED File Offset: 0x002680ED
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012D02 RID: 77058
				public int int_0;

				// Token: 0x04012D03 RID: 77059
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012D04 RID: 77060
				public HandoverRagfairMoneyWindow.Class3437 class3437_0;

				// Token: 0x04012D05 RID: 77061
				[NonSerialized]
				public bool Bool_0;

				// Token: 0x04012D06 RID: 77062
				[NonSerialized]
				public GClass937.GStruct62 Gstruct62_0;

				// Token: 0x04012D07 RID: 77063
				[NonSerialized]
				public TaskAwaiter<bool> TaskAwaiter_0;
			}
		}
	}
}
