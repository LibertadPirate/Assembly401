using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using UnityEngine;
using UnityEngine.Build.Pipeline;

// Token: 0x02000EC1 RID: 3777
public class EasyAssetHelperClass : IEasyBundle, GInterface161
{
	// Token: 0x17001042 RID: 4162
	// (get) Token: 0x06007458 RID: 29784 RVA: 0x001C60A8 File Offset: 0x001C42A8
	// (set) Token: 0x06007459 RID: 29785 RVA: 0x001C60B0 File Offset: 0x001C42B0
	public IEnumerable<string> DependencyKeys { get; set; }

	// Token: 0x17001043 RID: 4163
	// (get) Token: 0x0600745A RID: 29786 RVA: 0x001C60B9 File Offset: 0x001C42B9
	// (set) Token: 0x0600745B RID: 29787 RVA: 0x001C60C1 File Offset: 0x001C42C1
	public string Key { get; set; }

	// Token: 0x17001044 RID: 4164
	// (get) Token: 0x0600745C RID: 29788 RVA: 0x001C60CA File Offset: 0x001C42CA
	// (set) Token: 0x0600745D RID: 29789 RVA: 0x001C60D2 File Offset: 0x001C42D2
	public UnityEngine.Object[] Assets { get; set; }

	// Token: 0x17001045 RID: 4165
	// (get) Token: 0x0600745E RID: 29790 RVA: 0x001C60DB File Offset: 0x001C42DB
	// (set) Token: 0x0600745F RID: 29791 RVA: 0x001C60E3 File Offset: 0x001C42E3
	public UnityEngine.Object SameNameAsset { get; set; }

	// Token: 0x17001046 RID: 4166
	// (get) Token: 0x06007460 RID: 29792 RVA: 0x001C60EC File Offset: 0x001C42EC
	// (set) Token: 0x06007461 RID: 29793 RVA: 0x001C60F4 File Offset: 0x001C42F4
	public float Progress { get; set; }

	// Token: 0x17001047 RID: 4167
	// (get) Token: 0x06007462 RID: 29794 RVA: 0x001C60FD File Offset: 0x001C42FD
	// (set) Token: 0x06007463 RID: 29795 RVA: 0x001C6105 File Offset: 0x001C4305
	public BindableStateClass<ELoadState> LoadState { get; set; }

	// Token: 0x06007464 RID: 29796 RVA: 0x004534F8 File Offset: 0x004516F8
	public EasyAssetHelperClass(string key, string rootPath, CompatibilityAssetBundleManifest manifest, IBundleLock bundleLock, Func<string, Task> bundleCheck)
	{
		this.Key = key;
		this.String_1 = rootPath + key;
		this.String_0 = Path.GetFileNameWithoutExtension(key);
		this.DependencyKeys = manifest.GetDirectDependencies(key);
		this.LoadState = new BindableStateClass<ELoadState>(ELoadState.Unloaded, null);
		this.IBundleLock = bundleLock;
		this.Func_0 = bundleCheck;
	}

	// Token: 0x06007465 RID: 29797 RVA: 0x00453558 File Offset: 0x00451758
	public void Load()
	{
		if (this.LoadState.Value != ELoadState.Unloaded && this.LoadState.Value != ELoadState.Failed)
		{
			throw new InvalidOperationException("Bundle is already in " + this.LoadState.Value.ToString() + " state");
		}
		this.Bool_0 = true;
		this.Progress = 0f;
		this.LoadState.Value = ELoadState.Loading;
		if (this.Task_0 == null)
		{
			this.Task_0 = this.method_0();
		}
	}

	// Token: 0x06007466 RID: 29798 RVA: 0x004535E4 File Offset: 0x004517E4
	public Task method_0()
	{
		EasyAssetHelperClass.Struct268 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.EasyAssetHelperClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<EasyAssetHelperClass.Struct268>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007467 RID: 29799 RVA: 0x00453628 File Offset: 0x00451828
	public void Unload()
	{
		if (!this.Bool_0)
		{
			throw new InvalidOperationException("Bundle is already in " + this.LoadState.Value.ToString() + " state");
		}
		this.Bool_0 = false;
		this.Progress = 0f;
		this.SameNameAsset = null;
		if (this.AssetBundleRequest_0 == null)
		{
			if (this.AssetBundle_0 != null)
			{
				this.AssetBundle_0.Unload(true);
				this.AssetBundle_0 = null;
			}
			this.LoadState.Value = ELoadState.Unloaded;
		}
		else
		{
			this.LoadState.Value = ELoadState.Unloading;
		}
		this.Assets = null;
	}

	// Token: 0x04006435 RID: 25653
	[NonSerialized]
	public string String_0;

	// Token: 0x04006436 RID: 25654
	[NonSerialized]
	public IBundleLock IBundleLock;

	// Token: 0x04006437 RID: 25655
	[NonSerialized]
	public string String_1;

	// Token: 0x04006438 RID: 25656
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<string> Ienumerable_0;

	// Token: 0x04006439 RID: 25657
	[CompilerGenerated]
	[NonSerialized]
	public string String_2;

	// Token: 0x0400643A RID: 25658
	[NonSerialized]
	public AssetBundle AssetBundle_0;

	// Token: 0x0400643B RID: 25659
	[NonSerialized]
	public AssetBundleRequest AssetBundleRequest_0;

	// Token: 0x0400643C RID: 25660
	[CompilerGenerated]
	[NonSerialized]
	public UnityEngine.Object[] Object_0;

	// Token: 0x0400643D RID: 25661
	[CompilerGenerated]
	[NonSerialized]
	public UnityEngine.Object Object_1;

	// Token: 0x0400643E RID: 25662
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400643F RID: 25663
	[CompilerGenerated]
	[NonSerialized]
	public BindableStateClass<ELoadState> Gclass1643_0;

	// Token: 0x04006440 RID: 25664
	[NonSerialized]
	public Task Task_0;

	// Token: 0x04006441 RID: 25665
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006442 RID: 25666
	[NonSerialized]
	public Func<string, Task> Func_0;
}
