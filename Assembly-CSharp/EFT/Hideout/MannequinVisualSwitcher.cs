using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001430 RID: 5168
	public class MannequinVisualSwitcher : UIElement
	{
		// Token: 0x0600A5FD RID: 42493 RVA: 0x001E6249 File Offset: 0x001E4449
		public void Show(Item mannequin, string titleText, Action<Item, GClass3682> onPantsChanged, Action<Item, GClass3680> onPoseChanged, List<GClass3682> suites, GClass3682 currentSuite, List<GClass3680> poses, GClass3680 currentPose)
		{
			this.item_0 = mannequin;
			this.action_0 = onPantsChanged;
			this.action_1 = onPoseChanged;
			base.ShowGameObject();
			this.method_1(suites, currentSuite);
			this.method_0(poses, currentPose);
			this._title.text = titleText;
		}

		// Token: 0x0600A5FE RID: 42494 RVA: 0x004F3C2C File Offset: 0x004F1E2C
		public void method_0(IReadOnlyList<GClass3680> poses, GClass3680 currentPose)
		{
			MannequinVisualSwitcher.Class1998 @class = new MannequinVisualSwitcher.Class1998();
			@class.mannequinVisualSwitcher_0 = this;
			@class.poses = poses;
			this._poseDropdown.Show(@class.poses.Select(new Func<GClass3680, string>(MannequinVisualSwitcher.Class1997.class1997_0.method_0)), null);
			this._poseDropdown.UpdateValue(Mathf.Max(@class.poses.IndexOf(currentPose), 0), true, null, null);
			this.UI.SubscribeEvent<int>(this._poseDropdown.OnValueChanged, new Action<int>(@class.method_0));
			this.UI.AddDisposable<DropDownBox>(this._poseDropdown);
		}

		// Token: 0x0600A5FF RID: 42495 RVA: 0x004F3CE8 File Offset: 0x004F1EE8
		public void method_1(IList<GClass3682> suites, GClass3682 currentSuite)
		{
			MannequinVisualSwitcher.Class1999 @class = new MannequinVisualSwitcher.Class1999();
			@class.mannequinVisualSwitcher_0 = this;
			@class.suites = suites;
			this._pantsDropdown.Show(@class.suites.Select(new Func<GClass3682, string>(MannequinVisualSwitcher.Class1997.class1997_0.method_1)), null);
			this._pantsDropdown.UpdateValue(Mathf.Max(@class.suites.IndexOf(currentSuite), 0), true, null, null);
			this.UI.SubscribeEvent<int>(this._pantsDropdown.OnValueChanged, new Action<int>(@class.method_0));
			this.UI.AddDisposable<DropDownBox>(this._pantsDropdown);
		}

		// Token: 0x04008663 RID: 34403
		[SerializeField]
		private TMP_Text _title;

		// Token: 0x04008664 RID: 34404
		[SerializeField]
		private DropDownBox _pantsDropdown;

		// Token: 0x04008665 RID: 34405
		[SerializeField]
		private DropDownBox _poseDropdown;

		// Token: 0x04008666 RID: 34406
		private Action<Item, GClass3682> action_0;

		// Token: 0x04008667 RID: 34407
		private Action<Item, GClass3680> action_1;

		// Token: 0x04008668 RID: 34408
		private Item item_0;

		// Token: 0x02002E03 RID: 11779
		[CompilerGenerated]
		[Serializable]
		public class Class1997
		{
			// Token: 0x06013550 RID: 79184 RVA: 0x00249F9D File Offset: 0x0024819D
			public string method_0(GClass3680 pose)
			{
				return ("Hideout/Mannequin/Pose/" + pose.PoseName).Localized(null);
			}

			// Token: 0x06013551 RID: 79185 RVA: 0x00249FB5 File Offset: 0x002481B5
			public string method_1(GClass3682 suite)
			{
				return suite.NameLocalizationKey.Localized(null);
			}

			// Token: 0x04010002 RID: 65538
			public static readonly MannequinVisualSwitcher.Class1997 class1997_0 = new MannequinVisualSwitcher.Class1997();

			// Token: 0x04010003 RID: 65539
			public static Func<GClass3680, string> func_0;

			// Token: 0x04010004 RID: 65540
			public static Func<GClass3682, string> func_1;
		}

		// Token: 0x02002E04 RID: 11780
		[CompilerGenerated]
		public class Class1998
		{
			// Token: 0x06013553 RID: 79187 RVA: 0x00249FCB File Offset: 0x002481CB
			public void method_0(int index)
			{
				Action<Item, GClass3680> action_ = this.mannequinVisualSwitcher_0.action_1;
				if (action_ == null)
				{
					return;
				}
				action_(this.mannequinVisualSwitcher_0.item_0, this.poses[index]);
			}

			// Token: 0x04010005 RID: 65541
			public MannequinVisualSwitcher mannequinVisualSwitcher_0;

			// Token: 0x04010006 RID: 65542
			public IReadOnlyList<GClass3680> poses;
		}

		// Token: 0x02002E05 RID: 11781
		[CompilerGenerated]
		public class Class1999
		{
			// Token: 0x06013555 RID: 79189 RVA: 0x0024A001 File Offset: 0x00248201
			public void method_0(int index)
			{
				Action<Item, GClass3682> action_ = this.mannequinVisualSwitcher_0.action_0;
				if (action_ == null)
				{
					return;
				}
				action_(this.mannequinVisualSwitcher_0.item_0, this.suites[index]);
			}

			// Token: 0x04010007 RID: 65543
			public MannequinVisualSwitcher mannequinVisualSwitcher_0;

			// Token: 0x04010008 RID: 65544
			public IList<GClass3682> suites;
		}
	}
}
