using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A77 RID: 2679
public class GClass1120
{
	// Token: 0x06005612 RID: 22034 RVA: 0x001B1A1F File Offset: 0x001AFC1F
	public GClass1120()
	{
		this.Gclass1121_0 = new GClass1121();
		this.Gclass1119_0 = new GClass1119();
	}

	// Token: 0x06005613 RID: 22035 RVA: 0x001B1A3D File Offset: 0x001AFC3D
	public void Write(SerializableAudioRoutesBakeData bakeDataSo, string pathToSave)
	{
		this.Gclass1121_0.Write(bakeDataSo, pathToSave);
	}

	// Token: 0x06005614 RID: 22036 RVA: 0x003DDF98 File Offset: 0x003DC198
	public Coroutine ReadAndWriteToDataContainerAsync(MonoBehaviour runner, string bakeDataPath, GClass1138 dataContainer, CancellationToken cancellationToken, Action onDone = null, Action<Exception> onError = null)
	{
		GClass1120.Class786 @class = new GClass1120.Class786();
		@class.onError = onError;
		if (runner == null)
		{
			throw new ArgumentNullException("runner");
		}
		return runner.StartCoroutine(this.Gclass1119_0.ReadAndWriteToDataContainerCoroutine(bakeDataPath, dataContainer, cancellationToken, onDone, new Action<Exception>(@class.method_0)));
	}

	// Token: 0x04004BBE RID: 19390
	[NonSerialized]
	public GClass1121 Gclass1121_0;

	// Token: 0x04004BBF RID: 19391
	[NonSerialized]
	public GClass1119 Gclass1119_0;

	// Token: 0x02002696 RID: 9878
	[CompilerGenerated]
	public class Class786
	{
		// Token: 0x06011A07 RID: 72199 RVA: 0x00237744 File Offset: 0x00235944
		public void method_0(Exception ex)
		{
			if (this.onError != null)
			{
				this.onError(ex);
				return;
			}
			Debug.LogException(ex);
		}

		// Token: 0x0400E160 RID: 57696
		public Action<Exception> onError;
	}
}
