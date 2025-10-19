using System;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.HandBook
{
	// Token: 0x02001B50 RID: 6992
	[Serializable]
	public class HandbookData : BaseHandbookData
	{
		// Token: 0x17002448 RID: 9288
		// (get) Token: 0x0600D424 RID: 54308 RVA: 0x00570904 File Offset: 0x0056EB04
		public Color BackgroundColor
		{
			get
			{
				if (this.BackgroundColor_1 != UnityEngine.Color.clear)
				{
					return this.BackgroundColor_1;
				}
				if (string.IsNullOrEmpty(this.Color))
				{
					return UnityEngine.Color.clear;
				}
				Color color;
				ColorUtility.TryParseHtmlString(this.Color, out color);
				this.BackgroundColor_1 = color;
				return color;
			}
		}

		// Token: 0x0600D425 RID: 54309 RVA: 0x00204642 File Offset: 0x00202842
		public HandbookData CloneAsCategory()
		{
			return this.method_0(ENodeType.Category);
		}

		// Token: 0x0600D426 RID: 54310 RVA: 0x0020464B File Offset: 0x0020284B
		public HandbookData Clone()
		{
			return this.method_0(this.Type);
		}

		// Token: 0x0600D427 RID: 54311 RVA: 0x00570954 File Offset: 0x0056EB54
		public HandbookData method_0(ENodeType type)
		{
			return new HandbookData
			{
				Id = this.Id,
				ParentId = this.ParentId,
				Icon = this.Icon,
				Price = this.Price,
				Color = this.Color,
				Order = this.Order,
				Type = type,
				Name = (this.Name ?? ((this.Type == ENodeType.Category) ? this.Id : (this.Id + " Name"))),
				Item = ((type == ENodeType.Item) ? (this.Item ?? Singleton<ItemFactoryClass>.Instance.GetPresetItem(this.Id)) : null),
				FromBuild = this.FromBuild
			};
		}

		// Token: 0x0600D428 RID: 54312 RVA: 0x00204659 File Offset: 0x00202859
		public override string ToString()
		{
			return "Id: " + this.Id + ", parentId: " + this.ParentId;
		}

		// Token: 0x0400A3C5 RID: 41925
		public string Icon;

		// Token: 0x0400A3C6 RID: 41926
		public string Color;

		// Token: 0x0400A3C7 RID: 41927
		public int Order;

		// Token: 0x0400A3C8 RID: 41928
		public string Name;

		// Token: 0x0400A3C9 RID: 41929
		public Item Item;

		// Token: 0x0400A3CA RID: 41930
		public ENodeType Type;

		// Token: 0x0400A3CB RID: 41931
		public bool FromBuild;

		// Token: 0x0400A3CC RID: 41932
		[NonSerialized]
		public Color BackgroundColor_1 = UnityEngine.Color.clear;
	}
}
