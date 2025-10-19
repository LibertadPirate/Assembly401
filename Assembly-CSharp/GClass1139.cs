using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A9B RID: 2715
public class GClass1139
{
	// Token: 0x06005737 RID: 22327 RVA: 0x001B264C File Offset: 0x001B084C
	public GClass1139(string dataPath, MonoBehaviour runner)
	{
		this.String_0 = Path.Combine(Application.streamingAssetsPath, dataPath);
		this.Gclass1120_0 = new GClass1120();
		this.MonoBehaviour_0 = runner;
	}

	// Token: 0x14000103 RID: 259
	// (add) Token: 0x06005738 RID: 22328 RVA: 0x003E35D0 File Offset: 0x003E17D0
	// (remove) Token: 0x06005739 RID: 22329 RVA: 0x003E3608 File Offset: 0x003E1808
	public event Action OnDataLoaded
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600573A RID: 22330 RVA: 0x003E3640 File Offset: 0x003E1840
	public Task LoadDataAsync(CancellationToken cancellationToken)
	{
		GClass1139.Struct209 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1139_0 = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1139.Struct209>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600573B RID: 22331 RVA: 0x003E368C File Offset: 0x003E188C
	public void method_0(GClass1138 dataContainer)
	{
		if (dataContainer == null || dataContainer.IsDisposed)
		{
			TaskCompletionSource<bool> taskCompletionSource_ = this.TaskCompletionSource_0;
			if (taskCompletionSource_ != null)
			{
				taskCompletionSource_.TrySetCanceled();
			}
			this.Coroutine_0 = null;
			return;
		}
		dataContainer.BuildRoomPairIndex();
		TaskCompletionSource<bool> taskCompletionSource_2 = this.TaskCompletionSource_0;
		if (taskCompletionSource_2 != null)
		{
			taskCompletionSource_2.TrySetResult(true);
		}
		this.Coroutine_0 = null;
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600573C RID: 22332 RVA: 0x003E36F0 File Offset: 0x003E18F0
	public void method_1(GClass1138 container)
	{
		Dictionary<short, BaseSpatialAudioPortal> portalsByID = container.PortalsByID;
		Dictionary<string, BaseSpatialAudioPortal> interactivePortalsByID = container.InteractivePortalsByID;
		Dictionary<short, SpatialAudioRoom> roomsByID = container.RoomsByID;
		BaseSpatialAudioPortal[] array = UnityEngine.Object.FindObjectsOfType<BaseSpatialAudioPortal>();
		SpatialAudioRoom[] array2 = UnityEngine.Object.FindObjectsOfType<SpatialAudioRoom>();
		foreach (BaseSpatialAudioPortal baseSpatialAudioPortal in array)
		{
			if (baseSpatialAudioPortal != null)
			{
				portalsByID[baseSpatialAudioPortal.ID] = baseSpatialAudioPortal;
				container.AddStaticPortalData(baseSpatialAudioPortal);
				IIdentifiable identifiable = baseSpatialAudioPortal as IIdentifiable;
				if (identifiable != null && identifiable.Ids.Count > 0)
				{
					foreach (string key in identifiable.Ids)
					{
						interactivePortalsByID[key] = baseSpatialAudioPortal;
					}
				}
			}
		}
		foreach (SpatialAudioRoom spatialAudioRoom in array2)
		{
			if (spatialAudioRoom != null)
			{
				roomsByID[spatialAudioRoom.ID] = spatialAudioRoom;
			}
		}
	}

	// Token: 0x0600573D RID: 22333 RVA: 0x003E37F0 File Offset: 0x003E19F0
	public void method_2(string path, GClass1138 container, CancellationToken cancellationToken, Action onDone = null)
	{
		this.Coroutine_0 = this.Gclass1120_0.ReadAndWriteToDataContainerAsync(this.MonoBehaviour_0, path, container, cancellationToken, onDone, new Action<Exception>(this.method_3));
	}

	// Token: 0x0600573E RID: 22334 RVA: 0x003E3828 File Offset: 0x003E1A28
	public void StopLoadCoroutine()
	{
		if (this.Coroutine_0 == null)
		{
			return;
		}
		try
		{
			this.MonoBehaviour_0.StopCoroutine(this.Coroutine_0);
		}
		catch (Exception arg)
		{
			GClass722.Instance.LogWarn(string.Format("Failed to StopCoroutine: {0}", arg), Array.Empty<object>());
		}
		this.Coroutine_0 = null;
	}

	// Token: 0x0600573F RID: 22335 RVA: 0x001B2677 File Offset: 0x001B0877
	[CompilerGenerated]
	public void method_3(Exception ex)
	{
		TaskCompletionSource<bool> taskCompletionSource_ = this.TaskCompletionSource_0;
		if (taskCompletionSource_ == null)
		{
			return;
		}
		taskCompletionSource_.TrySetException(ex);
	}

	// Token: 0x04004CD6 RID: 19670
	[NonSerialized]
	public string String_0;

	// Token: 0x04004CD7 RID: 19671
	[NonSerialized]
	public GClass1120 Gclass1120_0;

	// Token: 0x04004CD8 RID: 19672
	[NonSerialized]
	public TaskCompletionSource<bool> TaskCompletionSource_0;

	// Token: 0x04004CD9 RID: 19673
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x04004CDA RID: 19674
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x04004CDB RID: 19675
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x020026A2 RID: 9890
	[CompilerGenerated]
	public class Class790
	{
		// Token: 0x06011A19 RID: 72217 RVA: 0x00237840 File Offset: 0x00235A40
		public void method_0()
		{
			this.gclass1139_0.method_0(this.dataContainer);
		}

		// Token: 0x0400E18A RID: 57738
		public GClass1139 gclass1139_0;

		// Token: 0x0400E18B RID: 57739
		public GClass1138 dataContainer;
	}
}
