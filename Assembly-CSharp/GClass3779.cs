using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;

// Token: 0x02001E1C RID: 7708
public class GClass3779 : ItemInfoInteractionsAbstractClass<GClass3779.EMagInteraction>
{
	// Token: 0x17002876 RID: 10358
	// (get) Token: 0x0600ECAF RID: 60591 RVA: 0x00216712 File Offset: 0x00214912
	public override bool HasIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600ECB0 RID: 60592 RVA: 0x005C26E4 File Offset: 0x005C08E4
	public GClass3779(MagazineItemClass magazine, ItemContextAbstractClass itemContext, ItemUiContext uiContext) : base(uiContext)
	{
		this.MagazineItemClass = magazine;
		this.ItemContextAbstractClass = itemContext;
		using (Dictionary<string, int>.Enumerator enumerator = uiContext.FindCompatibleAmmo(magazine).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass3779.Class2875 @class = new GClass3779.Class2875();
				@class.gclass3779_0 = this;
				KeyValuePair<string, int> keyValuePair = enumerator.Current;
				string ammoType;
				int num;
				keyValuePair.Deconstruct(out ammoType, out num);
				@class.ammoType = ammoType;
				int num2 = num;
				this.Bool_0 = true;
				string key = string.Format("<b><color=#C6C4B2>{0}</color> <color=#ADB8BC>({1})</color></b>", @class.ammoType.LocalizedName(), num2);
				base.method_2(@class.ammoType, key, new Action(@class.method_0), null);
			}
		}
	}

	// Token: 0x0600ECB1 RID: 60593 RVA: 0x00216715 File Offset: 0x00214915
	public override void ExecuteInteractionInternal(GClass3779.EMagInteraction interaction)
	{
	}

	// Token: 0x0600ECB2 RID: 60594 RVA: 0x00216717 File Offset: 0x00214917
	public override bool IsActive(GClass3779.EMagInteraction button)
	{
		return button == GClass3779.EMagInteraction.NoCompatibleAmmo && !this.Bool_0;
	}

	// Token: 0x0600ECB3 RID: 60595 RVA: 0x00216727 File Offset: 0x00214927
	public override IResult IsInteractive(GClass3779.EMagInteraction button)
	{
		return new FailedResult("InventoryError/NoCompatibleAmmo", 0);
	}

	// Token: 0x0600ECB4 RID: 60596 RVA: 0x005C27B0 File Offset: 0x005C09B0
	public Task method_6(string ammoTemplateId)
	{
		GClass3779.Struct1059 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3779_0 = this;
		@struct.ammoTemplateId = ammoTemplateId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3779.Struct1059>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400B3D1 RID: 46033
	[NonSerialized]
	public MagazineItemClass MagazineItemClass;

	// Token: 0x0400B3D2 RID: 46034
	[NonSerialized]
	public ItemContextAbstractClass ItemContextAbstractClass;

	// Token: 0x0400B3D3 RID: 46035
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x020034AA RID: 13482
	public enum EMagInteraction
	{
		// Token: 0x04011752 RID: 71506
		NoCompatibleAmmo
	}

	// Token: 0x020034AB RID: 13483
	[CompilerGenerated]
	public class Class2875
	{
		// Token: 0x06014C42 RID: 85058 RVA: 0x0025962B File Offset: 0x0025782B
		public void method_0()
		{
			this.gclass3779_0.method_6(this.ammoType).HandleExceptions();
		}

		// Token: 0x04011753 RID: 71507
		public string ammoType;

		// Token: 0x04011754 RID: 71508
		public GClass3779 gclass3779_0;
	}
}
