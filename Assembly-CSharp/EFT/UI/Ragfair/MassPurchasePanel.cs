using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002099 RID: 8345
	public class MassPurchasePanel : UIElement
	{
		// Token: 0x0601047E RID: 66686 RVA: 0x002291D0 File Offset: 0x002273D0
		public void Awake()
		{
			this._purchaseButtonSpawner.OnClick.AddListener(new UnityAction(this.method_5));
		}

		// Token: 0x0601047F RID: 66687 RVA: 0x00620964 File Offset: 0x0061EB64
		public void method_0()
		{
			this.dictionary_2.Clear();
			foreach (KeyValuePair<string, int> keyValuePair in this.dictionary_0)
			{
				string text;
				int num;
				keyValuePair.Deconstruct(out text, out num);
				string key = text;
				int value = num;
				this.dictionary_1[key] = value;
			}
			foreach (Offer offer in this.hashSet_0)
			{
				int currentItemCount;
				if (this.dictionary_1.TryGetValue(offer.Item.TemplateId, out currentItemCount) && currentItemCount > 0 && !offer.LimitsReached)
				{
					if (currentItemCount > offer.CurrentItemCount)
					{
						currentItemCount = offer.CurrentItemCount;
					}
					this.dictionary_2.Add(offer, currentItemCount);
					Dictionary<string, int> dictionary = this.dictionary_1;
					string text = offer.Item.TemplateId;
					dictionary[text] -= currentItemCount;
				}
			}
		}

		// Token: 0x06010480 RID: 66688 RVA: 0x00620AA0 File Offset: 0x0061ECA0
		public void Show(Dictionary<string, int> includedItems, RagFairClass ragfair, Action<bool, Dictionary<GInterface234, int>> onPurchaseButtonClicked)
		{
			this.UI.Dispose();
			this.dictionary_0 = new Dictionary<string, int>(includedItems);
			this.dictionary_1 = new Dictionary<string, int>(includedItems);
			this.ragFairClass = ragfair;
			this.action_0 = onPurchaseButtonClicked;
			this.ragFairClass.OnOfferSelected += this.method_2;
			this.ragFairClass.OnSelectedOffersCleared += this.method_3;
			this.UI.AddDisposable(new Action(this.method_6));
			this.UI.AddDisposable(new Action(this.method_7));
			this.UI.AddDisposable(this.ragFairClass.OnFilteredOffersCountChanged.Subscribe(new Action<EViewListType>(this.method_1)));
			this.method_4();
			base.ShowGameObject();
		}

		// Token: 0x06010481 RID: 66689 RVA: 0x00620B70 File Offset: 0x0061ED70
		public void method_1(EViewListType viewType)
		{
			GClass1632 source = viewType.Equals(EViewListType.WeaponBuild) ? this.ragFairClass.WeaponBuildsFiltered : this.ragFairClass.Offers;
			this.hashSet_0 = source.Where(new Func<Offer, bool>(this.method_8)).ToHashSet<Offer>();
			this.method_4();
		}

		// Token: 0x06010482 RID: 66690 RVA: 0x002291EE File Offset: 0x002273EE
		public void method_2(Offer offer, bool selected)
		{
			if (selected)
			{
				this.hashSet_0.Add(offer);
			}
			else
			{
				this.hashSet_0.Remove(offer);
			}
			this.method_4();
		}

		// Token: 0x06010483 RID: 66691 RVA: 0x00229215 File Offset: 0x00227415
		public void method_3()
		{
			this.hashSet_0.Clear();
			Dictionary<Offer, int> dictionary = this.dictionary_2;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			this._totalPriceLabel.text = "0";
			this._purchaseButtonSpawner.Interactable = false;
		}

		// Token: 0x06010484 RID: 66692 RVA: 0x00620BD0 File Offset: 0x0061EDD0
		public void method_4()
		{
			this.method_0();
			int num = 0;
			foreach (KeyValuePair<Offer, int> keyValuePair in this.dictionary_2)
			{
				Offer offer;
				int num2;
				keyValuePair.Deconstruct(out offer, out num2);
				Offer offer2 = offer;
				int num3 = num2;
				num += offer2.RequirementsCost * num3;
			}
			this._totalPriceLabel.text = num.ToString();
			this._purchaseButtonSpawner.Interactable = this.hashSet_0.Any<Offer>();
		}

		// Token: 0x06010485 RID: 66693 RVA: 0x0022924F File Offset: 0x0022744F
		public override void Close()
		{
			this.method_3();
			base.Close();
		}

		// Token: 0x06010487 RID: 66695 RVA: 0x00620C6C File Offset: 0x0061EE6C
		[CompilerGenerated]
		public void method_5()
		{
			Action<bool, Dictionary<GInterface234, int>> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(false, this.dictionary_2.ToDictionary(new Func<KeyValuePair<Offer, int>, GInterface234>(MassPurchasePanel.Class3454.class3454_0.method_0), new Func<KeyValuePair<Offer, int>, int>(MassPurchasePanel.Class3454.class3454_0.method_1)));
		}

		// Token: 0x06010488 RID: 66696 RVA: 0x0022927B File Offset: 0x0022747B
		[CompilerGenerated]
		public void method_6()
		{
			this.ragFairClass.OnSelectedOffersCleared -= this.method_3;
		}

		// Token: 0x06010489 RID: 66697 RVA: 0x00229294 File Offset: 0x00227494
		[CompilerGenerated]
		public void method_7()
		{
			this.ragFairClass.OnOfferSelected -= this.method_2;
		}

		// Token: 0x0601048A RID: 66698 RVA: 0x002292AD File Offset: 0x002274AD
		[CompilerGenerated]
		public bool method_8(Offer offer)
		{
			return this.ragFairClass.IsSelected(offer);
		}

		// Token: 0x0400C83D RID: 51261
		[SerializeField]
		private DefaultUIButton _purchaseButtonSpawner;

		// Token: 0x0400C83E RID: 51262
		[SerializeField]
		private TextMeshProUGUI _totalPriceLabel;

		// Token: 0x0400C83F RID: 51263
		private Dictionary<string, int> dictionary_0;

		// Token: 0x0400C840 RID: 51264
		private Dictionary<string, int> dictionary_1;

		// Token: 0x0400C841 RID: 51265
		private Dictionary<Offer, int> dictionary_2 = new Dictionary<Offer, int>();

		// Token: 0x0400C842 RID: 51266
		private RagFairClass ragFairClass;

		// Token: 0x0400C843 RID: 51267
		private Action<bool, Dictionary<GInterface234, int>> action_0;

		// Token: 0x0400C844 RID: 51268
		private HashSet<Offer> hashSet_0 = new HashSet<Offer>();

		// Token: 0x020037FB RID: 14331
		[CompilerGenerated]
		[Serializable]
		public class Class3454
		{
			// Token: 0x0601567E RID: 87678 RVA: 0x00260E85 File Offset: 0x0025F085
			public GInterface234 method_0(KeyValuePair<Offer, int> x)
			{
				return x.Key;
			}

			// Token: 0x0601567F RID: 87679 RVA: 0x00260E8E File Offset: 0x0025F08E
			public int method_1(KeyValuePair<Offer, int> x)
			{
				return x.Value;
			}

			// Token: 0x0401225E RID: 74334
			public static readonly MassPurchasePanel.Class3454 class3454_0 = new MassPurchasePanel.Class3454();

			// Token: 0x0401225F RID: 74335
			public static Func<KeyValuePair<Offer, int>, GInterface234> func_0;

			// Token: 0x04012260 RID: 74336
			public static Func<KeyValuePair<Offer, int>, int> func_1;
		}
	}
}
