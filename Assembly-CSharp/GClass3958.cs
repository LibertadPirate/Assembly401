using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.UI;

// Token: 0x020020D5 RID: 8405
public class GClass3958 : GInterface501
{
	// Token: 0x14000459 RID: 1113
	// (add) Token: 0x060106F4 RID: 67316 RVA: 0x0062C3E4 File Offset: 0x0062A5E4
	// (remove) Token: 0x060106F5 RID: 67317 RVA: 0x0062C41C File Offset: 0x0062A61C
	public event Action<PocketMapConfig> BundleReceived
	{
		[CompilerGenerated]
		add
		{
			Action<PocketMapConfig> action = this.action_0;
			Action<PocketMapConfig> action2;
			do
			{
				action2 = action;
				Action<PocketMapConfig> value2 = (Action<PocketMapConfig>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PocketMapConfig>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PocketMapConfig> action = this.action_0;
			Action<PocketMapConfig> action2;
			do
			{
				action2 = action;
				Action<PocketMapConfig> value2 = (Action<PocketMapConfig>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PocketMapConfig>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060106F6 RID: 67318 RVA: 0x0022AFC4 File Offset: 0x002291C4
	public GClass3958(string mapBundleBundleName)
	{
		this.String_0 = mapBundleBundleName;
	}

	// Token: 0x060106F7 RID: 67319 RVA: 0x0062C454 File Offset: 0x0062A654
	public void RequestBundle(int scalePreset)
	{
		GClass3958.Class3511 @class = new GClass3958.Class3511();
		@class.gclass3958_0 = this;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (this.List_0[i].pocketMapConfig.ScalePreset == scalePreset)
			{
				this.action_0(this.List_0[i].pocketMapConfig);
				return;
			}
		}
		@class.loadingBundle = new GClass3958.GClass3959();
		@class.loadingBundle.Load(this.String_0 + "_" + scalePreset.ToString(), new Action(@class.method_0));
	}

	// Token: 0x060106F8 RID: 67320 RVA: 0x0062C4F8 File Offset: 0x0062A6F8
	public void UnloadMapBundle()
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].CancelAndRelease();
		}
		this.List_0.Clear();
	}

	// Token: 0x0400CA9F RID: 51871
	[CompilerGenerated]
	private Action<PocketMapConfig> action_0 = new Action<PocketMapConfig>(GClass3958.Class3510.class3510_0.method_0);

	// Token: 0x0400CAA0 RID: 51872
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CAA1 RID: 51873
	[NonSerialized]
	public List<GClass3958.GClass3959> List_0 = new List<GClass3958.GClass3959>();

	// Token: 0x0200384B RID: 14411
	public class GClass3959
	{
		// Token: 0x06015774 RID: 87924 RVA: 0x007173F4 File Offset: 0x007155F4
		public void Load(string bundleName, Action loadedMap)
		{
			GClass3958.GClass3959.Class3509 @class = new GClass3958.GClass3959.Class3509();
			@class.gclass3959_0 = this;
			@class.bundleName = bundleName;
			@class.loadedMap = loadedMap;
			this.currentMapToken = Singleton<IEasyAssets>.Instance.Retain(new string[]
			{
				@class.bundleName
			}, null, default(CancellationToken));
			this.loadingCancellation = new CancellationTokenSource();
			GClass1857.WaitForAllBundles(this.currentMapToken, new Action(@class.method_0), this.loadingCancellation.Token, null);
		}

		// Token: 0x06015775 RID: 87925 RVA: 0x002619E2 File Offset: 0x0025FBE2
		public void CancelAndRelease()
		{
			CancellationTokenSource cancellationTokenSource = this.loadingCancellation;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			DependencyGraphClass<IEasyBundle>.GClass1661 gclass = this.currentMapToken;
			if (gclass != null)
			{
				gclass.Release();
			}
			this.currentMapToken = null;
			this.pocketMapConfig = null;
			this.loadingCancellation = null;
		}

		// Token: 0x04012374 RID: 74612
		public PocketMapConfig pocketMapConfig;

		// Token: 0x04012375 RID: 74613
		public CancellationTokenSource loadingCancellation;

		// Token: 0x04012376 RID: 74614
		public DependencyGraphClass<IEasyBundle>.GClass1661 currentMapToken;

		// Token: 0x02003AEF RID: 15087
		[CompilerGenerated]
		public class Class3509
		{
			// Token: 0x06016228 RID: 90664 RVA: 0x00269F03 File Offset: 0x00268103
			public void method_0()
			{
				this.gclass3959_0.pocketMapConfig = Singleton<IEasyAssets>.Instance.GetAsset(this.bundleName, null);
				this.loadedMap();
			}

			// Token: 0x04012D08 RID: 77064
			public GClass3958.GClass3959 gclass3959_0;

			// Token: 0x04012D09 RID: 77065
			public string bundleName;

			// Token: 0x04012D0A RID: 77066
			public Action loadedMap;
		}
	}

	// Token: 0x0200384C RID: 14412
	[CompilerGenerated]
	[Serializable]
	public class Class3510
	{
		// Token: 0x06015779 RID: 87929 RVA: 0x00261A37 File Offset: 0x0025FC37
		public void method_0(PocketMapConfig <p0>)
		{
		}

		// Token: 0x04012377 RID: 74615
		public static readonly GClass3958.Class3510 class3510_0 = new GClass3958.Class3510();

		// Token: 0x04012378 RID: 74616
		public static Action<PocketMapConfig> action_0;
	}

	// Token: 0x0200384D RID: 14413
	[CompilerGenerated]
	public class Class3511
	{
		// Token: 0x0601577B RID: 87931 RVA: 0x00261A41 File Offset: 0x0025FC41
		public void method_0()
		{
			this.gclass3958_0.List_0.Add(this.loadingBundle);
			this.gclass3958_0.action_0(this.loadingBundle.pocketMapConfig);
		}

		// Token: 0x04012379 RID: 74617
		public GClass3958 gclass3958_0;

		// Token: 0x0401237A RID: 74618
		public GClass3958.GClass3959 loadingBundle;
	}
}
