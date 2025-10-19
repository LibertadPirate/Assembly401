using System;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F5E RID: 8030
	public class OpenBuildWindow : BaseUiWindow
	{
		// Token: 0x0600F792 RID: 63378 RVA: 0x0021EFBD File Offset: 0x0021D1BD
		public override void Awake()
		{
			this._openButton.OnClick.AddListener(new UnityAction(this.method_0));
			base.Awake();
		}

		// Token: 0x0600F793 RID: 63379 RVA: 0x005ED9C4 File Offset: 0x005EBBC4
		public void Show(RagFairClass ragfair, HandbookClass handbook, WeaponBuildsStorageClass storage, [CanBeNull] string selectedWeaponTemplateId, Action<WeaponBuildClass> onBuildSelected)
		{
			this.weaponBuildsStorageClass = storage;
			this.action_0 = onBuildSelected;
			base.ShowGameObject();
			GClass1625 weaponNodesWithParent = handbook.WeaponNodesWithParent;
			GClass1625 filteredNodes = new GClass1625(weaponNodesWithParent);
			this._openButton.Interactable = false;
			this._categoriesPanel.Show(ragfair, handbook, weaponNodesWithParent, filteredNodes, null, EViewListType.WeaponBuild, EWindowType.OpenBuild, selectedWeaponTemplateId ?? "Builds", new Action<NodeBaseView, string>(this.method_2), new Action<NodeBaseView, string>(this.method_1)).HandleExceptions();
		}

		// Token: 0x0600F794 RID: 63380 RVA: 0x0021EFE1 File Offset: 0x0021D1E1
		public override void Close()
		{
			this._categoriesPanel.Close();
			base.Close();
		}

		// Token: 0x0600F795 RID: 63381 RVA: 0x0021EFF4 File Offset: 0x0021D1F4
		public void method_0()
		{
			Action<WeaponBuildClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.weaponBuildsStorageClass[this.string_0]);
		}

		// Token: 0x0600F796 RID: 63382 RVA: 0x0021F01C File Offset: 0x0021D21C
		public void method_1(NodeBaseView view, string buildId)
		{
			this.string_0 = buildId;
			this.nodeBaseView_0 = view;
			this.method_0();
		}

		// Token: 0x0600F797 RID: 63383 RVA: 0x0021F032 File Offset: 0x0021D232
		public void method_2(NodeBaseView view, string buildId)
		{
			this.string_0 = buildId;
			if (this.nodeBaseView_0 != null)
			{
				this.nodeBaseView_0.DeselectView();
			}
			this.nodeBaseView_0 = view;
			this._openButton.Interactable = (this.nodeBaseView_0 != null);
		}

		// Token: 0x0400BDB4 RID: 48564
		[SerializeField]
		private DefaultUIButton _openButton;

		// Token: 0x0400BDB5 RID: 48565
		[SerializeField]
		private BuildsCategoriesPanel _categoriesPanel;

		// Token: 0x0400BDB6 RID: 48566
		private WeaponBuildsStorageClass weaponBuildsStorageClass;

		// Token: 0x0400BDB7 RID: 48567
		private NodeBaseView nodeBaseView_0;

		// Token: 0x0400BDB8 RID: 48568
		private Action<WeaponBuildClass> action_0;

		// Token: 0x0400BDB9 RID: 48569
		private string string_0;
	}
}
