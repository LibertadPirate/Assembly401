using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F47 RID: 8007
	public class UIAnimatedToggleSpawner : UISpawner<AnimatedToggle>
	{
		// Token: 0x1700296C RID: 10604
		// (get) Token: 0x0600F6FD RID: 63229 RVA: 0x0021E74D File Offset: 0x0021C94D
		// (set) Token: 0x0600F6FE RID: 63230 RVA: 0x0021E75A File Offset: 0x0021C95A
		public bool Boolean_0
		{
			get
			{
				return this.SpawnableToggle.Boolean_0;
			}
			set
			{
				this.SpawnableToggle.Boolean_0 = value;
			}
		}

		// Token: 0x1700296D RID: 10605
		// (get) Token: 0x0600F6FF RID: 63231 RVA: 0x0021E768 File Offset: 0x0021C968
		public UISpawnableToggle SpawnableToggle
		{
			get
			{
				if (this.uispawnableToggle_0 == null)
				{
					this.uispawnableToggle_0 = base.SpawnedObject.GetComponent<UISpawnableToggle>();
				}
				return this.uispawnableToggle_0;
			}
		}

		// Token: 0x0600F700 RID: 63232 RVA: 0x0021E78F File Offset: 0x0021C98F
		public override AnimatedToggle SpawnObject()
		{
			AnimatedToggle animatedToggle = base.SpawnObject();
			this.SpawnableToggle.method_1(this._toggleGroup);
			animatedToggle.interactable = !this._unavailable;
			return animatedToggle;
		}

		// Token: 0x0600F701 RID: 63233 RVA: 0x0021E7B7 File Offset: 0x0021C9B7
		public override void SetEllipsis(bool useEllipsis)
		{
			this.SpawnableToggle.method_3(useEllipsis);
		}

		// Token: 0x0600F702 RID: 63234 RVA: 0x0021E7C5 File Offset: 0x0021C9C5
		public void ToggleSilently(bool show)
		{
			base.SpawnedObject.ToggleSilent(show);
		}

		// Token: 0x0600F703 RID: 63235 RVA: 0x0021E7D3 File Offset: 0x0021C9D3
		public override void vmethod_0(string caption, int size)
		{
			this._headerCaption = caption;
			if (caption != null && this._headerFontSize != 0)
			{
				this.SpawnableToggle.method_2(caption, this._headerFontSize, null, null);
			}
		}

		// Token: 0x0600F704 RID: 63236 RVA: 0x0021E7FB File Offset: 0x0021C9FB
		public void SetActive(bool active)
		{
			if (this._canvasGroup == null)
			{
				Debug.LogError("CanvasGroup on toggle [" + base.gameObject.name + "] is null.");
				return;
			}
			this._canvasGroup.SetUnlockStatus(active, true);
		}

		// Token: 0x0400BD43 RID: 48451
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400BD44 RID: 48452
		[SerializeField]
		private ToggleGroup _toggleGroup;

		// Token: 0x0400BD45 RID: 48453
		[SerializeField]
		private bool _unavailable;

		// Token: 0x0400BD46 RID: 48454
		private UISpawnableToggle uispawnableToggle_0;
	}
}
