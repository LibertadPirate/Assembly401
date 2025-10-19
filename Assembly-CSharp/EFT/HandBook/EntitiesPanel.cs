using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.HandBook
{
	// Token: 0x02001B49 RID: 6985
	public class EntitiesPanel : UIElement
	{
		// Token: 0x0600D3D6 RID: 54230 RVA: 0x0020426F File Offset: 0x0020246F
		public void Show(HandbookClass handbook, ItemUiContext itemUiContext, List<MongoID> questItems)
		{
			this.handbookClass = handbook;
			this.list_0 = questItems;
			base.ShowGameObject();
			this.itemUiContext_0 = itemUiContext;
			this._itemPreview.Show(itemUiContext);
			this.gclass3823_1 = this.method_0(this.gclass1628_0);
		}

		// Token: 0x0600D3D7 RID: 54231 RVA: 0x002042AA File Offset: 0x002024AA
		public void ShowEntity(EntityNodeClass node)
		{
			this.ClearEntity();
			this.gclass3823_0 = this.method_0(new GClass1628<EntityNodeClass>(node.Children));
		}

		// Token: 0x0600D3D8 RID: 54232 RVA: 0x002042C9 File Offset: 0x002024C9
		public GClass3823<EntityNodeClass, EntityListElement> method_0(GInterface156<EntityNodeClass> nodes)
		{
			return this.UI.AddDisposable<GClass3824<EntityNodeClass, EntityListElement>>(new GClass3824<EntityNodeClass, EntityListElement>(nodes, GClass3814.Instance, this._entityListElement, this._entityListContent, new Action<EntityNodeClass, EntityListElement>(this.method_2)));
		}

		// Token: 0x0600D3D9 RID: 54233 RVA: 0x002042F9 File Offset: 0x002024F9
		public void AddToFilteredList(EntityNodeClass node)
		{
			this.gclass1628_0.Add(node);
		}

		// Token: 0x0600D3DA RID: 54234 RVA: 0x0056F244 File Offset: 0x0056D444
		public void method_1(EntityNodeClass node)
		{
			EntityListElement x = null;
			if (this.gclass3823_0 != null && this.gclass3823_0.Contains(node))
			{
				x = this.gclass3823_0[node];
			}
			else if (this.gclass3823_1 != null && this.gclass3823_1.Contains(node))
			{
				x = this.gclass3823_1[node];
			}
			if (x == null)
			{
				return;
			}
			if (this.entityListElement_0 != null)
			{
				this.entityListElement_0.DeselectView();
			}
			this.entityListElement_0 = x;
			HandbookData data = node.Data;
			if (data.Type == ENodeType.Item)
			{
				this._itemPreview.ChooseEntity(data.Item);
				this.handbookClass.ReadEncyclopedia(node);
				return;
			}
			this.ShowEntity(node);
		}

		// Token: 0x0600D3DB RID: 54235 RVA: 0x00204307 File Offset: 0x00202507
		public void ClearEntity()
		{
			this._itemPreview.ClearEntity();
			GClass3823<EntityNodeClass, EntityListElement> gclass = this.gclass3823_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			if (this.gclass1628_0.Count > 0)
			{
				this.gclass1628_0.Clear();
			}
		}

		// Token: 0x0600D3DC RID: 54236 RVA: 0x0020433E File Offset: 0x0020253E
		public override void Close()
		{
			this.ClearEntity();
			base.Close();
		}

		// Token: 0x0600D3DE RID: 54238 RVA: 0x0056F2FC File Offset: 0x0056D4FC
		[CompilerGenerated]
		public void method_2(EntityNodeClass item, EntityListElement view)
		{
			Item item2 = item.Data.Item;
			if (item2 == null)
			{
				return;
			}
			if (item2.QuestItem && !this.list_0.Contains(item2.TemplateId))
			{
				return;
			}
			view.Show(item, new Action<EntityNodeClass>(this.method_1), this.itemUiContext_0.WishlistManager);
		}

		// Token: 0x0400A38B RID: 41867
		[SerializeField]
		private HandbookItemPreview _itemPreview;

		// Token: 0x0400A38C RID: 41868
		[SerializeField]
		private Transform _entityListContent;

		// Token: 0x0400A38D RID: 41869
		[SerializeField]
		private EntityListElement _entityListElement;

		// Token: 0x0400A38E RID: 41870
		private GClass3823<EntityNodeClass, EntityListElement> gclass3823_0;

		// Token: 0x0400A38F RID: 41871
		private readonly GClass1628<EntityNodeClass> gclass1628_0 = new GClass1628<EntityNodeClass>();

		// Token: 0x0400A390 RID: 41872
		private GClass3823<EntityNodeClass, EntityListElement> gclass3823_1;

		// Token: 0x0400A391 RID: 41873
		private HandbookClass handbookClass;

		// Token: 0x0400A392 RID: 41874
		private List<MongoID> list_0;

		// Token: 0x0400A393 RID: 41875
		private EntityListElement entityListElement_0;

		// Token: 0x0400A394 RID: 41876
		private ItemUiContext itemUiContext_0;
	}
}
