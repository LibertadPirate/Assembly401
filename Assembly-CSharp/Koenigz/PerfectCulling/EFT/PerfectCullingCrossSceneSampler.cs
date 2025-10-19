using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C23 RID: 3107
	public class PerfectCullingCrossSceneSampler : MonoBehaviour
	{
		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06005FFA RID: 24570 RVA: 0x001B8135 File Offset: 0x001B6335
		// (set) Token: 0x06005FFB RID: 24571 RVA: 0x001B813C File Offset: 0x001B633C
		public static PerfectCullingCrossSceneSampler Instance { get; set; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06005FFC RID: 24572 RVA: 0x001B8144 File Offset: 0x001B6344
		public static bool Exists
		{
			get
			{
				return PerfectCullingCrossSceneSampler.Instance != null;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06005FFD RID: 24573 RVA: 0x001B8151 File Offset: 0x001B6351
		// (set) Token: 0x06005FFE RID: 24574 RVA: 0x001B8159 File Offset: 0x001B6359
		public PerfectCullingCamera CullingCamera
		{
			get
			{
				return this._cullingCamera;
			}
			set
			{
				this._cullingCamera = value;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06005FFF RID: 24575 RVA: 0x001B8162 File Offset: 0x001B6362
		// (set) Token: 0x06006000 RID: 24576 RVA: 0x001B816A File Offset: 0x001B636A
		public bool ShowStats { get; set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06006001 RID: 24577 RVA: 0x001B8173 File Offset: 0x001B6373
		public bool IsUpdatingVisibility
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x06006002 RID: 24578 RVA: 0x001B817D File Offset: 0x001B637D
		public void Start()
		{
			this.float_0 = Time.time;
			this.method_0();
		}

		// Token: 0x06006003 RID: 24579 RVA: 0x001B8190 File Offset: 0x001B6390
		public void OnDestroy()
		{
			this.Shutdown();
		}

		// Token: 0x06006004 RID: 24580 RVA: 0x001B8198 File Offset: 0x001B6398
		public void Update()
		{
			this.method_4();
		}

		// Token: 0x06006005 RID: 24581 RVA: 0x001B81A0 File Offset: 0x001B63A0
		public void LateUpdate()
		{
			this.method_5();
		}

		// Token: 0x06006006 RID: 24582 RVA: 0x003FEF38 File Offset: 0x003FD138
		public void Shutdown()
		{
			PerfectCullingCrossSceneSampler.analyticSource_0 = null;
			GClass712.Debug("Async sampler shutdown. Waiting for work threads to finish");
			if (PerfectCullingCrossSceneSampler.cancellationTokenSource_0 != null)
			{
				PerfectCullingCrossSceneSampler.cancellationTokenSource_0.Cancel();
			}
			this.AwaitWorkJobFinish();
			PerfectCullingCrossSceneSampler.Class856.JobParams = null;
			if (this.thread_0 != null)
			{
				Thread[] array = this.thread_0;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Join();
				}
			}
			if (!this.jobHandle_0.IsCompleted)
			{
				this.jobHandle_0.Complete();
			}
			this.thread_0 = null;
			if (PerfectCullingCrossSceneSampler.cancellationTokenSource_0 != null)
			{
				PerfectCullingCrossSceneSampler.cancellationTokenSource_0.Dispose();
				PerfectCullingCrossSceneSampler.cancellationTokenSource_0 = null;
			}
			if (PerfectCullingCrossSceneSampler.gclass1237_0 != null)
			{
				PerfectCullingCrossSceneSampler.gclass1237_0.Dispose();
			}
			PerfectCullingCrossSceneSampler.gclass1237_0 = null;
			if (PerfectCullingCrossSceneSampler.gclass1238_0 != null)
			{
				PerfectCullingCrossSceneSampler.gclass1238_0.Dispose();
			}
			PerfectCullingCrossSceneSampler.gclass1238_0 = null;
			PerfectCullingCrossSceneSampler.DeinitializeAutoCulling();
			if (PerfectCullingCrossSceneSampler.Instance == this)
			{
				PerfectCullingCrossSceneSampler.Instance = null;
			}
			GClass712.Debug("Async sampler terminated");
		}

		// Token: 0x06006007 RID: 24583 RVA: 0x003FF020 File Offset: 0x003FD220
		public static Task InitializeAutoCulling(CancellationToken token, IProgress<float> progress = null)
		{
			PerfectCullingCrossSceneSampler.Struct248 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.token = token;
			@struct.progress = progress;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PerfectCullingCrossSceneSampler.Struct248>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06006008 RID: 24584 RVA: 0x001B81A8 File Offset: 0x001B63A8
		public static void smethod_0(Scene prev, Scene newScene)
		{
		}

		// Token: 0x06006009 RID: 24585 RVA: 0x003FF06C File Offset: 0x003FD26C
		public static void smethod_1()
		{
			PerfectCullingCrossSceneSampler.Instance.CullingCamera.method_3();
			foreach (PerfectCullingCrossSceneGroup perfectCullingCrossSceneGroup in PerfectCullingCrossSceneGroup.AllCrossGroups)
			{
				perfectCullingCrossSceneGroup.UpdateSwitchQueuesMT();
			}
			PerfectCullingCrossSceneSampler.Instance.method_4();
		}

		// Token: 0x0600600A RID: 24586 RVA: 0x003FF0D8 File Offset: 0x003FD2D8
		public static int GetRuntimeMemoryUsageMb()
		{
			int num = 0;
			foreach (PerfectCullingCrossSceneVolume.GClass1254 gclass in PerfectCullingCrossSceneVolume.AllRuntimeCrossGroupVolumes)
			{
				num += gclass.streamer.GetRuntimeMemorySizeBytes();
			}
			num += GClass1245.RuntimeMemoryUsage;
			return num / 1048576;
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x0600600B RID: 24587 RVA: 0x003FF144 File Offset: 0x003FD344
		public static bool IsAutocullingExists
		{
			get
			{
				IReadOnlyCollection<PerfectCullingCrossSceneVolume> allCrossSceneVolumes = PerfectCullingCrossSceneVolume.AllCrossSceneVolumes;
				List<PerfectCullingCrossSceneGroup> allCrossGroups = PerfectCullingCrossSceneGroup.AllCrossGroups;
				return allCrossSceneVolumes != null && allCrossGroups != null && (allCrossSceneVolumes != null && allCrossSceneVolumes.Count > 0) && allCrossGroups != null && allCrossGroups.Count > 0;
			}
		}

		// Token: 0x0600600C RID: 24588 RVA: 0x001B81AA File Offset: 0x001B63AA
		public static void DeinitializeAutoCulling()
		{
			PerfectCullingBakeGroup.numPersistentShadowLods = 0;
			ScreenDistanceSwitcher.Boolean_0 = false;
		}

		// Token: 0x0600600D RID: 24589 RVA: 0x003FF184 File Offset: 0x003FD384
		public void method_0()
		{
			GClass712.Debug("Initializing culling async sampler " + base.gameObject.name);
			if (PerfectCullingCrossSceneSampler.Instance != null)
			{
				GClass712.Throw("Autocull sampler exists " + PerfectCullingCrossSceneSampler.Instance.gameObject.name);
			}
			PerfectCullingCrossSceneSampler.Instance = this;
			PerfectCullingCrossSceneSampler.smethod_10();
			PerfectCullingCrossSceneSampler.layerMask_0 = LayerMask.GetMask(new string[]
			{
				"LowPolyCollider"
			});
			this.bool_0 = true;
			if (this._cullingCamera == null)
			{
				this._cullingCamera = base.GetComponent<PerfectCullingCamera>();
			}
			if (this.thread_0 != null)
			{
				return;
			}
			if (this._cullingCamera == null)
			{
				this._cullingCamera = UnityEngine.Object.FindObjectOfType<PerfectCullingCamera>();
			}
			PerfectCullingCrossSceneSampler.cancellationTokenSource_0 = new CancellationTokenSource();
			PerfectCullingCrossSceneSampler.cancellationToken_0 = PerfectCullingCrossSceneSampler.cancellationTokenSource_0.Token;
			if (PerfectCullingCrossSceneSampler.IsAutocullingExists)
			{
				PerfectCullingCrossSceneSampler.Class856.JobParams = new PerfectCullingCrossSceneSampler.Class854
				{
					camera = this._cullingCamera
				};
				CullingGridPreProcess cullingGridPreProcess = UnityEngine.Object.FindObjectOfType<CullingGridPreProcess>();
				if (cullingGridPreProcess != null)
				{
					PerfectCullingCrossSceneSampler.gclass1238_0 = new GClass1238(PerfectCullingAdaptiveGrid.Instance, cullingGridPreProcess);
					PerfectCullingCrossSceneSampler.gclass1237_0 = new GClass1237(PerfectCullingCrossSceneSampler.gclass1238_0, this._cullingCamera);
				}
			}
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x003FF2B0 File Offset: 0x003FD4B0
		public void method_1()
		{
			if (Time.time - this.float_0 >= 1f)
			{
				int num = 0;
				int num2 = 0;
				this.float_0 = Time.time;
				foreach (PerfectCullingCrossSceneVolume.GClass1254 gclass in PerfectCullingCrossSceneVolume.AllRuntimeCrossGroupVolumes)
				{
					num += gclass.streamer.bytesRead;
					num2 += gclass.streamer.readOps;
					gclass.streamer.bytesRead = 0;
					gclass.streamer.readOps = 0;
				}
				this.float_1 = (float)num;
				this.int_0 = num2;
				if (this.float_1 > this.float_2)
				{
					this.float_2 = this.float_1;
				}
			}
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x003FF388 File Offset: 0x003FD588
		public void method_2()
		{
			if (this.ShowStats)
			{
				GUILayout.BeginArea(new Rect(0f, 0f, 400f, (float)Screen.height));
				GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
				if (PerfectCullingCrossSceneSampler.gclass1238_0 != null)
				{
					GUILayout.Label(string.Format("Culling grid group id: {0}", PerfectCullingCrossSceneSampler.gclass1238_0.GroupId), Array.Empty<GUILayoutOption>());
				}
				if (PerfectCullingCrossSceneSampler.gclass1237_0 != null)
				{
					GUILayout.Label(string.Format("LCQ: {0}", GClass1237.LastQuery.IsEmpty), Array.Empty<GUILayoutOption>());
					GUILayout.Label(string.Format("Dynamic grid objects: {0} / {1}", GClass1237.NumDynamicVisibleLastFrame, GClass1237.NumDynamicObjects), Array.Empty<GUILayoutOption>());
					GUILayout.Label(string.Format("SwitchQueueSizes: {0} | {1}", GClass1237.SwitchQueueSizes.Item1, GClass1237.SwitchQueueSizes.Item2), Array.Empty<GUILayoutOption>());
				}
				GUILayout.Label(string.Format("Num overlap cells: {0}", PerfectCullingCrossSceneSampler.int_5), Array.Empty<GUILayoutOption>());
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < PerfectCullingCrossSceneSampler.int_5; i++)
				{
					stringBuilder.Append(string.Format("{0} ", PerfectCullingCrossSceneSampler.nativeArray_1[i].GetColliderID()));
				}
				GUILayout.Label("Collider IDs: " + stringBuilder.ToString(), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Culling job time: {0}ms", PerfectCullingCrossSceneSampler.int_4), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Culling cell ID: {0}", PerfectCullingCrossSceneSampler.int_1), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Concat(new string[]
				{
					"Streaming: ",
					(this.float_1 / 1048576f).ToString("0.00"),
					" MB/s | Max: ",
					(this.float_2 / 1048576f).ToString("0.00"),
					" MB/s"
				}), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Mem alloc: {0} MB", PerfectCullingCrossSceneSampler.GetRuntimeMemoryUsageMb()), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Buffers alloc: {0}", GClass1245.NumDebugAllocs), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Buffers Free: {0}", GClass1245.NumFreeBuffers), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Read ops: {0}/s", this.int_0), Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format("Persistent shadow renderers: {0}", PerfectCullingBakeGroup.numPersistentShadowLods), Array.Empty<GUILayoutOption>());
				GUILayout.Space(10f);
				GUILayout.Label("Workthread load", Array.Empty<GUILayoutOption>());
				int num = 0;
				foreach (PerfectCullingCrossSceneSampler.Class855 @class in PerfectCullingCrossSceneSampler.class855_0)
				{
					GUILayout.Label(string.Format(" {0} = {1}ms", num + 1, @class.WorkTime), Array.Empty<GUILayoutOption>());
					num++;
				}
				if (PerfectCullingCrossSceneSampler.analyticSource_0 != null)
				{
					int num2 = 0;
					AnalyticSource[] array2 = PerfectCullingCrossSceneSampler.analyticSource_0;
					for (int j = 0; j < array2.Length; j++)
					{
						if (array2[j].IsAutocullVisible)
						{
							num2++;
						}
					}
					GUILayout.Label(string.Format("AnalSources: {0}/{1}", num2, PerfectCullingCrossSceneSampler.analyticSource_0.Length), Array.Empty<GUILayoutOption>());
				}
				if (PerfectCullingCrossSceneGroup.AllCrossGroups != null && PerfectCullingCrossSceneGroup.AllCrossGroups.Count != 0)
				{
					using (List<PerfectCullingCrossSceneGroup>.Enumerator enumerator = PerfectCullingCrossSceneGroup.AllCrossGroups.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							PerfectCullingCrossSceneGroup perfectCullingCrossSceneGroup = enumerator.Current;
							if (perfectCullingCrossSceneGroup.AllowAdaptiveGridMapping)
							{
								ValueTuple<int, int> switchStats = perfectCullingCrossSceneGroup.SwitchStats;
								GUILayout.Label(string.Format("{0} - A:{1} | D:{2}", perfectCullingCrossSceneGroup.gameObject.name, switchStats.Item1, switchStats.Item2), Array.Empty<GUILayoutOption>());
							}
						}
						goto IL_3FB;
					}
				}
				GUILayout.Label("No culling groups", Array.Empty<GUILayoutOption>());
				IL_3FB:
				GUILayout.EndVertical();
				GUILayout.EndArea();
			}
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x003FF7AC File Offset: 0x003FD9AC
		public void ScheduleUpdate(VisibilityIndicesClass<int> inputRuntimeVolumeIds, VisibilityIndicesClass<int> inputGroupIds)
		{
			object lockUpdate = PerfectCullingCrossSceneSampler.class855_0[0].LockUpdate;
			lock (lockUpdate)
			{
				for (int i = 0; i < inputRuntimeVolumeIds.Count; i++)
				{
					PerfectCullingCrossSceneSampler.class855_0[0].VolumeIds.Add(inputRuntimeVolumeIds.Buffer[i]);
				}
				for (int j = 0; j < inputGroupIds.Count; j++)
				{
					PerfectCullingCrossSceneSampler.class855_0[0].GroupIds.Add(inputGroupIds.Buffer[j]);
				}
				PerfectCullingCrossSceneSampler.class855_0[0].WorkThreadWaitHandle.Set();
			}
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x003FF858 File Offset: 0x003FDA58
		public JobHandle? ScheduleJob(VisibilityIndicesClass<int> inputRuntimeVolumeIds, VisibilityIndicesClass<int> inputGroupIds)
		{
			if (PerfectCullingCrossSceneSampler.cancellationTokenSource_0 != null && !PerfectCullingCrossSceneSampler.cancellationTokenSource_0.IsCancellationRequested && PerfectCullingCrossSceneSampler.Class856.JobParams != null)
			{
				PerfectCullingCrossSceneSampler.Class856.VolumeIds[0].Clear();
				PerfectCullingCrossSceneSampler.Class856.VolumeIds[1].Clear();
				PerfectCullingCrossSceneSampler.Class856.GroupIds[0].Clear();
				PerfectCullingCrossSceneSampler.Class856.GroupIds[1].Clear();
				int num = inputRuntimeVolumeIds.Count / 2;
				for (int i = 0; i < inputRuntimeVolumeIds.Count; i++)
				{
					int num2 = (i <= num) ? 0 : 1;
					PerfectCullingCrossSceneSampler.Class856.VolumeIds[num2].Add(inputRuntimeVolumeIds.Buffer[i]);
				}
				int num3 = inputGroupIds.Count / 2;
				for (int j = 0; j < inputGroupIds.Count; j++)
				{
					int num4 = (j <= num3) ? 0 : 1;
					PerfectCullingCrossSceneSampler.Class856.GroupIds[num4].Add(inputGroupIds.Buffer[j]);
				}
				if (PerfectCullingCrossSceneSampler.Class856.TerminateToken != null)
				{
					PerfectCullingCrossSceneSampler.Class856.TerminateToken.Dispose();
				}
				PerfectCullingCrossSceneSampler.Class856.TerminateToken = new CancellationTokenSource();
				PerfectCullingCrossSceneSampler.Class856.Struct242 jobData = default(PerfectCullingCrossSceneSampler.Class856.Struct242);
				PerfectCullingCrossSceneSampler.Class856.Struct243 jobData2 = default(PerfectCullingCrossSceneSampler.Class856.Struct243);
				JobHandle dependsOn = jobData.Schedule(2, 1, default(JobHandle));
				JobHandle value = jobData2.Schedule(2, 1, dependsOn);
				this.nullable_0 = new JobHandle?(value);
				return this.nullable_0;
			}
			return null;
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x003FF9A8 File Offset: 0x003FDBA8
		public bool FinishJob(JobHandle handle)
		{
			CancellationTokenSource terminateToken = PerfectCullingCrossSceneSampler.Class856.TerminateToken;
			bool result = handle.IsCompleted && !terminateToken.IsCancellationRequested;
			if (!handle.IsCompleted)
			{
				terminateToken.Cancel();
			}
			handle.Complete();
			return result;
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x003FF9E8 File Offset: 0x003FDBE8
		public void AwaitWorkJobFinish()
		{
			JobHandle? jobHandle = this.nullable_0;
			if (jobHandle != null)
			{
				JobHandle valueOrDefault = jobHandle.GetValueOrDefault();
				this.FinishJob(valueOrDefault);
			}
			if (PerfectCullingCrossSceneSampler.Class856.TerminateToken != null)
			{
				PerfectCullingCrossSceneSampler.Class856.TerminateToken.Dispose();
				PerfectCullingCrossSceneSampler.Class856.TerminateToken = null;
			}
			this.nullable_0 = null;
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x003FFA38 File Offset: 0x003FDC38
		public static void smethod_2(object p)
		{
			PerfectCullingCrossSceneSampler.Class854 @class = p as PerfectCullingCrossSceneSampler.Class854;
			PerfectCullingCamera camera = @class.camera;
			int threadId = @class.threadId;
			List<int> sortedIndices = new List<int>();
			List<int> removeCells = new List<int>();
			PerfectCullingCrossSceneSampler.Class855 class2 = PerfectCullingCrossSceneSampler.class855_0[threadId];
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (!PerfectCullingCrossSceneSampler.cancellationToken_0.IsCancellationRequested)
			{
				try
				{
					class2.WorkThreadWaitHandle.Wait(PerfectCullingCrossSceneSampler.cancellationToken_0);
					if (PerfectCullingCrossSceneSampler.cancellationToken_0.IsCancellationRequested)
					{
						break;
					}
					stopwatch.Restart();
					object lockUpdate = class2.LockUpdate;
					lock (lockUpdate)
					{
						Vector3 observePosition = camera.ObservePosition;
						if (PerfectCullingCrossSceneSampler.disableWorkThread)
						{
							class2.WorkTime = stopwatch.ElapsedMilliseconds;
							class2.Clear();
							class2.WorkThreadWaitHandle.Reset();
						}
						else
						{
							if (PerfectCullingCrossSceneSampler.smethod_3(PerfectCullingCrossSceneSampler.cancellationToken_0, camera, observePosition, class2.VolumeIds, class2.GroupIds, removeCells, sortedIndices))
							{
								Thread.Yield();
							}
							class2.WorkTime = stopwatch.ElapsedMilliseconds;
							class2.Clear();
							class2.WorkThreadWaitHandle.Reset();
						}
					}
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex)
				{
					string[] array = new string[5];
					array[0] = ex.Message;
					array[1] = " | ";
					array[2] = ex.StackTrace;
					array[3] = " ";
					int num = 4;
					Exception innerException = ex.InnerException;
					array[num] = ((innerException != null) ? innerException.Message : null);
					GClass712.Error(string.Concat(array));
				}
			}
		}

		// Token: 0x06006015 RID: 24597 RVA: 0x001B81B8 File Offset: 0x001B63B8
		public static bool smethod_3(CancellationToken terminateToken, PerfectCullingCamera camera, Vector3 worldPos, HashSet<int> volumeIds, HashSet<int> groupIds, List<int> removeCells, List<int> sortedIndices)
		{
			PerfectCullingCrossSceneSampler.smethod_4(terminateToken, worldPos, volumeIds, removeCells, sortedIndices);
			return !terminateToken.IsCancellationRequested && PerfectCullingCrossSceneSampler.smethod_5(terminateToken, camera, groupIds);
		}

		// Token: 0x06006016 RID: 24598 RVA: 0x003FFBCC File Offset: 0x003FDDCC
		public static void smethod_4(CancellationToken terminateToken, Vector3 worldPos, HashSet<int> volumeIds, List<int> removeCells, List<int> sortedIndices)
		{
			foreach (int index in volumeIds)
			{
				PerfectCullingCrossSceneVolume.GClass1254 gclass = PerfectCullingCrossSceneVolume.AllRuntimeCrossGroupVolumes[index];
				if (gclass == null)
				{
					GClass712.Throw("Null volume found");
				}
				if (terminateToken.IsCancellationRequested)
				{
					break;
				}
				try
				{
					if (Monitor.TryEnter(gclass.lockSampleQueue))
					{
						bool flag;
						int indexForWorldPosNoOrientationMT = gclass.GetIndexForWorldPosNoOrientationMT(worldPos, out flag);
						if (!flag && gclass.lastCellIndex != indexForWorldPosNoOrientationMT)
						{
							if (!PerfectCullingCrossSceneSampler.disableReuse)
							{
								if (gclass.runtimeBounds.SqrDistance(worldPos) > gclass.reuseDistance2)
								{
									foreach (KeyValuePair<int, VisibilityIndicesClass<ushort>> keyValuePair in gclass.syncSamples)
									{
										if (keyValuePair.Value != VisibilityIndicesClass<ushort>.Empty)
										{
											GClass1245.ReuseCellArray(keyValuePair.Value);
										}
									}
									gclass.syncSamples.Clear();
								}
								else
								{
									removeCells.Clear();
									foreach (KeyValuePair<int, VisibilityIndicesClass<ushort>> keyValuePair2 in gclass.syncSamples)
									{
										if (keyValuePair2.Value != VisibilityIndicesClass<ushort>.Empty && (gclass.GetSamplingPositionAtMT(keyValuePair2.Key) - worldPos).sqrMagnitude > gclass.reuseDistance2)
										{
											removeCells.Add(keyValuePair2.Key);
										}
									}
									foreach (int key in removeCells)
									{
										GClass1245.ReuseCellArray(gclass.syncSamples[key]);
										gclass.syncSamples.Remove(key);
									}
								}
								Thread.Yield();
							}
							if (!PerfectCullingCrossSceneSampler.disableSampling)
							{
								sortedIndices.Clear();
								foreach (Vector3 b in gclass.visibilityOffsets)
								{
									Vector3 pos = worldPos + b;
									bool flag2;
									int indexForWorldPosMT = gclass.GetIndexForWorldPosMT(pos, out flag2);
									if (!flag2 && !gclass.syncSamples.ContainsKey(indexForWorldPosMT))
									{
										if (gclass.streamer.StreamData.indices[indexForWorldPosMT].dataLength == 0)
										{
											gclass.syncSamples[indexForWorldPosMT] = VisibilityIndicesClass<ushort>.Empty;
										}
										else
										{
											sortedIndices.Add(indexForWorldPosMT);
										}
									}
								}
								sortedIndices.Sort();
								foreach (int num in sortedIndices)
								{
									VisibilityIndicesClass<ushort> visibilityIndicesClass = GClass1245.AllocateCellArray();
									if (gclass.streamer.SampleByIndexFromDisk(num, visibilityIndicesClass) == 0)
									{
										throw new Exception("Attempt to sample zero data");
									}
									if (!gclass.syncSamples.ContainsKey(num))
									{
										gclass.syncSamples[num] = visibilityIndicesClass;
									}
									else
									{
										GClass1245.ReuseCellArray(visibilityIndicesClass);
									}
								}
								gclass.lastCellIndex = indexForWorldPosNoOrientationMT;
							}
							Thread.Yield();
						}
					}
				}
				catch (Exception ex)
				{
					string[] array = new string[5];
					array[0] = ex.Message;
					array[1] = " | ";
					array[2] = ex.StackTrace;
					array[3] = "\n";
					int num2 = 4;
					string text;
					if (ex == null)
					{
						text = null;
					}
					else
					{
						Exception innerException = ex.InnerException;
						text = ((innerException != null) ? innerException.StackTrace : null);
					}
					array[num2] = text;
					GClass712.Error(string.Concat(array));
				}
				finally
				{
					if (Monitor.IsEntered(gclass.lockSampleQueue))
					{
						Monitor.Exit(gclass.lockSampleQueue);
					}
				}
			}
		}

		// Token: 0x06006017 RID: 24599 RVA: 0x003FFFEC File Offset: 0x003FE1EC
		public static bool smethod_5(CancellationToken terminateToken, PerfectCullingCamera camera, HashSet<int> groupIds)
		{
			if (!PerfectCullingCrossSceneSampler.Instance.bool_0)
			{
				return false;
			}
			foreach (int index in groupIds)
			{
				if (terminateToken.IsCancellationRequested)
				{
					return false;
				}
				PerfectCullingCrossSceneGroup perfectCullingCrossSceneGroup = PerfectCullingCrossSceneGroup.AllCrossGroups[index];
				if (!perfectCullingCrossSceneGroup.disableOnRuntime)
				{
					int counterMainThread = perfectCullingCrossSceneGroup.counterMainThread;
					try
					{
						if (counterMainThread != perfectCullingCrossSceneGroup.counterWorkThread)
						{
							Monitor.Enter(perfectCullingCrossSceneGroup.lockUpdateVisibilityQueues);
							if (perfectCullingCrossSceneGroup.UpdateVisibleSetsMT(camera))
							{
								perfectCullingCrossSceneGroup.counterWorkThread = counterMainThread;
							}
						}
					}
					catch (Exception ex)
					{
						throw ex;
					}
					finally
					{
						if (Monitor.IsEntered(perfectCullingCrossSceneGroup.lockUpdateVisibilityQueues))
						{
							Monitor.Exit(perfectCullingCrossSceneGroup.lockUpdateVisibilityQueues);
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x001B81DA File Offset: 0x001B63DA
		public static void UpdateBakedLODVisibility(PerfectCullingCrossSceneGroup group, ScreenDistanceSwitcher lod)
		{
			PerfectCullingCrossSceneSampler.smethod_6(null);
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06006019 RID: 24601 RVA: 0x001B81E3 File Offset: 0x001B63E3
		public static int Int32_0
		{
			get
			{
				return PerfectCullingCrossSceneSampler.int_1;
			}
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x004000D0 File Offset: 0x003FE2D0
		public static CullingCellData smethod_6(CullingCellData newCell)
		{
			object obj = PerfectCullingCrossSceneSampler.object_0;
			CullingCellData result;
			lock (obj)
			{
				PerfectCullingCrossSceneSampler.cullingCellData_0 = newCell;
				result = PerfectCullingCrossSceneSampler.cullingCellData_0;
			}
			return result;
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x00400118 File Offset: 0x003FE318
		public static void smethod_7()
		{
			List<ScreenDistanceSwitcher> list = ScreenDistanceSwitcher.list_0;
			if (list != null && list.Count != 0)
			{
				foreach (ScreenDistanceSwitcher screenDistanceSwitcher in list)
				{
					screenDistanceSwitcher.IsAutocullVisible = PerfectCullingCrossSceneSampler.smethod_8(screenDistanceSwitcher, PerfectCullingCrossSceneSampler.list_0);
				}
				return;
			}
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x00400184 File Offset: 0x003FE384
		public static bool smethod_8(ScreenDistanceSwitcher sw, List<PerfectCullingCrossSceneSampler.Class858> cameras)
		{
			foreach (PerfectCullingCrossSceneSampler.Class858 @class in cameras)
			{
				if (@class.IsActive && sw.IsBakedAutocullVisible && GClass1244.IsVisibleByCamera(@class.Position, sw.RuntimeCenter, @class.FieldOfView, sw.RuntimeSize, sw.RuntimeRelativeScreenSwitchHeight, PerfectCullingCrossSceneSampler.float_4))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x00400210 File Offset: 0x003FE410
		public static void smethod_9()
		{
			PerfectCullingCrossSceneSampler.list_0.Clear();
			PerfectCullingCrossSceneSampler.list_0.Add(new PerfectCullingCrossSceneSampler.Class858(new Func<Camera>(PerfectCullingCrossSceneSampler.Class859.class859_0.method_0)));
			PerfectCullingCrossSceneSampler.list_0.Add(new PerfectCullingCrossSceneSampler.Class858(new Func<Camera>(PerfectCullingCrossSceneSampler.Class859.class859_0.method_1)));
		}

		// Token: 0x0600601E RID: 24606 RVA: 0x00400284 File Offset: 0x003FE484
		public void method_3()
		{
			foreach (PerfectCullingCrossSceneSampler.Class858 @class in PerfectCullingCrossSceneSampler.list_0)
			{
				@class.Update();
			}
			PerfectCullingCrossSceneSampler.float_4 = QualitySettings.lodBias;
		}

		// Token: 0x0600601F RID: 24607 RVA: 0x001B81EA File Offset: 0x001B63EA
		public static void smethod_10()
		{
			if (PerfectCullingCrossSceneSampler.nativeArray_0.Length == 0 || PerfectCullingCrossSceneSampler.nativeArray_1.Length == 0)
			{
				PerfectCullingCrossSceneSampler.nativeArray_0 = new NativeArray<RaycastCommand>(512, Allocator.Persistent, NativeArrayOptions.ClearMemory);
				PerfectCullingCrossSceneSampler.nativeArray_1 = new NativeArray<RaycastHit>(512, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			}
		}

		// Token: 0x06006020 RID: 24608 RVA: 0x004002E0 File Offset: 0x003FE4E0
		public void method_4()
		{
			if (PerfectCullingAdaptiveGrid.Instance == null)
			{
				return;
			}
			if (PerfectCullingAdaptiveGrid.Instance.RuntimeBVH == null)
			{
				return;
			}
			if (PerfectCullingCrossSceneSampler.gclass1237_0 != null)
			{
				PerfectCullingCrossSceneSampler.gclass1237_0.Update();
			}
			this.method_3();
			Vector3 observePosition = this._cullingCamera.ObservePosition;
			PerfectCullingCrossSceneSampler.Struct246 jobData;
			jobData.ObservePosition = observePosition;
			JobHandle dependsOn = jobData.Schedule(default(JobHandle));
			PerfectCullingCrossSceneSampler.Struct245 jobData2;
			jobData2.Mask = PerfectCullingCrossSceneSampler.layerMask_0;
			jobData2.CamPos = observePosition;
			jobData2.SnapRaycastCommands = PerfectCullingCrossSceneSampler.nativeArray_0;
			jobData2.SnapRaycastResults = PerfectCullingCrossSceneSampler.nativeArray_1;
			PerfectCullingCrossSceneSampler.Struct244 jobData3;
			jobData3.SnapRaycastResults = PerfectCullingCrossSceneSampler.nativeArray_1;
			JobHandle dependsOn2 = jobData2.Schedule(PerfectCullingCrossSceneSampler.int_5, 1, dependsOn);
			JobHandle dependsOn3 = RaycastCommand.ScheduleBatch(PerfectCullingCrossSceneSampler.nativeArray_0, PerfectCullingCrossSceneSampler.nativeArray_1, 4, dependsOn2);
			JobHandle dependsOn4 = jobData3.Schedule(PerfectCullingCrossSceneSampler.int_5, 1, dependsOn3);
			PerfectCullingCrossSceneSampler.Struct247 jobData4;
			jobData4.ObservePosition = observePosition;
			this.jobHandle_0 = jobData4.Schedule(dependsOn4);
			JobHandle.ScheduleBatchedJobs();
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x001B8226 File Offset: 0x001B6426
		public void method_5()
		{
			this.jobHandle_0.Complete();
			GClass1237 gclass = PerfectCullingCrossSceneSampler.gclass1237_0;
			if (gclass == null)
			{
				return;
			}
			gclass.LateUpdate();
		}

		// Token: 0x0400547B RID: 21627
		[CompilerGenerated]
		private static PerfectCullingCrossSceneSampler perfectCullingCrossSceneSampler_0;

		// Token: 0x0400547C RID: 21628
		[Tooltip("Current culling camera.")]
		[SerializeField]
		private PerfectCullingCamera _cullingCamera;

		// Token: 0x0400547D RID: 21629
		[Tooltip("Number of work threads for presampling data. Typically 2 threads is enough. More threads may lead to poor performance.")]
		[SerializeField]
		private int _numWorkThreads = 2;

		// Token: 0x0400547E RID: 21630
		[SerializeField]
		private PerfectCullingCrossSceneVolume[] _forceInitializeVolumes;

		// Token: 0x0400547F RID: 21631
		private Thread[] thread_0;

		// Token: 0x04005480 RID: 21632
		private float float_0;

		// Token: 0x04005481 RID: 21633
		private float float_1;

		// Token: 0x04005482 RID: 21634
		private int int_0;

		// Token: 0x04005483 RID: 21635
		private float float_2;

		// Token: 0x04005484 RID: 21636
		private volatile bool bool_0;

		// Token: 0x04005485 RID: 21637
		private JobHandle? nullable_0;

		// Token: 0x04005486 RID: 21638
		private static CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x04005487 RID: 21639
		private static CancellationToken cancellationToken_0;

		// Token: 0x04005488 RID: 21640
		public static bool disableWorkThread;

		// Token: 0x04005489 RID: 21641
		public static bool disableReuse;

		// Token: 0x0400548A RID: 21642
		public static bool disableSampling;

		// Token: 0x0400548B RID: 21643
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400548C RID: 21644
		private static AnalyticSource[] analyticSource_0;

		// Token: 0x0400548D RID: 21645
		private static readonly PerfectCullingCrossSceneSampler.Class855[] class855_0 = Array.Empty<PerfectCullingCrossSceneSampler.Class855>();

		// Token: 0x0400548E RID: 21646
		private static GClass1238 gclass1238_0;

		// Token: 0x0400548F RID: 21647
		private static GClass1237 gclass1237_0;

		// Token: 0x04005490 RID: 21648
		private Task task_0;

		// Token: 0x04005491 RID: 21649
		private static int int_1;

		// Token: 0x04005492 RID: 21650
		private Bounds bounds_0;

		// Token: 0x04005493 RID: 21651
		internal static float float_3 = 5f;

		// Token: 0x04005494 RID: 21652
		private const int int_2 = 1;

		// Token: 0x04005495 RID: 21653
		private const int int_3 = 100;

		// Token: 0x04005496 RID: 21654
		private static CullingCellData cullingCellData_0;

		// Token: 0x04005497 RID: 21655
		private static float float_4 = 2f;

		// Token: 0x04005498 RID: 21656
		private static object object_0 = new object();

		// Token: 0x04005499 RID: 21657
		private static readonly List<PerfectCullingCrossSceneSampler.Class858> list_0 = new List<PerfectCullingCrossSceneSampler.Class858>();

		// Token: 0x0400549A RID: 21658
		private JobHandle jobHandle_0;

		// Token: 0x0400549B RID: 21659
		private static int int_4;

		// Token: 0x0400549C RID: 21660
		private static Vector3[] vector3_0 = new Vector3[512];

		// Token: 0x0400549D RID: 21661
		private static bool[] bool_2 = new bool[512];

		// Token: 0x0400549E RID: 21662
		private static NativeArray<RaycastCommand> nativeArray_0;

		// Token: 0x0400549F RID: 21663
		private static NativeArray<RaycastHit> nativeArray_1;

		// Token: 0x040054A0 RID: 21664
		public const int MAX_OVERLAP_BUFFER_SIZE = 512;

		// Token: 0x040054A1 RID: 21665
		private static int int_5;

		// Token: 0x040054A2 RID: 21666
		private static bool[] bool_3 = new bool[512];

		// Token: 0x040054A3 RID: 21667
		private static CullingCellData[] cullingCellData_1 = new CullingCellData[512];

		// Token: 0x040054A4 RID: 21668
		private static LayerMask layerMask_0;

		// Token: 0x040054A5 RID: 21669
		private const string string_0 = "LowPolyCollider";

		// Token: 0x0200270E RID: 9998
		public class Class854
		{
			// Token: 0x0400E2F7 RID: 58103
			public PerfectCullingCamera camera;

			// Token: 0x0400E2F8 RID: 58104
			public int threadId;

			// Token: 0x0400E2F9 RID: 58105
			public int numThreads;
		}

		// Token: 0x0200270F RID: 9999
		public class Class855
		{
			// Token: 0x06011B3C RID: 72508 RVA: 0x00238443 File Offset: 0x00236643
			public void Clear()
			{
				this.VolumeIds.Clear();
				this.GroupIds.Clear();
			}

			// Token: 0x0400E2FA RID: 58106
			public HashSet<int> VolumeIds = new HashSet<int>();

			// Token: 0x0400E2FB RID: 58107
			public HashSet<int> GroupIds = new HashSet<int>();

			// Token: 0x0400E2FC RID: 58108
			public ManualResetEventSlim WorkThreadWaitHandle = new ManualResetEventSlim(false);

			// Token: 0x0400E2FD RID: 58109
			public object LockUpdate = new object();

			// Token: 0x0400E2FE RID: 58110
			public long WorkTime;
		}

		// Token: 0x02002710 RID: 10000
		public abstract class Class856
		{
			// Token: 0x0400E2FF RID: 58111
			public static PerfectCullingCrossSceneSampler.Class854 JobParams;

			// Token: 0x0400E300 RID: 58112
			public static CancellationTokenSource TerminateToken;

			// Token: 0x0400E301 RID: 58113
			public static readonly HashSet<int>[] VolumeIds = new HashSet<int>[]
			{
				new HashSet<int>(),
				new HashSet<int>()
			};

			// Token: 0x0400E302 RID: 58114
			public static readonly HashSet<int>[] GroupIds = new HashSet<int>[]
			{
				new HashSet<int>(),
				new HashSet<int>()
			};

			// Token: 0x0400E303 RID: 58115
			[NonSerialized]
			public static List<int>[] List_0 = new List<int>[]
			{
				new List<int>(),
				new List<int>()
			};

			// Token: 0x0400E304 RID: 58116
			[NonSerialized]
			public static List<int>[] List_1 = new List<int>[]
			{
				new List<int>(),
				new List<int>()
			};

			// Token: 0x0200395E RID: 14686
			public struct Struct242 : IJobParallelFor
			{
				// Token: 0x06015A73 RID: 88691 RVA: 0x00722FCC File Offset: 0x007211CC
				public void Execute(int index)
				{
					if (PerfectCullingCrossSceneSampler.Class856.TerminateToken.IsCancellationRequested)
					{
						return;
					}
					PerfectCullingCrossSceneSampler.smethod_4(PerfectCullingCrossSceneSampler.Class856.TerminateToken.Token, PerfectCullingCrossSceneSampler.Class856.JobParams.camera.ObservePosition, PerfectCullingCrossSceneSampler.Class856.VolumeIds[index], PerfectCullingCrossSceneSampler.Class856.List_1[index], PerfectCullingCrossSceneSampler.Class856.List_0[index]);
				}
			}

			// Token: 0x0200395F RID: 14687
			public struct Struct243 : IJobParallelFor
			{
				// Token: 0x06015A74 RID: 88692 RVA: 0x00263C10 File Offset: 0x00261E10
				public void Execute(int index)
				{
					if (PerfectCullingCrossSceneSampler.Class856.TerminateToken.IsCancellationRequested)
					{
						return;
					}
					PerfectCullingCrossSceneSampler.smethod_5(PerfectCullingCrossSceneSampler.Class856.TerminateToken.Token, PerfectCullingCrossSceneSampler.Class856.JobParams.camera, PerfectCullingCrossSceneSampler.Class856.GroupIds[index]);
				}
			}
		}

		// Token: 0x02002711 RID: 10001
		public class Class857
		{
			// Token: 0x0400E305 RID: 58117
			public PerfectCullingAdaptiveGrid grid;
		}

		// Token: 0x02002712 RID: 10002
		public class Class858
		{
			// Token: 0x06011B40 RID: 72512 RVA: 0x00238498 File Offset: 0x00236698
			public Class858(Func<Camera> cam)
			{
				this.CameraGetter = cam;
				this.Update();
			}

			// Token: 0x06011B41 RID: 72513 RVA: 0x0066E668 File Offset: 0x0066C868
			public void Update()
			{
				Camera camera = this.CameraGetter();
				if (camera != null)
				{
					this.IsActive = camera.gameObject.activeInHierarchy;
					this.Position = camera.transform.position;
					this.FieldOfView = camera.fieldOfView;
					return;
				}
				this.IsActive = false;
			}

			// Token: 0x0400E306 RID: 58118
			public bool IsActive;

			// Token: 0x0400E307 RID: 58119
			public Vector3 Position;

			// Token: 0x0400E308 RID: 58120
			public float FieldOfView;

			// Token: 0x0400E309 RID: 58121
			public Func<Camera> CameraGetter;
		}

		// Token: 0x02002713 RID: 10003
		public struct Struct244 : IJobParallelFor
		{
			// Token: 0x06011B42 RID: 72514 RVA: 0x0066E6C0 File Offset: 0x0066C8C0
			public void Execute(int index)
			{
				if (index >= PerfectCullingCrossSceneSampler.int_5)
				{
					return;
				}
				bool flag = this.SnapRaycastResults[index].GetColliderID() > 0;
				PerfectCullingCrossSceneSampler.bool_3[index] = (PerfectCullingCrossSceneSampler.bool_2[index] || !flag);
			}

			// Token: 0x0400E30A RID: 58122
			[ReadOnly]
			public NativeArray<RaycastHit> SnapRaycastResults;
		}

		// Token: 0x02002714 RID: 10004
		public struct Struct245 : IJobParallelFor
		{
			// Token: 0x06011B43 RID: 72515 RVA: 0x0066E704 File Offset: 0x0066C904
			public void Execute(int index)
			{
				if (index >= PerfectCullingCrossSceneSampler.int_5)
				{
					return;
				}
				OrientedBounds cellBounds = PerfectCullingCrossSceneSampler.cullingCellData_1[index].CellBounds;
				PerfectCullingCrossSceneSampler.bool_3[index] = false;
				bool flag;
				Vector3 vector = cellBounds.ClosestPointOriented(this.CamPos, out flag);
				PerfectCullingCrossSceneSampler.bool_2[index] = flag;
				this.SnapRaycastResults[index] = default(RaycastHit);
				PerfectCullingCrossSceneSampler.vector3_0[index] = vector;
				this.SnapRaycastCommands[index] = new RaycastCommand
				{
					from = this.CamPos,
					direction = (vector - this.CamPos).normalized,
					distance = (vector - this.CamPos).magnitude,
					layerMask = this.Mask,
					maxHits = 1
				};
			}

			// Token: 0x0400E30B RID: 58123
			public LayerMask Mask;

			// Token: 0x0400E30C RID: 58124
			public Vector3 CamPos;

			// Token: 0x0400E30D RID: 58125
			[WriteOnly]
			public NativeArray<RaycastCommand> SnapRaycastCommands;

			// Token: 0x0400E30E RID: 58126
			[WriteOnly]
			public NativeArray<RaycastHit> SnapRaycastResults;
		}

		// Token: 0x02002715 RID: 10005
		public struct Struct246 : IJob
		{
			// Token: 0x06011B44 RID: 72516 RVA: 0x0066E7E0 File Offset: 0x0066C9E0
			public void Execute()
			{
				Bounds bounds = new Bounds(this.ObservePosition, Vector3.one * PerfectCullingCrossSceneSampler.float_3);
				PerfectCullingCrossSceneSampler.int_5 = PerfectCullingAdaptiveGrid.Instance.RuntimeBVH.OverlapNoAlloc(bounds, PerfectCullingCrossSceneSampler.cullingCellData_1);
			}

			// Token: 0x0400E30F RID: 58127
			public Vector3 ObservePosition;
		}

		// Token: 0x02002716 RID: 10006
		public struct Struct247 : IJob
		{
			// Token: 0x06011B45 RID: 72517 RVA: 0x002384AD File Offset: 0x002366AD
			public void method_0(GStruct113 e)
			{
				PerfectCullingAdaptiveGrid.Instance.RuntimeGroupMapping[e.CullingGroupId].method_10(e.Indices);
			}

			// Token: 0x06011B46 RID: 72518 RVA: 0x0066E824 File Offset: 0x0066CA24
			public static CullingCellData smethod_0(CullingCellData[] buffer, int numElementsInBuffer, Vector3 point, out int bestCell)
			{
				bestCell = -1;
				if (numElementsInBuffer == 0)
				{
					return null;
				}
				float num = -1f;
				for (int i = 0; i < numElementsInBuffer; i++)
				{
					if (PerfectCullingCrossSceneSampler.bool_3[i])
					{
						bool flag;
						Vector3 a = buffer[i].ClosestPointOriented(point, out flag);
						if (flag)
						{
							bestCell = i;
							return buffer[i];
						}
						float sqrMagnitude = (a - point).sqrMagnitude;
						if (num < 0f || sqrMagnitude < num)
						{
							num = sqrMagnitude;
							bestCell = i;
						}
					}
				}
				if (bestCell < 0)
				{
					return null;
				}
				return buffer[bestCell];
			}

			// Token: 0x06011B47 RID: 72519 RVA: 0x0066E89C File Offset: 0x0066CA9C
			public void Execute()
			{
				try
				{
					PerfectCullingAdaptiveGrid instance = PerfectCullingAdaptiveGrid.Instance;
					if (!(instance == null))
					{
						if (!(PerfectCullingCrossSceneSampler.Instance == null) && PerfectCullingCrossSceneSampler.Instance.bool_0 && !PerfectCullingCrossSceneSampler.disableWorkThread)
						{
							PerfectCullingCrossSceneSampler.smethod_7();
							int num;
							CullingCellData cullingCellData = PerfectCullingCrossSceneSampler.Struct247.smethod_0(PerfectCullingCrossSceneSampler.cullingCellData_1, PerfectCullingCrossSceneSampler.int_5, this.ObservePosition, out num);
							if (PerfectCullingCrossSceneSampler.cullingCellData_0 != cullingCellData)
							{
								CullingCellData cullingCellData2 = PerfectCullingCrossSceneSampler.smethod_6(cullingCellData);
								if (cullingCellData2 != null)
								{
									PerfectCullingCrossSceneSampler.int_1 = cullingCellData2.RuntimeCellId;
									PerfectCullingCrossSceneSampler.Instance.bounds_0 = cullingCellData2.SpatialItemBounds;
									instance.IndexDecompressor.DecompressCullingCell(cullingCellData2.RuntimeCellId, new GDelegate40(this.method_0));
								}
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}

			// Token: 0x0400E310 RID: 58128
			public Vector3 ObservePosition;
		}

		// Token: 0x02002717 RID: 10007
		[CompilerGenerated]
		[Serializable]
		public class Class859
		{
			// Token: 0x06011B4A RID: 72522 RVA: 0x002384E3 File Offset: 0x002366E3
			public Camera method_0()
			{
				CameraClass instance = CameraClass.Instance;
				if (instance == null)
				{
					return null;
				}
				return instance.Camera;
			}

			// Token: 0x06011B4B RID: 72523 RVA: 0x002384F5 File Offset: 0x002366F5
			public Camera method_1()
			{
				CameraClass instance = CameraClass.Instance;
				if (instance == null)
				{
					return null;
				}
				return instance.OpticCameraManager.Camera;
			}

			// Token: 0x0400E311 RID: 58129
			public static readonly PerfectCullingCrossSceneSampler.Class859 class859_0 = new PerfectCullingCrossSceneSampler.Class859();

			// Token: 0x0400E312 RID: 58130
			public static Func<Camera> func_0;

			// Token: 0x0400E313 RID: 58131
			public static Func<Camera> func_1;
		}
	}
}
