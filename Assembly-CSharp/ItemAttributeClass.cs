using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;

// Token: 0x02001A64 RID: 6756
public class ItemAttributeClass
{
	// Token: 0x0600CDFA RID: 52730 RVA: 0x0055FC88 File Offset: 0x0055DE88
	public ItemAttributeClass(Enum id)
	{
		this.Id = id;
		this.Tooltip = new Func<string>(this.method_0);
	}

	// Token: 0x17002308 RID: 8968
	// (get) Token: 0x0600CDFB RID: 52731 RVA: 0x001FFAC2 File Offset: 0x001FDCC2
	public string DisplayName
	{
		get
		{
			Func<string> displayNameFunc = this.DisplayNameFunc;
			string text;
			if (displayNameFunc != null)
			{
				if ((text = displayNameFunc()) != null)
				{
					goto IL_22;
				}
			}
			text = this.Name.Localized(null);
			IL_22:
			return text.ToUpper();
		}
	}

	// Token: 0x1400036F RID: 879
	// (add) Token: 0x0600CDFC RID: 52732 RVA: 0x0055FD5C File Offset: 0x0055DF5C
	// (remove) Token: 0x0600CDFD RID: 52733 RVA: 0x0055FD94 File Offset: 0x0055DF94
	public event Action OnUpdate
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

	// Token: 0x0600CDFE RID: 52734 RVA: 0x001FFAEB File Offset: 0x001FDCEB
	public virtual ItemAttributeClass Clone()
	{
		ItemAttributeClass itemAttributeClass = new ItemAttributeClass(this.Id);
		itemAttributeClass.CopyFrom(this);
		return itemAttributeClass;
	}

	// Token: 0x0600CDFF RID: 52735 RVA: 0x0055FDCC File Offset: 0x0055DFCC
	public virtual void CopyFrom(ItemAttributeClass source)
	{
		this.DisplayType = source.DisplayType;
		this.LabelVariations = source.LabelVariations;
		this.Name = source.Name;
		this.Base = source.Base;
		this.DisplayNameFunc = source.DisplayNameFunc;
		this.StringValue = source.StringValue;
		this.FullStringValue = source.FullStringValue;
		this.IsTextValueDisplayable = source.IsTextValueDisplayable;
		this.LessIsGood = source.LessIsGood;
	}

	// Token: 0x0600CE00 RID: 52736 RVA: 0x001FFAFF File Offset: 0x001FDCFF
	public void Update()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600CE01 RID: 52737 RVA: 0x001FFB11 File Offset: 0x001FDD11
	[CompilerGenerated]
	public string method_0()
	{
		GClass3376 enhancement = this.Enhancement;
		string result;
		if (enhancement != null)
		{
			if ((result = enhancement.Tooltip()) != null)
			{
				return result;
			}
		}
		result = string.Empty;
		return result;
	}

	// Token: 0x0400A0C3 RID: 41155
	public Func<EItemAttributeDisplayType> DisplayType;

	// Token: 0x0400A0C4 RID: 41156
	public EItemAttributeLabelVariations LabelVariations;

	// Token: 0x0400A0C5 RID: 41157
	public bool LessIsGood;

	// Token: 0x0400A0C6 RID: 41158
	public string Name = "Quality";

	// Token: 0x0400A0C7 RID: 41159
	public Enum Id;

	// Token: 0x0400A0C8 RID: 41160
	public Func<float> Base = new Func<float>(ItemAttributeClass.Class2417.class2417_0.method_0);

	// Token: 0x0400A0C9 RID: 41161
	public Func<string> DisplayNameFunc;

	// Token: 0x0400A0CA RID: 41162
	public Func<GClass3843> MultiLineInfo = new Func<GClass3843>(ItemAttributeClass.Class2417.class2417_0.method_1);

	// Token: 0x0400A0CB RID: 41163
	public Func<string> StringValue = new Func<string>(ItemAttributeClass.Class2417.class2417_0.method_2);

	// Token: 0x0400A0CC RID: 41164
	public Func<string> FullStringValue = new Func<string>(ItemAttributeClass.Class2417.class2417_0.method_3);

	// Token: 0x0400A0CD RID: 41165
	public Func<string> Tooltip;

	// Token: 0x0400A0CE RID: 41166
	public bool IsTextValueDisplayable = true;

	// Token: 0x0400A0CF RID: 41167
	public GClass3376 Enhancement;

	// Token: 0x0400A0D0 RID: 41168
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x02003184 RID: 12676
	[CompilerGenerated]
	[Serializable]
	public class Class2417
	{
		// Token: 0x06014167 RID: 82279 RVA: 0x0025242A File Offset: 0x0025062A
		public float method_0()
		{
			return 0f;
		}

		// Token: 0x06014168 RID: 82280 RVA: 0x00252431 File Offset: 0x00250631
		public GClass3843 method_1()
		{
			return null;
		}

		// Token: 0x06014169 RID: 82281 RVA: 0x00252434 File Offset: 0x00250634
		public string method_2()
		{
			return string.Empty;
		}

		// Token: 0x0601416A RID: 82282 RVA: 0x0025243B File Offset: 0x0025063B
		public string method_3()
		{
			return string.Empty;
		}

		// Token: 0x04010BB4 RID: 68532
		public static readonly ItemAttributeClass.Class2417 class2417_0 = new ItemAttributeClass.Class2417();

		// Token: 0x04010BB5 RID: 68533
		public static Func<float> func_0;

		// Token: 0x04010BB6 RID: 68534
		public static Func<GClass3843> func_1;

		// Token: 0x04010BB7 RID: 68535
		public static Func<string> func_2;

		// Token: 0x04010BB8 RID: 68536
		public static Func<string> func_3;
	}
}
