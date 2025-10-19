using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013FD RID: 5117
	public class RestSpaceBehaviour : BaseItemSlotsAreaBehaviour, GInterface248
	{
		// Token: 0x1400027A RID: 634
		// (add) Token: 0x0600A46C RID: 42092 RVA: 0x004EE648 File Offset: 0x004EC848
		// (remove) Token: 0x0600A46D RID: 42093 RVA: 0x004EE680 File Offset: 0x004EC880
		public event Action<Item> OnGameDiscInserted
		{
			[CompilerGenerated]
			add
			{
				Action<Item> action = this.action_1;
				Action<Item> action2;
				do
				{
					action2 = action;
					Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item> action = this.action_1;
				Action<Item> action2;
				do
				{
					action2 = action;
					Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400027B RID: 635
		// (add) Token: 0x0600A46E RID: 42094 RVA: 0x004EE6B8 File Offset: 0x004EC8B8
		// (remove) Token: 0x0600A46F RID: 42095 RVA: 0x004EE6F0 File Offset: 0x004EC8F0
		public event Action<Item> OnGameDiscRemoved
		{
			[CompilerGenerated]
			add
			{
				Action<Item> action = this.action_2;
				Action<Item> action2;
				do
				{
					action2 = action;
					Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item> action = this.action_2;
				Action<Item> action2;
				do
				{
					action2 = action;
					Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400027C RID: 636
		// (add) Token: 0x0600A470 RID: 42096 RVA: 0x004EE728 File Offset: 0x004EC928
		// (remove) Token: 0x0600A471 RID: 42097 RVA: 0x004EE760 File Offset: 0x004EC960
		public event Action<bool> OnEnergyStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_3;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_3;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x0600A472 RID: 42098 RVA: 0x001E5207 File Offset: 0x001E3407
		public bool HasGameDiscInserted
		{
			get
			{
				return base.UsingItems.Any(new Func<Item, bool>(RestSpaceBehaviour.Class1960.class1960_0.method_0));
			}
		}

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x0600A473 RID: 42099 RVA: 0x001E5233 File Offset: 0x001E3433
		public bool CanPlayGame
		{
			get
			{
				return this.HasGameDiscInserted && this.Bool_0;
			}
		}

		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x0600A474 RID: 42100 RVA: 0x001E5245 File Offset: 0x001E3445
		// (set) Token: 0x0600A475 RID: 42101 RVA: 0x001E524D File Offset: 0x001E344D
		public GClass3341 CurrentGameDisc { get; set; }

		// Token: 0x0600A476 RID: 42102 RVA: 0x001E5256 File Offset: 0x001E3456
		public override void Init(AreaData area, GClass2204 profileInfo, InventoryController inventoryController, ISession session)
		{
			base.Init(area, profileInfo, inventoryController, session);
			base.InitializeItemSlots(profileInfo);
			base.OnItemInSlotChanged += this.method_11;
		}

		// Token: 0x0600A477 RID: 42103 RVA: 0x004EE798 File Offset: 0x004EC998
		public override void OnInitializeItemInserted(Item item, int slotIndex)
		{
			Debug.Log("Game disc found in RestSpace: " + item.LocalizedName());
			GClass3341 gclass = item as GClass3341;
			if (gclass == null)
			{
				Debug.LogError("Unexpected item in RestSpace: " + item.LocalizedName());
				return;
			}
			this.CurrentGameDisc = gclass;
			Action<Item> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(item);
		}

		// Token: 0x0600A478 RID: 42104 RVA: 0x004EE7F4 File Offset: 0x004EC9F4
		public void method_11(Item item, int index)
		{
			if (index != 0)
			{
				Debug.LogError(string.Format("Unexpected index for game disc: {0}", index));
				return;
			}
			ItemSelectionCell itemSelectionCell_ = this.ItemSelectionCell_0;
			if (itemSelectionCell_)
			{
				itemSelectionCell_.SetItem(item);
			}
			if (item != null)
			{
				Debug.Log("Game disc inserted in RestSpace: " + item.LocalizedName());
				Action<Item> action = this.action_1;
				if (action != null)
				{
					action(item);
				}
				this.method_12(item);
				return;
			}
			Debug.Log("Game disc removed from RestSpace");
			Action<Item> action2 = this.action_2;
			if (action2 != null)
			{
				action2(null);
			}
			this.method_13();
		}

		// Token: 0x0600A479 RID: 42105 RVA: 0x004EE884 File Offset: 0x004ECA84
		public void method_12(Item gameDisc)
		{
			GClass3341 gclass = gameDisc as GClass3341;
			if (gclass == null)
			{
				Debug.LogError("Unexpected item in RestSpace: " + gameDisc.LocalizedName());
				return;
			}
			this.CurrentGameDisc = gclass;
			Debug.Log("Game disc '" + gameDisc.LocalizedName() + "' is ready to play in RestSpace");
		}

		// Token: 0x0600A47A RID: 42106 RVA: 0x001E527C File Offset: 0x001E347C
		public void method_13()
		{
			this.CurrentGameDisc = null;
			Debug.Log("Game features deactivated in RestSpace");
		}

		// Token: 0x0600A47B RID: 42107 RVA: 0x004EE8D4 File Offset: 0x004ECAD4
		public override bool CanAcceptItem(Item item)
		{
			bool flag = item != null && this.IsItemMatchesFilters(item);
			string format = "[RestSpaceBehaviour] CanAcceptItem for {0}: {1}";
			string arg;
			if (item != null)
			{
				if ((arg = item.LocalizedName()) != null)
				{
					goto IL_28;
				}
			}
			arg = "null";
			IL_28:
			Debug.Log(string.Format(format, arg, flag));
			return flag;
		}

		// Token: 0x0600A47C RID: 42108 RVA: 0x001E528F File Offset: 0x001E348F
		public bool CanAcceptGameDisc(Item item)
		{
			return this.CanAcceptItem(item);
		}

		// Token: 0x0600A47D RID: 42109 RVA: 0x001E5298 File Offset: 0x001E3498
		public void method_14(bool focus)
		{
			HideoutArea hideoutArea_ = base.HideoutArea_0;
			if (((hideoutArea_ != null) ? hideoutArea_.SpecialActionCamera : null) != null)
			{
				base.HideoutArea_0.SpecialActionCamera.Priority = (focus ? 100 : 0);
			}
		}

		// Token: 0x0600A47E RID: 42110 RVA: 0x004EE91C File Offset: 0x004ECB1C
		public void StartGame()
		{
			if (this.CanPlayGame)
			{
				GClass3341 currentGameDisc = this.CurrentGameDisc;
				Debug.Log("Starting game: " + currentGameDisc.LocalizedName());
				this.method_15();
				base.PlaySound(EAreaActivityType.ItemStarted);
				return;
			}
			if (!this.HasGameDiscInserted)
			{
				Debug.LogWarning("Cannot start game - no game disc inserted");
				return;
			}
			if (!this.Bool_0)
			{
				Debug.LogWarning("Cannot start game - generator is not working");
			}
		}

		// Token: 0x0600A47F RID: 42111 RVA: 0x001E52CC File Offset: 0x001E34CC
		public void EnergyGenerationChanged(bool isOn)
		{
			this.Bool_0 = isOn;
			Action<bool> action = this.action_3;
			if (action != null)
			{
				action(isOn);
			}
			if (this.Gclass3863_0 != null && !isOn)
			{
				this.Gclass3863_0.CloseScreen();
			}
		}

		// Token: 0x0600A480 RID: 42112 RVA: 0x001E52FD File Offset: 0x001E34FD
		public void method_15()
		{
			this.method_14(true);
			this.Gclass3863_0 = Singleton<HideoutClass>.Instance.StartGameScreen(this.CurrentGameDisc.DialogId);
		}

		// Token: 0x0600A481 RID: 42113 RVA: 0x001E5321 File Offset: 0x001E3521
		public override void ReleaseSubscriptions()
		{
			base.OnItemInSlotChanged -= this.method_11;
			this.method_14(false);
			this.Gclass3863_0 = null;
			base.ReleaseSubscriptions();
		}

		// Token: 0x0600A482 RID: 42114 RVA: 0x001E5349 File Offset: 0x001E3549
		public void SetSelectionCell(ItemSelectionCell cell)
		{
			this.ItemSelectionCell_0 = cell;
		}

		// Token: 0x04008523 RID: 34083
		[NonSerialized]
		public ItemSelectionCell ItemSelectionCell_0;

		// Token: 0x04008524 RID: 34084
		[NonSerialized]
		public bool Bool_0 = true;

		// Token: 0x04008525 RID: 34085
		[NonSerialized]
		public EventDialogScreen.GClass3863 Gclass3863_0;

		// Token: 0x04008526 RID: 34086
		[CompilerGenerated]
		private Action<Item> action_1;

		// Token: 0x04008527 RID: 34087
		[CompilerGenerated]
		private Action<Item> action_2;

		// Token: 0x04008528 RID: 34088
		[CompilerGenerated]
		private Action<bool> action_3;

		// Token: 0x04008529 RID: 34089
		[CompilerGenerated]
		[NonSerialized]
		public GClass3341 Gclass3341_0;

		// Token: 0x02002DBD RID: 11709
		[CompilerGenerated]
		[Serializable]
		public class Class1960
		{
			// Token: 0x0601348F RID: 78991 RVA: 0x00249743 File Offset: 0x00247943
			public bool method_0(Item item)
			{
				return item != null;
			}

			// Token: 0x0400FED5 RID: 65237
			public static readonly RestSpaceBehaviour.Class1960 class1960_0 = new RestSpaceBehaviour.Class1960();

			// Token: 0x0400FED6 RID: 65238
			public static Func<Item, bool> func_0;
		}
	}
}
