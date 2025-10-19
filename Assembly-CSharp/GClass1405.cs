using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02000D45 RID: 3397
public class GClass1405
{
	// Token: 0x17000EC5 RID: 3781
	// (get) Token: 0x060068DE RID: 26846 RVA: 0x001BDD6E File Offset: 0x001BBF6E
	public bool SaveAsPreset
	{
		get
		{
			return !string.IsNullOrEmpty(this.Encyclopedia);
		}
	}

	// Token: 0x17000EC6 RID: 3782
	// (get) Token: 0x060068DF RID: 26847 RVA: 0x001BDD7E File Offset: 0x001BBF7E
	public string BuildName
	{
		get
		{
			return "Stock build".Localized(null);
		}
	}

	// Token: 0x060068E0 RID: 26848 RVA: 0x001BDD8B File Offset: 0x001BBF8B
	public static GClass1405 FromItem(Item item)
	{
		return new GClass1405
		{
			Item = item,
			Encyclopedia = item.TemplateId
		};
	}

	// Token: 0x060068E1 RID: 26849 RVA: 0x00428E14 File Offset: 0x00427014
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"Id: ",
			this.Id,
			", Parent: ",
			this.Parent,
			", ",
			string.Format("{0}: {1}, ", "Item", this.Item),
			"Children: ",
			this.Children.EnumerableToString(", "),
			", Name: ",
			this.Name,
			", ",
			string.Format("{0}: {1}, ", "ChangeWeaponName", this.ChangeWeaponName),
			string.Format("{0}: {1}, ", "Type", this.Type),
			"Encyclopedia: ",
			this.Encyclopedia
		});
	}

	// Token: 0x04005C30 RID: 23600
	[NonSerialized]
	public const string String_0 = "Stock build";

	// Token: 0x04005C31 RID: 23601
	public string Id;

	// Token: 0x04005C32 RID: 23602
	public string Parent;

	// Token: 0x04005C33 RID: 23603
	public Item Item;

	// Token: 0x04005C34 RID: 23604
	public MongoID[] Children;

	// Token: 0x04005C35 RID: 23605
	public string Name;

	// Token: 0x04005C36 RID: 23606
	public bool ChangeWeaponName;

	// Token: 0x04005C37 RID: 23607
	public NodeType Type;

	// Token: 0x04005C38 RID: 23608
	public string Encyclopedia;
}
