using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Hideout;
using UnityEngine;

// Token: 0x0200141F RID: 5151
public class GClass2451 : HideoutAreaStashController
{
	// Token: 0x0600A57A RID: 42362 RVA: 0x004F1760 File Offset: 0x004EF960
	public override Task<bool> ProcessSpawnOperation(Dictionary<string, StashItemModelSpawnPoint> spawnPoints, CancellationTokenSource updateCancellationToken)
	{
		GClass2451.Struct672 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass2451_0 = this;
		@struct.spawnPoints = spawnPoints;
		@struct.updateCancellationToken = updateCancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2451.Struct672>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A57B RID: 42363 RVA: 0x004F17B4 File Offset: 0x004EF9B4
	public void method_10(Dictionary<string, StashItemModelSpawnPoint> spawnPoints, StashItemModel itemModel, out StashItemModelSpawnPoint spawnPoint)
	{
		GClass2451.Class1980 @class = new GClass2451.Class1980();
		@class.itemModel = itemModel;
		KeyValuePair<string, StashItemModelSpawnPoint> keyValuePair = spawnPoints.FirstOrDefault(new Func<KeyValuePair<string, StashItemModelSpawnPoint>, bool>(@class.method_0));
		if (keyValuePair.Value != null)
		{
			spawnPoint = keyValuePair.Value;
			return;
		}
		KeyValuePair<string, StashItemModelSpawnPoint> keyValuePair2 = spawnPoints.FirstOrDefault(new Func<KeyValuePair<string, StashItemModelSpawnPoint>, bool>(GClass2451.Class1979.class1979_0.method_0));
		if (keyValuePair2.Value != null)
		{
			spawnPoint = keyValuePair2.Value;
			return;
		}
		Debug.LogError("no empty spawn point!");
		spawnPoint = null;
	}

	// Token: 0x02002DE1 RID: 11745
	[CompilerGenerated]
	[Serializable]
	public class Class1979
	{
		// Token: 0x060134FC RID: 79100 RVA: 0x00249B77 File Offset: 0x00247D77
		public bool method_0(KeyValuePair<string, StashItemModelSpawnPoint> p)
		{
			return p.Value.IsEmpty;
		}

		// Token: 0x0400FF7C RID: 65404
		public static readonly GClass2451.Class1979 class1979_0 = new GClass2451.Class1979();

		// Token: 0x0400FF7D RID: 65405
		public static Func<KeyValuePair<string, StashItemModelSpawnPoint>, bool> func_0;
	}

	// Token: 0x02002DE2 RID: 11746
	[CompilerGenerated]
	public class Class1980
	{
		// Token: 0x060134FE RID: 79102 RVA: 0x00249B8D File Offset: 0x00247D8D
		public bool method_0(KeyValuePair<string, StashItemModelSpawnPoint> p)
		{
			return p.Value.HasItem(this.itemModel);
		}

		// Token: 0x0400FF7E RID: 65406
		public StashItemModel itemModel;
	}
}
