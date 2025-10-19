using System;
using Diz.Binding;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200144E RID: 5198
	public abstract class Requirement
	{
		// Token: 0x170018F8 RID: 6392
		// (get) Token: 0x0600A69A RID: 42650
		[JsonProperty("type")]
		public abstract ERequirementType Type { get; }

		// Token: 0x170018F9 RID: 6393
		// (get) Token: 0x0600A69B RID: 42651 RVA: 0x001E69F6 File Offset: 0x001E4BF6
		// (set) Token: 0x0600A69C RID: 42652 RVA: 0x001E69FE File Offset: 0x001E4BFE
		[JsonIgnore]
		public EAreaType SourceAreaType { get; set; }

		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x0600A69D RID: 42653 RVA: 0x001E6A07 File Offset: 0x001E4C07
		// (set) Token: 0x0600A69E RID: 42654 RVA: 0x001E6A0F File Offset: 0x001E4C0F
		[JsonIgnore]
		public int SourceAreaLevel { get; set; }

		// Token: 0x170018FB RID: 6395
		// (get) Token: 0x0600A69F RID: 42655 RVA: 0x001E6A18 File Offset: 0x001E4C18
		// (set) Token: 0x0600A6A0 RID: 42656 RVA: 0x001E6A20 File Offset: 0x001E4C20
		[JsonIgnore]
		public virtual bool Fulfilled { get; set; }

		// Token: 0x170018FC RID: 6396
		// (get) Token: 0x0600A6A1 RID: 42657 RVA: 0x001E6A29 File Offset: 0x001E4C29
		// (set) Token: 0x0600A6A2 RID: 42658 RVA: 0x001E6A31 File Offset: 0x001E4C31
		[JsonIgnore]
		public InventoryError Error { get; set; }

		// Token: 0x0600A6A3 RID: 42659 RVA: 0x001E6A3A File Offset: 0x001E4C3A
		public void Init(EAreaType sourceAreaType, int sourceAreaLevel)
		{
			this.SourceAreaType = sourceAreaType;
			this.SourceAreaLevel = sourceAreaLevel;
		}

		// Token: 0x0600A6A4 RID: 42660 RVA: 0x004F4FD0 File Offset: 0x004F31D0
		public void TestRequirement(int userValue, int targetValue)
		{
			bool fulfilled = this.Fulfilled;
			this.Fulfilled = (userValue >= targetValue && this.Error == null);
			userValue = Mathf.Clamp(userValue, -1, targetValue);
			if (this.UserValue != userValue || this.Fulfilled != fulfilled)
			{
				this.UserValue = userValue;
				BindableEvent onFulfillmentChange = this.OnFulfillmentChange;
				if (onFulfillmentChange == null)
				{
					return;
				}
				onFulfillmentChange.Invoke();
			}
		}

		// Token: 0x0600A6A5 RID: 42661 RVA: 0x001E6A4A File Offset: 0x001E4C4A
		public void SetFulfillment(bool value)
		{
			if (this.Fulfilled == value)
			{
				return;
			}
			this.Fulfilled = value;
			BindableEvent onFulfillmentChange = this.OnFulfillmentChange;
			if (onFulfillmentChange == null)
			{
				return;
			}
			onFulfillmentChange.Invoke();
		}

		// Token: 0x0600A6A6 RID: 42662 RVA: 0x001E6A6D File Offset: 0x001E4C6D
		public Requirement()
		{
		}

		// Token: 0x040086E2 RID: 34530
		[JsonIgnore]
		[NonSerialized]
		public readonly BindableEvent OnFulfillmentChange = new BindableEvent();

		// Token: 0x040086E3 RID: 34531
		[NonSerialized]
		public int UserValue = -1;
	}
}
