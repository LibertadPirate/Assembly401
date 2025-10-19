using System;
using UnityEngine;

namespace EFT.Vaulting.Debug.View
{
	// Token: 0x02001616 RID: 5654
	public class PageViewer : MonoBehaviour
	{
		// Token: 0x17001BBD RID: 7101
		// (get) Token: 0x0600B313 RID: 45843 RVA: 0x001EE9B8 File Offset: 0x001ECBB8
		public GClass2690 StartPageView
		{
			get
			{
				return this.gclass2690_0;
			}
		}

		// Token: 0x17001BBE RID: 7102
		// (get) Token: 0x0600B314 RID: 45844 RVA: 0x001EE9C0 File Offset: 0x001ECBC0
		public GClass2687 GridOptionsPageView
		{
			get
			{
				return this.gclass2687_0;
			}
		}

		// Token: 0x17001BBF RID: 7103
		// (get) Token: 0x0600B315 RID: 45845 RVA: 0x001EE9C8 File Offset: 0x001ECBC8
		public GClass2689 HeightRestrictionsPageView
		{
			get
			{
				return this.gclass2689_0;
			}
		}

		// Token: 0x17001BC0 RID: 7104
		// (get) Token: 0x0600B316 RID: 45846 RVA: 0x001EE9D0 File Offset: 0x001ECBD0
		public GClass2688 MainInfoPageView
		{
			get
			{
				return this.gclass2688_0;
			}
		}

		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x0600B317 RID: 45847 RVA: 0x001EE9D8 File Offset: 0x001ECBD8
		public GInterface286 DiscreteSurfacePageView
		{
			get
			{
				return this.gclass2686_0;
			}
		}

		// Token: 0x17001BC2 RID: 7106
		// (get) Token: 0x0600B318 RID: 45848 RVA: 0x001EE9E0 File Offset: 0x001ECBE0
		public GInterface285 AutomaticVaultingPageView
		{
			get
			{
				return this.gclass2685_0;
			}
		}

		// Token: 0x17001BC3 RID: 7107
		// (get) Token: 0x0600B319 RID: 45849 RVA: 0x001EE9E8 File Offset: 0x001ECBE8
		public GInterface284 ApproximationVaultingPageView
		{
			get
			{
				return this.gclass2684_0;
			}
		}

		// Token: 0x0600B31A RID: 45850 RVA: 0x001EE9F0 File Offset: 0x001ECBF0
		public void OnEnable()
		{
			this.method_0();
		}

		// Token: 0x0600B31B RID: 45851 RVA: 0x001EE9F8 File Offset: 0x001ECBF8
		public void OnDestroy()
		{
			this.gclass2690_0 = null;
			this.gclass2687_0 = null;
			this.gclass2689_0 = null;
			this.gclass2688_0 = null;
		}

		// Token: 0x0600B31C RID: 45852 RVA: 0x001EEA16 File Offset: 0x001ECC16
		public void OnGUI()
		{
			this.method_2();
			GInterface287 ginterface = this.ginterface287_0;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Show();
		}

		// Token: 0x0600B31D RID: 45853 RVA: 0x0051BA40 File Offset: 0x00519C40
		public void method_0()
		{
			this.gclass2690_0 = new GClass2690(this);
			this.gclass2687_0 = new GClass2687(this);
			this.gclass2689_0 = new GClass2689(this);
			this.gclass2688_0 = new GClass2688(this);
			this.gclass2686_0 = new GClass2686(this);
			this.gclass2685_0 = new GClass2685(this);
			this.gclass2684_0 = new GClass2684(this);
		}

		// Token: 0x0600B31E RID: 45854 RVA: 0x0051BAA4 File Offset: 0x00519CA4
		public GUIStyle method_1()
		{
			return new GUIStyle(GUI.skin.label)
			{
				normal = 
				{
					textColor = Color.white
				},
				fontSize = 16,
				fontStyle = FontStyle.Bold,
				alignment = TextAnchor.MiddleCenter,
				padding = new RectOffset(5, 5, 5, 5),
				margin = new RectOffset(0, 0, 5, 5)
			};
		}

		// Token: 0x0600B31F RID: 45855 RVA: 0x0051BB04 File Offset: 0x00519D04
		public void method_2()
		{
			GUIStyle style = this.method_1();
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label("VAULTING DEBUG TOOL", style, Array.Empty<GUILayoutOption>());
			GUILayout.EndVertical();
		}

		// Token: 0x0600B320 RID: 45856 RVA: 0x001EEA2E File Offset: 0x001ECC2E
		public void SetCurrentPage(GInterface287 page)
		{
			this.ginterface287_0 = page;
		}

		// Token: 0x0400904B RID: 36939
		private const string string_0 = "VAULTING DEBUG TOOL";

		// Token: 0x0400904C RID: 36940
		private GClass2690 gclass2690_0;

		// Token: 0x0400904D RID: 36941
		private GClass2687 gclass2687_0;

		// Token: 0x0400904E RID: 36942
		private GClass2689 gclass2689_0;

		// Token: 0x0400904F RID: 36943
		private GClass2688 gclass2688_0;

		// Token: 0x04009050 RID: 36944
		private GClass2686 gclass2686_0;

		// Token: 0x04009051 RID: 36945
		private GClass2685 gclass2685_0;

		// Token: 0x04009052 RID: 36946
		private GClass2684 gclass2684_0;

		// Token: 0x04009053 RID: 36947
		private GInterface287 ginterface287_0;
	}
}
