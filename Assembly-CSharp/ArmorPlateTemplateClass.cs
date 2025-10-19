using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001947 RID: 6471
public class ArmorPlateTemplateClass : ArmoredEquipmentTemplateClass
{
	// Token: 0x170020E2 RID: 8418
	// (get) Token: 0x0600C8F1 RID: 51441 RVA: 0x001FC9E2 File Offset: 0x001FABE2
	public override IEnumerable<ResourceKey> AllResources
	{
		get
		{
			IEnumerator<ResourceKey> enumerator = this.method_0().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_55:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_A6;
					IL_4D:
					goto IL_55;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_A6:
				ResourceKey resourceKey = enumerator.Current;
				yield return resourceKey;
				goto IL_4D;
			}
			enumerator = null;
			if (this.Lower75Prefab != null && !string.IsNullOrEmpty(this.Lower75Prefab.path))
			{
				yield return this.Lower75Prefab;
			}
			if (this.Lower40Prefab != null && !string.IsNullOrEmpty(this.Lower40Prefab.path))
			{
				yield return this.Lower40Prefab;
			}
			yield break;
			yield break;
		}
	}

	// Token: 0x0600C8F3 RID: 51443 RVA: 0x001FC9FA File Offset: 0x001FABFA
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<ResourceKey> method_0()
	{
		return base.AllResources;
	}

	// Token: 0x04009D76 RID: 40310
	public ResourceKey Lower75Prefab;

	// Token: 0x04009D77 RID: 40311
	public ResourceKey Lower40Prefab;
}
